namespace QLHSSV
{
    internal static class Program
    {
       
        // Điểm bắt đầu của chương trình.
        // Việc đầu tiên là mở form đăng nhập, đăng nhập thành công thì mở form chính theo đúng vai trò.
        // Khi người dùng bấm Đăng xuất thì vòng lặp quay lại form đăng nhập, còn đóng hẳn thì thoát chương trình.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            
            while (true)
            {
                string tenDangNhap, hoTen, vaiTro;
                using (frmDangNhap dangNhap = new frmDangNhap())
                {
                    if (dangNhap.ShowDialog() != DialogResult.OK) break;
                    tenDangNhap = dangNhap.TenDangNhap;
                    hoTen = dangNhap.HoTen;
                    vaiTro = dangNhap.VaiTro;
                }

                frmMain main = new frmMain(tenDangNhap, hoTen, vaiTro);
                Application.Run(main);
                if (!main.DangXuat) break;
            }
        }
    }
}