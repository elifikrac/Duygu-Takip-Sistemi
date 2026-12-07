namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Sınırlı yetkili kullanıcı: bir psikoloğa bağlı olarak çalışır, danışan kayıtlarını
/// görüntüleyip yeni günlük kaydı ekleyebilir ama danışan silemez.
/// Kullanici.DanisanSilebilirMi() için Psikolog'dan farklı bir davranış tanımlayarak
/// çok biçimliliği (polymorphism) somut bir iş kuralına bağlıyor.
/// </summary>
public class Stajyer : Kullanici
{
    public int SorumluPsikologId { get; set; }

    public override bool DanisanSilebilirMi() => false;

    public override string RolAdi => "Stajyer";
}
