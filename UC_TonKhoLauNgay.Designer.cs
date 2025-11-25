namespace QuanLyTonKho44
{
    partial class UC_TonKhoLauNgay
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
            this.dgvTonLau = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.txtTonLauTenHang = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTonLauMaHang = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtTonLauTonKho = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTonLauGiaTien = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTonLauSoNgay = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonLau)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvTonLau
            // 
            this.dgvTonLau.AllowUserToAddRows = false;
            this.dgvTonLau.AllowUserToDeleteRows = false;
            this.dgvTonLau.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTonLau.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTonLau.Location = new System.Drawing.Point(0, 55);
            this.dgvTonLau.Name = "dgvTonLau";
            this.dgvTonLau.ReadOnly = true;
            this.dgvTonLau.Size = new System.Drawing.Size(1083, 553);
            this.dgvTonLau.TabIndex = 0;
            this.dgvTonLau.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTonLau_CellClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(15, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(83, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "Tên Hàng :";
            // 
            // txtTonLauTenHang
            // 
            this.txtTonLauTenHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTonLauTenHang.Location = new System.Drawing.Point(93, 17);
            this.txtTonLauTenHang.Name = "txtTonLauTenHang";
            this.txtTonLauTenHang.Size = new System.Drawing.Size(165, 22);
            this.txtTonLauTenHang.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(277, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mã Hàng :";
            // 
            // txtTonLauMaHang
            // 
            this.txtTonLauMaHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTonLauMaHang.Location = new System.Drawing.Point(355, 17);
            this.txtTonLauMaHang.Name = "txtTonLauMaHang";
            this.txtTonLauMaHang.Size = new System.Drawing.Size(165, 22);
            this.txtTonLauMaHang.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(533, 20);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 16);
            this.label3.TabIndex = 1;
            this.label3.Text = "Tồn Kho :";
            // 
            // txtTonLauTonKho
            // 
            this.txtTonLauTonKho.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTonLauTonKho.Location = new System.Drawing.Point(611, 17);
            this.txtTonLauTonKho.Name = "txtTonLauTonKho";
            this.txtTonLauTonKho.Size = new System.Drawing.Size(72, 22);
            this.txtTonLauTonKho.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(706, 20);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "Giá Tiền :";
            // 
            // txtTonLauGiaTien
            // 
            this.txtTonLauGiaTien.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTonLauGiaTien.Location = new System.Drawing.Point(784, 17);
            this.txtTonLauGiaTien.Name = "txtTonLauGiaTien";
            this.txtTonLauGiaTien.Size = new System.Drawing.Size(78, 22);
            this.txtTonLauGiaTien.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(880, 20);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(52, 16);
            this.label5.TabIndex = 1;
            this.label5.Text = "Ngày :";
            // 
            // txtTonLauSoNgay
            // 
            this.txtTonLauSoNgay.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTonLauSoNgay.Location = new System.Drawing.Point(958, 17);
            this.txtTonLauSoNgay.Name = "txtTonLauSoNgay";
            this.txtTonLauSoNgay.Size = new System.Drawing.Size(78, 22);
            this.txtTonLauSoNgay.TabIndex = 2;
            // 
            // UC_TonKhoLauNgay
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.txtTonLauSoNgay);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtTonLauGiaTien);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtTonLauTonKho);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTonLauMaHang);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtTonLauTenHang);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dgvTonLau);
            this.Name = "UC_TonKhoLauNgay";
            this.Size = new System.Drawing.Size(1083, 608);
            this.Load += new System.EventHandler(this.UC_TonKhoLauNgay_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTonLau)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTonLau;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtTonLauTenHang;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTonLauMaHang;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTonLauTonKho;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTonLauGiaTien;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTonLauSoNgay;
    }
}
