namespace DuyguTakipSistemi.Core.Exceptions;

/// <summary>
/// Yapay zeka (Gemini/Claude API) servisine erişilemediğinde veya beklenmeyen bir yanıt alındığında fırlatılır.
/// Business katmanı, alt seviyedeki HttpRequestException / JSON hatalarını yakalayıp bu türden
/// daha anlamlı bir istisnaya çevirir; UI katmanı yalnızca bu tipi yakalamak zorunda kalır.
/// </summary>
public class YapayZekaServisiException : Exception
{
    public YapayZekaServisiException(string mesaj, Exception? icTakiHata = null)
        : base(mesaj, icTakiHata)
    {
    }
}
