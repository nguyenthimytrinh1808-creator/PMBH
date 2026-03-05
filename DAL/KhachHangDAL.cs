using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using PMBH.Models;

namespace PMBH.DAL
{
    public static class KhachHangDAL
    {
        public static List<KhachHang> LayDanhSach(string timKiem = null)
        {
            string sql = "SELECT * FROM KhachHang";
            SqlParameter[] pars = null;
            if (!string.IsNullOrEmpty(timKiem))
            {
                sql += " WHERE TenKhachHang LIKE @Tim OR SDT LIKE @Tim";
                pars = new[] { new SqlParameter("@Tim", $"%{timKiem}%") };
            }
            sql += " ORDER BY TenKhachHang";
            var dt = DatabaseHelper.ExecuteQuery(sql, pars);
            var list = new List<KhachHang>();
            foreach (DataRow r in dt.Rows) list.Add(MapRow(r));
            return list;
        }

        public static bool Them(KhachHang kh)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "INSERT INTO KhachHang(TenKhachHang,SDT,DiaChi) VALUES(@Ten,@SDT,@DC)",
                new SqlParameter("@Ten", kh.TenKhachHang),
                new SqlParameter("@SDT", (object)kh.SDT    ?? DBNull.Value),
                new SqlParameter("@DC",  (object)kh.DiaChi ?? DBNull.Value)) > 0;
        }

        public static bool Sua(KhachHang kh)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE KhachHang SET TenKhachHang=@Ten,SDT=@SDT,DiaChi=@DC WHERE MaKhachHang=@Ma",
                new SqlParameter("@Ten", kh.TenKhachHang),
                new SqlParameter("@SDT", (object)kh.SDT    ?? DBNull.Value),
                new SqlParameter("@DC",  (object)kh.DiaChi ?? DBNull.Value),
                new SqlParameter("@Ma",  kh.MaKhachHang)) > 0;
        }

        public static bool Xoa(int ma)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "DELETE FROM KhachHang WHERE MaKhachHang=@Ma",
                new SqlParameter("@Ma", ma)) > 0;
        }

        public static bool CapNhatDiem(int maKhachHang, int diemThem)
        {
            return DatabaseHelper.ExecuteNonQuery(
                "UPDATE KhachHang SET DiemTichLuy=DiemTichLuy+@Diem WHERE MaKhachHang=@Ma",
                new SqlParameter("@Diem", diemThem),
                new SqlParameter("@Ma",   maKhachHang)) > 0;
        }

        private static KhachHang MapRow(DataRow r) => new KhachHang
        {
            MaKhachHang  = Convert.ToInt32(r["MaKhachHang"]),
            TenKhachHang = r["TenKhachHang"].ToString(),
            SDT          = r["SDT"]    == DBNull.Value ? "" : r["SDT"].ToString(),
            DiaChi       = r["DiaChi"] == DBNull.Value ? "" : r["DiaChi"].ToString(),
            DiemTichLuy  = Convert.ToInt32(r["DiemTichLuy"]),
            NgayDangKy   = Convert.ToDateTime(r["NgayDangKy"])
        };
    }
}
