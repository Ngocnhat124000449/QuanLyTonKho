namespace QuanLyTonKho44
{
    partial class UC_CanhBaoTonKho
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnTonLauNgay = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnCanhBao = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.uC_TonKhoLauNgay1 = new QuanLyTonKho44.UC_TonKhoLauNgay();
            this.uC_QuanLyTonKho1 = new QuanLyTonKho44.UC_QuanLyTonKho();
            this.uC_SoLuong1 = new QuanLyTonKho44.UC_SoLuong();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btnTonLauNgay);
            this.splitContainer1.Panel1.Controls.Add(this.btnCanhBao);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.uC_TonKhoLauNgay1);
            this.splitContainer1.Panel2.Controls.Add(this.uC_QuanLyTonKho1);
            this.splitContainer1.Panel2.Controls.Add(this.uC_SoLuong1);
            this.splitContainer1.Size = new System.Drawing.Size(1064, 681);
            this.splitContainer1.SplitterDistance = 44;
            this.splitContainer1.TabIndex = 0;
            // 
            // btnTonLauNgay
            // 
            this.btnTonLauNgay.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnTonLauNgay.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnTonLauNgay.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnTonLauNgay.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnTonLauNgay.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnTonLauNgay.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnTonLauNgay.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnTonLauNgay.FillColor = System.Drawing.Color.White;
            this.btnTonLauNgay.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTonLauNgay.ForeColor = System.Drawing.Color.Black;
            this.btnTonLauNgay.Location = new System.Drawing.Point(168, 3);
            this.btnTonLauNgay.Name = "btnTonLauNgay";
            this.btnTonLauNgay.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnTonLauNgay.Size = new System.Drawing.Size(182, 38);
            this.btnTonLauNgay.TabIndex = 10;
            this.btnTonLauNgay.Text = "Tồn Kho Lâu Ngày";
            this.btnTonLauNgay.CheckedChanged += new System.EventHandler(this.btnTonLauNgay_CheckedChanged);
            // 
            // btnCanhBao
            // 
            this.btnCanhBao.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnCanhBao.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnCanhBao.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCanhBao.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCanhBao.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCanhBao.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCanhBao.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCanhBao.FillColor = System.Drawing.Color.White;
            this.btnCanhBao.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCanhBao.ForeColor = System.Drawing.Color.Black;
            this.btnCanhBao.Location = new System.Drawing.Point(3, 3);
            this.btnCanhBao.Name = "btnCanhBao";
            this.btnCanhBao.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnCanhBao.Size = new System.Drawing.Size(159, 38);
            this.btnCanhBao.TabIndex = 10;
            this.btnCanhBao.Text = "Cảnh Báo Tồn Kho";
            this.btnCanhBao.CheckedChanged += new System.EventHandler(this.btnCanhBao_CheckedChanged);
            // 
            // uC_TonKhoLauNgay1
            // 
            this.uC_TonKhoLauNgay1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_TonKhoLauNgay1.Location = new System.Drawing.Point(0, 0);
            this.uC_TonKhoLauNgay1.Name = "uC_TonKhoLauNgay1";
            this.uC_TonKhoLauNgay1.Size = new System.Drawing.Size(1064, 633);
            this.uC_TonKhoLauNgay1.TabIndex = 2;
            // 
            // uC_QuanLyTonKho1
            // 
            this.uC_QuanLyTonKho1.Location = new System.Drawing.Point(0, 0);
            this.uC_QuanLyTonKho1.Name = "uC_QuanLyTonKho1";
            this.uC_QuanLyTonKho1.Size = new System.Drawing.Size(1064, 681);
            this.uC_QuanLyTonKho1.TabIndex = 1;
            // 
            // uC_SoLuong1
            // 
            this.uC_SoLuong1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_SoLuong1.Location = new System.Drawing.Point(0, 0);
            this.uC_SoLuong1.Name = "uC_SoLuong1";
            this.uC_SoLuong1.Size = new System.Drawing.Size(1064, 633);
            this.uC_SoLuong1.TabIndex = 0;
            // 
            // UC_CanhBaoTonKho
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "UC_CanhBaoTonKho";
            this.Size = new System.Drawing.Size(1064, 681);
            this.Load += new System.EventHandler(this.UC_CanhBaoTonKho_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.SplitContainer splitContainer1;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnTonLauNgay;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnCanhBao;
        private UC_SoLuong uC_SoLuong1;
        private UC_QuanLyTonKho uC_QuanLyTonKho1;
        private UC_TonKhoLauNgay uC_TonKhoLauNgay1;
    }
}
