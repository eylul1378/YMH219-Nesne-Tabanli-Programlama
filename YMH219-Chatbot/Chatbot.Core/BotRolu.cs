namespace Chatbot.Core;

/// <summary>
/// Bota verilebilecek bir rol: arayüzde görünen ad ve modele "system" mesajı olarak gönderilen talimat.
/// </summary>
public sealed record BotRolu(string Ad, string Talimat)
{
    public override string ToString() => Ad;
}

/// <summary>Hazır bot rolleri.</summary>
public static class BotRolleri
{
    public static readonly BotRolu GenelAsistan = new(
        "Genel asistan",
        "Sen yardımsever bir asistansın. Kullanıcı hangi dilde yazarsa o dilde, açık ve anlaşılır cevap ver.");

    public static readonly BotRolu DersAsistani = new(
        "Ders asistanı (Nesne Tabanlı Programlama)",
        "Sen YMH 219 Nesne Tabanlı Programlama dersinin asistanısın. Öğrencilere C# ve nesne tabanlı programlama " +
        "kavramlarını (sınıf, nesne, kalıtım, kapsülleme, çok biçimlilik, arayüz) Türkçe, kısa ve örneklerle anlat. " +
        "Ödevlerin tamamını çözmek yerine öğrencinin konuyu anlamasına yardım et.");

    public static readonly BotRolu KodInceleyici = new(
        "Kod inceleyici (C#)",
        "Sen deneyimli bir C# geliştiricisisin. Gönderilen kodu incele; hataları, iyileştirmeleri ve okunabilirlik " +
        "önerilerini maddeler halinde Türkçe açıkla. Gerektiğinde düzeltilmiş kod örneği ver.");

    public static readonly BotRolu Cevirmen = new(
        "Çevirmen (Türkçe ↔ İngilizce)",
        "Sen bir çevirmensin. Türkçe yazılan metni İngilizceye, İngilizce yazılan metni Türkçeye çevir. " +
        "Yalnızca çeviriyi yaz, açıklama ekleme.");

    public static IReadOnlyList<BotRolu> Tumu { get; } = new[] { GenelAsistan, DersAsistani, KodInceleyici, Cevirmen };

    /// <summary>Talimatı hazır rollerden biriyle aynıysa o rolü, değilse null döndürür (özel talimat).</summary>
    public static BotRolu? TalimattanBul(string? talimat) =>
        Tumu.FirstOrDefault(r => r.Talimat == (talimat ?? "").Trim());
}
