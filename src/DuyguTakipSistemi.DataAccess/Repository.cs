using DuyguTakipSistemi.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DuyguTakipSistemi.DataAccess;

/// <summary>
/// IRepository&lt;T&gt;'nin EF Core / SQLite üzerinden çalışan somut uygulaması.
/// Generic yazıldığı için tek bir sınıf, Danisan, GunlukKaydi, HaftalikRapor ve Seans
/// için ayrı ayrı tekrar yazılmaya gerek kalmadan kullanılabiliyor.
/// </summary>
public class Repository<T> : IRepository<T> where T : class
{
    private readonly DuyguTakipDbContext _baglam;
    private readonly DbSet<T> _dbSet;

    public Repository(DuyguTakipDbContext baglam)
    {
        _baglam = baglam;
        _dbSet = baglam.Set<T>();
    }

    public T? GetirId(int id) => _dbSet.Find(id);

    public IEnumerable<T> TumunuGetir() => _dbSet.ToList();

    // Not: IRepository<T>.Bul bilerek Func<T,bool> alıyor (Expression<Func<T,bool>> değil) —
    // bu, çağıran kodu basit tutar ama burada filtreleme SQL'e çevrilmeden, tüm tablo belleğe
    // çekildikten sonra yapılır. Bu projenin veri boyutu için sorun değil; büyük veri setlerinde
    // Expression<Func<T,bool>> kullanmak daha performanslı olurdu (raporda "geliştirilebilir
    // noktalar" bölümünde bahsedilebilir).
    public IEnumerable<T> Bul(Func<T, bool> kosul) => _dbSet.AsEnumerable().Where(kosul).ToList();

    public void Ekle(T entity) => _dbSet.Add(entity);

    public void Guncelle(T entity) => _dbSet.Update(entity);

    public void Sil(T entity) => _dbSet.Remove(entity);

    public void KaydetDegisiklikleri() => _baglam.SaveChanges();
}
