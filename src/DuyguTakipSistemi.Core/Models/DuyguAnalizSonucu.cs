using DuyguTakipSistemi.Core.Enums;

namespace DuyguTakipSistemi.Core.Models;

/// <summary>
/// IDuyguAnalizServisi.MetniAnalizEt çağrısının sonucunu taşıyan basit bir veri transfer
/// nesnesi (DTO). Bir entity değildir, veritabanında doğrudan karşılığı yoktur.
/// </summary>
public class DuyguAnalizSonucu
{
    public DuyguTuru DuyguEtiketi { get; set; }

    /// <summary>0.0 - 1.0 arası güven skoru.</summary>
    public double GuvenSkoru { get; set; }

    /// <summary>
    /// Psikoloğa yönelik, klinik/gözlemsel kısa yorum (üçüncü şahıs). Yalnızca
    /// Psikolog/Stajyer ekranlarında (ör. DanisanDetayForm) gösterilir — danışanın
    /// kendi ekranında ASLA gösterilmez (bkz. <see cref="KisaOneri"/>).
    /// </summary>
    public string KisaYorum { get; set; } = string.Empty;

    /// <summary>
    /// Doğrudan DANIŞANA yönelik, o anki duyguya özel, sıcak ve destekleyici bir-iki
    /// cümlelik kişisel gelişim/baş etme önerisi (ikinci şahıs, "sen" diliyle).
    /// Kullanıcı isteği — "danışanlar AI analizini görmesin, AI paylaşılan duygulara
    /// yönelik kişisel gelişim önerileri versin": danışan ekranlarında (DanisanAnaForm,
    /// GunlukKayitEkleForm) yalnızca BU alan gösterilir; ham duygu etiketi/güven skoru/
    /// <see cref="KisaYorum"/> danışana hiçbir zaman gösterilmez.
    /// </summary>
    public string KisaOneri { get; set; } = string.Empty;
}
