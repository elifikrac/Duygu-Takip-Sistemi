namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Takip edilen danışan. Bir psikoloğa bağlıdır; birden çok günlük kaydı ve seansı olabilir.
/// </summary>
public class Danisan
{
    public int Id { get; set; }

    private string _adSoyad = string.Empty;

    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = string.IsNullOrWhiteSpace(value)
            // NOT: paramName (nameof(value)) kasıtlı olarak verilmiyor — ArgumentException'ın
            // paramName'li kurucusu, Message'ın sonuna "(Parameter 'value')" gibi teknik bir
            // ek ekler. Bu mesaj doğrudan ekranda kullanıcıya (psikolog/stajyer) gösterildiği
            // için burada sade/kullanıcı dostu tutuluyor.
            ? throw new ArgumentException("Ad Soyad boş olamaz.")
            : value.Trim();
    }

    public DateTime DogumTarihi { get; set; }

    public string? Telefon { get; set; }

    public string? Email { get; set; }

    public int PsikologId { get; set; }

    public Psikolog? Psikolog { get; set; }

    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    public ICollection<GunlukKaydi> GunlukKayitlari { get; set; } = new List<GunlukKaydi>();

    public ICollection<Seans> Seanslar { get; set; } = new List<Seans>();

    /// <summary>
    /// Saklanmış bir alan değil, DogumTarihi'nden her erişimde hesaplanan türetilmiş bir özellik.
    /// Kapsülleme ile hesaplanmış property kullanımına bir örnek.
    /// </summary>
    public int Yas
    {
        get
        {
            var bugun = DateTime.Today;
            var yas = bugun.Year - DogumTarihi.Year;
            if (DogumTarihi.Date > bugun.AddYears(-yas))
            {
                yas--;
            }
            return yas;
        }
    }
}
