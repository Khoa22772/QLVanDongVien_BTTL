using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVanDongVien
{
    public partial class FrmHuyChuong : Form
    {
        public FrmHuyChuong() { InitializeComponent(); }

        private void FrmHuyChuong_Load(object sender, EventArgs e)
        {
            Nap(cboVDV, "SELECT MaVDV, TenVDV, QuocGia FROM VanDongVien ORDER BY TenVDV", "TenVDV", "MaVDV");
            Nap(cboND, "SELECT MaNoiDung, TenNoiDung, MonThi FROM NoiDungThiDau ORDER BY TenNoiDung", "TenNoiDung", "MaNoiDung");
            cboLoai.Items.AddRange(new object[] { "Vàng", "Bạc", "Đồng" });
            cboVDV.SelectedIndex = -1;
            cboND.SelectedIndex = -1;
            cboVDV_Changed(null, null);
            cboND_Changed(null, null);
        }

        private void Nap(ComboBox cbo, string sql, string hienThi, string giaTri)
        {
            cbo.DisplayMember = hienThi;
            cbo.ValueMember = giaTri;
            cbo.DataSource = Db.Query(sql);
        }

        private void cboVDV_Changed(object sender, EventArgs e)
        {
            var r = cboVDV.SelectedItem as DataRowView;
            txtQuocTich.Text = r == null ? "" : r["QuocGia"].ToString();
        }

        private void cboND_Changed(object sender, EventArgs e)
        {
            var r = cboND.SelectedItem as DataRowView;
            txtMonThi.Text = r == null ? "" : r["MonThi"].ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (cboVDV.SelectedValue == null || cboND.SelectedValue == null || cboLoai.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn đủ vận động viên, nội dung thi đấu và huy chương");
                return;
            }
            if (Db.Dem("SELECT COUNT(*) FROM HuyChuong WHERE MaVDV = @v AND MaNoiDung = @n",
                Db.P("@v", cboVDV.SelectedValue), Db.P("@n", cboND.SelectedValue)) > 0)
            {
                MessageBox.Show("Vận động viên này đã có huy chương ở nội dung thi đấu này!");
                return;
            }
            Db.Exec("INSERT INTO HuyChuong(MaVDV, MaNoiDung, LoaiHuyChuong) VALUES(@v, @n, @l)",
                Db.P("@v", cboVDV.SelectedValue), Db.P("@n", cboND.SelectedValue), Db.P("@l", cboLoai.Text));
            MessageBox.Show("Ghi nhận huy chương thành công!");
        }
    }
}