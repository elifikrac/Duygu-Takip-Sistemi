using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Yeni danışan ekleme formu. Girdi doğrulama hem burada (boş alan kontrolü) hem de
/// Core katmanındaki Danisan.AdSoyad property'sinde (encapsulation + validasyon) iki
/// katmanlı olarak yapılır; ikincisi başarısız olursa kullanıcıya anlamlı bir hata gösterilir.
///
/// NOT (Faz 3): Danisan artık Kullanici'nin bir alt sınıfı olup kendi e-posta + şifresiyle
/// giriş yapabildiği için, bu formda e-posta zorunlu hale geldi ve bir şifre alanı eklendi
/// (KullaniciEkleForm'daki şifre doğrulama deseniyle aynı: en az 6 karakter, tekrar eşleşmeli).
/// </summary>
public class DanisanEkleForm : XtraForm
{
    private readonly DanisanService _danisanService;
    private readonly int _psikologId;

    private readonly TextEdit _adSoyadKutusu = new();
    private readonly DateEdit _dogumTarihiSecici = new();
    private readonly TextEdit _telefonKutusu = new();
    private readonly TextEdit _emailKutusu = new();
    private readonly TextEdit _sifreKutusu = new();
    private readonly TextEdit _sifreTekrarKutusu = new();
    private readonly LabelControl _hataEtiketi = new();
    private readonly SimpleButton _kaydetButonu = new();
    private readonly SimpleButton _iptalButonu = new();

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
        Height = 440;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Tema.FormuUygula(this);

        var y = 20;
        Controls.Add(EtiketOlustur("Ad Soyad:", y));
        _adSoyadKutusu.Location = new Point(160, y);
        _adSoyadKutusu.Width = 220;
        Tema.GirisAlaniUygula(_adSoyadKutusu);
        Controls.Add(_adSoyadKutusu);

        y += 40;
        Controls.Add(EtiketOlustur("Doğum Tarihi:", y));
        _dogumTarihiSecici.Location = new Point(160, y);
        _dogumTarihiSecici.Width = 220;
        _dogumTarihiSecici.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        _dogumTarihiSecici.Properties.DisplayFormat.FormatString = "dd.MM.yyyy";
        _dogumTarihiSecici.Properties.EditFormat.FormatType = DevExpress.Utils.FormatType.DateTime;
        _dogumTarihiSecici.Properties.EditFormat.FormatString = "dd.MM.yyyy";
        _dogumTarihiSecici.DateTime = DateTime.Today.AddYears(-25);
        Tema.GirisAlaniUygula(_dogumTarihiSecici);
        Controls.Add(_dogumTarihiSecici);

        y += 40;
        Controls.Add(EtiketOlustur("Telefon:", y));
        _telefonKutusu.Location = new Point(160, y);
        _telefonKutusu.Width = 220;
        Tema.GirisAlaniUygula(_telefonKutusu);
        Controls.Add(_telefonKutusu);

        y += 40;
        Controls.Add(EtiketOlustur("E-posta:", y));
        _emailKutusu.Location = new Point(160, y);
        _emailKutusu.Width = 220;
        Tema.GirisAlaniUygula(_emailKutusu);
        Controls.Add(_emailKutusu);

        y += 40;
        Controls.Add(EtiketOlustur("Şifre:", y));
        _sifreKutusu.Location = new Point(160, y);
        _sifreKutusu.Width = 220;
        _sifreKutusu.Properties.PasswordChar = '●';
        Tema.GirisAlaniUygula(_sifreKutusu);
        Controls.Add(_sifreKutusu);

        y += 40;
        Controls.Add(EtiketOlustur("Şifre (Tekrar):", y));
        _sifreTekrarKutusu.Location = new Point(160, y);
        _sifreTekrarKutusu.Width = 220;
        _sifreTekrarKutusu.Properties.PasswordChar = '●';
        Tema.GirisAlaniUygula(_sifreTekrarKutusu);
        Controls.Add(_sifreTekrarKutusu);

        y += 40;
        _hataEtiketi.Location = new Point(20, y);
        _hataEtiketi.Width = 360;
        _hataEtiketi.Height = 36;
        _hataEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
        Tema.EtiketUygula(_hataEtiketi);
        _hataEtiketi.Appearance.ForeColor = Color.Firebrick;
        Controls.Add(_hataEtiketi);

        y += 45;
        _kaydetButonu.Text = "Kaydet";
        _kaydetButonu.Location = new Point(160, y);
        _kaydetButonu.Width = 100;
        _kaydetButonu.Click += KaydetButonu_Click;
        Tema.BirincilButon(_kaydetButonu);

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

    private void KaydetButonu_Click(object? sender, EventArgs e)
    {
        _hataEtiketi.Text = "";

        if (_sifreKutusu.Text.Length < 6)
        {
            _hataEtiketi.Text = "Şifre en az 6 karakter olmalıdır.";
            return;
        }

        if (_sifreKutusu.Text != _sifreTekrarKutusu.Text)
        {
            _hataEtiketi.Text = "Şifreler birbiriyle eşleşmiyor.";
            return;
        }

        try
        {
            _danisanService.DanisanEkle(
                _adSoyadKutusu.Text,
                _dogumTarihiSecici.DateTime,
                _telefonKutusu.Text,
                _emailKutusu.Text,
                _sifreKutusu.Text,
                _psikologId);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (ArgumentException hata)
        {
            MessageBox.Show(hata.Message, "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (GecersizKullaniciException hata)
        {
            MessageBox.Show(hata.Message, "Geçersiz Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
