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
        ServisBilgisiniYaz();
        _modelListesiDolduruluyor = true;
        cmbModel.Items.Add(_servis.Model);
        cmbModel.SelectedIndex = 0;
        _modelListesiDolduruluyor = false;

        if (string.IsNullOrWhiteSpace(_servis.Konusma.SistemTalimati))
            _servis.Konusma.SistemTalimati = BotRolleri.GenelAsistan.Talimat;
        RolKutusunuDoldur();

        _gorunum.NotYaz("Merhaba! Bir mesaj yazarak sohbete başlayabilirsin. Bot önceki mesajlarını hatırlar. Komutlar için /yardim yaz.");
        ArayuzuGuncelle();
        ActiveControl = txtMesaj;
    }

    private async void AnaForm_Shown(object? sender, EventArgs e)
    {
        await ModelleriDoldurAsync();
        await ModeliHazirlaAsync();
    }

    private void ServisBilgisiniYaz() => lblServis.Text = $"Servis: {_servis.ServisAdi}   Model: {_servis.Model}";

    // ---------------------------------------------------------------
    // Model seçimi
    // ---------------------------------------------------------------

    private bool _modelListesiDolduruluyor;

    /// <summary>Ollama'da yüklü modelleri listeye doldurur. Servis kapalıysa mevcut model listede kalır.</summary>
    private async Task ModelleriDoldurAsync()
    {
        IReadOnlyList<string> modeller;
        try
        {
            modeller = await _servis.ModelleriGetirAsync();
        }
        catch (ChatHatasi)
        {
            return; // bağlantı hatası model hazırlanırken kullanıcıya gösterilir
        }

        _modelListesiDolduruluyor = true;
        cmbModel.BeginUpdate();
        cmbModel.Items.Clear();
        foreach (string model in modeller.Order())
            cmbModel.Items.Add(model);
        if (!cmbModel.Items.Contains(_servis.Model))
            cmbModel.Items.Insert(0, _servis.Model); // seçili model yüklü değilse de görünsün (hata mesajı ona göre gelir)
        cmbModel.SelectedItem = _servis.Model;
        cmbModel.EndUpdate();
        _modelListesiDolduruluyor = false;
    }

    private async void cmbModel_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_modelListesiDolduruluyor || cmbModel.SelectedItem is not string secilen || secilen == _servis.Model)
            return;

        if (Gonderiliyor)
        {
            // Cevap beklenirken model değiştirilmez; seçim eski modele geri alınır.
            _modelListesiDolduruluyor = true;
            cmbModel.SelectedItem = _servis.Model;
            _modelListesiDolduruluyor = false;
            return;
        }

        _servis.Model = secilen;
        ServisBilgisiniYaz();
        _gorunum.NotYaz($"Model değiştirildi: {secilen}. Sohbet geçmişi korunuyor; yeni model önceki mesajları da görür.");
        await ModeliHazirlaAsync();
    }

    // ---------------------------------------------------------------
    // Bot rolü (sistem talimatı)
    // ---------------------------------------------------------------

    /// <summary>Listede kullanıcının kendi talimatını yazmasını sağlayan seçenek.</summary>
    private static readonly BotRolu OzelRol = new("Özel talimat…", "");
    private bool _rolKutusuGuncelleniyor;

    private void RolKutusunuDoldur()
    {
        _rolKutusuGuncelleniyor = true;
        cmbRol.Items.Clear();
        foreach (var rol in BotRolleri.Tumu)
            cmbRol.Items.Add(rol);
        cmbRol.Items.Add(OzelRol);
        _rolKutusuGuncelleniyor = false;
        RolKutusunuEsitle();
    }

    /// <summary>Kutudaki seçimi konuşmanın mevcut sistem talimatına göre ayarlar (ör. dosyadan açınca).</summary>
    private void RolKutusunuEsitle()
    {
        _rolKutusuGuncelleniyor = true;
        cmbRol.SelectedItem = (object?)BotRolleri.TalimattanBul(_servis.Konusma.SistemTalimati) ?? OzelRol;
        _rolKutusuGuncelleniyor = false;
        toolTip1.SetToolTip(cmbRol, _servis.Konusma.SistemTalimati);
    }

    private void cmbRol_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_rolKutusuGuncelleniyor || cmbRol.SelectedItem is not BotRolu secilen) return;

        if (ReferenceEquals(secilen, OzelRol))
            OzelTalimatYaz();
        else
            TalimatiUygula(secilen.Talimat);
    }

    /// <summary>Menüden veya rol listesinden açılır; mevcut talimat düzenlenebilir.</summary>
    private void mnuTalimat_Click(object? sender, EventArgs e)
    {
        if (!Gonderiliyor) OzelTalimatYaz();
    }

    private void OzelTalimatYaz()
    {
        using var form = new TalimatFormu(_servis.Konusma.SistemTalimati);
        if (form.ShowDialog(this) == DialogResult.OK)
            TalimatiUygula(form.Talimat);
        else
            RolKutusunuEsitle(); // vazgeçildi: önceki seçime dön
    }

    private void TalimatiUygula(string talimat)
    {
        if (talimat == _servis.Konusma.SistemTalimati)
        {
            RolKutusunuEsitle();
            return;
        }

        _servis.Konusma.SistemTalimati = talimat;
        RolKutusunuEsitle();
        string ad = BotRolleri.TalimattanBul(talimat)?.Ad ?? "Özel talimat";
        _gorunum.NotYaz($"Bot rolü değişti: {ad}. Yeni rol sonraki mesajlardan itibaren geçerli.");
        DurumYaz($"Bot rolü: {ad}");
        txtMesaj.Focus();
    }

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
        // Üst çubukta kısa durum (rol ve model kutularının yanına sığsın), ayrıntı durum çubuğunda.
        ModelDurumuYaz("● Model hazırlanıyor...", Color.DarkOrange);
        DurumYaz($"{_servis.Model} belleğe yükleniyor; ilk açılışta bu işlem bir dakikaya kadar sürebilir...");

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

    private async void btnYenidenDene_Click(object? sender, EventArgs e)
    {
        await ModelleriDoldurAsync();
        await ModeliHazirlaAsync();
    }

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

        if (metin.StartsWith('/'))
        {
            KomutuIsle(metin);
            return;
        }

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
    // Komutlar ve geçmişi temizleme
    // ---------------------------------------------------------------

    private const string KomutYardimi =
        "Komutlar:  /temizle → sohbet geçmişini siler (rol ve model korunur)   •   /yardim → bu listeyi gösterir\n" +
        "Kısayollar:  Enter gönder  •  Shift+Enter yeni satır  •  Esc iptal  •  Ctrl+N yeni sohbet  •  Ctrl+S kaydet  •  Ctrl+O aç  •  Ctrl+T talimat";

    /// <summary>"/" ile başlayan mesajlar modele gönderilmez, uygulama içinde işlenir.</summary>
    private void KomutuIsle(string metin)
    {
        string komut = metin.Split(' ', 2)[0].ToLowerInvariant();
        txtMesaj.Clear();
        switch (komut)
        {
            case "/temizle":
            case "/yeni":
                GecmisiTemizle();
                break;
            case "/yardim":
            case "/yardım":
                _gorunum.NotYaz(KomutYardimi);
                break;
            default:
                _gorunum.NotYaz($"Bilinmeyen komut: {komut}. Kullanılabilir komutlar için /yardim yazın.", hata: true);
                break;
        }
    }

    private void mnuYeniSohbet_Click(object? sender, EventArgs e)
    {
        if (Gonderiliyor) return;
        if (_servis.Konusma.Mesajlar.Count > 0 &&
            MessageBox.Show(this, "Sohbet geçmişi silinecek ve bot önceki mesajları unutacak.\nDevam edilsin mi?",
                "Yeni Sohbet", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            return;
        GecmisiTemizle();
    }

    /// <summary>Konuşma geçmişini siler; sistem talimatı (rol) ve model korunur.</summary>
    private void GecmisiTemizle()
    {
        int silinen = _servis.Konusma.Mesajlar.Count;
        _servis.Konusma.Temizle();
        _gorunum.Temizle();
        _gorunum.NotYaz($"Sohbet geçmişi temizlendi ({silinen} mesaj silindi). Bot önceki mesajları artık hatırlamıyor.");
        DurumYaz("Yeni sohbet başladı.");
        txtMesaj.Focus();
    }

    // ---------------------------------------------------------------
    // Sohbeti kaydetme / açma
    // ---------------------------------------------------------------

    private void mnuKaydet_Click(object? sender, EventArgs e)
    {
        if (_servis.Konusma.Mesajlar.Count == 0)
        {
            MessageBox.Show(this, "Kaydedilecek mesaj yok. Önce bot ile sohbet edin.", "Sohbeti Kaydet",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        dlgKaydet.FileName = $"sohbet_{DateTime.Now:yyyyMMdd_HHmm}";
        if (dlgKaydet.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            SohbetDosyasi.Kaydet(_servis.Konusma, _servis.Model, dlgKaydet.FileName);
            DurumYaz($"Sohbet kaydedildi: {Path.GetFileName(dlgKaydet.FileName)}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MessageBox.Show(this, "Sohbet kaydedilemedi:\n" + ex.Message, "Sohbeti Kaydet",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void mnuAc_Click(object? sender, EventArgs e)
    {
        if (Gonderiliyor) return;
        if (dlgAc.ShowDialog(this) != DialogResult.OK) return;

        SohbetDosyasi.Kayit kayit;
        try
        {
            kayit = SohbetDosyasi.Oku(dlgAc.FileName);
        }
        catch (Exception ex) when (ex is IOException or InvalidDataException or UnauthorizedAccessException)
        {
            // FileNotFoundException IOException'dan türer; InvalidDataException ise türemez, ayrıca yakalanır.
            MessageBox.Show(this, "Sohbet açılamadı:\n" + ex.Message, "Sohbet Aç",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SohbetDosyasi.KonusmayaAktar(kayit, _servis.Konusma);
        if (string.IsNullOrWhiteSpace(_servis.Konusma.SistemTalimati))
            _servis.Konusma.SistemTalimati = BotRolleri.GenelAsistan.Talimat;
        RolKutusunuEsitle();
        SohbetiYenidenCiz();
        _gorunum.NotYaz($"\"{Path.GetFileName(dlgAc.FileName)}\" açıldı ({kayit.Mesajlar.Count} mesaj). " +
                        "Sohbete kaldığın yerden devam edebilirsin; bot bu mesajları hatırlar.");
        DurumYaz($"Sohbet açıldı: {Path.GetFileName(dlgAc.FileName)}");
        KayittakiModeleGec(kayit.Model);
    }

    /// <summary>
    /// Sohbet hangi modelle kaydedildiyse, o model bu bilgisayarda yüklüyse ona geçilir.
    /// Yüklü değilse mevcut modelle devam edilir ve kullanıcı bilgilendirilir.
    /// </summary>
    private void KayittakiModeleGec(string? model)
    {
        if (string.IsNullOrWhiteSpace(model) || model == _servis.Model) return;

        if (cmbModel.Items.Contains(model))
            cmbModel.SelectedItem = model; // seçim değişince model değişir, not yazılır ve model hazırlanır
        else
            _gorunum.NotYaz($"Bu sohbet \"{model}\" modeliyle kaydedilmiş, ancak bu model bu bilgisayarda yüklü değil. " +
                            $"Sohbete {_servis.Model} ile devam ediliyor.");
    }

    /// <summary>Konuşmadaki tüm mesajları ekrana baştan yazar.</summary>
    private void SohbetiYenidenCiz()
    {
        _gorunum.Temizle();
        foreach (var mesaj in _servis.Konusma.Mesajlar)
            _gorunum.MesajYaz(mesaj);
    }

    private void mnuCikis_Click(object? sender, EventArgs e) => Close();

    // ---------------------------------------------------------------
    // Arayüz durumu
    // ---------------------------------------------------------------

    private void ArayuzuGuncelle()
    {
        bool gonderiliyor = Gonderiliyor;
        btnGonder.Enabled = !gonderiliyor;
        btnGonder.BackColor = gonderiliyor ? Color.Gray : Color.FromArgb(25, 118, 210);
        btnIptal.Enabled = gonderiliyor;
        cmbModel.Enabled = !gonderiliyor;   // cevap beklenirken model değiştirilmez
        cmbRol.Enabled = !gonderiliyor;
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
