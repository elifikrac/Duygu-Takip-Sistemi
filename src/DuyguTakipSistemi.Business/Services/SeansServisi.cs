using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Danışan ile psikolog arasındaki seans (randevu) kayıtlarını yönetir. Basit bir
/// liste/ekleme/silme akışıdır (föydeki "Seans ekranı" opsiyonel/bonus maddesi).
/// </summary>
public class SeansServisi
{
    private readonly IRepository<Seans> _seansRepo;

    public SeansServisi(IRepository<Seans> seansRepo)
    {
        _seansRepo = seansRepo;
    }

    public Seans SeansEkle(int danisanId, int psikologId, DateTime tarih, SeansDurumu durum, string? notlar)
    {
        var seans = new Seans
        {
            DanisanId = danisanId,
            PsikologId = psikologId,
            Tarih = tarih,
            Durum = durum,
            Notlar = notlar
        };

        _seansRepo.Ekle(seans);
        _seansRepo.KaydetDegisiklikleri();
        return seans;
    }

    /// <summary>
    /// Bir psikoloğa (ya da ona bağlı stajyerlerin görüntülediği) ait tüm seansları,
    /// en yeni tarih önde olacak şekilde döner. Danışan adı gibi gösterim bilgisi,
    /// burada değil UI katmanında (DanisanService.PsikologunDanisanlari ile) eşlenir —
    /// Repository.Bul navigasyon özelliklerini (Seans.Danisan) doldurmadığı için.
    /// </summary>
    public IEnumerable<Seans> PsikologunSeanslari(int psikologId)
    {
        return _seansRepo.Bul(s => s.PsikologId == psikologId)
            .OrderByDescending(s => s.Tarih);
    }

    /// <summary>
    /// Bir seansı siler. Diğer silme işlemleriyle aynı yetki kuralı geçerlidir:
    /// Kullanici.DanisanSilebilirMi() ile, stajyerler silemez.
    /// </summary>
    public void SeansSil(int seansId, Kullanici islemiYapan)
    {
        if (!islemiYapan.DanisanSilebilirMi())
        {
            throw new InvalidOperationException(
                $"{islemiYapan.RolAdi} rolündeki kullanıcılar seans silemez.");
        }

        var seans = _seansRepo.GetirId(seansId)
            ?? throw new GecersizSeansException($"Id'si {seansId} olan seans bulunamadı.");

        _seansRepo.Sil(seans);
        _seansRepo.KaydetDegisiklikleri();
    }
}
