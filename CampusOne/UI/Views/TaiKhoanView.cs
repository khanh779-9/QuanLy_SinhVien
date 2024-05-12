using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using CampusOne.Data;

namespace CampusOne.UI.Views
{
    public sealed class TaiKhoanView : BaseModuleView
    {
        public TaiKhoanView(ModuleDef def) : base(def)
        {
            if (AppSession.Has(def.EditPermission))
            {
                AddBarButton("Đặt lại mật khẩu", OnResetPassword, 130);
                AddBarButton("Khoá / Mở khoá", OnToggle, 120);
            }
        }

        private void OnResetPassword(object sender, EventArgs e)
        {
            DataRow row = FocusedRow();
            if (row == null)
            {
                UiKit.Info(FindForm(), "Vui lòng chọn một tài khoản.");
                return;
            }

            string user = Convert.ToString(row["TenDangNhap"]);
            using (PasswordDialog dialog = new PasswordDialog("Đặt lại mật khẩu: " + user, false))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

                try
                {
                    Db.Exec("sp_Auth_ResetMatKhau",
                        Db.Param("@TenDangNhap", SqlDbType.VarChar, user, 50),
                        Db.Param("@MatKhauMoi", SqlDbType.NVarChar, dialog.MatKhauMoi, 100));

                    Db.Log("ĐẶT LẠI MẬT KHẨU", user, null);
                    UiKit.Info(FindForm(), "Đã đặt lại mật khẩu cho tài khoản " + user + ".");
                }
                catch (Exception ex)
                {
                    UiKit.Error(FindForm(), ex);
                }
            }
        }

        private void OnToggle(object sender, EventArgs e)
        {
            DataRow row = FocusedRow();
            if (row == null)
            {
                UiKit.Info(FindForm(), "Vui lòng chọn một tài khoản.");
                return;
            }

            bool active = Convert.ToBoolean(row["TrangThai"]);
            string user = Convert.ToString(row["TenDangNhap"]);

            if (!UiKit.Confirm(FindForm(), (active ? "Khoá" : "Mở khoá") + " tài khoản \"" + user + "\"?"))
                return;

            try
            {
                Db.Exec("sp_TaiKhoan_Update",
                    Db.Param("@TenDangNhap", SqlDbType.VarChar, user, 50),
                    Db.Param("@MaVaiTro", SqlDbType.VarChar, row["MaVaiTro"], 20),
                    Db.Param("@MaSV", SqlDbType.VarChar, row["MaSV"] == DBNull.Value ? null : row["MaSV"], 15),
                    Db.Param("@MaGV", SqlDbType.VarChar, row["MaGV"] == DBNull.Value ? null : row["MaGV"], 10),
                    Db.Param("@TrangThai", SqlDbType.Bit, !active));

                Db.Log(active ? "KHOÁ TÀI KHOẢN" : "MỞ TÀI KHOẢN", user, null);
                Reload();
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
        }
    }
}
