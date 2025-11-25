namespace QuanLyTonKho44
{
    partial class GiaoDienChinh
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnCanhBaoTonKho = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnThongTinThanhVien = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnNhapXuat = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnQuanLyTonKho = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.panel2 = new System.Windows.Forms.Panel();
            this.uC_CanhBaoTonKho1 = new QuanLyTonKho44.UC_CanhBaoTonKho();
            this.uC_ThongTInThanhVien1 = new QuanLyTonKho44.UC_ThongTInThanhVien();
            this.uC_QuanLyTonKho1 = new QuanLyTonKho44.UC_QuanLyTonKho();
            this.uC_NhapXuat1 = new QuanLyTonKho44.UC_NhapXuat();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnCanhBaoTonKho);
            this.panel1.Controls.Add(this.btnThongTinThanhVien);
            this.panel1.Controls.Add(this.btnNhapXuat);
            this.panel1.Controls.Add(this.btnQuanLyTonKho);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 681);
            this.panel1.TabIndex = 0;
            // 
            // btnCanhBaoTonKho
            // 
            this.btnCanhBaoTonKho.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCanhBaoTonKho.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnCanhBaoTonKho.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnCanhBaoTonKho.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCanhBaoTonKho.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCanhBaoTonKho.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCanhBaoTonKho.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCanhBaoTonKho.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCanhBaoTonKho.FillColor = System.Drawing.Color.White;
            this.btnCanhBaoTonKho.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanhBaoTonKho.ForeColor = System.Drawing.Color.Black;
            this.btnCanhBaoTonKho.Location = new System.Drawing.Point(12, 183);
            this.btnCanhBaoTonKho.Name = "btnCanhBaoTonKho";
            this.btnCanhBaoTonKho.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnCanhBaoTonKho.Size = new System.Drawing.Size(185, 45);
            this.btnCanhBaoTonKho.TabIndex = 9;
            this.btnCanhBaoTonKho.Text = "Cảnh Báo Tồn Kho";
            this.btnCanhBaoTonKho.CheckedChanged += new System.EventHandler(this.btnCanhBaoTonKho_CheckedChanged);
            this.btnCanhBaoTonKho.Click += new System.EventHandler(this.btnCanhBaoTonKho_Click);
            // 
            // btnThongTinThanhVien
            // 
            this.btnThongTinThanhVien.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnThongTinThanhVien.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnThongTinThanhVien.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnThongTinThanhVien.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThongTinThanhVien.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThongTinThanhVien.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThongTinThanhVien.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThongTinThanhVien.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThongTinThanhVien.FillColor = System.Drawing.Color.White;
            this.btnThongTinThanhVien.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnThongTinThanhVien.ForeColor = System.Drawing.Color.Black;
            this.btnThongTinThanhVien.Location = new System.Drawing.Point(12, 30);
            this.btnThongTinThanhVien.Name = "btnThongTinThanhVien";
            this.btnThongTinThanhVien.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnThongTinThanhVien.Size = new System.Drawing.Size(185, 45);
            this.btnThongTinThanhVien.TabIndex = 10;
            this.btnThongTinThanhVien.Text = "Thông Tin Thành Viên";
            this.btnThongTinThanhVien.CheckedChanged += new System.EventHandler(this.btnThongTinThanhVien_CheckedChanged);
            // 
            // btnNhapXuat
            // 
            this.btnNhapXuat.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNhapXuat.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNhapXuat.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnNhapXuat.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhapXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNhapXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNhapXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNhapXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNhapXuat.FillColor = System.Drawing.Color.White;
            this.btnNhapXuat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhapXuat.ForeColor = System.Drawing.Color.Black;
            this.btnNhapXuat.Location = new System.Drawing.Point(12, 132);
            this.btnNhapXuat.Name = "btnNhapXuat";
            this.btnNhapXuat.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnNhapXuat.Size = new System.Drawing.Size(185, 45);
            this.btnNhapXuat.TabIndex = 11;
            this.btnNhapXuat.Text = "Nhập/Xuất";
            this.btnNhapXuat.CheckedChanged += new System.EventHandler(this.btnNhapXuat_CheckedChanged);
            // 
            // btnQuanLyTonKho
            // 
            this.btnQuanLyTonKho.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnQuanLyTonKho.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnQuanLyTonKho.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnQuanLyTonKho.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnQuanLyTonKho.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyTonKho.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnQuanLyTonKho.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnQuanLyTonKho.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnQuanLyTonKho.FillColor = System.Drawing.Color.White;
            this.btnQuanLyTonKho.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnQuanLyTonKho.ForeColor = System.Drawing.Color.Black;
            this.btnQuanLyTonKho.Location = new System.Drawing.Point(12, 81);
            this.btnQuanLyTonKho.Name = "btnQuanLyTonKho";
            this.btnQuanLyTonKho.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnQuanLyTonKho.Size = new System.Drawing.Size(185, 45);
            this.btnQuanLyTonKho.TabIndex = 12;
            this.btnQuanLyTonKho.Text = "Quản Lý Tồn Kho";
            this.btnQuanLyTonKho.CheckedChanged += new System.EventHandler(this.btnQuanLyTonKho_CheckedChanged);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.uC_NhapXuat1);
            this.panel2.Controls.Add(this.uC_CanhBaoTonKho1);
            this.panel2.Controls.Add(this.uC_ThongTInThanhVien1);
            this.panel2.Controls.Add(this.uC_QuanLyTonKho1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(200, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1064, 681);
            this.panel2.TabIndex = 1;
            // 
            // uC_CanhBaoTonKho1
            // 
            this.uC_CanhBaoTonKho1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_CanhBaoTonKho1.Location = new System.Drawing.Point(0, 0);
            this.uC_CanhBaoTonKho1.Name = "uC_CanhBaoTonKho1";
            this.uC_CanhBaoTonKho1.Size = new System.Drawing.Size(1064, 681);
            this.uC_CanhBaoTonKho1.TabIndex = 2;
            // 
            // uC_ThongTInThanhVien1
            // 
            this.uC_ThongTInThanhVien1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_ThongTInThanhVien1.Location = new System.Drawing.Point(0, 0);
            this.uC_ThongTInThanhVien1.Name = "uC_ThongTInThanhVien1";
            this.uC_ThongTInThanhVien1.Size = new System.Drawing.Size(1064, 681);
            this.uC_ThongTInThanhVien1.TabIndex = 1;
            // 
            // uC_QuanLyTonKho1
            // 
            this.uC_QuanLyTonKho1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_QuanLyTonKho1.Location = new System.Drawing.Point(0, 0);
            this.uC_QuanLyTonKho1.Name = "uC_QuanLyTonKho1";
            this.uC_QuanLyTonKho1.Size = new System.Drawing.Size(1064, 681);
            this.uC_QuanLyTonKho1.TabIndex = 0;
            // 
            // uC_NhapXuat1
            // 
            this.uC_NhapXuat1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_NhapXuat1.Location = new System.Drawing.Point(0, 0);
            this.uC_NhapXuat1.Name = "uC_NhapXuat1";
            this.uC_NhapXuat1.Size = new System.Drawing.Size(1064, 681);
            this.uC_NhapXuat1.TabIndex = 3;
            // 
            // GiaoDienChinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1264, 681);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "GiaoDienChinh";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.GiaoDienChinh_Load);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnCanhBaoTonKho;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnThongTinThanhVien;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnNhapXuat;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnQuanLyTonKho;
        private System.Windows.Forms.Panel panel2;
        private UC_QuanLyTonKho uC_QuanLyTonKho1;
        
        private UC_CanhBaoTonKho uC_CanhBaoTonKho1;
        private UC_ThongTInThanhVien uC_ThongTInThanhVien1;
        private UC_NhapXuat uC_NhapXuat1;
    }
}

