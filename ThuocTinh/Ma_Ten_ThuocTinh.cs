using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyTonKho44.ThuocTinh
{
    public class Ma_Ten_ThuocTinh
    {
        public struct HangHoa
        {
            public string MaHang { get; set; }
            public string TenHang { get; set; }
            public string ViTri { get; set; }
            public string KhoQuanLy { get; set; }
            public string DonViTinh { get; set; }
            public int TonKho { get; set; }
            public string QuyCachDong { get; set; }
            public long GiaNhap { get; set; }
            public long GiaBan { get; set; }
            public DateTime NgayNhap { get; set; }
            public DateTime NgayXuat { get; set; }

            // Constructor tiện lợi khi khởi tạo mới
            public HangHoa(string maHang, string tenHang, string viTri, string khoQuanLy,
                            string donViTinh, int tonKho, string quyCachDong, long giaNhap, long giaBan, DateTime ngayNhap, DateTime ngayXuat)
            {
                MaHang = maHang;
                TenHang = tenHang;
                ViTri = viTri;
                KhoQuanLy = khoQuanLy;
                DonViTinh = donViTinh;
                TonKho = tonKho;
                QuyCachDong = quyCachDong;
                GiaNhap = giaNhap;
                GiaBan = giaBan;
                NgayNhap = ngayNhap;
                NgayXuat = ngayXuat;
            }
        }

    }
}
