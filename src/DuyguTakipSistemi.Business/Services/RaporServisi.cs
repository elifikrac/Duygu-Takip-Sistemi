using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.Core.Interfaces;

namespace DuyguTakipSistemi.Business.Services;

/// <summary>
/// Bir danışanın belirli bir tarih aralığındaki kayıtlarını toplayıp yapay zeka ile
/// özetleterek HaftalikRapor üretir.
/// </summary>
public class RaporServisi
{
    private readonly IRepository<GunlukKaydi> _kayitRepo;
    private readonly IRepository<HaftalikRapor> _raporRepo;
    private readonly IDuyguAnalizServisi _duyguAnalizServisi;
    private readonly DanisanService _danisanService;

    public RaporServisi(
        IRepository<GunlukKaydi> kayitRepo,
        IRepository<HaftalikRapor> raporRepo,
        IDuyguAnalizServisi duyguAnalizServisi,
        DanisanService danisanService)
    {
        _kayitRepo = kayitRepo;
        _raporRepo = raporRepo;
        _duyguAnalizServisi = duyguAnalizServisi;
        _danisanService = danisanService;
    }

    public async Task<HaftalikRapor> HaftalikRaporOlustur(int danisanId, DateTime baslangic, DateTime bitis)
    {
        var danisan = _danisanService.DanisanGetir(danisanId);

        var kayitlar = _kayitRepo
            .Bul(k => k.DanisanId == danisanId && k.Tarih >= baslangic && k.Tarih <= bitis)
            .OrderBy(k => k.Tarih)
            .ToList();

        if (kayitlar.Count == 0)
        {
            throw new GecersizGunlukKaydiException(
                "Seçilen tarih aralığında bu danışana ait hiç kayıt bulunamadı.");
        }

        var analizEdilenler = kayitlar.Where(k => k.AiDuyguSonucu.HasValue).ToList();
        var ortalamaPuan = analizEdilenler.Count > 0
            ? analizEdilenler.Average(k => (double)k.AiDuyguSonucu!.Value)
            : 0;

        var ozet = await _duyguAnalizServisi.HaftalikOzetOlustur(danisan.AdSoyad, kayitlar);

        var rapor = new HaftalikRapor
        {
            DanisanId = danisanId,
            BaslangicTarihi = baslangic,
            BitisTarihi = bitis,
            OzetMetni = ozet,
            OrtalamaDuyguPuani = Math.Round(ortalamaPuan, 2)
        };

        _raporRepo.Ekle(rapor);
        _raporRepo.KaydetDegisiklikleri();
        return rapor;
    }

    public IEnumerable<HaftalikRapor> DanisaninRaporlari(int danisanId)
    {
        return _raporRepo.Bul(r => r.DanisanId == danisanId)
            .OrderByDescending(r => r.OlusturulmaZamani);
    }

    /// <summary>
    /// Birden çok danışanın raporlarını tek listede döner (ana ekrandaki "Haftalık AI
    /// Raporu" paneli için).
    /// </summary>
    public IEnumerable<HaftalikRapor> DanisanIdListesineGoreRaporlar(IEnumerable<int> danisanIdleri)
    {
        var idSeti = danisanIdleri.ToHashSet();
        return _raporRepo.Bul(r => idSeti.Contains(r.DanisanId))
            .OrderByDescending(r => r.OlusturulmaZamani);
    }

    /// <summary>
    /// Bir haftalık raporu siler. Günlük kaydın aksine, haftalık raporun tamamı yapay
    /// zeka tarafından üretildiği için (ayrı bir "danışanın yazdığı metin" kısmı yoktur),
    /// burada "sadece AI kısmını temizleme" değil, raporun tamamını silme vardır. Aynı
    /// yetki kuralı geçerlidir: Kullanici.DanisanSilebilirMi() ile, stajyerler silemez.
    /// </summary>
    public void RaporSil(int raporId, Kullanici islemiYapan)
    {
        if (!islemiYapan.DanisanSilebilirMi())
        {
            throw new InvalidOperationException(
                $"{islemiYapan.RolAdi} rolündeki kullanıcılar haftalık raporu silemez.");
        }

        var rapor = _raporRepo.GetirId(raporId)
            ?? throw new GecersizGunlukKaydiException($"Id'si {raporId} olan rapor bulunamadı.");

        _raporRepo.Sil(rapor);
        _raporRepo.KaydetDegisiklikleri();
    }
}
