using OfficeOpenXml;
using QuanLyTonKho44.ChuaCacHam;
using QuanLyTonKho44.KhaiBaoFile;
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
    public partial class UC_QuanLyTonKho : UserControl
    {
        public UC_QuanLyTonKho()
        {
            InitializeComponent();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            string maHang = txtMaHang.Text.Trim();
            string viTri = txtViTri.Text.Trim();
            string khoQuanLy = txtKhoQuanLy.Text.Trim();
            string quyCach = txtQuyCach.Text.Trim();

            if (string.IsNullOrWhiteSpace(maHang))
            {
                MessageBox.Show("Vui lòng nhập mã hàng cần sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra nếu quy cách đóng không rỗng thì phải là số nguyên dương
            if (!string.IsNullOrWhiteSpace(quyCach))
            {
                if (!int.TryParse(quyCach, out int quyCachDong) || quyCachDong <= 0)
                {
                    MessageBox.Show("Quy cách đóng phải là số nguyên dương!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            string thuMuc = @"D:\QuanLyTonKho\";
            string fileChinh = Path.Combine(thuMuc, "TonKho.xlsx");
            FileInfo file = new FileInfo(fileChinh);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet ws = package.Workbook.Worksheets[0];
                int rowCount = ws.Dimension.Rows;

                int rowEdit = -1;
                for (int row = 2; row <= rowCount; row++)
                {
                    string ma = ws.Cells[row, 1].Value?.ToString() ?? "";
                    if (ma.Equals(maHang, StringComparison.OrdinalIgnoreCase))
                    {
                        rowEdit = row;
                        break;
                    }
                }

                if (rowEdit == -1)
                {
                    MessageBox.Show("Không tìm thấy mã hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Chỉ sửa nếu textbox không rỗng
                if (!string.IsNullOrWhiteSpace(viTri))
                {
                    ws.Cells[rowEdit, 3].Value = viTri;
                }

                if (!string.IsNullOrWhiteSpace(khoQuanLy))
                {
                    ws.Cells[rowEdit, 4].Value = khoQuanLy;
                }

                if (!string.IsNullOrWhiteSpace(quyCach))
                {
                    // Ép cột này là text dù nhập là số nguyên
                    ws.Cells[rowEdit, 7].Style.Numberformat.Format = "@";
                    ws.Cells[rowEdit, 7].Value = quyCach; // Lưu dưới dạng text
                }

                // Lưu file Excel
                package.Save();
            }

            // Load lại DataGridView
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.ShowInfor(DiaChiFile.File.filechinh, dgvHangHoa);

            // Chọn đúng hàng vừa sửa và cuộn tới
            foreach (DataGridViewRow row in dgvHangHoa.Rows)
            {
                string ma = row.Cells[0].Value?.ToString() ?? "";
                if (ma.Equals(maHang, StringComparison.OrdinalIgnoreCase))
                {
                    row.Selected = true;
                    dgvHangHoa.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }

            MessageBox.Show("Sửa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }


        private void UC_QuanLyTonKho_Load(object sender, EventArgs e)
        {
            XuLyDuLieu show = new XuLyDuLieu();
            show.ShowInfor(DiaChiFile.File.filechinh, dgvHangHoa);
            dgvHangHoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHangHoa.MultiSelect = false; // Cho phép chọn nhiều dòng
            dgvHangHoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.KiemTraVaTaoFileFilter();
        }

        private void dgvHangHoa_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var selectedRows = dgvHangHoa.SelectedRows;

            // Kiểm tra xem có ít nhất 1 dòng đang được chọn không
            if (selectedRows.Count > 0)
            {
                // Lấy dòng cuối cùng trong danh sách chọn
                var lastSelectedRow = selectedRows[selectedRows.Count - 1];

                // Chỉ đổ dữ liệu lên nếu đây là lần đầu tiên click dòng đó (không phải click lại)
                if (lastSelectedRow.Index != e.RowIndex)
                    return; // Không đổ dữ liệu nếu click lại

                // Đổ dữ liệu lên txt
                txtMaHang.Text = lastSelectedRow.Cells[0].Value?.ToString();
                txtTenHang.Text = lastSelectedRow.Cells[1].Value?.ToString();
                txtViTri.Text = lastSelectedRow.Cells[2].Value?.ToString();
                txtKhoQuanLy.Text = lastSelectedRow.Cells[3].Value?.ToString();
                txtDonVi.Text = lastSelectedRow.Cells[5].Value?.ToString();
                txtTonKho.Text = lastSelectedRow.Cells[4].Value?.ToString();
                txtQuyCach.Text = lastSelectedRow.Cells[6].Value?.ToString();

                if (long.TryParse(lastSelectedRow.Cells[7].Value?.ToString(), out long giaNhap))
                    txtGiaNhap.Text = giaNhap.ToString("N0");
                if (long.TryParse(lastSelectedRow.Cells[8].Value?.ToString(), out long giaBan))
                    txtGiaBan.Text = giaBan.ToString("N0");

                // Ngay sau dòng: txtQuyCach.Text = lastSelectedRow.Cells[8].Value?.ToString() ?? "";
                txtNgayNhap.Text = lastSelectedRow.Cells[9].Value?.ToString() ?? "";
                txtNgayXuat.Text = lastSelectedRow.Cells[10].Value?.ToString() ?? "";

            }
        }


        private void btnDelete_Click(object sender, EventArgs e)
        {
            XuLyDuLieu xuly = new XuLyDuLieu();

            // Gọi hàm kiểm tra và tạo file Backup trước
            xuly.KiemTraVaTaoFilebackup();

            // Lấy danh sách mã hàng đã chọn (danh sách string)
            List<string> danhSachMaHang = xuly.Choice(dgvHangHoa);

            if (danhSachMaHang.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn ít nhất 1 hàng để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa các hàng đã chọn không?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                foreach (string maHang in danhSachMaHang)
                {
                    // 1️⃣ Backup trước
                    xuly.Backup(maHang);

                    // 2️⃣ Xoá trong file chính
                    xuly.Delete(maHang);
                }

                // 3️⃣ Load lại dữ liệu lên dgv
                xuly.ShowInfor(DiaChiFile.File.filechinh, dgvHangHoa);

                MessageBox.Show("Đã xóa thành công và lưu dữ liệu backup!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnUndo_Click(object sender, EventArgs e)
        {

            XuLyDuLieu xuly = new XuLyDuLieu();

            string fileChinh = DiaChiFile.File.filechinh;
            string fileBackup = @"D:\QuanLyTonKho\BackupXoa.xlsx";

            // 🟩 Kiểm tra nếu file backup không tồn tại ➜ Không làm gì
            if (!File.Exists(fileBackup))
                return;

            FileInfo fileC = new FileInfo(fileChinh);
            FileInfo fileB = new FileInfo(fileBackup);

            // 🟩 Kiểm tra nếu file backup không có dữ liệu ➜ Không làm gì
            using (ExcelPackage packageBackup = new ExcelPackage(fileB))
            {
                ExcelWorksheet wsBackup = packageBackup.Workbook.Worksheets[0];
                if (wsBackup.Dimension == null || wsBackup.Dimension.Rows <= 1)
                    return;
            }

            // 🟩 Hoàn tác ngầm
            string maHangHoanTac = "";

            using (ExcelPackage packageChinh = new ExcelPackage(fileC))
            using (ExcelPackage packageBackup = new ExcelPackage(fileB))
            {
                ExcelWorksheet wsChinh = packageChinh.Workbook.Worksheets[0];
                ExcelWorksheet wsBackup = packageBackup.Workbook.Worksheets[0];

                int rowCountBackup = wsBackup.Dimension.Rows;
                int colCount = wsBackup.Dimension.Columns;
                int rowBackup = rowCountBackup;
                int rowChinh = wsChinh.Dimension.Rows + 1;

                // Lưu lại mã hàng vừa hoàn tác (cột 1)
                maHangHoanTac = wsBackup.Cells[rowBackup, 1].Text;

                // Ghi dòng hoàn tác vào file chính
                for (int col = 1; col <= colCount; col++)
                {
                    wsChinh.Cells[rowChinh, col].Value = wsBackup.Cells[rowBackup, col].Value;
                }

                // Xóa dòng hoàn tác trong file backup
                wsBackup.DeleteRow(rowBackup);

                // Lưu file
                packageChinh.Save();
                packageBackup.Save();
            }

            // 🟩 Sắp xếp file chính (A - Z)
            xuly.SapXep(fileChinh);

            // 🟩 Load lại dữ liệu lên dgv
            xuly.ShowInfor(fileChinh, dgvHangHoa);

            // 🟩 Tìm và đánh dấu dòng vừa hoàn tác
            foreach (DataGridViewRow row in dgvHangHoa.Rows)
            {
                if (row.Cells[0].Value != null && row.Cells[0].Value.ToString() == maHangHoanTac)
                {
                    row.Selected = true;
                    dgvHangHoa.FirstDisplayedScrollingRowIndex = row.Index;
                    break;
                }
            }
        }

        private void btnSearching_MaHang_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtMaHang.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Gọi hàm tìm kiếm trong file filter (lọc trên file filter thôi)
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.TimKiemFilter(tuKhoa, "Mã Hàng");

            // 3️⃣ Hiển thị dữ liệu đã lọc lên DataGridView
            xuly.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_Tenhang_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTenHang.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Gọi hàm tìm kiếm trong file filter (lọc trên file filter thôi)
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.TimKiemFilter(tuKhoa, "Tên Hàng");

            // 3️⃣ Hiển thị dữ liệu đã lọc lên DataGridView
            xuly.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_Kho_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtKhoQuanLy.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Gọi hàm tìm kiếm trong file filter (lọc trên file filter thôi)
            XuLyDuLieu xuLy = new XuLyDuLieu();
            xuLy.TimKiemFilter(tuKhoa, "Kho Quản Lý");

            // 3) Hiển thị dữ liệu đã lọc lên DataGridView
            xuLy.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_ViTri_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtViTri.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Gọi hàm tìm kiếm trong file filter (lọc trên file filter thôi)
            XuLyDuLieu xuLy = new XuLyDuLieu();
            xuLy.TimKiemFilter(tuKhoa, "Vị Trí");

            // 3) Hiển thị dữ liệu đã lọc lên DataGridView
            xuLy.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_TonKho_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtTonKho.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.TimKiemFilterBangNhau(tuKhoa, "Tồn Kho");

            // Hiển thị dữ liệu đã lọc lên DataGridView
            xuly.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_DonVi_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtDonVi.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2) Gọi hàm tìm kiếm trong file filter (lọc trên file filter thôi)
            XuLyDuLieu xuLy = new XuLyDuLieu();
            xuLy.TimKiemFilter(tuKhoa, "Đơn Vị");

            // 3) Hiển thị dữ liệu đã lọc lên DataGridView
            xuLy.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_QuyCach_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtQuyCach.Text.Trim();
            if (string.IsNullOrEmpty(tuKhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Gọi hàm tìm kiếm trong file filter (lọc trên file filter thôi)
            XuLyDuLieu xuLy = new XuLyDuLieu();
            xuLy.TimKiemFilter(tuKhoa, "Quy Cách Đóng");

            // 3️⃣ Hiển thị dữ liệu đã lọc lên DataGridView
            xuLy.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_GiaNhap_Click(object sender, EventArgs e)
        {
            string tukhoa = txtGiaNhap.Text.Trim().Replace(",", "").Replace(".", "");

            if (string.IsNullOrEmpty(tukhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Gọi hàm tìm kiếm trong file filter (lọc trên file filter)
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.TimKiemFilter(tukhoa, "Giá Nhập");

            // 3️⃣ Hiển thị dữ liệu đã lọc lên DataGridView
            xuly.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnSearching_GiaBan_Click(object sender, EventArgs e)
        {
            string tukhoa = txtGiaBan.Text.Trim().Replace(",", "").Replace(".", "");

            if (string.IsNullOrEmpty(tukhoa))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2️⃣ Gọi hàm tìm kiếm trong file filter (lọc trên file filter)
            XuLyDuLieu xuly = new XuLyDuLieu();
            xuly.TimKiemFilter(tukhoa, "Giá Bán");

            // 3️⃣ Hiển thị dữ liệu đã lọc lên DataGridView
            xuly.ShowInfor(DiaChiFile.File.FileFilter, dgvHangHoa);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            XuLyDuLieu xuly = new XuLyDuLieu();

            // 1️⃣ Load lại dữ liệu từ file chính lên DataGridView
            xuly.ShowInfor(DiaChiFile.File.filechinh, dgvHangHoa);
            txtMaHang.Text = "";
            txtTenHang.Text = "";
            txtKhoQuanLy.Text = "";
            txtViTri.Text = "";
            txtTonKho.Text = "";
            txtDonVi.Text = "";
            txtQuyCach.Text = "";
            txtGiaNhap.Text = "";
            txtGiaBan.Text = "";
            txtNgayNhap.Text = "";
            txtNgayXuat.Text = "";
            // 2️⃣ Sao chép toàn bộ dữ liệu từ file chính sang file filter (lọc)
            xuly.KiemTraVaTaoFileFilter();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ các TextBox
            string maHang = txtMaHang.Text.Trim();
            string tenHang = txtTenHang.Text.Trim();
            string khoQL = txtKhoQuanLy.Text.Trim();
            string viTri = txtViTri.Text.Trim();
            string tonKho = txtTonKho.Text.Trim();
            string donVi = txtDonVi.Text.Trim();
            string quyCach = txtQuyCach.Text.Trim();
            string giaNhap = txtGiaNhap.Text.Trim().Replace(",", "").Replace(".", ""); // Bỏ phân cách ngàn
            string giaBan = txtGiaBan.Text.Trim().Replace(",", "").Replace(".", "");

            // Kiểm tra dữ liệu nhập đầy đủ chưa
            if (string.IsNullOrEmpty(maHang) || string.IsNullOrEmpty(tenHang) ||
                string.IsNullOrEmpty(khoQL) || string.IsNullOrEmpty(viTri) ||
                string.IsNullOrEmpty(tonKho) || string.IsNullOrEmpty(donVi) ||
                string.IsNullOrEmpty(quyCach) || string.IsNullOrEmpty(giaNhap) || string.IsNullOrEmpty(giaBan))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mã hàng đã tồn tại chưa
            XuLyDuLieu xuly = new XuLyDuLieu();
            if (xuly.KiemTraTonTaiMaHang(maHang))
            {
                MessageBox.Show("Mã hàng đã tồn tại, vui lòng nhập mã khác!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Thêm hàng mới vào file chính
            xuly.ThemHangHoaMoi(maHang, tenHang, khoQL, viTri, tonKho, donVi, quyCach, giaNhap, giaBan);

            // Load lại DataGridView
            xuly.ShowInfor(DiaChiFile.File.filechinh, dgvHangHoa);

            MessageBox.Show("Thêm hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
    }
}
