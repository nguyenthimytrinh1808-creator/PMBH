using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PMBH.Models;

namespace PMBH.DAL
{
    public static class HoaDonBanDAL
    {
        public static int LuuHoaDon(HoaDonBan hd)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    using (var tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // Insert hoá đơn
                            var cmdHD = new SqlCommand(@"
                                INSERT INTO HoaDonBan (MaNhanVien, MaKhachHang, TongTien, TienKhachDua, TienThua, PhuongThucThanhToan, GhiChu)
                                VALUES (@MaNV, @MaKH, @TongTien, @TienDua, @TienThua, @PTTT, @GhiChu);
                                SELECT SCOPE_IDENTITY();", conn, tran);
                            cmdHD.Parameters.AddWithValue("@MaNV",    hd.MaNhanVien);
                            cmdHD.Parameters.AddWithValue("@MaKH",    (object)hd.MaKhachHang ?? DBNull.Value);
                            cmdHD.Parameters.AddWithValue("@TongTien", hd.TongTien);
                            cmdHD.Parameters.AddWithValue("@TienDua",  hd.TienKhachDua);
                            cmdHD.Parameters.AddWithValue("@TienThua", hd.TienThua);
                            cmdHD.Parameters.AddWithValue("@PTTT",    hd.PhuongThucThanhToan);
                            cmdHD.Parameters.AddWithValue("@GhiChu",  (object)hd.GhiChu ?? DBNull.Value);
                            int maHD = Convert.ToInt32(cmdHD.ExecuteScalar());

                            // Insert chi tiết + trừ tồn kho
                            foreach (var ct in hd.ChiTiet)
                            {
                                var cmdCT = new SqlCommand(@"
                                    INSERT INTO ChiTietHoaDonBan (MaHoaDon, MaSanPham, TenSanPham, SoLuong, GiaBan)
                                    VALUES (@MaHD, @MaSP, @TenSP, @SL, @GiaBan);
                                    UPDATE SanPham SET SoLuongTon = SoLuongTon - @SL, NgayCapNhat=GETDATE()
                                    WHERE MaSanPham = @MaSP;", conn, tran);
                                cmdCT.Parameters.AddWithValue("@MaHD",  maHD);
                                cmdCT.Parameters.AddWithValue("@MaSP",  ct.MaSanPham);
                                cmdCT.Parameters.AddWithValue("@TenSP", ct.TenSanPham);
                                cmdCT.Parameters.AddWithValue("@SL",    ct.SoLuong);
                                cmdCT.Parameters.AddWithValue("@GiaBan",ct.GiaBan);
                                cmdCT.ExecuteNonQuery();
                            }

                            tran.Commit();
                            return maHD;
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Lỗi lưu hoá đơn:\n{ex.Message}", "Lỗi",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return -1;
            }
        }

        public static List<HoaDonBan> LayDanhSach(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT hd.MaHoaDon, hd.ThoiGianBan, hd.MaNhanVien, nv.HoTen AS TenNhanVien,
                       hd.MaKhachHang, kh.TenKhachHang, hd.TongTien, hd.TienKhachDua,
                       hd.TienThua, hd.PhuongThucThanhToan, hd.GhiChu, hd.TrangThai
                FROM HoaDonBan hd
                JOIN NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                LEFT JOIN KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                WHERE hd.ThoiGianBan >= @TuNgay AND hd.ThoiGianBan < DATEADD(DAY,1,@DenNgay)
                ORDER BY hd.ThoiGianBan DESC";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
            var list = new List<HoaDonBan>();
            foreach (DataRow r in dt.Rows) list.Add(MapRow(r));
            return list;
        }

        public static List<ChiTietHoaDonBan> LayChiTiet(int maHoaDon)
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM ChiTietHoaDonBan WHERE MaHoaDon=@Ma",
                new SqlParameter("@Ma", maHoaDon));
            var list = new List<ChiTietHoaDonBan>();
            foreach (DataRow r in dt.Rows)
                list.Add(new ChiTietHoaDonBan
                {
                    MaChiTiet  = Convert.ToInt32(r["MaChiTiet"]),
                    MaHoaDon   = Convert.ToInt32(r["MaHoaDon"]),
                    MaSanPham  = Convert.ToInt32(r["MaSanPham"]),
                    TenSanPham = r["TenSanPham"].ToString(),
                    SoLuong    = Convert.ToInt32(r["SoLuong"]),
                    GiaBan     = Convert.ToDecimal(r["GiaBan"])
                });
            return list;
        }

        private static HoaDonBan MapRow(DataRow r) => new HoaDonBan
        {
            MaHoaDon            = Convert.ToInt32(r["MaHoaDon"]),
            ThoiGianBan         = Convert.ToDateTime(r["ThoiGianBan"]),
            MaNhanVien          = Convert.ToInt32(r["MaNhanVien"]),
            TenNhanVien         = r["TenNhanVien"].ToString(),
            MaKhachHang         = r["MaKhachHang"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaKhachHang"]),
            TenKhachHang        = r["TenKhachHang"] == DBNull.Value ? "" : r["TenKhachHang"].ToString(),
            TongTien            = Convert.ToDecimal(r["TongTien"]),
            TienKhachDua        = Convert.ToDecimal(r["TienKhachDua"]),
            TienThua            = Convert.ToDecimal(r["TienThua"]),
            PhuongThucThanhToan = r["PhuongThucThanhToan"].ToString(),
            GhiChu              = r["GhiChu"] == DBNull.Value ? "" : r["GhiChu"].ToString(),
            TrangThai           = r["TrangThai"].ToString()
        };
    }
}
