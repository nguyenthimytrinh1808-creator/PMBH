using System;

namespace PMBH.Models
{
    public class SanPham
    {
        public int     MaSanPham    { get; set; }
        public string  MaVach       { get; set; }
        public string  TenSanPham   { get; set; }
        public string  DanhMuc      { get; set; }
        public decimal GiaBan       { get; set; }
        public decimal GiaNhap      { get; set; }
        public int     SoLuongTon   { get; set; }
        public int?    MaNhaCungCap { get; set; }
        public string  DonVi        { get; set; }
        public string  MoTa         { get; set; }
        public DateTime NgayCapNhat { get; set; }

        // Computed
        public decimal LoiNhuan => GiaBan - GiaNhap;
        public bool SapHetHang  => SoLuongTon <= 10;

        public override string ToString() => $"[{MaVach}] {TenSanPham}";
    }
}
