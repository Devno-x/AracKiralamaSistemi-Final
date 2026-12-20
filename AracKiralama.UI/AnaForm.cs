using AracKiralama.Business;
using AracKiralama.DataAccess;
using AracKiralama.Entities;

namespace AracKiralama.UI
{
    public partial class AnaForm : Form
    {
        private Button? _aktifButon;
        private Form? _aktifAltForm;

        public AnaForm()
        {
            InitializeComponent();
        }

        private void AnaForm_Load(object? sender, EventArgs e)
        {
            lblTarih.Text = DateTime.Now.ToString("dd MMMM yyyy, dddd");
            SeciliButonAyarla(btnGenelBakis);
            GenelBakisGoster();
        }

        private void btnGenelBakis_Click(object? sender, EventArgs e)
        {
            SeciliButonAyarla(btnGenelBakis);
            GenelBakisGoster();
        }

        private void btnAraclar_Click(object? sender, EventArgs e)
        {
            SeciliButonAyarla(btnAraclar);
            AltFormAc(new AracYonetimiForm(), "Araç Yönetimi");
        }

        private void btnMusteriler_Click(object? sender, EventArgs e)
        {
            SeciliButonAyarla(btnMusteriler);
            AltFormAc(new MusteriYonetimiForm(), "Müşteri Yönetimi");
        }

        private void btnKiralamalar_Click(object? sender, EventArgs e)
        {
            SeciliButonAyarla(btnKiralamalar);
            AltFormAc(new KiralamaYonetimiForm(), "Kiralama İşlemleri");
        }

        private void btnBakimlar_Click(object? sender, EventArgs e)
        {
            SeciliButonAyarla(btnBakimlar);
            AltFormAc(new BakimYonetimiForm(), "Bakım Kayıtları");
        }

        private void SeciliButonAyarla(Button secili)
        {
            if (_aktifButon != null)
            {
                _aktifButon.BackColor = TemaYardimcisi.KenarCubuguRengi;
                _aktifButon.Font = new Font("Segoe UI", 10f, FontStyle.Regular);
            }

            _aktifButon = secili;
            _aktifButon.BackColor = TemaYardimcisi.AnaMavi;
            _aktifButon.Font = new Font("Segoe UI", 10f, FontStyle.Bold);
        }

        private void AltFormAc(Form form, string baslik)
        {
            _aktifAltForm?.Dispose();
            pnlIcerik.Controls.Clear();

            lblSayfaBaslik.Text = baslik;
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            _aktifAltForm = form;

            pnlIcerik.Controls.Add(form);
            form.Show();
        }

        private void GenelBakisGoster()
        {
            _aktifAltForm?.Dispose();
            _aktifAltForm = null;
            pnlIcerik.Controls.Clear();
            lblSayfaBaslik.Text = "Genel Bakış";

            using var context = new AppDbContext();
            var aracService = new AracService(context);
            var musteriService = new MusteriService(context);
            var kiralamaService = new KiralamaService(context);

            var araclar = aracService.TumunuGetir();
            var musteriler = musteriService.TumunuGetir();
            var kiralamalar = kiralamaService.TumunuGetir();

            int toplamArac = araclar.Count;
            int musaitArac = araclar.Count(a => a.Durum == AracDurum.Musait);
            int aktifKiralama = kiralamalar.Count(k => k.Durum == KiralamaDurum.Aktif);
            decimal toplamGelir = kiralamalar
                .Where(k => k.Durum != KiralamaDurum.Iptal)
                .Sum(k => k.ToplamTutar);

            var kartPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 120,
                ColumnCount = 4,
                RowCount = 1,
                Margin = new Padding(0, 0, 0, 20)
            };
            for (int i = 0; i < 4; i++)
                kartPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25f));

            kartPanel.Controls.Add(OzetKartOlustur("Toplam Araç", toplamArac.ToString(), TemaYardimcisi.AnaMavi), 0, 0);
            kartPanel.Controls.Add(OzetKartOlustur("Müsait Araç", musaitArac.ToString(), TemaYardimcisi.Yesil), 1, 0);
            kartPanel.Controls.Add(OzetKartOlustur("Aktif Kiralama", aktifKiralama.ToString(), TemaYardimcisi.Turuncu), 2, 0);
            kartPanel.Controls.Add(OzetKartOlustur("Kayıtlı Müşteri / Gelir", $"{musteriler.Count} / {toplamGelir:N0} TL", TemaYardimcisi.KenarCubuguRengi), 3, 0);

            var lblSon = new Label
            {
                Text = "Son Kiralama Hareketleri",
                Font = new Font("Segoe UI", 11f, FontStyle.Bold),
                ForeColor = TemaYardimcisi.YaziKoyu,
                Dock = DockStyle.Top,
                Height = 36,
                TextAlign = ContentAlignment.BottomLeft
            };

            var dgvSon = new DataGridView { Dock = DockStyle.Fill };
            TemaYardimcisi.GridDuzenle(dgvSon);
            dgvSon.DataSource = kiralamalar.Take(12).Select(k => new
            {
                Plaka = k.Arac?.Plaka ?? "-",
                Arac = k.Arac != null ? $"{k.Arac.Marka} {k.Arac.Model}" : "-",
                Musteri = k.Musteri?.AdSoyad ?? "-",
                Baslangic = k.BaslangicTarihi.ToString("dd.MM.yyyy"),
                Bitis = k.BitisTarihi.ToString("dd.MM.yyyy"),
                Tutar = $"{k.ToplamTutar:N2} TL",
                Durum = k.Durum.ToString()
            }).ToList();

            pnlIcerik.Controls.Add(dgvSon);
            pnlIcerik.Controls.Add(lblSon);
            pnlIcerik.Controls.Add(kartPanel);
        }

        private static Panel OzetKartOlustur(string baslik, string deger, Color seritRengi)
        {
            var kart = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = new Padding(6),
                Padding = new Padding(16, 14, 16, 12)
            };

            var serit = new Panel
            {
                Dock = DockStyle.Left,
                Width = 5,
                BackColor = seritRengi
            };

            var lblBaslik = new Label
            {
                Text = baslik,
                ForeColor = TemaYardimcisi.Gri,
                Font = new Font("Segoe UI", 9.5f),
                Dock = DockStyle.Top,
                Height = 26
            };

            var lblDeger = new Label
            {
                Text = deger,
                ForeColor = TemaYardimcisi.YaziKoyu,
                Font = new Font("Segoe UI", 16f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };

            kart.Controls.Add(lblDeger);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(serit);
            return kart;
        }
    }
}
