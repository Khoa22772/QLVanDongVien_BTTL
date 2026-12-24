using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVanDongVien
{
    public partial class FrmMain : Form
    {
        public FrmMain() { InitializeComponent(); }

        private void FrmMain_Load(object sender, EventArgs e) { TaiBXH(); }

        private void TaiBXH()
        {
            dgvBXH.DataSource = Db.Query(@"
SELECT RANK() OVER (ORDER BY Vang DESC, Bac DESC, Dong DESC) AS [Hạng], QuocGia AS [Quốc gia],
       Vang AS [Vàng], Bac AS [Bạc], Dong AS [Đồng], Vang + Bac + Dong AS [Tổng]
FROM (
    SELECT q.QuocGia, q.ThuTu,
        COUNT(CASE WHEN h.LoaiHuyChuong = N'Vàng' THEN 1 END) AS Vang,
        COUNT(CASE WHEN h.LoaiHuyChuong = N'Bạc' THEN 1 END) AS Bac,
        COUNT(CASE WHEN h.LoaiHuyChuong = N'Đồng' THEN 1 END) AS Dong
    FROM (VALUES (N'Thái Lan', 1), (N'Indonesia', 2), (N'Việt Nam', 3), (N'Philippines', 4), (N'Singapore', 5), (N'Malaysia', 6), (N'Myanmar', 7), (N'Lào', 8), (N'Brunei', 9), (N'Đông Timor', 10), (N'Campuchia', 11)) AS q(QuocGia, ThuTu)
    LEFT JOIN VanDongVien v ON v.QuocGia = q.QuocGia
    LEFT JOIN HuyChuong h ON h.MaVDV = v.MaVDV
    GROUP BY q.QuocGia, q.ThuTu
) AS t
ORDER BY [Hạng], ThuTu");
        }

        private void Mo(Form f)
        {
            using (f) f.ShowDialog(this);
            TaiBXH();
        }
        private void mnuNoiDung_Click(object sender, EventArgs e) { Mo(new FrmNoiDung()); }
        private void mnuVDV_Click(object sender, EventArgs e) { Mo(new FrmVDV()); }
        private void mnuHuyChuong_Click(object sender, EventArgs e) { Mo(new FrmHuyChuong()); }
    }
}
