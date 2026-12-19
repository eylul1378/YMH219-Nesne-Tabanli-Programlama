# YMH219-Chatbot — LLM ile Sohbet Botu

Kullanıcının yazdığı mesajları bir **büyük dil modeline (LLM)** gönderip cevabı sohbet penceresinde gösteren
Windows Forms uygulamasıdır. Model, bilgisayarda yerel olarak çalışan **Ollama** servisi üzerinden kullanılır.
İstekler **HttpClient** ile **JSON gövdeli POST** olarak ve **asenkron (async/await)** gönderilir; cevap beklenirken
arayüz donmaz. Konuşma geçmişi bir koleksiyonda tutulur ve her istekte modele gönderilir; bu sayede bot önceki
mesajları hatırlar. Sohbet mantığı ayrı bir servis sınıfında (`ChatServisi`) kapsüllenmiştir.

## Kullanılan Teknolojiler / Model

| Teknoloji | Kullanım Amacı |
|-----------|----------------|
| C# / .NET 10 (`net10.0`, `net10.0-windows`) | Uygulama dili ve platformu |
| Windows Forms | RichTextBox (sohbet), TextBox, ComboBox, MenuStrip, StatusStrip, Timer |
| `System.Net.Http.HttpClient` + `PostAsJsonAsync` | Ollama API'sine JSON gövdeli POST isteği |
| `async` / `await`, `CancellationToken` | Arayüzü bloklamadan istek, iptal ve zaman aşımı |
| `System.Text.Json` | İstek/cevap JSON'ları, sohbetin dosyaya kaydedilip açılması |
| `List<SohbetMesaji>` | Konuşma geçmişi (bağlam) |
| **Ollama** + **gemma3:4b** | Yerel olarak çalışan dil modeli |

> Harici NuGet paketi kullanılmamıştır.

### Model tercihi: Ollama ile yerel model (gemma3:4b)

Bulut API yerine **yerel model** tercih edilmiştir:

- **Ücretsizdir ve API anahtarı gerektirmez**; bu yüzden repoda gizli tutulması gereken bir anahtar yoktur.
  (İleride anahtarlı bir bulut servisi eklenirse `appsettings.local.json` dosyası `.gitignore` ile hariç tutulmuştur.)
- İnternet bağlantısı olmadan çalışır; mesajlar bilgisayar dışına çıkmaz.
- **gemma3:4b** (Google, yaklaşık 3,4 GB) Türkçe'yi iyi anlar ve 8 GB ekran kartı belleğine sığar. Geliştirme sırasında
  denenen daha küçük bir model (qwen2.5:3b) Türkçe cevaplarda hatalar yaptığı için kullanılmamıştır.
- Ollama'da yüklü başka bir model varsa uygulamadaki **Model** listesinden seçilebilir.

Kullanılan uç noktalar (adres: `http://127.0.0.1:11434`):

| İstek | Amaç |
|-------|------|
| `POST /api/chat` | Sohbet: sistem talimatı + geçmiş + yeni mesaj gönderilir, cevap alınır |
| `POST /api/generate` (1 token) | Açılışta modeli belleğe yükleme (ısıtma) |
| `GET /api/tags` | Yüklü modelleri listeleme |

Örnek istek ve cevap (yalnızca kullanılan alanlar):

```json
POST /api/chat
{ "model": "gemma3:4b", "stream": false, "keep_alive": "15m",
  "messages": [ { "role": "system",    "content": "Sen yardımsever bir asistansın. ..." },
                { "role": "user",      "content": "Merhaba, ben Eylül." },
                { "role": "assistant", "content": "Merhaba Eylül! ..." },
                { "role": "user",      "content": "Benim adım neydi?" } ] }

{ "message": { "role": "assistant", "content": "Adın Eylül." }, "done": true, "done_reason": "stop" }
```

## Proje Yapısı

```
YMH219-Chatbot/
├── Chatbot.sln
├── Chatbot.Core/                    → Arayüzden bağımsız sınıf kütüphanesi
│   ├── SohbetMesaji.cs              → Tek mesaj (rol: Sistem/Kullanıcı/Asistan, içerik, zaman)
│   ├── Konusma.cs                   → Konuşma geçmişi, sistem talimatı, modele gidecek bağlamı oluşturma
│   ├── ILlmIstemcisi.cs             → Dil modeli istemcisi arayüzü + ChatHatasi / ChatHataTuru
│   ├── OllamaIstemcisi.cs           → Ollama: HttpClient, JSON POST, model listesi, ısıtma, hata yönetimi
│   ├── ChatServisi.cs               → Sohbet mantığı: doğrulama → bağlam → model → geçmişe ekleme
│   ├── BotRolu.cs                   → Hazır bot rolleri (sistem talimatları)
│   └── SohbetDosyasi.cs             → Sohbeti JSON (tekrar açılabilir) / TXT (döküm) olarak kaydetme ve okuma
└── Chatbot.App/                     → Windows Forms arayüzü
    ├── AnaForm.cs / AnaForm.Designer.cs
    ├── SohbetGorunumu.cs            → Mesajları balon düzeninde ve Markdown biçimiyle gösterme
    ├── TalimatFormu.cs              → Özel sistem talimatı penceresi
    └── Program.cs
```

**Nesne tabanlı tasarım:**
- Form HTTP, JSON veya Ollama ayrıntılarını bilmez; yalnızca `ChatServisi`'ni kullanır. `ChatServisi` de modele
  `ILlmIstemcisi` **arayüzü** üzerinden ulaşır. Bulut bir API'ye geçmek için bu arayüzü uygulayan yeni bir sınıf
  yazıp servise vermek yeterlidir.
- Geçmiş `Konusma` sınıfında kapsüllenmiştir. Modele sistem talimatı ve **son 20 mesaj** gönderilir; böylece çok
  uzun sohbetlerde istek büyümez.
- Kullanıcı mesajı geçmişe **yalnızca cevap başarıyla gelirse** eklenir. Hata olursa geçmiş bozulmaz ve mesaj
  kutuda kalır, kullanıcı tekrar gönderebilir.
- Hatalar, türü belli (`Girdi`, `Baglanti`, `ZamanAsimi`, `Model`, `Servis`) ve kullanıcıya gösterilebilir mesaj
  taşıyan `ChatHatasi` ile bildirilir; form türüne göre uygun başlık ve ikon gösterir.
- Tüm uygulamada **tek bir HttpClient** kullanılır.

## Kurulum ve Çalıştırma

1. **Ollama'yı kurun:** [ollama.com/download](https://ollama.com/download) adresinden veya komut satırından:
   ```bash
   winget install --id Ollama.Ollama
   ```
2. **Modeli indirin** (yaklaşık 3,4 GB, bir kez yapılır):
   ```bash
   ollama pull gemma3:4b
   ```
3. Ollama'nın çalıştığından emin olun (kurulumdan sonra görev çubuğunda simgesi görünür ve Windows ile birlikte
   açılır; görünmüyorsa komut satırında `ollama serve`).
4. Depoyu klonlayın: `git clone https://github.com/eylul1378/YMH219-Nesne-Tabanli-Programlama.git`
5. `YMH219-Chatbot/Chatbot.sln` dosyasını Visual Studio 2026 ile açın, başlangıç projesi olarak **Chatbot.App**'i
   seçin ve **F5** ile çalıştırın.

Komut satırından:

```bash
dotnet run --project YMH219-Chatbot/Chatbot.App
```

> **İlk açılış:** Model, uygulama açılınca arka planda belleğe yüklenir (üst çubukta "Model hazırlanıyor...").
> Bilgisayar açıldıktan sonraki ilk yükleme **bir dakikaya kadar** sürebilir; sonraki açılışlarda birkaç saniyedir.
> Model 15 dakika boyunca bellekte tutulur.

## Temel Özellikler

- Mesaj yazıp **Gönder** butonu veya **Enter** ile gönderme (**Shift+Enter** yeni satır)
- Kullanıcı mesajları sağda, bot cevapları solda ve saatleriyle gösterilir. Bot cevaplarındaki **Markdown** (kalın
  yazı, `kod`, kod blokları, maddeler, başlıklar) düzgün biçimde görünür.
- **Konuşma geçmişi:** bot önceki mesajları hatırlar (ör. adınızı ve sorduğunuz konuyu)
- **Asenkron istek:** cevap beklenirken arayüz donmaz; "🤖 Bot yazıyor..." göstergesi ve ilerleme çubuğu görünür.
  **İptal** butonu veya **Esc** ile vazgeçilebilir.
- **Hata yönetimi:** uygulama hiçbir durumda kapanmaz, anlaşılır Türkçe mesaj gösterir:
  - Ollama kapalı veya kurulu değil → üstte kırmızı uyarı, **Tekrar Bağlan** butonu, hata penceresi ve sohbet içi not
  - Model yüklü değil (`ollama pull` komutu önerilir), zaman aşımı (5 dk), servis hatası, boş veya anlaşılamayan cevap
  - Boş mesaj, 4000 karakterden uzun mesaj
  - Cevap uzunluk sınırında yarıda kalırsa kullanıcıya not eklenir

**İsteğe bağlı geliştirmeler**
- **Sistem talimatı / rol:** üstteki **Rol** listesinden hazır roller seçilebilir: genel asistan, ders asistanı
  (Nesne Tabanlı Programlama), kod inceleyici (C#), çevirmen (Türkçe ↔ İngilizce). **Özel talimat…** ile veya
  **Ctrl+T** ile kendi talimatınızı yazabilirsiniz.
- **Model seçimi:** Ollama'da yüklü modeller **Model** listesinde görünür; model değiştirildiğinde geçmiş korunur.
- **Sohbeti dosyaya kaydetme / açma:** *Sohbet* menüsü
  - **Ctrl+S** → JSON (model, rol ve tüm mesajlar; tekrar açılıp kalındığı yerden devam edilebilir) veya TXT (okunabilir döküm)
  - **Ctrl+O** → kayıtlı JSON sohbeti açar; bot açılan mesajları hatırlar, rol geri yüklenir. Sohbetin kaydedildiği
    model bu bilgisayarda yüklüyse o modele geçilir, yüklü değilse mevcut modelle devam edilir. Bozuk dosyada uyarı verilir.
- **Geçmişi temizleme:** *Yeni Sohbet (Geçmişi Temizle)* menüsü (**Ctrl+N**, onay sorar) veya mesaj kutusuna
  `/temizle` yazmak. Rol ve model korunur. `/yardim` komutları ve kısayolları listeler.

## Ekran Görüntüleri

**Sohbet — ders asistanı rolü; bot önceki mesajlardaki adı ve konuyu hatırlıyor**

![Sohbet](screenshots/sohbet.png)

**Özel sistem talimatı ve botun bu talimata göre cevabı**

![Özel talimat penceresi](screenshots/ozel-talimat.png)

![Özel talimatla sohbet](screenshots/rol-ozel-talimat.png)

**Ollama servisi kapalıyken — uygulama kapanmaz, anlaşılır mesaj gösterir; mesaj kutuda kalır**

![Ollama kapalı](screenshots/hata-ollama-kapali.png)

![Hata mesajı](screenshots/hata-mesaji.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Model yerel çalıştığı için hız bilgisayara bağlıdır. Geliştirme bilgisayarında (RTX 4060 8 GB) saniyede yaklaşık
  40 token üretilir: kısa cevaplar 1-3 saniyede gelir, kod örnekli uzun cevaplar 30-40 saniye sürebilir. Ekran kartı
  olmayan bilgisayarlarda model işlemcide çalışır ve belirgin şekilde yavaşlar.
- Cevaplar akış (streaming) olarak değil, tamamlanınca tek seferde gösterilir (`stream: false`).
- 4 milyar parametreli küçük bir model olduğu için bazen yanlış veya uydurma bilgi verebilir.
- Modele en fazla son 20 mesaj gönderilir; çok uzun sohbetlerde en eski mesajlar unutulur.
- Geliştirme sırasında fark edilip düzeltilen sorunlar (commit geçmişinde görülebilir):
  - Modelin ilk yüklenmesinde zaman aşımı
  - Isıtmaya rağmen ilk mesajın yavaş gelmesi
  - Markdown işaretlerinin ham görünmesi
  - Ollama kapalıyken hata mesajının geç gelmesi (`localhost` yerine `127.0.0.1`)
  - Bozuk sohbet dosyası açılınca uyarı gösterilmemesi
  - Özel talimatın ikinci kez düzenlenememesi
  - Üst çubuktaki durum yazısının taşması

## Öğrenci

- **Ad Soyad:** Nihal Eylül İl
- **Öğrenci No:** 250541001
