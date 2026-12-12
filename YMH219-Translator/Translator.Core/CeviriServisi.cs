using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Translator.Core;

/// <summary>
/// MyMemory çeviri API'si (https://mymemory.translated.net) ile çeviri yapan servis.
/// Ücretsizdir ve API anahtarı gerektirmez; anonim kullanımda günlük kota ve istek başına 500 bayt sınırı vardır.
/// </summary>
/// <remarks>
/// İstek: GET https://api.mymemory.translated.net/get?q=METIN&amp;langpair=en|tr
/// Cevap (JSON): { "responseData": { "translatedText": "...", "match": 1, "detectedLanguage": "de" },
///                 "responseStatus": 200, "responseDetails": "", "quotaFinished": false }
/// </remarks>
public sealed class CeviriServisi : ICeviriServisi
{
    private const string AdresTabani = "https://api.mymemory.translated.net/get";

    /// <summary>
    /// Tüm uygulama boyunca tek HttpClient kullanılır; her istekte yeni HttpClient oluşturmak
    /// bağlantıların (soket) tükenmesine yol açabilir.
    /// </summary>
    private static readonly HttpClient VarsayilanIstemci = new() { Timeout = TimeSpan.FromSeconds(15) };

    private static readonly JsonSerializerOptions JsonAyarlari = new()
    {
        PropertyNameCaseInsensitive = true,
        // MyMemory "responseStatus" alanını bazen sayı (200), bazen metin ("403") olarak gönderir.
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    private readonly HttpClient _istemci;

    public string Ad => "MyMemory (anahtarsız, ücretsiz)";
    public int EnFazlaBayt => 500;

    /// <param name="istemci">Test için farklı bir HttpClient verilebilir; verilmezse ortak istemci kullanılır.</param>
    public CeviriServisi(HttpClient? istemci = null)
    {
        _istemci = istemci ?? VarsayilanIstemci;
    }

    public async Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default)
    {
        string temizMetin = GirdiyiDogrula(metin, kaynak, hedef);

        string kaynakKodu = kaynak.OtomatikAlgila ? "Autodetect" : kaynak.Kod;
        string adres = $"{AdresTabani}?q={Uri.EscapeDataString(temizMetin)}" +
                       $"&langpair={Uri.EscapeDataString(kaynakKodu)}|{Uri.EscapeDataString(hedef.Kod)}";

        string json = await IstekGonderAsync(adres, iptal);
        MyMemoryCevabi cevap = CevabiCozumle(json, hedef);

        string ceviri = WebUtility.HtmlDecode(cevap.ResponseData!.TranslatedText ?? string.Empty).Trim();
        Dil? algilanan = kaynak.OtomatikAlgila ? AlgilananDiliBul(cevap.ResponseData.DetectedLanguage) : null;

        return new CeviriSonucu(temizMetin, ceviri, kaynak, hedef, algilanan, cevap.ResponseData.Match);
    }

    /// <summary>İstek göndermeden önce girdiyi kontrol eder; sorun varsa Girdi türünde hata fırlatır.</summary>
    private string GirdiyiDogrula(string metin, Dil kaynak, Dil hedef)
    {
        ArgumentNullException.ThrowIfNull(kaynak);
        ArgumentNullException.ThrowIfNull(hedef);

        string temiz = (metin ?? string.Empty).Trim();
        if (temiz.Length == 0)
            throw new CeviriHatasi(CeviriHataTuru.Girdi, "Çevrilecek bir metin yazın.");

        if (hedef.OtomatikAlgila)
            throw new CeviriHatasi(CeviriHataTuru.Girdi, "Hedef dil olarak bir dil seçin.");

        if (!kaynak.OtomatikAlgila && kaynak.Kod.Equals(hedef.Kod, StringComparison.OrdinalIgnoreCase))
            throw new CeviriHatasi(CeviriHataTuru.Girdi, "Kaynak ve hedef dil aynı olamaz.");

        int bayt = Encoding.UTF8.GetByteCount(temiz);
        if (bayt > EnFazlaBayt)
            throw new CeviriHatasi(CeviriHataTuru.Girdi,
                $"Metin çok uzun ({bayt} bayt). Servis bir seferde en fazla {EnFazlaBayt} bayt kabul ediyor " +
                "(Türkçe karakterler 2 bayt sayılır). Metni kısaltın veya parça parça çevirin.");

        return temiz;
    }

    private async Task<string> IstekGonderAsync(string adres, CancellationToken iptal)
    {
        HttpResponseMessage yanit;
        try
        {
            yanit = await _istemci.GetAsync(adres, iptal);
        }
        catch (TaskCanceledException ex) when (!iptal.IsCancellationRequested)
        {
            // Kullanıcı iptal etmediyse TaskCanceledException, HttpClient zaman aşımı demektir.
            throw new CeviriHatasi(CeviriHataTuru.ZamanAsimi,
                "Çeviri servisi zamanında cevap vermedi. İnternet bağlantınız yavaş olabilir; biraz sonra tekrar deneyin.", ex);
        }
        catch (HttpRequestException ex)
        {
            throw new CeviriHatasi(CeviriHataTuru.Baglanti, BaglantiMesaji(ex), ex);
        }

        using (yanit)
        {
            if (yanit.StatusCode == HttpStatusCode.TooManyRequests)
                throw new CeviriHatasi(CeviriHataTuru.Kota,
                    "Çok sık çeviri isteği gönderildi. Lütfen biraz bekleyip tekrar deneyin.");

            if (!yanit.IsSuccessStatusCode)
                throw new CeviriHatasi(CeviriHataTuru.Servis,
                    $"Çeviri servisi hata döndürdü (HTTP {(int)yanit.StatusCode} {yanit.ReasonPhrase}).");

            return await yanit.Content.ReadAsStringAsync(iptal);
        }
    }

    private static string BaglantiMesaji(HttpRequestException ex) => ex.HttpRequestError switch
    {
        HttpRequestError.NameResolutionError =>
            "İnternet bağlantısı yok veya çeviri sunucusunun adresi çözümlenemedi. Bağlantınızı kontrol edip tekrar deneyin.",
        HttpRequestError.ConnectionError =>
            "Çeviri sunucusuna bağlanılamadı. İnternet bağlantınızı kontrol edin.",
        HttpRequestError.SecureConnectionError =>
            "Çeviri sunucusuyla güvenli bağlantı kurulamadı (sistem saati veya güvenlik duvarı ayarlarını kontrol edin).",
        _ => "Çeviri servisine ulaşılamadı: " + ex.Message
    };

    /// <summary>
    /// JSON cevabını çözümler. MyMemory hata durumunda da HTTP 200 dönebilir; asıl durum
    /// "responseStatus" alanındadır ve hata mesajı "translatedText" içine yazılır.
    /// </summary>
    internal static MyMemoryCevabi CevabiCozumle(string json, Dil hedef)
    {
        MyMemoryCevabi? cevap;
        try
        {
            cevap = JsonSerializer.Deserialize<MyMemoryCevabi>(json, JsonAyarlari);
        }
        catch (JsonException ex)
        {
            throw new CeviriHatasi(CeviriHataTuru.Servis, "Çeviri servisinden anlaşılamayan bir cevap geldi.", ex);
        }

        if (cevap?.ResponseData == null)
            throw new CeviriHatasi(CeviriHataTuru.Servis, "Çeviri servisinden boş cevap geldi.");

        if (cevap.QuotaFinished == true)
            throw new CeviriHatasi(CeviriHataTuru.Kota,
                "MyMemory servisinin günlük ücretsiz çeviri hakkı doldu. Yarın tekrar deneyin.");

        if (cevap.ResponseStatus != 200)
        {
            // "Dili otomatik algıla" seçiliyken metin zaten hedef dildeyse servis aynı dil çiftini reddeder.
            if ((cevap.ResponseDetails ?? "").Contains("DISTINCT LANGUAGES", StringComparison.OrdinalIgnoreCase))
                throw new CeviriHatasi(CeviriHataTuru.Girdi,
                    $"Metin zaten {hedef.Ad} görünüyor; kaynak ve hedef dil aynı olamaz. Farklı bir hedef dil seçin.");

            string ayrinti = string.IsNullOrWhiteSpace(cevap.ResponseDetails)
                ? cevap.ResponseData.TranslatedText ?? ""
                : cevap.ResponseDetails;
            throw new CeviriHatasi(cevap.ResponseStatus == 429 ? CeviriHataTuru.Kota : CeviriHataTuru.Servis,
                $"Çeviri servisi isteği kabul etmedi (durum {cevap.ResponseStatus}): {ayrinti}");
        }

        if (string.IsNullOrWhiteSpace(cevap.ResponseData.TranslatedText))
            throw new CeviriHatasi(CeviriHataTuru.Servis, "Çeviri servisi boş çeviri döndürdü.");

        return cevap;
    }

    /// <summary>Servisin bildirdiği dil kodunu (ör. "de", "en-GB") listemizdeki dile eşler.</summary>
    private static Dil? AlgilananDiliBul(string? kod)
    {
        if (string.IsNullOrWhiteSpace(kod)) return null;
        return Diller.Bul(kod) ?? Diller.Bul(kod.Split('-')[0]) ?? new Dil(kod, kod);
    }
}

/// <summary>MyMemory API'sinin JSON cevabının C# karşılığı (yalnızca kullanılan alanlar).</summary>
internal sealed class MyMemoryCevabi
{
    public MyMemoryVeri? ResponseData { get; set; }
    public int ResponseStatus { get; set; }
    public string? ResponseDetails { get; set; }
    public bool? QuotaFinished { get; set; }
}

internal sealed class MyMemoryVeri
{
    public string? TranslatedText { get; set; }
    public double? Match { get; set; }
    public string? DetectedLanguage { get; set; }
}
