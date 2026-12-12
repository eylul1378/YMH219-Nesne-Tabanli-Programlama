using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Translator.Core;

/// <summary>
/// Yapılan çevirilerin listesi. En yeni çeviri listenin başındadır.
/// Uygulama kapanıp açıldığında kaybolmaması için JSON dosyasında saklanabilir;
/// ayrıca kullanıcının seçtiği yere TXT veya CSV olarak dışa aktarılabilir.
/// </summary>
public class CeviriGecmisi
{
    /// <summary>Dosyanın çok büyümemesi için saklanan en fazla kayıt sayısı.</summary>
    public const int EnFazlaKayit = 200;

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        // Türkçe karakterler dosyada ç gibi değil, okunabilir hâlde yazılsın.
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private readonly List<CeviriSonucu> _kayitlar = new();

    public IReadOnlyList<CeviriSonucu> Kayitlar => _kayitlar;

    /// <summary>Liste değiştiğinde (ekleme, silme, yükleme) tetiklenir; arayüz listeyi yeniler.</summary>
    public event EventHandler? Degisti;

    /// <summary>Uygulamanın geçmişi otomatik sakladığı dosya: %AppData%\YMH219-Translator\gecmis.json</summary>
    public static string VarsayilanDosya() => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "YMH219-Translator", "gecmis.json");

    public void Ekle(CeviriSonucu sonuc)
    {
        ArgumentNullException.ThrowIfNull(sonuc);
        _kayitlar.Insert(0, sonuc);
        if (_kayitlar.Count > EnFazlaKayit)
            _kayitlar.RemoveRange(EnFazlaKayit, _kayitlar.Count - EnFazlaKayit);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    public void Temizle()
    {
        _kayitlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    // ---------------------------------------------------------------
    // JSON ile kalıcı saklama
    // ---------------------------------------------------------------

    /// <summary>Geçmişi JSON olarak kaydeder (önce geçici dosyaya yazar; yarıda kalırsa eski dosya bozulmaz).</summary>
    public void JsonKaydet(string dosya)
    {
        string? klasor = Path.GetDirectoryName(dosya);
        if (!string.IsNullOrEmpty(klasor)) Directory.CreateDirectory(klasor);

        string gecici = dosya + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(_kayitlar, JsonAyarlari), Encoding.UTF8);
        File.Move(gecici, dosya, overwrite: true);
    }

    /// <summary>
    /// JSON dosyasından geçmişi yükler. Dosya yoksa geçmiş boş kalır ve false döner.
    /// Dosya bozuksa <see cref="InvalidDataException"/> fırlatır.
    /// </summary>
    public bool JsonYukle(string dosya)
    {
        if (!File.Exists(dosya)) return false;

        List<CeviriSonucu>? yuklenen;
        try
        {
            yuklenen = JsonSerializer.Deserialize<List<CeviriSonucu>>(File.ReadAllText(dosya, Encoding.UTF8), JsonAyarlari);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Çeviri geçmişi dosyası bozuk veya okunamıyor.", ex);
        }

        _kayitlar.Clear();
        if (yuklenen != null)
            _kayitlar.AddRange(yuklenen.Where(k => k?.Kaynak != null && k.Hedef != null)
                                       .OrderByDescending(k => k.Zaman)
                                       .Take(EnFazlaKayit));
        Degisti?.Invoke(this, EventArgs.Empty);
        return true;
    }

    // ---------------------------------------------------------------
    // Dışa aktarma (kullanıcının seçtiği dosyaya)
    // ---------------------------------------------------------------

    /// <summary>Uzantıya göre .csv (Excel) veya .txt (okunabilir) olarak dışa aktarır.</summary>
    public void DisaAktar(string dosya)
    {
        if (_kayitlar.Count == 0)
            throw new InvalidOperationException("Kaydedilecek çeviri yok.");

        string icerik = Path.GetExtension(dosya).Equals(".csv", StringComparison.OrdinalIgnoreCase)
            ? CsvOlustur()
            : MetinOlustur();
        // UTF-8 BOM: Excel ve Not Defteri Türkçe karakterleri doğru göstersin.
        File.WriteAllText(dosya, icerik, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    public string MetinOlustur()
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Çeviri Uygulaması - Çeviri Geçmişi");
        sb.AppendLine($"Oluşturulma: {DateTime.Now:dd.MM.yyyy HH:mm}   Kayıt sayısı: {_kayitlar.Count}");
        foreach (var k in _kayitlar)
        {
            sb.AppendLine(new string('-', 60));
            sb.AppendLine($"{k.Zaman:dd.MM.yyyy HH:mm:ss}   {k.EtkinKaynak.Ad} → {k.Hedef.Ad}");
            sb.AppendLine($"Metin : {k.KaynakMetin}");
            sb.AppendLine($"Çeviri: {k.CevrilmisMetin}");
        }
        return sb.ToString();
    }

    public string CsvOlustur()
    {
        const char ayrac = ';'; // Türkçe Excel noktalı virgül bekler
        var sb = new StringBuilder();
        sb.AppendLine(string.Join(ayrac, "Zaman", "KaynakDil", "HedefDil", "Metin", "Ceviri", "Eslesme"));
        foreach (var k in _kayitlar)
        {
            sb.AppendLine(string.Join(ayrac,
                k.Zaman.ToString("dd.MM.yyyy HH:mm:ss"),
                Kacis(k.EtkinKaynak.Ad), Kacis(k.Hedef.Ad),
                Kacis(k.KaynakMetin), Kacis(k.CevrilmisMetin),
                k.Eslesme?.ToString("0.00", CultureInfo.GetCultureInfo("tr-TR")) ?? ""));
        }
        return sb.ToString();

        static string Kacis(string d) =>
            d.IndexOfAny(new[] { ';', '"', '\n', '\r' }) >= 0 ? "\"" + d.Replace("\"", "\"\"") + "\"" : d;
    }
}
