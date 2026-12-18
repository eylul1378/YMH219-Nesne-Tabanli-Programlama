using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chatbot.Core;

/// <summary>
/// Sohbeti dosyaya kaydeder ve dosyadan okur.
/// <list type="bullet">
/// <item>.json → model, sistem talimatı ve tüm mesajlar; tekrar açılıp sohbete kalındığı yerden devam edilebilir.</item>
/// <item>.txt  → okunabilir döküm (yalnızca kaydetmek için).</item>
/// </list>
/// </summary>
public static class SohbetDosyasi
{
    public const int SurumNo = 1;

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,   // Türkçe karakterler okunabilir kalsın
        Converters = { new JsonStringEnumConverter() }            // roller "Kullanici" gibi yazılsın
    };

    /// <summary>Dosyadaki sohbetin yapısı.</summary>
    public sealed class Kayit
    {
        public int Surum { get; set; } = SurumNo;
        public DateTime KayitZamani { get; set; } = DateTime.Now;
        public string Model { get; set; } = "";
        public string SistemTalimati { get; set; } = "";
        public List<SohbetMesaji> Mesajlar { get; set; } = new();
    }

    public static void Kaydet(Konusma konusma, string model, string dosya)
    {
        ArgumentNullException.ThrowIfNull(konusma);
        if (konusma.Mesajlar.Count == 0)
            throw new InvalidOperationException("Kaydedilecek mesaj yok.");

        string icerik = Path.GetExtension(dosya).Equals(".txt", StringComparison.OrdinalIgnoreCase)
            ? MetinOlustur(konusma, model)
            : JsonSerializer.Serialize(new Kayit
            {
                Model = model,
                SistemTalimati = konusma.SistemTalimati,
                Mesajlar = konusma.Mesajlar.ToList()
            }, JsonAyarlari);

        File.WriteAllText(dosya, icerik, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
    }

    /// <summary>
    /// JSON sohbet dosyasını okur. Dosya geçersizse anlaşılır mesajla <see cref="InvalidDataException"/> fırlatır.
    /// </summary>
    public static Kayit Oku(string dosya)
    {
        if (!File.Exists(dosya))
            throw new FileNotFoundException("Sohbet dosyası bulunamadı.", dosya);

        Kayit? kayit;
        try
        {
            kayit = JsonSerializer.Deserialize<Kayit>(File.ReadAllText(dosya, Encoding.UTF8), JsonAyarlari);
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Dosya geçerli bir sohbet kaydı değil (JSON okunamadı).", ex);
        }

        if (kayit?.Mesajlar == null)
            throw new InvalidDataException("Dosya geçerli bir sohbet kaydı değil (mesaj listesi yok).");

        // Sistem rolündeki veya boş mesajlar konuşmaya eklenmez.
        kayit.Mesajlar = kayit.Mesajlar
            .Where(m => m != null && m.Rol != MesajRolu.Sistem && !string.IsNullOrWhiteSpace(m.Icerik))
            .ToList();

        // Kaydetme boş sohbete izin vermediği için mesajsız dosya, başka bir JSON dosyası demektir.
        if (kayit.Mesajlar.Count == 0)
            throw new InvalidDataException("Dosya geçerli bir sohbet kaydı değil (içinde mesaj yok).");
        return kayit;
    }

    /// <summary>Okunan kaydı konuşmaya aktarır (önceki mesajlar silinir).</summary>
    public static void KonusmayaAktar(Kayit kayit, Konusma konusma)
    {
        konusma.Temizle();
        konusma.SistemTalimati = kayit.SistemTalimati ?? "";
        foreach (var mesaj in kayit.Mesajlar)
            konusma.Ekle(mesaj);
    }

    public static string MetinOlustur(Konusma konusma, string model)
    {
        var sb = new StringBuilder();
        sb.AppendLine("YMH219 Sohbet Botu - Sohbet Dökümü");
        sb.AppendLine($"Tarih : {DateTime.Now:dd.MM.yyyy HH:mm}");
        sb.AppendLine($"Model : {model}");
        if (!string.IsNullOrWhiteSpace(konusma.SistemTalimati))
            sb.AppendLine($"Rol   : {konusma.SistemTalimati}");
        sb.AppendLine(new string('=', 60));
        foreach (var m in konusma.Mesajlar)
        {
            sb.AppendLine($"[{m.Zaman:HH:mm}] {(m.Rol == MesajRolu.Kullanici ? "Sen" : "Bot")}:");
            sb.AppendLine(m.Icerik.Trim());
            sb.AppendLine();
        }
        return sb.ToString();
    }
}
