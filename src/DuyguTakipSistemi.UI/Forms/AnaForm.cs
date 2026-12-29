using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Giriş yapıldıktan sonraki ana ekran (gösterge paneli). Rolüne göre farklı görünür,
/// ama ikisinde de iki ayrı blok alt alta bulunur:
///
///   - Psikolog: "Yapılacak Seanslar" + "Hatırlatma Notlarım".
///   - Stajyer (Asistan): "Yapılmış ve Yapılacak Seanslar" + "Hatırlatma Notlarım".
///
/// Danışan paylaşımlarına ve haftalık AI raporuna artık ana ekrandan değil, sol
/// üstteki "☰" butonundan açılan ProfilForm üzerinden (yalnızca erişim yetkisi olan
/// Psikolog için görünür butonlarla) ulaşılır — Kullanici.PaylasimlaraErisebilirMi()/
/// RaporlaraErisebilirMi() çok biçimliliğiyle kontrol edilir.
/// </summary>
public class AnaForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;
    private readonly SeansServisi _seansServisi;
    private readonly KullaniciServisi _kullaniciServisi;
    private readonly NotServisi _notServisi;
    private readonly MesajServisi _mesajServisi;

    private readonly SimpleButton _menuButonu = new();
    private readonly LabelControl _hosgeldinEtiketi = new();
    private readonly SimpleButton _cikisButonu = new();

    // NOT (Faz 4 — bildirim balonu): Danışanların gönderdiği seans talepleri artık sol
    // menüdeki "Mesaj Kutusu" yerine buradaki "•••" ikonundan (yalnızca Psikolog için,
    // MesajKutusunaErisebilirMi()) açılıyor; ikonun üstünde okunmamış sayısı bir rozet
    // olarak gösterilir ve yeni bir talep geldiğinde ikon kısaca "titrer".
    private readonly SimpleButton _mesajButonu = new();
    private readonly System.Windows.Forms.Timer _mesajYenilemeZamanlayici = new();
    private readonly System.Windows.Forms.Timer _titremeZamanlayici = new();
    private static readonly int[] TitremeKaymalari = { -5, 5, -4, 4, -3, 3, -2, 2, -1, 1, 0 };
    private int _titremeIndex;
    private int _mesajButonuSabitX;
    private int _sonBilinenOkunmamisSayisi;

    // NOT (Faz 4 — modern görünüm): "☰" menüsü artık içeriğin ÜZERİNE gelmiyor; bunun
    // yerine tüm ana ekran içeriği (seans + notlar panelleri) bu tek panelin içinde
    // tutuluyor ve menü açıldığında Tema.KayanMenu bu paneli sağa "itiyor" (push).
    private readonly Panel _icerikPaneli = new();

    private GridControl? _seansGrid;
    private GridView? _seansGridView;
    private Panel? _seansPaneli;
    private Panel? _notlarPaneli;
    private Tema.KayanMenu<ProfilForm>? _kayanMenu;

    private sealed record SeansOzetSatiri(int Id, DateTime Tarih, string Danisan, string Durum, string Notlar);

    public AnaForm(
        Kullanici girisYapan,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi,
        SeansServisi seansServisi,
        KullaniciServisi kullaniciServisi,
        NotServisi notServisi,
        MesajServisi mesajServisi)
    {
        _girisYapan = girisYapan;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;
        _seansServisi = seansServisi;
        _kullaniciServisi = kullaniciServisi;
        _notServisi = notServisi;
        _mesajServisi = mesajServisi;

        KontrolleriOlustur();
    }

    private int SorumluPsikologId() => _girisYapan switch
    {
        Psikolog p => p.Id,
        Stajyer s => s.SorumluPsikologId,
        _ => throw new InvalidOperationException("Bilinmeyen kullanıcı türü.")
    };

    /// <summary>
    /// Mesaj kutusunun okundu durumu Psikolog/Stajyer arasında bağımsız tutulduğu için
    /// (bkz. Mesaj.cs), ilgili MesajServisi çağrılarına hangi rolün baktığını bildirmek
    /// gerekir — bu, o çağrıları tek bir yerden besleyen küçük bir yardımcı.
    /// </summary>
    private bool StajyerGoruntuluyorMu() => _girisYapan is Stajyer;

    private void KontrolleriOlustur()
    {
        Text = "Danışan Duygu Takip ve Analiz Sistemi";
        Width = 900;
        Height = 720;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(760, 560);
        AutoScroll = true;
        Tema.FormuUygula(this);

        _menuButonu.Text = "☰";
        _menuButonu.Location = new Point(15, 15);
        _menuButonu.Width = 44;
        _menuButonu.Height = 36;
        Tema.MenuIkonuButonu(_menuButonu);
        _menuButonu.Click += MenuButonu_Click;

        _hosgeldinEtiketi.Text = $"Hoş geldiniz, {_girisYapan.AdSoyad}";
        _hosgeldinEtiketi.Location = new Point(70, 24);
        Tema.EtiketUygula(_hosgeldinEtiketi);
        _hosgeldinEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 13f);
        _hosgeldinEtiketi.Anchor = AnchorStyles.Top | AnchorStyles.Left;

        _cikisButonu.Text = "Çıkış";
        _cikisButonu.Width = 90;
        _cikisButonu.Height = 32;
        _cikisButonu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Tema.MenuIkonuButonu(_cikisButonu);
        _cikisButonu.Click += (_, _) => Close();

        Controls.Add(_menuButonu);
        Controls.Add(_hosgeldinEtiketi);
        Controls.Add(_cikisButonu);

        var mesajKutusuGorunur = _girisYapan.MesajKutusunaErisebilirMi();
        if (mesajKutusuGorunur)
        {
            _mesajButonu.Text = "•••";
            _mesajButonu.Width = 56;
            _mesajButonu.Height = 32;
            _mesajButonu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            Tema.MenuIkonuButonu(_mesajButonu);
            // NOT: Buton tam oval ("hap") şekle sokuluyor ki bildirim rozeti köşede
            // dururken dikdörtgen bir köşeyle çakışmasın.
            Tema.OvalSekilVer(_mesajButonu);
            _mesajButonu.Click += MesajButonu_Click;
            _mesajButonu.Paint += MesajButonu_Paint;
            Controls.Add(_mesajButonu);
        }

        // NOT: Çıkış (ve varsa mesaj) butonunu sağ üstte sabit tutmak için, form yeniden
        // boyutlandığında da doğru konumda kalsın diye Resize olayında yeniden
        // konumlandırılıyor (Anchor tek başına, Location ilk atanmadan doğru hizalamayı
        // garanti etmez).
        void UstBariYerlestir()
        {
            _cikisButonu.Location = new Point(ClientSize.Width - _cikisButonu.Width - 15, 15);
            if (mesajKutusuGorunur)
            {
                _mesajButonuSabitX = _cikisButonu.Location.X - _mesajButonu.Width - 10;
                _mesajButonu.Location = new Point(_mesajButonuSabitX, 15);
            }
        }

        Resize += (_, _) => UstBariYerlestir();
        UstBariYerlestir();

        if (mesajKutusuGorunur)
        {
            // İlk açılışta mevcut (zaten var olan, "yeni" sayılmayan) okunmamış sayısını
            // sessizce (titretmeden) okuyup rozeti gösteriyoruz; yalnızca BUNDAN SONRA
            // artan sayılar titreşimi tetikleyecek (bkz. MesajDurumunuYenile).
            _sonBilinenOkunmamisSayisi = _mesajServisi.OkunmamisMesajSayisi(SorumluPsikologId(), StajyerGoruntuluyorMu());
            _mesajButonu.Invalidate();

            _titremeZamanlayici.Interval = 35;
            _titremeZamanlayici.Tick += TitremeZamanlayici_Tick;

            _mesajYenilemeZamanlayici.Interval = 20000;
            _mesajYenilemeZamanlayici.Tick += (_, _) => MesajDurumunuYenile();
            _mesajYenilemeZamanlayici.Start();

            FormClosed += (_, _) =>
            {
                _mesajYenilemeZamanlayici.Stop();
                _titremeZamanlayici.Stop();
            };
        }

        var ustBosluk = 65;

        // NOT (Faz 4 — modern görünüm): Üst bar (☰, hoş geldiniz, çıkış) sabit kalır;
        // bunun altındaki her şey bu paneldedir ki menü açıldığında yalnızca bu panel
        // sağa kaysın. Form'un Krem zemini yansıtması için BackColor elle eşitleniyor.
        _icerikPaneli.Location = new Point(0, ustBosluk);
        _icerikPaneli.Size = new Size(ClientSize.Width, ClientSize.Height - ustBosluk);
        _icerikPaneli.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        _icerikPaneli.BackColor = Tema.Krem;
        _icerikPaneli.AutoScroll = true;
        Controls.Add(_icerikPaneli);

        var panelYuksekligi = 280;
        var araBosluk = 15;

        if (_girisYapan.PaylasimlaraErisebilirMi() && _girisYapan.RaporlaraErisebilirMi())
        {
            SeansPaneliniOlustur("Yapılacak Seanslar", new Point(20, 0), panelYuksekligi, yalnizcaYaklasanlar: true);
        }
        else
        {
            SeansPaneliniOlustur("Yapılmış ve Yapılacak Seanslar", new Point(20, 0), panelYuksekligi, yalnizcaYaklasanlar: false);
        }

        var notlarY = panelYuksekligi + araBosluk;
        NotlarPaneliniOlustur(new Point(20, notlarY), panelYuksekligi);

        // NOT (Faz 4 — modern görünüm): "☰" butonuna basınca ProfilForm artık ayrı bir
        // pencere olarak açılmıyor; soldan kayarak gelen/giden gömülü bir menü paneli
        // olarak gösteriliyor (bkz. Tema.KayanMenu) ve ana ekran içeriği (örtülmek
        // yerine) menünün genişliği kadar sağa itiliyor. ProfilForm'un kendi iç
        // tasarımı (butonlar, çok biçimlilik kontrolleri vb.) hiç değişmedi.
        _kayanMenu = new Tema.KayanMenu<ProfilForm>(this, () => new ProfilForm(
            _girisYapan,
            SorumluPsikologId(),
            _danisanService,
            _gunlukKaydiService,
            _raporServisi,
            _kullaniciServisi,
            _mesajServisi), ustBosluk, _icerikPaneli);

        // NOT: Ekranda boş bir yere (panel zeminleri, form zemini) tıklanınca açık
        // menünün kapanması için — butonlar/grid kendi tıklamalarını zaten işlediğinden
        // etkilenmez.
        _kayanMenu.DisTiklamaylaKapat(this, _icerikPaneli, _seansPaneli!, _notlarPaneli!);
    }

    private void MenuButonu_Click(object? sender, EventArgs e)
    {
        _kayanMenu?.AcKapatToggle();
    }

    // ---------------------------------------------------------------------
    // Mesaj/seans talebi bildirim balonu (Psikolog VE Stajyer — MesajKutusunaErisebilirMi())
    // ---------------------------------------------------------------------

    private void MesajButonu_Click(object? sender, EventArgs e)
    {
        using var form = new MesajKutusuForm(SorumluPsikologId(), _danisanService, _mesajServisi, StajyerGoruntuluyorMu());
        form.ShowDialog(this);

        // Kutuyu kapattıktan sonra (mesajlar okundu işaretlenmiş olabilir) rozeti hemen
        // güncelliyoruz — ama bu bir "yeni" talep olmadığı için titretmiyoruz.
        _sonBilinenOkunmamisSayisi = _mesajServisi.OkunmamisMesajSayisi(SorumluPsikologId(), StajyerGoruntuluyorMu());
        _mesajButonu.Invalidate();
    }

    /// <summary>
    /// Periyodik olarak (bkz. _mesajYenilemeZamanlayici) çağrılır: okunmamış mesaj
    /// sayısını yeniden okur; sayı ÖNCEKİNE GÖRE ARTMIŞSA (yeni bir seans talebi
    /// gelmiş demektir) ikonu kısaca titretir. Azalma/değişmeme durumunda yalnızca
    /// rozet sessizce güncellenir.
    /// </summary>
    private void MesajDurumunuYenile()
    {
        var yeniSayi = _mesajServisi.OkunmamisMesajSayisi(SorumluPsikologId(), StajyerGoruntuluyorMu());
        var arttiMi = yeniSayi > _sonBilinenOkunmamisSayisi;

        _sonBilinenOkunmamisSayisi = yeniSayi;
        _mesajButonu.Invalidate();

        if (arttiMi)
        {
            TitremeyiBaslat();
        }
    }

    private void TitremeyiBaslat()
    {
        _titremeIndex = 0;
        _titremeZamanlayici.Start();
    }

    private void TitremeZamanlayici_Tick(object? sender, EventArgs e)
    {
        if (_titremeIndex >= TitremeKaymalari.Length)
        {
            _titremeZamanlayici.Stop();
            return;
        }

        _mesajButonu.Left = _mesajButonuSabitX + TitremeKaymalari[_titremeIndex];
        _titremeIndex++;
    }

    /// <summary>
    /// "•••" ikonunun üstüne, okunmamış sayı &gt; 0 iken küçük bir pembe bildirim
    /// rozeti (daire + beyaz kalın sayı) çizer — ikonun kendi dolgusu/metni DevExpress
    /// tarafından zaten çizildiği için bu yalnızca onun ÜZERİNE ek bir katman.
    /// </summary>
    private void MesajButonu_Paint(object? sender, PaintEventArgs e)
    {
        if (_sonBilinenOkunmamisSayisi <= 0)
        {
            return;
        }

        var sayiMetni = _sonBilinenOkunmamisSayisi > 9 ? "9+" : _sonBilinenOkunmamisSayisi.ToString();

        // NOT: Rozet butonun sağ üst köşesine, "•••" metninin ÜZERİNE binmeyecek
        // şekilde yerleştiriliyor — buton genişletilip (56px) rozet küçültülerek
        // (14px çap) aralarında net bir boşluk bırakıldı.
        const int cap = 14;
        var merkezX = _mesajButonu.Width - (cap / 2) - 3;
        var merkezY = (cap / 2) + 3;
        var dikdortgen = new Rectangle(merkezX - (cap / 2), merkezY - (cap / 2), cap, cap);

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        using var dolguFirca = new SolidBrush(Tema.KahveKoyu);
        using var kenarKalemi = new Pen(Color.White, 1.5f);
        e.Graphics.FillEllipse(dolguFirca, dikdortgen);
        e.Graphics.DrawEllipse(kenarKalemi, dikdortgen);

        using var yaziFircasi = new SolidBrush(Color.White);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var rozetFontu = new Font("Segoe UI Semibold", 6.5f, FontStyle.Bold);
        e.Graphics.DrawString(sayiMetni, rozetFontu, yaziFircasi, dikdortgen, format);
    }

    // ---------------------------------------------------------------------
    // Seans paneli (her iki rol için de ortak, yalnızca başlık ve filtre farklı)
    // ---------------------------------------------------------------------

    private bool _seansYalnizcaYaklasanlar;

    private void SeansPaneliniOlustur(string baslik, Point konum, int yukseklik, bool yalnizcaYaklasanlar)
    {
        _seansYalnizcaYaklasanlar = yalnizcaYaklasanlar;

        var panel = PanelOlustur(baslik, konum, yukseklik);
        _seansPaneli = panel;
        var grid = GridEkle(panel, out var gridView);
        _seansGrid = grid;
        _seansGridView = gridView;
        Tema.GridTemasiUygula(gridView);

        var yeniButonu = KucukButonOlustur("Yeni Seans Ekle", 0);
        Tema.BirincilButon(yeniButonu);
        yeniButonu.Click += (_, _) =>
        {
            using var ekleForm = new SeansEkleForm(_danisanService, _seansServisi, SorumluPsikologId());
            if (ekleForm.ShowDialog(this) == DialogResult.OK)
            {
                SeanslarPanelineDoldur();
            }
        };
        var tumButonu = KucukButonOlustur("Tüm Seanslarım", 1);
        Tema.DuzButon(tumButonu);
        tumButonu.Click += (_, _) =>
        {
            var liste = new SeansListesiForm(_girisYapan, SorumluPsikologId(), _danisanService, _seansServisi);
            liste.FormClosed += (_, _) => SeanslarPanelineDoldur();
            liste.ShowDialog(this);
        };
        PanelAltButonlariYerlestir(panel, yeniButonu, tumButonu);

        SeanslarPanelineDoldur();
    }

    private void SeanslarPanelineDoldur()
    {
        if (_seansGrid is null)
        {
            return;
        }

        var danisanAdlari = _danisanService.PsikologunDanisanlari(SorumluPsikologId())
            .ToDictionary(d => d.Id, d => d.AdSoyad);

        IEnumerable<Seans> seanslar = _seansServisi.PsikologunSeanslari(SorumluPsikologId());

        if (_seansYalnizcaYaklasanlar)
        {
            var simdi = DateTime.Now;
            seanslar = seanslar
                .Where(s => s.Durum == SeansDurumu.Planlandi && s.Tarih >= simdi)
                .OrderBy(s => s.Tarih)
                .Take(5);
        }

        var satirlar = seanslar
            .Select(s => new SeansOzetSatiri(
                s.Id,
                s.Tarih,
                danisanAdlari.TryGetValue(s.DanisanId, out var ad) ? ad : $"(silinmiş danışan, Id: {s.DanisanId})",
                EnumGosterim.Metin(s.Durum),
                s.Notlar ?? ""))
            .ToList();

        _seansGrid.DataSource = satirlar;

        // NOT: Sütun başlıkları varsayılan olarak alan adlarından, Türkçe karakter/boşluk
        // içermeden üretiliyor; burada ekrana doğru Türkçe metinle gösterilmesi için
        // "Danisan" başlığı elle düzeltiliyor.
        if (_seansGridView?.Columns[nameof(SeansOzetSatiri.Danisan)] is { } danisanSutunu)
        {
            danisanSutunu.Caption = "Danışan";
        }
    }

    // ---------------------------------------------------------------------
    // Hatırlatma notları paneli (her iki rol için de ortak, tamamen kişisel)
    // ---------------------------------------------------------------------

    private void NotlarPaneliniOlustur(Point konum, int yukseklik)
    {
        var panel = PanelOlustur("Hatırlatma Notlarım", konum, yukseklik, pembe: true);
        _notlarPaneli = panel;

        var yeniNotKutusu = new TextEdit
        {
            Location = new Point(10, 34),
            Width = panel.Width - 130,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        Tema.GirisAlaniUygula(yeniNotKutusu);

        var ekleButonu = new SimpleButton
        {
            Text = "Ekle",
            Location = new Point(panel.Width - 110, 33),
            Width = 90,
            Height = 26,
            Anchor = AnchorStyles.Top | AnchorStyles.Right
        };
        Tema.BirincilButon(ekleButonu);

        var notListesi = new CheckedListBoxControl
        {
            Location = new Point(10, 68),
            Width = panel.Width - 20,
            Height = yukseklik - 112,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
            CheckOnClick = true
        };
        Tema.ListeUygula(notListesi);

        var silButonu = new SimpleButton
        {
            Text = "Seçili Notu Sil",
            Location = new Point(10, yukseklik - 38),
            Width = 150,
            Height = 28
        };
        Tema.IkincilButon(silButonu);

        var notlar = new List<HatirlatmaNotu>();

        void ItemCheckHandler(object? s, DevExpress.XtraEditors.Controls.ItemCheckEventArgs e)
        {
            if (e.Index < 0 || e.Index >= notlar.Count)
            {
                return;
            }

            var not = notlar[e.Index];
            _notServisi.TamamlandiIsaretle(not.Id, e.State == CheckState.Checked);
        }

        void ListeyiYenile()
        {
            notlar = _notServisi.KullanicininNotlari(_girisYapan.Id).ToList();

            notListesi.ItemCheck -= ItemCheckHandler;
            notListesi.Items.Clear();
            foreach (var not in notlar)
            {
                notListesi.Items.Add($"{not.Metin}  ({not.OlusturmaTarihi:dd.MM.yyyy})", not.TamamlandiMi ? CheckState.Checked : CheckState.Unchecked);
            }
            notListesi.ItemCheck += ItemCheckHandler;
        }

        ekleButonu.Click += (_, _) =>
        {
            var metin = yeniNotKutusu.Text.Trim();
            if (string.IsNullOrWhiteSpace(metin))
            {
                return;
            }

            _notServisi.NotEkle(_girisYapan.Id, metin);
            yeniNotKutusu.Text = "";
            ListeyiYenile();
        };

        silButonu.Click += (_, _) =>
        {
            var secili = notListesi.SelectedIndex;
            if (secili < 0 || secili >= notlar.Count)
            {
                MessageBox.Show("Lütfen silmek için bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _notServisi.NotSil(notlar[secili].Id, _girisYapan.Id);
            ListeyiYenile();
        };

        panel.Controls.Add(yeniNotKutusu);
        panel.Controls.Add(ekleButonu);
        panel.Controls.Add(notListesi);
        panel.Controls.Add(silButonu);

        ListeyiYenile();
    }

    // ---------------------------------------------------------------------
    // Küçük yardımcılar: panel çerçevesi, grid, alt buton yerleşimi
    // ---------------------------------------------------------------------

    private Panel PanelOlustur(string baslik, Point konum, int yukseklik, bool pembe = false)
    {
        var panel = new Panel
        {
            Location = konum,
            Width = ClientSize.Width - 40,
            Height = yukseklik,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        Tema.PanelUygula(panel, pembe);
        Tema.PanelKenarlariniYuvarlat(panel);

        var baslikEtiketi = new LabelControl
        {
            Text = baslik,
            Location = new Point(10, 8)
        };
        Tema.BaslikEtiketiUygula(baslikEtiketi);
        panel.Controls.Add(baslikEtiketi);

        _icerikPaneli.Controls.Add(panel);
        return panel;
    }

    private static GridControl GridEkle(Panel panel, out GridView gridView)
    {
        var grid = new GridControl
        {
            Location = new Point(10, 34),
            Width = panel.Width - 20,
            Height = panel.Height - 80,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        gridView = new GridView();
        grid.MainView = gridView;
        gridView.OptionsBehavior.Editable = false;
        gridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
        gridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
        gridView.OptionsSelection.MultiSelect = false;
        gridView.OptionsView.ShowGroupPanel = false;
        gridView.OptionsView.ColumnAutoWidth = true;

        panel.Controls.Add(grid);
        return grid;
    }

    private SimpleButton KucukButonOlustur(string metin, int sira)
    {
        return new SimpleButton
        {
            Text = metin,
            Width = 150,
            Height = 30,
            Location = new Point(10 + sira * 160, 0) // Y, PanelAltButonlariYerlestir içinde ayarlanır
        };
    }

    private static void PanelAltButonlariYerlestir(Panel panel, params SimpleButton[] butonlar)
    {
        var y = panel.Height - 38;
        foreach (var buton in butonlar)
        {
            buton.Location = new Point(buton.Location.X, y);
            panel.Controls.Add(buton);
        }
    }
}
