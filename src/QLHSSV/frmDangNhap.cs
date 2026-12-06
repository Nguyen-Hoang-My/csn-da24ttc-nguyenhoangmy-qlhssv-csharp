using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // FORM ĐĂNG NHẬP: là form mở ra đầu tiên khi chạy chương trình.
    // Đăng nhập đúng thì lưu lại tên đăng nhập, họ tên, vai trò để form chính biết cần mở menu nào.
    public partial class frmDangNhap : Form
    {
        TaiKhoan taiKhoan;

       
        public string TenDangNhap { get; private set; } = "";
        public string HoTen { get; private set; } = "";
        public string VaiTro { get; private set; } = "";

        // Hàm khởi tạo form: gắn sự kiện cho nút Đăng nhập, nút Thoát và ô tích hiện mật khẩu.
        public frmDangNhap()
        {
            InitializeComponent();
            taiKhoan = new TaiKhoan();

            btnDangNhap.Click += btnDangNhap_Click;
            btnThoat.Click += (s, e) => { DialogResult = DialogResult.Cancel; };
            chkHienMatKhau.CheckedChanged += (s, e) =>
            {
                txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
            };
        }

        // Khi bấm Đăng nhập: việc đầu tiên là kiểm tra đã nhập tên đăng nhập và mật khẩu chưa.
        // Kế tiếp gọi lớp TaiKhoan để so với cơ sở dữ liệu. Sai thì báo lỗi và xóa ô mật khẩu cho nhập lại,
        // tài khoản bị khóa thì cũng không cho vào. Đúng hết thì đóng form với kết quả OK để mở form chính.
        void btnDangNhap_Click(object? sender, EventArgs e)
        {
            if (txtTenDangNhap.Text.Trim() == "" || txtMatKhau.Text == "")
            {
                MessageBox.Show("Nhập tên đăng nhập và mật khẩu.", "Thiếu thông tin");
                return;
            }
            try
            {
                DataRow? tk = taiKhoan.dangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                if (tk == null)
                {
                    MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu.", "Đăng nhập thất bại");
                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }
                if (!(bool)tk["TRANGTHAI"])
                {
                    MessageBox.Show("Tài khoản này đã bị khóa.", "Đăng nhập thất bại");
                    return;
                }
                TenDangNhap = tk["TENDANGNHAP"].ToString() ?? "";
                HoTen = tk["HOTEN"].ToString() ?? "";
                VaiTro = tk["VAITRO"].ToString() ?? "";
                DialogResult = DialogResult.OK;    
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Không kết nối được CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}