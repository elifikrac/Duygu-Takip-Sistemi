using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Exceptions;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Giriş yapan psikolog/stajyere bağlı danışanların listesi. Temel CRUD akışının
/// (listele / ekle / sil / detaya git) toplandığı ekran.
///
/// NOT (DevExpress): Buradaki DataGridView, Visual Studio'da DevExpress'in
/// GridControl + GridView kontrolüyle değiştirilmelidir — föyde özellikle istenen
/// DevExpress bileşeni budur. KURULUM-REHBERI.md'de adım adım anlatılıyor.
/// </summary>
public class DanisanListesiForm : Form
{
    private readonly Kullanici _girisYapan;
    private readonly int _psikologId;
    private readonly DanisanService _danisanService;
    private readonly GunlukKaydiService _gunlukKaydiService;
    private readonly RaporServisi _raporServisi;

    private readonly DataGridView _grid = new();
    private readonly Button _ekleButonu = new();
    private readonly Button _silButonu = new();
    private readonly Button _detayButonu = new();
    private readonly Button _geriButonu = new();

    private List<Danisan> _mevcutListe = new();

    public DanisanListesiForm(
        Kullanici girisYapan,
        int psikologId,
        DanisanService danisanService,
        GunlukKaydiService gunlukKaydiService,
        RaporServisi raporServisi)
    {
        _girisYapan = girisYapan;
        _psikologId = psikologId;
        _danisanService = danisanService;
        _gunlukKaydiService = gunlukKaydiService;
        _raporServisi = raporServisi;

        KontrolleriOlustur();
        ListeyiYenile();
    }

    private sealed record DanisanSatiri(int Id, string AdSoyad, int Yas, string Telefon, string Email, DateTime KayitTarihi);

    private void KontrolleriOlustur()
    {
        Text = "Danışanlarım";
        Width = 760;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;

        _grid.Location = new Point(20, 20);
        _grid.Width = 700;
        _grid.Height = 320;
        _grid.ReadOnly = true;
        _grid.AllowUserToAddRows = false;
        _grid.AllowUserToDeleteRows = false;
        _grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _grid.MultiSelect = false;
        _grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        _ekleButonu.Text = "Yeni Danışan Ekle";
        _ekleButonu.Location = new Point(20, 360);
        _ekleButonu.Width = 160;
        _ekleButonu.Click += EkleButonu_Click;

        _detayButonu.Text = "Detay / Günlük Kayıtları";
        _detayButonu.Location = new Point(190, 360);
        _detayButonu.Width = 190;
        _detayButonu.Click += DetayButonu_Click;

        _silButonu.Text = "Seçileni Sil";
        _silButonu.Location = new Point(390, 360);
        _silButonu.Width = 130;
        _silButonu.Click += SilButonu_Click;
        _silButonu.Enabled = _girisYapan.DanisanSilebilirMi();
        if (!_silButonu.Enabled)
        {
            var toolTip = new ToolTip();
            toolTip.SetToolTip(_silButonu, $"{_girisYapan.RolAdi} rolündeki kullanıcılar danışan silemez.");
        }

        _geriButonu.Text = "Geri";
        _geriButonu.Location = new Point(560, 360);
        _geriButonu.Width = 100;
        _geriButonu.Click += (_, _) => Close();

        Controls.Add(_grid);
        Controls.Add(_ekleButonu);
        Controls.Add(_detayButonu);
        Controls.Add(_silButonu);
        Controls.Add(_geriButonu);
    }

    private void ListeyiYenile()
    {
        _mevcutListe = _danisanService.PsikologunDanisanlari(_psikologId).ToList();
        var satirlar = _mevcutListe
            .Select(d => new DanisanSatiri(d.Id, d.AdSoyad, d.Yas, d.Telefon, d.Email, d.KayitTarihi))
            .ToList();
        _grid.DataSource = satirlar;
    }

    private Danisan? SeciliDanisan()
    {
        if (_grid.CurrentRow?.DataBoundItem is not DanisanSatiri satir)
        {
            return null;
        }
        return _mevcutListe.FirstOrDefault(d => d.Id == satir.Id);
    }

    private void EkleButonu_Click(object? sender, EventArgs e)
    {
        using var ekleForm = new DanisanEkleForm(_danisanService, _psikologId);
        if (ekleForm.ShowDialog(this) == DialogResult.OK)
        {
            ListeyiYenile();
        }
    }

    private void DetayButonu_Click(object? sender, EventArgs e)
    {
        var secili = SeciliDanisan();
        if (secili is null)
        {
            MessageBox.Show("Lütfen listeden bir danışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var detay = new DanisanDetayForm(secili, _gunlukKaydiService, _raporServisi);
        detay.ShowDialog(this);
    }

    private void SilButonu_Click(object? sender, EventArgs e)
    {
        var secili = SeciliDanisan();
        if (secili is null)
        {
            MessageBox.Show("Lütfen listeden bir danışan seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var onay = MessageBox.Show(
            $"'{secili.AdSoyad}' adlı danışanı ve tüm günlük kayıtlarını silmek istediğinize emin misiniz?",
            "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (onay != DialogResult.Yes)
        {
            return;
        }

        try
        {
            _danisanService.DanisanSil(secili.Id, _girisYapan);
            ListeyiYenile();
        }
        catch (InvalidOperationException hata)
        {
            MessageBox.Show(hata.Message, "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (DanisanBulunamadiException hata)
        {
            MessageBox.Show(hata.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
