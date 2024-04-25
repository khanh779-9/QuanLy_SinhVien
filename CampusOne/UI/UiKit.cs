using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using CampusOne.Data;

namespace CampusOne.UI
{
    internal static class UiKit
    {
        // Thang chữ: chỉ dùng các bậc này, không tự đặt cỡ chữ trong từng màn hình.
        public static readonly Font FontNormal = new Font("Segoe UI", 9F);
        public static readonly Font FontLabel = new Font("Segoe UI", 9F, FontStyle.Bold);
        public static readonly Font FontSection = new Font("Segoe UI", 10F, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 15F, FontStyle.Bold);
        public static readonly Font FontDisplay = new Font("Segoe UI", 20F, FontStyle.Bold);
        public static readonly Font FontMicro = new Font("Segoe UI", 7.5F);

        // Bảng màu: một màu nhấn duy nhất là màu than chì, còn lại là xám và đường kẻ.
        public static readonly Color Ink = Color.FromArgb(17, 17, 17);
        public static readonly Color InkSoft = Color.FromArgb(47, 52, 55);
        public static readonly Color Muted = Color.FromArgb(120, 119, 116);
        public static readonly Color Line = Color.FromArgb(234, 234, 234);
        public static readonly Color LineSoft = Color.FromArgb(240, 240, 239);
        public static readonly Color Canvas = Color.FromArgb(251, 251, 250);

        public static SimpleButton Button(string text, EventHandler onClick, int width = 96)
        {
            SimpleButton btn = new SimpleButton
            {
                Text = text,
                Width = width,
                Height = 30,
                Margin = new Padding(3, 6, 3, 3)
            };
            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        /// <summary>Nút phẳng, viền mảnh: dùng cho thanh công cụ và header.</summary>
        public static SimpleButton FlatButton(string text, EventHandler onClick, int width, bool primary = false)
        {
            SimpleButton btn = new SimpleButton
            {
                Text = text,
                Width = width,
                Height = 30,
                Margin = new Padding(6, 0, 0, 0)
            };

            btn.LookAndFeel.UseDefaultLookAndFeel = false;
            btn.LookAndFeel.Style = DevExpress.LookAndFeel.LookAndFeelStyle.Flat;

            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Options.UseBorderColor = true;
            btn.Appearance.BackColor = primary ? Ink : Color.White;
            btn.Appearance.ForeColor = primary ? Color.White : InkSoft;
            btn.Appearance.BorderColor = primary ? Ink : Line;

            if (onClick != null) btn.Click += onClick;
            return btn;
        }

        public static LabelControl Label(string text, int width = 0, bool bold = false)
        {
            LabelControl lbl = new LabelControl { Text = text, Margin = new Padding(6, 9, 4, 0) };
            if (width > 0) lbl.Width = width;
            if (bold)
            {
                lbl.Appearance.Font = FontLabel;
                lbl.Appearance.Options.UseFont = true;
            }
            return lbl;
        }

        public static void BindGrid(GridControl grid, GridView view, DataTable table)
        {
            grid.DataSource = table;
            grid.ForceInitialize();
            StyleColumns(view, table);
        }

        public static void StyleColumns(GridView view, DataTable table)
        {
            view.OptionsView.ColumnAutoWidth = false;
            view.OptionsView.ShowGroupPanel = false;
            view.OptionsView.ShowFilterPanelMode = ShowFilterPanelMode.Never;
            view.OptionsView.ShowFooter = false;
            view.OptionsView.ShowIndicator = false;
            view.OptionsView.ShowVerticalLines = DefaultBoolean.False;
            view.OptionsView.ShowHorizontalLines = DefaultBoolean.True;
            view.Appearance.HorzLine.BackColor = LineSoft;
            view.Appearance.HorzLine.Options.UseBackColor = true;
            view.OptionsBehavior.Editable = false;
            view.RowHeight = 26;

            foreach (GridColumn col in view.Columns)
            {
                col.Caption = ModuleCatalog.Caption(col.FieldName);
                col.OptionsColumn.AllowEdit = false;
                col.Width = 130;

                if (table != null && col.FieldName != null && table.Columns.Contains(col.FieldName))
                {
                    Type type = table.Columns[col.FieldName].DataType;
                    if (type == typeof(DateTime))
                    {
                        col.DisplayFormat.FormatString = "dd/MM/yyyy";
                    }
                    else if (type == typeof(decimal))
                    {
                        col.DisplayFormat.FormatType = FormatType.Numeric;
                        col.DisplayFormat.FormatString = "n2";
                    }
                    else if (type == typeof(bool))
                    {
                        RepositoryItemCheckEdit repo = new RepositoryItemCheckEdit();
                        repo.ValueChecked = true;
                        repo.ValueUnchecked = false;
                        repo.NullStyle = DevExpress.XtraEditors.Controls.StyleIndeterminate.Unchecked;
                        col.ColumnEdit = repo;
                    }
                }
            }

            try { view.BestFitColumns(); } catch { }

            foreach (GridColumn col in view.Columns)
                if (col.Width > 280) col.Width = 280;
        }

        public static void Error(IWin32Window owner, Exception ex)
        {
            Exception real = ex;
            while (real is System.Reflection.TargetInvocationException && real.InnerException != null)
                real = real.InnerException;

            string msg = real.Message;
            if (real is SqlException)
                msg = real.Message;

            XtraMessageBox.Show(owner, msg, "CampusOne - Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static bool Confirm(IWin32Window owner, string message)
        {
            return XtraMessageBox.Show(owner, message, "CampusOne - Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Info(IWin32Window owner, string message)
        {
            XtraMessageBox.Show(owner, message, "CampusOne",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
