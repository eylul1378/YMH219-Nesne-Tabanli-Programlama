using Microsoft.ML.Data;

namespace ImageClassifier.Core;

/// <summary>
/// Veri setindeki bir görüntü dosyası ve ait olduğu kategori (etiket).
/// Klasör yapısından okunur: Veri\flower_photos\&lt;kategori&gt;\&lt;resim&gt;.jpg
/// </summary>
public class GoruntuKaydi
{
    public string DosyaYolu { get; set; } = string.Empty;
    public string Etiket { get; set; } = string.Empty;
}

/// <summary>
/// Modele verilen girdi: görüntünün ham baytları ve (eğitimde) etiketi.
/// Tahmin sırasında Etiket boş bırakılır.
/// </summary>
public class ModelGirdisi
{
    public byte[] Goruntu { get; set; } = Array.Empty<byte>();
    public string Etiket { get; set; } = string.Empty;
}

/// <summary>
/// Modelin çıktısı: tahmin edilen etiket ve her kategori için olasılık (güven) skoru.
/// </summary>
public class ModelCiktisi
{
    [ColumnName("PredictedLabel")]
    public string TahminEdilenEtiket { get; set; } = string.Empty;

    /// <summary>Kategorilerin olasılıkları; sırası modelin etiket sırası ile aynıdır.</summary>
    [ColumnName("Score")]
    public float[] Skorlar { get; set; } = Array.Empty<float>();
}

/// <summary>Bir kategori ve o kategoriye ait güven skoru (0-1).</summary>
public record KategoriSkoru(string Kategori, float Olasilik)
{
    public override string ToString() => $"{Kategori}: %{Olasilik * 100:0.0}";
}
