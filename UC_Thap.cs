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
    public partial class UC_Thap : UserControl
    {
        public UC_Thap()
        {
            InitializeComponent();
        }

        private void UC_Thap_Load(object sender, EventArgs e)
        {
            XuLyDuLieuCanhBaoTonKho xuly = new XuLyDuLieuCanhBaoTonKho();
            xuly.HienThiTonThap(dgvThap);
        }
    }
}
