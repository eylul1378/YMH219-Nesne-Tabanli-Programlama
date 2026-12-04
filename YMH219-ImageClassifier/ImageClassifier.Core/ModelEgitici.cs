using Microsoft.ML;
using Microsoft.ML.Data;
using Microsoft.ML.Vision;

namespace ImageClassifier.Core;

/// <summary>Eğitim sonunda hesaplanan başarı ölçümleri.</summary>
public record EgitimSonucu(
    int EgitimGoruntuSayisi,
    int TestGoruntuSayisi,
    double Dogruluk,
    double MakroDogruluk,
    double LogKayip,
    TimeSpan Sure,
    string KarisiklikMatrisi);

/// <summary>
/// ML.NET ImageClassificationTrainer (transfer öğrenme) ile görüntü sınıflandırma modeli eğitir.
/// Önceden eğitilmiş bir ağ (MobileNetV2) görüntü özelliklerini çıkarır, son katman bizim kategorilerimizle eğitilir.
/// Bu yöntem Visual Studio ML.NET Model Builder'ın görüntü sınıflandırmada kullandığı yöntemle aynıdır.
/// </summary>
public class ModelEgitici
{
    public const string GoruntuKolonu = "Goruntu";
    public const string EtiketKolonu = "Etiket";
    public const string EtiketAnahtarKolonu = "EtiketAnahtari";

    private readonly MLContext _ml = new(seed: 1);

    /// <summary>Eğitim sırasında ilerleme mesajları (aşama, epoch, doğruluk).</summary>
    public event EventHandler<string>? Ilerleme;

    public int EpochSayisi { get; set; } = 40;
    public float OgrenmeOrani { get; set; } = 0.01f;
    public int YiginBoyutu { get; set; } = 16;

    /// <summary>Verinin test için ayrılacak oranı (0.2 = %20).</summary>
    public double TestOrani { get; set; } = 0.2;

    /// <summary>
    /// Verilen etiketli görüntülerle modeli eğitir, test verisiyle değerlendirir ve .zip olarak kaydeder.
    /// </summary>
    public EgitimSonucu Egit(IReadOnlyList<GoruntuKaydi> kayitlar, string modelDosyasi, string calismaKlasoru)
    {
        var baslangic = DateTime.Now;
        Directory.CreateDirectory(calismaKlasoru);

        // 1) Veriyi yükle ve karıştır
        IDataView veri = _ml.Data.LoadFromEnumerable(kayitlar);
        veri = _ml.Data.ShuffleRows(veri, seed: 1);

        // 2) Ön işleme: metin etiketi → sayısal anahtar, dosya yolu → ham görüntü baytları
        var onIsleme = _ml.Transforms.Conversion.MapValueToKey(EtiketAnahtarKolonu, nameof(GoruntuKaydi.Etiket))
            .Append(_ml.Transforms.LoadRawImageBytes(GoruntuKolonu, imageFolder: null, nameof(GoruntuKaydi.DosyaYolu)));
        IDataView hazirVeri = onIsleme.Fit(veri).Transform(veri);

        // 3) Eğitim / test ayrımı. Veri karıştırıldığı için rastgele bölünür.
        // Not: samplingKeyColumnName verilmez; o parametre aynı değere sahip satırları aynı tarafa koyar,
        // etiket kolonu verilirse bir kategorinin tamamı test setine düşer.
        var bolum = _ml.Data.TrainTestSplit(hazirVeri, testFraction: TestOrani, seed: 1);

        // 4) Transfer öğrenme ile sınıflandırıcı
        var secenekler = new ImageClassificationTrainer.Options
        {
            FeatureColumnName = GoruntuKolonu,
            LabelColumnName = EtiketAnahtarKolonu,
            Arch = ImageClassificationTrainer.Architecture.MobilenetV2,
            Epoch = EpochSayisi,
            BatchSize = YiginBoyutu,
            LearningRate = OgrenmeOrani,
            ValidationSet = bolum.TestSet,
            WorkspacePath = calismaKlasoru,
            TestOnTrainSet = false,
            // Önbellek yeniden kullanılmaz: veri seti veya bölme değişirse eski özellikler yanlış sonuç verir.
            ReuseTrainSetBottleneckCachedValues = false,
            ReuseValidationSetBottleneckCachedValues = false,
            MetricsCallback = m => IlerlemeBildir(m)
        };

        var egitimHatti = _ml.MulticlassClassification.Trainers.ImageClassification(secenekler)
            .Append(_ml.Transforms.Conversion.MapKeyToValue("PredictedLabel"));

        IlerlemeBildir("Eğitim başladı (ilk aşamada görüntü özellikleri çıkarılıyor, bu birkaç dakika sürebilir)...");
        ITransformer model = egitimHatti.Fit(bolum.TrainSet);

        // 5) Test verisiyle değerlendirme
        IDataView tahminler = model.Transform(bolum.TestSet);
        var olcumler = _ml.MulticlassClassification.Evaluate(tahminler, labelColumnName: EtiketAnahtarKolonu);

        // 6) Kaydet (tahmin sırasında yalnızca 'Goruntu' kolonu gerekir)
        string? klasor = Path.GetDirectoryName(Path.GetFullPath(modelDosyasi));
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);
        _ml.Model.Save(model, bolum.TrainSet.Schema, modelDosyasi);

        return new EgitimSonucu(
            EgitimGoruntuSayisi: (int)(bolum.TrainSet.GetRowCount() ?? Say(bolum.TrainSet)),
            TestGoruntuSayisi: (int)(bolum.TestSet.GetRowCount() ?? Say(bolum.TestSet)),
            Dogruluk: olcumler.MicroAccuracy,
            MakroDogruluk: olcumler.MacroAccuracy,
            LogKayip: olcumler.LogLoss,
            Sure: DateTime.Now - baslangic,
            KarisiklikMatrisi: olcumler.ConfusionMatrix.GetFormattedConfusionTable());
    }

    private static long Say(IDataView veri)
    {
        long n = 0;
        using var imlec = veri.GetRowCursor(Array.Empty<DataViewSchema.Column>());
        while (imlec.MoveNext()) n++;
        return n;
    }

    private void IlerlemeBildir(ImageClassificationTrainer.ImageClassificationMetrics m)
    {
        if (m.Bottleneck != null)
        {
            // Özellik çıkarma aşaması: her 200 görüntüde bir bilgi ver
            if (m.Bottleneck.Index % 200 == 0)
                IlerlemeBildir($"Özellik çıkarma ({m.Bottleneck.DatasetUsed}): {m.Bottleneck.Index} görüntü işlendi");
        }
        else if (m.Train != null)
        {
            IlerlemeBildir($"Epoch {m.Train.Epoch,3} | {m.Train.DatasetUsed,-10} | doğruluk %{m.Train.Accuracy * 100:0.0} | kayıp {m.Train.CrossEntropy:0.000}");
        }
    }

    private void IlerlemeBildir(string mesaj) => Ilerleme?.Invoke(this, $"[{DateTime.Now:HH:mm:ss}] {mesaj}");
}
