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
        if (kullanici)
            Yaz(mesaj.Icerik.Trim() + "\n", KullaniciRengi, FontStyle.Regular);
        else
            MarkdownYaz(mesaj.Icerik.Trim());
        Yaz("\n", Color.Black, FontStyle.Regular);
        _kutu.ScrollToCaret();
    }

    // ---------------------------------------------------------------
    // Basit Markdown gösterimi
    // Modeller cevaplarını Markdown ile biçimlendirir (**kalın**, `kod`, ``` kod blokları ```, * madde).
    // RichTextBox Markdown bilmediği için bu işaretler ham görünmesin diye en yaygın kurallar uygulanır.
    // ---------------------------------------------------------------

    private static readonly System.Text.RegularExpressions.Regex SatirIciDesen =
        new(@"(\*\*[^*\n]+\*\*|`[^`\n]+`)", System.Text.RegularExpressions.RegexOptions.Compiled);

    private const string KodYaziTipi = "Consolas";
    private static readonly Color KodZemini = Color.FromArgb(243, 244, 246);

    private void MarkdownYaz(string metin)
    {
        bool kodBloku = false;
        foreach (string hamSatir in metin.Replace("\r\n", "\n").Split('\n'))
        {
            string satir = hamSatir;

            if (satir.TrimStart().StartsWith("```"))
            {
                kodBloku = !kodBloku; // ``` csharp gibi açılış/kapanış satırları gösterilmez
                continue;
            }

            if (kodBloku)
            {
                YazKod(satir + "\n");
                continue;
            }

            // Başlıklar: # / ## / ### → kalın
            var baslik = System.Text.RegularExpressions.Regex.Match(satir, @"^\s*#{1,6}\s+(.*)$");
            if (baslik.Success)
            {
                Yaz(baslik.Groups[1].Value.Replace("**", "") + "\n", Color.Black, FontStyle.Bold);
                continue;
            }

            // Madde işaretleri: "* " veya "- " → "• "
            var madde = System.Text.RegularExpressions.Regex.Match(satir, @"^(\s*)[*\-]\s+(.*)$");
            if (madde.Success)
            {
                Yaz(madde.Groups[1].Value + "  • ", Color.Black, FontStyle.Regular);
                satir = madde.Groups[2].Value;
            }

            SatirIciYaz(satir);
            Yaz("\n", Color.Black, FontStyle.Regular);
        }
    }

    /// <summary>Satır içindeki **kalın** ve `kod` parçalarını biçimlendirerek yazar.</summary>
    private void SatirIciYaz(string satir)
    {
        foreach (string parca in SatirIciDesen.Split(satir))
        {
            if (parca.Length == 0) continue;
            if (parca.StartsWith("**") && parca.EndsWith("**") && parca.Length > 4)
                Yaz(parca[2..^2], Color.Black, FontStyle.Bold);
            else if (parca.StartsWith('`') && parca.EndsWith('`') && parca.Length > 2)
                YazKod(parca[1..^1]);
            else
                Yaz(parca, Color.Black, FontStyle.Regular);
        }
    }

    private void YazKod(string metin)
    {
        _kutu.SelectionBackColor = KodZemini;
        _kutu.SelectionColor = Color.FromArgb(55, 65, 81);
        _kutu.SelectionFont = new Font(KodYaziTipi, _kutu.Font.Size - 1);
        _kutu.AppendText(metin);
        _kutu.SelectionBackColor = _kutu.BackColor;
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
