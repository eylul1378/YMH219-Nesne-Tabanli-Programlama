namespace ImageClassifier.Core;

/// <summary>
/// Bir görüntü için modelin verdiği sonuç: en olası kategori, güven skoru
/// ve tüm kategorilerin olasılıkları (büyükten küçüğe sıralı).
/// </summary>
public class TahminSonucu
{
    public string DosyaYolu { get; }
    public string Kategori { get; }

    /// <summary>En olası kategorinin olasılığı (0-1).</summary>
    public float Guven { get; }

    public IReadOnlyList<KategoriSkoru> TumSkorlar { get; }
    public DateTime Zaman { get; } = DateTime.Now;

    public TahminSonucu(string dosyaYolu, IReadOnlyList<KategoriSkoru> tumSkorlar)
    {
        if (tumSkorlar.Count == 0)
            throw new ArgumentException("Tahmin sonucu en az bir kategori skoru içermelidir.", nameof(tumSkorlar));

        DosyaYolu = dosyaYolu;
        TumSkorlar = tumSkorlar.OrderByDescending(s => s.Olasilik).ToList();
        Kategori = TumSkorlar[0].Kategori;
        Guven = TumSkorlar[0].Olasilik;
    }

    /// <summary>Güven düşükse (ör. modelin bilmediği bir görüntü) kullanıcıyı uyarmak için.</summary>
    public bool DusukGuven(float esik = 0.6f) => Guven < esik;

    public override string ToString() =>
        $"{Path.GetFileName(DosyaYolu)} → {Kategori} (%{Guven * 100:0.0})";
}
