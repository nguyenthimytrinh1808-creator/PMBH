using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Models;
using PMBH.Helpers;

namespace PMBH.Forms
{
    public class frmQuanLyTaiKhoan : Form
    {
        private List<NhanVien> _danhSach;
        private NhanVien _dangChon;

        public frmQuanLyTaiKhoan() { BuildUI(); }

        private void OnLoad(object s, EventArgs e) => TaiDanhSach();

        private void TaiDanhSach()
        {
            _danhSach = NhanVienDAL.LayDanhSach();
            var dt = new System.Data.DataTable();
            dt.Columns.Add("MaNhanVien", typeof(int));
            dt.Columns.Add("Tên đăng nhập"); dt.Columns.Add("Họ tên"); dt.Columns.Add("Vai trò");
            dt.Columns.Add("Điện thoại"); dt.Columns.Add("Trạng thái");
            foreach (var nv in _danhSach)
                dt.Rows.Add(nv.MaNhanVien, nv.TenDangNhap, nv.HoTen,
                            nv.VaiTro == "QuanLy" ? "🔑 Quản lý" : "👷 Nhân viên",
                            nv.SoDienThoai, nv.TrangThai ? "✅ Hoạt động" : "❌ Khoá");
            dgvNV.DataSource = dt;
            if (dgvNV.Columns["MaNhanVien"] != null) dgvNV.Columns["MaNhanVien"].Visible = false;
        }

        private void dgvNV_SelectionChanged(object s, EventArgs e)
        {
            if (dgvNV.CurrentRow == null) return;
            int idx = dgvNV.CurrentRow.Index;
            if (idx < 0 || idx >= _danhSach.Count) return;
            _dangChon             = _danhSach[idx];
            txtTenDangNhap.Text   = _dangChon.TenDangNhap;
            txtHoTen.Text         = _dangChon.HoTen;
            txtSDT.Text           = _dangChon.SoDienThoai;
            cboVaiTro.SelectedIndex = _dangChon.VaiTro == "QuanLy" ? 0 : 1;
            chkActive.Checked     = _dangChon.TrangThai;
            txtMatKhau.Clear(); txtMatKhauXacNhan.Clear();
        }

        private void btnThem_Click(object s, EventArgs e)
        {
            if (!ValidateInput(out string err)) { ShowError(err); return; }
            if (string.IsNullOrEmpty(txtMatKhau.Text)) { ShowError("Nhập mật khẩu!"); return; }
            if (txtMatKhau.Text != txtMatKhauXacNhan.Text) { ShowError("Xác nhận mật khẩu không khớp!"); return; }
            if (NhanVienDAL.KiemTraTenDangNhap(txtTenDangNhap.Text.Trim())) { ShowError("Tên đăng nhập đã tồn tại!"); return; }

            var nv = new NhanVien { TenDangNhap = txtTenDangNhap.Text.Trim(), MatKhau = txtMatKhau.Text,
                HoTen = txtHoTen.Text.Trim(), SoDienThoai = txtSDT.Text.Trim(),
                VaiTro = cboVaiTro.SelectedIndex == 0 ? "QuanLy" : "NhanVien", TrangThai = true };
            if (NhanVienDAL.ThemTaiKhoan(nv))
            {
                MessageBox.Show("Thêm tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaForm(); TaiDanhSach();
            }
        }

        private void btnSua_Click(object s, EventArgs e)
        {
            if (_dangChon == null) { ShowError("Chọn tài khoản cần sửa!"); return; }
            if (_dangChon.TenDangNhap == "admin" && cboVaiTro.SelectedIndex != 0)
            { ShowError("Không thể thay đổi vai trò tài khoản admin!"); return; }
            if (!ValidateInput(out string err)) { ShowError(err); return; }

            string newPw = string.IsNullOrEmpty(txtMatKhau.Text) ? null : txtMatKhau.Text;
            if (newPw != null && newPw != txtMatKhauXacNhan.Text) { ShowError("Xác nhận mật khẩu không khớp!"); return; }

            _dangChon.HoTen       = txtHoTen.Text.Trim();
            _dangChon.SoDienThoai = txtSDT.Text.Trim();
            _dangChon.VaiTro      = cboVaiTro.SelectedIndex == 0 ? "QuanLy" : "NhanVien";
            _dangChon.TrangThai   = chkActive.Checked;
            if (NhanVienDAL.SuaTaiKhoan(_dangChon, newPw))
            {
                MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                XoaForm(); TaiDanhSach();
            }
        }

        private void btnKhoa_Click(object s, EventArgs e)
        {
            if (_dangChon == null) { ShowError("Chọn tài khoản!"); return; }
            if (_dangChon.TenDangNhap == "admin") { ShowError("Không thể khoá tài khoản admin!"); return; }
            if (MessageBox.Show($"Khoá tài khoản [{_dangChon.TenDangNhap}]?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (NhanVienDAL.XoaTaiKhoan(_dangChon.MaNhanVien))
                { MessageBox.Show("Đã khoá tài khoản!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); TaiDanhSach(); }
            }
        }

        private void btnLamMoi_Click(object s, EventArgs e) { XoaForm(); _dangChon = null; }

        private bool ValidateInput(out string err)
        {
            err = "";
            if (string.IsNullOrEmpty(txtTenDangNhap.Text.Trim())) { err = "Nhập tên đăng nhập!"; return false; }
            if (string.IsNullOrEmpty(txtHoTen.Text.Trim()))       { err = "Nhập họ tên!"; return false; }
            return true;
        }

        private void XoaForm() 
        { 
            txtTenDangNhap.Clear(); txtHoTen.Clear(); txtSDT.Clear(); 
            txtMatKhau.Clear(); txtMatKhauXacNhan.Clear(); 
            lblError.Visible = false; cboVaiTro.SelectedIndex = 1; chkActive.Checked = true; 
        }

        private void ShowError(string msg) { lblError.Text = msg; lblError.Visible = true; }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.Font = Theme.FontNormal;
            this.BackColor = Theme.BgPage;
            this.Size = new Size(1100, 650);

            // Header
            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            hdr.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 43, hdr.Width, 43);
            hdr.Controls.Add(new Label { Text = "👥  QUẢN LÝ TÀI KHOẢN", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Theme.TextDark, Dock = DockStyle.Left, Width = 300, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) });
            this.Controls.Add(hdr);

            // Split Container
            var split = new SplitContainer { Dock = DockStyle.Fill, Panel1MinSize = 400, Panel2MinSize = 350 };
            this.Controls.Add(split);

            // Safe SplitterDistance
            this.Load += (s, e) => {
                try { split.SplitterDistance = 680; } catch { }
            };

            // Left: Grid
            dgvNV = new DataGridView { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            Theme.StyleGrid(dgvNV);
            dgvNV.SelectionChanged += dgvNV_SelectionChanged;
            split.Panel1.Controls.Add(dgvNV);

            // Right: Form
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(24) };
            pnl.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 0, 0, pnl.Height);
            split.Panel2.Controls.Add(pnl);

            pnl.Controls.Add(new Label { Text = "👤 THÔNG TIN TÀI KHOẢN", Font = Theme.FontHeader, ForeColor = Theme.Primary, Location = new Point(24, 15), Size = new Size(300, 24) });

            int y = 50;
            void AddRow(string label, Control ctrl, bool isPass = false) {
                pnl.Controls.Add(new Label { Text = label, ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(300, 18), Font = Theme.FontSmall });
                ctrl.Location = new Point(24, y + 20); ctrl.Width = 300;
                if (ctrl is TextBox tb) { 
                    tb.BackColor = Color.White; tb.ForeColor = Theme.TextDark; tb.BorderStyle = BorderStyle.FixedSingle; tb.Font = new Font("Segoe UI", 10); 
                    if (isPass) tb.PasswordChar = '●';
                }
                pnl.Controls.Add(ctrl);
                y += 54;
            };

            txtTenDangNhap = new TextBox(); AddRow("Tên đăng nhập:", txtTenDangNhap);
            txtHoTen       = new TextBox(); AddRow("Họ và tên:", txtHoTen);
            txtSDT         = new TextBox(); AddRow("Số điện thoại:", txtSDT);

            pnl.Controls.Add(new Label { Text = "Vai trò:", ForeColor = Theme.TextMuted, Location = new Point(24, y), Size = new Size(300, 18), Font = Theme.FontSmall });
            cboVaiTro = new ComboBox { Location = new Point(24, y + 20), Size = new Size(300, 26), Font = Theme.FontNormal, BackColor = Color.White, ForeColor = Theme.TextDark, FlatStyle = FlatStyle.Flat, DropDownStyle = ComboBoxStyle.DropDownList };
            cboVaiTro.Items.AddRange(new[] { "🔑 Quản lý", "👷 Nhân viên" }); cboVaiTro.SelectedIndex = 1;
            pnl.Controls.Add(cboVaiTro);
            y += 54;

            txtMatKhau = new TextBox(); AddRow("Mật khẩu mới (để trống nếu không đổi):", txtMatKhau, true);
            txtMatKhauXacNhan = new TextBox(); AddRow("Xác nhận mật khẩu:", txtMatKhauXacNhan, true);

            chkActive = new CheckBox { Text = "Tài khoản đang hoạt động", Location = new Point(24, y), ForeColor = Theme.TextDark, Checked = true, Font = Theme.FontNormal, AutoSize = true };
            pnl.Controls.Add(chkActive);
            y += 30;

            lblError = new Label { ForeColor = Theme.Danger, Location = new Point(24, y), Size = new Size(300, 24), Visible = false, Font = Theme.FontSmall };
            pnl.Controls.Add(lblError);
            y += 30;

            var btnAdd = Theme.MakeButton("➕ Thêm mới", Theme.Success, 24, y, 145, 36);
            btnAdd.Click += btnThem_Click; pnl.Controls.Add(btnAdd);
            var btnEdit = Theme.MakeButton("✏ Lưu thay đổi", Theme.Primary, 179, y, 145, 36);
            btnEdit.Click += btnSua_Click; pnl.Controls.Add(btnEdit);
            y += 42;
            var btnDeact = Theme.MakeButton("🔒 Khoá TK", Theme.Danger, 24, y, 145, 36);
            btnDeact.Click += btnKhoa_Click; pnl.Controls.Add(btnDeact);
            var btnRefresh = Theme.MakeSecondaryButton("🔄 Làm mới", 179, y, 145, 36);
            btnRefresh.Click += btnLamMoi_Click; pnl.Controls.Add(btnRefresh);

            this.Load += OnLoad;
            this.ResumeLayout(false);
        }

        private DataGridView dgvNV;
        private TextBox txtTenDangNhap, txtHoTen, txtSDT, txtMatKhau, txtMatKhauXacNhan;
        private ComboBox cboVaiTro;
        private CheckBox chkActive;
        private Label lblError;
    }
}
