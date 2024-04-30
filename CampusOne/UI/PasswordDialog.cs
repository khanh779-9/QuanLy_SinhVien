using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using CampusOne.Data;

namespace CampusOne.UI
{
    public sealed class PasswordDialog : XtraForm
    {
        private readonly TextEdit _txtOld;
        private readonly TextEdit _txtNew;
        private readonly TextEdit _txtConfirm;
        private readonly bool _requireOld;

        public string MatKhauCu { get; private set; }
        public string MatKhauMoi { get; private set; }

        public PasswordDialog(string title, bool requireOld)
        {
            _requireOld = requireOld;

            Text = title;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            Font = UiKit.FontNormal;
            BackColor = Color.White;
            ClientSize = new Size(390, requireOld ? 220 : 160);

            int y = 18;

            if (requireOld)
            {
                Controls.Add(new LabelControl { Text = "Mật khẩu hiện tại", Location = new Point(18, y) });
                _txtOld = new TextEdit { Location = new Point(18, y + 20), Width = 340 };
                _txtOld.Properties.PasswordChar = '*';
                Controls.Add(_txtOld);
                y += 56;
            }

            Controls.Add(new LabelControl { Text = "Mật khẩu mới", Location = new Point(18, y) });
            _txtNew = new TextEdit { Location = new Point(18, y + 20), Width = 340 };
            _txtNew.Properties.PasswordChar = '*';
            Controls.Add(_txtNew);
            y += 56;

            Controls.Add(new LabelControl { Text = "Nhập lại mật khẩu mới", Location = new Point(18, y) });
            _txtConfirm = new TextEdit { Location = new Point(18, y + 20), Width = 340 };
            _txtConfirm.Properties.PasswordChar = '*';
            Controls.Add(_txtConfirm);

            SimpleButton btnOk = UiKit.Button("Đồng ý", OnOk, 100);
            btnOk.Location = new Point(258, ClientSize.Height - 44);
            SimpleButton btnCancel = UiKit.Button("Huỷ", delegate { DialogResult = DialogResult.Cancel; }, 100);
            btnCancel.Location = new Point(150, ClientSize.Height - 44);
            Controls.Add(btnOk);
            Controls.Add(btnCancel);

            AcceptButton = btnOk;
            Shown += delegate { if (requireOld) _txtOld.Focus(); else _txtNew.Focus(); };
        }

        private void OnOk(object sender, EventArgs e)
        {
            string newPass = _txtNew.Text ?? "";
            string confirm = _txtConfirm.Text ?? "";

            if (newPass.Length < 6)
            {
                UiKit.Info(this, "Mật khẩu phải có ít nhất 6 ký tự.");
                _txtNew.Focus();
                return;
            }

            if (newPass != confirm)
            {
                UiKit.Info(this, "Mật khẩu nhập lại không khớp.");
                _txtConfirm.Focus();
                return;
            }

            MatKhauCu = _requireOld ? (_txtOld.Text ?? "") : null;
            MatKhauMoi = newPass;
            DialogResult = DialogResult.OK;
        }
    }
}
