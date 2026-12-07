# Danışan Duygu Takip ve Analiz Sistemi

Psikologların, danışanlarını yönetebildiği; danışanların seanslar arasında
istedikleri an duygu/düşüncelerini yazılı olarak kaydedebildiği ve her kaydın
**Google Gemini API** ile otomatik duygu analizinden geçirildiği, Windows
masaüstü (WinForms) uygulaması. Haftalık dönemlerde, o haftaki kayıtlardan
yapay zeka destekli bir özet rapor üretilir.

Nesne Tabanlı Programlama dersi dönem sonu projesi olarak geliştirilmiştir.

## Kullanılan Teknolojiler

- **.NET 8** / **C#** — WinForms masaüstü uygulaması
- **DevExpress WinForms** — kullanıcı arayüzü bileşenleri (GridControl, LookUpEdit, SimpleButton, vb.)
- **Entity Framework Core** + **SQLite** — veri erişimi ve kalıcılık
- **Google Gemini API** (`gemini-flash-latest`, ücretsiz katman) — günlük kayıtların duygu analizi ve haftalık özet üretimi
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
  DuyguTakipSistemi.Business/    Servisler (DanisanService, GunlukKaydiService, RaporServisi), Gemini AI entegrasyonu
  DuyguTakipSistemi.UI/          WinForms ekranları (DevExpress kontrolleriyle)
tests/
  DuyguTakipSistemi.Tests/       xUnit birim testleri
tools/
  DuyguTakipSistemi.KonsolDemo/  Gerçek veritabanı/AI olmadan, Core+Business akışını gösteren konsol demo
docs/
  7-GUNLUK-PLAN.md               Geliştirme takvimi
  KURULUM-REHBERI.md             Visual Studio, DevExpress, GitHub, Gemini API kurulum adımları
  RAPOR-DESTEK-MATERYALI.md      Yazılı rapor için ER diyagramı ve OOP/sınıf haritası
```

## Nasıl Çalıştırılır

1. `docs/KURULUM-REHBERI.md` dosyasındaki adımları takip ederek Visual Studio 2026
   (.NET masaüstü geliştirme iş yükü) ve DevExpress deneme sürümünü kurun.
2. `src/DuyguTakipSistemi.UI/appsettings.json.ornek` dosyasını `appsettings.json`
   olarak kopyalayın ve kendi (ücretsiz) Google Gemini API anahtarınızı girin.
3. `DuyguTakipSistemi.sln` dosyasını Visual Studio ile açın, `DuyguTakipSistemi.UI`
   projesini Startup Project yapın ve F5 ile çalıştırın.

İlk çalıştırmada SQLite veritabanı otomatik oluşturulur ve örnek bir Psikolog +
Stajyer kullanıcısıyla doldurulur.

## Yapay Zeka Kullanımı Hakkında Not

Bu projenin kod geliştirme sürecinde Claude (Anthropic) bir yapay zeka asistanı
olarak kullanılmıştır. Ayrıca uygulamanın kendisi de, günlük kayıtların duygu
analizini ve haftalık özetlerini üretmek için Google Gemini API'sini (bulut tabanlı
LLM) çalışma zamanında kullanmaktadır. (Projede, aynı arayüzü uygulayan alternatif
bir Claude entegrasyonu da bulunmaktadır; varsayılan olarak ücretsiz olduğu için
Gemini etkindir.)

## Lisans / Akademik Not

Bu proje, bir üniversite dönem sonu ödevi kapsamında bireysel olarak geliştirilmiştir.
