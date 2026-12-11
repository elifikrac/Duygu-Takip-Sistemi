using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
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
/// DevExpress: Kullanıcı seçimi DevExpress LookUpEdit, giriş butonu DevExpress
/// SimpleButton ile yapılıyor (Gün 2 — DevExpress entegrasyonu).
/// </summary>
public class GirisForm : XtraForm
{
    private readonly DuyguTakipDbContext _baglam;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;
    private readonly SeansServisi _seansServisi;

    private readonly LookUpEdit _kullaniciLookUp = new();
    private readonly SimpleButton _girisButonu = new();
    private readonly Label _baslikEtiketi = new();

    private List<Kullanici> _kullanicilar = new();

    public GirisForm(
        DuyguTakipDbContext baglam,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi,
        SeansServisi seansServisi)
    {
        _baglam = baglam;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;
        _seansServisi = seansServisi;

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

        _kullaniciLookUp.Location = new Point(20, 50);
        _kullaniciLookUp.Width = 360;
        _kullaniciLookUp.Properties.DisplayMember = nameof(Kullanici.AdSoyad);
        _kullaniciLookUp.Properties.ValueMember = nameof(Kullanici.Id);
        _kullaniciLookUp.Properties.Columns.Add(new LookUpColumnInfo(nameof(Kullanici.AdSoyad), "Ad Soyad"));
        _kullaniciLookUp.Properties.NullText = "";

        _girisButonu.Text = "Giriş Yap";
        _girisButonu.Location = new Point(20, 90);
        _girisButonu.Width = 150;
        _girisButonu.Click += GirisButonu_Click;

        Controls.Add(_baslikEtiketi);
        Controls.Add(_kullaniciLookUp);
        Controls.Add(_girisButonu);
    }

    private void KullanicilariYukle()
    {
        _kullanicilar = _baglam.Kullanicilar.ToList();
        _kullaniciLookUp.Properties.DataSource = _kullanicilar;
        if (_kullanicilar.Count > 0)
        {
            _kullaniciLookUp.EditValue = _kullanicilar[0].Id;
        }
    }

    private void GirisButonu_Click(object? sender, EventArgs e)
    {
        var secilen = _kullaniciLookUp.EditValue is int secilenId
            ? _kullanicilar.FirstOrDefault(k => k.Id == secilenId)
            : null;

        if (secilen is null)
        {
            MessageBox.Show("Lütfen bir kullanıcı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var anaForm = new AnaForm(secilen, _danisanService, _gunlukKaydiService, _raporServisi, _seansServisi);
        Hide();
        // NOT: Ana ekrandan "Çıkış" ile dönüldüğünde uygulamayı tamamen kapatmak yerine
        // (eski davranış: Close() -> GirisForm de kapanır -> uygulama sonlanır),
        // kullanıcıyı tekrar giriş ekranına yönlendiriyoruz. Uygulamadan tamamen çıkmak
        // için kullanıcı giriş ekranının sağ üstündeki (X) kapatma düğmesini kullanabilir.
        anaForm.FormClosed += (_, _) =>
        {
            KullanicilariYukle();
            Show();
        };
        anaForm.Show();
    }
}
