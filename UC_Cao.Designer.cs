namespace QuanLyTonKho44
{
    partial class UC_Cao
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
            this.dgvCao = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCao)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvCao
            // 
            this.dgvCao.AllowUserToAddRows = false;
            this.dgvCao.AllowUserToDeleteRows = false;
            this.dgvCao.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCao.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCao.Location = new System.Drawing.Point(0, 0);
            this.dgvCao.Name = "dgvCao";
            this.dgvCao.ReadOnly = true;
            this.dgvCao.Size = new System.Drawing.Size(1048, 569);
            this.dgvCao.TabIndex = 0;
            // 
            // UC_Cao
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvCao);
            this.Name = "UC_Cao";
            this.Size = new System.Drawing.Size(1048, 569);
            this.Load += new System.EventHandler(this.UC_Cao_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCao)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvCao;
    }
}
