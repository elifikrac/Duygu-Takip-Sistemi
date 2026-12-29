using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Guvenlik;
using Microsoft.EntityFrameworkCore;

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

        // NOT (EnsureCreated sınırlaması — "Psikolog ve Stajyer'in okundu durumları
        // bağımsız olsun" isteği üzerine): EnsureCreated() yalnızca veritabanı dosyası
        // HİÇ yoksa şemayı oluşturur; zaten var olan bir dosyanın şemasını güncellemez.
        // Mesaj entity'sine eklenen PsikologOkunduMu/StajyerOkunduMu, daha önce
        // oluşturulmuş bir duygu_takip.db'de bulunmayacağı için EF Core çalışma
        // zamanında "no such column" hatası verirdi. Bu küçük/hafif "migration" adımı,
        // var olan veritabanına eksik sütunları (varsa eski OkunduMu değerini
        // PsikologOkunduMu'ya taşıyarak) veri kaybı olmadan ekler; sütunlar zaten
        // varsa (ör. sıfırdan oluşturulan yeni bir veritabanında) hiçbir şey yapmaz.
        MesajTablosunuGuncelle(baglam);

        // NOT (EnsureCreated sınırlaması — "danışanlar AI analizini görmesin, AI
        // paylaşılan duygulara yönelik kişisel gelişim önerileri versin" isteği
        // üzerine): GunlukKaydi entity'sine eklenen AiOnerisi sütunu da aynı nedenle
        // (EnsureCreated var olan dosyayı güncellemez) var olan duygu_takip.db'de
        // bulunmayacağından, eklenmesi gerekir.
        GunlukKaydiTablosunuGuncelle(baglam);

        if (!baglam.Psikologlar.Any())
        {
            // NOT (şifreli giriş): Demo hesapların şifreleri düz metin olarak hiçbir yerde
            // tutulmuyor — SifreYardimcisi ile salt + SHA-256 hash'lenip öyle saklanıyor.
            // Demo giriş bilgileri: ayseyilmaz@klinik.test / Psikolog123! ,
            // elifkaya@klinik.test / Asistan123! ve zeynepdemir@klinik.test / Danisan123!
            var ornekPsikolog = new Psikolog
            {
                AdSoyad = "Dr. Ayşe Yılmaz",
                Email = "ayseyilmaz@klinik.test",
                SifreHash = SifreYardimcisi.SifreHashOlustur("Psikolog123!"),
                Unvan = "Klinik Psikolog",
                LisansNo = "PSİ-00123"
            };
            baglam.Psikologlar.Add(ornekPsikolog);

            var ornekStajyer = new Stajyer
            {
                AdSoyad = "Elif Kaya",
                Email = "elifkaya@klinik.test",
                SifreHash = SifreYardimcisi.SifreHashOlustur("Asistan123!")
            };
            baglam.Stajyerler.Add(ornekStajyer);

            baglam.SaveChanges();

            // Stajyer'in sorumlu olduğu psikologu, kayıttan sonra oluşan gerçek Id ile bağla.
            ornekStajyer.SorumluPsikologId = ornekPsikolog.Id;

            // Faz 3: örnek bir danışan hesabı — danışan girişini hemen test edebilmek için.
            var ornekDanisan = new Danisan
            {
                AdSoyad = "Zeynep Demir",
                Email = "zeynepdemir@klinik.test",
                SifreHash = SifreYardimcisi.SifreHashOlustur("Danisan123!"),
                DogumTarihi = new DateTime(1996, 6, 15),
                Telefon = "0555 111 22 33",
                PsikologId = ornekPsikolog.Id
            };
            baglam.Danisanlar.Add(ornekDanisan);

            baglam.SaveChanges();
        }
    }

    /// <summary>
    /// Mesajlar tablosuna, Psikolog ve Stajyer'in "okundu" durumlarını birbirinden
    /// bağımsız tutabilmek için gereken PsikologOkunduMu/StajyerOkunduMu sütunlarını,
    /// var olan bir veritabanı dosyasında eksikse ekler. EnsureCreated() yalnızca
    /// veritabanı dosyası hiç yoksa şemayı sıfırdan oluşturduğundan, daha önce
    /// oluşturulmuş bir duygu_takip.db bu sütunlar olmadan kalır; bu yöntem o
    /// eksikliği, var olan veriyi (eski OkunduMu değerini PsikologOkunduMu'ya
    /// kopyalayarak) kaybetmeden giderir ve artık kullanılmayan eski OkunduMu
    /// sütununu kaldırır (aksi halde NOT NULL kısıtlaması yeni eklenen mesajlarda
    /// "no such column"/"NOT NULL constraint failed" hatasına yol açar). Her adım
    /// zaten uygulanmışsa hiçbir şey yapmaz, bu yüzden uygulama her açıldığında
    /// güvenle çağrılabilir.
    /// </summary>
    private static void MesajTablosunuGuncelle(DuyguTakipDbContext baglam)
    {
        var baglanti = baglam.Database.GetDbConnection();
        var zatenAcikMi = baglanti.State == System.Data.ConnectionState.Open;
        if (!zatenAcikMi)
        {
            baglanti.Open();
        }

        try
        {
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "PRAGMA table_info('Mesajlar');";
            using var okuyucu = komut.ExecuteReader();
            var mevcutSutunlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (okuyucu.Read())
            {
                mevcutSutunlar.Add(okuyucu.GetString(1)); // 'name' sütunu
            }
            okuyucu.Close();

            // Tablo henüz hiç yoksa (ör. ileride eklenecek başka bir EnsureCreated
            // öncesi senaryo) ekleyecek bir şey yok — EnsureCreated zaten oluşturur.
            if (mevcutSutunlar.Count == 0)
            {
                return;
            }

            if (!mevcutSutunlar.Contains("PsikologOkunduMu"))
            {
                using (var ekle = baglanti.CreateCommand())
                {
                    ekle.CommandText = "ALTER TABLE Mesajlar ADD COLUMN PsikologOkunduMu INTEGER NOT NULL DEFAULT 0;";
                    ekle.ExecuteNonQuery();
                }

                if (mevcutSutunlar.Contains("OkunduMu"))
                {
                    using var kopyala = baglanti.CreateCommand();
                    kopyala.CommandText = "UPDATE Mesajlar SET PsikologOkunduMu = OkunduMu;";
                    kopyala.ExecuteNonQuery();
                }
            }

            if (!mevcutSutunlar.Contains("StajyerOkunduMu"))
            {
                using var ekle = baglanti.CreateCommand();
                ekle.CommandText = "ALTER TABLE Mesajlar ADD COLUMN StajyerOkunduMu INTEGER NOT NULL DEFAULT 0;";
                ekle.ExecuteNonQuery();
            }

            // NOT (gerçek hata — "DbUpdateException: ... NOT NULL constraint failed:
            // Mesajlar.OkunduMu"): Eski OkunduMu sütunu değeri PsikologOkunduMu'ya
            // kopyalandıktan sonra tabloda BIRAKILMIŞTI. Mesaj.cs artık OkunduMu
            // özelliğini tanımadığından, EF Core'un ürettiği INSERT komutu bu sütuna
            // hiç değer vermiyor — ama sütun hâlâ "NOT NULL" (ve varsayılan değersiz)
            // olduğundan, yeni bir seans talebi eklenirken SQLite bu kısıtlamayı ihlal
            // edip hata fırlatıyordu. Veri artık PsikologOkunduMu'ya güvenle taşındığı
            // için eski sütunu burada tamamen kaldırıyoruz.
            if (mevcutSutunlar.Contains("OkunduMu"))
            {
                using var kaldir = baglanti.CreateCommand();
                kaldir.CommandText = "ALTER TABLE Mesajlar DROP COLUMN OkunduMu;";
                kaldir.ExecuteNonQuery();
            }
        }
        finally
        {
            if (!zatenAcikMi)
            {
                baglanti.Close();
            }
        }
    }

    /// <summary>
    /// GunlukKayitlari tablosuna, danışana özel kişisel gelişim önerisini tutan
    /// AiOnerisi sütununu, var olan bir veritabanı dosyasında eksikse ekler (bkz.
    /// MesajTablosunuGuncelle'deki EnsureCreated sınırlaması notu — aynı sebep burada
    /// da geçerli). Bu sütun NULL'a izin verdiğinden (öneri henüz üretilmemiş olabilir)
    /// MesajTablosunuGuncelle'deki NOT NULL sorunu burada söz konusu değil; eski bir
    /// sütun kaldırılmıyor, yalnızca yeni sütun ekleniyor. Sütun zaten varsa hiçbir
    /// şey yapmaz.
    /// </summary>
    private static void GunlukKaydiTablosunuGuncelle(DuyguTakipDbContext baglam)
    {
        var baglanti = baglam.Database.GetDbConnection();
        var zatenAcikMi = baglanti.State == System.Data.ConnectionState.Open;
        if (!zatenAcikMi)
        {
            baglanti.Open();
        }

        try
        {
            using var komut = baglanti.CreateCommand();
            komut.CommandText = "PRAGMA table_info('GunlukKayitlari');";
            using var okuyucu = komut.ExecuteReader();
            var mevcutSutunlar = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            while (okuyucu.Read())
            {
                mevcutSutunlar.Add(okuyucu.GetString(1)); // 'name' sütunu
            }
            okuyucu.Close();

            if (mevcutSutunlar.Count == 0 || mevcutSutunlar.Contains("AiOnerisi"))
            {
                return;
            }

            using var ekle = baglanti.CreateCommand();
            ekle.CommandText = "ALTER TABLE GunlukKayitlari ADD COLUMN AiOnerisi TEXT NULL;";
            ekle.ExecuteNonQuery();
        }
        finally
        {
            if (!zatenAcikMi)
            {
                baglanti.Close();
            }
        }
    }
}
