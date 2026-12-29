using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Veriler;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Danışan giriş yaptığında açılan ana ekran. Psikolog/Stajyer'in AnaForm'undan farklı,
/// daha sade bir ekrandır: yalnızca kendi paylaşımlarını (günlük kayıtlarını) listeler —
/// psikoloğun seans içinde tuttuğu notlar (Seans.Notlar) burada hiçbir şekilde gösterilmez.
/// Yeni paylaşım ekleme, öneriler ve seans talebi gönderme işlemleri, diğer kullanıcılarda
/// olduğu gibi sol üstteki "☰" butonundan açılan DanisanProfilForm üzerinden yapılır.
///
/// NOT: Başlığın altında, her 5 dakikada bir değişen, sabit/önceden yazılmış (AI ile
/// üretilmeyen) rahatlatıcı bir alıntı gösterilir (bkz. Core.Veriler.MotivasyonSozleri).
/// </summary>
public class DanisanAnaForm : XtraForm
{
    private readonly Danisan _girisYapan;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly MesajServisi _mesajServisi;

    private readonly SimpleButton _menuButonu = new();
    private readonly LabelControl _hosgeldinEtiketi = new();
    private readonly SimpleButton _cikisButonu = new();
    private readonly LabelControl _alintiEtiketi = new();
    private readonly System.Windows.Forms.Timer _alintiZamanlayici = new();
    private readonly Random _rastgele = new();
    private int _sonAlintiIndeksi = -1;
    private readonly GridControl _paylasimGrid = new();
    private readonly GridView _paylasimGridView = new();
    private Tema.KayanMenu<DanisanProfilForm>? _kayanMenu;

    // NOT (Faz 4 — modern görünüm): "☰" menüsü artık içeriğin ÜZERİNE gelmiyor; bunun
    // yerine alıntı + paylaşımlar paneli bu tek panelin içinde tutuluyor ve menü
    // açıldığında Tema.KayanMenu bu paneli sağa "itiyor" (push).
    private readonly Panel _icerikPaneli = new();
    private Panel? _paylasimPaneli;

    // NOT (kullanıcı isteği — "danışanlar AI analizini görmesin, AI paylaşılan
    // duygulara yönelik kişisel gelişim önerileri versin"): Bu satırda artık ham AI
    // duygu etiketi veya psikoloğa yönelik klinik yorum YOK — yalnızca o anki duyguya
    // özel, danışana doğrudan hitap eden kişisel gelişim önerisi (GunlukKaydi.AiOnerisi)
    // gösteriliyor.
    private sealed record PaylasimSatiri(DateTime Tarih, string Metin, string Oneri);

    public DanisanAnaForm(Danisan girisYapan, GunlukKaydiService gunlukKaydiService, MesajServisi mesajServisi)
    {
        _girisYapan = girisYapan;
        _gunlukKaydiService = gunlukKaydiService;
        _mesajServisi = mesajServisi;

        KontrolleriOlustur();
        PaylasimlariYenile();
    }

    private void KontrolleriOlustur()
    {
        Text = "Danışan Duygu Takip ve Analiz Sistemi";
        Width = 800;
        Height = 600;
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(640, 480);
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

        _cikisButonu.Text = "Çıkış";
        _cikisButonu.Width = 90;
        _cikisButonu.Height = 32;
        _cikisButonu.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Tema.MenuIkonuButonu(_cikisButonu);
        _cikisButonu.Click += (_, _) => Close();

        Controls.Add(_menuButonu);
        Controls.Add(_hosgeldinEtiketi);
        Controls.Add(_cikisButonu);

        Resize += (_, _) => _cikisButonu.Location = new Point(ClientSize.Width - _cikisButonu.Width - 15, 15);
        _cikisButonu.Location = new Point(ClientSize.Width - _cikisButonu.Width - 15, 15);

        const int ustBosluk = 65;

        // NOT (Faz 4 — modern görünüm): Üst bar (☰, hoş geldiniz, çıkış) sabit kalır;
        // bunun altındaki her şey (alıntı + paylaşımlar paneli) bu paneldedir ki menü
        // açıldığında yalnızca bu panel sağa kaysın.
        _icerikPaneli.Location = new Point(0, ustBosluk);
        _icerikPaneli.Size = new Size(ClientSize.Width, ClientSize.Height - ustBosluk);
        _icerikPaneli.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        _icerikPaneli.BackColor = Tema.Krem;
        _icerikPaneli.AutoScroll = true;
        Controls.Add(_icerikPaneli);

        // NOT: Alıntı alanı tam metni sığdırabilmesi için birden fazla satıra sarılır
        // (AutoSize=false + sabit yükseklik), orta puntolu ve abartısız bir font kullanılır.
        //
        // NOT (kullanıcı geri bildirimi — "yazı sayfanın aşağısında, Paylaşımlarım'ın
        // altında olsun"): Alıntı artık üstte değil, Paylaşımlarım panelinin ALTINDA,
        // sayfanın en altına yakın sabit bir şeritte duruyor — bu yüzden Top yerine
        // Bottom'a sabitlendi (Anchor), panel de yukarı/üste alınıp büyütüldü (aşağıdaki
        // not). Fontu bir punto büyütüldü (10f → 12f) ve rengi — kahve paletine
        // geçildiğinde güncellenmeyi unutulmuş eski yeşilimsi tondan (80,110,90) —
        // artık Tema.KahveKoyu (Pantone Coffee Bean) oldu.
        _alintiEtiketi.Location = new Point(20, ClientSize.Height - 145);
        _alintiEtiketi.Width = ClientSize.Width - 40;
        _alintiEtiketi.Height = 65;
        _alintiEtiketi.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _alintiEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
        _alintiEtiketi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
        _alintiEtiketi.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
        _alintiEtiketi.Appearance.TextOptions.VAlignment = DevExpress.Utils.VertAlignment.Center;
        _alintiEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 12f, FontStyle.Italic);
        _alintiEtiketi.Appearance.ForeColor = Tema.KahveKoyu;
        _alintiEtiketi.Appearance.Options.UseFont = true;
        _alintiEtiketi.Appearance.Options.UseForeColor = true;
        _icerikPaneli.Controls.Add(_alintiEtiketi);

        YeniAlintiGoster();
        _alintiZamanlayici.Interval = 5 * 60 * 1000;
        _alintiZamanlayici.Tick += (_, _) => YeniAlintiGoster();
        _alintiZamanlayici.Start();
        FormClosed += (_, _) => _alintiZamanlayici.Stop();

        var panel = new Panel
        {
            // NOT: Alıntı artık sayfanın en altında sabit bir şerit (bkz. yukarısı) —
            // bu yüzden Paylaşımlarım paneli üstte başlıyor (Y=15) ve asıl büyüyüp
            // küçülen alan bu panel; altında alıntı için sabit ~95px'lik bir boşluk
            // (65 yükseklik + 10 boşluk + 15 alt kenar boşluğu + 15 üst kenar boşluğu
            // = ClientSize.Height - 170) bırakılıyor.
            Location = new Point(20, 15),
            Width = ClientSize.Width - 40,
            Height = ClientSize.Height - 170,
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom
        };
        Tema.PanelUygula(panel);
        Tema.PanelKenarlariniYuvarlat(panel);
        _paylasimPaneli = panel;

        var baslikEtiketi = new LabelControl
        {
            Text = "Paylaşımlarım",
            Location = new Point(10, 8),
        };
        Tema.BaslikEtiketiUygula(baslikEtiketi);
        panel.Controls.Add(baslikEtiketi);

        _paylasimGrid.Location = new Point(10, 34);
        _paylasimGrid.Width = panel.Width - 20;
        _paylasimGrid.Height = panel.Height - 46;
        _paylasimGrid.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        _paylasimGrid.MainView = _paylasimGridView;
        _paylasimGridView.OptionsBehavior.Editable = false;
        _paylasimGridView.OptionsBehavior.AllowAddRows = DevExpress.Utils.DefaultBoolean.False;
        _paylasimGridView.OptionsBehavior.AllowDeleteRows = DevExpress.Utils.DefaultBoolean.False;
        _paylasimGridView.OptionsSelection.MultiSelect = false;
        _paylasimGridView.OptionsView.ShowGroupPanel = false;
        _paylasimGridView.OptionsView.ColumnAutoWidth = true;
        Tema.GridTemasiUygula(_paylasimGridView);
        panel.Controls.Add(_paylasimGrid);

        _icerikPaneli.Controls.Add(panel);

        // NOT (Faz 4 — modern görünüm): "☰" butonuna basınca DanisanProfilForm artık
        // ayrı bir pencere olarak açılmıyor; soldan kayarak gelen/giden gömülü bir menü
        // paneli olarak gösteriliyor (bkz. Tema.KayanMenu) ve ana ekran içeriği
        // (örtülmek yerine) menünün genişliği kadar sağa itiliyor. Yeni paylaşım
        // eklendiğinde ana ekrandaki listenin tazelenmesi için PaylasimEklendi olayı,
        // menü her açıldığında yeniden oluşturulan form örneğine burada bağlanıyor.
        _kayanMenu = new Tema.KayanMenu<DanisanProfilForm>(this, () =>
        {
            var profil = new DanisanProfilForm(_girisYapan, _gunlukKaydiService, _mesajServisi);
            profil.PaylasimEklendi += (_, _) => PaylasimlariYenile();
            return profil;
        }, ustBosluk, _icerikPaneli);

        // NOT: Ekranda boş bir yere (panel zeminleri, alıntı alanı, form zemini)
        // tıklanınca açık menünün kapanması için.
        _kayanMenu.DisTiklamaylaKapat(this, _icerikPaneli, _alintiEtiketi, _paylasimPaneli!);
    }

    private void MenuButonu_Click(object? sender, EventArgs e)
    {
        _kayanMenu?.AcKapatToggle();
    }

    /// <summary>
    /// MotivasyonSozleri.Sozler listesinden, üst üste aynısı gelmeyecek şekilde rastgele
    /// bir alıntı seçip gösterir. İçerik sabit/önceden yazılmıştır, yapay zeka ile üretilmez.
    /// </summary>
    private void YeniAlintiGoster()
    {
        var sozler = MotivasyonSozleri.Sozler;
        if (sozler.Count == 0)
        {
            return;
        }

        int yeniIndeks;
        do
        {
            yeniIndeks = _rastgele.Next(sozler.Count);
        } while (sozler.Count > 1 && yeniIndeks == _sonAlintiIndeksi);

        _sonAlintiIndeksi = yeniIndeks;
        _alintiEtiketi.Text = $"“{sozler[yeniIndeks]}”";
    }

    private void PaylasimlariYenile()
    {
        // NOT: Metin/Oneri burada KISALTILMIYOR — tam hali satırda tutulur, grid dar
        // olduğu için ekranda kırpılmış görünebilir; tamamını okumak için kullanıcı
        // soldaki "Aç" butonuna tıklar (bkz. AcButonuTiklandi / Tema.AcButonuSutunuEkle).
        var kayitlar = _gunlukKaydiService.DanisaninKayitlari(_girisYapan.Id)
            .Select(k => new PaylasimSatiri(
                k.Tarih,
                k.Metin,
                string.IsNullOrWhiteSpace(k.AiOnerisi) ? "-" : k.AiOnerisi))
            .ToList();

        _paylasimGrid.DataSource = kayitlar;

        // NOT: Sütun başlıkları varsayılan olarak alan adlarından, Türkçe karakter/boşluk
        // içermeden üretiliyor; burada doğru Türkçe metinle gösterilmesi için düzeltiliyor.
        if (_paylasimGridView.Columns[nameof(PaylasimSatiri.Oneri)] is { } oneriSutunu)
        {
            oneriSutunu.Caption = "Kişisel Gelişim Önerisi";
        }

        Tema.AcButonuSutunuEkle(_paylasimGridView, AcButonuTiklandi);
    }

    /// <summary>
    /// Kullanıcı isteği — "paylaşımlara ... çift tıklayınca açılma özelliğini tüm
    /// profillere entegre et ... solda tamamını açmak için bir buton olsun": Grid
    /// hücresinde kırpılmış görünen paylaşım metnini ve önerinin tamamını ayrı bir
    /// pencerede gösterir.
    /// </summary>
    private void AcButonuTiklandi(int satirIndeksi)
    {
        if (_paylasimGridView.GetRow(satirIndeksi) is not PaylasimSatiri satir)
        {
            return;
        }

        var icerik =
            $"Tarih: {satir.Tarih:dd.MM.yyyy HH:mm}\r\n\r\n" +
            $"{satir.Metin}\r\n\r\n" +
            $"Kişisel Gelişim Önerisi:\r\n{(satir.Oneri == "-" ? "(yok)" : satir.Oneri)}";

        Tema.TamMetniGoster("Paylaşım Detayı", icerik, this);
    }
}
