using DevExpress.XtraEditors;
using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Danışanın psikoloğundan yeni bir seans talep ettiği basit form. Gönderilen mesaj,
/// MesajServisi.SeansTalebiGonder ile doğrudan psikoloğun mesaj kutusuna düşer.
/// </summary>
public class SeansTalebiForm : XtraForm
{
    private readonly int _danisanId;
    private readonly int _psikologId;
    private readonly MesajServisi _mesajServisi;

    private readonly MemoEdit _mesajKutusu = new();
    private readonly SimpleButton _gonderButonu = new();
    private readonly SimpleButton _iptalButonu = new();

    public SeansTalebiForm(int danisanId, int psikologId, MesajServisi mesajServisi)
    {
        _danisanId = danisanId;
        _psikologId = psikologId;
        _mesajServisi = mesajServisi;
        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Seans Talebi Gönder";
        Width = 420;
        Height = 300;
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Tema.FormuUygula(this);

        var aciklamaEtiketi = new LabelControl
        {
            Text = "Psikoloğunuzdan yeni bir seans talep edebilirsiniz.\nİsterseniz kısa bir not da ekleyebilirsiniz (isteğe bağlı):",
            Location = new Point(20, 15)
        };
        Tema.EtiketUygula(aciklamaEtiketi);

        _mesajKutusu.Location = new Point(20, 65);
        _mesajKutusu.Width = 360;
        _mesajKutusu.Height = 120;
        _mesajKutusu.Properties.ScrollBars = ScrollBars.Vertical;
        Tema.GirisAlaniUygula(_mesajKutusu);

        _gonderButonu.Text = "Talebi Gönder";
        _gonderButonu.Location = new Point(20, 200);
        _gonderButonu.Width = 150;
        _gonderButonu.Height = 32;
        Tema.BirincilButon(_gonderButonu);
        _gonderButonu.Click += GonderButonu_Click;

        _iptalButonu.Text = "İptal";
        _iptalButonu.Location = new Point(190, 200);
        _iptalButonu.Width = 100;
        _iptalButonu.Height = 32;
        Tema.DuzButon(_iptalButonu);
        _iptalButonu.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.Add(aciklamaEtiketi);
        Controls.Add(_mesajKutusu);
        Controls.Add(_gonderButonu);
        Controls.Add(_iptalButonu);
    }

    private void GonderButonu_Click(object? sender, EventArgs e)
    {
        var icerik = _mesajKutusu.Text.Trim();
        _mesajServisi.SeansTalebiGonder(_danisanId, _psikologId, icerik.Length == 0 ? "Seans talebi" : icerik);

        MessageBox.Show(
            "Seans talebiniz psikoloğunuza gönderildi.",
            "Gönderildi", MessageBoxButtons.OK, MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }
}
