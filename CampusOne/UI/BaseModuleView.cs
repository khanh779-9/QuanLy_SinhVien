using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using CampusOne.Data;

namespace CampusOne.UI
{
    /// <summary>
    /// Màn hình danh sách dùng chung: lưới DevExpress + tìm kiếm + phân trang.
    /// Toàn bộ thao tác gọi stored procedure, không sinh SQL động trong client.
    /// </summary>
    public class BaseModuleView : XtraUserControl
    {
        protected readonly ModuleDef Def;
        protected readonly GridControl Grid;
        protected readonly GridView View;
        protected readonly FlowLayoutPanel LeftFlow;
        protected readonly FlowLayoutPanel RightFlow;

        private readonly TextEdit _txtSearch;
        private readonly LabelControl _lblPage;
        private readonly SimpleButton _btnPrev;
        private readonly SimpleButton _btnNext;
        private int _page = 1;
        private long _total;
        private const int PageSize = 50;

        public BaseModuleView(ModuleDef def)
        {
            Def = def;
            Dock = DockStyle.Fill;
            Font = UiKit.FontNormal;
            BackColor = Color.White;
            Padding = new Padding(20, 6, 20, 14);

            Panel bar = new Panel { Dock = DockStyle.Top, Height = 48, BackColor = Color.White };
            bar.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiKit.Line))
                    e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1);
            };
            TableLayoutPanel barLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0)
            };
            barLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            barLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));

            LeftFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            RightFlow = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false };
            barLayout.Controls.Add(LeftFlow, 0, 0);
            barLayout.Controls.Add(RightFlow, 1, 0);
            bar.Controls.Add(barLayout);

            Grid = new GridControl { Dock = DockStyle.Fill };
            View = new GridView();
            Grid.MainView = View;
            Grid.ViewCollection.Add(View);

            Controls.Add(Grid);
            Controls.Add(bar);

            bool canEdit = !Def.ReadOnly && Def.Columns.Length > 0 && AppSession.Has(Def.EditPermission);

            // Một hành động chính mỗi màn hình: nút Thêm. Còn lại là nút phụ, viền mảnh.
            SimpleButton btnAdd = UiKit.FlatButton("Thêm", OnAdd, 78, true);
            SimpleButton btnEdit = UiKit.FlatButton("Sửa", OnEdit, 78);
            SimpleButton btnDelete = UiKit.FlatButton("Xoá", OnDelete, 78);
            SimpleButton btnRefresh = UiKit.FlatButton("Làm mới", OnRefresh, 96);

            btnAdd.Margin = new Padding(0, 0, 0, 0);
            btnAdd.Visible = canEdit;
            btnEdit.Visible = canEdit;
            btnDelete.Visible = canEdit;
            if (!canEdit) btnEdit.Margin = new Padding(0, 0, 0, 0);

            LeftFlow.Controls.Add(btnAdd);
            LeftFlow.Controls.Add(btnEdit);
            LeftFlow.Controls.Add(btnDelete);
            LeftFlow.Controls.Add(btnRefresh);

            _txtSearch = new TextEdit { Width = 200, Margin = new Padding(6, 8, 6, 0) };
            _txtSearch.Properties.NullValuePrompt = "Nhập từ khoá...";
            _txtSearch.KeyDown += delegate(object sender, KeyEventArgs e)
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    _page = 1;
                    Reload();
                }
            };

            _btnPrev = UiKit.FlatButton("\u2039", OnPrev, 34);
            _btnNext = UiKit.FlatButton("\u203a", OnNext, 34);
            _lblPage = UiKit.Label("", 150);
            _lblPage.Margin = new Padding(8, 12, 0, 0);

            LabelControl lblSearch = UiKit.Label("Tìm:");
            lblSearch.Margin = new Padding(0, 12, 2, 0);

            RightFlow.Controls.Add(lblSearch);
            RightFlow.Controls.Add(_txtSearch);
            RightFlow.Controls.Add(UiKit.FlatButton("Tìm", OnSearch, 62));
            RightFlow.Controls.Add(_btnPrev);
            RightFlow.Controls.Add(_btnNext);
            RightFlow.Controls.Add(_lblPage);

            Grid.DoubleClick += delegate { if (canEdit) OnEdit(null, EventArgs.Empty); };

            Load += delegate { Reload(); };
        }

        public void Reload()
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                long total;
                DataTable table = Db.Page(Def.ListProc, _txtSearch.Text, _page, PageSize, out total, ExtraParams());
                _total = total;

                UiKit.BindGrid(Grid, View, table);

                long pages = (total + PageSize - 1) / PageSize;
                if (pages < 1) pages = 1;
                if (_page > pages) _page = (int)pages;

                _lblPage.Text = string.Format("Trang {0}/{1} ({2:N0} dòng)", _page, pages, total);
                _btnPrev.Enabled = _page > 1;
                _btnNext.Enabled = _page < pages;

                OnAfterBind();
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        protected virtual void OnAfterBind()
        {
        }

        protected virtual SqlParameter[] ExtraParams()
        {
            return null;
        }

        protected SimpleButton AddBarButton(string text, EventHandler handler, int width = 120)
        {
            SimpleButton btn = UiKit.FlatButton(text, handler, width);
            LeftFlow.Controls.Add(btn);
            return btn;
        }

        protected DataRow FocusedRow()
        {
            int handle = View.FocusedRowHandle;
            if (handle < 0) return null;
            return View.GetDataRow(handle);
        }

        protected SqlParameter KeyParameter(DataRow row)
        {
            object value = row.Table.Columns.Contains(Def.KeyField) ? row[Def.KeyField] : null;
            if (value is int) return Db.Param("@" + Def.KeyField, SqlDbType.Int, value);
            if (value is long) return Db.Param("@" + Def.KeyField, SqlDbType.BigInt, value);
            return Db.Param("@" + Def.KeyField, SqlDbType.VarChar, Convert.ToString(value), 50);
        }

        private SqlParameter[] BuildParams(Dictionary<string, object> values, bool insert)
        {
            List<SqlParameter> ps = new List<SqlParameter>();
            DataRow current = FocusedRow();

            foreach (ColumnDef col in Def.Columns)
            {
                if (insert && col.NoInsert) continue;
                if (!insert && col.NoUpdate && !col.Key) continue;

                object value;
                if (!values.TryGetValue(col.Field, out value))
                {
                    if (current == null || !current.Table.Columns.Contains(col.Field)) continue;
                    value = current[col.Field];
                }

                ps.Add(Db.Param("@" + col.Field, col.SqlType, value,
                    col.Kind == EditorKind.Memo ? -1 : 400));
            }

            return ps.ToArray();
        }

        private void OnAdd(object sender, EventArgs e)
        {
            try
            {
                using (EditDialog dialog = new EditDialog(Def, null, null))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

                    Db.Exec(Def.InsertProc, BuildParams(dialog.Values, true));
                    Db.Log("THÊM", Def.Title, Describe(dialog.Values));
                    _page = 1;
                    Reload();
                }
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
        }

        private void OnEdit(object sender, EventArgs e)
        {
            DataRow row = FocusedRow();
            if (row == null)
            {
                UiKit.Info(FindForm(), "Vui lòng chọn một dòng để sửa.");
                return;
            }

            try
            {
                using (EditDialog dialog = new EditDialog(Def, row, null))
                {
                    if (dialog.ShowDialog(FindForm()) != DialogResult.OK) return;

                    Db.Exec(Def.UpdateProc, BuildParams(dialog.Values, false));
                    Db.Log("CẬP NHẬT", Def.Title, Describe(dialog.Values));
                    Reload();
                }
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
        }

        private void OnDelete(object sender, EventArgs e)
        {
            DataRow row = FocusedRow();
            if (row == null)
            {
                UiKit.Info(FindForm(), "Vui lòng chọn một dòng để xoá.");
                return;
            }

            string key = row.Table.Columns.Contains(Def.KeyField)
                ? Convert.ToString(row[Def.KeyField])
                : "";

            if (!UiKit.Confirm(FindForm(), "Xoá bản ghi \"" + key + "\" của " + Def.Title + "?"))
                return;

            try
            {
                Db.Exec(Def.DeleteProc, KeyParameter(row));
                Db.Log("XOÁ", Def.Title, key);
                Reload();
            }
            catch (Exception ex)
            {
                UiKit.Error(FindForm(), ex);
            }
        }

        private void OnRefresh(object sender, EventArgs e)
        {
            Reload();
        }

        private void OnSearch(object sender, EventArgs e)
        {
            _page = 1;
            Reload();
        }

        private void OnPrev(object sender, EventArgs e)
        {
            if (_page > 1)
            {
                _page--;
                Reload();
            }
        }

        private void OnNext(object sender, EventArgs e)
        {
            if (_page * PageSize < _total)
            {
                _page++;
                Reload();
            }
        }

        private string Describe(Dictionary<string, object> values)
        {
            object value;
            if (values.TryGetValue(Def.KeyField, out value) && value != null)
                return Convert.ToString(value);
            return "";
        }
    }
}
