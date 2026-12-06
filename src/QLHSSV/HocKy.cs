using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP XỬ LÝ cho bảng HOCKY: quản lý các học kỳ theo từng năm học.
    class HocKy
    {
        ThaotacCSDL db;

        // Khi tạo đối tượng HocKy thì tạo luôn đối tượng ThaotacCSDL để làm việc với cơ sở dữ liệu.
        public HocKy()
        {
            db = new ThaotacCSDL();
        }

        // Câu SELECT dùng chung cho việc lấy danh sách và tìm kiếm học kỳ.
        const string cauLay = "SELECT MAHOCKY, TENHOCKY, NAMHOC, HOCKYSO, NGAYBATDAU, NGAYKETTHUC FROM HOCKY ";

        // Lấy toàn bộ học kỳ, năm học mới và học kỳ sau xếp lên đầu.
        public DataTable getAllHocKy()
        {
            return db.execute(cauLay + "ORDER BY NAMHOC DESC, HOCKYSO DESC");
        }

        // Tìm học kỳ theo mã, tên hoặc năm học.
        public DataTable timHocKy(string tuKhoa)
        {
            string sql = cauLay + "WHERE MAHOCKY LIKE @tk OR TENHOCKY LIKE @tk OR NAMHOC LIKE @tk " +
                         "ORDER BY NAMHOC DESC, HOCKYSO DESC";
            return db.execute(sql, new SqlParameter("@tk", "%" + tuKhoa.Trim() + "%"));
        }

        // Kiểm tra mã học kỳ đã tồn tại chưa, tránh thêm trùng mã.
        public bool tonTaiMaHocKy(string maHocKy)
        {
            string sql = "SELECT MAHOCKY FROM HOCKY WHERE MAHOCKY = @ma";
            return db.execute(sql, new SqlParameter("@ma", maHocKy.Trim())).Rows.Count > 0;
        }

        // Kiểm tra trong cùng một năm học đã có học kỳ số này chưa (ví dụ đã có học kỳ 1 năm 2025-2026).
        // maBoQua là mã của chính học kỳ đang sửa, để khi sửa thì không tự báo trùng với chính nó.
        public bool trungHocKy(string namHoc, int hocKySo, string maBoQua)
        {
            string sql = "SELECT MAHOCKY FROM HOCKY WHERE NAMHOC = @nh AND HOCKYSO = @so AND MAHOCKY <> @ma";
            return db.execute(sql, new SqlParameter("@nh", namHoc), new SqlParameter("@so", (byte)hocKySo),
                              new SqlParameter("@ma", maBoQua.Trim())).Rows.Count > 0;
        }

        // Đếm số lượt đăng ký học trong học kỳ, đã có đăng ký thì không cho xóa học kỳ.
        public int demDangKy(string maHocKy)
        {
            string sql = "SELECT MASV FROM DANGKYHOC WHERE MAHOCKY = @ma";
            return db.execute(sql, new SqlParameter("@ma", maHocKy.Trim())).Rows.Count;
        }

        // Thêm một học kỳ mới vào bảng HOCKY.
        public int themHocKy(string ma, string ten, string namHoc, int hocKySo, DateTime batDau, DateTime ketThuc)
        {
            string sql = "INSERT INTO HOCKY (MAHOCKY, TENHOCKY, NAMHOC, HOCKYSO, NGAYBATDAU, NGAYKETTHUC) " +
                         "VALUES (@ma, @ten, @nh, @so, @bd, @kt)";
            return db.executeNonQuery(sql, taoThamSo(ma, ten, namHoc, hocKySo, batDau, ketThuc));
        }

        // Cập nhật thông tin học kỳ theo mã học kỳ.
        public int suaHocKy(string ma, string ten, string namHoc, int hocKySo, DateTime batDau, DateTime ketThuc)
        {
            string sql = "UPDATE HOCKY SET TENHOCKY = @ten, NAMHOC = @nh, HOCKYSO = @so, NGAYBATDAU = @bd, " +
                         "NGAYKETTHUC = @kt WHERE MAHOCKY = @ma";
            return db.executeNonQuery(sql, taoThamSo(ma, ten, namHoc, hocKySo, batDau, ketThuc));
        }

        // Xóa học kỳ theo mã.
        public int xoaHocKy(string maHocKy)
        {
            string sql = "DELETE FROM HOCKY WHERE MAHOCKY = @ma";
            return db.executeNonQuery(sql, new SqlParameter("@ma", maHocKy.Trim()));
        }

        // Gom các giá trị nhập vào thành tham số cho câu lệnh thêm và sửa. Ngày chỉ lấy phần ngày, bỏ giờ.
        SqlParameter[] taoThamSo(string ma, string ten, string namHoc, int hocKySo, DateTime batDau, DateTime ketThuc)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@ma", ma.Trim()),
                new SqlParameter("@ten", ten.Trim()),
                new SqlParameter("@nh", namHoc.Trim()),
                new SqlParameter("@so", (byte)hocKySo),
                new SqlParameter("@bd", batDau.Date),
                new SqlParameter("@kt", ketThuc.Date)
            };
        }
    }
}
