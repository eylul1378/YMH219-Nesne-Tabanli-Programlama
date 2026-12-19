# YMH219 - Nesne Tabanlı Programlama

Bu depo, **YMH 219 Nesne Tabanlı Programlama** dersi kapsamında verilen ek uygulama ödevlerini içerir.
Tüm projeler **C# / .NET / Windows Forms** ile Visual Studio üzerinde geliştirilmiştir.

| # | Proje | Klasör | Kısa Açıklama |
|---|-------|--------|---------------|
| 1 | Not Defteri | [YMH219-NotepadApp](YMH219-NotepadApp) | Dosya işlemleri + JSON serileştirme ile kalıcı not defteri |
| 2 | Flappy Bird Benzeri Oyun | [YMH219-FlappyBird](YMH219-FlappyBird) | Timer, klavye olayları ve çarpışma kontrolü |
| 3 | Key Event Logger | [YMH219-KeyEventLogger](YMH219-KeyEventLogger) | Form içi klavye olaylarını zaman bilgisiyle kaydetme |
| 4 | Chat Uygulaması | [YMH219-ChatApp](YMH219-ChatApp) | TcpListener/TcpClient ile istemci-sunucu sohbet |
| 5 | Speech App | [YMH219-SpeechApp](YMH219-SpeechApp) | Text-to-Speech ve Speech-to-Text |
| 6 | Yüz Tanıma | [YMH219-FaceRecognition](YMH219-FaceRecognition) | OpenCvSharp ile yüz algılama ve LBPH tanıma |
| 7 | Görüntü Sınıflandırma | [YMH219-ImageClassifier](YMH219-ImageClassifier) | ML.NET ile eğitilmiş model ile 5 çiçek türünü tahmin etme |
| 8 | Çok Dilli Çeviri (API) | [YMH219-Translator](YMH219-Translator) | HttpClient + async/await ile MyMemory API'den çeviri, JSON çözümleme |
| 9 | LLM ile Sohbet Botu | [YMH219-Chatbot](YMH219-Chatbot) | Ollama (yerel gemma3:4b) ile bağlamı hatırlayan sohbet; JSON POST, async/await, rol ve model seçimi |

Her proje klasöründe kendi çözüm dosyası (`.sln`), `.gitignore` ve `README.md` dosyası bulunur.

## Genel Gereksinimler

- Windows 10/11
- **.NET 10 SDK** (projeler `net10.0-windows` hedefler)
- **Visual Studio 2026** (".NET masaüstü geliştirme" iş yükü)

> **Not:** Visual Studio 2022, .NET 10 projelerini resmî olarak desteklemez. Visual Studio 2026 yoksa,
> [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) kurulduktan sonra projeler komut satırından
> çalıştırılabilir, örneğin:
>
> ```bash
> dotnet run --project YMH219-NotepadApp/NotepadApp
> ```

## Öğrenci

- **Ad Soyad:** Nihal Eylül İl
- **Öğrenci No:** 250541001
