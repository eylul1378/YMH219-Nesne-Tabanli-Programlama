using ImageClassifier.Core;

namespace ImageClassifier.App;

/// <summary>
/// Bir klasördeki tüm görüntüleri arka planda tahmin eden ve sonuçları listeleyen pencere.
/// </summary>
public partial class TopluTahminFormu : Form
{
    private readonly TopluTahminci _tahminci;
    private readonly IReadOnlyList<string> _kategoriler;
    private CancellationTokenSource? _iptal;
    private List<TopluSonucSatiri> _sonuclar = new();
    private string? _klasor;

    public TopluTahminFormu(Siniflandirici siniflandirici)
    {
        InitializeComponent();
        _tahminci = new TopluTahminci(siniflandirici);
        _kategoriler = siniflandirici.Kategoriler;
    }

    private bool Calisiyor => _iptal != null;

    private async void btnKlasorSec_Click(object? sender, EventArgs e)
    {
        using var dlg = new FolderBrowserDialog
        {
            Description = "Tahmin edilecek görüntülerin bulunduğu klasörü seçin",
            UseDescriptionForTitle = true
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        List<string> dosyalar;
        try
        {
            dosyalar = TopluTahminci.GorselleriBul(dlg.SelectedPath, chkAltKlasorler.Checked);
        }
        catch (Exception ex) when (ex is DirectoryNotFoundException or UnauthorizedAccessException or IOException)
        {
            MessageBox.Show(this, "Klasör okunamadı:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        if (dosyalar.Count == 0)
        {
            MessageBox.Show(this, "Seçilen klasörde görüntü dosyası (JPG, PNG, BMP) bulunamadı." +
                                  (chkAltKlasorler.Checked ? "" : "\nAlt klasörleri de taramayı deneyin."),
                "Görüntü Yok", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        _klasor = dlg.SelectedPath;
        await BaslatAsync(dosyalar);
    }

    private async Task BaslatAsync(List<string> dosyalar)
    {
        lvSonuclar.Items.Clear();
        _sonuclar = new List<TopluSonucSatiri>();
        prgIlerleme.Maximum = dosyalar.Count;
        prgIlerleme.Value = 0;
        lblKlasor.Text = $"{_klasor}  ({dosyalar.Count} görüntü)";

        _iptal = new CancellationTokenSource();
        ArayuzuGuncelle();

        // Progress<T> sonuçları arayüz iş parçacığına taşır; liste güvenle güncellenir.
        var ilerleme = new Progress<(int Islenen, int Toplam, TopluSonucSatiri Son)>(i =>
        {
            SatirEkle(i.Son);
            prgIlerleme.Value = i.Islenen;
            lblOzet.Text = $"İşleniyor: {i.Islenen} / {i.Toplam}  —  {Path.GetFileName(i.Son.DosyaYolu)}";
        });

        try
        {
            var token = _iptal.Token;
            _sonuclar = await Task.Run(() => _tahminci.Tahminle(dosyalar, ilerleme, token));
        }
        finally
        {
            bool iptalEdildi = _iptal.IsCancellationRequested;
            _iptal.Dispose();
            _iptal = null;
            ArayuzuGuncelle();
            OzetiYaz(dosyalar.Count, iptalEdildi);
        }
    }

    private void SatirEkle(TopluSonucSatiri satir)
    {
        string gorunen = _klasor != null ? Path.GetRelativePath(_klasor, satir.DosyaYolu) : satir.DosyaYolu;
        var oge = new ListViewItem(gorunen);

        if (satir.Sonuc != null)
        {
            oge.SubItems.Add(KategoriAdlari.Gosterim(satir.Sonuc.Kategori));
            oge.SubItems.Add($"%{satir.Sonuc.Guven * 100:0.0}");
            oge.SubItems.Add(satir.BeklenenKategori != null ? KategoriAdlari.Turkcesi(satir.BeklenenKategori) : "-");

            if (satir.Dogru == false)
            {
                oge.SubItems.Add("✗ Yanlış tahmin");
                oge.ForeColor = Color.Firebrick;
            }
            else if (satir.Sonuc.DusukGuven())
            {
                oge.SubItems.Add(satir.Dogru == true ? "✓ Doğru (düşük güven)" : "Düşük güven");
                oge.ForeColor = Color.DarkOrange;
            }
            else
            {
                oge.SubItems.Add(satir.Dogru == true ? "✓ Doğru" : "Tamam");
                oge.ForeColor = satir.Dogru == true ? Color.DarkGreen : SystemColors.WindowText;
            }
        }
        else
        {
            oge.SubItems.Add("-");
            oge.SubItems.Add("");
            oge.SubItems.Add(satir.BeklenenKategori != null ? KategoriAdlari.Turkcesi(satir.BeklenenKategori) : "-");
            oge.SubItems.Add("Hata: " + satir.Hata);
            oge.ForeColor = Color.Gray;
        }

        lvSonuclar.Items.Add(oge);
        oge.EnsureVisible();
    }

    private void OzetiYaz(int toplam, bool iptalEdildi)
    {
        int basarili = _sonuclar.Count(s => s.Basarili);
        int hatali = _sonuclar.Count - basarili;
        string dagilim = string.Join(",  ", TopluTahminci.KategoriDagilimi(_sonuclar)
            .Select(k => $"{KategoriAdlari.Turkcesi(k.Key)}: {k.Value}"));
        double? dogruluk = TopluTahminci.Dogruluk(_sonuclar);

        lblOzet.Text =
            (iptalEdildi ? $"İptal edildi. {_sonuclar.Count} / {toplam} görüntü işlendi.  " : $"Tamamlandı: {toplam} görüntü.  ") +
            $"Başarılı: {basarili},  Hatalı/okunamayan: {hatali}" +
            (dogruluk.HasValue ? $",  Doğruluk (klasör adına göre): %{dogruluk.Value * 100:0.0}" : "") +
            $"\nKategori dağılımı:  {dagilim}";
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (_sonuclar.Count == 0) return;

        using var dlg = new SaveFileDialog
        {
            Title = "Tahmin Sonuçlarını Kaydet",
            Filter = "CSV - Excel ile açılır (*.csv)|*.csv|Metin raporu (*.txt)|*.txt",
            FileName = $"tahmin_sonuclari_{DateTime.Now:yyyyMMdd_HHmmss}"
        };
        if (dlg.ShowDialog(this) != DialogResult.OK) return;

        try
        {
            SonucKaydedici.Kaydet(_sonuclar, _kategoriler, dlg.FileName, _klasor);
            MessageBox.Show(this, $"{_sonuclar.Count} sonuç kaydedildi:\n{dlg.FileName}", "Kaydedildi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException)
        {
            MessageBox.Show(this, "Sonuçlar kaydedilemedi:\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnIptal_Click(object? sender, EventArgs e)
    {
        _iptal?.Cancel();
        btnIptal.Enabled = false;
    }

    private void ArayuzuGuncelle()
    {
        btnKlasorSec.Enabled = !Calisiyor;
        chkAltKlasorler.Enabled = !Calisiyor;
        btnIptal.Enabled = Calisiyor;
        btnKaydet.Enabled = !Calisiyor && _sonuclar.Count > 0;
        btnKlasorSec.BackColor = btnKlasorSec.Enabled ? Color.FromArgb(25, 118, 210) : Color.Gray;
        UseWaitCursor = Calisiyor;
    }

    private void TopluTahminFormu_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (!Calisiyor) return;
        // İşlem sürerken kapatılırsa önce iptal edilir; işlem bitince pencere kapanır.
        e.Cancel = true;
        _iptal!.Cancel();
        lblOzet.Text = "İptal ediliyor, pencere birazdan kapanacak...";
        FormClosing -= TopluTahminFormu_FormClosing;
        _ = KapanmayiBekleAsync();
    }

    private async Task KapanmayiBekleAsync()
    {
        while (Calisiyor) await Task.Delay(100);
        Close();
    }
}
