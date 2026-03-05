using System;
using System.Data;
using System.Data.SqlClient;

namespace PMBH.DAL
{
    public static class BaoCaoDAL
    {
        /// <summary>Doanh thu theo ngày trong khoảng thời gian</summary>
        public static DataTable DoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT CAST(ThoiGianBan AS DATE) AS Ngay,
                       COUNT(*) AS SoHoaDon,
                       SUM(TongTien) AS TongDoanhThu,
                       AVG(TongTien) AS TrungBinhHoaDon
                FROM HoaDonBan
                WHERE ThoiGianBan >= @TuNgay AND ThoiGianBan < DATEADD(DAY,1,@DenNgay)
                  AND TrangThai = N'HoanThanh'
                GROUP BY CAST(ThoiGianBan AS DATE)
                ORDER BY Ngay";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
        }

        /// <summary>Tổng doanh thu trong khoảng thời gian</summary>
        public static decimal TongDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT ISNULL(SUM(TongTien),0)
                FROM HoaDonBan
                WHERE ThoiGianBan >= @TuNgay AND ThoiGianBan < DATEADD(DAY,1,@DenNgay)
                  AND TrangThai = N'HoanThanh'";
            var result = DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
            return Convert.ToDecimal(result);
        }

        /// <summary>Tổng số hoá đơn</summary>
        public static int TongHoaDon(DateTime tuNgay, DateTime denNgay)
        {
            var result = DatabaseHelper.ExecuteScalar(
                @"SELECT COUNT(*) FROM HoaDonBan
                  WHERE ThoiGianBan >= @TuNgay AND ThoiGianBan < DATEADD(DAY,1,@DenNgay)
                    AND TrangThai = N'HoanThanh'",
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
            return Convert.ToInt32(result);
        }

        /// <summary>Báo cáo tồn kho toàn bộ sản phẩm</summary>
        public static DataTable TonKho()
        {
            return DatabaseHelper.ExecuteQuery(@"
                SELECT sp.MaVach, sp.TenSanPham, sp.DanhMuc, sp.DonVi,
                       sp.GiaBan, sp.GiaNhap, sp.SoLuongTon,
                       sp.GiaBan * sp.SoLuongTon AS GiaTriTon,
                       ncc.TenNhaCungCap
                FROM SanPham sp
                LEFT JOIN NhaCungCap ncc ON sp.MaNhaCungCap = ncc.MaNhaCungCap
                ORDER BY sp.SoLuongTon ASC");
        }

        /// <summary>Top sản phẩm bán chạy</summary>
        public static DataTable SanPhamBanChay(DateTime tuNgay, DateTime denNgay, int top = 10)
        {
            string sql = $@"
                SELECT TOP {top}
                    ct.MaSanPham, ct.TenSanPham,
                    SUM(ct.SoLuong) AS TongSoLuong,
                    SUM(ct.ThanhTien) AS TongDoanhThu,
                    COUNT(DISTINCT ct.MaHoaDon) AS SoHoaDon
                FROM ChiTietHoaDonBan ct
                JOIN HoaDonBan hd ON ct.MaHoaDon = hd.MaHoaDon
                WHERE hd.ThoiGianBan >= @TuNgay AND hd.ThoiGianBan < DATEADD(DAY,1,@DenNgay)
                  AND hd.TrangThai = N'HoanThanh'
                GROUP BY ct.MaSanPham, ct.TenSanPham
                ORDER BY TongSoLuong DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
        }

        /// <summary>Doanh thu theo tháng trong năm</summary>
        public static DataTable DoanhThuTheoThang(int nam)
        {
            string sql = @"
                SELECT MONTH(ThoiGianBan) AS Thang,
                       COUNT(*) AS SoHoaDon,
                       SUM(TongTien) AS TongDoanhThu
                FROM HoaDonBan
                WHERE YEAR(ThoiGianBan) = @Nam AND TrangThai = N'HoanThanh'
                GROUP BY MONTH(ThoiGianBan)
                ORDER BY Thang";
            return DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Nam", nam));
        }

        /// <summary>Doanh thu theo nhân viên</summary>
        public static DataTable DoanhThuTheoNhanVien(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT nv.HoTen, COUNT(*) AS SoHoaDon, SUM(hd.TongTien) AS TongDoanhThu
                FROM HoaDonBan hd
                JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                WHERE hd.ThoiGianBan >= @TuNgay AND hd.ThoiGianBan < DATEADD(DAY,1,@DenNgay)
                  AND hd.TrangThai = N'HoanThanh'
                GROUP BY nv.HoTen
                ORDER BY TongDoanhThu DESC";
            return DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
        }
    }
}
