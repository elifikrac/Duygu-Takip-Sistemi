using DuyguTakipSistemi.Core.Enums;

namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Danışan ile psikolog arasında planlanan/gerçekleşen bir seans randevusu.
/// (Bu entity, veritabanı tasarımının zenginliği ve ileride eklenebilecek
/// randevu takvimi ekranı için hazır bulunduruldu.)
/// </summary>
public class Seans
{
    public int Id { get; set; }

    public int DanisanId { get; set; }

    public Danisan? Danisan { get; set; }

    public int PsikologId { get; set; }

    public DateTime Tarih { get; set; }

    public SeansDurumu Durum { get; set; } = SeansDurumu.Planlandi;

    public string? Notlar { get; set; }
}
