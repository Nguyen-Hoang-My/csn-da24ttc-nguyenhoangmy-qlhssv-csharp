namespace QLHSSV
{
    partial class frmHoSoCuaToi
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
            pnlTren = new Panel();
            lblTieuDe = new Label();
            lblGhiChu = new Label();
            pnlNoiDung = new FlowLayoutPanel();
            pnlTren.SuspendLayout();
            SuspendLayout();
            //
            // pnlTren
            //
            pnlTren.Controls.Add(lblGhiChu);
            pnlTren.Controls.Add(lblTieuDe);
            pnlTren.Dock = DockStyle.Top;
            pnlTren.Location = new Point(0, 0);
            pnlTren.Name = "pnlTren";
            pnlTren.Size = new Size(944, 62);
            pnlTren.TabIndex = 0;
            //
            // lblTieuDe
            //
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTieuDe.Location = new Point(12, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(150, 21);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "HỒ SƠ SINH VIÊN";
            //
            // lblGhiChu
            //
            lblGhiChu.AutoSize = true;
            lblGhiChu.ForeColor = Color.Firebrick;
            lblGhiChu.Location = new Point(14, 36);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(600, 15);
            lblGhiChu.TabIndex = 1;
            lblGhiChu.Text = "Hồ sơ chỉ để xem. Muốn thay đổi thông tin (số điện thoại, email, địa chỉ...), sinh viên liên hệ phòng giáo vụ để được cập nhật.";
            //
            // pnlNoiDung
            //
            pnlNoiDung.AutoScroll = true;
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.FlowDirection = FlowDirection.TopDown;
            pnlNoiDung.Location = new Point(0, 62);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(944, 579);
            pnlNoiDung.TabIndex = 1;
            pnlNoiDung.WrapContents = false;
            //
            // frmHoSoCuaToi
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 641);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlTren);
            Name = "frmHoSoCuaToi";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hồ sơ của tôi";
            pnlTren.ResumeLayout(false);
            pnlTren.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTren;
        private Label lblTieuDe;
        private Label lblGhiChu;
        private FlowLayoutPanel pnlNoiDung;
    }
}
