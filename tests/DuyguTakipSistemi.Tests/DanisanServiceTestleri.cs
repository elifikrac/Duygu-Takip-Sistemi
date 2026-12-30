using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.Tests;

/// <summary>
/// DanisanService'in iş kurallarını (yetki kontrolü, kayıt bulunamama durumu) bellek içi
/// sahte bir repository ile, gerçek veritabanına ihtiyaç duymadan doğrulayan testler.
/// Bu, Business katmanının DataAccess'in somut uygulamasından (EF Core/SQLite) tamamen
/// bağımsız olarak test edilebildiğinin kanıtıdır (katmanlı mimarinin faydalarından biri).
/// </summary>
public class DanisanServiceTestleri
{
    private static DanisanService YeniServisOlustur()
    {
        // NOT: Kullanici ve Danisan repository'leri artık aynı PaylasimliKullaniciDeposuDurumu'nu
        // paylaşıyor; bu, gerçek EF Core/SQLite ortamındaki TPH (aynı "Kullanicilar" tablosu)
        // davranışını doğru simüle eder (bkz. PaylasimliKullaniciDeposu.cs).
        var durum = new PaylasimliKullaniciDeposuDurumu();
        var kullaniciRepo = new PaylasimliKullaniciDeposu<Kullanici>(durum);
        var kullaniciServisi = new KullaniciServisi(kullaniciRepo);
        var danisanRepo = new PaylasimliKullaniciDeposu<Danisan>(durum);
        return new DanisanService(danisanRepo, kullaniciServisi);
    }

    [Fact]
    public void Stajyer_DanisanSilmeyeCalisirsa_InvalidOperationException_Firlatilmali()
    {
        var servis = YeniServisOlustur();
        var danisan = servis.DanisanEkle("Test Danışan", new DateTime(1995, 1, 1), null, "test.danisan1@ornek.test", "Danisan123!", psikologId: 1);
        var stajyer = new Stajyer { Id = 2, AdSoyad = "Stajyer Test" };

        var hata = Assert.Throws<InvalidOperationException>(() => servis.DanisanSil(danisan.Id, stajyer));
        Assert.Contains("Stajyer", hata.Message);
    }

    [Fact]
    public void Psikolog_DanisanSilebilmeli()
    {
        var servis = YeniServisOlustur();
        var danisan = servis.DanisanEkle("Test Danışan", new DateTime(1995, 1, 1), null, "test.danisan2@ornek.test", "Danisan123!", psikologId: 1);
        var psikolog = new Psikolog { Id = 1, AdSoyad = "Dr. Test" };

        servis.DanisanSil(danisan.Id, psikolog);

        Assert.Throws<DanisanBulunamadiException>(() => servis.DanisanGetir(danisan.Id));
    }

    [Fact]
    public void OlmayanDanisanAranirsa_DanisanBulunamadiException_Firlatilmali()
    {
        var servis = YeniServisOlustur();

        Assert.Throws<DanisanBulunamadiException>(() => servis.DanisanGetir(999));
    }

    [Fact]
    public void PsikologunDanisanlari_SadeceOPsikologaAitOlanlariGetirmeli()
    {
        var servis = YeniServisOlustur();
        servis.DanisanEkle("Danışan A", new DateTime(1990, 1, 1), null, "danisan.a@ornek.test", "Danisan123!", psikologId: 1);
        servis.DanisanEkle("Danışan B", new DateTime(1991, 1, 1), null, "danisan.b@ornek.test", "Danisan123!", psikologId: 2);
        servis.DanisanEkle("Danışan C", new DateTime(1992, 1, 1), null, "danisan.c@ornek.test", "Danisan123!", psikologId: 1);

        var sonuc = servis.PsikologunDanisanlari(1).ToList();

        Assert.Equal(2, sonuc.Count);
        Assert.All(sonuc, d => Assert.Equal(1, d.PsikologId));
    }

    [Fact]
    public void AyniEpostaylaIkinciDanisanEklenirse_GecersizKullaniciException_Firlatilmali()
    {
        var servis = YeniServisOlustur();
        servis.DanisanEkle("Danışan A", new DateTime(1990, 1, 1), null, "tekrarli@ornek.test", "Danisan123!", psikologId: 1);

        Assert.Throws<GecersizKullaniciException>(() =>
            servis.DanisanEkle("Danışan B", new DateTime(1991, 1, 1), null, "tekrarli@ornek.test", "Danisan123!", psikologId: 1));
    }
}
