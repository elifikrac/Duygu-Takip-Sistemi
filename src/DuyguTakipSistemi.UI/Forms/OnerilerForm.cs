using DevExpress.XtraEditors;
using DuyguTakipSistemi.Core.Veriler;
using DuyguTakipSistemi.UI.Ayarlar;

namespace DuyguTakipSistemi.UI.Forms;

/// <summary>
/// Danışanın anksiyete/panik atak/kaygı/depresyon gibi durumlarda bakabileceği, sabit
/// (önceden yazılmış, AI ile üretilmeyen) rahatlama/baş etme önerilerini gösteren ekran.
/// İçerik OneriIcerikleri (Core.Veriler) içinde sabitlenmiştir — bkz. oradaki güvenlik notu.
/// </summary>
public class OnerilerForm : XtraForm
{
    private readonly ListBoxControl _kategoriListesi = new();
    private readonly MemoEdit _icerikKutusu = new();
    private readonly LabelControl _uyariEtiketi = new();

    public OnerilerForm()
    {
        KontrolleriOlustur();
    }

    private void KontrolleriOlustur()
    {
        Text = "Öneriler — Rahatlama ve Baş Etme";
        Width = 700;
        Height = 480;
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        MaximizeBox = false;
        Tema.FormuUygula(this);

        var baslikEtiketi = new LabelControl
        {
            Text = "Soldaki listeden bir durum seçerek öneriyi okuyabilirsiniz:",
            Location = new Point(20, 15),
        };
        Tema.EtiketUygula(baslikEtiketi);

        _kategoriListesi.Location = new Point(20, 45);
        _kategoriListesi.Width = 220;
        _kategoriListesi.Height = 330;
        Tema.ListeUygula(_kategoriListesi);
        foreach (var kategori in OneriIcerikleri.Kategoriler)
        {
            _kategoriListesi.Items.Add(kategori.Baslik);
        }
        _kategoriListesi.SelectedIndexChanged += (_, _) => SeciliKategoriyiGoster();

        _icerikKutusu.Location = new Point(260, 45);
        _icerikKutusu.Width = 400;
        _icerikKutusu.Height = 330;
        _icerikKutusu.Properties.ReadOnly = true;
        _icerikKutusu.Properties.ScrollBars = ScrollBars.Vertical;
        Tema.GirisAlaniUygula(_icerikKutusu);

        _uyariEtiketi.Text = OneriIcerikleri.UyariNotu;
        _uyariEtiketi.Location = new Point(20, 385);
        _uyariEtiketi.Width = 640;
        _uyariEtiketi.Height = 55;
        _uyariEtiketi.AutoSizeMode = LabelAutoSizeMode.None;
        Tema.EtiketUygula(_uyariEtiketi);
        _uyariEtiketi.Appearance.ForeColor = Color.DimGray;
        _uyariEtiketi.Appearance.Font = new Font("Segoe UI Semibold", 8f, FontStyle.Italic);
        _uyariEtiketi.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;

        Controls.Add(baslikEtiketi);
        Controls.Add(_kategoriListesi);
        Controls.Add(_icerikKutusu);
        Controls.Add(_uyariEtiketi);

        if (OneriIcerikleri.Kategoriler.Count > 0)
        {
            // NOT (hata düzeltmesi): ListBoxControl'un ilk SelectedIndex değeri zaten 0
            // olabildiğinden, buradaki atama bazen "değişiklik" sayılmayıp
            // SelectedIndexChanged tetiklenmiyordu; bu yüzden form ilk açıldığında
            // soldaki ilk kategori görsel olarak seçili görünse de sağdaki içerik kutusu
            // boş kalıyordu (kullanıcı başka bir kategoriye tıklayıp geri dönünce
            // düzeliyordu). SeciliKategoriyiGoster()'i burada açıkça çağırmak, olayın
            // tetiklenip tetiklenmediğinden bağımsız olarak içeriğin baştan göründüğünü
            // garanti eder.
            _kategoriListesi.SelectedIndex = 0;
            SeciliKategoriyiGoster();
        }
    }

    private void SeciliKategoriyiGoster()
    {
        if (_kategoriListesi.SelectedIndex < 0 || _kategoriListesi.SelectedIndex >= OneriIcerikleri.Kategoriler.Count)
        {
            _icerikKutusu.Text = "";
            return;
        }

        _icerikKutusu.Text = OneriIcerikleri.Kategoriler[_kategoriListesi.SelectedIndex].Icerik;
    }
}
