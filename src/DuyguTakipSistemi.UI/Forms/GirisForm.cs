using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Şifreli giriş ekranı: kullanıcı, listeden seçim yapmak yerine kendi e-postası ve
/// şifresiyle giriş yapar. Doğrulama KullaniciServisi.GirisYap üzerinden, şifrenin
/// salt + SHA-256 hash'i karşılaştırılarak yapılır (bkz. Core.Guvenlik.SifreYardimcisi) —
/// düz metin şifre hiçbir yerde tutulmaz.
///
/// NOT (Faz 3): Giriş yapan kullanıcı artık üç farklı somut türden (Psikolog/Stajyer/
/// Danisan) biri olabilir; GirisButonu_Click bu türe göre doğru ana ekranı (AnaForm ya da
/// DanisanAnaForm) çok biçimli bir switch ifadesiyle açar. (Rahatlatıcı alıntı artık bu
/// ekranda değil, DanisanAnaForm'da gösteriliyor — bkz. orada.)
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
    private readonly NotServisi _notServisi;
    private readonly MesajServisi _mesajServisi;

    private readonly LabelControl _baslikEtiketi = new();
    private readonly LabelControl _epostaEtiketi = new();
    private readonly TextEdit _epostaKutusu = new();
    private readonly LabelControl _sifreEtiketi = new();
    private readonly TextEdit _sifreKutusu = new();
    private readonly LabelControl _hataEtiketi = new();
    private readonly SimpleButton _girisButonu = new();

    public GirisForm(
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi,
        SeansServisi seansServisi,
        KullaniciServisi kullaniciServisi,
        NotServisi notServisi,
        MesajServisi mesajServisi)
    {
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;
        _seansServisi = seansServisi;
        _kullaniciServisi = kullaniciServisi;
        _notServisi = notServisi;
        _mesajServisi = mesajServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        // NOT (Faz 4 — "daha teknolojik/lüks/efektli", referans: basvuru.sancaksoft.com/
        // asama2): Giriş ekranı, kullanıcının verdiği referans sayfanın giriş kartıyla
        // aynı yapıda yeniden kuruldu — üstte büyük/kalın bir başlık + kısa bir alt metin,
        // altında yuvarlak köşeli ve üstünde ince degrade "aksan çizgisi" olan bir kart
        // (bkz. Tema.PanelKenarlariniYuvarlat) içinde alanlar ve tam genişlikte büyük bir
        // degrade "Giriş Yap" CTA butonu (bkz. Tema.BirincilButon). Renk paleti (krem +
        // pastel yeşil/pembe) değişmedi, yalnızca YAPI/efekt diliyle güncellendi.
        Text = "Danışan Duygu Takip ve Analiz Sistemi — Giriş";
        Width = 460;
        Height = 430;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Tema.FormuUygula(this);

        // NOT (DevExpress şartı): E-posta/şifre alanları artık standart WinForms
        // TextBox/Label yerine DevExpress TextEdit/LabelControl ile kuruluyor (bkz.
        // Tema.GirisAlaniUygula / Tema.EtiketUygula) — föydeki "standart Windows Forms
        // kontrolleri tek başına yeterli sayılmaz" uyarısına karşı bu ekranı de uçtan
        // uca DevExpress'e taşıyor.
        var eyebrowEtiketi = new LabelControl
        {
            Text = "DANIŞAN DUYGU TAKİP VE ANALİZ SİSTEMİ",
            Location = new Point(28, 22),
        };
        eyebrowEtiketi.Appearance.ForeColor = Tema.KahveKoyu;
        eyebrowEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 8f, FontStyle.Bold);
        eyebrowEtiketi.Appearance.Options.UseForeColor = true;
        eyebrowEtiketi.Appearance.Options.UseFont = true;

        _baslikEtiketi.Text = "Giriş Yap";
        _baslikEtiketi.Location = new Point(26, 42);
        Tema.BaslikEtiketiUygula(_baslikEtiketi);
        _baslikEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 22f, FontStyle.Bold);

        var altBaslikEtiketi = new LabelControl
        {
            Text = "Hesabınıza giriş yaparak devam edin.",
            Location = new Point(28, 86),
        };
        Tema.EtiketUygula(altBaslikEtiketi);

        var kartPaneli = new Panel
        {
            Location = new Point(24, 122),
            Size = new Size(ClientSize.Width - 48, 234),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
        };
        Tema.PanelUygula(kartPaneli);
        Tema.PanelKenarlariniYuvarlat(kartPaneli);

        var alanGenisligi = kartPaneli.Width - 48;

        _epostaEtiketi.Text = "E-posta:";
        _epostaEtiketi.Location = new Point(24, 20);
        Tema.EtiketUygula(_epostaEtiketi);

        _epostaKutusu.Location = new Point(24, 42);
        _epostaKutusu.Width = alanGenisligi;
        _epostaKutusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        Tema.GirisAlaniUygula(_epostaKutusu);

        _sifreEtiketi.Text = "Şifre:";
        _sifreEtiketi.Location = new Point(24, 82);
        Tema.EtiketUygula(_sifreEtiketi);

        _sifreKutusu.Location = new Point(24, 104);
        _sifreKutusu.Width = alanGenisligi;
        _sifreKutusu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        Tema.GirisAlaniUygula(_sifreKutusu);
        _sifreKutusu.Properties.PasswordChar = '●';
        _sifreKutusu.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                GirisButonu_Click(this, EventArgs.Empty);
                e.SuppressKeyPress = true;
            }
        };

        _hataEtiketi.Location = new Point(24, 138);
        _hataEtiketi.Width = alanGenisligi;
        _hataEtiketi.Height = 20;
        _hataEtiketi.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _hataEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
        Tema.EtiketUygula(_hataEtiketi);
        _hataEtiketi.Appearance.ForeColor = Color.Firebrick;

        _girisButonu.Text = "Giriş Yap";
        _girisButonu.Location = new Point(24, 164);
        _girisButonu.Width = alanGenisligi;
        _girisButonu.Height = 44;
        _girisButonu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        _girisButonu.Click += GirisButonu_Click;
        Tema.BirincilButon(_girisButonu);

        kartPaneli.Controls.Add(_epostaEtiketi);
        kartPaneli.Controls.Add(_epostaKutusu);
        kartPaneli.Controls.Add(_sifreEtiketi);
        kartPaneli.Controls.Add(_sifreKutusu);
        kartPaneli.Controls.Add(_hataEtiketi);
        kartPaneli.Controls.Add(_girisButonu);

        Controls.Add(eyebrowEtiketi);
        Controls.Add(_baslikEtiketi);
        Controls.Add(altBaslikEtiketi);
        Controls.Add(kartPaneli);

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

        // NOT (çok biçimlilik): Giriş yapan kullanıcının somut türüne göre (Psikolog/Stajyer
        // için ortak personel ekranı AnaForm, Danisan için ayrı/daha sade DanisanAnaForm)
        // farklı bir ana ekran açılır.
        Form anaEkran = kullanici switch
        {
            Danisan danisan => new DanisanAnaForm(danisan, _gunlukKaydiService, _mesajServisi),
            _ => new AnaForm(kullanici, _danisanService, _gunlukKaydiService, _raporServisi, _seansServisi, _kullaniciServisi, _notServisi, _mesajServisi)
        };

        Hide();
        // NOT: Ana ekrandan "Çıkış" ile dönüldüğünde uygulamayı tamamen kapatmak yerine
        // (eski davranış: Close() -> GirisForm de kapanır -> uygulama sonlanır),
        // kullanıcıyı tekrar giriş ekranına yönlendiriyoruz. Uygulamadan tamamen çıkmak
        // için kullanıcı giriş ekranının sağ üstündeki (X) kapatma düğmesini kullanabilir.
        anaEkran.FormClosed += (_, _) =>
        {
            _epostaKutusu.Text = "";
            _sifreKutusu.Text = "";
            Show();
        };
        anaEkran.Show();
    }
}
