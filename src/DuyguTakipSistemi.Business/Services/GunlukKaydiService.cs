using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Danışanın günlük kayıtlarını (duygu/düşünce paylaşımlarını) yönetir ve her yeni kayıt
/// için yapay zeka servisinden otomatik duygu analizi ister.
/// </summary>
public class GunlukKaydiService
{
    private readonly IRepository<GunlukKaydi> _kayitRepo;
    private readonly IDuyguAnalizServisi _duyguAnalizServisi;

    public GunlukKaydiService(IRepository<GunlukKaydi> kayitRepo, IDuyguAnalizServisi duyguAnalizServisi)
    {
        _kayitRepo = kayitRepo;
        _duyguAnalizServisi = duyguAnalizServisi;
    }

    /// <summary>
    /// Yeni bir kayıt oluşturur ve yapay zeka ile analiz eder. Yapay zeka servisine
    /// (internet kesintisi, API limiti vb. nedenle) ulaşılamazsa, kayıt yine de
    /// kaydedilir — danışanın paylaşımı asla kaybolmaz; analiz daha sonra tekrar denenebilir.
    /// </summary>
    public async Task<GunlukKaydi> KayitEkleVeAnalizEt(int danisanId, string metin, DuyguTuru? danisaninSectigi = null)
    {
        var kayit = new GunlukKaydi
        {
            DanisanId = danisanId,
            Metin = metin,
            DanisaninSectigiDuygu = danisaninSectigi
        };

        try
        {
            var analiz = await _duyguAnalizServisi.MetniAnalizEt(metin);
            kayit.AiDuyguSonucu = analiz.DuyguEtiketi;
            kayit.AiGuvenSkoru = analiz.GuvenSkoru;
            kayit.AiYorumu = analiz.KisaYorum;
            kayit.AiOnerisi = analiz.KisaOneri;
        }
        catch (YapayZekaServisiException)
        {
            // Analiz başarısız olsa bile danışanın paylaşımı kaydedilmeye devam eder.
            // UI katmanı bu durumda kullanıcıya "kayıt alındı, analiz daha sonra tamamlanacak" diyebilir.
        }

        _kayitRepo.Ekle(kayit);
        _kayitRepo.KaydetDegisiklikleri();
        return kayit;
    }

    /// <summary>Analizi daha sonra (ilk denemede başarısız olduysa) tekrar yapmak için.</summary>
    public async Task<GunlukKaydi> AnaliziYenidenDene(int kayitId)
    {
        var kayit = _kayitRepo.GetirId(kayitId)
            ?? throw new GecersizGunlukKaydiException($"Id'si {kayitId} olan kayıt bulunamadı.");

        var analiz = await _duyguAnalizServisi.MetniAnalizEt(kayit.Metin);
        kayit.AiDuyguSonucu = analiz.DuyguEtiketi;
        kayit.AiGuvenSkoru = analiz.GuvenSkoru;
        kayit.AiYorumu = analiz.KisaYorum;
        kayit.AiOnerisi = analiz.KisaOneri;

        _kayitRepo.Guncelle(kayit);
        _kayitRepo.KaydetDegisiklikleri();
        return kayit;
    }

    public IEnumerable<GunlukKaydi> DanisaninKayitlari(int danisanId)
    {
        return _kayitRepo.Bul(k => k.DanisanId == danisanId)
            .OrderByDescending(k => k.Tarih);
    }

    /// <summary>
    /// Birden çok danışanın kayıtlarını tek listede döner (ana ekrandaki "Danışan
    /// Paylaşımları" paneli için) — bir psikoloğun tüm danışanlarının son paylaşımlarını
    /// tek akışta görebilmesi amacıyla kullanılır.
    /// </summary>
    public IEnumerable<GunlukKaydi> DanisanIdListesineGoreKayitlar(IEnumerable<int> danisanIdleri)
    {
        var idSeti = danisanIdleri.ToHashSet();
        return _kayitRepo.Bul(k => idSeti.Contains(k.DanisanId))
            .OrderByDescending(k => k.Tarih);
    }

    /// <summary>
    /// Bir günlük kaydını siler. DanisanService.DanisanSil ile aynı yetki kuralı
    /// uygulanır: Kullanici.DanisanSilebilirMi() çok biçimliliğiyle, stajyerler
    /// günlük kaydı silemez.
    /// </summary>
    public void KayitSil(int kayitId, Kullanici islemiYapan)
    {
        if (!islemiYapan.DanisanSilebilirMi())
        {
            throw new InvalidOperationException(
                $"{islemiYapan.RolAdi} rolündeki kullanıcılar günlük kaydı silemez.");
        }

        var kayit = _kayitRepo.GetirId(kayitId)
            ?? throw new GecersizGunlukKaydiException($"Id'si {kayitId} olan kayıt bulunamadı.");

        _kayitRepo.Sil(kayit);
        _kayitRepo.KaydetDegisiklikleri();
    }
}
