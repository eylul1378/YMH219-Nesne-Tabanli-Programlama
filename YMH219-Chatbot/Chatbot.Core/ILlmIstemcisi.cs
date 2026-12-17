namespace Chatbot.Core;

/// <summary>
/// Bir dil modeli (LLM) servisine bağlanan istemci için ortak arayüz.
/// ChatServisi yalnızca bu arayüzü bilir; Ollama yerine bulut tabanlı bir API kullanmak için
/// bu arayüzü uygulayan yeni bir sınıf yazmak yeterlidir.
/// </summary>
public interface ILlmIstemcisi
{
    /// <summary>Servisin adı (arayüzde ve README'de gösterilir).</summary>
    string Ad { get; }

    /// <summary>Mesaj listesini (bağlam) modele gönderir ve botun cevabını döndürür.</summary>
    Task<string> TamamlaAsync(IReadOnlyList<SohbetMesaji> mesajlar, string model, CancellationToken iptal = default);

    /// <summary>Kullanılabilir modellerin adlarını döndürür.</summary>
    Task<IReadOnlyList<string>> ModelleriGetirAsync(CancellationToken iptal = default);

    /// <summary>
    /// Modeli önceden belleğe yükler (ısıtma). Yerel modellerde ilk mesajın uzun sürmemesi için
    /// uygulama açılırken arka planda çağrılır. Bulut API'lerinde bir şey yapmasına gerek yoktur.
    /// </summary>
    Task ModeliHazirlaAsync(string model, CancellationToken iptal = default);
}

/// <summary>Sohbet hatasının türü; arayüz buna göre başlık ve ikon seçer.</summary>
public enum ChatHataTuru
{
    /// <summary>Boş veya çok uzun mesaj gibi kullanıcı girdisi sorunları.</summary>
    Girdi,
    /// <summary>Servise (ör. Ollama) bağlanılamıyor.</summary>
    Baglanti,
    /// <summary>Model zamanında cevap vermedi.</summary>
    ZamanAsimi,
    /// <summary>Seçilen model yüklü değil / bulunamadı.</summary>
    Model,
    /// <summary>Servis hata döndürdü veya cevap anlaşılamadı.</summary>
    Servis
}

/// <summary>Kullanıcıya gösterilebilecek açıklamaya sahip sohbet hatası.</summary>
public class ChatHatasi : Exception
{
    public ChatHataTuru Tur { get; }

    public ChatHatasi(ChatHataTuru tur, string mesaj, Exception? ic = null) : base(mesaj, ic)
    {
        Tur = tur;
    }
}
