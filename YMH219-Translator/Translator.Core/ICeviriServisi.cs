namespace Translator.Core;

/// <summary>
/// Çeviri servisleri için ortak arayüz. Arayüz (form) yalnızca bu arayüzü bilir;
/// böylece MyMemory yerine başka bir çeviri API'si kolayca kullanılabilir.
/// </summary>
public interface ICeviriServisi
{
    /// <summary>Servisin adı (arayüzde ve README'de gösterilir).</summary>
    string Ad { get; }

    /// <summary>Bir istekte gönderilebilecek en fazla metin uzunluğu (UTF-8 bayt).</summary>
    int EnFazlaBayt { get; }

    /// <summary>
    /// Metni asenkron olarak çevirir. Sorun olursa kullanıcıya gösterilebilecek mesajla
    /// <see cref="CeviriHatasi"/> fırlatır.
    /// </summary>
    Task<CeviriSonucu> CevirAsync(string metin, Dil kaynak, Dil hedef, CancellationToken iptal = default);
}

/// <summary>Çeviri hatasının türü; arayüz buna göre farklı ikon/mesaj gösterebilir.</summary>
public enum CeviriHataTuru
{
    /// <summary>Kullanıcının girdisiyle ilgili sorun (boş metin, aynı dil, çok uzun metin).</summary>
    Girdi,
    /// <summary>İnternet bağlantısı yok veya sunucuya ulaşılamıyor.</summary>
    Baglanti,
    /// <summary>Servis zamanında cevap vermedi.</summary>
    ZamanAsimi,
    /// <summary>Günlük ücretsiz çeviri hakkı doldu veya çok sık istek gönderildi.</summary>
    Kota,
    /// <summary>Servis hata döndürdü veya cevap anlaşılamadı.</summary>
    Servis
}

/// <summary>Kullanıcıya gösterilebilecek açıklamaya sahip çeviri hatası.</summary>
public class CeviriHatasi : Exception
{
    public CeviriHataTuru Tur { get; }

    public CeviriHatasi(CeviriHataTuru tur, string mesaj, Exception? ic = null) : base(mesaj, ic)
    {
        Tur = tur;
    }
}
