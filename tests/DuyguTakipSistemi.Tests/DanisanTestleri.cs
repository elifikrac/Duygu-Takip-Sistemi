using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.Tests;

/// <summary>
/// Core katmanındaki Danisan varlığının kapsülleme (encapsulation) ve hesaplanmış
/// property (Yas) davranışlarını doğrulayan testler — hiçbir dış bağımlılık (veritabanı,
/// AI servisi) olmadan, doğrudan nesne üzerinde çalışır.
/// </summary>
public class DanisanTestleri
{
    [Fact]
    public void BosAdSoyadGirilirse_ArgumentException_Firlatilmali()
    {
        var danisan = new Danisan();

        Assert.Throws<ArgumentException>(() => danisan.AdSoyad = "   ");
    }

    [Fact]
    public void GecerliAdSoyad_BastaSondakiBosluklarTemizlenerekAtanmali()
    {
        var danisan = new Danisan { AdSoyad = "  Elif Yılmaz  " };

        Assert.Equal("Elif Yılmaz", danisan.AdSoyad);
    }

    [Fact]
    public void Yas_DogumTarihindenDogruHesaplanmali()
    {
        var yirmiYilOnce = DateTime.Today.AddYears(-20);
        var danisan = new Danisan { AdSoyad = "Test Kullanıcı", DogumTarihi = yirmiYilOnce };

        Assert.Equal(20, danisan.Yas);
    }
}

/// <summary>GunlukKaydi'nin metin doğrulama (validation) davranışını doğrulayan testler.</summary>
public class GunlukKaydiTestleri
{
    [Fact]
    public void BosMetinleKayitOlusturulamaz()
    {
        var kayit = new GunlukKaydi();

        Assert.Throws<GecersizGunlukKaydiException>(() => kayit.Metin = "");
    }

    [Fact]
    public void CokUzunMetinleKayitOlusturulamaz()
    {
        var kayit = new GunlukKaydi();
        var cokUzunMetin = new string('a', 5001);

        Assert.Throws<GecersizGunlukKaydiException>(() => kayit.Metin = cokUzunMetin);
    }

    [Fact]
    public void GecerliMetinKabulEdilmeli()
    {
        var kayit = new GunlukKaydi();

        kayit.Metin = "Bugün kendimi iyi hissediyorum.";

        Assert.Equal("Bugün kendimi iyi hissediyorum.", kayit.Metin);
    }
}

/// <summary>
/// Kullanici hiyerarşisindeki çok biçimliliği (polymorphism) doğrudan sınıf seviyesinde
/// doğrulayan testler — Psikolog/Stajyer'in DanisanSilebilirMi() ve RolAdi davranışları.
/// </summary>
public class KullaniciPolimorfizmTestleri
{
    [Fact]
    public void Psikolog_DanisanSilebilmeli()
    {
        var psikolog = new Psikolog { AdSoyad = "Dr. Test" };

        Assert.True(psikolog.DanisanSilebilirMi());
        Assert.Equal("Psikolog", psikolog.RolAdi);
    }

    [Fact]
    public void Stajyer_DanisanSilemez()
    {
        var stajyer = new Stajyer { AdSoyad = "Stajyer Test" };

        Assert.False(stajyer.DanisanSilebilirMi());
        Assert.Equal("Stajyer", stajyer.RolAdi);
    }

    /// <summary>
    /// Faz 3: Danisan artık Kullanici'nin üçüncü alt sınıfı — kendi RolAdi'na sahip ve
    /// personel ekranlarına (paylaşım/rapor özeti, mesaj kutusu) erişemiyor.
    /// </summary>
    [Fact]
    public void Danisan_PersonelEkranlarinaErisemez()
    {
        var danisan = new Danisan { AdSoyad = "Danışan Test" };

        Assert.Equal("Danışan", danisan.RolAdi);
        Assert.False(danisan.DanisanSilebilirMi());
        Assert.False(danisan.PaylasimlaraErisebilirMi());
        Assert.False(danisan.RaporlaraErisebilirMi());
        Assert.False(danisan.MesajKutusunaErisebilirMi());
    }
}
