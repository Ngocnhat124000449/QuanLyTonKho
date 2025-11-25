namespace QuanLyTonKho44
{
    partial class UC_SoLuong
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
            this.btnCao = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.btnThap = new Siticone.Desktop.UI.WinForms.SiticoneButton();
            this.uC_Thap1 = new QuanLyTonKho44.UC_Thap();
            this.uC_Cao1 = new QuanLyTonKho44.UC_Cao();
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
            this.splitContainer1.Panel1.Controls.Add(this.btnThap);
            this.splitContainer1.Panel1.Controls.Add(this.btnCao);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.uC_Thap1);
            this.splitContainer1.Panel2.Controls.Add(this.uC_Cao1);
            this.splitContainer1.Size = new System.Drawing.Size(1123, 637);
            this.splitContainer1.SplitterDistance = 71;
            this.splitContainer1.TabIndex = 0;
            // 
            // btnCao
            // 
            this.btnCao.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnCao.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnCao.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnCao.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCao.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCao.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnCao.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnCao.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnCao.FillColor = System.Drawing.Color.White;
            this.btnCao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnCao.ForeColor = System.Drawing.Color.Black;
            this.btnCao.Location = new System.Drawing.Point(184, 16);
            this.btnCao.Name = "btnCao";
            this.btnCao.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnCao.Size = new System.Drawing.Size(175, 43);
            this.btnCao.TabIndex = 35;
            this.btnCao.Text = "Tồn Kho Cao";
            this.btnCao.CheckedChanged += new System.EventHandler(this.btnCao_CheckedChanged);
            // 
            // btnThap
            // 
            this.btnThap.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.btnThap.ButtonMode = Siticone.Desktop.UI.WinForms.Enums.ButtonMode.RadioButton;
            this.btnThap.CheckedState.CustomBorderColor = System.Drawing.Color.Blue;
            this.btnThap.CustomBorderThickness = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnThap.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnThap.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnThap.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnThap.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnThap.FillColor = System.Drawing.Color.White;
            this.btnThap.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnThap.ForeColor = System.Drawing.Color.Black;
            this.btnThap.Location = new System.Drawing.Point(3, 16);
            this.btnThap.Name = "btnThap";
            this.btnThap.ShadowDecoration.Shadow = new System.Windows.Forms.Padding(3, 3, 10, 3);
            this.btnThap.Size = new System.Drawing.Size(175, 43);
            this.btnThap.TabIndex = 36;
            this.btnThap.Text = "Tồn Kho Thấp";
            this.btnThap.CheckedChanged += new System.EventHandler(this.btnThap_CheckedChanged);
            this.btnThap.Click += new System.EventHandler(this.btnThap_Click);
            // 
            // uC_Thap1
            // 
            this.uC_Thap1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_Thap1.Location = new System.Drawing.Point(0, 0);
            this.uC_Thap1.Name = "uC_Thap1";
            this.uC_Thap1.Size = new System.Drawing.Size(1123, 562);
            this.uC_Thap1.TabIndex = 1;
            // 
            // uC_Cao1
            // 
            this.uC_Cao1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.uC_Cao1.Location = new System.Drawing.Point(0, 0);
            this.uC_Cao1.Name = "uC_Cao1";
            this.uC_Cao1.Size = new System.Drawing.Size(1123, 562);
            this.uC_Cao1.TabIndex = 0;
            // 
            // UC_SoLuong
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitContainer1);
            this.Name = "UC_SoLuong";
            this.Size = new System.Drawing.Size(1123, 637);
            this.Load += new System.EventHandler(this.UC_SoLuong_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnThap;
        private Siticone.Desktop.UI.WinForms.SiticoneButton btnCao;
        private UC_Thap uC_Thap1;
        private UC_Cao uC_Cao1;
    }
}
