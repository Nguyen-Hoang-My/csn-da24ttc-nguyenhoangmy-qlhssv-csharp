using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN: nhận thao tác của người dùng, gọi lớp Khoa, hiện kết quả.
    public partial class frmKhoa : Form
    {
        Khoa khoa;

        // Hàm khởi tạo form: tạo đối tượng Khoa và gắn các sự kiện cho lưới, các nút Thêm, Sửa, Xóa, Làm mới, Tìm.
        public frmKhoa()
        {
            InitializeComponent();
            khoa = new Khoa();

            Load += frmKhoa_Load;
            dgvKhoa.CellClick += dgvKhoa_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
        }

        // Khi form vừa mở: cài đặt lưới chỉ để xem và chọn cả dòng, gắn ràng buộc nhập liệu cho từng ô
        // (ô nào chỉ nhập số, ô nào nhập mã viết hoa, độ dài tối đa...), sau đó nạp danh sách khoa lên lưới.
        void frmKhoa_Load(object? sender, EventArgs e)
        {
            cboLoaiDonVi.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiDonVi.Items.Clear();
            cboLoaiDonVi.Items.AddRange(new object[] { "Khoa", "Trường", "Viện", "Trung tâm" });

            dgvKhoa.ReadOnly = true;
            dgvKhoa.AllowUserToAddRows = false;
            dgvKhoa.MultiSelect = false;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapMa(txtMaKhoa, 10);
            txtTenKhoa.MaxLength = 100;
            txtTenTiengAnh.MaxLength = 100;
            RangBuoc.chiNhapMa(txtTenVietTat, 10);
            txtTruongDonVi.MaxLength = 100;
            RangBuoc.chiNhapSo(txtSDT, 11, "Điện thoại chỉ gồm chữ số, ví dụ 02943855246.");
            RangBuoc.chiNhapSo(txtSoNoiBo, 5, "Số nội bộ chỉ gồm chữ số (tối đa 5 số).");
            RangBuoc.khongKhoangTrang(txtEmail, 100, "Email không có khoảng trắng.");
            RangBuoc.khongKhoangTrang(txtWebsite, 100, "Website không có khoảng trắng.");
            txtDiaChi.MaxLength = 200;
            txtMoTa.MaxLength = 1000;

            napLuoi(khoa.getAllKhoa());
            lamMoi();
        }

        // Đưa bảng dữ liệu lên lưới và đặt lại tiêu đề các cột bằng tiếng Việt cho dễ đọc.
        void napLuoi(DataTable bang)
        {
            dgvKhoa.DataSource = bang;
            dgvKhoa.Columns["MAKHOA"].HeaderText = "Mã khoa";
            dgvKhoa.Columns["TENKHOA"].HeaderText = "Tên khoa";
            dgvKhoa.Columns["TENTIENGANH"].HeaderText = "Tên tiếng Anh";
            dgvKhoa.Columns["TENVIETTAT"].HeaderText = "Viết tắt";
            dgvKhoa.Columns["LOAIDONVI"].HeaderText = "Loại đơn vị";
            dgvKhoa.Columns["TRUONGDONVI"].HeaderText = "Trưởng đơn vị";
            dgvKhoa.Columns["SDTKHOA"].HeaderText = "Điện thoại";
            dgvKhoa.Columns["SONOIBOKHOA"].HeaderText = "Số nội bộ";
            dgvKhoa.Columns["EMAILKHOA"].HeaderText = "Email";
            dgvKhoa.Columns["WEBSITEKHOA"].HeaderText = "Website";
            dgvKhoa.Columns["DIACHIKHOA"].HeaderText = "Địa chỉ";
            dgvKhoa.Columns["MOTAKHOA"].HeaderText = "Mô tả";
            dgvKhoa.Columns["TENKHOA"].Width = 200;
            dgvKhoa.ClearSelection();
        }

        // Xóa trắng các ô nhập để chuẩn bị thêm khoa mới. Lúc này chỉ bật nút Thêm, còn nút Sửa và Xóa thì tắt.
        void lamMoi()
        {
            txtMaKhoa.Clear();
            txtTenKhoa.Clear();
            txtTenTiengAnh.Clear();
            txtTenVietTat.Clear();
            cboLoaiDonVi.SelectedIndex = 0;
            txtTruongDonVi.Clear();
            txtSDT.Clear();
            txtSoNoiBo.Clear();
            txtEmail.Clear();
            txtWebsite.Clear();
            txtDiaChi.Clear();
            txtMoTa.Clear();

            txtMaKhoa.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvKhoa.ClearSelection();
            txtMaKhoa.Focus();
        }

        // Kiểm tra các thông tin bắt buộc đã được điền hay chưa và dữ liệu có đúng dạng không.
        // Nếu chưa thì báo lỗi, đưa con trỏ về ô bị thiếu và trả về false, đủ hết thì trả về true.
        bool duLieuHopLe()
        {
            if (txtMaKhoa.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mã khoa.", "Thiếu thông tin");
                txtMaKhoa.Focus();
                return false;
            }
            if (txtTenKhoa.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên khoa.", "Thiếu thông tin");
                txtTenKhoa.Focus();
                return false;
            }
            if (cboLoaiDonVi.SelectedIndex < 0)
            {
                MessageBox.Show("Chưa chọn loại đơn vị.", "Thiếu thông tin");
                cboLoaiDonVi.Focus();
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
        void dgvKhoa_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvKhoa.Rows[e.RowIndex];

            txtMaKhoa.Text = layO(dong, "MAKHOA");
            txtTenKhoa.Text = layO(dong, "TENKHOA");
            txtTenTiengAnh.Text = layO(dong, "TENTIENGANH");
            txtTenVietTat.Text = layO(dong, "TENVIETTAT");
            cboLoaiDonVi.SelectedItem = layO(dong, "LOAIDONVI");
            txtTruongDonVi.Text = layO(dong, "TRUONGDONVI");
            txtSDT.Text = layO(dong, "SDTKHOA");
            txtSoNoiBo.Text = layO(dong, "SONOIBOKHOA");
            txtEmail.Text = layO(dong, "EMAILKHOA");
            txtWebsite.Text = layO(dong, "WEBSITEKHOA");
            txtDiaChi.Text = layO(dong, "DIACHIKHOA");
            txtMoTa.Text = layO(dong, "MOTAKHOA");

            txtMaKhoa.Enabled = false;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một ô trên dòng đang chọn, ô trống thì trả về chuỗi rỗng.
        string layO(DataGridViewRow dong, string tenCot)
        {
            return dong.Cells[tenCot].Value?.ToString() ?? "";
        }

        // Quá trình thêm một khoa được diễn ra như sau: việc đầu tiên là kiểm tra các thông tin bắt buộc đã được điền chưa, chưa thì báo lỗi.
        // Kế tiếp kiểm tra mã có bị trùng không. Nếu đáp ứng đủ điều kiện thì chuyển thông tin vào cơ sở dữ liệu,
        // sau đó nạp lại lưới để hiển thị khoa vừa thêm và làm mới các ô nhập.
        void btnThem_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                if (khoa.tonTaiMaKhoa(txtMaKhoa.Text))
                {
                    MessageBox.Show("Mã khoa này đã có rồi.", "Trùng mã");
                    txtMaKhoa.Focus();
                    return;
                }
                khoa.themKhoa(txtMaKhoa.Text, txtTenKhoa.Text, txtTenTiengAnh.Text, txtTenVietTat.Text,
                              cboLoaiDonVi.Text, txtTruongDonVi.Text, txtSDT.Text, txtSoNoiBo.Text,
                              txtEmail.Text, txtWebsite.Text, txtDiaChi.Text, txtMoTa.Text);
                napLuoi(khoa.getAllKhoa());
                lamMoi();
                MessageBox.Show("Đã thêm khoa.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Sửa khoa đang chọn: kiểm tra dữ liệu giống như khi thêm, hợp lệ thì cập nhật vào cơ sở dữ liệu rồi nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                khoa.suaKhoa(txtMaKhoa.Text, txtTenKhoa.Text, txtTenTiengAnh.Text, txtTenVietTat.Text,
                             cboLoaiDonVi.Text, txtTruongDonVi.Text, txtSDT.Text, txtSoNoiBo.Text,
                             txtEmail.Text, txtWebsite.Text, txtDiaChi.Text, txtMoTa.Text);
                napLuoi(khoa.getAllKhoa());
                lamMoi();
                MessageBox.Show("Đã cập nhật.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa khoa đang chọn. Việc đầu tiên là kiểm tra khoa này còn bộ môn hay không,
        // nếu còn thì không cho xóa để dữ liệu không bị mất liên kết. Không còn thì hỏi lại cho chắc rồi mới xóa.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                int soBoMon = khoa.demBoMon(txtMaKhoa.Text);
                if (soBoMon > 0)
                {
                    MessageBox.Show("Khoa này đang có " + soBoMon + " bộ môn nên không xóa được.",
                                    "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa khoa " + txtTenKhoa.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                khoa.xoaKhoa(txtMaKhoa.Text);
                napLuoi(khoa.getAllKhoa());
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
            napLuoi(khoa.getAllKhoa());
            lamMoi();
        }

        // Tìm khoa theo từ khóa trong ô tìm kiếm và chỉ hiện các dòng tìm được lên lưới.
        void btnTim_Click(object? sender, EventArgs e)
        {
            try
            {
                napLuoi(khoa.timKhoa(txtTimKiem.Text));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}