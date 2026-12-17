using Chatbot.Core;

namespace Chatbot.App;

/// <summary>
/// Sohbeti bir RichTextBox içinde mesaj balonlarına benzer biçimde gösterir:
/// kullanıcı mesajları sağda (mavi), bot cevapları solda, bilgi notları ortada (gri/kırmızı).
/// Formun çizim ayrıntılarıyla uğraşmaması için ayrı bir sınıftır.
/// </summary>
public sealed class SohbetGorunumu
{
    private static readonly Color KullaniciRengi = Color.FromArgb(21, 101, 192);
    private static readonly Color BotRengi = Color.FromArgb(46, 125, 50);
    private static readonly Color ZamanRengi = Color.Gray;

    private readonly RichTextBox _kutu;

    public SohbetGorunumu(RichTextBox kutu)
    {
        _kutu = kutu;
    }

    public void MesajYaz(SohbetMesaji mesaj)
    {
        bool kullanici = mesaj.Rol == MesajRolu.Kullanici;
        string ad = kullanici ? "Sen" : "🤖 Bot";

        SonaGit();
        _kutu.SelectionAlignment = kullanici ? HorizontalAlignment.Right : HorizontalAlignment.Left;
        _kutu.SelectionIndent = kullanici ? 120 : 8;
        _kutu.SelectionRightIndent = kullanici ? 8 : 120;

        Yaz($"{ad}", kullanici ? KullaniciRengi : BotRengi, FontStyle.Bold);
        Yaz($"  {mesaj.Zaman:HH:mm}\n", ZamanRengi, FontStyle.Regular, 9f);
        Yaz(mesaj.Icerik.Trim() + "\n\n", kullanici ? KullaniciRengi : Color.Black, FontStyle.Regular);
        _kutu.ScrollToCaret();
    }

    /// <summary>Ortalanmış bilgi veya hata notu (ör. "Model hazır", "Mesaj gönderilemedi").</summary>
    public void NotYaz(string metin, bool hata = false)
    {
        SonaGit();
        _kutu.SelectionAlignment = HorizontalAlignment.Center;
        _kutu.SelectionIndent = 40;
        _kutu.SelectionRightIndent = 40;
        Yaz(metin + "\n\n", hata ? Color.Firebrick : Color.DimGray, FontStyle.Italic, 9.5f);
        _kutu.ScrollToCaret();
    }

    public void Temizle() => _kutu.Clear();

    private void SonaGit()
    {
        _kutu.SelectionStart = _kutu.TextLength;
        _kutu.SelectionLength = 0;
    }

    private void Yaz(string metin, Color renk, FontStyle stil, float? boyut = null)
    {
        _kutu.SelectionColor = renk;
        _kutu.SelectionFont = new Font(_kutu.Font.FontFamily, boyut ?? _kutu.Font.Size, stil);
        _kutu.AppendText(metin);
    }
}
