namespace DuyguTakipSistemi.Core.Exceptions;

/// <summary>
/// Bir günlük kaydı (danışanın duygu/düşünce paylaşımı) geçerlilik kurallarını karşılamadığında fırlatılır.
/// Örn: metin boş, çok uzun, veya seçilen tarih aralığında hiç kayıt yok.
/// </summary>
public class GecersizGunlukKaydiException : Exception
{
    public GecersizGunlukKaydiException(string mesaj) : base(mesaj)
    {
    }
}
