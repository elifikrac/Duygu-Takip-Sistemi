namespace DuyguTakipSistemi.Core.Entities;

/// <summary>
/// Tam yetkili kullanıcı: kendi danışanlarını ekleyebilir, güncelleyebilir ve silebilir.
/// </summary>
public class Psikolog : Kullanici
{
    public string Unvan { get; set; } = "Uzman Psikolog";

    public string? LisansNo { get; set; }

    public ICollection<Danisan> Danisanlar { get; set; } = new List<Danisan>();

    public override bool DanisanSilebilirMi() => true;

    public override string RolAdi => "Psikolog";

    public override bool KullaniciEkleyebilirMi() => true;
}
