using System;
using System.Drawing;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Helpers;
using PMBH.Models;

namespace PMBH.Forms
{
    public class frmDangNhap : Form
    {
        public NhanVien NhanVienDangNhap { get; private set; }

        private TextBox txtUser;
        private TextBox txtPass;
        private Label   lblError;
        private Button  btnLogin;

        public frmDangNhap()
        {
            BuildUI();
        }

        private void BuildUI()
        {
            this.Text            = "Đăng Nhập Hệ Thống";
            this.Size            = new Size(500, 620);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor       = Color.White;
            this.Font            = Theme.FontNormal;

            // ── Background Panel (Gradient-like or Soft Color) ──
            var pnlMain = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Theme.BgPage,
                Padding   = new Padding(40)
            };
            this.Controls.Add(pnlMain);

            // Make form draggable since FormBorderStyle is None
            pnlMain.MouseDown += (s, e) => { if (e.Button == MouseButtons.Left) { this.Capture = false; Message m = Message.Create(this.Handle, 0xA1, new IntPtr(2), IntPtr.Zero); this.DefWndProc(ref m); } };

            // ── Card panel ────────────────────────────────────────
            var card = new Panel
            {
                Size      = new Size(380, 500),
                BackColor = Color.White,
                Location  = new Point((500 - 380) / 2, (620 - 500) / 2)
            };
            // Thêm bóng đổ giả bằng Paint
            pnlMain.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var shadow = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                {
                    g.FillRectangle(shadow, card.Left + 5, card.Top + 5, card.Width, card.Height);
                }
            };
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var p = new Pen(Theme.Border))
                    g.DrawRectangle(p, 0, 0, card.Width - 1, card.Height - 1);
            };
            pnlMain.Controls.Add(card);

            // Icon + Title
            var lblIcon = new Label
            {
                Text      = "🛍️",
                Font      = new Font("Segoe UI Emoji", 40),
                Location  = new Point(0, 40),
                Size      = new Size(380, 70),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblIcon);

            card.Controls.Add(new Label
            {
                Text      = "CHÀO MỪNG TRỞ LẠI",
                Font      = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location  = new Point(0, 115),
                Size      = new Size(380, 30),
                TextAlign = ContentAlignment.MiddleCenter
            });
            card.Controls.Add(new Label
            {
                Text      = "Vui lòng đăng nhập để tiếp tục",
                Font      = Theme.FontSmall,
                ForeColor = Theme.TextMuted,
                Location  = new Point(0, 145),
                Size      = new Size(380, 20),
                TextAlign = ContentAlignment.MiddleCenter
            });

            // Tên đăng nhập
            card.Controls.Add(new Label { Text = "Tên đăng nhập", ForeColor = Theme.TextMuted, Font = Theme.FontSmall, Location = new Point(40, 190), Size = new Size(200, 18) });
            txtUser = new TextBox
            {
                Location    = new Point(40, 210),
                Size        = new Size(300, 35),
                Font        = new Font("Segoe UI", 11),
                BorderStyle = BorderStyle.FixedSingle
            };
            txtUser.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) txtPass.Focus(); };
            card.Controls.Add(txtUser);

            // Mật khẩu
            card.Controls.Add(new Label { Text = "Mật khẩu", ForeColor = Theme.TextMuted, Font = Theme.FontSmall, Location = new Point(40, 260), Size = new Size(200, 18) });
            txtPass = new TextBox
            {
                Location     = new Point(40, 280),
                Size         = new Size(300, 35),
                Font         = new Font("Segoe UI", 11),
                BorderStyle  = BorderStyle.FixedSingle,
                PasswordChar = '●'
            };
            txtPass.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) DoLogin(); };
            card.Controls.Add(txtPass);

            // Error label
            lblError = new Label
            {
                Location  = new Point(40, 320),
                Size      = new Size(300, 30),
                ForeColor = Theme.Danger,
                Font      = Theme.FontSmall,
                TextAlign = ContentAlignment.MiddleCenter,
                Visible   = false
            };
            card.Controls.Add(lblError);

            // Nút đăng nhập
            btnLogin = Theme.MakeButton("ĐĂNG NHẬP", Theme.Primary, 40, 360, 300, 45);
            btnLogin.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            btnLogin.Click += (s, e) => DoLogin();
            card.Controls.Add(btnLogin);

            // Help button
            var btnHelp = Theme.MakeSecondaryButton("❓ Hỗ trợ đăng nhập", 40, 415, 300, 32);
            btnHelp.Click += (s, e) => {
                var admin = NhanVienDAL.LayTheoTenDangNhap("admin");
                if (admin == null) {
                    if (MessageBox.Show("Tài khoản 'admin' không tồn tại trong CSDL. Bạn có muốn tạo mới không?", "Hỗ trợ", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes) {
                        var newAdmin = new Models.NhanVien { TenDangNhap = "admin", MatKhau = "admin123", HoTen = "Administrator", VaiTro = "QuanLy", TrangThai = true };
                        if (NhanVienDAL.ThemTaiKhoan(newAdmin)) MessageBox.Show("Đã tạo tài khoản admin: admin / admin123", "Thành công");
                    }
                } else {
                    string msg = "HƯỚNG DẪN ĐĂNG NHẬP:\n\n" +
                                 "• QUẢN LÝ: admin / admin123 (hoặc 123456)\n" +
                                 "• NHÂN VIÊN: nhanvien1 / 123456\n\n" +
                                 "LƯU Ý: Nếu mật khẩu admin không đúng, bạn có muốn RESET về 'admin123' không?";
                    if (MessageBox.Show(msg, "Trợ giúp", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes) {
                        if (NhanVienDAL.SuaTaiKhoan(admin, "admin123")) MessageBox.Show("Đã reset mật khẩu admin về: admin123", "Thành công");
                    }
                }
            };
            card.Controls.Add(btnHelp);

            // Hint
            var lblHint = new Label
            {
                Text      = "admin / admin123   •   nhanvien1 / 123456",
                ForeColor = Color.FromArgb(180, 180, 180),
                Font      = new Font("Segoe UI", 8),
                Location  = new Point(40, 455), // Adjusted Y position
                Size      = new Size(300, 20),
                TextAlign = ContentAlignment.MiddleCenter
            };
            card.Controls.Add(lblHint);

            // Nút Thoát (Close Icon or Text)
            var btnThoat = new Button
            {
                Text      = "✕",
                Location  = new Point(460, 10),
                Size      = new Size(30, 30),
                ForeColor = Theme.TextMuted,
                BackColor = Color.Transparent,
                FlatStyle = FlatStyle.Flat,
                Cursor    = Cursors.Hand,
                Font      = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnThoat.FlatAppearance.BorderSize = 0;
            btnThoat.Click += (s, e) => Application.Exit();
            pnlMain.Controls.Add(btnThoat);

            this.Load += (s, e) =>
            {
                txtUser.Focus();
                if (!DatabaseHelper.TestConnection())
                {
                    MessageBox.Show(
                        "⚠ Không kết nối được SQL Server!\n\nKiểm tra cấu hình trong App.config.",
                        "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };
        }

        private void DoLogin()
        {
            string u = txtUser.Text.Trim();
            string p = txtPass.Text;
            if (string.IsNullOrEmpty(u) || string.IsNullOrEmpty(p))
            { ShowError("Vui lòng nhập đầy đủ thông tin!"); return; }

            btnLogin.Enabled = false;
            btnLogin.Text    = "Đang xác thực...";

            var nv = NhanVienDAL.DangNhap(u, p);
            if (nv != null)
            {
                NhanVienDangNhap = nv;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                ShowError("Tên đăng nhập hoặc mật khẩu không đúng!");
                txtPass.Clear(); txtPass.Focus();
                btnLogin.Enabled = true;
                btnLogin.Text    = "ĐĂNG NHẬP";
            }
        }

        private void ShowError(string msg) { lblError.Text = msg; lblError.Visible = true; }
    }
}
