using System.Drawing.Printing;
using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Bir danışanın detayını, günlük kayıtlarını (her biri AI tarafından analiz edilmiş
/// duygu etiketiyle birlikte) ve geçmiş haftalık raporlarını gösteren ekran. Ayrıca yeni
/// günlük kaydı eklemeyi ve yeni haftalık rapor (AI özetiyle) oluşturmayı sağlar.
///
/// NOT (DevExpress): Alttaki iki DataGridView, GridControl ile; "AI Yorumu" ve
/// "Rapor Özeti" metinlerinin gösterildiği alanlar isterseniz DevExpress MemoEdit ile
/// değiştirilebilir.
/// </summary>
public class DanisanDetayForm : XtraForm
{
    private readonly Kullanici _girisYapan;
    private readonly Danisan _danisan;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly LabelControl _baslikEtiketi = new();
    private readonly DataGridView _kayitGrid = new();
    private readonly DataGridView _raporGrid = new();
    private readonly SimpleButton _yeniKayitButonu = new();
    private readonly SimpleButton _kayitSilButonu = new();
    private readonly SimpleButton _raporOlusturButonu = new();
    private readonly SimpleButton _raporSilButonu = new();
    private readonly SimpleButton _raporYazdirButonu = new();
    private readonly SimpleButton _geriButonu = new();
    private readonly LabelControl _durumEtiketi = new();

    public DanisanDetayForm(Kullanici girisYapan, Danisan danisan, GunlukKaydiService gunlukKaydiService, RaporServisi raporServisi)
    {
        _girisYapan = girisYapan;
        _danisan = danisan;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;

        KontrolleriOlustur();
        KayitlariYenile();
        RaporlariYenile();
    }

    private sealed record KayitSatiri(int Id, DateTime Tarih, string Metin, string? AiEtiket, double? AiGuven, string? AiYorum);
    private sealed record RaporSatiri(int Id, DateTime Baslangic, DateTime Bitis, double OrtalamaPuan, string Ozet);

    private void KontrolleriOlustur()
    {
        Text = $"Danışan Detayı — {_danisan.AdSoyad}";
        Width = 820;
        Height = 650;
        StartPosition = FormStartPosition.CenterParent;
        Tema.FormuUygula(this);

        _baslikEtiketi.Text = $"{_danisan.AdSoyad}  (Yaş: {_danisan.Yas})   Tel: {_danisan.Telefon}   E-posta: {_danisan.Email}";
        _baslikEtiketi.Location = new Point(20, 15);
        Tema.EtiketUygula(_baslikEtiketi);
        _baslikEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 10f, FontStyle.Bold);

        var gunlukBaslik = new LabelControl { Text = "Günlük Kayıtları:  (tamamını görmek için soldaki \"Aç\" butonuna tıklayın)", Location = new Point(20, 45) };
        Tema.EtiketUygula(gunlukBaslik);

        _kayitGrid.Location = new Point(20, 70);
        _kayitGrid.Width = 760;
        _kayitGrid.Height = 220;
        _kayitGrid.ReadOnly = true;
        _kayitGrid.AllowUserToAddRows = false;
        _kayitGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Tema.DataGridViewTemasiUygula(_kayitGrid);

        _yeniKayitButonu.Text = "Yeni Günlük Kaydı Ekle";
        _yeniKayitButonu.Location = new Point(20, 300);
        _yeniKayitButonu.Width = 200;
        _yeniKayitButonu.Click += YeniKayitButonu_Click;
        Tema.BirincilButon(_yeniKayitButonu);

        _kayitSilButonu.Text = "Seçili Kaydı Sil";
        _kayitSilButonu.Location = new Point(230, 300);
        _kayitSilButonu.Width = 150;
        Tema.IkincilButon(_kayitSilButonu);
        _kayitSilButonu.Click += KayitSilButonu_Click;
        _kayitSilButonu.Enabled = _girisYapan.DanisanSilebilirMi();
        if (!_kayitSilButonu.Enabled)
        {
            var kayitSilToolTip = new ToolTip();
            kayitSilToolTip.SetToolTip(_kayitSilButonu, $"{_girisYapan.RolAdi} rolündeki kullanıcılar günlük kaydı silemez.");
        }

        var raporBaslik = new LabelControl { Text = "Haftalık Raporlar:  (tamamını görmek için soldaki \"Aç\" butonuna tıklayın)", Location = new Point(20, 345) };
        Tema.EtiketUygula(raporBaslik);

        _raporGrid.Location = new Point(20, 370);
        _raporGrid.Width = 760;
        _raporGrid.Height = 150;
        _raporGrid.ReadOnly = true;
        _raporGrid.AllowUserToAddRows = false;
        _raporGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        Tema.DataGridViewTemasiUygula(_raporGrid);

        _raporOlusturButonu.Text = "Son 7 Gün İçin Haftalık Rapor Oluştur (AI)";
        _raporOlusturButonu.Location = new Point(20, 530);
        _raporOlusturButonu.Width = 280;
        _raporOlusturButonu.Click += RaporOlusturButonu_Click;
        Tema.BirincilButon(_raporOlusturButonu);

        _raporSilButonu.Text = "Seçili Raporu Sil";
        _raporSilButonu.Location = new Point(310, 530);
        _raporSilButonu.Width = 140;
        Tema.IkincilButon(_raporSilButonu);
        _raporSilButonu.Click += RaporSilButonu_Click;
        _raporSilButonu.Enabled = _girisYapan.DanisanSilebilirMi();
        if (!_raporSilButonu.Enabled)
        {
            var raporSilToolTip = new ToolTip();
            raporSilToolTip.SetToolTip(_raporSilButonu, $"{_girisYapan.RolAdi} rolündeki kullanıcılar haftalık raporu silemez.");
        }

        _durumEtiketi.Location = new Point(460, 535);
        Tema.EtiketUygula(_durumEtiketi);
        _durumEtiketi.Appearance.ForeColor = Color.DarkBlue;
        _durumEtiketi.Appearance.Options.UseForeColor = true;

        // NOT (opsiyonel/bonus madde): Ayrı bir DevExpress Reporting (XtraReport)
        // bağımlılığı eklemeden, föyde de izin verilen daha basit bir yol:
        // System.Drawing.Printing.PrintDocument ile tek sayfalık bir çıktı çizip
        // Windows'un yerleşik yazdırma önizlemesini açıyoruz. Önizlemedeki yazıcı
        // listesinden "Microsoft Print to PDF" seçilerek rapor doğrudan PDF'e de
        // aktarılabilir (bkz. RaporYazdirButonu_Click / RaporSayfasiCiz).
        _raporYazdirButonu.Text = "Seçili Raporu Yazdır / PDF'e Aktar";
        _raporYazdirButonu.Location = new Point(20, 565);
        _raporYazdirButonu.Width = 230;
        Tema.DuzButon(_raporYazdirButonu);
        _raporYazdirButonu.Click += RaporYazdirButonu_Click;

        _geriButonu.Text = "Geri";
        _geriButonu.Location = new Point(700, 15);
        _geriButonu.Width = 90;
        Tema.DuzButon(_geriButonu);
        _geriButonu.Click += (_, _) => Close();

        Controls.Add(_baslikEtiketi);
        Controls.Add(gunlukBaslik);
        Controls.Add(_kayitGrid);
        Controls.Add(_yeniKayitButonu);
        Controls.Add(_kayitSilButonu);
        Controls.Add(raporBaslik);
        Controls.Add(_raporGrid);
        Controls.Add(_raporOlusturButonu);
        Controls.Add(_raporSilButonu);
        Controls.Add(_raporYazdirButonu);
        Controls.Add(_durumEtiketi);
        Controls.Add(_geriButonu);
    }

    private void KayitlariYenile()
    {
        // NOT: Metin/AiYorum burada KISALTILMIYOR — tam hali kayıt satırında tutulur.
        // Grid dar olduğu için ekranda kırpılmış görünebilir; tamamını okumak için
        // kullanıcı soldaki "Aç" butonuna tıklar (bkz. KayitAcButonuTiklandi).
        var kayitlar = _gunlukKaydiService.DanisaninKayitlari(_danisan.Id)
            .Select(k => new KayitSatiri(
                k.Id,
                k.Tarih,
                k.Metin,
                k.AiDuyguSonucu.HasValue ? EnumGosterim.Metin(k.AiDuyguSonucu.Value) : null,
                k.AiGuvenSkoru,
                k.AiYorumu ?? ""))
            .ToList();
        _kayitGrid.DataSource = kayitlar;

        // NOT: Sütun başlıkları varsayılan olarak alan adlarından, Türkçe karakter/boşluk
        // içermeden üretiliyor; burada doğru Türkçe metinle gösterilmesi için düzeltiliyor.
        if (_kayitGrid.Columns[nameof(KayitSatiri.AiEtiket)] is { } aiEtiketSutunu)
        {
            aiEtiketSutunu.HeaderText = "AI Etiketi";
        }
        if (_kayitGrid.Columns[nameof(KayitSatiri.AiGuven)] is { } aiGuvenSutunu)
        {
            aiGuvenSutunu.HeaderText = "AI Güven";
        }
        if (_kayitGrid.Columns[nameof(KayitSatiri.AiYorum)] is { } aiYorumSutunu)
        {
            aiYorumSutunu.HeaderText = "AI Yorumu";
        }

        Tema.AcButonuSutunuEkle(_kayitGrid, KayitAcButonuTiklandi);
    }

    private void RaporlariYenile()
    {
        var raporlar = _raporServisi.DanisaninRaporlari(_danisan.Id)
            .Select(r => new RaporSatiri(r.Id, r.BaslangicTarihi, r.BitisTarihi, r.OrtalamaDuyguPuani, r.OzetMetni))
            .ToList();
        _raporGrid.DataSource = raporlar;

        if (_raporGrid.Columns[nameof(RaporSatiri.Baslangic)] is { } baslangicSutunu)
        {
            baslangicSutunu.HeaderText = "Başlangıç";
        }
        if (_raporGrid.Columns[nameof(RaporSatiri.Bitis)] is { } bitisSutunu)
        {
            bitisSutunu.HeaderText = "Bitiş";
        }
        if (_raporGrid.Columns[nameof(RaporSatiri.OrtalamaPuan)] is { } puanSutunu)
        {
            puanSutunu.HeaderText = "Ortalama Puan";
        }
        if (_raporGrid.Columns[nameof(RaporSatiri.Ozet)] is { } ozetSutunu)
        {
            ozetSutunu.HeaderText = "Özet";
        }

        Tema.AcButonuSutunuEkle(_raporGrid, RaporAcButonuTiklandi);
    }

    /// <summary>
    /// Kullanıcı isteği — "paylaşımlara notlara raporlara çift tıklayınca açılma
    /// özelliğini tüm profillere entegre et ... solda tamamını açmak için bir buton
    /// olsun": Soldaki "Aç" butonuna tıklandığında, hücredeki kırpılmış metin yerine
    /// hem danışanın yazdığı tam metni hem de AI yorumunun tamamını ayrı bir pencerede gösterir.
    /// </summary>
    private void KayitAcButonuTiklandi(int satirIndeksi)
    {
        if (satirIndeksi < 0 || _kayitGrid.Rows[satirIndeksi].DataBoundItem is not KayitSatiri satir)
        {
            return;
        }

        var icerik =
            $"Tarih: {satir.Tarih:dd.MM.yyyy HH:mm}\r\n\r\n" +
            $"Danışanın yazdığı metin:\r\n{satir.Metin}\r\n\r\n" +
            $"AI duygu etiketi: {satir.AiEtiket ?? "-"}  (güven: {satir.AiGuven?.ToString("0.00") ?? "-"})\r\n\r\n" +
            $"AI yorumu:\r\n{(string.IsNullOrWhiteSpace(satir.AiYorum) ? "(yok)" : satir.AiYorum)}";

        Tema.TamMetniGoster("Günlük Kaydı Detayı", icerik, this);
    }

    /// <summary>Soldaki "Aç" butonuna tıklandığında, seçili haftalık raporun tam özet metnini gösterir.</summary>
    private void RaporAcButonuTiklandi(int satirIndeksi)
    {
        if (satirIndeksi < 0 || _raporGrid.Rows[satirIndeksi].DataBoundItem is not RaporSatiri satir)
        {
            return;
        }

        var icerik =
            $"Dönem: {satir.Baslangic:dd.MM.yyyy} — {satir.Bitis:dd.MM.yyyy}\r\n" +
            $"Ortalama duygu puanı: {satir.OrtalamaPuan}\r\n\r\n" +
            $"Özet:\r\n{satir.Ozet}";

        Tema.TamMetniGoster("Haftalık Rapor Detayı", icerik, this);
    }

    private void YeniKayitButonu_Click(object? sender, EventArgs e)
    {
        using var ekleForm = new GunlukKayitEkleForm(_gunlukKaydiService, _danisan.Id);
        if (ekleForm.ShowDialog(this) == DialogResult.OK)
        {
            KayitlariYenile();
        }
    }

    /// <summary>
    /// Günlük kayıtları listesinde seçili satırı siler. Danışan silmeyle aynı yetki
    /// kuralı geçerlidir: stajyerler günlük kaydı silemez (buton zaten bu durumda pasif).
    /// </summary>
    private void KayitSilButonu_Click(object? sender, EventArgs e)
    {
        if (_kayitGrid.CurrentRow?.DataBoundItem is not KayitSatiri satir)
        {
            MessageBox.Show("Lütfen listeden bir günlük kaydı seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(
            $"{satir.Tarih:dd.MM.yyyy HH:mm} tarihli günlük kaydını silmek istediğinize emin misiniz?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _gunlukKaydiService.KayitSil(satir.Id, _girisYapan);
            KayitlariYenile();
        }
        catch (InvalidOperationException hata)
        {
            MessageBox.Show(hata.Message, "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (GecersizGunlukKaydiException hata)
        {
            MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Haftalık raporlar listesinde seçili satırı tamamen siler. Günlük kaydın aksine
    /// burada "sadece AI kısmını temizle" seçeneği yoktur, çünkü raporun tamamı AI
    /// tarafından üretilir — silinecek ayrı bir "danışan metni" yoktur. Aynı yetki
    /// kuralı geçerlidir: stajyerler silemez (buton zaten bu durumda pasif).
    /// </summary>
    private void RaporSilButonu_Click(object? sender, EventArgs e)
    {
        if (_raporGrid.CurrentRow?.DataBoundItem is not RaporSatiri satir)
        {
            MessageBox.Show("Lütfen listeden bir haftalık rapor seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(
            $"{satir.Baslangic:dd.MM.yyyy} — {satir.Bitis:dd.MM.yyyy} dönemine ait haftalık raporu silmek istediğinize emin misiniz?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _raporServisi.RaporSil(satir.Id, _girisYapan);
            RaporlariYenile();
        }
        catch (InvalidOperationException hata)
        {
            MessageBox.Show(hata.Message, "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (GecersizGunlukKaydiException hata)
        {
            MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    /// <summary>
    /// Seçili haftalık raporu basit bir sayfaya çizip Windows'un yazdırma önizlemesini
    /// açar (bkz. RaporSayfasiCiz). Önizlemedeki yazıcı listesinden "Microsoft Print to
    /// PDF" seçilerek rapor PDF dosyası olarak da kaydedilebilir.
    /// </summary>
    private void RaporYazdirButonu_Click(object? sender, EventArgs e)
    {
        if (_raporGrid.CurrentRow?.DataBoundItem is not RaporSatiri satir)
        {
            MessageBox.Show("Lütfen listeden bir haftalık rapor seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var belge = new PrintDocument
        {
            DocumentName = $"Haftalik_Rapor_{_danisan.AdSoyad}_{satir.Baslangic:yyyyMMdd}"
        };
        belge.PrintPage += (_, args) => RaporSayfasiCiz(args, satir);

        using var onizleme = new PrintPreviewDialog
        {
            Document = belge,
            Width = 800,
            Height = 700,
            StartPosition = FormStartPosition.CenterParent
        };
        onizleme.ShowDialog(this);
    }

    /// <summary>Seçili haftalık raporun bir yazdırma sayfasına nasıl çizileceğini tanımlar.</summary>
    private void RaporSayfasiCiz(PrintPageEventArgs e, RaporSatiri satir)
    {
        var grafik = e.Graphics;
        if (grafik is null)
        {
            return;
        }

        using var baslikFontu = new Font("Segoe UI", 16, FontStyle.Bold);
        using var altBaslikFontu = new Font("Segoe UI", 11, FontStyle.Bold);
        using var normalFont = new Font("Segoe UI", 10);

        float x = e.MarginBounds.Left;
        float y = e.MarginBounds.Top;
        float genislik = e.MarginBounds.Width;

        grafik.DrawString("Haftalık Duygu Takip Raporu", baslikFontu, Brushes.Black, x, y);
        y += baslikFontu.GetHeight(grafik) + 10;

        grafik.DrawString($"Danışan: {_danisan.AdSoyad}", altBaslikFontu, Brushes.Black, x, y);
        y += altBaslikFontu.GetHeight(grafik) + 4;

        grafik.DrawString($"Dönem: {satir.Baslangic:dd.MM.yyyy} — {satir.Bitis:dd.MM.yyyy}", normalFont, Brushes.Black, x, y);
        y += normalFont.GetHeight(grafik) + 4;

        grafik.DrawString($"Ortalama duygu puanı: {satir.OrtalamaPuan}", normalFont, Brushes.Black, x, y);
        y += normalFont.GetHeight(grafik) + 14;

        grafik.DrawString("Özet:", altBaslikFontu, Brushes.Black, x, y);
        y += altBaslikFontu.GetHeight(grafik) + 4;

        var ozetAlani = new RectangleF(x, y, genislik, e.MarginBounds.Bottom - y);
        grafik.DrawString(satir.Ozet, normalFont, Brushes.Black, ozetAlani);
    }

    private async void RaporOlusturButonu_Click(object? sender, EventArgs e)
    {
        _raporOlusturButonu.Enabled = false;
        _durumEtiketi.Text = "Rapor oluşturuluyor (yapay zeka API çağrısı yapılıyor)...";
        try
        {
            var bitis = DateTime.Today.AddDays(1);
            var baslangic = bitis.AddDays(-7);
            await _raporServisi.HaftalikRaporOlustur(_danisan.Id, baslangic, bitis);
            RaporlariYenile();
            _durumEtiketi.Text = "Rapor oluşturuldu.";
        }
        catch (GecersizGunlukKaydiException hata)
        {
            _durumEtiketi.Text = "";
            MessageBox.Show(hata.Message, "Rapor Oluşturulamadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (YapayZekaServisiException hata)
        {
            _durumEtiketi.Text = "";
            MessageBox.Show(
                $"Yapay zeka servisine ulaşılamadı: {hata.Message}\n\n" +
                "Gemini API anahtarınızın appsettings.json içinde doğru girildiğinden emin olun.",
                "AI Servis Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            _raporOlusturButonu.Enabled = true;
        }
    }
}
