using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;
using System.Drawing.Drawing2D;

namespace DuyguTakipSistemi.UI.Ayarlar;

/// <summary>
/// Uygulama genelinde kullanılan, danışanları rahatlatması amaçlanan sakin renk paleti
/// ve bu paleti form/panel/grid/buton gibi kontrollere tutarlı şekilde uygulayan yardımcı
/// metotlar.
///
/// NOT (Faz 5 — "Kahve teması"): Önceki pastel yeşil/pembe ikili paleti, kullanıcının
/// "renkler daha uyumlu ve sakinleştirici olsun, tercihen iki renk olsun üç değil"
/// geri bildirimi üzerine TEK bir renk ailesine indirgendi: krem zemin + açık kahve +
/// acı kahve (koyu espresso tonu). Artık "yeşil panel" / "pembe panel" diye bir ayrım
/// yok; birincil/ikincil aksiyonlar da aynı kahve ailesinin açık/koyu uçlarıyla ayırt
/// ediliyor (bkz. KahveAcik/KahveKoyu). Palet hâlâ kasıtlı olarak MAVİ İÇERMEZ.
///
/// NOT (Faz 5b — "tam olarak bu Pantone tonları"): Kullanıcı, kullanmamızı istediği iki
/// tonu doğrudan Pantone referanslarıyla verdi — KahveKoyu artık birebir Pantone 19-0915
/// TCX "Coffee Bean", KahveAcik ise birebir Pantone 409 XGC. 409 XGC, önceki açık
/// karamel tonundan belirgin biçimde daha koyu/griye yakın bir orta kahverengi olduğu
/// için (ikisi de artık "açık" sayılamayacak kadar koyu/doygun), kullanıcıya açıkça
/// soruldu: paneller (kartlar) de bu tonla mı koyulaşsın, yoksa paneller krem/açık
/// kalıp bu iki Pantone tonu yalnızca buton/aksan/grid başlığı gibi noktalarda mı
/// kullanılsın? Kullanıcı İKİNCİSİNİ seçti — bu yüzden:
///   - Panel (kart) zeminleri hâlâ AÇIK kalıyor, ama artık Krem ile birebir aynı değil;
///     yeni bir hafif ton olan PanelZemini kullanılıyor (krem'den biraz daha "gri-kahve"
///     — aynı Pantone ailesine ait bir ipucu taşısın diye — ama yine de koyu metinle
///     rahatça okunacak kadar açık).
///   - KahveAcik (409 XGC) artık YALNIZCA buton dolguları, grid başlık/seçili satır
///     rengi ve aksan çizgisi gibi "kontrollü" yerlerde kullanılıyor; bu yüzeyler artık
///     orta-koyu olduğundan üzerlerindeki yazı MetinKoyu yerine BEYAZ yapıldı (bkz.
///     MenuIkonuButonu, IkincilButon, MenuButonu, GridTemasiUygula,
///     DataGridViewTemasiUygula) — okunabilirlik için gereken, beklenen bir ayardır.
///
/// NOT: DevExpress skin'i (Program.cs'teki "WXI") formların genel çerçevesini boyamaya
/// devam eder; buradaki renkler ise form/panel zeminleri, grid başlık/seçim renkleri ve
/// öne çıkan aksiyon butonları için skin'in üzerine açıkça uygulanan ek bir kat'tır — bu,
/// DevExpress'te standart ve güvenli bir yaklaşımdır.
///
/// NOT (önceki turlardan kalan yapısal kararlar, hâlâ geçerli): Birincil/İkincil butonlar
/// çapraz (ForwardDiagonal) degrade dolgulu (bkz. GradyanDolguUygula) — açık tondan kendi
/// rengine geçen, hover'da aydınlanan bir "glow" hissi veriyor. Menü/gezinme butonları
/// (DuzButon, MenuButonu) kasıtlı olarak DÜZ kalıyor. Kart panelleri (PanelKenarlariniYuvarlat)
/// üstlerinde ince bir degrade "aksan çizgisi" çiziyor (bkz. AksanCubuguEkle) — artık iki
/// farklı renk arasında değil, aynı kahve ailesinin açığından koyusuna geçiyor.
/// </summary>
public static class Tema
{
    /// <summary>Baskın zemin rengi — krem.</summary>
    public static readonly Color Krem = Color.FromArgb(250, 247, 239);

    /// <summary>
    /// Panel (kart) zeminleri için — Krem'den bilerek çok az farklı, kahve ailesine
    /// hafif bir gönderme yapan açık nötr ton. Kartların form zemininden ayırt edilmesini
    /// sağlar; koyu (MetinKoyu) yazıyla rahatça okunacak kadar açık tutulur.
    /// </summary>
    public static readonly Color PanelZemini = Color.FromArgb(238, 231, 222);

    /// <summary>
    /// Pantone 409 XGC — kullanıcının doğrudan verdiği referans ton. Artık bir "açık"
    /// panel zemini DEĞİL; orta-koyu bir kahverengi olduğu için yalnızca buton
    /// dolguları, grid başlık/seçili satır rengi ve aksan çizgisi gibi üzerine BEYAZ
    /// yazı konan yerlerde kullanılır.
    /// </summary>
    public static readonly Color KahveAcik = Color.FromArgb(124, 114, 105);

    /// <summary>
    /// Pantone 19-0915 TCX "Coffee Bean" — kullanıcının doğrudan verdiği referans ton.
    /// Birincil aksiyon butonları, odaklanma kenarlığı, bildirim rozeti ve aksan
    /// çizgisinin koyu ucu için. Beyaz yazıyla kontrastı iyi.
    /// </summary>
    public static readonly Color KahveKoyu = Color.FromArgb(65, 49, 48);

    /// <summary>Saf siyah yerine kullanılan, krem zeminle daha uyumlu sıcak koyu kahverengi metin rengi.</summary>
    public static readonly Color MetinKoyu = Color.FromArgb(59, 46, 38);

    /// <summary>
    /// Faz 4'ün modernleştirme turunda eklenen tutarlı yazı tipleri — Windows'un
    /// varsayılan (ve DevExpress'in zaten skin'lerinde kullandığı) "Segoe UI" ailesi,
    /// ama normal metinden biraz daha büyük/belirgin punto ve kalınlıklarla, daha
    /// "modern" bir his vermesi için. FormuUygula ile her formun kendisine uygulanır;
    /// böylece Font'unu elle ayarlamayan her alt kontrol (Label, TextBox, CheckedListBox
    /// vb.) bunu otomatik devralır.
    ///
    /// NOT ("yazıları kalın puntolu ... istiyorum"): Gövde metni artık "Segoe UI" yerine
    /// "Segoe UI Semibold" ailesiyle çiziliyor — uygulamanın her yerindeki düz yazı bile
    /// gözle görülür biçimde daha kalın/belirgin.
    /// </summary>
    public static readonly Font FontNormal = new("Segoe UI Semibold", 9.5f);

    /// <summary>
    /// Buton metinleri için — gövde metninden de kalın, tam Bold stilinde ("yazıları
    /// kalın puntolu ... istiyorum" isteği üzerine Semibold'tan Bold'a çıkarıldı).
    /// </summary>
    public static readonly Font FontButon = new("Segoe UI Semibold", 10f, FontStyle.Bold);

    /// <summary>
    /// Panel/bölüm başlıkları için — daha büyük ve kalın. "Daha teknolojik/lüks"
    /// turunda 11.5'ten 13'e çıkarıldı; modern arayüzlerdeki gibi gövde metniyle
    /// başlık arasındaki boyut farkını belirginleştirip daha "iddialı" bir hiyerarşi
    /// veriyor.
    /// </summary>
    public static readonly Font FontBaslik = new("Segoe UI Semibold", 13f, FontStyle.Bold);

    /// <summary>Her formun KontrolleriOlustur() metodunun başında çağrılması önerilir.</summary>
    public static void FormuUygula(Form form)
    {
        form.BackColor = Krem;
        form.Font = FontNormal;
    }

    /// <summary>
    /// AnaForm/DanisanAnaForm gibi ekranlardaki blok panellerinin zeminini renklendirir.
    ///
    /// NOT (Faz 5 — kahve teması): <paramref name="pembe"/> parametresi artık görsel bir
    /// fark YARATMIYOR — tek renk ailesine geçildiği için tüm paneller aynı açık kahve
    /// tonunu kullanıyor. Parametre yalnızca mevcut çağrı noktalarını (Forms'taki
    /// <c>PanelUygula(panel, pembe: true)</c> gibi) değiştirmeden bırakmak için korundu.
    /// </summary>
    public static void PanelUygula(Panel panel, bool pembe = false)
    {
        panel.BackColor = PanelZemini;
    }

    /// <summary>
    /// Bir panelin köşelerini yuvarlatır (bloklar keskin dikdörtgen değil, yumuşak/oval
    /// köşeli görünsün diye — Faz 4'teki "sakinleştirici" tasarım hedefiyle tutarlı).
    /// Panel yeniden boyutlandığında (Anchor ile gerildiğinde) köşeler otomatik olarak
    /// yeniden hesaplanır. Köşelerdeki klasik düz kenarlık (FixedSingle vb.) yuvarlak
    /// bölgeyle uyumsuz göründüğü için kenarlık burada kaldırılır; ayrım artık yalnızca
    /// panelin zemin rengiyle (PanelUygula) ve üstteki ince degrade aksan çizgisiyle
    /// (bkz. AksanCubuguEkle) sağlanıyor. Yarıçap, "daha teknolojik/lüks" turunda
    /// 18'den 20'ye çıkarıldı.
    /// </summary>
    public static void PanelKenarlariniYuvarlat(Panel panel, int yaricap = 20)
    {
        panel.BorderStyle = BorderStyle.None;
        BolgeyiYuvarlat(panel, yaricap);
        AksanCubuguEkle(panel);
    }

    /// <summary>
    /// Bir kontrolü (ör. AnaForm'daki "•••" mesaj/bildirim butonu) tam oval ("hap"/
    /// stadium) şekle sokar — köşe yarıçapı kontrolün yüksekliğinin yarısına eşitlenir,
    /// böylece dikdörtgen/hafif yuvarlak köşeli değil, uçları tam yarım daire olan bir
    /// "balon" görünümü elde edilir.
    /// </summary>
    public static void OvalSekilVer(Control kontrol)
    {
        BolgeyiYuvarlat(kontrol, kontrol.Height / 2);
    }

    /// <summary>
    /// Bir kart panelinin üst kenarına ince (4px), açık kahveden acı kahveye geçen yatay
    /// bir degrade çizgi ekler — "modern kart" hissi veren küçük bir dokunuş. Panel zaten
    /// yuvarlatılmış bir Region'a sahip olduğu için çizgi otomatik olarak köşelerin
    /// eğimine uyar.
    /// </summary>
    private static void AksanCubuguEkle(Panel panel)
    {
        panel.Paint += (_, e) =>
        {
            const int yukseklik = 4;
            if (panel.Width <= 0)
            {
                return;
            }

            using var firca = new LinearGradientBrush(
                new Rectangle(0, 0, panel.Width, yukseklik),
                KahveAcik, KahveKoyu, LinearGradientMode.Horizontal);
            e.Graphics.FillRectangle(firca, 0, 0, panel.Width, yukseklik);
        };
    }

    /// <summary>
    /// Bir kontrolün (panel, buton, gömülü menü formu vb.) dört köşesini de yuvarlatan
    /// paylaşılan yardımcı. Kontrol yeniden boyutlandığında köşeler otomatik güncellenir.
    /// </summary>
    private static void BolgeyiYuvarlat(Control kontrol, int yaricap)
    {
        void BolgeyiGuncelle()
        {
            if (kontrol.Width <= 0 || kontrol.Height <= 0)
            {
                return;
            }

            var cap = yaricap * 2;
            var genislik = kontrol.Width;
            var yukseklik = kontrol.Height;

            using var yol = new GraphicsPath();
            yol.AddArc(0, 0, cap, cap, 180, 90);
            yol.AddArc(genislik - cap, 0, cap, cap, 270, 90);
            yol.AddArc(genislik - cap, yukseklik - cap, cap, cap, 0, 90);
            yol.AddArc(0, yukseklik - cap, cap, cap, 90, 90);
            yol.CloseFigure();

            kontrol.Region?.Dispose();
            kontrol.Region = new Region(yol);
        }

        BolgeyiGuncelle();
        kontrol.Resize += (_, _) => BolgeyiGuncelle();
    }

    /// <summary>
    /// Panel/bölüm başlığı etiketlerinin rengini (saf siyah yerine) ve fontunu ayarlar.
    ///
    /// NOT ("yazıları üç boyutlu yap talebimi geri al"): Daha önce burada denenen
    /// kabartma/gölge efekti (ince gölge + ışık kopyası çizen bir Paint katmanı),
    /// kullanıcının geri bildirimiyle KALDIRILDI — ekranda net bir "3D" hissi yerine
    /// bulanık/çift görünen bir metin efekti olarak görünüyordu. Başlıklar artık yalnızca
    /// düz (ama kalın — FontBaslik zaten Bold) metin olarak çiziliyor.
    /// </summary>
    public static void BaslikEtiketiUygula(Label etiket)
    {
        etiket.ForeColor = MetinKoyu;
        etiket.Font = FontBaslik;
    }

    /// <summary>
    /// Yukarıdakinin DevExpress <see cref="LabelControl"/> karşılığı — ör. GirisForm'daki
    /// gibi tamamen DevExpress bileşenleriyle kurulan ekranlardaki başlık etiketleri için.
    /// </summary>
    public static void BaslikEtiketiUygula(LabelControl etiket)
    {
        etiket.Appearance.ForeColor = MetinKoyu;
        etiket.Appearance.Font = FontBaslik;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.Options.UseFont = true;
    }

    /// <summary>
    /// DevExpress <see cref="LabelControl"/> için sade/normal metin görünümü — zemin
    /// rengini ebeveynden (panel/form) devralması için şeffaf bırakılır, yalnızca yazı
    /// rengi ve fontu uygulanır.
    /// </summary>
    public static void EtiketUygula(LabelControl etiket)
    {
        etiket.Appearance.ForeColor = MetinKoyu;
        etiket.Appearance.Font = FontNormal;
        etiket.Appearance.Options.UseForeColor = true;
        etiket.Appearance.Options.UseFont = true;
    }

    /// <summary>
    /// DevExpress <see cref="TextEdit"/> tabanlı giriş alanları için — kart zemininin
    /// (yeşil/pembe) üzerinde öne çıksın diye beyaza yakın bir dolgu, ince/nötr bir
    /// kenarlık; odaklanınca (focus) kenarlık yeşil vurgu rengine dönüyor — referans
    /// sayfadaki (basvuru.sancaksoft.com/asama2) giriş kutularının odaklanma "glow"undan
    /// esinlenilen küçük bir etkileşim detayı.
    /// </summary>
    public static void GirisAlaniUygula(TextEdit alan) => GirisAlaniOrtakUygula(alan);

    /// <summary>Yukarıdakinin çok satırlı (MemoEdit) sürümü — aynı stil.</summary>
    public static void GirisAlaniUygula(MemoEdit alan) => GirisAlaniOrtakUygula(alan);

    /// <summary>Yukarıdakinin tarih seçici (DateEdit) sürümü — aynı stil.</summary>
    public static void GirisAlaniUygula(DateEdit alan) => GirisAlaniOrtakUygula(alan);

    /// <summary>
    /// Yukarıdakinin açılır liste (ComboBoxEdit) sürümü — aynı stil, ayrıca eski
    /// standart WinForms <c>ComboBox.DropDownStyle = DropDownList</c> davranışını
    /// (serbest yazmayı engelleyip yalnızca listeden seçime izin vermeyi) karşılamak
    /// için <c>TextEditStyle.DisableTextEditor</c> ayarlanır.
    /// </summary>
    public static void GirisAlaniUygula(ComboBoxEdit kutu)
    {
        GirisAlaniOrtakUygula(kutu);
        kutu.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor;
    }

    /// <summary>
    /// TextEdit/MemoEdit/DateEdit/ComboBoxEdit gibi tüm <see cref="BaseEdit"/> tabanlı
    /// giriş alanları için ortak dolgu/kenarlık/odaklanma stili (bkz. yukarıdaki genel
    /// açıklama) — her biri kendi genel (public) aşırı yüklemesinden bunu çağırır.
    /// </summary>
    private static void GirisAlaniOrtakUygula(BaseEdit alan)
    {
        var kenarRengi = Color.FromArgb(225, 220, 208);

        alan.Properties.Appearance.Font = FontNormal;
        alan.Properties.Appearance.BackColor = Color.White;
        alan.Properties.Appearance.ForeColor = MetinKoyu;
        alan.Properties.Appearance.BorderColor = kenarRengi;
        alan.Properties.Appearance.Options.UseFont = true;
        alan.Properties.Appearance.Options.UseBackColor = true;
        alan.Properties.Appearance.Options.UseForeColor = true;
        alan.Properties.Appearance.Options.UseBorderColor = true;

        alan.Properties.AppearanceFocused.BackColor = Color.White;
        alan.Properties.AppearanceFocused.BorderColor = KahveKoyu;
        alan.Properties.AppearanceFocused.Options.UseBackColor = true;
        alan.Properties.AppearanceFocused.Options.UseBorderColor = true;
    }

    /// <summary>
    /// DevExpress <see cref="CheckedListBoxControl"/> (ör. AnaForm'daki hatırlatma
    /// notları listesi) için — beyaz zemin, nötr yazı rengi/fontu.
    /// </summary>
    public static void ListeUygula(CheckedListBoxControl liste)
    {
        liste.Appearance.BackColor = Color.White;
        liste.Appearance.ForeColor = MetinKoyu;
        liste.Appearance.Font = FontNormal;
        liste.Appearance.Options.UseBackColor = true;
        liste.Appearance.Options.UseForeColor = true;
        liste.Appearance.Options.UseFont = true;
    }

    /// <summary>Yukarıdakinin basit (CheckBox'sız) <see cref="ListBoxControl"/> sürümü.</summary>
    public static void ListeUygula(ListBoxControl liste)
    {
        liste.Appearance.BackColor = Color.White;
        liste.Appearance.ForeColor = MetinKoyu;
        liste.Appearance.Font = FontNormal;
        liste.Appearance.Options.UseBackColor = true;
        liste.Appearance.Options.UseForeColor = true;
        liste.Appearance.Options.UseFont = true;
    }

    /// <summary>
    /// Bir kontrolün (ör. soldan kayarak gelen menü paneli) yalnızca sağ köşelerini
    /// yuvarlatır — sol kenar ekranın/formun kenarına bitişik olduğu için düz bırakılır.
    /// Bu, "çekmece" (drawer) görünümüne daha modern, kart gibi bir his verir.
    /// </summary>
    public static void SagKenariYuvarlat(Control control, int yaricap = 18)
    {
        void BolgeyiGuncelle()
        {
            if (control.Width <= 0 || control.Height <= 0)
            {
                return;
            }

            var cap = yaricap * 2;
            var genislik = control.Width;
            var yukseklik = control.Height;

            using var yol = new GraphicsPath();
            yol.AddLine(0, 0, genislik - cap, 0);
            yol.AddArc(genislik - cap, 0, cap, cap, 270, 90);
            yol.AddLine(genislik, cap, genislik, yukseklik - cap);
            yol.AddArc(genislik - cap, yukseklik - cap, cap, cap, 0, 90);
            yol.AddLine(genislik - cap, yukseklik, 0, yukseklik);
            yol.CloseFigure();

            control.Region?.Dispose();
            control.Region = new Region(yol);
        }

        BolgeyiGuncelle();
        control.Resize += (_, _) => BolgeyiGuncelle();
    }

    /// <summary>
    /// "☰" menü butonuna basınca soldan kayarak gelen/giden modern menü paneli davranışı.
    /// Her ana ekran (AnaForm/DanisanAnaForm) kendi menü formunu (ProfilForm/DanisanProfilForm)
    /// bu sınıf aracılığıyla, ayrı bir pencere yerine kendi içine gömülü, kayan bir "çekmece"
    /// olarak açar/kapatır. Menünün kendi iç tasarımı (butonlar vb.) hiç değişmez — yalnızca
    /// nasıl gösterildiği değişir.
    /// </summary>
    public sealed class KayanMenu<TMenuForm> where TMenuForm : Form
    {
        private readonly Form _host;
        private readonly Func<TMenuForm> _menuOlustur;
        private readonly int _ustBosluk;
        private readonly Control? _itilecekIcerik;
        private readonly System.Windows.Forms.Timer _zamanlayici = new();
        private readonly List<Control> _disKapatmaKontrolleri = new();

        private TMenuForm? _acikMenu;
        private int _hedefX;

        /// <param name="itilecekIcerik">
        /// Verilirse, menü açılırken örtmek yerine bu kontrol (genelde ana ekranın içerik
        /// paneli) menünün genişliği kadar sağa "itilir" — modern uygulamalardaki "push"
        /// çekmece davranışı. Verilmezse eski davranış (içeriğin üzerine gelen çekmece)
        /// korunur.
        /// </param>
        public KayanMenu(Form host, Func<TMenuForm> menuOlustur, int ustBosluk = 60, Control? itilecekIcerik = null)
        {
            _host = host;
            _menuOlustur = menuOlustur;
            _ustBosluk = ustBosluk;
            _itilecekIcerik = itilecekIcerik;
            _zamanlayici.Interval = 12;
            _zamanlayici.Tick += Zamanlayici_Tick;
            host.FormClosed += (_, _) => _zamanlayici.Stop();
        }

        /// <summary>Menü kapalıysa açar, açıksa kapatır (hamburger butonunun davranışı).</summary>
        public void AcKapatToggle()
        {
            if (_acikMenu is not null)
            {
                Kapat();
                return;
            }

            var menu = _menuOlustur();
            menu.TopLevel = false;
            menu.FormBorderStyle = FormBorderStyle.None;
            menu.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Bottom;
            menu.Height = _host.ClientSize.Height - _ustBosluk;
            menu.Location = new Point(-menu.Width, _ustBosluk);
            SagKenariYuvarlat(menu);

            _host.Controls.Add(menu);
            menu.Show();
            menu.BringToFront();
            _acikMenu = menu;

            KaydirBaslat(0);
        }

        /// <summary>
        /// Menü açıkken, verilen kontrollere (form zemini, panel zeminleri gibi "boş
        /// alanlar") tıklanınca menüyü kapatır — modern uygulamalardaki "dışarı
        /// tıklayınca kapan" davranışı. Butonlar/grid gibi kendi Click/tıklama
        /// davranışı olan kontroller etkilenmez; yalnızca açıkça eklenen kontroller için
        /// (genelde bir panelin veya formun kendi boş zemini) çalışır.
        /// </summary>
        public void DisTiklamaylaKapat(params Control[] kontroller)
        {
            foreach (var kontrol in kontroller)
            {
                if (_disKapatmaKontrolleri.Contains(kontrol))
                {
                    continue;
                }

                _disKapatmaKontrolleri.Add(kontrol);
                kontrol.Click += DisAlanaTiklandi;
            }
        }

        private void DisAlanaTiklandi(object? sender, EventArgs e)
        {
            if (_acikMenu is not null)
            {
                Kapat();
            }
        }

        private void Kapat()
        {
            if (_acikMenu is null)
            {
                return;
            }

            KaydirBaslat(-_acikMenu.Width);
        }

        private void KaydirBaslat(int hedefX)
        {
            _hedefX = hedefX;
            _zamanlayici.Start();
        }

        private void Zamanlayici_Tick(object? sender, EventArgs e)
        {
            if (_acikMenu is null)
            {
                _zamanlayici.Stop();
                return;
            }

            var fark = _hedefX - _acikMenu.Left;
            if (Math.Abs(fark) <= 22)
            {
                _acikMenu.Left = _hedefX;
                IcerigiKaydir();
                _zamanlayici.Stop();

                if (_hedefX < 0)
                {
                    var kapanan = _acikMenu;
                    _acikMenu = null;
                    _host.Controls.Remove(kapanan);
                    kapanan.Dispose();
                    if (_itilecekIcerik is not null)
                    {
                        _itilecekIcerik.Left = 0;
                    }
                }
                return;
            }

            // Kenara yaklaştıkça yavaşlayan ("ease-out") bir his vermesi için adım,
            // kalan mesafenin bir kısmı kadar — ama çok küçük/yavaş kalmasın diye
            // en az 10px olacak şekilde hesaplanıyor.
            var adim = Math.Max(10, Math.Abs(fark) / 3);
            _acikMenu.Left += Math.Sign(fark) * adim;
            IcerigiKaydir();
        }

        /// <summary>
        /// İçerik panelinin sol kenarını her zaman menünün sağ kenarına bitişik tutar —
        /// menü içeri kaydıkça içerik de aynı miktarda sağa kayar ("push" hissi).
        /// </summary>
        private void IcerigiKaydir()
        {
            if (_acikMenu is not null && _itilecekIcerik is not null)
            {
                _itilecekIcerik.Left = _acikMenu.Left + _acikMenu.Width;
            }
        }
    }

    /// <summary>
    /// Bir dolgu rengine dayalı DÜZ (flat) buton görünümü sağlayan paylaşılan yardımcı —
    /// gradyan/kabartma YOK, kenarlık neredeyse hiç belli olmuyor (dolgu rengiyle aynı),
    /// yalnızca hover'da ve basılınca (pressed) tek kademe koyulaşan sade/akıcı bir renk
    /// geçişi var. Artık yalnızca İKİNCİL/gezinme butonları (DuzButon, MenuButonu) için
    /// kullanılıyor — ana aksiyon butonları "daha teknolojik/lüks" turunda tekrar
    /// degrade dolguya geçti (bkz. GradyanDolguUygula).
    /// </summary>
    private static void DuzDolguUygula(SimpleButton buton, Color renk, Color metinRengi)
    {
        buton.Font = FontButon;

        buton.Appearance.BackColor = renk;
        buton.Appearance.ForeColor = metinRengi;
        buton.Appearance.BorderColor = renk;
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseBorderColor = true;

        var hoverRenk = ControlPaint.Dark(renk, 0.08f);
        buton.AppearanceHovered.BackColor = hoverRenk;
        buton.AppearanceHovered.ForeColor = metinRengi;
        buton.AppearanceHovered.BorderColor = hoverRenk;
        buton.AppearanceHovered.Options.UseBackColor = true;
        buton.AppearanceHovered.Options.UseForeColor = true;
        buton.AppearanceHovered.Options.UseBorderColor = true;

        var basiliRenk = ControlPaint.Dark(renk, 0.16f);
        buton.AppearancePressed.BackColor = basiliRenk;
        buton.AppearancePressed.ForeColor = metinRengi;
        buton.AppearancePressed.BorderColor = basiliRenk;
        buton.AppearancePressed.Options.UseBackColor = true;
        buton.AppearancePressed.Options.UseForeColor = true;
        buton.AppearancePressed.Options.UseBorderColor = true;
    }

    /// <summary>
    /// Ana aksiyon butonları için çapraz (ForwardDiagonal) degrade dolgu — referans
    /// sayfadaki (basvuru.sancaksoft.com/asama2) parlak/"camsı" degrade CTA butonundan
    /// esinlenildi: açık bir tondan (<paramref name="baslangic"/>) kendi doygun rengine
    /// (<paramref name="bitis"/>) geçen bir degrade. Hover'da her iki uç de bir kademe
    /// aydınlanarak belirgin bir "parlama/glow" hissi verir; basılınca (pressed) ikisi de
    /// koyulaşır. Önceki turdaki dikey "kabartılmış" denemeden farkı: çapraz yön, daha
    /// açık bir başlangıç tonu ve kenarlığın bitiş rengiyle aynı (neredeyse görünmez)
    /// olması — kalın/koyu bir çerçeve yerine yalnızca rengin kendisi öne çıkıyor.
    /// </summary>
    private static void GradyanDolguUygula(SimpleButton buton, Color baslangic, Color bitis, Color metinRengi)
    {
        buton.Font = FontButon;

        buton.Appearance.BackColor = baslangic;
        buton.Appearance.BackColor2 = bitis;
        buton.Appearance.GradientMode = LinearGradientMode.ForwardDiagonal;
        buton.Appearance.ForeColor = metinRengi;
        buton.Appearance.BorderColor = bitis;
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseBorderColor = true;

        var hoverBaslangic = ControlPaint.Light(baslangic, 0.2f);
        var hoverBitis = ControlPaint.Light(bitis, 0.08f);
        buton.AppearanceHovered.BackColor = hoverBaslangic;
        buton.AppearanceHovered.BackColor2 = hoverBitis;
        buton.AppearanceHovered.GradientMode = LinearGradientMode.ForwardDiagonal;
        buton.AppearanceHovered.ForeColor = metinRengi;
        buton.AppearanceHovered.BorderColor = hoverBitis;
        buton.AppearanceHovered.Options.UseBackColor = true;
        buton.AppearanceHovered.Options.UseForeColor = true;
        buton.AppearanceHovered.Options.UseBorderColor = true;

        var basiliBaslangic = ControlPaint.Dark(baslangic, 0.1f);
        var basiliBitis = ControlPaint.Dark(bitis, 0.1f);
        buton.AppearancePressed.BackColor = basiliBaslangic;
        buton.AppearancePressed.BackColor2 = basiliBitis;
        buton.AppearancePressed.GradientMode = LinearGradientMode.ForwardDiagonal;
        buton.AppearancePressed.ForeColor = metinRengi;
        buton.AppearancePressed.BorderColor = basiliBitis;
        buton.AppearancePressed.Options.UseBackColor = true;
        buton.AppearancePressed.Options.UseForeColor = true;
        buton.AppearancePressed.Options.UseBorderColor = true;
    }

    /// <summary>
    /// AnaForm/DanisanAnaForm'daki sol üstteki "☰" menü butonu ile "Çıkış" butonu için —
    /// açık kahveden kendi tonuna geçen ince bir degrade; üzerine gelince (hover) belirgin
    /// kahve degradeye döner. KahveAcik artık orta-koyu bir ton olduğu için yazı beyaz.
    /// </summary>
    public static void MenuIkonuButonu(SimpleButton buton) =>
        GradyanDolguUygula(buton, ControlPaint.Light(KahveAcik, 0.25f), KahveAcik, Color.White);

    /// <summary>
    /// Bir ekranın tek "birincil" aksiyonu için — acı kahvenin açık tonundan kendi koyu
    /// (espresso) tonuna geçen çapraz degrade dolgu, beyaz yazı; üzerine gelince (hover)
    /// aydınlanarak "parlama" hissi verir.
    /// </summary>
    public static void BirincilButon(SimpleButton buton) =>
        GradyanDolguUygula(buton, ControlPaint.Light(KahveKoyu, 0.3f), KahveKoyu, Color.White);

    /// <summary>
    /// "Sil" gibi ikincil ama belirgin olması gereken aksiyonlar için — açık kahve tonunda
    /// bir degrade dolgu, beyaz yazı (KahveAcik artık orta-koyu bir ton). BirincilButon
    /// (koyu espresso dolgulu) ile aynı ekranda kullanıldığında, hangi aksiyonun "ana"
    /// hangisinin "dikkatli kullanılması gereken ikincil" aksiyon olduğu — artık farklı
    /// bir renkle değil, AYNI kahve ailesinin açık/koyu uçlarıyla ayırt edilir.
    /// </summary>
    public static void IkincilButon(SimpleButton buton) =>
        GradyanDolguUygula(buton, ControlPaint.Light(KahveAcik, 0.3f), KahveAcik, Color.White);

    /// <summary>
    /// "İptal"/"Geri" gibi düşük öncelikli aksiyonlar için — dolgusuz, krem zemine
    /// yakın, ince/yumuşak kenarlıklı "sade" (ghost/metin) buton görünümü — Claude'un
    /// kendi ikincil butonlarındaki gibi: düz zemin + çok hafif kenarlık, ağır bir
    /// kenarlık/gölge yok.
    /// </summary>
    public static void DuzButon(SimpleButton buton)
    {
        var kenarRengi = Color.FromArgb(225, 220, 208);

        buton.Font = FontButon;

        buton.Appearance.BackColor = Krem;
        buton.Appearance.ForeColor = MetinKoyu;
        buton.Appearance.BorderColor = kenarRengi;
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseBorderColor = true;

        buton.AppearanceHovered.BackColor = Color.FromArgb(240, 235, 224);
        buton.AppearanceHovered.ForeColor = MetinKoyu;
        buton.AppearanceHovered.BorderColor = kenarRengi;
        buton.AppearanceHovered.Options.UseBackColor = true;
        buton.AppearanceHovered.Options.UseForeColor = true;
        buton.AppearanceHovered.Options.UseBorderColor = true;

        buton.AppearancePressed.BackColor = Color.FromArgb(230, 224, 210);
        buton.AppearancePressed.ForeColor = MetinKoyu;
        buton.AppearancePressed.BorderColor = kenarRengi;
        buton.AppearancePressed.Options.UseBackColor = true;
        buton.AppearancePressed.Options.UseForeColor = true;
        buton.AppearancePressed.Options.UseBorderColor = true;
    }

    /// <summary>
    /// ProfilForm/DanisanProfilForm gibi "menü" ekranlarındaki gezinme butonları için —
    /// kenarlıksız, hafif renk tonlu düz bir "satır/kart" görünümü verir. Fare üzerine
    /// geldiğinde (hover) rengi koyu kahve tonuna döner, yazı beyaza geçer.
    ///
    /// NOT (Faz 5 — kahve teması): <paramref name="pembe"/> parametresi artık görsel bir
    /// fark yaratmıyor (bkz. PanelUygula'daki aynı not) — yalnızca mevcut çağrı
    /// noktalarını değiştirmeden bırakmak için korundu.
    /// </summary>
    public static void MenuButonu(SimpleButton buton, bool pembe = false)
    {
        var normalRenk = KahveAcik;
        var vurguRenk = KahveKoyu;

        buton.Font = FontButon;

        buton.Appearance.BackColor = normalRenk;
        buton.Appearance.ForeColor = Color.White;
        buton.Appearance.BorderColor = normalRenk;
        buton.Appearance.Options.UseBackColor = true;
        buton.Appearance.Options.UseForeColor = true;
        buton.Appearance.Options.UseBorderColor = true;

        buton.AppearanceHovered.BackColor = vurguRenk;
        buton.AppearanceHovered.ForeColor = Color.White;
        buton.AppearanceHovered.BorderColor = vurguRenk;
        buton.AppearanceHovered.Options.UseBackColor = true;
        buton.AppearanceHovered.Options.UseForeColor = true;
        buton.AppearanceHovered.Options.UseBorderColor = true;

        var basiliRenk = ControlPaint.Dark(vurguRenk, 0.1f);
        buton.AppearancePressed.BackColor = basiliRenk;
        buton.AppearancePressed.ForeColor = Color.White;
        buton.AppearancePressed.BorderColor = basiliRenk;
        buton.AppearancePressed.Options.UseBackColor = true;
        buton.AppearancePressed.Options.UseForeColor = true;
        buton.AppearancePressed.Options.UseBorderColor = true;
    }

    /// <summary>DevExpress GridView kullanan ekranlar için grid başlık/seçim renklerini ayarlar.</summary>
    public static void GridTemasiUygula(GridView view)
    {
        view.Appearance.HeaderPanel.BackColor = KahveAcik;
        view.Appearance.HeaderPanel.ForeColor = Color.White;
        view.Appearance.HeaderPanel.Options.UseBackColor = true;
        view.Appearance.HeaderPanel.Options.UseForeColor = true;

        view.Appearance.SelectedRow.BackColor = KahveAcik;
        view.Appearance.SelectedRow.ForeColor = Color.White;
        view.Appearance.SelectedRow.Options.UseBackColor = true;
        view.Appearance.SelectedRow.Options.UseForeColor = true;

        view.Appearance.FocusedRow.BackColor = KahveKoyu;
        view.Appearance.FocusedRow.ForeColor = Color.White;
        view.Appearance.FocusedRow.Options.UseBackColor = true;
        view.Appearance.FocusedRow.Options.UseForeColor = true;
    }

    /// <summary>DanisanDetayForm gibi standart WinForms DataGridView kullanan ekranlar için.</summary>
    public static void DataGridViewTemasiUygula(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.GridColor = KahveAcik;
        grid.ColumnHeadersDefaultCellStyle.BackColor = KahveAcik;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.DefaultCellStyle.SelectionBackColor = KahveAcik;
        grid.DefaultCellStyle.SelectionForeColor = Color.White;
    }

    // NOT (kullanıcı isteği — "paylaşımlara notlara raporlara çift tıklayınca açılma
    // özelliğini tüm profillere entegre et ... çift tıklama değil solda tamamını açmak
    // için bir buton olsun"): Dar grid sütunlarında kırpılan uzun metinlerin (günlük
    // kaydı/paylaşım metni, seans notu, rapor özeti) tamamını görmek için, çift tıklama
    // yerine her satırın EN SOLUNDA "Aç" yazılı bir buton kullanılıyor. Bu iki yardımcı
    // metot (DevExpress GridView ve standart WinForms DataGridView için ayrı ayrı),
    // DanisanAnaForm, PaylasimOzetForm, RaporOzetForm, SeansListesiForm ve
    // DanisanDetayForm'da TUTARLI şekilde kullanılır — her formda aynı görünüm/davranış.

    /// <summary>
    /// DevExpress GridView kullanan bir ekranda, en sola "Aç" yazılı bir buton sütunu
    /// ekler (zaten ekliyse tekrar oluşturmaz, yalnızca en sola taşır — bu sayede
    /// DataSource her yenilendiğinde güvenle tekrar çağrılabilir). Butona tıklanınca,
    /// tıklanan satırın GridView satır indeksiyle <paramref name="tiklandiginda"/>
    /// çağrılır; her form, kendi satır tipine göre (GridView.GetRow(rowHandle) ile)
    /// tam içeriği okuyup göstermekten sorumludur.
    ///
    /// NOT: Gerçek bir ColumnEdit/RepositoryItemButtonEdit yerine, sadeliği ve her
    /// DevExpress sürümünde çalışacağından emin olmak için kasıtlı olarak basit bir
    /// yaklaşım kullanılıyor: "Aç" yazısı, buton görünümü veren bir metin rengi/altı
    /// çizili fontla boyanmış, salt görüntü amaçlı bir sütun; tıklama ise
    /// GridView.RowCellClick ile yakalanıyor (satır odağı Editable=false olsa da
    /// değişir, bu yüzden ek bir "her zaman göster" ayarına gerek yok).
    /// </summary>
    public static void AcButonuSutunuEkle(GridView gridView, Action<int> tiklandiginda)
    {
        const string alanAdi = "__AcButonu";

        if (gridView.Columns[alanAdi] is not { } sutun)
        {
            sutun = gridView.Columns.AddField(alanAdi);
            sutun.UnboundType = DevExpress.Data.UnboundColumnType.String;
            sutun.Caption = "";
            sutun.OptionsColumn.AllowEdit = false;
            sutun.OptionsColumn.AllowSort = DevExpress.Utils.DefaultBoolean.False;
            sutun.OptionsColumn.AllowGroup = DevExpress.Utils.DefaultBoolean.False;
            sutun.OptionsColumn.FixedWidth = true;
            sutun.Width = 50;
            sutun.MinWidth = 50;

            sutun.AppearanceCell.ForeColor = KahveKoyu;
            sutun.AppearanceCell.Font = new Font("Segoe UI Semibold", 9f, FontStyle.Bold | FontStyle.Underline);
            sutun.AppearanceCell.Options.UseForeColor = true;
            sutun.AppearanceCell.Options.UseFont = true;
            sutun.AppearanceCell.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Center;
            sutun.AppearanceCell.Options.UseTextOptions = true;

            // Unbound sütunun gerçek bir veri alanı yok — her hücre için sabit "Aç"
            // metnini bu olayla veriyoruz.
            gridView.CustomUnboundColumnData += (_, e) =>
            {
                if (e.IsGetData && e.Column == sutun)
                {
                    e.Value = "Aç";
                }
            };

            gridView.RowCellClick += (_, e) =>
            {
                if (e.Column == sutun)
                {
                    tiklandiginda(e.RowHandle);
                }
            };
        }

        sutun.VisibleIndex = 0; // her zaman en solda
        sutun.Visible = true;
    }

    /// <summary>
    /// Bir DataGridView'a CellContentClick aboneliğinin yalnızca bir kez eklendiğini
    /// izlemek için (bkz. AcButonuSutunuEkle(DataGridView, ...) içindeki NOT).
    /// </summary>
    private static readonly HashSet<DataGridView> _acButonuDinleyicisiEklenmisGridler = new();

    /// <summary>
    /// Standart WinForms DataGridView (DevExpress'e çevrilmemiş DanisanDetayForm gibi
    /// ekranlar) için yukarıdakinin karşılığı: en sola "Aç" yazılı bir
    /// DataGridViewButtonColumn ekler (zaten ekliyse tekrar oluşturmaz).
    ///
    /// NOT: WinForms DataGridView, AutoGenerateColumns=true (varsayılan, bu projede
    /// değiştirilmiyor) olduğunda DataSource her atandığında TÜM sütunları siler ve
    /// sıfırdan yeniden oluşturur (DevExpress GridView'ın aksine — orada sütunlar
    /// DataSource yenilense de kalıcıdır). Bu yüzden buton sütunu her ekran
    /// yenilemesinde (KayitlariYenile/RaporlariYenile çağrıldığında) yeniden eklenir.
    /// CellContentClick olayının da her seferinde TEKRAR abone olup aynı tıklamanın
    /// callback'i birden çok kez tetiklemesini önlemek için, bu abonelik grid başına
    /// yalnızca BİR KEZ yapılır (bkz. _acButonuDinleyicisiEklenmisGridler).
    /// </summary>
    public static void AcButonuSutunuEkle(DataGridView grid, Action<int> tiklandiginda)
    {
        const string sutunAdi = "__AcButonu";

        if (grid.Columns[sutunAdi] is not { } sutun)
        {
            sutun = new DataGridViewButtonColumn
            {
                Name = sutunAdi,
                HeaderText = "",
                Text = "Aç",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 50,
                Resizable = DataGridViewTriState.False,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            grid.Columns.Insert(0, sutun);
        }
        else if (sutun.DisplayIndex != 0)
        {
            sutun.DisplayIndex = 0;
        }

        if (_acButonuDinleyicisiEklenmisGridler.Add(grid))
        {
            grid.CellContentClick += (_, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == sutunAdi)
                {
                    tiklandiginda(e.RowIndex);
                }
            };
        }
    }

    /// <summary>
    /// Uzun bir metni, kaydırma çubuklu salt-okunur bir pencerede gösteren paylaşılan
    /// yardımcı — paylaşımlar/notlar/raporlar için eklenen "Aç" butonlarının hepsi bu
    /// ortak pencereyi kullanır (bkz. AcButonuSutunuEkle).
    /// </summary>
    public static void TamMetniGoster(string baslik, string icerik, IWin32Window? sahip = null)
    {
        using var detayForm = new XtraForm
        {
            Text = baslik,
            Width = 520,
            Height = 420,
            StartPosition = sahip is null ? FormStartPosition.CenterScreen : FormStartPosition.CenterParent,
            MinimizeBox = false,
            MaximizeBox = false
        };
        FormuUygula(detayForm);

        var kutu = new MemoEdit
        {
            Dock = DockStyle.Fill,
            Text = icerik
        };
        kutu.Properties.ReadOnly = true;
        kutu.Properties.ScrollBars = ScrollBars.Vertical;
        kutu.Properties.Appearance.Font = new Font("Segoe UI Semibold", 10f);
        kutu.Properties.Appearance.Options.UseFont = true;

        detayForm.Controls.Add(kutu);
        if (sahip is null)
        {
            detayForm.ShowDialog();
        }
        else
        {
            detayForm.ShowDialog(sahip);
        }
    }
}
