using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace QLHSSV
{
    // LỚP GIAO DIỆN quản lý hồ sơ sinh viên (giáo vụ): thêm, sửa, xóa, tìm hồ sơ.
    // Sinh viên xem hồ sơ của mình ở form riêng frmHoSoCuaToi (chỉ xem).
    public partial class frmSinhVien : Form
    {
        SinhVien sinhVien;
        // Đường dẫn ảnh thẻ của sinh viên đang nhập (tính từ thư mục chương trình), chưa có ảnh thì để trống.
        string anhThe = "";           
        // Cờ đánh dấu đang nạp ComboBox, để bỏ qua các sự kiện đổi lựa chọn bắn ra trong lúc nạp.
        bool dangNapDanhMuc = false;   

        // Hàm khởi tạo form: tạo đối tượng SinhVien và gắn sự kiện cho lưới, các nút, các ComboBox lọc.
        // Đổi tỉnh thì nạp lại danh sách xã, đổi quốc tịch thì đổi lại danh sách dân tộc,
        // tích hoặc bỏ tích giấy tờ thì cập nhật lại dòng báo giấy tờ còn thiếu.
        public frmSinhVien()
        {
            InitializeComponent();
            sinhVien = new SinhVien();

            Load += frmSinhVien_Load;
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;
            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;
            btnTim.Click += (s, e) => napLuoi();
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter) { napLuoi(); e.SuppressKeyPress = true; }
            };
            cboLocNganh.SelectedIndexChanged += (s, e) => napLuoi();
            cboLocKhoaHoc.SelectedIndexChanged += (s, e) => napLuoi();
            cboTinh.SelectedIndexChanged += (s, e) => napXa();
            cboQuocTich.SelectedIndexChanged += (s, e) => capNhatDanToc();
            btnChonAnh.Click += btnChonAnh_Click;
            btnBoAnh.Click += (s, e) => { anhThe = ""; hienAnh(); };

            clbGiayTo.ItemCheck += (s, e) => BeginInvoke(new Action(capNhatGiayToThieu));
        }

        // Khi form vừa mở: đổ các danh sách cố định vào ComboBox (giới tính, hệ đào tạo, dân tộc, tôn giáo...),
        // gắn ràng buộc nhập liệu cho từng ô (mã SV 9 số, CCCD 12 số, họ tên chỉ có chữ...),
        // sau đó nạp danh mục từ cơ sở dữ liệu và nạp danh sách sinh viên lên lưới.
        void frmSinhVien_Load(object? sender, EventArgs e)
        {
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            cboHeDaoTao.DropDownStyle = ComboBoxStyle.DropDownList;
            cboHeDaoTao.Items.AddRange(new object[] { "Chính quy", "Vừa làm vừa học", "Liên thông", "Văn bằng 2" });
            cboTinhTrang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTinhTrang.Items.AddRange(new object[] { "Đang học", "Bảo lưu", "Thôi học", "Đã tốt nghiệp" });
            RangBuoc.ganDanhSach(cboKhuVuc, RangBuoc.KhuVucUuTien, true);
            RangBuoc.ganDanhSach(cboPhuongThuc, RangBuoc.PhuongThucXetTuyen, true);
            RangBuoc.ganDanhSach(cboDanToc, RangBuoc.DanToc, false);
            RangBuoc.ganDanhSach(cboTonGiao, RangBuoc.TonGiao, true);
            RangBuoc.ganDanhSach(cboQuocTich, RangBuoc.QuocTich, false);
            RangBuoc.ganDanhSach(cboNoiSinh, RangBuoc.TinhThanh, true);
            RangBuoc.ganDanhSach(cboQueQuan, RangBuoc.TinhThanh, true);
            RangBuoc.ganDanhSach(cboToHop, RangBuoc.ToHopXetTuyen, true);
            RangBuoc.ganDanhSach(cboDoiTuong, RangBuoc.DoiTuongUuTien, true);

            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            RangBuoc.chiNhapSo(txtMaSV, 9, "Mã sinh viên chỉ gồm chữ số (đúng 9 số), ví dụ 110124242.");
            RangBuoc.chiNhapHoTen(txtHoLot, 50);
            RangBuoc.chiNhapHoTen(txtTen, 20);
            RangBuoc.chiNhapSo(txtSoCCCD, 12, "Số CCCD chỉ được nhập chữ số và phải đủ 12 số.");
            RangBuoc.chiNhapMa(txtMaLop, 10);
            RangBuoc.chiNhapSo(txtSDT, 10, "Số điện thoại chỉ gồm chữ số (10 số, bắt đầu bằng 0).");
            RangBuoc.khongKhoangTrang(txtEmail, 100, "Email không có khoảng trắng, ví dụ ten@gmail.com.");
            RangBuoc.khongKhoangTrang(txtEmailPhu, 100, "Email không có khoảng trắng, ví dụ ten@gmail.com.");
            txtSoNha.MaxLength = 50; txtTenDuong.MaxLength = 100; txtTruongTHPT.MaxLength = 100;
            RangBuoc.chiNhapHoTen(txtHoTenCha, 100);
            RangBuoc.chiNhapHoTen(txtHoTenMe, 100);
            RangBuoc.chiNhapSo(txtNamTN, 4, "Năm tốt nghiệp chỉ gồm 4 chữ số, ví dụ 2024.");
            RangBuoc.chiNhapSoThapPhan(txtDiemXT, 5, "Điểm xét tuyển chỉ gồm chữ số và dấu chấm, ví dụ 24.5.");

            try
            {
                napDanhMuc();
                napLuoi();
                lamMoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Nạp các danh mục lấy từ cơ sở dữ liệu: ngành, khóa học, tỉnh thành, hai ComboBox lọc
        // và danh sách giấy tờ (mỗi giấy tờ là một ô tích).
        void napDanhMuc()
        {
            dangNapDanhMuc = true;
            ganCombo(cboNganh, sinhVien.getDanhSachNganh(), "TENNGANH", "MANGANH");
            ganCombo(cboKhoaHoc, sinhVien.getDanhSachKhoaHoc(), "TENKHOAHOC", "MAKHOAHOC");
            ganCombo(cboTinh, sinhVien.getDanhSachTinh(), "TENTINH", "MATINH");
            cboXa.DropDownStyle = ComboBoxStyle.DropDownList;
            cboXa.DisplayMember = "TENXA";
            cboXa.ValueMember = "MAXA";

            ganCombo(cboLocNganh, themDongTatCa(sinhVien.getDanhSachNganh(), "MANGANH", "TENNGANH"),
                     "TENNGANH", "MANGANH");
            ganCombo(cboLocKhoaHoc, themDongTatCa(sinhVien.getDanhSachKhoaHoc(), "MAKHOAHOC", "TENKHOAHOC"),
                     "TENKHOAHOC", "MAKHOAHOC");

            clbGiayTo.Items.Clear();
            foreach (DataRow r in sinhVien.getDanhSachGiayTo().Rows)
            {
                clbGiayTo.Items.Add(new MucGiayTo
                {
                    Ma = r["MAGIAYTO"].ToString() ?? "",
                    Ten = r["TENGIAYTO"].ToString() ?? "",
                    BatBuoc = (bool)r["BATBUOC"]
                });
            }
            dangNapDanhMuc = false;
            napXa();
        }

        // Gắn bảng dữ liệu vào ComboBox: cột nào để hiện, cột nào làm giá trị.
        void ganCombo(ComboBox c, DataTable bang, string cotHien, string cotGiaTri)
        {
            c.DropDownStyle = ComboBoxStyle.DropDownList;
            c.DisplayMember = cotHien;
            c.ValueMember = cotGiaTri;
            c.DataSource = bang;
        }

        // Thêm dòng "(Tất cả)" lên đầu danh sách lọc, chọn dòng này nghĩa là không lọc theo mục đó.
        DataTable themDongTatCa(DataTable bang, string cotMa, string cotTen)
        {
            DataRow dong = bang.NewRow();
            dong[cotMa] = "";
            dong[cotTen] = "(Tất cả)";
            bang.Rows.InsertAt(dong, 0);
            return bang;
        }

        // Quốc tịch Việt Nam: chọn 1 trong 54 dân tộc. Quốc tịch khác: dân tộc là "Người nước ngoài".
        void capNhatDanToc()
        {
            bool vietNam = cboQuocTich.Text == "Việt Nam";
            string dangChon = cboDanToc.Text;
            RangBuoc.ganDanhSach(cboDanToc, vietNam ? RangBuoc.DanToc : RangBuoc.DanTocNuocNgoai, false);
            if (vietNam) chonMuc(cboDanToc, RangBuoc.DanToc.Contains(dangChon) ? dangChon : "Kinh");
            else cboDanToc.SelectedIndex = 0;
        }

        // Nạp danh sách xã, phường của tỉnh đang chọn.
        void napXa()
        {
            if (dangNapDanhMuc) return;
            string maTinh = cboTinh.SelectedValue as string ?? "";
            cboXa.DataSource = sinhVien.getDanhSachXa(maTinh);
        }

        // Lọc sinh viên theo ngành, khóa học, từ khóa rồi nạp lên lưới và hiện tổng số sinh viên.
        void napLuoi()
        {
            if (dangNapDanhMuc) return;
            try
            {
                string nganh = cboLocNganh.SelectedValue as string ?? "";
                string khoa = cboLocKhoaHoc.SelectedValue as string ?? "";
                DataTable bang = sinhVien.locSinhVien(nganh, khoa, txtTimKiem.Text);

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
                dgvSinhVien.ClearSelection();
                lblTongSo.Text = "Tổng: " + bang.Rows.Count + " sinh viên";
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa trắng tất cả các ô và đưa ComboBox về giá trị mặc định để chuẩn bị thêm sinh viên mới.
        // Lúc này chỉ bật nút Thêm, tắt nút Sửa và Xóa, rồi quay về tab đầu tiên.
        void lamMoi()
        {
            foreach (TextBox t in new[] { txtMaSV, txtHoLot, txtTen, txtSoCCCD, txtMaLop, txtSDT, txtEmail,
                                          txtEmailPhu, txtSoNha, txtTenDuong, txtHoTenCha, txtHoTenMe,
                                          txtTruongTHPT, txtNamTN, txtDiemXT })
                t.Clear();

            chonMuc(cboQuocTich, "Việt Nam");
            capNhatDanToc();
            chonMuc(cboDanToc, "Kinh");
            foreach (ComboBox c in new[] { cboTonGiao, cboNoiSinh, cboQueQuan, cboToHop, cboDoiTuong, cboPhuongThuc })
                c.SelectedIndex = 0;
            dtpNgaySinh.Value = new DateTime(DateTime.Today.Year - 18, 1, 1);
            dtpNgayCap.Value = DateTime.Today;
            dtpNgayCap.Checked = false;
            dtpNgayNhapHoc.Value = DateTime.Today;
            cboGioiTinh.SelectedIndex = 0;
            cboHeDaoTao.SelectedIndex = 0;
            cboTinhTrang.SelectedIndex = 0;
            cboKhuVuc.SelectedIndex = 0;
            if (cboNganh.Items.Count > 0) cboNganh.SelectedIndex = 0;
            if (cboKhoaHoc.Items.Count > 0) cboKhoaHoc.SelectedIndex = 0;
            if (cboTinh.Items.Count > 0) cboTinh.SelectedIndex = 0;

            anhThe = "";
            hienAnh();
            for (int i = 0; i < clbGiayTo.Items.Count; i++) clbGiayTo.SetItemChecked(i, false);
            capNhatGiayToThieu();

            txtMaSV.Enabled = true;
            btnThem.Enabled = true;
            btnSua.Enabled = false;
            btnXoa.Enabled = false;
            dgvSinhVien.ClearSelection();
            tabHoSo.SelectedIndex = 0;
            txtMaSV.Focus();
        }

        // Khi bấm vào một sinh viên trên lưới thì lấy đầy đủ hồ sơ của sinh viên đó từ cơ sở dữ liệu để hiện lên form.
        void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string maSV = dgvSinhVien.Rows[e.RowIndex].Cells["MASV"].Value?.ToString() ?? "";
            try
            {
                DataRow? sv = sinhVien.getSinhVien(maSV);
                if (sv == null) return;
                hienSinhVien(sv);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Đưa hồ sơ của sinh viên lên các ô trên form, kể cả ảnh thẻ và các giấy tờ đã nộp.
        // Mã sinh viên bị khóa lại không cho sửa, nút Thêm tắt, nút Sửa và Xóa được bật.
        void hienSinhVien(DataRow sv)
        {
            txtMaSV.Text = chuoi(sv, "MASV");
            txtHoLot.Text = chuoi(sv, "HOLOT");
            txtTen.Text = chuoi(sv, "TEN");
            dtpNgaySinh.Value = (DateTime)sv["NGAYSINH"];
            chonMuc(cboGioiTinh, chuoi(sv, "GIOITINH"));
            txtSoCCCD.Text = chuoi(sv, "SOCCCD");
            if (sv["NGAYCAPCCCD"] is DateTime ngayCap)
            {
                dtpNgayCap.Value = ngayCap;
                dtpNgayCap.Checked = true;
            }
            else
            {
                dtpNgayCap.Value = DateTime.Today;
                dtpNgayCap.Checked = false;
            }
            chonMuc(cboQuocTich, chuoi(sv, "QUOCTICH"));
            capNhatDanToc();
            chonMuc(cboDanToc, chuoi(sv, "DANTOC"));
            chonMuc(cboTonGiao, chuoi(sv, "TONGIAO"));
            chonMuc(cboNoiSinh, chuoi(sv, "NOISINH"));
            chonMuc(cboQueQuan, chuoi(sv, "QUEQUAN"));

            cboNganh.SelectedValue = chuoi(sv, "MANGANH");
            cboKhoaHoc.SelectedValue = chuoi(sv, "MAKHOAHOC");
            txtMaLop.Text = chuoi(sv, "MALOP");
            chonMuc(cboHeDaoTao, chuoi(sv, "HEDAOTAO"));
            dtpNgayNhapHoc.Value = (DateTime)sv["NGAYNHAPHOC"];
            chonMuc(cboTinhTrang, chuoi(sv, "TINHTRANG"));

            txtSDT.Text = chuoi(sv, "SODIENTHOAI");
            txtEmail.Text = chuoi(sv, "EMAIL");
            txtEmailPhu.Text = chuoi(sv, "EMAILPHU");
            cboTinh.SelectedValue = chuoi(sv, "MATINH");
            cboXa.SelectedValue = chuoi(sv, "MAXA");
            txtSoNha.Text = chuoi(sv, "SONHA");
            txtTenDuong.Text = chuoi(sv, "TENDUONG");

            txtHoTenCha.Text = chuoi(sv, "HOTENCHA");
            txtHoTenMe.Text = chuoi(sv, "HOTENME");
            txtTruongTHPT.Text = chuoi(sv, "TRUONGTHPT");
            txtNamTN.Text = chuoi(sv, "NAMTNTHPT");
            chonMuc(cboPhuongThuc, chuoi(sv, "PHUONGTHUCXETTUYEN"));
            chonMuc(cboToHop, chuoi(sv, "TOHOPXETTUYEN"));
            txtDiemXT.Text = sv["DIEMXETTUYEN"] is decimal diem
                             ? diem.ToString("0.00", CultureInfo.InvariantCulture) : "";
            chonMuc(cboDoiTuong, chuoi(sv, "DOITUONGUUTIEN"));
            chonMuc(cboKhuVuc, chuoi(sv, "KHUVUCUUTIEN"));

            anhThe = chuoi(sv, "ANHTHE");
            hienAnh();

            HashSet<string> daNop = new HashSet<string>();
            foreach (DataRow r in sinhVien.getGiayToDaNop(txtMaSV.Text).Rows)
                daNop.Add(r["MAGIAYTO"].ToString() ?? "");
            for (int i = 0; i < clbGiayTo.Items.Count; i++)
                clbGiayTo.SetItemChecked(i, daNop.Contains(((MucGiayTo)clbGiayTo.Items[i]).Ma));
            capNhatGiayToThieu();

            txtMaSV.Enabled = false;     
            btnThem.Enabled = false;
            btnSua.Enabled = true;
            btnXoa.Enabled = true;
        }

        // Lấy giá trị của một cột dạng chuỗi, ô NULL thì trả về chuỗi rỗng.
        string chuoi(DataRow dong, string cot)
        {
            return dong[cot] == DBNull.Value ? "" : dong[cot].ToString() ?? "";
        }

        // Chọn đúng mục trong ComboBox theo giá trị. Nếu giá trị cũ không có trong danh sách thì thêm vào để vẫn hiện được.
        void chonMuc(ComboBox c, string giaTri)
        {
            int viTri = c.Items.IndexOf(giaTri);
            if (viTri < 0)
            {
                c.Items.Add(giaTri);
                viTri = c.Items.IndexOf(giaTri);
            }
            c.SelectedIndex = viTri;
        }

        // Báo lỗi khi kiểm tra dữ liệu: tự chuyển sang tab chứa ô bị lỗi, hiện thông báo, đưa con trỏ về ô đó và trả về false.
        bool baoLoi(Control o, string thongBao)
        {
            Control? cha = o.Parent;
            while (cha != null && !(cha is TabPage)) cha = cha.Parent;
            if (cha is TabPage trang) tabHoSo.SelectedTab = trang;
            MessageBox.Show(thongBao, "Kiểm tra dữ liệu");
            o.Focus();
            return false;
        }

        // Kiểm tra dữ liệu trước khi thêm hoặc sửa hồ sơ. Việc đầu tiên là kiểm tra các thông tin bắt buộc đã điền chưa,
        // kế tiếp kiểm tra từng ô có đúng dạng không: mã SV đúng 9 số, đủ 15 tuổi khi nhập học, CCCD đúng 12 số,
        // số điện thoại, email, năm tốt nghiệp, điểm xét tuyển. Cuối cùng kiểm tra trùng mã SV và trùng số CCCD.
        bool duLieuHopLe(bool dangThem)
        {
            string maSV = txtMaSV.Text.Trim();
            if (maSV == "") return baoLoi(txtMaSV, "Chưa nhập mã sinh viên.");
            if (!Regex.IsMatch(maSV, @"^\d{9}$"))
                return baoLoi(txtMaSV, "Mã sinh viên phải gồm đúng 9 chữ số, ví dụ 110124242.");
            if (txtHoLot.Text.Trim() == "") return baoLoi(txtHoLot, "Chưa nhập họ lót.");
            if (txtTen.Text.Trim() == "") return baoLoi(txtTen, "Chưa nhập tên.");

            DateTime ngaySinh = dtpNgaySinh.Value.Date, ngayNhapHoc = dtpNgayNhapHoc.Value.Date;
            if (ngaySinh.AddYears(15) > ngayNhapHoc)
                return baoLoi(dtpNgaySinh, "Ngày sinh không hợp lý: sinh viên phải đủ 15 tuổi khi nhập học.");

            if (!Regex.IsMatch(txtSoCCCD.Text.Trim(), @"^\d{12}$"))
                return baoLoi(txtSoCCCD, "Số CCCD phải gồm đúng 12 chữ số.");
            if (dtpNgayCap.Checked && (dtpNgayCap.Value.Date > DateTime.Today || dtpNgayCap.Value.Date < ngaySinh))
                return baoLoi(dtpNgayCap, "Ngày cấp CCCD phải sau ngày sinh và không quá hôm nay.");
            if (cboDanToc.Text == "") return baoLoi(cboDanToc, "Chưa chọn dân tộc.");
            if (cboQuocTich.Text == "") return baoLoi(cboQuocTich, "Chưa chọn quốc tịch.");

            if (cboNganh.SelectedValue == null) return baoLoi(cboNganh, "Chưa chọn ngành.");
            if (cboKhoaHoc.SelectedValue == null) return baoLoi(cboKhoaHoc, "Chưa chọn khóa học.");
            if (txtMaLop.Text.Trim() == "") return baoLoi(txtMaLop, "Chưa nhập mã lớp.");

            string sdt = txtSDT.Text.Trim();
            if (sdt != "" && !Regex.IsMatch(sdt, @"^0\d{9}$"))
                return baoLoi(txtSDT, "Số điện thoại phải gồm 10 chữ số, bắt đầu bằng số 0.");
            if (!emailHopLe(txtEmail.Text)) return baoLoi(txtEmail, "Email không đúng dạng, ví dụ ten@gmail.com.");
            if (!emailHopLe(txtEmailPhu.Text)) return baoLoi(txtEmailPhu, "Email phụ không đúng dạng.");
            if (cboXa.SelectedValue == null) return baoLoi(cboXa, "Chưa chọn xã/phường.");
            if (txtTenDuong.Text.Trim() == "") return baoLoi(txtTenDuong, "Chưa nhập tên đường hoặc ấp.");

            if (txtNamTN.Text.Trim() != "" && docNamTN() == null)
                return baoLoi(txtNamTN, "Năm tốt nghiệp THPT phải là năm từ 1990 đến nay.");
            if (txtDiemXT.Text.Trim() != "" && docDiemXT() == null)
                return baoLoi(txtDiemXT, "Điểm xét tuyển phải là số từ 0 đến 40, ví dụ 24.5.");

            if (dangThem && sinhVien.tonTaiMaSV(maSV))
                return baoLoi(txtMaSV, "Mã sinh viên này đã có rồi.");
            if (sinhVien.tonTaiCCCD(txtSoCCCD.Text, dangThem ? "" : maSV))
                return baoLoi(txtSoCCCD, "Số CCCD này đã thuộc về một sinh viên khác.");
            return true;
        }

        // Kiểm tra email đúng dạng, dùng lại hàm trong RangBuoc.
        bool emailHopLe(string email) => RangBuoc.emailHopLe(email);

        // Đọc năm tốt nghiệp THPT, hợp lệ là từ 1990 đến năm nay, sai hoặc để trống thì trả về null.
        short? docNamTN()
        {
            if (short.TryParse(txtNamTN.Text.Trim(), out short nam) && nam >= 1990 && nam <= DateTime.Today.Year)
                return nam;
            return null;
        }

        // Đọc điểm xét tuyển (cho phép dấu phẩy hoặc dấu chấm), hợp lệ là từ 0 đến 40, sai thì trả về null.
        decimal? docDiemXT()
        {
            string s = txtDiemXT.Text.Trim().Replace(',', '.');
            if (decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal d)
                && d >= 0 && d <= 40)
                return Math.Round(d, 2);
            return null;
        }

        // Ô để trống thì trả về null để lưu NULL vào cơ sở dữ liệu, có chữ thì bỏ khoảng trắng hai đầu.
        string? rong(string s)
        {
            return string.IsNullOrWhiteSpace(s) ? null : s.Trim();
        }

        // Gom tất cả dữ liệu trên form thành Dictionary: tên cột trong bảng SINHVIEN - giá trị,
        // để lớp SinhVien dựa vào đó tự ghép câu lệnh thêm hoặc sửa.
        Dictionary<string, object?> layDuLieu()
        {
            return new Dictionary<string, object?>
            {
                ["MASV"] = txtMaSV.Text.Trim(),
                ["MAXA"] = cboXa.SelectedValue?.ToString(),
                ["MANGANH"] = cboNganh.SelectedValue?.ToString(),
                ["MAKHOAHOC"] = cboKhoaHoc.SelectedValue?.ToString(),
                ["HOLOT"] = txtHoLot.Text.Trim(),
                ["TEN"] = txtTen.Text.Trim(),
                ["NGAYSINH"] = dtpNgaySinh.Value.Date,
                ["GIOITINH"] = cboGioiTinh.Text,
                ["SODIENTHOAI"] = rong(txtSDT.Text),
                ["EMAIL"] = rong(txtEmail.Text),
                ["NGAYNHAPHOC"] = dtpNgayNhapHoc.Value.Date,
                ["TINHTRANG"] = cboTinhTrang.Text,
                ["SONHA"] = rong(txtSoNha.Text),
                ["TENDUONG"] = txtTenDuong.Text.Trim(),
                ["SOCCCD"] = txtSoCCCD.Text.Trim(),
                ["DANTOC"] = cboDanToc.Text.Trim(),
                ["TONGIAO"] = rong(cboTonGiao.Text),
                ["NOISINH"] = rong(cboNoiSinh.Text),
                ["QUOCTICH"] = cboQuocTich.Text.Trim(),
                ["EMAILPHU"] = rong(txtEmailPhu.Text),
                ["ANHTHE"] = rong(anhThe),
                ["MALOP"] = txtMaLop.Text.Trim(),
                ["HEDAOTAO"] = cboHeDaoTao.Text,
                ["NGAYCAPCCCD"] = dtpNgayCap.Checked ? (object?)dtpNgayCap.Value.Date : null,
                ["QUEQUAN"] = rong(cboQueQuan.Text),
                ["HOTENCHA"] = rong(txtHoTenCha.Text),
                ["HOTENME"] = rong(txtHoTenMe.Text),
                ["TRUONGTHPT"] = rong(txtTruongTHPT.Text),
                ["NAMTNTHPT"] = docNamTN(),
                ["PHUONGTHUCXETTUYEN"] = rong(cboPhuongThuc.Text),
                ["TOHOPXETTUYEN"] = rong(cboToHop.Text),
                ["DIEMXETTUYEN"] = docDiemXT(),
                ["DOITUONGUUTIEN"] = rong(cboDoiTuong.Text),
                ["KHUVUCUUTIEN"] = rong(cboKhuVuc.Text)
            };
        }

        // Lấy danh sách mã các giấy tờ đang được tích.
        List<string> giayToDaChon()
        {
            return clbGiayTo.CheckedItems.Cast<MucGiayTo>().Select(g => g.Ma).ToList();
        }

        // Kiểm tra các giấy tờ bắt buộc chưa được tích, còn thiếu thì ghi tên ra bằng chữ đỏ, đủ rồi thì báo chữ xanh.
        void capNhatGiayToThieu()
        {
            List<string> thieu = new List<string>();
            for (int i = 0; i < clbGiayTo.Items.Count; i++)
            {
                MucGiayTo g = (MucGiayTo)clbGiayTo.Items[i];
                if (g.BatBuoc && !clbGiayTo.GetItemChecked(i)) thieu.Add(g.Ten);
            }
            if (thieu.Count == 0)
            {
                lblGiayToThieu.ForeColor = Color.Green;
                lblGiayToThieu.Text = "Đã nộp đủ giấy tờ bắt buộc.";
            }
            else
            {
                lblGiayToThieu.ForeColor = Color.Firebrick;
                lblGiayToThieu.Text = "Còn thiếu " + thieu.Count + " giấy tờ bắt buộc:\n- " + string.Join("\n- ", thieu);
            }
        }

        // Chọn ảnh thẻ cho sinh viên. Phải có mã SV trước vì ảnh được đặt tên theo mã sinh viên.
        // Ảnh được chép vào thư mục AnhThe của chương trình, trong cơ sở dữ liệu chỉ lưu đường dẫn tới ảnh.
        void btnChonAnh_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            if (maSV == "")
            {
                baoLoi(txtMaSV, "Nhập mã sinh viên trước rồi mới chọn ảnh, vì ảnh được lưu theo mã sinh viên.");
                return;
            }
            using OpenFileDialog hop = new OpenFileDialog();
            hop.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
            if (hop.ShowDialog() != DialogResult.OK) return;
            try
            {
                string thuMuc = Path.Combine(Application.StartupPath, "AnhThe");
                Directory.CreateDirectory(thuMuc);
                string tenFile = maSV + Path.GetExtension(hop.FileName).ToLower();
                string dich = Path.Combine(thuMuc, tenFile);
                if (!string.Equals(Path.GetFullPath(hop.FileName), Path.GetFullPath(dich),
                                   StringComparison.OrdinalIgnoreCase))
                    File.Copy(hop.FileName, dich, true);
                anhThe = Path.Combine("AnhThe", tenFile);
                hienAnh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không chép được ảnh: " + ex.Message, "Lỗi");
            }
        }

        // Hiện ảnh thẻ lên khung ảnh. Ảnh được đọc ra bản sao để không giữ khóa file, sau này còn thay ảnh được.
        void hienAnh()
        {
            picAnhThe.Image?.Dispose();
            picAnhThe.Image = null;
            if (anhThe == "") return;
            string duongDan = Path.Combine(Application.StartupPath, anhThe);
            if (!File.Exists(duongDan)) return;

            using (FileStream fs = new FileStream(duongDan, FileMode.Open, FileAccess.Read))
            using (Image goc = Image.FromStream(fs))
                picAnhThe.Image = new Bitmap(goc);
        }

        // Thêm hồ sơ sinh viên: kiểm tra dữ liệu, hợp lệ thì lưu sinh viên vào cơ sở dữ liệu,
        // sau đó lưu các giấy tờ đã nộp, nạp lại lưới và làm mới form.
        void btnThem_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!duLieuHopLe(true)) return;
                string maSV = txtMaSV.Text.Trim();
                sinhVien.themSinhVien(layDuLieu());
                sinhVien.capNhatGiayTo(maSV, giayToDaChon());
                napLuoi();
                lamMoi();
                MessageBox.Show("Đã thêm sinh viên " + maSV + ".", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Cập nhật hồ sơ sinh viên đang chọn và danh sách giấy tờ đã nộp, xong thì nạp lại lưới.
        void btnSua_Click(object? sender, EventArgs e)
        {
            try
            {
                if (!duLieuHopLe(false)) return;
                sinhVien.suaSinhVien(layDuLieu());
                sinhVien.capNhatGiayTo(txtMaSV.Text.Trim(), giayToDaChon());
                napLuoi();
                lamMoi();
                MessageBox.Show("Đã cập nhật hồ sơ.", "Thông báo");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Xóa hồ sơ sinh viên. Sinh viên đã đăng ký học hoặc đang có tài khoản đăng nhập thì không cho xóa.
        // Sinh viên nghỉ học thì nên đổi tình trạng thành "Thôi học" chứ không xóa, để còn giữ lại kết quả học tập.
        void btnXoa_Click(object? sender, EventArgs e)
        {
            string maSV = txtMaSV.Text.Trim();
            try
            {
                int soDangKy = sinhVien.demDangKyHoc(maSV);
                if (soDangKy > 0)
                {
                    MessageBox.Show("Sinh viên này đã có " + soDangKy + " lượt đăng ký học nên không xóa được. " +
                                    "Nếu sinh viên nghỉ học, hãy đổi tình trạng thành \"Thôi học\".", "Không thể xóa");
                    return;
                }
                if (sinhVien.coTaiKhoan(maSV))
                {
                    MessageBox.Show("Sinh viên này đang có tài khoản đăng nhập. Xóa tài khoản trước rồi mới xóa hồ sơ.",
                                    "Không thể xóa");
                    return;
                }
                DialogResult traLoi = MessageBox.Show("Xóa hồ sơ sinh viên " + maSV + " - " + txtHoLot.Text + " " +
                                                      txtTen.Text + "?", "Xác nhận",
                                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (traLoi != DialogResult.Yes) return;

                sinhVien.xoaSinhVien(maSV);
                napLuoi();
                lamMoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }

        // Bỏ từ khóa, nạp lại các danh mục (phòng khi bên form khác vừa thêm ngành, khóa học mới) rồi nạp lại lưới.
        void btnLamMoi_Click(object? sender, EventArgs e)
        {
            try
            {
                txtTimKiem.Clear();
                napDanhMuc();    
                napLuoi();
                lamMoi();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Lỗi CSDL: " + ex.Message, "Lỗi");
            }
        }
    }

    // Một mục giấy tờ trong danh sách ô tích: giữ mã, tên và cho biết có bắt buộc hay không.
    class MucGiayTo
    {
        public string Ma = "";
        public string Ten = "";
        public bool BatBuoc;

        // Tên giấy tờ hiện trong danh sách ô tích, giấy tờ bắt buộc thì có thêm chữ "(bắt buộc)" phía sau.
        public override string ToString()
        {
            return BatBuoc ? Ten + " (bắt buộc)" : Ten;
        }
    }
}
