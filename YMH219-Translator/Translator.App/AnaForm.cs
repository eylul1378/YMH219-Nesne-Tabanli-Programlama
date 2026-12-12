using System.Text;
using Translator.Core;

namespace Translator.App;

public partial class AnaForm : Form
{
    private readonly ICeviriServisi _servis;
    private readonly CeviriGecmisi _gecmis = new();
    private readonly string _gecmisDosyasi = CeviriGecmisi.VarsayilanDosya();
    private readonly SesliOkuyucu _okuyucu = new();
    private readonly BaslangicSecenekleri? _baslangic;
    private CeviriSonucu? _sonSonuc;
    private CancellationTokenSource? _iptal;

    public AnaForm() : this(new CeviriServisi()) { }

    /// <summary>Form, çeviri servisini dışarıdan alır; böylece başka bir servisle de çalışabilir.</summary>
    public AnaForm(ICeviriServisi servis, BaslangicSecenekleri? baslangic = null)
    {
        InitializeComponent();
        _servis = servis;
        _baslangic = baslangic;
        Shown += AnaForm_Shown;
    }

    /// <summary>Komut satırından metin verildiyse, form göründükten sonra çeviriyi kendisi başlatır.</summary>
    private async void AnaForm_Shown(object? sender, EventArgs e)
    {
        if (_baslangic?.Metin == null) return;
        if (_baslangic.Kaynak != null) cmbKaynak.SelectedItem = _baslangic.Kaynak;
        if (_baslangic.Hedef != null) cmbHedef.SelectedItem = _baslangic.Hedef;
        txtKaynak.Text = _baslangic.Metin;
        await CevirAsync();
    }

    private bool CeviriSuruyor => _iptal != null;

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        cmbKaynak.Items.AddRange(Diller.KaynakDiller.ToArray<object>());
        cmbHedef.Items.AddRange(Diller.Tumu.ToArray<object>());
        cmbKaynak.SelectedItem = Diller.Otomatik;
        cmbHedef.SelectedItem = Diller.Ingilizce;

        HizliSecimMenusunuOlustur();
        // Okuma bitince buton eski hâline döner (olay arka plandan gelebilir; form kapanıyorsa dokunulmaz).
        _okuyucu.Bitti += (_, _) =>
        {
            if (IsDisposed || !IsHandleCreated) return;
            BeginInvoke(() =>
            {
                if (btnSesliOku.IsDisposed) return;
                btnSesliOku.Text = "🔊 Sesli Oku";
                if (lblDurum.Text?.StartsWith("Sesli okunuyor") == true) DurumYaz("Sesli okuma bitti.");
            });
        };
        lblServis.Text = "Servis: " + _servis.Ad;
        _gecmis.Degisti += (_, _) => GecmisListesiniYenile();
        GecmisiYukle();
        GecmisListesiniYenile();
        SayaciGuncelle();
        ArayuzuGuncelle();
        // Form henüz gösterilmediği için Focus() işe yaramaz; açılışta imlecin metin kutusunda olması için ActiveControl kullanılır.
        ActiveControl = txtKaynak;
    }

    /// <summary>
    /// "Hızlı Dil Seçimi" menüsünü hazır dil çiftlerinden oluşturur (Ctrl+1, Ctrl+2, ...).
    /// Menü elemanları koddan üretildiği için yeni bir çift eklemek için yalnızca listeye eklemek yeterlidir.
    /// </summary>
    private void HizliSecimMenusunuOlustur()
    {
        int sira = 1;
        foreach (var (kaynak, hedef) in Diller.HazirCiftler)
        {
            var oge = new ToolStripMenuItem($"{kaynak.Ad}  →  {hedef.Ad}");
            if (sira <= 9)
                oge.ShortcutKeys = Keys.Control | (Keys.D0 + sira);
            oge.Click += (_, _) => DilCiftiniSec(kaynak, hedef);
            mnuHizliSecim.DropDownItems.Add(oge);
            sira++;
        }
    }

    private void DilCiftiniSec(Dil kaynak, Dil hedef)
    {
        if (CeviriSuruyor) return;
        cmbKaynak.SelectedItem = Diller.Bul(kaynak.Kod);
        cmbHedef.SelectedItem = Diller.Bul(hedef.Kod);
        DurumYaz($"Dil çifti seçildi: {kaynak.Ad} → {hedef.Ad}");
        txtKaynak.Focus();
    }

    private void mnuCikis_Click(object? sender, EventArgs e) => Close();

    // ---------------------------------------------------------------
    // Çeviri
    // ---------------------------------------------------------------

    private async void btnCevir_Click(object? sender, EventArgs e) => await CevirAsync();

    /// <summary>
    /// Çeviriyi asenkron başlatır. await sırasında arayüz iş parçacığı serbest kaldığı için form donmaz;
    /// kullanıcı bu sırada "İptal" butonuna basabilir.
    /// </summary>
    private async Task CevirAsync()
    {
        if (CeviriSuruyor) return;
        if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

        _iptal = new CancellationTokenSource();
        ArayuzuGuncelle();
        DurumYaz($"Çevriliyor: {(kaynak.OtomatikAlgila ? "otomatik" : kaynak.Ad)} → {hedef.Ad} ...");
        lblBilgi.Text = "";

        CeviriHatasi? hata = null;
        try
        {
            CeviriSonucu sonuc = await _servis.CevirAsync(txtKaynak.Text, kaynak, hedef, _iptal.Token);
            SonucuGoster(sonuc);
            _gecmis.Ekle(sonuc);
            GecmisiOtomatikKaydet();
        }
        catch (OperationCanceledException)
        {
            DurumYaz("Çeviri iptal edildi.");
        }
        catch (CeviriHatasi ex)
        {
            hata = ex;
        }
        finally
        {
            _iptal.Dispose();
            _iptal = null;
            ArayuzuGuncelle();
        }

        // Mesaj, arayüz normale döndükten sonra gösterilir (pencere açıkken butonlar gri kalmasın).
        if (hata != null)
            HatayiGoster(hata);
    }

    private void SonucuGoster(CeviriSonucu sonuc)
    {
        _okuyucu.Durdur();
        _sonSonuc = sonuc;
        txtSonuc.Text = sonuc.CevrilmisMetin;

        var bilgi = new StringBuilder();
        if (sonuc.Kaynak.OtomatikAlgila)
            bilgi.Append(sonuc.AlgilananDil != null ? $"Algılanan dil: {sonuc.AlgilananDil.Ad}" : "Kaynak dil algılanamadı");
        if (sonuc.Eslesme.HasValue)
            bilgi.Append(bilgi.Length > 0 ? "   •   " : "").Append($"Eşleşme: %{sonuc.Eslesme.Value * 100:0}");
        lblBilgi.Text = bilgi.ToString();

        DurumYaz($"Çevrildi: {sonuc.EtkinKaynak.Ad} → {sonuc.Hedef.Ad}  ({sonuc.Zaman:HH:mm:ss})");
    }

    /// <summary>Hata türüne göre uygun başlık ve ikonla mesaj gösterir; uygulama kapanmaz.</summary>
    private void HatayiGoster(CeviriHatasi ex)
    {
        (string baslik, MessageBoxIcon ikon) = ex.Tur switch
        {
            CeviriHataTuru.Girdi => ("Eksik veya Hatalı Bilgi", MessageBoxIcon.Information),
            CeviriHataTuru.Baglanti => ("İnternet Bağlantısı Yok", MessageBoxIcon.Error),
            CeviriHataTuru.ZamanAsimi => ("Zaman Aşımı", MessageBoxIcon.Warning),
            CeviriHataTuru.Kota => ("Çeviri Sınırı", MessageBoxIcon.Warning),
            _ => ("Çeviri Servisi Hatası", MessageBoxIcon.Error)
        };

        DurumYaz($"Çeviri yapılamadı: {baslik}");
        MessageBox.Show(this, ex.Message, baslik, MessageBoxButtons.OK, ikon);

        if (ex.Tur == CeviriHataTuru.Girdi)
            txtKaynak.Focus();
    }

    private void btnIptal_Click(object? sender, EventArgs e) => _iptal?.Cancel();

    // ---------------------------------------------------------------
    // Çeviri geçmişi
    // ---------------------------------------------------------------

    /// <summary>Açılışta, önceki oturumlardan kalan geçmişi JSON dosyasından yükler.</summary>
    private void GecmisiYukle()
    {
        try
        {
            if (_gecmis.JsonYukle(_gecmisDosyasi))
                DurumYaz($"Önceki çeviri geçmişi yüklendi ({_gecmis.Kayitlar.Count} kayıt).");
        }
        catch (InvalidDataException ex)
        {
            MessageBox.Show(this, ex.Message + "\n\nYeni, boş bir geçmişle devam ediliyor.", "Geçmiş Okunamadı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumYaz("Çeviri geçmişi okunamadı: " + ex.Message);
        }
    }

    /// <summary>Her çeviriden sonra geçmiş dosyaya yazılır; yazılamazsa çeviri yine de gösterilir.</summary>
    private void GecmisiOtomatikKaydet()
    {
        try
        {
            _gecmis.JsonKaydet(_gecmisDosyasi);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            DurumYaz("Uyarı: çeviri geçmişi dosyaya yazılamadı (" + ex.Message + ")");
        }
    }

    private void GecmisListesiniYenile()
    {
        lstGecmis.BeginUpdate();
        lstGecmis.Items.Clear();
        foreach (var kayit in _gecmis.Kayitlar)
            lstGecmis.Items.Add(kayit);
        lstGecmis.EndUpdate();
        grpGecmis.Text = $"Çeviri Geçmişi ({_gecmis.Kayitlar.Count})  —  bir kayda çift tıklayınca çeviri geri yüklenir";
        btnGecmisKaydet.Enabled = btnGecmisTemizle.Enabled = _gecmis.Kayitlar.Count > 0;
    }

    /// <summary>Geçmişteki bir çeviriyi (diller dahil) ekrana geri getirir.</summary>
    private void lstGecmis_DoubleClick(object? sender, EventArgs e)
    {
        if (CeviriSuruyor || lstGecmis.SelectedItem is not CeviriSonucu kayit) return;

        cmbKaynak.SelectedItem = Diller.Bul(kayit.Kaynak.Kod) ?? Diller.Otomatik;
        cmbHedef.SelectedItem = Diller.Bul(kayit.Hedef.Kod) ?? Diller.Ingilizce;
        txtKaynak.Text = kayit.KaynakMetin;
        SonucuGoster(kayit);
        DurumYaz($"Geçmişten yüklendi: {kayit.Zaman:dd.MM.yyyy HH:mm}");
    }

    /// <summary>Klavyeyle de geri yüklenebilsin: listede Enter.</summary>
    private void lstGecmis_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true;
        lstGecmis_DoubleClick(sender, e);
    }

    private void btnGecmisKaydet_Click(object? sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Title = "Çeviri Geçmişini Kaydet",
            Filter = "Metin dosyası (*.txt)|*.txt|CSV - Excel ile açılır (*.csv)|*.csv",
            FileName = $"ceviri_gecmisi_{DateTime.Now:yyyyMMdd_HHmm}"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            _gecmis.DisaAktar(dlg.FileName);
            DurumYaz($"Geçmiş kaydedildi: {dlg.FileName}");
            MessageBox.Show(this, $"{_gecmis.Kayitlar.Count} çeviri kaydedildi.", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MessageBox.Show(this, "Geçmiş kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnGecmisTemizle_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(this, "Tüm çeviri geçmişi silinsin mi?", "Geçmişi Temizle",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _gecmis.Temizle();
        GecmisiOtomatikKaydet();
        DurumYaz("Çeviri geçmişi temizlendi.");
    }

    // ---------------------------------------------------------------
    // Diğer butonlar ve kısayollar
    // ---------------------------------------------------------------

    /// <summary>Kaynak ve hedef dili yer değiştirir; varsa çeviri sonucu yeni kaynak metin olur.</summary>
    private void btnDegistir_Click(object? sender, EventArgs e)
    {
        if (cmbKaynak.SelectedItem is not Dil kaynak || cmbHedef.SelectedItem is not Dil hedef) return;

        if (kaynak.OtomatikAlgila)
        {
            MessageBox.Show(this, "\"Dili otomatik algıla\" seçiliyken diller yer değiştiremez. Önce kaynak dili seçin.",
                "Dilleri Değiştir", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        cmbKaynak.SelectedItem = hedef;
        cmbHedef.SelectedItem = kaynak;

        if (txtSonuc.TextLength > 0)
        {
            txtKaynak.Text = txtSonuc.Text;
            txtSonuc.Clear();
            lblBilgi.Text = "";
        }
        DurumYaz($"Diller değiştirildi: {hedef.Ad} → {kaynak.Ad}");
    }

    private void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (txtSonuc.TextLength == 0) return;
        try
        {
            Clipboard.SetText(txtSonuc.Text);
            DurumYaz("Çeviri panoya kopyalandı.");
        }
        catch (System.Runtime.InteropServices.ExternalException)
        {
            DurumYaz("Pano şu an kullanılamıyor, tekrar deneyin.");
        }
    }

    /// <summary>Çevrilen metni hedef dilin sesiyle okur; okurken tekrar basılırsa durdurur.</summary>
    private async void btnSesliOku_Click(object? sender, EventArgs e)
    {
        if (_okuyucu.Okuyor)
        {
            _okuyucu.Durdur();
            DurumYaz("Sesli okuma durduruldu.");
            return;
        }

        if (_sonSonuc == null || txtSonuc.TextLength == 0)
        {
            MessageBox.Show(this, "Okunacak çeviri yok. Önce bir metin çevirin.", "Sesli Okuma",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        btnSesliOku.Enabled = false;
        try
        {
            await _okuyucu.OkuAsync(_sonSonuc.CevrilmisMetin, _sonSonuc.Hedef);
            btnSesliOku.Text = "■ Durdur";
            DurumYaz($"Sesli okunuyor ({_sonSonuc.Hedef.Ad})...");
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Runtime.InteropServices.COMException)
        {
            MessageBox.Show(this, ex.Message, "Sesli Okuma", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        finally
        {
            btnSesliOku.Enabled = true;
            // Buton geçici olarak pasif olunca odak sonraki butona kayar; durdurmak için tekrar basılabilsin.
            btnSesliOku.Focus();
        }
    }

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
        _okuyucu.Durdur();
        _sonSonuc = null;
        txtKaynak.Clear();
        txtSonuc.Clear();
        lblBilgi.Text = "";
        DurumYaz("Hazır");
        txtKaynak.Focus();
    }

    private async void AnaForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.Control && e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await CevirAsync();
        }
        else if (e.KeyCode == Keys.Escape && CeviriSuruyor)
        {
            _iptal?.Cancel();
        }
    }

    private void txtKaynak_TextChanged(object? sender, EventArgs e) => SayaciGuncelle();

    /// <summary>Servis bayt sınırı koyduğu için (Türkçe karakter = 2 bayt) sayaç bayt cinsinden gösterilir.</summary>
    private void SayaciGuncelle()
    {
        int bayt = Encoding.UTF8.GetByteCount(txtKaynak.Text.Trim());
        lblSayac.Text = $"{txtKaynak.TextLength} karakter  •  {bayt} / {_servis.EnFazlaBayt} bayt";
        lblSayac.ForeColor = bayt > _servis.EnFazlaBayt ? Color.Firebrick : Color.DimGray;
    }

    private void ArayuzuGuncelle()
    {
        bool suruyor = CeviriSuruyor;
        btnCevir.Enabled = !suruyor;
        btnCevir.BackColor = suruyor ? Color.Gray : Color.FromArgb(25, 118, 210);
        btnIptal.Enabled = suruyor;
        cmbKaynak.Enabled = cmbHedef.Enabled = btnDegistir.Enabled = !suruyor;
        txtKaynak.ReadOnly = suruyor;
        prgIstek.Visible = suruyor;
    }

    private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _iptal?.Cancel();
        _okuyucu.Dispose();
    }
}
