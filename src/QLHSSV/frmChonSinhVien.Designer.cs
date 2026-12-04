namespace QLHSSV
{
    partial class frmChonSinhVien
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
            lbNganh = new Label();
            cboNganh = new ComboBox();
            lbKhoaHoc = new Label();
            cboKhoaHoc = new ComboBox();
            lbTimKiem = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            lblHuongDan = new Label();
            dgvSinhVien = new DataGridView();
            lblTongSo = new Label();
            btnXuatExcel = new Button();
            btnIn = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            //
            // lbNganh
            //
            lbNganh.AutoSize = true;
            lbNganh.Location = new Point(12, 15);
            lbNganh.Name = "lbNganh";
            lbNganh.Size = new Size(44, 15);
            lbNganh.TabIndex = 0;
            lbNganh.Text = "Ngành:";
            //
            // cboNganh
            //
            cboNganh.FormattingEnabled = true;
            cboNganh.Location = new Point(62, 12);
            cboNganh.Name = "cboNganh";
            cboNganh.Size = new Size(230, 23);
            cboNganh.TabIndex = 1;
            //
            // lbKhoaHoc
            //
            lbKhoaHoc.AutoSize = true;
            lbKhoaHoc.Location = new Point(308, 15);
            lbKhoaHoc.Name = "lbKhoaHoc";
            lbKhoaHoc.Size = new Size(37, 15);
            lbKhoaHoc.TabIndex = 2;
            lbKhoaHoc.Text = "Khóa:";
            //
            // cboKhoaHoc
            //
            cboKhoaHoc.FormattingEnabled = true;
            cboKhoaHoc.Location = new Point(351, 12);
            cboKhoaHoc.Name = "cboKhoaHoc";
            cboKhoaHoc.Size = new Size(150, 23);
            cboKhoaHoc.TabIndex = 3;
            //
            // lbTimKiem
            //
            lbTimKiem.AutoSize = true;
            lbTimKiem.Location = new Point(520, 15);
            lbTimKiem.Name = "lbTimKiem";
            lbTimKiem.Size = new Size(120, 15);
            lbTimKiem.TabIndex = 4;
            lbTimKiem.Text = "Tìm (mã, tên, CCCD):";
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(646, 12);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(210, 23);
            txtTimKiem.TabIndex = 5;
            //
            // btnTim
            //
            btnTim.Location = new Point(866, 9);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(94, 29);
            btnTim.TabIndex = 6;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            //
            // lblHuongDan
            //
            lblHuongDan.AutoSize = true;
            lblHuongDan.ForeColor = SystemColors.GrayText;
            lblHuongDan.Location = new Point(12, 46);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Size = new Size(0, 15);
            lblHuongDan.TabIndex = 7;
            //
            // dgvSinhVien
            //
            dgvSinhVien.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvSinhVien.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSinhVien.Location = new Point(12, 70);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.Size = new Size(948, 462);
            dgvSinhVien.TabIndex = 8;
            //
            // lblTongSo
            //
            lblTongSo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(12, 552);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Size = new Size(0, 15);
            lblTongSo.TabIndex = 9;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnXuatExcel.Location = new Point(714, 543);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(116, 32);
            btnXuatExcel.TabIndex = 10;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            //
            // btnIn
            //
            btnIn.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnIn.Location = new Point(840, 543);
            btnIn.Name = "btnIn";
            btnIn.Size = new Size(120, 32);
            btnIn.TabIndex = 11;
            btnIn.Text = "Xem bản in";
            btnIn.UseVisualStyleBackColor = true;
            //
            // frmChonSinhVien
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(972, 587);
            Controls.Add(lbNganh);
            Controls.Add(cboNganh);
            Controls.Add(lbKhoaHoc);
            Controls.Add(cboKhoaHoc);
            Controls.Add(lbTimKiem);
            Controls.Add(txtTimKiem);
            Controls.Add(btnTim);
            Controls.Add(lblHuongDan);
            Controls.Add(dgvSinhVien);
            Controls.Add(lblTongSo);
            Controls.Add(btnXuatExcel);
            Controls.Add(btnIn);
            MinimumSize = new Size(900, 450);
            Name = "frmChonSinhVien";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "In ấn";
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbNganh;
        private ComboBox cboNganh;
        private Label lbKhoaHoc;
        private ComboBox cboKhoaHoc;
        private Label lbTimKiem;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Label lblHuongDan;
        private DataGridView dgvSinhVien;
        private Label lblTongSo;
        private Button btnXuatExcel;
        private Button btnIn;
    }
}
