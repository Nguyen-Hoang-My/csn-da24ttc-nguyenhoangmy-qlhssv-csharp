namespace QLHSSV
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuTaiKhoan = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuNgan2 = new ToolStripSeparator();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuCoCau = new ToolStripMenuItem();
            mnuKhoa = new ToolStripMenuItem();
            mnuBoMon = new ToolStripMenuItem();
            mnuNganh = new ToolStripMenuItem();
            mnuDaoTao = new ToolStripMenuItem();
            mnuKhoaHoc = new ToolStripMenuItem();
            mnuHocKy = new ToolStripMenuItem();
            mnuNgan1 = new ToolStripSeparator();
            mnuHocPhan = new ToolStripMenuItem();
            mnuChuongTrinh = new ToolStripMenuItem();
            mnuNhapLieu = new ToolStripMenuItem();
            mnuHoSoSV = new ToolStripMenuItem();
            mnuNhapDiem = new ToolStripMenuItem();
            mnuDangKy = new ToolStripMenuItem();
            mnuDangKyHoc = new ToolStripMenuItem();
            mnuTraCuu = new ToolStripMenuItem();
            mnuBangDiem = new ToolStripMenuItem();
            mnuSoLieuThongKe = new ToolStripMenuItem();
            mnuHoSoCuaToi = new ToolStripMenuItem();
            mnuKetQuaCuaToi = new ToolStripMenuItem();
            mnuInAn = new ToolStripMenuItem();
            mnuInHoSo = new ToolStripMenuItem();
            mnuInBangDiem = new ToolStripMenuItem();
            mnuInDanhSach = new ToolStripMenuItem();
            mnuNgan3 = new ToolStripSeparator();
            mnuBaoCaoThongKe = new ToolStripMenuItem();
            statusChinh = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            lblTieuDe = new Label();
            menuChinh.SuspendLayout();
            statusChinh.SuspendLayout();
            SuspendLayout();
            //
            // menuChinh
            //
            menuChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCoCau, mnuDaoTao, mnuNhapLieu, mnuDangKy, mnuTraCuu, mnuInAn });
            menuChinh.Location = new Point(0, 0);
            menuChinh.Name = "menuChinh";
            menuChinh.Size = new Size(900, 24);
            menuChinh.TabIndex = 0;
            menuChinh.Text = "menuChinh";
            //
            // mnuHeThong
            //
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuTaiKhoan, mnuDoiMatKhau, mnuNgan2, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(110, 20);
            mnuHeThong.Text = "Hệ thống";
            //
            // mnuTaiKhoan
            //
            mnuTaiKhoan.Name = "mnuTaiKhoan";
            mnuTaiKhoan.Size = new Size(220, 22);
            mnuTaiKhoan.Text = "Quản lý tài khoản";
            //
            // mnuDoiMatKhau
            //
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Size = new Size(220, 22);
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            //
            // mnuNgan2
            //
            mnuNgan2.Name = "mnuNgan2";
            mnuNgan2.Size = new Size(217, 6);
            //
            // mnuDangXuat
            //
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Size = new Size(220, 22);
            mnuDangXuat.Text = "Đăng xuất";
            //
            // mnuThoat
            //
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(220, 22);
            mnuThoat.Text = "Thoát";
            //
            // mnuCoCau
            //
            mnuCoCau.DropDownItems.AddRange(new ToolStripItem[] { mnuKhoa, mnuBoMon, mnuNganh });
            mnuCoCau.Name = "mnuCoCau";
            mnuCoCau.Size = new Size(110, 20);
            mnuCoCau.Text = "Cơ cấu tổ chức";
            //
            // mnuKhoa
            //
            mnuKhoa.Name = "mnuKhoa";
            mnuKhoa.Size = new Size(220, 22);
            mnuKhoa.Text = "Khoa";
            //
            // mnuBoMon
            //
            mnuBoMon.Name = "mnuBoMon";
            mnuBoMon.Size = new Size(220, 22);
            mnuBoMon.Text = "Bộ môn";
            //
            // mnuNganh
            //
            mnuNganh.Name = "mnuNganh";
            mnuNganh.Size = new Size(220, 22);
            mnuNganh.Text = "Ngành học";
            //
            // mnuDaoTao
            //
            mnuDaoTao.DropDownItems.AddRange(new ToolStripItem[] { mnuKhoaHoc, mnuHocKy, mnuNgan1, mnuHocPhan, mnuChuongTrinh });
            mnuDaoTao.Name = "mnuDaoTao";
            mnuDaoTao.Size = new Size(110, 20);
            mnuDaoTao.Text = "Đào tạo";
            //
            // mnuKhoaHoc
            //
            mnuKhoaHoc.Name = "mnuKhoaHoc";
            mnuKhoaHoc.Size = new Size(220, 22);
            mnuKhoaHoc.Text = "Khóa học";
            //
            // mnuHocKy
            //
            mnuHocKy.Name = "mnuHocKy";
            mnuHocKy.Size = new Size(220, 22);
            mnuHocKy.Text = "Học kỳ";
            //
            // mnuNgan1
            //
            mnuNgan1.Name = "mnuNgan1";
            mnuNgan1.Size = new Size(217, 6);
            //
            // mnuHocPhan
            //
            mnuHocPhan.Name = "mnuHocPhan";
            mnuHocPhan.Size = new Size(220, 22);
            mnuHocPhan.Text = "Học phần";
            //
            // mnuChuongTrinh
            //
            mnuChuongTrinh.Name = "mnuChuongTrinh";
            mnuChuongTrinh.Size = new Size(220, 22);
            mnuChuongTrinh.Text = "Chương trình học";
            //
            // mnuNhapLieu
            //
            mnuNhapLieu.DropDownItems.AddRange(new ToolStripItem[] { mnuHoSoSV, mnuNhapDiem });
            mnuNhapLieu.Name = "mnuNhapLieu";
            mnuNhapLieu.Size = new Size(110, 20);
            mnuNhapLieu.Text = "Nhập liệu";
            //
            // mnuHoSoSV
            //
            mnuHoSoSV.Name = "mnuHoSoSV";
            mnuHoSoSV.Size = new Size(220, 22);
            mnuHoSoSV.Text = "Hồ sơ sinh viên";
            //
            // mnuNhapDiem
            //
            mnuNhapDiem.Name = "mnuNhapDiem";
            mnuNhapDiem.Size = new Size(220, 22);
            mnuNhapDiem.Text = "Nhập điểm";
            //
            // mnuDangKy
            //
            mnuDangKy.DropDownItems.AddRange(new ToolStripItem[] { mnuDangKyHoc });
            mnuDangKy.Name = "mnuDangKy";
            mnuDangKy.Size = new Size(110, 20);
            mnuDangKy.Text = "Đăng ký";
            //
            // mnuDangKyHoc
            //
            mnuDangKyHoc.Name = "mnuDangKyHoc";
            mnuDangKyHoc.Size = new Size(220, 22);
            mnuDangKyHoc.Text = "Đăng ký học phần";
            //
            // mnuTraCuu
            //
            mnuTraCuu.DropDownItems.AddRange(new ToolStripItem[] { mnuBangDiem, mnuSoLieuThongKe, mnuHoSoCuaToi, mnuKetQuaCuaToi });
            mnuTraCuu.Name = "mnuTraCuu";
            mnuTraCuu.Size = new Size(110, 20);
            mnuTraCuu.Text = "Tra cứu";
            //
            // mnuBangDiem
            //
            mnuBangDiem.Name = "mnuBangDiem";
            mnuBangDiem.Size = new Size(220, 22);
            mnuBangDiem.Text = "Bảng điểm toàn khóa";
            //
            // mnuSoLieuThongKe
            //
            mnuSoLieuThongKe.Name = "mnuSoLieuThongKe";
            mnuSoLieuThongKe.Size = new Size(220, 22);
            mnuSoLieuThongKe.Text = "Số liệu thống kê";
            //
            // mnuHoSoCuaToi
            //
            mnuHoSoCuaToi.Name = "mnuHoSoCuaToi";
            mnuHoSoCuaToi.Size = new Size(220, 22);
            mnuHoSoCuaToi.Text = "Hồ sơ của tôi";
            //
            // mnuKetQuaCuaToi
            //
            mnuKetQuaCuaToi.Name = "mnuKetQuaCuaToi";
            mnuKetQuaCuaToi.Size = new Size(220, 22);
            mnuKetQuaCuaToi.Text = "Kết quả học tập của tôi";
            //
            // mnuInAn
            //
            mnuInAn.DropDownItems.AddRange(new ToolStripItem[] { mnuInHoSo, mnuInBangDiem, mnuInDanhSach, mnuNgan3, mnuBaoCaoThongKe });
            mnuInAn.Name = "mnuInAn";
            mnuInAn.Size = new Size(110, 20);
            mnuInAn.Text = "In ấn – Báo cáo";
            //
            // mnuInHoSo
            //
            mnuInHoSo.Name = "mnuInHoSo";
            mnuInHoSo.Size = new Size(220, 22);
            mnuInHoSo.Text = "In hồ sơ sinh viên";
            //
            // mnuInBangDiem
            //
            mnuInBangDiem.Name = "mnuInBangDiem";
            mnuInBangDiem.Size = new Size(220, 22);
            mnuInBangDiem.Text = "In bảng điểm toàn khóa";
            //
            // mnuInDanhSach
            //
            mnuInDanhSach.Name = "mnuInDanhSach";
            mnuInDanhSach.Size = new Size(220, 22);
            mnuInDanhSach.Text = "In danh sách sinh viên";
            //
            // mnuNgan3
            //
            mnuNgan3.Name = "mnuNgan3";
            mnuNgan3.Size = new Size(217, 6);
            //
            // mnuBaoCaoThongKe
            //
            mnuBaoCaoThongKe.Name = "mnuBaoCaoThongKe";
            mnuBaoCaoThongKe.Size = new Size(220, 22);
            mnuBaoCaoThongKe.Text = "Báo cáo thống kê";
            //
            // statusChinh
            //
            statusChinh.Items.AddRange(new ToolStripItem[] { lblNguoiDung });
            statusChinh.Location = new Point(0, 528);
            statusChinh.Name = "statusChinh";
            statusChinh.Size = new Size(900, 22);
            statusChinh.TabIndex = 1;
            statusChinh.Text = "statusChinh";
            //
            // lblNguoiDung
            //
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Size = new Size(100, 17);
            lblNguoiDung.Text = "Người dùng:";
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTieuDe.Location = new Point(0, 24);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(900, 504);
            lblTieuDe.TabIndex = 2;
            lblTieuDe.Text = "HỆ THỐNG QUẢN LÝ HỒ SƠ SINH VIÊN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // frmMain
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(900, 550);
            Controls.Add(lblTieuDe);
            Controls.Add(statusChinh);
            Controls.Add(menuChinh);
            MainMenuStrip = menuChinh;
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý hồ sơ sinh viên";
            menuChinh.ResumeLayout(false);
            menuChinh.PerformLayout();
            statusChinh.ResumeLayout(false);
            statusChinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuChinh;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuTaiKhoan;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripSeparator mnuNgan2;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuCoCau;
        private ToolStripMenuItem mnuKhoa;
        private ToolStripMenuItem mnuBoMon;
        private ToolStripMenuItem mnuNganh;
        private ToolStripMenuItem mnuDaoTao;
        private ToolStripMenuItem mnuKhoaHoc;
        private ToolStripMenuItem mnuHocKy;
        private ToolStripSeparator mnuNgan1;
        private ToolStripMenuItem mnuHocPhan;
        private ToolStripMenuItem mnuChuongTrinh;
        private ToolStripMenuItem mnuNhapLieu;
        private ToolStripMenuItem mnuHoSoSV;
        private ToolStripMenuItem mnuNhapDiem;
        private ToolStripMenuItem mnuDangKy;
        private ToolStripMenuItem mnuDangKyHoc;
        private ToolStripMenuItem mnuTraCuu;
        private ToolStripMenuItem mnuBangDiem;
        private ToolStripMenuItem mnuSoLieuThongKe;
        private ToolStripMenuItem mnuHoSoCuaToi;
        private ToolStripMenuItem mnuKetQuaCuaToi;
        private ToolStripMenuItem mnuInAn;
        private ToolStripMenuItem mnuInHoSo;
        private ToolStripMenuItem mnuInBangDiem;
        private ToolStripMenuItem mnuInDanhSach;
        private ToolStripSeparator mnuNgan3;
        private ToolStripMenuItem mnuBaoCaoThongKe;
        private StatusStrip statusChinh;
        private ToolStripStatusLabel lblNguoiDung;
        private Label lblTieuDe;
    }
}
