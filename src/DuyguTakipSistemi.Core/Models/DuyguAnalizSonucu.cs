using DuyguTakipSistemi.Core.Enums;

namespace DuyguTakipSistemi.Core.Models;

/// <summary>
/// IDuyguAnalizServisi.MetniAnalizEt çağrısının sonucunu taşıyan basit bir veri transfer
/// nesnesi (DTO). Bir entity değildir, veritabanında doğrudan karşılığı yoktur.
/// </summary>
public class DuyguAnalizSonucu
{
    public DuyguTuru DuyguEtiketi { get; set; }

    /// <summary>0.0 - 1.0 arası güven skoru.</summary>
    public double GuvenSkoru { get; set; }

    public string KisaYorum { get; set; } = string.Empty;
}
