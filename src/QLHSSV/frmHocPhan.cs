using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho học phần: nhận thao tác của người dùng, gọi lớp HocPhan để làm việc với cơ sở dữ liệu, rồi hiện kết quả lên lưới.
    public partial class frmHocPhan : Form
    {
        HocPhan hocPhan;

        // Hàm khởi tạo form: tạo đối tượng HocPhan và gắn các sự kiện cho lưới, các nút Thêm, Sửa, Xóa, Làm mới, Tìm.
        public frmHocPhan()
        {
            InitializeComponent();
            hocPhan = new HocPhan();

            Load += frmHocPhan_Load;
            dgvHocPhan.CellClick += dgvHocPhan_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
        }

        // Khi form vừa mở: cài đặt lưới chỉ để xem và chọn cả dòng, gắn ràng buộc nhập liệu cho từng ô
        // (ô nào chỉ nhập số, ô nào nhập mã viết hoa, độ dài tối đa...), sau đó nạp danh sách học phần lên lưới.
        void frmHocPhan_Load(object? sender, EventArgs e)
        {
            dgvHocPhan.ReadOnly = true;
            dgvHocPhan.AllowUserToAddRows = false;
            dgvHocPhan.MultiSelect = false;
            dgvHocPhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapMa(txtMaHP, 10);
            txtTenHP.MaxLength = 100;
            RangBuoc.chiNhapSo(txtSoTinChi, 2, "Số tín chỉ là số nguyên từ 1 đến 10.");
            RangBuoc.chiNhapSo(txtTyLe, 3, "Tỷ lệ quá trình là số nguyên từ 0 đến 100.");

            napLuoi(hocPhan.getAllHocPhan());
            lamMoi();
        }

        // Đưa bảng dữ liệu lên lưới và đặt lại tiêu đề các cột bằng tiếng Việt cho dễ đọc.
        void napLuoi(DataTable bang)
        {
            dgvHocPhan.DataSource = bang;
            dgvHocPhan.Columns["MAHP"].HeaderText = "Mã học phần";
            dgvHocPhan.Columns["TENHP"].HeaderText = "Tên học phần";
            dgvHocPhan.Columns["SOTINCHI"].HeaderText = "Số tín chỉ";
            dgvHocPhan.Columns["TYLEQUATRINH"].HeaderText = "Điểm quá trình";
            dgvHocPhan.Columns["TYLEQUATRINH"].DefaultCellStyle.Format = "0%";
            dgvHocPhan.Columns["TENHP"].Width = 300;
            dgvHocPhan.ClearSelection();
        }

        // Xóa trắng các ô nhập để chuẩn bị thêm học phần mới. Lúc này chỉ bật nút Thêm, còn nút Sửa và Xóa thì tắt.
        void lamMoi()
        {
            txtMaHP.Clear();
            txtTenHP.Clear();
            txtSoTinChi.Text = "3";
            txtTyLe.Text = "50";

            txtMaHP.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvHocPhan.ClearSelection();
            txtMaHP.Focus();
        }

        // Đọc số tín chỉ, hợp lệ là số nguyên từ 1 đến 10, sai thì trả về -1.
        int docSoTinChi()
        {
            if (int.TryParse(txtSoTinChi.Text.Trim(), out int tc) && tc >= 1 && tc <= 10) return tc;
            return -1;
        }

        // Đọc tỷ lệ điểm quá trình theo phần trăm (có gõ thêm dấu % cũng được), hợp lệ từ 0 đến 100, sai thì trả về -1.
        int docTyLe()
        {
            if (int.TryParse(txtTyLe.Text.Trim().TrimEnd('%'), out int tl) && tl >= 0 && tl <= 100) return tl;
            return -1;
        }

        // Kiểm tra dữ liệu trước khi thêm hoặc sửa: đã nhập mã, tên học phần chưa, số tín chỉ và tỷ lệ điểm quá trình có hợp lệ không.
        // Có chỗ nào sai thì báo lỗi, đưa con trỏ về ô đó và trả về false.
        bool duLieuHopLe()
        {
            if (txtMaHP.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mã học phần.", "Thiếu thông tin");
                txtMaHP.Focus();
                return false;
            }
            if (txtTenHP.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên học phần.", "Thiếu thông tin");
                txtTenHP.Focus();
                return false;
            }
            if (docSoTinChi() < 0)
            {
                MessageBox.Show("Số tín chỉ phải là số nguyên từ 1 đến 10.", "Sai dữ liệu");
                txtSoTinChi.Focus();
                return false;
            }
            if (docTyLe() < 0)
            {
                MessageBox.Show("Tỷ lệ điểm quá trình phải là số nguyên từ 0 đến 100, ví dụ 50.", "Sai dữ liệu");
                txtTyLe.Focus();
                return false;
            }
            return true;
        }

        // Khi bấm vào một dòng trên lưới thì đưa thông tin của dòng đó lên các ô nhập để xem hoặc sửa.
        // Mã là khóa chính nên bị khóa lại không cho sửa, nút Thêm tắt, nút Sửa và Xóa được bật.
        void dgvHocPhan_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvHocPhan.Rows[e.RowIndex];

            txtMaHP.Text = layO(dong, "MAHP");
            txtTenHP.Text = layO(dong, "TENHP");
            txtSoTinChi.Text = layO(dong, "SOTINCHI");
            if (dong.Cells["TYLEQUATRINH"].Value is decimal tl)
                txtTyLe.Text = ((int)Math.Round(tl * 100)).ToString();

            txtMaHP.Enabled = false;
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một ô trên dòng đang chọn, ô trống thì trả về chuỗi rỗng.
        string layO(DataGridViewRow dong, string tenCot)
        {
            return dong.Cells[tenCot].Value?.ToString() ?? "";
        }

        // Quá trình thêm một học phần được diễn ra như sau: việc đầu tiên là kiểm tra các thông tin bắt buộc đã được điền chưa, chưa thì báo lỗi.
        // Kế tiếp kiểm tra mã có bị trùng không. Nếu đáp ứng đủ điều kiện thì chuyển thông tin vào cơ sở dữ liệu,
        // sau đó nạp lại lưới để hiển thị học phần vừa thêm và làm mới các ô nhập.
        void btnThem_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                if (hocPhan.tonTaiMaHP(txtMaHP.Text))
                {
                    MessageBox.Show("Mã học phần này đã có rồi.", "Trùng mã");
                    txtMaHP.Focus();
                    return;
                }
                hocPhan.themHocPhan(txtMaHP.Text, txtTenHP.Text, docSoTinChi(), docTyLe() / 100m);
                napLuoi(hocPhan.getAllHocPhan());
                lamMoi();
                MessageBox.Show("Đã thêm học phần.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Sửa học phần đang chọn: kiểm tra dữ liệu giống như khi thêm, hợp lệ thì cập nhật vào cơ sở dữ liệu rồi nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                hocPhan.suaHocPhan(txtMaHP.Text, txtTenHP.Text, docSoTinChi(), docTyLe() / 100m);
                napLuoi(hocPhan.getAllHocPhan());
                lamMoi();
                MessageBox.Show("Đã cập nhật.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa học phần đang chọn. Việc đầu tiên là kiểm tra học phần này còn ngành đưa vào chương trình học hoặc sinh viên đã đăng ký hay không,
        // nếu còn thì không cho xóa để dữ liệu không bị mất liên kết. Không còn thì hỏi lại cho chắc rồi mới xóa.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                int soNganh = hocPhan.demChuongTrinh(txtMaHP.Text);
                int soDangKy = hocPhan.demDangKy(txtMaHP.Text);
                if (soNganh > 0 || soDangKy > 0)
                {
                    MessageBox.Show("Học phần này đang nằm trong chương trình của " + soNganh + " ngành và có " +
                                    soDangKy + " lượt đăng ký nên không xóa được.", "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa học phần " + txtTenHP.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                hocPhan.xoaHocPhan(txtMaHP.Text);
                napLuoi(hocPhan.getAllHocPhan());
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
            napLuoi(hocPhan.getAllHocPhan());
            lamMoi();
        }

        // Tìm học phần theo từ khóa trong ô tìm kiếm và chỉ hiện các dòng tìm được lên lưới.
        void btnTim_Click(object? sender, EventArgs e)
        {
            try
            {
                napLuoi(hocPhan.timHocPhan(txtTimKiem.Text));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}
