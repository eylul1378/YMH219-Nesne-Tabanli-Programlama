namespace Chatbot.App;

/// <summary>
/// Kullanıcının bota kendi sistem talimatını (rolünü) yazdığı küçük pencere.
/// Örnek: "Sen bir matematik öğretmenisin, cevaplarını adım adım açıkla."
/// </summary>
public class TalimatFormu : Form
{
    private readonly TextBox _txtTalimat;

    public string Talimat => _txtTalimat.Text.Trim();

    public TalimatFormu(string mevcutTalimat)
    {
        Text = "Özel Sistem Talimatı";
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(560, 300);
        MinimumSize = new Size(420, 260);
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;

        var lblAciklama = new Label
        {
            Dock = DockStyle.Top,
            Height = 80,
            Padding = new Padding(10, 10, 10, 0),
            Text = "Botun nasıl davranacağını yazın. Bu metin her istekte modele \"system\" mesajı olarak gönderilir.\n" +
                   "Örnek: Sen bir matematik öğretmenisin, cevaplarını adım adım açıkla."
        };

        _txtTalimat = new TextBox
        {
            Name = "txtTalimat",
            Dock = DockStyle.Fill,
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            MaxLength = 2000,
            Text = mevcutTalimat
        };
        var pnlMetin = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10, 4, 10, 4) };
        pnlMetin.Controls.Add(_txtTalimat);

        var btnTamam = new Button { Name = "btnTamam", Text = "Uygula", Size = new Size(100, 32), DialogResult = DialogResult.OK };
        var btnVazgec = new Button { Name = "btnVazgec", Text = "Vazgeç", Size = new Size(100, 32), DialogResult = DialogResult.Cancel };
        var pnlButonlar = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 48,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(10, 6, 10, 6)
        };
        pnlButonlar.Controls.Add(btnVazgec);
        pnlButonlar.Controls.Add(btnTamam);

        Controls.Add(pnlMetin);
        Controls.Add(pnlButonlar);
        Controls.Add(lblAciklama);
        AcceptButton = null;          // Enter metin kutusunda yeni satır açsın
        CancelButton = btnVazgec;

        FormClosing += (_, e) =>
        {
            if (DialogResult == DialogResult.OK && Talimat.Length == 0)
            {
                MessageBox.Show(this, "Talimat boş olamaz. Bir şeyler yazın veya Vazgeç'e basın.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                e.Cancel = true;
            }
        };
    }
}
