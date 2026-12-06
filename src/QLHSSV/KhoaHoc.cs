using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    
    // LỚP XỬ LÝ cho bảng KHOAHOC (khóa học, ví dụ khóa 2024 - 2028).
    class KhoaHoc
    {
        ThaotacCSDL db;

        // Khi tạo đối tượng KhoaHoc thì tạo luôn đối tượng ThaotacCSDL để làm việc với cơ sở dữ liệu.
        public KhoaHoc()
        {
            db = new ThaotacCSDL();
        }

        // Câu SELECT dùng chung cho việc lấy danh sách và tìm kiếm khóa học.
        const string cauLay = "SELECT MAKHOAHOC, TENKHOAHOC, NAMBATDAU, NAMKETTHUC FROM KHOAHOC ";

        // Lấy toàn bộ khóa học, khóa mới nhất xếp lên đầu.
        public DataTable getAllKhoaHoc()
        {
            return db.execute(cauLay + "ORDER BY NAMBATDAU DESC");   
        }

        // Tìm khóa học theo mã hoặc tên khóa học.
        public DataTable timKhoaHoc(string tuKhoa)
        {
            string sql = cauLay + "WHERE MAKHOAHOC LIKE @tk OR TENKHOAHOC LIKE @tk ORDER BY NAMBATDAU DESC";
            return db.execute(sql, new SqlParameter("@tk", "%" + tuKhoa.Trim() + "%"));
        }

        // Kiểm tra mã khóa học đã tồn tại chưa, tránh thêm trùng mã.
        public bool tonTaiMaKhoaHoc(string ma)
        {
            string sql = "SELECT MAKHOAHOC FROM KHOAHOC WHERE MAKHOAHOC = @ma";
            return db.execute(sql, new SqlParameter("@ma", ma.Trim())).Rows.Count > 0;
        }

        
        // Đếm số sinh viên thuộc khóa học, còn sinh viên thì không cho xóa khóa học.
        public int demSinhVien(string ma)
        {
            string sql = "SELECT MASV FROM SINHVIEN WHERE MAKHOAHOC = @ma";
            return db.execute(sql, new SqlParameter("@ma", ma.Trim())).Rows.Count;
        }

        // Thêm một khóa học mới vào bảng KHOAHOC.
        public int themKhoaHoc(string ma, string ten, int namBatDau, int namKetThuc)
        {
            string sql = "INSERT INTO KHOAHOC (MAKHOAHOC, TENKHOAHOC, NAMBATDAU, NAMKETTHUC) " +
                         "VALUES (@ma, @ten, @bd, @kt)";
            return db.executeNonQuery(sql, taoThamSo(ma, ten, namBatDau, namKetThuc));
        }

        // Cập nhật tên và năm bắt đầu, năm kết thúc của khóa học.
        public int suaKhoaHoc(string ma, string ten, int namBatDau, int namKetThuc)
        {
            string sql = "UPDATE KHOAHOC SET TENKHOAHOC = @ten, NAMBATDAU = @bd, NAMKETTHUC = @kt " +
                         "WHERE MAKHOAHOC = @ma";
            return db.executeNonQuery(sql, taoThamSo(ma, ten, namBatDau, namKetThuc));
        }

        // Xóa khóa học theo mã.
        public int xoaKhoaHoc(string ma)
        {
            string sql = "DELETE FROM KHOAHOC WHERE MAKHOAHOC = @ma";
            return db.executeNonQuery(sql, new SqlParameter("@ma", ma.Trim()));
        }

        // Gom các giá trị nhập vào thành tham số cho câu lệnh thêm và sửa.
        SqlParameter[] taoThamSo(string ma, string ten, int namBatDau, int namKetThuc)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@ma", ma.Trim()),
                new SqlParameter("@ten", ten.Trim()),
                new SqlParameter("@bd", (short)namBatDau),
                new SqlParameter("@kt", (short)namKetThuc)
            };
        }
    }
}