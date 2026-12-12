namespace SozlukVeCeviri
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;
        private Panel pnlBanner = null!, pnlKontrol = null!, pnlOrta = null!, pnlAlt = null!;
        private Label lblUstBaslik = null!, lblAltBaslik = null!, lblKaynak = null!, lblHedef = null!;
        private Label lblKalip = null!, lblGirdiEtiket = null!, lblBaytBilgi = null!, lblCiktiEtiket = null!, lblGecmisEtiket = null!;
        private ComboBox cmbKaynak = null!, cmbHedef = null!, cmbHazirKalip = null!;
        private Button btnYonDegistir = null!, btnCeviriYap = null!, btnTemizle = null!, btnPanoyaAl = null!, btnDisaAktar = null!;
        private TextBox txtGirdi = null!, txtCikti = null!;
        private DataGridView gridGecmis = null!;
        private StatusStrip altCubuk = null!;
        private ToolStripStatusLabel lblDurumBilgi = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing) components?.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlBanner = new Panel { BackColor = Color.FromArgb(15, 118, 110), Dock = DockStyle.Top, Height = 56 };
            lblUstBaslik = new Label { AutoSize = true, ForeColor = Color.White, Font = new Font("Segoe UI", 13F, FontStyle.Bold), Location = new Point(16, 15), Text = "Çok Dilli Sözlük ve Çeviri Asistanı" };
            lblAltBaslik = new Label { Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, ForeColor = Color.FromArgb(204, 251, 241), Font = new Font("Segoe UI", 9.5F), Location = new Point(635, 19), Text = "MyMemory REST API • Asenkron" };
            pnlBanner.Controls.AddRange(new Control[] { lblUstBaslik, lblAltBaslik });

            pnlKontrol = new Panel { BackColor = Color.FromArgb(240, 253, 250), Dock = DockStyle.Top, Height = 96 };
            lblKaynak = new Label { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(18, 16), Text = "Kaynak Dil:" };
            cmbKaynak = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Location = new Point(100, 12), Size = new Size(165, 28) };
            btnYonDegistir = new Button { BackColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.FromArgb(15, 118, 110), Location = new Point(275, 11), Size = new Size(44, 30), Text = "⇄" };
            btnYonDegistir.Click += btnYonDegistir_Click;
            lblHedef = new Label { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(332, 16), Text = "Hedef Dil:" };
            cmbHedef = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F), Location = new Point(405, 12), Size = new Size(165, 28) };

            btnCeviriYap = new Button { Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.FromArgb(13, 148, 136), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(685, 11), Size = new Size(175, 36), Text = "Metni Çevir" };
            btnCeviriYap.FlatAppearance.BorderSize = 0;
            btnCeviriYap.Click += btnCeviriYap_Click;

            lblKalip = new Label { AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = Color.FromArgb(51, 65, 85), Location = new Point(18, 56), Text = "Hazır Kalıp:" };
            cmbHazirKalip = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), Location = new Point(100, 52), Size = new Size(470, 26) };
            cmbHazirKalip.SelectedIndexChanged += cmbHazirKalip_SelectedIndexChanged;

            btnTemizle = new Button { Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F), Location = new Point(685, 52), Size = new Size(175, 28), Text = "Alanları Temizle" };
            btnTemizle.Click += btnTemizle_Click;
            pnlKontrol.Controls.AddRange(new Control[] { lblKaynak, cmbKaynak, btnYonDegistir, lblHedef, cmbHedef, btnCeviriYap, lblKalip, cmbHazirKalip, btnTemizle });

            pnlOrta = new Panel { Dock = DockStyle.Top, Height = 260, Padding = new Padding(16, 8, 16, 6) };
            lblGirdiEtiket = new Label { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(16, 8), Text = "Çevrilecek Metin:" };
            lblBaytBilgi = new Label { Anchor = AnchorStyles.Top | AnchorStyles.Right, AutoSize = true, Font = new Font("Segoe UI", 8.5F), ForeColor = Color.Gray, Location = new Point(775, 10), Text = "0 / 500 bayt" };
            txtGirdi = new TextBox { Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11F), Location = new Point(16, 30), Multiline = true, ScrollBars = ScrollBars.Vertical, Size = new Size(844, 88) };
            txtGirdi.TextChanged += txtGirdi_TextChanged;

            lblCiktiEtiket = new Label { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(16, 128), Text = "Çeviri Sonucu:" };
            btnPanoyaAl = new Button { Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.FromArgb(30, 41, 59), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(740, 124), Size = new Size(120, 24), Text = "Sonucu Kopyala" };
            btnPanoyaAl.FlatAppearance.BorderSize = 0;
            btnPanoyaAl.Click += btnPanoyaAl_Click;
            txtCikti = new TextBox { Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right, BackColor = Color.FromArgb(248, 250, 252), BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11F), Location = new Point(16, 152), Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Size = new Size(844, 96) };
            pnlOrta.Controls.AddRange(new Control[] { lblGirdiEtiket, lblBaytBilgi, txtGirdi, lblCiktiEtiket, btnPanoyaAl, txtCikti });

            pnlAlt = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16, 4, 16, 8) };
            lblGecmisEtiket = new Label { AutoSize = true, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(16, 8), Text = "Son Çeviriler (Geçmiş)" };
            btnDisaAktar = new Button { Anchor = AnchorStyles.Top | AnchorStyles.Right, BackColor = Color.FromArgb(15, 118, 110), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = Color.White, Location = new Point(700, 4), Size = new Size(160, 26), Text = "Geçmişi Kaydet (.txt)" };
            btnDisaAktar.FlatAppearance.BorderSize = 0;
            btnDisaAktar.Click += btnDisaAktar_Click;
            gridGecmis = new DataGridView { AllowUserToAddRows = false, AllowUserToDeleteRows = false, Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.FixedSingle, Location = new Point(16, 36), ReadOnly = true, RowHeadersVisible = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, Size = new Size(844, 145) };
            pnlAlt.Controls.AddRange(new Control[] { lblGecmisEtiket, btnDisaAktar, gridGecmis });

            altCubuk = new StatusStrip();
            lblDurumBilgi = new ToolStripStatusLabel { Text = "Hazır — Dil seçip metin girebilir veya hazır kalıplardan seçebilirsiniz." };
            altCubuk.Items.Add(lblDurumBilgi);

            BackColor = Color.White;
            ClientSize = new Size(876, 620);
            MinimumSize = new Size(800, 560);
            Controls.AddRange(new Control[] { pnlAlt, pnlOrta, pnlKontrol, pnlBanner, altCubuk });
            StartPosition = FormStartPosition.CenterScreen;
            Text = "YMH 219 - Çok Dilli Sözlük ve Çeviri Uygulaması";
            Load += Form1_Load;
        }
    }
}
