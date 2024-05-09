using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using CampusOne.Data;

namespace CampusOne.UI.Views
{
    public sealed class DiemView : BaseModuleView
    {
        private readonly LookUpEdit _cboLopHocPhan;

        public DiemView(ModuleDef def) : base(def)
        {
            LeftFlow.Controls.Add(UiKit.Label("Lớp HP:"));

            _cboLopHocPhan = new LookUpEdit { Width = 250, Margin = new Padding(3, 6, 8, 3) };
            _cboLopHocPhan.Properties.DataSource = Lookups.LopHocPhanTheoHocKy(null);
            _cboLopHocPhan.Properties.ValueMember = "MaLHP";
            _cboLopHocPhan.Properties.DisplayMember = "HienThi";
            _cboLopHocPhan.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            _cboLopHocPhan.Properties.NullText = "(tất cả)";
            _cboLopHocPhan.EditValueChanged += delegate { Reload(); };
            LeftFlow.Controls.Add(_cboLopHocPhan);

            AddBarButton("Nhập điểm", OnNhapDiem, 110);
        }

        protected override SqlParameter[] ExtraParams()
        {
            string maLHP = _cboLopHocPhan == null ? null : Convert.ToString(_cboLopHocPhan.EditValue);
            return new[]
            {
                Db.Param("@MaLHP", SqlDbType.VarChar, string.IsNullOrEmpty(maLHP) ? null : maLHP, 20)
            };
        }

        private void OnNhapDiem(object sender, EventArgs e)
        {
            DataRow row = FocusedRow();
            if (row == null)
            {
                UiKit.Info(FindForm(), "Vui lòng chọn một sinh viên trong danh sách.");
                return;
            }

            if (!AppSession.Has("DIEM_MANAGE"))
            {
                UiKit.Info(FindForm(), "Bạn không có quyền nhập điểm.");
                return;
            }

            ModuleDef scoreDef = new ModuleDef
            {
                Key = "DiemNhap",
                Title = "Nhập điểm",
                Columns = new[]
                {
                    new ColumnDef { Field = "DiemChuyenCan", Caption = "Điểm chuyên cần", Kind = EditorKind.Decimal, MinValue = 0, MaxValue = 10 },
                    new ColumnDef { Field = "DiemGiuaKy", Caption = "Điểm giữa kỳ", Kind = EditorKind.Decimal, MinValue = 0, MaxValue = 10 },
                    new ColumnDef { Field = "DiemThi", Caption = "Điểm thi", Kind = EditorKind.Decimal, MinValue = 0, MaxValue = 10 }
                }
            };

            string info = string.Format("{0} - {1} ({2})", row["MaSV"], row["HoTen"], row["TenMon"]);

            using (EditDialog dialog = new EditDialog(scoreDef, row, info))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

                try
                {
                    Db.Exec("sp_Diem_Upsert",
                        Db.Param("@MaDK", SqlDbType.Int, row["MaDK"]),
                        Db.Param("@DiemChuyenCan", SqlDbType.Decimal, dialog.Values["DiemChuyenCan"]),
                        Db.Param("@DiemGiuaKy", SqlDbType.Decimal, dialog.Values["DiemGiuaKy"]),
                        Db.Param("@DiemThi", SqlDbType.Decimal, dialog.Values["DiemThi"]),
                        Db.Param("@NguoiCapNhat", SqlDbType.VarChar, AppSession.TenDangNhap, 50));

                    Db.Log("NHẬP ĐIỂM", "ĐK " + row["MaDK"], "SV " + row["MaSV"] + " - " + row["TenMon"]);
                    Reload();
                }
                catch (Exception ex)
                {
                    UiKit.Error(FindForm(), ex);
                }
            }
        }
    }
}
