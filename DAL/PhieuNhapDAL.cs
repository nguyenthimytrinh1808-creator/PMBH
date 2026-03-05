using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PMBH.Models;

namespace PMBH.DAL
{
    public static class PhieuNhapDAL
    {
        public static bool LuuPhieuNhap(PhieuNhap pn)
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
                            // Lưu phiếu nhập
                            var cmd = new SqlCommand(@"
                                INSERT INTO PhieuNhap (MaVach, MaNhaCungCap, TenSanPham, SoLuong, GiaNhap, MaNhanVien, GhiChu)
                                VALUES (@MaVach, @MaNCC, @TenSP, @SoLuong, @GiaNhap, @MaNV, @GhiChu);", conn, tran);
                            cmd.Parameters.AddWithValue("@MaVach",  pn.MaVach);
                            cmd.Parameters.AddWithValue("@MaNCC",   (object)pn.MaNhaCungCap ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TenSP",   pn.TenSanPham);
                            cmd.Parameters.AddWithValue("@SoLuong", pn.SoLuong);
                            cmd.Parameters.AddWithValue("@GiaNhap", pn.GiaNhap);
                            cmd.Parameters.AddWithValue("@MaNV",    pn.MaNhanVien);
                            cmd.Parameters.AddWithValue("@GhiChu",  (object)pn.GhiChu ?? DBNull.Value);
                            cmd.ExecuteNonQuery();

                            // Cập nhật tồn kho (hoặc thêm mới nếu chưa có)
                            var cmdSP = new SqlCommand(@"
                                IF EXISTS (SELECT 1 FROM SanPham WHERE MaVach = @MaVach)
                                BEGIN
                                    UPDATE SanPham SET SoLuongTon = SoLuongTon + @SoLuong,
                                           GiaNhap = @GiaNhap, NgayCapNhat = GETDATE()
                                    WHERE MaVach = @MaVach
                                END
                                ELSE
                                BEGIN
                                    INSERT INTO SanPham (MaVach, TenSanPham, GiaBan, GiaNhap, SoLuongTon, MaNhaCungCap)
                                    VALUES (@MaVach, @TenSP, @GiaNhap, @GiaNhap, @SoLuong, @MaNCC)
                                END", conn, tran);
                            cmdSP.Parameters.AddWithValue("@MaVach",  pn.MaVach);
                            cmdSP.Parameters.AddWithValue("@SoLuong", pn.SoLuong);
                            cmdSP.Parameters.AddWithValue("@GiaNhap", pn.GiaNhap);
                            cmdSP.Parameters.AddWithValue("@TenSP",   pn.TenSanPham);
                            cmdSP.Parameters.AddWithValue("@MaNCC",   (object)pn.MaNhaCungCap ?? DBNull.Value);
                            cmdSP.ExecuteNonQuery();

                            tran.Commit();
                            return true;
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
                System.Windows.Forms.MessageBox.Show($"Lỗi lưu phiếu nhập:\n{ex.Message}", "Lỗi",
                    System.Windows.Forms.MessageBoxButtons.OK, System.Windows.Forms.MessageBoxIcon.Error);
                return false;
            }
        }

        public static List<PhieuNhap> LayDanhSach(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"
                SELECT pn.*, nv.HoTen AS TenNhanVien, ncc.TenNhaCungCap
                FROM PhieuNhap pn
                JOIN NhanVien nv ON pn.MaNhanVien = nv.MaNhanVien
                LEFT JOIN NhaCungCap ncc ON pn.MaNhaCungCap = ncc.MaNhaCungCap
                WHERE pn.ThoiGianNhap >= @TuNgay AND pn.ThoiGianNhap < DATEADD(DAY,1,@DenNgay)
                ORDER BY pn.ThoiGianNhap DESC";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@TuNgay",  tuNgay.Date),
                new SqlParameter("@DenNgay", denNgay.Date));
            var list = new List<PhieuNhap>();
            foreach (DataRow r in dt.Rows)
                list.Add(new PhieuNhap
                {
                    MaPhieuNhap  = Convert.ToInt32(r["MaPhieuNhap"]),
                    MaVach        = r["MaVach"].ToString(),
                    MaNhaCungCap  = r["MaNhaCungCap"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaNhaCungCap"]),
                    TenNhaCungCap = r["TenNhaCungCap"] == DBNull.Value ? "" : r["TenNhaCungCap"].ToString(),
                    TenSanPham    = r["TenSanPham"].ToString(),
                    SoLuong       = Convert.ToInt32(r["SoLuong"]),
                    GiaNhap       = Convert.ToDecimal(r["GiaNhap"]),
                    ThoiGianNhap  = Convert.ToDateTime(r["ThoiGianNhap"]),
                    MaNhanVien    = Convert.ToInt32(r["MaNhanVien"]),
                    TenNhanVien   = r["TenNhanVien"].ToString(),
                    GhiChu        = r["GhiChu"] == DBNull.Value ? "" : r["GhiChu"].ToString()
                });
            return list;
        }
    }
}
