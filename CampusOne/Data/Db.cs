using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CampusOne.Data
{
    /// <summary>
    /// Lớp truy cập dữ liệu dùng chung: mọi truy vấn đi qua stored procedure,
    /// tham số hoá đầy đủ nên dùng lại được execution plan và chống SQL Injection.
    /// </summary>
    internal static class Db
    {
        private const int CommandTimeout = 60;

        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["CampusOneDb"];
                if (cs == null || string.IsNullOrWhiteSpace(cs.ConnectionString))
                    throw new InvalidOperationException(
                        "Chưa cấu hình chuỗi kết nối 'CampusOneDb' trong App.config.");
                return cs.ConnectionString;
            }
        }

        public static SqlConnection Open()
        {
            SqlConnection conn = new SqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        public static SqlParameter Param(string name, SqlDbType type, object value, int size = -1)
        {
            SqlParameter p = new SqlParameter(name, type);
            if (type == SqlDbType.NVarChar || type == SqlDbType.VarChar || type == SqlDbType.Char)
                p.Size = size > 0 ? size : -1;
            if (type == SqlDbType.Decimal)
            {
                p.Precision = 4;
                p.Scale = 2;
            }
            p.Value = value ?? DBNull.Value;
            return p;
        }

        public static DataSet Call(string proc, params SqlParameter[] ps)
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = new SqlCommand(proc, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = CommandTimeout;
                if (ps != null && ps.Length > 0)
                    cmd.Parameters.AddRange(ps);

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    adapter.Fill(ds);
            }
            return ds;
        }

        public static DataTable Table(string proc, params SqlParameter[] ps)
        {
            DataSet ds = Call(proc, ps);
            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        /// <summary>
        /// Gọi proc danh sách có phân trang: result set 1 là dữ liệu trang hiện tại,
        /// result set 2 là tổng số dòng.
        /// </summary>
        public static DataTable Page(string proc, string keyword, int pageIndex, int pageSize,
                                     out long total, params SqlParameter[] extra)
        {
            List<SqlParameter> ps = new List<SqlParameter>
            {
                Param("@Keyword", SqlDbType.NVarChar, string.IsNullOrWhiteSpace(keyword) ? null : keyword.Trim(), 200),
                Param("@PageIndex", SqlDbType.Int, pageIndex),
                Param("@PageSize", SqlDbType.Int, pageSize)
            };
            if (extra != null)
            {
                foreach (SqlParameter p in extra)
                    if (p != null) ps.Add(p);
            }

            DataSet ds = Call(proc, ps.ToArray());

            total = 0;
            if (ds.Tables.Count > 1 && ds.Tables[1].Rows.Count > 0)
                total = Convert.ToInt64(ds.Tables[1].Rows[0][0]);

            return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
        }

        public static int Exec(string proc, params SqlParameter[] ps)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = new SqlCommand(proc, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = CommandTimeout;
                if (ps != null && ps.Length > 0)
                    cmd.Parameters.AddRange(ps);
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string proc, params SqlParameter[] ps)
        {
            using (SqlConnection conn = Open())
            using (SqlCommand cmd = new SqlCommand(proc, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = CommandTimeout;
                if (ps != null && ps.Length > 0)
                    cmd.Parameters.AddRange(ps);
                return cmd.ExecuteScalar();
            }
        }

        /// <summary>Ghi nhật ký hoạt động; lỗi ghi log không được làm hỏng thao tác chính.</summary>
        public static void Log(string action, string target, string detail)
        {
            try
            {
                Exec("sp_NhatKy_Write",
                    Param("@TenDangNhap", SqlDbType.VarChar, AppSession.TenDangNhap, 50),
                    Param("@HanhDong", SqlDbType.NVarChar, action, 50),
                    Param("@DoiTuong", SqlDbType.NVarChar, target, 100),
                    Param("@ChiTiet", SqlDbType.NVarChar, detail, 500),
                    Param("@MayTinh", SqlDbType.NVarChar, Environment.MachineName, 100));
            }
            catch
            {
                // bỏ qua: nhật ký không phải nghiệp vụ bắt buộc
            }
        }
    }
}
