namespace DuyguTakipSistemi.Business.AI;

/// <summary>
/// Google Gemini API bağlantı ayarları. Değerler koda GÖMÜLMEZ — appsettings.json'dan
/// okunur. Gemini, Google AI Studio (aistudio.google.com) üzerinden kredi kartı
/// istemeden, ücretsiz bir API anahtarıyla kullanılabildiği için bu projede varsayılan
/// (aktif) yapay zeka sağlayıcısı olarak seçildi (bkz. KURULUM-REHBERI.md).
/// </summary>
public class GeminiApiAyarlari
{
    public string ApiAnahtari { get; set; } = string.Empty;

    /// <summary>
    /// "gemini-flash-latest" Google'ın her zaman o anki güncel, hızlı/ücretsiz Flash
    /// modeline işaret eden takma adıdır (alias). Eğer ileride bu isimle 404 hatası
    /// alırsanız, aistudio.google.com'daki "Get API key" sayfasında gösterilen örnek
    /// koddaki güncel model adını buraya kopyalayın.
    /// </summary>
    public string Model { get; set; } = "gemini-flash-latest";

    public string TemelUrl { get; set; } = "https://generativelanguage.googleapis.com/v1beta/models";

    public int MaksimumTokenCevap { get; set; } = 400;
}
