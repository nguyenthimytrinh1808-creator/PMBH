using System;
using System.Drawing;
using System.Windows.Forms;
using PMBH.Helpers;
using PMBH.Models;

namespace PMBH.Forms
{
    public class frmMain : Form
    {
        public static NhanVien NhanVienHienTai { get; private set; }

        private Panel  pnlContent;
        private Form   _current;
        private Button _activeBtn;

        public frmMain(NhanVien nv)
        {
            NhanVienHienTai = nv;
            BuildUI();
            MoForm(new frmBanHang(), null);
        }

        // ── Hiển thị form con ────────────────────────────────────
        private void MoForm(Form form, Button sourceBtn)
        {
            _current?.Close();
            _current = form;

            // Highlight sidebar button
            if (_activeBtn != null)
            {
                _activeBtn.BackColor = Color.Transparent;
                _activeBtn.ForeColor = Theme.TextSide;
            }
            if (sourceBtn != null)
            {
                sourceBtn.BackColor = Theme.SideActive;
                sourceBtn.ForeColor = Color.White;
                _activeBtn = sourceBtn;
            }

            form.TopLevel         = false;
            form.FormBorderStyle  = FormBorderStyle.None;
            form.Dock             = DockStyle.Fill;
            form.BackColor        = Theme.BgPage;
            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(form);
            form.Show();
            form.BringToFront();
        }

        private void BuildUI()
        {
            this.Text          = "Quản Lý Bán Hàng - Tạp Hoá Phúc Mỹ";
            this.WindowState   = FormWindowState.Maximized;
            this.MinimumSize   = new Size(1100, 650);
            this.BackColor     = Theme.BgPage;
            this.Font          = Theme.FontNormal;
            this.StartPosition = FormStartPosition.CenterScreen;

            // ── TableLayoutPanel: sidebar + content ──────────────
            var tbl = new TableLayoutPanel
            {
                Dock        = DockStyle.Fill,
                ColumnCount = 2,
                RowCount    = 2,
                BackColor   = Theme.BgPage
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            this.Controls.Add(tbl);

            // ── HEADER spans 2 cols ──────────────────────────────
            var pnlHeader = BuildHeader();
            tbl.Controls.Add(pnlHeader, 0, 0);
            tbl.SetColumnSpan(pnlHeader, 2);

            // ── SIDEBAR ──────────────────────────────────────────
            var pnlSide = BuildSidebar();
            tbl.Controls.Add(pnlSide, 0, 1);

            // ── CONTENT ──────────────────────────────────────────
            pnlContent = new Panel
            {
                Dock      = DockStyle.Fill,
                BackColor = Theme.BgPage,
                Padding   = new Padding(10)
            };
            tbl.Controls.Add(pnlContent, 1, 1);
        }

        // ── Header ───────────────────────────────────────────────
        private Panel BuildHeader()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            pnl.Controls.Add(new Label
            {
                Text      = "🛍️   HỆ THỐNG QUẢN LÝ   |   TẠP HOÁ PHÚC MỸ",
                Font      = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = Theme.TextDark,
                Location  = new Point(20, 0),
                Size      = new Size(500, 60),
                TextAlign = ContentAlignment.MiddleLeft
            });

            // Thời gian
            var lblTime = new Label
            {
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Theme.TextMuted,
                Location  = new Point(530, 0),
                Size      = new Size(220, 60),
                TextAlign = ContentAlignment.MiddleLeft
            };
            pnl.Controls.Add(lblTime);
            var tmr = new System.Windows.Forms.Timer { Interval = 1000 };
            tmr.Tick += (s, e) => lblTime.Text = "📅 " + DateTime.Now.ToString("HH:mm:ss  •  dd/MM/yyyy");
            tmr.Start();
            lblTime.Text = "📅 " + DateTime.Now.ToString("HH:mm:ss  •  dd/MM/yyyy");

            // User info (right)
            var lblUser = new Label
            {
                Text      = $"Hi, {NhanVienHienTai.HoTen}   •   {(NhanVienHienTai.IsQuanLy ? "🔒 Admin" : "👤 Staff")}",
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Theme.Primary,
                Dock      = DockStyle.Right,
                Width     = 360,
                TextAlign = ContentAlignment.MiddleRight,
                Padding   = new Padding(0, 0, 20, 0)
            };
            pnl.Controls.Add(lblUser);

            // Bottom border for header
            var line = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Theme.Border };
            pnl.Controls.Add(line);

            return pnl;
        }

        // ── Sidebar ──────────────────────────────────────────────
        private Panel BuildSidebar()
        {
            var pnl = new Panel { Dock = DockStyle.Fill, BackColor = Theme.BgSidebar };

            var items = new[]
            {
                new { Icon = "💰", Text = "Bán Hàng",       Role = "all",      Y = 20  },
                new { Icon = "📦", Text = "Nhập Hàng",      Role = "all",      Y = 68  },
                new { Icon = "📋", Text = "Hàng Hoá",       Role = "all",      Y = 116 },
                new { Icon = "👥", Text = "Quản Lý TK",     Role = "manager",  Y = 164 },
                new { Icon = "🏭", Text = "Nhà Cung Cấp",   Role = "manager",  Y = 212 },
                new { Icon = "👤", Text = "Khách Hàng",     Role = "manager",  Y = 260 },
                new { Icon = "📊", Text = "Báo Cáo",        Role = "manager",  Y = 308 },
                new { Icon = "🚪", Text = "Đăng Xuất",      Role = "all",      Y = 400 },
            };

            foreach (var item in items)
            {
                if (item.Role == "manager" && !NhanVienHienTai.IsQuanLy) continue;

                var btn = new Button
                {
                    Text      = $"      {item.Icon}   {item.Text}",
                    Location  = new Point(10, item.Y),
                    Size      = new Size(190, 44),
                    Font      = new Font("Segoe UI", 9.5f),
                    ForeColor = Theme.TextSide,
                    BackColor = Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor    = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize         = 0;
                btn.FlatAppearance.MouseOverBackColor = Theme.SideHover;
                btn.FlatAppearance.MouseDownBackColor = Theme.SideActive;
                pnl.Controls.Add(btn);

                // Highlight active button (first time or on click)
                if (item.Text == "Bán Hàng") 
                {
                    btn.BackColor = Theme.SideActive;
                    btn.ForeColor = Color.White;
                    _activeBtn = btn;
                }

                // Capture variables for lambda
                var tag  = item.Text;
                var btnRef = btn;
                btn.Click += (s, e) =>
                {
                    switch (tag)
                    {
                        case "Bán Hàng":     MoForm(new frmBanHang(),            btnRef); break;
                        case "Nhập Hàng":    MoForm(new frmNhapHang(),           btnRef); break;
                        case "Hàng Hoá":     MoForm(new frmQuanLyHangHoa(),      btnRef); break;
                        case "Quản Lý TK":   MoForm(new frmQuanLyTaiKhoan(),     btnRef); break;
                        case "Nhà Cung Cấp": MoForm(new frmQuanLyNhaCungCap(),   btnRef); break;
                        case "Khách Hàng":   MoForm(new frmQuanLyKhachHang(),    btnRef); break;
                        case "Báo Cáo":      MoForm(new frmBaoCao(),             btnRef); break;
                        case "Đăng Xuất":    DangXuat(); break;
                    }
                };
            }

            // Version info at bottom
            var lblVer = new Label
            {
                Text = "v2.0 Modern",
                ForeColor = Color.FromArgb(50, 255, 255, 255),
                Font = new Font("Segoe UI", 8),
                Dock = DockStyle.Bottom,
                TextAlign = ContentAlignment.MiddleCenter,
                Height = 30
            };
            pnl.Controls.Add(lblVer);

            return pnl;
        }

        private void DangXuat()
        {
            if (MessageBox.Show("Đăng xuất khỏi hệ thống?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                this.Tag = "Relogin";
                this.Close();
            }
        }
    }
}
