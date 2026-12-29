using System.Net.Http;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.AI;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Interfaces;
using DuyguTakipSistemi.DataAccess;
using DuyguTakipSistemi.UI.Ayarlar;
using DuyguTakipSistemi.UI.Forms;
using Microsoft.EntityFrameworkCore;

namespace DuyguTakipSistemi.UI;

/// <summary>
/// Uygulamanın "bileşim kökü" (composition root). Burada:
///   1) Ayarlar (appsettings.json) okunur,
///   2) EF Core DbContext + SQLite bağlantısı kurulur ve veritabanı hazırlanır,
///   3) Repository'ler, servisler ve Gemini AI servisi (HttpClient ile) oluşturulur,
///   4) Bu bağımlılıklar, formlara constructor parametresi olarak elle "enjekte" edilir
///      (küçük ölçekli bir masaüstü uygulaması için ayrı bir DI container paketine
///      gerek yok — manuel bağımlılık enjeksiyonu hem OOP açısından hem de raporda
///      anlatım için yeterli ve nettir).
/// </summary>
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // NOT (DevExpress görünüm — Faz 4 "modern tasarım" güncellemesi): Tüm uygulamaya
        // tek bir "skin" (hazır tema) uygulanıyor. WindowsFormsSettings.EnableFormSkins(),
        // sadece DevExpress kontrollerini değil, formların kendisini ve üzerindeki standart
        // WinForms kontrollerini de aynı temayla boyar — tek şart, formların
        // DevExpress.XtraEditors.XtraForm'dan türemesi (bkz. her formun sınıf tanımı).
        // "Office 2019 Colorful" eski/klasik bir ofis programı hissi verdiği için, daha
        // düz/sade ve modern bir SaaS uygulaması görünümü veren "WXI" skin'ine geçildi —
        // bu skin kendi renklerini dayatmadığı için üzerine uyguladığımız pastel
        // yeşil/pembe/krem tema katmanıyla (bkz. Ayarlar/Tema.cs) çok daha uyumlu çalışıyor.
        WindowsFormsSettings.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle("WXI");

        UygulamaAyarlari ayarlar;
        try
        {
            ayarlar = UygulamaAyarlari.Yukle();
        }
        catch (Exception hata)
        {
            MessageBox.Show(hata.Message, "Ayar Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        var secenekler = new DbContextOptionsBuilder<DuyguTakipDbContext>()
            .UseSqlite(ayarlar.BaglantiDizesi)
            .Options;

        using var baglam = new DuyguTakipDbContext(secenekler);
        VeriTabaniBaslatici.HazirlaVeTohumla(baglam);

        IRepository<Danisan> danisanRepo = new Repository<Danisan>(baglam);
        IRepository<GunlukKaydi> kayitRepo = new Repository<GunlukKaydi>(baglam);
        IRepository<HaftalikRapor> raporRepo = new Repository<HaftalikRapor>(baglam);
        IRepository<Seans> seansRepo = new Repository<Seans>(baglam);
        // NOT (Faz 3): Psikolog/Stajyer/Danisan artık aynı "Kullanicilar" tablosuna (TPH)
        // eşlendiği için, KullaniciServisi'nin (giriş + e-posta kontrolü) tek bir soyut
        // taban tür repository'si (IRepository<Kullanici>) yeterli — ayrı ayrı
        // IRepository<Psikolog>/IRepository<Stajyer> gerekmiyor.
        IRepository<Kullanici> kullaniciRepo = new Repository<Kullanici>(baglam);
        IRepository<HatirlatmaNotu> notRepo = new Repository<HatirlatmaNotu>(baglam);
        IRepository<Mesaj> mesajRepo = new Repository<Mesaj>(baglam);

        using var httpClient = new HttpClient();
        var claudeAyarlari = new ClaudeApiAyarlari
        {
            ApiAnahtari = ayarlar.ClaudeApiAnahtari,
            Model = ayarlar.ClaudeModel,
            TemelUrl = ayarlar.ClaudeTemelUrl,
            MaksimumTokenCevap = ayarlar.ClaudeMaksimumTokenCevap
        };
        // NOT: IDuyguAnalizServisi arayüzü sayesinde, Gemini hesabı (free tier) tekrar
        // kullanılabilir hale gelirse burayı şu şekilde değiştirip geri dönebilirsiniz:
        // var geminiAyarlari = new GeminiApiAyarlari { ApiAnahtari = ayarlar.GeminiApiAnahtari, ... };
        // IDuyguAnalizServisi aiServisi = new GeminiDuyguAnalizServisi(httpClient, geminiAyarlari);
        IDuyguAnalizServisi aiServisi = new ClaudeDuyguAnalizServisi(httpClient, claudeAyarlari);

        var kullaniciServisi = new KullaniciServisi(kullaniciRepo);
        var danisanService = new DanisanService(danisanRepo, kullaniciServisi);
        var gunlukKaydiService = new GunlukKaydiService(kayitRepo, aiServisi);
        var raporServisi = new RaporServisi(kayitRepo, raporRepo, aiServisi, danisanService);
        var seansServisi = new SeansServisi(seansRepo);
        var notServisi = new NotServisi(notRepo);
        var mesajServisi = new MesajServisi(mesajRepo);

        using var girisForm = new GirisForm(danisanService, gunlukKaydiService, raporServisi, seansServisi, kullaniciServisi, notServisi, mesajServisi);
        Application.Run(girisForm);
    }
}
