using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP XỬ LÝ cho bảng SINHVIEN và NOP (giấy tờ sinh viên đã nộp)
    class SinhVien
    {
        ThaotacCSDL db;

        // Khi tạo đối tượng SinhVien thì tạo luôn đối tượng ThaotacCSDL để làm việc với cơ sở dữ liệu.
        public SinhVien()
        {
            db = new ThaotacCSDL();
        }

        
        // Lọc danh sách sinh viên theo ngành, khóa học và từ khóa (mã SV, họ tên hoặc số CCCD).
        // Điều kiện nào để trống thì bỏ qua điều kiện đó, nên để trống hết sẽ lấy toàn bộ sinh viên.
        public DataTable locSinhVien(string maNganh, string maKhoaHoc, string tuKhoa)
        {
            string sql =
                "SELECT s.MASV, s.HOLOT + N' ' + s.TEN AS HOTEN, s.NGAYSINH, s.GIOITINH, " +
                "n.TENNGANH, k.TENKHOAHOC, s.MALOP, s.TINHTRANG " +
                "FROM SINHVIEN s JOIN NGANH n ON s.MANGANH = n.MANGANH " +
                "JOIN KHOAHOC k ON s.MAKHOAHOC = k.MAKHOAHOC " +
                "WHERE (@nganh = '' OR s.MANGANH = @nganh) " +
                "AND (@khoa = '' OR s.MAKHOAHOC = @khoa) " +
                "AND (@tk = '' OR s.MASV LIKE @tkLike OR s.HOLOT + N' ' + s.TEN LIKE @tkLike OR s.SOCCCD LIKE @tkLike) " +
                "ORDER BY s.MASV";
            return db.execute(sql,
                new SqlParameter("@nganh", maNganh),
                new SqlParameter("@khoa", maKhoaHoc),
                new SqlParameter("@tk", tuKhoa.Trim()),
                new SqlParameter("@tkLike", "%" + tuKhoa.Trim() + "%"));
        }

        
        // Lấy đầy đủ thông tin của một sinh viên để đổ lên các ô trên form khi chọn sinh viên đó.
        // Lấy thêm mã tỉnh từ bảng XAPHUONG để chọn lại đúng tỉnh, đúng xã. Không tìm thấy thì trả về null.
        public DataRow? getSinhVien(string maSV)
        {
            string sql = "SELECT s.*, x.MATINH FROM SINHVIEN s JOIN XAPHUONG x ON s.MAXA = x.MAXA " +
                         "WHERE s.MASV = @ma";
            DataTable kq = db.execute(sql, new SqlParameter("@ma", maSV));
            if (kq.Rows.Count == 0) return null;
            return kq.Rows[0];
        }

        
        // Lấy danh sách ngành để đổ vào ComboBox.
        public DataTable getDanhSachNganh()
        {
            return db.execute("SELECT MANGANH, TENNGANH FROM NGANH ORDER BY TENNGANH");
        }

        // Lấy danh sách khóa học để đổ vào ComboBox, khóa mới nhất lên đầu.
        public DataTable getDanhSachKhoaHoc()
        {
            return db.execute("SELECT MAKHOAHOC, TENKHOAHOC FROM KHOAHOC ORDER BY NAMBATDAU DESC");
        }

        // Lấy danh sách tỉnh, thành phố cho phần địa chỉ.
        public DataTable getDanhSachTinh()
        {
            return db.execute("SELECT MATINH, TENTINH FROM TINHTHANH ORDER BY TENTINH");
        }

        // Lấy danh sách xã, phường thuộc tỉnh đang chọn. Đổi tỉnh thì danh sách xã cũng đổi theo.
        public DataTable getDanhSachXa(string maTinh)
        {
            string sql = "SELECT MAXA, TENXA FROM XAPHUONG WHERE MATINH = @tinh ORDER BY TENXA";
            return db.execute(sql, new SqlParameter("@tinh", maTinh));
        }

        // Lấy danh sách các loại giấy tờ nhập học (có đánh dấu loại nào bắt buộc phải nộp).
        public DataTable getDanhSachGiayTo()
        {
            return db.execute("SELECT MAGIAYTO, TENGIAYTO, BATBUOC FROM GIAYTO ORDER BY MAGIAYTO");
        }

        // Lấy các giấy tờ mà sinh viên này đã nộp.
        public DataTable getGiayToDaNop(string maSV)
        {
            string sql = "SELECT MAGIAYTO, NGAYNOP FROM NOP WHERE MASV = @ma";
            return db.execute(sql, new SqlParameter("@ma", maSV));
        }

        
        // Kiểm tra mã sinh viên đã tồn tại chưa, tránh thêm trùng mã.
        public bool tonTaiMaSV(string maSV)
        {
            string sql = "SELECT MASV FROM SINHVIEN WHERE MASV = @ma";
            return db.execute(sql, new SqlParameter("@ma", maSV.Trim())).Rows.Count > 0;
        }

        
        // Kiểm tra số CCCD đã có sinh viên khác dùng chưa (mỗi người chỉ có một số CCCD).
        // maSVBoQua là sinh viên đang sửa, để khi sửa không bị báo trùng với chính mình.
        public bool tonTaiCCCD(string soCCCD, string maSVBoQua)
        {
            string sql = "SELECT MASV FROM SINHVIEN WHERE SOCCCD = @cccd AND MASV <> @ma";
            return db.execute(sql, new SqlParameter("@cccd", soCCCD.Trim()),
                                   new SqlParameter("@ma", maSVBoQua.Trim())).Rows.Count > 0;
        }

        // Đếm số học phần sinh viên đã đăng ký. Đã đăng ký học thì không cho xóa sinh viên.
        public int demDangKyHoc(string maSV)
        {
            string sql = "SELECT MAHP FROM DANGKYHOC WHERE MASV = @ma";
            return db.execute(sql, new SqlParameter("@ma", maSV)).Rows.Count;
        }

        // Kiểm tra sinh viên đã có tài khoản đăng nhập chưa, có rồi thì cũng không cho xóa.
        public bool coTaiKhoan(string maSV)
        {
            string sql = "SELECT TENDANGNHAP FROM TAIKHOAN WHERE MASV = @ma";
            return db.execute(sql, new SqlParameter("@ma", maSV)).Rows.Count > 0;
        }

        
        // Thêm sinh viên mới. Dữ liệu truyền vào dạng Dictionary: tên cột - giá trị,
        // code sẽ tự ghép tên các cột và tham số lại thành câu INSERT, nên không phải viết tay hơn 30 cột.
        public int themSinhVien(Dictionary<string, object?> duLieu)
        {
            string cot = string.Join(", ", duLieu.Keys);
            string thamSo = string.Join(", ", duLieu.Keys.Select(k => "@" + k));
            string sql = "INSERT INTO SINHVIEN (" + cot + ") VALUES (" + thamSo + ")";
            return db.executeNonQuery(sql, taoThamSo(duLieu));
        }

        // Cập nhật sinh viên, cũng tự ghép câu UPDATE từ Dictionary. Cột MASV dùng làm điều kiện WHERE nên không bị sửa.
        public int suaSinhVien(Dictionary<string, object?> duLieu)
        {
            string gan = string.Join(", ", duLieu.Keys.Where(k => k != "MASV").Select(k => k + " = @" + k));
            string sql = "UPDATE SINHVIEN SET " + gan + " WHERE MASV = @MASV";
            return db.executeNonQuery(sql, taoThamSo(duLieu));
        }

        // Xóa sinh viên. Việc đầu tiên là xóa các giấy tờ đã nộp trong bảng NOP, sau đó mới xóa sinh viên,
        // vì bảng NOP đang tham chiếu tới sinh viên nên phải xóa nó trước.
        public int xoaSinhVien(string maSV)
        {
            
            db.executeNonQuery("DELETE FROM NOP WHERE MASV = @ma", new SqlParameter("@ma", maSV));
            return db.executeNonQuery("DELETE FROM SINHVIEN WHERE MASV = @ma", new SqlParameter("@ma", maSV));
        }

       
        // Cập nhật danh sách giấy tờ đã nộp theo các ô sinh viên được tích trên form.
        // Giấy tờ mới được tích thì thêm vào bảng NOP với ngày nộp là hôm nay,
        // giấy tờ bị bỏ tích thì xóa ra, còn giấy tờ nộp từ trước thì giữ nguyên ngày nộp cũ.
        public void capNhatGiayTo(string maSV, List<string> giayToDaNop)
        {
            HashSet<string> daCo = new HashSet<string>();
            foreach (DataRow r in getGiayToDaNop(maSV).Rows)
                daCo.Add(r["MAGIAYTO"].ToString() ?? "");

            foreach (string ma in giayToDaNop)
            {
                if (!daCo.Contains(ma))
                    db.executeNonQuery("INSERT INTO NOP (MASV, MAGIAYTO, NGAYNOP) VALUES (@sv, @gt, @ngay)",
                        new SqlParameter("@sv", maSV), new SqlParameter("@gt", ma),
                        new SqlParameter("@ngay", DateTime.Today));
            }
            foreach (string ma in daCo)
            {
                if (!giayToDaNop.Contains(ma))
                    db.executeNonQuery("DELETE FROM NOP WHERE MASV = @sv AND MAGIAYTO = @gt",
                        new SqlParameter("@sv", maSV), new SqlParameter("@gt", ma));
            }
        }

        // Đổi Dictionary thành danh sách tham số, giá trị nào null thì lưu NULL.
        SqlParameter[] taoThamSo(Dictionary<string, object?> duLieu)
        {
            
            return duLieu.Select(kv => new SqlParameter("@" + kv.Key, kv.Value ?? DBNull.Value)).ToArray();
        }
    }
}