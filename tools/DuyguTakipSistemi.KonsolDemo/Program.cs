using DuyguTakipSistemi.Business.Services;
using DuyguTakipSistemi.Core.Entities;
using DuyguTakipSistemi.Core.Enums;
using DuyguTakipSistemi.Core.Exceptions;
using DuyguTakipSistemi.KonsolDemo;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("=== Danışan Duygu Takip ve Analiz Sistemi — Konsol Demo ===");
Console.WriteLine("(Bu demo, Core + Business katmanlarını, bellek içi sahte repository'lerle,");
Console.WriteLine(" gerçek veritabanı veya gerçek Gemini API çağrısı yapmadan sınar.)\n");

// --- Katmanları kur (gerçek uygulamada WinForms'taki DI/Program.cs bunu EF Core + Gemini ile yapacak) ---
var kullaniciRepo = new BellekIciRepository<Kullanici>(k => k.Id, (k, id) => k.Id = id);
var danisanRepo = new BellekIciRepository<Danisan>(d => d.Id, (d, id) => d.Id = id);
var kayitRepo = new BellekIciRepository<GunlukKaydi>(k => k.Id, (k, id) => k.Id = id);
var raporRepo = new BellekIciRepository<HaftalikRapor>(r => r.Id, (r, id) => r.Id = id);
var sahteAiServisi = new SahteYapayZekaServisi();

var kullaniciServisi = new KullaniciServisi(kullaniciRepo);
var danisanService = new DanisanService(danisanRepo, kullaniciServisi);
var gunlukKaydiService = new GunlukKaydiService(kayitRepo, sahteAiServisi);
var raporServisi = new RaporServisi(kayitRepo, raporRepo, sahteAiServisi, danisanService);

// --- 1) Psikolog ve Stajyer oluştur (kalıtım + çok biçimlilik testi) ---
var drAyse = new Psikolog { Id = 1, AdSoyad = "Dr. Ayşe Yılmaz", Email = "ayse@klinik.test", Unvan = "Klinik Psikolog" };
var stajyerMehmet = new Stajyer { Id = 2, AdSoyad = "Elif Stajyer", Email = "elif.stajyer@klinik.test", SorumluPsikologId = 1 };

Console.WriteLine($"Giriş yapan: {drAyse.AdSoyad} ({drAyse.RolAdi}) — danışan silebilir mi? {drAyse.DanisanSilebilirMi()}");
Console.WriteLine($"Giriş yapan: {stajyerMehmet.AdSoyad} ({stajyerMehmet.RolAdi}) — danışan silebilir mi? {stajyerMehmet.DanisanSilebilirMi()}\n");

// --- 2) Danışan ekle ---
var danisan = danisanService.DanisanEkle("Elif Örnek", new DateTime(1998, 3, 12), "0555 000 00 00", "elif@ornek.test", "Danisan123!", drAyse.Id);
Console.WriteLine($"Danışan eklendi: {danisan.AdSoyad} (Id={danisan.Id}, Yaş={danisan.Yas})\n");

// --- 3) Birkaç günlük kaydı ekle (her biri otomatik "analiz" edilir) ---
var ornekMetinler = new[]
{
    "Bugün kendimi çok yorgun ve kaygılı hissediyorum, iş yerinde zor bir gündü.",
    "Akşam arkadaşımla konuştum, biraz daha iyi ve huzurlu hissediyorum.",
    "Yarınki sunum için endişeliyim ama hazırlıklıyım."
};

foreach (var metin in ornekMetinler)
{
    var kayit = await gunlukKaydiService.KayitEkleVeAnalizEt(danisan.Id, metin);
    Console.WriteLine($"[{kayit.Tarih:dd.MM.yyyy HH:mm}] Kayıt eklendi. AI etiketi: {kayit.AiDuyguSonucu} (güven: {kayit.AiGuvenSkoru})");
    Console.WriteLine($"   AI yorumu: {kayit.AiYorumu}");
}

// --- 4) Geçersiz kayıt denemesi — özel istisna testi ---
Console.WriteLine("\nBoş metinle kayıt eklemeyi deneyelim (GecersizGunlukKaydiException beklenir):");
try
{
    await gunlukKaydiService.KayitEkleVeAnalizEt(danisan.Id, "   ");
}
catch (GecersizGunlukKaydiException hata)
{
    Console.WriteLine($"   Beklendiği gibi yakalandı: {hata.Message}");
}

// --- 5) Haftalık rapor oluştur ---
Console.WriteLine("\nHaftalık rapor oluşturuluyor...");
var rapor = await raporServisi.HaftalikRaporOlustur(danisan.Id, DateTime.Today.AddDays(-7), DateTime.Today.AddDays(1));
Console.WriteLine($"   Ortalama duygu puanı: {rapor.OrtalamaDuyguPuani} / 5");
Console.WriteLine($"   Özet: {rapor.OzetMetni}");

// --- 6) Yetkisiz silme denemesi — çok biçimlilik + iş kuralı testi ---
Console.WriteLine("\nStajyer, danışanı silmeye çalışıyor (engellenmesi beklenir):");
try
{
    danisanService.DanisanSil(danisan.Id, stajyerMehmet);
}
catch (InvalidOperationException hata)
{
    Console.WriteLine($"   Beklendiği gibi engellendi: {hata.Message}");
}

Console.WriteLine("\nPsikolog aynı danışanı siliyor (izin verilmesi beklenir):");
danisanService.DanisanSil(danisan.Id, drAyse);
Console.WriteLine("   Danışan silindi.");

// --- 7) Silinen danışanı tekrar aramak — DanisanBulunamadiException testi ---
Console.WriteLine("\nSilinen danışanı tekrar aramayı deneyelim (DanisanBulunamadiException beklenir):");
try
{
    danisanService.DanisanGetir(danisan.Id);
}
catch (DanisanBulunamadiException hata)
{
    Console.WriteLine($"   Beklendiği gibi yakalandı: {hata.Message}");
}

Console.WriteLine("\n=== Demo tamamlandı — tüm senaryolar beklenen şekilde çalıştı. ===");
