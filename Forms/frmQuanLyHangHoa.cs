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
    public class frmQuanLyHangHoa : Form
    {
        private DataGridView  dgv;
        private TextBox  txtSearch, txtMaVach, txtTen, txtDanhMuc, txtDonVi, txtMoTa;
        private NumericUpDown numGiaBan, numGiaNhap, numSL;
        private ComboBox     cboNCC;
        private Label        lblStatus, lblErr;
        private List<SanPham> _list = new List<SanPham>();
        private SanPham       _sel;

        public frmQuanLyHangHoa() { BuildUI(); }

        private void OnLoad(object s, EventArgs e) { LoadNCC(); Reload(); }

        private void Reload(string q = null)
        {
            _list = SanPhamDAL.LayDanhSach(q);
            var dt = new DataTable();
            dt.Columns.Add("Mã vạch"); dt.Columns.Add("Tên sản phẩm"); dt.Columns.Add("Danh mục");
            dt.Columns.Add("Giá bán",typeof(decimal)); dt.Columns.Add("Giá nhập",typeof(decimal));
            dt.Columns.Add("Tồn kho",typeof(int)); dt.Columns.Add("Đơn vị"); dt.Columns.Add("Tình trạng");
            foreach (var sp in _list)
                dt.Rows.Add(sp.MaVach, sp.TenSanPham, sp.DanhMuc, sp.GiaBan, sp.GiaNhap, sp.SoLuongTon, sp.DonVi,
                            sp.SoLuongTon<=10 ? "⚠ Sắp hết" : "✅ Đủ hàng");
            dgv.DataSource = dt;
            // Tô màu hàng sắp hết
            foreach (DataGridViewRow r in dgv.Rows)
            {
                bool saphet = Convert.ToInt32(r.Cells[5].Value) <= 10;
                if (saphet) { r.DefaultCellStyle.BackColor=Color.FromArgb(255,237,237); r.DefaultCellStyle.ForeColor=Color.FromArgb(180,30,30); }
            }
            lblStatus.Text = $"Tổng: {_list.Count} sản phẩm  |  Sắp hết: {_list.FindAll(x=>x.SoLuongTon<=10).Count}";
        }

        private void LoadNCC()
        {
            var list = NhaCungCapDAL.LayDanhSach();
            cboNCC.DataSource = null;
            cboNCC.Items.Clear();
            cboNCC.Items.Add(new NhaCungCap { MaNhaCungCap=0, TenNhaCungCap="(Không)" });
            foreach (var n in list) cboNCC.Items.Add(n);
            cboNCC.DisplayMember = "TenNhaCungCap";
            cboNCC.ValueMember   = "MaNhaCungCap";
            cboNCC.SelectedIndex = 0;
        }

        private void dgv_SelChanged(object s, EventArgs e)
        {
            int i = dgv.CurrentRow?.Index ?? -1;
            if (i<0||i>=_list.Count) return;
            _sel = _list[i];
            txtMaVach.Text=_sel.MaVach; txtTen.Text=_sel.TenSanPham; txtDanhMuc.Text=_sel.DanhMuc;
            numGiaBan.Value=_sel.GiaBan; numGiaNhap.Value=_sel.GiaNhap; numSL.Value=_sel.SoLuongTon;
            txtDonVi.Text=_sel.DonVi; txtMoTa.Text=_sel.MoTa; lblErr.Visible=false;
        }

        private SanPham GetForm() => new SanPham
        {
            MaVach=txtMaVach.Text.Trim(), TenSanPham=txtTen.Text.Trim(), DanhMuc=txtDanhMuc.Text.Trim(),
            GiaBan=numGiaBan.Value, GiaNhap=numGiaNhap.Value, SoLuongTon=(int)numSL.Value,
            DonVi=txtDonVi.Text.Trim(), MoTa=txtMoTa.Text.Trim(),
            MaNhaCungCap=(cboNCC.SelectedItem is NhaCungCap nc && nc.MaNhaCungCap>0)?(int?)nc.MaNhaCungCap:null
        };

        private bool Val(out string e) { e=""; if(string.IsNullOrEmpty(txtMaVach.Text.Trim())){e="Nhập mã vạch!";return false;} if(string.IsNullOrEmpty(txtTen.Text.Trim())){e="Nhập tên!";return false;} if(numGiaBan.Value<=0){e="Giá bán >0!";return false;} return true; }
        private void Err(string m){lblErr.Text=m;lblErr.Visible=true;}
        private void Clear(){txtMaVach.Clear();txtTen.Clear();txtDanhMuc.Text="Khác";numGiaBan.Value=0;numGiaNhap.Value=0;numSL.Value=0;txtDonVi.Text="Cái";txtMoTa.Clear();lblErr.Visible=false;_sel=null;}

        private void btnThem_Click(object s, EventArgs e)
        {
            if(!Val(out string er)){Err(er);return;}
            if(SanPhamDAL.KiemTraMaVach(txtMaVach.Text.Trim())){Err("Mã vạch đã tồn tại!");return;}
            if(SanPhamDAL.Them(GetForm())){MessageBox.Show("Thêm thành công!","OK",MessageBoxButtons.OK,MessageBoxIcon.Information);Clear();Reload();}
        }
        private void btnSua_Click(object s, EventArgs e)
        {
            if(_sel==null){Err("Chọn sản phẩm!");return;}
            if(!Val(out string er)){Err(er);return;}
            if(SanPhamDAL.KiemTraMaVach(txtMaVach.Text.Trim(),_sel.MaSanPham)){Err("Mã vạch trùng!");return;}
            var sp=GetForm(); sp.MaSanPham=_sel.MaSanPham;
            if(SanPhamDAL.Sua(sp)){MessageBox.Show("Cập nhật thành công!","OK",MessageBoxButtons.OK,MessageBoxIcon.Information);Clear();Reload();}
        }
        private void btnXoa_Click(object s, EventArgs e)
        {
            if(_sel==null){Err("Chọn sản phẩm!");return;}
            if(MessageBox.Show($"Xoá [{_sel.TenSanPham}]?","Xác nhận",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)
                if(SanPhamDAL.Xoa(_sel.MaSanPham)){Clear();Reload();}
        }

        private void BuildUI()
        {
            this.Font=Theme.FontNormal; this.BackColor=Theme.BgPage;
            this.Size = new Size(1100, 700);

            // Header
            var hdr=new Panel{Dock=DockStyle.Top,Height=44,BackColor=Color.White,Padding=new Padding(10,0,10,0)};
            hdr.Paint+=(s,e)=>e.Graphics.DrawLine(new System.Drawing.Pen(Theme.Border),0,43,hdr.Width,43);
            hdr.Controls.Add(new Label{Text="📋  QUẢN LÝ HÀNG HOÁ",Font=new Font("Segoe UI",12,FontStyle.Bold),ForeColor=Theme.TextDark,Dock=DockStyle.Left,Width=280,TextAlign=ContentAlignment.MiddleLeft});
            
            // Search box
            var pnlS=new Panel{Dock=DockStyle.Right,Width=280,Padding=new Padding(0,8,0,8)};
            txtSearch=new TextBox{Dock=DockStyle.Fill,Font=Theme.FontNormal,BackColor=Color.White,ForeColor=Theme.TextDark,BorderStyle=BorderStyle.FixedSingle};
            txtSearch.TextChanged+=(s,e)=>Reload(txtSearch.Text.Trim());
            var ph=new Label{Text="🔍 Tìm kiếm...",Font=Theme.FontNormal,ForeColor=Color.LightGray,Location=new Point(3,1),AutoSize=true};
            txtSearch.Enter+=(s,e)=>ph.Visible=false; txtSearch.Leave+=(s,e)=>ph.Visible=string.IsNullOrEmpty(txtSearch.Text);
            pnlS.Controls.Add(txtSearch); pnlS.Controls.Add(ph);
            hdr.Controls.Add(pnlS);
            this.Controls.Add(hdr);

            // Split
            var split=new SplitContainer{Dock=DockStyle.Fill,BackColor=Theme.BgPage,Panel1MinSize=400,Panel2MinSize=320};
            this.Controls.Add(split);
            
            // Safe SplitterDistance
            this.Load += (s, e) => {
                try { split.SplitterDistance = (int)(split.Width * 0.7); } catch { }
            };

            // Left: Grid + status bar
            lblStatus=new Label{Dock=DockStyle.Bottom,Height=26,ForeColor=Theme.TextMuted,Font=Theme.FontSmall,TextAlign=ContentAlignment.MiddleLeft,Padding=new Padding(6,0,0,0),BackColor=Color.White};
            split.Panel1.Controls.Add(lblStatus);
            dgv=new DataGridView{Dock=DockStyle.Fill, BorderStyle = BorderStyle.None};
            Theme.StyleGrid(dgv); dgv.ReadOnly=true; dgv.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionChanged+=dgv_SelChanged;
            split.Panel1.Controls.Add(dgv);

            // Right: Form nhập
            var card=new Panel{Dock=DockStyle.Fill,BackColor=Color.White,Padding=new Padding(24)};
            card.Paint+=(s,e)=>e.Graphics.DrawLine(new System.Drawing.Pen(Theme.Border),0,0,0,card.Height);
            split.Panel2.Controls.Add(card);

            card.Controls.Add(new Label{Text="📊 THÔNG TIN SẢN PHẨM",Font=Theme.FontHeader,ForeColor=Theme.Primary,Location=new Point(24,15),Size=new Size(280,24)});

            int y=55;
            void Row(string l,Control ctrl,int h=28){
                card.Controls.Add(new Label{Text=l,ForeColor=Theme.TextMuted,Location=new Point(24,y),Size=new Size(280,18),Font=Theme.FontSmall});
                ctrl.Location=new Point(24,y+20); ctrl.Width=280; ctrl.Height=h;
                if(ctrl is TextBox tb){tb.BackColor=Color.White;tb.ForeColor=Theme.TextDark;tb.BorderStyle=BorderStyle.FixedSingle;tb.Font=Theme.FontNormal;}
                if(ctrl is NumericUpDown nd){nd.BackColor=Color.White;nd.ForeColor=Theme.TextDark;nd.Font=Theme.FontNormal;}
                card.Controls.Add(ctrl); y+=55;
            }
            txtMaVach=new TextBox(); Row("Mã vạch (EAN-13):",txtMaVach);
            txtTen=new TextBox(); Row("Tên sản phẩm:",txtTen);
            txtDanhMuc=new TextBox{Text="Khác"}; Row("Danh mục:",txtDanhMuc);
            numGiaBan=new NumericUpDown{Maximum=99999999,ThousandsSeparator=true}; Row("Giá bán (đ):",numGiaBan);
            numGiaNhap=new NumericUpDown{Maximum=99999999,ThousandsSeparator=true}; Row("Giá nhập (đ):",numGiaNhap);
            numSL=new NumericUpDown{Maximum=999999}; Row("Số lượng tồn:",numSL);
            txtDonVi=new TextBox{Text="Cái"}; Row("Đơn vị:",txtDonVi);

            card.Controls.Add(new Label{Text="Nhà cung cấp:",ForeColor=Theme.TextMuted,Location=new Point(24,y),Size=new Size(280,18),Font=Theme.FontSmall});
            cboNCC=new ComboBox{Location=new Point(24,y+20),Size=new Size(280,28),Font=Theme.FontNormal,BackColor=Color.White,ForeColor=Theme.TextDark,FlatStyle=FlatStyle.Flat,DropDownStyle=ComboBoxStyle.DropDownList};
            card.Controls.Add(cboNCC); y+=55;

            card.Controls.Add(new Label{Text="Mô tả:",ForeColor=Theme.TextMuted,Location=new Point(24,y),Size=new Size(280,18),Font=Theme.FontSmall});
            txtMoTa=new TextBox{Multiline=true,Location=new Point(24,y+20),Size=new Size(280,52),BackColor=Color.White,ForeColor=Theme.TextDark,BorderStyle=BorderStyle.FixedSingle,Font=Theme.FontNormal};
            card.Controls.Add(txtMoTa); y+=85;

            lblErr=new Label{ForeColor=Theme.Danger,Location=new Point(24,y),Size=new Size(280,24),Visible=false,Font=Theme.FontSmall}; card.Controls.Add(lblErr); y+=30;

            // Buttons
            var b1=Theme.MakeButton("➕ Thêm",Theme.Success, 24, y, 75, 36); b1.Click+=btnThem_Click; card.Controls.Add(b1);
            var b2=Theme.MakeButton("✏ Sửa",Theme.Primary, 105, y, 75, 36); b2.Click+=btnSua_Click; card.Controls.Add(b2);
            var b3=Theme.MakeButton("🗑 Xoá",Theme.Danger, 185, y, 75, 36); b3.Click+=btnXoa_Click; card.Controls.Add(b3); y+=45;
            var b4=Theme.MakeSecondaryButton("🔄 Làm mới form", 24, y, 237, 32); b4.Click+=(s,e)=>Clear(); card.Controls.Add(b4);

            this.Load+=OnLoad;
            this.ResumeLayout(false);
        }
    }
}
