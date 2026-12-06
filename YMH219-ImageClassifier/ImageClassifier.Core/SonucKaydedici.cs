using System.Globalization;
using System.Text;

namespace ImageClassifier.Core;

/// <summary>
/// Tahmin sonuçlarını dosyaya kaydeder:
/// <list type="bullet">
/// <item>.csv → Excel ile açılabilir tablo (tüm kategorilerin skorları dahil)</item>
/// <item>.txt → okunabilir rapor (özet, dağılım ve satır satır sonuçlar)</item>
/// </list>
/// </summary>
public static class SonucKaydedici
{
    // Türkçe Excel, CSV'de ayraç olarak noktalı virgül ve ondalık için virgül bekler.
    private const char Ayrac = ';';
    private static readonly CultureInfo Tr = CultureInfo.GetCultureInfo("tr-TR");

    public static void Kaydet(IReadOnlyList<TopluSonucSatiri> sonuclar, IReadOnlyList<string> kategoriler,
        string dosyaYolu, string? kaynakKlasor = null)
    {
        if (sonuclar.Count == 0)
            throw new InvalidOperationException("Kaydedilecek sonuç yok.");

        string uzanti = Path.GetExtension(dosyaYolu).ToLowerInvariant();
        string icerik = uzanti == ".csv"
            ? CsvOlustur(sonuclar, kategoriler, kaynakKlasor)
            : RaporOlustur(sonuclar, kaynakKlasor);

        // UTF-8 BOM: Excel'in Türkçe karakterleri doğru göstermesi için
        File.WriteAllText(dosyaYolu, icerik, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public static string CsvOlustur(IReadOnlyList<TopluSonucSatiri> sonuclar, IReadOnlyList<string> kategoriler,
        string? kaynakKlasor)
    {
        var sb = new StringBuilder();
        var baslik = new List<string> { "Dosya", "Tahmin", "Guven", "Beklenen", "Dogru", "Hata" };
        baslik.AddRange(kategoriler.Select(k => "Skor_" + k));
        sb.AppendLine(string.Join(Ayrac, baslik.Select(Kacis)));

        foreach (var s in sonuclar)
        {
            var hucreler = new List<string>
            {
                GoreliYol(s.DosyaYolu, kaynakKlasor),
                s.Sonuc?.Kategori ?? "",
                s.Sonuc != null ? s.Sonuc.Guven.ToString("0.0000", Tr) : "",
                s.BeklenenKategori ?? "",
                s.Dogru switch { true => "Evet", false => "Hayır", null => "" },
                s.Hata ?? ""
            };
            foreach (string kategori in kategoriler)
            {
                var skor = s.Sonuc?.TumSkorlar.FirstOrDefault(k => k.Kategori == kategori);
                hucreler.Add(skor != null ? skor.Olasilik.ToString("0.0000", Tr) : "");
            }
            sb.AppendLine(string.Join(Ayrac, hucreler.Select(Kacis)));
        }
        return sb.ToString();
    }

    public static string RaporOlustur(IReadOnlyList<TopluSonucSatiri> sonuclar, string? kaynakKlasor)
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 ImageClassifier - Tahmin Sonuçları");
        sb.AppendLine($"Tarih        : {DateTime.Now:dd.MM.yyyy HH:mm:ss}");
        if (kaynakKlasor != null) sb.AppendLine($"Klasör       : {kaynakKlasor}");
        sb.AppendLine($"Görüntü      : {sonuclar.Count}  (başarılı {sonuclar.Count(s => s.Basarili)}, hatalı {sonuclar.Count(s => !s.Basarili)})");
        double? dogruluk = TopluTahminci.Dogruluk(sonuclar);
        if (dogruluk.HasValue) sb.AppendLine($"Doğruluk     : %{(dogruluk.Value * 100).ToString("0.0", Tr)} (klasör adına göre)");
        sb.AppendLine("Dağılım      : " + string.Join(", ", TopluTahminci.KategoriDagilimi(sonuclar).Select(k => $"{k.Key}={k.Value}")));
        sb.AppendLine(new string('-', 90));

        foreach (var s in sonuclar)
        {
            string dosya = GoreliYol(s.DosyaYolu, kaynakKlasor);
            if (s.Sonuc == null)
                sb.AppendLine($"{dosya,-45} HATA: {s.Hata}");
            else
                sb.AppendLine($"{dosya,-45} {s.Sonuc.Kategori,-12} %{(s.Sonuc.Guven * 100).ToString("0.0", Tr),6}" +
                              (s.Dogru == false ? $"   (beklenen: {s.BeklenenKategori})" : ""));
        }
        return sb.ToString();
    }

    private static string GoreliYol(string yol, string? klasor) =>
        klasor != null ? Path.GetRelativePath(klasor, yol) : yol;

    /// <summary>Ayraç, tırnak veya satır sonu içeren hücreleri CSV kurallarına göre tırnak içine alır.</summary>
    private static string Kacis(string deger) =>
        deger.IndexOfAny(new[] { Ayrac, '"', '\n', '\r' }) >= 0 ? "\"" + deger.Replace("\"", "\"\"") + "\"" : deger;
}
