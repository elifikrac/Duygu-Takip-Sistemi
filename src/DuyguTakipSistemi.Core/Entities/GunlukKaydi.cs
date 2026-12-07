using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Danışanın seanslar arasında istediği an bıraktığı metin tabanlı duygu/düşünce kaydı.
/// Hem danışanın kendi seçtiği duygu etiketini hem de yapay zekanın bağımsız analiz
/// sonucunu taşır — ikisinin karşılaştırılması, haftalık raporda ilginç bir veri noktası sunar.
/// </summary>
public class GunlukKaydi
{
    private const int MaksimumMetinUzunlugu = 5000;

    public int Id { get; set; }

    public int DanisanId { get; set; }

    public Danisan? Danisan { get; set; }

    public DateTime Tarih { get; set; } = DateTime.Now;

    private string _metin = string.Empty;

    /// <summary>
    /// Kapsülleme + doğrulama: boş veya aşırı uzun bir metin, nesne seviyesinde
    /// (veritabanına ulaşmadan) GecersizGunlukKaydiException ile reddedilir.
    /// </summary>
    public string Metin
    {
        get => _metin;
        set => _metin = Dogrula(value);
    }

    /// <summary>Danışanın kayıt sırasında kendi seçtiği duygu (opsiyonel).</summary>
    public DuyguTuru? DanisaninSectigiDuygu { get; set; }

    /// <summary>Yapay zekanın metni analiz ederek ürettiği duygu etiketi.</summary>
    public DuyguTuru? AiDuyguSonucu { get; set; }

    /// <summary>Yapay zekanın bu analize ne kadar güvendiği (0.0 - 1.0 arası).</summary>
    public double? AiGuvenSkoru { get; set; }

    /// <summary>Yapay zekanın ürettiği, bir iki cümlelik kısa yorum.</summary>
    public string? AiYorumu { get; set; }

    private static string Dogrula(string deger)
    {
        if (string.IsNullOrWhiteSpace(deger))
        {
            throw new GecersizGunlukKaydiException("Kayıt metni boş olamaz.");
        }

        if (deger.Length > MaksimumMetinUzunlugu)
        {
            throw new GecersizGunlukKaydiException(
                $"Kayıt metni çok uzun (maksimum {MaksimumMetinUzunlugu} karakter, girilen {deger.Length}).");
        }

        return deger.Trim();
    }
}
