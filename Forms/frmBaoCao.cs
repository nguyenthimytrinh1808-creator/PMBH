using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using PMBH.DAL;
using PMBH.Helpers;

namespace PMBH.Forms
{
    public class frmBaoCao : Form
    {
        public frmBaoCao() { BuildUI(); }

        private void OnLoad(object s, EventArgs e)
        {
            dtpTuNgay.Value  = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiDoanhThu();
            TaiTonKho();
            TaiBanChay();
        }

        private void TaiDoanhThu()
        {
            var dt = BaoCaoDAL.DoanhThuTheoNgay(dtpTuNgay.Value, dtpDenNgay.Value);
            dgvDoanhThu.DataSource = dt;
            decimal tong = BaoCaoDAL.TongDoanhThu(dtpTuNgay.Value, dtpDenNgay.Value);
            int soHD     = BaoCaoDAL.TongHoaDon(dtpTuNgay.Value, dtpDenNgay.Value);
            lblTongDT.Text = $"Tổng doanh thu: {tong:N0} đ  |  Số hoá đơn: {soHD}  |  Trung bình/HĐ: {(soHD > 0 ? tong/soHD : 0):N0} đ";
            VeChart(dt);
        }

        private void VeChart(DataTable dt)
        {
            chartDoanhThu.Series.Clear();
            chartDoanhThu.ChartAreas[0].BackColor = Color.White;
            chartDoanhThu.ChartAreas[0].AxisX.LabelStyle.ForeColor = Theme.TextMuted;
            chartDoanhThu.ChartAreas[0].AxisY.LabelStyle.ForeColor = Theme.TextMuted;
            chartDoanhThu.ChartAreas[0].AxisX.LineColor = Theme.Border;
            chartDoanhThu.ChartAreas[0].AxisY.LineColor = Theme.Border;
            chartDoanhThu.ChartAreas[0].AxisX.MajorGrid.LineColor = Theme.GridAlt;
            chartDoanhThu.ChartAreas[0].AxisY.MajorGrid.LineColor = Theme.GridAlt;

            var series = new Series("Doanh thu")
            {
                ChartType = SeriesChartType.Column,
                Color = Theme.Primary,
                BorderColor = Theme.Primary,
                BorderWidth = 1
            };
            foreach (DataRow row in dt.Rows)
            {
                string label = Convert.ToDateTime(row["Ngay"]).ToString("dd/MM");
                decimal val  = Convert.ToDecimal(row["TongDoanhThu"]);
                series.Points.AddXY(label, val);
            }
            chartDoanhThu.Series.Add(series);
        }

        private void TaiTonKho()
        {
            var dt = BaoCaoDAL.TonKho();
            dgvTonKho.DataSource = dt;
            long tongGiaTri = 0;
            foreach (DataRow r in dt.Rows) tongGiaTri += Convert.ToInt64(r["GiaTriTon"]);
            lblTonKho.Text = $"Tổng giá trị tồn kho: {tongGiaTri:N0} đ  |  Số loại SP: {dt.Rows.Count}";
        }

        private void TaiBanChay()
        {
            var dt = BaoCaoDAL.SanPhamBanChay(dtpTuNgay.Value, dtpDenNgay.Value, 15);
            dgvBanChay.DataSource = dt;
        }

        private void btnLoc_Click(object s, EventArgs e)
        {
            if (dtpTuNgay.Value > dtpDenNgay.Value)
            { MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            TaiDoanhThu(); TaiBanChay();
        }

        private void btnNamNay_Click(object s, EventArgs e)
        {
            dtpTuNgay.Value  = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;
            TaiDoanhThu(); TaiBanChay();
            var dt = BaoCaoDAL.DoanhThuTheoThang(DateTime.Today.Year);
            chartDoanhThu.Series.Clear();
            var series = new Series("Doanh thu theo tháng") { ChartType = SeriesChartType.Column, Color = Theme.Info };
            for (int i = 1; i <= 12; i++)
            {
                decimal val = 0;
                foreach (DataRow row in dt.Rows) if (Convert.ToInt32(row["Thang"]) == i) { val = Convert.ToDecimal(row["TongDoanhThu"]); break; }
                series.Points.AddXY($"T{i}", val);
            }
            chartDoanhThu.Series.Add(series);
        }

        private void BuildUI()
        {
            this.SuspendLayout();
            this.BackColor = Theme.BgPage; this.Font = Theme.FontNormal;
            this.Size = new Size(1100, 700);

            var hdr = new Panel { Dock = DockStyle.Top, Height = 44, BackColor = Color.White };
            hdr.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 43, hdr.Width, 43);
            hdr.Controls.Add(new Label { Text = "📊  BÁO CÁO KINH DOANH", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = Theme.TextDark, Dock = DockStyle.Left, Width = 300, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0) });
            this.Controls.Add(hdr);

            // Filter
            var pnlF = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White, Padding = new Padding(10) };
            pnlF.Paint += (s, e) => e.Graphics.DrawLine(new Pen(Theme.Border), 0, 55, pnlF.Width, 55);
            pnlF.Controls.Add(new Label { Text = "Từ ngày:", ForeColor = Theme.TextMuted, Location = new Point(15, 18), AutoSize = true });
            dtpTuNgay = new DateTimePicker { Location = new Point(80, 15), Size = new Size(130, 26), Format = DateTimePickerFormat.Short };
            pnlF.Controls.Add(dtpTuNgay);
            pnlF.Controls.Add(new Label { Text = "đến", ForeColor = Theme.TextMuted, Location = new Point(215, 18), AutoSize = true });
            dtpDenNgay = new DateTimePicker { Location = new Point(250, 15), Size = new Size(130, 26), Format = DateTimePickerFormat.Short };
            pnlF.Controls.Add(dtpDenNgay);
            var btnLoc = Theme.MakeButton("🔍 Lọc dữ liệu", Theme.Primary, 395, 15, 110, 28);
            btnLoc.Click += btnLoc_Click; pnlF.Controls.Add(btnLoc);
            var btnYear = Theme.MakeSecondaryButton("📅 Cả năm nay", 510, 15, 110, 28);
            btnYear.Click += btnNamNay_Click; pnlF.Controls.Add(btnYear);
            this.Controls.Add(pnlF);

            var tab = new TabControl { Dock = DockStyle.Fill, Font = Theme.FontNormal };
            this.Controls.Add(tab);

            // Tab 1
            var t1 = new TabPage { Text = "📈 Doanh Thu", BackColor = Color.White };
            tab.TabPages.Add(t1);
            lblTongDT = new Label { Dock = DockStyle.Top, Height = 36, ForeColor = Theme.Primary, Font = Theme.FontHeader, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), BackColor = Theme.BgPage };
            t1.Controls.Add(lblTongDT);
            chartDoanhThu = new Chart { Height = 280, Dock = DockStyle.Top, BackColor = Color.White };
            chartDoanhThu.ChartAreas.Add(new ChartArea("main"));
            t1.Controls.Add(chartDoanhThu);
            dgvDoanhThu = new DataGridView { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            Theme.StyleGrid(dgvDoanhThu); t1.Controls.Add(dgvDoanhThu);

            // Tab 2
            var t2 = new TabPage { Text = "📦 Tồn Kho", BackColor = Color.White };
            tab.TabPages.Add(t2);
            lblTonKho = new Label { Dock = DockStyle.Top, Height = 36, ForeColor = Theme.Success, Font = Theme.FontHeader, TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(10, 0, 0, 0), BackColor = Theme.BgPage };
            t2.Controls.Add(lblTonKho);
            dgvTonKho = new DataGridView { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            Theme.StyleGrid(dgvTonKho); t2.Controls.Add(dgvTonKho);

            // Tab 3
            var t3 = new TabPage { Text = "🏆 Bán Chạy", BackColor = Color.White };
            tab.TabPages.Add(t3);
            dgvBanChay = new DataGridView { Dock = DockStyle.Fill, BorderStyle = BorderStyle.None };
            Theme.StyleGrid(dgvBanChay); t3.Controls.Add(dgvBanChay);

            this.Load += OnLoad;
            this.ResumeLayout(false);
        }

        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Label lblTongDT, lblTonKho;
        private DataGridView dgvDoanhThu, dgvTonKho, dgvBanChay;
        private Chart chartDoanhThu;
    }
}
