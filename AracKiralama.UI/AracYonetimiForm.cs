using AracKiralama.Business;
using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class AracYonetimiForm : Form
    {
        private readonly AppDbContext _context = new();
        private readonly AracService _aracService;
        private readonly KategoriService _kategoriService;

        private int? _seciliAracId;
        private byte[]? _seciliResim;

        public AracYonetimiForm()
        {
            InitializeComponent();
            _aracService = new AracService(_context);
            _kategoriService = new KategoriService(_context);
        }

        private void AracYonetimiForm_Load(object? sender, EventArgs e)
        {
            TemaYardimcisi.GridDuzenle(dgvAraclar);
            nudYil.Maximum = DateTime.Now.Year + 1;
            nudYil.Value = DateTime.Now.Year;
            cmbYakit.SelectedIndex = 0;
            cmbVites.SelectedIndex = 0;
            cmbDurum.DataSource = Enum.GetValues(typeof(AracDurum));

            KategorileriYukle();
            ListeyiYenile();
        }

        private void KategorileriYukle()
        {
            cmbKategori.DataSource = _kategoriService.TumunuGetir();
            cmbKategori.DisplayMember = "Ad";
            cmbKategori.ValueMember = "Id";
        }

        private void ListeyiYenile()
        {
            string arama = txtAra.Text.Trim().ToLowerInvariant();
            var liste = _aracService.TumunuGetir();

            if (!string.IsNullOrEmpty(arama))
            {
                liste = liste.Where(a =>
                    a.Plaka.ToLowerInvariant().Contains(arama) ||
                    a.Marka.ToLowerInvariant().Contains(arama) ||
                    a.Model.ToLowerInvariant().Contains(arama)).ToList();
            }

            dgvAraclar.DataSource = liste.Select(a => new
            {
                a.Id,
                a.Plaka,
                a.Marka,
                a.Model,
                Yil = a.Yil,
                Kategori = a.Kategori?.Ad ?? "-",
                GunlukUcret = $"{a.GunlukUcret:N2} TL",
                a.Durum,
                Resim = a.Resim != null && a.Resim.Length > 0 ? "Var" : "Yok"
            }).ToList();

            if (dgvAraclar.Columns["Id"] != null)
                dgvAraclar.Columns["Id"]!.Visible = false;
        }

        private void txtAra_TextChanged(object? sender, EventArgs e) => ListeyiYenile();

        private void dgvAraclar_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            int id = Convert.ToInt32(dgvAraclar.Rows[e.RowIndex].Cells["Id"].Value);
            var arac = _aracService.IdIleGetir(id);
            if (arac == null) return;

            _seciliAracId = arac.Id;
            txtPlaka.Text = arac.Plaka;
            txtMarka.Text = arac.Marka;
            txtModel.Text = arac.Model;
            nudYil.Value = Math.Clamp(arac.Yil, nudYil.Minimum, nudYil.Maximum);
            txtRenk.Text = arac.Renk;
            cmbKategori.SelectedValue = arac.KategoriId;
            cmbYakit.SelectedItem = arac.YakitTuru;
            cmbVites.SelectedItem = arac.VitesTuru;
            nudKm.Value = Math.Clamp(arac.Kilometre, nudKm.Minimum, nudKm.Maximum);
            nudUcret.Value = Math.Clamp(arac.GunlukUcret, nudUcret.Minimum, nudUcret.Maximum);
            cmbDurum.SelectedItem = arac.Durum;

            _seciliResim = arac.Resim;
            pbResim.Image = TemaYardimcisi.ByteDizisindenResim(arac.Resim);
        }

        private void btnResimSec_Click(object? sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Araç Fotoğrafı Seç",
                Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                _seciliResim = TemaYardimcisi.DosyadanByteDizisi(dialog.FileName);
                pbResim.Image = TemaYardimcisi.ByteDizisindenResim(_seciliResim);
            }
        }

        private void btnResimSil_Click(object? sender, EventArgs e)
        {
            _seciliResim = null;
            pbResim.Image = null;
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            try
            {
                var yeniArac = FormdanAracOlustur(new Arac());
                _aracService.Ekle(yeniArac);
                MessageBox.Show("Araç başarıyla eklendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (!_seciliAracId.HasValue)
            {
                MessageBox.Show("Lütfen güncellenecek aracı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var mevcut = _aracService.IdIleGetir(_seciliAracId.Value);
                if (mevcut == null) return;

                FormdanAracOlustur(mevcut);
                _aracService.Guncelle(mevcut);
                MessageBox.Show("Araç bilgileri güncellendi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (!_seciliAracId.HasValue)
            {
                MessageBox.Show("Lütfen silinecek aracı tablodan seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show(
                "Seçili aracı silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (onay != DialogResult.Yes) return;

            try
            {
                _aracService.Sil(_seciliAracId.Value);
                Temizle();
                ListeyiYenile();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnTemizle_Click(object? sender, EventArgs e) => Temizle();

        private Arac FormdanAracOlustur(Arac hedef)
        {
            hedef.Plaka = txtPlaka.Text;
            hedef.Marka = txtMarka.Text.Trim();
            hedef.Model = txtModel.Text.Trim();
            hedef.Yil = (int)nudYil.Value;
            hedef.Renk = txtRenk.Text.Trim();
            hedef.KategoriId = cmbKategori.SelectedValue != null ? (int)cmbKategori.SelectedValue : 0;
            hedef.YakitTuru = cmbYakit.SelectedItem?.ToString() ?? "Benzin";
            hedef.VitesTuru = cmbVites.SelectedItem?.ToString() ?? "Otomatik";
            hedef.Kilometre = (int)nudKm.Value;
            hedef.GunlukUcret = nudUcret.Value;
            hedef.Durum = cmbDurum.SelectedItem is AracDurum d ? d : AracDurum.Musait;
            hedef.Resim = _seciliResim;
            return hedef;
        }

        private void Temizle()
        {
            _seciliAracId = null;
            _seciliResim = null;
            pbResim.Image = null;
            txtPlaka.Clear();
            txtMarka.Clear();
            txtModel.Clear();
            txtRenk.Clear();
            nudYil.Value = DateTime.Now.Year;
            nudKm.Value = 0;
            nudUcret.Value = 1500;
            if (cmbKategori.Items.Count > 0) cmbKategori.SelectedIndex = 0;
            cmbYakit.SelectedIndex = 0;
            cmbVites.SelectedIndex = 0;
            cmbDurum.SelectedItem = AracDurum.Musait;
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _context.Dispose();
            base.OnFormClosed(e);
        }
    }
}
