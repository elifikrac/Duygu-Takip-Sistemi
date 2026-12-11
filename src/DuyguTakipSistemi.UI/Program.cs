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

        // NOT (DevExpress görünüm): Tüm uygulamaya tek bir "skin" (hazır tema)
        // uygulanıyor. WindowsFormsSettings.EnableFormSkins(), sadece DevExpress
        // kontrollerini değil, formların kendisini ve üzerindeki standart WinForms
        // kontrollerini (Button, Label, DataGridView, TextBox vb.) de aynı temayla
        // boyar — tek şart, formların DevExpress.XtraEditors.XtraForm'dan türemesi
        // (bkz. her formun sınıf tanımı). Başka bir skin denemek istenirse, aşağıdaki
        // isim DevExpress'in hazır skin adlarından biriyle (örn. "WXI", "Basic",
        // "The Bezier", "Office 2016 Colorful") değiştirilebilir.
        WindowsFormsSettings.EnableFormSkins();
        UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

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
        IRepository<Psikolog> psikologRepo = new Repository<Psikolog>(baglam);
        IRepository<Stajyer> stajyerRepo = new Repository<Stajyer>(baglam);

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

        var danisanService = new DanisanService(danisanRepo);
        var gunlukKaydiService = new GunlukKaydiService(kayitRepo, aiServisi);
        var raporServisi = new RaporServisi(kayitRepo, raporRepo, aiServisi, danisanService);
        var seansServisi = new SeansServisi(seansRepo);
        var kullaniciServisi = new KullaniciServisi(psikologRepo, stajyerRepo);

        using var girisForm = new GirisForm(danisanService, gunlukKaydiService, raporServisi, seansServisi, kullaniciServisi);
        Application.Run(girisForm);
    }
}
