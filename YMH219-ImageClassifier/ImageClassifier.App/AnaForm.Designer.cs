namespace ImageClassifier.App;

partial class AnaForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        pnlUst = new FlowLayoutPanel();
        btnGorselSec = new Button();
        btnModelSec = new Button();
        btnTopluTahmin = new Button();
        lblModel = new Label();
        tblAna = new TableLayoutPanel();
        pnlGorsel = new Panel();
        pbGorsel = new PictureBox();
        lblIpucu = new Label();
        grpSonuc = new GroupBox();
        lvSkorlar = new ListView();
        colKategori = new ColumnHeader();
        colOlasilik = new ColumnHeader();
        lblSkorlarBaslik = new Label();
        lblDosya = new Label();
        lblUyari = new Label();
        lblGuven = new Label();
        prgGuven = new ProgressBar();
        lblGuvenBaslik = new Label();
        lblKategori = new Label();
        lblKategoriBaslik = new Label();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        pnlUst.SuspendLayout();
        tblAna.SuspendLayout();
        pnlGorsel.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)pbGorsel).BeginInit();
        grpSonuc.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(btnGorselSec);
        pnlUst.Controls.Add(btnTopluTahmin);
        pnlUst.Controls.Add(btnModelSec);
        pnlUst.Controls.Add(lblModel);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(8, 8, 8, 0);
        pnlUst.Size = new Size(1000, 50);
        pnlUst.TabIndex = 0;
        pnlUst.WrapContents = false;
        //
        // btnGorselSec
        //
        btnGorselSec.BackColor = Color.FromArgb(46, 125, 50);
        btnGorselSec.Enabled = false;
        btnGorselSec.FlatStyle = FlatStyle.Flat;
        btnGorselSec.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnGorselSec.ForeColor = Color.White;
        btnGorselSec.Name = "btnGorselSec";
        btnGorselSec.Size = new Size(170, 34);
        btnGorselSec.TabIndex = 0;
        btnGorselSec.Text = "🖼  Görüntü &Seç...";
        btnGorselSec.UseVisualStyleBackColor = false;
        btnGorselSec.Click += btnGorselSec_Click;
        //
        // btnModelSec
        //
        btnModelSec.Name = "btnModelSec";
        btnModelSec.Size = new Size(140, 34);
        btnModelSec.TabIndex = 1;
        btnModelSec.Text = "&Model Değiştir...";
        btnModelSec.UseVisualStyleBackColor = true;
        btnModelSec.Click += btnModelSec_Click;
        //
        // btnTopluTahmin
        //
        btnTopluTahmin.Enabled = false;
        btnTopluTahmin.Name = "btnTopluTahmin";
        btnTopluTahmin.Size = new Size(170, 34);
        btnTopluTahmin.TabIndex = 1;
        btnTopluTahmin.Text = "📁  &Toplu Tahmin (Klasör)...";
        btnTopluTahmin.UseVisualStyleBackColor = true;
        btnTopluTahmin.Click += btnTopluTahmin_Click;
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.ForeColor = Color.DimGray;
        lblModel.Margin = new Padding(12, 11, 3, 0);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model yükleniyor...";
        //
        // tblAna
        //
        tblAna.ColumnCount = 2;
        tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        tblAna.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        tblAna.Controls.Add(pnlGorsel, 0, 0);
        tblAna.Controls.Add(grpSonuc, 1, 0);
        tblAna.Dock = DockStyle.Fill;
        tblAna.Name = "tblAna";
        tblAna.Padding = new Padding(6);
        tblAna.RowCount = 1;
        tblAna.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblAna.TabIndex = 1;
        //
        // pnlGorsel
        //
        pnlGorsel.BackColor = Color.FromArgb(40, 40, 40);
        pnlGorsel.Controls.Add(pbGorsel);
        pnlGorsel.Controls.Add(lblIpucu);
        pnlGorsel.Dock = DockStyle.Fill;
        pnlGorsel.Name = "pnlGorsel";
        pnlGorsel.Padding = new Padding(4);
        //
        // pbGorsel
        //
        pbGorsel.Dock = DockStyle.Fill;
        pbGorsel.Name = "pbGorsel";
        pbGorsel.SizeMode = PictureBoxSizeMode.Zoom;
        pbGorsel.TabStop = false;
        //
        // lblIpucu
        //
        lblIpucu.Dock = DockStyle.Bottom;
        lblIpucu.ForeColor = Color.Silver;
        lblIpucu.Name = "lblIpucu";
        lblIpucu.Size = new Size(600, 24);
        lblIpucu.Text = "Görüntü seçin veya bir resim dosyasını bu alana sürükleyip bırakın (JPG, PNG, BMP)";
        lblIpucu.TextAlign = ContentAlignment.MiddleCenter;
        //
        // grpSonuc
        //
        grpSonuc.Controls.Add(lvSkorlar);
        grpSonuc.Controls.Add(lblSkorlarBaslik);
        grpSonuc.Controls.Add(lblDosya);
        grpSonuc.Controls.Add(lblUyari);
        grpSonuc.Controls.Add(lblGuven);
        grpSonuc.Controls.Add(prgGuven);
        grpSonuc.Controls.Add(lblGuvenBaslik);
        grpSonuc.Controls.Add(lblKategori);
        grpSonuc.Controls.Add(lblKategoriBaslik);
        grpSonuc.Dock = DockStyle.Fill;
        grpSonuc.Font = new Font("Segoe UI", 9F);
        grpSonuc.Name = "grpSonuc";
        grpSonuc.Padding = new Padding(12);
        grpSonuc.TabIndex = 0;
        grpSonuc.TabStop = false;
        grpSonuc.Text = "Tahmin Sonucu";
        //
        // lblKategoriBaslik
        //
        lblKategoriBaslik.Dock = DockStyle.Top;
        lblKategoriBaslik.ForeColor = Color.DimGray;
        lblKategoriBaslik.Name = "lblKategoriBaslik";
        lblKategoriBaslik.Size = new Size(340, 24);
        lblKategoriBaslik.Text = "Tahmin edilen kategori:";
        lblKategoriBaslik.TextAlign = ContentAlignment.BottomLeft;
        //
        // lblKategori
        //
        lblKategori.Dock = DockStyle.Top;
        lblKategori.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblKategori.ForeColor = Color.FromArgb(46, 125, 50);
        lblKategori.Name = "lblKategori";
        lblKategori.Size = new Size(340, 56);
        lblKategori.Text = "—";
        lblKategori.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblGuvenBaslik
        //
        lblGuvenBaslik.Dock = DockStyle.Top;
        lblGuvenBaslik.ForeColor = Color.DimGray;
        lblGuvenBaslik.Name = "lblGuvenBaslik";
        lblGuvenBaslik.Size = new Size(340, 28);
        lblGuvenBaslik.Text = "Güven skoru (olasılık):";
        lblGuvenBaslik.TextAlign = ContentAlignment.BottomLeft;
        //
        // prgGuven
        //
        prgGuven.Dock = DockStyle.Top;
        prgGuven.Name = "prgGuven";
        prgGuven.Size = new Size(340, 22);
        //
        // lblGuven
        //
        lblGuven.Dock = DockStyle.Top;
        lblGuven.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblGuven.Name = "lblGuven";
        lblGuven.Size = new Size(340, 34);
        lblGuven.Text = "";
        lblGuven.TextAlign = ContentAlignment.MiddleLeft;
        //
        // lblUyari
        //
        lblUyari.Dock = DockStyle.Top;
        lblUyari.ForeColor = Color.FromArgb(200, 100, 0);
        lblUyari.Name = "lblUyari";
        lblUyari.Size = new Size(340, 52);
        lblUyari.Text = "";
        //
        // lblDosya
        //
        lblDosya.Dock = DockStyle.Top;
        lblDosya.ForeColor = Color.DimGray;
        lblDosya.Name = "lblDosya";
        lblDosya.Size = new Size(340, 40);
        lblDosya.Text = "";
        //
        // lblSkorlarBaslik
        //
        lblSkorlarBaslik.Dock = DockStyle.Top;
        lblSkorlarBaslik.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSkorlarBaslik.Name = "lblSkorlarBaslik";
        lblSkorlarBaslik.Size = new Size(340, 26);
        lblSkorlarBaslik.Text = "Tüm kategorilerin güven skorları:";
        lblSkorlarBaslik.TextAlign = ContentAlignment.BottomLeft;
        //
        // lvSkorlar
        //
        lvSkorlar.Columns.AddRange(new ColumnHeader[] { colKategori, colOlasilik });
        lvSkorlar.Dock = DockStyle.Fill;
        lvSkorlar.Font = new Font("Segoe UI", 10F);
        lvSkorlar.FullRowSelect = true;
        lvSkorlar.GridLines = true;
        lvSkorlar.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lvSkorlar.Name = "lvSkorlar";
        lvSkorlar.TabStop = false;
        lvSkorlar.UseCompatibleStateImageBehavior = false;
        lvSkorlar.View = View.Details;
        //
        // colKategori
        //
        colKategori.Text = "Kategori";
        colKategori.Width = 200;
        //
        // colOlasilik
        //
        colOlasilik.Text = "Olasılık";
        colOlasilik.TextAlign = HorizontalAlignment.Right;
        colOlasilik.Width = 100;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum });
        statusStrip1.Name = "statusStrip1";
        statusStrip1.TabIndex = 2;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazırlanıyor...";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // AnaForm
        //
        AllowDrop = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 620);
        Controls.Add(tblAna);
        Controls.Add(pnlUst);
        Controls.Add(statusStrip1);
        MinimumSize = new Size(800, 500);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "ML.NET Görüntü Sınıflandırma - YMH219";
        Load += AnaForm_Load;
        FormClosing += AnaForm_FormClosing;
        DragEnter += AnaForm_DragEnter;
        DragDrop += AnaForm_DragDrop;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        tblAna.ResumeLayout(false);
        pnlGorsel.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)pbGorsel).EndInit();
        grpSonuc.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private FlowLayoutPanel pnlUst;
    private Button btnGorselSec;
    private Button btnModelSec;
    private Button btnTopluTahmin;
    private Label lblModel;
    private TableLayoutPanel tblAna;
    private Panel pnlGorsel;
    private PictureBox pbGorsel;
    private Label lblIpucu;
    private GroupBox grpSonuc;
    private Label lblKategoriBaslik;
    private Label lblKategori;
    private Label lblGuvenBaslik;
    private ProgressBar prgGuven;
    private Label lblGuven;
    private Label lblUyari;
    private Label lblDosya;
    private Label lblSkorlarBaslik;
    private ListView lvSkorlar;
    private ColumnHeader colKategori;
    private ColumnHeader colOlasilik;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
}
