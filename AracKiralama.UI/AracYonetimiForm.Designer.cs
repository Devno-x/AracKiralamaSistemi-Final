#nullable enable
namespace AracKiralama.UI
{
    partial class AracYonetimiForm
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
            dgvAraclar = new DataGridView();
            pnlArama = new Panel();
            txtAra = new TextBox();
            pnlSag = new Panel();
            btnTemizle = new Button();
            btnSil = new Button();
            btnGuncelle = new Button();
            btnEkle = new Button();
            cmbDurum = new ComboBox();
            lblDurum = new Label();
            nudUcret = new NumericUpDown();
            lblUcret = new Label();
            nudKm = new NumericUpDown();
            lblKm = new Label();
            cmbVites = new ComboBox();
            lblVites = new Label();
            cmbYakit = new ComboBox();
            lblYakit = new Label();
            cmbKategori = new ComboBox();
            lblKategori = new Label();
            txtRenk = new TextBox();
            lblRenk = new Label();
            nudYil = new NumericUpDown();
            lblYil = new Label();
            txtModel = new TextBox();
            lblModel = new Label();
            txtMarka = new TextBox();
            lblMarka = new Label();
            txtPlaka = new TextBox();
            lblPlaka = new Label();
            btnResimSil = new Button();
            btnResimSec = new Button();
            pbResim = new PictureBox();
            lblFormBaslik = new Label();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).BeginInit();
            pnlArama.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudUcret).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudKm).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYil).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbResim).BeginInit();
            SuspendLayout();

            // pnlSol
            pnlSol.Controls.Add(dgvAraclar);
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
            txtAra.PlaceholderText = "Plaka, marka veya model ara...";
            txtAra.Size = new Size(616, 24);
            txtAra.TabIndex = 0;
            txtAra.TextChanged += txtAra_TextChanged;

            // dgvAraclar
            dgvAraclar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAraclar.Dock = DockStyle.Fill;
            dgvAraclar.Location = new Point(0, 44);
            dgvAraclar.Name = "dgvAraclar";
            dgvAraclar.Size = new Size(636, 636);
            dgvAraclar.TabIndex = 1;
            dgvAraclar.CellClick += dgvAraclar_CellClick;

            // pnlSag
            pnlSag.AutoScroll = true;
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnTemizle);
            pnlSag.Controls.Add(btnSil);
            pnlSag.Controls.Add(btnGuncelle);
            pnlSag.Controls.Add(btnEkle);
            pnlSag.Controls.Add(cmbDurum);
            pnlSag.Controls.Add(lblDurum);
            pnlSag.Controls.Add(nudUcret);
            pnlSag.Controls.Add(lblUcret);
            pnlSag.Controls.Add(nudKm);
            pnlSag.Controls.Add(lblKm);
            pnlSag.Controls.Add(cmbVites);
            pnlSag.Controls.Add(lblVites);
            pnlSag.Controls.Add(cmbYakit);
            pnlSag.Controls.Add(lblYakit);
            pnlSag.Controls.Add(cmbKategori);
            pnlSag.Controls.Add(lblKategori);
            pnlSag.Controls.Add(txtRenk);
            pnlSag.Controls.Add(lblRenk);
            pnlSag.Controls.Add(nudYil);
            pnlSag.Controls.Add(lblYil);
            pnlSag.Controls.Add(txtModel);
            pnlSag.Controls.Add(lblModel);
            pnlSag.Controls.Add(txtMarka);
            pnlSag.Controls.Add(lblMarka);
            pnlSag.Controls.Add(txtPlaka);
            pnlSag.Controls.Add(lblPlaka);
            pnlSag.Controls.Add(btnResimSil);
            pnlSag.Controls.Add(btnResimSec);
            pnlSag.Controls.Add(pbResim);
            pnlSag.Controls.Add(lblFormBaslik);
            pnlSag.Dock = DockStyle.Right;
            pnlSag.Location = new Point(650, 0);
            pnlSag.Name = "pnlSag";
            pnlSag.Padding = new Padding(18);
            pnlSag.Size = new Size(370, 680);
            pnlSag.TabIndex = 1;

            // lblFormBaslik
            lblFormBaslik.AutoSize = true;
            lblFormBaslik.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblFormBaslik.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormBaslik.Location = new Point(18, 14);
            lblFormBaslik.Name = "lblFormBaslik";
            lblFormBaslik.Size = new Size(109, 21);
            lblFormBaslik.TabIndex = 0;
            lblFormBaslik.Text = "Araç Bilgileri";

            // pbResim
            pbResim.BackColor = Color.FromArgb(248, 250, 252);
            pbResim.BorderStyle = BorderStyle.FixedSingle;
            pbResim.Location = new Point(18, 46);
            pbResim.Name = "pbResim";
            pbResim.Size = new Size(320, 130);
            pbResim.SizeMode = PictureBoxSizeMode.Zoom;
            pbResim.TabIndex = 1;
            pbResim.TabStop = false;

            // btnResimSec
            btnResimSec.BackColor = Color.FromArgb(37, 99, 235);
            btnResimSec.Cursor = Cursors.Hand;
            btnResimSec.FlatAppearance.BorderSize = 0;
            btnResimSec.FlatStyle = FlatStyle.Flat;
            btnResimSec.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResimSec.ForeColor = Color.White;
            btnResimSec.Location = new Point(18, 182);
            btnResimSec.Name = "btnResimSec";
            btnResimSec.Size = new Size(155, 30);
            btnResimSec.TabIndex = 2;
            btnResimSec.Text = "Resim Seç";
            btnResimSec.UseVisualStyleBackColor = false;
            btnResimSec.Click += btnResimSec_Click;

            // btnResimSil
            btnResimSil.BackColor = Color.FromArgb(100, 116, 139);
            btnResimSil.Cursor = Cursors.Hand;
            btnResimSil.FlatAppearance.BorderSize = 0;
            btnResimSil.FlatStyle = FlatStyle.Flat;
            btnResimSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnResimSil.ForeColor = Color.White;
            btnResimSil.Location = new Point(183, 182);
            btnResimSil.Name = "btnResimSil";
            btnResimSil.Size = new Size(155, 30);
            btnResimSil.TabIndex = 3;
            btnResimSil.Text = "Resmi Kaldır";
            btnResimSil.UseVisualStyleBackColor = false;
            btnResimSil.Click += btnResimSil_Click;

            // lblPlaka & txtPlaka
            lblPlaka.Location = new Point(18, 227);
            lblPlaka.Name = "lblPlaka";
            lblPlaka.Size = new Size(110, 23);
            lblPlaka.TabIndex = 4;
            lblPlaka.Text = "Plaka";

            txtPlaka.Location = new Point(135, 224);
            txtPlaka.Name = "txtPlaka";
            txtPlaka.Size = new Size(200, 24);
            txtPlaka.TabIndex = 5;

            // lblMarka & txtMarka
            lblMarka.Location = new Point(18, 259);
            lblMarka.Name = "lblMarka";
            lblMarka.Size = new Size(110, 23);
            lblMarka.TabIndex = 6;
            lblMarka.Text = "Marka";

            txtMarka.Location = new Point(135, 256);
            txtMarka.Name = "txtMarka";
            txtMarka.Size = new Size(200, 24);
            txtMarka.TabIndex = 7;

            // lblModel & txtModel
            lblModel.Location = new Point(18, 291);
            lblModel.Name = "lblModel";
            lblModel.Size = new Size(110, 23);
            lblModel.TabIndex = 8;
            lblModel.Text = "Model";

            txtModel.Location = new Point(135, 288);
            txtModel.Name = "txtModel";
            txtModel.Size = new Size(200, 24);
            txtModel.TabIndex = 9;

            // lblYil & nudYil
            lblYil.Location = new Point(18, 323);
            lblYil.Name = "lblYil";
            lblYil.Size = new Size(110, 23);
            lblYil.TabIndex = 10;
            lblYil.Text = "Model Yılı";

            nudYil.Location = new Point(135, 320);
            nudYil.Maximum = new decimal(new int[] { 2030, 0, 0, 0 });
            nudYil.Minimum = new decimal(new int[] { 1990, 0, 0, 0 });
            nudYil.Name = "nudYil";
            nudYil.Size = new Size(200, 24);
            nudYil.TabIndex = 11;
            nudYil.Value = new decimal(new int[] { 2025, 0, 0, 0 });

            // lblRenk & txtRenk
            lblRenk.Location = new Point(18, 355);
            lblRenk.Name = "lblRenk";
            lblRenk.Size = new Size(110, 23);
            lblRenk.TabIndex = 12;
            lblRenk.Text = "Renk";

            txtRenk.Location = new Point(135, 352);
            txtRenk.Name = "txtRenk";
            txtRenk.Size = new Size(200, 24);
            txtRenk.TabIndex = 13;

            // lblKategori & cmbKategori
            lblKategori.Location = new Point(18, 387);
            lblKategori.Name = "lblKategori";
            lblKategori.Size = new Size(110, 23);
            lblKategori.TabIndex = 14;
            lblKategori.Text = "Kategori";

            cmbKategori.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(135, 384);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(200, 24);
            cmbKategori.TabIndex = 15;

            // lblYakit & cmbYakit
            lblYakit.Location = new Point(18, 419);
            lblYakit.Name = "lblYakit";
            lblYakit.Size = new Size(110, 23);
            lblYakit.TabIndex = 16;
            lblYakit.Text = "Yakıt Türü";

            cmbYakit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbYakit.FormattingEnabled = true;
            cmbYakit.Items.AddRange(new object[] { "Benzin", "Dizel", "Hibrit", "Elektrik", "LPG" });
            cmbYakit.Location = new Point(135, 416);
            cmbYakit.Name = "cmbYakit";
            cmbYakit.Size = new Size(200, 24);
            cmbYakit.TabIndex = 17;

            // lblVites & cmbVites
            lblVites.Location = new Point(18, 451);
            lblVites.Name = "lblVites";
            lblVites.Size = new Size(110, 23);
            lblVites.TabIndex = 18;
            lblVites.Text = "Vites";

            cmbVites.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbVites.FormattingEnabled = true;
            cmbVites.Items.AddRange(new object[] { "Otomatik", "Manuel" });
            cmbVites.Location = new Point(135, 448);
            cmbVites.Name = "cmbVites";
            cmbVites.Size = new Size(200, 24);
            cmbVites.TabIndex = 19;

            // lblKm & nudKm
            lblKm.Location = new Point(18, 483);
            lblKm.Name = "lblKm";
            lblKm.Size = new Size(110, 23);
            lblKm.TabIndex = 20;
            lblKm.Text = "Kilometre";

            nudKm.Increment = new decimal(new int[] { 500, 0, 0, 0 });
            nudKm.Location = new Point(135, 480);
            nudKm.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            nudKm.Name = "nudKm";
            nudKm.Size = new Size(200, 24);
            nudKm.TabIndex = 21;

            // lblUcret & nudUcret
            lblUcret.Location = new Point(18, 515);
            lblUcret.Name = "lblUcret";
            lblUcret.Size = new Size(110, 23);
            lblUcret.TabIndex = 22;
            lblUcret.Text = "Günlük Ücret";

            nudUcret.DecimalPlaces = 2;
            nudUcret.Increment = new decimal(new int[] { 50, 0, 0, 0 });
            nudUcret.Location = new Point(135, 512);
            nudUcret.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudUcret.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            nudUcret.Name = "nudUcret";
            nudUcret.Size = new Size(200, 24);
            nudUcret.TabIndex = 23;
            nudUcret.Value = new decimal(new int[] { 1500, 0, 0, 0 });

            // lblDurum & cmbDurum
            lblDurum.Location = new Point(18, 547);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(110, 23);
            lblDurum.TabIndex = 24;
            lblDurum.Text = "Durum";

            cmbDurum.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDurum.FormattingEnabled = true;
            cmbDurum.Location = new Point(135, 544);
            cmbDurum.Name = "cmbDurum";
            cmbDurum.Size = new Size(200, 24);
            cmbDurum.TabIndex = 25;

            // btnEkle
            btnEkle.BackColor = Color.FromArgb(22, 163, 74);
            btnEkle.Cursor = Cursors.Hand;
            btnEkle.FlatAppearance.BorderSize = 0;
            btnEkle.FlatStyle = FlatStyle.Flat;
            btnEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEkle.ForeColor = Color.White;
            btnEkle.Location = new Point(18, 586);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(76, 34);
            btnEkle.TabIndex = 26;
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
            btnGuncelle.Location = new Point(100, 586);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(82, 34);
            btnGuncelle.TabIndex = 27;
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
            btnSil.Location = new Point(188, 586);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(68, 34);
            btnSil.TabIndex = 28;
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
            btnTemizle.Location = new Point(262, 586);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(76, 34);
            btnTemizle.TabIndex = 29;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;
            btnTemizle.Click += btnTemizle_Click;

            // AracYonetimiForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1020, 680);
            Controls.Add(pnlSol);
            Controls.Add(pnlSag);
            Font = new Font("Segoe UI", 9.5F);
            Name = "AracYonetimiForm";
            Text = "Araç Yönetimi";
            Load += AracYonetimiForm_Load;
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAraclar).EndInit();
            pnlArama.ResumeLayout(false);
            pnlArama.PerformLayout();
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudUcret).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudKm).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYil).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbResim).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlSol = null!;
        private Panel pnlArama = null!;
        private TextBox txtAra = null!;
        private DataGridView dgvAraclar = null!;
        private Panel pnlSag = null!;
        private Label lblFormBaslik = null!;
        private PictureBox pbResim = null!;
        private Button btnResimSec = null!;
        private Button btnResimSil = null!;
        private Label lblPlaka = null!;
        private TextBox txtPlaka = null!;
        private Label lblMarka = null!;
        private TextBox txtMarka = null!;
        private Label lblModel = null!;
        private TextBox txtModel = null!;
        private Label lblYil = null!;
        private NumericUpDown nudYil = null!;
        private Label lblRenk = null!;
        private TextBox txtRenk = null!;
        private Label lblKategori = null!;
        private ComboBox cmbKategori = null!;
        private Label lblYakit = null!;
        private ComboBox cmbYakit = null!;
        private Label lblVites = null!;
        private ComboBox cmbVites = null!;
        private Label lblKm = null!;
        private NumericUpDown nudKm = null!;
        private Label lblUcret = null!;
        private NumericUpDown nudUcret = null!;
        private Label lblDurum = null!;
        private ComboBox cmbDurum = null!;
        private Button btnEkle = null!;
        private Button btnGuncelle = null!;
        private Button btnSil = null!;
        private Button btnTemizle = null!;
    }
}
