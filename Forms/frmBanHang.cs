using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Helpers;
using PMBH.Models;

namespace PMBH.Forms
{
    public class frmBanHang : Form
    {
        private TextBox       txtMaVach;
        private DataGridView  dgvGio;
        private ComboBox      cboKhach;
        private ComboBox      cboPTTT;
        private Label         lblTong;
        private Label         lblThua;
        private NumericUpDown numTienDua;
        private Panel         pnlScan;
        private Panel         pnlBot;

        private List<ChiTietHoaDonBan> _gio   = new List<ChiTietHoaDonBan>();
        private HoaDonBan              _lastHD;

        public frmBanHang() { BuildUI(); }

        // ─── Load ─────────────────────────────────────────────────
        private void OnLoad(object s, EventArgs e)
        {
            try
            {
                var list = KhachHangDAL.LayDanhSach();
                cboKhach.DataSource    = list;
                cboKhach.DisplayMember = "TenKhachHang";
                cboKhach.ValueMember   = "MaKhachHang";
            }
            catch { }

            dgvGio.Columns.Clear();
            dgvGio.AutoGenerateColumns = false;
            dgvGio.Columns.Add(Col("Mã vạch",    "MaVach",    110));
            dgvGio.Columns.Add(Col("Tên sản phẩm","TenSanPham", -1, true));
            dgvGio.Columns.Add(ColR("Đơn giá (đ)", "GiaBan",   110));
            dgvGio.Columns.Add(ColC("Số lượng",    "SoLuong",  80));
            dgvGio.Columns.Add(ColR("Thành tiền (đ)","ThanhTien",120));
            txtMaVach.Focus();
        }

        static DataGridViewTextBoxColumn Col(string hdr, string prop, int w, bool fill=false)
        {
            var c = new DataGridViewTextBoxColumn { HeaderText=hdr, DataPropertyName=prop };
            if (fill) c.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            else c.Width = w;
            return c;
        }
        static DataGridViewTextBoxColumn ColR(string hdr, string prop, int w)
        {
            var c = Col(hdr, prop, w);
            c.DefaultCellStyle = new DataGridViewCellStyle { Format="N0", Alignment=DataGridViewContentAlignment.MiddleRight };
            return c;
        }
        static DataGridViewTextBoxColumn ColC(string hdr, string prop, int w)
        {
            var c = Col(hdr, prop, w);
            c.DefaultCellStyle = new DataGridViewCellStyle { Alignment=DataGridViewContentAlignment.MiddleCenter };
            return c;
        }

        // ─── Barcode ──────────────────────────────────────────────
        private void txtMaVach_KeyDown(object s, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            { AddToCart(txtMaVach.Text.Trim()); txtMaVach.Clear(); e.SuppressKeyPress = true; }
        }
        private void AddToCart(string mv)
        {
            if (string.IsNullOrEmpty(mv)) return;
            var sp = SanPhamDAL.TimTheoMaVach(mv);
            if (sp == null) { Warn($"Không tìm thấy mã vạch: {mv}"); return; }
            if (sp.SoLuongTon <= 0) { Warn($"Sản phẩm [{sp.TenSanPham}] đã hết hàng!"); return; }

            var ex = _gio.Find(x => x.MaSanPham == sp.MaSanPham);
            if (ex != null)
            {
                if (ex.SoLuong >= sp.SoLuongTon) { Warn($"Tồn kho chỉ còn {sp.SoLuongTon}!"); return; }
                ex.SoLuong++;
            }
            else _gio.Add(new ChiTietHoaDonBan { MaSanPham=sp.MaSanPham, TenSanPham=sp.TenSanPham, GiaBan=sp.GiaBan, SoLuong=1 });
            RefreshCart();
        }

        private void RefreshCart()
        {
            var dt = new DataTable();
            dt.Columns.Add("MaVach"); dt.Columns.Add("TenSanPham");
            dt.Columns.Add("GiaBan",typeof(decimal)); dt.Columns.Add("SoLuong",typeof(int)); dt.Columns.Add("ThanhTien",typeof(decimal));
            decimal tong = 0;
            foreach (var ct in _gio)
            { var sp = SanPhamDAL.LayTheoMa(ct.MaSanPham); dt.Rows.Add(sp?.MaVach??"", ct.TenSanPham, ct.GiaBan, ct.SoLuong, ct.ThanhTien); tong += ct.ThanhTien; }
            dgvGio.DataSource = dt;
            lblTong.Text = $"{tong:N0} đ";
            if (numTienDua.Value < tong) numTienDua.Value = tong;
            CalcChange();
        }

        private void CalcChange()
        {
            decimal t = TongTien();
            decimal d = numTienDua.Value;
            decimal th = d - t;
            lblThua.Text = $"{(th>=0?th:0):N0} đ";
            lblThua.ForeColor = th >= 0 ? Theme.Success : Theme.Danger;
        }
        private decimal TongTien() { decimal t=0; foreach(var c in _gio) t+=c.ThanhTien; return t; }

        private void numTienDua_Changed(object s, EventArgs e) => CalcChange();

        private void dgvGio_CellEndEdit(object s, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex==3 && e.RowIndex>=0 && e.RowIndex<_gio.Count)
            {
                if (int.TryParse(dgvGio.Rows[e.RowIndex].Cells[3].Value?.ToString(), out int sl) && sl>0)
                    _gio[e.RowIndex].SoLuong = sl;
                RefreshCart();
            }
        }

        private void btnXoa_Click(object s, EventArgs e)
        {
            int i = dgvGio.CurrentRow?.Index ?? -1;
            if (i>=0 && i<_gio.Count) { _gio.RemoveAt(i); RefreshCart(); }
        }
        private void btnReset_Click(object s, EventArgs e)
        {
            if (_gio.Count==0 || MessageBox.Show("Xoá toàn bộ giỏ hàng?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            { _gio.Clear(); RefreshCart(); numTienDua.Value=0; txtMaVach.Clear(); txtMaVach.Focus(); }
        }
        private void btnPay_Click(object s, EventArgs e)
        {
            if (_gio.Count==0) { Warn("Giỏ hàng trống!"); return; }
            decimal tong = TongTien(), dua = numTienDua.Value;
            if (dua < tong) { Warn("Tiền khách đưa chưa đủ!"); return; }

            int? maKH = cboKhach.SelectedValue is int v && v>0 ? (int?)v : null;
            var hd = new HoaDonBan
            {
                MaNhanVien=frmMain.NhanVienHienTai.MaNhanVien, TenNhanVien=frmMain.NhanVienHienTai.HoTen,
                MaKhachHang=maKH, TongTien=tong, TienKhachDua=dua, TienThua=dua-tong,
                PhuongThucThanhToan=cboPTTT.Text, ChiTiet=new List<ChiTietHoaDonBan>(_gio)
            };
            int maHD = HoaDonBanDAL.LuuHoaDon(hd);
            if (maHD>0)
            {
                hd.MaHoaDon = maHD; _lastHD = hd;
                if (maKH.HasValue && maKH.Value!=1) KhachHangDAL.CapNhatDiem(maKH.Value,(int)(tong/10000));
                var r = MessageBox.Show($"✅ Thanh toán thành công!\nHoá đơn: #{maHD:D6}\nTổng: {tong:N0} đ\nTiền thừa: {(dua-tong):N0} đ\n\nIn hoá đơn?",
                    "Thành công",MessageBoxButtons.YesNo,MessageBoxIcon.Information);
                if (r==DialogResult.Yes) new PrintHelper(hd).InHoaDon();
                _gio.Clear(); RefreshCart(); numTienDua.Value=0;
                if (cboKhach.Items.Count>0) cboKhach.SelectedIndex=0;
                txtMaVach.Focus();
            }
        }
        private void btnPrint_Click(object s, EventArgs e)
        {
            if (_lastHD!=null) new PrintHelper(_lastHD).InHoaDon();
            else Warn("Chưa có hoá đơn để in!");
        }

        static void Warn(string m) => MessageBox.Show(m,"Thông báo",MessageBoxButtons.OK,MessageBoxIcon.Warning);

        // ─── UI ───────────────────────────────────────────────────
        private void BuildUI()
        {
            this.Font = Theme.FontNormal;
            this.BackColor = Theme.BgPage;

            // Header
            var hdr = new Panel { Dock=DockStyle.Top, Height=44, BackColor=Color.White,
                Padding=new Padding(10,0,10,0) };
            hdr.Paint += (s,e) => e.Graphics.DrawLine(new System.Drawing.Pen(Theme.Border), 0, 43, hdr.Width, 43);
            hdr.Controls.Add(new Label { Text="💰  BÁN HÀNG", Font=new Font("Segoe UI",13,FontStyle.Bold),
                ForeColor=Theme.TextDark, Dock=DockStyle.Left, Width=200, TextAlign=ContentAlignment.MiddleLeft });
            this.Controls.Add(hdr);

            // Scan bar
            pnlScan = new Panel { Dock=DockStyle.Top, Height=62, BackColor=Color.White,
                Padding=new Padding(10,6,10,6) };
            pnlScan.Paint += (s,e) => e.Graphics.DrawLine(new System.Drawing.Pen(Theme.Border),0,61,pnlScan.Width,61);
            BuildScanBar();
            this.Controls.Add(pnlScan);

            // Bottom
            pnlBot = new Panel { Dock=DockStyle.Bottom, Height=116, BackColor=Color.White };
            pnlBot.Paint += (s,e) => e.Graphics.DrawLine(new System.Drawing.Pen(Theme.Border),0,0,pnlBot.Width,0);
            BuildBottom();
            this.Controls.Add(pnlBot);

            // Grid
            dgvGio = new DataGridView { Dock=DockStyle.Fill };
            Theme.StyleGrid(dgvGio);
            dgvGio.BackgroundColor = Theme.BgPage;
            dgvGio.ReadOnly = false;
            dgvGio.CellEndEdit += dgvGio_CellEndEdit;
            this.Controls.Add(dgvGio);

            this.Load += OnLoad;
        }

        private void BuildScanBar()
        {
            // Mã vạch
            pnlScan.Controls.Add(new Label { Text="📷 Mã vạch EAN-13:", ForeColor=Theme.TextMuted,
                Location=new Point(10,4), Size=new Size(140,18), Font=Theme.FontSmall });
            txtMaVach = new TextBox { Location=new Point(10,22), Size=new Size(180,28),
                Font=new Font("Segoe UI",10.5f), BackColor=Color.White, ForeColor=Theme.TextDark, BorderStyle=BorderStyle.FixedSingle };
            txtMaVach.KeyDown += txtMaVach_KeyDown;
            pnlScan.Controls.Add(txtMaVach);

            var btnAdd = Theme.MakeButton("➕ Thêm", Theme.Primary, 198, 22, 80, 28);
            btnAdd.Click += (s,e)=>{ AddToCart(txtMaVach.Text.Trim()); txtMaVach.Clear(); txtMaVach.Focus(); };
            pnlScan.Controls.Add(btnAdd);

            // Khách hàng
            pnlScan.Controls.Add(new Label { Text="Khách hàng:", ForeColor=Theme.TextMuted,
                Location=new Point(294,4), Size=new Size(100,18), Font=Theme.FontSmall });
            cboKhach = new ComboBox { Location=new Point(294,22), Size=new Size(220,28),
                Font=Theme.FontNormal, BackColor=Color.White, ForeColor=Theme.TextDark,
                FlatStyle=FlatStyle.Flat, DropDownStyle=ComboBoxStyle.DropDownList };
            pnlScan.Controls.Add(cboKhach);

            // Thanh toán
            pnlScan.Controls.Add(new Label { Text="Phương thức:", ForeColor=Theme.TextMuted,
                Location=new Point(528,4), Size=new Size(100,18), Font=Theme.FontSmall });
            cboPTTT = new ComboBox { Location=new Point(528,22), Size=new Size(150,28),
                Font=Theme.FontNormal, BackColor=Color.White, ForeColor=Theme.TextDark,
                FlatStyle=FlatStyle.Flat, DropDownStyle=ComboBoxStyle.DropDownList };
            cboPTTT.Items.AddRange(new object[]{"Tiền mặt","Chuyển khoản","Thẻ tín dụng"});
            cboPTTT.SelectedIndex=0;
            pnlScan.Controls.Add(cboPTTT);
        }

        private void BuildBottom()
        {
            // Tổng tiền
            pnlBot.Controls.Add(new Label { Text="TỔNG TIỀN:", Font=new Font("Segoe UI",10,FontStyle.Bold),
                ForeColor=Theme.TextDark, Location=new Point(14,10), Size=new Size(110,26) });
            lblTong = new Label { Text="0 đ", Font=new Font("Segoe UI",16,FontStyle.Bold),
                ForeColor=Theme.Primary, Location=new Point(128,5), Size=new Size(240,36) };
            pnlBot.Controls.Add(lblTong);

            // Tiền đưa
            pnlBot.Controls.Add(new Label { Text="Tiền khách đưa:", ForeColor=Theme.TextMuted,
                Location=new Point(14,52), Size=new Size(130,22), Font=Theme.FontNormal });
            numTienDua = new NumericUpDown { Location=new Point(148,49), Size=new Size(180,28),
                Font=new Font("Segoe UI",11), BackColor=Color.White, ForeColor=Theme.TextDark,
                Maximum=100000000, ThousandsSeparator=true, DecimalPlaces=0 };
            numTienDua.ValueChanged += numTienDua_Changed;
            pnlBot.Controls.Add(numTienDua);

            // Tiền thừa
            pnlBot.Controls.Add(new Label { Text="Tiền thừa:", ForeColor=Theme.TextMuted,
                Location=new Point(340,52), Size=new Size(80,22), Font=Theme.FontNormal });
            lblThua = new Label { Text="0 đ", Font=new Font("Segoe UI",13,FontStyle.Bold),
                ForeColor=Theme.Success, Location=new Point(424,47), Size=new Size(200,32) };
            pnlBot.Controls.Add(lblThua);

            // Buttons
            int bx = 14, by = 80;
            var b1 = Theme.MakeButton("🗑 Xoá dòng",   Theme.Danger,   bx,     by, 130, 32); b1.Click += btnXoa_Click;
            var b2 = Theme.MakeSecondaryButton("🔄 Làm mới HĐ", bx+138, by, 130, 32); b2.Click += btnReset_Click;
            var b3 = Theme.MakeButton("🖨 In hoá đơn",  Theme.Info,     bx+276, by, 130, 32); b3.Click += btnPrint_Click;
            var b4 = Theme.MakeButton("✅ THANH TOÁN",  Theme.Success,  bx+414, by, 160, 32); b4.Click += btnPay_Click;
            b4.Font = new Font("Segoe UI",10,FontStyle.Bold);
            foreach (var b in new[]{b1,b2,b3,b4}) pnlBot.Controls.Add(b);
        }
    }
}
