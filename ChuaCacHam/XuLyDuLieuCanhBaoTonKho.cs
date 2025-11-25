using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace QuanLyTonKho44.ChuaCacHam
{
    public class XuLyDuLieuCanhBaoTonKho
    {
        public void HienThiTonThap(DataGridView dgvTonThap)
        {
            // Đường dẫn file tồn kho
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileTonKho = Path.Combine(thuMuc, "tonkho.xlsx");
            FileInfo file = new FileInfo(fileTonKho);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // Mở sheet đầu tiên
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                int rowCount = ws.Dimension.Rows;
                int colCount = ws.Dimension.Columns;

                // Tạo DataTable và đọc tiêu đề cột
                DataTable dt = new DataTable();

                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                    if (!string.IsNullOrEmpty(header) && !dt.Columns.Contains(header))
                    {
                        dt.Columns.Add(header);
                    }
                }

                // Xác định vị trí cột Tồn Kho, Ngày Nhập, Ngày Xuất
                int colTonKho = -1, colNgayNhap = -1, colNgayXuat = -1;
                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                    if (header.Equals("Tồn Kho", StringComparison.OrdinalIgnoreCase))
                        colTonKho = col;
                    if (header.Equals("Ngày Nhập", StringComparison.OrdinalIgnoreCase))
                        colNgayNhap = col;
                    if (header.Equals("Ngày Xuất", StringComparison.OrdinalIgnoreCase))
                        colNgayXuat = col;
                }

                if (colTonKho == -1) return;

                // Đọc dữ liệu và lọc tồn kho < 120
                for (int row = 2; row <= rowCount; row++)
                {
                    string tonKhoValue = ws.Cells[row, colTonKho].Value?.ToString() ?? "0";
                    if (int.TryParse(tonKhoValue, out int tonKho) && tonKho < 120)
                    {
                        DataRow dr = dt.NewRow();

                        for (int col = 1; col <= colCount; col++)
                        {
                            string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                            if (!dt.Columns.Contains(header)) continue;

                            var cellValue = ws.Cells[row, col].Value;

                            // Xử lý riêng cột Ngày Nhập / Ngày Xuất
                            if (col == colNgayNhap || col == colNgayXuat)
                            {
                                if (cellValue != null)
                                {
                                    // Trường hợp 1: Excel lưu dạng số serial
                                    if (cellValue is double serialDate)
                                    {
                                        DateTime ngay = DateTime.FromOADate(serialDate);
                                        dr[header] = ngay.ToString("dd/MM/yyyy");
                                    }
                                    // Trường hợp 2: Excel lưu dạng chuỗi và parse với CultureInfo VN
                                    else if (DateTime.TryParse(cellValue.ToString(), new CultureInfo("vi-VN"), DateTimeStyles.None, out DateTime ngay))
                                    {
                                        dr[header] = ngay.ToString("dd/MM/yyyy");
                                    }
                                    else
                                    {
                                        dr[header] = "";
                                    }
                                }
                                else
                                {
                                    dr[header] = "";
                                }
                            }
                            else
                            {
                                dr[header] = cellValue?.ToString() ?? "";
                            }
                        }

                        dt.Rows.Add(dr);
                    }
                }

                // Hiển thị lên DataGridView
                dgvTonThap.DataSource = dt;

                // Tự động co giãn cột
                dgvTonThap.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTonThap.Columns[dgvTonThap.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }



        public void HienThiTonCao(DataGridView dgvTonCao)
        {
            // Đường dẫn file tồn kho
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileTonKho = Path.Combine(thuMuc, "tonkho.xlsx");
            FileInfo file = new FileInfo(fileTonKho);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // Mở sheet đầu tiên
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                int rowCount = ws.Dimension.Rows;
                int colCount = ws.Dimension.Columns;

                // Tạo DataTable và đọc tiêu đề cột
                DataTable dt = new DataTable();

                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                    if (!string.IsNullOrEmpty(header) && !dt.Columns.Contains(header))
                    {
                        dt.Columns.Add(header);
                    }
                }

                // Tìm chỉ số cột "Tồn Kho"
                int colTonKho = -1;
                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                    if (header.Equals("Tồn Kho", StringComparison.OrdinalIgnoreCase))
                    {
                        colTonKho = col;
                        break;
                    }
                }

                // Nếu không tìm thấy cột "Tồn Kho" thì thoát
                if (colTonKho == -1) return;

                // Đọc dữ liệu và lọc tồn kho > 5400
                for (int row = 2; row <= rowCount; row++)
                {
                    string tonKhoValue = ws.Cells[row, colTonKho].Value?.ToString() ?? "0";
                    if (int.TryParse(tonKhoValue, out int tonKho) && tonKho > 5400)
                    {
                        DataRow dr = dt.NewRow();
                        for (int col = 1; col <= colCount; col++)
                        {
                            string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                            if (dt.Columns.Contains(header))
                            {
                                dr[header] = ws.Cells[row, col].Value?.ToString() ?? "";
                            }
                        }
                        dt.Rows.Add(dr);
                    }
                }

                // Hiển thị lên DataGridView
                dgvTonCao.DataSource = dt;

                // Tự động co giãn cột theo nội dung
                dgvTonCao.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                dgvTonCao.Columns[dgvTonCao.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            }
        }
        public DataTable TimHangTonKhoLauNgay(DataTable dtGoc)
        {
            // Tạo một DataTable mới giống cấu trúc gốc
            DataTable dtTonLau = dtGoc.Clone();

            // Thêm cột "Số Ngày Không Giao Dịch"
            if (!dtTonLau.Columns.Contains("Số Ngày Không Giao Dịch"))
            {
                dtTonLau.Columns.Add("Số Ngày Không Giao Dịch", typeof(int));
            }

            DateTime ngayHienTai = DateTime.Now;

            foreach (DataRow row in dtGoc.Rows)
            {
                string maHang = row["Mã Hàng"].ToString().Trim();

                DateTime ngayNhap;
                DateTime ngayXuat;
                bool coNgayNhap = DateTime.TryParse(row["Ngày Nhập"].ToString(), out ngayNhap);
                bool coNgayXuat = DateTime.TryParse(row["Ngày Xuất"].ToString(), out ngayXuat);

                // Tính số ngày không giao dịch
                DateTime mocCuoi = ngayNhap;

                if (coNgayNhap && coNgayXuat)
                {
                    // Nếu ngày xuất - ngày nhập >= 0 => lấy ngày xuất làm mốc cuối
                    if ((ngayXuat - ngayNhap).TotalDays >= 0)
                        mocCuoi = ngayXuat;
                    else
                        mocCuoi = ngayNhap; // Phòng trường hợp ngày xuất < ngày nhập
                }
                else if (coNgayXuat)
                {
                    mocCuoi = ngayXuat;
                }
                else if (coNgayNhap)
                {
                    mocCuoi = ngayNhap;
                }
                else
                {
                    mocCuoi = ngayHienTai; // Nếu không có cả 2, coi như hôm nay
                }

                double soNgayKhongGiaoDich = (ngayHienTai - mocCuoi).TotalDays;

                // Nếu >= 90 ngày thì thêm vào dtTonLau
                if (soNgayKhongGiaoDich >= 90)
                {
                    DataRow newRow = dtTonLau.NewRow();
                    newRow.ItemArray = row.ItemArray; // Copy toàn bộ dữ liệu
                    newRow["Số Ngày Không Giao Dịch"] = (int)soNgayKhongGiaoDich;

                    dtTonLau.Rows.Add(newRow);
                }
            }

            return dtTonLau;

        }

        public void HienThiTonKhoLauNgayKhongGiaoDich(DataGridView dgv, DataTable dt)
        { // 1. Gán DataSource
            DataTable dtTonLau = TimHangTonKhoLauNgay(dt);
            dgv.DataSource = dtTonLau;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

           


            // 2. Đăng ký sự kiện đổi màu cho cột "Số Ngày Không Giao Dịch"
            dgv.CellFormatting += (s, e) =>
            {
                string columnName = dgv.Columns[e.ColumnIndex].Name;

                // Lấy giá trị Số Ngày Không Giao Dịch của cùng hàng
                int soNgay = 0;
                if (dgv.Rows[e.RowIndex].Cells["Số Ngày Không Giao Dịch"].Value != null &&
                    dgv.Rows[e.RowIndex].Cells["Số Ngày Không Giao Dịch"].Value != DBNull.Value)
                {
                    soNgay = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["Số Ngày Không Giao Dịch"].Value);
                }

                // Đổi màu cho cột Số Ngày Không Giao Dịch, Ngày Nhập, Ngày Xuất giống nhau
                if (columnName == "Số Ngày Không Giao Dịch" ||
                    columnName == "Ngày Nhập" ||
                    columnName == "Ngày Xuất")
                {
                    if (soNgay > 365)
                    {
                        e.CellStyle.BackColor = Color.Red;
                        e.CellStyle.ForeColor = Color.White;
                    }
                    else if (soNgay > 180)
                    {
                        e.CellStyle.BackColor = Color.Orange;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                    else
                    {
                        e.CellStyle.BackColor = Color.Yellow;
                        e.CellStyle.ForeColor = Color.Black;
                    }
                }
            };
            // Đăng ký sự kiện RowPrePaint để highlight dòng đang chọn
            
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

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

            dgv.Refresh();



            dgv.Refresh();
        }
        public DataTable DocFileExcel(string filePath)
        {
            DataTable dt = new DataTable();
            using (ExcelPackage package = new ExcelPackage(new FileInfo(filePath)))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                int colCount = ws.Dimension.Columns;
                int rowCount = ws.Dimension.Rows;

                // Tạo cột
                for (int col = 1; col <= colCount; col++)
                {
                    dt.Columns.Add(ws.Cells[1, col].Text);
                }

                // Đọc dữ liệu từ dòng 2 (bỏ tiêu đề)
                for (int row = 2; row <= rowCount; row++)
                {
                    DataRow dataRow = dt.NewRow();
                    for (int col = 1; col <= colCount; col++)
                    {
                        dataRow[col - 1] = ws.Cells[row, col].Text;
                    }
                    dt.Rows.Add(dataRow);
                }
            }
            return dt;
        }

        public void HienThiTonLauNgay(DataGridView dgvTonLauNgay)
        {
            // Đường dẫn file tồn kho
            string thuMuc = @"D:\QuanLyTonKho\";
            string fileTonKho = Path.Combine(thuMuc, "tonkho.xlsx");
            FileInfo file = new FileInfo(fileTonKho);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // Mở sheet đầu tiên
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                int rowCount = ws.Dimension.Rows;
                int colCount = ws.Dimension.Columns;

                // Tạo DataTable và đọc tiêu đề
                DataTable dt = new DataTable();
                for (int col = 1; col <= colCount; col++)
                {
                    string header = ws.Cells[1, col].Value?.ToString().Trim() ?? "";
                    dt.Columns.Add(header);
                }

                // Đọc dữ liệu từ hàng 2 trở đi
                for (int row = 2; row <= rowCount; row++)
                {
                    DataRow dataRow = dt.NewRow();
                    for (int col = 1; col <= colCount; col++)
                    {
                        dataRow[col - 1] = ws.Cells[row, col].Value?.ToString() ?? "";
                    }
                    dt.Rows.Add(dataRow);
                }

                // Tìm hàng tồn lâu ngày (ví dụ 90 ngày không giao dịch)
                DateTime ngayHienTai = DateTime.Now;
                DataTable dtTonLauNgay = dt.Clone(); // Tạo DataTable mới để chứa hàng tồn lâu

                foreach (DataRow row in dt.Rows)
                {
                    DateTime ngayNhap, ngayXuat;
                    DateTime.TryParse(row["Ngày Nhập"]?.ToString(), out ngayNhap);
                    DateTime.TryParse(row["Ngày Xuất"]?.ToString(), out ngayXuat);

                    DateTime mocCuoi;
                    if (ngayXuat != DateTime.MinValue && ngayXuat >= ngayNhap)
                        mocCuoi = ngayXuat;
                    else
                        mocCuoi = ngayNhap;

                    double soNgayKhongGiaoDich = (ngayHienTai - mocCuoi).TotalDays;

                    // Nếu tồn lâu hơn 90 ngày, thêm vào bảng kết quả
                    if (soNgayKhongGiaoDich >= 90)
                    {
                        DataRow newRow = dtTonLauNgay.NewRow();
                        newRow.ItemArray = row.ItemArray; // Copy toàn bộ dữ liệu
                        dtTonLauNgay.Rows.Add(newRow);
                    }
                }

                // Hiển thị dữ liệu lên DataGridView
                dgvTonLauNgay.DataSource = dtTonLauNgay;
                dgvTonLauNgay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }


    }
}
