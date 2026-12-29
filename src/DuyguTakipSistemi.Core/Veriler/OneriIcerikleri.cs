namespace DuyguTakipSistemi.Core.Veriler;

/// <summary>Bir öneri kategorisinin başlığı ve sabit (önceden yazılmış) metni.</summary>
public sealed record OneriKategorisi(string Baslik, string Icerik);

/// <summary>
/// Danışanların "Öneriler" menüsünde gördüğü, anksiyete/panik atak/kaygı/depresyon gibi
/// durumlarda uygulayabilecekleri sabit (AI ile üretilmeyen) rahatlama/baş etme içerikleri.
/// Hassas bir konu olduğu için, güvenlik amacıyla içerik elle yazılıp sabitlendi — bkz.
/// kullanıcıya her zaman gösterilen uyarı notu (bu öneriler tedavinin yerini tutmaz).
/// </summary>
public static class OneriIcerikleri
{
    public const string UyariNotu =
        "Bu öneriler profesyonel tedavinin yerini tutmaz. Lütfen psikoloğunuzla görüşmeye devam edin. " +
        "Kendinize veya bir başkasına zarar verme riski hissediyorsanız, lütfen hemen 112'yi arayın ya da " +
        "en yakın sağlık kuruluşuna başvurun.";

    public static readonly IReadOnlyList<OneriKategorisi> Kategoriler = new List<OneriKategorisi>
    {
        new("Anksiyete İçin Nefes Egzersizi",
            "4-7-8 tekniği: Burnundan 4 saniye nefes al, 7 saniye tut, ağzından 7 saniye verirken 8'e kadar " +
            "yavaşça say. Bunu 4 kez tekrarla. Omuzlarını gevşet, çeneni serbest bırak. Nefesini doğal " +
            "hızına dönene kadar birkaç kez daha tekrarlayabilirsin."),

        new("Panik Atak Anında 5-4-3-2-1 Tekniği",
            "Duyularını kullanarak şu ana dön: Görebildiğin 5 şeyi say, dokunabildiğin 4 şeyi fark et, " +
            "duyabildiğin 3 sesi dinle, koklayabildiğin 2 kokuyu ayırt et, tadabildiğin 1 şeyi fark et. " +
            "Bu, zihnini yavaş yavaş şimdiki ana geri getirir. Unutma: panik atak geçicidir, geçecektir."),

        new("Kaygı Anında Zihin Sakinleştirme",
            "Kaygılandığın düşünceyi bir kâğıda yaz. Ardından kendine şunu sor: 'Bu düşünce %100 kesin mi, " +
            "yoksa bir olasılık mı?' Düşünceyi daha dengeli bir cümleyle yeniden yaz (örn. 'Her şey kötü " +
            "gidecek' yerine 'Bazı şeyler zor olabilir ama bununla baş edebilirim'). Kısa bir yürüyüş de " +
            "kaygı enerjisini azaltmaya yardımcı olabilir."),

        new("Depresif Hissettiğinde Küçük Adımlar",
            "Kendinden büyük bir şey beklemek yerine, bugün için tek bir küçük, yapılabilir hedef belirle " +
            "(örn. perdeyi açmak, bir bardak su içmek, kısa bir duş almak). Başardığında bunu kendine " +
            "ifade et, ne kadar küçük olursa olsun. Güneş ışığı görmek ve kısa süreli de olsa hareket " +
            "etmek ruh halini destekleyebilir."),

        new("Progresif Kas Gevşetme",
            "Rahat bir pozisyonda otur ya da uzan. Sırasıyla ayak parmaklarından başlayarak yukarı doğru " +
            "(bacaklar, karın, eller, kollar, omuzlar, yüz) her kas grubunu 5 saniye sık, sonra yavaşça " +
            "gevşet. Her gevşetmede nefesini yavaşça ver. Bu, bedensel gerginliği azaltmaya yardımcı olur."),

        new("Uyku Öncesi Sakinleşme",
            "Yatmadan 30 dakika önce ekranlardan uzaklaş. Odayı karart, ılık bir duş alabilirsin. Yavaş ve " +
            "derin nefes alıp vererek zihnindeki düşünceleri 'şimdi değil, yarın düşüneceğim' diyerek " +
            "ertelemeyi dene. İstersen günü özetleyen birkaç cümle yazmak da zihnini rahatlatabilir."),

        new("Güçlü Duygularla Baş Etme",
            "Duyguyu bastırmak yerine ona bir isim ver ('şu an kaygı hissediyorum' gibi). Duyguların geçici " +
            "olduğunu hatırla. Güvendiğin biriyle konuşmak, kısa bir not yazmak ya da sevdiğin bir müziği " +
            "dinlemek de duygu yoğunluğunu azaltmaya yardımcı olabilir.")
    };
}
