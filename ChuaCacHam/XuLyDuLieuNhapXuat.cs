using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTonKho44.ChuaCacHam
{
    public class XuLyDuLieuNhapXuat
    {
        public void GhiDeFileExcel(DataTable dt, string filePath)
        {
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet;

                // Nếu chưa có sheet thì tạo mới
                if (package.Workbook.Worksheets.Count == 0)
                    worksheet = package.Workbook.Worksheets.Add("Sheet1");
                else
                    worksheet = package.Workbook.Worksheets[0];

                worksheet.Cells.Clear(); // Xóa toàn bộ nội dung cũ

                // Ghi tiêu đề cột
                for (int col = 0; col < dt.Columns.Count; col++)
                {
                    worksheet.Cells[1, col + 1].Value = dt.Columns[col].ColumnName;
                }

                // Ghi từng dòng dữ liệu
                for (int row = 0; row < dt.Rows.Count; row++)
                {
                    for (int col = 0; col < dt.Columns.Count; col++)
                    {
                        worksheet.Cells[row + 2, col + 1].Value = dt.Rows[row][col];
                    }
                }

                // Tự động điều chỉnh độ rộng cột
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                package.Save();
            }
        }

    }
}
