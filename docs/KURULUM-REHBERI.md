# Kurulum Rehberi — Adım Adım

Bu rehber, projeyi sıfırdan senin Windows bilgisayarında çalışır hale getirmek için
gereken HER ŞEYİ, sırasıyla anlatır. Daha önce PostgreSQL kurulumunda yaşadığın
türden sorunlara karşı, her adımda "neden" ve "bir şey ters giderse ne yapmalı"
bilgisini de ekledim.

---

## 1) Visual Studio 2026 Kurulumu

1. https://visualstudio.microsoft.com/ adresinden **Visual Studio Community 2026**
   (ücretsiz) indiricisini indir.
2. Kurulum ekranında, iş yükleri (workloads) listesinden şunu mutlaka işaretle:
   - **.NET masaüstü geliştirme** (".NET desktop development")
3. Sağ taraftaki "Bireysel bileşenler" (Individual components) sekmesinde
   **.NET 8.0 Runtime (LTS)** işaretli olduğundan emin ol (genelde workload ile
   otomatik gelir).
4. Install'a bas, kurulum bitince bilgisayarı yeniden başlatman istenirse başlat.
5. Visual Studio'yu aç, ilk açılışta bir Microsoft hesabıyla giriş yapman istenebilir
   (ücretsiz, zorunlu değilse atlayabilirsin).

**Sorun giderme:** Kurulum "bir bileşen indirilemedi" hatası verirse, genelde geçici bir
ağ sorunudur — Visual Studio Installer'ı tekrar aç ve "Modify" ile eksik kalan workload'u
tekrar kurmayı dene. Şirket/okul ağındaysan VPN'i kapatıp tekrar dene.

---

## 2) DevExpress Ücretsiz Deneme Sürümü

1. https://www.devexpress.com/products/try/ adresine git.
2. **DXperience** (ya da en azından **WinForms** ürün grubunu içeren) deneme paketini
   seç, e-posta adresinle kaydol.
3. İndirilen **DevExpress Unified Installer**'ı çalıştır. Kurulum sırasında:
   - "WinForms" bileşenini mutlaka işaretli bırak.
   - "Integrate with Visual Studio" (Visual Studio ile entegre et) seçeneğinin
     işaretli olduğundan emin ol — bu, Toolbox'a DevExpress kontrollerini otomatik ekler.
4. Kurulum bitince Visual Studio'yu **tamamen kapatıp yeniden aç** (DevExpress menüsünün
   görünmesi için gerekli).
5. Visual Studio'da üstte yeni bir **DevExpress** menüsü göreceksin. Bu menüden
   "Options" diyerek lisans/deneme durumunu kontrol edebilirsin.
6. Projeyi (bu teslimattaki `DuyguTakipSistemi.UI` projesini) açtıktan sonra, projeye
   sağ tıklayıp DevExpress menüsünden **Project Converter**'ı çalıştırabilirsin, ya da
   doğrudan Toolbox'tan bir DevExpress kontrolünü forma sürüklediğinde Visual Studio
   gerekli NuGet/referansları kendisi ekler.

**ÖNEMLİ — zamanlama:** Deneme süresi 30 gün ve kurulum anından itibaren işliyor.
7 günlük bu plan için sorun yaratmaz, ama kurulumu projeye başladığın ilk gün (Gün 1)
yapman öneriliyor ki ileride "deneme süresi bitti" diye uğraşmayasın.

### Plain WinForms kontrolü → DevExpress karşılığı (eşleştirme tablosu)

Bu teslimatta, Linux tabanlı bir ortamda (DevExpress'in kendisi kurulu olmadığı için)
yazıldığından, formlar standart WinForms kontrolleriyle yazıldı. Visual Studio'da,
aşağıdaki kontrolleri DevExpress karşılıklarıyla değiştirmen föyün "DevExpress UI
bileşenleri zorunlu" maddesini karşılayacak:

| Mevcut (standart) kontrol | DevExpress karşılığı      | Nerede kullanılıyor                         |
|---------------------------|----------------------------|----------------------------------------------|
| `ComboBox`                | `LookUpEdit`                | GirisForm (kullanıcı seçimi)                 |
| `Button`                  | `SimpleButton`               | Tüm formlar                                   |
| `DataGridView`            | `GridControl` + `GridView`  | DanisanListesiForm, DanisanDetayForm (grid'ler) |
| `TextBox`                 | `TextEdit`                  | DanisanEkleForm, GunlukKayitEkleForm          |
| `TextBox` (çok satırlı)   | `MemoEdit`                  | GunlukKayitEkleForm (günlük metni)            |
| `DateTimePicker`          | `DateEdit`                  | DanisanEkleForm (doğum tarihi)                |
| `Label`                   | `LabelControl`               | İstersen tüm başlıklar                        |

**Nasıl değiştirilir (örnek — GridControl):** Designer'da formu aç → Toolbox'ta
"DX.22.x: Data & Analytics" kategorisi altında **GridControl**'ü bul → forma sürükle
→ `DataGridView`'i sil → `GridControl1.DataSource` özelliğini, kodda
`_grid.DataSource = ...` satırındaki ile aynı listeye bağla (değişken adını
`_grid` olarak bırakıp sadece tipini değiştirmen de yeterli, kontrol tipini
değiştirdiğinde Designer çoğu özelliği korur).

---

## 3) GitHub Kurulumu

1. https://github.com adresinde bir hesabın yoksa oluştur.
2. (Opsiyonel ama önerilir) Öğrenci olduğun için **GitHub Student Developer Pack**'e
   başvur (https://education.github.com/pack) — okul e-postanla (`@firat.edu.tr`)
   onaylanırsa bazı ek araçlara ücretsiz erişim kazanırsın.
3. Sağ üstten **+ → New repository** ile yeni bir repo oluştur:
   - İsim: örn. `duygu-takip-oop-projesi`
   - **Public** seç (föy, public ya da hocayla paylaşılmış repo istiyor).
   - "Add a README file" kutusunu **işaretleme** (bu teslimatta zaten bir README var,
     çakışma yaşamamak için).
4. Git'i bilgisayarına kurmadıysan https://git-scm.com/downloads adresinden kur.
5. Visual Studio'da **View → Git Changes** panelinden ya da Komut İstemi'nden:
   ```
   cd DuyguTakipSistemi
   git init
   git add .
   git commit -m "Proje iskeleti"
   git branch -M main
   git remote add origin https://github.com/KULLANICI_ADIN/duygu-takip-oop-projesi.git
   git push -u origin main
   ```
6. Push sırasında kullanıcı adı/şifre sorarsa: GitHub artık şifre ile push'a izin
   vermiyor, bunun yerine bir **Personal Access Token** oluşturman gerekir
   (GitHub → Settings → Developer settings → Personal access tokens → Generate new
   token → `repo` yetkisiyle) ve şifre yerine bu token'ı yapıştırman gerekir.
   Alternatif olarak Visual Studio'nun "Git Changes" panelinden GitHub hesabınla
   doğrudan giriş yaparsan bu adımı hiç görmezsin (önerilen yol budur).

**Düzenli commit için öneri:** 7 günlük plandaki her gün sonunda en az 1 commit at.
Tek seferde "tüm proje" diye tek bir commit atmak, akademik dürüstlük açısından
("gerçekten senin tarafından, zaman içinde geliştirildi" izlenimi) riskli — föy bunu
özellikle belirtiyor.

---

## 4) Google Gemini API Anahtarı (ücretsiz)

Bu proje, yapay zeka sağlayıcısı olarak **Google Gemini**'yi kullanıyor — çünkü
Google AI Studio, kredi kartı istemeden, tamamen ücretsiz bir API anahtarı veriyor
(belirli bir günlük kotaya kadar). Föy, bulut AI API seçenekleri arasında Google
Gemini'yi açıkça sayıyor, bu yüzden bu tercih föyün gereksinimini tam karşılıyor.

1. https://aistudio.google.com adresine git, Google hesabınla giriş yap.
2. Sol üstte/menüde **Get API key** (ya da "API anahtarı al") butonuna bas.
3. **Create API key** butonuna bas — "Create API key in new project" seçeneğini
   seçebilirsin, ayrı bir Google Cloud projesi oluşturulmasına gerek yok, otomatik
   oluşturuluyor.
4. Çıkan anahtarı (`AIza...` ile başlar) kopyala.
5. Bu teslimattaki `src/DuyguTakipSistemi.UI/appsettings.json.ornek` dosyasını
   `appsettings.json` olarak kopyala, içindeki `"ApiAnahtari": "..."` satırına
   anahtarını yapıştır.
6. **appsettings.json dosyasını ASLA GitHub'a commit'leme** — `.gitignore` dosyası
   bunu zaten engelliyor, ama push'tan önce `git status` ile bu dosyanın
   "Changes to be committed" listesinde görünmediğini bir kez daha kontrol et.
   Föy, repo içinde API anahtarı/şifre bulunmasını açıkça yasaklıyor.
7. (Opsiyonel, daha güvenli yöntem) appsettings.json yerine Visual Studio'nun
   **Manage User Secrets** özelliğini kullanmak istersen: projeye sağ tık →
   "Manage User Secrets" → açılan `secrets.json`'a aynı yapıda bir `Gemini` bölümü
   ekle. Bu dosya proje klasörünün dışında, kullanıcı profilinde tutulduğu için
   yanlışlıkla commit'lenme riski sıfırdır. Bu durumda `UygulamaAyarlari.Yukle()`
   metodunu User Secrets okuyacak şekilde güncellemen gerekir — istersen bunu da
   birlikte yaparız, şimdilik appsettings.json yöntemi daha az adımla çalışır.

**Model adı hakkında:** `appsettings.json`'da varsayılan model `gemini-flash-latest`
olarak ayarlı — bu, Google'ın her zaman o anki güncel/hızlı Flash modeline işaret
eden bir "takma ad" (alias). Eğer uygulamayı çalıştırdığında Gemini'den "model
bulunamadı" (404) gibi bir hata alırsan: aistudio.google.com'daki "Get API key"
sayfasında gösterilen örnek koda bak, orada o anki tam model adı yazılı olur —
onu kopyalayıp appsettings.json'daki `"Model"` alanına yapıştır.

**Maliyet notu:** Google AI Studio'nun ücretsiz katmanında (free tier), belirlenen
günlük istek kotasına kadar hiçbir ücret alınmıyor. Bu projenin geliştirme + test +
demo sırasında yapacağın istek sayısı bu kotanın çok altında kalır, yani pratikte
**0 TL** maliyetle çalışabilirsin. (Tek incelik: ücretsiz katmanda gönderdiğin
metinler Google tarafından ürün geliştirme amacıyla kullanılabiliyor — danışan
verisi gerçek olmadığı, örnek/demo verisi olduğu için bu projede sorun değil, ama
gerçek bir üründe bilinmesi gereken bir detay.)

**Alternatif:** Projede, aynı arayüzü (`IDuyguAnalizServisi`) uygulayan ikinci bir
sınıf (`ClaudeDuyguAnalizServisi`, Anthropic Claude API için) de kasıtlı olarak
bırakıldı — raporunda "arayüz tabanlı değiştirilebilirlik" örneği olarak
gösterebilirsin. Kullanmak istersen `Program.cs`'de tek satır değiştirmen yeterli
(dosyadaki yorum satırında nasıl yapılacağı yazıyor), ama Claude için ücretli kredi
yüklemen gerekiyor, bu yüzden varsayılan olarak Gemini aktif bırakıldı.

---

## 5) Projeyi Çalıştırma

1. `DuyguTakipSistemi.sln` dosyasına çift tıkla (Visual Studio ile açılır).
2. Solution Explorer'da `DuyguTakipSistemi.UI` projesine sağ tık →
   **Set as Startup Project**.
3. Üstteki yeşil ok (▶ DuyguTakipSistemi.UI) butonuna bas ya da F5.
4. İlk açılışta `duygu_takip.db` adlı SQLite dosyası projenin çalıştığı klasörde
   otomatik oluşur ve örnek bir Psikolog + Stajyer ile doldurulur.

### Sık Karşılaşılan Hatalar

- **"The type or namespace name 'Sqlite' could not be found"** → DataAccess
  projesine sağ tık → "Restore NuGet Packages"; hâlâ olmazsa Tools → NuGet Package
  Manager → Package Manager Console'da:
  `dotnet restore` komutunu solution klasöründen çalıştır.
- **"Unable to open database file"** → Startup Project olarak `DuyguTakipSistemi.UI`
  seçili olduğundan emin ol (veritabanı dosyası, çalıştırılan projenin klasörüne göre
  oluşur).
- **"appsettings.json bulunamadı" hatası (uygulama açılışta hemen kapanıyor)** →
  `appsettings.json.ornek`'i `appsettings.json` olarak kopyaladığından ve dosyanın
  Properties'inde "Copy to Output Directory: Copy if newer" olarak ayarlı olduğundan
  emin ol (proje dosyasında bu zaten tanımlı, ama Designer'da dosyaya tıklayıp
  F4 ile kontrol edebilirsin).
- **Gemini API çağrısı "400" veya "403" hatası dönüyor** → appsettings.json'daki
  anahtar yanlış kopyalanmış olabilir, ya da aistudio.google.com'da anahtar
  silinmiş/pasif olabilir — yeni bir anahtar oluşturup tekrar dene.
- **Gemini API çağrısı "404" dönüyor** → appsettings.json'daki model adı artık
  geçerli değil demektir; aistudio.google.com'daki güncel örnek koddan doğru model
  adını kopyalayıp `"Model"` alanına yapıştır.
- **DevExpress kontrolleri Toolbox'ta görünmüyor** → Visual Studio'yu DevExpress
  kurulumundan sonra tamamen kapatıp yeniden açtığından emin ol; hâlâ yoksa
  Toolbox'a sağ tık → "Reset Toolbox".

---

## 6) İleri Seviye (opsiyonel): EF Core Migration'ları

Bu projede basitlik için `Database.EnsureCreated()` kullanıldı (veritabanı yoksa
sıfırdan oluşturur). Eğer dersin/hocanın EF Core **migration** kullanımını da görmek
istediğini düşünüyorsan (raporda ekstra puan getirebilir), Package Manager Console'da:

```
Add-Migration IlkOlusturma -Project DuyguTakipSistemi.DataAccess -StartupProject DuyguTakipSistemi.UI
Update-Database -Project DuyguTakipSistemi.DataAccess -StartupProject DuyguTakipSistemi.UI
```

çalıştırabilirsin. Bu durumda `VeriTabaniBaslatici.cs` içindeki `EnsureCreated()`
çağrısını `baglam.Database.Migrate()` ile değiştirmen gerekir. Bu adım tamamen
opsiyoneldir, projenin çalışması için gerekli değildir.
