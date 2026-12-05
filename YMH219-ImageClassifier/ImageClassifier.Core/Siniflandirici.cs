using Microsoft.ML;
using Microsoft.ML.Data;

namespace ImageClassifier.Core;

/// <summary>
/// Eğitilmiş ML.NET modelini (.zip) yükler ve görüntüler için kategori tahmini yapar (Predict).
/// </summary>
public sealed class Siniflandirici : IDisposable
{
    private readonly MLContext _ml = new();
    private readonly PredictionEngine<ModelGirdisi, ModelCiktisi> _motor;

    /// <summary>PredictionEngine iş parçacığı güvenli değildir; aynı anda tek tahmin yapılır.</summary>
    private readonly object _kilit = new();

    public string ModelDosyasi { get; }

    /// <summary>Modelin tanıdığı kategoriler, skor dizisiyle aynı sırada.</summary>
    public IReadOnlyList<string> Kategoriler { get; }

    /// <summary>
    /// Modeli dosyadan yükler. Dosya yoksa veya geçerli bir ML.NET modeli değilse
    /// <see cref="ModelYuklemeHatasi"/> fırlatır.
    /// </summary>
    public Siniflandirici(string modelDosyasi)
    {
        ModelDosyasi = modelDosyasi;

        if (!File.Exists(modelDosyasi))
            throw new ModelYuklemeHatasi(
                $"Model dosyası bulunamadı:\n{modelDosyasi}\n\n" +
                "Modeli oluşturmak için ImageClassifier.Egitim projesini çalıştırın.");

        ITransformer model;
        try
        {
            model = _ml.Model.Load(modelDosyasi, out _);
        }
        catch (Exception ex) when (ex is InvalidDataException or FormatException or InvalidOperationException
                                       or ArgumentException or IOException)
        {
            throw new ModelYuklemeHatasi("Model dosyası okunamadı; dosya bozuk veya geçerli bir ML.NET modeli değil.", ex);
        }

        try
        {
            _motor = _ml.Model.CreatePredictionEngine<ModelGirdisi, ModelCiktisi>(model);
            Kategoriler = KategorileriOku(_motor.OutputSchema);
        }
        catch (Exception ex) when (ex is InvalidOperationException or ArgumentException)
        {
            throw new ModelYuklemeHatasi("Model bu uygulamanın beklediği girdi/çıktı yapısına uymuyor.", ex);
        }
    }

    /// <summary>
    /// Skor kolonunun "slot" adlarından kategori adlarını okur.
    /// Böylece skor dizisindeki her değerin hangi kategoriye ait olduğu bilinir.
    /// </summary>
    private static IReadOnlyList<string> KategorileriOku(DataViewSchema sema)
    {
        var skorKolonu = sema["Score"];
        VBuffer<ReadOnlyMemory<char>> adlar = default;
        skorKolonu.GetSlotNames(ref adlar);
        return adlar.DenseValues().Select(a => a.ToString()).ToList();
    }

    /// <summary>Dosyadaki görüntünün kategorisini tahmin eder.</summary>
    public TahminSonucu Tahmin(string dosyaYolu)
    {
        byte[] goruntu = GoruntuDogrulayici.DogrulaVeOku(dosyaYolu);
        return Tahmin(goruntu, dosyaYolu);
    }

    /// <summary>Bellekteki görüntü baytlarının kategorisini tahmin eder.</summary>
    public TahminSonucu Tahmin(byte[] goruntu, string kaynakAdi = "")
    {
        if (!GoruntuDogrulayici.GecerliImzaVar(goruntu) || !GoruntuDogrulayici.DosyaTam(goruntu))
            throw new GecersizGoruntuHatasi("Veri geçerli bir görüntü değil veya eksik.");

        ModelCiktisi cikti;
        try
        {
            lock (_kilit)
            {
                cikti = _motor.Predict(new ModelGirdisi { Goruntu = goruntu });
            }
        }
        catch (Exception ex) when (ex is not OutOfMemoryException)
        {
            // TensorFlow görüntüyü çözemezse (ör. imzası doğru ama içi bozuk dosya) buraya düşer.
            throw new GecersizGoruntuHatasi("Görüntü işlenemedi; dosya bozuk olabilir.", ex);
        }

        var skorlar = cikti.Skorlar
            .Select((olasilik, i) => new KategoriSkoru(i < Kategoriler.Count ? Kategoriler[i] : $"Kategori {i}", olasilik))
            .ToList();
        return new TahminSonucu(kaynakAdi, skorlar);
    }

    public void Dispose() => _motor.Dispose();
}

/// <summary>Model dosyası bulunamadığında veya okunamadığında fırlatılır.</summary>
public class ModelYuklemeHatasi : Exception
{
    public ModelYuklemeHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}
