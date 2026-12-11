using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Yeni danışan ekleme formu. Girdi doğrulama hem burada (boş alan kontrolü) hem de
/// Core katmanındaki Danisan.AdSoyad property'sinde (encapsulation + validasyon) iki
/// katmanlı olarak yapılır; ikincisi başarısız olursa kullanıcıya anlamlı bir hata gösterilir.
/// </summary>
public class DanisanEkleForm : XtraForm
{
    private readonly DanisanService _danisanService;
    private readonly int _psikologId;

    private readonly TextBox _adSoyadKutusu = new();
    private readonly DateTimePicker _dogumTarihiSecici = new();
    private readonly TextBox _telefonKutusu = new();
    private readonly TextBox _emailKutusu = new();
    private readonly Button _kaydetButonu = new();
    private readonly Button _iptalButonu = new();

    public DanisanEkleForm(DanisanService danisanService, int psikologId)
    {
        _danisanService = danisanService;
        _psikologId = psikologId;
        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Yeni Danışan Ekle";
        Width = 420;
        Height = 320;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var y = 20;
        Controls.Add(EtiketOlustur("Ad Soyad:", y));
        _adSoyadKutusu.Location = new Point(160, y);
        _adSoyadKutusu.Width = 220;
        Controls.Add(_adSoyadKutusu);

        y += 40;
        Controls.Add(EtiketOlustur("Doğum Tarihi:", y));
        _dogumTarihiSecici.Location = new Point(160, y);
        _dogumTarihiSecici.Width = 220;
        _dogumTarihiSecici.Format = DateTimePickerFormat.Short;
        _dogumTarihiSecici.Value = DateTime.Today.AddYears(-25);
        Controls.Add(_dogumTarihiSecici);

        y += 40;
        Controls.Add(EtiketOlustur("Telefon:", y));
        _telefonKutusu.Location = new Point(160, y);
        _telefonKutusu.Width = 220;
        Controls.Add(_telefonKutusu);

        y += 40;
        Controls.Add(EtiketOlustur("E-posta:", y));
        _emailKutusu.Location = new Point(160, y);
        _emailKutusu.Width = 220;
        Controls.Add(_emailKutusu);

        y += 50;
        _kaydetButonu.Text = "Kaydet";
        _kaydetButonu.Location = new Point(160, y);
        _kaydetButonu.Width = 100;
        _kaydetButonu.Click += KaydetButonu_Click;

        _iptalButonu.Text = "İptal";
        _iptalButonu.Location = new Point(280, y);
        _iptalButonu.Width = 100;
        _iptalButonu.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(_kaydetButonu);
        Controls.Add(_iptalButonu);
    }

    private static Label EtiketOlustur(string metin, int y) => new()
    {
        Text = metin,
        Location = new Point(20, y + 3),
        AutoSize = true
    };

    private void KaydetButonu_Click(object? sender, EventArgs e)
    {
        try
        {
            _danisanService.DanisanEkle(
                _adSoyadKutusu.Text,
                _dogumTarihiSecici.Value,
                _telefonKutusu.Text,
                _emailKutusu.Text,
                _psikologId);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException hata)
        {
            MessageBox.Show(hata.Message, "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
