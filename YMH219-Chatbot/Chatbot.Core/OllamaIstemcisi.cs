using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Chatbot.Core;

/// <summary>
/// Bilgisayarda yerel çalışan Ollama (https://ollama.com) servisine bağlanan istemci.
/// Ücretsizdir, API anahtarı gerektirmez; varsayılan adres http://127.0.0.1:11434.
/// </summary>
/// <remarks>
/// İstek:  POST /api/chat
///         { "model": "qwen2.5:3b", "stream": false,
///           "messages": [ { "role": "system", "content": "..." }, { "role": "user", "content": "Merhaba" } ] }
/// Cevap:  { "model": "...", "message": { "role": "assistant", "content": "Merhaba! ..." }, "done": true }
/// Hata:   { "error": "model 'x' not found" }
/// </remarks>
public sealed class OllamaIstemcisi : ILlmIstemcisi
{
    /// <summary>
    /// "localhost" yerine 127.0.0.1 kullanılır: Windows "localhost" için önce IPv6 (::1) dener ve reddedilen
    /// bağlantıyı tekrar dener; Ollama kapalıyken hata mesajı bu yüzden saniyelerce gecikiyordu.
    /// </summary>
    public const string VarsayilanAdres = "http://127.0.0.1:11434";

    /// <summary>
    /// Varsayılan model: Google Gemma 3 (4B). Türkçesi küçük modellere göre belirgin şekilde iyidir
    /// ve 8 GB ekran kartında rahat çalışır. Yüklemek için: ollama pull gemma3:4b
    /// </summary>
    public const string VarsayilanModel = "gemma3:4b";

    /// <summary>
    /// Model ilk istekte diskten belleğe/ekran kartına yüklenir; denemelerde bu ~95 sn sürdü.
    /// Bu yüzden zaman aşımı geniş tutulur (sonraki cevaplar genellikle birkaç saniyedir).
    /// </summary>
    public static readonly TimeSpan VarsayilanZamanAsimi = TimeSpan.FromMinutes(5);

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        PropertyNameCaseInsensitive = true,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private readonly HttpClient _istemci;

    public string Ad => "Ollama (yerel, ücretsiz)";
    public Uri Adres { get; }

    /// <param name="adres">Ollama adresi; verilmezse http://127.0.0.1:11434.</param>
    /// <param name="istemci">Test için farklı bir HttpClient verilebilir.</param>
    /// <param name="zamanAsimi">Verilmezse <see cref="VarsayilanZamanAsimi"/> (5 dk).</param>
    public OllamaIstemcisi(string? adres = null, HttpClient? istemci = null, TimeSpan? zamanAsimi = null)
    {
        Adres = new Uri(adres ?? VarsayilanAdres);
        _istemci = istemci ?? new HttpClient { Timeout = zamanAsimi ?? VarsayilanZamanAsimi };
    }

    public async Task<string> TamamlaAsync(IReadOnlyList<SohbetMesaji> mesajlar, string model, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(model))
            throw new ChatHatasi(ChatHataTuru.Model, "Kullanılacak model seçilmedi.");

        // 1) JSON gövdeyi hazırla
        var istek = new OllamaChatIstegi
        {
            Model = model,
            Stream = false,
            KeepAlive = BellekteKalmaSuresi,
            Messages = mesajlar.Select(m => new OllamaMesaj { Role = m.ApiRolu, Content = m.Icerik }).ToList()
        };

        // 2) POST isteği gönder (JsonContent gövdeyi System.Text.Json ile serileştirir)
        using HttpResponseMessage yanit = await GonderAsync(
            () => _istemci.PostAsJsonAsync(new Uri(Adres, "/api/chat"), istek, JsonAyarlari, iptal), model, iptal);

        // 3) Cevabı çözümle
        string json = await yanit.Content.ReadAsStringAsync(iptal);
        OllamaChatCevabi? cevap;
        try
        {
            cevap = JsonSerializer.Deserialize<OllamaChatCevabi>(json, JsonAyarlari);
        }
        catch (JsonException ex)
        {
            throw new ChatHatasi(ChatHataTuru.Servis, "Ollama'dan anlaşılamayan bir cevap geldi.", ex);
        }

        if (!string.IsNullOrEmpty(cevap?.Error))
            throw new ChatHatasi(ChatHataTuru.Servis, "Ollama hata döndürdü: " + cevap.Error);

        string? icerik = cevap?.Message?.Content?.Trim();
        if (string.IsNullOrEmpty(icerik))
            throw new ChatHatasi(ChatHataTuru.Servis, "Model boş bir cevap döndürdü. Mesajı tekrar göndermeyi deneyin.");

        // Model uzunluk sınırına ulaşıp cevabı yarıda bıraktıysa kullanıcı bunu bilsin.
        if (cevap!.DoneReason == "length")
            icerik += "\n\n(… cevap uzunluk sınırına ulaştığı için yarıda kaldı. Devamı için \"devam et\" yazabilirsiniz.)";

        return icerik;
    }

    /// <summary>
    /// Model kullanılmadığında bu süre kadar bellekte tutulur (Ollama'nın varsayılanı 5 dk).
    /// Sohbet arasında uzun düşünen kullanıcı için model tekrar tekrar yüklenmesin diye uzatılır.
    /// </summary>
    public const string BellekteKalmaSuresi = "15m";

    /// <summary>
    /// Ollama'da istem (prompt) olmadan /api/generate çağrılırsa model yalnızca belleğe yüklenir.
    /// Böylece kullanıcı ilk mesajını yazarken model arka planda hazırlanmış olur.
    /// </summary>
    public async Task ModeliHazirlaAsync(string model, CancellationToken iptal = default)
    {
        if (string.IsNullOrWhiteSpace(model))
            throw new ChatHatasi(ChatHataTuru.Model, "Kullanılacak model seçilmedi.");

        // Yalnızca yüklemek yetmiyor: ekran kartı ilk üretimde ayrıca ısınıyor (denemede ilk cevap ~13 sn sürdü).
        // Bu yüzden tek kelimelik küçük bir üretim yaptırılır (num_predict = 1).
        var istek = new OllamaYuklemeIstegi
        {
            Model = model,
            KeepAlive = BellekteKalmaSuresi,
            Prompt = "Merhaba",
            Stream = false,
            Options = new Dictionary<string, int> { ["num_predict"] = 1 }
        };
        using HttpResponseMessage yanit = await GonderAsync(
            () => _istemci.PostAsJsonAsync(new Uri(Adres, "/api/generate"), istek, JsonAyarlari, iptal), model, iptal);
    }

    public async Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default)
    {
        using HttpResponseMessage yanit = await GonderAsync(
            () => _istemci.GetAsync(new Uri(Adres, "/api/tags"), iptal), null, iptal);

        try
        {
            var liste = await yanit.Content.ReadFromJsonAsync<OllamaModelListesi>(JsonAyarlari, iptal);
            return liste?.Models?.Select(m => m.Name).Where(n => !string.IsNullOrEmpty(n)).Select(n => n!)
                       .OrderBy(n => n).ToList() ?? new List<string>();
        }
        catch (JsonException ex)
        {
            throw new ChatHatasi(ChatHataTuru.Servis, "Ollama model listesi okunamadı.", ex);
        }
    }

    /// <summary>İsteği gönderir; bağlantı, zaman aşımı ve HTTP hatalarını anlaşılır ChatHatasi'na çevirir.</summary>
    private async Task<HttpResponseMessage> GonderAsync(Func<Task<HttpResponseMessage>> istek, string? model, CancellationToken iptal)
    {
        HttpResponseMessage yanit;
        try
        {
            yanit = await istek();
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            throw new ChatHatasi(ChatHataTuru.ZamanAsimi,
                "Model zamanında cevap vermedi. İlk mesajda model belleğe yüklenirken bu daha uzun sürebilir; " +
                "biraz sonra tekrar deneyin veya daha küçük bir model seçin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new ChatHatasi(ChatHataTuru.Baglanti,
                $"Ollama servisine bağlanılamadı ({Adres}).\n\n" +
                "Ollama'nın kurulu ve çalışır durumda olduğundan emin olun (görev çubuğunda Ollama simgesi " +
                "veya komut satırında 'ollama serve').", ex);
        }

        if (yanit.IsSuccessStatusCode) return yanit;

        // Ollama hata ayrıntısını { "error": "..." } olarak döndürür.
        string hataMetni = "";
        try
        {
            var hata = JsonSerializer.Deserialize<OllamaChatCevabi>(await yanit.Content.ReadAsStringAsync(iptal), JsonAyarlari);
            hataMetni = hata?.Error ?? "";
        }
        catch (JsonException) { }
        int kod = (int)yanit.StatusCode;
        yanit.Dispose();

        if (yanit.StatusCode == HttpStatusCode.NotFound && model != null)
            throw new ChatHatasi(ChatHataTuru.Model,
                $"\"{model}\" modeli bu bilgisayarda yüklü değil.\n\nYüklemek için komut satırında: ollama pull {model}");

        throw new ChatHatasi(ChatHataTuru.Servis,
            $"Ollama hata döndürdü (HTTP {kod}){(hataMetni.Length > 0 ? ": " + hataMetni : ".")}");
    }

    // ---------------------------------------------------------------
    // Ollama API'sinin JSON yapıları (yalnızca kullanılan alanlar)
    // ---------------------------------------------------------------

    private sealed class OllamaChatIstegi
    {
        [JsonPropertyName("model")] public string Model { get; set; } = "";
        [JsonPropertyName("messages")] public List<OllamaMesaj> Messages { get; set; } = new();
        [JsonPropertyName("stream")] public bool Stream { get; set; }
        [JsonPropertyName("keep_alive")] public string? KeepAlive { get; set; }
    }

    private sealed class OllamaYuklemeIstegi
    {
        [JsonPropertyName("model")] public string Model { get; set; } = "";
        [JsonPropertyName("keep_alive")] public string? KeepAlive { get; set; }
        [JsonPropertyName("prompt")] public string? Prompt { get; set; }
        [JsonPropertyName("stream")] public bool Stream { get; set; }
        [JsonPropertyName("options")] public Dictionary<string, int>? Options { get; set; }
    }

    private sealed class OllamaMesaj
    {
        [JsonPropertyName("role")] public string Role { get; set; } = "";
        [JsonPropertyName("content")] public string Content { get; set; } = "";
    }

    private sealed class OllamaChatCevabi
    {
        public OllamaMesaj? Message { get; set; }
        public bool Done { get; set; }
        [JsonPropertyName("done_reason")] public string? DoneReason { get; set; }
        public string? Error { get; set; }
    }

    private sealed class OllamaModelListesi
    {
        public List<OllamaModel>? Models { get; set; }
    }

    private sealed class OllamaModel
    {
        public string? Name { get; set; }
    }
}
