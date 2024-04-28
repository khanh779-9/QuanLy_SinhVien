using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CampusOne.Data
{
    /// <summary>Phiên đăng nhập hiện tại và danh sách quyền được cấp từ CSDL.</summary>
    internal static class AppSession
    {
        private static readonly HashSet<string> Permissions =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static string TenDangNhap { get; private set; }
        public static string MaVaiTro { get; private set; }
        public static string TenVaiTro { get; private set; }
        public static string HoTen { get; private set; }
        public static string MaSV { get; private set; }
        public static string MaGV { get; private set; }

        public static bool IsAdmin
        {
            get { return string.Equals(MaVaiTro, "ADMIN", StringComparison.OrdinalIgnoreCase); }
        }

        public static void SetUser(DataRow row)
        {
            TenDangNhap = Convert.ToString(row["TenDangNhap"]);
            MaVaiTro = Convert.ToString(row["MaVaiTro"]);
            TenVaiTro = Convert.ToString(row["TenVaiTro"]);
            HoTen = Convert.ToString(row["HoTen"]);
            MaSV = row["MaSV"] == DBNull.Value ? null : Convert.ToString(row["MaSV"]);
            MaGV = row["MaGV"] == DBNull.Value ? null : Convert.ToString(row["MaGV"]);

            Permissions.Clear();
            DataTable quyen = Db.Table("sp_Auth_GetQuyen",
                Db.Param("@MaVaiTro", SqlDbType.VarChar, MaVaiTro, 20));

            foreach (DataRow r in quyen.Rows)
                Permissions.Add(Convert.ToString(r["MaQuyen"]));
        }

        public static bool Has(string permission)
        {
            if (string.IsNullOrEmpty(permission)) return true;
            if (IsAdmin) return true;
            return Permissions.Contains(permission);
        }

        public static void Clear()
        {
            TenDangNhap = null;
            MaVaiTro = null;
            TenVaiTro = null;
            HoTen = null;
            MaSV = null;
            MaGV = null;
            Permissions.Clear();
        }
    }
}
