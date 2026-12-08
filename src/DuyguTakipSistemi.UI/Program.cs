using System.Net.Http;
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

        using var girisForm = new GirisForm(baglam, danisanService, gunlukKaydiService, raporServisi);
        Application.Run(girisForm);
    }
}
