using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Guvenlik;

namespace DuyguTakipSistemi.DataAccess;

/// <summary>
/// Uygulama ilk açıldığında veritabanı dosyasını (yoksa) oluşturur ve içinde hiç
/// kullanıcı yoksa, giriş ekranında seçilebilecek örnek bir Psikolog ve Stajyer ekler.
/// Böylece öğrenci uygulamayı ilk kez çalıştırdığında boş bir ekranla karşılaşmaz.
/// </summary>
public static class VeriTabaniBaslatici
{
    public static void HazirlaVeTohumla(DuyguTakipDbContext baglam)
    {
        // EF Core migration'ları yerine basitlik için EnsureCreated kullanıyoruz:
        // bu, modele göre veritabanı dosyasını (yoksa) sıfırdan oluşturur.
        // Not: Migration'lar (Add-Migration / Update-Database) kullanmak isterseniz
        // KURULUM-REHBERI.md'deki "İleri Seviye" notuna bakın.
        baglam.Database.EnsureCreated();

        if (!baglam.Psikologlar.Any())
        {
            // NOT (şifreli giriş): Demo hesapların şifreleri düz metin olarak hiçbir yerde
            // tutulmuyor — SifreYardimcisi ile salt + SHA-256 hash'lenip öyle saklanıyor.
            // Demo giriş bilgileri: ayse.yilmaz@klinik.test / Psikolog123! ve
            // elif.kaya@klinik.test / Asistan123!
            var ornekPsikolog = new Psikolog
            {
                AdSoyad = "Dr. Ayşe Yılmaz",
                Email = "ayse.yilmaz@klinik.test",
                SifreHash = SifreYardimcisi.SifreHashOlustur("Psikolog123!"),
                Unvan = "Klinik Psikolog",
                LisansNo = "PSİ-00123"
            };
            baglam.Psikologlar.Add(ornekPsikolog);

            var ornekStajyer = new Stajyer
            {
                AdSoyad = "Elif Kaya",
                Email = "elif.kaya@klinik.test",
                SifreHash = SifreYardimcisi.SifreHashOlustur("Asistan123!")
            };
            baglam.Stajyerler.Add(ornekStajyer);

            baglam.SaveChanges();

            // Stajyer'in sorumlu olduğu psikologu, kayıttan sonra oluşan gerçek Id ile bağla.
            ornekStajyer.SorumluPsikologId = ornekPsikolog.Id;
            baglam.SaveChanges();
        }
    }
}
