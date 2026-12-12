using Translator.Core;

namespace Translator.App;

static class Program
{
    /// <summary>
    /// Uygulamanın giriş noktası.
    /// İsteğe bağlı: Translator.App.exe --kaynak tr --hedef en "çevrilecek metin"
    /// </summary>
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new AnaForm(new CeviriServisi(), BaslangicSecenekleri.Coz(args)));
    }
}
