using System.Data;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // Tra cứu bảng điểm toàn khóa (chỉ xem). Việc in nằm ở menu In ấn – Báo cáo > In bảng điểm toàn khóa.
    public partial class frmBangDiem : Form
    {
        DangKyHoc dangKyHoc;
        // Nếu có mã sinh viên ở đây thì form đang mở cho sinh viên xem điểm của chính mình (Kết quả học tập của tôi).
        string maSVChiXem = "";
        Font? chuDamTieuDe;

        // Hàm khởi tạo form: gắn sự kiện cho nút Xem, ô nhập mã sinh viên (bấm Enter để xem luôn)
        // và các sự kiện vẽ dòng tiêu đề học kỳ, tô màu học phần rớt trên lưới.
        public frmBangDiem()
        {
            InitializeComponent();
            dangKyHoc = new DangKyHoc();

            Load += frmBangDiem_Load;
            btnXem.Click += (s, e) => napBangDiem(txtMaSV.Text.Trim());
            txtMaSV.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { napBangDiem(txtMaSV.Text.Trim()); e.SuppressKeyPress = true; }
            };
            dgvDiem.DataBindingComplete += (s, e) => toMauDongRot();
            dgvDiem.CellPainting += veDongTieuDe;
            dgvDiem.Scroll += (s, e) => dgvDiem.Invalidate();
            RangBuoc.chiNhapSo(txtMaSV, 9, "Mã sinh viên chỉ gồm chữ số (9 số).");
        }

        // Hàm khởi tạo dành cho sinh viên: truyền vào mã sinh viên của tài khoản đang đăng nhập.
        public frmBangDiem(string maSVChiXem) : this()
        {
            this.maSVChiXem = maSVChiXem;
        }

        // Khi form vừa mở: cài đặt hai lưới chỉ để xem. Nếu là sinh viên tự xem thì ẩn ô nhập mã đi
        // và nạp luôn bảng điểm của sinh viên đó, để sinh viên không xem được điểm của người khác.
        void frmBangDiem_Load(object? sender, EventArgs e)
        {
            foreach (DataGridView luoi in new[] { dgvDiem, dgvTongKet })
            {
                luoi.ReadOnly = true;
                luoi.AllowUserToAddRows = false;
                luoi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            if (maSVChiXem != "")
            {
                Text = "Kết quả học tập của tôi";
                lbMaSV.Visible = false;
                txtMaSV.Visible = false;
                btnXem.Visible = false;
                lblSinhVien.Left = lbMaSV.Left;
                napBangDiem(maSVChiXem);
            }
        }

        // Nạp bảng điểm toàn khóa của sinh viên. Việc đầu tiên là kiểm tra mã sinh viên có tồn tại không,
        // kế tiếp nạp bảng điểm (chia theo học kỳ) lên lưới trên, bảng tổng kết từng học kỳ lên lưới dưới,
        // cuối cùng lấy dòng tổng kết của học kỳ gần nhất để hiện số tín chỉ tích lũy, điểm trung bình và xếp loại.
        void napBangDiem(string maSV)
        {
            if (maSV == "")
            {
                MessageBox.Show("Nhập mã sinh viên.", "Thiếu thông tin");
                return;
            }
            try
            {
                DataRow? sv = dangKyHoc.getThongTinSinhVien(maSV);
                if (sv == null)
                {
                    MessageBox.Show("Không có sinh viên mã " + maSV + ".", "Thông báo");
                    return;
                }
                lblSinhVien.Text = sv["MASV"] + " - " + sv["HOTEN"] + "   |   Ngành: " + sv["TENNGANH"] +
                                   "   |   Lớp: " + sv["MALOP"] + "   |   " + sv["TENKHOAHOC"];

                dgvDiem.DataSource = nhomTheoHocKy(dangKyHoc.getBangDiem(maSV));
                dgvDiem.Columns["TIEUDE"].Visible = false;
                dgvDiem.Columns["STT"].HeaderText = "STT";
                dgvDiem.Columns["MAHP"].HeaderText = "Mã HP";
                dgvDiem.Columns["TENHP"].HeaderText = "Tên học phần";
                dgvDiem.Columns["SOTINCHI"].HeaderText = "Số TC";
                dgvDiem.Columns["DIEMQUATRINH"].HeaderText = "Điểm QT";
                dgvDiem.Columns["DIEMTHI"].HeaderText = "Thi lần 1";
                dgvDiem.Columns["DIEMTHILAN2"].HeaderText = "Thi lần 2";
                dgvDiem.Columns["DIEMHP"].HeaderText = "Điểm TK (10)";
                dgvDiem.Columns["DIEMHE4"].HeaderText = "Điểm TK (4)";
                dgvDiem.Columns["DIEMCHU"].HeaderText = "Điểm TK (chữ)";
                dgvDiem.Columns["KETQUA"].HeaderText = "Kết quả";
                foreach (DataGridViewColumn cot in dgvDiem.Columns)
                {
                    cot.SortMode = DataGridViewColumnSortMode.NotSortable;
                    if (cot.Name != "TENHP" && cot.Name != "KETQUA")
                        cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                dgvDiem.Columns["STT"].Width = 45;
                dgvDiem.Columns["TENHP"].Width = 260;
                dgvDiem.Columns["SOTINCHI"].Width = 55;
                dgvDiem.ClearSelection();

                DataTable tongKet = dangKyHoc.getTongKetHocKy(maSV);
                dgvTongKet.DataSource = tongKet;
                dgvTongKet.Columns["MAHOCKY"].Visible = false;
                dgvTongKet.Columns["TENHOCKY"].HeaderText = "Học kỳ";
                dgvTongKet.Columns["TCHOC"].HeaderText = "TC học";
                dgvTongKet.Columns["TCDAT"].HeaderText = "TC đạt";
                dgvTongKet.Columns["DTBHE10"].HeaderText = "ĐTB HK (10)";
                dgvTongKet.Columns["DTBHE4"].HeaderText = "ĐTB HK (4)";
                dgvTongKet.Columns["TCTICHLUY"].HeaderText = "TC tích lũy";
                dgvTongKet.Columns["DTBTLHE10"].HeaderText = "ĐTB tích lũy (10)";
                dgvTongKet.Columns["DTBTLHE4"].HeaderText = "ĐTB tích lũy (4)";
                dgvTongKet.Columns["XEPLOAI"].HeaderText = "Xếp loại";
                dgvTongKet.Columns["TENHOCKY"].Width = 210;

                if (tongKet.Rows.Count == 0)
                {
                    lblTichLuy.Text = "Chưa có học phần nào có điểm.";
                }
                else
                {
                    DataRow cuoi = tongKet.Rows[tongKet.Rows.Count - 1];
                    lblTichLuy.Text = "Tích lũy: " + cuoi["TCTICHLUY"] + " tín chỉ   |   ĐTB tích lũy hệ 10: " +
                                      cuoi["DTBTLHE10"] + "   |   hệ 4: " + cuoi["DTBTLHE4"] +
                                      "   |   Xếp loại: " + cuoi["XEPLOAI"];
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
        }

        // Bảng điểm chia theo học kỳ (giống trang xem điểm của Trường): mỗi học kỳ có một dòng tiêu đề
        // "Học kỳ ..., năm học ...", bên dưới là các học phần của học kỳ đó, đánh số thứ tự lại từ 1.
        DataTable nhomTheoHocKy(DataTable goc)
        {
            DataTable kq = new DataTable();
            foreach (string ten in new[] { "TIEUDE", "STT", "MAHP", "TENHP", "SOTINCHI", "DIEMQUATRINH", "DIEMTHI",
                                           "DIEMTHILAN2", "DIEMHP", "DIEMHE4", "DIEMCHU", "KETQUA" })
                kq.Columns.Add(ten, typeof(string));

            string hocKyTruoc = "";
            int stt = 0;
            foreach (DataRow r in goc.Rows)
            {
                string maHocKy = r["MAHOCKY"].ToString() ?? "";
                if (maHocKy != hocKyTruoc)
                {
                    DataRow tieuDe = kq.NewRow();
                    tieuDe["TIEUDE"] = r["TENHOCKY"].ToString();
                    kq.Rows.Add(tieuDe);
                    hocKyTruoc = maHocKy;
                    stt = 0;
                }
                stt++;
                kq.Rows.Add(null, stt.ToString(), r["MAHP"], r["TENHP"], r["SOTINCHI"].ToString(),
                            so(r["DIEMQUATRINH"], "0.##"), so(r["DIEMTHI"], "0.##"), so(r["DIEMTHILAN2"], "0.##"),
                            so(r["DIEMHP"], "0.0"), so(r["DIEMHE4"], "0.0"), r["DIEMCHU"].ToString(), r["KETQUA"]);
            }
            return kq;
        }

        // Đổi số sang chuỗi theo định dạng cho trước, ô chưa có điểm thì để trống.
        string so(object giaTri, string dang)
        {
            return giaTri is decimal d ? d.ToString(dang) : "";
        }

        // Kiểm tra dòng đang xét có phải là dòng tiêu đề học kỳ hay không.
        bool laDongTieuDe(int chiSo)
        {
            if (chiSo < 0 || chiSo >= dgvDiem.Rows.Count) return false;
            return (dgvDiem.Rows[chiSo].Cells["TIEUDE"].Value?.ToString() ?? "") != "";
        }

        // Dòng tiêu đề học kỳ: nền xám, chữ đậm, chữ trải dài qua mọi cột
        void veDongTieuDe(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || !laDongTieuDe(e.RowIndex) || e.Graphics == null) return;
            using (SolidBrush nen = new SolidBrush(Color.Gainsboro))
                e.Graphics.FillRectangle(nen, e.CellBounds);
            Rectangle dong = dgvDiem.GetRowDisplayRectangle(e.RowIndex, false);
            string tieuDe = dgvDiem.Rows[e.RowIndex].Cells["TIEUDE"].Value?.ToString() ?? "";
            Region cu = e.Graphics.Clip;
            e.Graphics.SetClip(e.CellBounds);
            chuDamTieuDe ??= new Font(dgvDiem.Font, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, tieuDe, chuDamTieuDe,
                                  new Rectangle(dong.X + 8, dong.Y, 1000, dong.Height), Color.Black,
                                  TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
            e.Graphics.Clip = cu;
            using (Pen vien = new Pen(Color.Silver))
                e.Graphics.DrawLine(vien, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);
            e.Handled = true;
        }

        // Tô màu chữ theo kết quả: học phần không đạt thì chữ màu đỏ, chưa có điểm thì chữ màu xám.
        void toMauDongRot()
        {
            foreach (DataGridViewRow dong in dgvDiem.Rows)
            {
                string kq = dong.Cells["KETQUA"].Value?.ToString() ?? "";
                dong.DefaultCellStyle.ForeColor = kq == "Không đạt" ? Color.Firebrick
                                                : kq == "Chưa có điểm" ? SystemColors.GrayText
                                                : SystemColors.ControlText;
            }
        }
    }
}
