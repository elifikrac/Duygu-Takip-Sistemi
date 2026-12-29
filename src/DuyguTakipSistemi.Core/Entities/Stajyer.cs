namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Sınırlı yetkili kullanıcı (Asistan): bir psikoloğa bağlı olarak çalışır. Danışanların
/// günlük paylaşımlarına ve haftalık AI raporlarına erişemez; yalnızca yapılmış ve
/// yapılacak seansları görüntüleyebilir ve yeni seans ekleyebilir — danışan silemez.
/// Kullanici'nin DanisanSilebilirMi/PaylasimlaraErisebilirMi/RaporlaraErisebilirMi
/// metotlarını Psikolog'dan farklı geçersiz kılarak çok biçimliliği (polymorphism)
/// somut iş kurallarına bağlıyor.
/// </summary>
public class Stajyer : Kullanici
{
    public int SorumluPsikologId { get; set; }

    public override bool DanisanSilebilirMi() => false;

    public override string RolAdi => "Stajyer";

    public override bool PaylasimlaraErisebilirMi() => false;

    public override bool RaporlaraErisebilirMi() => false;

    /// <summary>
    /// Kullanıcı isteği üzerine: Stajyer de artık Psikolog ile AYNI mesaj kutusu
    /// özelliğine (AnaForm'un sağ üstündeki "•••" bildirim balonu, okunmamış sayı
    /// rozeti, yeni talepte titreme) sahip — SorumluPsikologId'si üzerinden kendi
    /// sorumlu olduğu psikoloğun seans taleplerini görüp yanıtlayabiliyor.
    /// </summary>
    public override bool MesajKutusunaErisebilirMi() => true;
}
