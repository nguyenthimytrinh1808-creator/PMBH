using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PMBH.Models;

namespace PMBH.DAL
{
    public static class SanPhamDAL
    {
        private const string SELECT_ALL = @"
            SELECT sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.DanhMuc,
                   sp.GiaBan, sp.GiaNhap, sp.SoLuongTon, sp.MaNhaCungCap,
                   sp.DonVi, sp.MoTa, sp.NgayCapNhat, ncc.TenNhaCungCap
            FROM SanPham sp
            LEFT JOIN NhaCungCap ncc ON sp.MaNhaCungCap = ncc.MaNhaCungCap";

        public static List<SanPham> LayDanhSach(string timKiem = null)
        {
            string sql = SELECT_ALL;
            SqlParameter[] pars = null;
            if (!string.IsNullOrEmpty(timKiem))
            {
                sql += " WHERE sp.TenSanPham LIKE @Tim OR sp.MaVach LIKE @Tim OR sp.DanhMuc LIKE @Tim";
                pars = new[] { new SqlParameter("@Tim", $"%{timKiem}%") };
            }
            sql += " ORDER BY sp.TenSanPham";
            return MapAll(DatabaseHelper.ExecuteQuery(sql, pars));
        }

        public static SanPham TimTheoMaVach(string maVach)
        {
            string sql = SELECT_ALL + " WHERE sp.MaVach = @MaVach";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@MaVach", maVach));
            return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
        }

        public static SanPham LayTheoMa(int maSanPham)
        {
            string sql = SELECT_ALL + " WHERE sp.MaSanPham = @Ma";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Ma", maSanPham));
            return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
        }

        public static bool KiemTraMaVach(string maVach, int excludeId = 0)
        {
            var result = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM SanPham WHERE MaVach=@MaVach AND MaSanPham<>@ExId",
                new SqlParameter("@MaVach", maVach),
                new SqlParameter("@ExId", excludeId));
            return Convert.ToInt32(result) > 0;
        }

        public static bool Them(SanPham sp)
        {
            string sql = @"INSERT INTO SanPham (MaVach, TenSanPham, DanhMuc, GiaBan, GiaNhap, SoLuongTon, MaNhaCungCap, DonVi, MoTa)
                           VALUES (@MaVach, @TenSanPham, @DanhMuc, @GiaBan, @GiaNhap, @SoLuongTon, @MaNCC, @DonVi, @MoTa)";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaVach",     sp.MaVach),
                new SqlParameter("@TenSanPham", sp.TenSanPham),
                new SqlParameter("@DanhMuc",    (object)sp.DanhMuc ?? "Khác"),
                new SqlParameter("@GiaBan",     sp.GiaBan),
                new SqlParameter("@GiaNhap",    sp.GiaNhap),
                new SqlParameter("@SoLuongTon", sp.SoLuongTon),
                new SqlParameter("@MaNCC",      (object)sp.MaNhaCungCap ?? DBNull.Value),
                new SqlParameter("@DonVi",      (object)sp.DonVi ?? "Cái"),
                new SqlParameter("@MoTa",       (object)sp.MoTa ?? DBNull.Value)) > 0;
        }

        public static bool Sua(SanPham sp)
        {
            string sql = @"UPDATE SanPham SET MaVach=@MaVach, TenSanPham=@TenSanPham, DanhMuc=@DanhMuc,
                           GiaBan=@GiaBan, GiaNhap=@GiaNhap, SoLuongTon=@SoLuongTon,
                           MaNhaCungCap=@MaNCC, DonVi=@DonVi, MoTa=@MoTa, NgayCapNhat=GETDATE()
                           WHERE MaSanPham=@Ma";
            return DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@MaVach",     sp.MaVach),
                new SqlParameter("@TenSanPham", sp.TenSanPham),
                new SqlParameter("@DanhMuc",    (object)sp.DanhMuc ?? "Khác"),
                new SqlParameter("@GiaBan",     sp.GiaBan),
                new SqlParameter("@GiaNhap",    sp.GiaNhap),
                new SqlParameter("@SoLuongTon", sp.SoLuongTon),
                new SqlParameter("@MaNCC",      (object)sp.MaNhaCungCap ?? DBNull.Value),
                new SqlParameter("@DonVi",      (object)sp.DonVi ?? "Cái"),
                new SqlParameter("@MoTa",       (object)sp.MoTa ?? DBNull.Value),
                new SqlParameter("@Ma",         sp.MaSanPham)) > 0;
        }

        public static bool Xoa(int maSanPham)
        {
            // Check if in any invoice
            var usedInHoaDon = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM ChiTietHoaDonBan WHERE MaSanPham=@Ma",
                new SqlParameter("@Ma", maSanPham));
            if (Convert.ToInt32(usedInHoaDon) > 0)
            {
                System.Windows.Forms.MessageBox.Show(
                    "Không thể xoá sản phẩm vì đã có trong hoá đơn bán hàng!\nBạn có thể đặt số lượng tồn kho về 0.",
                    "Không thể xoá", System.Windows.Forms.MessageBoxButtons.OK,
                    System.Windows.Forms.MessageBoxIcon.Warning);
                return false;
            }
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM SanPham WHERE MaSanPham=@Ma",
                new SqlParameter("@Ma", maSanPham)) > 0;
        }

        public static bool CapNhatSoLuong(int maSanPham, int soLuongThay)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE SanPham SET SoLuongTon = SoLuongTon + @SL, NgayCapNhat=GETDATE() WHERE MaSanPham=@Ma",
                new SqlParameter("@SL", soLuongThay),
                new SqlParameter("@Ma", maSanPham)) > 0;
        }

        public static List<SanPham> LayHangSapHet(int nguong = 10)
        {
            string sql = SELECT_ALL + " WHERE sp.SoLuongTon <= @Nguong ORDER BY sp.SoLuongTon";
            return MapAll(DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Nguong", nguong)));
        }

        private static List<SanPham> MapAll(DataTable dt)
        {
            var list = new List<SanPham>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));
            return list;
        }

        private static SanPham MapRow(DataRow row)
        {
            return new SanPham
            {
                MaSanPham    = Convert.ToInt32(row["MaSanPham"]),
                MaVach       = row["MaVach"].ToString(),
                TenSanPham   = row["TenSanPham"].ToString(),
                DanhMuc      = row["DanhMuc"].ToString(),
                GiaBan       = Convert.ToDecimal(row["GiaBan"]),
                GiaNhap      = Convert.ToDecimal(row["GiaNhap"]),
                SoLuongTon   = Convert.ToInt32(row["SoLuongTon"]),
                MaNhaCungCap = row["MaNhaCungCap"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["MaNhaCungCap"]),
                DonVi        = row["DonVi"].ToString(),
                MoTa         = row["MoTa"] == DBNull.Value ? "" : row["MoTa"].ToString(),
                NgayCapNhat  = Convert.ToDateTime(row["NgayCapNhat"])
            };
        }
    }
}
