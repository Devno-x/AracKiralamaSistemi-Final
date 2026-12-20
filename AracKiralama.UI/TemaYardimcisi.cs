namespace AracKiralama.UI
{
    internal static class TemaYardimcisi
    {
        public static readonly Color KenarCubuguRengi = Color.FromArgb(30, 41, 59);
        public static readonly Color KenarCubuguSecili = Color.FromArgb(51, 65, 85);
        public static readonly Color ArkaPlanRengi = Color.FromArgb(241, 245, 249);
        public static readonly Color KartRengi = Color.White;
        public static readonly Color AnaMavi = Color.FromArgb(37, 99, 235);
        public static readonly Color Yesil = Color.FromArgb(22, 163, 74);
        public static readonly Color Kirmizi = Color.FromArgb(220, 38, 38);
        public static readonly Color Turuncu = Color.FromArgb(217, 119, 6);
        public static readonly Color Gri = Color.FromArgb(100, 116, 139);
        public static readonly Color YaziKoyu = Color.FromArgb(15, 23, 42);

        public static void GridDuzenle(DataGridView grid)
        {
            grid.BackgroundColor = Color.White;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.RowTemplate.Height = 34;

            grid.ColumnHeadersDefaultCellStyle.BackColor = KenarCubuguRengi;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            grid.ColumnHeadersHeight = 38;

            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            grid.DefaultCellStyle.ForeColor = YaziKoyu;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(219, 234, 254);
            grid.DefaultCellStyle.SelectionForeColor = YaziKoyu;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
        }

        public static Button ButonOlustur(string yazi, Color arkaPlan, int genislik = 110, int yukseklik = 36)
        {
            var btn = new Button
            {
                Text = yazi,
                BackColor = arkaPlan,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                Size = new Size(genislik, yukseklik),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        public static Image? ByteDizisindenResim(byte[]? veri)
        {
            if (veri == null || veri.Length == 0)
                return null;

            using var ms = new MemoryStream(veri);
            return Image.FromStream(ms);
        }

        public static byte[]? DosyadanByteDizisi(string dosyaYolu)
        {
            if (string.IsNullOrWhiteSpace(dosyaYolu) || !File.Exists(dosyaYolu))
                return null;

            return File.ReadAllBytes(dosyaYolu);
        }
    }
}
