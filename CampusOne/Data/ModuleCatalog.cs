using System;
using System.Collections.Generic;
using System.Data;

namespace CampusOne.Data
{
    public enum EditorKind
    {
        Text,
        Memo,
        Int,
        Decimal,
        Date,
        Bool,
        Combo,
        Lookup
    }

    public sealed class ColumnDef
    {
        public string Field;
        public string Caption;
        public EditorKind Kind = EditorKind.Text;
        public bool Required;
        public bool Key;
        public bool NoInsert;
        public bool NoUpdate;
        public string Lookup;
        public string[] Items;
        public decimal MinValue;
        public decimal MaxValue = 1000M;

        public SqlDbType SqlType
        {
            get
            {
                switch (Kind)
                {
                    case EditorKind.Int: return SqlDbType.Int;
                    case EditorKind.Decimal: return SqlDbType.Decimal;
                    case EditorKind.Date: return SqlDbType.Date;
                    case EditorKind.Bool: return SqlDbType.Bit;
                    default: return SqlDbType.NVarChar;
                }
            }
        }
    }

    public sealed class ModuleDef
    {
        public string Key;
        public string Title;
        public string Group;
        public string ViewPermission;
        public string EditPermission;
        public string ListProc;
        public string InsertProc;
        public string UpdateProc;
        public string DeleteProc;
        public string KeyField;
        public string Special;
        public bool ReadOnly;
        public ColumnDef[] Columns = new ColumnDef[0];
    }

    /// <summary>Khai báo toàn bộ màn hình nghiệp vụ theo hướng metadata.</summary>
    internal static class ModuleCatalog
    {
        public const string GroupTongQuan = "Tổng quan";
        public const string GroupDanhMuc = "Danh mục";
        public const string GroupDaoTao = "Đào tạo";
        public const string GroupDiem = "Điểm && Đăng ký";
        public const string GroupHeThong = "Hệ thống";

        private static readonly string[] GioiTinh = { "Nam", "Nữ", "Khác" };

        public static readonly List<ModuleDef> Modules = Build();

        private static List<ModuleDef> Build()
        {
            List<ModuleDef> list = new List<ModuleDef>();

            list.Add(new ModuleDef
            {
                Key = "Dashboard",
                Title = "Tổng quan",
                Group = GroupTongQuan,
                Special = "dashboard"
            });

            list.Add(new ModuleDef
            {
                Key = "Khoa",
                Title = "Khoa",
                Group = GroupDanhMuc,
                ViewPermission = "KHOA_VIEW",
                EditPermission = "KHOA_MANAGE",
                ListProc = "sp_Khoa_Get",
                InsertProc = "sp_Khoa_Insert",
                UpdateProc = "sp_Khoa_Update",
                DeleteProc = "sp_Khoa_Delete",
                KeyField = "MaKhoa",
                Columns = new[]
                {
                    Col("MaKhoa", "Mã khoa", true, true),
                    Col("TenKhoa", "Tên khoa", true, false),
                    Col("DienThoai", "Điện thoại", false, false),
                    Col("Email", "Email", false, false),
                    LookupCol("TruongKhoa", "Trưởng khoa", "GiangVien", false),
                    MemoCol("GhiChu", "Ghi chú"),
                    BoolCol("TrangThai", "Đang hoạt động")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "Nganh",
                Title = "Ngành học",
                Group = GroupDanhMuc,
                ViewPermission = "NGANH_VIEW",
                EditPermission = "NGANH_MANAGE",
                ListProc = "sp_Nganh_Get",
                InsertProc = "sp_Nganh_Insert",
                UpdateProc = "sp_Nganh_Update",
                DeleteProc = "sp_Nganh_Delete",
                KeyField = "MaNganh",
                Columns = new[]
                {
                    Col("MaNganh", "Mã ngành", true, true),
                    Col("TenNganh", "Tên ngành", true, false),
                    LookupCol("MaKhoa", "Khoa", "Khoa", true),
                    ComboCol("BacDaoTao", "Bậc đào tạo", new[] { "Đại học", "Cao đẳng", "Thạc sĩ" }),
                    IntCol("SoNamDaoTao", "Số năm đào tạo", 1, 7),
                    BoolCol("TrangThai", "Đang hoạt động")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "MonHoc",
                Title = "Môn học",
                Group = GroupDanhMuc,
                ViewPermission = "MONHOC_VIEW",
                EditPermission = "MONHOC_MANAGE",
                ListProc = "sp_MonHoc_Get",
                InsertProc = "sp_MonHoc_Insert",
                UpdateProc = "sp_MonHoc_Update",
                DeleteProc = "sp_MonHoc_Delete",
                KeyField = "MaMon",
                Columns = new[]
                {
                    Col("MaMon", "Mã môn", true, true),
                    Col("TenMon", "Tên môn học", true, false),
                    LookupCol("MaKhoa", "Khoa", "Khoa", false),
                    IntCol("SoTinChi", "Số tín chỉ", 1, 10),
                    IntCol("TietLyThuyet", "Tiết lý thuyết", 0, 200),
                    IntCol("TietThucHanh", "Tiết thực hành", 0, 200),
                    ComboCol("LoaiMon", "Loại môn", new[] { "Bắt buộc", "Tự chọn", "Đại cương" }),
                    BoolCol("TrangThai", "Đang hoạt động")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "PhongHoc",
                Title = "Phòng học",
                Group = GroupDanhMuc,
                ViewPermission = "PHONG_VIEW",
                EditPermission = "PHONG_MANAGE",
                ListProc = "sp_PhongHoc_Get",
                InsertProc = "sp_PhongHoc_Insert",
                UpdateProc = "sp_PhongHoc_Update",
                DeleteProc = "sp_PhongHoc_Delete",
                KeyField = "MaPhong",
                Columns = new[]
                {
                    Col("MaPhong", "Mã phòng", true, true),
                    Col("TenPhong", "Tên phòng", true, false),
                    Col("ToaNha", "Toà nhà", false, false),
                    IntCol("SucChua", "Sức chứa", 1, 1000),
                    ComboCol("LoaiPhong", "Loại phòng", new[] { "Lý thuyết", "Thực hành", "Hội trường", "Phòng máy" }),
                    MemoCol("ThietBi", "Thiết bị"),
                    BoolCol("TrangThai", "Đang sử dụng")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "HocKy",
                Title = "Học kỳ",
                Group = GroupDanhMuc,
                ViewPermission = "HOCKY_VIEW",
                EditPermission = "HOCKY_MANAGE",
                ListProc = "sp_HocKy_Get",
                InsertProc = "sp_HocKy_Insert",
                UpdateProc = "sp_HocKy_Update",
                DeleteProc = "sp_HocKy_Delete",
                KeyField = "MaHK",
                Columns = new[]
                {
                    Col("MaHK", "Mã học kỳ", true, true),
                    Col("TenHK", "Tên học kỳ", true, false),
                    Col("NamHoc", "Năm học", true, false),
                    IntCol("HocKyNo", "Học kỳ số", 1, 3),
                    DateCol("NgayBatDau", "Ngày bắt đầu", false),
                    DateCol("NgayKetThuc", "Ngày kết thúc", false),
                    ComboCol("TrangThai", "Trạng thái", new[] { "Chưa bắt đầu", "Đang diễn ra", "Đã kết thúc" })
                }
            });

            list.Add(new ModuleDef
            {
                Key = "GiangVien",
                Title = "Giảng viên",
                Group = GroupDaoTao,
                ViewPermission = "GV_VIEW",
                EditPermission = "GV_MANAGE",
                ListProc = "sp_GiangVien_Get",
                InsertProc = "sp_GiangVien_Insert",
                UpdateProc = "sp_GiangVien_Update",
                DeleteProc = "sp_GiangVien_Delete",
                KeyField = "MaGV",
                Columns = new[]
                {
                    Col("MaGV", "Mã giảng viên", true, true),
                    Col("HoTen", "Họ và tên", true, false),
                    ComboCol("GioiTinh", "Giới tính", GioiTinh),
                    DateCol("NgaySinh", "Ngày sinh", false),
                    LookupCol("MaKhoa", "Khoa", "Khoa", true),
                    ComboCol("HocVi", "Học vị", new[] { "Cử nhân", "Thạc sĩ", "Tiến sĩ" }),
                    ComboCol("HocHam", "Học hàm", new[] { "", "PGS.TS", "GS.TS" }),
                    Col("ChuyenMon", "Chuyên môn", false, false),
                    Col("Email", "Email", false, false),
                    Col("DienThoai", "Điện thoại", false, false),
                    MemoCol("DiaChi", "Địa chỉ"),
                    DateCol("NgayVaoLam", "Ngày vào làm", false),
                    BoolCol("TrangThai", "Đang công tác")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "SinhVien",
                Title = "Sinh viên",
                Group = GroupDaoTao,
                ViewPermission = "SV_VIEW",
                EditPermission = "SV_MANAGE",
                ListProc = "sp_SinhVien_Get",
                InsertProc = "sp_SinhVien_Insert",
                UpdateProc = "sp_SinhVien_Update",
                DeleteProc = "sp_SinhVien_Delete",
                KeyField = "MaSV",
                Columns = new[]
                {
                    Col("MaSV", "Mã sinh viên", true, true),
                    Col("HoTen", "Họ và tên", true, false),
                    ComboCol("GioiTinh", "Giới tính", GioiTinh),
                    DateCol("NgaySinh", "Ngày sinh", false),
                    LookupCol("MaLop", "Lớp", "LopHoc", false),
                    LookupCol("MaNganh", "Ngành", "Nganh", true),
                    IntCol("KhoaHoc", "Khoá", 2000, 2100),
                    Col("Email", "Email", false, false),
                    Col("DienThoai", "Điện thoại", false, false),
                    MemoCol("DiaChi", "Địa chỉ"),
                    DateCol("NgayNhapHoc", "Ngày nhập học", false),
                    ComboCol("TrangThai", "Trạng thái", new[] { "Đang học", "Bảo lưu", "Tốt nghiệp", "Thôi học" })
                }
            });

            list.Add(new ModuleDef
            {
                Key = "LopHoc",
                Title = "Lớp học",
                Group = GroupDaoTao,
                ViewPermission = "LOP_VIEW",
                EditPermission = "LOP_MANAGE",
                ListProc = "sp_LopHoc_Get",
                InsertProc = "sp_LopHoc_Insert",
                UpdateProc = "sp_LopHoc_Update",
                DeleteProc = "sp_LopHoc_Delete",
                KeyField = "MaLop",
                Columns = new[]
                {
                    Col("MaLop", "Mã lớp", true, true),
                    Col("TenLop", "Tên lớp", true, false),
                    LookupCol("MaNganh", "Ngành", "Nganh", true),
                    LookupCol("MaGVChuNhiem", "GV chủ nhiệm", "GiangVien", false),
                    IntCol("KhoaHoc", "Khoá", 2000, 2100),
                    BoolCol("TrangThai", "Đang hoạt động")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "LopHocPhan",
                Title = "Lớp học phần",
                Group = GroupDaoTao,
                ViewPermission = "LHP_VIEW",
                EditPermission = "LHP_MANAGE",
                ListProc = "sp_LopHocPhan_Get",
                InsertProc = "sp_LopHocPhan_Insert",
                UpdateProc = "sp_LopHocPhan_Update",
                DeleteProc = "sp_LopHocPhan_Delete",
                KeyField = "MaLHP",
                Columns = new[]
                {
                    Col("MaLHP", "Mã lớp học phần", true, true),
                    LookupCol("MaMon", "Môn học", "MonHoc", true),
                    LookupCol("MaHK", "Học kỳ", "HocKy", true),
                    LookupCol("MaGV", "Giảng viên", "GiangVien", false),
                    IntCol("SiSoToiDa", "Sĩ số tối đa", 1, 500),
                    ComboCol("HinhThuc", "Hình thức", new[] { "Trực tiếp", "Trực tuyến", "Kết hợp" }),
                    ComboCol("TrangThai", "Trạng thái", new[] { "Mở đăng ký", "Đóng đăng ký", "Đã kết thúc" })
                }
            });

            list.Add(new ModuleDef
            {
                Key = "LichHoc",
                Title = "Lịch học",
                Group = GroupDaoTao,
                ViewPermission = "LICH_VIEW",
                EditPermission = "LICH_MANAGE",
                ListProc = "sp_LichHoc_Get",
                InsertProc = "sp_LichHoc_Insert",
                UpdateProc = "sp_LichHoc_Update",
                DeleteProc = "sp_LichHoc_Delete",
                KeyField = "MaLich",
                Columns = new[]
                {
                    new ColumnDef { Field = "MaLich", Caption = "Mã lịch", Kind = EditorKind.Int, Key = true, NoInsert = true },
                    LookupCol("MaLHP", "Lớp học phần", "LopHocPhan", true),
                    IntCol("Thu", "Thứ (2..8)", 2, 8),
                    IntCol("TietBatDau", "Tiết bắt đầu", 1, 12),
                    IntCol("SoTiet", "Số tiết", 1, 6),
                    LookupCol("MaPhong", "Phòng học", "PhongHoc", false),
                    DateCol("NgayBatDau", "Từ ngày", true),
                    DateCol("NgayKetThuc", "Đến ngày", true),
                    MemoCol("GhiChu", "Ghi chú")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "DangKy",
                Title = "Đăng ký học phần",
                Group = GroupDiem,
                ViewPermission = "DANGKY_VIEW",
                EditPermission = "DANGKY_MANAGE",
                ListProc = "sp_DangKy_Get",
                KeyField = "MaDK",
                Special = "dangky"
            });

            list.Add(new ModuleDef
            {
                Key = "Diem",
                Title = "Điểm số",
                Group = GroupDiem,
                ViewPermission = "DIEM_VIEW",
                EditPermission = "DIEM_MANAGE",
                ListProc = "sp_Diem_Get",
                KeyField = "MaDK",
                Special = "diem"
            });

            list.Add(new ModuleDef
            {
                Key = "TaiKhoan",
                Title = "Tài khoản",
                Group = GroupHeThong,
                ViewPermission = "TAIKHOAN_VIEW",
                EditPermission = "TAIKHOAN_MANAGE",
                ListProc = "sp_TaiKhoan_Get",
                InsertProc = "sp_TaiKhoan_Insert",
                UpdateProc = "sp_TaiKhoan_Update",
                DeleteProc = "sp_TaiKhoan_Delete",
                KeyField = "TenDangNhap",
                Special = "taikhoan",
                Columns = new[]
                {
                    Col("TenDangNhap", "Tên đăng nhập", true, true),
                    new ColumnDef { Field = "MatKhau", Caption = "Mật khẩu", Kind = EditorKind.Text, Required = true, NoUpdate = true },
                    LookupCol("MaVaiTro", "Vai trò", "VaiTro", true),
                    LookupCol("MaGV", "Gắn giảng viên", "GiangVien", false),
                    LookupCol("MaSV", "Gắn sinh viên", "SinhVien", false),
                    BoolCol("TrangThai", "Đang hoạt động")
                }
            });

            list.Add(new ModuleDef
            {
                Key = "PhanQuyen",
                Title = "Phân quyền",
                Group = GroupHeThong,
                ViewPermission = "PHANQUYEN_VIEW",
                EditPermission = "PHANQUYEN_MANAGE",
                Special = "phanquyen"
            });

            list.Add(new ModuleDef
            {
                Key = "NhatKy",
                Title = "Nhật ký hoạt động",
                Group = GroupHeThong,
                ViewPermission = "NHATKY_VIEW",
                ListProc = "sp_NhatKy_Get",
                KeyField = "MaLog",
                ReadOnly = true
            });

            return list;
        }

        private static ColumnDef Col(string field, string caption, bool required, bool isKey)
        {
            return new ColumnDef
            {
                Field = field,
                Caption = caption,
                Kind = EditorKind.Text,
                Required = required,
                Key = isKey,
                NoUpdate = isKey
            };
        }

        private static ColumnDef LookupCol(string field, string caption, string lookup, bool required)
        {
            return new ColumnDef
            {
                Field = field,
                Caption = caption,
                Kind = EditorKind.Lookup,
                Lookup = lookup,
                Required = required
            };
        }

        private static ColumnDef IntCol(string field, string caption, int min, int max)
        {
            return new ColumnDef
            {
                Field = field,
                Caption = caption,
                Kind = EditorKind.Int,
                MinValue = min,
                MaxValue = max
            };
        }

        private static ColumnDef DateCol(string field, string caption, bool required)
        {
            return new ColumnDef
            {
                Field = field,
                Caption = caption,
                Kind = EditorKind.Date,
                Required = required
            };
        }

        private static ColumnDef BoolCol(string field, string caption)
        {
            return new ColumnDef { Field = field, Caption = caption, Kind = EditorKind.Bool };
        }

        private static ColumnDef MemoCol(string field, string caption)
        {
            return new ColumnDef { Field = field, Caption = caption, Kind = EditorKind.Memo };
        }

        private static ColumnDef ComboCol(string field, string caption, string[] items)
        {
            return new ColumnDef { Field = field, Caption = caption, Kind = EditorKind.Combo, Items = items };
        }

        private static readonly Dictionary<string, string> CaptionMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "MaKhoa", "Mã khoa" }, { "TenKhoa", "Tên khoa" }, { "DienThoai", "Điện thoại" },
            { "Email", "Email" }, { "TruongKhoa", "Mã trưởng khoa" }, { "TenTruongKhoa", "Trưởng khoa" },
            { "GhiChu", "Ghi chú" }, { "TrangThai", "Trạng thái" }, { "SoNganh", "Số ngành" },
            { "MaNganh", "Mã ngành" }, { "TenNganh", "Tên ngành" }, { "BacDaoTao", "Bậc đào tạo" },
            { "SoNamDaoTao", "Số năm" }, { "SoSinhVien", "Số sinh viên" },
            { "MaMon", "Mã môn" }, { "TenMon", "Tên môn học" }, { "SoTinChi", "Số tín chỉ" },
            { "TietLyThuyet", "Tiết LT" }, { "TietThucHanh", "Tiết TH" }, { "LoaiMon", "Loại môn" },
            { "MaPhong", "Mã phòng" }, { "TenPhong", "Tên phòng" }, { "ToaNha", "Toà nhà" },
            { "SucChua", "Sức chứa" }, { "LoaiPhong", "Loại phòng" }, { "ThietBi", "Thiết bị" },
            { "MaHK", "Mã học kỳ" }, { "TenHK", "Học kỳ" }, { "NamHoc", "Năm học" },
            { "HocKyNo", "Học kỳ số" }, { "NgayBatDau", "Từ ngày" }, { "NgayKetThuc", "Đến ngày" },
            { "SoLopHocPhan", "Số lớp HP" },
            { "MaGV", "Mã GV" }, { "HoTen", "Họ và tên" }, { "GioiTinh", "Giới tính" },
            { "NgaySinh", "Ngày sinh" }, { "HocVi", "Học vị" }, { "HocHam", "Học hàm" },
            { "ChuyenMon", "Chuyên môn" }, { "DiaChi", "Địa chỉ" }, { "NgayVaoLam", "Ngày vào làm" },
            { "SoLopDay", "Số lớp dạy" },
            { "MaLop", "Mã lớp" }, { "TenLop", "Tên lớp" }, { "MaGVChuNhiem", "Mã GVCN" },
            { "TenGVChuNhiem", "GV chủ nhiệm" }, { "KhoaHoc", "Khoá" },
            { "MaSV", "Mã sinh viên" }, { "SoHocPhan", "Số học phần" }, { "NgayNhapHoc", "Ngày nhập học" },
            { "MaLHP", "Mã lớp HP" }, { "TenGV", "Giảng viên" }, { "SiSoToiDa", "Sĩ số tối đa" },
            { "SiSoHienTai", "Sĩ số hiện tại" }, { "HinhThuc", "Hình thức" },
            { "MaLich", "Mã lịch" }, { "Thu", "Thứ" }, { "ThuText", "Thứ" },
            { "TietBatDau", "Tiết BĐ" }, { "SoTiet", "Số tiết" },
            { "MaDK", "Mã ĐK" }, { "NgayDangKy", "Ngày đăng ký" },
            { "DiemChuyenCan", "Chuyên cần" }, { "DiemGiuaKy", "Giữa kỳ" }, { "DiemThi", "Thi" },
            { "DiemTongKet", "Tổng kết" }, { "DiemChu", "Điểm chữ" }, { "DiemHe4", "Hệ 4" },
            { "KetQua", "Kết quả" }, { "NgayCapNhat", "Ngày cập nhật" },
            { "TrangThaiDangKy", "Trạng thái ĐK" },
            { "TenDangNhap", "Tên đăng nhập" }, { "MaVaiTro", "Mã vai trò" }, { "TenVaiTro", "Vai trò" },
            { "TenSinhVien", "Sinh viên" }, { "TenGiangVien", "Giảng viên" },
            { "LanDangNhapCuoi", "Đăng nhập cuối" }, { "SoLanSai", "Số lần sai" }, { "NgayTao", "Ngày tạo" },
            { "MaQuyen", "Mã quyền" }, { "TenQuyen", "Tên quyền" }, { "NhomQuyen", "Nhóm" },
            { "ThuTu", "Thứ tự" }, { "DuocPhep", "Được phép" },
            { "MaLog", "Mã log" }, { "HanhDong", "Hành động" }, { "DoiTuong", "Đối tượng" },
            { "ChiTiet", "Chi tiết" }, { "ThoiGian", "Thời gian" }, { "MayTinh", "Máy tính" }
        };

        public static string Caption(string field)
        {
            if (string.IsNullOrEmpty(field)) return field;
            string caption;
            return CaptionMap.TryGetValue(field, out caption) ? caption : field;
        }

        public static ModuleDef Find(string key)
        {
            foreach (ModuleDef m in Modules)
                if (string.Equals(m.Key, key, StringComparison.OrdinalIgnoreCase))
                    return m;
            return null;
        }
    }
}
