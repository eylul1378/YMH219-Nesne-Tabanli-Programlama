namespace Translator.Core;

/// <summary>
/// Tek bir çeviri işleminin sonucu. Geçmiş listesinde de bu nesneler tutulur.
/// </summary>
public sealed class CeviriSonucu
{
    public string KaynakMetin { get; }
    public string CevrilmisMetin { get; }
    public Dil Kaynak { get; }
    public Dil Hedef { get; }

    /// <summary>Kaynak "otomatik algıla" seçildiyse servisin bulduğu dil (bulunamadıysa null).</summary>
    public Dil? AlgilananDil { get; }

    /// <summary>Servisin çeviri kalitesi/eşleşme oranı (0-1). Servis bildirmezse null.</summary>
    public double? Eslesme { get; }

    public DateTime Zaman { get; } = DateTime.Now;

    public CeviriSonucu(string kaynakMetin, string cevrilmisMetin, Dil kaynak, Dil hedef,
        Dil? algilananDil = null, double? eslesme = null)
    {
        KaynakMetin = kaynakMetin;
        CevrilmisMetin = cevrilmisMetin;
        Kaynak = kaynak;
        Hedef = hedef;
        AlgilananDil = algilananDil;
        Eslesme = eslesme;
    }

    /// <summary>Gerçekte kullanılan kaynak dil (otomatik algılandıysa algılanan dil).</summary>
    public Dil EtkinKaynak => Kaynak.OtomatikAlgila && AlgilananDil != null ? AlgilananDil : Kaynak;

    public override string ToString() =>
        $"[{Zaman:HH:mm}] {EtkinKaynak.Ad} → {Hedef.Ad}: {KisaMetin(KaynakMetin)} → {KisaMetin(CevrilmisMetin)}";

    private static string KisaMetin(string metin, int uzunluk = 40)
    {
        string tekSatir = metin.ReplaceLineEndings(" ");
        return tekSatir.Length <= uzunluk ? tekSatir : tekSatir[..uzunluk] + "…";
    }
}
