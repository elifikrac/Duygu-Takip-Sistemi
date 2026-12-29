using DuyguTakipSistemi.Core.Enums;

namespace DuyguTakipSistemi.UI.Ayarlar;

/// <summary>
/// Bazı enum'larımızın üye adları C# kimlik adı kısıtları yüzünden teknik/ASCII kalmak
/// zorunda (ör. SeansDurumu.IptalEdildi — boşluk içeremez; Notr — Türkçe "ö" C# kimlik
/// adında sorun çıkarmaz ama okunurluk için ayrıca yazılması tercih edildi). Bu enum
/// değerleri doğrudan ToString() ile ekrana (ComboBox, DevExpress grid sütunu vb.)
/// yazıldığında "Planlandi", "IptalEdildi", "Notr" gibi düzgün olmayan Türkçe metinler
/// görünür. Bu sınıf, enum'u hiç değiştirmeden (veritabanında int olarak saklandığı için
/// üye adlarını değiştirmek riskli/gereksiz), yalnızca ARAYÜZDE gösterilecek doğru
/// Türkçe karşılıkları sağlar.
/// </summary>
public static class EnumGosterim
{
    public static string Metin(SeansDurumu durum) => durum switch
    {
        SeansDurumu.Planlandi => "Planlandı",
        SeansDurumu.Tamamlandi => "Tamamlandı",
        SeansDurumu.IptalEdildi => "İptal Edildi",
        _ => durum.ToString()
    };

    public static string Metin(DuyguTuru duygu) => duygu switch
    {
        DuyguTuru.CokOlumsuz => "Çok Olumsuz",
        DuyguTuru.Olumsuz => "Olumsuz",
        DuyguTuru.Notr => "Nötr",
        DuyguTuru.Olumlu => "Olumlu",
        DuyguTuru.CokOlumlu => "Çok Olumlu",
        _ => duygu.ToString()
    };

    /// <summary>
    /// Bir ComboBox'a SeansDurumu değerlerini, kullanıcıya doğru Türkçe metinle görünecek
    /// ama seçildiğinde yine ilgili SeansDurumu değerine dönülebilecek şekilde eklemek için.
    /// </summary>
    public readonly record struct DurumSecenegi(SeansDurumu Deger, string Metin)
    {
        public override string ToString() => Metin;
    }

    /// <summary>DuyguTuru için DurumSecenegi'nin karşılığı.</summary>
    public readonly record struct DuyguSecenegi(DuyguTuru Deger, string Metin)
    {
        public override string ToString() => Metin;
    }

    public static IEnumerable<DurumSecenegi> DurumSecenekleri() =>
        Enum.GetValues<SeansDurumu>().Select(d => new DurumSecenegi(d, Metin(d)));

    public static IEnumerable<DuyguSecenegi> DuyguSecenekleri() =>
        Enum.GetValues<DuyguTuru>().Select(d => new DuyguSecenegi(d, Metin(d)));
}
