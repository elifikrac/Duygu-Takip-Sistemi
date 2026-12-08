using System;
using System.IO;
using System.Text.Json;

namespace DuyguTakipSistemi.UI.Ayarlar;

/// <summary>
/// appsettings.json dosyasını okuyan basit yardımcı sınıf. Microsoft.Extensions.Configuration
/// paketini eklemeden (ekstra NuGet bağımlılığı çıkarmamak için), System.Text.Json ile
/// elle okuyoruz — küçük bir masaüstü uygulaması için fazlasıyla yeterli.
/// </summary>
public class UygulamaAyarlari
{
    public string BaglantiDizesi { get; init; } = "Data Source=duygu_takip.db";
    public string GeminiApiAnahtari { get; init; } = "";
    public string GeminiModel { get; init; } = "gemini-flash-latest";
    public string GeminiTemelUrl { get; init; } = "https://generativelanguage.googleapis.com/v1beta/models";
    public int GeminiMaksimumTokenCevap { get; init; } = 400;

    public string ClaudeApiAnahtari { get; init; } = "";
    public string ClaudeModel { get; init; } = "claude-haiku-4-5";
    public string ClaudeTemelUrl { get; init; } = "https://api.anthropic.com/v1/messages";
    public int ClaudeMaksimumTokenCevap { get; init; } = 400;

    public static UygulamaAyarlari Yukle(string dosyaYolu = "appsettings.json")
    {
        if (!File.Exists(dosyaYolu))
        {
            throw new FileNotFoundException(
                $"'{dosyaYolu}' bulunamadı. 'appsettings.json.ornek' dosyasını 'appsettings.json' " +
                "olarak kopyalayıp içine kendi (ücretsiz) Gemini API anahtarınızı yazdığınızdan emin olun.");
        }

        using var akis = File.OpenRead(dosyaYolu);
        using var belge = JsonDocument.Parse(akis);
        var kok = belge.RootElement;

        var baglantiDizesi = kok.GetProperty("ConnectionStrings").GetProperty("Varsayilan").GetString() ?? "Data Source=duygu_takip.db";
        var gemini = kok.GetProperty("Gemini");

        // "Claude" bölümü isteğe bağlıdır: appsettings.json'da yoksa (eski/Gemini-only dosyalarda
        // olduğu gibi) varsayılan değerler kullanılır, uygulama çökmez.
        var claudeApiAnahtari = "";
        var claudeModel = "claude-haiku-4-5";
        var claudeTemelUrl = "https://api.anthropic.com/v1/messages";
        var claudeMaksimumTokenCevap = 400;
        if (kok.TryGetProperty("Claude", out var claude))
        {
            claudeApiAnahtari = claude.TryGetProperty("ApiAnahtari", out var ca) ? ca.GetString() ?? "" : "";
            claudeModel = claude.TryGetProperty("Model", out var cm) ? cm.GetString() ?? claudeModel : claudeModel;
            claudeTemelUrl = claude.TryGetProperty("TemelUrl", out var cu) ? cu.GetString() ?? claudeTemelUrl : claudeTemelUrl;
            claudeMaksimumTokenCevap = claude.TryGetProperty("MaksimumTokenCevap", out var ct) ? ct.GetInt32() : claudeMaksimumTokenCevap;
        }

        return new UygulamaAyarlari
        {
            BaglantiDizesi = baglantiDizesi,
            GeminiApiAnahtari = gemini.GetProperty("ApiAnahtari").GetString() ?? "",
            GeminiModel = gemini.TryGetProperty("Model", out var m) ? m.GetString() ?? "gemini-flash-latest" : "gemini-flash-latest",
            GeminiTemelUrl = gemini.TryGetProperty("TemelUrl", out var u) ? u.GetString() ?? "https://generativelanguage.googleapis.com/v1beta/models" : "https://generativelanguage.googleapis.com/v1beta/models",
            GeminiMaksimumTokenCevap = gemini.TryGetProperty("MaksimumTokenCevap", out var t) ? t.GetInt32() : 400,
            ClaudeApiAnahtari = claudeApiAnahtari,
            ClaudeModel = claudeModel,
            ClaudeTemelUrl = claudeTemelUrl,
            ClaudeMaksimumTokenCevap = claudeMaksimumTokenCevap
        };
    }
}
