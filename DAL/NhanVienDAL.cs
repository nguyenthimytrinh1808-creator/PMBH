using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PMBH.Helpers;
using PMBH.Models;

namespace PMBH.DAL
{
    public static class NhanVienDAL
    {
        public static NhanVien DangNhap(string tenDangNhap, string matKhau)
        {
            string hashedPw = PasswordHelper.HashPassword(matKhau);
            string sql = @"SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, VaiTro, SoDienThoai, NgayTao, TrangThai
                           FROM NhanVien
                           WHERE TenDangNhap = @TenDangNhap AND MatKhau = @MatKhau AND TrangThai = 1";
            var dt = DatabaseHelper.ExecuteQuery(sql,
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@MatKhau", hashedPw));

            if (dt.Rows.Count == 0) return null;
            return MapRow(dt.Rows[0]);
        }

        public static List<NhanVien> LayDanhSach()
        {
            string sql = @"SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, VaiTro, SoDienThoai, NgayTao, TrangThai
                           FROM NhanVien ORDER BY HoTen";
            var dt = DatabaseHelper.ExecuteQuery(sql);
            var list = new List<NhanVien>();
            foreach (DataRow row in dt.Rows)
                list.Add(MapRow(row));
            return list;
        }

        public static NhanVien LayTheoMa(int maNhanVien)
        {
            string sql = @"SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, VaiTro, SoDienThoai, NgayTao, TrangThai
                           FROM NhanVien WHERE MaNhanVien = @Ma";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Ma", maNhanVien));
            return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
        }

        public static NhanVien LayTheoTenDangNhap(string ten)
        {
            string sql = @"SELECT MaNhanVien, TenDangNhap, MatKhau, HoTen, VaiTro, SoDienThoai, NgayTao, TrangThai
                           FROM NhanVien WHERE TenDangNhap = @Ten";
            var dt = DatabaseHelper.ExecuteQuery(sql, new SqlParameter("@Ten", ten));
            return dt.Rows.Count > 0 ? MapRow(dt.Rows[0]) : null;
        }

        public static bool KiemTraTenDangNhap(string tenDangNhap, int excludeId = 0)
        {
            string sql = "SELECT COUNT(*) FROM NhanVien WHERE TenDangNhap = @TenDangNhap AND MaNhanVien <> @ExId";
            var result = DatabaseHelper.ExecuteScalar(sql,
                new SqlParameter("@TenDangNhap", tenDangNhap),
                new SqlParameter("@ExId", excludeId));
            return Convert.ToInt32(result) > 0;
        }

        public static bool ThemTaiKhoan(NhanVien nv)
        {
            string sql = @"INSERT INTO NhanVien (TenDangNhap, MatKhau, HoTen, VaiTro, SoDienThoai)
                           VALUES (@TenDangNhap, @MatKhau, @HoTen, @VaiTro, @SoDienThoai)";
            int rows = DatabaseHelper.ExecuteNonQuery(sql,
                new SqlParameter("@TenDangNhap", nv.TenDangNhap),
                new SqlParameter("@MatKhau", PasswordHelper.HashPassword(nv.MatKhau)),
                new SqlParameter("@HoTen", nv.HoTen),
                new SqlParameter("@VaiTro", nv.VaiTro),
                new SqlParameter("@SoDienThoai", (object)nv.SoDienThoai ?? DBNull.Value));
            return rows > 0;
        }

        public static bool SuaTaiKhoan(NhanVien nv, string matKhauMoi = null)
        {
            string sql;
            SqlParameter[] pars;
            if (!string.IsNullOrEmpty(matKhauMoi))
            {
                sql = @"UPDATE NhanVien SET HoTen=@HoTen, VaiTro=@VaiTro, SoDienThoai=@SDT,
                        MatKhau=@MatKhau, TrangThai=@TrangThai WHERE MaNhanVien=@Ma";
                pars = new[]
                {
                    new SqlParameter("@HoTen", nv.HoTen),
                    new SqlParameter("@VaiTro", nv.VaiTro),
                    new SqlParameter("@SDT",    (object)nv.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@MatKhau",PasswordHelper.HashPassword(matKhauMoi)),
                    new SqlParameter("@TrangThai", nv.TrangThai),
                    new SqlParameter("@Ma",     nv.MaNhanVien)
                };
            }
            else
            {
                sql = @"UPDATE NhanVien SET HoTen=@HoTen, VaiTro=@VaiTro, SoDienThoai=@SDT,
                        TrangThai=@TrangThai WHERE MaNhanVien=@Ma";
                pars = new[]
                {
                    new SqlParameter("@HoTen",   nv.HoTen),
                    new SqlParameter("@VaiTro",  nv.VaiTro),
                    new SqlParameter("@SDT",     (object)nv.SoDienThoai ?? DBNull.Value),
                    new SqlParameter("@TrangThai", nv.TrangThai),
                    new SqlParameter("@Ma",      nv.MaNhanVien)
                };
            }
            return DatabaseHelper.ExecuteNonQuery(sql, pars) > 0;
        }

        public static bool DoiMatKhau(int maNhanVien, string matKhauCu, string matKhauMoi)
        {
            string hashedCu = PasswordHelper.HashPassword(matKhauCu);
            // Verify old password
            var check = DatabaseHelper.ExecuteScalar(
                "SELECT COUNT(*) FROM NhanVien WHERE MaNhanVien=@Ma AND MatKhau=@Pw",
                new SqlParameter("@Ma", maNhanVien),
                new SqlParameter("@Pw", hashedCu));
            if (Convert.ToInt32(check) == 0) return false;

            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE NhanVien SET MatKhau=@MatKhauMoi WHERE MaNhanVien=@Ma",
                new SqlParameter("@MatKhauMoi", PasswordHelper.HashPassword(matKhauMoi)),
                new SqlParameter("@Ma", maNhanVien)) > 0;
        }

        public static bool XoaTaiKhoan(int maNhanVien)
        {
            // Soft delete
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE NhanVien SET TrangThai=0 WHERE MaNhanVien=@Ma",
                new SqlParameter("@Ma", maNhanVien)) > 0;
        }

        private static NhanVien MapRow(DataRow row)
        {
            return new NhanVien
            {
                MaNhanVien  = Convert.ToInt32(row["MaNhanVien"]),
                TenDangNhap = row["TenDangNhap"].ToString(),
                MatKhau     = row["MatKhau"].ToString(),
                HoTen       = row["HoTen"].ToString(),
                VaiTro      = row["VaiTro"].ToString().Trim(),
                SoDienThoai = row["SoDienThoai"] == DBNull.Value ? "" : row["SoDienThoai"].ToString(),
                NgayTao     = Convert.ToDateTime(row["NgayTao"]),
                TrangThai   = Convert.ToBoolean(row["TrangThai"])
            };
        }
    }
}
