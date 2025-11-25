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
    public partial class UC_TonKhoLauNgay : UserControl
    {
        public UC_TonKhoLauNgay()
        {
            InitializeComponent();
        }

        private void UC_TonKhoLauNgay_Load(object sender, EventArgs e)
        {
            XuLyDuLieuCanhBaoTonKho xuly = new XuLyDuLieuCanhBaoTonKho();
            DataTable dulieu = xuly.DocFileExcel(KhaiBaoFile.DiaChiFile.File.filechinh);
            DataTable tonlau = xuly.TimHangTonKhoLauNgay(dulieu);
            xuly.HienThiTonKhoLauNgayKhongGiaoDich(dgvTonLau,tonlau);
        }

        private void dgvTonLau_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvTonLau.Rows[e.RowIndex];

                // Đổ dữ liệu lên đúng 5 TextBox mới
                txtTonLauTenHang.Text = row.Cells["Tên Hàng"].Value?.ToString() ?? "";
                txtTonLauMaHang.Text = row.Cells["Mã Hàng"].Value?.ToString() ?? "";
                txtTonLauTonKho.Text = row.Cells["Tồn Kho"].Value?.ToString() ?? "";
                if (row.Cells["Giá Bán"].Value != null && int.TryParse(row.Cells["Giá Bán"].Value.ToString(), out int giaBan))
                {
                    txtTonLauGiaTien.Text = giaBan.ToString("N0");  // Thêm dấu phân cách
                }
                else
                {
                    txtTonLauGiaTien.Text = "";
                }
                txtTonLauSoNgay.Text = row.Cells["Số Ngày Không Giao Dịch"].Value?.ToString() ?? "";
            }
        }
    }
}
