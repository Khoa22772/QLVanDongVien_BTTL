using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVanDongVien
{
    public partial class FrmVDV : Form
    {
        public FrmVDV() { InitializeComponent(); }

        private void FrmVDV_Load(object sender, EventArgs e)
        {
            cboQG.Items.AddRange(Db.QuocGia);
            TaiDanhSach();
            dgvVDV.CellClick += dgvVDV_CellClick;
        }

        private void TaiDanhSach()
        {
            dgvVDV.DataSource = Db.Query(@"SELECT MaVDV AS [Mã VĐV], TenVDV AS [Họ tên],
                CASE WHEN GioiTinh = 1 THEN N'Nam' ELSE N'Nữ' END AS [Giới tính], QuocGia AS [Quốc gia]
                FROM VanDongVien ORDER BY MaVDV");
        }

        private void dgvVDV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvVDV.Rows[e.RowIndex];
            txtMa.Text = r.Cells[0].Value.ToString();
            txtTen.Text = r.Cells[1].Value.ToString();
            radNam.Checked = r.Cells[2].Value.ToString() == "Nam";
            radNu.Checked = !radNam.Checked;
            cboQG.SelectedItem = r.Cells[3].Value.ToString();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim(), ten = txtTen.Text.Trim();
            if (ma == "") { MessageBox.Show("Mã VĐV không được để trống"); txtMa.Focus(); return; }
            if (ten == "") { MessageBox.Show("Tên VĐV không được để trống"); txtTen.Focus(); return; }
            if (cboQG.SelectedIndex < 0) { MessageBox.Show("Vui lòng chọn quốc gia"); return; }

            bool daCo = Db.Dem("SELECT COUNT(*) FROM VanDongVien WHERE MaVDV = @ma", Db.P("@ma", ma)) > 0;
            string sql = daCo
                ? "UPDATE VanDongVien SET TenVDV = @ten, GioiTinh = @gt, QuocGia = @qg WHERE MaVDV = @ma"
                : "INSERT INTO VanDongVien(MaVDV, TenVDV, GioiTinh, QuocGia) VALUES(@ma, @ten, @gt, @qg)";
            Db.Exec(sql, Db.P("@ma", ma), Db.P("@ten", ten), Db.P("@gt", radNam.Checked), Db.P("@qg", cboQG.Text));
            MessageBox.Show(daCo ? "Cập nhật vận động viên thành công!" : "Thêm mới vận động viên thành công!");
            TaiDanhSach();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMa.Text.Trim();
            if (ma == "" || Db.Dem("SELECT COUNT(*) FROM VanDongVien WHERE MaVDV = @ma", Db.P("@ma", ma)) == 0)
            {
                MessageBox.Show("Không tìm thấy vận động viên cần xóa");
                return;
            }
            bool coHuyChuong = Db.Dem("SELECT COUNT(*) FROM HuyChuong WHERE MaVDV = @ma", Db.P("@ma", ma)) > 0;
            string hoi = coHuyChuong
                ? "Vận động viên này đã có huy chương. Xóa cả vận động viên và huy chương?"
                : "Bạn có chắc muốn xóa vận động viên này?";
            if (MessageBox.Show(hoi, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            Db.Exec(@"SET XACT_ABORT ON; BEGIN TRAN;
                DELETE FROM HuyChuong WHERE MaVDV = @ma;
                DELETE FROM VanDongVien WHERE MaVDV = @ma;
                COMMIT;", Db.P("@ma", ma));
            MessageBox.Show("Xóa thành công!");
            txtMa.Clear();
            txtTen.Clear();
            cboQG.SelectedIndex = -1;
            radNu.Checked = true;
            TaiDanhSach();
        }
    }
}