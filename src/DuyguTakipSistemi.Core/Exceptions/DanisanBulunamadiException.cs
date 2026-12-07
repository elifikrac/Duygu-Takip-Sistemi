namespace DuyguTakipSistemi.Core.Exceptions;

/// <summary>
/// Verilen Id'ye sahip bir danışan veritabanında bulunamadığında fırlatılır.
/// Katmanlar arasında (DataAccess -> Business -> UI) anlamlı, Türkçe bir hata mesajı taşır.
/// </summary>
public class DanisanBulunamadiException : Exception
{
    public int DanisanId { get; }

    public DanisanBulunamadiException(int danisanId)
        : base($"Id'si {danisanId} olan danışan bulunamadı.")
    {
        DanisanId = danisanId;
    }
}
