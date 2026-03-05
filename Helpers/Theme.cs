using System.Drawing;

namespace PMBH.Helpers
{
    /// <summary>Modern Slate & Azure Theme - Sáng, Hiện đại, Sang trọng</summary>
    public static class Theme
    {
        // ── Backgrounds ──────────────────────────────────────────
        public static Color BgPage    = Color.FromArgb(248, 250, 252); // Xám cực nhẹ (Slate 50)
        public static Color BgCard    = Color.White;                    // Card trắng tinh
        public static Color BgSidebar = Color.FromArgb(15, 23, 42);    // Navy (Slate 900)
        public static Color BgHeader  = Color.White;                    // Header trắng

        // ── Accent colors ─────────────────────────────────────────
        public static Color Primary   = Color.FromArgb(37, 99, 235);   // Blue (Blue 600)
        public static Color Success   = Color.FromArgb(16, 185, 129);  // Green (Emerald 500)
        public static Color Danger    = Color.FromArgb(239, 68, 68);    // Red (Red 500)
        public static Color Warning   = Color.FromArgb(245, 158, 11);   // Orange (Amber 500)
        public static Color Info      = Color.FromArgb(6, 182, 212);    // Cyan (Cyan 500)

        // ── Text ──────────────────────────────────────────────────
        public static Color TextDark   = Color.FromArgb(30, 41, 59);    // Slate 800
        public static Color TextMuted  = Color.FromArgb(100, 116, 139); // Slate 500
        public static Color TextLight  = Color.White;
        public static Color TextSide   = Color.FromArgb(148, 163, 184); // Slate 400

        // ── Grid ──────────────────────────────────────────────────
        public static Color GridHeader = Color.FromArgb(241, 245, 249); // Xám nhạt cho header (Slate 100)
        public static Color GridAlt    = Color.FromArgb(249, 250, 251); // Dòng xen kẽ cực nhạt
        public static Color GridBorder = Color.FromArgb(226, 232, 240); // Slate 200

        // ── Border ────────────────────────────────────────────────
        public static Color Border = Color.FromArgb(226, 232, 240); // Slate 200

        // ── Sidebar menu highlight ────────────────────────────────
        public static Color SideHover  = Color.FromArgb(30, 41, 59);    // Slate 800
        public static Color SideActive = Color.FromArgb(37, 99, 235);   // Blue 600

        // ── Fonts ─────────────────────────────────────────────────
        public static Font FontTitle    = new Font("Segoe UI", 16f, FontStyle.Bold);
        public static Font FontHeader   = new Font("Segoe UI", 10f, FontStyle.Bold);
        public static Font FontNormal   = new Font("Segoe UI", 10f);
        public static Font FontSmall    = new Font("Segoe UI", 9f);
        public static Font FontBig      = new Font("Segoe UI", 14f, FontStyle.Bold);

        // ── Helper: style DataGridView ───────────────────────────
        public static void StyleGrid(System.Windows.Forms.DataGridView g)
        {
            g.BackgroundColor          = Color.White;
            g.GridColor                = GridBorder;
            g.BorderStyle              = System.Windows.Forms.BorderStyle.None;
            g.SelectionMode            = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            g.AllowUserToAddRows       = false;
            g.RowHeadersVisible        = false;
            g.EnableHeadersVisualStyles= false;
            g.ColumnHeadersHeight      = 45;
            g.CellBorderStyle          = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;

            g.DefaultCellStyle.BackColor          = Color.White;
            g.DefaultCellStyle.ForeColor          = TextDark;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(239, 246, 255);
            g.DefaultCellStyle.SelectionForeColor = Primary;
            g.DefaultCellStyle.Font               = FontNormal;
            g.DefaultCellStyle.Padding            = new System.Windows.Forms.Padding(10, 0, 10, 0);

            g.ColumnHeadersDefaultCellStyle.BackColor = GridHeader;
            g.ColumnHeadersDefaultCellStyle.ForeColor = TextDark;
            g.ColumnHeadersDefaultCellStyle.Font      = FontHeader;
            g.ColumnHeadersDefaultCellStyle.Padding   = new System.Windows.Forms.Padding(10, 0, 10, 0);
            g.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;

            g.AlternatingRowsDefaultCellStyle.BackColor = GridAlt;
            g.RowTemplate.Height = 40;
        }

        // ── Helper: create secondary button ──────────────────────
        public static System.Windows.Forms.Button MakeSecondaryButton(
            string text, int x, int y, int w = 120, int h = 36)
        {
            var btn = new System.Windows.Forms.Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = TextDark,
                BackColor = Color.White,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor    = System.Windows.Forms.Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderColor = Border;
            return btn;
        }

        // ── Helper: create styled button ─────────────────────────
        public static System.Windows.Forms.Button MakeButton(
            string text, Color bg, int x, int y, int w = 120, int h = 36)
        {
            var btn = new System.Windows.Forms.Button
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                Font      = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = bg,
                FlatStyle = System.Windows.Forms.FlatStyle.Flat,
                Cursor    = System.Windows.Forms.Cursors.Hand,
                TextAlign = ContentAlignment.MiddleCenter
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ── Helper: styled TextBox ────────────────────────────────
        public static void StyleTextBox(System.Windows.Forms.TextBox tb)
        {
            tb.BackColor   = Color.White;
            tb.ForeColor   = TextDark;
            tb.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tb.Font        = FontNormal;
        }

        // ── Helper: styled Label ──────────────────────────────────
        public static System.Windows.Forms.Label MakeLabel(
            string text, int x, int y, int w = 200, int h = 22,
            FontStyle fs = FontStyle.Regular, Color? color = null)
        {
            return new System.Windows.Forms.Label
            {
                Text      = text,
                Location  = new Point(x, y),
                Size      = new Size(w, h),
                Font      = new Font("Segoe UI", 10f, fs),
                ForeColor = color ?? TextMuted
            };
        }
    }
}
