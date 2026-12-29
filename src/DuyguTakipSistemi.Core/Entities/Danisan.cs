namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Takip edilen danışan. Bir psikoloğa bağlıdır; birden çok günlük kaydı ve seansı olabilir.
///
/// NOT (Faz 3 — mimari karar): Danışan artık Kullanici'nin üçüncü somut alt sınıfı.
/// Böylece Id/AdSoyad/Email/SifreHash Kullanici'den miras alınır ve danışan da (Psikolog
/// ve Stajyer gibi) kendi e-posta + şifresiyle sisteme giriş yapabilir — aynı "Kullanicilar"
/// tablosuna (TPH) eşlenir. Danışanın, psikoloğun/asistanın gördüğü personel ekranlarına
/// (danışan paylaşımları özeti, haftalık rapor özeti, yeni kullanıcı ekleme, mesaj kutusu)
/// erişimi yoktur; bu yüzden ilgili Kullanici metotlarını aşağıda false olarak geçersiz kılar.
/// </summary>
public class Danisan : Kullanici
{
    public DateTime DogumTarihi { get; set; }

    public string? Telefon { get; set; }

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

    /// <summary>Bir danışan, başka bir danışan kaydını silme yetkisine sahip değildir.</summary>
    public override bool DanisanSilebilirMi() => false;

    public override string RolAdi => "Danışan";

    /// <summary>Danışan, psikoloğun/asistanın gördüğü "tüm danışanların paylaşımları" özet ekranına erişemez.</summary>
    public override bool PaylasimlaraErisebilirMi() => false;

    /// <summary>Danışan, psikoloğun/asistanın gördüğü "tüm danışanların haftalık raporları" özet ekranına erişemez.</summary>
    public override bool RaporlaraErisebilirMi() => false;
}
