using System.Data;
using System.Reflection;
using Microsoft.Data.SqlClient;
using Microsoft.Reporting.WinForms;

namespace QLHSSV
{
    // Form xem trước bản in. Thanh công cụ của ReportViewer có sẵn nút In, Xuất PDF/Word/Excel.
    public partial class frmXemIn : Form
    {
        ReportViewer viewer;

        // Hàm khởi tạo form xem in: nhận tên mẫu in (.rdlc), các bảng dữ liệu và tham số cần đưa vào mẫu.
        // Việc đầu tiên là đọc mẫu in được nhúng sẵn trong chương trình, kế tiếp gắn các nguồn dữ liệu,
        // thêm dòng "Vĩnh Long, ngày ... tháng ... năm ..." theo ngày hôm nay, sau đó hiện bản in ở chế độ xem trang in.
        public frmXemIn(string tieuDe, string mauIn, string tenFile, Dictionary<string, DataTable> nguonDuLieu,
                        Dictionary<string, string>? thamSo = null)
        {
            InitializeComponent();
            Text = tieuDe;

            viewer = new ReportViewer();
            viewer.Dock = DockStyle.Fill;
            Controls.Add(viewer);

            using (Stream? luong = Assembly.GetExecutingAssembly().GetManifestResourceStream(mauIn))
            {
                if (luong == null)
                    throw new FileNotFoundException("Không tìm thấy mẫu in " + mauIn + ".");
                viewer.LocalReport.LoadReportDefinition(luong);
            }
            viewer.LocalReport.DisplayName = tenFile;
            foreach (var nguon in nguonDuLieu)
                viewer.LocalReport.DataSources.Add(new ReportDataSource(nguon.Key, nguon.Value));

            DateTime homNay = DateTime.Today;
            viewer.LocalReport.SetParameters(new ReportParameter("NgayIn",
                "Vĩnh Long, ngày " + homNay.Day.ToString("00") + " tháng " + homNay.Month.ToString("00") + " năm " + homNay.Year));
            if (thamSo != null)
                foreach (var ts in thamSo)
                    viewer.LocalReport.SetParameters(new ReportParameter(ts.Key, ts.Value));

            Load += (s, e) =>
            {
                viewer.SetDisplayMode(DisplayMode.PrintLayout);
                viewer.ZoomMode = ZoomMode.PageWidth;
                viewer.RefreshReport();
            };
        }


        // In hồ sơ của một sinh viên: lấy hồ sơ và danh sách giấy tờ rồi mở bằng mẫu HoSoSinhVien.rdlc.
        public static void inHoSo(string maSV)
        {
            try
            {
                InAn inAn = new InAn();
                DataTable hoSo = inAn.getHoSo(maSV);
                if (hoSo.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sinh viên " + maSV + ".", "Thông báo");
                    return;
                }
                var nguon = new Dictionary<string, DataTable>
                {
                    ["HoSo"] = hoSo,
                    ["GiayTo"] = inAn.getGiayTo(maSV)
                };
                using frmXemIn f = new frmXemIn("In hồ sơ sinh viên " + maSV, "HoSoSinhVien.rdlc", "HoSo_" + maSV, nguon);
                f.ShowDialog();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được bản in: " + ex.Message, "Lỗi");
            }
        }

        // In bảng điểm toàn khóa: lấy thông tin sinh viên, bảng điểm và tổng kết từng học kỳ rồi mở bằng mẫu BangDiem.rdlc.
        public static void inBangDiem(string maSV)
        {
            try
            {
                InAn inAn = new InAn();
                DangKyHoc dangKyHoc = new DangKyHoc();
                DataTable thongTin = inAn.getThongTinBangDiem(maSV);
                if (thongTin.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy sinh viên " + maSV + ".", "Thông báo");
                    return;
                }
                var nguon = new Dictionary<string, DataTable>
                {
                    ["SinhVien"] = thongTin,
                    ["Diem"] = dangKyHoc.getBangDiem(maSV),
                    ["TongKet"] = dangKyHoc.getTongKetHocKy(maSV)
                };
                using frmXemIn f = new frmXemIn("In bảng điểm " + maSV, "BangDiem.rdlc", "BangDiem_" + maSV, nguon);
                f.ShowDialog();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được bản in: " + ex.Message, "Lỗi");
            }
        }

        // Báo cáo thống kê số lượng sinh viên (bảng số liệu + biểu đồ), mở từ form Thống kê
        public static void inThongKe(DataTable bangThongKe, byte[] anhBieuDo, string tieuDe, string boLoc,
                                     string tenNhom, bool theoGiayTo)
        {
            try
            {
                DataTable bieuDo = new DataTable("BieuDo");
                bieuDo.Columns.Add("ANH", typeof(byte[]));
                bieuDo.Rows.Add(anhBieuDo);
                var nguon = new Dictionary<string, DataTable> { ["ThongKe"] = bangThongKe, ["BieuDo"] = bieuDo };
                var thamSo = new Dictionary<string, string>
                {
                    ["TieuDe"] = tieuDe, ["BoLoc"] = boLoc, ["TenNhom"] = tenNhom, ["TheoGiayTo"] = theoGiayTo ? "1" : "0"
                };
                using frmXemIn f = new frmXemIn("In báo cáo thống kê", "ThongKeSinhVien.rdlc", "BaoCaoThongKe", nguon, thamSo);
                f.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được bản in: " + ex.Message, "Lỗi");
            }
        }

        // Danh sách sinh viên theo bộ lọc của form hồ sơ, nhóm theo lớp
        public static void inDanhSach(string maNganh, string maKhoaHoc, string tuKhoa, string boLoc)
        {
            try
            {
                DataTable ds = new SinhVien().locSinhVien(maNganh, maKhoaHoc, tuKhoa);
                if (ds.Rows.Count == 0)
                {
                    MessageBox.Show("Không có sinh viên nào để in.", "Thông báo");
                    return;
                }
                var nguon = new Dictionary<string, DataTable> { ["DanhSach"] = ds };
                var thamSo = new Dictionary<string, string> { ["BoLoc"] = boLoc };
                using frmXemIn f = new frmXemIn("In danh sách sinh viên", "DanhSachSinhVien.rdlc", "DanhSachSinhVien", nguon, thamSo);
                f.ShowDialog();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + DangKyHoc.loiSQL(ex), "Lỗi");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được bản in: " + ex.Message, "Lỗi");
            }
        }
    }
}
