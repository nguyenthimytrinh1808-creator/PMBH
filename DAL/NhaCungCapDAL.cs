using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PMBH.Models;

namespace PMBH.DAL
{
    public static class NhaCungCapDAL
    {
        public static List<NhaCungCap> LayDanhSach()
        {
            var dt = DatabaseHelper.ExecuteQuery(
                "SELECT * FROM NhaCungCap ORDER BY TenNhaCungCap");
            var list = new List<NhaCungCap>();
            foreach (DataRow r in dt.Rows)
                list.Add(MapRow(r));
            return list;
        }

        public static bool Them(NhaCungCap ncc)
        {
            return DatabaseHelper.ExecuteNonQuery(
                @"INSERT INTO NhaCungCap(TenNhaCungCap,SoDienThoai,DiaChi,Email,GhiChu)
                  VALUES(@Ten,@SDT,@DC,@Email,@GC)",
                new SqlParameter("@Ten",   ncc.TenNhaCungCap),
                new SqlParameter("@SDT",   (object)ncc.SoDienThoai ?? DBNull.Value),
                new SqlParameter("@DC",    (object)ncc.DiaChi      ?? DBNull.Value),
                new SqlParameter("@Email", (object)ncc.Email        ?? DBNull.Value),
                new SqlParameter("@GC",    (object)ncc.GhiChu       ?? DBNull.Value)) > 0;
        }

        public static bool Sua(NhaCungCap ncc)
        {
            return DatabaseHelper.ExecuteNonQuery(
                @"UPDATE NhaCungCap SET TenNhaCungCap=@Ten,SoDienThoai=@SDT,
                  DiaChi=@DC,Email=@Email,GhiChu=@GC WHERE MaNhaCungCap=@Ma",
                new SqlParameter("@Ten",   ncc.TenNhaCungCap),
                new SqlParameter("@SDT",   (object)ncc.SoDienThoai ?? DBNull.Value),
                new SqlParameter("@DC",    (object)ncc.DiaChi      ?? DBNull.Value),
                new SqlParameter("@Email", (object)ncc.Email        ?? DBNull.Value),
                new SqlParameter("@GC",    (object)ncc.GhiChu       ?? DBNull.Value),
                new SqlParameter("@Ma",    ncc.MaNhaCungCap)) > 0;
        }

        public static bool Xoa(int ma)
        {
            var used = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM SanPham WHERE MaNhaCungCap=@Ma",
                new SqlParameter("@Ma", ma));
            if (Convert.ToInt32(used) > 0)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Không thể xoá vì nhà cung cấp này đang có sản phẩm liên kết!",
                    "Thông báo", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM NhaCungCap WHERE MaNhaCungCap=@Ma",
                new SqlParameter("@Ma", ma)) > 0;
        }

        private static NhaCungCap MapRow(DataRow r) => new NhaCungCap
        {
            MaNhaCungCap  = Convert.ToInt32(r["MaNhaCungCap"]),
            TenNhaCungCap = r["TenNhaCungCap"].ToString(),
            SoDienThoai   = r["SoDienThoai"] == DBNull.Value ? "" : r["SoDienThoai"].ToString(),
            DiaChi        = r["DiaChi"]       == DBNull.Value ? "" : r["DiaChi"].ToString(),
            Email         = r["Email"]         == DBNull.Value ? "" : r["Email"].ToString(),
            GhiChu        = r["GhiChu"]        == DBNull.Value ? "" : r["GhiChu"].ToString()
        };
    }
}
