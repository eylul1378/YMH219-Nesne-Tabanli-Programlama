namespace Translator.Core;

/// <summary>
/// Çeviri yapılabilecek bir dil: ISO kodu (API'ye gönderilen) ve Türkçe adı (arayüzde gösterilen).
/// </summary>
public sealed record Dil(string Kod, string Ad)
{
    /// <summary>Kaynak dilin servis tarafından otomatik bulunmasını ifade eden özel değer.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool OtomatikAlgila => Kod == Diller.OtomatikKod;

    public override string ToString() => OtomatikAlgila ? Ad : $"{Ad} ({Kod})";
}

/// <summary>Uygulamada seçilebilen hazır dil listesi.</summary>
public static class Diller
{
    public const string OtomatikKod = "auto";

    public static readonly Dil Otomatik = new(OtomatikKod, "Dili otomatik algıla");
    public static readonly Dil Turkce = new("tr", "Türkçe");
    public static readonly Dil Ingilizce = new("en", "İngilizce");

    /// <summary>Hedef olarak seçilebilen diller (alfabetik, Türkçe ve İngilizce başta).</summary>
    public static IReadOnlyList<Dil> Tumu { get; } = new List<Dil>
    {
        Turkce,
        Ingilizce,
        new("de", "Almanca"),
        new("ar", "Arapça"),
        new("az", "Azerbaycanca"),
        new("zh-CN", "Çince"),
        new("fr", "Fransızca"),
        new("ko", "Korece"),
        new("nl", "Felemenkçe"),
        new("es", "İspanyolca"),
        new("it", "İtalyanca"),
        new("ja", "Japonca"),
        new("pt", "Portekizce"),
        new("ru", "Rusça"),
        new("el", "Yunanca")
    };

    /// <summary>Kaynak dil listesi: başta "otomatik algıla" seçeneği vardır.</summary>
    public static IReadOnlyList<Dil> KaynakDiller { get; } = new[] { Otomatik }.Concat(Tumu).ToList();

    /// <summary>Koda göre dili bulur; bilinmeyen kodda null döner.</summary>
    public static Dil? Bul(string? kod) =>
        string.IsNullOrWhiteSpace(kod)
            ? null
            : KaynakDiller.FirstOrDefault(d => d.Kod.Equals(kod.Trim(), StringComparison.OrdinalIgnoreCase));
}
