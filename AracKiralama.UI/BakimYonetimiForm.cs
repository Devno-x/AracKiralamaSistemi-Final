using AracKiralama.Business;
using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class BakimYonetimiForm : Form
    {
        private readonly AppDbContext _context = new();
        private readonly BakimService _bakimService;
        private readonly AracService _aracService;

        private int? _seciliBakimId;

        public BakimYonetimiForm()
        {
            InitializeComponent();
            _bakimService = new BakimService(_context);
            _aracService = new AracService(_context);
        }

        private void BakimYonetimiForm_Load(object? sender, EventArgs e)
        {
            TemaYardimcisi.GridDuzenle(dgvBakimlar);
            AraclariYukle();
            ListeyiYenile();
        }

        private void AraclariYukle()
        {
            cmbArac.DataSource = _aracService.TumunuGetir();
            cmbArac.DisplayMember = "TamAd";
            cmbArac.ValueMember = "Id";
        }

        private void ListeyiYenile()
        {
            var liste = _bakimService.TumunuGetir();
            dgvBakimlar.DataSource = liste.Select(b => new
            {
                b.Id,
                Plaka = b.Arac?.Plaka ?? "-",
                Arac = b.Arac != null ? $"{b.Arac.Marka} {b.Arac.Model}" : "-",
                Tarih = b.BakimTarihi.ToString("dd.MM.yyyy"),
                b.ServisAdi,
                Maliyet = $"{b.Maliyet:N2} TL",
                Durum = b.Tamamlandi ? "Tamamlandı" : "Devam Ediyor",
                b.Aciklama
            }).ToList();

            if (dgvBakimlar.Columns["Id"] != null)
                dgvBakimlar.Columns["Id"]!.Visible = false;
        }

        private void dgvBakimlar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            _seciliBakimId = Convert.ToInt32(dgvBakimlar.Rows[e.RowIndex].Cells["Id"].Value);
        }

        private void btnKaydet_Click(object? sender, EventArgs e)
        {
            if (cmbArac.SelectedValue == null)
            {
                MessageBox.Show("Lütfen bir araç seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var kayit = new BakimKaydi
                {
                    AracId = (int)cmbArac.SelectedValue,
                    BakimTarihi = dtpTarih.Value.Date,
                    ServisAdi = txtServis.Text.Trim(),
                    Maliyet = nudMaliyet.Value,
                    Aciklama = txtAciklama.Text.Trim(),
                    Tamamlandi = chkTamamlandi.Checked
                };

                _bakimService.BakimEkle(kayit);
                MessageBox.Show("Bakım kaydı oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTamamla_Click(object? sender, EventArgs e)
        {
            if (!_seciliBakimId.HasValue)
            {
                MessageBox.Show("Lütfen tamamlanacak bakım kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _bakimService.BakimiTamamla(_seciliBakimId.Value);
                MessageBox.Show("Bakım tamamlandı, araç müsait duruma geçirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _seciliBakimId = null;
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (!_seciliBakimId.HasValue)
            {
                MessageBox.Show("Lütfen silinecek bakım kaydını seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili bakım kaydını silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                _bakimService.Sil(_seciliBakimId.Value);
                _seciliBakimId = null;
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Temizle()
        {
            txtServis.Clear();
            txtAciklama.Clear();
            nudMaliyet.Value = 0;
            chkTamamlandi.Checked = false;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
