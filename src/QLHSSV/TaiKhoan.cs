using System.Data;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP XỬ LÝ cho bảng TAIKHOAN: đăng nhập, quản lý tài khoản và đổi mật khẩu.
    // Mật khẩu không lưu dạng chữ thường mà chỉ lưu chuỗi đã băm SHA-256.
    class TaiKhoan
    {
        ThaotacCSDL db;

        // Khi tạo đối tượng TaiKhoan thì tạo luôn đối tượng ThaotacCSDL để làm việc với cơ sở dữ liệu.
        public TaiKhoan()
        {
            db = new ThaotacCSDL();
        }

        // Băm mật khẩu bằng SHA-256 rồi đổi ra chuỗi hex chữ thường (64 ký tự).
        // Cùng một mật khẩu thì luôn ra cùng một chuỗi, nên khi đăng nhập chỉ cần băm rồi so sánh.
        public static string bamMatKhau(string matKhau)
        {
            byte[] kq = SHA256.HashData(Encoding.UTF8.GetBytes(matKhau));
            return Convert.ToHexString(kq).ToLower();
        }

        // Kiểm tra tên đăng nhập và mật khẩu. Mật khẩu người dùng gõ được băm trước rồi mới so với cơ sở dữ liệu.
        // Đúng thì trả về dòng thông tin tài khoản (họ tên, vai trò, trạng thái), sai thì trả về null.
        public DataRow? dangNhap(string tenDangNhap, string matKhau)
        {
            string sql = "SELECT TENDANGNHAP, HOTEN, VAITRO, TRANGTHAI FROM TAIKHOAN " +
                         "WHERE TENDANGNHAP = @ten AND MATKHAUHASH = @mk";
            DataTable kq = db.execute(sql,
                new SqlParameter("@ten", tenDangNhap.Trim()),
                new SqlParameter("@mk", bamMatKhau(matKhau)));
            if (kq.Rows.Count == 0) return null;
            return kq.Rows[0];
        }

        // Lấy mã sinh viên gắn với tài khoản. Tài khoản quản trị, giáo vụ không có mã SV thì trả về chuỗi rỗng.
        public string layMaSV(string tenDangNhap)
        {
            DataTable kq = db.execute("SELECT MASV FROM TAIKHOAN WHERE TENDANGNHAP = @ten",
                                      new SqlParameter("@ten", tenDangNhap));
            if (kq.Rows.Count == 0 || kq.Rows[0]["MASV"] == DBNull.Value) return "";
            return kq.Rows[0]["MASV"].ToString() ?? "";
        }

        // Lọc danh sách tài khoản theo vai trò và từ khóa (tên đăng nhập hoặc họ tên).
        // Vai trò và trạng thái được đổi sang chữ tiếng Việt để hiện lên lưới cho dễ đọc.
        public DataTable locTaiKhoan(string vaiTro, string tuKhoa)
        {
            string sql = "SELECT TENDANGNHAP, HOTEN, VAITRO, " +
                         "CASE VAITRO WHEN 'ADMIN' THEN N'Quản trị' WHEN 'GIAOVU' THEN N'Giáo vụ' " +
                         "WHEN 'SINHVIEN' THEN N'Sinh viên' ELSE VAITRO END AS TENVAITRO, MASV, TRANGTHAI, " +
                         "CASE WHEN TRANGTHAI = 1 THEN N'Hoạt động' ELSE N'Đã khóa' END AS TENTRANGTHAI " +
                         "FROM TAIKHOAN WHERE (@vt = '' OR VAITRO = @vt) " +
                         "AND (@tk = '' OR TENDANGNHAP LIKE @tkLike OR HOTEN LIKE @tkLike) " +
                         "ORDER BY VAITRO, TENDANGNHAP";
            return db.execute(sql, new SqlParameter("@vt", vaiTro), new SqlParameter("@tk", tuKhoa.Trim()),
                              new SqlParameter("@tkLike", "%" + tuKhoa.Trim() + "%"));
        }

        // Lấy các sinh viên chưa có tài khoản để chọn khi tạo tài khoản sinh viên.
        // maSVGiuLai là sinh viên của tài khoản đang sửa, vẫn giữ trong danh sách để ComboBox còn hiện được.
        public DataTable getSinhVienChuaCoTaiKhoan(string maSVGiuLai)
        {
            string sql = "SELECT s.MASV, s.MASV + N' - ' + s.HOLOT + N' ' + s.TEN AS HIENTHI, s.HOLOT + N' ' + s.TEN AS HOTEN " +
                         "FROM SINHVIEN s WHERE s.MASV = @giu OR NOT EXISTS " +
                         "(SELECT 1 FROM TAIKHOAN t WHERE t.MASV = s.MASV) ORDER BY s.MASV";
            return db.execute(sql, new SqlParameter("@giu", maSVGiuLai));
        }

        // Kiểm tra tên đăng nhập đã có người dùng chưa.
        public bool tonTaiTenDangNhap(string tenDangNhap)
        {
            string sql = "SELECT TENDANGNHAP FROM TAIKHOAN WHERE TENDANGNHAP = @ten";
            return db.execute(sql, new SqlParameter("@ten", tenDangNhap.Trim())).Rows.Count > 0;
        }

        // Kiểm tra sinh viên này đã được gắn với một tài khoản khác chưa (mỗi sinh viên chỉ có một tài khoản).
        public bool sinhVienDaCoTaiKhoan(string maSV, string tenDangNhapBoQua)
        {
            string sql = "SELECT TENDANGNHAP FROM TAIKHOAN WHERE MASV = @sv AND TENDANGNHAP <> @ten";
            return db.execute(sql, new SqlParameter("@sv", maSV), new SqlParameter("@ten", tenDangNhapBoQua)).Rows.Count > 0;
        }

        // Đếm số tài khoản quản trị khác đang hoạt động.
        // Dùng để không cho khóa hoặc xóa tài khoản quản trị cuối cùng, tránh trường hợp không còn ai vào được hệ thống.
        public int demQuanTriHoatDongKhac(string tenDangNhap)
        {
            string sql = "SELECT TENDANGNHAP FROM TAIKHOAN WHERE VAITRO = 'ADMIN' AND TRANGTHAI = 1 AND TENDANGNHAP <> @ten";
            return db.execute(sql, new SqlParameter("@ten", tenDangNhap)).Rows.Count;
        }

        // Thêm tài khoản mới, mật khẩu được băm trước khi lưu. Không phải sinh viên thì mã SV lưu NULL.
        public int themTaiKhoan(string ten, string hoTen, string vaiTro, string maSV, bool hoatDong, string matKhau)
        {
            string sql = "INSERT INTO TAIKHOAN (TENDANGNHAP, MASV, MATKHAUHASH, HOTEN, VAITRO, TRANGTHAI) " +
                         "VALUES (@ten, @sv, @mk, @hoten, @vt, @tt)";
            return db.executeNonQuery(sql,
                new SqlParameter("@ten", ten.Trim()),
                new SqlParameter("@sv", maSV == "" ? (object)DBNull.Value : maSV),
                new SqlParameter("@mk", bamMatKhau(matKhau)),
                new SqlParameter("@hoten", hoTen.Trim()),
                new SqlParameter("@vt", vaiTro),
                new SqlParameter("@tt", hoatDong));
        }

        // Sửa họ tên, vai trò, sinh viên gắn kèm và trạng thái của tài khoản. Hàm này không đổi mật khẩu.
        public int suaTaiKhoan(string ten, string hoTen, string vaiTro, string maSV, bool hoatDong)
        {
            string sql = "UPDATE TAIKHOAN SET HOTEN = @hoten, VAITRO = @vt, MASV = @sv, TRANGTHAI = @tt " +
                         "WHERE TENDANGNHAP = @ten";
            return db.executeNonQuery(sql,
                new SqlParameter("@ten", ten.Trim()),
                new SqlParameter("@sv", maSV == "" ? (object)DBNull.Value : maSV),
                new SqlParameter("@hoten", hoTen.Trim()),
                new SqlParameter("@vt", vaiTro),
                new SqlParameter("@tt", hoatDong));
        }

        // Đổi mật khẩu: băm mật khẩu mới rồi lưu đè lên mật khẩu cũ.
        public int doiMatKhau(string tenDangNhap, string matKhauMoi)
        {
            string sql = "UPDATE TAIKHOAN SET MATKHAUHASH = @mk WHERE TENDANGNHAP = @ten";
            return db.executeNonQuery(sql, new SqlParameter("@mk", bamMatKhau(matKhauMoi)),
                                      new SqlParameter("@ten", tenDangNhap));
        }

        // Xóa tài khoản theo tên đăng nhập.
        public int xoaTaiKhoan(string tenDangNhap)
        {
            string sql = "DELETE FROM TAIKHOAN WHERE TENDANGNHAP = @ten";
            return db.executeNonQuery(sql, new SqlParameter("@ten", tenDangNhap));
        }

        // Tạo nhanh tài khoản cho tất cả sinh viên chưa có tài khoản.
        // Tên đăng nhập và mật khẩu ban đầu đều là mã sinh viên, mật khẩu được băm luôn bằng HASHBYTES trong SQL.
        // Trả về số tài khoản vừa tạo được.
        public int taoTaiKhoanChoSinhVienChuaCo()
        {
            string sql = "INSERT INTO TAIKHOAN (TENDANGNHAP, MASV, MATKHAUHASH, HOTEN, VAITRO, TRANGTHAI) " +
                         "SELECT s.MASV, s.MASV, LOWER(CONVERT(char(64), HASHBYTES('SHA2_256', s.MASV), 2)), " +
                         "s.HOLOT + N' ' + s.TEN, 'SINHVIEN', 1 FROM SINHVIEN s " +
                         "WHERE NOT EXISTS (SELECT 1 FROM TAIKHOAN t WHERE t.MASV = s.MASV OR t.TENDANGNHAP = s.MASV)";
            return db.executeNonQuery(sql);
        }
    }
}
