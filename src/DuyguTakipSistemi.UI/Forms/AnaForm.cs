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
public class AnaForm : Form
{
    private readonly Kullanici _girisYapan;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly Label _hosgeldinEtiketi = new();
    private readonly SimpleButton _danisanlarimButonu = new();
    private readonly SimpleButton _cikisButonu = new();

    public AnaForm(
        Kullanici girisYapan,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi)
    {
        _girisYapan = girisYapan;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Danışan Duygu Takip ve Analiz Sistemi";
        Width = 520;
        Height = 320;
        StartPosition = FormStartPosition.CenterScreen;

        _hosgeldinEtiketi.Text = $"Hoş geldiniz, {_girisYapan.AdSoyad} ({_girisYapan.RolAdi})" +
            (_girisYapan.DanisanSilebilirMi() ? "\nDanışan kaydı silme yetkiniz var." : "\nDanışan kaydı silme yetkiniz yok (yalnızca görüntüleme/ekleme).");
        _hosgeldinEtiketi.Location = new Point(20, 20);
        _hosgeldinEtiketi.AutoSize = true;
        _hosgeldinEtiketi.Font = new Font(_hosgeldinEtiketi.Font.FontFamily, 11);

        _danisanlarimButonu.Text = "Danışanlarım";
        _danisanlarimButonu.Location = new Point(20, 90);
        _danisanlarimButonu.Width = 200;
        _danisanlarimButonu.Height = 40;
        _danisanlarimButonu.Click += DanisanlarimButonu_Click;

        _cikisButonu.Text = "Çıkış";
        _cikisButonu.Location = new Point(20, 150);
        _cikisButonu.Width = 200;
        _cikisButonu.Click += (_, _) => Close();

        Controls.Add(_hosgeldinEtiketi);
        Controls.Add(_danisanlarimButonu);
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
}
