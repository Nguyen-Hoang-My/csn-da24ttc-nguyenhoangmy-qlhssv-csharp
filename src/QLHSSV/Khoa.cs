using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    
    // LỚP XỬ LÝ cho bảng KHOA: chứa các câu lệnh SQL thêm, sửa, xóa, tìm kiếm khoa.
    class Khoa
    {
        ThaotacCSDL db;

        // Khi tạo đối tượng Khoa thì tạo luôn đối tượng ThaotacCSDL để dùng cho các hàm bên dưới.
        public Khoa()
        {
            db = new ThaotacCSDL();
        }

        
        // Lấy toàn bộ danh sách khoa, sắp xếp theo mã khoa, để hiển thị lên lưới.
        public DataTable getAllKhoa()
        {
            string sql = "SELECT MAKHOA, TENKHOA, TENTIENGANH, TENVIETTAT, LOAIDONVI, TRUONGDONVI, " +
                         "SDTKHOA, SONOIBOKHOA, EMAILKHOA, WEBSITEKHOA, DIACHIKHOA, MOTAKHOA " +
                         "FROM KHOA ORDER BY MAKHOA";
            return db.execute(sql);
        }

        
        // Tìm khoa theo từ khóa người dùng gõ vào, so với cả mã khoa và tên khoa.
        public DataTable timKhoa(string tuKhoa)
        {
            string sql = "SELECT MAKHOA, TENKHOA, TENTIENGANH, TENVIETTAT, LOAIDONVI, TRUONGDONVI, " +
                         "SDTKHOA, SONOIBOKHOA, EMAILKHOA, WEBSITEKHOA, DIACHIKHOA, MOTAKHOA " +
                         "FROM KHOA WHERE MAKHOA LIKE @tk OR TENKHOA LIKE @tk ORDER BY MAKHOA";
            return db.execute(sql, new SqlParameter("@tk", "%" + tuKhoa.Trim() + "%"));
        }

        
        // Kiểm tra mã khoa đã có trong cơ sở dữ liệu hay chưa, dùng trước khi thêm để không bị trùng mã.
        public bool tonTaiMaKhoa(string maKhoa)
        {
            string sql = "SELECT MAKHOA FROM KHOA WHERE MAKHOA = @ma";
            return db.execute(sql, new SqlParameter("@ma", maKhoa.Trim())).Rows.Count > 0;
        }

        
        // Đếm số bộ môn đang thuộc khoa này. Nếu còn bộ môn thì không cho xóa khoa.
        public int demBoMon(string maKhoa)
        {
            string sql = "SELECT MABOMON FROM BOMON WHERE MAKHOA = @ma";
            return db.execute(sql, new SqlParameter("@ma", maKhoa.Trim())).Rows.Count;
        }

        // Thêm một khoa mới vào bảng KHOA với các thông tin đã nhập trên form.
        public int themKhoa(string ma, string ten, string tenTiengAnh, string tenVietTat,
                            string loaiDonVi, string truongDonVi, string sdt, string soNoiBo,
                            string email, string website, string diaChi, string moTa)
        {
            string sql = "INSERT INTO KHOA (MAKHOA, TENKHOA, TENTIENGANH, TENVIETTAT, LOAIDONVI, TRUONGDONVI, " +
                         "SDTKHOA, SONOIBOKHOA, EMAILKHOA, WEBSITEKHOA, DIACHIKHOA, MOTAKHOA) " +
                         "VALUES (@ma, @ten, @tenTA, @vietTat, @loai, @truong, " +
                         "@sdt, @noiBo, @email, @web, @diaChi, @moTa)";
            return db.executeNonQuery(sql, taoThamSo(ma, ten, tenTiengAnh, tenVietTat, loaiDonVi,
                                                     truongDonVi, sdt, soNoiBo, email, website, diaChi, moTa));
        }

        
        // Cập nhật lại thông tin của khoa theo mã khoa. Mã khoa là khóa chính nên không cho sửa.
        public int suaKhoa(string ma, string ten, string tenTiengAnh, string tenVietTat,
                           string loaiDonVi, string truongDonVi, string sdt, string soNoiBo,
                           string email, string website, string diaChi, string moTa)
        {
            string sql = "UPDATE KHOA SET TENKHOA = @ten, TENTIENGANH = @tenTA, TENVIETTAT = @vietTat, " +
                         "LOAIDONVI = @loai, TRUONGDONVI = @truong, SDTKHOA = @sdt, SONOIBOKHOA = @noiBo, " +
                         "EMAILKHOA = @email, WEBSITEKHOA = @web, DIACHIKHOA = @diaChi, MOTAKHOA = @moTa " +
                         "WHERE MAKHOA = @ma";
            return db.executeNonQuery(sql, taoThamSo(ma, ten, tenTiengAnh, tenVietTat, loaiDonVi,
                                                     truongDonVi, sdt, soNoiBo, email, website, diaChi, moTa));
        }

        // Xóa khoa theo mã khoa.
        public int xoaKhoa(string maKhoa)
        {
            string sql = "DELETE FROM KHOA WHERE MAKHOA = @ma";
            return db.executeNonQuery(sql, new SqlParameter("@ma", maKhoa.Trim()));
        }

        
        // Gom các giá trị nhập vào thành danh sách tham số cho câu lệnh INSERT, UPDATE.
        // Dùng chung cho cả thêm và sửa để khỏi phải viết lại hai lần.
        SqlParameter[] taoThamSo(string ma, string ten, string tenTiengAnh, string tenVietTat,
                                 string loaiDonVi, string truongDonVi, string sdt, string soNoiBo,
                                 string email, string website, string diaChi, string moTa)
        {
            return new SqlParameter[]
            {
                new SqlParameter("@ma", ma.Trim()),
                new SqlParameter("@ten", ten.Trim()),
                new SqlParameter("@tenTA", rongThiNull(tenTiengAnh)),
                new SqlParameter("@vietTat", rongThiNull(tenVietTat)),
                new SqlParameter("@loai", loaiDonVi.Trim()),
                new SqlParameter("@truong", rongThiNull(truongDonVi)),
                new SqlParameter("@sdt", rongThiNull(sdt)),
                new SqlParameter("@noiBo", rongThiNull(soNoiBo)),
                new SqlParameter("@email", rongThiNull(email)),
                new SqlParameter("@web", rongThiNull(website)),
                new SqlParameter("@diaChi", rongThiNull(diaChi)),
                new SqlParameter("@moTa", rongThiNull(moTa))
            };
        }

        
        // Ô nào để trống thì lưu NULL vào cơ sở dữ liệu thay vì lưu chuỗi rỗng.
        object rongThiNull(string giaTri)
        {
            if (string.IsNullOrWhiteSpace(giaTri)) return DBNull.Value;
            return giaTri.Trim();
        }
    }
}