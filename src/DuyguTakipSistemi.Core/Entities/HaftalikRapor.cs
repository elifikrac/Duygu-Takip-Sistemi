namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Bir danışanın belirli bir tarih aralığındaki günlük kayıtlarından yapay zeka
/// tarafından üretilen özet rapor. Psikoloğun seans öncesi hızlıca göz atması içindir.
/// </summary>
public class HaftalikRapor
{
    public int Id { get; set; }

    public int DanisanId { get; set; }

    public Danisan? Danisan { get; set; }

    public DateTime BaslangicTarihi { get; set; }

    public DateTime BitisTarihi { get; set; }

    public string OzetMetni { get; set; } = string.Empty;

    /// <summary>İlgili dönemdeki kayıtların AI duygu puanlarının (1-5) ortalaması.</summary>
    public double OrtalamaDuyguPuani { get; set; }

    public DateTime OlusturulmaZamani { get; set; } = DateTime.Now;
}
