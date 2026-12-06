using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho bộ môn: nhận thao tác, gọi lớp BoMon, hiện kết quả.
    public partial class frmBoMon : Form
    {
        BoMon boMon;

        // Hàm khởi tạo form: tạo đối tượng BoMon và gắn các sự kiện cho lưới, các nút Thêm, Sửa, Xóa, Làm mới, Tìm.
        public frmBoMon()
        {
            InitializeComponent();
            boMon = new BoMon();

            Load += frmBoMon_Load;
            dgvBoMon.CellClick += dgvBoMon_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
        }

        // Khi form vừa mở: cài đặt lưới chỉ để xem và chọn cả dòng, gắn ràng buộc nhập liệu cho từng ô
        // (ô nào chỉ nhập số, ô nào nhập mã viết hoa, độ dài tối đa...), sau đó nạp danh sách bộ môn lên lưới.
        void frmBoMon_Load(object? sender, EventArgs e)
        {
            
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboKhoa.DisplayMember = "TENKHOA";
            cboKhoa.ValueMember = "MAKHOA";
            cboKhoa.DataSource = boMon.getDanhSachKhoa();

            dgvBoMon.ReadOnly = true;
            dgvBoMon.AllowUserToAddRows = false;
            dgvBoMon.MultiSelect = false;
            dgvBoMon.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapMa(txtMaBoMon, 10);
            txtTenBoMon.MaxLength = 100;
            txtTruongBoMon.MaxLength = 100;
            RangBuoc.khongKhoangTrang(txtEmail, 100, "Email không có khoảng trắng.");
            RangBuoc.chiNhapSo(txtSoNoiBo, 5, "Số nội bộ chỉ gồm chữ số (tối đa 5 số).");
            RangBuoc.khongKhoangTrang(txtTrangThongTin, 200, "Địa chỉ trang thông tin không có khoảng trắng.");
            txtMoTa.MaxLength = 1000;

            napLuoi(boMon.getAllBoMon());
            lamMoi();
        }

        // Đưa bảng dữ liệu lên lưới và đặt lại tiêu đề các cột bằng tiếng Việt cho dễ đọc.
        void napLuoi(DataTable bang)
        {
            dgvBoMon.DataSource = bang;
            dgvBoMon.Columns["MAKHOA"].Visible = false;   
            dgvBoMon.Columns["MABOMON"].HeaderText = "Mã bộ môn";
            dgvBoMon.Columns["TENBOMON"].HeaderText = "Tên bộ môn";
            dgvBoMon.Columns["TENKHOA"].HeaderText = "Thuộc khoa";
            dgvBoMon.Columns["TRUONGBOMON"].HeaderText = "Trưởng bộ môn";
            dgvBoMon.Columns["EMAILBOMON"].HeaderText = "Email";
            dgvBoMon.Columns["SONOIBOBOMON"].HeaderText = "Số nội bộ";
            dgvBoMon.Columns["TRANGTHONGTINBOMON"].HeaderText = "Trang thông tin";
            dgvBoMon.Columns["MOTABOMON"].HeaderText = "Mô tả";
            dgvBoMon.Columns["TENBOMON"].Width = 200;
            dgvBoMon.Columns["TENKHOA"].Width = 200;
            dgvBoMon.ClearSelection();
        }

        // Xóa trắng các ô nhập để chuẩn bị thêm bộ môn mới. Lúc này chỉ bật nút Thêm, còn nút Sửa và Xóa thì tắt.
        void lamMoi()
        {
            txtMaBoMon.Clear();
            txtTenBoMon.Clear();
            if (cboKhoa.Items.Count > 0) cboKhoa.SelectedIndex = 0;
            txtTruongBoMon.Clear();
            txtEmail.Clear();
            txtSoNoiBo.Clear();
            txtTrangThongTin.Clear();
            txtMoTa.Clear();

            txtMaBoMon.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvBoMon.ClearSelection();
            txtMaBoMon.Focus();
        }

        // Kiểm tra các thông tin bắt buộc đã được điền hay chưa và dữ liệu có đúng dạng không.
        // Nếu chưa thì báo lỗi, đưa con trỏ về ô bị thiếu và trả về false, đủ hết thì trả về true.
        bool duLieuHopLe()
        {
            if (txtMaBoMon.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mã bộ môn.", "Thiếu thông tin");
                txtMaBoMon.Focus();
                return false;
            }
            if (txtTenBoMon.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên bộ môn.", "Thiếu thông tin");
                txtTenBoMon.Focus();
                return false;
            }
            if (cboKhoa.SelectedValue == null)
            {
                MessageBox.Show("Chưa chọn khoa. Nếu danh sách trống, hãy thêm khoa trước.", "Thiếu thông tin");
                cboKhoa.Focus();
                return false;
            }
            if (!RangBuoc.emailHopLe(txtEmail.Text))
            {
                MessageBox.Show("Email không đúng dạng, ví dụ ten@tvu.edu.vn.", "Dữ liệu không hợp lệ");
                txtEmail.Focus();
                return false;
            }
            return true;
        }

        // Khi bấm vào một dòng trên lưới thì đưa thông tin của dòng đó lên các ô nhập để xem hoặc sửa.
        // Mã là khóa chính nên bị khóa lại không cho sửa, nút Thêm tắt, nút Sửa và Xóa được bật.
        void dgvBoMon_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvBoMon.Rows[e.RowIndex];

            txtMaBoMon.Text = layO(dong, "MABOMON");
            txtTenBoMon.Text = layO(dong, "TENBOMON");
            cboKhoa.SelectedValue = layO(dong, "MAKHOA");   
            txtTruongBoMon.Text = layO(dong, "TRUONGBOMON");
            txtEmail.Text = layO(dong, "EMAILBOMON");
            txtSoNoiBo.Text = layO(dong, "SONOIBOBOMON");
            txtTrangThongTin.Text = layO(dong, "TRANGTHONGTINBOMON");
            txtMoTa.Text = layO(dong, "MOTABOMON");

            txtMaBoMon.Enabled = false;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một ô trên dòng đang chọn, ô trống thì trả về chuỗi rỗng.
        string layO(DataGridViewRow dong, string tenCot)
        {
            return dong.Cells[tenCot].Value?.ToString() ?? "";
        }

        // Lấy mã khoa đang chọn trong ComboBox khoa.
        string maKhoaDangChon()
        {
            return cboKhoa.SelectedValue?.ToString() ?? "";
        }

        // Quá trình thêm một bộ môn được diễn ra như sau: việc đầu tiên là kiểm tra các thông tin bắt buộc đã được điền chưa, chưa thì báo lỗi.
        // Kế tiếp kiểm tra mã có bị trùng không. Nếu đáp ứng đủ điều kiện thì chuyển thông tin vào cơ sở dữ liệu,
        // sau đó nạp lại lưới để hiển thị bộ môn vừa thêm và làm mới các ô nhập.
        void btnThem_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                if (boMon.tonTaiMaBoMon(txtMaBoMon.Text))
                {
                    MessageBox.Show("Mã bộ môn này đã có rồi.", "Trùng mã");
                    txtMaBoMon.Focus();
                    return;
                }
                boMon.themBoMon(txtMaBoMon.Text, maKhoaDangChon(), txtTenBoMon.Text, txtTruongBoMon.Text,
                                txtEmail.Text, txtSoNoiBo.Text, txtTrangThongTin.Text, txtMoTa.Text);
                napLuoi(boMon.getAllBoMon());
                lamMoi();
                MessageBox.Show("Đã thêm bộ môn.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Sửa bộ môn đang chọn: kiểm tra dữ liệu giống như khi thêm, hợp lệ thì cập nhật vào cơ sở dữ liệu rồi nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                boMon.suaBoMon(txtMaBoMon.Text, maKhoaDangChon(), txtTenBoMon.Text, txtTruongBoMon.Text,
                               txtEmail.Text, txtSoNoiBo.Text, txtTrangThongTin.Text, txtMoTa.Text);
                napLuoi(boMon.getAllBoMon());
                lamMoi();
                MessageBox.Show("Đã cập nhật.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa bộ môn đang chọn. Việc đầu tiên là kiểm tra bộ môn này còn ngành hay không,
        // nếu còn thì không cho xóa để dữ liệu không bị mất liên kết. Không còn thì hỏi lại cho chắc rồi mới xóa.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                int soNganh = boMon.demNganh(txtMaBoMon.Text);
                if (soNganh > 0)
                {
                    MessageBox.Show("Bộ môn này đang quản lý " + soNganh + " ngành nên không xóa được.",
                                    "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa bộ môn " + txtTenBoMon.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                boMon.xoaBoMon(txtMaBoMon.Text);
                napLuoi(boMon.getAllBoMon());
                lamMoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Bỏ từ khóa tìm kiếm, nạp lại toàn bộ danh sách và xóa trắng các ô nhập.
        void btnLamMoi_Click(object? sender, EventArgs e)
        {
            txtTimKiem.Clear();
            
            cboKhoa.DataSource = boMon.getDanhSachKhoa();
            napLuoi(boMon.getAllBoMon());
            lamMoi();
        }

        // Tìm bộ môn theo từ khóa trong ô tìm kiếm và chỉ hiện các dòng tìm được lên lưới.
        void btnTim_Click(object? sender, EventArgs e)
        {
            try
            {
                napLuoi(boMon.timBoMon(txtTimKiem.Text));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}