using System.Security.Cryptography;
using System.Text;

namespace DuyguTakipSistemi.Core.Guvenlik;

/// <summary>
/// Şifrelerin düz metin olarak hiçbir yerde saklanmaması için kullanılan yardımcı sınıf.
/// Her şifre için rastgele bir "salt" üretilir, SHA-256 ile salt+şifre hash'lenir ve
/// salt ile hash tek bir metinde ("saltHex:hashHex") birleştirilerek Kullanici.SifreHash
/// alanına yazılır — bu sayede veritabanı şeması için ayrı bir sütun gerekmez.
///
/// NOT: Akademik bir dönem projesi için SHA-256 + salt, düz metin saklamaya göre
/// önemli bir iyileştirmedir ve anlatması kolaydır. Üretim (production) bir sistemde
/// bunun yerine PBKDF2/BCrypt/Argon2 gibi "yavaş" (kasıtlı maliyetli) bir algoritma
/// tercih edilir; bu proje kapsamında bu fark raporun "geliştirilebilir noktalar"
/// bölümünde belirtilebilir.
/// </summary>
public static class SifreYardimcisi
{
    private const int SaltBoyutuByte = 16;

    /// <summary>
    /// Yeni bir şifre için rastgele salt üretir, hash'ler ve "saltHex:hashHex" biçiminde döner.
    /// </summary>
    public static string SifreHashOlustur(string duzMetinSifre)
    {
        var salt = RandomNumberGenerator.GetBytes(SaltBoyutuByte);
        var hash = HashHesapla(duzMetinSifre, salt);
        return $"{Convert.ToHexString(salt)}:{Convert.ToHexString(hash)}";
    }

    /// <summary>
    /// Girilen düz metin şifrenin, saklanan "saltHex:hashHex" değeriyle eşleşip eşleşmediğini
    /// sabit zamanlı (timing-attack'e karşı dirençli) bir karşılaştırmayla kontrol eder.
    /// </summary>
    public static bool SifreDogrula(string duzMetinSifre, string saklananHash)
    {
        var parcalar = saklananHash.Split(':');
        if (parcalar.Length != 2)
        {
            return false;
        }

        try
        {
            var salt = Convert.FromHexString(parcalar[0]);
            var beklenenHash = Convert.FromHexString(parcalar[1]);
            var girilenHash = HashHesapla(duzMetinSifre, salt);
            return CryptographicOperations.FixedTimeEquals(girilenHash, beklenenHash);
        }
        catch (FormatException)
        {
            // Saklanan değer beklenen hex formatında değilse (örn. eski "demo" verisi),
            // güvenli tarafta kalıp giriş reddedilir.
            return false;
        }
    }

    private static byte[] HashHesapla(string sifre, byte[] salt)
    {
        var sifreBaytlari = Encoding.UTF8.GetBytes(sifre);
        var birlesmis = new byte[salt.Length + sifreBaytlari.Length];
        Buffer.BlockCopy(salt, 0, birlesmis, 0, salt.Length);
        Buffer.BlockCopy(sifreBaytlari, 0, birlesmis, salt.Length, sifreBaytlari.Length);
        return SHA256.HashData(birlesmis);
    }
}
