using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QLHienvatnet.Helpers
{
    /// <summary>
    /// BẢNG MÀU & TIỆN ÍCH STYLE DÙNG CHUNG CHO TOÀN BỘ TRANG QUẢN TRỊ.
    ///
    /// MỤC ĐÍCH CỦA PHẦN NÀY:
    /// - Định nghĩa MỘT bảng màu duy nhất cho toàn app để giao diện đồng nhất, bớt "cổ điển",
    ///   trở nên hiện đại, tươi mới và bắt mắt hơn.
    /// - Các màn hình (Form/UserControl) chỉ tham chiếu tới các màu ở đây, không tự đặt màu rời rạc.
    ///
    /// BẢNG MÀU MỚI (thay cho kiểu navy đậm + vàng kim "cổ điển"):
    /// - Màu nền sidebar/điểm nhấn tối: slate đậm hiện đại thay vì navy cổ điển.
    /// - Màu nhấn chính (trước đây đặt tên "Gold", nay giữ tên cũ cho tương thích nhưng đổi sang
    ///   TEAL/XANH NGỌC sáng, tươi, dễ chịu thay vì vàng kim trầm).
    /// - Nền canvas sáng, thẻ (card) trắng, viền mềm, chữ tối/slate cho dễ đọc.
    /// - Các màu trạng thái Success/Warning/Danger/Info rõ ràng, tươi hiện đại.
    /// </summary>
    public static class Theme
    {
        // ================= NỀN TỐI (sidebar, điểm nhấn tối) =================
        // Trước đây là navy/indigo cổ điển -> nay dùng slate đậm hiện đại.
        public static readonly Color NavyDeep = Color.FromArgb(15, 23, 42);      // slate-900 (sidebar tối)
        public static readonly Color Navy = Color.FromArgb(30, 41, 59);          // slate-800
        public static readonly Color NavyHover = Color.FromArgb(51, 65, 85);     // slate-700 (hover)
        public static readonly Color NavySoft = Color.FromArgb(20, 184, 166);    // teal-500 (nhấn sáng)

        // ================= MÀU NHẤN CHÍNH =================
        // Giữ NGUYÊN tên biến cũ ("Gold*") để không phá vỡ code đã dùng Theme,
        // nhưng ĐỔI giá trị sang TEAL tươi hiện đại thay vì vàng kim cổ điển.
        public static readonly Color Gold = Color.FromArgb(20, 184, 166);        // teal-500: màu nhấn chính
        public static readonly Color GoldSoft = Color.FromArgb(94, 234, 212);    // teal-300: nhấn nhạt
        public static readonly Color GoldPale = Color.FromArgb(240, 253, 250);   // teal-50: nền nhấn rất nhạt

        // ================= NỀN & THẺ =================
        public static readonly Color Background = Color.FromArgb(241, 245, 249); // slate-100: nền canvas
        public static readonly Color BackgroundAlt = Color.FromArgb(226, 232, 240);// slate-200
        public static readonly Color Surface = Color.White;                      // nền thẻ/card
        public static readonly Color SurfaceSoft = Color.FromArgb(248, 250, 252);// slate-50

        // ================= CHỮ =================
        public static readonly Color Text = Color.FromArgb(15, 23, 42);          // slate-900
        public static readonly Color Muted = Color.FromArgb(100, 116, 139);      // slate-500
        public static readonly Color MutedLight = Color.FromArgb(148, 163, 184); // slate-400

        // ================= VIỀN =================
        public static readonly Color Border = Color.FromArgb(226, 232, 240);     // slate-200
        public static readonly Color BorderLight = Color.FromArgb(241, 245, 249);// slate-100
        public static readonly Color Selection = Color.FromArgb(204, 251, 241);  // teal-100 (dòng chọn)
        public static readonly Color AlternateRow = Color.FromArgb(248, 250, 252);

        // ================= TRẠNG THÁI (tươi, hiện đại) =================
        public static readonly Color Success = Color.FromArgb(16, 185, 129);     // emerald-500
        public static readonly Color SuccessSoft = Color.FromArgb(236, 253, 245);
        public static readonly Color Warning = Color.FromArgb(245, 158, 11);     // amber-500
        public static readonly Color WarningSoft = Color.FromArgb(255, 251, 235);
        public static readonly Color Danger = Color.FromArgb(239, 68, 68);       // red-500
        public static readonly Color DangerSoft = Color.FromArgb(254, 242, 242);
        public static readonly Color Info = Color.FromArgb(59, 130, 246);        // blue-500
        public static readonly Color InfoSoft = Color.FromArgb(239, 246, 255);
        public static readonly Color Neutral = Color.FromArgb(226, 232, 240);    // slate-200

        // ================= TÊN CŨ (giữ lại để tương thích ngược) =================
        public static readonly Color NavyLight = NavyHover;
        public static readonly Color Primary = Gold;                             // trước là navy -> nay teal
        public static readonly Color PrimaryHover = Color.FromArgb(13, 148, 136);// teal-600

        // ================= FONT =================
        public static Font FontRegular(float size) => new Font("Segoe UI", size, FontStyle.Regular);
        public static Font FontMedium(float size) => new Font("Segoe UI", size, FontStyle.Bold);
        public static Font FontSemi(float size) => new Font("Segoe UI Semibold", size, FontStyle.Regular);

        /// <summary>
        /// Style cho nút "đặc" (nền đặc màu, chữ trắng/tươi). Tự thêm hiệu ứng hover nhẹ.
        /// </summary>
        public static void StyleButton(Button button, Color backColor, Color foreColor)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.BackColor = backColor;
            button.ForeColor = foreColor;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.Font = FontMedium(button.Font.Size < 9f ? 9f : button.Font.Size);
            button.FlatAppearance.MouseOverBackColor = Blend(backColor, Color.White, 0.10f);
            button.FlatAppearance.MouseDownBackColor = Blend(backColor, Color.Black, 0.10f);
        }

        private static Color Blend(Color from, Color to, float amount)
        {
            amount = Math.Max(0, Math.Min(1, amount));
            int r = (int)(from.R + (to.R - from.R) * amount);
            int g = (int)(from.G + (to.G - from.G) * amount);
            int b = (int)(from.B + (to.B - from.B) * amount);
            return Color.FromArgb(r, g, b);
        }

        /// <summary>Style cho nút "viền" (nền trắng, viền màu).</summary>
        public static void StyleOutlineButton(Button button, Color borderColor, Color foreColor)
        {
            if (button == null) return;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = borderColor;
            button.BackColor = Surface;
            button.ForeColor = foreColor;
            button.Cursor = Cursors.Hand;
            button.UseVisualStyleBackColor = false;
            button.FlatAppearance.MouseOverBackColor = SurfaceSoft;
            button.FlatAppearance.MouseDownBackColor = Background;
        }

        /// <summary>
        /// Style cho DataGridView: tiêu đề tối, dòng xen kẽ, viền mềm, dòng chọn tô teal nhạt.
        /// Mục đích: bảng hiện vật/số liệu trông gọn, dễ đọc, bớt "cổ điển".
        /// </summary>
        public static void StyleGrid(DataGridView grid)
        {
            if (grid == null) return;
            grid.BackgroundColor = Surface;
            grid.GridColor = BorderLight;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Font = FontMedium(9.2F);
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            grid.DefaultCellStyle.BackColor = Surface;
            grid.DefaultCellStyle.ForeColor = Text;
            grid.DefaultCellStyle.Font = FontRegular(9.2F);
            grid.DefaultCellStyle.SelectionBackColor = Selection;
            grid.DefaultCellStyle.SelectionForeColor = NavyDeep;
            grid.DefaultCellStyle.Padding = new Padding(6, 0, 0, 0);
            grid.RowTemplate.Height = 38;
            grid.AlternatingRowsDefaultCellStyle.BackColor = AlternateRow;
            grid.AlternatingRowsDefaultCellStyle.ForeColor = Text;
            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = Selection;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = NavyDeep;
        }

        public static Panel CreateCard(Control parent, DockStyle dock = DockStyle.Fill, Padding? padding = null)
        {
            Panel pnl = new Panel
            {
                Dock = dock,
                BackColor = Surface,
                Padding = padding ?? new Padding(16),
                Margin = new Padding(0)
            };
            pnl.Paint += (s, e) => DrawCardBorder(pnl, e.Graphics);
            parent?.Controls.Add(pnl);
            return pnl;
        }

        /// <summary>Vẽ viền card bo góc mềm + có thể thêm dải màu nhấn ở mép trên.</summary>
        public static void DrawCardBorder(Control c, Graphics g, int accentTop = 0, Color? accentColor = null)
        {
            if (c == null || g == null || c.Width < 2 || c.Height < 2) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (Pen p = new Pen(Border, 1f))
                g.DrawRectangle(p, 0, 0, c.Width - 1, c.Height - 1);
            if (accentTop > 0)
            {
                using (SolidBrush b = new SolidBrush(accentColor ?? Gold))
                    g.FillRectangle(b, 0, 0, c.Width, accentTop);
            }
        }

        public static Panel CreateSectionHeader(string title, string subtitle, out Label lblSubtitle)
        {
            Panel p = new Panel { Dock = DockStyle.Top, Height = subtitle == null ? 44 : 58, BackColor = Color.Transparent };
            Label lblTitle = new Label
            {
                Text = title,
                AutoSize = true,
                Location = new Point(0, 0),
                Font = FontMedium(11.5F),
                ForeColor = NavyDeep
            };
            p.Controls.Add(lblTitle);
            lblSubtitle = new Label
            {
                Text = subtitle ?? "",
                AutoSize = true,
                Location = new Point(0, 28),
                Font = FontRegular(9F),
                ForeColor = Muted,
                Visible = !string.IsNullOrWhiteSpace(subtitle)
            };
            p.Controls.Add(lblSubtitle);
            return p;
        }

        public static void ApplyControlTree(Control root)
        {
            if (root == null) return;

            root.Font = FontRegular(root.Font == null || root.Font.Size < 8F ? 9.5F : root.Font.Size);
            if (root is UserControl)
                root.BackColor = Background;

            foreach (Control child in root.Controls)
            {
                ApplyControlStyle(child);
                ApplyControlTree(child);
            }
        }

        private static void ApplyControlStyle(Control control)
        {
            if (control == null) return;

            if (control is Label)
            {
                if (control.ForeColor == SystemColors.ControlText)
                    control.ForeColor = Text;
                return;
            }

            if (control is TextBoxBase)
            {
                TextBoxBase input = (TextBoxBase)control;
                input.BorderStyle = BorderStyle.FixedSingle;
                input.BackColor = Surface;
                input.ForeColor = Text;
                input.Font = FontRegular(9.5F);
                return;
            }

            if (control is ComboBox)
            {
                ComboBox combo = (ComboBox)control;
                combo.FlatStyle = FlatStyle.Flat;
                combo.BackColor = Surface;
                combo.ForeColor = Text;
                combo.Font = FontRegular(9.5F);
                return;
            }

            if (control is DateTimePicker)
            {
                DateTimePicker picker = (DateTimePicker)control;
                picker.CalendarMonthBackground = Surface;
                picker.CalendarForeColor = Text;
                picker.Font = FontRegular(9.5F);
                return;
            }

            if (control is NumericUpDown)
            {
                NumericUpDown number = (NumericUpDown)control;
                number.BorderStyle = BorderStyle.FixedSingle;
                number.BackColor = Surface;
                number.ForeColor = Text;
                number.Font = FontRegular(9.5F);
                return;
            }

            if (control is DataGridView)
            {
                StyleGrid((DataGridView)control);
                return;
            }

            if (control is Button)
            {
                Button button = (Button)control;
                button.Font = FontMedium(button.Font == null || button.Font.Size < 9F ? 9F : button.Font.Size);
                button.Cursor = Cursors.Hand;
                button.UseVisualStyleBackColor = false;
                return;
            }

            if (control is CheckBox || control is RadioButton)
                control.ForeColor = Text;
        }
    }
}
