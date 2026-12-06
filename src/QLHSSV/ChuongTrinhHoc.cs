using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP XỬ LÝ cho bảng CHUONGTRINHHOC: mỗi ngành có danh sách học phần phải học,
    // kèm học kỳ dự kiến và học phần đó là bắt buộc hay tự chọn.
    class ChuongTrinhHoc
    {
        ThaotacCSDL db;

        // Khi tạo đối tượng thì tạo luôn đối tượng ThaotacCSDL để làm việc với cơ sở dữ liệu.
        public ChuongTrinhHoc()
        {
            db = new ThaotacCSDL();
        }

        // Lấy danh sách ngành để đổ vào ComboBox chọn ngành.
        public DataTable getDanhSachNganh()
        {
            return db.execute("SELECT MANGANH, TENNGANH, THOIGIANDAOTAO FROM NGANH ORDER BY TENNGANH");
        }

        // Lấy danh sách học phần, ghép sẵn chuỗi "mã - tên (số TC)" để hiển thị trong ComboBox cho dễ chọn.
        public DataTable getDanhSachHocPhan()
        {
            return db.execute("SELECT MAHP, MAHP + N' - ' + TENHP + N' (' + CAST(SOTINCHI AS varchar(2)) + N' TC)' AS HIENTHI " +
                              "FROM HOCPHAN ORDER BY MAHP");
        }

        // Lấy chương trình học của một ngành, xếp theo học kỳ dự kiến rồi theo mã học phần.
        // Cột BATBUOC được đổi sang chữ "Bắt buộc" hoặc "Tự chọn" để hiện lên lưới.
        public DataTable getChuongTrinh(string maNganh)
        {
            string sql = "SELECT c.MAHP, h.TENHP, h.SOTINCHI, c.HOCKYDUKIEN, " +
                         "CASE WHEN c.BATBUOC = 1 THEN N'Bắt buộc' ELSE N'Tự chọn' END AS LOAI, c.BATBUOC " +
                         "FROM CHUONGTRINHHOC c JOIN HOCPHAN h ON c.MAHP = h.MAHP " +
                         "WHERE c.MANGANH = @nganh ORDER BY c.HOCKYDUKIEN, c.MAHP";
            return db.execute(sql, new SqlParameter("@nganh", maNganh));
        }

        // Kiểm tra học phần đã có trong chương trình học của ngành chưa, tránh thêm trùng.
        public bool daCoTrongChuongTrinh(string maNganh, string maHP)
        {
            string sql = "SELECT MAHP FROM CHUONGTRINHHOC WHERE MANGANH = @nganh AND MAHP = @hp";
            return db.execute(sql, new SqlParameter("@nganh", maNganh), new SqlParameter("@hp", maHP)).Rows.Count > 0;
        }

        // Đếm số sinh viên của ngành đã đăng ký học phần này. Đã có người học thì không cho bỏ khỏi chương trình.
        public int demDangKy(string maNganh, string maHP)
        {
            string sql = "SELECT d.MASV FROM DANGKYHOC d JOIN SINHVIEN s ON d.MASV = s.MASV " +
                         "WHERE s.MANGANH = @nganh AND d.MAHP = @hp";
            return db.execute(sql, new SqlParameter("@nganh", maNganh), new SqlParameter("@hp", maHP)).Rows.Count;
        }

        // Thêm một học phần vào chương trình học của ngành.
        public int themVaoChuongTrinh(string maNganh, string maHP, int hocKyDuKien, bool batBuoc)
        {
            string sql = "INSERT INTO CHUONGTRINHHOC (MANGANH, MAHP, HOCKYDUKIEN, BATBUOC) VALUES (@nganh, @hp, @hk, @bb)";
            return db.executeNonQuery(sql, taoThamSo(maNganh, maHP, hocKyDuKien, batBuoc));
        }

        // Sửa học kỳ dự kiến và loại bắt buộc/tự chọn của học phần trong chương trình.
        public int suaChuongTrinh(string maNganh, string maHP, int hocKyDuKien, bool batBuoc)
        {
            string sql = "UPDATE CHUONGTRINHHOC SET HOCKYDUKIEN = @hk, BATBUOC = @bb WHERE MANGANH = @nganh AND MAHP = @hp";
            return db.executeNonQuery(sql, taoThamSo(maNganh, maHP, hocKyDuKien, batBuoc));
        }

        // Bỏ một học phần ra khỏi chương trình học của ngành.
        public int xoaKhoiChuongTrinh(string maNganh, string maHP)
        {
            string sql = "DELETE FROM CHUONGTRINHHOC WHERE MANGANH = @nganh AND MAHP = @hp";
            return db.executeNonQuery(sql, new SqlParameter("@nganh", maNganh), new SqlParameter("@hp", maHP));
        }

        // Gom các giá trị thành tham số cho câu lệnh thêm và sửa.
        SqlParameter[] taoThamSo(string maNganh, string maHP, int hocKyDuKien, bool batBuoc)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@nganh", maNganh),
                new SqlParameter("@hp", maHP),
                new SqlParameter("@hk", (byte)hocKyDuKien),
                new SqlParameter("@bb", batBuoc)
            };
        }
    }
}
