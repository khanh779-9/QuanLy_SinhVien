using System;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraBars.Navigation;
using DevExpress.XtraEditors;
using CampusOne.Data;
using CampusOne.UI.Views;

namespace CampusOne.UI
{
    /// <summary>
    /// Cửa sổ chính. Không dùng ribbon hay tab: accordion là nguồn điều hướng duy nhất,
    /// vùng nội dung chỉ hiển thị một màn hình tại một thời điểm.
    /// </summary>
    public sealed class MainForm : XtraForm
    {
        private readonly AccordionControl _nav = new AccordionControl();
        private readonly Panel _content = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly LabelControl _lblModule = new LabelControl();
        private UserControl _current;

        public bool LoggedOut { get; private set; }

        public MainForm()
        {
            Text = "CampusOne";
            WindowState = FormWindowState.Maximized;
            Font = UiKit.FontNormal;
            BackColor = UiKit.Canvas;

            Controls.Add(_content);
            Controls.Add(BuildHeader());
            Controls.Add(BuildNavigation());

            OpenModule(ModuleCatalog.Find("Dashboard"));
        }

        private Panel BuildHeader()
        {
            Panel header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.White };
            header.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiKit.Line))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            LabelControl title = new LabelControl { Text = "CampusOne", Location = new Point(20, 15) };
            title.Appearance.Font = UiKit.FontTitle;
            title.Appearance.Options.UseFont = true;
            title.Appearance.ForeColor = UiKit.Ink;
            title.Appearance.Options.UseForeColor = true;

            _lblModule.Location = new Point(154, 22);
            _lblModule.Appearance.ForeColor = UiKit.Muted;
            _lblModule.Appearance.Options.UseForeColor = true;

            FlowLayoutPanel actions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 680,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                Padding = new Padding(0, 13, 20, 0),
                BackColor = Color.White
            };

            SimpleButton btnExit = UiKit.FlatButton("Thoát", delegate { Close(); }, 62);
            SimpleButton btnLogout = UiKit.FlatButton("Đăng xuất", delegate { Logout(); }, 92);
            SimpleButton btnPassword = UiKit.FlatButton("Đổi mật khẩu", delegate { ChangePassword(); }, 116);

            string displayName = string.IsNullOrWhiteSpace(AppSession.HoTen)
                ? AppSession.TenDangNhap
                : AppSession.HoTen;

            LabelControl user = new LabelControl
            {
                Text = displayName + " · " + AppSession.TenVaiTro,
                Margin = new Padding(0, 9, 14, 0)
            };
            user.Appearance.ForeColor = UiKit.Muted;
            user.Appearance.Options.UseForeColor = true;

            actions.Controls.Add(btnExit);
            actions.Controls.Add(btnLogout);
            actions.Controls.Add(btnPassword);
            actions.Controls.Add(user);

            header.Controls.Add(actions);
            header.Controls.Add(title);
            header.Controls.Add(_lblModule);

            return header;
        }

        private AccordionControl BuildNavigation()
        {
            _nav.Dock = DockStyle.Left;
            _nav.Width = 232;
            _nav.ElementClick += Nav_ElementClick;

            string[] groups =
            {
                ModuleCatalog.GroupTongQuan,
                ModuleCatalog.GroupDanhMuc,
                ModuleCatalog.GroupDaoTao,
                ModuleCatalog.GroupDiem,
                ModuleCatalog.GroupHeThong
            };

            foreach (string groupName in groups)
            {
                AccordionControlElement header = new AccordionControlElement
                {
                    Style = ElementStyle.Group,
                    Text = groupName,
                    Expanded = true
                };

                foreach (ModuleDef def in ModuleCatalog.Modules)
                {
                    if (!string.Equals(def.Group, groupName, StringComparison.Ordinal)) continue;
                    if (!CanOpen(def)) continue;

                    header.Elements.Add(new AccordionControlElement
                    {
                        Style = ElementStyle.Item,
                        Text = def.Title,
                        Tag = def
                    });
                }

                if (header.Elements.Count > 0)
                    _nav.Elements.Add(header);
            }

            return _nav;
        }

        private static bool CanOpen(ModuleDef def)
        {
            if (string.Equals(def.Special, "dashboard", StringComparison.Ordinal)) return true;
            return AppSession.Has(def.ViewPermission);
        }

        private void Nav_ElementClick(object sender, ElementClickEventArgs e)
        {
            ModuleDef def = e.Element == null ? null : e.Element.Tag as ModuleDef;
            if (def == null) return;

            _nav.SelectedElement = e.Element;
            OpenModule(def);
        }

        private void OpenModule(ModuleDef def)
        {
            if (def == null) return;

            try
            {
                Cursor = Cursors.WaitCursor;

                UserControl view;
                switch (def.Special)
                {
                    case "dashboard":
                        view = new DashboardView(def);
                        break;
                    case "diem":
                        view = new DiemView(def);
                        break;
                    case "dangky":
                        view = new DangKyView(def);
                        break;
                    case "taikhoan":
                        view = new TaiKhoanView(def);
                        break;
                    case "phanquyen":
                        view = new PhanQuyenView(def);
                        break;
                    default:
                        view = new BaseModuleView(def);
                        break;
                }

                view.Dock = DockStyle.Fill;

                _content.SuspendLayout();
                if (_current != null)
                {
                    _content.Controls.Remove(_current);
                    _current.Dispose();
                }

                _current = view;
                _content.Controls.Add(view);
                _content.ResumeLayout();

                _lblModule.Text = def.Title;
            }
            catch (Exception ex)
            {
                UiKit.Error(this, ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void ChangePassword()
        {
            using (PasswordDialog dialog = new PasswordDialog("Đổi mật khẩu", true))
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    Db.Exec("sp_Auth_DoiMatKhau",
                        Db.Param("@TenDangNhap", System.Data.SqlDbType.VarChar, AppSession.TenDangNhap, 50),
                        Db.Param("@MatKhauCu", System.Data.SqlDbType.NVarChar, dialog.MatKhauCu, 100),
                        Db.Param("@MatKhauMoi", System.Data.SqlDbType.NVarChar, dialog.MatKhauMoi, 100));

                    Db.Log("ĐỔI MẬT KHẨU", AppSession.TenDangNhap, null);
                    UiKit.Info(this, "Đã đổi mật khẩu.");
                }
                catch (Exception ex)
                {
                    UiKit.Error(this, ex);
                }
            }
        }

        private void Logout()
        {
            if (!UiKit.Confirm(this, "Đăng xuất khỏi phiên làm việc hiện tại?")) return;

            Db.Log("ĐĂNG XUẤT", AppSession.TenDangNhap, null);
            LoggedOut = true;
            Close();
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(495, 303);
            this.MinimumSize = new System.Drawing.Size(497, 335);
            this.Name = "MainForm";
            this.ResumeLayout(false);

        }
    }
}
