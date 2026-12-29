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
/// IDuyguAnalizServisi'nin Google Gemini API'sini kullanan somut uygulaması. Bu projede
/// VARSAYILAN (aktif) yapay zeka sağlayıcısı budur, çünkü Google AI Studio ücretsiz bir
/// API anahtarı veriyor (kredi kartı istemeden).
///
/// Business katmanındaki hiçbir servis (GunlukKaydiService, RaporServisi) bu sınıfı
/// doğrudan bilmez — hepsi IDuyguAnalizServisi arayüzü üzerinden konuşur. Bunun kanıtı:
/// projede, aynı arayüzü uygulayan ikinci bir sınıf da var (ClaudeDuyguAnalizServisi) —
/// Program.cs'de tek bir satır değiştirilerek sağlayıcı değiştirilebilir, bu da
/// dependency inversion / arayüz tabanlı tasarımın somut bir faydasıdır.
/// </summary>
public class GeminiDuyguAnalizServisi : IDuyguAnalizServisi
{
    private readonly HttpClient _httpClient;
    private readonly GeminiApiAyarlari _ayarlar;

    public GeminiDuyguAnalizServisi(HttpClient httpClient, GeminiApiAyarlari ayarlar)
    {
        _httpClient = httpClient;
        _ayarlar = ayarlar;
    }

    public async Task<DuyguAnalizSonucu> MetniAnalizEt(string metin)
    {
        const string sistemMesaji =
            "Sen bir psikoloji kliniği uygulamasında çalışan bir duygu analiz asistanısın. " +
            "Sana danışanın yazdığı Türkçe bir günlük metni verilecek. Yalnızca aşağıdaki " +
            "JSON şemasına birebir uyan, başka hiçbir açıklama, markdown işaretleyici veya " +
            "metin içermeyen bir yanıt ver:\n" +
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
                "Gemini API anahtarı ayarlanmamış. appsettings.json içindeki \"ApiAnahtari\" alanını doldurun.");
        }

        var istekGovdesi = new
        {
            systemInstruction = new
            {
                parts = new[] { new { text = sistemMesaji } }
            },
            contents = new[]
            {
                new
                {
                    role = "user",
                    parts = new[] { new { text = kullaniciMesaji } }
                }
            },
            generationConfig = new
            {
                temperature = 0.2,
                maxOutputTokens = _ayarlar.MaksimumTokenCevap
            }
        };

        var istekUrl = $"{_ayarlar.TemelUrl}/{_ayarlar.Model}:generateContent?key={_ayarlar.ApiAnahtari}";

        using var istek = new HttpRequestMessage(HttpMethod.Post, istekUrl);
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
                .GetProperty("candidates")[0]
                .GetProperty("content")
                .GetProperty("parts")[0]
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
