using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Text;
using PMBH.Models;

namespace PMBH.Helpers
{
    public class PrintHelper
    {
        private HoaDonBan _hoaDon;
        private string _tenCuaHang;
        private string _diaChiCuaHang;
        private PrintDocument _printDoc;

        public PrintHelper(HoaDonBan hoaDon,
                           string tenCuaHang = "CỬA HÀNG TẠP HOÁ PHÚC MỸ",
                           string diaChiCuaHang = "123 Đường ABC, Phường XYZ, TP.HCM")
        {
            _hoaDon = hoaDon;
            _tenCuaHang = tenCuaHang;
            _diaChiCuaHang = diaChiCuaHang;
            _printDoc = new PrintDocument();
            _printDoc.PrintPage += OnPrintPage;
            _printDoc.DefaultPageSettings.PaperSize = new PaperSize("Receipt", 300, 800);
        }

        private void OnPrintPage(object sender, PrintPageEventArgs e)
        {
            var g   = e.Graphics;
            float x = 10, y = 10;
            float width = 280;

            // Fonts
            var fontTitle  = new Font("Arial", 10, FontStyle.Bold);
            var fontHeader = new Font("Arial", 8, FontStyle.Bold);
            var fontNormal = new Font("Arial", 8, FontStyle.Regular);
            var fontSmall  = new Font("Arial", 7);
            var brush      = Brushes.Black;
            var centerFmt  = new StringFormat { Alignment = StringAlignment.Center };
            var rightFmt   = new StringFormat { Alignment = StringAlignment.Far };

            // === Tiêu đề cửa hàng ===
            g.DrawString(_tenCuaHang, fontTitle, brush, new RectangleF(x, y, width, 20), centerFmt);
            y += 18;
            g.DrawString(_diaChiCuaHang, fontSmall, brush, new RectangleF(x, y, width, 15), centerFmt);
            y += 15;
            g.DrawString("Tel: 0901.234.567", fontSmall, brush, new RectangleF(x, y, width, 15), centerFmt);
            y += 18;

            // Đường kẻ
            g.DrawLine(Pens.Black, x, y, x + width, y); y += 5;

            // === Tiêu đề hoá đơn ===
            g.DrawString("HOÁ ĐƠN THANH TOÁN", fontHeader, brush, new RectangleF(x, y, width, 18), centerFmt);
            y += 18;
            g.DrawString($"Số HĐ: #{_hoaDon.MaHoaDon:D6}", fontNormal, brush, x, y); y += 14;
            g.DrawString($"Ngày: {_hoaDon.ThoiGianBan:dd/MM/yyyy HH:mm}", fontNormal, brush, x, y); y += 14;
            g.DrawString($"Thu ngân: {_hoaDon.TenNhanVien}", fontNormal, brush, x, y); y += 14;
            if (!string.IsNullOrEmpty(_hoaDon.TenKhachHang))
            { g.DrawString($"Khách hàng: {_hoaDon.TenKhachHang}", fontNormal, brush, x, y); y += 14; }

            g.DrawLine(Pens.Black, x, y, x + width, y); y += 5;

            // === Chi tiết sản phẩm ===
            g.DrawString("TÊN SẢN PHẨM", fontHeader, brush, x, y);
            g.DrawString("ĐG", fontHeader, brush, new RectangleF(x + 140, y, 60, 14), rightFmt);
            g.DrawString("SL", fontHeader, brush, new RectangleF(x + 200, y, 30, 14), rightFmt);
            g.DrawString("TIỀN", fontHeader, brush, new RectangleF(x + 230, y, 60, 14), rightFmt);
            y += 14;
            g.DrawLine(Pens.Black, x, y, x + width, y); y += 4;

            foreach (var ct in _hoaDon.ChiTiet)
            {
                // Tên sản phẩm (wrap nếu dài)
                string ten = ct.TenSanPham.Length > 22 ? ct.TenSanPham.Substring(0, 22) : ct.TenSanPham;
                g.DrawString(ten, fontNormal, brush, x, y);
                g.DrawString(string.Format("{0:N0}", ct.GiaBan), fontNormal, brush, new RectangleF(x + 140, y, 60, 14), rightFmt);
                g.DrawString(ct.SoLuong.ToString(), fontNormal, brush, new RectangleF(x + 200, y, 30, 14), rightFmt);
                g.DrawString(string.Format("{0:N0}", ct.ThanhTien), fontNormal, brush, new RectangleF(x + 230, y, 60, 14), rightFmt);
                y += 14;
            }

            g.DrawLine(Pens.Black, x, y, x + width, y); y += 4;

            // === Tổng tiền ===
            g.DrawString("TỔNG CỘNG:", fontHeader, brush, x, y);
            g.DrawString(string.Format("{0:N0} đ", _hoaDon.TongTien), fontHeader, brush, new RectangleF(x, y, width, 16), rightFmt);
            y += 18;
            g.DrawString($"Tiền khách đưa:", fontNormal, brush, x, y);
            g.DrawString(string.Format("{0:N0} đ", _hoaDon.TienKhachDua), fontNormal, brush, new RectangleF(x, y, width, 14), rightFmt);
            y += 14;
            g.DrawString($"Tiền thừa:", fontNormal, brush, x, y);
            g.DrawString(string.Format("{0:N0} đ", _hoaDon.TienThua), fontNormal, brush, new RectangleF(x, y, width, 14), rightFmt);
            y += 14;
            g.DrawString($"TT: {_hoaDon.PhuongThucThanhToan}", fontNormal, brush, x, y); y += 18;

            g.DrawLine(Pens.Black, x, y, x + width, y); y += 5;

            // === Cảm ơn ===
            g.DrawString("Cảm ơn quý khách!", fontHeader, brush, new RectangleF(x, y, width, 18), centerFmt);
            y += 16;
            g.DrawString("Hẹn gặp lại!", fontSmall, brush, new RectangleF(x, y, width, 14), centerFmt);

            e.HasMorePages = false;
        }

        public void InHoaDon()
        {
            var dlg = new System.Windows.Forms.PrintPreviewDialog
            {
                Document  = _printDoc,
                Width     = 500,
                Height    = 700,
                Text      = $"Xem trước hoá đơn #{_hoaDon.MaHoaDon:D6}"
            };
            dlg.ShowDialog();
        }

        public void InTrucTiep()
        {
            var dlg = new System.Windows.Forms.PrintDialog { Document = _printDoc };
            if (dlg.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                _printDoc.Print();
        }
    }
}
