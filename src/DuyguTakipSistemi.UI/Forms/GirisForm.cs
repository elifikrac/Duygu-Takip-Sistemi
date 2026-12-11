using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Şifreli giriş ekranı: kullanıcı, listeden seçim yapmak yerine kendi e-postası ve
/// şifresiyle giriş yapar. Doğrulama KullaniciServisi.GirisYap üzerinden, şifrenin
/// salt + SHA-256 hash'i karşılaştırılarak yapılır (bkz. Core.Guvenlik.SifreYardimcisi) —
/// düz metin şifre hiçbir yerde tutulmaz.
///
/// DevExpress: Giriş butonu DevExpress SimpleButton ile yapılıyor.
/// </summary>
public class GirisForm : XtraForm
{
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;
    private readonly SeansServisi _seansServisi;
    private readonly KullaniciServisi _kullaniciServisi;

    private readonly Label _baslikEtiketi = new();
    private readonly Label _epostaEtiketi = new();
    private readonly TextBox _epostaKutusu = new();
    private readonly Label _sifreEtiketi = new();
    private readonly TextBox _sifreKutusu = new();
    private readonly Label _hataEtiketi = new();
    private readonly SimpleButton _girisButonu = new();

    public GirisForm(
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi,
        SeansServisi seansServisi,
        KullaniciServisi kullaniciServisi)
    {
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;
        _seansServisi = seansServisi;
        _kullaniciServisi = kullaniciServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Danışan Duygu Takip ve Analiz Sistemi — Giriş";
        Width = 400;
        Height = 280;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;

        _baslikEtiketi.Text = "Giriş Yap";
        _baslikEtiketi.Location = new Point(20, 20);
        _baslikEtiketi.AutoSize = true;
        _baslikEtiketi.Font = new Font(_baslikEtiketi.Font.FontFamily, 14, FontStyle.Bold);

        _epostaEtiketi.Text = "E-posta:";
        _epostaEtiketi.Location = new Point(20, 65);
        _epostaEtiketi.AutoSize = true;

        _epostaKutusu.Location = new Point(20, 88);
        _epostaKutusu.Width = 330;

        _sifreEtiketi.Text = "Şifre:";
        _sifreEtiketi.Location = new Point(20, 120);
        _sifreEtiketi.AutoSize = true;

        _sifreKutusu.Location = new Point(20, 143);
        _sifreKutusu.Width = 330;
        _sifreKutusu.UseSystemPasswordChar = true;
        _sifreKutusu.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                GirisButonu_Click(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        };

        _hataEtiketi.Location = new Point(20, 178);
        _hataEtiketi.AutoSize = false;
        _hataEtiketi.Width = 340;
        _hataEtiketi.Height = 20;
        _hataEtiketi.ForeColor = Color.Firebrick;

        _girisButonu.Text = "Giriş Yap";
        _girisButonu.Location = new Point(20, 205);
        _girisButonu.Width = 150;
        _girisButonu.Height = 32;
        _girisButonu.Click += GirisButonu_Click;

        Controls.Add(_baslikEtiketi);
        Controls.Add(_epostaEtiketi);
        Controls.Add(_epostaKutusu);
        Controls.Add(_sifreEtiketi);
        Controls.Add(_sifreKutusu);
        Controls.Add(_hataEtiketi);
        Controls.Add(_girisButonu);

        AcceptButton = _girisButonu;
    }

    private void GirisButonu_Click(object? sender, EventArgs e)
    {
        var eposta = _epostaKutusu.Text.Trim();
        var sifre = _sifreKutusu.Text;

        if (string.IsNullOrWhiteSpace(eposta) || string.IsNullOrWhiteSpace(sifre))
        {
            _hataEtiketi.Text = "Lütfen e-posta ve şifrenizi girin.";
            return;
        }

        var kullanici = _kullaniciServisi.GirisYap(eposta, sifre);
        if (kullanici is null)
        {
            _hataEtiketi.Text = "Hatalı e-posta veya şifre.";
            _sifreKutusu.Text = "";
            _sifreKutusu.Focus();
            return;
        }

        _hataEtiketi.Text = "";

        var anaForm = new AnaForm(kullanici, _danisanService, _gunlukKaydiService, _raporServisi, _seansServisi, _kullaniciServisi);
        Hide();
        // NOT: Ana ekrandan "Çıkış" ile dönüldüğünde uygulamayı tamamen kapatmak yerine
        // (eski davranış: Close() -> GirisForm de kapanır -> uygulama sonlanır),
        // kullanıcıyı tekrar giriş ekranına yönlendiriyoruz. Uygulamadan tamamen çıkmak
        // için kullanıcı giriş ekranının sağ üstündeki (X) kapatma düğmesini kullanabilir.
        anaForm.FormClosed += (_, _) =>
        {
            _epostaKutusu.Text = "";
            _sifreKutusu.Text = "";
            Show();
        };
        anaForm.Show();
    }
}
