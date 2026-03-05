using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Models;
using PMBH.Helpers;

namespace PMBH.Forms
{
    public class frmQuanLyKhachHang : Form
    {
        private List<KhachHang> _list;
        private KhachHang _dangChon;
        public frmQuanLyKhachHang() { BuildUI(); }

        private void OnLoad(object s, EventArgs e) => TaiDanhSach();

        private void TaiDanhSach(string tk = null)
        {
            _list = KhachHangDAL.LayDanhSach(tk);
            var dt = new System.Data.DataTable();
            dt.Columns.Add("MaKH", typeof(int)); dt.Columns.Add("Tên khách hàng"); dt.Columns.Add("Số điện thoại"); dt.Columns.Add("Địa chỉ"); dt.Columns.Add("Điểm tích luỹ", typeof(int)); dt.Columns.Add("Ngày đăng ký");
            foreach (var k in _list) dt.Rows.Add(k.MaKhachHang, k.TenKhachHang, k.SDT, k.DiaChi, k.DiemTichLuy, k.NgayDangKy.ToString("dd/MM/yyyy"));
            dgv.DataSource = dt;
            if (dgv.Columns["MaKH"] != null) dgv.Columns["MaKH"].Visible = false;
            lblCount.Text = $"Tổng số: {_list.Count} khách hàng";
        }

        private void dgv_SelectionChanged(object s, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int idx = dgv.CurrentRow.Index; if (idx < 0 || idx >= _list.Count) return;
            _dangChon = _list[idx];
            txtTen.Text = _dangChon.TenKhachHang; txtSDT.Text = _dangChon.SDT; txtDC.Text = _dangChon.DiaChi;
        }

        private void btnThem_Click(object s, EventArgs e)
        {
            if (!Val(out string e2)) { ShowError(e2); return; }
            if (KhachHangDAL.Them(GetForm()))
            { MessageBox.Show("Thêm khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); Clr(); TaiDanhSach(); }
        }

        private void btnSua_Click(object s, EventArgs e)
        {
            if (_dangChon == null) { ShowError("Hãy chọn khách hàng cần sửa!"); return; }
            if (!Val(out string e2)) { ShowError(e2); return; }
            var k = GetForm(); k.MaKhachHang = _dangChon.MaKhachHang;
            if (KhachHangDAL.Sua(k))
            { MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); Clr(); TaiDanhSach(); }
        }

        private void btnXoa_Click(object s, EventArgs e)
        {
            if (_dangChon == null || _dangChon.MaKhachHang == 1) { ShowError("Không thể xoá khách hàng mặc định!"); return; }
            if (MessageBox.Show($"Bạn có chắc chắn muốn xoá khách hàng [{_dangChon.TenKhachHang}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                if (KhachHangDAL.Xoa(_dangChon.MaKhachHang)) { TaiDanhSach(); Clr(); }
        }

        private KhachHang GetForm() => new KhachHang { TenKhachHang = txtTen.Text.Trim(), SDT = txtSDT.Text.Trim(), DiaChi = txtDC.Text.Trim() };
        private bool Val(out string err) { err = ""; if (string.IsNullOrEmpty(txtTen.Text.Trim())) { err = "Nhập tên khách hàng!"; return false; } return true; }
        private void Clr() { txtTen.Clear(); txtSDT.Clear(); txtDC.Clear(); lblErr.Visible = false; _dangChon = null; }
        private void ShowError(string m) { lblErr.Text = m; lblErr.Visible = true; }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.BackColor = Theme.BgPage; this.Font = Theme.FontNormal;
            this.Size = new Size(1100, 650);

            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            hdr.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 43, hdr.Width, 43);
            hdr.Controls.Add(new Label { Text = "👤  QUẢN LÝ KHÁCH HÀNG", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Theme.TextDark, Dock = DockStyle.Left, Width = 300, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) });

            var txtTK = new TextBox { Location = new Point(310, 10), Size = new Size(250, 26), Font = Theme.FontNormal, BorderStyle = BorderStyle.FixedSingle };
            txtTK.TextChanged += (s, e) => TaiDanhSach(txtTK.Text.Trim());
            hdr.Controls.Add(txtTK);
            hdr.Controls.Add(new Label { Text = "🔍 Tìm kiếm:", ForeColor = Theme.TextMuted, Location = new Point(230, 13), AutoSize = true });
            
            lblCount = new Label { ForeColor = Theme.TextMuted, Dock = DockStyle.Right, Width = 200, TextAlign = ContentAlignment.MiddleRight, Padding = new Padding(0, 0, 10, 0) };
            hdr.Controls.Add(lblCount);
            this.Controls.Add(hdr);

            // Split
            var split = new SplitContainer { Dock = DockStyle.Fill, Panel1MinSize = 400, Panel2MinSize = 350 };
            this.Controls.Add(split);

            // Safe SplitterDistance
            this.Load += (s, e) => {
                try { split.SplitterDistance = 700; } catch { }
            };

            dgv = new DataGridView { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            Theme.StyleGrid(dgv); dgv.SelectionChanged += dgv_SelectionChanged;
            split.Panel1.Controls.Add(dgv);

            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24) };
            pnl.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 0, 0, pnl.Height);
            split.Panel2.Controls.Add(pnl);
            pnl.Controls.Add(new Label { Text = "THÔNG TIN CHI TIẾT", Font = Theme.FontHeader, ForeColor = Theme.Primary, Location = new Point(24, 15), Size = new Size(290, 24) });

            int y = 55;
            void AddRow(string l, TextBox t) {
                pnl.Controls.Add(new Label { Text = l, ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(290, 18), Font = Theme.FontSmall });
                t.Location = new Point(24, y + 20); t.Size = new Size(290, 28); t.BackColor = Color.White; t.ForeColor = Theme.TextDark; t.BorderStyle = BorderStyle.FixedSingle; t.Font = new Font("Segoe UI", 10);
                pnl.Controls.Add(t); y += 55;
            }
            txtTen = new TextBox(); AddRow("Tên khách hàng *:", txtTen);
            txtSDT = new TextBox(); AddRow("Số điện thoại:", txtSDT);
            txtDC  = new TextBox(); AddRow("Địa chỉ:", txtDC);

            lblErr = new Label { ForeColor = Theme.Danger, Location = new Point(24, y), Size = new Size(290, 24), Visible = false, Font = Theme.FontSmall };
            pnl.Controls.Add(lblErr); y += 30;

            var b1 = Theme.MakeButton("➕ Thêm", Theme.Success, 24, y, 92, 36); b1.Click += btnThem_Click; pnl.Controls.Add(b1);
            var b2 = Theme.MakeButton("✏ Sửa", Theme.Primary, 122, y, 92, 36); b2.Click += btnSua_Click; pnl.Controls.Add(b2);
            var b3 = Theme.MakeButton("🗑 Xoá", Theme.Danger, 220, y, 94, 36); b3.Click += btnXoa_Click; pnl.Controls.Add(b3);
            var btnRefresh = Theme.MakeSecondaryButton("🔄 Làm mới", 24, y + 42, 290, 32);
            btnRefresh.Click += (s, e) => Clr();
            pnl.Controls.Add(btnRefresh);

            this.Load += OnLoad;
            this.ResumeLayout(false);
        }
        private DataGridView dgv;
        private TextBox txtTen, txtSDT, txtDC;
        private Label lblErr, lblCount;
    }
}
