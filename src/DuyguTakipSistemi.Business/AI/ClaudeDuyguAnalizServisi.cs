using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;
using DuyguTakipSistemi.Core.Models;

namespace DuyguTakipSistemi.Business.AI;

/// <summary>
/// IDuyguAnalizServisi'nin Anthropic Claude API'sini kullanan somut uygulaması.
/// Business katmanındaki hiçbir servis bu sınıfı doğrudan bilmez; hepsi IDuyguAnalizServisi
/// arayüzü üzerinden konuşur (dependency inversion). İleride ML.NET veya başka bir
/// sağlayıcıya geçilmek istenirse, yalnızca bu sınıfın yerine yenisi yazılır.
///
/// NOT: Bu projede varsayılan (aktif) sağlayıcı olarak GeminiDuyguAnalizServisi
/// kullanılıyor (Google AI Studio ücretsiz API anahtarı verdiği için). Bu sınıf,
/// aynı arayüzün ikinci bir uygulaması olarak kasıtlı şekilde projede bırakıldı —
/// IDuyguAnalizServisi arayüzü sayesinde Program.cs'de tek satır değiştirerek Claude'a
/// geri dönülebildiğini (arayüz tabanlı değiştirilebilirlik) gösterir; API anahtarınız
/// olursa doğrudan kullanılabilir.
/// </summary>
public class ClaudeDuyguAnalizServisi : IDuyguAnalizServisi
{
    private readonly HttpClient _httpClient;
    private readonly ClaudeApiAyarlari _ayarlar;

    public ClaudeDuyguAnalizServisi(HttpClient httpClient, ClaudeApiAyarlari ayarlar)
    {
        _httpClient = httpClient;
        _ayarlar = ayarlar;
    }

    public async Task<DuyguAnalizSonucu> MetniAnalizEt(string metin)
    {
        const string sistemMesaji =
            "Sen bir psikoloji kliniği uygulamasında çalışan bir duygu analiz asistanısın. " +
            "Sana danışanın yazdığı Türkçe bir günlük metni verilecek. Yalnızca aşağıdaki " +
            "JSON şemasına birebir uyan, başka hiçbir açıklama veya metin içermeyen bir yanıt ver:\n" +
            "{\"duygu\": \"cok_olumsuz|olumsuz|notr|olumlu|cok_olumlu\", " +
            "\"guven\": 0.0-1.0 arası bir sayı, " +
            "\"yorum\": \"psikoloğa yönelik, bir-iki cümlelik kısa ve profesyonel bir gözlem " +
            "(danışan bunu GÖRMEYECEK)\", " +
            "\"oneri\": \"doğrudan danışana, ikinci şahıs ('sen' diliyle) hitap eden, o anki " +
            "duygusuna özel, sıcak ve destekleyici bir-iki cümlelik kişisel gelişim/baş etme " +
            "önerisi (danışan BUNU görecek, bu yüzden klinik terim veya tanı kullanma)\"}";

        var govdeMetni = await IstekGonder(sistemMesaji, $"Analiz edilecek metin:\n\"{metin}\"");
        return JsonAnalizSonucunaCevir(govdeMetni);
    }

    public async Task<string> HaftalikOzetOlustur(string danisanAdi, IEnumerable<GunlukKaydi> kayitlar)
    {
        var kayitListesi = kayitlar.ToList();
        var kayitMetinleri = new StringBuilder();
        foreach (var kayit in kayitListesi)
        {
            kayitMetinleri.AppendLine($"- [{kayit.Tarih:dd.MM.yyyy}] {kayit.Metin}");
        }

        const string sistemMesaji =
            "Sen bir psikoloji kliniğinde çalışan, danışanların haftalık günlük kayıtlarından " +
            "psikolog için kısa bir özet çıkaran bir asistansın. Yanıtın 3-5 cümlelik, akıcı, " +
            "Türkçe bir paragraf olsun; duygu durumundaki eğilimi (iyileşme/kötüleşme/stabil), " +
            "öne çıkan temaları ve varsa dikkat çeken bir noktayı belirt. JSON veya liste formatı KULLANMA, " +
            "sadece düz bir paragraf yaz.";

        var kullaniciMesaji =
            $"Danışan: {danisanAdi}\nBu haftaki günlük kayıtları:\n{kayitMetinleri}";

        return await IstekGonder(sistemMesaji, kullaniciMesaji);
    }

    private async Task<string> IstekGonder(string sistemMesaji, string kullaniciMesaji)
    {
        if (string.IsNullOrWhiteSpace(_ayarlar.ApiAnahtari))
        {
            throw new YapayZekaServisiException(
                "Claude API anahtarı ayarlanmamış. appsettings.json içindeki \"ApiAnahtari\" alanını doldurun.");
        }

        var istekGovdesi = new
        {
            model = _ayarlar.Model,
            max_tokens = _ayarlar.MaksimumTokenCevap,
            system = sistemMesaji,
            messages = new[]
            {
                new { role = "user", content = kullaniciMesaji }
            }
        };

        using var istek = new HttpRequestMessage(HttpMethod.Post, _ayarlar.TemelUrl);
        istek.Headers.Add("x-api-key", _ayarlar.ApiAnahtari);
        istek.Headers.Add("anthropic-version", "2023-06-01");
        istek.Content = new StringContent(JsonSerializer.Serialize(istekGovdesi), Encoding.UTF8);
        istek.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");

        HttpResponseMessage yanit;
        try
        {
            yanit = await _httpClient.SendAsync(istek);
        }
        catch (HttpRequestException hata)
        {
            throw new YapayZekaServisiException(
                "Yapay zeka servisine ulaşılamadı. İnternet bağlantınızı kontrol edin.", hata);
        }

        var govdeMetni = await yanit.Content.ReadAsStringAsync();

        if (!yanit.IsSuccessStatusCode)
        {
            throw new YapayZekaServisiException(
                $"Yapay zeka servisi {(int)yanit.StatusCode} hatası döndürdü: {govdeMetni}");
        }

        try
        {
            using var belge = JsonDocument.Parse(govdeMetni);
            var metin = belge.RootElement
                .GetProperty("content")[0]
                .GetProperty("text")
                .GetString();

            return metin ?? throw new YapayZekaServisiException("Yapay zeka servisinden boş yanıt alındı.");
        }
        catch (Exception hata) when (hata is KeyNotFoundException or IndexOutOfRangeException or JsonException)
        {
            throw new YapayZekaServisiException("Yapay zeka servisinin yanıtı beklenmeyen bir formatta.", hata);
        }
    }

    private static DuyguAnalizSonucu JsonAnalizSonucunaCevir(string modelYaniti)
    {
        var temizYanit = TemizleJsonBloğu(modelYaniti);

        try
        {
            using var belge = JsonDocument.Parse(temizYanit);
            var kok = belge.RootElement;

            var duyguMetni = kok.GetProperty("duygu").GetString() ?? "notr";
            var guven = kok.TryGetProperty("guven", out var guvenElemani) ? guvenElemani.GetDouble() : 0.5;
            var yorum = kok.TryGetProperty("yorum", out var yorumElemani) ? yorumElemani.GetString() ?? string.Empty : string.Empty;
            var oneri = kok.TryGetProperty("oneri", out var oneriElemani) ? oneriElemani.GetString() ?? string.Empty : string.Empty;

            return new DuyguAnalizSonucu
            {
                DuyguEtiketi = MetniDuyguTuruneCevir(duyguMetni),
                GuvenSkoru = Math.Clamp(guven, 0.0, 1.0),
                KisaYorum = yorum,
                KisaOneri = oneri
            };
        }
        catch (JsonException hata)
        {
            throw new YapayZekaServisiException(
                $"Yapay zeka analiz sonucu ayrıştırılamadı. Alınan yanıt: {modelYaniti}", hata);
        }
    }

    private static string TemizleJsonBloğu(string metin)
    {
        var temiz = metin.Trim();
        if (temiz.StartsWith("```"))
        {
            var ilkSatirSonu = temiz.IndexOf('\n');
            var sonFence = temiz.LastIndexOf("```", StringComparison.Ordinal);
            if (ilkSatirSonu >= 0 && sonFence > ilkSatirSonu)
            {
                temiz = temiz[(ilkSatirSonu + 1)..sonFence].Trim();
            }
        }
        return temiz;
    }

    private static DuyguTuru MetniDuyguTuruneCevir(string duyguMetni) => duyguMetni.Trim().ToLowerInvariant() switch
    {
        "cok_olumsuz" => DuyguTuru.CokOlumsuz,
        "olumsuz" => DuyguTuru.Olumsuz,
        "notr" => DuyguTuru.Notr,
        "olumlu" => DuyguTuru.Olumlu,
        "cok_olumlu" => DuyguTuru.CokOlumlu,
        _ => DuyguTuru.Notr
    };
}
