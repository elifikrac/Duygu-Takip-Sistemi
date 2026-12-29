using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// "☰" menüsünden açılan, psikoloğun tüm danışanlarındaki en son paylaşımları
/// (günlük kayıtları) tek bir listede özetleyen ekran. Yalnızca
/// Kullanici.PaylasimlaraErisebilirMi() true dönenler (Psikolog) buraya ulaşabilir —
/// ProfilForm'daki buton zaten Asistan için gizli.
/// </summary>
public class PaylasimOzetForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly int _psikologId;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly GridControl _grid = new();
    private readonly GridView _gridView = new();

    // NOT: Metin burada artık KISALTILMIYOR — tam hali satırda tutulur; dar grid
    // sütununda kırpılmış görünebilir, tamamını okumak için kullanıcı soldaki "Aç"
    // butonuna tıklar (bkz. AcButonuTiklandi / Tema.AcButonuSutunuEkle).
    private sealed record PaylasimSatiri(DateTime Tarih, string Danisan, string Ozet);

    public PaylasimOzetForm(
        Kullanici girisYapan,
        int psikologId,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi)
    {
        _girisYapan = girisYapan;
        _psikologId = psikologId;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;

        KontrolleriOlustur();
        ListeyiYenile();
    }

    private void KontrolleriOlustur()
    {
        Text = "Danışan Paylaşımları";
        Width = 700;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;
        Tema.FormuUygula(this);

        _grid.Location = new Point(20, 20);
        _grid.Width = 640;
        _grid.Height = 350;
        _grid.MainView = _gridView;
        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
        _gridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
        _gridView.OptionsSelection.MultiSelect = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsView.ColumnAutoWidth = true;
        Tema.GridTemasiUygula(_gridView);

        var danisanlarimButonu = new SimpleButton
        {
            Text = "Danışanlarım",
            Location = new Point(20, 390),
            Width = 150,
            Height = 32
        };
        Tema.BirincilButon(danisanlarimButonu);
        danisanlarimButonu.Click += (_, _) =>
        {
            var liste = new DanisanListesiForm(_girisYapan, _psikologId, _danisanService, _gunlukKaydiService, _raporServisi);
            liste.FormClosed += (_, _) => ListeyiYenile();
            liste.ShowDialog(this);
        };

        Controls.Add(_grid);
        Controls.Add(danisanlarimButonu);
    }

    private void ListeyiYenile()
    {
        var danisanlar = _danisanService.PsikologunDanisanlari(_psikologId).ToList();
        var danisanAdlari = danisanlar.ToDictionary(d => d.Id, d => d.AdSoyad);
        var danisanIdleri = danisanlar.Select(d => d.Id);

        var satirlar = _gunlukKaydiService.DanisanIdListesineGoreKayitlar(danisanIdleri)
            .Take(20)
            .Select(k => new PaylasimSatiri(
                k.Tarih,
                danisanAdlari.TryGetValue(k.DanisanId, out var ad) ? ad : $"(silinmiş danışan, Id: {k.DanisanId})",
                k.Metin))
            .ToList();

        _grid.DataSource = satirlar;

        // NOT: Sütun başlıkları varsayılan olarak alan adlarından, Türkçe karakter/boşluk
        // içermeden üretiliyor; burada doğru Türkçe metinle gösterilmesi için düzeltiliyor.
        if (_gridView.Columns[nameof(PaylasimSatiri.Danisan)] is { } danisanSutunu)
        {
            danisanSutunu.Caption = "Danışan";
        }
        if (_gridView.Columns[nameof(PaylasimSatiri.Ozet)] is { } ozetSutunu)
        {
            ozetSutunu.Caption = "Özet";
        }

        Tema.AcButonuSutunuEkle(_gridView, AcButonuTiklandi);
    }

    /// <summary>
    /// Kullanıcı isteği — "paylaşımlara ... çift tıklayınca açılma özelliğini tüm
    /// profillere entegre et ... solda tamamını açmak için bir buton olsun": Grid
    /// hücresinde kırpılmış görünen paylaşım metninin tamamını ayrı bir pencerede gösterir.
    /// </summary>
    private void AcButonuTiklandi(int satirIndeksi)
    {
        if (_gridView.GetRow(satirIndeksi) is not PaylasimSatiri satir)
        {
            return;
        }

        var icerik = $"Danışan: {satir.Danisan}\r\nTarih: {satir.Tarih:dd.MM.yyyy HH:mm}\r\n\r\n{satir.Ozet}";
        Tema.TamMetniGoster("Paylaşım Detayı", icerik, this);
    }
}
