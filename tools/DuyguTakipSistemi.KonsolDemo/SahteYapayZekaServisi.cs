using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Interfaces;
using DuyguTakipSistemi.Core.Models;

namespace DuyguTakipSistemi.KonsolDemo;

/// <summary>
/// IDuyguAnalizServisi'nin, gerçek Gemini API'ye hiç gitmeden çalışan basit bir sahte (mock)
/// uygulaması. Anahtar kelime sayımıyla kaba bir duygu tahmini yapar. Yalnızca bu demo
/// için var; gerçek uygulamada GeminiDuyguAnalizServisi kullanılacak.
/// </summary>
public class SahteYapayZekaServisi : IDuyguAnalizServisi
{
    private static readonly string[] OlumsuzKelimeler = { "yorgun", "üzgün", "kaygı", "kötü", "korku", "endişe" };
    private static readonly string[] OlumluKelimeler = { "mutlu", "iyi", "huzur", "rahat", "sevin" };

    public Task<DuyguAnalizSonucu> MetniAnalizEt(string metin)
    {
        var metinKucuk = metin.ToLowerInvariant();
        var olumsuzSayisi = OlumsuzKelimeler.Count(k => metinKucuk.Contains(k));
        var olumluSayisi = OlumluKelimeler.Count(k => metinKucuk.Contains(k));

        var etiket = (olumsuzSayisi, olumluSayisi) switch
        {
            var (o, p) when o > p => DuyguTuru.Olumsuz,
            var (o, p) when p > o => DuyguTuru.Olumlu,
            _ => DuyguTuru.Notr
        };

        return Task.FromResult(new DuyguAnalizSonucu
        {
            DuyguEtiketi = etiket,
            GuvenSkoru = 0.6,
            KisaYorum = $"(sahte analiz) Metinde {olumsuzSayisi} olumsuz, {olumluSayisi} olumlu anahtar kelime tespit edildi."
        });
    }

    public Task<string> HaftalikOzetOlustur(string danisanAdi, IEnumerable<GunlukKaydi> kayitlar)
    {
        var sayi = kayitlar.Count();
        return Task.FromResult(
            $"(sahte özet) {danisanAdi} bu hafta {sayi} kayıt bıraktı. " +
            "Gerçek uygulamada bu özet Gemini API tarafından, kayıtların içeriğine göre üretilecek.");
    }
}
