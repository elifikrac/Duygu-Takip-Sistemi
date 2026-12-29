using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Psikolog/Stajyer'in kendine bıraktığı kişisel hatırlatma notlarını yönetir.
/// Notlar tamamen kişiseldir: bir kullanıcı yalnızca kendi notlarını görür ve silebilir.
/// </summary>
public class NotServisi
{
    private readonly IRepository<HatirlatmaNotu> _notRepo;

    public NotServisi(IRepository<HatirlatmaNotu> notRepo)
    {
        _notRepo = notRepo;
    }

    public HatirlatmaNotu NotEkle(int kullaniciId, string metin)
    {
        var not = new HatirlatmaNotu { KullaniciId = kullaniciId, Metin = metin };
        _notRepo.Ekle(not);
        _notRepo.KaydetDegisiklikleri();
        return not;
    }

    /// <summary>Tamamlanmamış notlar üstte, en yeni en üstte olacak şekilde sıralı döner.</summary>
    public IEnumerable<HatirlatmaNotu> KullanicininNotlari(int kullaniciId)
    {
        return _notRepo.Bul(n => n.KullaniciId == kullaniciId)
            .OrderBy(n => n.TamamlandiMi)
            .ThenByDescending(n => n.OlusturmaTarihi);
    }

    public void TamamlandiIsaretle(int notId, bool tamamlandi)
    {
        var not = _notRepo.GetirId(notId)
            ?? throw new GecersizNotException($"Id'si {notId} olan not bulunamadı.");
        not.TamamlandiMi = tamamlandi;
        _notRepo.Guncelle(not);
        _notRepo.KaydetDegisiklikleri();
    }

    /// <summary>
    /// Bir notu siler. Notlar tamamen kişisel olduğu için, yalnızca notun sahibi
    /// (kullaniciId eşleşiyorsa) silebilir — başka bir kullanıcının notu, UI'da hiç
    /// görünmediği için normal akışta buraya gelmez, ama servis katmanında da
    /// tekrar kontrol edilir (savunmacı programlama).
    /// </summary>
    public void NotSil(int notId, int kullaniciId)
    {
        var not = _notRepo.GetirId(notId)
            ?? throw new GecersizNotException($"Id'si {notId} olan not bulunamadı.");

        if (not.KullaniciId != kullaniciId)
        {
            throw new InvalidOperationException("Başka bir kullanıcının notunu silemezsiniz.");
        }

        _notRepo.Sil(not);
        _notRepo.KaydetDegisiklikleri();
    }
}
