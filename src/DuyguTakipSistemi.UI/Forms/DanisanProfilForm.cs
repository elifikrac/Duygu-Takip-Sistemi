using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Danışanın sol üstteki "☰" butonuna basınca açılan menü/profil ekranı. Psikolog/Stajyer
/// için ProfilForm'un karşılığıdır, ama danışana özgü üç işlemi sunar: yeni paylaşım
/// ekleme, öneriler (sabit rahatlama içerikleri) ve seans talebi gönderme. Danışanın
/// psikoloğun/asistanın gördüğü hiçbir personel ekranına (paylaşım özeti, rapor özeti,
/// yeni kullanıcı ekleme, mesaj kutusu) erişimi yoktur.
/// </summary>
public class DanisanProfilForm : XtraForm
{
    private readonly Danisan _girisYapan;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly MesajServisi _mesajServisi;

    /// <summary>Paylaşım eklendiğinde ana ekrandaki listeyi tazelemesi için çağırana haber verir.</summary>
    public event EventHandler? PaylasimEklendi;

    public DanisanProfilForm(Danisan girisYapan, GunlukKaydiService gunlukKaydiService, MesajServisi mesajServisi)
    {
        _girisYapan = girisYapan;
        _gunlukKaydiService = gunlukKaydiService;
        _mesajServisi = mesajServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Menüm";
        // NOT (Faz 4 — modern görünüm): Bu form artık ayrı bir pencere olarak değil,
        // DanisanAnaForm'un içine gömülü, soldan kayan bir "çekmece" menü olarak
        // gösteriliyor (bkz. Tema.KayanMenu) — gerçek konum/boyut/kenarlık orada atanır.
        Width = 300;
        Height = 340;
        MaximizeBox = false;
        MinimizeBox = false;
        Tema.FormuUygula(this);

        var adSoyadEtiketi = new LabelControl
        {
            Text = _girisYapan.AdSoyad,
            Location = new Point(20, 20)
        };
        Tema.EtiketUygula(adSoyadEtiketi);
        adSoyadEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 14f, FontStyle.Bold);
        adSoyadEtiketi.Appearance.ForeColor = Tema.KahveKoyu;

        var rolEtiketi = new LabelControl
        {
            Text = _girisYapan.RolAdi,
            Location = new Point(20, 55)
        };
        Tema.EtiketUygula(rolEtiketi);
        rolEtiketi.Appearance.ForeColor = Color.DimGray;

        // NOT: "ayrac" artık bir Label/Fixed3D kenarlık değil, düz renkli ince bir
        // Panel (bkz. ProfilForm.cs'teki aynı karar).
        var ayrac = new Panel
        {
            Location = new Point(20, 90),
            Width = 260,
            Height = 2,
            BackColor = Color.FromArgb(225, 220, 208)
        };

        Controls.Add(adSoyadEtiketi);
        Controls.Add(rolEtiketi);
        Controls.Add(ayrac);

        var y = 110;

        var paylasimButonu = MenuButonuOlustur("Yeni Paylaşım Ekle", y);
        Tema.MenuButonu(paylasimButonu);
        paylasimButonu.Click += (_, _) =>
        {
            using var ekleForm = new GunlukKayitEkleForm(_gunlukKaydiService, _girisYapan.Id);
            if (ekleForm.ShowDialog(this) == DialogResult.OK)
            {
                PaylasimEklendi?.Invoke(this, EventArgs.Empty);
            }
        };
        Controls.Add(paylasimButonu);
        y += 48;

        var onerilerButonu = MenuButonuOlustur("Öneriler", y);
        Tema.MenuButonu(onerilerButonu, pembe: true);
        onerilerButonu.Click += (_, _) =>
        {
            using var form = new OnerilerForm();
            form.ShowDialog(this);
        };
        Controls.Add(onerilerButonu);
        y += 48;

        var seansTalebiButonu = MenuButonuOlustur("Seans Talebi Gönder", y);
        Tema.MenuButonu(seansTalebiButonu);
        seansTalebiButonu.Click += (_, _) =>
        {
            using var form = new SeansTalebiForm(_girisYapan.Id, _girisYapan.PsikologId, _mesajServisi);
            form.ShowDialog(this);
        };
        Controls.Add(seansTalebiButonu);
        y += 48;

        // NOT: Ayrı bir "Kapat" butonu yok — form zaten FixedDialog olduğu için sağ
        // üstteki (X) ile kapatılabiliyor.
        Height = y + 40;
    }

    private static SimpleButton MenuButonuOlustur(string metin, int y) => new()
    {
        Text = metin,
        Location = new Point(20, y),
        Width = 260,
        Height = 38
    };
}
