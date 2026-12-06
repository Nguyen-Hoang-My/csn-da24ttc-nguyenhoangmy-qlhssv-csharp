using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho học kỳ: nhận thao tác của người dùng, gọi lớp HocKy để làm việc với cơ sở dữ liệu, rồi hiện kết quả lên lưới.
    public partial class frmHocKy : Form
    {
        HocKy hocKy;

        // Hàm khởi tạo form: tạo đối tượng HocKy và gắn các sự kiện cho lưới, các nút Thêm, Sửa, Xóa, Làm mới, Tìm.
        public frmHocKy()
        {
            InitializeComponent();
            hocKy = new HocKy();

            Load += frmHocKy_Load;
            dgvHocKy.CellClick += dgvHocKy_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
            txtNamHoc.TextChanged += (s, e) => tuDienMaVaTen();
            cboHocKySo.SelectedIndexChanged += (s, e) => tuDienMaVaTen();
        }

        // Khi form vừa mở: cài đặt lưới chỉ để xem và chọn cả dòng, gắn ràng buộc nhập liệu cho từng ô
        // (ô nào chỉ nhập số, ô nào nhập mã viết hoa, độ dài tối đa...), sau đó nạp danh sách học kỳ lên lưới.
        void frmHocKy_Load(object? sender, EventArgs e)
        {
            cboHocKySo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHocKySo.Items.AddRange(new object[] { "1", "2", "3" });

            dgvHocKy.ReadOnly = true;
            dgvHocKy.AllowUserToAddRows = false;
            dgvHocKy.MultiSelect = false;
            dgvHocKy.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapMa(txtMaHocKy, 10);
            txtTenHocKy.MaxLength = 50;
            RangBuoc.chiNhapNamHoc(txtNamHoc);

            napLuoi(hocKy.getAllHocKy());
            lamMoi();
        }

        // Đưa bảng dữ liệu lên lưới và đặt lại tiêu đề các cột bằng tiếng Việt cho dễ đọc.
        void napLuoi(DataTable bang)
        {
            dgvHocKy.DataSource = bang;
            dgvHocKy.Columns["MAHOCKY"].HeaderText = "Mã học kỳ";
            dgvHocKy.Columns["TENHOCKY"].HeaderText = "Tên học kỳ";
            dgvHocKy.Columns["NAMHOC"].HeaderText = "Năm học";
            dgvHocKy.Columns["HOCKYSO"].HeaderText = "Học kỳ";
            dgvHocKy.Columns["NGAYBATDAU"].HeaderText = "Ngày bắt đầu";
            dgvHocKy.Columns["NGAYKETTHUC"].HeaderText = "Ngày kết thúc";
            dgvHocKy.Columns["NGAYBATDAU"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvHocKy.Columns["NGAYKETTHUC"].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgvHocKy.Columns["TENHOCKY"].Width = 260;
            dgvHocKy.ClearSelection();
        }

        // Xóa trắng các ô nhập để chuẩn bị thêm học kỳ mới. Lúc này chỉ bật nút Thêm, còn nút Sửa và Xóa thì tắt.
        void lamMoi()
        {
            int namDau = DateTime.Today.Month >= 8 ? DateTime.Today.Year : DateTime.Today.Year - 1;
            txtNamHoc.Text = namDau + "-" + (namDau + 1);
            cboHocKySo.SelectedIndex = 0;
            dtpNgayBatDau.Value = new DateTime(namDau, 9, 1);
            dtpNgayKetThuc.Value = new DateTime(namDau + 1, 1, 15);

            txtMaHocKy.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            tuDienMaVaTen();
            dgvHocKy.ClearSelection();
            txtNamHoc.Focus();
        }

        // Khi đang thêm mới thì tự tạo mã và tên học kỳ từ năm học và học kỳ số.
        // Ví dụ năm học 2025-2026, học kỳ 1 thì mã là 20251, tên là "Học kỳ 1, năm học 2025-2026". Học kỳ 3 là học kỳ hè.
        void tuDienMaVaTen()
        {
            if (!btnThem.Enabled) return;
            int namDau = docNamDau();
            if (namDau < 0 || cboHocKySo.SelectedIndex < 0) return;
            string so = cboHocKySo.Text;
            txtMaHocKy.Text = namDau + so;
            txtTenHocKy.Text = (so == "3" ? "Học kỳ hè" : "Học kỳ " + so) + ", năm học " + txtNamHoc.Text.Trim();
        }

        // Đọc năm học dạng 2025-2026 và trả về năm đầu (2025). Năm sau phải hơn năm trước đúng 1 năm, sai thì trả về -1.
        int docNamDau()
        {
            Match m = Regex.Match(txtNamHoc.Text.Trim(), @"^(\d{4})-(\d{4})$");
            if (!m.Success) return -1;
            int dau = int.Parse(m.Groups[1].Value), cuoi = int.Parse(m.Groups[2].Value);
            if (cuoi != dau + 1 || dau < 2000 || dau > 2100) return -1;
            return dau;
        }

        // Kiểm tra dữ liệu trước khi thêm hoặc sửa: năm học đúng dạng, đã nhập mã và tên,
        // ngày kết thúc phải sau ngày bắt đầu và nằm trong năm học, không trùng mã, không trùng học kỳ trong cùng năm học.
        // Có chỗ nào sai thì báo lỗi, đưa con trỏ về ô đó và trả về false.
        bool duLieuHopLe(bool dangThem)
        {
            int namDau = docNamDau();
            if (namDau < 0)
            {
                MessageBox.Show("Năm học phải có dạng 2025-2026, năm sau hơn năm trước 1 năm.", "Sai dữ liệu");
                txtNamHoc.Focus();
                return false;
            }
            if (txtMaHocKy.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mã học kỳ.", "Thiếu thông tin");
                txtMaHocKy.Focus();
                return false;
            }
            if (txtTenHocKy.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên học kỳ.", "Thiếu thông tin");
                txtTenHocKy.Focus();
                return false;
            }
            DateTime bd = dtpNgayBatDau.Value.Date, kt = dtpNgayKetThuc.Value.Date;
            if (kt <= bd)
            {
                MessageBox.Show("Ngày kết thúc phải sau ngày bắt đầu.", "Sai dữ liệu");
                dtpNgayKetThuc.Focus();
                return false;
            }
            if (bd.Year != namDau && bd.Year != namDau + 1)
            {
                MessageBox.Show("Ngày bắt đầu phải nằm trong năm học " + txtNamHoc.Text.Trim() + ".", "Sai dữ liệu");
                dtpNgayBatDau.Focus();
                return false;
            }
            if (dangThem && hocKy.tonTaiMaHocKy(txtMaHocKy.Text))
            {
                MessageBox.Show("Mã học kỳ này đã có rồi.", "Trùng mã");
                txtMaHocKy.Focus();
                return false;
            }
            if (hocKy.trungHocKy(txtNamHoc.Text.Trim(), int.Parse(cboHocKySo.Text), dangThem ? "" : txtMaHocKy.Text))
            {
                MessageBox.Show("Năm học " + txtNamHoc.Text.Trim() + " đã có học kỳ " + cboHocKySo.Text + " rồi.", "Trùng học kỳ");
                cboHocKySo.Focus();
                return false;
            }
            return true;
        }

        // Khi bấm vào một dòng trên lưới thì đưa thông tin của dòng đó lên các ô nhập để xem hoặc sửa.
        // Mã là khóa chính nên bị khóa lại không cho sửa, nút Thêm tắt, nút Sửa và Xóa được bật.
        void dgvHocKy_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvHocKy.Rows[e.RowIndex];

            btnThem.Enabled = false;
            txtMaHocKy.Text = layO(dong, "MAHOCKY");
            txtNamHoc.Text = layO(dong, "NAMHOC");
            cboHocKySo.SelectedItem = layO(dong, "HOCKYSO");
            txtTenHocKy.Text = layO(dong, "TENHOCKY");
            dtpNgayBatDau.Value = (DateTime)dong.Cells["NGAYBATDAU"].Value;
            dtpNgayKetThuc.Value = (DateTime)dong.Cells["NGAYKETTHUC"].Value;

            txtMaHocKy.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một ô trên dòng đang chọn, ô trống thì trả về chuỗi rỗng.
        string layO(DataGridViewRow dong, string tenCot)
        {
            return dong.Cells[tenCot].Value?.ToString() ?? "";
        }

        // Quá trình thêm một học kỳ được diễn ra như sau: việc đầu tiên là kiểm tra các thông tin bắt buộc đã được điền chưa, chưa thì báo lỗi.
        // Kế tiếp kiểm tra mã có bị trùng không. Nếu đáp ứng đủ điều kiện thì chuyển thông tin vào cơ sở dữ liệu,
        // sau đó nạp lại lưới để hiển thị học kỳ vừa thêm và làm mới các ô nhập.
        void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!duLieuHopLe(true)) return;
                hocKy.themHocKy(txtMaHocKy.Text, txtTenHocKy.Text, txtNamHoc.Text, int.Parse(cboHocKySo.Text),
                                dtpNgayBatDau.Value, dtpNgayKetThuc.Value);
                napLuoi(hocKy.getAllHocKy());
                lamMoi();
                MessageBox.Show("Đã thêm học kỳ.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Sửa học kỳ đang chọn: kiểm tra dữ liệu giống như khi thêm, hợp lệ thì cập nhật vào cơ sở dữ liệu rồi nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!duLieuHopLe(false)) return;
                hocKy.suaHocKy(txtMaHocKy.Text, txtTenHocKy.Text, txtNamHoc.Text, int.Parse(cboHocKySo.Text),
                               dtpNgayBatDau.Value, dtpNgayKetThuc.Value);
                napLuoi(hocKy.getAllHocKy());
                lamMoi();
                MessageBox.Show("Đã cập nhật.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa học kỳ đang chọn. Việc đầu tiên là kiểm tra học kỳ này còn sinh viên đăng ký học hay không,
        // nếu còn thì không cho xóa để dữ liệu không bị mất liên kết. Không còn thì hỏi lại cho chắc rồi mới xóa.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                int soDangKy = hocKy.demDangKy(txtMaHocKy.Text);
                if (soDangKy > 0)
                {
                    MessageBox.Show("Học kỳ này đã có " + soDangKy + " lượt đăng ký học nên không xóa được.",
                                    "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa " + txtTenHocKy.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                hocKy.xoaHocKy(txtMaHocKy.Text);
                napLuoi(hocKy.getAllHocKy());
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
            napLuoi(hocKy.getAllHocKy());
            lamMoi();
        }

        // Tìm học kỳ theo từ khóa trong ô tìm kiếm và chỉ hiện các dòng tìm được lên lưới.
        void btnTim_Click(object? sender, EventArgs e)
        {
            try
            {
                napLuoi(hocKy.timHocKy(txtTimKiem.Text));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}
