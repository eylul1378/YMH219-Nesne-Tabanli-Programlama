namespace ImageClassifier.App;

/// <summary>
/// Veri setindeki İngilizce klasör adlarını arayüzde gösterilecek Türkçe adlara çevirir.
/// Model farklı bir veri setiyle eğitilirse bilinmeyen adlar olduğu gibi gösterilir.
/// </summary>
public static class KategoriAdlari
{
    private static readonly Dictionary<string, string> Turkce = new(StringComparer.OrdinalIgnoreCase)
    {
        ["daisy"] = "Papatya",
        ["dandelion"] = "Karahindiba",
        ["roses"] = "Gül",
        ["sunflowers"] = "Ayçiçeği",
        ["tulips"] = "Lale"
    };

    public static string Turkcesi(string kategori) =>
        Turkce.TryGetValue(kategori, out var ad) ? ad : kategori;

    /// <summary>"Gül (roses)" biçiminde, hem Türkçe hem model etiketini gösterir.</summary>
    public static string Gosterim(string kategori)
    {
        string tr = Turkcesi(kategori);
        return tr.Equals(kategori, StringComparison.OrdinalIgnoreCase) ? kategori : $"{tr} ({kategori})";
    }
}
