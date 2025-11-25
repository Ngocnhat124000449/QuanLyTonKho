using OfficeOpenXml;
using QuanLyTonKho44.KhaiBaoFile;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyTonKho44.ChuaCacHam
{
    public class XuLyDuLieu
    {
        public void SapXep(string filePath)
        {
            // Cấp phép sử dụng EPPlus
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;

                // Sắp xếp trực tiếp theo Mã Hàng (cột 1)
                for (int i = 2; i <= rowCount - 1; i++)
                {
                    for (int j = i + 1; j <= rowCount; j++)
                    {
                        string maHangI = worksheet.Cells[i, 1].Text;
                        string maHangJ = worksheet.Cells[j, 1].Text;

                        if (string.Compare(maHangI, maHangJ, System.StringComparison.OrdinalIgnoreCase) > 0)
                        {
                            // Hoán đổi toàn bộ dòng i và j
                            for (int k = 1; k <= colCount; k++)
                            {
                                var temp = worksheet.Cells[i, k].Value;
                                worksheet.Cells[i, k].Value = worksheet.Cells[j, k].Value;
                                worksheet.Cells[j, k].Value = temp;
                            }
                        }
                    }
                }

                // Lưu lại file Excel đã sắp xếp
                package.Save();
            }
        }
        public void ShowInfor(string filePath, DataGridView dgv, string maHangCanChon = "")
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;
                int colCount = worksheet.Dimension.Columns;

                DataTable dt = new DataTable();

                for (int col = 1; col <= colCount; col++)
                {
                    string header = worksheet.Cells[1, col].Text.Trim();
                    dt.Columns.Add(header);
                }

                for (int row = 2; row <= rowCount; row++)
                {
                    DataRow dataRow = dt.NewRow();
                    for (int col = 1; col <= colCount; col++)
                    {
                        object cellValue = worksheet.Cells[row, col].Value;
                        if (col == 10 || col == 11)
                        {
                            if (cellValue != null)
                            {
                                if (cellValue is double d)
                                {
                                    DateTime date = DateTime.FromOADate(d);
                                    dataRow[col - 1] = date.ToString("dd/MM/yyyy");
                                }
                                else if (DateTime.TryParse(cellValue.ToString(), out DateTime date))
                                {
                                    dataRow[col - 1] = date.ToString("dd/MM/yyyy");
                                }
                                else
                                {
                                    dataRow[col - 1] = cellValue.ToString();
                                }
                            }
                            else
                            {
                                dataRow[col - 1] = "";
                            }
                        }
                        else
                        {
                            dataRow[col - 1] = cellValue?.ToString() ?? "";
                        }
                    }
                    dt.Rows.Add(dataRow);
                }

                dgv.DataSource = dt;
                dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                // Fill cột cho đẹp
                dgv.Columns[dgv.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;


                dgv.AutoResizeColumns();

                // Vẽ viền xanh cho hàng chọn
                dgv.RowPrePaint += (s, e) =>
                {
                    if (dgv.Rows[e.RowIndex].Selected)
                    {
                        Rectangle rowBounds = new Rectangle(
                            dgv.RowHeadersWidth, e.RowBounds.Top,
                            dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible),
                            e.RowBounds.Height);

                        using (Pen pen = new Pen(Color.Blue, 2))
                        {
                            e.Graphics.DrawRectangle(pen, rowBounds);
                        }
                    }
                };

                // Nếu có mã hàng cần cuộn đến
                if (!string.IsNullOrWhiteSpace(maHangCanChon))
                {
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.Cells[0].Value?.ToString()?.Trim() == maHangCanChon)
                        {
                            row.Selected = true;
                            dgv.FirstDisplayedScrollingRowIndex = row.Index;
                            break;
                        }
                    }
                }
            }

        }
        public void XoaTheoMaHang(string maHang)
        {
            FileInfo file = new FileInfo(DiaChiFile.File.filechinh);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                // Duyệt từ dòng 2 (bỏ qua dòng tiêu đề)
                for (int row = 2; row <= rowCount; row++)
                {
                    string maHangTrongExcel = worksheet.Cells[row, 1].Text;
                    if (maHangTrongExcel == maHang)
                    {
                        // Xóa dòng (đẩy các dòng bên dưới lên)
                        worksheet.DeleteRow(row);
                        break;
                    }
                }

                // Lưu file Excel
                package.Save();
            }
        }

        public List<string> Choice(DataGridView dgv)
        {
            List<string> maHangs = new List<string>();

            foreach (DataGridViewRow row in dgv.SelectedRows)
            {
                string maHang = row.Cells[0].Value?.ToString();
                if (!string.IsNullOrEmpty(maHang))
                {
                    maHangs.Add(maHang);
                }
            }

            return maHangs;
        }
        public void KiemTraVaTaoFilebackup()
        {
            string thuMuc = @"D:\QuanLyTonKho";
            string fileChinh = DiaChiFile.File.filechinh;
            string fileBackup = Path.Combine(thuMuc, "BackupXoa.xlsx");

            // Nếu file backup đã tồn tại ➜ không cần tạo mới
            if (File.Exists(fileBackup))
                return;

            // Tạo file backup: copy tiêu đề từ file chính
            FileInfo file = new FileInfo(fileChinh);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet wsChinh = package.Workbook.Worksheets[0];

                // Tạo file backup
                FileInfo backupFile = new FileInfo(fileBackup);
                using (ExcelPackage backupPackage = new ExcelPackage(backupFile))
                {
                    ExcelWorksheet wsBackup = backupPackage.Workbook.Worksheets.Add("Backup");

                    int colCount = wsChinh.Dimension.Columns;

                    // Copy tiêu đề (hàng 1) sang file backup
                    for (int col = 1; col <= colCount; col++)
                    {
                        wsBackup.Cells[1, col].Value = wsChinh.Cells[1, col].Value;
                    }

                    backupPackage.Save();
                }
            }
        }
        public void Backup(string maHang)
        {
            // Đường dẫn file chính và file backup
            string fileChinh = DiaChiFile.File.filechinh;
            string fileBackup = @"D:\QuanLyTonKho\BackupXoa.xlsx";

            FileInfo file = new FileInfo(fileChinh);
            FileInfo fileB = new FileInfo(fileBackup);

            using (ExcelPackage packageChinh = new ExcelPackage(file))
            using (ExcelPackage packageBackup = new ExcelPackage(fileB))
            {
                ExcelWorksheet wsChinh = packageChinh.Workbook.Worksheets[0];
                ExcelWorksheet wsBackup = packageBackup.Workbook.Worksheets[0];

                int rowCountChinh = wsChinh.Dimension.Rows;
                int colCount = wsChinh.Dimension.Columns;
                int rowCountBackup = wsBackup.Dimension?.Rows ?? 1; // nếu backup rỗng, bắt đầu từ 1 (tiêu đề)

                // Tìm dòng có maHang trong file chính
                for (int row = 2; row <= rowCountChinh; row++)
                {
                    string maHangTrongExcel = wsChinh.Cells[row, 1].Text;
                    if (maHangTrongExcel == maHang)
                    {
                        // Copy toàn bộ dữ liệu dòng đó sang file backup (dòng mới)
                        for (int col = 1; col <= colCount; col++)
                        {
                            wsBackup.Cells[rowCountBackup + 1, col].Value = wsChinh.Cells[row, col].Value;
                        }
                        break; // Chỉ copy 1 dòng đầu tiên khớp mã hàng
                    }
                }

                packageBackup.Save();
            }
        }
        public void Delete(string maHang)
        {
            string fileChinh = DiaChiFile.File.filechinh;

            FileInfo file = new FileInfo(fileChinh);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                // Tìm dòng có maHang trong file chính
                for (int row = 2; row <= rowCount; row++)
                {
                    string maHangTrongExcel = worksheet.Cells[row, 1].Text;
                    if (maHangTrongExcel == maHang)
                    {
                        // Xoá dòng (dòng dưới sẽ tự đẩy lên)
                        worksheet.DeleteRow(row);
                        break; // Chỉ xoá 1 dòng đầu tiên khớp mã hàng
                    }
                }

                package.Save();
            }
        }
        public void KiemTraVaTaoFileFilter()
        {
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileChinh = DiaChiFile.File.filechinh;
            string fileFilter = Path.Combine(thuMuc, "filter.xlsx");

            // Luôn sao chép toàn bộ dữ liệu từ file chính sang file filter (ghi đè)
            FileInfo file = new FileInfo(fileChinh);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet wsChinh = package.Workbook.Worksheets[0]; // sheet 1 (dữ liệu gốc)

                // Tạo hoặc mở file filter
                FileInfo filterFile = new FileInfo(fileFilter);
                using (ExcelPackage filterPackage = new ExcelPackage(filterFile))
                {
                    // Nếu chưa có sheet -> Add mới
                    ExcelWorksheet wsFilter;
                    if (filterPackage.Workbook.Worksheets.Count == 0)
                    {
                        wsFilter = filterPackage.Workbook.Worksheets.Add("Filter");
                    }
                    else
                    {
                        wsFilter = filterPackage.Workbook.Worksheets[0]; // Sử dụng luôn sheet 1
                        wsFilter.Cells.Clear(); // Xóa dữ liệu cũ trước khi copy
                    }

                    // Copy toàn bộ dữ liệu từ file chính sang file filter (bắt đầu từ hàng 1)
                    int colCount = wsChinh.Dimension.Columns;
                    int rowCount = wsChinh.Dimension.Rows;
                    for (int row = 1; row <= rowCount; row++)
                    {
                        for (int col = 1; col <= colCount; col++)
                        {
                            wsFilter.Cells[row, col].Value = wsChinh.Cells[row, col].Value;
                        }
                    }

                    // Lưu file filter (nếu file filter chưa có thì sẽ tự tạo)
                    filterPackage.Save();
                }
            }
        }

        public void TimKiemFilter(string tuKhoa, string tenCot)
        {
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileFilter = Path.Combine(thuMuc, "filter.xlsx");
            FileInfo filterFile = new FileInfo(fileFilter);

            using (ExcelPackage package = new ExcelPackage(filterFile))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets["Filter"];
                int rowCount = ws.Dimension.Rows;
                int colCount = ws.Dimension.Columns;

                // Xác định cột cần lọc
                int colIndex = -1;
                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString() ?? "";
                    if (header.Equals(tenCot, StringComparison.OrdinalIgnoreCase))
                    {
                        colIndex = col;
                        break;
                    }
                }

                // Nếu không tìm thấy cột thì dừng
                if (colIndex == -1) return;

                // Loại bỏ các dòng không khớp (bắt đầu từ hàng 2 – loại bỏ dòng không khớp từ dưới lên)
                for (int row = rowCount; row >= 2; row--)
                {
                    string cellValue = ws.Cells[row, colIndex].Value?.ToString() ?? "";
                    if (!cellValue.ToLower().Contains(tuKhoa.ToLower()))
                    {
                        ws.DeleteRow(row);
                    }
                }

                package.Save();
            }
        }
        public bool KiemTraTonTaiMaHang(string maHang)
        {
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileChinh = DiaChiFile.File.filechinh;
            string filePath = Path.Combine(thuMuc, fileChinh);

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0]; // Sheet 1
                int rowCount = ws.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // Bỏ hàng đầu là tiêu đề
                {
                    string ma = ws.Cells[row, 1].Value?.ToString() ?? "";
                    if (ma.Equals(maHang, StringComparison.OrdinalIgnoreCase))
                    {
                        return true; // Tồn tại
                    }
                }
            }

            return false; // Không tồn tại
        }
        public void ThemHangHoaMoi(string maHang, string tenHang, string khoQuanLy, string viTri, string tonKho, string donVi, string quyCach, string giaNhap, string giaBan)
        {
            // Kiểm tra mã hàng đã tồn tại chưa
           

            string thuMuc = @"D:\QuanLyTonKho\";
            string fileChinh = DiaChiFile.File.filechinh;
            string filePath = Path.Combine(thuMuc, fileChinh);

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0]; // Sheet 1
                int rowCount = ws.Dimension.Rows;

                // Ghi dữ liệu vào dòng mới (rowCount + 1)
                ws.Cells[rowCount + 1, 1].Value = maHang;
                ws.Cells[rowCount + 1, 2].Value = tenHang;
                ws.Cells[rowCount + 1, 3].Value = khoQuanLy;
                ws.Cells[rowCount + 1, 4].Value = viTri;
                ws.Cells[rowCount + 1, 5].Value = tonKho;
                ws.Cells[rowCount + 1, 6].Value = donVi;
                ws.Cells[rowCount + 1, 7].Value = quyCach;
                ws.Cells[rowCount + 1, 8].Value = giaNhap;
                ws.Cells[rowCount + 1, 9].Value = giaBan;

                package.Save();
            }

            MessageBox.Show("Đã thêm hàng hóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        public void TimKiemFilterBangNhau(string tuKhoa, string tenCot)
        {
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileFilter = Path.Combine(thuMuc, "filter.xlsx");
            FileInfo filterFile = new FileInfo(fileFilter);

            using (ExcelPackage package = new ExcelPackage(filterFile))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets["Filter"];

                int rowCount = ws.Dimension.Rows;
                int colCount = ws.Dimension.Columns;

                // Xác định vị trí cột tìm kiếm
                int colIndex = -1;
                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString() ?? "";
                    if (header.Equals(tenCot, StringComparison.OrdinalIgnoreCase))
                    {
                        colIndex = col;
                        break;
                    }
                }

                if (colIndex == -1) return; // Không tìm thấy cột cần lọc

                // Duyệt và xóa các dòng không khớp (từ dưới lên)
                for (int row = rowCount; row >= 2; row--)
                {
                    string cellValue = ws.Cells[row, colIndex].Value?.ToString() ?? "";
                    if (!cellValue.Equals(tuKhoa, StringComparison.OrdinalIgnoreCase))
                    {
                        ws.DeleteRow(row);
                    }
                }

                package.Save();
            }
        }


    }
}
