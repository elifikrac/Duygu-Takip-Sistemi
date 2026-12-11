using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Guvenlik;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Şifreli giriş (kimlik doğrulama) ve yeni personel (Psikolog/Stajyer) hesabı
/// oluşturma işlemlerini yürütür. Psikolog ve Stajyer, EF Core tarafında aynı
/// "Kullanicilar" tablosuna (TPH) eşlendiği için burada iki ayrı repository
/// kullanılıyor; Kullanici (soyut) üzerinden ortak işlemler (örn. giriş) yapılıyor.
/// </summary>
public class KullaniciServisi
{
    private readonly IRepository<Psikolog> _psikologRepo;
    private readonly IRepository<Stajyer> _stajyerRepo;

    public KullaniciServisi(IRepository<Psikolog> psikologRepo, IRepository<Stajyer> stajyerRepo)
    {
        _psikologRepo = psikologRepo;
        _stajyerRepo = stajyerRepo;
    }

    private IEnumerable<Kullanici> TumKullanicilar()
    {
        return _psikologRepo.Bul(_ => true).Cast<Kullanici>()
            .Concat(_stajyerRepo.Bul(_ => true).Cast<Kullanici>());
    }

    /// <summary>
    /// E-posta + şifre ile giriş dener. Kullanıcı bulunamazsa ya da şifre uyuşmazsa
    /// null döner (ekranda "Hatalı e-posta veya şifre" gibi genel bir mesaj gösterilir —
    /// güvenlik için "e-posta mı yanlış şifre mi yanlış" ayrımı kasıtlı olarak yapılmaz).
    /// </summary>
    public Kullanici? GirisYap(string eposta, string duzMetinSifre)
    {
        var bulunan = TumKullanicilar()
            .FirstOrDefault(k => string.Equals(k.Email, eposta, StringComparison.OrdinalIgnoreCase));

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
        _psikologRepo.Ekle(yeni);
        _psikologRepo.KaydetDegisiklikleri();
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
        _stajyerRepo.Ekle(yeni);
        _stajyerRepo.KaydetDegisiklikleri();
        return yeni;
    }

    private void YetkiVeEmailKontrolEt(string eposta, Kullanici islemiYapan)
    {
        if (!islemiYapan.KullaniciEkleyebilirMi())
        {
            throw new InvalidOperationException(
                $"{islemiYapan.RolAdi} rolündeki kullanıcılar yeni bir asistan/doktor hesabı ekleyemez.");
        }

        if (TumKullanicilar().Any(k => string.Equals(k.Email, eposta, StringComparison.OrdinalIgnoreCase)))
        {
            throw new GecersizKullaniciException($"'{eposta}' e-postası zaten başka bir kullanıcıya ait.");
        }
    }
}
