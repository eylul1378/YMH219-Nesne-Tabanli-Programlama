namespace ImageClassifier.Core;

/// <summary>Toplu tahminde tek bir dosyanın sonucu: başarılıysa Sonuc, değilse Hata doludur.</summary>
public class TopluSonucSatiri
{
    public string DosyaYolu { get; }
    public TahminSonucu? Sonuc { get; }
    public string? Hata { get; }

    /// <summary>
    /// Dosyanın bulunduğu klasörün adı modelin bir kategorisiyle aynıysa (ör. ...\roses\resim.jpg)
    /// bu ad "beklenen" kategori kabul edilir ve tahminin doğru olup olmadığı hesaplanabilir.
    /// </summary>
    public string? BeklenenKategori { get; }

    public bool Basarili => Sonuc != null;
    public bool? Dogru => Sonuc != null && BeklenenKategori != null ? Sonuc.Kategori == BeklenenKategori : null;

    public TopluSonucSatiri(string dosyaYolu, TahminSonucu? sonuc, string? hata, string? beklenenKategori)
    {
        DosyaYolu = dosyaYolu;
        Sonuc = sonuc;
        Hata = hata;
        BeklenenKategori = beklenenKategori;
    }
}

/// <summary>
/// Bir klasördeki (isteğe bağlı olarak alt klasörlerdeki) tüm görüntüleri sırayla tahmin eder.
/// Bozuk veya okunamayan dosyalar işlemi durdurmaz; hata olarak listelenir.
/// </summary>
public class TopluTahminci
{
    private readonly Siniflandirici _siniflandirici;

    public TopluTahminci(Siniflandirici siniflandirici)
    {
        _siniflandirici = siniflandirici ?? throw new ArgumentNullException(nameof(siniflandirici));
    }

    /// <summary>Klasördeki desteklenen görüntü dosyalarını bulur.</summary>
    public static List<string> GorselleriBul(string klasor, bool altKlasorler)
    {
        if (!Directory.Exists(klasor))
            throw new DirectoryNotFoundException($"Klasör bulunamadı: {klasor}");

        var secenek = altKlasorler ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        return Directory.EnumerateFiles(klasor, "*.*", secenek)
            .Where(VeriSetiOkuyucu.DesteklenenGorsel)
            .OrderBy(f => f, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// Dosyaları tahmin eder. Her dosyadan sonra ilerleme bildirilir; iptal edilirse o ana kadarki sonuçlar döner.
    /// </summary>
    public List<TopluSonucSatiri> Tahminle(IReadOnlyList<string> dosyalar,
        IProgress<(int Islenen, int Toplam, TopluSonucSatiri Son)>? ilerleme = null,
        CancellationToken iptal = default)
    {
        var sonuclar = new List<TopluSonucSatiri>(dosyalar.Count);
        foreach (string dosya in dosyalar)
        {
            if (iptal.IsCancellationRequested) break;

            string klasorAdi = Path.GetFileName(Path.GetDirectoryName(dosya) ?? string.Empty);
            string? beklenen = _siniflandirici.Kategoriler.FirstOrDefault(k =>
                k.Equals(klasorAdi, StringComparison.OrdinalIgnoreCase));

            TopluSonucSatiri satir;
            try
            {
                satir = new TopluSonucSatiri(dosya, _siniflandirici.Tahmin(dosya), null, beklenen);
            }
            catch (GecersizGoruntuHatasi ex)
            {
                satir = new TopluSonucSatiri(dosya, null, ex.Message.Split('\n')[0], beklenen);
            }

            sonuclar.Add(satir);
            ilerleme?.Report((sonuclar.Count, dosyalar.Count, satir));
        }
        return sonuclar;
    }

    /// <summary>Başarılı tahminlerin kategorilere göre dağılımı.</summary>
    public static Dictionary<string, int> KategoriDagilimi(IEnumerable<TopluSonucSatiri> sonuclar) =>
        sonuclar.Where(s => s.Sonuc != null)
                .GroupBy(s => s.Sonuc!.Kategori)
                .OrderByDescending(g => g.Count())
                .ToDictionary(g => g.Key, g => g.Count());

    /// <summary>Beklenen kategorisi bilinen dosyalarda doğruluk oranı; hiç yoksa null.</summary>
    public static double? Dogruluk(IEnumerable<TopluSonucSatiri> sonuclar)
    {
        var bilinen = sonuclar.Where(s => s.Dogru.HasValue).ToList();
        return bilinen.Count == 0 ? null : (double)bilinen.Count(s => s.Dogru == true) / bilinen.Count;
    }
}
