namespace Translator.App;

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
        menuStrip1 = new MenuStrip();
        mnuDosya = new ToolStripMenuItem();
        mnuGecmisKaydet = new ToolStripMenuItem();
        mnuAyirici = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        mnuHizliSecim = new ToolStripMenuItem();
        tblDiller = new TableLayoutPanel();
        lblKaynak = new Label();
        cmbKaynak = new ComboBox();
        btnDegistir = new Button();
        lblHedef = new Label();
        cmbHedef = new ComboBox();
        tblMetin = new TableLayoutPanel();
        grpKaynak = new GroupBox();
        txtKaynak = new TextBox();
        lblSayac = new Label();
        grpSonuc = new GroupBox();
        txtSonuc = new TextBox();
        lblBilgi = new Label();
        pnlButonlar = new FlowLayoutPanel();
        btnCevir = new Button();
        btnIptal = new Button();
        btnKopyala = new Button();
        btnSesliOku = new Button();
        btnTemizle = new Button();
        grpGecmis = new GroupBox();
        lstGecmis = new ListBox();
        pnlGecmisButonlar = new FlowLayoutPanel();
        btnGecmisKaydet = new Button();
        btnGecmisTemizle = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgIstek = new ToolStripProgressBar();
        lblServis = new ToolStripStatusLabel();
        tblDiller.SuspendLayout();
        tblMetin.SuspendLayout();
        grpKaynak.SuspendLayout();
        grpSonuc.SuspendLayout();
        pnlButonlar.SuspendLayout();
        statusStrip1.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip1
        //
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuDosya, mnuHizliSecim });
        menuStrip1.Name = "menuStrip1";
        menuStrip1.TabIndex = 4;
        //
        // mnuDosya
        //
        mnuDosya.DropDownItems.AddRange(new ToolStripItem[] { mnuGecmisKaydet, mnuAyirici, mnuCikis });
        mnuDosya.Name = "mnuDosya";
        mnuDosya.Text = "&Dosya";
        //
        // mnuGecmisKaydet
        //
        mnuGecmisKaydet.Name = "mnuGecmisKaydet";
        mnuGecmisKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuGecmisKaydet.Text = "Çeviri &Geçmişini Kaydet...";
        mnuGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // mnuAyirici
        //
        mnuAyirici.Name = "mnuAyirici";
        //
        // mnuCikis
        //
        mnuCikis.Name = "mnuCikis";
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += mnuCikis_Click;
        //
        // mnuHizliSecim
        //
        mnuHizliSecim.Name = "mnuHizliSecim";
        mnuHizliSecim.Text = "&Hızlı Dil Seçimi";
        //
        // tblDiller
        //
        tblDiller.ColumnCount = 5;
        tblDiller.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblDiller.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblDiller.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 60F));
        tblDiller.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tblDiller.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblDiller.Controls.Add(lblKaynak, 0, 0);
        tblDiller.Controls.Add(cmbKaynak, 1, 0);
        tblDiller.Controls.Add(btnDegistir, 2, 0);
        tblDiller.Controls.Add(lblHedef, 3, 0);
        tblDiller.Controls.Add(cmbHedef, 4, 0);
        tblDiller.Dock = DockStyle.Top;
        tblDiller.Name = "tblDiller";
        tblDiller.Padding = new Padding(8, 8, 8, 0);
        tblDiller.RowCount = 1;
        tblDiller.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblDiller.Size = new Size(980, 48);
        tblDiller.TabIndex = 0;
        //
        // lblKaynak
        //
        lblKaynak.Anchor = AnchorStyles.Left;
        lblKaynak.AutoSize = true;
        lblKaynak.Name = "lblKaynak";
        lblKaynak.Text = "Kaynak dil:";
        //
        // cmbKaynak
        //
        cmbKaynak.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbKaynak.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbKaynak.Font = new Font("Segoe UI", 10F);
        cmbKaynak.Name = "cmbKaynak";
        cmbKaynak.TabIndex = 0;
        //
        // btnDegistir
        //
        btnDegistir.Anchor = AnchorStyles.None;
        btnDegistir.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnDegistir.Name = "btnDegistir";
        btnDegistir.Size = new Size(46, 32);
        btnDegistir.TabIndex = 1;
        btnDegistir.Text = "⇄";
        btnDegistir.UseVisualStyleBackColor = true;
        btnDegistir.Click += btnDegistir_Click;
        //
        // lblHedef
        //
        lblHedef.Anchor = AnchorStyles.Left;
        lblHedef.AutoSize = true;
        lblHedef.Name = "lblHedef";
        lblHedef.Text = "Hedef dil:";
        //
        // cmbHedef
        //
        cmbHedef.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbHedef.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbHedef.Font = new Font("Segoe UI", 10F);
        cmbHedef.Name = "cmbHedef";
        cmbHedef.TabIndex = 2;
        //
        // tblMetin
        //
        tblMetin.ColumnCount = 2;
        tblMetin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMetin.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tblMetin.Controls.Add(grpKaynak, 0, 0);
        tblMetin.Controls.Add(grpSonuc, 1, 0);
        tblMetin.Dock = DockStyle.Fill;
        tblMetin.Name = "tblMetin";
        tblMetin.Padding = new Padding(6, 4, 6, 0);
        tblMetin.RowCount = 1;
        tblMetin.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tblMetin.TabIndex = 1;
        //
        // grpKaynak
        //
        grpKaynak.Controls.Add(txtKaynak);
        grpKaynak.Controls.Add(lblSayac);
        grpKaynak.Dock = DockStyle.Fill;
        grpKaynak.Name = "grpKaynak";
        grpKaynak.Padding = new Padding(8);
        grpKaynak.TabIndex = 0;
        grpKaynak.TabStop = false;
        grpKaynak.Text = "Çevrilecek metin";
        //
        // txtKaynak
        //
        txtKaynak.AcceptsReturn = true;
        txtKaynak.Dock = DockStyle.Fill;
        txtKaynak.Font = new Font("Segoe UI", 12F);
        txtKaynak.Multiline = true;
        txtKaynak.Name = "txtKaynak";
        txtKaynak.PlaceholderText = "Çevirmek istediğiniz metni yazın...  (Ctrl+Enter = Çevir)";
        txtKaynak.ScrollBars = ScrollBars.Vertical;
        txtKaynak.TabIndex = 0;
        txtKaynak.TextChanged += txtKaynak_TextChanged;
        //
        // lblSayac
        //
        lblSayac.Dock = DockStyle.Bottom;
        lblSayac.ForeColor = Color.DimGray;
        lblSayac.Name = "lblSayac";
        lblSayac.Size = new Size(460, 24);
        lblSayac.Text = "0 / 500 bayt";
        lblSayac.TextAlign = ContentAlignment.MiddleRight;
        //
        // grpSonuc
        //
        grpSonuc.Controls.Add(txtSonuc);
        grpSonuc.Controls.Add(lblBilgi);
        grpSonuc.Dock = DockStyle.Fill;
        grpSonuc.Name = "grpSonuc";
        grpSonuc.Padding = new Padding(8);
        grpSonuc.TabIndex = 1;
        grpSonuc.TabStop = false;
        grpSonuc.Text = "Çeviri";
        //
        // txtSonuc
        //
        txtSonuc.BackColor = Color.FromArgb(245, 248, 252);
        txtSonuc.Dock = DockStyle.Fill;
        txtSonuc.Font = new Font("Segoe UI", 12F);
        txtSonuc.Multiline = true;
        txtSonuc.Name = "txtSonuc";
        txtSonuc.ReadOnly = true;
        txtSonuc.ScrollBars = ScrollBars.Vertical;
        txtSonuc.TabIndex = 0;
        txtSonuc.TabStop = false;
        //
        // lblBilgi
        //
        lblBilgi.Dock = DockStyle.Bottom;
        lblBilgi.ForeColor = Color.DimGray;
        lblBilgi.Name = "lblBilgi";
        lblBilgi.Size = new Size(460, 24);
        lblBilgi.Text = "";
        lblBilgi.TextAlign = ContentAlignment.MiddleLeft;
        //
        // pnlButonlar
        //
        pnlButonlar.Controls.Add(btnCevir);
        pnlButonlar.Controls.Add(btnIptal);
        pnlButonlar.Controls.Add(btnKopyala);
        pnlButonlar.Controls.Add(btnSesliOku);
        pnlButonlar.Controls.Add(btnTemizle);
        pnlButonlar.Dock = DockStyle.Bottom;
        pnlButonlar.Name = "pnlButonlar";
        pnlButonlar.Padding = new Padding(10, 6, 10, 6);
        pnlButonlar.Size = new Size(980, 52);
        pnlButonlar.TabIndex = 2;
        pnlButonlar.WrapContents = false;
        //
        // btnCevir
        //
        btnCevir.BackColor = Color.FromArgb(25, 118, 210);
        btnCevir.FlatStyle = FlatStyle.Flat;
        btnCevir.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnCevir.ForeColor = Color.White;
        btnCevir.Name = "btnCevir";
        btnCevir.Size = new Size(170, 36);
        btnCevir.TabIndex = 0;
        btnCevir.Text = "Çevir  (Ctrl+Enter)";
        btnCevir.UseVisualStyleBackColor = false;
        btnCevir.Click += btnCevir_Click;
        //
        // btnIptal
        //
        btnIptal.Enabled = false;
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(100, 36);
        btnIptal.TabIndex = 1;
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Click += btnIptal_Click;
        //
        // btnKopyala
        //
        btnKopyala.Name = "btnKopyala";
        btnKopyala.Size = new Size(140, 36);
        btnKopyala.TabIndex = 2;
        btnKopyala.Text = "Çeviriyi Kopyala";
        btnKopyala.UseVisualStyleBackColor = true;
        btnKopyala.Click += btnKopyala_Click;
        //
        // btnSesliOku
        //
        btnSesliOku.Name = "btnSesliOku";
        btnSesliOku.Size = new Size(140, 36);
        btnSesliOku.TabIndex = 3;
        btnSesliOku.Text = "🔊 Sesli Oku";
        btnSesliOku.UseVisualStyleBackColor = true;
        btnSesliOku.Click += btnSesliOku_Click;
        //
        // btnTemizle
        //
        btnTemizle.Name = "btnTemizle";
        btnTemizle.Size = new Size(100, 36);
        btnTemizle.TabIndex = 3;
        btnTemizle.Text = "Temizle";
        btnTemizle.UseVisualStyleBackColor = true;
        btnTemizle.Click += btnTemizle_Click;
        //
        // grpGecmis
        //
        grpGecmis.Controls.Add(lstGecmis);
        grpGecmis.Controls.Add(pnlGecmisButonlar);
        grpGecmis.Dock = DockStyle.Bottom;
        grpGecmis.Name = "grpGecmis";
        grpGecmis.Padding = new Padding(8);
        grpGecmis.Size = new Size(980, 170);
        grpGecmis.TabIndex = 3;
        grpGecmis.TabStop = false;
        grpGecmis.Text = "Çeviri Geçmişi  (bir kayda çift tıklayınca çeviri geri yüklenir)";
        //
        // lstGecmis
        //
        lstGecmis.Dock = DockStyle.Fill;
        lstGecmis.Font = new Font("Segoe UI", 9.75F);
        lstGecmis.HorizontalScrollbar = true;
        lstGecmis.IntegralHeight = false;
        lstGecmis.Name = "lstGecmis";
        lstGecmis.TabIndex = 0;
        lstGecmis.DoubleClick += lstGecmis_DoubleClick;
        lstGecmis.KeyDown += lstGecmis_KeyDown;
        //
        // pnlGecmisButonlar
        //
        pnlGecmisButonlar.Controls.Add(btnGecmisKaydet);
        pnlGecmisButonlar.Controls.Add(btnGecmisTemizle);
        pnlGecmisButonlar.Dock = DockStyle.Right;
        pnlGecmisButonlar.FlowDirection = FlowDirection.TopDown;
        pnlGecmisButonlar.Name = "pnlGecmisButonlar";
        pnlGecmisButonlar.Padding = new Padding(6, 0, 0, 0);
        pnlGecmisButonlar.Size = new Size(160, 138);
        pnlGecmisButonlar.TabIndex = 1;
        pnlGecmisButonlar.WrapContents = false;
        //
        // btnGecmisKaydet
        //
        btnGecmisKaydet.Name = "btnGecmisKaydet";
        btnGecmisKaydet.Size = new Size(145, 34);
        btnGecmisKaydet.TabIndex = 0;
        btnGecmisKaydet.Text = "Geçmişi Kaydet...";
        btnGecmisKaydet.UseVisualStyleBackColor = true;
        btnGecmisKaydet.Click += btnGecmisKaydet_Click;
        //
        // btnGecmisTemizle
        //
        btnGecmisTemizle.Name = "btnGecmisTemizle";
        btnGecmisTemizle.Size = new Size(145, 34);
        btnGecmisTemizle.TabIndex = 1;
        btnGecmisTemizle.Text = "Geçmişi Temizle";
        btnGecmisTemizle.UseVisualStyleBackColor = true;
        btnGecmisTemizle.Click += btnGecmisTemizle_Click;
        //
        // statusStrip1
        //
        statusStrip1.Items.AddRange(new ToolStripItem[] { lblDurum, prgIstek, lblServis });
        statusStrip1.Name = "statusStrip1";
        statusStrip1.TabIndex = 3;
        //
        // lblDurum
        //
        lblDurum.Name = "lblDurum";
        lblDurum.Spring = true;
        lblDurum.Text = "Hazır";
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        //
        // prgIstek
        //
        prgIstek.MarqueeAnimationSpeed = 30;
        prgIstek.Name = "prgIstek";
        prgIstek.Size = new Size(120, 16);
        prgIstek.Style = ProgressBarStyle.Marquee;
        prgIstek.Visible = false;
        //
        // lblServis
        //
        lblServis.ForeColor = Color.DimGray;
        lblServis.Name = "lblServis";
        lblServis.Text = "";
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 760);
        Controls.Add(tblMetin);
        Controls.Add(pnlButonlar);
        Controls.Add(grpGecmis);
        Controls.Add(tblDiller);
        Controls.Add(menuStrip1);
        Controls.Add(statusStrip1);
        MainMenuStrip = menuStrip1;
        KeyPreview = true;
        MinimumSize = new Size(760, 460);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Çok Dilli Sözlük ve Çeviri - YMH219";
        Load += AnaForm_Load;
        KeyDown += AnaForm_KeyDown;
        FormClosing += AnaForm_FormClosing;
        tblDiller.ResumeLayout(false);
        tblDiller.PerformLayout();
        tblMetin.ResumeLayout(false);
        grpKaynak.ResumeLayout(false);
        grpKaynak.PerformLayout();
        grpSonuc.ResumeLayout(false);
        grpSonuc.PerformLayout();
        pnlButonlar.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private MenuStrip menuStrip1;
    private ToolStripMenuItem mnuDosya;
    private ToolStripMenuItem mnuGecmisKaydet;
    private ToolStripSeparator mnuAyirici;
    private ToolStripMenuItem mnuCikis;
    private ToolStripMenuItem mnuHizliSecim;
    private TableLayoutPanel tblDiller;
    private Label lblKaynak;
    private ComboBox cmbKaynak;
    private Button btnDegistir;
    private Label lblHedef;
    private ComboBox cmbHedef;
    private TableLayoutPanel tblMetin;
    private GroupBox grpKaynak;
    private TextBox txtKaynak;
    private Label lblSayac;
    private GroupBox grpSonuc;
    private TextBox txtSonuc;
    private Label lblBilgi;
    private FlowLayoutPanel pnlButonlar;
    private Button btnCevir;
    private Button btnIptal;
    private Button btnKopyala;
    private Button btnSesliOku;
    private Button btnTemizle;
    private GroupBox grpGecmis;
    private ListBox lstGecmis;
    private FlowLayoutPanel pnlGecmisButonlar;
    private Button btnGecmisKaydet;
    private Button btnGecmisTemizle;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgIstek;
    private ToolStripStatusLabel lblServis;
}
