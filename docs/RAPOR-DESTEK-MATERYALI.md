# Rapor Destek Materyali

Bu dosya, föyün istediği yazılı raporun "Veritabanı Tasarımı" ve "Sınıf Yapısı /
Mimari" bölümlerini doldurman için hazır malzeme içerir. Doğrudan kopyalayıp
kendi cümlelerinle düzenleyerek kullanabilirsin — ama raporun kendi sözlerinle
yazılmış olması, akademik dürüstlük açısından önemli.

---

## 1) Katmanlı Mimari

```
┌─────────────────────────────┐
│   DuyguTakipSistemi.UI      │  WinForms ekranları (DevExpress kontrolleri)
│   (Giriş, Ana, Danışan      │  Sadece Business katmanındaki servisleri çağırır,
│    Listesi/Detay, Günlük    │  veritabanına asla doğrudan erişmez.
│    Kayıt formları)          │
└──────────────┬──────────────┘
               │ kullanır
┌──────────────▼──────────────┐
│ DuyguTakipSistemi.Business   │  İş kuralları: DanisanService, GunlukKaydiService,
│ (servisler + Gemini AI       │  RaporServisi + Google Gemini API entegrasyonu
│  entegrasyonu)               │  (GeminiDuyguAnalizServisi, IDuyguAnalizServisi)
└──────────────┬──────────────┘
               │ kullanır (IRepository<T> arayüzü üzerinden — somut EF Core'u bilmez)
┌──────────────▼──────────────┐
│ DuyguTakipSistemi.DataAccess │  EF Core DbContext + Repository<T>: somut
│ (EF Core + SQLite)           │  veritabanı erişimi burada izole edilmiştir.
└──────────────┬──────────────┘
               │ kullanır
┌──────────────▼──────────────┐
│   DuyguTakipSistemi.Core     │  Hiçbir dış pakete bağımlı değildir (saf C#).
│ (Entity'ler, enum'lar,       │  Varlıklar, iş kuralı istisnaları, arayüzler
│  istisnalar, arayüzler)      │  (IRepository<T>, IDuyguAnalizServisi) burada.
└───────────────────────────────┘
```

**Neden bu şekilde:** UI katmanı, Business katmanındaki servisleri çağırır;
Business katmanı ise veritabanına doğrudan değil, `IRepository<T>` **arayüzü**
üzerinden erişir. Böylece Business katmanı, "veri SQLite'ta mı yoksa başka bir
veritabanında mı tutuluyor" bilgisinden tamamen bağımsızdır (bağımlılığın
tersine çevrilmesi / *Dependency Inversion*). Bunun kanıtı: `KonsolDemo` projesi,
gerçek veritabanı hiç kullanmadan, `BellekIciRepository<T>` adlı sahte bir
repository ile aynı Business kodunu çalıştırabiliyor.

---

## 2) Varlık (Entity) İlişkileri — ER Diyagramı Açıklaması

### Tablolar ve alanları

**Kullanicilar** (Kullanici soyut sınıfının Psikolog/Stajyer alt türlerini tek
tabloda tutar — *Table-Per-Hierarchy*, bir `Discriminator` sütunuyla ayırt edilir)
- Id (PK), AdSoyad, Email, SifreHash
- (yalnızca Psikolog satırlarında) Unvan, LisansNo
- (yalnızca Stajyer satırlarında) SorumluPsikologId

**Danisanlar**
- Id (PK), AdSoyad, DogumTarihi, Telefon, Email, KayitTarihi
- PsikologId (FK → Kullanicilar.Id) — *bire-çok*: bir Psikolog, birçok Danışana sahip olabilir.
  Silme davranışı: **Restrict** (bir psikoloğu silmeden önce danışanlarının
  başka bir psikoloğa aktarılması/silinmesi gerekir — veri bütünlüğü için bilinçli bir tasarım kararı).

**GunlukKayitlari**
- Id (PK), DanisanId (FK → Danisanlar.Id, **Cascade** silme), Tarih, Metin
- DanisaninSectigiDuygu (nullable enum, danışanın kendi seçtiği duygu — isteğe bağlı)
- AiDuyguSonucu, AiGuvenSkoru, AiYorumu (Gemini API'den dönen otomatik analiz sonucu)

**HaftalikRaporlar**
- Id (PK), DanisanId (FK → Danisanlar.Id, Cascade), BaslangicTarihi, BitisTarihi
- OzetMetni (Gemini tarafından üretilen düzyazı özet), OrtalamaDuyguPuani, OlusturulmaZamani

**Seanslar**
- Id (PK), DanisanId (FK → Danisanlar.Id, Cascade), PsikologId, Tarih, Durum (enum), Notlar

### İlişki özeti (bire-çok / 1:N)

- Kullanicilar (Psikolog) 1 —— N Danisanlar
- Danisanlar 1 —— N GunlukKayitlari
- Danisanlar 1 —— N HaftalikRaporlar
- Danisanlar 1 —— N Seanslar

Raporuna basit bir ER diyagramı çizmek istersen (elle ya da draw.io / dbdiagram.io
gibi bir araçla), yukarıdaki 5 kutu ve ok yönleri yeterli olur.

### Enum'lar neden metin olarak saklanıyor?

`DuyguTuru` (CokOlumsuz..CokOlumlu) ve `SeansDurumu` gibi enum'lar, veritabanında
sayı yerine okunabilir metin (`"Olumlu"`, `"Tamamlandi"` gibi) olarak saklanıyor
(`HasConversion<string>()`). Bu, hem veritabanını SQLite görüntüleyici bir araçla
açtığında anlaşılır olmasını sağlıyor hem de ileride enum sırası değişirse
(örn. araya yeni bir değer eklenirse) eski kayıtların anlamının kaymasını önlüyor.

---

## 3) Sınıf Yapısı — Hangi OOP Kavramı Nerede?

| OOP Kavramı                  | Nerede kullanıldı                                                                 |
|-------------------------------|-------------------------------------------------------------------------------------|
| **Kalıtım (Inheritance)**     | `Psikolog : Kullanici`, `Stajyer : Kullanici` (soyut taban sınıf)                   |
| **Çok biçimlilik (Polymorphism)** | `Kullanici.DanisanSilebilirMi()` ve `RolAdi` — her alt sınıf kendi davranışını tanımlar; `DanisanService.DanisanSil` tek bir satırla (`islemiYapan.DanisanSilebilirMi()`), çağıran kim olursa olsun doğru kuralı uygular |
| **Soyutlama (Abstraction)**   | `Kullanici` soyut sınıfı; `IRepository<T>`, `IDuyguAnalizServisi` arayüzleri         |
| **Kapsülleme (Encapsulation)**| `Danisan.AdSoyad`, `GunlukKaydi.Metin` gibi property'ler, geçersiz değer girilirse özel istisna fırlatan private validasyon mantığıyla korunuyor (dışarıdan doğrudan alan erişimi yok) |
| **Arayüzler (Interfaces)**    | `IRepository<T>` (veri erişimini soyutlar), `IDuyguAnalizServisi` (AI sağlayıcısını soyutlar — Gemini yerine başka bir AI servisi (örn. Claude, projede ikinci bir uygulama olarak zaten hazır) de aynı arayüzle eklenebilir) |
| **Generics**                  | `IRepository<T>` / `Repository<T>` — tek bir sınıf, Danışan/GünlükKaydı/HaftalıkRapor/Seans için ayrı ayrı yazılmadan kullanılıyor |
| **İstisna Yönetimi (Exception Handling)** | Özel istisnalar: `DanisanBulunamadiException`, `GecersizGunlukKaydiException`, `YapayZekaServisiException`; her biri ilgili katmanda `try/catch` ile yakalanıp kullanıcıya anlamlı mesaj olarak gösteriliyor |
| **Koleksiyonlar**             | `List<T>`, `IEnumerable<T>`, LINQ (`Where`, `OrderBy`, `Average`) — örn. `RaporServisi.HaftalikRaporOlustur` içinde ortalama duygu puanı hesaplama |
| **Katmanlı Mimari**           | Core → DataAccess → Business → UI (yukarıdaki diyagram) |

### Somut örnek: çok biçimlilik nasıl "görünür" hale getirildi

```csharp
// Kullanici.cs (soyut taban sınıf)
public abstract bool DanisanSilebilirMi();
public abstract string RolAdi { get; }

// Psikolog.cs
public override bool DanisanSilebilirMi() => true;
public override string RolAdi => "Psikolog";

// Stajyer.cs
public override bool DanisanSilebilirMi() => false;
public override string RolAdi => "Stajyer";

// DanisanService.cs — ÇAĞIRAN KODUN "if (kullanıcı Psikolog mu Stajyer mi)" diye
// sormasına HİÇ gerek yok, polymorphism bunu otomatik hallediyor:
public void DanisanSil(int id, Kullanici islemiYapan)
{
    if (!islemiYapan.DanisanSilebilirMi())
        throw new InvalidOperationException($"{islemiYapan.RolAdi} rolündeki kullanıcılar danışan kaydı silemez.");
    // ...
}
```

Bu örneği raporunun "OOP ilkeleri" bölümünde, ekran görüntüsüyle birlikte
("Stajyer ile giriş yapınca silme butonu/denemesi engelleniyor") kullanman çok
güçlü bir kanıt olur.

---

## 4) "Karşılaşılan Zorluklar ve Çözümleri" bölümü için gerçek örnekler

Rapor isteniyor diye uydurma yazmak yerine, bu projede gerçekten karşılaşılan/
karşılaşabileceğin şu noktaları kullanabilirsin:

1. **Veritabanı seçimi:** Başlangıçta PostgreSQL düşünüldü, Windows'ta kurulum
   sırasında `database cluster initialisation failed` gibi hatalarla karşılaşıldı
   (genelde kullanıcı adında Türkçe karakter/TEMP yolu sorunları). Bu, projenin
   zaman çizelgesini riske attığı için SQLite'a geçildi — dosya tabanlı olduğu
   için ayrı bir servis kurulumu gerektirmiyor.
2. **AI servisinin güvenilirliği:** Gemini API'ye her istek internet/anahtar
   sorunu yüzünden başarısız olabilir. Çözüm: `GunlukKaydiService` içinde AI
   çağrısı ayrı bir `try/catch` ile sarıldı — analiz başarısız olsa bile
   danışanın yazdığı metin kaybolmuyor, kayıt yine de veritabanına yazılıyor.
3. **DevExpress'e geçiş:** Tasarım ilk aşamada standart WinForms kontrolleriyle
   yapıldı (mantığın doğruluğunu önce garanti altına almak için), sonra
   DevExpress kontrolleriyle değiştirildi — bu sayede iş mantığı hatalarıyla
   arayüz/kütüphane hatalarını aynı anda debug etmek zorunda kalınmadı.

---

## 5) Demo Senaryosu (Sunum için)

1. Dr. Ayşe Yılmaz (Psikolog) olarak giriş yap.
2. Yeni bir danışan ekle.
3. O danışana 2-3 günlük kayıt ekle (farklı duygu tonlarında metinler yaz) —
   her birinde Gemini'nin canlı analiz sonucunu göster.
4. Haftalık rapor oluştur, Gemini'nin ürettiği özeti göster.
5. Mehmet Stajyer olarak giriş yap, aynı danışanı silmeyi dene → engellendiğini göster.
6. Dr. Ayşe olarak tekrar giriş yap, danışanı sil → başarılı olduğunu göster.
7. (varsa) Boş metinle kayıt eklemeyi dene → anlamlı hata mesajını göster.

Bu akış, hem CRUD'u hem yetkilendirme/çok biçimliliği hem de AI entegrasyonunu
tek bir akıcı demoda gösteriyor.
