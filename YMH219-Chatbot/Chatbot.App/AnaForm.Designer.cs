namespace Chatbot.App;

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
        components = new System.ComponentModel.Container();
        pnlUst = new FlowLayoutPanel();
        lblModel = new Label();
        cmbModel = new ComboBox();
        lblRol = new Label();
        cmbRol = new ComboBox();
        lblModelDurumu = new Label();
        btnYenidenDene = new Button();
        rtbSohbet = new RichTextBox();
        pnlAlt = new TableLayoutPanel();
        lblYaziyor = new Label();
        txtMesaj = new TextBox();
        pnlGonder = new FlowLayoutPanel();
        btnGonder = new Button();
        btnIptal = new Button();
        statusStrip1 = new StatusStrip();
        lblDurum = new ToolStripStatusLabel();
        prgIstek = new ToolStripProgressBar();
        lblServis = new ToolStripStatusLabel();
        tmrYaziyor = new System.Windows.Forms.Timer(components);
        toolTip1 = new ToolTip(components);
        menuStrip1 = new MenuStrip();
        mnuSohbet = new ToolStripMenuItem();
        mnuYeniSohbet = new ToolStripMenuItem();
        mnuAyrac0 = new ToolStripSeparator();
        mnuAc = new ToolStripMenuItem();
        mnuKaydet = new ToolStripMenuItem();
        mnuAyrac1 = new ToolStripSeparator();
        mnuTalimat = new ToolStripMenuItem();
        mnuAyrac2 = new ToolStripSeparator();
        mnuCikis = new ToolStripMenuItem();
        dlgKaydet = new SaveFileDialog();
        dlgAc = new OpenFileDialog();
        pnlUst.SuspendLayout();
        pnlAlt.SuspendLayout();
        pnlGonder.SuspendLayout();
        statusStrip1.SuspendLayout();
        menuStrip1.SuspendLayout();
        SuspendLayout();
        //
        // menuStrip1
        //
        menuStrip1.Items.AddRange(new ToolStripItem[] { mnuSohbet });
        menuStrip1.Name = "menuStrip1";
        menuStrip1.TabIndex = 4;
        //
        // mnuSohbet
        //
        mnuSohbet.DropDownItems.AddRange(new ToolStripItem[] { mnuYeniSohbet, mnuAyrac0, mnuAc, mnuKaydet, mnuAyrac1, mnuTalimat, mnuAyrac2, mnuCikis });
        mnuSohbet.Name = "mnuSohbet";
        mnuSohbet.Text = "&Sohbet";
        //
        // mnuYeniSohbet
        //
        mnuYeniSohbet.Name = "mnuYeniSohbet";
        mnuYeniSohbet.ShortcutKeys = Keys.Control | Keys.N;
        mnuYeniSohbet.Text = "&Yeni Sohbet (Geçmişi Temizle)";
        mnuYeniSohbet.Click += mnuYeniSohbet_Click;
        //
        // mnuAc
        //
        mnuAc.Name = "mnuAc";
        mnuAc.ShortcutKeys = Keys.Control | Keys.O;
        mnuAc.Text = "Sohbet &Aç...";
        mnuAc.Click += mnuAc_Click;
        //
        // mnuKaydet
        //
        mnuKaydet.Name = "mnuKaydet";
        mnuKaydet.ShortcutKeys = Keys.Control | Keys.S;
        mnuKaydet.Text = "Sohbeti &Kaydet...";
        mnuKaydet.Click += mnuKaydet_Click;
        //
        // mnuTalimat
        //
        mnuTalimat.Name = "mnuTalimat";
        mnuTalimat.ShortcutKeys = Keys.Control | Keys.T;
        mnuTalimat.Text = "Sistem &Talimatını Düzenle...";
        mnuTalimat.Click += mnuTalimat_Click;
        //
        // mnuCikis
        //
        mnuCikis.Name = "mnuCikis";
        mnuCikis.Text = "Çı&kış";
        mnuCikis.Click += mnuCikis_Click;
        //
        // dlgKaydet
        //
        dlgKaydet.DefaultExt = "json";
        dlgKaydet.Filter = "Sohbet dosyası (tekrar açılabilir) (*.json)|*.json|Metin dökümü (*.txt)|*.txt";
        dlgKaydet.Title = "Sohbeti Kaydet";
        //
        // dlgAc
        //
        dlgAc.Filter = "Sohbet dosyası (*.json)|*.json";
        dlgAc.Title = "Sohbet Aç";
        //
        // pnlUst
        //
        pnlUst.BackColor = Color.FromArgb(245, 247, 250);
        pnlUst.Controls.Add(lblModel);
        pnlUst.Controls.Add(cmbModel);
        pnlUst.Controls.Add(lblRol);
        pnlUst.Controls.Add(cmbRol);
        pnlUst.Controls.Add(lblModelDurumu);
        pnlUst.Controls.Add(btnYenidenDene);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(10, 8, 10, 4);
        pnlUst.Size = new Size(980, 46);
        pnlUst.TabIndex = 2;
        pnlUst.WrapContents = false;
        //
        // lblModel
        //
        lblModel.AutoSize = true;
        lblModel.Margin = new Padding(3, 8, 0, 0);
        lblModel.Name = "lblModel";
        lblModel.Text = "Model:";
        //
        // cmbModel
        //
        cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbModel.Margin = new Padding(3, 4, 14, 0);
        cmbModel.Name = "cmbModel";
        cmbModel.Size = new Size(170, 23);
        cmbModel.TabIndex = 4;
        cmbModel.SelectedIndexChanged += cmbModel_SelectedIndexChanged;
        //
        // lblRol
        //
        lblRol.AutoSize = true;
        lblRol.Margin = new Padding(3, 8, 0, 0);
        lblRol.Name = "lblRol";
        lblRol.Text = "Rol:";
        //
        // cmbRol
        //
        cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRol.Margin = new Padding(3, 4, 14, 0);
        cmbRol.Name = "cmbRol";
        cmbRol.Size = new Size(270, 23);
        cmbRol.TabIndex = 5;
        cmbRol.SelectedIndexChanged += cmbRol_SelectedIndexChanged;
        //
        // lblModelDurumu
        //
        lblModelDurumu.AutoSize = true;
        lblModelDurumu.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        lblModelDurumu.ForeColor = Color.DarkOrange;
        lblModelDurumu.Margin = new Padding(3, 6, 10, 0);
        lblModelDurumu.Name = "lblModelDurumu";
        lblModelDurumu.Text = "● Model hazırlanıyor...";
        //
        // btnYenidenDene
        //
        btnYenidenDene.AutoSize = true;
        btnYenidenDene.Name = "btnYenidenDene";
        btnYenidenDene.TabIndex = 3;
        btnYenidenDene.Text = "Tekrar Bağlan";
        btnYenidenDene.UseVisualStyleBackColor = true;
        btnYenidenDene.Visible = false;
        btnYenidenDene.Click += btnYenidenDene_Click;
        //
        // rtbSohbet
        //
        rtbSohbet.BackColor = Color.White;
        rtbSohbet.BorderStyle = BorderStyle.None;
        rtbSohbet.Dock = DockStyle.Fill;
        rtbSohbet.Font = new Font("Segoe UI", 11F);
        rtbSohbet.Name = "rtbSohbet";
        rtbSohbet.ReadOnly = true;
        rtbSohbet.TabIndex = 1;
        rtbSohbet.TabStop = false;
        rtbSohbet.Text = "";
        //
        // pnlAlt
        //
        pnlAlt.BackColor = Color.FromArgb(245, 247, 250);
        pnlAlt.ColumnCount = 2;
        pnlAlt.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pnlAlt.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        pnlAlt.Controls.Add(lblYaziyor, 0, 0);
        pnlAlt.SetColumnSpan(lblYaziyor, 2);
        pnlAlt.Controls.Add(txtMesaj, 0, 1);
        pnlAlt.Controls.Add(pnlGonder, 1, 1);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Name = "pnlAlt";
        pnlAlt.Padding = new Padding(10, 2, 10, 8);
        pnlAlt.RowCount = 2;
        pnlAlt.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
        pnlAlt.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pnlAlt.Size = new Size(980, 120);
        pnlAlt.TabIndex = 0;
        //
        // lblYaziyor
        //
        lblYaziyor.Dock = DockStyle.Fill;
        lblYaziyor.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblYaziyor.ForeColor = Color.DimGray;
        lblYaziyor.Name = "lblYaziyor";
        lblYaziyor.Text = "";
        lblYaziyor.TextAlign = ContentAlignment.MiddleLeft;
        //
        // txtMesaj
        //
        txtMesaj.Dock = DockStyle.Fill;
        txtMesaj.Font = new Font("Segoe UI", 11F);
        txtMesaj.Multiline = true;
        txtMesaj.Name = "txtMesaj";
        txtMesaj.PlaceholderText = "Mesajınızı yazın...  (Enter = Gönder, Shift+Enter = yeni satır)";
        txtMesaj.ScrollBars = ScrollBars.Vertical;
        txtMesaj.TabIndex = 0;
        txtMesaj.KeyDown += txtMesaj_KeyDown;
        //
        // pnlGonder
        //
        pnlGonder.AutoSize = true;
        pnlGonder.Controls.Add(btnGonder);
        pnlGonder.Controls.Add(btnIptal);
        pnlGonder.Dock = DockStyle.Fill;
        pnlGonder.FlowDirection = FlowDirection.TopDown;
        pnlGonder.Name = "pnlGonder";
        pnlGonder.TabIndex = 1;
        pnlGonder.WrapContents = false;
        //
        // btnGonder
        //
        btnGonder.BackColor = Color.FromArgb(25, 118, 210);
        btnGonder.FlatStyle = FlatStyle.Flat;
        btnGonder.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnGonder.ForeColor = Color.White;
        btnGonder.Name = "btnGonder";
        btnGonder.Size = new Size(120, 40);
        btnGonder.TabIndex = 0;
        btnGonder.Text = "Gönder ➤";
        btnGonder.UseVisualStyleBackColor = false;
        btnGonder.Click += btnGonder_Click;
        //
        // btnIptal
        //
        btnIptal.Enabled = false;
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(120, 34);
        btnIptal.TabIndex = 1;
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Click += btnIptal_Click;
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
        lblDurum.Text = "Hazırlanıyor...";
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
        // tmrYaziyor
        //
        tmrYaziyor.Interval = 400;
        tmrYaziyor.Tick += tmrYaziyor_Tick;
        //
        // AnaForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(980, 680);
        Controls.Add(rtbSohbet);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Controls.Add(statusStrip1);
        Controls.Add(menuStrip1);
        MainMenuStrip = menuStrip1;
        MinimumSize = new Size(640, 480);
        Name = "AnaForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Sohbet Botu (LLM) - YMH219";
        FormClosing += AnaForm_FormClosing;
        Load += AnaForm_Load;
        Shown += AnaForm_Shown;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        pnlGonder.ResumeLayout(false);
        statusStrip1.ResumeLayout(false);
        statusStrip1.PerformLayout();
        menuStrip1.ResumeLayout(false);
        menuStrip1.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private FlowLayoutPanel pnlUst;
    private Label lblModel;
    private ComboBox cmbModel;
    private Label lblRol;
    private ComboBox cmbRol;
    private Label lblModelDurumu;
    private Button btnYenidenDene;
    private RichTextBox rtbSohbet;
    private TableLayoutPanel pnlAlt;
    private Label lblYaziyor;
    private TextBox txtMesaj;
    private FlowLayoutPanel pnlGonder;
    private Button btnGonder;
    private Button btnIptal;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblDurum;
    private ToolStripProgressBar prgIstek;
    private ToolStripStatusLabel lblServis;
    private System.Windows.Forms.Timer tmrYaziyor;
    private ToolTip toolTip1;
    private MenuStrip menuStrip1;
    private ToolStripMenuItem mnuSohbet;
    private ToolStripMenuItem mnuYeniSohbet;
    private ToolStripSeparator mnuAyrac0;
    private ToolStripMenuItem mnuAc;
    private ToolStripMenuItem mnuKaydet;
    private ToolStripSeparator mnuAyrac1;
    private ToolStripMenuItem mnuTalimat;
    private ToolStripSeparator mnuAyrac2;
    private ToolStripMenuItem mnuCikis;
    private SaveFileDialog dlgKaydet;
    private OpenFileDialog dlgAc;
}
