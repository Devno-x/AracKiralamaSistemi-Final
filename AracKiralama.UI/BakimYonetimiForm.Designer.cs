#nullable enable
namespace AracKiralama.UI
{
    partial class BakimYonetimiForm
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
            dgvBakimlar = new DataGridView();
            pnlAlt = new Panel();
            btnTamamla = new Button();
            btnSil = new Button();
            pnlSag = new Panel();
            btnKaydet = new Button();
            chkTamamlandi = new CheckBox();
            txtAciklama = new TextBox();
            lblAciklama = new Label();
            nudMaliyet = new NumericUpDown();
            lblMaliyet = new Label();
            txtServis = new TextBox();
            lblServis = new Label();
            dtpTarih = new DateTimePicker();
            lblTarih = new Label();
            cmbArac = new ComboBox();
            lblArac = new Label();
            lblBaslik = new Label();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBakimlar).BeginInit();
            pnlAlt.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaliyet).BeginInit();
            SuspendLayout();

            // pnlSol
            pnlSol.Controls.Add(dgvBakimlar);
            pnlSol.Controls.Add(pnlAlt);
            pnlSol.Dock = DockStyle.Fill;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Padding = new Padding(0, 0, 14, 0);
            pnlSol.Size = new Size(650, 680);
            pnlSol.TabIndex = 0;

            // dgvBakimlar
            dgvBakimlar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBakimlar.Dock = DockStyle.Fill;
            dgvBakimlar.Location = new Point(0, 0);
            dgvBakimlar.Name = "dgvBakimlar";
            dgvBakimlar.Size = new Size(636, 628);
            dgvBakimlar.TabIndex = 0;
            dgvBakimlar.CellClick += dgvBakimlar_CellClick;

            // pnlAlt
            pnlAlt.BackColor = Color.White;
            pnlAlt.Controls.Add(btnTamamla);
            pnlAlt.Controls.Add(btnSil);
            pnlAlt.Dock = DockStyle.Bottom;
            pnlAlt.Location = new Point(0, 628);
            pnlAlt.Name = "pnlAlt";
            pnlAlt.Size = new Size(636, 52);
            pnlAlt.TabIndex = 1;

            // btnTamamla
            btnTamamla.BackColor = Color.FromArgb(22, 163, 74);
            btnTamamla.Cursor = Cursors.Hand;
            btnTamamla.FlatAppearance.BorderSize = 0;
            btnTamamla.FlatStyle = FlatStyle.Flat;
            btnTamamla.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTamamla.ForeColor = Color.White;
            btnTamamla.Location = new Point(12, 9);
            btnTamamla.Name = "btnTamamla";
            btnTamamla.Size = new Size(150, 34);
            btnTamamla.TabIndex = 0;
            btnTamamla.Text = "Bakımı Tamamla";
            btnTamamla.UseVisualStyleBackColor = false;
            btnTamamla.Click += btnTamamla_Click;

            // btnSil
            btnSil.BackColor = Color.FromArgb(220, 38, 38);
            btnSil.Cursor = Cursors.Hand;
            btnSil.FlatAppearance.BorderSize = 0;
            btnSil.FlatStyle = FlatStyle.Flat;
            btnSil.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSil.ForeColor = Color.White;
            btnSil.Location = new Point(172, 9);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(100, 34);
            btnSil.TabIndex = 1;
            btnSil.Text = "Kaydı Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;

            // pnlSag
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnKaydet);
            pnlSag.Controls.Add(chkTamamlandi);
            pnlSag.Controls.Add(txtAciklama);
            pnlSag.Controls.Add(lblAciklama);
            pnlSag.Controls.Add(nudMaliyet);
            pnlSag.Controls.Add(lblMaliyet);
            pnlSag.Controls.Add(txtServis);
            pnlSag.Controls.Add(lblServis);
            pnlSag.Controls.Add(dtpTarih);
            pnlSag.Controls.Add(lblTarih);
            pnlSag.Controls.Add(cmbArac);
            pnlSag.Controls.Add(lblArac);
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
            lblBaslik.Size = new Size(155, 21);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Bakım Kaydı Ekle";

            // lblArac & cmbArac
            lblArac.Location = new Point(18, 59);
            lblArac.Name = "lblArac";
            lblArac.Size = new Size(105, 23);
            lblArac.TabIndex = 1;
            lblArac.Text = "Araç";

            cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArac.Location = new Point(130, 56);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(205, 23);
            cmbArac.TabIndex = 2;

            // lblTarih & dtpTarih
            lblTarih.Location = new Point(18, 95);
            lblTarih.Name = "lblTarih";
            lblTarih.Size = new Size(105, 23);
            lblTarih.TabIndex = 3;
            lblTarih.Text = "Bakım Tarihi";

            dtpTarih.Format = DateTimePickerFormat.Short;
            dtpTarih.Location = new Point(130, 92);
            dtpTarih.Name = "dtpTarih";
            dtpTarih.Size = new Size(205, 24);
            dtpTarih.TabIndex = 4;

            // lblServis & txtServis
            lblServis.Location = new Point(18, 131);
            lblServis.Name = "lblServis";
            lblServis.Size = new Size(105, 23);
            lblServis.TabIndex = 5;
            lblServis.Text = "Servis Adı";

            txtServis.Location = new Point(130, 128);
            txtServis.Name = "txtServis";
            txtServis.Size = new Size(205, 24);
            txtServis.TabIndex = 6;

            // lblMaliyet & nudMaliyet
            lblMaliyet.Location = new Point(18, 167);
            lblMaliyet.Name = "lblMaliyet";
            lblMaliyet.Size = new Size(105, 23);
            lblMaliyet.TabIndex = 7;
            lblMaliyet.Text = "Maliyet (TL)";

            nudMaliyet.DecimalPlaces = 2;
            nudMaliyet.Increment = new decimal(new int[] { 100, 0, 0, 0 });
            nudMaliyet.Location = new Point(130, 164);
            nudMaliyet.Maximum = new decimal(new int[] { 500000, 0, 0, 0 });
            nudMaliyet.Name = "nudMaliyet";
            nudMaliyet.Size = new Size(205, 24);
            nudMaliyet.TabIndex = 8;

            // lblAciklama & txtAciklama
            lblAciklama.Location = new Point(18, 206);
            lblAciklama.Name = "lblAciklama";
            lblAciklama.Size = new Size(105, 23);
            lblAciklama.TabIndex = 9;
            lblAciklama.Text = "Açıklama";

            txtAciklama.Location = new Point(130, 203);
            txtAciklama.Multiline = true;
            txtAciklama.Name = "txtAciklama";
            txtAciklama.Size = new Size(205, 72);
            txtAciklama.TabIndex = 10;

            // chkTamamlandi
            chkTamamlandi.AutoSize = true;
            chkTamamlandi.Location = new Point(18, 290);
            chkTamamlandi.Name = "chkTamamlandi";
            chkTamamlandi.Size = new Size(289, 21);
            chkTamamlandi.TabIndex = 11;
            chkTamamlandi.Text = "Bakım tamamlandı (araç müsait kalsın)";
            chkTamamlandi.UseVisualStyleBackColor = true;

            // btnKaydet
            btnKaydet.BackColor = Color.FromArgb(37, 99, 235);
            btnKaydet.Cursor = Cursors.Hand;
            btnKaydet.FlatAppearance.BorderSize = 0;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(18, 328);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(317, 38);
            btnKaydet.TabIndex = 12;
            btnKaydet.Text = "Bakım Kaydı Oluştur";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;

            // BakimYonetimiForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1020, 680);
            Controls.Add(pnlSol);
            Controls.Add(pnlSag);
            Font = new Font("Segoe UI", 9.5F);
            Name = "BakimYonetimiForm";
            Text = "Bakım Yönetimi";
            Load += BakimYonetimiForm_Load;
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBakimlar).EndInit();
            pnlAlt.ResumeLayout(false);
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMaliyet).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlSol = null!;
        private DataGridView dgvBakimlar = null!;
        private Panel pnlAlt = null!;
        private Button btnTamamla = null!;
        private Button btnSil = null!;
        private Panel pnlSag = null!;
        private Label lblBaslik = null!;
        private Label lblArac = null!;
        private ComboBox cmbArac = null!;
        private Label lblTarih = null!;
        private DateTimePicker dtpTarih = null!;
        private Label lblServis = null!;
        private TextBox txtServis = null!;
        private Label lblMaliyet = null!;
        private NumericUpDown nudMaliyet = null!;
        private Label lblAciklama = null!;
        private TextBox txtAciklama = null!;
        private CheckBox chkTamamlandi = null!;
        private Button btnKaydet = null!;
    }
}
