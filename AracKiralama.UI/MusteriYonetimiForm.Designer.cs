#nullable enable
namespace AracKiralama.UI
{
    partial class MusteriYonetimiForm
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
            pnlSol = new Panel();
            dgvMusteriler = new DataGridView();
            pnlArama = new Panel();
            txtAra = new TextBox();
            pnlSag = new Panel();
            btnTemizle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnEkle = new Button();
            txtAdres = new TextBox();
            lblAdres = new Label();
            txtEhliyet = new TextBox();
            lblEhliyet = new Label();
            txtEposta = new TextBox();
            lblEposta = new Label();
            txtTelefon = new TextBox();
            lblTelefon = new Label();
            txtTc = new TextBox();
            lblTc = new Label();
            txtSoyad = new TextBox();
            lblSoyad = new Label();
            txtAd = new TextBox();
            lblAd = new Label();
            lblBaslik = new Label();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).BeginInit();
            pnlArama.SuspendLayout();
            pnlSag.SuspendLayout();
            SuspendLayout();

            // pnlSol
            pnlSol.Controls.Add(dgvMusteriler);
            pnlSol.Controls.Add(pnlArama);
            pnlSol.Dock = DockStyle.Fill;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Padding = new Padding(0, 0, 14, 0);
            pnlSol.Size = new Size(650, 680);
            pnlSol.TabIndex = 0;

            // pnlArama
            pnlArama.BackColor = Color.White;
            pnlArama.Controls.Add(txtAra);
            pnlArama.Dock = DockStyle.Top;
            pnlArama.Location = new Point(0, 0);
            pnlArama.Name = "pnlArama";
            pnlArama.Padding = new Padding(10, 8, 10, 8);
            pnlArama.Size = new Size(636, 44);
            pnlArama.TabIndex = 0;

            // txtAra
            txtAra.Dock = DockStyle.Fill;
            txtAra.Location = new Point(10, 8);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Ad, soyad, telefon veya T.C. Kimlik No ara...";
            txtAra.Size = new Size(616, 24);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;

            // dgvMusteriler
            dgvMusteriler.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMusteriler.Dock = DockStyle.Fill;
            dgvMusteriler.Location = new Point(0, 44);
            dgvMusteriler.Name = "dgvMusteriler";
            dgvMusteriler.Size = new Size(636, 636);
            dgvMusteriler.TabIndex = 1;
            dgvMusteriler.CellClick += dgvMusteriler_CellClick;

            // pnlSag
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(txtAdres);
            pnlSag.Controls.Add(lblAdres);
            pnlSag.Controls.Add(txtEhliyet);
            pnlSag.Controls.Add(lblEhliyet);
            pnlSag.Controls.Add(txtEposta);
            pnlSag.Controls.Add(lblEposta);
            pnlSag.Controls.Add(txtTelefon);
            pnlSag.Controls.Add(lblTelefon);
            pnlSag.Controls.Add(txtTc);
            pnlSag.Controls.Add(lblTc);
            pnlSag.Controls.Add(txtSoyad);
            pnlSag.Controls.Add(lblSoyad);
            pnlSag.Controls.Add(txtAd);
            pnlSag.Controls.Add(lblAd);
            pnlSag.Controls.Add(lblBaslik);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(650, 0);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(18);
            pnlSag.Size = new Size(370, 680);
            pnlSag.TabIndex = 1;

            // lblBaslik
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblBaslik.Location = new Point(18, 16);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(129, 21);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Müşteri Bilgileri";

            // lblAd & txtAd
            lblAd.Location = new Point(18, 59);
            lblAd.Name = "lblAd";
            lblAd.Size = new Size(110, 23);
            lblAd.TabIndex = 1;
            lblAd.Text = "Ad";

            txtAd.Location = new Point(135, 56);
            txtAd.Name = "txtAd";
            txtAd.Size = new Size(200, 24);
            txtAd.TabIndex = 2;

            // lblSoyad & txtSoyad
            lblSoyad.Location = new Point(18, 93);
            lblSoyad.Name = "lblSoyad";
            lblSoyad.Size = new Size(110, 23);
            lblSoyad.TabIndex = 3;
            lblSoyad.Text = "Soyad";

            txtSoyad.Location = new Point(135, 90);
            txtSoyad.Name = "txtSoyad";
            txtSoyad.Size = new Size(200, 24);
            txtSoyad.TabIndex = 4;

            // lblTc & txtTc
            lblTc.Location = new Point(18, 127);
            lblTc.Name = "lblTc";
            lblTc.Size = new Size(110, 23);
            lblTc.TabIndex = 5;
            lblTc.Text = "T.C. Kimlik No";

            txtTc.Location = new Point(135, 124);
            txtTc.MaxLength = 11;
            txtTc.Name = "txtTc";
            txtTc.Size = new Size(200, 24);
            txtTc.TabIndex = 6;

            // lblTelefon & txtTelefon
            lblTelefon.Location = new Point(18, 161);
            lblTelefon.Name = "lblTelefon";
            lblTelefon.Size = new Size(110, 23);
            lblTelefon.TabIndex = 7;
            lblTelefon.Text = "Telefon";

            txtTelefon.Location = new Point(135, 158);
            txtTelefon.Name = "txtTelefon";
            txtTelefon.Size = new Size(200, 24);
            txtTelefon.TabIndex = 8;

            // lblEposta & txtEposta
            lblEposta.Location = new Point(18, 195);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(110, 23);
            lblEposta.TabIndex = 9;
            lblEposta.Text = "E-posta";

            txtEposta.Location = new Point(135, 192);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(200, 24);
            txtEposta.TabIndex = 10;

            // lblEhliyet & txtEhliyet
            lblEhliyet.Location = new Point(18, 229);
            lblEhliyet.Name = "lblEhliyet";
            lblEhliyet.Size = new Size(110, 23);
            lblEhliyet.TabIndex = 11;
            lblEhliyet.Text = "Ehliyet No";

            txtEhliyet.Location = new Point(135, 226);
            txtEhliyet.Name = "txtEhliyet";
            txtEhliyet.Size = new Size(200, 24);
            txtEhliyet.TabIndex = 12;

            // lblAdres & txtAdres
            lblAdres.Location = new Point(18, 263);
            lblAdres.Name = "lblAdres";
            lblAdres.Size = new Size(110, 23);
            lblAdres.TabIndex = 13;
            lblAdres.Text = "Adres";

            txtAdres.Location = new Point(135, 260);
            txtAdres.Multiline = true;
            txtAdres.Name = "txtAdres";
            txtAdres.Size = new Size(200, 68);
            txtAdres.TabIndex = 14;

            // btnEkle
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(18, 342);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(76, 34);
            btnEkle.TabIndex = 15;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = false;
            btnEkle.Click += btnEkle_Click;

            // btnGuncelle
            btnGuncelle.BackColor = Color.FromArgb(37, 99, 235);
            btnGuncelle.Cursor = Cursors.Hand;
            btnGuncelle.FlatAppearance.BorderSize = 0;
            btnGuncelle.FlatStyle = FlatStyle.Flat;
            btnGuncelle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGuncelle.ForeColor = Color.White;
            btnGuncelle.Location = new Point(100, 342);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(82, 34);
            btnGuncelle.TabIndex = 16;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = false;
            btnGuncelle.Click += btnGuncelle_Click;

            // btnSil
            btnSil.BackColor = Color.FromArgb(220, 38, 38);
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(188, 342);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(68, 34);
            btnSil.TabIndex = 17;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;

            // btnTemizle
            btnTemizle.BackColor = Color.FromArgb(100, 116, 139);
            btnTemizle.Cursor = Cursors.Hand;
            btnTemizle.FlatAppearance.BorderSize = 0;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTemizle.ForeColor = Color.White;
            btnTemizle.Location = new Point(262, 342);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(76, 34);
            btnTemizle.TabIndex = 18;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;

            // MusteriYonetimiForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1020, 680);
            Controls.Add(pnlSol);
            Controls.Add(pnlSag);
            Font = new Font("Segoe UI", 9.5F);
            Name = "MusteriYonetimiForm";
            Text = "Müşteri Yönetimi";
            Load += MusteriYonetimiForm_Load;
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMusteriler).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ResumeLayout(false);
        }

        private Panel pnlSol = null!;
        private Panel pnlArama = null!;
        private TextBox txtAra = null!;
        private DataGridView dgvMusteriler = null!;
        private Panel pnlSag = null!;
        private Label lblBaslik = null!;
        private Label lblAd = null!;
        private TextBox txtAd = null!;
        private Label lblSoyad = null!;
        private TextBox txtSoyad = null!;
        private Label lblTc = null!;
        private TextBox txtTc = null!;
        private Label lblTelefon = null!;
        private TextBox txtTelefon = null!;
        private Label lblEposta = null!;
        private TextBox txtEposta = null!;
        private Label lblEhliyet = null!;
        private TextBox txtEhliyet = null!;
        private Label lblAdres = null!;
        private TextBox txtAdres = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnTemizle = null!;
    }
}
