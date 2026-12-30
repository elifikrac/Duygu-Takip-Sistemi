using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Tests;

/// <summary>
/// NOT (test hatası düzeltmesi): BellekIciRepository&lt;T&gt;, her T için ayrı bir bellek içi
/// liste tuttuğundan, IRepository&lt;Kullanici&gt; ve IRepository&lt;Danisan&gt;'ı (ya da
/// Psikolog/Stajyer'i) iki ayrı BellekIciRepository ile vermek, gerçek EF Core/SQLite
/// ortamındaki TPH (Table-Per-Hierarchy — Kullanici, Psikolog, Stajyer, Danisan hepsi aynı
/// "Kullanicilar" tablosuna yazılır) davranışını YANLIŞ simüle eder: birine eklenen kayıt
/// diğerinde görünmez. Bu, ör. "aynı e-postayla ikinci danışan eklenemez" kuralını
/// (DanisanService -&gt; KullaniciServisi.EpostaKullanimdaMi) testte hiçbir zaman gerçekten
/// sınamaz. Bu sınıf, birden fazla IRepository&lt;T&gt; örneğinin AYNI alt sınıf listesini
/// (ortak "tablo") paylaşmasını sağlayarak TPH'yi doğru simüle eder.
/// </summary>
public class PaylasimliKullaniciDeposuDurumu
{
    public List<Kullanici> Veriler { get; } = new();
    public int SonrakiId = 1;
}

public class PaylasimliKullaniciDeposu<T> : IRepository<T> where T : Kullanici
{
    private readonly PaylasimliKullaniciDeposuDurumu _durum;

    public PaylasimliKullaniciDeposu(PaylasimliKullaniciDeposuDurumu durum)
    {
        _durum = durum;
    }

    public T? GetirId(int id) => _durum.Veriler.OfType<T>().FirstOrDefault(x => x.Id == id);
    public IEnumerable<T> TumunuGetir() => _durum.Veriler.OfType<T>();
    public IEnumerable<T> Bul(Func<T, bool> kosul) => _durum.Veriler.OfType<T>().Where(kosul);

    public void Ekle(T entity)
    {
        entity.Id = _durum.SonrakiId++;
        _durum.Veriler.Add(entity);
    }

    public void Guncelle(T entity) { }
    public void Sil(T entity) => _durum.Veriler.Remove(entity);
    public void KaydetDegisiklikleri() { }
}
