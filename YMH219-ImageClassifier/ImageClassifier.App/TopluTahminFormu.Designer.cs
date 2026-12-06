namespace ImageClassifier.App;

partial class TopluTahminFormu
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
        btnKlasorSec = new Button();
        chkAltKlasorler = new CheckBox();
        btnIptal = new Button();
        btnKaydet = new Button();
        lblKlasor = new Label();
        prgIlerleme = new ProgressBar();
        lvSonuclar = new ListView();
        colDosya = new ColumnHeader();
        colTahmin = new ColumnHeader();
        colGuven = new ColumnHeader();
        colBeklenen = new ColumnHeader();
        colDurum = new ColumnHeader();
        lblOzet = new Label();
        pnlUst.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(btnKlasorSec);
        pnlUst.Controls.Add(chkAltKlasorler);
        pnlUst.Controls.Add(btnIptal);
        pnlUst.Controls.Add(btnKaydet);
        pnlUst.Controls.Add(lblKlasor);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Name = "pnlUst";
        pnlUst.Padding = new Padding(8, 8, 8, 0);
        pnlUst.Size = new Size(960, 50);
        pnlUst.TabIndex = 0;
        pnlUst.WrapContents = false;
        //
        // btnKlasorSec
        //
        btnKlasorSec.BackColor = Color.FromArgb(25, 118, 210);
        btnKlasorSec.FlatStyle = FlatStyle.Flat;
        btnKlasorSec.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnKlasorSec.ForeColor = Color.White;
        btnKlasorSec.Name = "btnKlasorSec";
        btnKlasorSec.Size = new Size(250, 34);
        btnKlasorSec.TabIndex = 0;
        btnKlasorSec.Text = "📁  &Klasör Seç ve Tahmin Et";
        btnKlasorSec.UseVisualStyleBackColor = false;
        btnKlasorSec.Click += btnKlasorSec_Click;
        //
        // chkAltKlasorler
        //
        chkAltKlasorler.AutoSize = true;
        chkAltKlasorler.Checked = true;
        chkAltKlasorler.CheckState = CheckState.Checked;
        chkAltKlasorler.Margin = new Padding(10, 10, 3, 0);
        chkAltKlasorler.Name = "chkAltKlasorler";
        chkAltKlasorler.TabIndex = 1;
        chkAltKlasorler.Text = "Alt klasörleri de tara";
        chkAltKlasorler.UseVisualStyleBackColor = true;
        //
        // btnIptal
        //
        btnIptal.Enabled = false;
        btnIptal.Margin = new Padding(10, 3, 3, 3);
        btnIptal.Name = "btnIptal";
        btnIptal.Size = new Size(90, 34);
        btnIptal.TabIndex = 2;
        btnIptal.Text = "İptal";
        btnIptal.UseVisualStyleBackColor = true;
        btnIptal.Click += btnIptal_Click;
        //
        // btnKaydet
        //
        btnKaydet.Enabled = false;
        btnKaydet.Name = "btnKaydet";
        btnKaydet.Size = new Size(150, 34);
        btnKaydet.TabIndex = 3;
        btnKaydet.Text = "Sonuçları &Kaydet...";
        btnKaydet.UseVisualStyleBackColor = true;
        btnKaydet.Click += btnKaydet_Click;
        //
        // lblKlasor
        //
        lblKlasor.AutoSize = true;
        lblKlasor.ForeColor = Color.DimGray;
        lblKlasor.Margin = new Padding(10, 11, 3, 0);
        lblKlasor.Name = "lblKlasor";
        lblKlasor.Text = "Henüz klasör seçilmedi.";
        //
        // prgIlerleme
        //
        prgIlerleme.Dock = DockStyle.Top;
        prgIlerleme.Name = "prgIlerleme";
        prgIlerleme.Size = new Size(960, 14);
        //
        // lvSonuclar
        //
        lvSonuclar.Columns.AddRange(new ColumnHeader[] { colDosya, colTahmin, colGuven, colBeklenen, colDurum });
        lvSonuclar.Dock = DockStyle.Fill;
        lvSonuclar.FullRowSelect = true;
        lvSonuclar.GridLines = true;
        lvSonuclar.Name = "lvSonuclar";
        lvSonuclar.TabIndex = 1;
        lvSonuclar.UseCompatibleStateImageBehavior = false;
        lvSonuclar.View = View.Details;
        //
        // colDosya
        //
        colDosya.Text = "Dosya";
        colDosya.Width = 270;
        //
        // colTahmin
        //
        colTahmin.Text = "Tahmin";
        colTahmin.Width = 180;
        //
        // colGuven
        //
        colGuven.Text = "Güven";
        colGuven.TextAlign = HorizontalAlignment.Right;
        colGuven.Width = 80;
        //
        // colBeklenen
        //
        colBeklenen.Text = "Klasör (beklenen)";
        colBeklenen.Width = 150;
        //
        // colDurum
        //
        colDurum.Text = "Durum";
        colDurum.Width = 400;
        //
        // lblOzet
        //
        lblOzet.BackColor = Color.FromArgb(245, 245, 245);
        lblOzet.Dock = DockStyle.Bottom;
        lblOzet.Font = new Font("Segoe UI", 9.75F);
        lblOzet.Name = "lblOzet";
        lblOzet.Padding = new Padding(8, 4, 8, 4);
        lblOzet.Size = new Size(960, 60);
        lblOzet.Text = "Bir klasör seçin. Klasör adları kategori adıyla (ör. roses, tulips) aynıysa doğruluk da hesaplanır.";
        //
        // TopluTahminFormu
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1080, 580);
        Controls.Add(lvSonuclar);
        Controls.Add(prgIlerleme);
        Controls.Add(lblOzet);
        Controls.Add(pnlUst);
        MinimumSize = new Size(760, 400);
        Name = "TopluTahminFormu";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Toplu Tahmin - Klasördeki Tüm Görüntüler";
        FormClosing += TopluTahminFormu_FormClosing;
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel pnlUst;
    private Button btnKlasorSec;
    private CheckBox chkAltKlasorler;
    private Button btnIptal;
    private Button btnKaydet;
    private Label lblKlasor;
    private ProgressBar prgIlerleme;
    private ListView lvSonuclar;
    private ColumnHeader colDosya;
    private ColumnHeader colTahmin;
    private ColumnHeader colGuven;
    private ColumnHeader colBeklenen;
    private ColumnHeader colDurum;
    private Label lblOzet;
}
