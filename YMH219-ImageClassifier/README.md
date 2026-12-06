# YMH219-ImageClassifier — ML.NET ile Görüntü Sınıflandırma

**ML.NET** kullanılarak eğitilen bir modelle, seçilen bir çiçek fotoğrafının hangi kategoriye ait olduğunu
tahmin eden Windows Forms uygulamasıdır. Model, kodla (ML.NET `ImageClassificationTrainer`, Model Builder'ın
görüntü sınıflandırmada kullandığı transfer öğrenme yöntemi) eğitilmiş ve `.zip` dosyası olarak kaydedilmiştir.
Uygulama bu modeli yükleyip tahmin (Predict) alır; tahmin edilen kategoriyi ve güven skorlarını gösterir.

## Kullanılan Teknolojiler / NuGet Paketleri

| Teknoloji / Paket | Sürüm | Kullanım Amacı |
|-------------------|-------|----------------|
| C# / .NET 10 | `net10.0`, `net10.0-windows` | Uygulama dili ve platformu |
| Windows Forms | — | Arayüz (PictureBox, ListView, ProgressBar, FolderBrowserDialog) |
| **Microsoft.ML** | 6.0.0 | ML.NET çekirdeği (MLContext, veri yükleme, değerlendirme, model kaydetme/yükleme) |
| **Microsoft.ML.Vision** | 6.0.0 | `ImageClassificationTrainer` — transfer öğrenme ile görüntü sınıflandırma |
| **Microsoft.ML.ImageAnalytics** | 6.0.0 | `LoadRawImageBytes` — görüntü dosyalarını modele verme |
| **SciSharp.TensorFlow.Redist** | 2.16.0 | ML.NET Vision'ın kullandığı TensorFlow çalışma zamanı (CPU) |

## Veri Seti ve Eğitim Ortamı

| Bilgi | Değer |
|-------|-------|
| Veri seti | [TensorFlow flower_photos](https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz) (~218 MB, CC-BY 2.0) |
| Kategori sayısı | **5** — papatya (daisy), karahindiba (dandelion), gül (roses), ayçiçeği (sunflowers), lale (tulips) |
| Görüntü sayısı | 3.670 (633 / 898 / 641 / 699 / 799) |
| Eğitim / test ayrımı | %80 / %20 → 2.914 eğitim, 756 test (rastgele, `seed = 1`) |
| Model | MobileNetV2 (ImageNet ile ön-eğitimli) + transfer öğrenme; 40 epoch, batch 16, öğrenme oranı 0,01 |
| Eğitim ortamı | **CPU** — AMD Ryzen 7 7435HS, 24 GB RAM (TensorFlow CPU sürümü; GPU kullanılmadı) |
| Eğitim süresi | ~1 dakika 10 saniye |
| **Test doğruluğu** | **%91,1** (micro), %90,9 (macro), log kayıp 0,286 |

Ayrıntılı sonuçlar ve karışıklık matrisi: [`Model/CicekModeli.egitim-raporu.txt`](Model/CicekModeli.egitim-raporu.txt)

> Eğitilmiş model ([`Model/CicekModeli.zip`](Model/CicekModeli.zip), 22 MB) depoda bulunur; uygulamayı
> çalıştırmak için yeniden eğitim gerekmez. Veri seti boyutu nedeniyle depoya eklenmemiştir.

## Proje Yapısı

```
YMH219-ImageClassifier/
├── ImageClassifier.sln
├── ImageClassifier.Core/            → Ortak sınıf kütüphanesi (ML.NET işlemleri)
│   ├── Modeller.cs                  → GoruntuKaydi, ModelGirdisi, ModelCiktisi, KategoriSkoru
│   ├── VeriSetiOkuyucu.cs           → Klasör yapısından etiketli görüntüleri okuma
│   ├── ModelEgitici.cs              → Eğitim hattı (pipeline), değerlendirme, modeli kaydetme
│   ├── Siniflandirici.cs            → Modeli yükleme ve tahmin (PredictionEngine), model hataları
│   ├── GoruntuDogrulayici.cs        → Dosya kontrolü: uzantı, boyut, biçim imzası, yarım dosya
│   ├── TahminSonucu.cs              → Tahmin edilen kategori, güven, tüm skorlar
│   ├── TopluTahminci.cs             → Klasördeki tüm görüntüleri tahmin etme, doğruluk/dağılım
│   └── SonucKaydedici.cs            → Sonuçları CSV (Excel) / TXT olarak kaydetme
├── ImageClassifier.Egitim/          → Modeli eğiten konsol programı
├── ImageClassifier.App/             → Windows Forms arayüzü (AnaForm, TopluTahminFormu)
├── Model/                           → Eğitilmiş model ve eğitim raporu
├── OrnekGorseller/                  → Test setinden 12 örnek görüntü (eğitimde kullanılmadı)
└── Veri/                            → Veri seti buraya indirilir (.gitignore ile dışarıda)
```

**Nesne tabanlı tasarım:** ML.NET'e ait tüm işlemler `ImageClassifier.Core` kütüphanesinde toplanmıştır;
hem eğitim programı hem arayüz bu sınıfları kullanır. Arayüz, modelin iç yapısını bilmeden yalnızca
`Siniflandirici.Tahmin()` metodunu çağırır. Hatalar, kullanıcıya gösterilebilecek açıklamalar taşıyan
özel istisna sınıflarıyla (`ModelYuklemeHatasi`, `GecersizGoruntuHatasi`) bildirilir.

## Kurulum ve Çalıştırma

### Uygulamayı çalıştırma (hazır modelle)

1. Depoyu klonlayın: `git clone https://github.com/eylul1378/YMH219-Nesne-Tabanli-Programlama.git`
2. `YMH219-ImageClassifier/ImageClassifier.sln` dosyasını Visual Studio 2026 ile açın.
3. Başlangıç projesi olarak **ImageClassifier.App**'i seçin (sağ tık → *Set as Startup Project*) ve **F5** ile çalıştırın.
4. **Görüntü Seç** ile `OrnekGorseller` klasöründen bir resim seçin veya **Toplu Tahmin** ile bütün klasörü tahmin edin.

Komut satırından:

```bash
dotnet run --project YMH219-ImageClassifier/ImageClassifier.App
```

> İlk açılışta TensorFlow ve model yüklenirken birkaç saniye "Model yükleniyor..." yazar.

### Modeli yeniden eğitme (isteğe bağlı)

1. Veri setini indirip `YMH219-ImageClassifier/Veri/` klasörüne açın (sonuç: `Veri/flower_photos/daisy/...`):
   ```powershell
   mkdir YMH219-ImageClassifier\Veri
   cd YMH219-ImageClassifier\Veri
   curl.exe -L -o flower_photos.tgz https://storage.googleapis.com/download.tensorflow.org/example_images/flower_photos.tgz
   tar -xzf flower_photos.tgz
   ```
2. Eğitimi başlatın (ilk çalıştırmada ML.NET, ön-eğitimli MobileNetV2 ağını internetten otomatik indirir):
   ```bash
   dotnet run --project YMH219-ImageClassifier/ImageClassifier.Egitim -c Release
   ```
3. Yeni model `Model/CicekModeli.zip` dosyasına yazılır, doğruluk ve karışıklık matrisi ekrana basılır.
   Farklı bir veri seti için kategori klasörleri içeren herhangi bir klasör verilebilir:
   `dotnet run --project ImageClassifier.Egitim -- <veriKlasoru> <modelDosyasi>`

## Temel Özellikler

- En az iki kategori gerektiren, **5 kategorili** etiketli veri setiyle **kodla eğitilmiş** ML.NET modeli
- **Görüntü seçme** (dosya penceresi veya sürükle-bırak) ve seçilen görüntünün **PictureBox**'ta gösterilmesi
- **Tahmin edilen kategori** (Türkçe adıyla) ve **güven skoru** (olasılık çubuğu ve yüzde)
- Güven %60'ın altındaysa **düşük güven uyarısı**
- **Model Değiştir** ile başka bir ML.NET modelinin yüklenmesi
- **Hata yönetimi:**
  - Model dosyası bulunamazsa veya bozuksa açıklayıcı mesaj; uygulama çökmez, görüntü seçme kapatılır
  - Bulunamayan dosya, desteklenmeyen uzantı, boş dosya, 50 MB'tan büyük dosya
  - Uzantısı `.jpg` olsa da aslında resim olmayan dosyalar (biçim imzası kontrolü)
  - Yarım inmiş/kesik görüntüler (JPEG/PNG/BMP bitiş kontrolü — TensorFlow bunlarda hata vermeden yanlış sonuç üretir)
- Model ve tahmin **arka planda** çalışır; arayüz donmaz

**İsteğe bağlı geliştirmeler**
- **Üç veya daha fazla kategori** (5 kategori)
- **Tüm sınıfların güven skorlarını listeleme** (olasılığa göre sıralı)
- **Bir klasördeki tüm görüntüleri toplu tahmin etme** — alt klasörler, ilerleme çubuğu, iptal, hatalı dosyaları atlama;
  klasör adları kategori adıyla aynıysa doğru/yanlış işaretleme ve **doğruluk** hesabı
- **Tahmin sonuçlarını dosyaya kaydetme** — CSV (Excel'de açılır, tüm kategori skorlarıyla) veya TXT rapor

## Ekran Görüntüleri

**Tek görüntü tahmini — kategori, güven skoru ve tüm kategorilerin skorları**

![Tek tahmin](screenshots/tek-tahmin.png)

**Düşük güven uyarısı — modelin emin olmadığı (ve yanlış bildiği) bir papatya fotoğrafı**

![Düşük güven](screenshots/dusuk-guven.png)

**Toplu tahmin — OrnekGorseller klasörü: 12 test görüntüsünden 10'u doğru (%83,3)**

![Toplu tahmin](screenshots/toplu-tahmin.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yalnızca öğrendiği **5 çiçek türünden birini** seçebilir. Çiçek olmayan bir fotoğraf (ör. bir insan yüzü)
  verildiğinde de bu 5 kategoriden birini, bazen yüksek güvenle söyler; "hiçbiri" diye bir çıktısı yoktur.
- Test doğruluğu %91'dir; özellikle **gül ↔ lale** ve **papatya ↔ ayçiçeği** benzer renk/şekildeki
  fotoğraflarda karışabilir (eğitim raporundaki karışıklık matrisine bakınız).
- Eğitim TensorFlow'un **CPU** sürümüyle yapıldı. GPU ile eğitim için TensorFlow'un GPU sürümü ve uyumlu
  CUDA kurulumu gerekir; bu veri seti boyutunda CPU yeterlidir (eğitim ~1 dakika).
- TensorFlow yerel kütüphanesi yalnızca **64-bit Windows**'ta çalışır.
- Geliştirme sırasında karşılaşılan ve düzeltilen hatalar (commit geçmişinde görülebilir):
  - `TrainTestSplit`'te `samplingKeyColumnName` olarak etiket verildiğinde bir kategorinin tamamı test setine düşüyordu.
  - ML.NET'in özellik önbelleği (`workspace`) eski bölmeyle hesaplanmış değerleri tekrar kullanıyordu.
  - Kesik JPEG dosyaları hata vermeden anlamsız tahmin üretiyordu; dosya bütünlüğü kontrolü eklendi.

## Öğrenci

- **Ad Soyad:** Nihal Eylül İl
- **Öğrenci No:** 250541001
