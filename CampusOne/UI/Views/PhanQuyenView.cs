using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using CampusOne.Data;

namespace CampusOne.UI.Views
{
    public sealed class PhanQuyenView : XtraUserControl
    {
        private readonly LookUpEdit _cboVaiTro = new LookUpEdit();
        private readonly GridControl _grid = new GridControl();
        private readonly GridView _view = new GridView();
        private bool _loading;

        public PhanQuyenView(ModuleDef def)
        {
            Dock = DockStyle.Fill;
            Font = UiKit.FontNormal;
            BackColor = Color.White;

            Panel bar = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.White };
            LabelControl label = new LabelControl { Text = "Vai trò:", Location = new Point(12, 14) };
            _cboVaiTro.Location = new Point(70, 9);
            _cboVaiTro.Width = 280;
            _cboVaiTro.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;

            LabelControl hint = new LabelControl
            {
                Text = "Tích vào cột \"Được phép\" để cấp quyền (lưu ngay khi thay đổi).",
                Location = new Point(370, 14)
            };
            hint.Appearance.ForeColor = Color.DimGray;
            hint.Appearance.Options.UseForeColor = true;

            bar.Controls.Add(label);
            bar.Controls.Add(_cboVaiTro);
            bar.Controls.Add(hint);

            _grid.Dock = DockStyle.Fill;
            _grid.MainView = _view;
            _grid.ViewCollection.Add(_view);

            Controls.Add(_grid);
            Controls.Add(bar);

            _view.CellValueChanged += OnCellValueChanged;
            _cboVaiTro.EditValueChanged += delegate { Reload(); };

            Load += delegate { LoadRoles(); };
        }

        private void LoadRoles()
        {
            try
            {
                LookupData roles = Lookups.Resolve("VaiTro");
                _cboVaiTro.Properties.DataSource = roles.Table;
                _cboVaiTro.Properties.ValueMember = roles.ValueField;
                _cboVaiTro.Properties.DisplayMember = roles.DisplayField;

                if (roles.Table.Rows.Count > 0)
                    _cboVaiTro.EditValue = roles.Table.Rows[0][roles.ValueField];
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
        }

        private void Reload()
        {
            string vaiTro = Convert.ToString(_cboVaiTro.EditValue);
            if (string.IsNullOrEmpty(vaiTro)) return;

            _loading = true;
            try
            {
                DataTable table = Db.Table("sp_PhanQuyen_Get",
                    Db.Param("@MaVaiTro", SqlDbType.VarChar, vaiTro, 20));

                UiKit.BindGrid(_grid, _view, table);

                bool canEdit = AppSession.Has("PHANQUYEN_MANAGE");
                _view.OptionsBehavior.Editable = canEdit;

                foreach (GridColumn column in _view.Columns)
                {
                    bool isPermission = string.Equals(column.FieldName, "DuocPhep", StringComparison.OrdinalIgnoreCase);
                    column.OptionsColumn.AllowEdit = canEdit && isPermission;
                    column.Width = isPermission ? 100 : Math.Min(column.Width, 320);
                }
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
            finally
            {
                _loading = false;
            }
        }

        private void OnCellValueChanged(object sender, CellValueChangedEventArgs e)
        {
            if (_loading || !AppSession.Has("PHANQUYEN_MANAGE")) return;
            if (e.Column == null || !string.Equals(e.Column.FieldName, "DuocPhep", StringComparison.OrdinalIgnoreCase))
                return;

            DataRow row = _view.GetDataRow(e.RowHandle);
            if (row == null) return;

            string vaiTro = Convert.ToString(_cboVaiTro.EditValue);
            string maQuyen = Convert.ToString(row["MaQuyen"]);

            try
            {
                Db.Exec("sp_PhanQuyen_Set",
                    Db.Param("@MaVaiTro", SqlDbType.VarChar, vaiTro, 20),
                    Db.Param("@MaQuyen", SqlDbType.VarChar, maQuyen, 40),
                    Db.Param("@DuocPhep", SqlDbType.Bit, Convert.ToBoolean(e.Value)));

                Db.Log("PHÂN QUYỀN", maQuyen, vaiTro + " = " + Convert.ToBoolean(e.Value));
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
                _loading = true;
                Reload();
                _loading = false;
            }
        }
    }
}
