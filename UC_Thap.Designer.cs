namespace QuanLyTonKho44
{
    partial class UC_Thap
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
            this.dgvThap = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvThap)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvThap
            // 
            this.dgvThap.AllowUserToAddRows = false;
            this.dgvThap.AllowUserToDeleteRows = false;
            this.dgvThap.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvThap.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvThap.Location = new System.Drawing.Point(0, 0);
            this.dgvThap.Name = "dgvThap";
            this.dgvThap.ReadOnly = true;
            this.dgvThap.Size = new System.Drawing.Size(1148, 564);
            this.dgvThap.TabIndex = 0;
            // 
            // UC_Thap
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvThap);
            this.Name = "UC_Thap";
            this.Size = new System.Drawing.Size(1148, 564);
            this.Load += new System.EventHandler(this.UC_Thap_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvThap)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvThap;
    }
}
