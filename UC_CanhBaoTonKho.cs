using QuanLyTonKho44.ChuaCacHam;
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
    public partial class UC_CanhBaoTonKho : UserControl
    {
        public UC_CanhBaoTonKho()
        {
            InitializeComponent();
        }

       

        private void UC_CanhBaoTonKho_Load(object sender, EventArgs e)
        {
            btnCanhBao.Checked = true;
        }

        private void btnCanhBao_CheckedChanged(object sender, EventArgs e)
        {
            if (btnCanhBao.Checked) uC_SoLuong1.BringToFront();
        }
        private void btnTonLauNgay_CheckedChanged(object sender, EventArgs e)
        {
            if (btnTonLauNgay.Checked) uC_TonKhoLauNgay1.BringToFront();
        }
        private void uC_CanhBaoSoLuong1_Load(object sender, EventArgs e)
        {
        }

        
    }
}
