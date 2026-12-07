# 7 Günlük Çalışma Planı — Danışan Duygu Takip ve Analiz Sistemi

Bu plan, föydeki tüm zorunlu maddeleri (DevExpress UI, veritabanı, GitHub, yapay zeka,
OOP ilkeleri, yazılı rapor, sunum) 7 gün içinde, her gün yaklaşık eşit yoğunlukta
(günde ~3-4 saat) bitirecek şekilde böler. Kod iskeletinin büyük kısmı (Core, Business,
DataAccess, WinForms formlarının mantığı) zaten senin için yazıldı — bu yüzden ilk
günler "kurulum + anlama", orta günler "DevExpress'e taşıma + test", son günler
"rapor + sunum" ağırlıklı.

Her günün sonunda **mutlaka GitHub'a commit at** (sadece 1 günlük iş kaybetmiş olursun,
yoksa 7 gün sonunda tek commit'lik bir geçmiş akademik dürüstlük açısından risklidir —
föy bunu özellikle "düzenli/anlamlı commit geçmişi" olarak istiyor).

---

## Gün 1 — Kurulum ve projeyi tanıma

**Hedef: Akşama kadar proje, Visual Studio'da senin bilgisayarında açılıp çalışır durumda olsun.**

1. Visual Studio 2026'yı ".NET masaüstü geliştirme" (`.NET desktop development`) iş yüküyle kur.
2. DevExpress'in 30 günlük ücretsiz deneme sürümünü kaydol ve Unified Installer ile kur
   (watermark 30 gün sonra çıkar, 7 günlük projede sorun olmaz — ama kuruluma bugün
   başlamak önemli, çünkü süre kurulum anından itibaren işliyor).
3. GitHub hesabı oluştur/kontrol et, yeni bir **public** repo aç (örnek isim:
   `DuyguTakipSistemi` veya `psikolog-duygu-takip-oop-projesi`).
4. Google AI Studio'da (aistudio.google.com) Google hesabınla giriş yapıp ücretsiz bir
   Gemini API anahtarı oluştur (ayrı bir rehber: `KURULUM-REHBERI.md` içindeki
   "Google Gemini API Anahtarı" bölümü — kredi kartı istemiyor).
5. Sana teslim edilen proje klasörünü aç, `DuyguTakipSistemi.sln` dosyasını Visual
   Studio ile aç.
6. `appsettings.json.ornek` dosyasını `appsettings.json` olarak kopyala (UI projesi
   içinde) ve `ApiAnahtari` alanına kendi (ücretsiz) Gemini API anahtarını yaz.
7. Solution Explorer'da `DuyguTakipSistemi.DataAccess` projesine sağ tıklayıp
   **Restore NuGet Packages** çalıştır (bu katman, internete ihtiyaç duyduğu için
   burada [sandbox'ta] test edilemedi — ilk kez burada gerçek şekilde derlenecek).
8. Tüm solution'ı **Build** et. Hata çıkarsa panik yapma — çoğu zaman eksik NuGet
   paketi veya workload'dur; `KURULUM-REHBERI.md`'deki "Sık Karşılaşılan Hatalar"
   bölümüne bak.
9. `DuyguTakipSistemi.KonsolDemo` projesini çalıştır (F5 yerine sağ tık → "Set as
   Startup Project" yaptıktan sonra Ctrl+F5) — konsolda tüm senaryoların (kalıtım,
   çok biçimlilik, istisna yönetimi) çalıştığını gör. Bu, Core+Business katmanlarının
   doğru çalıştığının kanıtı.
10. Git: `git init` (klasör henüz bir repo değilse), `.gitignore` dosyasının
    (sana verildi) `bin/`, `obj/`, `appsettings.json`, `*.db` gibi satırları
    içerdiğini kontrol et, GitHub repo'nu `git remote add origin ...` ile bağla.
11. **Commit 1:** "Proje iskeleti: Core, Business, DataAccess, KonsolDemo eklendi."

**Gün sonu çıktısı:** Proje senin bilgisayarında derleniyor, konsol demo çalışıyor,
GitHub'da ilk commit var.

---

## Gün 2 — DevExpress entegrasyonu ve veritabanı doğrulama

**Hedef: DevExpress kontrolleri projeye entegre olsun, veritabanı gerçekten oluşsun.**

1. `DuyguTakipSistemi.UI` projesini Startup Project yap, F5 ile çalıştır. İlk açılışta
   `duygu_takip.db` adlı SQLite dosyası otomatik oluşacak ve örnek bir Psikolog +
   Stajyer ile "tohumlanacak" (`VeriTabaniBaslatici.cs`).
2. Giriş ekranında örnek kullanıcılardan birini seçip giriş yapmayı dene — Ana ekranda
   rolüne göre farklı mesaj gördüğünü doğrula (Psikolog: silme yetkisi var / Stajyer: yok).
3. DevExpress'i projeye tanıt: DevExpress menüsü → **Project Converter** (ya da
   Toolbox'tan DevExpress kontrollerini sürükleyip bırakınca otomatik referans eklenir).
4. `GirisForm`'daki `ComboBox` → DevExpress `LookUpEdit`, `Button` → `SimpleButton`
   ile değiştir (Designer'da sürükle-bırak + kod tarafında birkaç satır güncelleme).
   `KURULUM-REHBERI.md`'deki kontrol eşleştirme tablosunu kullan.
5. `AnaForm`'daki butonları da `SimpleButton` yap.
6. Veritabanı dosyasını bir SQLite görüntüleyiciyle (DB Browser for SQLite, ücretsiz)
   açıp tabloların (Kullanicilar, Danisanlar, GunlukKayitlari, HaftalikRaporlar,
   Seanslar) doğru oluştuğunu, TPH (Kullanicilar tablosunda Discriminator sütunu)
   yapısını gözle gör — bu, raporundaki "veritabanı tasarımı" bölümü için ekran
   görüntüsü malzemesi.
7. **Commit 2:** "DevExpress entegrasyonu: Giriş ve Ana ekran DevExpress kontrollerine taşındı."

**Gün sonu çıktısı:** Uygulama gerçek bir SQLite veritabanıyla çalışıyor, ilk iki ekran DevExpress kullanıyor.

---

## Gün 3 — Danışan yönetimi (CRUD) ekranını DevExpress GridControl ile bitir

**Hedef: Föyün istediği "CRUD + çoklu tablo + DevExpress UI" maddesi tam karşılansın.**

1. `DanisanListesiForm`'daki `DataGridView`'i DevExpress **GridControl + GridView**
   ile değiştir (föyde özellikle istenen bileşen budur — raporda ayrı bir başlık
   olarak bahsedebilirsin).
2. Giriş yap → "Danışanlarım" → listenin GridControl'de göründüğünü doğrula.
3. "Yeni Danışan Ekle" formunu test et: boş ad soyad ile kaydetmeyi dene, Core
   katmanındaki validasyonun (`ArgumentException`) anlamlı bir uyarı olarak
   ekrana geldiğini doğrula.
4. Bir psikolog olarak danışan sil, sonra bir stajyer olarak aynı işlemi dene —
   engellenmesi gerektiğini doğrula (çok biçimlilik testi, `AnaForm`/`DanisanListesiForm`
   bunu zaten `DanisanSilebilirMi()` ile kontrol ediyor).
5. `DanisanEkleForm`'daki `TextBox`/`DateTimePicker` kontrollerini de istersen
   DevExpress `TextEdit`/`DateEdit` ile değiştir (opsiyonel ama puan için iyi olur).
6. **Commit 3:** "Danışan CRUD ekranı: GridControl, ekleme/silme/yetki kontrolü tamamlandı."

**Gün sonu çıktısı:** Danışan ekleme/listeleme/silme uçtan uca, DevExpress grid'de çalışıyor.

---

## Gün 4 — Günlük kayıt + gerçek Gemini API testi (zorunlu AI maddesi)

**Hedef: Föyün "yapay zekâ entegrasyonu zorunlu" maddesi gerçek bir API çağrısıyla çalışsın.**

1. `appsettings.json`'daki API anahtarının doğru girildiğini kontrol et.
2. Bir danışan seç → "Yeni Günlük Kaydı Ekle" → gerçek bir cümle yaz (örn. "Bugün
   kendimi çok kaygılı ve yorgun hissediyorum") → Kaydet'e bas.
3. Gemini API'den gerçek bir yanıtın (duygu etiketi + güven skoru + kısa yorum)
   geldiğini doğrula. İlk seferde çalışmazsa: anahtar doğru mu, internet var mı,
   `GeminiDuyguAnalizServisi.cs`'deki hata mesajına bak (hangi HTTP durum kodu
   döndüğünü gösterir).
4. Bilerek **boş metin** ile kayıt eklemeyi dene → `GecersizGunlukKaydiException`'ın
   yakalanıp kullanıcı dostu bir uyarı gösterdiğini doğrula.
5. 3-4 farklı duygudaki örnek kayıt ekle (çok olumlu, nötr, olumsuz metinler) —
   hem AI analizinin tutarlılığını görmek hem de Gün 5'teki haftalık rapor için
   veri biriktirmek amacıyla.
6. İstersen aistudio.google.com üzerinden ücretsiz katmanın günlük kotanı ne kadar
   kullandığını kontrol et (aşağıdaki "Maliyet" notuna bak — pratikte bu proje için
   hiç ücret ödemeyeceksin).
7. **Commit 4:** "Günlük kayıt + Gemini API duygu analizi entegrasyonu test edildi."

**Gün sonu çıktısı:** AI özelliği gerçek API ile uçtan uca çalışıyor ve kanıtlanmış durumda (bonus +10 puanın temeli).

---

## Gün 5 — Haftalık rapor + son özellik cilası

**Hedef: Raporlama (föyde "opsiyonel ama önerilen") ve genel özellik tamlığı.**

1. Bir danışanın detay ekranında "Son 7 Gün İçin Haftalık Rapor Oluştur" butonuna
   bas — Gemini'nin, o haftaki kayıtlardan **düzyazı bir özet** ürettiğini ve
   ortalama duygu puanının hesaplandığını doğrula.
2. Hiç kaydı olmayan bir danışan için aynı işlemi dene — `GecersizGunlukKaydiException`
   ile anlamlı bir uyarı aldığını doğrula.
3. (Opsiyonel/bonus) DevExpress **Rapor** bileşenleriyle (`XtraReport` veya basit bir
   `PrintDocument`) haftalık raporu PDF/yazdırılabilir çıktıya dönüştür — föyde
   "raporlama/dışa aktarma" bonus madde olarak geçiyor.
4. (Opsiyonel) `Seans` (randevu) tablosunu kullanan basit bir ekran ekle — Core/DataAccess
   katmanında zaten modellendi, sadece basit bir liste/ekleme ekranı yeterli; eklemezsen
   de proje minimum kapsamı fazlasıyla karşılıyor, zaman kalırsa eklenebilir.
5. Tüm uygulamayı baştan sona bir kez daha dolaş, gördüğün küçük UI kusurlarını düzelt.
6. **Commit 5:** "Haftalık rapor özelliği tamamlandı (+ varsa: rapor/export, seans ekranı)."

**Gün sonu çıktısı:** Uygulamanın tüm özellik seti (föyün minimum kapsamı + AI + rapor) bitti.

---

## Gün 6 — Uçtan uca test, README, ekran görüntüleri

**Hedef: Kod tarafı kapansın, rapor/sunum için malzeme toplansın.**

1. Baştan sona bir "demo senaryosu" oynat: giriş yap → danışan ekle → 3 günlük kayıt
   ekle → haftalık rapor oluştur → danışanı sil (yetkili kullanıcıyla) → yetkisiz
   kullanıcıyla silmeyi dene. Her adımda ekran görüntüsü al (rapor için lazım olacak).
2. Bulduğun hataları düzelt; her düzeltmeyi ayrı, açıklayıcı bir commit yap (tek
   dev commit yerine "Hata: X düzeltildi", "Hata: Y düzeltildi" gibi — akademik
   dürüstlük için düzenli commit geçmişi önemli).
3. `README.md`'yi doldur: proje tanıtımı, nasıl çalıştırılır (appsettings.json
   kurulumu dahil), kullanılan teknolojiler (.NET 8, WinForms, DevExpress, EF Core,
   SQLite, Google Gemini API), ekran görüntüleri.
4. `.gitignore`'un `appsettings.json`, `*.db`, `bin/`, `obj/` içerdiğini SON KEZ
   kontrol et — API anahtarının veya veritabanı dosyasının yanlışlıkla GitHub'a
   gitmediğinden emin ol (föy bunu özellikle vurguluyor).
5. **Commit 6:** "Test turu tamamlandı, README eklendi, küçük hatalar düzeltildi."
6. GitHub repo'yu push'la, tarayıcıdan GitHub'a girip repo'nun gerçekten göründüğünü,
   commit geçmişinin (en az 5-6 anlamlı commit) göründüğünü doğrula.

**Gün sonu çıktısı:** Kod, GitHub'da; README hazır; rapor için ekran görüntüleri elinde.

---

## Gün 7 — Yazılı rapor + sunum hazırlığı

**Hedef: Teslim edilecek üç parçanın (kod, rapor, sunum) üçü de bitsin.**

1. Yazılı raporu, föydeki minimum bölümlere göre yaz (kapak, özet/amaç, kullanılan
   teknolojiler, veritabanı tasarımı, sınıf yapısı/OOP açıklaması, ekran görüntülü
   gezinti, karşılaşılan zorluklar ve çözümleri, sonuç + GitHub linki + kaynaklar).
   Bu konuşmada sana ayrıca hazırlanan `docs/RAPOR-DESTEK-MATERYALI.md` dosyasındaki
   ER diyagramı açıklamasını ve sınıf/OOP eşleştirme tablosunu doğrudan kullanabilirsin.
2. "Karşılaşılan zorluklar" bölümüne dürüstçe şunları yazabilirsin: PostgreSQL kurulum
   sorunları yüzünden SQLite'a geçiş, DevExpress kontrollerine geçiş süreci, Gemini
   API hata yönetimi (bağlantı koptuğunda bile günlük kaydın kaybolmaması için
   try/catch ile AI analizini ayrı ele alma kararı), Anthropic Claude yerine
   ücretsiz olduğu için Google Gemini'ye geçiş kararı gibi gerçek, somut kararlar —
   bunlar jüri için "gerçekten bu öğrenci yaptı" izlenimini güçlendirir.
3. Rapor içinde, bu projede AI (Gemini, kod yazımında da bu sohbet) kullanıldığını
   föyün istediği şekilde açıkça belirt (akademik dürüstlük maddesi).
4. Sunum/demo akışını belirle (5-10 dakika): mimari özeti (katmanlı yapı diyagramı,
   `docs/RAPOR-DESTEK-MATERYALI.md`'de var) → canlı demo (Gün 6'daki senaryonun aynısı)
   → AI özelliğinin canlı gösterimi → OOP kararlarının 2-3 cümlelik açıklaması.
5. Demoyu en az bir kez baştan sona, zamanlayarak prova et. Olası soru: "Neden
   WinForms, neden SQLite, neden Gemini?" gibi sorulara kısa, hazır cevapların olsun
   (teknik gerekçeleri raporun "teknolojiler" bölümünde zaten var).
6. **Commit 7 (son):** "Rapor ve sunum materyalleri hazırlandı — proje tamamlandı."

**Gün sonu çıktısı:** Kod + GitHub + yazılı rapor + sunum, hepsi teslime hazır.

---

## Rubrik eşlemesi (100 + 10 bonus puan nereden geliyor)

- Fonksiyonellik/tamlık (25) → Gün 3, 4, 5
- OOP ilkeleri/kod kalitesi (20) → Core/Business katmanı (zaten hazır) + Gün 6'daki temizlik
- Veritabanı tasarımı/entegrasyonu (15) → Gün 1-2 (DataAccess doğrulama)
- DevExpress UI kalitesi (10) → Gün 2-3
- GitHub kullanımı (commit/README) (10) → her gün sonu commit + Gün 6
- Yazılı rapor (10) → Gün 7
- Sunum/demo (10) → Gün 7
- **AI entegrasyonu bonus (+10)** → Gün 4

---

## Not: Gemini API maliyeti

Kullanılan sağlayıcı Google Gemini — Google AI Studio üzerinden alınan API anahtarı,
belirlenen günlük istek kotasına kadar **tamamen ücretsiz**. Bu projenin tüm
geliştirme + test + demo süresince yapacağın istek sayısı bu kotanın çok altında
kalacağı için pratikte **0 TL** maliyetle tamamlayabilirsin — kredi kartı bilgisi
girmene bile gerek yok. Projede ikinci bir seçenek olarak Anthropic Claude
entegrasyonu da (`ClaudeDuyguAnalizServisi`) hazır duruyor; o kullanılmak istenirse
console.anthropic.com üzerinden minimum 5$'lık bir kredi yüklemesi gerekiyor
(gerçek kullanım kuruşlar mertebesinde kalır), ama bu proje için buna gerek yok.
