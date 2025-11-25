namespace QuanLyTonKho44
{
    partial class UC_NhapXuat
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtNhapXuatMaHang = new System.Windows.Forms.TextBox();
            this.btnNhapXuat_TimKiem = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.label2 = new System.Windows.Forms.Label();
            this.txtNhapXuatSoLuong = new System.Windows.Forms.TextBox();
            this.btnNhap = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnXuat = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.dgvNhapXuatShow = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapXuatShow)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(13, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(144, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tìm Kiếm Mã Hàng";
            // 
            // txtNhapXuatMaHang
            // 
            this.txtNhapXuatMaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhapXuatMaHang.Location = new System.Drawing.Point(16, 44);
            this.txtNhapXuatMaHang.Name = "txtNhapXuatMaHang";
            this.txtNhapXuatMaHang.Size = new System.Drawing.Size(318, 22);
            this.txtNhapXuatMaHang.TabIndex = 1;
            this.txtNhapXuatMaHang.TextChanged += new System.EventHandler(this.txtNhapXuatMaHang_TextChanged);
            // 
            // btnNhapXuat_TimKiem
            // 
            this.btnNhapXuat_TimKiem.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNhapXuat_TimKiem.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnNhapXuat_TimKiem.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhapXuat_TimKiem.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNhapXuat_TimKiem.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNhapXuat_TimKiem.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNhapXuat_TimKiem.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNhapXuat_TimKiem.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnNhapXuat_TimKiem.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhapXuat_TimKiem.ForeColor = System.Drawing.Color.Black;
            this.btnNhapXuat_TimKiem.Location = new System.Drawing.Point(157, 3);
            this.btnNhapXuat_TimKiem.Name = "btnNhapXuat_TimKiem";
            this.btnNhapXuat_TimKiem.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnNhapXuat_TimKiem.Size = new System.Drawing.Size(177, 30);
            this.btnNhapXuat_TimKiem.TabIndex = 10;
            this.btnNhapXuat_TimKiem.Text = "Tìm Kiếm";
            this.btnNhapXuat_TimKiem.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNhapXuat_TimKiem.TextOffset = new System.Drawing.Point(15, 0);
            this.btnNhapXuat_TimKiem.Click += new System.EventHandler(this.btnNhapXuat_TimKiem_Click);
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(373, 11);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(351, 30);
            this.label2.TabIndex = 0;
            this.label2.Text = "Số Lượng Nhập/Xuất";
            // 
            // txtNhapXuatSoLuong
            // 
            this.txtNhapXuatSoLuong.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNhapXuatSoLuong.Location = new System.Drawing.Point(373, 44);
            this.txtNhapXuatSoLuong.Name = "txtNhapXuatSoLuong";
            this.txtNhapXuatSoLuong.Size = new System.Drawing.Size(351, 22);
            this.txtNhapXuatSoLuong.TabIndex = 1;
            // 
            // btnNhap
            // 
            this.btnNhap.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnNhap.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnNhap.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNhap.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnNhap.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnNhap.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnNhap.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnNhap.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnNhap.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNhap.ForeColor = System.Drawing.Color.Black;
            this.btnNhap.Location = new System.Drawing.Point(782, 11);
            this.btnNhap.Name = "btnNhap";
            this.btnNhap.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnNhap.Size = new System.Drawing.Size(177, 30);
            this.btnNhap.TabIndex = 10;
            this.btnNhap.Text = "Nhập";
            this.btnNhap.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnNhap.TextOffset = new System.Drawing.Point(15, 0);
            this.btnNhap.Click += new System.EventHandler(this.btnNhap_Click);
            // 
            // btnXuat
            // 
            this.btnXuat.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnXuat.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnXuat.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnXuat.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnXuat.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnXuat.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnXuat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnXuat.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btnXuat.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnXuat.ForeColor = System.Drawing.Color.Black;
            this.btnXuat.Location = new System.Drawing.Point(782, 47);
            this.btnXuat.Name = "btnXuat";
            this.btnXuat.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnXuat.Size = new System.Drawing.Size(177, 30);
            this.btnXuat.TabIndex = 10;
            this.btnXuat.Text = "Xuất";
            this.btnXuat.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnXuat.TextOffset = new System.Drawing.Point(15, 0);
            this.btnXuat.Click += new System.EventHandler(this.btnXuat_Click);
            // 
            // dgvNhapXuatShow
            // 
            this.dgvNhapXuatShow.AllowUserToAddRows = false;
            this.dgvNhapXuatShow.AllowUserToDeleteRows = false;
            this.dgvNhapXuatShow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvNhapXuatShow.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.dgvNhapXuatShow.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNhapXuatShow.Location = new System.Drawing.Point(3, 83);
            this.dgvNhapXuatShow.Name = "dgvNhapXuatShow";
            this.dgvNhapXuatShow.ReadOnly = true;
            this.dgvNhapXuatShow.Size = new System.Drawing.Size(1115, 499);
            this.dgvNhapXuatShow.TabIndex = 11;
            this.dgvNhapXuatShow.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvNhapXuatShow_CellClick);
            // 
            // UC_NhapXuat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvNhapXuatShow);
            this.Controls.Add(this.btnXuat);
            this.Controls.Add(this.btnNhap);
            this.Controls.Add(this.btnNhapXuat_TimKiem);
            this.Controls.Add(this.txtNhapXuatSoLuong);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtNhapXuatMaHang);
            this.Controls.Add(this.label1);
            this.Name = "UC_NhapXuat";
            this.Size = new System.Drawing.Size(1121, 585);
            this.Load += new System.EventHandler(this.UC_NhapXuat_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvNhapXuatShow)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNhapXuatMaHang;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnNhapXuat_TimKiem;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtNhapXuatSoLuong;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnNhap;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnXuat;
        private System.Windows.Forms.DataGridView dgvNhapXuatShow;
    }
}
