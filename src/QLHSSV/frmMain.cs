namespace QLHSSV
{
    // FORM CHÍNH: menu chia theo hành động, phân quyền theo vai trò
    //   Quản trị: Hệ thống, Cơ cấu tổ chức, Đào tạo (danh mục ít khi thay đổi, ảnh hưởng tới giáo vụ và sinh viên)
    //   Giáo vụ : Hệ thống, Nhập liệu, Đăng ký, Tra cứu, In ấn – Báo cáo
    //   Sinh viên: Hệ thống, Tra cứu (chỉ xem dữ liệu của mình)
    public partial class frmMain : Form
    {
        string tenDangNhap, hoTen, vaiTro;

        public bool DangXuat { get; private set; } = false;

        // Hàm khởi tạo form chính: nhận thông tin người vừa đăng nhập và lưu vào PhienDangNhap để các form khác dùng.
        // Sau đó gắn sự kiện cho từng mục menu, mỗi mục sẽ mở form chức năng tương ứng.
        public frmMain(string tenDangNhap, string hoTen, string vaiTro)
        {
            InitializeComponent();
            this.tenDangNhap = tenDangNhap;
            this.hoTen = hoTen;
            this.vaiTro = vaiTro;
            PhienDangNhap.TenDangNhap = tenDangNhap;
            PhienDangNhap.HoTen = hoTen;
            PhienDangNhap.VaiTro = vaiTro;

            Load += frmMain_Load;
            // Hệ thống
            mnuTaiKhoan.Click += (s, e) => moForm("TaiKhoan", () => new frmTaiKhoan());
            mnuDoiMatKhau.Click += (s, e) => { using frmDoiMatKhau f = new frmDoiMatKhau(); f.ShowDialog(this); };
            mnuDangXuat.Click += mnuDangXuat_Click;
            mnuThoat.Click += (s, e) => Close();
            // Cơ cấu tổ chức, Đào tạo (quản trị)
            mnuKhoa.Click += (s, e) => moForm("Khoa", () => new frmKhoa());
            mnuBoMon.Click += (s, e) => moForm("BoMon", () => new frmBoMon());
            mnuNganh.Click += (s, e) => moForm("Nganh", () => new frmNganh());
            mnuKhoaHoc.Click += (s, e) => moForm("KhoaHoc", () => new frmKhoaHoc());
            mnuHocPhan.Click += (s, e) => moForm("HocPhan", () => new frmHocPhan());
            mnuChuongTrinh.Click += (s, e) => moForm("ChuongTrinh", () => new frmChuongTrinhHoc());
            mnuHocKy.Click += (s, e) => moForm("HocKy", () => new frmHocKy());
            // Nhập liệu
            mnuHoSoSV.Click += (s, e) => moForm("HoSoSV", () => new frmSinhVien());
            mnuNhapDiem.Click += (s, e) => moForm("NhapDiem", () => new frmNhapDiem());
            // Đăng ký
            mnuDangKyHoc.Click += (s, e) => moForm("DangKyHoc", () => new frmDangKyHoc());
            // Tra cứu
            mnuBangDiem.Click += (s, e) => moForm("BangDiem", () => new frmBangDiem());
            mnuSoLieuThongKe.Click += (s, e) => moForm("SoLieuThongKe", () => new frmThongKe(false));
            mnuHoSoCuaToi.Click += (s, e) => moFormCuaToi("HoSoCuaToi", maSV => new frmHoSoCuaToi(maSV));
            mnuKetQuaCuaToi.Click += (s, e) => moFormCuaToi("KetQuaCuaToi", maSV => new frmBangDiem(maSV));
            // In ấn – Báo cáo
            mnuInHoSo.Click += (s, e) => moForm("InHoSo", () => new frmChonSinhVien(frmChonSinhVien.InHoSo));
            mnuInBangDiem.Click += (s, e) => moForm("InBangDiem", () => new frmChonSinhVien(frmChonSinhVien.InBangDiem));
            mnuInDanhSach.Click += (s, e) => moForm("InDanhSach", () => new frmChonSinhVien(frmChonSinhVien.InDanhSach));
            mnuBaoCaoThongKe.Click += (s, e) => moForm("BaoCaoThongKe", () => new frmThongKe(true));
        }

        // Khi form chính mở ra: hiện tên người dùng và vai trò ở thanh dưới, rồi ẩn hoặc hiện menu theo vai trò.
        void frmMain_Load(object? sender, EventArgs e)
        {
            lblNguoiDung.Text = "Người dùng: " + hoTen + " (" + tenDangNhap + ")   |   Vai trò: " + tenVaiTro(vaiTro);
            phanQuyen();
        }

        // Đổi mã vai trò trong cơ sở dữ liệu (ADMIN, GIAOVU, SINHVIEN) sang tên tiếng Việt để hiển thị.
        string tenVaiTro(string ma)
        {
            switch (ma)
            {
                case "ADMIN": return "Quản trị";
                case "GIAOVU": return "Giáo vụ";
                case "SINHVIEN": return "Sinh viên";
                default: return ma;
            }
        }

        // Phân quyền: vai trò nào thì chỉ thấy các menu của vai trò đó, menu không được phép thì bị ẩn đi.
        void phanQuyen()
        {
            bool quanTri = vaiTro == "ADMIN", giaoVu = vaiTro == "GIAOVU", sinhVien = vaiTro == "SINHVIEN";

            mnuTaiKhoan.Visible = quanTri;
            mnuCoCau.Visible = quanTri;
            mnuDaoTao.Visible = quanTri;

            mnuNhapLieu.Visible = giaoVu;
            mnuDangKy.Visible = giaoVu;
            mnuInAn.Visible = giaoVu;

            mnuTraCuu.Visible = giaoVu || sinhVien;
            mnuBangDiem.Visible = giaoVu;
            mnuSoLieuThongKe.Visible = giaoVu;
            mnuHoSoCuaToi.Visible = sinhVien;
            mnuKetQuaCuaToi.Visible = sinhVien;
        }

        // Mở một form chức năng; mỗi chức năng (khóa) chỉ mở một cửa sổ, chọn lại thì đưa cửa sổ đó lên trước
        void moForm(string khoa, Func<Form> taoForm)
        {
            foreach (Form f in Application.OpenForms)
            {
                if (f.Tag as string == khoa)
                {
                    if (f.WindowState == FormWindowState.Minimized) f.WindowState = FormWindowState.Normal;
                    f.Activate();
                    return;
                }
            }
            Form formMoi = taoForm();
            formMoi.Tag = khoa;
            formMoi.Show(this);
        }

        // Sinh viên chỉ mở được dữ liệu của chính mình (mã SV gắn với tài khoản)
        void moFormCuaToi(string khoa, Func<string, Form> taoForm)
        {
            string maSV = new TaiKhoan().layMaSV(tenDangNhap);
            if (maSV == "")
            {
                MessageBox.Show("Tài khoản này chưa được gắn với hồ sơ sinh viên nào.", "Thông báo");
                return;
            }
            moForm(khoa, () => taoForm(maSV));
        }

        // Đăng xuất: hỏi lại cho chắc, đồng ý thì đánh dấu DangXuat rồi đóng form chính,
        // Program sẽ dựa vào đó để mở lại form đăng nhập.
        void mnuDangXuat_Click(object? sender, EventArgs e)
        {
            DialogResult traLoi = MessageBox.Show("Đăng xuất khỏi hệ thống?", "Xác nhận",
                                                  MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (traLoi != DialogResult.Yes) return;
            DangXuat = true;
            Close();
        }
    }
}
