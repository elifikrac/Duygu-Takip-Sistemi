using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Guvenlik;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Şifreli giriş (kimlik doğrulama) ve yeni personel (Psikolog/Stajyer) hesabı
/// oluşturma işlemlerini yürütür.
///
/// NOT (Faz 3): Psikolog, Stajyer ve Danisan, EF Core tarafında aynı "Kullanicilar"
/// tablosuna (TPH) eşlendiği için burada tek bir IRepository&lt;Kullanici&gt; (soyut taban tür)
/// yeterli — artık üç ayrı repository birleştirmeye gerek yok; EF Core, Discriminator
/// sütununa bakarak doğru alt türü otomatik materyalize ediyor.
/// </summary>
public class KullaniciServisi
{
    private readonly IRepository<Kullanici> _kullaniciRepo;

    public KullaniciServisi(IRepository<Kullanici> kullaniciRepo)
    {
        _kullaniciRepo = kullaniciRepo;
    }

    /// <summary>
    /// E-posta + şifre ile giriş dener. Kullanıcı bulunamazsa ya da şifre uyuşmazsa
    /// null döner (ekranda "Hatalı e-posta veya şifre" gibi genel bir mesaj gösterilir —
    /// güvenlik için "e-posta mı yanlış şifre mi yanlış" ayrımı kasıtlı olarak yapılmaz).
    /// Dönen Kullanici, çağıranın tipine (Psikolog/Stajyer/Danisan) bakarak uygun ekranı
    /// açması için çok biçimli olarak kullanılabilir.
    /// </summary>
    public Kullanici? GirisYap(string eposta, string duzMetinSifre)
    {
        var bulunan = _kullaniciRepo
            .Bul(k => string.Equals(k.Email, eposta, StringComparison.OrdinalIgnoreCase))
            .FirstOrDefault();

        if (bulunan is null)
        {
            return null;
        }

        return SifreYardimcisi.SifreDogrula(duzMetinSifre, bulunan.SifreHash) ? bulunan : null;
    }

    public Psikolog PsikologEkle(string adSoyad, string eposta, string duzMetinSifre, string unvan, Kullanici islemiYapan)
    {
        YetkiVeEmailKontrolEt(eposta, islemiYapan);

        var yeni = new Psikolog
        {
            AdSoyad = adSoyad,
            Email = eposta,
            SifreHash = SifreYardimcisi.SifreHashOlustur(duzMetinSifre),
            Unvan = string.IsNullOrWhiteSpace(unvan) ? "Uzman Psikolog" : unvan
        };
        _kullaniciRepo.Ekle(yeni);
        _kullaniciRepo.KaydetDegisiklikleri();
        return yeni;
    }

    public Stajyer StajyerEkle(string adSoyad, string eposta, string duzMetinSifre, int sorumluPsikologId, Kullanici islemiYapan)
    {
        YetkiVeEmailKontrolEt(eposta, islemiYapan);

        var yeni = new Stajyer
        {
            AdSoyad = adSoyad,
            Email = eposta,
            SifreHash = SifreYardimcisi.SifreHashOlustur(duzMetinSifre),
            SorumluPsikologId = sorumluPsikologId
        };
        _kullaniciRepo.Ekle(yeni);
        _kullaniciRepo.KaydetDegisiklikleri();
        return yeni;
    }

    /// <summary>
    /// Verilen e-postanın (Psikolog/Stajyer/Danisan fark etmeksizin) sistemde zaten
    /// kayıtlı olup olmadığını kontrol eder. DanisanService da yeni bir danışan eklerken
    /// (artık danışan da giriş yapabildiği için) bu kontrolü kullanır.
    /// </summary>
    public bool EpostaKullanimdaMi(string eposta)
    {
        return _kullaniciRepo.Bul(k => string.Equals(k.Email, eposta, StringComparison.OrdinalIgnoreCase)).Any();
    }

    private void YetkiVeEmailKontrolEt(string eposta, Kullanici islemiYapan)
    {
        if (!islemiYapan.KullaniciEkleyebilirMi())
        {
            throw new InvalidOperationException(
                $"{islemiYapan.RolAdi} rolündeki kullanıcılar yeni bir asistan/doktor hesabı ekleyemez.");
        }

        if (EpostaKullanimdaMi(eposta))
        {
            throw new GecersizKullaniciException($"'{eposta}' e-postası zaten başka bir kullanıcıya ait.");
        }
    }
}
