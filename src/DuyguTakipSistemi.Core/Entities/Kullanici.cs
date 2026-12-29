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

    /// <summary>
    /// Bu kullanıcının yeni bir Psikolog (doktor) ya da Stajyer (asistan) hesabı
    /// oluşturmaya yetkisi olup olmadığını belirler. Varsayılan olarak hayır; yalnızca
    /// Psikolog bunu geçersiz kılar (override eder).
    /// </summary>
    public virtual bool KullaniciEkleyebilirMi() => false;

    /// <summary>
    /// Danışanların günlük paylaşımlarını (günlük kayıtlarını) görüntüleme yetkisi.
    /// Varsayılan olarak evet; Asistan (Stajyer) bunu geçersiz kılıp hayır döner.
    /// </summary>
    public virtual bool PaylasimlaraErisebilirMi() => true;

    /// <summary>
    /// Haftalık (AI) raporları görüntüleme yetkisi. Varsayılan olarak evet;
    /// Asistan (Stajyer) bunu geçersiz kılıp hayır döner.
    /// </summary>
    public virtual bool RaporlaraErisebilirMi() => true;

    /// <summary>
    /// Danışanların gönderdiği seans taleplerinin düştüğü mesaj kutusuna erişim yetkisi.
    /// Varsayılan olarak hayır; Danışan bu varsayılanı korur. Psikolog VE Stajyer bunu
    /// geçersiz kılıp evet döner — Stajyer, kendi SorumluPsikologId'si üzerinden sorumlu
    /// olduğu psikoloğun seans taleplerini aynı bildirim balonuyla görür/yanıtlar.
    /// </summary>
    public virtual bool MesajKutusunaErisebilirMi() => false;
}
