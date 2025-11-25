using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTonKho44
{
    public partial class UC_SoLuong : UserControl
    {
        public UC_SoLuong()
        {
            InitializeComponent();
        }

        private void btnThap_CheckedChanged(object sender, EventArgs e)
        {
            if(btnThap.Checked ) uC_Thap1.BringToFront();
        }

        private void btnCao_CheckedChanged(object sender, EventArgs e)
        {
            if(btnCao.Checked) uC_Cao1.BringToFront();
        }

        private void UC_SoLuong_Load(object sender, EventArgs e)
        {
            btnThap.Checked = true;
        }

        private void btnThap_Click(object sender, EventArgs e)
        {
            uC_Thap1.BringToFront();
        }
    }
}
