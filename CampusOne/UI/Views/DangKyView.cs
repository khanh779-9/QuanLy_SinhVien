using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CampusOne.Data;

namespace CampusOne.UI.Views
{
    public sealed class DangKyView : BaseModuleView
    {
        public DangKyView(ModuleDef def) : base(def)
        {
            AddBarButton("Đăng ký học phần", OnDangKy, 140);
            AddBarButton("Huỷ đăng ký", OnHuyDangKy, 110);
        }

        private void OnDangKy(object sender, EventArgs e)
        {
            if (!AppSession.Has("DANGKY_MANAGE"))
            {
                UiKit.Info(FindForm(), "Bạn không có quyền đăng ký học phần.");
                return;
            }

            ModuleDef regDef = new ModuleDef
            {
                Key = "DangKyMoi",
                Title = "Đăng ký học phần",
                Columns = new[]
                {
                    new ColumnDef { Field = "MaSV", Caption = "Sinh viên", Kind = EditorKind.Lookup, Lookup = "SinhVien", Required = true },
                    new ColumnDef { Field = "MaLHP", Caption = "Lớp học phần", Kind = EditorKind.Lookup, Lookup = "LopHocPhan", Required = true },
                    new ColumnDef { Field = "GhiChu", Caption = "Ghi chú", Kind = EditorKind.Memo }
                }
            };

            using (EditDialog dialog = new EditDialog(regDef, null,
                       "Hệ thống sẽ kiểm tra sĩ số và trùng lịch trước khi ghi nhận."))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

                try
                {
                    Db.Exec("sp_DangKy_Insert",
                        Db.Param("@MaSV", SqlDbType.VarChar, dialog.Values["MaSV"], 15),
                        Db.Param("@MaLHP", SqlDbType.VarChar, dialog.Values["MaLHP"], 20),
                        Db.Param("@GhiChu", SqlDbType.NVarChar, dialog.Values["GhiChu"], 200));

                    Db.Log("ĐĂNG KÝ HP", Convert.ToString(dialog.Values["MaLHP"]),
                        "SV " + dialog.Values["MaSV"]);
                    Reload();
                }
                catch (Exception ex)
                {
                    UiKit.Error(FindForm(), ex);
                }
            }
        }

        private void OnHuyDangKy(object sender, EventArgs e)
        {
            DataRow row = FocusedRow();
            if (row == null)
            {
                UiKit.Info(FindForm(), "Vui lòng chọn một bản ghi đăng ký.");
                return;
            }

            string label = string.Format("{0} - {1} ({2})", row["MaSV"], row["HoTen"], row["TenMon"]);
            if (!UiKit.Confirm(FindForm(), "Huỷ đăng ký học phần của " + label + "?")) return;

            try
            {
                Db.Exec("sp_DangKy_Huy", Db.Param("@MaDK", SqlDbType.Int, row["MaDK"]));
                Db.Log("HUỶ ĐĂNG KÝ", "ĐK " + row["MaDK"], label);
                Reload();
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
        }
    }
}
