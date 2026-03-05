using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Models;
using PMBH.Helpers;

namespace PMBH.Forms
{
    public class frmNhapHang : Form
    {
        public frmNhapHang() { BuildUI(); }

        private void OnLoad(object s, EventArgs e)
        {
            TaiNhaCungCap();
            TaiLichSu();
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today;
        }

        private void TaiNhaCungCap()
        {
            var list = NhaCungCapDAL.LayDanhSach();
            cboNhaCungCap.DataSource    = list;
            cboNhaCungCap.DisplayMember = "TenNhaCungCap";
            cboNhaCungCap.ValueMember   = "MaNhaCungCap";
        }

        private void TaiLichSu()
        {
            var list = PhieuNhapDAL.LayDanhSach(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvLichSu.DataSource = null;
            var dt = new System.Data.DataTable();
            dt.Columns.Add("Mã Vạch"); dt.Columns.Add("Tên SP"); dt.Columns.Add("Nhà CC");
            dt.Columns.Add("SL", typeof(int)); dt.Columns.Add("Giá nhập", typeof(decimal));
            dt.Columns.Add("Tổng", typeof(decimal)); dt.Columns.Add("Ngày nhập"); dt.Columns.Add("Thu ngân");
            foreach (var pn in list)
                dt.Rows.Add(pn.MaVach, pn.TenSanPham, pn.TenNhaCungCap, pn.SoLuong,
                            pn.GiaNhap, pn.TongTien, pn.ThoiGianNhap.ToString("dd/MM/yyyy HH:mm"), pn.TenNhanVien);
            dgvLichSu.DataSource = dt;
        }

        private void txtMaVach_KeyDown(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                var sp = SanPhamDAL.TimTheoMaVach(txtMaVach.Text.Trim());
                if (sp != null)
                {
                    txtTenSanPham.Text     = sp.TenSanPham;
                    numGiaNhap.Value       = sp.GiaNhap > 0 ? sp.GiaNhap : sp.GiaBan;
                    lblTonKho.Text         = $"Tồn kho hiện tại: {sp.SoLuongTon} {sp.DonVi}";
                    lblTonKho.ForeColor    = sp.SoLuongTon <= 10 ? Theme.Warning : Theme.Success;
                }
                numSoLuong.Focus();
                e.SuppressKeyPress = true;
            }
        }

        private void btnXacNhan_Click(object s, EventArgs e)
        {
            string mv = txtMaVach.Text.Trim();
            string ten = txtTenSanPham.Text.Trim();
            if (string.IsNullOrEmpty(mv)) { ShowError("Nhập mã vạch!"); return; }
            if (string.IsNullOrEmpty(ten)) { ShowError("Nhập tên sản phẩm!"); return; }
            if (numSoLuong.Value <= 0)   { ShowError("Số lượng phải lớn hơn 0!"); return; }
            if (numGiaNhap.Value <= 0)   { ShowError("Giá nhập phải lớn hơn 0!"); return; }

            var pn = new PhieuNhap
            {
                MaVach       = mv,
                TenSanPham   = ten,
                SoLuong      = (int)numSoLuong.Value,
                GiaNhap      = numGiaNhap.Value,
                MaNhaCungCap = cboNhaCungCap.SelectedIndex >= 0 ? (int?)((NhaCungCap)cboNhaCungCap.SelectedItem)?.MaNhaCungCap : null,
                MaNhanVien   = frmMain.NhanVienHienTai.MaNhanVien,
                GhiChu       = txtGhiChu.Text.Trim()
            };

            if (MessageBox.Show(
                $"Xác nhận nhập hàng?\n\nSản phẩm: {ten}\nSố lượng: {pn.SoLuong}\nGiá nhập: {pn.GiaNhap:N0} đ\nTổng: {pn.TongTien:N0} đ",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if (PhieuNhapDAL.LuuPhieuNhap(pn))
                {
                    MessageBox.Show("Nhập hàng thành công! Tồn kho đã được cập nhật.", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    XoaForm(); TaiLichSu();
                }
            }
        }

        private void btnLamMoi_Click(object s, EventArgs e) => XoaForm();
        private void btnLocNgay_Click(object s, EventArgs e) => TaiLichSu();

        private void XoaForm()
        {
            txtMaVach.Clear(); txtTenSanPham.Clear(); numSoLuong.Value = 1;
            numGiaNhap.Value = 0; txtGhiChu.Clear();
            lblTonKho.Text = "Tồn kho hiện tại: ---";
            lblTonKho.ForeColor = Theme.TextMuted;
            lblError.Visible = false; txtMaVach.Focus();
        }

        private void ShowError(string msg) { lblError.Text = msg; lblError.Visible = true; }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Font = Theme.FontNormal;
            this.BackColor = Theme.BgPage;
            this.Size = new Size(1100, 650);

            // Header
            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White, Padding = new Padding(10, 0, 10, 0) };
            hdr.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 43, hdr.Width, 43);
            hdr.Controls.Add(new Label { Text = "📦  NHẬP HÀNG HÓA", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Theme.TextDark, Dock = DockStyle.Left, Width = 300, TextAlign = ContentAlignment.MiddleLeft });
            this.Controls.Add(hdr);

            // Split Container
            var split = new SplitContainer { Dock = DockStyle.Fill, Panel1MinSize = 380, Panel2MinSize = 400 };
            this.Controls.Add(split);

            // Safe SplitterDistance
            this.Load += (s, e) => {
                try { split.SplitterDistance = 420; } catch { }
                XoaForm(); // Focus and clear
            };

            // === Left: Form nhập ===
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24) };
            pnl.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), pnl.Width - 1, 0, pnl.Width - 1, pnl.Height);
            split.Panel1.Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "📥 CHI TIẾT NHẬP HÀNG", Font = Theme.FontHeader, ForeColor = Theme.Primary, Location = new Point(24, 15), Size = new Size(340, 24) });

            int y = 55;
            void AddRow(string label, Control ctrl, int h = 30) {
                pnl.Controls.Add(new Label { Text = label, ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(340, 18), Font = Theme.FontSmall });
                ctrl.Location = new Point(24, y + 20); ctrl.Width = 340; ctrl.Height = h;
                if (ctrl is TextBox tb) { tb.BackColor = Color.White; tb.ForeColor = Theme.TextDark; tb.BorderStyle = BorderStyle.FixedSingle; tb.Font = new Font("Segoe UI", 10.5f); }
                if (ctrl is NumericUpDown nd) { nd.BackColor = Color.White; nd.ForeColor = Theme.TextDark; nd.Font = new Font("Segoe UI", 10.5f); }
                pnl.Controls.Add(ctrl);
                y += 55;
            };

            txtMaVach = new TextBox(); AddRow("Mã vạch (Quét hoặc nhập manual):", txtMaVach);
            txtMaVach.KeyDown += txtMaVach_KeyDown;

            lblTonKho = new Label { Text = "Tồn kho hiện tại: ---", ForeColor = Theme.TextMuted, Location = new Point(24, y - 5), Size = new Size(340, 18), Font = new Font("Segoe UI", 8.5f, FontStyle.Italic) };
            pnl.Controls.Add(lblTonKho);

            txtTenSanPham = new TextBox(); AddRow("Tên hàng hóa:", txtTenSanPham);
            numSoLuong    = new NumericUpDown { Minimum = 1, Maximum = 999999, Value = 1 }; AddRow("Số lượng nhập:", numSoLuong);
            numGiaNhap    = new NumericUpDown { Maximum = 99999999, ThousandsSeparator = true }; AddRow("Giá nhập (VNĐ):", numGiaNhap);

            pnl.Controls.Add(new Label { Text = "Nhà cung cấp:", ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(340, 18), Font = Theme.FontSmall });
            cboNhaCungCap = new ComboBox { Location = new Point(24, y + 20), Size = new Size(340, 30), Font = Theme.FontNormal, BackColor = Color.White, ForeColor = Theme.TextDark, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            pnl.Controls.Add(cboNhaCungCap);
            y += 55;

            txtGhiChu = new TextBox { Multiline = true, Location = new Point(24, y + 20), Size = new Size(340, 50), BackColor = Color.White, ForeColor = Theme.TextDark, BorderStyle = BorderStyle.FixedSingle, Font = Theme.FontNormal };
            pnl.Controls.Add(new Label { Text = "Ghi chú:", ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(340, 18), Font = Theme.FontSmall });
            pnl.Controls.Add(txtGhiChu);
            y += 85;

            lblError = new Label { ForeColor = Theme.Danger, Location = new Point(24, y), Size = new Size(340, 24), Visible = false, Font = Theme.FontSmall };
            pnl.Controls.Add(lblError);
            y += 30;

            var btnXacNhan = Theme.MakeButton("✅ XÁC NHẬN NHẬP", Theme.Success, 24, y, 340, 40);
            btnXacNhan.Click += btnXacNhan_Click; pnl.Controls.Add(btnXacNhan);
            var btnLM = Theme.MakeSecondaryButton("🔄 Làm mới form", 24, y + 46, 340, 32);
            btnLM.Click += btnLamMoi_Click; pnl.Controls.Add(btnLM);

            // === Right: Lịch sử ===
            var pnlR = new Panel { Dock = DockStyle.Fill, BackColor = Theme.BgPage, Padding = new Padding(24) };
            split.Panel2.Controls.Add(pnlR);

            pnlR.Controls.Add(new Label { Text = "📜 LỊCH SỬ NHẬP HÀNG", Font = Theme.FontHeader, ForeColor = Theme.TextDark, Location = new Point(24, 15), Size = new Size(350, 24) });

            dtpTuNgay = new DateTimePicker { Location = new Point(24, 45), Size = new Size(130, 26) };
            pnlR.Controls.Add(dtpTuNgay);
            pnlR.Controls.Add(new Label { Text = "đến", Location = new Point(159, 48), AutoSize = true });
            dtpDenNgay = new DateTimePicker { Location = new Point(194, 45), Size = new Size(130, 26) };
            pnlR.Controls.Add(dtpDenNgay);
            var btnLoc = Theme.MakeButton("🔍 Lọc", Theme.Primary, 334, 45, 80, 26);
            btnLoc.Click += btnLocNgay_Click; pnlR.Controls.Add(btnLoc);

            dgvLichSu = new DataGridView { Location = new Point(24, 85), Size = new Size(pnlR.Width - 48, pnlR.Height - 110), Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
            Theme.StyleGrid(dgvLichSu);
            pnlR.Controls.Add(dgvLichSu);

            this.Load += OnLoad;
            this.ResumeLayout(false);
        }

        private TextBox txtMaVach, txtTenSanPham, txtGhiChu;
        private NumericUpDown numSoLuong, numGiaNhap;
        private ComboBox cboNhaCungCap;
        private Label lblTonKho, lblError;
        private DataGridView dgvLichSu;
        private DateTimePicker dtpTuNgay, dtpDenNgay;
    }
}
