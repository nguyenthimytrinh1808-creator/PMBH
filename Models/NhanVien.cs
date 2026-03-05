using System;

namespace PMBH.Models
{
    public class NhanVien
    {
        public int    MaNhanVien  { get; set; }
        public string TenDangNhap { get; set; }
        public string MatKhau     { get; set; }
        public string HoTen       { get; set; }
        public string VaiTro      { get; set; }   // "QuanLy" hoặc "NhanVien"
        public string SoDienThoai { get; set; }
        public DateTime NgayTao   { get; set; }
        public bool   TrangThai   { get; set; }

        public bool IsQuanLy => string.Equals(VaiTro?.Trim(), "QuanLy", StringComparison.OrdinalIgnoreCase);

        public override string ToString() => $"{HoTen} ({TenDangNhap})";
    }
}
