namespace Chatbot.Core;

/// <summary>
/// Sohbet mantığını kapsülleyen servis: kullanıcının mesajını alır, konuşma geçmişiyle (bağlam)
/// birlikte dil modeline gönderir, cevabı geçmişe ekler ve döndürür.
/// Arayüz (form) HTTP, JSON veya Ollama ayrıntılarını bilmez; yalnızca bu sınıfı kullanır.
/// </summary>
public class ChatServisi
{
    /// <summary>Tek bir mesajın en fazla karakter sayısı (çok uzun istekleri önlemek için).</summary>
    public const int EnFazlaKarakter = 4000;

    private readonly ILlmIstemcisi _istemci;

    public Konusma Konusma { get; }

    /// <summary>Kullanılacak model adı (ör. "gemma3:4b"); sohbet sırasında değiştirilebilir.</summary>
    public string Model { get; set; }

    public string ServisAdi => _istemci.Ad;

    public ChatServisi(ILlmIstemcisi istemci, string model, Konusma? konusma = null)
    {
        _istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
        Model = model;
        Konusma = konusma ?? new Konusma();
    }

    /// <summary>
    /// Mesajı modele gönderir ve cevabı döndürür. İstek başarılı olursa hem kullanıcı mesajı hem de
    /// botun cevabı geçmişe eklenir; hata olursa geçmiş değişmez (kullanıcı tekrar deneyebilir).
    /// </summary>
    public async Task<SohbetMesaji> MesajGonderAsync(string metin, CancellationToken iptal = default)
    {
        string temiz = (metin ?? string.Empty).Trim();
        if (temiz.Length == 0)
            throw new ChatHatasi(ChatHataTuru.Girdi, "Göndermek için bir mesaj yazın.");
        if (temiz.Length > EnFazlaKarakter)
            throw new ChatHatasi(ChatHataTuru.Girdi,
                $"Mesaj çok uzun ({temiz.Length} karakter). En fazla {EnFazlaKarakter} karakter gönderilebilir.");

        var baglam = Konusma.BaglamiOlustur(temiz);
        string cevap = await _istemci.TamamlaAsync(baglam, Model, iptal);

        Konusma.KullaniciMesajiEkle(temiz);
        var botMesaji = new SohbetMesaji(MesajRolu.Asistan, cevap);
        Konusma.Ekle(botMesaji);
        return botMesaji;
    }

    /// <summary>Seçili modeli önceden belleğe yükler (ilk mesajın hızlı cevaplanması için).</summary>
    public Task ModeliHazirlaAsync(CancellationToken iptal = default) => _istemci.ModeliHazirlaAsync(Model, iptal);

    /// <summary>Servisteki kullanılabilir modelleri listeler.</summary>
    public Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default) =>
        _istemci.ModelleriGetirAsync(iptal);
}
