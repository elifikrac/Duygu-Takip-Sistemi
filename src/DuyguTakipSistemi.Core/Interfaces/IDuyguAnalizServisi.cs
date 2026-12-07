using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Models;

namespace DuyguTakipSistemi.Core.Interfaces;

/// <summary>
/// Yapay zeka destekli duygu analizi için soyutlama. Business katmanı bu arayüze bağımlıdır,
/// somut uygulamaya (örn. GeminiDuyguAnalizServisi, ClaudeDuyguAnalizServisi) değil.
/// Bu sayede AI sağlayıcısı değiştirilse bile GunlukKaydiService / RaporServisi kodu etkilenmez.
/// </summary>
public interface IDuyguAnalizServisi
{
    /// <summary>Tek bir günlük kaydının metnini analiz edip duygu etiketi + yorum üretir.</summary>
    Task<DuyguAnalizSonucu> MetniAnalizEt(string metin);

    /// <summary>Bir danışanın belirli dönemdeki kayıtlarından doğal dilde haftalık özet üretir.</summary>
    Task<string> HaftalikOzetOlustur(string danisanAdi, IEnumerable<GunlukKaydi> kayitlar);
}
