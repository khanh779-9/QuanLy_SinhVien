using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using CampusOne.Data;

namespace CampusOne.UI.Views
{
    public sealed class DashboardView : XtraUserControl
    {
        private readonly TableLayoutPanel _tiles;
        private readonly GridControl _gridKhoa;
        private readonly GridView _viewKhoa;
        private readonly GridControl _gridMon;
        private readonly GridView _viewMon;

        public DashboardView(ModuleDef def)
        {
            Dock = DockStyle.Fill;
            BackColor = Color.White;
            Font = UiKit.FontNormal;

            // Sáu cột bằng nhau: lề và khoảng cách đều, không phụ thuộc độ dài nội dung.
            _tiles = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 90,
                ColumnCount = 6,
                RowCount = 1,
                Padding = new Padding(20, 16, 20, 0),
                BackColor = Color.White
            };
            _tiles.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            for (int i = 0; i < 6; i++)
                _tiles.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / 6F));

            TableLayoutPanel body = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Padding = new Padding(20, 4, 20, 16),
                BackColor = Color.White
            };
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            body.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

            _gridKhoa = new GridControl { Dock = DockStyle.Fill };
            _viewKhoa = new GridView();
            _gridKhoa.MainView = _viewKhoa;
            _gridKhoa.ViewCollection.Add(_viewKhoa);

            _gridMon = new GridControl { Dock = DockStyle.Fill };
            _viewMon = new GridView();
            _gridMon.MainView = _viewMon;
            _gridMon.ViewCollection.Add(_viewMon);

            body.Controls.Add(Section("Sinh viên theo khoa", _gridKhoa), 0, 0);
            body.Controls.Add(Section("Điểm trung bình theo môn", _gridMon), 0, 1);

            Controls.Add(body);
            Controls.Add(_tiles);

            Load += delegate { LoadData(); };
        }

        private static Panel Section(string title, GridControl grid)
        {
            Panel panel = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 0, 0, 4) };

            LabelControl label = new LabelControl
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 30,
                Padding = new Padding(0, 8, 0, 0)
            };
            label.Appearance.Font = UiKit.FontSection;
            label.Appearance.Options.UseFont = true;
            label.Appearance.ForeColor = UiKit.Ink;
            label.Appearance.Options.UseForeColor = true;

            panel.Controls.Add(grid);
            panel.Controls.Add(label);
            return panel;
        }

        private void LoadData()
        {
            try
            {
                Cursor = Cursors.WaitCursor;

                _tiles.Controls.Clear();
                DataTable overview = Db.Table("sp_ThongKe_TongQuan");

                if (overview.Rows.Count == 1)
                {
                    DataRow r = overview.Rows[0];
                    _tiles.Controls.Add(Tile("Tổng sinh viên", r["TongSinhVien"], 0, 5), 0, 0);
                    _tiles.Controls.Add(Tile("Đang học", r["SinhVienDangHoc"], 1, 5), 1, 0);
                    _tiles.Controls.Add(Tile("Giảng viên", r["TongGiangVien"], 2, 5), 2, 0);
                    _tiles.Controls.Add(Tile("Môn học", r["TongMonHoc"], 3, 5), 3, 0);
                    _tiles.Controls.Add(Tile("Lớp học phần", r["TongLopHocPhan"], 4, 5), 4, 0);
                    _tiles.Controls.Add(Tile("Điểm TB toàn trường",
                        r["DiemTrungBinhToanTruong"] == DBNull.Value ? "-" : r["DiemTrungBinhToanTruong"], 5, 5), 5, 0);
                }

                UiKit.BindGrid(_gridKhoa, _viewKhoa, Db.Table("sp_ThongKe_SinhVienTheoKhoa"));
                UiKit.BindGrid(_gridMon, _viewMon, Db.Table("sp_ThongKe_DiemTheoMon"));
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

        private static Panel Tile(string caption, object value, int index, int last)
        {
            Panel tile = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = index == last ? new Padding(0, 0, 0, 0) : new Padding(0, 0, 12, 0),
                BackColor = Color.White
            };

            tile.Paint += delegate(object sender, PaintEventArgs e)
            {
                using (Pen pen = new Pen(UiKit.Line))
                {
                    Rectangle r = new Rectangle(0, 0, tile.Width - 1, tile.Height - 1);
                    e.Graphics.DrawLine(pen, r.Left, r.Top, r.Left, r.Bottom);
                    e.Graphics.DrawLine(pen, r.Left, r.Top, 26, r.Top);
                    e.Graphics.DrawLine(pen, r.Right, r.Top, r.Right, r.Bottom);
                    e.Graphics.DrawLine(pen, r.Left, r.Bottom, r.Right, r.Bottom);
                }
            };

            LabelControl number = new LabelControl
            {
                Text = Convert.ToString(value),
                Location = new Point(14, 10)
            };
            number.Appearance.Font = UiKit.FontDisplay;
            number.Appearance.Options.UseFont = true;
            number.Appearance.ForeColor = UiKit.Ink;
            number.Appearance.Options.UseForeColor = true;

            LabelControl label = new LabelControl
            {
                Text = caption.ToUpperInvariant(),
                Location = new Point(16, 48)
            };
            label.Appearance.Font = UiKit.FontMicro;
            label.Appearance.Options.UseFont = true;
            label.Appearance.ForeColor = UiKit.Muted;
            label.Appearance.Options.UseForeColor = true;

            tile.Controls.Add(number);
            tile.Controls.Add(label);
            return tile;
        }
    }
}
