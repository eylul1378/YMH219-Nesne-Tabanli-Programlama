namespace ImageClassifier.Core;

/// <summary>
/// Seçilen dosyanın gerçekten okunabilir bir görüntü olup olmadığını kontrol eder.
/// Yalnızca uzantıya bakmak yetmez; ".jpg" uzantılı bir metin dosyası modelde hataya yol açar.
/// Bu yüzden dosyanın ilk baytlarındaki biçim imzası (magic number) kontrol edilir.
/// </summary>
public static class GoruntuDogrulayici
{
    /// <summary>Çok büyük dosyalar belleği zorlamasın diye üst sınır (50 MB).</summary>
    public const long EnBuyukBoyut = 50L * 1024 * 1024;

    /// <summary>
    /// Dosyayı kontrol eder ve görüntü baytlarını döndürür.
    /// Sorun varsa açıklayıcı mesajla <see cref="GecersizGoruntuHatasi"/> fırlatır.
    /// </summary>
    public static byte[] DogrulaVeOku(string dosyaYolu)
    {
        if (string.IsNullOrWhiteSpace(dosyaYolu))
            throw new GecersizGoruntuHatasi("Görüntü dosyası seçilmedi.");

        if (!File.Exists(dosyaYolu))
            throw new GecersizGoruntuHatasi($"Görüntü dosyası bulunamadı:\n{dosyaYolu}");

        if (!VeriSetiOkuyucu.DesteklenenGorsel(dosyaYolu))
            throw new GecersizGoruntuHatasi(
                $"Desteklenmeyen dosya türü: {Path.GetExtension(dosyaYolu)}\n" +
                $"Desteklenen türler: {string.Join(", ", VeriSetiOkuyucu.Uzantilar)}");

        var bilgi = new FileInfo(dosyaYolu);
        if (bilgi.Length == 0)
            throw new GecersizGoruntuHatasi("Seçilen dosya boş.");
        if (bilgi.Length > EnBuyukBoyut)
            throw new GecersizGoruntuHatasi($"Dosya çok büyük ({bilgi.Length / 1024 / 1024} MB). En fazla 50 MB olabilir.");

        byte[] veri;
        try
        {
            veri = File.ReadAllBytes(dosyaYolu);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            throw new GecersizGoruntuHatasi("Dosya okunamadı: " + ex.Message, ex);
        }

        if (!GecerliImzaVar(veri))
            throw new GecersizGoruntuHatasi(
                "Dosya geçerli bir görüntü değil veya bozuk (JPEG, PNG ya da BMP biçimi bekleniyor).");

        if (!DosyaTam(veri))
            throw new GecersizGoruntuHatasi(
                "Görüntü dosyası eksik veya yarım kalmış (dosyanın sonu bulunamadı). Dosya bozuk olabilir.");

        return veri;
    }

    /// <summary>
    /// Dosyanın sonunun da sağlam olup olmadığını kontrol eder. Yarım inmiş bir JPEG'in başı doğru olduğu için
    /// imza kontrolünden geçer; TensorFlow ise hata vermeden anlamsız sonuç üretir. Bu yüzden bitiş işareti aranır:
    /// JPEG → FF D9, PNG → "IEND" bloğu, BMP → başlıktaki dosya boyutu.
    /// </summary>
    public static bool DosyaTam(byte[] veri)
    {
        if (veri.Length < 4) return false;

        if (veri[0] == 0xFF && veri[1] == 0xD8)
        {
            // Bazı kameralar bitişten sonra birkaç bayt ekler; son 1 KB içinde FF D9 aranır.
            int baslangic = Math.Max(2, veri.Length - 1024);
            for (int i = veri.Length - 2; i >= baslangic; i--)
                if (veri[i] == 0xFF && veri[i + 1] == 0xD9) return true;
            return false;
        }

        if (veri[0] == 0x89 && veri[1] == 0x50)
        {
            int baslangic = Math.Max(8, veri.Length - 64);
            for (int i = veri.Length - 4; i >= baslangic; i--)
                if (veri[i] == (byte)'I' && veri[i + 1] == (byte)'E' && veri[i + 2] == (byte)'N' && veri[i + 3] == (byte)'D')
                    return true;
            return false;
        }

        if (veri[0] == 0x42 && veri[1] == 0x4D && veri.Length >= 6)
        {
            uint boyut = BitConverter.ToUInt32(veri, 2);
            return boyut <= veri.Length;
        }

        return false;
    }

    /// <summary>JPEG (FF D8 FF), PNG (89 50 4E 47) ve BMP (42 4D) dosya imzalarını tanır.</summary>
    public static bool GecerliImzaVar(byte[] veri)
    {
        if (veri.Length < 4) return false;
        bool jpeg = veri[0] == 0xFF && veri[1] == 0xD8 && veri[2] == 0xFF;
        bool png = veri[0] == 0x89 && veri[1] == 0x50 && veri[2] == 0x4E && veri[3] == 0x47;
        bool bmp = veri[0] == 0x42 && veri[1] == 0x4D;
        return jpeg || png || bmp;
    }
}

/// <summary>Kullanıcıya gösterilebilecek açıklamaya sahip görüntü hatası.</summary>
public class GecersizGoruntuHatasi : Exception
{
    public GecersizGoruntuHatasi(string mesaj, Exception? ic = null) : base(mesaj, ic) { }
}
