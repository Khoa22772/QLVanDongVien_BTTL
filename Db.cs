using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLVanDongVien
{
    static class Db
    {
        public static readonly string[] QuocGia = { "Thái Lan", "Indonesia", "Việt Nam", "Philippines",
            "Singapore", "Malaysia", "Myanmar", "Lào", "Brunei", "Đông Timor", "Campuchia" };

        static SqlCommand Tao(SqlConnection cn, string sql, SqlParameter[] ps)
        {
            var cmd = new SqlCommand(sql, cn);
            cmd.Parameters.AddRange(ps);
            cn.Open();
            return cmd;
        }
        static SqlConnection KetNoi()
        {
            return new SqlConnection(ConfigurationManager.ConnectionStrings["QLVDV"].ConnectionString);
        }
        public static SqlParameter P(string ten, object giaTri)
        {
            return new SqlParameter(ten, giaTri ?? DBNull.Value);
        }
        public static DataTable Query(string sql, params SqlParameter[] ps)
        {
            using (var cn = KetNoi())
            using (var cmd = Tao(cn, sql, ps))
            using (var rd = cmd.ExecuteReader())
            {
                var t = new DataTable();
                t.Load(rd);
                return t;
            }
        }
        public static int Exec(string sql, params SqlParameter[] ps)
        {
            using (var cn = KetNoi())
            using (var cmd = Tao(cn, sql, ps)) return cmd.ExecuteNonQuery();
        }
        public static int Dem(string sql, params SqlParameter[] ps)
        {
            using (var cn = KetNoi())
            using (var cmd = Tao(cn, sql, ps)) return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}
