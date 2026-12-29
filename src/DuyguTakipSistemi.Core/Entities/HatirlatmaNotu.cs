namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Bir Psikolog ya da Stajyer'in kendine bıraktığı, başka kimsenin görmediği kısa
/// hatırlatma notu (örn. "Ahmet Can'ın seansı öncesi geçen haftaki raporu tekrar oku").
/// KullaniciId, Kullanici (TPH) tablosundaki satırı işaret eder; ayrı bir gezinme
/// (navigation) özelliği kasıtlı olarak tanımlanmadı — bu tamamen kişisel bir not
/// listesi, başka hiçbir entity ile ilişkilendirilmiyor.
/// </summary>
public class HatirlatmaNotu
{
    public int Id { get; set; }

    public int KullaniciId { get; set; }

    private string _metin = string.Empty;

    public string Metin
    {
        get => _metin;
        set => _metin = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Not metni boş olamaz.")
            : value.Trim();
    }

    public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

    public bool TamamlandiMi { get; set; }
}
