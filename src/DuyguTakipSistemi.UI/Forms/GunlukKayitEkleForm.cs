using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Danışanın (ya da danışan adına uygulamayı kullanan psikoloğun) yeni bir günlük
/// kaydı eklediği form. Kaydet'e basıldığında, metin Gemini API'ye gönderilip otomatik
/// duygu analizi yapılır (GunlukKaydiService.KayitEkleVeAnalizEt).
///
/// NOT (kullanıcı isteği): Ekranda danışana ham duygu etiketi/güven skoru/psikoloğa
/// yönelik klinik yorum GÖSTERİLMEZ — yalnızca o anki duyguya özel, AI'nin ürettiği
/// kişisel gelişim önerisi (GunlukKaydi.AiOnerisi) gösterilir.
///
/// NOT (DevExpress): Buradaki çok satırlı TextBox, DevExpress MemoEdit ile değiştirilebilir.
/// </summary>
public class GunlukKayitEkleForm : XtraForm
{
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly int _danisanId;

    private readonly MemoEdit _metinKutusu = new();
    private readonly ComboBoxEdit _duyguComboBox = new();
    private readonly SimpleButton _kaydetButonu = new();
    private readonly SimpleButton _iptalButonu = new();
    private readonly LabelControl _sonucEtiketi = new();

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
        Tema.FormuUygula(this);

        var metinEtiket = new LabelControl { Text = "Bugün neler hissettiniz / yaşadınız?", Location = new Point(20, 15) };
        Tema.EtiketUygula(metinEtiket);

        _metinKutusu.Location = new Point(20, 40);
        _metinKutusu.Width = 420;
        _metinKutusu.Height = 160;
        _metinKutusu.Properties.ScrollBars = ScrollBars.Vertical;
        Tema.GirisAlaniUygula(_metinKutusu);

        var duyguEtiket = new LabelControl { Text = "Şu anki duygunuz (isteğe bağlı):", Location = new Point(20, 215) };
        Tema.EtiketUygula(duyguEtiket);
        _duyguComboBox.Location = new Point(20, 240);
        _duyguComboBox.Width = 250;
        Tema.GirisAlaniUygula(_duyguComboBox);
        _duyguComboBox.Properties.Items.Add("(Belirtmek istemiyorum)");
        foreach (var secenek in EnumGosterim.DuyguSecenekleri())
        {
            _duyguComboBox.Properties.Items.Add(secenek);
        }
        _duyguComboBox.SelectedIndex = 0;

        _kaydetButonu.Text = "Kaydet ve Analiz Et";
        _kaydetButonu.Location = new Point(20, 290);
        _kaydetButonu.Width = 180;
        Tema.BirincilButon(_kaydetButonu);
        _kaydetButonu.Click += KaydetButonu_Click;

        _iptalButonu.Text = "İptal";
        _iptalButonu.Location = new Point(210, 290);
        _iptalButonu.Width = 100;
        Tema.DuzButon(_iptalButonu);
        _iptalButonu.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        _sonucEtiketi.Location = new Point(20, 330);
        _sonucEtiketi.Width = 420;
        _sonucEtiketi.Height = 50;
        _sonucEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
        Tema.EtiketUygula(_sonucEtiketi);
        _sonucEtiketi.Appearance.ForeColor = Color.DarkBlue;
        _sonucEtiketi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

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

        DuyguTuru? secilenDuygu = _duyguComboBox.SelectedItem is EnumGosterim.DuyguSecenegi secilenSecenek ? secilenSecenek.Deger : null;

        try
        {
            var kayit = await _gunlukKaydiService.KayitEkleVeAnalizEt(_danisanId, _metinKutusu.Text, secilenDuygu);

            // NOT (kullanıcı isteği — "danışanlar AI analizini görmesin, AI paylaşılan
            // duygulara yönelik kişisel gelişim önerileri versin"): Danışana ham duygu
            // etiketi/güven skoru veya psikoloğa yönelik klinik yorum (AiYorumu) ASLA
            // gösterilmez — yalnızca o anki duyguya özel kişisel gelişim önerisi (AiOnerisi)
            // gösterilir. Ham analiz yalnızca Psikolog/Stajyer'in DanisanDetayForm ekranında görünür.
            string sonucMesaji = !string.IsNullOrWhiteSpace(kayit.AiOnerisi)
                ? $"Kaydınız alındı.\n\n{kayit.AiOnerisi}"
                : "Kayıt eklendi, ancak şu anda bir öneri oluşturulamadı (bağlantı/anahtar sorunu olabilir). Kayıt yine de kaydedildi.";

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
