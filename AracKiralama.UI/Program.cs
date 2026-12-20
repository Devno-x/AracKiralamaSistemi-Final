using AracKiralama.DataAccess;

namespace AracKiralama.UI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                using var context = new AppDbContext();
                DbInitializer.Hazirla(context);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Veritabanı bağlantısı kurulurken bir hata oluştu:\n{ex.Message}",
                    "Bağlantı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new AnaForm());
        }
    }
}
