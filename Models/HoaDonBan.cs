using System;
using System.Collections.Generic;

namespace PMBH.Models
{
    public class HoaDonBan
    {
        public int      MaHoaDon              { get; set; }
        public DateTime ThoiGianBan           { get; set; } = DateTime.Now;
        public int      MaNhanVien            { get; set; }
        public string   TenNhanVien           { get; set; }
        public int?     MaKhachHang           { get; set; }
        public string   TenKhachHang          { get; set; }
        public decimal  TongTien              { get; set; }
        public decimal  TienKhachDua          { get; set; }
        public decimal  TienThua              { get; set; }
        public string   PhuongThucThanhToan   { get; set; } = "Tiền mặt";
        public string   GhiChu               { get; set; }
        public string   TrangThai             { get; set; } = "HoanThanh";

        public List<ChiTietHoaDonBan> ChiTiet { get; set; } = new List<ChiTietHoaDonBan>();
    }

    public class ChiTietHoaDonBan
    {
        public int     MaChiTiet  { get; set; }
        public int     MaHoaDon   { get; set; }
        public int     MaSanPham  { get; set; }
        public string  TenSanPham { get; set; }
        public int     SoLuong    { get; set; }
        public decimal GiaBan     { get; set; }
        public decimal ThanhTien  => SoLuong * GiaBan;
    }
}
