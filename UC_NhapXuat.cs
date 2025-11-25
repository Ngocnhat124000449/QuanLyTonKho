using OfficeOpenXml;
using QuanLyTonKho44.ChuaCacHam;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace QuanLyTonKho44
{
    public partial class UC_NhapXuat : UserControl
    {
        public UC_NhapXuat()
        {
            InitializeComponent();
        }

        private void txtNhapXuatMaHang_TextChanged(object sender, EventArgs e)
        {

        }

        private void UC_NhapXuat_Load(object sender, EventArgs e)
        {
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.ShowInfor(KhaiBaoFile.DiaChiFile.File.filechinh, dgvNhapXuatShow);
        }

        private void dgvNhapXuatShow_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvNhapXuatShow.Rows[e.RowIndex];

                 
                string maHang = row.Cells[0].Value?.ToString() ?? "";

                txtNhapXuatMaHang.Text = maHang;
            }
        }

        private void btnNhapXuat_TimKiem_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtNhapXuatMaHang.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            XuLyDuLieuCanhBaoTonKho xuly = new XuLyDuLieuCanhBaoTonKho();
            DataTable dt = xuly.DocFileExcel(KhaiBaoFile.DiaChiFile.File.filechinh); 


            DataView dv = new DataView(dt);
            dv.RowFilter = $"[Mã Hàng] LIKE '%{tuKhoa}%'";  


            dgvNhapXuatShow.DataSource = dv.ToTable();

             
            dgvNhapXuatShow.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvNhapXuatShow.RowPrePaint += (s1, e1) =>
            {
                if (dgvNhapXuatShow.Rows[e1.RowIndex].Selected)
                {
                    Rectangle rowBounds = new Rectangle(
                        dgvNhapXuatShow.RowHeadersWidth, e1.RowBounds.Top,
                        dgvNhapXuatShow.Columns.GetColumnsWidth(DataGridViewElementStates.Visible),
                        e1.RowBounds.Height);

                    using (Pen pen = new Pen(Color.Blue, 2))
                    {
                        e1.Graphics.DrawRectangle(pen, rowBounds);
                    }
                }
            };
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            if (dgvNhapXuatShow.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một mặt hàng trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow selectedRow = dgvNhapXuatShow.SelectedRows[0];
            string maHang = selectedRow.Cells[0].Value?.ToString()?.Trim() ?? "";

            if (!int.TryParse(txtNhapXuatSoLuong.Text.Trim(), out int soLuongNhap) || soLuongNhap <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            FileInfo file = new FileInfo(KhaiBaoFile.DiaChiFile.File.filechinh);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                bool timThay = false;
                for (int row = 2; row <= rowCount; row++)
                {
                    string maHangTrongFile = worksheet.Cells[row, 1].Value?.ToString()?.Trim() ?? "";
                    if (maHangTrongFile == maHang)
                    {
                        int tonKho = int.Parse(worksheet.Cells[row, 5].Value?.ToString() ?? "0");

                        tonKho += soLuongNhap;
                        worksheet.Cells[row, 5].Value = tonKho.ToString();

                        
                        worksheet.Cells[row, 10].Value = DateTime.Now; 
                        worksheet.Cells[row, 10].Style.Numberformat.Format = "dd/MM/yyyy"; 


                        timThay = true;
                        break;
                    }
                }

                if (!timThay)
                {
                    MessageBox.Show("Không tìm thấy mã hàng trong file!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

               
                package.Save();
                MessageBox.Show("Nhập hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

               
                XuLyDuLieu showw = new XuLyDuLieu();
                showw.ShowInfor(KhaiBaoFile.DiaChiFile.File.filechinh, dgvNhapXuatShow);

               
                foreach (DataGridViewRow row in dgvNhapXuatShow.Rows)
                {
                    string ma = row.Cells[0].Value?.ToString()?.Trim() ?? "";
                    if (ma == maHang)
                    {
                        row.Selected = true;
                        dgvNhapXuatShow.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
        }



        private void btnXuat_Click(object sender, EventArgs e)
        {
            
            if (dgvNhapXuatShow.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một mặt hàng trong danh sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            
            DataGridViewRow selectedRow = dgvNhapXuatShow.SelectedRows[0];
            string maHang = selectedRow.Cells[0].Value?.ToString()?.Trim() ?? "";

            
            if (!int.TryParse(txtNhapXuatSoLuong.Text.Trim(), out int soLuongXuat) || soLuongXuat <= 0)
            {
                MessageBox.Show("Vui lòng nhập số lượng hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                
                OfficeOpenXml.ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
                FileInfo file = new FileInfo(KhaiBaoFile.DiaChiFile.File.filechinh);

                using (ExcelPackage package = new ExcelPackage(file))
                {
                    ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                    int rowCount = worksheet.Dimension.Rows;

                    bool timThay = false;

                    
                    for (int row = 2; row <= rowCount; row++)
                    {
                        string maHangTrongFile = worksheet.Cells[row, 1].Value?.ToString()?.Trim() ?? "";
                        if (maHangTrongFile == maHang)
                        {
                            
                            string tonKhoString = worksheet.Cells[row, 5].Value?.ToString()?.Trim() ?? "0";
                            if (!int.TryParse(tonKhoString, out int tonKho))
                            {
                                MessageBox.Show($"Số lượng tồn trong file tại dòng {row} không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            
                            if (tonKho < soLuongXuat)
                            {
                                MessageBox.Show("Không đủ hàng để xuất!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                
                            int tonMoi = tonKho - soLuongXuat;

                
                            worksheet.Cells[row, 5].Value = tonMoi.ToString();

                
                            worksheet.Cells[row, 11].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                            timThay = true;
                            break;
                        }
                    }

                    if (!timThay)
                    {
                        MessageBox.Show("Không tìm thấy mã hàng trong file!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                
                    package.Save();
                    MessageBox.Show("Xuất hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                
                XuLyDuLieu showw = new XuLyDuLieu();
                showw.ShowInfor(KhaiBaoFile.DiaChiFile.File.filechinh, dgvNhapXuatShow);

                
                foreach (DataGridViewRow row in dgvNhapXuatShow.Rows)
                {
                    string ma = row.Cells[0].Value?.ToString()?.Trim() ?? "";
                    if (ma == maHang)
                    {
                        row.Selected = true;
                        dgvNhapXuatShow.FirstDisplayedScrollingRowIndex = row.Index;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình xuất: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




    }
}
