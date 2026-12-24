using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVanDongVien
{
    public partial class FrmNoiDung : Form
    {
        public FrmNoiDung() { InitializeComponent(); }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string ten = txtTen.Text.Trim(), mon = txtMon.Text.Trim();
            if (ten == "")
            {
                MessageBox.Show("Tên nội dung không được để trống");
                txtTen.Focus();
                return;
            }
            Db.Exec("INSERT INTO NoiDungThiDau(TenNoiDung, MonThi) VALUES(@ten, @mon)",
                Db.P("@ten", ten), Db.P("@mon", mon == "" ? null : mon));
            MessageBox.Show("Thêm nội dung thi đấu thành công!");
            Close();
        }
    }
}
