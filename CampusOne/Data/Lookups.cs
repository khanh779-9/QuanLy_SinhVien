using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace CampusOne.Data
{
    internal sealed class LookupData
    {
        public DataTable Table;
        public string ValueField;
        public string DisplayField;
    }

    /// <summary>Nguồn dữ liệu cho các editor tra cứu; cache trong phiên làm việc.</summary>
    internal static class Lookups
    {
        private static readonly Dictionary<string, LookupData> Cache =
            new Dictionary<string, LookupData>(StringComparer.OrdinalIgnoreCase);

        public static void Clear()
        {
            Cache.Clear();
        }

        public static LookupData Resolve(string key)
        {
            LookupData data;
            if (Cache.TryGetValue(key, out data)) return data;

            data = new LookupData();

            switch (key)
            {
                case "Khoa":
                    data.Table = Page("sp_Khoa_Get");
                    data.ValueField = "MaKhoa";
                    data.DisplayField = "TenKhoa";
                    break;
                case "Nganh":
                    data.Table = Page("sp_Nganh_Get");
                    data.ValueField = "MaNganh";
                    data.DisplayField = "TenNganh";
                    break;
                case "MonHoc":
                    data.Table = Page("sp_MonHoc_Get");
                    data.ValueField = "MaMon";
                    data.DisplayField = "TenMon";
                    break;
                case "PhongHoc":
                    data.Table = Page("sp_PhongHoc_Get");
                    data.ValueField = "MaPhong";
                    data.DisplayField = "TenPhong";
                    break;
                case "HocKy":
                    data.Table = Page("sp_HocKy_Get");
                    data.ValueField = "MaHK";
                    data.DisplayField = "TenHK";
                    break;
                case "GiangVien":
                    data.Table = Page("sp_GiangVien_Get");
                    data.ValueField = "MaGV";
                    data.DisplayField = "HoTen";
                    break;
                case "LopHoc":
                    data.Table = Page("sp_LopHoc_Get");
                    data.ValueField = "MaLop";
                    data.DisplayField = "TenLop";
                    break;
                case "SinhVien":
                    data.Table = Page("sp_SinhVien_Get");
                    data.ValueField = "MaSV";
                    data.DisplayField = "HoTen";
                    break;
                case "LopHocPhan":
                    data.Table = Page("sp_LopHocPhan_Get");
                    data.ValueField = "MaLHP";
                    data.DisplayField = "MaLHP";
                    break;
                case "VaiTro":
                    data.Table = LoadVaiTro();
                    data.ValueField = "MaVaiTro";
                    data.DisplayField = "TenVaiTro";
                    break;
                default:
                    throw new ArgumentException("Loại tra cứu không hợp lệ: " + key);
            }

            Cache[key] = data;
            return data;
        }

        private static DataTable Page(string proc)
        {
            long total;
            return Db.Page(proc, null, 1, 500, out total);
        }

        private static DataTable LoadVaiTro()
        {
            DataTable table = new DataTable();
            using (SqlConnection conn = Db.Open())
            using (SqlCommand cmd = new SqlCommand(
                "SELECT MaVaiTro, TenVaiTro FROM dbo.VaiTro ORDER BY TenVaiTro", conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                adapter.Fill(table);
            return table;
        }

        /// <summary>Danh sách lớp học phần kèm tên môn để hiển thị trong combo.</summary>
        public static DataTable LopHocPhanTheoHocKy(string maHK)
        {
            DataTable table = Db.Table("sp_LopHocPhan_GetByHocKy",
                Db.Param("@MaHK", SqlDbType.VarChar, maHK, 10));

            if (!table.Columns.Contains("HienThi"))
                table.Columns.Add("HienThi", typeof(string), "MaLHP + ' - ' + TenMon");

            return table;
        }
    }
}
