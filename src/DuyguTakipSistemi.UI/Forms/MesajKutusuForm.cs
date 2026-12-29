using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Mesaj kutusu: danışanların gönderdiği seans taleplerinin listelendiği ekran.
/// Kullanici.MesajKutusunaErisebilirMi() true dönen kullanıcılar (Psikolog VE Stajyer)
/// için AnaForm'un sağ üstündeki "•••" bildirim balonundan açılır; her ikisi de
/// SorumluPsikologId üzerinden AYNI psikoloğun mesaj kutusunu görür.
/// </summary>
public class MesajKutusuForm : XtraForm
{
    private readonly int _psikologId;
    private readonly DanisanService _danisanService;
    private readonly MesajServisi _mesajServisi;

    /// <summary>
    /// true ise bu kutuyu Stajyer görüntülüyor demektir — okundu/okunmadı durumu,
    /// Psikolog'un kendi görünümünden TAMAMEN bağımsız olarak Mesaj.StajyerOkunduMu
    /// üzerinden takip edilir (bkz. Mesaj.cs / MesajServisi.cs).
    /// </summary>
    private readonly bool _stajyerGoruntuluyor;

    private readonly GridControl _grid = new();
    private readonly GridView _gridView = new();
    private readonly SimpleButton _okunduButonu = new();

    private List<Mesaj> _mevcutListe = new();

    // NOT: Okundu/okunmadı (bool) burada doğrudan grid'e bağlanmıyor — DevExpress bu
    // ekranda (Editable=false) bool değeri onay kutusu yerine çıplak "True/False"
    // (İngilizce) metni olarak gösteriyordu. Bunun yerine Türkçe "Okundu"/"Okunmadı"
    // metnine çevrilmiş bir sütun (OkunduDurumu) kullanılıyor; gerçek bool değeri
    // gerektiğinde (OkunduButonu_Click) satırın Id'si üzerinden _mevcutListe'den
    // bulunuyor.
    private sealed record MesajSatiri(int Id, string Danisan, DateTime GonderilmeTarihi, string Icerik, string OkunduDurumu);

    public MesajKutusuForm(int psikologId, DanisanService danisanService, MesajServisi mesajServisi, bool stajyerGoruntuluyor = false)
    {
        _psikologId = psikologId;
        _danisanService = danisanService;
        _mesajServisi = mesajServisi;
        _stajyerGoruntuluyor = stajyerGoruntuluyor;

        KontrolleriOlustur();
        ListeyiYenile();
    }

    /// <summary>Görüntüleyen role (Psikolog/Stajyer) göre bir mesajın KENDİ okundu durumu.</summary>
    private bool OkunduMu(Mesaj mesaj) => _stajyerGoruntuluyor ? mesaj.StajyerOkunduMu : mesaj.PsikologOkunduMu;

    private void KontrolleriOlustur()
    {
        Text = "Mesaj Kutusu";
        Width = 720;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;
        Tema.FormuUygula(this);

        _grid.Location = new Point(20, 20);
        _grid.Width = 660;
        _grid.Height = 340;
        _grid.MainView = _gridView;

        _gridView.OptionsBehavior.Editable = false;
        _gridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
        _gridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
        _gridView.OptionsSelection.MultiSelect = false;
        _gridView.OptionsView.ShowGroupPanel = false;
        _gridView.OptionsView.ColumnAutoWidth = true;

        // NOT (kullanıcı geri bildirimi — "mesajlardaki talepleri tıklayıp tamamını
        // göremiyorum"): İçerik sütunu dar olduğundan uzun mesajlar hücre içinde
        // "..." ile kırpılıyor ve tıklamak bunu açmıyordu. Bunun yerine DevExpress'in
        // "önizleme satırı" özelliği kullanılıyor: her satırın altında İçerik alanının
        // TAMAMI, otomatik satır kaydırmalı (word-wrap) ve tıklamaya gerek kalmadan
        // gösteriliyor. Bu yüzden aşağıda ayrı bir İçerik sütunu artık gösterilmiyor
        // (bkz. ListeyiYenile — icerikSutunu.Visible = false).
        _gridView.OptionsView.ShowPreview = true;
        _gridView.PreviewFieldName = nameof(MesajSatiri.Icerik);
        Tema.GridTemasiUygula(_gridView);

        _okunduButonu.Text = "Okundu / İşleme Alındı Olarak İşaretle";
        _okunduButonu.Location = new Point(20, 375);
        _okunduButonu.Width = 270;
        Tema.BirincilButon(_okunduButonu);
        _okunduButonu.Click += OkunduButonu_Click;

        Controls.Add(_grid);
        Controls.Add(_okunduButonu);
    }

    private void ListeyiYenile()
    {
        var danisanAdlari = _danisanService.PsikologunDanisanlari(_psikologId)
            .ToDictionary(d => d.Id, d => d.AdSoyad);

        _mevcutListe = _mesajServisi.PsikologunMesajlari(_psikologId).ToList();

        var satirlar = _mevcutListe
            .Select(m => new MesajSatiri(
                m.Id,
                danisanAdlari.TryGetValue(m.DanisanId, out var ad) ? ad : $"(silinmiş danışan, Id: {m.DanisanId})",
                m.GonderilmeTarihi,
                m.Icerik,
                OkunduMu(m) ? "Okundu" : "Okunmadı"))
            .ToList();

        _grid.DataSource = satirlar;

        // NOT: Sütun başlıkları varsayılan olarak alan adlarından (ör. "GonderilmeTarihi",
        // "Icerik") Türkçe karakter/boşluk içermeden üretiliyor; burada ekrana doğru
        // Türkçe metinlerle gösterilmeleri için başlıklar elle düzeltiliyor.
        if (_gridView.Columns[nameof(MesajSatiri.Danisan)] is { } danisanSutunu)
        {
            danisanSutunu.Caption = "Danışan";
        }
        if (_gridView.Columns[nameof(MesajSatiri.GonderilmeTarihi)] is { } tarihSutunu)
        {
            tarihSutunu.Caption = "Gönderilme Tarihi";
        }
        if (_gridView.Columns[nameof(MesajSatiri.Icerik)] is { } icerikSutunu)
        {
            // İçerik artık ayrı (ve dar olduğu için kırpılan) bir sütun yerine,
            // her satırın altındaki önizleme satırında tam metin olarak gösteriliyor.
            icerikSutunu.Visible = false;
        }
        if (_gridView.Columns[nameof(MesajSatiri.OkunduDurumu)] is { } durumSutunu)
        {
            durumSutunu.Caption = "Durum";
        }
    }

    private void OkunduButonu_Click(object? sender, EventArgs e)
    {
        if (_gridView.GetFocusedRow() is not MesajSatiri satir)
        {
            MessageBox.Show("Lütfen listeden bir mesaj seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var mesaj = _mevcutListe.FirstOrDefault(m => m.Id == satir.Id);
        if (mesaj is null)
        {
            return;
        }

        _mesajServisi.OkunduIsaretle(mesaj.Id, !OkunduMu(mesaj), _stajyerGoruntuluyor);
        ListeyiYenile();
    }
}
