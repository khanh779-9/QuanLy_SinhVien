using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using CampusOne.Data;

namespace CampusOne.UI
{
    public sealed class LoginForm : DevExpress.XtraEditors.XtraForm
    {
        private readonly TextEdit _txtUser;
        private readonly TextEdit _txtPass;
        private readonly LabelControl _lblError;

        public LoginForm()
        {
            Text = "CampusOne - Đăng nhập";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = true;
            ClientSize = new Size(430, 300);
            Font = UiKit.FontNormal;
            BackColor = Color.White;

            LabelControl lblTitle = new LabelControl
            {
                Text = "CampusOne",
                Location = new Point(28, 24),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(360, 36)
            };
            lblTitle.Appearance.Font = UiKit.FontTitle;
            lblTitle.Appearance.Options.UseFont = true;
            lblTitle.Appearance.ForeColor = UiKit.Ink;
            lblTitle.Appearance.Options.UseForeColor = true;

            LabelControl lblSub = new LabelControl
            {
                Text = "Hệ thống quản lý sinh viên",
                Location = new Point(30, 62)
            };
            lblSub.Appearance.ForeColor = UiKit.Muted;
            lblSub.Appearance.Options.UseForeColor = true;

            LabelControl lblUser = new LabelControl { Text = "Tên đăng nhập", Location = new Point(30, 100) };
            _txtUser = new TextEdit { Location = new Point(30, 120), Width = 360 };
            _txtUser.Properties.NullValuePrompt = "admin";

            LabelControl lblPass = new LabelControl { Text = "Mật khẩu", Location = new Point(30, 158) };
            _txtPass = new TextEdit { Location = new Point(30, 178), Width = 360 };
            _txtPass.Properties.PasswordChar = '*';

            _lblError = new LabelControl
            {
                Location = new Point(30, 212),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(360, 18),
                Text = ""
            };
            _lblError.Appearance.ForeColor = Color.Firebrick;
            _lblError.Appearance.Options.UseForeColor = true;

            SimpleButton btnLogin = UiKit.Button("Đăng nhập", OnLogin, 120);
            btnLogin.Location = new Point(270, 240);

            SimpleButton btnExit = UiKit.Button("Thoát", delegate { DialogResult = DialogResult.Cancel; }, 100);
            btnExit.Location = new Point(160, 240);

            Controls.Add(lblTitle);
            Controls.Add(lblSub);
            Controls.Add(lblUser);
            Controls.Add(_txtUser);
            Controls.Add(lblPass);
            Controls.Add(_txtPass);
            Controls.Add(_lblError);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);

            AcceptButton = btnLogin;
            CancelButton = null;

            Shown += delegate { _txtUser.Focus(); };
        }

        private void OnLogin(object sender, EventArgs e)
        {
            _lblError.Text = "";
            string user = (_txtUser.Text ?? "").Trim();
            string pass = _txtPass.Text ?? "";

            if (user.Length == 0 || pass.Length == 0)
            {
                _lblError.Text = "Vui lòng nhập tên đăng nhập và mật khẩu.";
                return;
            }

            try
            {
                Cursor = Cursors.WaitCursor;
                DataTable dt = Db.Table("sp_Auth_Login",
                    Db.Param("@TenDangNhap", SqlDbType.VarChar, user, 50),
                    Db.Param("@MatKhau", SqlDbType.NVarChar, pass, 100));

                if (dt.Rows.Count == 1)
                {
                    AppSession.SetUser(dt.Rows[0]);
                    DialogResult = DialogResult.OK;
                }
                else
                {
                    _lblError.Text = "Không đọc được thông tin tài khoản.";
                }
            }
            catch (Exception ex)
            {
                _lblError.Text = ex.Message;
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // LoginForm
            // 
            this.ClientSize = new System.Drawing.Size(298, 268);
            this.FormBorderEffect = DevExpress.XtraEditors.FormBorderEffect.Shadow;
            this.Name = "LoginForm";
            this.ResumeLayout(false);

        }
    }
}
