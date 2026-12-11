using System.Text;
using Translator.Core;

namespace Translator.App;

public partial class AnaForm : Form
{
    private readonly ICeviriServisi _servis;
    private CancellationTokenSource? _iptal;

    public AnaForm() : this(new CeviriServisi()) { }

    /// <summary>Form, çeviri servisini dışarıdan alır; böylece başka bir servisle de çalışabilir.</summary>
    public AnaForm(ICeviriServisi servis)
    {
        InitializeComponent();
        _servis = servis;
    }

    private bool CeviriSuruyor => _iptal != null;

    private void AnaForm_Load(object? sender, EventArgs e)
    {
        cmbKaynak.Items.AddRange(Diller.KaynakDiller.ToArray<object>());
        cmbHedef.Items.AddRange(Diller.Tumu.ToArray<object>());
        cmbKaynak.SelectedItem = Diller.Otomatik;
        cmbHedef.SelectedItem = Diller.Ingilizce;

        lblServis.Text = "Servis: " + _servis.Ad;
        SayaciGuncelle();
        ArayuzuGuncelle();
        // Form henüz gösterilmediği için Focus() işe yaramaz; açılışta imlecin metin kutusunda olması için ActiveControl kullanılır.
        ActiveControl = txtKaynak;
    }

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

    private void btnTemizle_Click(object? sender, EventArgs e)
    {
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

    private void AnaForm_FormClosing(object? sender, FormClosingEventArgs e) => _iptal?.Cancel();
}
