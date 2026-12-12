using System.Media;
using Translator.Core;
using WinSes = Windows.Media.SpeechSynthesis;

namespace Translator.App;

/// <summary>
/// Çevrilen metni Windows'un konuşma sentezleyicisiyle sesli okur.
/// Metnin diline uygun yüklü bir ses seçilir (ör. Türkçe için "Microsoft Tolga").
/// </summary>
public sealed class SesliOkuyucu : IDisposable
{
    private SoundPlayer? _oynatici;
    private MemoryStream? _ses;
    private CancellationTokenSource? _bitis;

    /// <summary>Okuma bittiğinde veya durdurulduğunda tetiklenir.</summary>
    public event EventHandler? Bitti;

    public bool Okuyor => _oynatici != null;

    /// <summary>Bilgisayarda yüklü konuşma seslerinin dilleri (ör. "tr-TR").</summary>
    public static IReadOnlyList<string> YukluDiller()
    {
        try
        {
            return WinSes.SpeechSynthesizer.AllVoices.Select(v => v.Language).Distinct().OrderBy(d => d).ToList();
        }
        catch (Exception)
        {
            return Array.Empty<string>();
        }
    }

    /// <summary>
    /// Metni verilen dilde okur. O dil için yüklü ses yoksa açıklayıcı mesajla
    /// <see cref="InvalidOperationException"/> fırlatır.
    /// </summary>
    public async Task OkuAsync(string metin, Dil dil)
    {
        if (string.IsNullOrWhiteSpace(metin))
            throw new InvalidOperationException("Okunacak çeviri yok. Önce bir metin çevirin.");

        Durdur();

        WinSes.VoiceInformation? ses = SesBul(dil);
        if (ses == null)
        {
            var yuklu = YukluDiller();
            throw new InvalidOperationException(
                $"Bu bilgisayarda {dil.Ad} için yüklü bir konuşma sesi yok.\n\n" +
                $"Yüklü sesler: {(yuklu.Count > 0 ? string.Join(", ", yuklu) : "yok")}\n\n" +
                "Ses eklemek için: Windows Ayarlar > Zaman ve dil > Konuşma > Ses ekle.");
        }

        using var sentezleyici = new WinSes.SpeechSynthesizer { Voice = ses };
        using var akis = await sentezleyici.SynthesizeTextToStreamAsync(metin);

        var bellek = new MemoryStream();
        await using (var netAkis = akis.AsStreamForRead())
            await netAkis.CopyToAsync(bellek);
        bellek.Position = 0;

        _ses = bellek;
        _oynatici = new SoundPlayer(_ses);
        try
        {
            _oynatici.Play(); // asenkron çalar, arayüzü bekletmez
        }
        catch (InvalidOperationException ex)
        {
            Durdur();
            throw new InvalidOperationException("Ses çalınamadı (ses çıkış aygıtı bulunamadı olabilir).", ex);
        }

        // SoundPlayer bitiş olayı vermediği için WAV süresi kadar beklenip "bitti" bildirilir.
        _bitis = new CancellationTokenSource();
        _ = BitisiBekleAsync(WavSuresi(bellek.ToArray()), _bitis.Token);
    }

    private static WinSes.VoiceInformation? SesBul(Dil dil)
    {
        try
        {
            var sesler = WinSes.SpeechSynthesizer.AllVoices;
            // Önce tam eşleşme (zh-CN), sonra dil kökü (tr → tr-TR)
            return sesler.FirstOrDefault(v => v.Language.Equals(dil.Kod, StringComparison.OrdinalIgnoreCase))
                   ?? sesler.FirstOrDefault(v => v.Language.Split('-')[0].Equals(dil.Kod.Split('-')[0], StringComparison.OrdinalIgnoreCase));
        }
        catch (Exception)
        {
            return null;
        }
    }

    private async Task BitisiBekleAsync(TimeSpan sure, CancellationToken iptal)
    {
        try
        {
            await Task.Delay(sure + TimeSpan.FromMilliseconds(300), iptal);
            Durdur();
        }
        catch (TaskCanceledException) { }
    }

    /// <summary>WAV başlığındaki bayt hızı ve veri boyutundan ses süresini hesaplar.</summary>
    private static TimeSpan WavSuresi(byte[] wav)
    {
        if (wav.Length < 44) return TimeSpan.Zero;
        int baytHizi = BitConverter.ToInt32(wav, 28);
        for (int i = 12; i + 8 <= wav.Length;)
        {
            string parca = System.Text.Encoding.ASCII.GetString(wav, i, 4);
            int boyut = BitConverter.ToInt32(wav, i + 4);
            if (parca == "data" && baytHizi > 0)
                return TimeSpan.FromSeconds((double)Math.Min(boyut, wav.Length - i - 8) / baytHizi);
            i += 8 + Math.Max(boyut, 0);
        }
        return TimeSpan.Zero;
    }

    public void Durdur()
    {
        bool okuyordu = _oynatici != null;
        _bitis?.Cancel();
        _bitis?.Dispose();
        _bitis = null;
        _oynatici?.Stop();
        _oynatici?.Dispose();
        _oynatici = null;
        _ses?.Dispose();
        _ses = null;
        if (okuyordu) Bitti?.Invoke(this, EventArgs.Empty);
    }

    public void Dispose() => Durdur();
}
