namespace DuyguTakipSistemi.Business.AI;

/// <summary>
/// Claude API bağlantı ayarları. Değerler koda GÖMÜLMEZ — appsettings.json'dan veya
/// (geliştirme sırasında) .NET User Secrets'tan okunur. appsettings.json'daki gerçek
/// API anahtarı .gitignore ile GitHub'a yüklenmekten hariç tutulur (bkz. KURULUM-REHBERI.md).
/// </summary>
public class ClaudeApiAyarlari
{
    public string ApiAnahtari { get; set; } = string.Empty;

    /// <summary>En ucuz/hızlı güncel model. Güncel model adları için docs.claude.com kontrol edilebilir.</summary>
    public string Model { get; set; } = "claude-haiku-4-5";

    public string TemelUrl { get; set; } = "https://api.anthropic.com/v1/messages";

    public int MaksimumTokenCevap { get; set; } = 400;
}
