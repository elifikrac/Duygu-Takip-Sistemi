using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.KonsolDemo;

/// <summary>
/// IRepository&lt;T&gt;'nin veritabanı gerektirmeyen, bellek içi (in-memory) bir uygulaması.
/// Gerçek projede bu yerine DataAccess katmanındaki EF Core tabanlı Repository&lt;T&gt; kullanılacak;
/// burada yalnızca Business katmanının mantığını hızlıca ve bağımsız şekilde göstermek için var.
/// </summary>
public class BellekIciRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _veriler = new();
    private readonly Func<T, int> _idSecici;
    private int _sonrakiId = 1;
    private readonly Action<T, int> _idAtayici;

    public BellekIciRepository(Func<T, int> idSecici, Action<T, int> idAtayici)
    {
        _idSecici = idSecici;
        _idAtayici = idAtayici;
    }

    public T? GetirId(int id) => _veriler.FirstOrDefault(x => _idSecici(x) == id);

    public IEnumerable<T> TumunuGetir() => _veriler;

    public IEnumerable<T> Bul(Func<T, bool> kosul) => _veriler.Where(kosul);

    public void Ekle(T entity)
    {
        _idAtayici(entity, _sonrakiId++);
        _veriler.Add(entity);
    }

    public void Guncelle(T entity)
    {
        // Bellek içi listede referans zaten aynı nesneyi gösterdiği için ekstra işlem gerekmiyor.
    }

    public void Sil(T entity) => _veriler.Remove(entity);

    public void KaydetDegisiklikleri()
    {
        // EF Core'daki SaveChanges karşılığı; bellek içi listede anında yazıldığı için boş bırakıldı.
    }
}
