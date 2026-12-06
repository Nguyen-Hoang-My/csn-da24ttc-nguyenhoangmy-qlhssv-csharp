namespace QLHSSV
{
    // Lưu thông tin người đang đăng nhập (tên đăng nhập, họ tên, vai trò) để các form khác dùng chung.
    // Ví dụ form Hồ sơ của tôi dựa vào TenDangNhap để biết đang là sinh viên nào.
    static class PhienDangNhap
    {
        public static string TenDangNhap = "";
        public static string HoTen = "";
        public static string VaiTro = "";
    }
}
