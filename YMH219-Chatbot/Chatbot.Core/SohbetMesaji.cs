namespace Chatbot.Core;

/// <summary>Mesajı kimin yazdığı. LLM API'leri bu üç rolü kullanır.</summary>
public enum MesajRolu
{
    /// <summary>Bota verilen talimat (ör. "Sen bir ders asistanısın"). Arayüzde gösterilmez.</summary>
    Sistem,
    /// <summary>Kullanıcının yazdığı mesaj.</summary>
    Kullanici,
    /// <summary>Botun (modelin) cevabı.</summary>
    Asistan
}

/// <summary>Sohbetteki tek bir mesaj.</summary>
public sealed class SohbetMesaji
{
    public MesajRolu Rol { get; }
    public string Icerik { get; }
    public DateTime Zaman { get; }

    public SohbetMesaji(MesajRolu rol, string icerik) : this(rol, icerik, DateTime.Now) { }

    [System.Text.Json.Serialization.JsonConstructor]
    public SohbetMesaji(MesajRolu rol, string icerik, DateTime zaman)
    {
        Rol = rol;
        Icerik = icerik ?? string.Empty;
        Zaman = zaman;
    }

    /// <summary>API'nin beklediği rol adı: "system", "user" veya "assistant".</summary>
    public string ApiRolu => Rol switch
    {
        MesajRolu.Sistem => "system",
        MesajRolu.Kullanici => "user",
        _ => "assistant"
    };

    public override string ToString() => $"[{Zaman:HH:mm}] {Rol}: {Icerik}";
}
