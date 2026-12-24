using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVanDongVien
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ThreadException += (s, e) => MessageBox.Show(e.Exception.Message, "Lỗi");
            Application.Run(new FrmMain());
        }
    }
}
