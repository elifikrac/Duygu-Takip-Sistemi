using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Giriş yapan psikolog/stajyere bağlı danışanların listesi. Temel CRUD akışının
/// (listele / ekle / sil / detaya git) toplandığı ekran.
///
/// DevExpress: Liste, DevExpress'in GridControl + GridView kontrolüyle gösteriliyor
/// (Gün 3 — föyde özellikle istenen DevExpress bileşeni budur).
/// </summary>
public class DanisanListesiForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly int _psikologId;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly GridControl _grid = new();
    private readonly GridView _gridView = new();
    private readonly SimpleButton _ekleButonu = new();
    private readonly SimpleButton _silButonu = new();
    private readonly SimpleButton _detayButonu = new();
    private readonly SimpleButton _geriButonu = new();

    private List<Danisan> _mevcutListe = new();

    public DanisanListesiForm(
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

    private sealed record DanisanSatiri(int Id, string AdSoyad, int Yas, string Telefon, string Email, DateTime KayitTarihi);

    private void KontrolleriOlustur()
    {
        Text = "Danışanlarım";
        Width = 760;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;
        Tema.FormuUygula(this);

        _grid.Location = new Point(20, 20);
        _grid.Width = 700;
        _grid.Height = 320;
        _grid.MainView = _gridView;

        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
        _gridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
        _gridView.OptionsSelection.MultiSelect = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsView.ColumnAutoWidth = true;
        Tema.GridTemasiUygula(_gridView);

        _ekleButonu.Text = "Yeni Danışan Ekle";
        _ekleButonu.Location = new Point(20, 360);
        _ekleButonu.Width = 160;
        _ekleButonu.Click += EkleButonu_Click;
        Tema.BirincilButon(_ekleButonu);

        _detayButonu.Text = "Detay / Günlük Kayıtları";
        _detayButonu.Location = new Point(190, 360);
        _detayButonu.Width = 190;
        Tema.DuzButon(_detayButonu);
        _detayButonu.Click += DetayButonu_Click;

        _silButonu.Text = "Seçileni Sil";
        _silButonu.Location = new Point(390, 360);
        _silButonu.Width = 130;
        Tema.IkincilButon(_silButonu);
        _silButonu.Click += SilButonu_Click;
        _silButonu.Enabled = _girisYapan.DanisanSilebilirMi();
        if (!_silButonu.Enabled)
        {
            var toolTip = new ToolTip();
            toolTip.SetToolTip(_silButonu, $"{_girisYapan.RolAdi} rolündeki kullanıcılar danışan silemez.");
        }

        _geriButonu.Text = "Geri";
        _geriButonu.Location = new Point(560, 360);
        _geriButonu.Width = 100;
        Tema.DuzButon(_geriButonu);
        _geriButonu.Click += (_, _) => Close();

        Controls.Add(_grid);
        Controls.Add(_ekleButonu);
        Controls.Add(_detayButonu);
        Controls.Add(_silButonu);
        Controls.Add(_geriButonu);
    }

    private void ListeyiYenile()
    {
        _mevcutListe = _danisanService.PsikologunDanisanlari(_psikologId).ToList();
        var satirlar = _mevcutListe
            .Select(d => new DanisanSatiri(d.Id, d.AdSoyad, d.Yas, d.Telefon, d.Email, d.KayitTarihi))
            .ToList();
        _grid.DataSource = satirlar;

        // NOT: Sütun başlıkları varsayılan olarak alan adlarından, Türkçe karakter/boşluk
        // içermeden üretiliyor; burada doğru Türkçe metinle gösterilmesi için düzeltiliyor.
        if (_gridView.Columns[nameof(DanisanSatiri.AdSoyad)] is { } adSoyadSutunu)
        {
            adSoyadSutunu.Caption = "Ad Soyad";
        }
        if (_gridView.Columns[nameof(DanisanSatiri.KayitTarihi)] is { } kayitTarihiSutunu)
        {
            kayitTarihiSutunu.Caption = "Kayıt Tarihi";
        }
    }

    private Danisan? SeciliDanisan()
    {
        if (_gridView.GetFocusedRow() is not DanisanSatiri satir)
        {
            return null;
        }
        return _mevcutListe.FirstOrDefault(d => d.Id == satir.Id);
    }

    private void EkleButonu_Click(object? sender, EventArgs e)
    {
        using var ekleForm = new DanisanEkleForm(_danisanService, _psikologId);
        if (ekleForm.ShowDialog(this) == DialogResult.OK)
        {
            ListeyiYenile();
        }
    }

    private void DetayButonu_Click(object? sender, EventArgs e)
    {
        var secili = SeciliDanisan();
        if (secili is null)
        {
            MessageBox.Show("Lütfen listeden bir danışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var detay = new DanisanDetayForm(_girisYapan, secili, _gunlukKaydiService, _raporServisi);
        detay.ShowDialog(this);
    }

    private void SilButonu_Click(object? sender, EventArgs e)
    {
        var secili = SeciliDanisan();
        if (secili is null)
        {
            MessageBox.Show("Lütfen listeden bir danışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(
            $"'{secili.AdSoyad}' adlı danışanı ve tüm günlük kayıtlarını silmek istediğinize emin misiniz?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _danisanService.DanisanSil(secili.Id, _girisYapan);
            ListeyiYenile();
        }
        catch (InvalidOperationException hata)
        {
            MessageBox.Show(hata.Message, "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (DanisanBulunamadiException hata)
        {
            MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
