using System.Text;
using ImageClassifier.Core;

// ---------------------------------------------------------------
// Model eğitim programı
// Kullanım:
//   dotnet run --project ImageClassifier.Egitim [veriKlasoru] [modelDosyasi]
// Varsayılanlar:
//   veriKlasoru  = ..\Veri\flower_photos
//   modelDosyasi = ..\Model\CicekModeli.zip
// ---------------------------------------------------------------

Console.OutputEncoding = Encoding.UTF8;

string kok = CozumKlasorunuBul();
string veriKlasoru = args.Length > 0 ? args[0] : Path.Combine(kok, "Veri", "flower_photos");
string modelDosyasi = args.Length > 1 ? args[1] : Path.Combine(kok, "Model", "CicekModeli.zip");
string calismaKlasoru = Path.Combine(kok, "Veri", "workspace");

Console.WriteLine("=== YMH219 ImageClassifier - Model Eğitimi ===");
Console.WriteLine($"Veri seti : {veriKlasoru}");
Console.WriteLine($"Model     : {modelDosyasi}");
Console.WriteLine();

try
{
    var kayitlar = VeriSetiOkuyucu.Oku(veriKlasoru);
    Console.WriteLine($"Toplam {kayitlar.Count} görüntü bulundu:");
    foreach (var (kategori, sayi) in VeriSetiOkuyucu.KategoriSayilari(kayitlar))
        Console.WriteLine($"  - {kategori,-12} {sayi,5}");
    Console.WriteLine();

    var egitici = new ModelEgitici();
    egitici.Ilerleme += (_, mesaj) => Console.WriteLine(mesaj);

    EgitimSonucu sonuc = egitici.Egit(kayitlar, modelDosyasi, calismaKlasoru);

    Console.WriteLine();
    Console.WriteLine("=== Eğitim Tamamlandı ===");
    Console.WriteLine($"Eğitim / test görüntü : {sonuc.EgitimGoruntuSayisi} / {sonuc.TestGoruntuSayisi}");
    Console.WriteLine($"Doğruluk (micro)      : %{sonuc.Dogruluk * 100:0.00}");
    Console.WriteLine($"Doğruluk (macro)      : %{sonuc.MakroDogruluk * 100:0.00}");
    Console.WriteLine($"Log kayıp             : {sonuc.LogKayip:0.0000}");
    Console.WriteLine($"Süre                  : {sonuc.Sure:mm\\:ss}");
    Console.WriteLine();
    Console.WriteLine(sonuc.KarisiklikMatrisi);
    Console.WriteLine($"Model kaydedildi: {modelDosyasi}");

    // Eğitim raporunu modelin yanına da yaz (README için)
    File.WriteAllText(Path.ChangeExtension(modelDosyasi, ".egitim-raporu.txt"),
        $"Tarih: {DateTime.Now:dd.MM.yyyy HH:mm}\n" +
        $"Mimari: MobileNetV2 (transfer öğrenme), Epoch: {egitici.EpochSayisi}, Batch: {egitici.YiginBoyutu}, Öğrenme oranı: {egitici.OgrenmeOrani}\n" +
        $"Eğitim/Test: {sonuc.EgitimGoruntuSayisi}/{sonuc.TestGoruntuSayisi}\n" +
        $"Doğruluk (micro): %{sonuc.Dogruluk * 100:0.00}\nDoğruluk (macro): %{sonuc.MakroDogruluk * 100:0.00}\n" +
        $"Log kayıp: {sonuc.LogKayip:0.0000}\nSüre: {sonuc.Sure:mm\\:ss}\n\n{sonuc.KarisiklikMatrisi}",
        Encoding.UTF8);
    return 0;
}
catch (DirectoryNotFoundException ex)
{
    Console.Error.WriteLine("HATA: " + ex.Message);
    Console.Error.WriteLine("Veri setini README'deki adımlarla 'Veri\\flower_photos' klasörüne indirin.");
    return 1;
}
catch (InvalidDataException ex)
{
    Console.Error.WriteLine("HATA: " + ex.Message);
    return 1;
}

// Çözüm (.sln) dosyasının bulunduğu klasörü bulur; program farklı klasörden çalıştırılsa da doğru yolları kullanır.
static string CozumKlasorunuBul()
{
    var dizin = new DirectoryInfo(AppContext.BaseDirectory);
    while (dizin != null && !File.Exists(Path.Combine(dizin.FullName, "ImageClassifier.sln")))
        dizin = dizin.Parent;
    return dizin?.FullName ?? Directory.GetCurrentDirectory();
}
