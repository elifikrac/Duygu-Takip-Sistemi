using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Tests;

/// <summary>
/// Testlerde gerçek veritabanına ihtiyaç duymadan IRepository&lt;T&gt;'yi sağlayan,
/// bellek içi sahte uygulama. KonsolDemo projesindeki aynı amaçlı sınıfın test
/// projesi içinde bağımsız bir kopyasıdır (test projelerinin, uygulama akışındaki
/// diğer projelere değil, yalnızca test ettikleri katmana bağımlı olması tercih edilir).
/// </summary>
public class BellekIciRepository<T> : IRepository<T> where T : class
{
    private readonly List<T> _veriler = new();
    private readonly Func<T, int> _idSecici;
    private readonly Action<T, int> _idAtayici;
    private int _sonrakiId = 1;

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

    public void Guncelle(T entity) { }
    public void Sil(T entity) => _veriler.Remove(entity);
    public void KaydetDegisiklikleri() { }
}
