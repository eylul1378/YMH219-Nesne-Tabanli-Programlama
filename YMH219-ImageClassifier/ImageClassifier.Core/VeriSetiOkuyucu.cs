namespace ImageClassifier.Core;

/// <summary>
/// Klasör yapısındaki etiketli görüntüleri okur. Her alt klasörün adı bir kategoridir:
/// <code>
/// flower_photos\
///   daisy\*.jpg
///   roses\*.jpg
///   ...
/// </code>
/// </summary>
public static class VeriSetiOkuyucu
{
    /// <summary>Modelin okuyabildiği görüntü uzantıları.</summary>
    public static readonly string[] Uzantilar = { ".jpg", ".jpeg", ".png", ".bmp" };

    public static bool DesteklenenGorsel(string dosya) =>
        Uzantilar.Contains(Path.GetExtension(dosya), StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Veri setindeki tüm görüntüleri etiketleriyle döndürür.
    /// </summary>
    /// <param name="klasor">Kategori klasörlerini içeren ana klasör.</param>
    /// <param name="kategoriBasinaEnFazla">Eğitim süresini sınırlamak için her kategoriden alınacak en fazla görüntü (0 = hepsi).</param>
    public static List<GoruntuKaydi> Oku(string klasor, int kategoriBasinaEnFazla = 0)
    {
        if (!Directory.Exists(klasor))
            throw new DirectoryNotFoundException($"Veri seti klasörü bulunamadı: {klasor}");

        var kayitlar = new List<GoruntuKaydi>();
        foreach (string kategoriKlasoru in Directory.GetDirectories(klasor).OrderBy(k => k))
        {
            string etiket = Path.GetFileName(kategoriKlasoru);
            var dosyalar = Directory.GetFiles(kategoriKlasoru)
                .Where(DesteklenenGorsel)
                .OrderBy(d => d)
                .AsEnumerable();
            if (kategoriBasinaEnFazla > 0)
                dosyalar = dosyalar.Take(kategoriBasinaEnFazla);

            kayitlar.AddRange(dosyalar.Select(d => new GoruntuKaydi { DosyaYolu = d, Etiket = etiket }));
        }

        int kategoriSayisi = kayitlar.Select(k => k.Etiket).Distinct().Count();
        if (kategoriSayisi < 2)
            throw new InvalidDataException(
                $"Eğitim için en az iki kategori klasörü gerekir; bulunan kategori sayısı: {kategoriSayisi}.");

        return kayitlar;
    }

    /// <summary>Kategori adlarını ve her kategorideki görüntü sayısını döndürür.</summary>
    public static Dictionary<string, int> KategoriSayilari(IEnumerable<GoruntuKaydi> kayitlar) =>
        kayitlar.GroupBy(k => k.Etiket).OrderBy(g => g.Key).ToDictionary(g => g.Key, g => g.Count());
}
