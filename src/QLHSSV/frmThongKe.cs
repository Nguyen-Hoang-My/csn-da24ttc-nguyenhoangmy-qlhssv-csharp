using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // Một form, hai cửa sổ theo hai menu:
    //   Tra cứu > Số liệu thống kê      : chỉ xem bảng số liệu, biểu đồ, danh sách từng nhóm
    //   In ấn – Báo cáo > Báo cáo thống kê: thêm nút In báo cáo (RDLC) và Xuất Excel
    public partial class frmThongKe : Form
    {
        ThongKe thongKe;
        // Cờ đánh dấu đang nạp dữ liệu, để bỏ qua các sự kiện đổi lựa chọn bắn ra trong lúc nạp.
        bool dangNap = false;
        // Bảng số liệu thống kê đang hiện, dùng chung cho lưới, biểu đồ, bản in và file Excel.
        DataTable? bangThongKe;

        // Tên tiếng Việt cho các cột, dùng để đặt tiêu đề cột trên hai lưới.
        static readonly Dictionary<string, string> TieuDe = new()
        {
            ["NHOM"] = "Nhóm", ["TONG"] = "Số SV", ["NU"] = "Nữ", ["DANGHOC"] = "Đang học",
            ["BAOLUU"] = "Bảo lưu", ["THOIHOC"] = "Thôi học", ["TOTNGHIEP"] = "Đã tốt nghiệp",
            ["DUGIAYTO"] = "Đủ giấy tờ", ["THIEUGIAYTO"] = "Còn thiếu", ["TILE"] = "Tỉ lệ (%)",
            ["MASV"] = "Mã SV", ["HOTEN"] = "Họ tên", ["NGAYSINH"] = "Ngày sinh", ["GIOITINH"] = "Giới tính",
            ["MALOP"] = "Lớp", ["TENNGANH"] = "Ngành", ["TENKHOA"] = "Khoa", ["TENKHOAHOC"] = "Khóa học",
            ["TINHTRANG"] = "Tình trạng", ["TCTICHLUY"] = "TC tích lũy", ["DTBTLHE10"] = "ĐTB TL (10)",
            ["DTBTLHE4"] = "ĐTB TL (4)", ["XEPLOAI"] = "Xếp loại", ["SOGIAYTOTHIEU"] = "Giấy tờ thiếu"
        };

        // Hàm khởi tạo không tham số để Visual Studio mở được form trong màn hình thiết kế, mặc định là cửa sổ Số liệu thống kê.
        public frmThongKe() : this(false) { }

        // Hàm khởi tạo form: cheDoBaoCao = true thì là cửa sổ Báo cáo thống kê, có thêm nút In báo cáo và Xuất Excel.
        // Sau đó gắn sự kiện cho các ComboBox lọc, lưới thống kê và khung vẽ biểu đồ.
        public frmThongKe(bool cheDoBaoCao)
        {
            InitializeComponent();
            thongKe = new ThongKe();
            Text = cheDoBaoCao ? "Báo cáo thống kê sinh viên" : "Số liệu thống kê sinh viên";
            btnInBaoCao.Visible = cheDoBaoCao;
            btnXuatExcel.Visible = cheDoBaoCao;

            Load += frmThongKe_Load;
            cboLoai.SelectedIndexChanged += (s, e) => napThongKe();
            cboKhoaHoc.SelectedIndexChanged += (s, e) => napThongKe();
            cboNganh.SelectedIndexChanged += (s, e) => napThongKe();
            dgvThongKe.SelectionChanged += (s, e) => napChiTiet();
            pnlBieuDo.Paint += pnlBieuDo_Paint;
            pnlBieuDo.Resize += (s, e) => pnlBieuDo.Invalidate();
            btnXuatExcel.Click += btnXuatExcel_Click;
            btnInBaoCao.Click += btnInBaoCao_Click;
        }

        // Khi form vừa mở: cài đặt hai lưới, nạp các kiểu thống kê, danh sách khóa học, ngành vào ComboBox
        // rồi hiện bảng thống kê đầu tiên.
        void frmThongKe_Load(object? sender, EventArgs e)
        {
            foreach (DataGridView luoi in new[] { dgvThongKe, dgvChiTiet })
            {
                luoi.ReadOnly = true;
                luoi.AllowUserToAddRows = false;
                luoi.MultiSelect = false;
                luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                luoi.RowHeadersVisible = false;
            }
            foreach (ComboBox c in new[] { cboLoai, cboKhoaHoc, cboNganh })
                c.DropDownStyle = ComboBoxStyle.DropDownList;

            try
            {
                dangNap = true;
                cboLoai.Items.AddRange(ThongKe.KieuThongKe);
                cboLoai.SelectedIndex = 0;
                cboKhoaHoc.DataSource = thongKe.getDanhSachKhoaHoc();
                cboKhoaHoc.DisplayMember = "TENKHOAHOC";
                cboKhoaHoc.ValueMember = "MAKHOAHOC";
                cboNganh.DataSource = thongKe.getDanhSachNganh();
                cboNganh.DisplayMember = "TENNGANH";
                cboNganh.ValueMember = "MANGANH";
                dangNap = false;
                napThongKe();
            }
            catch (SqlException ex)
            {
                dangNap = false;
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex) +
                                "\n\nNếu báo thiếu vw_SinhVienTongHop thì chạy file setup\\08_ThongKe.sql trước.", "Lỗi");
            }
        }

        // Mã khóa học và mã ngành đang chọn để lọc.
        string maKhoaHoc => cboKhoaHoc.SelectedValue as string ?? "";
        string maNganh => cboNganh.SelectedValue as string ?? "";

        // Nạp bảng thống kê theo kiểu và bộ lọc đang chọn, cộng tổng số sinh viên để hiện bên dưới,
        // sau đó nạp danh sách chi tiết và vẽ lại biểu đồ.
        void napThongKe()
        {
            if (dangNap || cboLoai.SelectedIndex < 0) return;
            try
            {
                bangThongKe = thongKe.thongKe(cboLoai.SelectedIndex, maKhoaHoc, maNganh);
                dangNap = true;
                dgvThongKe.DataSource = bangThongKe;
                dgvThongKe.Columns["MANHOM"].Visible = false;
                datTieuDe(dgvThongKe);
                dgvThongKe.Columns["NHOM"].HeaderText = new[] { "Khoa", "Ngành", "Khóa học", "Xếp loại", "Ngành" }[cboLoai.SelectedIndex];
                dgvThongKe.Columns["NHOM"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvThongKe.Columns["NHOM"].MinimumWidth = 150;
                foreach (DataGridViewColumn c in dgvThongKe.Columns)
                    if (c.Name != "NHOM") { c.Width = 62; c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; }
                dgvThongKe.Columns["TILE"].DefaultCellStyle.Format = "0.00";
                dgvThongKe.ClearSelection();
                dangNap = false;

                int tong = bangThongKe.AsEnumerable().Sum(r => Convert.ToInt32(r["TONG"]));
                lblTong.Text = "Tổng cộng: " + tong + " sinh viên   (bấm vào một dòng ở bảng trên để xem danh sách của nhóm đó)";
                napChiTiet();
                pnlBieuDo.Invalidate();
            }
            catch (SqlException ex)
            {
                dangNap = false;
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
        }

        // Nạp danh sách sinh viên của nhóm đang chọn ở bảng thống kê. Chưa chọn nhóm nào thì hiện tất cả sinh viên theo bộ lọc.
        void napChiTiet()
        {
            if (dangNap) return;
            pnlBieuDo.Invalidate();
            string maNhom = "", tenNhom = "";
            if (dgvThongKe.SelectedRows.Count > 0)
            {
                maNhom = dgvThongKe.SelectedRows[0].Cells["MANHOM"].Value?.ToString() ?? "";
                tenNhom = dgvThongKe.SelectedRows[0].Cells["NHOM"].Value?.ToString() ?? "";
            }
            try
            {
                DataTable ds = thongKe.danhSach(cboLoai.SelectedIndex, maNhom, maKhoaHoc, maNganh);
                dgvChiTiet.DataSource = ds;
                datTieuDe(dgvChiTiet);
                dgvChiTiet.Columns["NGAYSINH"].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvChiTiet.Columns["DTBTLHE10"].DefaultCellStyle.Format = "0.00";
                dgvChiTiet.Columns["DTBTLHE4"].DefaultCellStyle.Format = "0.00";
                dgvChiTiet.Columns["HOTEN"].Width = 170;
                dgvChiTiet.Columns["TENNGANH"].Width = 160;
                dgvChiTiet.Columns["TENKHOA"].Width = 160;
                lblChiTiet.Text = "Danh sách sinh viên" + (tenNhom == "" ? " (tất cả)" : " - " + tenNhom) +
                                  ": " + ds.Rows.Count + " sinh viên";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
        }

        // Đặt tiêu đề tiếng Việt cho các cột của lưới, lấy từ danh sách TieuDe ở trên.
        void datTieuDe(DataGridView luoi)
        {
            foreach (DataGridViewColumn c in luoi.Columns)
                if (TieuDe.TryGetValue(c.Name, out string? td)) c.HeaderText = td;
        }

        // Vẽ biểu đồ lên khung trên form, nhóm đang chọn ở lưới thì được tô màu khác cho dễ nhìn.
        void pnlBieuDo_Paint(object? sender, PaintEventArgs e)
        {
            int dongChon = dgvThongKe.SelectedRows.Count > 0 ? dgvThongKe.SelectedRows[0].Index : -1;
            veBieuDo(e.Graphics, pnlBieuDo.ClientSize.Width, pnlBieuDo.ClientSize.Height, 1f, 120, dongChon);
        }

        // Vẽ biểu đồ cột ngang số sinh viên từng nhóm. tiLe: hệ số phóng các khoảng cách (1 = màn hình 96 dpi).
        // Dùng chung cho khung biểu đồ trên form và ảnh biểu đồ trong báo cáo in.
        void veBieuDo(Graphics g, int rongVung, int caoVung, float tiLe, int rongNhanGoc, int dongChon)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            if (bangThongKe == null || bangThongKe.Rows.Count == 0)
            {
                g.DrawString("Không có dữ liệu", Font, Brushes.Gray, 10, 10);
                return;
            }

            int soNhom = bangThongKe.Rows.Count;
            int max = Math.Max(1, bangThongKe.AsEnumerable().Max(r => Convert.ToInt32(r["TONG"])));
            float rongNhan = rongNhanGoc * tiLe, le = 8 * tiLe;
            float cao = (caoVung - 2 * le) / soNhom;
            float caoThanh = Math.Min(26 * tiLe, cao * 0.65f);
            float rongToiDa = rongVung - rongNhan - 50 * tiLe;

            using Font chu = new Font("Segoe UI", 8.5f);
            using SolidBrush mau = new SolidBrush(Color.FromArgb(52, 120, 196));
            using SolidBrush mauChon = new SolidBrush(Color.FromArgb(230, 126, 34));
            StringFormat canhPhai = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
            StringFormat canhGiua = new StringFormat { LineAlignment = StringAlignment.Center };

            for (int i = 0; i < soNhom; i++)
            {
                string ten = bangThongKe.Rows[i]["NHOM"].ToString() ?? "";
                int giaTri = Convert.ToInt32(bangThongKe.Rows[i]["TONG"]);
                float y = le + i * cao + (cao - caoThanh) / 2;
                g.DrawString(ten, chu, Brushes.Black, new RectangleF(2, y - 4 * tiLe, rongNhan - 6 * tiLe, caoThanh + 8 * tiLe), canhPhai);
                float rong = rongToiDa * giaTri / max;
                g.FillRectangle(i == dongChon ? mauChon : mau, rongNhan, y, Math.Max(rong, 1), caoThanh);
                g.DrawString(giaTri.ToString(), chu, Brushes.Black,
                             new RectangleF(rongNhan + rong + 4 * tiLe, y - 4 * tiLe, 45 * tiLe, caoThanh + 8 * tiLe), canhGiua);
            }
            g.DrawLine(Pens.Gray, rongNhan, le, rongNhan, caoVung - le);
        }

        // In báo cáo thống kê: bảng số liệu (kèm dòng tổng cộng) và biểu đồ của kiểu thống kê đang chọn
        void btnInBaoCao_Click(object? sender, EventArgs e)
        {
            if (bangThongKe == null || bangThongKe.Rows.Count == 0)
            {
                MessageBox.Show("Chưa có số liệu để in.", "Thông báo");
                return;
            }
            DataTable bang = new DataTable("ThongKe");
            bang.Columns.Add("NHOM", typeof(string));
            foreach (string cot in new[] { "TONG", "NU", "DANGHOC", "BAOLUU", "THOIHOC", "TOTNGHIEP", "DUGIAYTO", "THIEUGIAYTO" })
                bang.Columns.Add(cot, typeof(int));
            bang.Columns.Add("TILE", typeof(decimal));
            foreach (DataRow r in bangThongKe.Rows)
            {
                DataRow d = bang.NewRow();
                d["NHOM"] = r["NHOM"].ToString();
                foreach (DataColumn c in bang.Columns)
                {
                    if (c.ColumnName == "NHOM") continue;
                    bool coCot = bangThongKe.Columns.Contains(c.ColumnName) && r[c.ColumnName] != DBNull.Value;
                    d[c.ColumnName] = coCot ? Convert.ChangeType(r[c.ColumnName], c.DataType) : Convert.ChangeType(0, c.DataType);
                }
                bang.Rows.Add(d);
            }

            // Ảnh biểu đồ 17 x 7 cm ở 200 dpi
            const int dpi = 200;
            int rongAnh = (int)(17 / 2.54 * dpi), caoAnh = (int)(7 / 2.54 * dpi);
            byte[] anh;
            using (Bitmap bmp = new Bitmap(rongAnh, caoAnh))
            {
                bmp.SetResolution(dpi, dpi);
                using (Graphics g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    veBieuDo(g, rongAnh, caoAnh, dpi / 96f, 170, -1);
                }
                using MemoryStream ms = new MemoryStream();
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                anh = ms.ToArray();
            }

            string[] tenNhom = { "Khoa", "Ngành", "Khóa học", "Xếp loại", "Ngành" };
            string boLoc = "Khóa: " + cboKhoaHoc.Text + "   -   Ngành: " + cboNganh.Text;
            frmXemIn.inThongKe(bang, anh, "BÁO CÁO THỐNG KÊ SINH VIÊN THEO " + cboLoai.Text.ToUpper(), boLoc,
                               tenNhom[cboLoai.SelectedIndex], cboLoai.SelectedIndex == 4);
        }

        // Xuất ra file Excel gồm hai sheet: sheet bảng thống kê và sheet danh sách sinh viên.
        void btnXuatExcel_Click(object? sender, EventArgs e)
        {
            if (bangThongKe == null) return;
            string loc = "Khóa: " + cboKhoaHoc.Text + ", ngành: " + cboNganh.Text;
            dgvThongKe.ClearSelection();
            XuatExcel.xuat("ThongKe",
                ("Thống kê", "THỐNG KÊ SINH VIÊN THEO " + cboLoai.Text.ToUpper() + " (" + loc + ")", dgvThongKe),
                ("Danh sách SV", "DANH SÁCH SINH VIÊN (" + loc + ")", dgvChiTiet));
        }
    }
}
