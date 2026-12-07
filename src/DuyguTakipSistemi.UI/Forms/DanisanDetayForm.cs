using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;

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
public class DanisanDetayForm : Form
{
    private readonly Danisan _danisan;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly Label _baslikEtiketi = new();
    private readonly DataGridView _kayitGrid = new();
    private readonly DataGridView _raporGrid = new();
    private readonly Button _yeniKayitButonu = new();
    private readonly Button _raporOlusturButonu = new();
    private readonly Label _durumEtiketi = new();

    public DanisanDetayForm(Danisan danisan, GunlukKaydiService gunlukKaydiService, RaporServisi raporServisi)
    {
        _danisan = danisan;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;

        KontrolleriOlustur();
        KayitlariYenile();
        RaporlariYenile();
    }

    private sealed record KayitSatiri(int Id, DateTime Tarih, string Metin, string? AiEtiket, double? AiGuven, string? AiYorum);
    private sealed record RaporSatiri(DateTime Baslangic, DateTime Bitis, double OrtalamaPuan, string Ozet);

    private void KontrolleriOlustur()
    {
        Text = $"Danışan Detayı — {_danisan.AdSoyad}";
        Width = 820;
        Height = 620;
        StartPosition = FormStartPosition.CenterParent;

        _baslikEtiketi.Text = $"{_danisan.AdSoyad}  (Yaş: {_danisan.Yas})   Tel: {_danisan.Telefon}   E-posta: {_danisan.Email}";
        _baslikEtiketi.Location = new Point(20, 15);
        _baslikEtiketi.AutoSize = true;
        _baslikEtiketi.Font = new Font(_baslikEtiketi.Font.FontFamily, 10, FontStyle.Bold);

        var gunlukBaslik = new Label { Text = "Günlük Kayıtları:", Location = new Point(20, 45), AutoSize = true };

        _kayitGrid.Location = new Point(20, 70);
        _kayitGrid.Width = 760;
        _kayitGrid.Height = 220;
        _kayitGrid.ReadOnly = true;
        _kayitGrid.AllowUserToAddRows = false;
        _kayitGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _yeniKayitButonu.Text = "Yeni Günlük Kaydı Ekle";
        _yeniKayitButonu.Location = new Point(20, 300);
        _yeniKayitButonu.Width = 200;
        _yeniKayitButonu.Click += YeniKayitButonu_Click;

        var raporBaslik = new Label { Text = "Haftalık Raporlar:", Location = new Point(20, 345), AutoSize = true };

        _raporGrid.Location = new Point(20, 370);
        _raporGrid.Width = 760;
        _raporGrid.Height = 150;
        _raporGrid.ReadOnly = true;
        _raporGrid.AllowUserToAddRows = false;
        _raporGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _raporOlusturButonu.Text = "Son 7 Gün İçin Haftalık Rapor Oluştur (AI)";
        _raporOlusturButonu.Location = new Point(20, 530);
        _raporOlusturButonu.Width = 280;
        _raporOlusturButonu.Click += RaporOlusturButonu_Click;

        _durumEtiketi.Location = new Point(320, 535);
        _durumEtiketi.AutoSize = true;
        _durumEtiketi.ForeColor = Color.DarkBlue;

        Controls.Add(_baslikEtiketi);
        Controls.Add(gunlukBaslik);
        Controls.Add(_kayitGrid);
        Controls.Add(_yeniKayitButonu);
        Controls.Add(raporBaslik);
        Controls.Add(_raporGrid);
        Controls.Add(_raporOlusturButonu);
        Controls.Add(_durumEtiketi);
    }

    private void KayitlariYenile()
    {
        var kayitlar = _gunlukKaydiService.DanisaninKayitlari(_danisan.Id)
            .Select(k => new KayitSatiri(k.Id, k.Tarih, Kisalt(k.Metin), k.AiDuyguSonucu?.ToString(), k.AiGuvenSkoru, k.AiYorumu))
            .ToList();
        _kayitGrid.DataSource = kayitlar;
    }

    private void RaporlariYenile()
    {
        var raporlar = _raporServisi.DanisaninRaporlari(_danisan.Id)
            .Select(r => new RaporSatiri(r.BaslangicTarihi, r.BitisTarihi, r.OrtalamaDuyguPuani, Kisalt(r.OzetMetni)))
            .ToList();
        _raporGrid.DataSource = raporlar;
    }

    private static string Kisalt(string metin) => metin.Length > 80 ? metin[..80] + "…" : metin;

    private void YeniKayitButonu_Click(object? sender, EventArgs e)
    {
        using var ekleForm = new GunlukKayitEkleForm(_gunlukKaydiService, _danisan.Id);
        if (ekleForm.ShowDialog(this) == DialogResult.OK)
        {
            KayitlariYenile();
        }
    }

    private async void RaporOlusturButonu_Click(object? sender, EventArgs e)
    {
        _raporOlusturButonu.Enabled = false;
        _durumEtiketi.Text = "Rapor oluşturuluyor (Gemini API çağrısı yapılıyor)...";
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
