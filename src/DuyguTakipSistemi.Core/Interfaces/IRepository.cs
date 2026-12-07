namespace DuyguTakipSistemi.Core.Interfaces;

/// <summary>
/// Herhangi bir varlık (entity) türü için temel veri erişim işlemlerini tanımlayan
/// generic bir arayüz. Business katmanı doğrudan EF Core'a değil bu soyutlamaya bağımlı
/// olur (dependency inversion) — bu sayede DataAccess katmanı değişse bile (örn. başka
/// bir ORM'e geçilse) Business katmanının kodu değişmez.
/// </summary>
/// <typeparam name="T">Varlık sınıfı (Danisan, GunlukKaydi, HaftalikRapor, Seans, ...)</typeparam>
public interface IRepository<T> where T : class
{
    T? GetirId(int id);

    IEnumerable<T> TumunuGetir();

    /// <summary>Verilen koşulu sağlayan kayıtları döndürür (örn. d => d.PsikologId == 3).</summary>
    IEnumerable<T> Bul(Func<T, bool> kosul);

    void Ekle(T entity);

    void Guncelle(T entity);

    void Sil(T entity);

    /// <summary>Bekleyen değişiklikleri veritabanına yazar (EF Core'da SaveChanges).</summary>
    void KaydetDegisiklikleri();
}
