using System;

namespace PMBH.Models
{
    public class PhieuNhap
    {
        public int      MaPhieuNhap  { get; set; }
        public string   MaVach       { get; set; }
        public int?     MaNhaCungCap { get; set; }
        public string   TenNhaCungCap { get; set; }
        public string   TenSanPham   { get; set; }
        public int      SoLuong      { get; set; }
        public decimal  GiaNhap      { get; set; }
        public DateTime ThoiGianNhap { get; set; } = DateTime.Now;
        public int      MaNhanVien   { get; set; }
        public string   TenNhanVien  { get; set; }
        public string   GhiChu       { get; set; }

        public decimal TongTien => SoLuong * GiaNhap;
    }
}
