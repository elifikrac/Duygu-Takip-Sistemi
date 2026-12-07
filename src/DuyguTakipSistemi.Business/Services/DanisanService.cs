using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Danışan kayıtlarına ilişkin iş kurallarını barındırır. UI katmanı veritabanına
/// doğrudan erişmez, her zaman bu servis üzerinden geçer (katmanlı mimari).
/// </summary>
public class DanisanService
{
    private readonly IRepository<Danisan> _danisanRepo;

    public DanisanService(IRepository<Danisan> danisanRepo)
    {
        _danisanRepo = danisanRepo;
    }

    public Danisan DanisanEkle(string adSoyad, DateTime dogumTarihi, string? telefon, string? email, int psikologId)
    {
        var danisan = new Danisan
        {
            AdSoyad = adSoyad,
            DogumTarihi = dogumTarihi,
            Telefon = telefon,
            Email = email,
            PsikologId = psikologId
        };

        _danisanRepo.Ekle(danisan);
        _danisanRepo.KaydetDegisiklikleri();
        return danisan;
    }

    public Danisan DanisanGetir(int id)
    {
        return _danisanRepo.GetirId(id) ?? throw new DanisanBulunamadiException(id);
    }

    public IEnumerable<Danisan> PsikologunDanisanlari(int psikologId)
    {
        return _danisanRepo.Bul(d => d.PsikologId == psikologId)
            .OrderBy(d => d.AdSoyad);
    }

    public void DanisanGuncelle(Danisan danisan)
    {
        _danisanRepo.Guncelle(danisan);
        _danisanRepo.KaydetDegisiklikleri();
    }

    /// <summary>
    /// Silme işlemi, yetkisi olmayan bir kullanıcı (örn. Stajyer) tarafından çağrılırsa
    /// engellenir. Kullanici.DanisanSilebilirMi() çok biçimliliğiyle çalışır:
    /// aynı satır, kim çağırırsa çağırsın doğru alt sınıfın kuralını uygular.
    /// </summary>
    public void DanisanSil(int id, Kullanici islemiYapan)
    {
        if (!islemiYapan.DanisanSilebilirMi())
        {
            throw new InvalidOperationException(
                $"{islemiYapan.RolAdi} rolündeki kullanıcılar danışan kaydı silemez.");
        }

        var danisan = DanisanGetir(id);
        _danisanRepo.Sil(danisan);
        _danisanRepo.KaydetDegisiklikleri();
    }
}
