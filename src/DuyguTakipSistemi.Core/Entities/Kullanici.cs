namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Sisteme giriş yapabilen herkesin ortak temelini tanımlayan soyut sınıf.
/// Doğrudan örneği oluşturulamaz; somut davranış, Psikolog ve Stajyer gibi
/// alt sınıflarda tanımlanır (kalıtım + çok biçimlilik burada gösteriliyor).
/// </summary>
public abstract class Kullanici
{
    public int Id { get; set; }

    private string _adSoyad = string.Empty;

    /// <summary>
    /// Kapsülleme örneği: property'nin set edicisi, boş/geçersiz bir ad-soyad
    /// atanmasını daha nesne oluşturulurken engeller.
    /// </summary>
    public string AdSoyad
    {
        get => _adSoyad;
        set => _adSoyad = string.IsNullOrWhiteSpace(value)
            // NOT: paramName (nameof(value)) kasıtlı olarak verilmiyor — bu mesaj doğrudan
            // ekranda kullanıcıya gösterildiği için sade/kullanıcı dostu tutuluyor.
            ? throw new ArgumentException("Ad soyad boş olamaz.")
            : value.Trim();
    }

    public string Email { get; set; } = string.Empty;

    /// <summary>
    /// Düz metin şifre asla burada tutulmaz; yalnızca hash değeri saklanır.
    /// </summary>
    public string SifreHash { get; set; } = string.Empty;

    /// <summary>
    /// Bu kullanıcının bir danışan kaydını silmeye yetkisi olup olmadığını belirler.
    /// Her alt sınıf kendi kuralını uygular (örn. stajyerler silemez).
    /// </summary>
    public abstract bool DanisanSilebilirMi();

    /// <summary>
    /// Arayüzde ("Giriş yapan: ...") gösterilecek rol adı. Alt sınıfa göre değişir.
    /// </summary>
    public abstract string RolAdi { get; }
}
