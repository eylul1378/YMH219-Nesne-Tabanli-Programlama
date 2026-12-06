using ImageClassifier.Core;

namespace ImageClassifier.App;

public partial class AnaForm : Form
{
    /// <summary>Bu değerin altındaki güven skorlarında kullanıcı uyarılır.</summary>
    private const float DusukGuvenEsigi = 0.6f;

    private Siniflandirici? _siniflandirici;
    private bool _mesgul;

    public AnaForm()
    {
        InitializeComponent();
    }

    private static string VarsayilanModelYolu() =>
        Path.Combine(AppContext.BaseDirectory, "Model", "CicekModeli.zip");

    // ---------------------------------------------------------------
    // Model yükleme
    // ---------------------------------------------------------------

    private async void AnaForm_Load(object? sender, EventArgs e)
    {
        await ModelYukleAsync(VarsayilanModelYolu());
    }

    /// <summary>
    /// Modeli arka planda yükler (TensorFlow ilk açılışta birkaç saniye sürebilir; arayüz donmaz).
    /// </summary>
    private async Task ModelYukleAsync(string modelYolu)
    {
        MesgulYap(true, "Model yükleniyor...");
        lblModel.Text = "Model yükleniyor...";
        lblModel.ForeColor = Color.DimGray;

        try
        {
            var yeni = await Task.Run(() => new Siniflandirici(modelYolu));
            _siniflandirici?.Dispose();
            _siniflandirici = yeni;

            lblModel.Text = $"Model: {Path.GetFileName(modelYolu)}  |  {yeni.Kategoriler.Count} kategori: " +
                            string.Join(", ", yeni.Kategoriler.Select(KategoriAdlari.Turkcesi));
            lblModel.ForeColor = Color.DarkGreen;
            DurumYaz("Model hazır. Bir görüntü seçin.");
        }
        catch (ModelYuklemeHatasi ex)
        {
            lblModel.Text = _siniflandirici == null ? "Model yüklenemedi!" : lblModel.Text;
            lblModel.ForeColor = _siniflandirici == null ? Color.Firebrick : lblModel.ForeColor;
            DurumYaz("Model yüklenemedi.");
            MessageBox.Show(this, ex.Message + (_siniflandirici != null ? "\n\nÖnceki model kullanılmaya devam ediliyor." : ""),
                "Model Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            MesgulYap(false);
        }
    }

    private async void btnModelSec_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "ML.NET Model Dosyası Seç",
            Filter = "ML.NET Modeli (*.zip)|*.zip|Tüm Dosyalar (*.*)|*.*",
            InitialDirectory = Path.GetDirectoryName(VarsayilanModelYolu())
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await ModelYukleAsync(dlg.FileName);
    }

    private void btnTopluTahmin_Click(object? sender, EventArgs e)
    {
        if (_siniflandirici == null) return;
        using var form = new TopluTahminFormu(_siniflandirici);
        form.ShowDialog(this);
    }

    // ---------------------------------------------------------------
    // Görüntü seçme ve tahmin
    // ---------------------------------------------------------------

    private async void btnGorselSec_Click(object? sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title = "Sınıflandırılacak Görüntüyü Seç",
            Filter = "Görüntü Dosyaları (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tüm Dosyalar (*.*)|*.*"
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
            await TahminEtAsync(dlg.FileName);
    }

    /// <summary>
    /// Görüntüyü doğrular, PictureBox'ta gösterir, modelden tahmin alır ve sonucu arayüze yazar.
    /// </summary>
    private async Task TahminEtAsync(string dosyaYolu)
    {
        if (_mesgul) return;
        if (_siniflandirici == null)
        {
            MessageBox.Show(this, "Önce geçerli bir model yükleyin (Model Değiştir...).", "Model Yok",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            // 1) Dosya kontrolü (bulunamayan, desteklenmeyen, boş, bozuk dosya)
            byte[] veri = GoruntuDogrulayici.DogrulaVeOku(dosyaYolu);

            // 2) Görüntüyü göster
            GorseliGoster(veri);
            SonucuTemizle();
            lblDosya.Text = $"Dosya: {Path.GetFileName(dosyaYolu)}";

            // 3) Tahmin (arka planda)
            MesgulYap(true, "Tahmin yapılıyor...");
            var siniflandirici = _siniflandirici;
            TahminSonucu sonuc = await Task.Run(() => siniflandirici.Tahmin(veri, dosyaYolu));

            SonucuGoster(sonuc);
            DurumYaz($"Tahmin: {KategoriAdlari.Turkcesi(sonuc.Kategori)} (%{sonuc.Guven * 100:0.0})  —  {Path.GetFileName(dosyaYolu)}");
        }
        catch (GecersizGoruntuHatasi ex)
        {
            SonucuTemizle();
            DurumYaz("Görüntü işlenemedi.");
            MessageBox.Show(this, ex.Message, "Geçersiz Görüntü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        finally
        {
            MesgulYap(false);
        }
    }

    private void GorseliGoster(byte[] veri)
    {
        Image yeni;
        try
        {
            // Akıştan okunan görüntü kopyalanır; böylece akış kapatılabilir ve dosya kilitlenmez.
            using var akis = new MemoryStream(veri);
            using var gecici = Image.FromStream(akis);
            yeni = new Bitmap(gecici);
        }
        catch (ArgumentException ex)
        {
            throw new GecersizGoruntuHatasi("Görüntü açılamadı; dosya bozuk olabilir.", ex);
        }

        var eski = pbGorsel.Image;
        pbGorsel.Image = yeni;
        eski?.Dispose();
        lblIpucu.Visible = false;
    }

    private void SonucuGoster(TahminSonucu sonuc)
    {
        lblKategori.Text = KategoriAdlari.Gosterim(sonuc.Kategori);
        int yuzde = (int)Math.Round(sonuc.Guven * 100);
        prgGuven.Value = Math.Clamp(yuzde, 0, 100);
        lblGuven.Text = $"%{sonuc.Guven * 100:0.0}";

        bool dusuk = sonuc.DusukGuven(DusukGuvenEsigi);
        lblKategori.ForeColor = dusuk ? Color.FromArgb(200, 100, 0) : Color.FromArgb(46, 125, 50);
        lblUyari.Text = dusuk
            ? $"⚠ Güven düşük (%{DusukGuvenEsigi * 100:0} altında). Görüntü modelin tanıdığı kategorilerden " +
              "birine ait olmayabilir veya birden fazla kategoriye benziyor olabilir."
            : "";

        // Tüm kategoriler, olasılığa göre büyükten küçüğe
        lvSkorlar.BeginUpdate();
        lvSkorlar.Items.Clear();
        foreach (var skor in sonuc.TumSkorlar)
        {
            var satir = new ListViewItem(KategoriAdlari.Gosterim(skor.Kategori));
            satir.SubItems.Add($"%{skor.Olasilik * 100:0.0}");
            if (skor.Kategori == sonuc.Kategori)
                satir.Font = new Font(lvSkorlar.Font, FontStyle.Bold);
            lvSkorlar.Items.Add(satir);
        }
        lvSkorlar.EndUpdate();
    }

    private void SonucuTemizle()
    {
        lblKategori.Text = "—";
        lblKategori.ForeColor = Color.FromArgb(46, 125, 50);
        prgGuven.Value = 0;
        lblGuven.Text = "";
        lblUyari.Text = "";
        lvSkorlar.Items.Clear();
    }

    // ---------------------------------------------------------------
    // Sürükle-bırak
    // ---------------------------------------------------------------

    private void AnaForm_DragEnter(object? sender, DragEventArgs e)
    {
        bool dosya = e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
        e.Effect = dosya && !_mesgul && _siniflandirici != null ? DragDropEffects.Copy : DragDropEffects.None;
    }

    private async void AnaForm_DragDrop(object? sender, DragEventArgs e)
    {
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } dosyalar)
            await TahminEtAsync(dosyalar[0]);
    }

    // ---------------------------------------------------------------

    private void MesgulYap(bool mesgul, string? mesaj = null)
    {
        _mesgul = mesgul;
        btnGorselSec.Enabled = !mesgul && _siniflandirici != null;
        // Düz (Flat) butonlarda pasif durum rengi otomatik soluklaşmaz; kullanıcı fark etsin diye griye çekilir.
        btnGorselSec.BackColor = btnGorselSec.Enabled ? Color.FromArgb(46, 125, 50) : Color.Gray;
        btnTopluTahmin.Enabled = btnGorselSec.Enabled;
        btnModelSec.Enabled = !mesgul;
        UseWaitCursor = mesgul;
        if (mesaj != null) DurumYaz(mesaj);
    }

    private void DurumYaz(string mesaj) => lblDurum.Text = mesaj;

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        _siniflandirici?.Dispose();
        pbGorsel.Image?.Dispose();
    }
}
