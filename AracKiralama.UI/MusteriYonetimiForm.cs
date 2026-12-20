using AracKiralama.Business;
using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class MusteriYonetimiForm : Form
    {
        private readonly AppDbContext _context = new();
        private readonly MusteriService _musteriService;
        private int? _seciliMusteriId;

        public MusteriYonetimiForm()
        {
            InitializeComponent();
            _musteriService = new MusteriService(_context);
        }

        private void MusteriYonetimiForm_Load(object? sender, EventArgs e)
        {
            TemaYardimcisi.GridDuzenle(dgvMusteriler);
            ListeyiYenile();
        }

        private void ListeyiYenile()
        {
            string arama = txtAra.Text.Trim().ToLowerInvariant();
            var liste = _musteriService.TumunuGetir();

            if (!string.IsNullOrEmpty(arama))
            {
                liste = liste.Where(m =>
                    m.AdSoyad.ToLowerInvariant().Contains(arama) ||
                    m.TcKimlikNo.Contains(arama) ||
                    m.Telefon.Contains(arama)).ToList();
            }

            dgvMusteriler.DataSource = liste.Select(m => new
            {
                m.Id,
                m.Ad,
                m.Soyad,
                TC = m.TcKimlikNo,
                m.Telefon,
                m.EhliyetNo,
                m.Eposta
            }).ToList();

            if (dgvMusteriler.Columns["Id"] != null)
                dgvMusteriler.Columns["Id"]!.Visible = false;
        }

        private void txtAra_TextChanged(object? sender, EventArgs e) => ListeyiYenile();

        private void dgvMusteriler_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvMusteriler.Rows[e.RowIndex].Cells["Id"].Value);
            var musteri = _musteriService.IdIleGetir(id);
            if (musteri == null) return;

            _seciliMusteriId = musteri.Id;
            txtAd.Text = musteri.Ad;
            txtSoyad.Text = musteri.Soyad;
            txtTc.Text = musteri.TcKimlikNo;
            txtTelefon.Text = musteri.Telefon;
            txtEposta.Text = musteri.Eposta ?? string.Empty;
            txtEhliyet.Text = musteri.EhliyetNo;
            txtAdres.Text = musteri.Adres ?? string.Empty;
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                var musteri = FormdanMusteriOlustur(new Musteri());
                _musteriService.Ekle(musteri);
                MessageBox.Show("Müşteri kaydı eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnGuncelle_Click(object? sender, EventArgs e)
        {
            if (!_seciliMusteriId.HasValue)
            {
                MessageBox.Show("Lütfen güncellenecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var mevcut = _musteriService.IdIleGetir(_seciliMusteriId.Value);
                if (mevcut == null) return;

                FormdanMusteriOlustur(mevcut);
                _musteriService.Guncelle(mevcut);
                MessageBox.Show("Müşteri bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Temizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (!_seciliMusteriId.HasValue)
            {
                MessageBox.Show("Lütfen silinecek müşteriyi seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show(
                "Seçili müşteriyi silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                _musteriService.Sil(_seciliMusteriId.Value);
                Temizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Müşteriye ait kiralama kaydı bulunduğu için silinemedi.\n" + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e) => Temizle();

        private Musteri FormdanMusteriOlustur(Musteri hedef)
        {
            hedef.Ad = txtAd.Text.Trim();
            hedef.Soyad = txtSoyad.Text.Trim();
            hedef.TcKimlikNo = txtTc.Text.Trim();
            hedef.Telefon = txtTelefon.Text.Trim();
            hedef.Eposta = string.IsNullOrWhiteSpace(txtEposta.Text) ? null : txtEposta.Text.Trim();
            hedef.EhliyetNo = txtEhliyet.Text.Trim();
            hedef.Adres = string.IsNullOrWhiteSpace(txtAdres.Text) ? null : txtAdres.Text.Trim();
            return hedef;
        }

        private void Temizle()
        {
            _seciliMusteriId = null;
            txtAd.Clear();
            txtSoyad.Clear();
            txtTc.Clear();
            txtTelefon.Clear();
            txtEposta.Clear();
            txtEhliyet.Clear();
            txtAdres.Clear();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
