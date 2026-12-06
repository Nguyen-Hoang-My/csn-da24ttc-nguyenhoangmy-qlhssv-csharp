using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho sinh viên xem hồ sơ của chính mình (Tra cứu > Hồ sơ của tôi).
    // Chỉ hiển thị, không có ô nhập nào nên sinh viên không tự sửa được hồ sơ.
    // Muốn thay đổi thông tin (số điện thoại, email, địa chỉ...), sinh viên lên phòng giáo vụ đề nghị cập nhật.
    public partial class frmHoSoCuaToi : Form
    {
        InAn inAn;
        string maSV;

        // Hàm khởi tạo không tham số để Visual Studio mở được form trong màn hình thiết kế.
        public frmHoSoCuaToi() : this("") { }

        // Hàm khởi tạo form: nhận mã sinh viên của tài khoản đang đăng nhập.
        public frmHoSoCuaToi(string maSV)
        {
            InitializeComponent();
            inAn = new InAn();
            this.maSV = maSV;
            Load += frmHoSoCuaToi_Load;
        }

        // Khi form vừa mở: lấy hồ sơ của sinh viên, sau đó chia ra thành từng nhóm thông tin
        // (cá nhân, học tập, liên hệ, tuyển sinh) và cuối cùng là bảng giấy tờ đã nộp.
        void frmHoSoCuaToi_Load(object? sender, EventArgs e)
        {
            try
            {
                DataTable bang = inAn.getHoSo(maSV);
                if (bang.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy hồ sơ của sinh viên " + maSV + ".", "Thông báo");
                    return;
                }
                DataRow sv = bang.Rows[0];
                lblTieuDe.Text = "HỒ SƠ SINH VIÊN  -  " + sv["MASV"] + "  -  " + sv["HOTEN"];

                themNhom("I. THÔNG TIN CÁ NHÂN", sv, anhThe(sv),
                    ("Mã sinh viên", "MASV"), ("Họ và tên", "HOTEN"), ("Ngày sinh", "NGAYSINH"),
                    ("Giới tính", "GIOITINH"), ("Số CCCD", "SOCCCD"), ("Ngày cấp CCCD", "NGAYCAPCCCD"),
                    ("Dân tộc", "DANTOC"), ("Tôn giáo", "TONGIAO"), ("Quốc tịch", "QUOCTICH"),
                    ("Nơi sinh", "NOISINH"), ("Quê quán", "QUEQUAN"));
                themNhom("II. THÔNG TIN HỌC TẬP", sv, null,
                    ("Khoa", "TENKHOA"), ("Ngành", "TENNGANH"), ("Khóa học", "TENKHOAHOC"),
                    ("Lớp", "MALOP"), ("Hệ đào tạo", "HEDAOTAO"), ("Ngày nhập học", "NGAYNHAPHOC"),
                    ("Tình trạng", "TINHTRANG"));
                themNhom("III. LIÊN HỆ VÀ GIA ĐÌNH", sv, null,
                    ("Địa chỉ thường trú", "*DIACHI"), ("Số điện thoại", "SODIENTHOAI"), ("Email", "EMAIL"),
                    ("Email phụ", "EMAILPHU"), ("Họ tên cha", "HOTENCHA"), ("Họ tên mẹ", "HOTENME"));
                themNhom("IV. THÔNG TIN TUYỂN SINH", sv, null,
                    ("Trường THPT", "TRUONGTHPT"), ("Năm tốt nghiệp", "NAMTNTHPT"),
                    ("Phương thức", "PHUONGTHUCXETTUYEN"), ("Tổ hợp", "TOHOPXETTUYEN"),
                    ("Điểm xét tuyển", "DIEMXETTUYEN"), ("Đối tượng ưu tiên", "DOITUONGUUTIEN"),
                    ("Khu vực ưu tiên", "KHUVUCUUTIEN"));
                themGiayTo(inAn.getGiayTo(maSV));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
        }

        // Đổi dữ liệu ảnh thẻ (mảng byte) thành hình để hiện lên form, không có ảnh thì trả về null.
        Image? anhThe(DataRow sv)
        {
            if (sv["ANH"] is not byte[] duLieu) return null;
            using MemoryStream luong = new MemoryStream(duLieu);
            using Image goc = Image.FromStream(luong);
            return new Bitmap(goc);
        }

        // Một nhóm thông tin: GroupBox gồm các cặp "nhãn: giá trị" xếp 2 cột, kèm ảnh thẻ nếu có
        void themNhom(string tieuDe, DataRow sv, Image? anh, params (string nhan, string cot)[] cacDong)
        {
            GroupBox nhom = new GroupBox
            {
                Text = tieuDe,
                Font = new Font(Font, FontStyle.Bold),
                Width = 900,
                Margin = new Padding(10, 6, 10, 6)
            };
            Font chuThuong = new Font(Font, FontStyle.Regular);
            Font chuDam = new Font(Font, FontStyle.Bold);

            // Mỗi hàng 2 cặp; trường có dấu * ở đầu (ví dụ địa chỉ) chiếm trọn một hàng
            int viTri = 0;
            foreach (var (nhan, tenCot) in cacDong)
            {
                bool caHang = tenCot.StartsWith("*");
                string cotDuLieu = tenCot.TrimStart('*');
                if (caHang && viTri % 2 == 1) viTri++;
                int cot = viTri % 2, hang = viTri / 2;
                int x = 15 + cot * 360, y = 28 + hang * 28;
                nhom.Controls.Add(new Label
                {
                    Text = nhan + ":",
                    Font = chuThuong,
                    Location = new Point(x, y),
                    Size = new Size(125, 22),
                    ForeColor = SystemColors.GrayText
                });
                string giaTri = sv[cotDuLieu]?.ToString() ?? "";
                nhom.Controls.Add(new Label
                {
                    Text = giaTri == "" ? "—" : giaTri,
                    Font = chuDam,
                    Location = new Point(x + 125, y),
                    Size = new Size(caHang ? 600 : 230, 22),
                    AutoEllipsis = true
                });
                viTri += caHang ? 2 : 1;
            }
            int cao = 28 + ((viTri + 1) / 2) * 28 + 10;

            if (anh != null)
            {
                nhom.Controls.Add(new PictureBox
                {
                    Image = anh,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BorderStyle = BorderStyle.FixedSingle,
                    Location = new Point(760, 25),
                    Size = new Size(120, 160)
                });
                cao = Math.Max(cao, 195);
            }
            nhom.Height = cao;
            pnlNoiDung.Controls.Add(nhom);
        }

        // Tạo nhóm "Giấy tờ trong hồ sơ" gồm một lưới liệt kê các giấy tờ.
        // Giấy tờ bắt buộc mà chưa nộp thì tô chữ màu đỏ để sinh viên biết còn thiếu.
        void themGiayTo(DataTable giayTo)
        {
            GroupBox nhom = new GroupBox
            {
                Text = "V. GIẤY TỜ TRONG HỒ SƠ",
                Font = new Font(Font, FontStyle.Bold),
                Width = 900,
                Height = 60 + giayTo.Rows.Count * 24,
                Margin = new Padding(10, 6, 10, 6)
            };
            DataGridView luoi = new DataGridView
            {
                Font = new Font(Font, FontStyle.Regular),
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window
            };
            nhom.Controls.Add(luoi);
            pnlNoiDung.Controls.Add(nhom);

            luoi.DataSource = giayTo;
            luoi.Columns["STT"].HeaderText = "STT";
            luoi.Columns["TENGIAYTO"].HeaderText = "Tên giấy tờ";
            luoi.Columns["BATBUOC"].HeaderText = "Bắt buộc";
            luoi.Columns["TINHTRANG"].HeaderText = "Tình trạng";
            luoi.Columns["NGAYNOP"].HeaderText = "Ngày nộp";
            luoi.Columns["HINHTHUC"].HeaderText = "Hình thức";
            luoi.Columns["STT"].FillWeight = 20;
            luoi.Columns["TENGIAYTO"].FillWeight = 160;
            luoi.DataBindingComplete += (s, e) =>
            {
                foreach (DataGridViewRow dong in luoi.Rows)
                {
                    bool thieu = dong.Cells["BATBUOC"].Value?.ToString() == "Có"
                                 && dong.Cells["TINHTRANG"].Value?.ToString() == "Chưa nộp";
                    if (thieu) dong.DefaultCellStyle.ForeColor = Color.Firebrick;
                }
                luoi.ClearSelection();
            };
        }
    }
}
