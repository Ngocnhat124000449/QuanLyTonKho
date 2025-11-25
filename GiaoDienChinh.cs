using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyTonKho44.ChuaCacHam;
using QuanLyTonKho44.KhaiBaoFile;

namespace QuanLyTonKho44
{
    public partial class GiaoDienChinh : Form
    {
        public GiaoDienChinh()
        {
            InitializeComponent();
            btnQuanLyTonKho.Checked = true;
        }

       

        private void btnThongTinThanhVien_CheckedChanged(object sender, EventArgs e)
        {
            if(btnThongTinThanhVien.Checked) uC_ThongTInThanhVien1.BringToFront();
        }

        private void btnQuanLyTonKho_CheckedChanged(object sender, EventArgs e)
        {
            if (btnQuanLyTonKho.Checked) uC_QuanLyTonKho1.BringToFront();
        }

        private void btnNhapXuat_CheckedChanged(object sender, EventArgs e)
        {
            if (btnNhapXuat.Checked) uC_NhapXuat1.BringToFront();
        }

        private void btnCanhBaoTonKho_CheckedChanged(object sender, EventArgs e)
        {
            if (btnCanhBaoTonKho.Checked) uC_CanhBaoTonKho1.BringToFront();
        }

        private void GiaoDienChinh_Load(object sender, EventArgs e)
        {
            XuLyDuLieu tudongsapxep = new XuLyDuLieu();
            tudongsapxep.SapXep(DiaChiFile.File.filechinh);
        }

        private void btnCanhBaoTonKho_Click(object sender, EventArgs e)
        {
           
        }
    }
}
