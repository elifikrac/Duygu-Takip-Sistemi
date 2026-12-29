using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.UI.Ayarlar;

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
    private readonly SimpleButton _ekleButonu = new();
    private readonly SimpleButton _silButonu = new();
    private readonly SimpleButton _geriButonu = new();

    public SeansListesiForm(Kullanici girisYapan, int psikologId, DanisanService danisanService, SeansServisi seansServisi)
    {
        _girisYapan = girisYapan;
        _psikologId = psikologId;
        _danisanService = danisanService;
        _seansServisi = seansServisi;

        KontrolleriOlustur();
        ListeyiYenile();
    }

    private sealed record SeansSatiri(int Id, DateTime Tarih, string Danisan, string Durum, string Notlar);

    private void KontrolleriOlustur()
    {
        Text = "Seanslarım";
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

        _ekleButonu.Text = "Yeni Seans Ekle";
        _ekleButonu.Location = new Point(20, 360);
        _ekleButonu.Width = 160;
        Tema.BirincilButon(_ekleButonu);
        _ekleButonu.Click += EkleButonu_Click;

        _silButonu.Text = "Seçili Seansı Sil";
        _silButonu.Location = new Point(190, 360);
        _silButonu.Width = 160;
        Tema.IkincilButon(_silButonu);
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
        Tema.DuzButon(_geriButonu);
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
                EnumGosterim.Metin(s.Durum),
                s.Notlar ?? ""))
            .ToList();
        _grid.DataSource = satirlar;

        // NOT: Sütun başlığı varsayılan olarak alan adından (Türkçe karakter/boşluk
        // içermeden) üretiliyor; burada doğru Türkçe metinle gösterilmesi için düzeltiliyor.
        if (_gridView.Columns[nameof(SeansSatiri.Danisan)] is { } danisanSutunu)
        {
            danisanSutunu.Caption = "Danışan";
        }
        if (_gridView.Columns[nameof(SeansSatiri.Notlar)] is { } notlarSutunu)
        {
            notlarSutunu.Caption = "Notlar";
        }

        // NOT (kullanıcı isteği — "notlara ... çift tıklayınca açılma özelliğini tüm
        // profillere entegre et ... solda tamamını açmak için bir buton olsun"): Notlar
        // uzun olabilir ve dar grid sütununda kırpılabilir; tamamını okumak için
        // kullanıcı soldaki "Aç" butonuna tıklar.
        Tema.AcButonuSutunuEkle(_gridView, AcButonuTiklandi);
    }

    private void AcButonuTiklandi(int satirIndeksi)
    {
        if (_gridView.GetRow(satirIndeksi) is not SeansSatiri satir)
        {
            return;
        }

        var icerik =
            $"Danışan: {satir.Danisan}\r\nTarih: {satir.Tarih:dd.MM.yyyy HH:mm}\r\nDurum: {satir.Durum}\r\n\r\n" +
            $"Notlar:\r\n{(string.IsNullOrWhiteSpace(satir.Notlar) ? "(yok)" : satir.Notlar)}";

        Tema.TamMetniGoster("Seans Detayı", icerik, this);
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
