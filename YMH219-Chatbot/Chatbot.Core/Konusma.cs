namespace Chatbot.Core;

/// <summary>
/// Bir sohbetin tüm mesajlarını sırayla tutar (bağlam yönetimi).
/// LLM'ler önceki mesajları kendileri hatırlamaz; bot bağlamı ancak geçmiş her istekte
/// yeniden gönderilirse koruyabilir. Bu sınıf gönderilecek mesaj listesini hazırlar.
/// </summary>
public class Konusma
{
    /// <summary>
    /// Modele en fazla bu kadar son mesaj gönderilir (sistem talimatı hariç).
    /// Çok uzun sohbetlerde istek büyüyüp yavaşlamasın ve modelin bağlam sınırı aşılmasın diye.
    /// </summary>
    public const int VarsayilanBaglamSiniri = 20;

    private readonly List<SohbetMesaji> _mesajlar = new();

    /// <summary>Sistem talimatı dışındaki tüm mesajlar (kullanıcı ve bot), eskiden yeniye.</summary>
    public IReadOnlyList<SohbetMesaji> Mesajlar => _mesajlar;

    /// <summary>Bota verilen rol/talimat. Boşsa hiç gönderilmez.</summary>
    public string SistemTalimati { get; set; } = string.Empty;

    public int BaglamSiniri { get; set; } = VarsayilanBaglamSiniri;

    /// <summary>Mesaj eklendiğinde veya sohbet temizlendiğinde tetiklenir.</summary>
    public event EventHandler? Degisti;

    public void KullaniciMesajiEkle(string icerik) => Ekle(new SohbetMesaji(MesajRolu.Kullanici, icerik));

    public void AsistanMesajiEkle(string icerik) => Ekle(new SohbetMesaji(MesajRolu.Asistan, icerik));

    public void Ekle(SohbetMesaji mesaj)
    {
        ArgumentNullException.ThrowIfNull(mesaj);
        if (mesaj.Rol == MesajRolu.Sistem)
            throw new ArgumentException("Sistem talimatı SistemTalimati özelliği ile verilir.", nameof(mesaj));
        _mesajlar.Add(mesaj);
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Sohbeti temizler; sistem talimatı korunur.</summary>
    public void Temizle()
    {
        _mesajlar.Clear();
        Degisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Modele gönderilecek mesajlar: (varsa) sistem talimatı + son <see cref="BaglamSiniri"/> mesaj
    /// + (varsa) henüz geçmişe eklenmemiş yeni kullanıcı mesajı.
    /// </summary>
    /// <param name="yeniMesaj">Gönderilecek yeni kullanıcı mesajı. İstek başarılı olunca geçmişe eklenir.</param>
    public List<SohbetMesaji> BaglamiOlustur(string? yeniMesaj = null)
    {
        var liste = new List<SohbetMesaji>();
        if (!string.IsNullOrWhiteSpace(SistemTalimati))
            liste.Add(new SohbetMesaji(MesajRolu.Sistem, SistemTalimati.Trim()));

        int sinir = Math.Max(0, BaglamSiniri - (yeniMesaj != null ? 1 : 0));
        var son = _mesajlar.Skip(Math.Max(0, _mesajlar.Count - sinir)).ToList();

        // Bağlam bir bot cevabıyla başlamasın (soru kırpılıp yalnız cevap kalmasın).
        while (son.Count > 0 && son[0].Rol == MesajRolu.Asistan)
            son.RemoveAt(0);

        liste.AddRange(son);
        if (yeniMesaj != null)
            liste.Add(new SohbetMesaji(MesajRolu.Kullanici, yeniMesaj));
        return liste;
    }
}
