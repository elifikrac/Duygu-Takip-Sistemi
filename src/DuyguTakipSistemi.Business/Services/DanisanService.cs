using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Guvenlik;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Danışan kayıtlarına ilişkin iş kurallarını barındırır. UI katmanı veritabanına
/// doğrudan erişmez, her zaman bu servis üzerinden geçer (katmanlı mimari).
///
/// NOT (Faz 3): Danisan artık Kullanici'nin bir alt sınıfı olduğu ve kendi şifresiyle
/// giriş yapabildiği için, yeni bir danışan eklerken de (Psikolog/Stajyer eklemede olduğu
/// gibi) e-posta benzersizliği kontrol edilip şifre hash'lenir — bu yüzden KullaniciServisi
/// buraya enjekte ediliyor.
/// </summary>
public class DanisanService
{
    private readonly IRepository<Danisan> _danisanRepo;
    private readonly KullaniciServisi _kullaniciServisi;

    public DanisanService(IRepository<Danisan> danisanRepo, KullaniciServisi kullaniciServisi)
    {
        _danisanRepo = danisanRepo;
        _kullaniciServisi = kullaniciServisi;
    }

    public Danisan DanisanEkle(string adSoyad, DateTime dogumTarihi, string? telefon, string email, string duzMetinSifre, int psikologId)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Danışanın giriş yapabilmesi için bir e-posta adresi girilmelidir.");
        }

        if (string.IsNullOrWhiteSpace(duzMetinSifre) || duzMetinSifre.Length < 6)
        {
            throw new ArgumentException("Şifre en az 6 karakter olmalıdır.");
        }

        if (_kullaniciServisi.EpostaKullanimdaMi(email))
        {
            throw new GecersizKullaniciException($"'{email}' e-postası zaten başka bir kullanıcıya ait.");
        }

        var danisan = new Danisan
        {
            AdSoyad = adSoyad,
            DogumTarihi = dogumTarihi,
            Telefon = telefon,
            Email = email,
            SifreHash = SifreYardimcisi.SifreHashOlustur(duzMetinSifre),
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
