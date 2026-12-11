using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Danışanın (ya da danışan adına uygulamayı kullanan psikoloğun) yeni bir günlük
/// kaydı eklediği form. Kaydet'e basıldığında, metin Gemini API'ye gönderilip otomatik
/// duygu analizi yapılır (GunlukKaydiService.KayitEkleVeAnalizEt) ve sonuç ekranda gösterilir.
///
/// NOT (DevExpress): Buradaki çok satırlı TextBox, DevExpress MemoEdit ile değiştirilebilir.
/// </summary>
public class GunlukKayitEkleForm : XtraForm
{
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly int _danisanId;

    private readonly TextBox _metinKutusu = new();
    private readonly System.Windows.Forms.ComboBox _duyguComboBox = new();
    private readonly Button _kaydetButonu = new();
    private readonly Button _iptalButonu = new();
    private readonly Label _sonucEtiketi = new();

    public GunlukKayitEkleForm(GunlukKaydiService gunlukKaydiService, int danisanId)
    {
        _gunlukKaydiService = gunlukKaydiService;
        _danisanId = danisanId;
        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Yeni Günlük Kaydı";
        Width = 480;
        Height = 420;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var metinEtiket = new Label { Text = "Bugün neler hissettiniz / yaşadınız?", Location = new Point(20, 15), AutoSize = true };

        _metinKutusu.Location = new Point(20, 40);
        _metinKutusu.Width = 420;
        _metinKutusu.Height = 160;
        _metinKutusu.Multiline = true;
        _metinKutusu.ScrollBars = ScrollBars.Vertical;

        var duyguEtiket = new Label { Text = "Şu anki duygunuz (isteğe bağlı):", Location = new Point(20, 215), AutoSize = true };
        _duyguComboBox.Location = new Point(20, 240);
        _duyguComboBox.Width = 250;
        _duyguComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _duyguComboBox.Items.Add("(Belirtmek istemiyorum)");
        foreach (var deger in Enum.GetValues<DuyguTuru>())
        {
            _duyguComboBox.Items.Add(deger);
        }
        _duyguComboBox.SelectedIndex = 0;

        _kaydetButonu.Text = "Kaydet ve Analiz Et";
        _kaydetButonu.Location = new Point(20, 290);
        _kaydetButonu.Width = 180;
        _kaydetButonu.Click += KaydetButonu_Click;

        _iptalButonu.Text = "İptal";
        _iptalButonu.Location = new Point(210, 290);
        _iptalButonu.Width = 100;
        _iptalButonu.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        _sonucEtiketi.Location = new Point(20, 330);
        _sonucEtiketi.AutoSize = false;
        _sonucEtiketi.Width = 420;
        _sonucEtiketi.Height = 50;
        _sonucEtiketi.ForeColor = Color.DarkBlue;

        Controls.Add(metinEtiket);
        Controls.Add(_metinKutusu);
        Controls.Add(duyguEtiket);
        Controls.Add(_duyguComboBox);
        Controls.Add(_kaydetButonu);
        Controls.Add(_iptalButonu);
        Controls.Add(_sonucEtiketi);
    }

    private async void KaydetButonu_Click(object? sender, EventArgs e)
    {
        _kaydetButonu.Enabled = false;
        _sonucEtiketi.Text = "Kaydediliyor ve Gemini API ile analiz ediliyor...";

        DuyguTuru? secilenDuygu = _duyguComboBox.SelectedItem is DuyguTuru d ? d : null;

        try
        {
            var kayit = await _gunlukKaydiService.KayitEkleVeAnalizEt(_danisanId, _metinKutusu.Text, secilenDuygu);

            string sonucMesaji = kayit.AiDuyguSonucu is not null
                ? $"AI analizi: {kayit.AiDuyguSonucu} (güven: {kayit.AiGuvenSkoru:0.00})\n{kayit.AiYorumu}"
                : "Kayıt eklendi, ancak AI analizi şu anda yapılamadı (bağlantı/anahtar sorunu olabilir). Kayıt yine de kaydedildi.";

            _sonucEtiketi.Text = sonucMesaji;
            MessageBox.Show(sonucMesaji, "Kayıt Eklendi", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }
        catch (GecersizGunlukKaydiException hata)
        {
            MessageBox.Show(hata.Message, "Geçersiz Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            _sonucEtiketi.Text = "";
        }
        finally
        {
            _kaydetButonu.Enabled = true;
        }
    }
}
