using System;

namespace PMBH.Models
{
    public class KhachHang
    {
        public int    MaKhachHang  { get; set; }
        public string TenKhachHang { get; set; }
        public string SDT          { get; set; }
        public string DiaChi       { get; set; }
        public int    DiemTichLuy  { get; set; }
        public DateTime NgayDangKy { get; set; }

        public override string ToString() => $"{TenKhachHang} - {SDT}";
    }
}
