using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Giriş yapıldıktan sonraki ana ekran. Kullanıcının rolüne göre (çok biçimlilik —
/// Kullanici.RolAdi / DanisanSilebilirMi) bilgi gösterir ve danışan listesine geçiş sağlar.
///
/// DevExpress: Butonlar DevExpress SimpleButton ile yapılıyor (Gün 2 — DevExpress entegrasyonu).
/// </summary>
public class AnaForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;
    private readonly SeansServisi _seansServisi;
    private readonly KullaniciServisi _kullaniciServisi;

    private readonly Label _hosgeldinEtiketi = new();
    private readonly SimpleButton _danisanlarimButonu = new();
    private readonly SimpleButton _seanslarimButonu = new();
    private readonly SimpleButton _yeniKullaniciButonu = new();
    private readonly SimpleButton _cikisButonu = new();

    public AnaForm(
        Kullanici girisYapan,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi,
        SeansServisi seansServisi,
        KullaniciServisi kullaniciServisi)
    {
        _girisYapan = girisYapan;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;
        _seansServisi = seansServisi;
        _kullaniciServisi = kullaniciServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Danışan Duygu Takip ve Analiz Sistemi";
        Width = 520;
        Height = 400;
        StartPosition = FormStartPosition.CenterScreen;

        // NOT: Giriş mesajı kasıtlı olarak sade tutuluyor — yalnızca "Hoş geldiniz, {Ad Soyad}".
        _hosgeldinEtiketi.Text = $"Hoş geldiniz, {_girisYapan.AdSoyad}";
        _hosgeldinEtiketi.Location = new Point(20, 20);
        _hosgeldinEtiketi.AutoSize = true;
        _hosgeldinEtiketi.Font = new Font(_hosgeldinEtiketi.Font.FontFamily, 14);

        _danisanlarimButonu.Text = "Danışanlarım";
        _danisanlarimButonu.Location = new Point(20, 90);
        _danisanlarimButonu.Width = 200;
        _danisanlarimButonu.Height = 40;
        _danisanlarimButonu.Click += DanisanlarimButonu_Click;

        _seanslarimButonu.Text = "Seanslarım";
        _seanslarimButonu.Location = new Point(20, 140);
        _seanslarimButonu.Width = 200;
        _seanslarimButonu.Height = 40;
        _seanslarimButonu.Click += SeanslarimButonu_Click;

        _yeniKullaniciButonu.Text = "Yeni Asistan/Doktor Ekle";
        _yeniKullaniciButonu.Location = new Point(20, 190);
        _yeniKullaniciButonu.Width = 200;
        _yeniKullaniciButonu.Height = 40;
        _yeniKullaniciButonu.Click += YeniKullaniciButonu_Click;
        // NOT (çok biçimlilik): Bu buton yalnızca KullaniciEkleyebilirMi() true dönen
        // (Psikolog) için görünür/etkin — Stajyer ekranda görmez bile, gizli yetki
        // kontrolüyle kafası karışmasın.
        _yeniKullaniciButonu.Visible = _girisYapan.KullaniciEkleyebilirMi();

        _cikisButonu.Text = "Çıkış";
        _cikisButonu.Location = new Point(20, 250);
        _cikisButonu.Width = 200;
        _cikisButonu.Click += (_, _) => Close();

        Controls.Add(_hosgeldinEtiketi);
        Controls.Add(_danisanlarimButonu);
        Controls.Add(_seanslarimButonu);
        Controls.Add(_yeniKullaniciButonu);
        Controls.Add(_cikisButonu);
    }

    private int SorumluPsikologId() => _girisYapan switch
    {
        Psikolog p => p.Id,
        Stajyer s => s.SorumluPsikologId,
        _ => throw new InvalidOperationException("Bilinmeyen kullanıcı türü.")
    };

    private void DanisanlarimButonu_Click(object? sender, EventArgs e)
    {
        var liste = new DanisanListesiForm(_girisYapan, SorumluPsikologId(), _danisanService, _gunlukKaydiService, _raporServisi);
        liste.ShowDialog(this);
    }

    private void SeanslarimButonu_Click(object? sender, EventArgs e)
    {
        var liste = new SeansListesiForm(_girisYapan, SorumluPsikologId(), _danisanService, _seansServisi);
        liste.ShowDialog(this);
    }

    private void YeniKullaniciButonu_Click(object? sender, EventArgs e)
    {
        using var ekleForm = new KullaniciEkleForm(_girisYapan, _kullaniciServisi);
        ekleForm.ShowDialog(this);
    }
}
