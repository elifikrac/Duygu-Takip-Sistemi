using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.DataAccess;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Basit giriş ekranı: gerçek şifreli kimlik doğrulama yerine (bu projenin kapsamı dışında
/// bırakılan bir basitleştirme — raporda "geliştirilebilir noktalar" bölümünde belirtilebilir),
/// veritabanındaki kullanıcılardan biri seçilip "giriş" yapılır. Asıl amaç, Psikolog/Stajyer
/// ayrımının ve yetki (silme) farkının uygulamada nasıl göründüğünü göstermektir.
///
/// NOT (DevExpress): Buradaki ComboBox ve Button, Visual Studio'da DevExpress
/// "Toolbox"'ından sürükleyeceğiniz LookUpEdit / SimpleButton ile değiştirilebilir.
/// KURULUM-REHBERI.md'de hangi kontrolün hangi DevExpress karşılığına taşınacağına
/// dair bir eşleştirme tablosu var.
/// </summary>
public class GirisForm : Form
{
    private readonly DuyguTakipDbContext _baglam;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly ComboBox _kullaniciComboBox = new();
    private readonly Button _girisButonu = new();
    private readonly Label _baslikEtiketi = new();

    public GirisForm(
        DuyguTakipDbContext baglam,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi)
    {
        _baglam = baglam;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;

        KontrolleriOlustur();
        KullanicilariYukle();
    }

    private void KontrolleriOlustur()
    {
        Text = "Danışan Duygu Takip ve Analiz Sistemi — Giriş";
        Width = 420;
        Height = 220;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        _baslikEtiketi.Text = "Giriş yapacak kullanıcıyı seçin:";
        _baslikEtiketi.Location = new Point(20, 20);
        _baslikEtiketi.AutoSize = true;

        _kullaniciComboBox.Location = new Point(20, 50);
        _kullaniciComboBox.Width = 360;
        _kullaniciComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        _kullaniciComboBox.DisplayMember = nameof(Kullanici.AdSoyad);

        _girisButonu.Text = "Giriş Yap";
        _girisButonu.Location = new Point(20, 90);
        _girisButonu.Width = 150;
        _girisButonu.Click += GirisButonu_Click;

        Controls.Add(_baslikEtiketi);
        Controls.Add(_kullaniciComboBox);
        Controls.Add(_girisButonu);
    }

    private void KullanicilariYukle()
    {
        var kullanicilar = _baglam.Kullanicilar.ToList();
        _kullaniciComboBox.DataSource = kullanicilar;
        if (kullanicilar.Count > 0)
        {
            _kullaniciComboBox.SelectedIndex = 0;
        }
    }

    private void GirisButonu_Click(object? sender, EventArgs e)
    {
        if (_kullaniciComboBox.SelectedItem is not Kullanici secilen)
        {
            MessageBox.Show("Lütfen bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var anaForm = new AnaForm(secilen, _danisanService, _gunlukKaydiService, _raporServisi);
        Hide();
        anaForm.FormClosed += (_, _) => Close();
        anaForm.Show();
    }
}
