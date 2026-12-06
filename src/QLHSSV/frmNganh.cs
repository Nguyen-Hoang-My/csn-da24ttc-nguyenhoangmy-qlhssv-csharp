using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho ngành học
    public partial class frmNganh : Form
    {
        Nganh nganh;

        // Hàm khởi tạo form: tạo đối tượng Nganh và gắn các sự kiện cho lưới, các nút Thêm, Sửa, Xóa, Làm mới, Tìm.
        public frmNganh()
        {
            InitializeComponent();
            nganh = new Nganh();

            Load += frmNganh_Load;
            dgvNganh.CellClick += dgvNganh_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
        }

        // Khi form vừa mở: cài đặt lưới chỉ để xem và chọn cả dòng, gắn ràng buộc nhập liệu cho từng ô
        // (ô nào chỉ nhập số, ô nào nhập mã viết hoa, độ dài tối đa...), sau đó nạp danh sách ngành lên lưới.
        void frmNganh_Load(object? sender, EventArgs e)
        {
            
            cboBoMon.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBoMon.DisplayMember = "TENBOMON";
            cboBoMon.ValueMember = "MABOMON";
            cboBoMon.DataSource = nganh.getDanhSachBoMon();

            dgvNganh.ReadOnly = true;
            dgvNganh.AllowUserToAddRows = false;
            dgvNganh.MultiSelect = false;
            dgvNganh.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapSo(txtMaNganh, 7, "Mã ngành là mã 7 chữ số của Bộ GD&ĐT, ví dụ 7480201.");
            txtTenNganh.MaxLength = 100;
            RangBuoc.chiNhapSoThapPhan(txtThoiGian, 3, "Số năm đào tạo chỉ gồm chữ số và dấu chấm, ví dụ 4 hoặc 4.5.");
            txtMoTa.MaxLength = 1000;

            napLuoi(nganh.getAllNganh());
            lamMoi();
        }

        // Đưa bảng dữ liệu lên lưới và đặt lại tiêu đề các cột bằng tiếng Việt cho dễ đọc.
        void napLuoi(DataTable bang)
        {
            dgvNganh.DataSource = bang;
            dgvNganh.Columns["MABOMON"].Visible = false;
            dgvNganh.Columns["MANGANH"].HeaderText = "Mã ngành";
            dgvNganh.Columns["TENNGANH"].HeaderText = "Tên ngành";
            dgvNganh.Columns["TENBOMON"].HeaderText = "Bộ môn quản lý";
            dgvNganh.Columns["TENKHOA"].HeaderText = "Khoa";
            dgvNganh.Columns["THOIGIANDAOTAO"].HeaderText = "Số năm đào tạo";
            dgvNganh.Columns["MOTANGANHHOC"].HeaderText = "Mô tả";
            dgvNganh.Columns["TENNGANH"].Width = 180;
            dgvNganh.Columns["TENBOMON"].Width = 180;
            dgvNganh.Columns["TENKHOA"].Width = 180;
            dgvNganh.ClearSelection();
        }

        // Xóa trắng các ô nhập để chuẩn bị thêm ngành mới. Lúc này chỉ bật nút Thêm, còn nút Sửa và Xóa thì tắt.
        void lamMoi()
        {
            txtMaNganh.Clear();
            txtTenNganh.Clear();
            if (cboBoMon.Items.Count > 0) cboBoMon.SelectedIndex = 0;
            txtThoiGian.Text = "4";
            txtMoTa.Clear();

            txtMaNganh.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvNganh.ClearSelection();
            txtMaNganh.Focus();
        }

        
        // Đọc số năm đào tạo trong ô nhập, cho phép gõ dấu phẩy hoặc dấu chấm.
        // Hợp lệ (từ 1 đến 7 năm) thì trả về số đó, sai thì trả về -1.
        decimal docThoiGian()
        {
            string s = txtThoiGian.Text.Trim().Replace(',', '.');
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal kq)
                && kq >= 1 && kq <= 7)
                return Math.Round(kq, 1);
            return -1;
        }

        // Kiểm tra các thông tin bắt buộc đã được điền hay chưa và dữ liệu có đúng dạng không.
        // Nếu chưa thì báo lỗi, đưa con trỏ về ô bị thiếu và trả về false, đủ hết thì trả về true.
        bool duLieuHopLe()
        {
            if (txtMaNganh.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mã ngành.", "Thiếu thông tin");
                txtMaNganh.Focus();
                return false;
            }
            if (txtTenNganh.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên ngành.", "Thiếu thông tin");
                txtTenNganh.Focus();
                return false;
            }
            if (cboBoMon.SelectedValue == null)
            {
                MessageBox.Show("Chưa chọn bộ môn. Nếu danh sách trống, hãy thêm bộ môn trước.", "Thiếu thông tin");
                cboBoMon.Focus();
                return false;
            }
            if (docThoiGian() < 0)
            {
                MessageBox.Show("Số năm đào tạo phải là số từ 1 đến 7, ví dụ 4 hoặc 4.5.", "Sai dữ liệu");
                txtThoiGian.Focus();
                return false;
            }
            return true;
        }

        // Khi bấm vào một dòng trên lưới thì đưa thông tin của dòng đó lên các ô nhập để xem hoặc sửa.
        // Mã là khóa chính nên bị khóa lại không cho sửa, nút Thêm tắt, nút Sửa và Xóa được bật.
        void dgvNganh_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvNganh.Rows[e.RowIndex];

            txtMaNganh.Text = layO(dong, "MANGANH");
            txtTenNganh.Text = layO(dong, "TENNGANH");
            cboBoMon.SelectedValue = layO(dong, "MABOMON");
            
            if (dong.Cells["THOIGIANDAOTAO"].Value is decimal tg)
                txtThoiGian.Text = tg.ToString("0.0", CultureInfo.InvariantCulture);
            txtMoTa.Text = layO(dong, "MOTANGANHHOC");

            txtMaNganh.Enabled = false;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một ô trên dòng đang chọn, ô trống thì trả về chuỗi rỗng.
        string layO(DataGridViewRow dong, string tenCot)
        {
            return dong.Cells[tenCot].Value?.ToString() ?? "";
        }

        // Lấy mã bộ môn đang chọn trong ComboBox bộ môn.
        string maBoMonDangChon()
        {
            return cboBoMon.SelectedValue?.ToString() ?? "";
        }

        // Quá trình thêm một ngành được diễn ra như sau: việc đầu tiên là kiểm tra các thông tin bắt buộc đã được điền chưa, chưa thì báo lỗi.
        // Kế tiếp kiểm tra mã có bị trùng không. Nếu đáp ứng đủ điều kiện thì chuyển thông tin vào cơ sở dữ liệu,
        // sau đó nạp lại lưới để hiển thị ngành vừa thêm và làm mới các ô nhập.
        void btnThem_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                if (nganh.tonTaiMaNganh(txtMaNganh.Text))
                {
                    MessageBox.Show("Mã ngành này đã có rồi.", "Trùng mã");
                    txtMaNganh.Focus();
                    return;
                }
                nganh.themNganh(txtMaNganh.Text, maBoMonDangChon(), txtTenNganh.Text, docThoiGian(), txtMoTa.Text);
                napLuoi(nganh.getAllNganh());
                lamMoi();
                MessageBox.Show("Đã thêm ngành.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Sửa ngành đang chọn: kiểm tra dữ liệu giống như khi thêm, hợp lệ thì cập nhật vào cơ sở dữ liệu rồi nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                nganh.suaNganh(txtMaNganh.Text, maBoMonDangChon(), txtTenNganh.Text, docThoiGian(), txtMoTa.Text);
                napLuoi(nganh.getAllNganh());
                lamMoi();
                MessageBox.Show("Đã cập nhật.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa ngành đang chọn. Việc đầu tiên là kiểm tra ngành này còn sinh viên hoặc học phần trong chương trình học hay không,
        // nếu còn thì không cho xóa để dữ liệu không bị mất liên kết. Không còn thì hỏi lại cho chắc rồi mới xóa.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                int soSV = nganh.demSinhVien(txtMaNganh.Text);
                int soHP = nganh.demHocPhanTrongChuongTrinh(txtMaNganh.Text);
                if (soSV > 0 || soHP > 0)
                {
                    MessageBox.Show("Ngành này đang có " + soSV + " sinh viên và " + soHP +
                                    " học phần trong chương trình học nên không xóa được.", "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa ngành " + txtTenNganh.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                nganh.xoaNganh(txtMaNganh.Text);
                napLuoi(nganh.getAllNganh());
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
            cboBoMon.DataSource = nganh.getDanhSachBoMon();
            napLuoi(nganh.getAllNganh());
            lamMoi();
        }

        // Tìm ngành theo từ khóa trong ô tìm kiếm và chỉ hiện các dòng tìm được lên lưới.
        void btnTim_Click(object? sender, EventArgs e)
        {
            try
            {
                napLuoi(nganh.timNganh(txtTimKiem.Text));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}