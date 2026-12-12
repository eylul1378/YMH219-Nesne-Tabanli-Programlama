using Translator.Core;

namespace Translator.App;

/// <summary>
/// Komut satırından verilen başlangıç seçenekleri. Örnek:
/// <code>Translator.App.exe --kaynak tr --hedef en "Merhaba dünya"</code>
/// Metin verilirse uygulama açılınca metni kutuya yazar ve çeviriyi kendisi başlatır.
/// </summary>
public sealed class BaslangicSecenekleri
{
    public string? Metin { get; private init; }
    public Dil? Kaynak { get; private init; }
    public Dil? Hedef { get; private init; }

    public static BaslangicSecenekleri Coz(string[] args)
    {
        string? metin = null, kaynak = null, hedef = null;
        for (int i = 0; i < args.Length; i++)
        {
            string a = args[i];
            if (a.Equals("--kaynak", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) kaynak = args[++i];
            else if (a.Equals("--hedef", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) hedef = args[++i];
            else metin = metin == null ? a : metin + " " + a;
        }

        return new BaslangicSecenekleri
        {
            Metin = string.IsNullOrWhiteSpace(metin) ? null : metin,
            Kaynak = Diller.Bul(kaynak),
            Hedef = Diller.Bul(hedef) is { OtomatikAlgila: false } h ? h : null
        };
    }
}
