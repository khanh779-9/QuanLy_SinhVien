using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using CampusOne.Data;

namespace CampusOne.UI
{
    /// <summary>Form nhập liệu dựng động từ metadata của ModuleDef.</summary>
    public sealed class EditDialog : XtraForm
    {
        public readonly Dictionary<string, object> Values =
            new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

        private readonly List<FieldBinding> _bindings = new List<FieldBinding>();
        private readonly LayoutControl _layout;

        private sealed class FieldBinding
        {
            public ColumnDef Column;
            public Control Editor;
        }

        public EditDialog(ModuleDef def, DataRow row, string infoText)
        {
            bool isNew = row == null;

            Text = (isNew ? "Thêm mới - " : "Cập nhật - ") + def.Title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = UiKit.FontNormal;
            BackColor = Color.White;

            int y = 12;

            if (!string.IsNullOrEmpty(infoText))
            {
                LabelControl info = new LabelControl
                {
                    Text = infoText,
                    Location = new Point(14, 12),
                    AutoSizeMode = LabelAutoSizeMode.None,
                    Size = new Size(520, 20)
                };
                info.Appearance.Font = UiKit.FontLabel;
                info.Appearance.Options.UseFont = true;
                Controls.Add(info);
                y = 40;
            }

            _layout = new LayoutControl
            {
                Location = new Point(8, y),
                Width = 536,
                BackColor = Color.White
            };

            foreach (ColumnDef col in def.Columns)
            {
                if (isNew && col.NoInsert) continue;
                if (!isNew && col.NoUpdate && !col.Key) continue;

                Control editor = CreateEditor(col);
                if (row != null) SetValue(col, editor, row);
                editor.Enabled = !(col.Key) && !(!isNew && col.NoUpdate);

                LayoutControlItem item = new LayoutControlItem();
                item.Control = editor;
                item.Text = col.Caption + (col.Required ? " *" : "");
                _layout.Root.AddItem(item);

                _bindings.Add(new FieldBinding { Column = col, Editor = editor });
            }

            int editorHeight = _layout.GetPreferredSize(Size.Empty).Height;
            if (editorHeight < 60) editorHeight = 60;

            _layout.Height = editorHeight;
            Controls.Add(_layout);

            int bottom = y + editorHeight + 12;

            SimpleButton btnSave = UiKit.Button("Lưu", OnSave, 100);
            SimpleButton btnCancel = UiKit.Button("Huỷ", delegate { DialogResult = DialogResult.Cancel; }, 100);
            btnSave.Location = new Point(444, bottom);
            btnCancel.Location = new Point(336, bottom);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            ClientSize = new Size(552, bottom + 48);
            AcceptButton = btnSave;
            ActiveControl = _bindings.Count > 0 ? _bindings[0].Editor : btnSave;
        }

        private static Control CreateEditor(ColumnDef col)
        {
            switch (col.Kind)
            {
                case EditorKind.Memo:
                {
                    MemoEdit memo = new MemoEdit { Width = 400, Height = 62 };
                    return memo;
                }
                case EditorKind.Int:
                {
                    SpinEdit spin = new SpinEdit { Width = 140 };
                    spin.Properties.IsFloatValue = false;
                    spin.Properties.MinValue = col.MinValue;
                    spin.Properties.MaxValue = col.MaxValue;
                    return spin;
                }
                case EditorKind.Decimal:
                {
                    SpinEdit spin = new SpinEdit { Width = 140 };
                    spin.Properties.IsFloatValue = true;
                    spin.Properties.MinValue = col.MinValue;
                    spin.Properties.MaxValue = col.MaxValue;
                    spin.Properties.Increment = 0.25M;
                    spin.Properties.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric;
                    spin.Properties.DisplayFormat.FormatString = "n2";
                    return spin;
                }
                case EditorKind.Date:
                {
                    DateEdit date = new DateEdit { Width = 160 };
                    date.Properties.DisplayFormat.FormatString = "dd/MM/yyyy";
                    return date;
                }
                case EditorKind.Bool:
                {
                    return new CheckEdit { Text = "" };
                }
                case EditorKind.Combo:
                {
                    ComboBoxEdit combo = new ComboBoxEdit { Width = 260 };
                    combo.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                    if (col.Items != null)
                        foreach (string item in col.Items)
                            combo.Properties.Items.Add(item);
                    return combo;
                }
                case EditorKind.Lookup:
                {
                    LookUpEdit lookup = new LookUpEdit { Width = 400 };
                    LookupData data = Lookups.Resolve(col.Lookup);
                    lookup.Properties.DataSource = data.Table;
                    lookup.Properties.ValueMember = data.ValueField;
                    lookup.Properties.DisplayMember = data.DisplayField;
                    lookup.Properties.NullText = "(chưa chọn)";
                    lookup.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
                    return lookup;
                }
                default:
                    return new TextEdit { Width = 400 };
            }
        }

        private static void SetValue(ColumnDef col, Control editor, DataRow row)
        {
            if (!row.Table.Columns.Contains(col.Field)) return;
            object value = row[col.Field];
            if (value == DBNull.Value) return;

            switch (col.Kind)
            {
                case EditorKind.Memo:
                    ((MemoEdit)editor).Text = Convert.ToString(value);
                    break;
                case EditorKind.Int:
                    ((SpinEdit)editor).Value = Convert.ToDecimal(value);
                    break;
                case EditorKind.Decimal:
                    ((SpinEdit)editor).Value = Convert.ToDecimal(value);
                    break;
                case EditorKind.Date:
                    ((DateEdit)editor).DateTime = Convert.ToDateTime(value);
                    break;
                case EditorKind.Bool:
                    ((CheckEdit)editor).Checked = Convert.ToBoolean(value);
                    break;
                case EditorKind.Combo:
                    ((ComboBoxEdit)editor).EditValue = Convert.ToString(value);
                    break;
                case EditorKind.Lookup:
                    ((LookUpEdit)editor).EditValue = value;
                    break;
                default:
                    ((TextEdit)editor).Text = Convert.ToString(value);
                    break;
            }
        }

        private static object GetValue(FieldBinding binding)
        {
            ColumnDef col = binding.Column;
            Control editor = binding.Editor;

            switch (col.Kind)
            {
                case EditorKind.Memo:
                    return NullIfEmpty(((MemoEdit)editor).Text);
                case EditorKind.Int:
                    return Convert.ToInt32(((SpinEdit)editor).Value);
                case EditorKind.Decimal:
                    return Convert.ToDecimal(((SpinEdit)editor).Value);
                case EditorKind.Date:
                    return ((DateEdit)editor).DateTime.Date;
                case EditorKind.Bool:
                    return ((CheckEdit)editor).Checked;
                case EditorKind.Combo:
                    return NullIfEmpty(Convert.ToString(((ComboBoxEdit)editor).EditValue));
                case EditorKind.Lookup:
                    return ((LookUpEdit)editor).EditValue;
                default:
                    return NullIfEmpty(((TextEdit)editor).Text);
            }
        }

        private static object NullIfEmpty(string value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

        private void OnSave(object sender, EventArgs e)
        {
            Values.Clear();

            foreach (FieldBinding binding in _bindings)
            {
                object value = GetValue(binding);

                if (binding.Column.Required && (value == null || string.IsNullOrWhiteSpace(Convert.ToString(value))))
                {
                    UiKit.Info(this, "Vui lòng nhập: " + binding.Column.Caption);
                    binding.Editor.Focus();
                    return;
                }

                Values[binding.Column.Field] = value;
            }

            DialogResult = DialogResult.OK;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // EditDialog
            // 
            this.ClientSize = new System.Drawing.Size(495, 303);
            this.MinimumSize = new System.Drawing.Size(497, 335);
            this.Name = "EditDialog";
            this.ResumeLayout(false);

        }
    }
}
