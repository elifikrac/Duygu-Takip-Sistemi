using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Danışanların psikoloğa gönderdiği mesajları (şimdilik: seans talebi) yönetir.
/// </summary>
public class MesajServisi
{
    private readonly IRepository<Mesaj> _mesajRepo;

    public MesajServisi(IRepository<Mesaj> mesajRepo)
    {
        _mesajRepo = mesajRepo;
    }

    /// <summary>
    /// Danışanın gönderdiği bir seans talebini psikoloğun mesaj kutusuna düşürür.
    /// </summary>
    public Mesaj SeansTalebiGonder(int danisanId, int psikologId, string icerik)
    {
        var mesaj = new Mesaj
        {
            DanisanId = danisanId,
            PsikologId = psikologId,
            Icerik = string.IsNullOrWhiteSpace(icerik) ? "Seans talebi" : icerik
        };

        _mesajRepo.Ekle(mesaj);
        _mesajRepo.KaydetDegisiklikleri();
        return mesaj;
    }

    public IEnumerable<Mesaj> PsikologunMesajlari(int psikologId)
    {
        return _mesajRepo.Bul(m => m.PsikologId == psikologId)
            .OrderByDescending(m => m.GonderilmeTarihi);
    }

    /// <summary>
    /// Verilen psikoloğa ait, GÖRÜNTÜLEYEN ROLE göre henüz okunmamış mesaj/seans talebi
    /// sayısı — ana ekrandaki sağ üst bildirim balonunda gösterilen sayı için kullanılır.
    /// Psikolog ve Stajyer'in okundu durumları bağımsız olduğundan (bkz. Mesaj.cs),
    /// <paramref name="stajyerGoruntuluyor"/> hangi bayrağın (PsikologOkunduMu /
    /// StajyerOkunduMu) sayılacağını belirler.
    /// </summary>
    public int OkunmamisMesajSayisi(int psikologId, bool stajyerGoruntuluyor = false)
    {
        return stajyerGoruntuluyor
            ? _mesajRepo.Bul(m => m.PsikologId == psikologId && !m.StajyerOkunduMu).Count()
            : _mesajRepo.Bul(m => m.PsikologId == psikologId && !m.PsikologOkunduMu).Count();
    }

    /// <summary>
    /// Bir mesajı okundu/okunmadı olarak işaretler — yalnızca <paramref name="stajyerGoruntuluyor"/>
    /// ile belirtilen rolün KENDİ bayrağı değişir; diğer rolün okundu durumu etkilenmez.
    /// </summary>
    public void OkunduIsaretle(int mesajId, bool okundu, bool stajyerGoruntuluyor = false)
    {
        var mesaj = _mesajRepo.GetirId(mesajId)
            ?? throw new GecersizMesajException($"Id'si {mesajId} olan mesaj bulunamadı.");

        if (stajyerGoruntuluyor)
        {
            mesaj.StajyerOkunduMu = okundu;
        }
        else
        {
            mesaj.PsikologOkunduMu = okundu;
        }

        _mesajRepo.Guncelle(mesaj);
        _mesajRepo.KaydetDegisiklikleri();
    }
}
