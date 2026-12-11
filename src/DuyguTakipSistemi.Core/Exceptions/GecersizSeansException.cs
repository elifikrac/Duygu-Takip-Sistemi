namespace DuyguTakipSistemi.Core.Exceptions;

/// <summary>
/// Bir seans (randevu) işlemi geçerlilik kurallarını karşılamadığında (örn. seçilen
/// danışan bu psikoloğa ait değil, ya da verilen Id'de bir seans bulunamadığında) fırlatılır.
/// </summary>
public class GecersizSeansException : Exception
{
    public GecersizSeansException(string mesaj) : base(mesaj)
    {
    }
}
