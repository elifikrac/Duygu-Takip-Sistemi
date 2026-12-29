using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Yeni seans (randevu) ekleme formu: bir danışan seçilir, tarih/saat ve durum
/// belirlenir, isteğe bağlı bir not eklenebilir.
/// </summary>
public class SeansEkleForm : XtraForm
{
    private readonly DanisanService _danisanService;
    private readonly SeansServisi _seansServisi;
    private readonly int _psikologId;

    private readonly LookUpEdit _danisanLookUp = new();
    private readonly DateEdit _tarihSecici = new();
    private readonly ComboBoxEdit _durumComboBox = new();
    private readonly MemoEdit _notlarKutusu = new();
    private readonly SimpleButton _kaydetButonu = new();
    private readonly SimpleButton _iptalButonu = new();

    private List<Danisan> _danisanlar = new();

    public SeansEkleForm(DanisanService danisanService, SeansServisi seansServisi, int psikologId)
    {
        _danisanService = danisanService;
        _seansServisi = seansServisi;
        _psikologId = psikologId;

        KontrolleriOlustur();
        DanisanlariYukle();
    }

    private void KontrolleriOlustur()
    {
        Text = "Yeni Seans Ekle";
        Width = 420;
        Height = 330;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Tema.FormuUygula(this);

        var y = 20;
        Controls.Add(EtiketOlustur("Danışan:", y));
        _danisanLookUp.Location = new Point(160, y);
        _danisanLookUp.Width = 220;
        _danisanLookUp.Properties.DisplayMember = nameof(Danisan.AdSoyad);
        _danisanLookUp.Properties.ValueMember = nameof(Danisan.Id);
        _danisanLookUp.Properties.Columns.Add(new LookUpColumnInfo(nameof(Danisan.AdSoyad), "Ad Soyad"));
        _danisanLookUp.Properties.NullText = "";
        Controls.Add(_danisanLookUp);

        y += 40;
        Controls.Add(EtiketOlustur("Tarih / Saat:", y));
        _tarihSecici.Location = new Point(160, y);
        _tarihSecici.Width = 220;
        _tarihSecici.Properties.Mask.MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime;
        _tarihSecici.Properties.Mask.EditMask = "dd.MM.yyyy HH:mm";
        _tarihSecici.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        _tarihSecici.Properties.DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
        _tarihSecici.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        _tarihSecici.Properties.EditFormat.FormatString = "dd.MM.yyyy HH:mm";
        _tarihSecici.DateTime = DateTime.Today.AddDays(1).AddHours(10);
        Tema.GirisAlaniUygula(_tarihSecici);
        Controls.Add(_tarihSecici);

        y += 40;
        Controls.Add(EtiketOlustur("Durum:", y));
        _durumComboBox.Location = new Point(160, y);
        _durumComboBox.Width = 220;
        foreach (var secenek in EnumGosterim.DurumSecenekleri())
        {
            _durumComboBox.Properties.Items.Add(secenek);
        }
        _durumComboBox.SelectedIndex = 0; // Planlandı — DurumSecenekleri() enum sırasıyla üretir
        Tema.GirisAlaniUygula(_durumComboBox);
        Controls.Add(_durumComboBox);

        y += 40;
        Controls.Add(EtiketOlustur("Notlar (isteğe bağlı):", y));
        y += 25;
        _notlarKutusu.Location = new Point(20, y);
        _notlarKutusu.Width = 360;
        _notlarKutusu.Height = 60;
        _notlarKutusu.Properties.ScrollBars = ScrollBars.Vertical;
        Tema.GirisAlaniUygula(_notlarKutusu);
        Controls.Add(_notlarKutusu);

        y += 75;
        _kaydetButonu.Text = "Kaydet";
        _kaydetButonu.Location = new Point(160, y);
        _kaydetButonu.Width = 100;
        Tema.BirincilButon(_kaydetButonu);
        _kaydetButonu.Click += KaydetButonu_Click;

        _iptalButonu.Text = "İptal";
        _iptalButonu.Location = new Point(280, y);
        _iptalButonu.Width = 100;
        Tema.DuzButon(_iptalButonu);
        _iptalButonu.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(_kaydetButonu);
        Controls.Add(_iptalButonu);
    }

    private static LabelControl EtiketOlustur(string metin, int y)
    {
        var etiket = new LabelControl { Text = metin, Location = new Point(20, y + 3) };
        Tema.EtiketUygula(etiket);
        return etiket;
    }

    private void DanisanlariYukle()
    {
        _danisanlar = _danisanService.PsikologunDanisanlari(_psikologId).ToList();
        _danisanLookUp.Properties.DataSource = _danisanlar;
        if (_danisanlar.Count > 0)
        {
            _danisanLookUp.EditValue = _danisanlar[0].Id;
        }
    }

    private void KaydetButonu_Click(object? sender, EventArgs e)
    {
        if (_danisanLookUp.EditValue is not int danisanId || !_danisanlar.Any(d => d.Id == danisanId))
        {
            MessageBox.Show("Lütfen bir danışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var durum = _durumComboBox.SelectedItem is EnumGosterim.DurumSecenegi secilenSecenek ? secilenSecenek.Deger : SeansDurumu.Planlandi;

        _seansServisi.SeansEkle(danisanId, _psikologId, _tarihSecici.DateTime, durum, _notlarKutusu.Text);

        DialogResult = DialogResult.OK;
        Close();
    }
}
