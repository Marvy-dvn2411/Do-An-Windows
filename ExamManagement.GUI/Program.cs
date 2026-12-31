using ExamManagement.BLL.Interfaces;
using ExamManagement.GUI.Forms;
using ExamManagement.GUI.Helpers;

namespace ExamManagement.GUI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using var session = new AppSessionManager();

        // Đảm bảo kết nối SQL Server & tự động chạy EF Core Migration + Seed dữ liệu mẫu
        while (true)
        {
            var dbService = session.GetService<IDatabaseService>();
            var initResult = Task.Run(() => dbService.InitializeAndSeedAsync()).GetAwaiter().GetResult();
            if (initResult.Success)
            {
                break;
            }

            var choice = MessageBox.Show(
                $"Không thể kết nối hoặc khởi tạo cơ sở dữ liệu SQL Server.\n\nChi tiết: {initResult.Message}\n\nBạn có muốn mở cửa sổ Cấu hình Kết nối SQL Server ngay bây giờ không?",
                "Kết nối cơ sở dữ liệu",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (choice != DialogResult.Yes)
            {
                return;
            }

            using var cfgForm = new FrmDatabaseConfig(session);
            if (cfgForm.ShowDialog() != DialogResult.OK)
            {
                return;
            }
        }

        // Vòng lặp Đăng nhập -> Giao diện chính -> Đăng xuất
        while (true)
        {
            session.CurrentUser = null;
            using var loginForm = new FrmLogin(session);
            if (loginForm.ShowDialog() != DialogResult.OK || session.CurrentUser is null)
            {
                break;
            }

            using var mainForm = new FrmMain(session);
            var mainResult = mainForm.ShowDialog();
            if (mainResult != DialogResult.Retry)
            {
                break;
            }
        }
    }
}
