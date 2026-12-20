#nullable enable
namespace AracKiralama.UI
{
    partial class KiralamaYonetimiForm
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
            dgvKiralamalar = new DataGridView();
            pnlIslemBar = new Panel();
            btnIptalEt = new Button();
            btnTeslimAl = new Button();
            pnlSag = new Panel();
            btnBaslat = new Button();
            lblTutarOzet = new Label();
            txtNotlar = new TextBox();
            lblNot = new Label();
            dtpBitis = new DateTimePicker();
            lblBitis = new Label();
            dtpBaslangic = new DateTimePicker();
            lblBaslangic = new Label();
            cmbMusteri = new ComboBox();
            lblMusteri = new Label();
            cmbArac = new ComboBox();
            lblArac = new Label();
            pbSeciliArac = new PictureBox();
            lblBaslik = new Label();
            pnlSol.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).BeginInit();
            pnlIslemBar.SuspendLayout();
            pnlSag.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbSeciliArac).BeginInit();
            SuspendLayout();

            // pnlSol
            pnlSol.Controls.Add(dgvKiralamalar);
            pnlSol.Controls.Add(pnlIslemBar);
            pnlSol.Dock = DockStyle.Fill;
            pnlSol.Location = new Point(0, 0);
            pnlSol.Name = "pnlSol";
            pnlSol.Padding = new Padding(0, 0, 14, 0);
            pnlSol.Size = new Size(650, 680);
            pnlSol.TabIndex = 0;

            // dgvKiralamalar
            dgvKiralamalar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvKiralamalar.Dock = DockStyle.Fill;
            dgvKiralamalar.Location = new Point(0, 0);
            dgvKiralamalar.Name = "dgvKiralamalar";
            dgvKiralamalar.Size = new Size(636, 628);
            dgvKiralamalar.TabIndex = 0;
            dgvKiralamalar.CellClick += dgvKiralamalar_CellClick;

            // pnlIslemBar
            pnlIslemBar.BackColor = Color.White;
            pnlIslemBar.Controls.Add(btnIptalEt);
            pnlIslemBar.Controls.Add(btnTeslimAl);
            pnlIslemBar.Dock = DockStyle.Bottom;
            pnlIslemBar.Location = new Point(0, 628);
            pnlIslemBar.Name = "pnlIslemBar";
            pnlIslemBar.Padding = new Padding(12, 8, 12, 8);
            pnlIslemBar.Size = new Size(636, 52);
            pnlIslemBar.TabIndex = 1;

            // btnTeslimAl
            btnTeslimAl.BackColor = Color.FromArgb(22, 163, 74);
            btnTeslimAl.Cursor = Cursors.Hand;
            btnTeslimAl.FlatAppearance.BorderSize = 0;
            btnTeslimAl.FlatStyle = FlatStyle.Flat;
            btnTeslimAl.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnTeslimAl.ForeColor = Color.White;
            btnTeslimAl.Location = new Point(12, 9);
            btnTeslimAl.Name = "btnTeslimAl";
            btnTeslimAl.Size = new Size(145, 34);
            btnTeslimAl.TabIndex = 0;
            btnTeslimAl.Text = "Aracı Teslim Al";
            btnTeslimAl.UseVisualStyleBackColor = false;
            btnTeslimAl.Click += btnTeslimAl_Click;

            // btnIptalEt
            btnIptalEt.BackColor = Color.FromArgb(220, 38, 38);
            btnIptalEt.Cursor = Cursors.Hand;
            btnIptalEt.FlatAppearance.BorderSize = 0;
            btnIptalEt.FlatStyle = FlatStyle.Flat;
            btnIptalEt.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnIptalEt.ForeColor = Color.White;
            btnIptalEt.Location = new Point(168, 9);
            btnIptalEt.Name = "btnIptalEt";
            btnIptalEt.Size = new Size(160, 34);
            btnIptalEt.TabIndex = 1;
            btnIptalEt.Text = "Kiralamayı İptal Et";
            btnIptalEt.UseVisualStyleBackColor = false;
            btnIptalEt.Click += btnIptalEt_Click;

            // pnlSag
            pnlSag.BackColor = Color.White;
            pnlSag.Controls.Add(btnBaslat);
            pnlSag.Controls.Add(lblTutarOzet);
            pnlSag.Controls.Add(txtNotlar);
            pnlSag.Controls.Add(lblNot);
            pnlSag.Controls.Add(dtpBitis);
            pnlSag.Controls.Add(lblBitis);
            pnlSag.Controls.Add(dtpBaslangic);
            pnlSag.Controls.Add(lblBaslangic);
            pnlSag.Controls.Add(cmbMusteri);
            pnlSag.Controls.Add(lblMusteri);
            pnlSag.Controls.Add(cmbArac);
            pnlSag.Controls.Add(lblArac);
            pnlSag.Controls.Add(pbSeciliArac);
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
            lblBaslik.Size = new Size(165, 21);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "Yeni Kiralama İşlemi";

            // pbSeciliArac
            pbSeciliArac.BackColor = Color.FromArgb(248, 250, 252);
            pbSeciliArac.BorderStyle = BorderStyle.FixedSingle;
            pbSeciliArac.Location = new Point(18, 50);
            pbSeciliArac.Name = "pbSeciliArac";
            pbSeciliArac.Size = new Size(320, 120);
            pbSeciliArac.SizeMode = PictureBoxSizeMode.Zoom;
            pbSeciliArac.TabIndex = 1;
            pbSeciliArac.TabStop = false;

            // lblArac & cmbArac
            lblArac.Location = new Point(18, 189);
            lblArac.Name = "lblArac";
            lblArac.Size = new Size(105, 23);
            lblArac.TabIndex = 2;
            lblArac.Text = "Müsait Araç";

            cmbArac.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArac.FormattingEnabled = true;
            cmbArac.Location = new Point(130, 186);
            cmbArac.Name = "cmbArac";
            cmbArac.Size = new Size(205, 24);
            cmbArac.TabIndex = 3;
            cmbArac.SelectedIndexChanged += cmbArac_SelectedIndexChanged;

            // lblMusteri & cmbMusteri
            lblMusteri.Location = new Point(18, 225);
            lblMusteri.Name = "lblMusteri";
            lblMusteri.Size = new Size(105, 23);
            lblMusteri.TabIndex = 4;
            lblMusteri.Text = "Müşteri";

            cmbMusteri.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMusteri.FormattingEnabled = true;
            cmbMusteri.Location = new Point(130, 222);
            cmbMusteri.Name = "cmbMusteri";
            cmbMusteri.Size = new Size(205, 24);
            cmbMusteri.TabIndex = 5;

            // lblBaslangic & dtpBaslangic
            lblBaslangic.Location = new Point(18, 261);
            lblBaslangic.Name = "lblBaslangic";
            lblBaslangic.Size = new Size(105, 23);
            lblBaslangic.TabIndex = 6;
            lblBaslangic.Text = "Başlangıç";

            dtpBaslangic.Format = DateTimePickerFormat.Short;
            dtpBaslangic.Location = new Point(130, 258);
            dtpBaslangic.Name = "dtpBaslangic";
            dtpBaslangic.Size = new Size(205, 24);
            dtpBaslangic.TabIndex = 7;
            dtpBaslangic.ValueChanged += Tarih_ValueChanged;

            // lblBitis & dtpBitis
            lblBitis.Location = new Point(18, 297);
            lblBitis.Name = "lblBitis";
            lblBitis.Size = new Size(105, 23);
            lblBitis.TabIndex = 8;
            lblBitis.Text = "Bitiş";

            dtpBitis.Format = DateTimePickerFormat.Short;
            dtpBitis.Location = new Point(130, 294);
            dtpBitis.Name = "dtpBitis";
            dtpBitis.Size = new Size(205, 24);
            dtpBitis.TabIndex = 9;
            dtpBitis.ValueChanged += Tarih_ValueChanged;

            // lblNot & txtNotlar
            lblNot.Location = new Point(18, 333);
            lblNot.Name = "lblNot";
            lblNot.Size = new Size(105, 23);
            lblNot.TabIndex = 10;
            lblNot.Text = "Notlar";

            txtNotlar.Location = new Point(130, 330);
            txtNotlar.Multiline = true;
            txtNotlar.Name = "txtNotlar";
            txtNotlar.Size = new Size(205, 58);
            txtNotlar.TabIndex = 11;

            // lblTutarOzet
            lblTutarOzet.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTutarOzet.ForeColor = Color.FromArgb(37, 99, 235);
            lblTutarOzet.Location = new Point(18, 402);
            lblTutarOzet.Name = "lblTutarOzet";
            lblTutarOzet.Size = new Size(320, 46);
            lblTutarOzet.TabIndex = 12;
            lblTutarOzet.Text = "Toplam Tutar: -";

            // btnBaslat
            btnBaslat.BackColor = Color.FromArgb(37, 99, 235);
            btnBaslat.Cursor = Cursors.Hand;
            btnBaslat.FlatAppearance.BorderSize = 0;
            btnBaslat.FlatStyle = FlatStyle.Flat;
            btnBaslat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBaslat.ForeColor = Color.White;
            btnBaslat.Location = new Point(18, 458);
            btnBaslat.Name = "btnBaslat";
            btnBaslat.Size = new Size(320, 38);
            btnBaslat.TabIndex = 13;
            btnBaslat.Text = "Kiralama Başlat";
            btnBaslat.UseVisualStyleBackColor = false;
            btnBaslat.Click += btnBaslat_Click;

            // KiralamaYonetimiForm
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(241, 245, 249);
            ClientSize = new Size(1020, 680);
            Controls.Add(pnlSol);
            Controls.Add(pnlSag);
            Font = new Font("Segoe UI", 9.5F);
            Name = "KiralamaYonetimiForm";
            Text = "Kiralama İşlemleri";
            Load += KiralamaYonetimiForm_Load;
            pnlSol.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvKiralamalar).EndInit();
            pnlIslemBar.ResumeLayout(false);
            pnlSag.ResumeLayout(false);
            pnlSag.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pbSeciliArac).EndInit();
            ResumeLayout(false);
        }

        private Panel pnlSol = null!;
        private DataGridView dgvKiralamalar = null!;
        private Panel pnlIslemBar = null!;
        private Button btnTeslimAl = null!;
        private Button btnIptalEt = null!;
        private Panel pnlSag = null!;
        private Label lblBaslik = null!;
        private PictureBox pbSeciliArac = null!;
        private Label lblArac = null!;
        private ComboBox cmbArac = null!;
        private Label lblMusteri = null!;
        private ComboBox cmbMusteri = null!;
        private Label lblBaslangic = null!;
        private DateTimePicker dtpBaslangic = null!;
        private Label lblBitis = null!;
        private DateTimePicker dtpBitis = null!;
        private Label lblNot = null!;
        private TextBox txtNotlar = null!;
        private Label lblTutarOzet = null!;
        private Button btnBaslat = null!;
    }
}
