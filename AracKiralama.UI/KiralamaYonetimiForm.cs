using AracKiralama.Business;
using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class KiralamaYonetimiForm : Form
    {
        private readonly AppDbContext _context = new();
        private readonly KiralamaService _kiralamaService;
        private readonly AracService _aracService;
        private readonly MusteriService _musteriService;
        private int? _seciliKiralamaId;

        public KiralamaYonetimiForm()
        {
            InitializeComponent();
            _kiralamaService = new KiralamaService(_context);
            _aracService = new AracService(_context);
            _musteriService = new MusteriService(_context);
        }

        private void KiralamaYonetimiForm_Load(object? sender, EventArgs e)
        {
            TemaYardimcisi.GridDuzenle(dgvKiralamalar);
            dtpBaslangic.Value = DateTime.Today;
            dtpBitis.Value = DateTime.Today.AddDays(3);
            VerileriYukle();
        }

        private void VerileriYukle()
        {
            cmbArac.DataSource = _aracService.MusaitAraclariGetir();
            cmbArac.DisplayMember = "TamAd";
            cmbArac.ValueMember = "Id";

            cmbMusteri.DataSource = _musteriService.TumunuGetir();
            cmbMusteri.DisplayMember = "AdSoyad";
            cmbMusteri.ValueMember = "Id";

            SeciliAracGorseliGuncelle();
            TutarHesapla();
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            var liste = _kiralamaService.TumunuGetir();
            dgvKiralamalar.DataSource = liste.Select(k => new
            {
                k.Id,
                Plaka = k.Arac?.Plaka ?? "-",
                Arac = k.Arac != null ? $"{k.Arac.Marka} {k.Arac.Model}" : "-",
                Musteri = k.Musteri?.AdSoyad ?? "-",
                Baslangic = k.BaslangicTarihi.ToString("dd.MM.yyyy"),
                Bitis = k.BitisTarihi.ToString("dd.MM.yyyy"),
                Tutar = $"{k.ToplamTutar:N2} TL",
                k.Durum
            }).ToList();

            if (dgvKiralamalar.Columns["Id"] != null)
                dgvKiralamalar.Columns["Id"]!.Visible = false;
        }

        private void cmbArac_SelectedIndexChanged(object? sender, EventArgs e)
        {
            SeciliAracGorseliGuncelle();
            TutarHesapla();
        }

        private void Tarih_ValueChanged(object? sender, EventArgs e) => TutarHesapla();

        private void SeciliAracGorseliGuncelle()
        {
            if (cmbArac.SelectedItem is Arac secili)
                pbSeciliArac.Image = TemaYardimcisi.ByteDizisindenResim(secili.Resim);
            else
                pbSeciliArac.Image = null;
        }

        private void TutarHesapla()
        {
            if (cmbArac.SelectedItem is not Arac secili)
            {
                lblTutarOzet.Text = "Müsait araç bulunmuyor.";
                return;
            }

            if (dtpBitis.Value.Date < dtpBaslangic.Value.Date)
            {
                lblTutarOzet.Text = "Bitiş tarihi başlangıçtan önce olamaz.";
                return;
            }

            int gun = Math.Max(1, (dtpBitis.Value.Date - dtpBaslangic.Value.Date).Days + 1);
            decimal toplam = gun * secili.GunlukUcret;
            lblTutarOzet.Text = $"{gun} gün × {secili.GunlukUcret:N2} TL\nToplam Tutar: {toplam:N2} TL";
        }

        private void dgvKiralamalar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _seciliKiralamaId = Convert.ToInt32(dgvKiralamalar.Rows[e.RowIndex].Cells["Id"].Value);
        }

        private void btnBaslat_Click(object? sender, EventArgs e)
        {
            if (cmbArac.SelectedValue == null || cmbMusteri.SelectedValue == null)
            {
                MessageBox.Show("Lütfen müsait bir araç ve müşteri seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kiralamaService.KiralamaBaslat(
                    (int)cmbArac.SelectedValue,
                    (int)cmbMusteri.SelectedValue,
                    dtpBaslangic.Value,
                    dtpBitis.Value,
                    txtNotlar.Text);

                MessageBox.Show("Kiralama kaydı oluşturuldu.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNotlar.Clear();
                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnTeslimAl_Click(object? sender, EventArgs e)
        {
            if (!_seciliKiralamaId.HasValue)
            {
                MessageBox.Show("Lütfen teslim alınacak kiralamayı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _kiralamaService.AraciTeslimAl(_seciliKiralamaId.Value);
                MessageBox.Show("Araç teslim alındı ve tekrar müsait duruma getirildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _seciliKiralamaId = null;
                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnIptalEt_Click(object? sender, EventArgs e)
        {
            if (!_seciliKiralamaId.HasValue)
            {
                MessageBox.Show("Lütfen iptal edilecek kiralamayı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show("Seçili kiralamayı iptal etmek istediğinize emin misiniz?", "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (onay != DialogResult.Yes) return;

            try
            {
                _kiralamaService.IptalEt(_seciliKiralamaId.Value);
                _seciliKiralamaId = null;
                VerileriYukle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
