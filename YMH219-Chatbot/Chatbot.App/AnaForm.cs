using Chatbot.Core;

namespace Chatbot.App;

public partial class AnaForm : Form
{
    private readonly ChatServisi _servis;
    private readonly SohbetGorunumu _gorunum;
    private CancellationTokenSource? _iptal;
    private bool _modelHazir;
    private int _noktaSayisi;

    public AnaForm() : this(new ChatServisi(new OllamaIstemcisi(), OllamaIstemcisi.VarsayilanModel)) { }

    /// <summary>Form sohbet servisini dışarıdan alır; böylece farklı bir model servisiyle de çalışabilir.</summary>
    public AnaForm(ChatServisi servis)
    {
        InitializeComponent();
        _servis = servis;
        _gorunum = new SohbetGorunumu(rtbSohbet);
    }

    private bool Gonderiliyor => _iptal != null;

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        lblServis.Text = $"Servis: {_servis.ServisAdi}   Model: {_servis.Model}";
        _gorunum.NotYaz("Merhaba! Bir mesaj yazarak sohbete başlayabilirsin. Bot önceki mesajlarını hatırlar.");
        ArayuzuGuncelle();
        ActiveControl = txtMesaj;
    }

    private async void AnaForm_Shown(object? sender, EventArgs e) => await ModeliHazirlaAsync();

    // ---------------------------------------------------------------
    // Model hazırlama (ısıtma)
    // ---------------------------------------------------------------

    /// <summary>
    /// Uygulama açılınca model arka planda belleğe yüklenir; kullanıcı ilk mesajını yazarken
    /// model hazır olur. Bu sırada arayüz kullanılabilir (await sayesinde donmaz).
    /// </summary>
    private async Task ModeliHazirlaAsync()
    {
        _modelHazir = false;
        btnYenidenDene.Visible = false;
        ModelDurumuYaz($"● Model hazırlanıyor ({_servis.Model})... ilk açılışta biraz sürebilir", Color.DarkOrange);

        try
        {
            var sure = System.Diagnostics.Stopwatch.StartNew();
            await _servis.ModeliHazirlaAsync();
            _modelHazir = true;
            ModelDurumuYaz($"● Hazır — {_servis.Model}", Color.FromArgb(46, 125, 50));
            DurumYaz($"Model {sure.Elapsed.TotalSeconds:0} saniyede hazırlandı.");
        }
        catch (ChatHatasi ex)
        {
            ModelDurumuYaz(ex.Tur == ChatHataTuru.Baglanti ? "● Ollama'ya bağlanılamadı" : "● Model hazırlanamadı",
                Color.Firebrick);
            btnYenidenDene.Visible = true;
            _gorunum.NotYaz("⚠ " + ex.Message, hata: true);
            DurumYaz("Model hazırlanamadı.");
        }
        ArayuzuGuncelle();
    }

    private async void btnYenidenDene_Click(object? sender, EventArgs e) => await ModeliHazirlaAsync();

    // ---------------------------------------------------------------
    // Mesaj gönderme
    // ---------------------------------------------------------------

    private async void btnGonder_Click(object? sender, EventArgs e) => await GonderAsync();

    private async void txtMesaj_KeyDown(object? sender, KeyEventArgs e)
    {
        // Enter gönderir, Shift+Enter yeni satır açar.
        if (e.KeyCode == Keys.Enter && !e.Shift)
        {
            e.SuppressKeyPress = true;
            await GonderAsync();
        }
        else if (e.KeyCode == Keys.Escape && Gonderiliyor)
        {
            _iptal?.Cancel();
        }
    }

    /// <summary>
    /// Mesajı ekranda hemen gösterir, servise gönderir ve cevabı bekler. await sırasında arayüz donmaz.
    /// Hata olursa mesaj kaybolmaz: kutuya geri konur ve kullanıcı tekrar gönderebilir.
    /// </summary>
    private async Task GonderAsync()
    {
        if (Gonderiliyor) return;
        string metin = txtMesaj.Text.Trim();
        if (metin.Length == 0) return;

        _gorunum.MesajYaz(new SohbetMesaji(MesajRolu.Kullanici, metin));
        txtMesaj.Clear();

        _iptal = new CancellationTokenSource();
        ArayuzuGuncelle();
        DurumYaz(_modelHazir ? "Cevap bekleniyor..." : "Model henüz hazır değil; ilk cevap biraz sürebilir...");

        ChatHatasi? hata = null;
        bool iptalEdildi = false;
        try
        {
            SohbetMesaji cevap = await _servis.MesajGonderAsync(metin, _iptal.Token);
            _gorunum.MesajYaz(cevap);
            _modelHazir = true;
            ModelDurumuYaz($"● Hazır — {_servis.Model}", Color.FromArgb(46, 125, 50));
            DurumYaz($"Cevap alındı ({cevap.Zaman:HH:mm:ss}). Konuşmada {_servis.Konusma.Mesajlar.Count} mesaj var.");
        }
        catch (OperationCanceledException)
        {
            iptalEdildi = true;
        }
        catch (ChatHatasi ex)
        {
            hata = ex;
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            ArayuzuGuncelle();
        }

        if (iptalEdildi || hata != null)
        {
            // Mesaj geçmişe eklenmedi; kullanıcı düzenleyip tekrar gönderebilsin.
            txtMesaj.Text = metin;
            txtMesaj.SelectionStart = txtMesaj.TextLength;
        }

        if (iptalEdildi)
        {
            _gorunum.NotYaz("Mesaj iptal edildi; tekrar göndermek için Enter'a basın.");
            DurumYaz("İptal edildi.");
        }
        else if (hata != null)
        {
            HatayiGoster(hata);
        }
        txtMesaj.Focus();
    }

    private void HatayiGoster(ChatHatasi ex)
    {
        (string baslik, MessageBoxIcon ikon) = ex.Tur switch
        {
            ChatHataTuru.Girdi => ("Mesaj Gönderilemedi", MessageBoxIcon.Information),
            ChatHataTuru.Baglanti => ("Servise Bağlanılamadı", MessageBoxIcon.Error),
            ChatHataTuru.ZamanAsimi => ("Zaman Aşımı", MessageBoxIcon.Warning),
            ChatHataTuru.Model => ("Model Bulunamadı", MessageBoxIcon.Warning),
            _ => ("Servis Hatası", MessageBoxIcon.Error)
        };

        if (ex.Tur == ChatHataTuru.Baglanti)
        {
            _modelHazir = false;
            ModelDurumuYaz("● Ollama'ya bağlanılamadı", Color.Firebrick);
            btnYenidenDene.Visible = true;
        }

        _gorunum.NotYaz($"⚠ Mesaj gönderilemedi: {baslik}. Mesajın kutuda duruyor, tekrar deneyebilirsin.", hata: true);
        DurumYaz("Mesaj gönderilemedi: " + baslik);
        MessageBox.Show(this, ex.Message, baslik, MessageBoxButtons.OK, ikon);
    }

    private void btnIptal_Click(object? sender, EventArgs e) => _iptal?.Cancel();

    // ---------------------------------------------------------------
    // Arayüz durumu
    // ---------------------------------------------------------------

    private void ArayuzuGuncelle()
    {
        bool gonderiliyor = Gonderiliyor;
        btnGonder.Enabled = !gonderiliyor;
        btnGonder.BackColor = gonderiliyor ? Color.Gray : Color.FromArgb(25, 118, 210);
        btnIptal.Enabled = gonderiliyor;
        txtMesaj.ReadOnly = gonderiliyor;
        prgIstek.Visible = gonderiliyor;

        if (gonderiliyor)
        {
            _noktaSayisi = 0;
            tmrYaziyor.Start();
        }
        else
        {
            tmrYaziyor.Stop();
            lblYaziyor.Text = "";
        }
    }

    /// <summary>"Bot yazıyor..." yazısındaki noktaları hareket ettirir; kullanıcı uygulamanın donmadığını görür.</summary>
    private void tmrYaziyor_Tick(object? sender, EventArgs e)
    {
        _noktaSayisi = (_noktaSayisi + 1) % 4;
        lblYaziyor.Text = "🤖 Bot yazıyor" + new string('.', _noktaSayisi);
    }

    private void ModelDurumuYaz(string metin, Color renk)
    {
        lblModelDurumu.Text = metin;
        lblModelDurumu.ForeColor = renk;
    }

    private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e) => _iptal?.Cancel();
}
