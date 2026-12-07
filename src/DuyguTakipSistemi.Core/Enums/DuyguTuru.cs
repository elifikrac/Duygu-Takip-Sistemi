namespace DuyguTakipSistemi.Core.Enums;

/// <summary>
/// Bir günlük kaydının taşıdığı duygu yoğunluğu.
/// Hem danışanın kendi seçtiği etiket hem de yapay zekanın analiz sonucu için kullanılır.
/// Sayısal değerler (1-5), haftalık raporlarda ortalama duygu puanı hesaplamak için bilerek ardışık verildi.
/// </summary>
public enum DuyguTuru
{
    CokOlumsuz = 1,
    Olumsuz = 2,
    Notr = 3,
    Olumlu = 4,
    CokOlumlu = 5
}
