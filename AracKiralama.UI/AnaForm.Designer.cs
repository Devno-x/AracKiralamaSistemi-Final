#nullable enable
namespace AracKiralama.UI
{
    partial class AnaForm
    {
        private System.ComponentModel.IContainer? components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            pnlSolMenu = new Panel();
            lblOgrenci = new Label();
            pnlMenuButonlar = new Panel();
            btnBakimlar = new Button();
            btnKiralamalar = new Button();
            btnMusteriler = new Button();
            btnAraclar = new Button();
            btnGenelBakis = new Button();
            lblLogo = new Label();
            pnlUstBar = new Panel();
            lblTarih = new Label();
            lblSayfaBaslik = new Label();
            pnlIcerik = new Panel();
            pnlSolMenu.SuspendLayout();
            pnlMenuButonlar.SuspendLayout();
            pnlUstBar.SuspendLayout();
            SuspendLayout();

            // pnlSolMenu
            pnlSolMenu.BackColor = Color.FromArgb(30, 41, 59);
            pnlSolMenu.Controls.Add(pnlMenuButonlar);
            pnlSolMenu.Controls.Add(lblLogo);
            pnlSolMenu.Controls.Add(lblOgrenci);
            pnlSolMenu.Dock = DockStyle.Left;
            pnlSolMenu.Location = new Point(0, 0);
            pnlSolMenu.Name = "pnlSolMenu";
            pnlSolMenu.Size = new Size(230, 741);
            pnlSolMenu.TabIndex = 0;

            // lblLogo
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Location = new Point(0, 0);
            lblLogo.Name = "lblLogo";
            lblLogo.Padding = new Padding(20, 12, 10, 0);
            lblLogo.Size = new Size(230, 90);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "OTOFİLO\r\nAraç Kiralama";
            lblLogo.TextAlign = ContentAlignment.MiddleLeft;

            // pnlMenuButonlar
            pnlMenuButonlar.Controls.Add(btnBakimlar);
            pnlMenuButonlar.Controls.Add(btnKiralamalar);
            pnlMenuButonlar.Controls.Add(btnMusteriler);
            pnlMenuButonlar.Controls.Add(btnAraclar);
            pnlMenuButonlar.Controls.Add(btnGenelBakis);
            pnlMenuButonlar.Dock = DockStyle.Fill;
            pnlMenuButonlar.Location = new Point(0, 90);
            pnlMenuButonlar.Name = "pnlMenuButonlar";
            pnlMenuButonlar.Padding = new Padding(0, 10, 0, 0);
            pnlMenuButonlar.Size = new Size(230, 599);
            pnlMenuButonlar.TabIndex = 1;

            // btnGenelBakis
            btnGenelBakis.BackColor = Color.FromArgb(37, 99, 235);
            btnGenelBakis.Cursor = Cursors.Hand;
            btnGenelBakis.FlatAppearance.BorderSize = 0;
            btnGenelBakis.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnGenelBakis.FlatStyle = FlatStyle.Flat;
            btnGenelBakis.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnGenelBakis.ForeColor = Color.FromArgb(226, 232, 240);
            btnGenelBakis.Location = new Point(0, 10);
            btnGenelBakis.Name = "btnGenelBakis";
            btnGenelBakis.Size = new Size(230, 46);
            btnGenelBakis.TabIndex = 0;
            btnGenelBakis.Text = "   Genel Bakış";
            btnGenelBakis.TextAlign = ContentAlignment.MiddleLeft;
            btnGenelBakis.UseVisualStyleBackColor = false;
            btnGenelBakis.Click += btnGenelBakis_Click;

            // btnAraclar
            btnAraclar.BackColor = Color.FromArgb(30, 41, 59);
            btnAraclar.Cursor = Cursors.Hand;
            btnAraclar.FlatAppearance.BorderSize = 0;
            btnAraclar.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnAraclar.FlatStyle = FlatStyle.Flat;
            btnAraclar.Font = new Font("Segoe UI", 10F);
            btnAraclar.ForeColor = Color.FromArgb(226, 232, 240);
            btnAraclar.Location = new Point(0, 60);
            btnAraclar.Name = "btnAraclar";
            btnAraclar.Size = new Size(230, 46);
            btnAraclar.TabIndex = 1;
            btnAraclar.Text = "   Araç Yönetimi";
            btnAraclar.TextAlign = ContentAlignment.MiddleLeft;
            btnAraclar.UseVisualStyleBackColor = false;
            btnAraclar.Click += btnAraclar_Click;

            // btnMusteriler
            btnMusteriler.BackColor = Color.FromArgb(30, 41, 59);
            btnMusteriler.Cursor = Cursors.Hand;
            btnMusteriler.FlatAppearance.BorderSize = 0;
            btnMusteriler.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnMusteriler.FlatStyle = FlatStyle.Flat;
            btnMusteriler.Font = new Font("Segoe UI", 10F);
            btnMusteriler.ForeColor = Color.FromArgb(226, 232, 240);
            btnMusteriler.Location = new Point(0, 110);
            btnMusteriler.Name = "btnMusteriler";
            btnMusteriler.Size = new Size(230, 46);
            btnMusteriler.TabIndex = 2;
            btnMusteriler.Text = "   Müşteriler";
            btnMusteriler.TextAlign = ContentAlignment.MiddleLeft;
            btnMusteriler.UseVisualStyleBackColor = false;
            btnMusteriler.Click += btnMusteriler_Click;

            // btnKiralamalar
            btnKiralamalar.BackColor = Color.FromArgb(30, 41, 59);
            btnKiralamalar.Cursor = Cursors.Hand;
            btnKiralamalar.FlatAppearance.BorderSize = 0;
            btnKiralamalar.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnKiralamalar.FlatStyle = FlatStyle.Flat;
            btnKiralamalar.Font = new Font("Segoe UI", 10F);
            btnKiralamalar.ForeColor = Color.FromArgb(226, 232, 240);
            btnKiralamalar.Location = new Point(0, 160);
            btnKiralamalar.Name = "btnKiralamalar";
            btnKiralamalar.Size = new Size(230, 46);
            btnKiralamalar.TabIndex = 3;
            btnKiralamalar.Text = "   Kiralama İşlemleri";
            btnKiralamalar.TextAlign = ContentAlignment.MiddleLeft;
            btnKiralamalar.UseVisualStyleBackColor = false;
            btnKiralamalar.Click += btnKiralamalar_Click;

            // btnBakimlar
            btnBakimlar.BackColor = Color.FromArgb(30, 41, 59);
            btnBakimlar.Cursor = Cursors.Hand;
            btnBakimlar.FlatAppearance.BorderSize = 0;
            btnBakimlar.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85);
            btnBakimlar.FlatStyle = FlatStyle.Flat;
            btnBakimlar.Font = new Font("Segoe UI", 10F);
            btnBakimlar.ForeColor = Color.FromArgb(226, 232, 240);
            btnBakimlar.Location = new Point(0, 210);
            btnBakimlar.Name = "btnBakimlar";
            btnBakimlar.Size = new Size(230, 46);
            btnBakimlar.TabIndex = 4;
            btnBakimlar.Text = "   Bakım Kayıtları";
            btnBakimlar.TextAlign = ContentAlignment.MiddleLeft;
            btnBakimlar.UseVisualStyleBackColor = false;
            btnBakimlar.Click += btnBakimlar_Click;

            // lblOgrenci
            lblOgrenci.Dock = DockStyle.Bottom;
            lblOgrenci.Font = new Font("Segoe UI", 8.5F);
            lblOgrenci.ForeColor = Color.FromArgb(148, 163, 184);
            lblOgrenci.Location = new Point(0, 689);
            lblOgrenci.Name = "lblOgrenci";
            lblOgrenci.Padding = new Padding(18, 0, 10, 12);
            lblOgrenci.Size = new Size(230, 52);
            lblOgrenci.TabIndex = 2;
            lblOgrenci.Text = "Öğrenci No: 250757105\r\nFinal Projesi";
            lblOgrenci.TextAlign = ContentAlignment.BottomLeft;

            // pnlUstBar
            pnlUstBar.BackColor = Color.White;
            pnlUstBar.Controls.Add(lblTarih);
            pnlUstBar.Controls.Add(lblSayfaBaslik);
            pnlUstBar.Dock = DockStyle.Top;
            pnlUstBar.Location = new Point(230, 0);
            pnlUstBar.Name = "pnlUstBar";
            pnlUstBar.Padding = new Padding(24, 0, 24, 0);
            pnlUstBar.Size = new Size(1034, 58);
            pnlUstBar.TabIndex = 1;

            // lblSayfaBaslik
            lblSayfaBaslik.Dock = DockStyle.Left;
            lblSayfaBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblSayfaBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblSayfaBaslik.Location = new Point(24, 0);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(400, 58);
            lblSayfaBaslik.TabIndex = 0;
            lblSayfaBaslik.Text = "Genel Bakış";
            lblSayfaBaslik.TextAlign = ContentAlignment.MiddleLeft;

            // lblTarih
            lblTarih.Dock = DockStyle.Right;
            lblTarih.Font = new Font("Segoe UI", 9.5F);
            lblTarih.ForeColor = Color.FromArgb(100, 116, 139);
            lblTarih.Location = new Point(750, 0);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(260, 58);
            lblTarih.TabIndex = 1;
            lblTarih.Text = "Tarih";
            lblTarih.TextAlign = ContentAlignment.MiddleRight;

            // pnlIcerik
            pnlIcerik.BackColor = Color.FromArgb(241, 245, 249);
            pnlIcerik.Dock = DockStyle.Fill;
            pnlIcerik.Location = new Point(230, 58);
            pnlIcerik.Name = "pnlIcerik";
            pnlIcerik.Padding = new Padding(20);
            pnlIcerik.Size = new Size(1034, 683);
            pnlIcerik.TabIndex = 2;

            // AnaForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1264, 741);
            Controls.Add(pnlIcerik);
            Controls.Add(pnlUstBar);
            Controls.Add(pnlSolMenu);
            Font = new Font("Segoe UI", 9.5F);
            MinimumSize = new Size(1100, 680);
            Name = "AnaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "OtoFilo - Araç Kiralama Yönetim Sistemi";
            Load += AnaForm_Load;
            pnlSolMenu.ResumeLayout(false);
            pnlMenuButonlar.ResumeLayout(false);
            pnlUstBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel pnlSolMenu = null!;
        private Label lblLogo = null!;
        private Panel pnlMenuButonlar = null!;
        private Button btnGenelBakis = null!;
        private Button btnAraclar = null!;
        private Button btnMusteriler = null!;
        private Button btnKiralamalar = null!;
        private Button btnBakimlar = null!;
        private Label lblOgrenci = null!;
        private Panel pnlUstBar = null!;
        private Label lblSayfaBaslik = null!;
        private Label lblTarih = null!;
        private Panel pnlIcerik = null!;
    }
}
