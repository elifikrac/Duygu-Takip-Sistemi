using DuyguTakipSistemi.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace DuyguTakipSistemi.DataAccess;

/// <summary>
/// Uygulamanın EF Core veritabanı bağlamı. SQLite üzerinde, dosya tabanlı tek bir
/// veritabanı dosyası (duygu_takip.db) kullanır — ayrı bir sunucu kurulumu gerekmez.
/// </summary>
public class DuyguTakipDbContext : DbContext
{
    public DbSet<Psikolog> Psikologlar => Set<Psikolog>();
    public DbSet<Stajyer> Stajyerler => Set<Stajyer>();

    // Giriş ekranında, somut alt türü (Psikolog/Stajyer) önemsemeden tüm kullanıcıları
    // tek bir listede göstermek için: TPH (Table-Per-Hierarchy) sayesinde, soyut taban
    // tür üzerinden sorgulamak da (Set<Kullanici>()) mümkündür — EF Core bunu otomatik
    // olarak "Kullanicilar" tablosundaki Discriminator sütununa göre doğru alt türe çevirir.
    public DbSet<Kullanici> Kullanicilar => Set<Kullanici>();
    public DbSet<Danisan> Danisanlar => Set<Danisan>();
    public DbSet<GunlukKaydi> GunlukKayitlari => Set<GunlukKaydi>();
    public DbSet<HaftalikRapor> HaftalikRaporlar => Set<HaftalikRapor>();
    public DbSet<Seans> Seanslar => Set<Seans>();
    public DbSet<HatirlatmaNotu> HatirlatmaNotlari => Set<HatirlatmaNotu>();
    public DbSet<Mesaj> Mesajlar => Set<Mesaj>();

    public DuyguTakipDbContext(DbContextOptions<DuyguTakipDbContext> secenekler) : base(secenekler)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Kullanici (abstract) -> Psikolog / Stajyer / Danisan : Table-Per-Hierarchy (TPH).
        // Tek bir "Kullanicilar" tablosunda, bir "Discriminator" sütunuyla üç alt tür ayırt
        // edilir (Faz 3: Danisan de artık Kullanici'nin bir alt sınıfı — kendi e-posta +
        // şifresiyle giriş yapabiliyor).
        modelBuilder.Entity<Psikolog>().ToTable("Kullanicilar");
        modelBuilder.Entity<Stajyer>().ToTable("Kullanicilar");
        modelBuilder.Entity<Danisan>().ToTable("Kullanicilar");

        modelBuilder.Entity<Danisan>()
            .HasOne(d => d.Psikolog)
            .WithMany(p => p.Danisanlar)
            .HasForeignKey(d => d.PsikologId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Mesaj>()
            .HasOne(m => m.Danisan)
            .WithMany()
            .HasForeignKey(m => m.DanisanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<GunlukKaydi>()
            .HasOne(k => k.Danisan)
            .WithMany(d => d.GunlukKayitlari)
            .HasForeignKey(k => k.DanisanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<HaftalikRapor>()
            .HasOne(r => r.Danisan)
            .WithMany()
            .HasForeignKey(r => r.DanisanId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Seans>()
            .HasOne(s => s.Danisan)
            .WithMany(d => d.Seanslar)
            .HasForeignKey(s => s.DanisanId)
            .OnDelete(DeleteBehavior.Cascade);

        // Enum'lar veritabanında okunabilir metin olarak saklansın (sayı yerine), hem
        // hata ayıklamayı kolaylaştırır hem de raporda "veritabanı tasarımı" anlatımını güçlendirir.
        modelBuilder.Entity<GunlukKaydi>()
            .Property(k => k.DanisaninSectigiDuygu)
            .HasConversion<string>();

        modelBuilder.Entity<GunlukKaydi>()
            .Property(k => k.AiDuyguSonucu)
            .HasConversion<string>();

        modelBuilder.Entity<Seans>()
            .Property(s => s.Durum)
            .HasConversion<string>();
    }
}
