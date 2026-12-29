namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Bir danışanın psikoloğuna gönderdiği mesaj (şimdilik tek kullanım alanı: seans talebi).
/// Danışan -&gt; Psikolog tek yönlü, basit bir "mesaj kutusu" akışı sağlar.
/// </summary>
public class Mesaj
{
    public int Id { get; set; }

    public int DanisanId { get; set; }

    public Danisan? Danisan { get; set; }

    public int PsikologId { get; set; }

    private string _icerik = string.Empty;

    /// <summary>Kapsülleme: boş bir mesaj içeriği daha nesne seviyesinde reddedilir.</summary>
    public string Icerik
    {
        get => _icerik;
        set => _icerik = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Mesaj içeriği boş olamaz.")
            : value.Trim();
    }

    public DateTime GonderilmeTarihi { get; set; } = DateTime.Now;

    /// <summary>
    /// Psikoloğun bu mesajı görüp okuduğunu (ya da seans talebini işleme aldığını)
    /// gösterir.
    ///
    /// NOT (kullanıcı isteği — "biri okuyunca diğerinde de okundu olarak görünmesin"):
    /// Psikolog ve Stajyer aynı mesaj kutusunu paylaşır (bkz. MesajKutusunaErisebilirMi),
    /// ama "okundu" durumları birbirinden TAMAMEN bağımsız olmalı. Bu yüzden tek bir
    /// paylaşılan bayrak yerine her rol için AYRI bir bayrak tutuluyor — bu alan yalnızca
    /// Psikolog'un kendi görünümü için, <see cref="StajyerOkunduMu"/> ise Stajyer'in
    /// kendi görünümü için.
    /// </summary>
    public bool PsikologOkunduMu { get; set; }

    /// <summary>Stajyer'in bu mesajı görüp okuduğunu gösterir — <see cref="PsikologOkunduMu"/>'dan bağımsız.</summary>
    public bool StajyerOkunduMu { get; set; }
}
