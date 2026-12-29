using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Sol üstteki "☰" butonuna basıldığında açılan profil ekranı: kullanıcının kendi
/// bilgilerini gösterir; danışan paylaşımlarına, haftalık AI raporuna ve (yalnızca
/// Psikolog için) yeni asistan/doktor ekleme işlemine buradan ulaşılır — ana ekranda
/// yalnızca "Seanslar" ve "Hatırlatma Notlarım" blokları kalsın diye bu işlemler
/// buraya taşındı. Hangi butonların görüneceği, Kullanici.PaylasimlaraErisebilirMi()/
/// RaporlaraErisebilirMi()/KullaniciEkleyebilirMi() çok biçimliliğiyle belirlenir.
/// </summary>
public class ProfilForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly int _psikologId;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly MesajServisi _mesajServisi;

    public ProfilForm(
        Kullanici girisYapan,
        int psikologId,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi,
        KullaniciServisi kullaniciServisi,
        MesajServisi mesajServisi)
    {
        _girisYapan = girisYapan;
        _psikologId = psikologId;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;
        _kullaniciServisi = kullaniciServisi;
        _mesajServisi = mesajServisi;

        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Profilim";
        // NOT (Faz 4 — modern görünüm): Bu form artık ayrı bir pencere olarak değil,
        // AnaForm'un içine gömülü, soldan kayan bir "çekmece" menü olarak gösteriliyor
        // (bkz. Tema.KayanMenu). Width burada sabit/dar tutulur (300px) — gerçek
        // konum/boyut/kenarlık KayanMenu tarafından ShowDialog değil Controls.Add ile
        // atanır; Height ve FormBorderStyle de orada ezilir, burada önemsizdir.
        Width = 300;
        Height = 400;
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

        var epostaEtiketi = new LabelControl
        {
            Text = $"E-posta: {_girisYapan.Email}",
            Location = new Point(20, 85)
        };
        Tema.EtiketUygula(epostaEtiketi);

        // NOT: "ayrac" artık bir Label/Fixed3D kenarlık değil, düz renkli ince bir
        // Panel — DevExpress LabelControl'ün kenarlık semantiği klasik "ayırıcı çizgi"
        // görünümünü aynı şekilde vermediği için bilinçli olarak bu şekilde bırakıldı.
        var ayrac = new Panel
        {
            Location = new Point(20, 115),
            Width = 260,
            Height = 2,
            BackColor = Color.FromArgb(225, 220, 208)
        };

        var y = 140;

        Controls.Add(adSoyadEtiketi);
        Controls.Add(rolEtiketi);
        Controls.Add(epostaEtiketi);
        Controls.Add(ayrac);

        // NOT (çok biçimlilik): Danışan paylaşımları ve haftalık rapor butonları
        // yalnızca PaylasimlaraErisebilirMi()/RaporlaraErisebilirMi() true dönen
        // (Psikolog) için eklenir — Asistan'ın profilinde bu butonlar hiç yok.
        if (_girisYapan.PaylasimlaraErisebilirMi())
        {
            var paylasimlarButonu = ProfilButonuOlustur("Danışan Paylaşımları", y);
            Tema.MenuButonu(paylasimlarButonu, pembe: true);
            paylasimlarButonu.Click += (_, _) =>
            {
                using var form = new PaylasimOzetForm(_girisYapan, _psikologId, _danisanService, _gunlukKaydiService, _raporServisi);
                form.ShowDialog(this);
            };
            Controls.Add(paylasimlarButonu);
            y += 45;
        }

        if (_girisYapan.RaporlaraErisebilirMi())
        {
            var raporButonu = ProfilButonuOlustur("Haftalık AI Raporu", y);
            Tema.MenuButonu(raporButonu, pembe: true);
            raporButonu.Click += (_, _) =>
            {
                using var form = new RaporOzetForm(_girisYapan, _psikologId, _danisanService, _gunlukKaydiService, _raporServisi);
                form.ShowDialog(this);
            };
            Controls.Add(raporButonu);
            y += 45;
        }

        if (_girisYapan.KullaniciEkleyebilirMi())
        {
            var yeniKullaniciButonu = ProfilButonuOlustur("Yeni Asistan/Doktor Ekle", y);
            Tema.MenuButonu(yeniKullaniciButonu, pembe: true);
            yeniKullaniciButonu.Click += (_, _) =>
            {
                using var ekleForm = new KullaniciEkleForm(_girisYapan, _kullaniciServisi);
                ekleForm.ShowDialog(this);
            };
            Controls.Add(yeniKullaniciButonu);
            y += 45;
        }

        // NOT (Faz 4 — bildirim balonu): Mesaj kutusu (danışanların gönderdiği seans
        // talepleri) artık bu menüden değil, AnaForm'un sağ üstündeki "•••" bildirim
        // balonundan (okunmamış sayısını gösteren, yeni talepte titreyen) açılıyor — bu
        // yüzden buradaki eski "Mesaj Kutusu" menü butonu kaldırıldı.
        //
        // NOT: Ayrı bir "Kapat" butonu yok — form zaten FixedDialog olduğu için sağ
        // üstteki (X) ile kapatılabiliyor.
        Height = y + 40;
    }

    private static SimpleButton ProfilButonuOlustur(string metin, int y) => new()
    {
        Text = metin,
        Location = new Point(20, y),
        Width = 260,
        Height = 36
    };
}
