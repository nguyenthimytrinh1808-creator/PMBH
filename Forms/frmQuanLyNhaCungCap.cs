using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Models;
using PMBH.Helpers;

namespace PMBH.Forms
{
    public class frmQuanLyNhaCungCap : Form
    {
        private List<NhaCungCap> _list;
        private NhaCungCap _dangChon;
        public frmQuanLyNhaCungCap() { BuildUI(); }

        private void OnLoad(object s, EventArgs e) => TaiDanhSach();

        private void TaiDanhSach()
        {
            _list = NhaCungCapDAL.LayDanhSach();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("MaNCC", typeof(int)); dt.Columns.Add("Tên NCC"); dt.Columns.Add("Điện thoại"); dt.Columns.Add("Địa chỉ"); dt.Columns.Add("Email");
            foreach (var n in _list) dt.Rows.Add(n.MaNhaCungCap, n.TenNhaCungCap, n.SoDienThoai, n.DiaChi, n.Email);
            dgv.DataSource = dt;
            if (dgv.Columns["MaNCC"] != null) dgv.Columns["MaNCC"].Visible = false;
        }

        private void dgv_SelectionChanged(object s, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            int idx = dgv.CurrentRow.Index; if (idx < 0 || idx >= _list.Count) return;
            _dangChon = _list[idx];
            txtTen.Text = _dangChon.TenNhaCungCap; txtSDT.Text = _dangChon.SoDienThoai;
            txtDC.Text  = _dangChon.DiaChi;        txtEmail.Text = _dangChon.Email; txtGC.Text = _dangChon.GhiChu;
        }

        private void btnThem_Click(object s, EventArgs e)
        {
            if (!Val(out string e2)) { ShowError(e2); return; }
            if (NhaCungCapDAL.Them(GetForm()))
            { MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); Clr(); TaiDanhSach(); }
        }

        private void btnSua_Click(object s, EventArgs e)
        {
            if (_dangChon == null) { ShowError("Hãy chọn nhà cung cấp cần sửa!"); return; }
            if (!Val(out string e2)) { ShowError(e2); return; }
            var n = GetForm(); n.MaNhaCungCap = _dangChon.MaNhaCungCap;
            if (NhaCungCapDAL.Sua(n))
            { MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); Clr(); TaiDanhSach(); }
        }

        private void btnXoa_Click(object s, EventArgs e)
        {
            if (_dangChon == null) { ShowError("Hãy chọn nhà cung cấp cần xoá!"); return; }
            if (MessageBox.Show($"Bạn có chắc chắn muốn xoá nhà cung cấp [{_dangChon.TenNhaCungCap}]?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                if (NhaCungCapDAL.Xoa(_dangChon.MaNhaCungCap)) { TaiDanhSach(); Clr(); }
        }

        private NhaCungCap GetForm() => new NhaCungCap { TenNhaCungCap = txtTen.Text.Trim(), SoDienThoai = txtSDT.Text.Trim(), DiaChi = txtDC.Text.Trim(), Email = txtEmail.Text.Trim(), GhiChu = txtGC.Text.Trim() };
        private bool Val(out string err) { err = ""; if (string.IsNullOrEmpty(txtTen.Text.Trim())) { err = "Nhập tên nhà cung cấp!"; return false; } return true; }
        private void Clr() { txtTen.Clear(); txtSDT.Clear(); txtDC.Clear(); txtEmail.Clear(); txtGC.Clear(); lblErr.Visible = false; _dangChon = null; }
        private void ShowError(string m) { lblErr.Text = m; lblErr.Visible = true; }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.BackColor = Theme.BgPage; this.Font = Theme.FontNormal;
            this.Size = new Size(1100, 650);

            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            hdr.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 43, hdr.Width, 43);
            hdr.Controls.Add(new Label { Text = "🏭  QUẢN LÝ NHÀ CUNG CẤP", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Theme.TextDark, Dock = DockStyle.Left, Width = 300, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) });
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
            void AddRow(string l, TextBox t, bool multi = false) {
                pnl.Controls.Add(new Label { Text = l, ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(290, 18), Font = Theme.FontSmall });
                t.Location = new Point(24, y + 20); t.Size = new Size(290, multi ? 60 : 28); t.BackColor = Color.White; t.ForeColor = Theme.TextDark; t.BorderStyle = BorderStyle.FixedSingle; t.Font = new Font("Segoe UI", 10);
                if (multi) t.Multiline = true;
                pnl.Controls.Add(t); y += multi ? 85 : 55;
            }
            txtTen   = new TextBox(); AddRow("Tên nhà cung cấp *:", txtTen);
            txtSDT   = new TextBox(); AddRow("Số điện thoại:", txtSDT);
            txtDC    = new TextBox(); AddRow("Địa chỉ:", txtDC);
            txtEmail = new TextBox(); AddRow("Email:", txtEmail);
            txtGC    = new TextBox(); AddRow("Ghi chú:", txtGC, true);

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
        private TextBox txtTen, txtSDT, txtDC, txtEmail, txtGC;
        private Label lblErr;
    }
}
