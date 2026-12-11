using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Giriş yapan psikolog/stajyere bağlı danışanların tüm seanslarını (randevularını)
/// tek bir listede gösteren ekran (föydeki opsiyonel "Seans ekranı" bonus maddesi —
/// Seans entity'si Core/DataAccess katmanında zaten modellenmişti, burada basit bir
/// liste/ekleme/silme arayüzü eklendi).
///
/// DevExpress: DanisanListesiForm ile tutarlı olacak şekilde GridControl + GridView
/// kullanılıyor.
/// </summary>
public class SeansListesiForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly int _psikologId;
    private readonly DanisanService _danisanService;
    private readonly SeansServisi _seansServisi;

    private readonly GridControl _grid = new();
    private readonly GridView _gridView = new();
    private readonly Button _ekleButonu = new();
    private readonly Button _silButonu = new();
    private readonly Button _geriButonu = new();

    public SeansListesiForm(Kullanici girisYapan, int psikologId, DanisanService danisanService, SeansServisi seansServisi)
    {
        _girisYapan = girisYapan;
        _psikologId = psikologId;
        _danisanService = danisanService;
        _seansServisi = seansServisi;

        KontrolleriOlustur();
        ListeyiYenile();
    }

    private sealed record SeansSatiri(int Id, DateTime Tarih, string Danisan, SeansDurumu Durum, string Notlar);

    private void KontrolleriOlustur()
    {
        Text = "Seanslarım";
        Width = 760;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;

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

        _ekleButonu.Text = "Yeni Seans Ekle";
        _ekleButonu.Location = new Point(20, 360);
        _ekleButonu.Width = 160;
        _ekleButonu.Click += EkleButonu_Click;

        _silButonu.Text = "Seçili Seansı Sil";
        _silButonu.Location = new Point(190, 360);
        _silButonu.Width = 160;
        _silButonu.Click += SilButonu_Click;
        _silButonu.Enabled = _girisYapan.DanisanSilebilirMi();
        if (!_silButonu.Enabled)
        {
            var toolTip = new ToolTip();
            toolTip.SetToolTip(_silButonu, $"{_girisYapan.RolAdi} rolündeki kullanıcılar seans silemez.");
        }

        _geriButonu.Text = "Geri";
        _geriButonu.Location = new Point(560, 360);
        _geriButonu.Width = 100;
        _geriButonu.Click += (_, _) => Close();

        Controls.Add(_grid);
        Controls.Add(_ekleButonu);
        Controls.Add(_silButonu);
        Controls.Add(_geriButonu);
    }

    private void ListeyiYenile()
    {
        // NOT: Repository.Bul, navigasyon özelliklerini (Seans.Danisan) doldurmaz —
        // bu yüzden danışan adını burada, ayrıca çekilen danışan listesinden eşliyoruz.
        var danisanAdlari = _danisanService.PsikologunDanisanlari(_psikologId)
            .ToDictionary(d => d.Id, d => d.AdSoyad);

        var satirlar = _seansServisi.PsikologunSeanslari(_psikologId)
            .Select(s => new SeansSatiri(
                s.Id,
                s.Tarih,
                danisanAdlari.TryGetValue(s.DanisanId, out var ad) ? ad : $"(silinmiş danışan, Id: {s.DanisanId})",
                s.Durum,
                s.Notlar ?? ""))
            .ToList();
        _grid.DataSource = satirlar;
    }

    private void EkleButonu_Click(object? sender, EventArgs e)
    {
        using var ekleForm = new SeansEkleForm(_danisanService, _seansServisi, _psikologId);
        if (ekleForm.ShowDialog(this) == DialogResult.OK)
        {
            ListeyiYenile();
        }
    }

    /// <summary>
    /// Seanslar listesinde seçili satırı siler. Diğer silme işlemleriyle aynı yetki
    /// kuralı geçerlidir: stajyerler seans silemez (buton zaten bu durumda pasif).
    /// </summary>
    private void SilButonu_Click(object? sender, EventArgs e)
    {
        if (_gridView.GetFocusedRow() is not SeansSatiri satir)
        {
            MessageBox.Show("Lütfen listeden bir seans seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(
            $"{satir.Tarih:dd.MM.yyyy HH:mm} tarihli, {satir.Danisan} ile olan seansı silmek istediğinize emin misiniz?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _seansServisi.SeansSil(satir.Id, _girisYapan);
            ListeyiYenile();
        }
        catch (InvalidOperationException hata)
        {
            MessageBox.Show(hata.Message, "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (GecersizSeansException hata)
        {
            MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
