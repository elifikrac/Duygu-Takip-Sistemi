# Danışan Duygu Takip ve Analiz Sistemi

Psikologların, danışanlarını yönetebildiği; danışanların seanslar arasında
istedikleri an duygu/düşüncelerini yazılı olarak kaydedebildiği ve her kaydın
**yapay zeka (Anthropic Claude API)** ile otomatik duygu analizinden geçirildiği,
Windows masaüstü (WinForms) uygulaması. Haftalık dönemlerde, o haftaki
kayıtlardan yapay zeka destekli bir özet rapor üretilir.

Nesne Tabanlı Programlama dersi dönem sonu projesi olarak geliştirilmiştir.

## Özellikler

- Şifreli giriş (e-posta + şifre; şifreler salt + SHA-256 ile hash'lenerek saklanır)
- Üç rol: Psikolog, Stajyer (Asistan) ve Danışan — hepsi aynı "Kullanicilar" tablosuna
  (TPH) eşlenen, Kullanici'den türeyen ayrı sınıflar; yetki farkları çok biçimlilik
  (polymorphism) ile uygulanır:
  - Yalnızca Psikolog danışan/kayıt/rapor/seans silebilir ve yeni asistan/doktor hesabı ekleyebilir.
  - Stajyer (Asistan), danışan paylaşımlarına ve haftalık raporlara erişemez; yalnızca
    seansları görüntüleyebilir ve yeni seans ekleyebilir.
  - Danışan, psikoloğun/asistanın gördüğü hiçbir personel ekranına erişemez; yalnızca
    kendi paylaşımlarını görebilir, yeni paylaşım ekleyebilir, öneriler menüsüne bakabilir
    ve seans talebinde bulunabilir.
- Her kullanıcı için, sol üstteki "☰" menü butonundan ulaşılan bir profil ekranı
- Psikolog/Stajyer ana ekranında "Yapılacak Seanslar" + "Hatırlatma Notlarım" (kişisel
  notlar); "Danışan Paylaşımları" ve "Haftalık AI Raporu" özetlerine ☰ → Profil üzerinden ulaşılır
- Danışan kaydı oluşturma (artık kendi e-posta + şifresiyle), listeleme, silme
- Günlük duygu kaydı ekleme + otomatik AI duygu analizi (etiket, güven skoru, kısa yorum)
- Haftalık rapor oluşturma (AI tarafından üretilen metinsel özet + ortalama duygu puanı) ve silme
- Haftalık raporu yazdırma / PDF'e aktarma (`PrintDocument` + `PrintPreviewDialog`)
- Seans (randevu) planlama, listeleme, silme
- Danışan tarafı: seans talebi gönderme (psikoloğun mesaj kutusuna düşer), sabit/önceden
  yazılmış (AI ile üretilmeyen) anksiyete/panik atak/kaygı/depresyon için rahatlama
  önerileri, giriş ekranında 5 dakikada bir değişen sakinleştirici alıntılar (≥30 adet, sabit veri)
- DevExpress tabanlı, skin destekli arayüz

## Kullanılan Teknolojiler

- **.NET 8** / **C#** — WinForms masaüstü uygulaması
- **DevExpress WinForms** — kullanıcı arayüzü bileşenleri (GridControl, LookUpEdit, SimpleButton, XtraForm + skin, vb.)
- **Entity Framework Core** + **SQLite** — veri erişimi ve kalıcılık
- **Anthropic Claude API** (`claude-haiku-4-5`) — günlük kayıtların duygu analizi ve haftalık özet üretimi (bkz. aşağıdaki "Yapay Zeka Kullanımı Hakkında Not")
- **xUnit** — birim testleri
- **Git / GitHub** — sürüm kontrolü

## Mimari

Katmanlı mimari: `Core` (varlıklar, arayüzler, istisnalar) → `DataAccess` (EF Core + SQLite)
→ `Business` (iş kuralları + AI entegrasyonu) → `UI` (WinForms + DevExpress).
Detaylı açıklama ve ER diyagramı için `docs/RAPOR-DESTEK-MATERYALI.md` dosyasına bakın.

## Proje Yapısı

```
DuyguTakipSistemi.sln
src/
  DuyguTakipSistemi.Core/        Varlıklar, enum'lar, istisnalar, arayüzler (dış bağımlılık yok)
  DuyguTakipSistemi.DataAccess/  EF Core DbContext, Repository<T>, SQLite
  DuyguTakipSistemi.Business/    Servisler (DanisanService, GunlukKaydiService, RaporServisi, SeansServisi), Claude/Gemini AI entegrasyonu
  DuyguTakipSistemi.UI/          WinForms ekranları (DevExpress kontrolleriyle)
tests/
  DuyguTakipSistemi.Tests/       xUnit birim testleri
tools/
  DuyguTakipSistemi.KonsolDemo/  Gerçek veritabanı/AI olmadan, Core+Business akışını gösteren konsol demo
docs/
  7-GUNLUK-PLAN.md               Geliştirme takvimi
  KURULUM-REHBERI.md             Visual Studio, DevExpress, GitHub, AI API (Gemini/Claude) kurulum adımları
  RAPOR-DESTEK-MATERYALI.md      Yazılı rapor için ER diyagramı ve OOP/sınıf haritası
```

## Nasıl Çalıştırılır

1. `docs/KURULUM-REHBERI.md` dosyasındaki adımları takip ederek Visual Studio 2026
   (.NET masaüstü geliştirme iş yükü) ve DevExpress deneme sürümünü kurun.
2. `src/DuyguTakipSistemi.UI/appsettings.json.ornek` dosyasını `appsettings.json`
   olarak kopyalayın ve `"Claude"` bölümüne kendi Anthropic Claude API anahtarınızı
   girin (`"Gemini"` bölümü şema gereği dosyada bulunmalı, ama boş bırakılabilir —
   uygulama varsayılan olarak Claude'u kullanıyor).
3. `DuyguTakipSistemi.sln` dosyasını Visual Studio ile açın, `DuyguTakipSistemi.UI`
   projesini Startup Project yapın ve F5 ile çalıştırın.

İlk çalıştırmada SQLite veritabanı otomatik oluşturulur ve örnek bir Psikolog +
Stajyer + Danışan kullanıcısıyla doldurulur. Demo giriş bilgileri:

| Rol | E-posta | Şifre |
|---|---|---|
| Psikolog (Dr. Ayşe Yılmaz) | `ayseyilmaz@klinik.test` | `Psikolog123!` |
| Stajyer (Elif Kaya) | `elifkaya@klinik.test` | `Asistan123!` |
| Danışan (Zeynep Demir) | `zeynepdemir@klinik.test` | `Danisan123!` |

> Not: Bu demo veriler yalnızca veritabanı dosyası (`duygu_takip.db`) ilk kez
> oluşturulurken eklenir. Daha önce çalıştırdıysanız ve yeni şifreli giriş
> sistemiyle giremiyorsanız, `duygu_takip.db` dosyasını (genelde
> `src/DuyguTakipSistemi.UI/bin/Debug/...` altında) silip uygulamayı tekrar
> çalıştırın — veritabanı yeni şemayla ve hash'lenmiş şifrelerle yeniden oluşur.

## Yapay Zeka Kullanımı Hakkında Not

Bu projenin kod geliştirme sürecinde Claude (Anthropic) bir yapay zeka asistanı
olarak kullanılmıştır. Ayrıca uygulamanın kendisi de, günlük kayıtların duygu
analizini ve haftalık özetlerini üretmek için **Anthropic Claude API**'sini
(bulut tabanlı LLM, `claude-haiku-4-5` modeli) çalışma zamanında kullanmaktadır.
(Projede, `IDuyguAnalizServisi` arayüzü sayesinde aynı sözleşmeyi uygulayan
alternatif bir Google Gemini entegrasyonu da bulunmaktadır — `Program.cs`'teki
ilgili satırlar değiştirilerek kolayca ona geçilebilir.)

## Lisans / Akademik Not

Bu proje, bir üniversite dönem sonu ödevi kapsamında bireysel olarak geliştirilmiştir.
