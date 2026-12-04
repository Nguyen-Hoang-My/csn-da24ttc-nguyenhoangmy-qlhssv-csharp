using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN cho nhóm In ấn: chọn sinh viên (hoặc lọc danh sách) rồi mở bản in.
    // Một lớp dùng cho ba mục menu, mỗi mục là một cửa sổ riêng:
    //   InHoSo     : chọn 1 sinh viên -> in hồ sơ sinh viên
    //   InBangDiem : chọn 1 sinh viên -> in bảng điểm toàn khóa
    //   InDanhSach : lọc theo ngành, khóa, từ khóa -> in danh sách hoặc xuất Excel
    public partial class frmChonSinhVien : Form
    {
        public const int InHoSo = 0, InBangDiem = 1, InDanhSach = 2;

        SinhVien sinhVien;
        int loai;
        bool dangNap = false;

        public frmChonSinhVien() : this(InHoSo) { }

        public frmChonSinhVien(int loai)
        {
            InitializeComponent();
            sinhVien = new SinhVien();
            this.loai = loai;

            Load += frmChonSinhVien_Load;
            btnTim.Click += (s, e) => napLuoi();
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { napLuoi(); e.SuppressKeyPress = true; }
            };
            cboNganh.SelectedIndexChanged += (s, e) => napLuoi();
            cboKhoaHoc.SelectedIndexChanged += (s, e) => napLuoi();
            dgvSinhVien.SelectionChanged += (s, e) => capNhatNut();
            dgvSinhVien.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0 && loai != InDanhSach) btnIn_Click(s, e); };
            btnIn.Click += btnIn_Click;
            btnXuatExcel.Click += btnXuatExcel_Click;
        }

        void frmChonSinhVien_Load(object? sender, EventArgs e)
        {
            switch (loai)
            {
                case InHoSo:
                    Text = "In hồ sơ sinh viên";
                    lblHuongDan.Text = "Chọn một sinh viên rồi bấm Xem bản in (hoặc bấm đúp vào dòng).";
                    btnIn.Text = "Xem bản in";
                    btnXuatExcel.Visible = false;
                    break;
                case InBangDiem:
                    Text = "In bảng điểm toàn khóa";
                    lblHuongDan.Text = "Chọn một sinh viên rồi bấm Xem bản in (hoặc bấm đúp vào dòng).";
                    btnIn.Text = "Xem bản in";
                    btnXuatExcel.Visible = false;
                    break;
                default:
                    Text = "In danh sách sinh viên";
                    lblHuongDan.Text = "Lọc theo ngành, khóa, từ khóa; danh sách dưới đây sẽ được in hoặc xuất ra Excel.";
                    btnIn.Text = "In danh sách";
                    break;
            }

            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.RowHeadersVisible = false;

            try
            {
                dangNap = true;
                ganCombo(cboNganh, themDongTatCa(sinhVien.getDanhSachNganh(), "MANGANH", "TENNGANH"), "TENNGANH", "MANGANH");
                ganCombo(cboKhoaHoc, themDongTatCa(sinhVien.getDanhSachKhoaHoc(), "MAKHOAHOC", "TENKHOAHOC"), "TENKHOAHOC", "MAKHOAHOC");
                dangNap = false;
                napLuoi();
            }
            catch (SqlException ex)
            {
                dangNap = false;
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
        }

        void ganCombo(ComboBox c, DataTable bang, string cotHien, string cotGiaTri)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.DisplayMember = cotHien;
            c.ValueMember = cotGiaTri;
            c.DataSource = bang;
        }

        DataTable themDongTatCa(DataTable bang, string cotMa, string cotTen)
        {
            DataRow dong = bang.NewRow();
            dong[cotMa] = "";
            dong[cotTen] = "(Tất cả)";
            bang.Rows.InsertAt(dong, 0);
            return bang;
        }

        string maNganh => cboNganh.SelectedValue as string ?? "";
        string maKhoaHoc => cboKhoaHoc.SelectedValue as string ?? "";

        void napLuoi()
        {
            if (dangNap) return;
            try
            {
                DataTable bang = sinhVien.locSinhVien(maNganh, maKhoaHoc, txtTimKiem.Text);
                dgvSinhVien.DataSource = bang;
                dgvSinhVien.Columns["MASV"].HeaderText = "Mã SV";
                dgvSinhVien.Columns["HOTEN"].HeaderText = "Họ và tên";
                dgvSinhVien.Columns["NGAYSINH"].HeaderText = "Ngày sinh";
                dgvSinhVien.Columns["NGAYSINH"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvSinhVien.Columns["GIOITINH"].HeaderText = "Giới tính";
                dgvSinhVien.Columns["TENNGANH"].HeaderText = "Ngành";
                dgvSinhVien.Columns["TENKHOAHOC"].HeaderText = "Khóa";
                dgvSinhVien.Columns["MALOP"].HeaderText = "Lớp";
                dgvSinhVien.Columns["TINHTRANG"].HeaderText = "Tình trạng";
                dgvSinhVien.Columns["HOTEN"].Width = 180;
                dgvSinhVien.Columns["TENNGANH"].Width = 180;
                if (loai != InDanhSach) dgvSinhVien.ClearSelection();
                lblTongSo.Text = "Tổng: " + bang.Rows.Count + " sinh viên";
                capNhatNut();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
        }

        // In hồ sơ, in bảng điểm: phải chọn một sinh viên. In danh sách: chỉ cần lưới có dữ liệu.
        void capNhatNut()
        {
            bool coDong = dgvSinhVien.Rows.Count > 0;
            btnIn.Enabled = loai == InDanhSach ? coDong : dgvSinhVien.SelectedRows.Count > 0;
            btnXuatExcel.Enabled = coDong;
        }

        string boLoc()
        {
            string s = "Ngành: " + cboNganh.Text + "   -   Khóa: " + cboKhoaHoc.Text;
            if (txtTimKiem.Text.Trim() != "") s += "   -   Từ khóa: " + txtTimKiem.Text.Trim();
            return s;
        }

        void btnIn_Click(object? sender, EventArgs e)
        {
            if (loai == InDanhSach)
            {
                frmXemIn.inDanhSach(maNganh, maKhoaHoc, txtTimKiem.Text, boLoc());
                return;
            }
            if (dgvSinhVien.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn một sinh viên trên lưới.", "Thông báo");
                return;
            }
            string maSV = dgvSinhVien.SelectedRows[0].Cells["MASV"].Value?.ToString() ?? "";
            if (loai == InHoSo) frmXemIn.inHoSo(maSV);
            else frmXemIn.inBangDiem(maSV);
        }

        void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            XuatExcel.xuat("DanhSachSinhVien", ("Danh sách SV", "DANH SÁCH SINH VIÊN (" + boLoc() + ")", dgvSinhVien));
        }
    }
}
