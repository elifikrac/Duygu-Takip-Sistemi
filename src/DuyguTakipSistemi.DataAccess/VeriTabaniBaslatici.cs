using DuyguTakipSistemi.Core.Entities;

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
            var ornekPsikolog = new Psikolog
            {
                AdSoyad = "Dr. Ayşe Yılmaz",
                Email = "ayse.yilmaz@klinik.test",
                SifreHash = "demo",
                Unvan = "Klinik Psikolog",
                LisansNo = "PSİ-00123"
            };
            baglam.Psikologlar.Add(ornekPsikolog);

            var ornekStajyer = new Stajyer
            {
                AdSoyad = "Elif Stajyer",
                Email = "elif.stajyer@klinik.test",
                SifreHash = "demo"
            };
            baglam.Stajyerler.Add(ornekStajyer);

            baglam.SaveChanges();

            // Stajyer'in sorumlu olduğu psikologu, kayıttan sonra oluşan gerçek Id ile bağla.
            ornekStajyer.SorumluPsikologId = ornekPsikolog.Id;
            baglam.SaveChanges();
        }
    }
}
