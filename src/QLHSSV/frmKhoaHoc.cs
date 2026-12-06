using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho khóa học
    public partial class frmKhoaHoc : Form
    {
        KhoaHoc khoaHoc;

        // Hàm khởi tạo form: tạo đối tượng KhoaHoc và gắn các sự kiện cho lưới, các nút Thêm, Sửa, Xóa, Làm mới, Tìm.
        public frmKhoaHoc()
        {
            InitializeComponent();
            khoaHoc = new KhoaHoc();

            Load += frmKhoaHoc_Load;
            dgvKhoaHoc.CellClick += dgvKhoaHoc_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += btnTim_Click;
            
            txtNamBatDau.TextChanged += txtNamBatDau_TextChanged;
        }

        // Khi form vừa mở: cài đặt lưới chỉ để xem và chọn cả dòng, gắn ràng buộc nhập liệu cho từng ô
        // (ô nào chỉ nhập số, ô nào nhập mã viết hoa, độ dài tối đa...), sau đó nạp danh sách khóa học lên lưới.
        void frmKhoaHoc_Load(object? sender, EventArgs e)
        {
            dgvKhoaHoc.ReadOnly = true;
            dgvKhoaHoc.AllowUserToAddRows = false;
            dgvKhoaHoc.MultiSelect = false;
            dgvKhoaHoc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapMa(txtMaKhoaHoc, 10);
            txtTenKhoaHoc.MaxLength = 50;
            RangBuoc.chiNhapSo(txtNamBatDau, 4, "Năm chỉ gồm 4 chữ số, ví dụ 2024.");
            RangBuoc.chiNhapSo(txtNamKetThuc, 4, "Năm chỉ gồm 4 chữ số, ví dụ 2028.");

            napLuoi(khoaHoc.getAllKhoaHoc());
            lamMoi();
        }

        // Đưa bảng dữ liệu lên lưới và đặt lại tiêu đề các cột bằng tiếng Việt cho dễ đọc.
        void napLuoi(DataTable bang)
        {
            dgvKhoaHoc.DataSource = bang;
            dgvKhoaHoc.Columns["MAKHOAHOC"].HeaderText = "Mã khóa học";
            dgvKhoaHoc.Columns["TENKHOAHOC"].HeaderText = "Tên khóa học";
            dgvKhoaHoc.Columns["NAMBATDAU"].HeaderText = "Năm bắt đầu";
            dgvKhoaHoc.Columns["NAMKETTHUC"].HeaderText = "Năm kết thúc";
            dgvKhoaHoc.Columns["TENKHOAHOC"].Width = 200;
            dgvKhoaHoc.ClearSelection();
        }

        // Xóa trắng các ô nhập để chuẩn bị thêm khóa học mới. Lúc này chỉ bật nút Thêm, còn nút Sửa và Xóa thì tắt.
        void lamMoi()
        {
            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            txtNamBatDau.Clear();
            txtNamKetThuc.Clear();

            txtMaKhoaHoc.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvKhoaHoc.ClearSelection();
            txtMaKhoaHoc.Focus();
        }

        // Khi đang thêm mới mà gõ xong năm bắt đầu (đủ 4 số) thì tự điền gợi ý:
        // mã khóa là K + năm, tên là "Khóa" + năm, năm kết thúc là năm bắt đầu cộng 4. Ô nào đã nhập rồi thì giữ nguyên.
        void txtNamBatDau_TextChanged(object? sender, EventArgs e)
        {
            
            if (!btnThem.Enabled) return;
            if (int.TryParse(txtNamBatDau.Text, out int nam) && txtNamBatDau.Text.Length == 4)
            {
                if (txtMaKhoaHoc.Text.Trim() == "") txtMaKhoaHoc.Text = "K" + nam;
                if (txtTenKhoaHoc.Text.Trim() == "") txtTenKhoaHoc.Text = "Khóa " + nam;
                if (txtNamKetThuc.Text.Trim() == "") txtNamKetThuc.Text = (nam + 4).ToString();
            }
        }

        
        // Đọc năm trong ô nhập, năm hợp lệ là từ 2000 đến 2100, sai thì trả về -1.
        int docNam(TextBox o)
        {
            if (int.TryParse(o.Text.Trim(), out int nam) && nam >= 2000 && nam <= 2100) return nam;
            return -1;
        }

        // Kiểm tra dữ liệu trước khi thêm hoặc sửa: đã nhập mã và tên khóa học chưa,
        // năm bắt đầu, năm kết thúc có hợp lệ không và năm kết thúc phải lớn hơn năm bắt đầu.
        // Có chỗ nào sai thì báo lỗi, đưa con trỏ về ô đó và trả về false.
        bool duLieuHopLe()
        {
            if (txtMaKhoaHoc.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập mã khóa học.", "Thiếu thông tin");
                txtMaKhoaHoc.Focus();
                return false;
            }
            if (txtTenKhoaHoc.Text.Trim() == "")
            {
                MessageBox.Show("Chưa nhập tên khóa học.", "Thiếu thông tin");
                txtTenKhoaHoc.Focus();
                return false;
            }
            int bd = docNam(txtNamBatDau), kt = docNam(txtNamKetThuc);
            if (bd < 0)
            {
                MessageBox.Show("Năm bắt đầu phải là năm từ 2000 đến 2100.", "Sai dữ liệu");
                txtNamBatDau.Focus();
                return false;
            }
            if (kt < 0)
            {
                MessageBox.Show("Năm kết thúc phải là năm từ 2000 đến 2100.", "Sai dữ liệu");
                txtNamKetThuc.Focus();
                return false;
            }
            if (kt <= bd)
            {
                MessageBox.Show("Năm kết thúc phải lớn hơn năm bắt đầu.", "Sai dữ liệu");
                txtNamKetThuc.Focus();
                return false;
            }
            return true;
        }

        // Khi bấm vào một dòng trên lưới thì đưa thông tin của dòng đó lên các ô nhập để xem hoặc sửa.
        // Mã là khóa chính nên bị khóa lại không cho sửa, nút Thêm tắt, nút Sửa và Xóa được bật.
        void dgvKhoaHoc_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow dong = dgvKhoaHoc.Rows[e.RowIndex];

            
            btnThem.Enabled = false;
            txtMaKhoaHoc.Text = layO(dong, "MAKHOAHOC");
            txtTenKhoaHoc.Text = layO(dong, "TENKHOAHOC");
            txtNamBatDau.Text = layO(dong, "NAMBATDAU");
            txtNamKetThuc.Text = layO(dong, "NAMKETTHUC");

            txtMaKhoaHoc.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một ô trên dòng đang chọn, ô trống thì trả về chuỗi rỗng.
        string layO(DataGridViewRow dong, string tenCot)
        {
            return dong.Cells[tenCot].Value?.ToString() ?? "";
        }

        // Quá trình thêm một khóa học được diễn ra như sau: việc đầu tiên là kiểm tra các thông tin bắt buộc đã được điền chưa, chưa thì báo lỗi.
        // Kế tiếp kiểm tra mã có bị trùng không. Nếu đáp ứng đủ điều kiện thì chuyển thông tin vào cơ sở dữ liệu,
        // sau đó nạp lại lưới để hiển thị khóa học vừa thêm và làm mới các ô nhập.
        void btnThem_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                if (khoaHoc.tonTaiMaKhoaHoc(txtMaKhoaHoc.Text))
                {
                    MessageBox.Show("Mã khóa học này đã có rồi.", "Trùng mã");
                    txtMaKhoaHoc.Focus();
                    return;
                }
                khoaHoc.themKhoaHoc(txtMaKhoaHoc.Text, txtTenKhoaHoc.Text,
                                    docNam(txtNamBatDau), docNam(txtNamKetThuc));
                napLuoi(khoaHoc.getAllKhoaHoc());
                lamMoi();
                MessageBox.Show("Đã thêm khóa học.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Sửa khóa học đang chọn: kiểm tra dữ liệu giống như khi thêm, hợp lệ thì cập nhật vào cơ sở dữ liệu rồi nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            if (!duLieuHopLe()) return;
            try
            {
                khoaHoc.suaKhoaHoc(txtMaKhoaHoc.Text, txtTenKhoaHoc.Text,
                                   docNam(txtNamBatDau), docNam(txtNamKetThuc));
                napLuoi(khoaHoc.getAllKhoaHoc());
                lamMoi();
                MessageBox.Show("Đã cập nhật.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa khóa học đang chọn. Việc đầu tiên là kiểm tra khóa học này còn sinh viên hay không,
        // nếu còn thì không cho xóa để dữ liệu không bị mất liên kết. Không còn thì hỏi lại cho chắc rồi mới xóa.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            try
            {
                int soSV = khoaHoc.demSinhVien(txtMaKhoaHoc.Text);
                if (soSV > 0)
                {
                    MessageBox.Show("Khóa học này đang có " + soSV + " sinh viên nên không xóa được.",
                                    "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa " + txtTenKhoaHoc.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                khoaHoc.xoaKhoaHoc(txtMaKhoaHoc.Text);
                napLuoi(khoaHoc.getAllKhoaHoc());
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
            napLuoi(khoaHoc.getAllKhoaHoc());
            lamMoi();
        }

        // Tìm khóa học theo từ khóa trong ô tìm kiếm và chỉ hiện các dòng tìm được lên lưới.
        void btnTim_Click(object? sender, EventArgs e)
        {
            try
            {
                napLuoi(khoaHoc.timKhoaHoc(txtTimKiem.Text));
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }
}