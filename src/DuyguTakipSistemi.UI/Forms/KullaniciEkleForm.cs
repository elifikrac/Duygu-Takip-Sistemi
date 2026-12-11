using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Yeni bir Psikolog (doktor) ya da Stajyer (asistan) hesabı oluşturma formu.
/// Yalnızca KullaniciEkleyebilirMi() true dönen (Psikolog) kullanıcılar bu formu açabilir —
/// AnaForm'daki buton zaten bu kullanıcılar için gizli, ama servis katmanında da
/// (KullaniciServisi.PsikologEkle/StajyerEkle) aynı kontrol tekrar yapılıyor; UI'daki
/// bir gizleme hatası tek başına güvenlik açığı oluşturmasın diye.
/// </summary>
public class KullaniciEkleForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly KullaniciServisi _kullaniciServisi;

    private readonly System.Windows.Forms.ComboBox _rolComboBox = new();
    private readonly TextBox _adSoyadKutusu = new();
    private readonly TextBox _epostaKutusu = new();
    private readonly Label _unvanEtiketi = new();
    private readonly TextBox _unvanKutusu = new();
    private readonly TextBox _sifreKutusu = new();
    private readonly TextBox _sifreTekrarKutusu = new();
    private readonly Label _hataEtiketi = new();
    private readonly Button _kaydetButonu = new();
    private readonly Button _iptalButonu = new();

    private const string RolDoktor = "Doktor (Psikolog)";
    private const string RolAsistan = "Asistan";

    public KullaniciEkleForm(Kullanici girisYapan, KullaniciServisi kullaniciServisi)
    {
        _girisYapan = girisYapan;
        _kullaniciServisi = kullaniciServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Yeni Asistan/Doktor Ekle";
        Width = 420;
        Height = 400;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        var y = 20;
        Controls.Add(EtiketOlustur("Rol:", y));
        _rolComboBox.Location = new Point(160, y);
        _rolComboBox.Width = 220;
        _rolComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _rolComboBox.Items.Add(RolDoktor);
        _rolComboBox.Items.Add(RolAsistan);
        _rolComboBox.SelectedIndex = 1; // varsayılan: Asistan (daha sık eklenen rol)
        _rolComboBox.SelectedIndexChanged += (_, _) => UnvanAlaniniGuncelle();
        Controls.Add(_rolComboBox);

        y += 36;
        Controls.Add(EtiketOlustur("Ad Soyad:", y));
        _adSoyadKutusu.Location = new Point(160, y);
        _adSoyadKutusu.Width = 220;
        Controls.Add(_adSoyadKutusu);

        y += 36;
        Controls.Add(EtiketOlustur("E-posta:", y));
        _epostaKutusu.Location = new Point(160, y);
        _epostaKutusu.Width = 220;
        Controls.Add(_epostaKutusu);

        y += 36;
        _unvanEtiketi.Text = "Unvan:";
        _unvanEtiketi.Location = new Point(20, y + 3);
        _unvanEtiketi.AutoSize = true;
        _unvanKutusu.Location = new Point(160, y);
        _unvanKutusu.Width = 220;
        _unvanKutusu.Text = "Uzman Psikolog";
        Controls.Add(_unvanEtiketi);
        Controls.Add(_unvanKutusu);

        y += 36;
        Controls.Add(EtiketOlustur("Şifre:", y));
        _sifreKutusu.Location = new Point(160, y);
        _sifreKutusu.Width = 220;
        _sifreKutusu.UseSystemPasswordChar = true;
        Controls.Add(_sifreKutusu);

        y += 36;
        Controls.Add(EtiketOlustur("Şifre (tekrar):", y));
        _sifreTekrarKutusu.Location = new Point(160, y);
        _sifreTekrarKutusu.Width = 220;
        _sifreTekrarKutusu.UseSystemPasswordChar = true;
        Controls.Add(_sifreTekrarKutusu);

        y += 40;
        _hataEtiketi.Location = new Point(20, y);
        _hataEtiketi.AutoSize = false;
        _hataEtiketi.Width = 360;
        _hataEtiketi.Height = 40;
        _hataEtiketi.ForeColor = Color.Firebrick;
        Controls.Add(_hataEtiketi);

        y += 45;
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

        UnvanAlaniniGuncelle();
    }

    private static Label EtiketOlustur(string metin, int y) => new()
    {
        Text = metin,
        Location = new Point(20, y + 3),
        AutoSize = true
    };

    private void UnvanAlaniniGuncelle()
    {
        var doktorSecili = _rolComboBox.SelectedItem as string == RolDoktor;
        _unvanEtiketi.Visible = doktorSecili;
        _unvanKutusu.Visible = doktorSecili;
    }

    private void KaydetButonu_Click(object? sender, EventArgs e)
    {
        var adSoyad = _adSoyadKutusu.Text.Trim();
        var eposta = _epostaKutusu.Text.Trim();
        var sifre = _sifreKutusu.Text;
        var sifreTekrar = _sifreTekrarKutusu.Text;

        if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(eposta))
        {
            _hataEtiketi.Text = "Lütfen ad soyad ve e-posta alanlarını doldurun.";
            return;
        }

        if (string.IsNullOrWhiteSpace(sifre) || sifre.Length < 6)
        {
            _hataEtiketi.Text = "Şifre en az 6 karakter olmalı.";
            return;
        }

        if (sifre != sifreTekrar)
        {
            _hataEtiketi.Text = "Şifreler birbiriyle uyuşmuyor.";
            return;
        }

        try
        {
            if (_rolComboBox.SelectedItem as string == RolDoktor)
            {
                _kullaniciServisi.PsikologEkle(adSoyad, eposta, sifre, _unvanKutusu.Text.Trim(), _girisYapan);
            }
            else
            {
                var sorumluPsikologId = _girisYapan switch
                {
                    Psikolog p => p.Id,
                    _ => throw new InvalidOperationException("Yalnızca bir Psikolog hesabı yeni asistan ekleyebilir.")
                };
                _kullaniciServisi.StajyerEkle(adSoyad, eposta, sifre, sorumluPsikologId, _girisYapan);
            }

            MessageBox.Show("Yeni kullanıcı başarıyla eklendi.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (InvalidOperationException hata)
        {
            _hataEtiketi.Text = hata.Message;
        }
        catch (GecersizKullaniciException hata)
        {
            _hataEtiketi.Text = hata.Message;
        }
    }
}
