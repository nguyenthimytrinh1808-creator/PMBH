using System;
using System.Windows.Forms;
using PMBH.DAL;
using PMBH.Forms;

namespace PMBH
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Test database connection at startup
            if (!DatabaseHelper.TestConnection())
            {
                var result = MessageBox.Show(
                    "⚠ Không thể kết nối đến SQL Server!\n\n" +
                    "Chuỗi kết nối hiện tại:\n" + DatabaseHelper.ConnectionString + "\n\n" +
                    "Vẫn muốn tiếp tục?",
                    "Lỗi kết nối Database",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.No)
                    return;
            }

            // Session loop
            while (true)
            {
                var loginFrm = new frmDangNhap();
                if (loginFrm.ShowDialog() == DialogResult.OK && loginFrm.NhanVienDangNhap != null)
                {
                    var main = new frmMain(loginFrm.NhanVienDangNhap);
                    Application.Run(main);
                    
                    // If the form exits without a specific request to stop, break.
                    // Using DialogResult is a common trick, but here we just check if it was a manual exit.
                    if (main.Tag?.ToString() != "Relogin") break;
                }
                else break;
            }
        }
    }
}
