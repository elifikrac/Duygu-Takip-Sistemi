namespace DuyguTakipSistemi.Core.Exceptions;

/// <summary>Geçersiz bir mesaj işlemi (örn. boş içerik, bulunamayan mesaj Id'si) denendiğinde fırlatılır.</summary>
public class GecersizMesajException : Exception
{
    public GecersizMesajException(string mesaj) : base(mesaj)
    {
    }
}
