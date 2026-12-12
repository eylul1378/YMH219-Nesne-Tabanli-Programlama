# YMH219-Translator — Çok Dilli Sözlük ve Çeviri Uygulaması (API)

Bir çeviri web servisine (**MyMemory API**) bağlanarak kullanıcının girdiği metni başka bir dile çeviren
Windows Forms uygulamasıdır. İstekler **HttpClient** ile **asenkron (async/await)** gönderilir; istek sürerken
arayüz donmaz. Servisten dönen **JSON** cevabı **System.Text.Json** ile çözümlenir. Çeviri işlemi ayrı bir
servis sınıfında (`CeviriServisi`) kapsüllenmiştir.

## Kullanılan Teknolojiler / API

| Teknoloji | Kullanım Amacı |
|-----------|----------------|
| C# / .NET 10 (`net10.0`, `net10.0-windows10.0.19041.0`) | Uygulama dili ve platformu |
| Windows Forms | TextBox, ComboBox, Button, ListBox, MenuStrip, StatusStrip |
| `System.Net.Http.HttpClient` | Çeviri API'sine HTTP GET isteği |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan istek, iptal ve zaman aşımı |
| `System.Text.Json` | API cevabını çözümleme, çeviri geçmişini JSON olarak saklama |
| `Windows.Media.SpeechSynthesis` (Windows API) | Çevrilen metni sesli okuma |

> Harici NuGet paketi kullanılmamıştır.

### API tercihi: MyMemory (ücretsiz, anahtarsız)

- Adres: `https://api.mymemory.translated.net/get?q=METIN&langpair=tr|en`
- **API anahtarı gerektirmez**; bu yüzden repoda gizli tutulması gereken bir anahtar yoktur.
  (İleride anahtarlı bir servis eklenirse `appsettings.local.json` dosyası `.gitignore` ile hariç tutulmuştur.)
- Anonim kullanımda **istek başına en fazla 500 bayt** metin ve **günlük ücretsiz kota** vardır.
- `langpair=Autodetect|tr` ile kaynak dil otomatik algılanabilir.

Örnek cevap (yalnızca kullanılan alanlar):

```json
{ "responseData": { "translatedText": "Günaydın", "match": 0.85, "detectedLanguage": "de" },
  "responseStatus": 200, "responseDetails": "", "quotaFinished": false }
```

## Proje Yapısı

```
YMH219-Translator/
├── Translator.sln
├── Translator.Core/                 → Arayüzden bağımsız sınıf kütüphanesi
│   ├── Dil.cs                       → Dil (kod + Türkçe ad), dil listesi, hazır dil çiftleri
│   ├── ICeviriServisi.cs            → Çeviri servisi arayüzü + CeviriHatasi / CeviriHataTuru
│   ├── CeviriServisi.cs             → MyMemory: HttpClient, async istek, JSON çözümleme, hata yönetimi
│   ├── CeviriSonucu.cs              → Tek bir çevirinin sonucu (metin, diller, algılanan dil, eşleşme, zaman)
│   └── CeviriGecmisi.cs             → Geçmiş listesi, JSON ile kalıcı saklama, TXT/CSV dışa aktarma
└── Translator.App/                  → Windows Forms arayüzü
    ├── AnaForm.cs / AnaForm.Designer.cs
    ├── SesliOkuyucu.cs              → Çeviriyi hedef dilin sesiyle okuma
    ├── BaslangicSecenekleri.cs      → Komut satırı seçenekleri
    └── Program.cs
```

**Nesne tabanlı tasarım:**
- Form yalnızca `ICeviriServisi` **arayüzünü** bilir; MyMemory yerine başka bir API'ye geçmek için yeni bir sınıf
  yazıp forma vermek yeterlidir.
- Hatalar, türü belli (`Girdi`, `Baglanti`, `ZamanAsimi`, `Kota`, `Servis`) ve kullanıcıya gösterilebilir mesaj
  taşıyan `CeviriHatasi` ile bildirilir; form türüne göre uygun başlık ve ikon gösterir.
- Tüm uygulamada **tek bir HttpClient** kullanılır (her istekte yeni nesne oluşturmak bağlantıları tüketir).

## Kurulum ve Çalıştırma

1. Depoyu klonlayın: `git clone https://github.com/eylul1378/YMH219-Nesne-Tabanli-Programlama.git`
2. `YMH219-Translator/Translator.sln` dosyasını Visual Studio 2026 ile açın.
3. Başlangıç projesi olarak **Translator.App**'i seçin ve **F5** ile çalıştırın. **İnternet bağlantısı gerekir.**

Komut satırından:

```bash
dotnet run --project YMH219-Translator/Translator.App
```

İsteğe bağlı olarak metin ve diller komut satırından verilebilir; uygulama açılınca çeviriyi kendisi başlatır:

```bash
dotnet run --project YMH219-Translator/Translator.App -- --kaynak tr --hedef en "Merhaba dünya"
```

## Temel Özellikler

- **Kaynak ve hedef dil seçimi** (15 dil) ve **"Dili otomatik algıla"** seçeneği (algılanan dil gösterilir)
- Metin girişi; **Çevir** butonu veya **Ctrl+Enter**
- **Asenkron çeviri:** istek sürerken arayüz donmaz, ilerleme çubuğu döner, **İptal** (veya Esc) ile vazgeçilebilir
- **⇄** ile kaynak ve hedef dili değiştirme (çeviri kaynak metne aktarılır)
- Çeviriyi panoya kopyalama, temizleme, **bayt sayacı** (500 bayt sınırı aşılınca kırmızı)
- **Hata yönetimi** — uygulama hiçbir durumda kapanmaz, anlaşılır Türkçe mesaj gösterir:
  - İnternet yok / sunucuya ulaşılamıyor, zaman aşımı (15 sn)
  - Günlük ücretsiz kota doldu, çok sık istek (HTTP 429), sunucu hatası (HTTP 5xx), anlaşılamayan cevap
  - Boş metin, kaynak ve hedef dilin aynı olması (otomatik algılanan dil hedefle aynıysa da), 500 baytı aşan metin
  - Servisin `responseStatus` alanını bazen sayı (`200`) bazen metin (`"403"`) göndermesi ve hata mesajını
    çeviri alanına yazması da ele alınmıştır

**İsteğe bağlı geliştirmeler**
- **Çeviri geçmişi:** her çeviri listeye eklenir, uygulama kapanıp açılınca korunur
  (`%AppData%\YMH219-Translator\gecmis.json`); çift tıkla veya Enter ile geri yüklenir
- **Geçmişi dosyaya kaydetme:** TXT (okunabilir) veya CSV (Excel) — *Geçmişi Kaydet* veya **Ctrl+S**
- **Hazır dil listesi (menü):** *Hızlı Dil Seçimi* menüsünde sık kullanılan çiftler, **Ctrl+1 … Ctrl+7**
- **Çevrilen metni sesli okutma:** hedef dile uygun Windows konuşma sesiyle; ses yüklü değilse bilgilendirir

## Ekran Görüntüleri

**Çeviri — otomatik dil algılama ve çeviri geçmişi**

![Çeviri](screenshots/ceviri.png)

**Çevrilen metnin sesli okunması**

![Sesli okuma](screenshots/sesli-okuma.png)

**İnternet bağlantısı yokken (Wi-Fi kapalı) — uygulama kapanmaz, anlaşılır mesaj gösterir**

![Çevrimdışı](screenshots/cevrimdisi.png)

![Çevrimdışı mesajı](screenshots/cevrimdisi-mesaj.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- MyMemory anonim kullanımda istek başına **500 bayt** (Türkçe karakterler 2 bayt sayılır) ve **günlük kota** sınırı koyar;
  uzun metinler parça parça çevrilmelidir.
- Çeviri kalitesi servise bağlıdır; bazı cümlelerde birebir/kelime kelime çeviri yapılabilir. Cevaptaki `match` değeri
  "Eşleşme" olarak gösterilir.
- **Sesli okuma** yalnızca Windows'ta yüklü konuşma seslerinin dillerinde çalışır. Örneğin yalnızca Türkçe ses yüklü bir
  bilgisayarda İngilizce çeviri okunamaz; uygulama bu durumda ses eklemenin yolunu gösterir
  (Ayarlar > Zaman ve dil > Konuşma > Ses ekle).
- Geliştirme sırasında fark edilip düzeltilen sorunlar (commit geçmişinde görülebilir): otomatik algılanan dil hedef dille
  aynıyken servisin teknik İngilizce hata vermesi; açılışta imlecin metin kutusunda olmaması; hata penceresi açıkken
  butonların pasif görünmesi.

## Öğrenci

- **Ad Soyad:** Nihal Eylül İl
- **Öğrenci No:** 250541001
