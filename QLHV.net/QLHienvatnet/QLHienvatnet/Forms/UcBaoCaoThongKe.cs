using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcBaoCaoThongKe : UserControl
    {
        private DateTimePicker dtpTuNgay;
        private DateTimePicker dtpDenNgay;
        private CheckBox chkLocNgay;
        private Button btnTaiBaoCao;
        private Button btnXuatCsv;
        private Button btnXuatPdf;
        private Label lblCapNhatLuc;
        private ComboBox cboPeriod;            // Tất cả / Tháng / Quý / Năm
        private DataGridView dgvTheoThoiGian;  // Bảng thống kê theo tháng/quý/năm

        private Label lblTongHienVat;
        private Label lblHienVatChoDuyet;
        private Label lblTongGiaTri;
        private Label lblPhieuChoDuyet;
        private Label lblTongPhieuNhap;
        private Label lblTongNhanVien;

        private DataGridView dgvTheoLoai;
        private DataGridView dgvTheoTrangThai;
        private DataGridView dgvTheoViTri;
        private DataGridView dgvPhieuNhap;
        private DataGridView dgvDonDuyet;
        private DataGridView dgvHienVat;
        private DataGridView dgvNhanVien;
        private DataGridView dgvTaiKhoan;
        private DataGridView dgvDauGia;
        private DataGridView dgvChiTietNhanVien;
        private DataGridView dgvNhatKyHeThong;

        private Chart chartLoai;
        private Chart chartTrangThai;
        private Chart chartPhieuNhap;
        private Chart chartDonDuyet;

        private Panel pnlContent;
        private Panel pnlToolbar;
        private FlowLayoutPanel flowFilter;
        private Panel secKpi;
        private Panel secChart;
        private Panel secTabs;
        private TableLayoutPanel _layoutRoot;
        private TableLayoutPanel cardsHost;
        private TableLayoutPanel chartsHost;
        private readonly List<Panel> _kpiCards = new List<Panel>();
        private readonly List<Panel> _chartCards = new List<Panel>();
        private int _reflowWidth = -1;
        private int _layoutMode = -1;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color borderSubtle = Theme.Border;
        private readonly Color textMuted = Theme.Muted;

        // MSChart throws ArgumentException if layout gives the control a 0px side.
        private sealed class SafeChart : Chart
        {
            public SafeChart()
            {
                MinimumSize = new Size(10, 10);
            }

            protected override void OnResize(EventArgs e)
            {
                if (Width <= 0 || Height <= 0) return;
                try { base.OnResize(e); }
                catch (ArgumentException) { }
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (Width < 2 || Height < 2) return;
                try { base.OnPaint(e); }
                catch (ArgumentException) { }
                catch (OverflowException) { }
            }
        }

        public UcBaoCaoThongKe()
        {
            InitializeComponent();
            TaiBaoCao();
        }

        private void InitializeComponent()
        {
            BackColor = bgCanvas;
            Dock = DockStyle.Fill;
            Font = Theme.FontRegular(9.5F);
            AutoScroll = false;
            DoubleBuffered = true;

            pnlToolbar = TaoThanhCongCu();
            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = bgCanvas,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            secKpi = TaoSection("Chỉ số tổng hợp", out Panel kpiBody);
            cardsHost = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = surface
            };
            kpiBody.Controls.Add(cardsHost);
            ThemTheChiSo("Hiện vật đã duyệt", Color.FromArgb(33, 82, 138), out lblTongHienVat);
            ThemTheChiSo("Hiện vật chờ duyệt", Theme.Warning, out lblHienVatChoDuyet);
            ThemTheChiSo("Tổng giá trị ước tính", Color.FromArgb(30, 126, 92), out lblTongGiaTri);
            ThemTheChiSo("Đơn chờ duyệt", Theme.Gold, out lblPhieuChoDuyet);
            ThemTheChiSo("Phiếu nhập", Color.FromArgb(52, 98, 148), out lblTongPhieuNhap);
            ThemTheChiSo("Nhân viên đang làm", Color.FromArgb(71, 85, 105), out lblTongNhanVien);

            secChart = TaoSection("Biểu đồ phân tích", out Panel chartBody);
            chartsHost = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = surface
            };
            chartBody.Controls.Add(chartsHost);
            chartLoai = ThemBieuDo("Hiện vật theo loại", SeriesChartType.Bar);
            chartTrangThai = ThemBieuDo("Trạng thái duyệt", SeriesChartType.Doughnut);
            chartPhieuNhap = ThemBieuDo("Phiếu nhập theo tháng", SeriesChartType.Column);
            chartDonDuyet = ThemBieuDo("Đơn duyệt theo trạng thái", SeriesChartType.Doughnut);

            secTabs = TaoSection("Chi tiết số liệu", out Panel tabBody);
            tabBody.Controls.Add(TaoTabs());

            pnlContent.Controls.Add(secKpi);
            pnlContent.Controls.Add(secChart);
            pnlContent.Controls.Add(secTabs);

            _layoutRoot = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = bgCanvas,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            _layoutRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            _layoutRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _layoutRoot.Controls.Add(pnlToolbar, 0, 0);
            _layoutRoot.Controls.Add(pnlContent, 0, 1);
            Controls.Add(_layoutRoot);

            pnlContent.Resize += (s, e) => Reflow();
            pnlToolbar.Resize += (s, e) => ReflowToolbar();
            Load += (s, e) => Reflow();
            Reflow();
        }

        private Panel TaoThanhCongCu()
        {
            Panel bar = new Panel
            {
                Dock = DockStyle.Fill,
                Height = 108,
                BackColor = surface,
                Padding = new Padding(0)
            };
            bar.Paint += (s, e) =>
            {
                e.Graphics.FillRectangle(new SolidBrush(gold), 0, 0, 4, bar.Height);
                using (var pen = new Pen(borderSubtle))
                    e.Graphics.DrawLine(pen, 0, bar.Height - 1, bar.Width, bar.Height - 1);
            };

            Label eyebrow = new Label
            {
                Text = "TRUNG TÂM ĐIỀU HÀNH",
                AutoSize = true,
                Font = Theme.FontMedium(7.6F),
                ForeColor = gold,
                Location = new Point(18, 10)
            };
            Label title = new Label
            {
                Text = "Báo cáo thống kê quản trị",
                AutoSize = true,
                Font = Theme.FontSemi(16F),
                ForeColor = navyDeep,
                Location = new Point(16, 26)
            };
            lblCapNhatLuc = new Label
            {
                Text = "Theo dõi tổng quan hiện vật, kho, nhập liệu, phê duyệt, nhân sự và hoạt động hệ thống",
                Location = new Point(18, 56),
                Size = new Size(640, 18),
                Font = Theme.FontRegular(8.8F),
                ForeColor = textMuted
            };

            flowFilter = new FlowLayoutPanel
            {
                Location = new Point(16, 82),
                Size = new Size(860, 36),
                WrapContents = false,
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            Label lblKy = new Label
            {
                Text = "Kỳ tổng hợp",
                AutoSize = true,
                Font = Theme.FontMedium(8.4F),
                ForeColor = textMuted,
                Margin = new Padding(0, 8, 6, 0)
            };
            cboPeriod = new ComboBox
            {
                Width = 108,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = Theme.FontRegular(9F),
                Margin = new Padding(0, 4, 14, 4)
            };
            cboPeriod.Items.AddRange(new object[] { "Tất cả", "Tháng", "Quý", "Năm" });
            cboPeriod.SelectedIndex = 0;

            chkLocNgay = new CheckBox
            {
                Text = "Khoảng ngày",
                AutoSize = true,
                Font = Theme.FontMedium(8.8F),
                ForeColor = navyDeep,
                Margin = new Padding(0, 7, 8, 0)
            };
            dtpTuNgay = new DateTimePicker
            {
                Width = 118,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = Theme.FontRegular(9F),
                Value = new DateTime(DateTime.Today.Year, 1, 1),
                Enabled = false,
                Margin = new Padding(0, 4, 4, 4)
            };
            Label lblDen = new Label
            {
                Text = "—",
                AutoSize = true,
                ForeColor = textMuted,
                Margin = new Padding(2, 8, 4, 0)
            };
            dtpDenNgay = new DateTimePicker
            {
                Width = 118,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy",
                Font = Theme.FontRegular(9F),
                Value = DateTime.Today,
                Enabled = false,
                Margin = new Padding(0, 4, 12, 4)
            };
            chkLocNgay.CheckedChanged += (s, e) =>
            {
                dtpTuNgay.Enabled = chkLocNgay.Checked;
                dtpDenNgay.Enabled = chkLocNgay.Checked;
            };

            btnTaiBaoCao = TaoNut("Tải báo cáo", navyMid, Color.White);
            btnTaiBaoCao.Click += (s, e) => TaiBaoCao();
            btnXuatCsv = TaoNut("Xuất CSV", gold, Color.White);
            btnXuatCsv.Click += (s, e) => XuatTatCaCsv();
            btnXuatPdf = TaoNut("Xuất PDF", Color.FromArgb(158, 48, 54), Color.White);
            btnXuatPdf.Click += (s, e) => XuatTatCaPdf();

            flowFilter.Controls.Add(lblKy);
            flowFilter.Controls.Add(cboPeriod);
            flowFilter.Controls.Add(chkLocNgay);
            flowFilter.Controls.Add(dtpTuNgay);
            flowFilter.Controls.Add(lblDen);
            flowFilter.Controls.Add(dtpDenNgay);
            flowFilter.Controls.Add(btnTaiBaoCao);
            flowFilter.Controls.Add(btnXuatCsv);
            flowFilter.Controls.Add(btnXuatPdf);

            bar.Controls.Add(eyebrow);
            bar.Controls.Add(title);
            bar.Controls.Add(lblCapNhatLuc);
            bar.Controls.Add(flowFilter);
            return bar;
        }

        private Button TaoNut(string text, Color bg, Color fg)
        {
            Button btn = new Button
            {
                Text = text,
                Size = new Size(112, 32),
                Margin = new Padding(0, 2, 8, 2),
                FlatStyle = FlatStyle.Flat,
                Font = Theme.FontMedium(9F),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            Theme.StyleButton(btn, bg, fg);
            return btn;
        }

        private Panel TaoSection(string title, out Panel body)
        {
            Panel sec = new Panel { BackColor = Color.Transparent };
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(12, 8, 12, 12),
                Margin = new Padding(0)
            };
            card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics, 3, gold);

            Label cap = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 28,
                Font = Theme.FontSemi(11F),
                ForeColor = navyDeep,
                TextAlign = ContentAlignment.MiddleLeft
            };
            body = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0) };
            card.Controls.Add(body);
            card.Controls.Add(cap);
            sec.Controls.Add(card);
            return sec;
        }

        private void ThemTheChiSo(string title, Color accent, out Label value)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Margin = new Padding(4),
                Padding = new Padding(10, 8, 8, 6)
            };
            card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics, 3, accent);
            Label cap = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 34,
                Font = Theme.FontRegular(8.2F),
                ForeColor = textMuted
            };
            value = new Label
            {
                Text = "0",
                Dock = DockStyle.Fill,
                Font = Theme.FontSemi(15F),
                ForeColor = navyDeep,
                TextAlign = ContentAlignment.MiddleLeft
            };
            card.Controls.Add(value);
            card.Controls.Add(cap);
            _kpiCards.Add(card);
        }

        private Chart ThemBieuDo(string title, SeriesChartType type)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(4),
                Padding = new Padding(8, 6, 8, 8)
            };
            card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics, 0, gold);
            Label cap = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 22,
                Font = Theme.FontSemi(9F),
                ForeColor = navyDeep
            };

            Chart chart = new SafeChart { Dock = DockStyle.Fill, BackColor = Color.White };
            ChartArea area = new ChartArea("main") { BackColor = Color.White };
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(226, 232, 240);
            area.AxisX.LineColor = borderSubtle;
            area.AxisY.LineColor = borderSubtle;
            area.AxisX.LabelStyle.ForeColor = textMuted;
            area.AxisY.LabelStyle.ForeColor = textMuted;
            area.AxisX.LabelStyle.Font = Theme.FontRegular(8F);
            area.AxisY.LabelStyle.Font = Theme.FontRegular(8F);
            area.AxisX.Interval = 1;
            if (type == SeriesChartType.Bar)
                area.AxisX.MajorGrid.Enabled = false;
            chart.ChartAreas.Add(area);

            Series series = new Series("S")
            {
                ChartType = type,
                Font = Theme.FontMedium(8F),
                IsValueShownAsLabel = type != SeriesChartType.Bar
            };
            if (type == SeriesChartType.Doughnut)
            {
                series["DoughnutRadius"] = "58";
                series["PieLabelStyle"] = "Disabled";
                series.IsValueShownAsLabel = false;
                chart.Legends.Add(new Legend
                {
                    Docking = Docking.Bottom,
                    Font = Theme.FontRegular(7.8F),
                    ForeColor = navyDeep
                });
            }
            else
            {
                series["PointWidth"] = "0.55";
                series.LabelForeColor = navyDeep;
            }
            chart.Series.Add(series);
            card.Controls.Add(chart);
            card.Controls.Add(cap);
            _chartCards.Add(card);
            return chart;
        }

        private TabControl TaoTabs()
        {
            TabControl tabs = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = Theme.FontRegular(9F),
                Multiline = true,
                Padding = new Point(12, 5),
                SizeMode = TabSizeMode.Normal
            };
            tabs.TabPages.Add(TaoTabGrid("Tổng hợp theo kỳ", out dgvTheoThoiGian));
            tabs.TabPages.Add(TaoTabGrid("Theo loại hiện vật", out dgvTheoLoai));
            tabs.TabPages.Add(TaoTabGrid("Theo trạng thái duyệt", out dgvTheoTrangThai));
            tabs.TabPages.Add(TaoTabGrid("Theo vị trí lưu trữ", out dgvTheoViTri));
            tabs.TabPages.Add(TaoTabGrid("Danh sách hiện vật", out dgvHienVat));
            tabs.TabPages.Add(TaoTabGrid("Danh sách nhân viên", out dgvNhanVien));
            tabs.TabPages.Add(TaoTabTaiKhoanNhanVien());
            tabs.TabPages.Add(TaoTabGrid("Phiếu nhập", out dgvPhieuNhap));
            tabs.TabPages.Add(TaoTabGrid("Đơn chờ duyệt", out dgvDonDuyet));
            tabs.TabPages.Add(TaoTabGrid("Đấu giá", out dgvDauGia));
            tabs.TabPages.Add(TaoTabGrid("Nhật ký hệ thống", out dgvNhatKyHeThong));
            return tabs;
        }

        private TabPage TaoTabTaiKhoanNhanVien()
        {
            TabPage page = new TabPage("Tài khoản") { BackColor = surface, Padding = new Padding(8) };
            TableLayoutPanel split = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                Margin = new Padding(0),
                Padding = new Padding(0),
                BackColor = surface
            };
            split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 56F));
            split.RowStyles.Add(new RowStyle(SizeType.Percent, 44F));
            page.Controls.Add(split);

            dgvTaiKhoan = TaoGridDayDu();
            dgvTaiKhoan.SelectionChanged += (s, e) => TaiChiTietNhanVienTheoTaiKhoan();
            dgvTaiKhoan.CellClick += (s, e) => TaiChiTietNhanVienTheoTaiKhoan();
            split.Controls.Add(BocGrid("Danh sách tài khoản — bấm một dòng để xem nhân viên", dgvTaiKhoan), 0, 0);

            dgvChiTietNhanVien = TaoGridDayDu();
            split.Controls.Add(BocGrid("Nhân viên liên kết tài khoản đang chọn", dgvChiTietNhanVien), 0, 1);
            return page;
        }

        private DataGridView TaoGridDayDu()
        {
            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = surface,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            Theme.StyleGrid(grid);
            return grid;
        }

        private Control BocGrid(string title, DataGridView grid)
        {
            Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 0, 0, 6), BackColor = surface };
            Label lbl = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 24,
                Font = Theme.FontSemi(9F),
                ForeColor = navyDeep
            };
            host.Controls.Add(grid);
            host.Controls.Add(lbl);
            return host;
        }

        private TabPage TaoTabGrid(string title, out DataGridView grid)
        {
            TabPage page = new TabPage(title) { BackColor = surface, Padding = new Padding(8) };
            grid = TaoGridDayDu();
            page.Controls.Add(grid);
            return page;
        }

        private void ReflowToolbar()
        {
            if (pnlToolbar == null || flowFilter == null || lblCapNhatLuc == null) return;
            int w = Math.Max(280, pnlToolbar.ClientSize.Width - 32);
            lblCapNhatLuc.Width = w;
            if (flowFilter.Width != w) flowFilter.Width = w;
            bool compact = w < 1000;
            flowFilter.WrapContents = compact;
            int toolbarHeight = compact ? 162 : 122;
            if (flowFilter.Height != (compact ? 72 : 36)) flowFilter.Height = compact ? 72 : 36;
            if (pnlToolbar.Height != toolbarHeight) pnlToolbar.Height = toolbarHeight;
            if (_layoutRoot != null && _layoutRoot.RowStyles.Count > 0)
            {
                _layoutRoot.RowStyles[0].Height = pnlToolbar.Height;
                _layoutRoot.PerformLayout();
            }
        }

        private void Reflow()
        {
            if (pnlContent == null || secKpi == null || cardsHost == null) return;
            ReflowToolbar();

            int view = pnlContent.ClientSize.Width;
            if (view < 80) view = 680;
            int w = view - SystemInformation.VerticalScrollBarWidth - 8;
            if (w < 680) w = 680;
            int mode = w < 980 ? 1 : 0;
            bool placed = cardsHost.Controls.Count == _kpiCards.Count
                && chartsHost != null && chartsHost.Controls.Count == _chartCards.Count;
            if (w == _reflowWidth && mode == _layoutMode && secKpi.Width == w - 8 && placed) return;
            _reflowWidth = w;
            _layoutMode = mode;

            int x = 8;
            int width = w - 8;
            int y = 4;
            int kpiH = 36 + (mode == 1 ? 280 : 188);
            secKpi.SetBounds(x, y, width, kpiH);
            y += kpiH + 8;
            int chartH = 36 + (mode == 1 ? 760 : 460);
            secChart.SetBounds(x, y, width, chartH);
            y += chartH + 8;
            secTabs.SetBounds(x, y, width, 560);
            y += 560 + 16;
            pnlContent.AutoScrollMinSize = new Size(0, y);

            XepLuoi(cardsHost, _kpiCards, mode == 1 ? 2 : 3);
            XepLuoi(chartsHost, _chartCards, mode == 1 ? 1 : 2);
        }

        private static void XepLuoi(TableLayoutPanel host, List<Panel> items, int cols)
        {
            if (host == null || items == null || items.Count == 0 || cols < 1) return;
            int rows = (int)Math.Ceiling(items.Count / (double)cols);
            if (host.ColumnCount == cols && host.RowCount == rows && host.Controls.Count == items.Count) return;
            host.SuspendLayout();
            host.Controls.Clear();
            host.ColumnStyles.Clear();
            host.RowStyles.Clear();
            host.ColumnCount = cols;
            host.RowCount = rows;
            for (int i = 0; i < cols; i++)
                host.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / cols));
            for (int i = 0; i < rows; i++)
                host.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / rows));
            for (int i = 0; i < items.Count; i++)
                host.Controls.Add(items[i], i % cols, i / cols);
            host.ResumeLayout();
        }

        private void TaiBaoCao()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    TaiTongQuan(conn);
                    TaiThongKeThoiGian(conn);
                    TaiTheoLoai(conn);
                    TaiTheoTrangThai(conn);
                    TaiTheoViTri(conn);
                    TaiHienVat(conn);
                    TaiNhanVien(conn);
                    TaiTaiKhoan(conn);
                    TaiPhieuNhap(conn);
                    TaiDonDuyet(conn);
                    TaiDauGia(conn);
                    TaiNhatKyHeThong(conn);
                    CapNhatCharts(conn);

                    lblCapNhatLuc.Text = "Cập nhật lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") +
                                         (chkLocNgay.Checked ? $" • Lọc từ {dtpTuNgay.Value:dd/MM/yyyy} đến {dtpDenNgay.Value:dd/MM/yyyy}" : " • Toàn bộ dữ liệu");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được báo cáo thống kê:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thống kê theo kỳ (Tháng/Quý/Năm/Tất cả dữ liệu) cho TẤT CẢ bản ghi hiện vật (không lọc ngày khi chọn Tất cả).
        private void TaiThongKeThoiGian(SqlConnection conn)
        {
            if (dgvTheoThoiGian == null || !BangTonTai(conn, "HienVat")) return;
            string period = (cboPeriod != null ? cboPeriod.SelectedItem?.ToString() : "Tất cả") ?? "Tất cả";
            string grp = "1";
            string lbl = "N'Tất cả dữ liệu'";
            if (period == "Năm") { grp = "YEAR(NgayTiepNhan)"; lbl = "CAST(YEAR(NgayTiepNhan) AS NVARCHAR(10))"; }
            else if (period == "Quý") { grp = "YEAR(NgayTiepNhan), DATEPART(QUARTER, NgayTiepNhan)"; lbl = "CAST(YEAR(NgayTiepNhan) AS NVARCHAR(10)) + N' Q' + CAST(DATEPART(QUARTER, NgayTiepNhan) AS NVARCHAR(2))"; }
            else if (period == "Tháng") { grp = "YEAR(NgayTiepNhan), MONTH(NgayTiepNhan)"; lbl = "CAST(YEAR(NgayTiepNhan) AS NVARCHAR(10)) + N'-' + RIGHT(N'0'+CAST(MONTH(NgayTiepNhan) AS NVARCHAR(2)),2)"; }

            string sql = $@"SELECT {lbl} AS [Kỳ],
                                   COUNT(*) AS [Số lượng],
                                   ISNULL(SUM(ISNULL(GiaTriUocTinh,0)),0) AS [Giá trị],
                                   SUM(CASE WHEN TrangThaiDuyet=N'DaDuyet' THEN 1 ELSE 0 END) AS [Đã duyệt],
                                   SUM(CASE WHEN TrangThaiDuyet=N'ChoDuyet' THEN 1 ELSE 0 END) AS [Chờ duyệt]
                            FROM HienVat
                            WHERE ISNULL(TrangThaiXoa,0)=0 AND NgayTiepNhan IS NOT NULL
                            GROUP BY {grp}
                            ORDER BY MIN(NgayTiepNhan)";
            try
            {
                DataTable dt = new DataTable();
                using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
                dgvTheoThoiGian.DataSource = dt;
            }
            catch { /* schema khác -> bỏ qua, không chặn báo cáo */ }
        }

        private void TaiTongQuan(SqlConnection conn)
        {
            int tongHienVat = 0, choDuyetHv = 0, donChoDuyet = 0, tongPhieuNhap = 0, tongNhanVien = 0;
            decimal tongGiaTri = 0;

            if (BangTonTai(conn, "HienVat"))
            {
                string whereHv = "WHERE ISNULL(TrangThaiXoa, 0) = 0";
                if (chkLocNgay.Checked) whereHv += " AND NgayTiepNhan >= @Tu AND NgayTiepNhan < @DenSau";

                tongHienVat = ScalarInt(conn, $"SELECT COUNT(*) FROM HienVat {whereHv} AND TrangThaiDuyet = N'DaDuyet'", TaoThamSoNgay());
                choDuyetHv = ScalarInt(conn, $"SELECT COUNT(*) FROM HienVat {whereHv} AND TrangThaiDuyet = N'ChoDuyet'", TaoThamSoNgay());
                tongGiaTri = ScalarDecimal(conn, $"SELECT ISNULL(SUM(ISNULL(GiaTriUocTinh,0)),0) FROM HienVat {whereHv} AND TrangThaiDuyet = N'DaDuyet'", TaoThamSoNgay());
            }

            if (BangTonTai(conn, "DonDuyet"))
            {
                string whereDon = "WHERE 1=1";
                if (chkLocNgay.Checked) whereDon += " AND NgayTao >= @Tu AND NgayTao < @DenSau";
                donChoDuyet = ScalarInt(conn, $"SELECT COUNT(*) FROM DonDuyet {whereDon} AND TrangThai = N'ChoDuyet'", TaoThamSoNgay());
            }

            if (BangTonTai(conn, "PhieuNhap"))
            {
                string wherePn = "WHERE 1=1";
                if (chkLocNgay.Checked) wherePn += " AND NgayNhap >= @Tu AND NgayNhap < @DenSau";
                tongPhieuNhap = ScalarInt(conn, $"SELECT COUNT(*) FROM PhieuNhap {wherePn}", TaoThamSoNgay());
            }

            if (BangTonTai(conn, "NhanVien"))
            {
                string whereNv = "WHERE ISNULL(TrangThaiXoa, 0) = 0";
                tongNhanVien = ScalarInt(conn, $"SELECT COUNT(*) FROM NhanVien {whereNv} AND (TrangThai IS NULL OR TrangThai = N'Đang làm việc' OR TrangThai = N'DangLamViec')", null);
            }

            lblTongHienVat.Text = tongHienVat.ToString("N0");
            lblHienVatChoDuyet.Text = choDuyetHv.ToString("N0");
            lblTongGiaTri.Text = FormatTien(tongGiaTri);
            lblPhieuChoDuyet.Text = donChoDuyet.ToString("N0");
            lblTongPhieuNhap.Text = tongPhieuNhap.ToString("N0");
            lblTongNhanVien.Text = tongNhanVien.ToString("N0");
        }

        private void TaiTheoLoai(SqlConnection conn)
        {
            if (!BangTonTai(conn, "HienVat"))
            {
                dgvTheoLoai.DataSource = null;
                return;
            }

            bool coLoai = BangTonTai(conn, "LoaiHienVat");
            string whereHv = "WHERE ISNULL(hv.TrangThaiXoa, 0) = 0";
            if (chkLocNgay.Checked) whereHv += " AND hv.NgayTiepNhan >= @Tu AND hv.NgayTiepNhan < @DenSau";

            string sql = coLoai
                ? $@"SELECT ISNULL(lh.TenLoai, N'Chưa phân loại') AS [Loại hiện vật],
                            COUNT(*) AS [Số lượng],
                            SUM(CASE WHEN hv.TrangThaiDuyet = N'DaDuyet' THEN 1 ELSE 0 END) AS [Đã duyệt],
                            SUM(CASE WHEN hv.TrangThaiDuyet = N'ChoDuyet' THEN 1 ELSE 0 END) AS [Chờ duyệt],
                            ISNULL(SUM(CASE WHEN hv.TrangThaiDuyet = N'DaDuyet' THEN ISNULL(hv.GiaTriUocTinh,0) ELSE 0 END),0) AS [Giá trị ước tính]
                     FROM HienVat hv
                     LEFT JOIN LoaiHienVat lh ON hv.MaLoai = lh.MaLoai
                     {whereHv}
                     GROUP BY ISNULL(lh.TenLoai, N'Chưa phân loại')
                     ORDER BY COUNT(*) DESC"
                : $@"SELECT ISNULL(hv.MaLoai, 0) AS [Mã loại], COUNT(*) AS [Số lượng],
                            ISNULL(SUM(ISNULL(hv.GiaTriUocTinh,0)),0) AS [Giá trị ước tính]
                     FROM HienVat hv {whereHv}
                     GROUP BY ISNULL(hv.MaLoai, 0)
                     ORDER BY COUNT(*) DESC";

            dgvTheoLoai.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            FormatCotTien(dgvTheoLoai, "Giá trị ước tính");
        }

        private void TaiTheoTrangThai(SqlConnection conn)
        {
            if (!BangTonTai(conn, "HienVat"))
            {
                dgvTheoTrangThai.DataSource = null;
                return;
            }

            string whereHv = "WHERE ISNULL(hv.TrangThaiXoa, 0) = 0";
            if (chkLocNgay.Checked) whereHv += " AND hv.NgayTiepNhan >= @Tu AND hv.NgayTiepNhan < @DenSau";

            string sql = $@"SELECT ISNULL(NULLIF(LTRIM(RTRIM(hv.TrangThaiDuyet)), N''), N'Không rõ') AS [Trạng thái duyệt],
                                   COUNT(*) AS [Số lượng],
                                   ISNULL(SUM(ISNULL(hv.GiaTriUocTinh,0)),0) AS [Giá trị ước tính]
                            FROM HienVat hv
                            {whereHv}
                            GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(hv.TrangThaiDuyet)), N''), N'Không rõ')
                            ORDER BY COUNT(*) DESC";
            dgvTheoTrangThai.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            FormatCotTien(dgvTheoTrangThai, "Giá trị ước tính");
        }

        private void TaiTheoViTri(SqlConnection conn)
        {
            if (!BangTonTai(conn, "HienVat"))
            {
                dgvTheoViTri.DataSource = null;
                return;
            }

            bool coKho = BangTonTai(conn, "KhoHienVat");
            bool coPhong = BangTonTai(conn, "PhongTrungBay");
            string whereHv = "WHERE ISNULL(hv.TrangThaiXoa, 0) = 0 AND hv.TrangThaiDuyet = N'DaDuyet'";
            if (chkLocNgay.Checked) whereHv += " AND hv.NgayTiepNhan >= @Tu AND hv.NgayTiepNhan < @DenSau";

            string sql = $@"SELECT
                                {(coKho ? "ISNULL(k.TenKho, N'Chưa gán kho')" : "ISNULL(CAST(hv.MaKho AS NVARCHAR(20)), N'Chưa gán kho')")} AS [Kho],
                                {(coPhong ? "ISNULL(p.TenPhong, N'Không trưng bày')" : "ISNULL(CAST(hv.MaPhong AS NVARCHAR(20)), N'Không trưng bày')")} AS [Phòng trưng bày],
                                COUNT(*) AS [Số hiện vật],
                                ISNULL(SUM(ISNULL(hv.GiaTriUocTinh,0)),0) AS [Giá trị ước tính]
                            FROM HienVat hv
                            {(coKho ? "LEFT JOIN KhoHienVat k ON hv.MaKho = k.MaKho" : "")}
                            {(coPhong ? "LEFT JOIN PhongTrungBay p ON hv.MaPhong = p.MaPhong" : "")}
                            {whereHv}
                            GROUP BY {(coKho ? "ISNULL(k.TenKho, N'Chưa gán kho')" : "ISNULL(CAST(hv.MaKho AS NVARCHAR(20)), N'Chưa gán kho')")},
                                     {(coPhong ? "ISNULL(p.TenPhong, N'Không trưng bày')" : "ISNULL(CAST(hv.MaPhong AS NVARCHAR(20)), N'Không trưng bày')")}
                            ORDER BY COUNT(*) DESC";

            dgvTheoViTri.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            FormatCotTien(dgvTheoViTri, "Giá trị ước tính");
        }

        private void TaiPhieuNhap(SqlConnection conn)
        {
            if (!BangTonTai(conn, "PhieuNhap"))
            {
                dgvPhieuNhap.DataSource = null;
                return;
            }

            bool coNv = BangTonTai(conn, "NhanVien");
            bool coNg = BangTonTai(conn, "NguoiGiao");
            bool coCt = BangTonTai(conn, "ChiTietPhieuNhap");
            string wherePn = "WHERE 1=1";
            if (chkLocNgay.Checked) wherePn += " AND pn.NgayNhap >= @Tu AND pn.NgayNhap < @DenSau";

            string sql = $@"SELECT TOP 200
                                pn.MaPhieu AS [Mã phiếu],
                                pn.NgayNhap AS [Ngày nhập],
                                {(coNg ? "ISNULL(ng.HoTen, N'—')" : "N'—'")} AS [Người giao],
                                {(coNv ? "ISNULL(nv.HoTen, N'—')" : "N'—'")} AS [Nhân viên tiếp nhận],
                                ISNULL(pn.TrangThai, N'') AS [Trạng thái],
                                {(coCt ? "ISNULL(ct.SoLuongDong, 0)" : "0")} AS [Số dòng chi tiết],
                                ISNULL(pn.GhiChu, N'') AS [Ghi chú]
                            FROM PhieuNhap pn
                            {(coNg ? "LEFT JOIN NguoiGiao ng ON pn.MaNguoiGiao = ng.MaNguoiGiao" : "")}
                            {(coNv ? "LEFT JOIN NhanVien nv ON pn.MaNhanVien = nv.MaNhanVien" : "")}
                            {(coCt ? "OUTER APPLY (SELECT COUNT(*) AS SoLuongDong FROM ChiTietPhieuNhap ct WHERE ct.MaPhieu = pn.MaPhieu) ct" : "")}
                            {wherePn}
                            ORDER BY pn.NgayNhap DESC, pn.MaPhieu DESC";

            dgvPhieuNhap.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            if (dgvPhieuNhap.Columns.Contains("Ngày nhập"))
                dgvPhieuNhap.Columns["Ngày nhập"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void TaiDonDuyet(SqlConnection conn)
        {
            if (!BangTonTai(conn, "DonDuyet"))
            {
                dgvDonDuyet.DataSource = null;
                return;
            }

            bool coNv = BangTonTai(conn, "NhanVien");
            string whereDon = "WHERE 1=1";
            if (chkLocNgay.Checked) whereDon += " AND dd.NgayTao >= @Tu AND dd.NgayTao < @DenSau";

            string sql = $@"SELECT TOP 200
                                dd.MaDon AS [Mã đơn],
                                dd.NgayTao AS [Ngày tạo],
                                ISNULL(dd.LoaiDon, N'') AS [Loại đơn],
                                ISNULL(dd.BangDuLieu, N'') AS [Bảng dữ liệu],
                                ISNULL(dd.HanhDong, N'') AS [Hành động],
                                ISNULL(dd.TrangThai, N'') AS [Trạng thái],
                                {(coNv ? "ISNULL(nvTao.HoTen, N'—')" : "N'—'")} AS [Người tạo],
                                {(coNv ? "ISNULL(nvDuyet.HoTen, N'—')" : "N'—'")} AS [Người duyệt],
                                dd.NgayDuyet AS [Ngày duyệt],
                                ISNULL(dd.TieuDe, N'') AS [Tiêu đề]
                            FROM DonDuyet dd
                            {(coNv ? "LEFT JOIN NhanVien nvTao ON dd.MaNhanVienTao = nvTao.MaNhanVien LEFT JOIN NhanVien nvDuyet ON dd.MaNhanVienDuyet = nvDuyet.MaNhanVien" : "")}
                            {whereDon}
                            ORDER BY dd.NgayTao DESC, dd.MaDon DESC";

            dgvDonDuyet.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            if (dgvDonDuyet.Columns.Contains("Ngày tạo"))
                dgvDonDuyet.Columns["Ngày tạo"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dgvDonDuyet.Columns.Contains("Ngày duyệt"))
                dgvDonDuyet.Columns["Ngày duyệt"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void TaiHienVat(SqlConnection conn)
        {
            if (!BangTonTai(conn, "HienVat")) { dgvHienVat.DataSource = null; return; }
            bool coLoai = BangTonTai(conn, "LoaiHienVat");
            bool coKho = BangTonTai(conn, "KhoHienVat");
            bool coPhong = BangTonTai(conn, "PhongTrungBay");
            string whereHv = "WHERE ISNULL(hv.TrangThaiXoa,0)=0";
            if (chkLocNgay.Checked) whereHv += " AND hv.NgayTiepNhan >= @Tu AND hv.NgayTiepNhan < @DenSau";
            string sql = $@"
                SELECT TOP 300
                    hv.MaHienVat AS [Mã], ISNULL(hv.MaHienVatHienThi,'') AS [Mã hiển thị], hv.TenHienVat AS [Tên hiện vật],
                    {(coLoai ? "ISNULL(lh.TenLoai,N'—')" : "N'—'")} AS [Loại],
                    {(coKho ? "ISNULL(k.TenKho,N'—')" : "N'—'")} AS [Kho],
                    {(coPhong ? "ISNULL(p.TenPhong,N'—')" : "N'—'")} AS [Phòng],
                    ISNULL(hv.TinhTrang,N'') AS [Tình trạng], ISNULL(hv.TrangThaiDuyet,N'') AS [Duyệt],
                    ISNULL(hv.GiaTriUocTinh,0) AS [Giá trị ước tính], hv.NgayTiepNhan AS [Ngày tiếp nhận]
                FROM HienVat hv
                {(coLoai ? "LEFT JOIN LoaiHienVat lh ON hv.MaLoai=lh.MaLoai" : "")}
                {(coKho ? "LEFT JOIN KhoHienVat k ON hv.MaKho=k.MaKho" : "")}
                {(coPhong ? "LEFT JOIN PhongTrungBay p ON hv.MaPhong=p.MaPhong" : "")}
                {whereHv}
                ORDER BY hv.MaHienVat DESC";
            dgvHienVat.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            FormatCotTien(dgvHienVat, "Giá trị ước tính");
            if (dgvHienVat.Columns.Contains("Ngày tiếp nhận")) dgvHienVat.Columns["Ngày tiếp nhận"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void TaiNhanVien(SqlConnection conn)
        {
            if (!BangTonTai(conn, "NhanVien")) { dgvNhanVien.DataSource = null; return; }
            bool coPb = BangTonTai(conn, "PhongBan");
            bool coCv = BangTonTai(conn, "ChucVu");
            string sql = $@"
                SELECT TOP 300 nv.MaNhanVien AS [Mã], ISNULL(nv.MaNhanVienHienThi,'') AS [Mã NV], nv.HoTen AS [Họ tên],
                    ISNULL(nv.GioiTinh,N'') AS [Giới tính], nv.NgaySinh AS [Ngày sinh], ISNULL(nv.SoDienThoai,N'') AS [SĐT],
                    ISNULL(nv.Email,N'') AS [Email],
                    {(coPb ? "ISNULL(pb.TenPhongBan,N'—')" : "N'—'")} AS [Phòng ban],
                    {(coCv ? "ISNULL(cv.TenChucVu,N'—')" : "N'—'")} AS [Chức vụ],
                    ISNULL(nv.TrangThai,N'') AS [Trạng thái], ISNULL(nv.TrangThaiDuyet,N'') AS [Duyệt]
                FROM NhanVien nv
                {(coPb ? "LEFT JOIN PhongBan pb ON nv.MaPhongBan=pb.MaPhongBan" : "")}
                {(coCv ? "LEFT JOIN ChucVu cv ON nv.MaChucVu=cv.MaChucVu" : "")}
                WHERE ISNULL(nv.TrangThaiXoa,0)=0
                ORDER BY nv.MaNhanVien DESC";
            dgvNhanVien.DataSource = LayBang(conn, sql, null);
            if (dgvNhanVien.Columns.Contains("Ngày sinh")) dgvNhanVien.Columns["Ngày sinh"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void TaiTaiKhoan(SqlConnection conn)
        {
            if (!BangTonTai(conn, "TaiKhoan")) { dgvTaiKhoan.DataSource = null; dgvChiTietNhanVien.DataSource = null; return; }
            bool coNv = BangTonTai(conn, "NhanVien");
            string sql = $@"
                SELECT TOP 300 tk.MaTaiKhoan AS [Mã TK], tk.TenDangNhap AS [Tên đăng nhập], ISNULL(tk.VaiTro,N'') AS [Vai trò],
                    ISNULL(tk.TrangThai,N'') AS [Trạng thái], tk.MaNhanVien AS [MaNhanVien],
                    {(coNv ? "ISNULL(nv.HoTen,N'—')" : "N'—'")} AS [Nhân viên], tk.LanDangNhapCuoi AS [Lần đăng nhập cuối]
                FROM TaiKhoan tk
                {(coNv ? "LEFT JOIN NhanVien nv ON tk.MaNhanVien=nv.MaNhanVien" : "")}
                ORDER BY tk.MaTaiKhoan DESC";
            DataTable dt = LayBang(conn, sql, null);
            dgvTaiKhoan.DataSource = dt;
            if (dgvTaiKhoan.Columns.Contains("Lần đăng nhập cuối")) dgvTaiKhoan.Columns["Lần đăng nhập cuối"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            if (dgvTaiKhoan.Columns.Contains("MaNhanVien")) dgvTaiKhoan.Columns["MaNhanVien"].Visible = false;
            TaiChiTietNhanVienTheoTaiKhoan();
        }

        private void TaiChiTietNhanVienTheoTaiKhoan()
        {
            try
            {
                if (dgvTaiKhoan == null || dgvTaiKhoan.CurrentRow == null || !dgvTaiKhoan.Columns.Contains("MaNhanVien"))
                { if (dgvChiTietNhanVien != null) dgvChiTietNhanVien.DataSource = null; return; }
                object v = dgvTaiKhoan.CurrentRow.Cells["MaNhanVien"].Value;
                if (v == null || v == DBNull.Value) { dgvChiTietNhanVien.DataSource = TaoThongBaoBang("Tài khoản này chưa liên kết nhân viên."); return; }
                int maNv = Convert.ToInt32(v);
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "NhanVien")) { dgvChiTietNhanVien.DataSource = null; return; }
                    bool coPb = BangTonTai(conn, "PhongBan"), coCv = BangTonTai(conn, "ChucVu");
                    string sql = $@"
                        SELECT nv.MaNhanVien AS [Mã], ISNULL(nv.MaNhanVienHienThi,'') AS [Mã NV], nv.HoTen AS [Họ tên], nv.NgaySinh AS [Ngày sinh],
                               ISNULL(nv.GioiTinh,N'') AS [Giới tính], ISNULL(nv.CCCD,N'') AS [CCCD], ISNULL(nv.SoDienThoai,N'') AS [SĐT],
                               ISNULL(nv.Email,N'') AS [Email], ISNULL(nv.DiaChi,N'') AS [Địa chỉ],
                               {(coPb ? "ISNULL(pb.TenPhongBan,N'—')" : "N'—'")} AS [Phòng ban],
                               {(coCv ? "ISNULL(cv.TenChucVu,N'—')" : "N'—'")} AS [Chức vụ],
                               nv.NgayVaoLam AS [Ngày vào làm], ISNULL(nv.TrangThai,N'') AS [Trạng thái]
                        FROM NhanVien nv
                        {(coPb ? "LEFT JOIN PhongBan pb ON nv.MaPhongBan=pb.MaPhongBan" : "")}
                        {(coCv ? "LEFT JOIN ChucVu cv ON nv.MaChucVu=cv.MaChucVu" : "")}
                        WHERE nv.MaNhanVien=@MaNV";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", maNv);
                        DataTable dt = new DataTable(); using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        dgvChiTietNhanVien.DataSource = dt;
                        foreach (string c in new[] { "Ngày sinh", "Ngày vào làm" })
                            if (dgvChiTietNhanVien.Columns.Contains(c)) dgvChiTietNhanVien.Columns[c].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                }
            }
            catch { if (dgvChiTietNhanVien != null) dgvChiTietNhanVien.DataSource = null; }
        }

        private void TaiDauGia(SqlConnection conn)
        {
            if (!BangTonTai(conn, "PhienDauGia")) { dgvDauGia.DataSource = TaoThongBaoBang("Chưa có dữ liệu phiên đấu giá."); return; }
            bool coHv = BangTonTai(conn, "HienVat");
            string sql = $@"
                SELECT TOP 300 p.MaPhien AS [Mã], ISNULL(p.MaPhienHienThi,'') AS [Mã phiên], p.TenPhien AS [Tên phiên],
                       {(coHv ? "ISNULL(hv.TenHienVat,N'—')" : "N'—'")} AS [Hiện vật],
                       p.GiaKhoiDiem AS [Giá khởi điểm], p.GiaHienTai AS [Giá hiện tại], p.BuocGia AS [Bước giá],
                       p.ThoiGianBatDau AS [Bắt đầu], p.ThoiGianKetThuc AS [Kết thúc], ISNULL(p.TrangThai,N'') AS [Trạng thái]
                FROM PhienDauGia p
                {(coHv ? "LEFT JOIN HienVat hv ON p.MaHienVat=hv.MaHienVat" : "")}
                ORDER BY p.NgayTao DESC, p.MaPhien DESC";
            dgvDauGia.DataSource = LayBang(conn, sql, null);
            foreach (string c in new[] { "Giá khởi điểm", "Giá hiện tại", "Bước giá" }) FormatCotTien(dgvDauGia, c);
            foreach (string c in new[] { "Bắt đầu", "Kết thúc" }) if (dgvDauGia.Columns.Contains(c)) dgvDauGia.Columns[c].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void TaiNhatKyHeThong(SqlConnection conn)
        {
            if (!BangTonTai(conn, "NhatKyHeThong"))
            {
                dgvNhatKyHeThong.DataSource = TaoThongBaoBang("Chưa có bảng nhật ký hệ thống.");
                return;
            }

            bool coNhanVien = BangTonTai(conn, "NhanVien");
            string sql = @"
                SELECT TOP 500 nk.MaNhatKy AS [Mã], nk.ThoiGian AS [Thời gian],
                       " + (coNhanVien ? "ISNULL(nv.HoTen,N'—')" : "N'—'") + @" AS [Người thực hiện],
                       ISNULL(nk.HanhDong,N'') AS [Hành động],
                       ISNULL(nk.DoiTuong,N'') AS [Đối tượng],
                       nk.MaDoiTuong AS [Mã đối tượng],
                       ISNULL(nk.NoiDung,N'') AS [Nội dung]
                FROM NhatKyHeThong nk
                " + (coNhanVien ? "LEFT JOIN NhanVien nv ON nk.MaNhanVien=nv.MaNhanVien" : "") + @"
                WHERE 1=1";
            if (chkLocNgay.Checked) sql += " AND nk.ThoiGian >= @Tu AND nk.ThoiGian < @DenSau";
            sql += " ORDER BY nk.ThoiGian DESC, nk.MaNhatKy DESC";

            dgvNhatKyHeThong.DataSource = LayBang(conn, sql, TaoThamSoNgay());
            if (dgvNhatKyHeThong.Columns.Contains("Thời gian"))
                dgvNhatKyHeThong.Columns["Thời gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
        }

        private static DataTable TaoThongBaoBang(string msg)
        {
            var dt = new DataTable(); dt.Columns.Add("Thông báo"); dt.Rows.Add(msg); return dt;
        }

        private SqlParameter[] TaoThamSoNgay()
        {
            if (!chkLocNgay.Checked) return null;
            return new[]
            {
                new SqlParameter("@Tu", dtpTuNgay.Value.Date),
                new SqlParameter("@DenSau", dtpDenNgay.Value.Date.AddDays(1))
            };
        }

        private static DataTable LayBang(SqlConnection conn, string sql, SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    foreach (SqlParameter p in parameters)
                        cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
                }
                DataTable dt = new DataTable();
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    da.Fill(dt);
                return dt;
            }
        }

        private static int ScalarInt(SqlConnection conn, string sql, SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    foreach (SqlParameter p in parameters)
                        cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
                }
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
            }
        }

        private static decimal ScalarDecimal(SqlConnection conn, string sql, SqlParameter[] parameters)
        {
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                if (parameters != null)
                {
                    foreach (SqlParameter p in parameters)
                        cmd.Parameters.Add(new SqlParameter(p.ParameterName, p.Value));
                }
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? 0 : Convert.ToDecimal(o);
            }
        }

        private void CapNhatCharts(SqlConnection conn)
        {
            NapChartLoai(conn);
            NapChartTrangThai(conn);
            NapChartPhieuNhap(conn);
            NapChartDonDuyet(conn);
        }

        private void NapChartLoai(SqlConnection conn)
        {
            chartLoai.Series[0].Points.Clear();
            if (!BangTonTai(conn, "HienVat")) { ThemChartRong(chartLoai); return; }
            bool coLoai = BangTonTai(conn, "LoaiHienVat");
            string whereHv = "WHERE ISNULL(hv.TrangThaiXoa,0)=0";
            if (chkLocNgay.Checked) whereHv += " AND hv.NgayTiepNhan >= @Tu AND hv.NgayTiepNhan < @DenSau";
            string sql = coLoai
                ? $@"SELECT TOP 6 ISNULL(lh.TenLoai,N'Chưa phân loại') Ten, COUNT(*) C
                     FROM HienVat hv LEFT JOIN LoaiHienVat lh ON hv.MaLoai=lh.MaLoai
                     {whereHv} GROUP BY ISNULL(lh.TenLoai,N'Chưa phân loại') ORDER BY COUNT(*) DESC"
                : $@"SELECT TOP 6 CAST(ISNULL(hv.MaLoai,0) AS NVARCHAR(20)) Ten, COUNT(*) C
                     FROM HienVat hv {whereHv} GROUP BY ISNULL(hv.MaLoai,0) ORDER BY COUNT(*) DESC";
            DataTable dt = LayBang(conn, sql, TaoThamSoNgay());
            if (dt == null || dt.Rows.Count == 0) { ThemChartRong(chartLoai); return; }
            foreach (DataRow r in dt.Rows)
            {
                int idx = chartLoai.Series[0].Points.AddXY(r["Ten"]?.ToString(), Convert.ToInt32(r["C"]));
                chartLoai.Series[0].Points[idx].Color = Color.FromArgb(52, 98, 148);
            }
            chartLoai.ChartAreas[0].AxisX.Interval = 1;
        }

        private void NapChartTrangThai(SqlConnection conn)
        {
            chartTrangThai.Series[0].Points.Clear();
            if (!BangTonTai(conn, "HienVat")) { ThemChartRong(chartTrangThai); return; }
            string whereHv = "WHERE ISNULL(hv.TrangThaiXoa,0)=0";
            if (chkLocNgay.Checked) whereHv += " AND hv.NgayTiepNhan >= @Tu AND hv.NgayTiepNhan < @DenSau";
            string sql = $@"SELECT ISNULL(NULLIF(LTRIM(RTRIM(hv.TrangThaiDuyet)),N''),N'Không rõ') Ten, COUNT(*) C
                            FROM HienVat hv {whereHv}
                            GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(hv.TrangThaiDuyet)),N''),N'Không rõ')";
            DataTable dt = LayBang(conn, sql, TaoThamSoNgay());
            if (dt == null || dt.Rows.Count == 0) { ThemChartRong(chartTrangThai); return; }
            foreach (DataRow r in dt.Rows)
            {
                string ten = r["Ten"]?.ToString() ?? "";
                int c = Convert.ToInt32(r["C"]);
                int idx = chartTrangThai.Series[0].Points.AddXY(ten, c);
                chartTrangThai.Series[0].Points[idx].Color = MauTrangThai(ten);
                chartTrangThai.Series[0].Points[idx].LegendText = $"{ten} ({c})";
                chartTrangThai.Series[0].Points[idx].Label = c > 0 ? c.ToString() : "";
            }
        }

        private void NapChartPhieuNhap(SqlConnection conn)
        {
            chartPhieuNhap.Series[0].Points.Clear();
            var months = new Dictionary<string, int>();
            DateTime start = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-5);
            for (int i = 0; i < 6; i++) months[start.AddMonths(i).ToString("yyyy-MM")] = 0;

            if (BangTonTai(conn, "PhieuNhap"))
            {
                string wherePn = "WHERE NgayNhap >= @TuThang";
                var ps = new[] { new SqlParameter("@TuThang", start) };
                string sql = $@"SELECT YEAR(NgayNhap) y, MONTH(NgayNhap) m, COUNT(*) c
                                FROM PhieuNhap {wherePn}
                                GROUP BY YEAR(NgayNhap), MONTH(NgayNhap)";
                DataTable dt = LayBang(conn, sql, ps);
                foreach (DataRow r in dt.Rows)
                {
                    string key = new DateTime(Convert.ToInt32(r["y"]), Convert.ToInt32(r["m"]), 1).ToString("yyyy-MM");
                    if (months.ContainsKey(key)) months[key] = Convert.ToInt32(r["c"]);
                }
            }
            foreach (var kv in months)
            {
                DateTime d = DateTime.ParseExact(kv.Key + "-01", "yyyy-MM-dd", null);
                int idx = chartPhieuNhap.Series[0].Points.AddXY(d.ToString("MM/yy"), kv.Value);
                chartPhieuNhap.Series[0].Points[idx].Color = Color.FromArgb(52, 98, 148);
            }
        }

        private void NapChartDonDuyet(SqlConnection conn)
        {
            chartDonDuyet.Series[0].Points.Clear();
            if (!BangTonTai(conn, "DonDuyet")) { ThemChartRong(chartDonDuyet); return; }
            string whereDon = "WHERE 1=1";
            if (chkLocNgay.Checked) whereDon += " AND NgayTao >= @Tu AND NgayTao < @DenSau";
            string sql = $@"SELECT ISNULL(NULLIF(LTRIM(RTRIM(TrangThai)),N''),N'Không rõ') Ten, COUNT(*) C
                            FROM DonDuyet {whereDon}
                            GROUP BY ISNULL(NULLIF(LTRIM(RTRIM(TrangThai)),N''),N'Không rõ')";
            DataTable dt = LayBang(conn, sql, TaoThamSoNgay());
            if (dt == null || dt.Rows.Count == 0) { ThemChartRong(chartDonDuyet); return; }
            foreach (DataRow r in dt.Rows)
            {
                string ten = r["Ten"]?.ToString() ?? "";
                int c = Convert.ToInt32(r["C"]);
                int idx = chartDonDuyet.Series[0].Points.AddXY(ten, c);
                chartDonDuyet.Series[0].Points[idx].Color = MauTrangThai(ten);
                chartDonDuyet.Series[0].Points[idx].LegendText = $"{ten} ({c})";
                chartDonDuyet.Series[0].Points[idx].Label = c > 0 ? c.ToString() : "";
            }
        }

        private static void ThemChartRong(Chart chart)
        {
            int idx = chart.Series[0].Points.AddXY("Không có dữ liệu", 1);
            chart.Series[0].Points[idx].Color = Theme.Neutral;
            chart.Series[0].Points[idx].Label = "";
        }

        private static Color MauTrangThai(string tt)
        {
            string t = (tt ?? "").ToLowerInvariant();
            if (t.Contains("daduyet") || t.Contains("đã duyệt") || t.Contains("đã xử lý")) return Theme.Success;
            if (t.Contains("choduyet") || t.Contains("chờ")) return Theme.Warning;
            if (t.Contains("tuchoi") || t.Contains("từ chối")) return Theme.Danger;
            return Color.FromArgb(52, 98, 148);
        }

        private static bool BangTonTai(SqlConnection conn, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT OBJECT_ID(@T, 'U')", conn))
            {
                cmd.Parameters.AddWithValue("@T", "dbo." + tableName);
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value;
            }
        }

        private static string FormatTien(decimal value)
        {
            if (Math.Abs(value) >= 1_000_000_000m) return (value / 1_000_000_000m).ToString("0.##") + " tỷ";
            if (Math.Abs(value) >= 1_000_000m) return (value / 1_000_000m).ToString("0.##") + " tr";
            return value.ToString("#,##0");
        }

        private static void FormatCotTien(DataGridView grid, string columnName)
        {
            if (grid == null || !grid.Columns.Contains(columnName)) return;
            grid.Columns[columnName].DefaultCellStyle.Format = "#,##0";
            grid.Columns[columnName].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void XuatTatCaCsv()
        {
            try
            {
                var sections = LayTatCaBangBaoCao();
                if (sections.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Xuất báo cáo thống kê CSV";
                    sfd.Filter = "CSV (*.csv)|*.csv";
                    sfd.FileName = "BaoCaoThongKe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    try
                    {
                        var sb = new StringBuilder();
                        sb.AppendLine(CsvDong("Mục", "Thông tin"));
                        sb.AppendLine(CsvDong("Loại báo cáo", "Báo cáo thống kê quản trị — tổng hợp toàn bộ dữ liệu"));
                        sb.AppendLine(CsvDong("Thời gian xuất", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
                        sb.AppendLine(CsvDong("Phạm vi", PhamViBaoCao()));
                        sb.AppendLine(CsvDong("Tiêu chuẩn tham chiếu", "Sản phẩm nghiên cứu và phát triển sinh viên — tham chiếu ISO 9001:2015 (không giá trị thương mại)"));
                        sb.AppendLine();

                        sb.AppendLine(CsvDong("=== MỤC LỤC ==="));
                        sb.AppendLine(CsvDong("STT", "Mục báo cáo", "Số dòng", "Số cột"));
                        for (int i = 0; i < sections.Count; i++)
                        {
                            DataTable dt = sections[i].table;
                            sb.AppendLine(CsvDong(
                                (i + 1).ToString(),
                                sections[i].title ?? "",
                                (dt == null ? 0 : dt.Rows.Count).ToString(),
                                (dt == null ? 0 : dt.Columns.Count).ToString()));
                        }
                        sb.AppendLine();

                        for (int i = 0; i < sections.Count; i++)
                        {
                            var sec = sections[i];
                            DataTable dt = sec.table;
                            sb.AppendLine(CsvDong("=== MỤC " + (i + 1) + ": " + (sec.title ?? "").ToUpperInvariant() + " ==="));
                            sb.AppendLine(CsvDong("Mục", sec.title ?? ""));
                            sb.AppendLine(CsvDong("Số bản ghi", (dt == null ? 0 : dt.Rows.Count).ToString()));
                            if (dt == null || dt.Columns.Count == 0)
                            {
                                sb.AppendLine(CsvDong("(Không có dữ liệu)"));
                                sb.AppendLine();
                                continue;
                            }

                            var headers = new string[dt.Columns.Count];
                            for (int c = 0; c < dt.Columns.Count; c++) headers[c] = dt.Columns[c].ColumnName;
                            sb.AppendLine(CsvDong(headers));
                            foreach (DataRow row in dt.Rows)
                            {
                                var cells = new string[dt.Columns.Count];
                                for (int c = 0; c < dt.Columns.Count; c++)
                                    cells[c] = DinhDangGiaTri(row[c], dt.Columns[c].ColumnName);
                                sb.AppendLine(CsvDong(cells));
                            }
                            sb.AppendLine();
                        }

                        File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                        MessageBox.Show("Đã xuất báo cáo CSV:\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không xuất được CSV:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chuẩn bị xuất CSV: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void XuatTatCaPdf()
        {
            try
            {
                var sections = LayTatCaBangBaoCao();
                if (sections.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Title = "Xuất báo cáo thống kê PDF";
                    sfd.Filter = "PDF (*.pdf)|*.pdf";
                    sfd.FileName = "BaoCaoThongKe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                    if (sfd.ShowDialog() != DialogResult.OK) return;

                    try
                    {
                        List<byte[]> pages = VeBaoCaoPdf(sections);
                        if (pages.Count == 0)
                        {
                            MessageBox.Show("Không thể tạo được trang PDF.", "Lỗi xuất PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        PdfAnh.Luu(sfd.FileName, pages, TrangIn.W, TrangIn.H);
                        MessageBox.Show("Đã xuất báo cáo PDF (" + pages.Count + " trang):\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi chuẩn bị xuất PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string PhamViBaoCao()
        {
            string ky = cboPeriod != null && cboPeriod.SelectedItem != null ? cboPeriod.SelectedItem.ToString() : "Tất cả";
            string ngay = chkLocNgay != null && chkLocNgay.Checked
                ? string.Format("Từ {0:dd/MM/yyyy} đến {1:dd/MM/yyyy}", dtpTuNgay.Value, dtpDenNgay.Value)
                : "Toàn bộ dữ liệu";
            return "Kỳ " + ky + " • " + ngay;
        }

        private DataTable BangChiSo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Chỉ số");
            dt.Columns.Add("Giá trị");
            ThemChiSo(dt, "Hiện vật đã duyệt", lblTongHienVat);
            ThemChiSo(dt, "Hiện vật chờ duyệt", lblHienVatChoDuyet);
            ThemChiSo(dt, "Tổng giá trị ước tính", lblTongGiaTri);
            ThemChiSo(dt, "Đơn chờ duyệt", lblPhieuChoDuyet);
            ThemChiSo(dt, "Phiếu nhập", lblTongPhieuNhap);
            ThemChiSo(dt, "Nhân viên đang làm", lblTongNhanVien);
            return dt;
        }

        private static void ThemChiSo(DataTable dt, string ten, Label lbl)
        {
            DataRow row = dt.NewRow();
            row[0] = ten;
            row[1] = lbl == null ? "" : lbl.Text;
            dt.Rows.Add(row);
        }

        private List<(string title, DataTable table)> LayTatCaBangBaoCao()
        {
            var list = new List<(string, DataTable)>();
            list.Add(("Chỉ số tổng hợp", BangChiSo()));
            ThemBang(list, "Thống kê theo kỳ", dgvTheoThoiGian, false);
            ThemBang(list, "Tổng hợp theo loại hiện vật", dgvTheoLoai, false);
            ThemBang(list, "Thống kê theo trạng thái hiện vật", dgvTheoTrangThai, false);
            ThemBang(list, "Thống kê theo kho / phòng", dgvTheoViTri, false);
            ThemBang(list, "Danh sách hiện vật", dgvHienVat, false);
            ThemBang(list, "Danh sách nhân viên", dgvNhanVien, false);
            ThemBang(list, "Danh sách tài khoản", dgvTaiKhoan, false);
            ThemBang(list, "Chi tiết nhân viên theo tài khoản đang chọn", dgvChiTietNhanVien, true);
            ThemBang(list, "Danh sách phiếu nhập", dgvPhieuNhap, false);
            ThemBang(list, "Danh sách đơn duyệt", dgvDonDuyet, false);
            ThemBang(list, "Danh sách đấu giá", dgvDauGia, false);
            ThemBang(list, "Nhật ký hệ thống", dgvNhatKyHeThong, false);
            return list;
        }

        private static void ThemBang(List<(string title, DataTable table)> list, string title, DataGridView grid, bool boQuaNeuTrong)
        {
            if (grid == null) return;
            DataTable dt = GridSangBang(grid);
            if (boQuaNeuTrong && dt.Rows.Count == 0) return;
            list.Add((title, dt));
        }

        private static DataTable GridSangBang(DataGridView grid)
        {
            DataTable dt = new DataTable();
            if (grid == null) return dt;
            var cols = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn c in grid.Columns)
            {
                if (!c.Visible) continue;
                cols.Add(c);
                string name = string.IsNullOrWhiteSpace(c.HeaderText) ? c.Name : c.HeaderText;
                if (string.IsNullOrWhiteSpace(name)) name = "Cột " + (cols.Count);
                string unique = name;
                int n = 2;
                while (dt.Columns.Contains(unique))
                {
                    unique = name + " " + n;
                    n++;
                }
                dt.Columns.Add(unique);
            }
            foreach (DataGridViewRow r in grid.Rows)
            {
                if (r.IsNewRow) continue;
                DataRow row = dt.NewRow();
                for (int i = 0; i < cols.Count; i++)
                {
                    var cell = r.Cells[cols[i].Index];
                    object raw = cell.Value;
                    string formatted = cell.FormattedValue == null ? "" : Convert.ToString(cell.FormattedValue);
                    if (raw == null || raw == DBNull.Value || raw is DateTime || raw is decimal || raw is double || raw is float)
                        row[i] = DinhDangGiaTri(raw, dt.Columns[i].ColumnName);
                    else
                        row[i] = formatted ?? "";
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        private static string DinhDangGiaTri(object value, string columnName)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is DateTime dt)
            {
                if (dt.Year < 1901) return "";
                return dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("dd/MM/yyyy") : dt.ToString("dd/MM/yyyy HH:mm");
            }
            string col = columnName ?? "";
            bool tiLe = col.IndexOf("%", StringComparison.Ordinal) >= 0
                || col.IndexOf("Tỷ lệ", StringComparison.OrdinalIgnoreCase) >= 0
                || col.IndexOf("Ty le", StringComparison.OrdinalIgnoreCase) >= 0;
            if (value is decimal || value is double || value is float)
            {
                decimal so = Convert.ToDecimal(value);
                return tiLe ? so.ToString("0.##") : so.ToString("N0");
            }
            return Convert.ToString(value) ?? "";
        }

        private static string CsvDong(params string[] cells)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(EscapeCsv(cells[i]));
            }
            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (value == null) value = "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private List<byte[]> VeBaoCaoPdf(List<(string title, DataTable table)> sections)
        {
            try
            {
                using (var tv = new TrangIn("Bảo tàng — Báo cáo thống kê • " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")))
                {
                    VeTrangBia(tv, sections);
                    VeCharts(tv);
                    for (int i = 0; i < sections.Count; i++)
                        VeBang(tv, i + 1, sections[i].title, sections[i].table);
                    return tv.Finish();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất PDF: " + ex.Message, "Lỗi xuất PDF",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<byte[]>();
            }
        }

        private void VeTrangBia(TrangIn tv, List<(string title, DataTable table)> sections)
        {
            Graphics g = tv.G;
            using (var bar = new SolidBrush(gold))
                g.FillRectangle(bar, 0, 0, TrangIn.W, 8);
            using (var fontKicker = Theme.FontMedium(8.5F))
            using (var fontTitle = Theme.FontSemi(26F))
            using (var fontSub = Theme.FontRegular(11F))
            using (var fontSmall = Theme.FontRegular(9.5F))
            using (var brushMuted = new SolidBrush(textMuted))
            using (var brushText = new SolidBrush(navyDeep))
            {
                g.DrawString("BÁO CÁO QUẢN TRỊ", fontKicker, new SolidBrush(gold), TrangIn.Margin, tv.Y);
                tv.Advance(22);
                g.DrawString("Báo cáo thống kê", fontTitle, brushText, TrangIn.Margin, tv.Y);
                tv.Advance(40);
                g.DrawString("Hệ thống quản lý hiện vật bảo tàng", fontSub, brushMuted, new RectangleF(TrangIn.Margin, tv.Y, tv.ContentWidth, 22));
                tv.Advance(28);
                g.DrawString(PhamViBaoCao(), fontSmall, brushText, new RectangleF(TrangIn.Margin, tv.Y, tv.ContentWidth, 22));
                tv.Advance(22);
                g.DrawString("Xuất lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "  •  Kết xuất trực tiếp, không cần máy in", fontSmall, brushMuted, new RectangleF(TrangIn.Margin, tv.Y, tv.ContentWidth, 22));
                tv.Advance(34);
            }

            VeTieuDeMuc(tv, "Chỉ số tổng hợp");
            DataTable kpi = sections.Count > 0 ? sections[0].table : BangChiSo();
            int cols = 3;
            int boxW = (tv.ContentWidth - 16) / cols;
            int boxH = 58;
            int count = kpi == null ? 0 : kpi.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                if (i % cols == 0)
                {
                    if (i > 0) tv.Advance(boxH + 8);
                    tv.Ensure(boxH + 4);
                }
                int col = i % cols;
                int x = TrangIn.Margin + col * (boxW + 8);
                Rectangle box = new Rectangle(x, tv.Y, boxW, boxH);
                using (var bg = new SolidBrush(Theme.SurfaceSoft))
                    g.FillRectangle(bg, box);
                using (var pen = new Pen(borderSubtle))
                    g.DrawRectangle(pen, box);
                using (var acc = new SolidBrush(gold))
                    g.FillRectangle(acc, box.X, box.Y, 4, box.Height);
                using (var fCap = Theme.FontRegular(8F))
                using (var fVal = Theme.FontSemi(13F))
                using (var brCap = new SolidBrush(textMuted))
                using (var brVal = new SolidBrush(navyDeep))
                {
                    g.DrawString(Convert.ToString(kpi.Rows[i][0]), fCap, brCap, new RectangleF(box.X + 12, box.Y + 8, box.Width - 18, 18));
                    g.DrawString(Convert.ToString(kpi.Rows[i][1]), fVal, brVal, new RectangleF(box.X + 12, box.Y + 26, box.Width - 18, 24));
                }
            }
            if (count > 0) tv.Advance(boxH + 22);

            VeTieuDeMuc(tv, "Mục lục");
            using (var font = Theme.FontRegular(9.5F))
            using (var brush = new SolidBrush(navyDeep))
            using (var muted = new SolidBrush(textMuted))
            {
                for (int i = 0; i < sections.Count; i++)
                {
                    tv.Ensure(22);
                    DataTable dt = sections[i].table;
                    int rows = dt == null ? 0 : dt.Rows.Count;
                    g.DrawString((i + 1).ToString("00"), font, new SolidBrush(gold), TrangIn.Margin, tv.Y);
                    g.DrawString(sections[i].title ?? "", font, brush, new RectangleF(TrangIn.Margin + 36, tv.Y, tv.ContentWidth - 120, 20));
                    string meta = rows + " dòng";
                    SizeF sz = g.MeasureString(meta, font);
                    g.DrawString(meta, font, muted, TrangIn.W - TrangIn.Margin - sz.Width, tv.Y);
                    tv.Advance(22);
                }
            }
            tv.Advance(8);
        }

        private void VeCharts(TrangIn tv)
        {
            Chart[] charts = { chartLoai, chartTrangThai, chartPhieuNhap, chartDonDuyet };
            string[] titles = { "Hiện vật theo loại", "Trạng thái duyệt", "Phiếu nhập theo tháng", "Đơn duyệt theo trạng thái" };

            // Collect only valid charts that have real data
            List<(Chart chart, string title)> validCharts = new List<(Chart, string)>();
            for (int i = 0; i < charts.Length; i++)
            {
                if (charts[i] != null && charts[i].Width > 20 && charts[i].Height > 20 &&
                    charts[i].Series.Count > 0 && charts[i].Series[0].Points.Count > 0)
                {
                    validCharts.Add((charts[i], titles[i]));
                }
            }
            if (validCharts.Count == 0)
            {
                // Still show a placeholder section noting no charts available
                tv.Ensure(36);
                VeTieuDeMuc(tv, "Biểu đồ");
                // Add a note about no charts
                tv.Ensure(40);
                using (var font = Theme.FontRegular(9F))
                using (var br = new SolidBrush(textMuted))
                {
                    tv.G.DrawString("Không có dữ liệu để hiển thị biểu đồ", font, br, TrangIn.Margin, tv.Y, new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.LineLimit });
                }
                tv.Advance(40);
                return;
            }

            tv.Ensure(36);
            VeTieuDeMuc(tv, "Biểu đồ");
            int boxW = (tv.ContentWidth - 12) / 2;
            int boxH = 214;
            for (int i = 0; i < validCharts.Count; i += 2)
            {
                var (chart, title) = validCharts[i];
                tv.Ensure(boxH + 8);
                VeKhungChart(tv, chart, title, TrangIn.Margin, tv.Y, boxW, boxH);
                if (i + 1 < validCharts.Count)
                {
                    var (nextChart, nextTitle) = validCharts[i + 1];
                    VeKhungChart(tv, nextChart, nextTitle, TrangIn.Margin + boxW + 12, tv.Y, boxW, boxH);
                }
                tv.Advance(boxH + 12);
            }
            tv.Advance(6);
        }

        private void VeKhungChart(TrangIn tv, Chart chart, string title, int x, int y, int w, int h)
        {
            Graphics g = tv.G;
            using (var pen = new Pen(borderSubtle))
                g.DrawRectangle(pen, x, y, w, h);
            using (var acc = new SolidBrush(gold))
                g.FillRectangle(acc, x, y, w, 3);
            using (var font = Theme.FontSemi(8.5F))
            using (var br = new SolidBrush(navyDeep))
                g.DrawString(title, font, br, new RectangleF(x + 8, y + 8, w - 16, 18));

            Rectangle dest = new Rectangle(x + 8, y + 28, w - 16, h - 36);
            if (chart == null || chart.Width < 8 || chart.Height < 8)
            {
                using (var br = new SolidBrush(textMuted))
                    g.DrawString("Chưa có biểu đồ", Theme.FontRegular(8.5F), br, dest);
                return;
            }
            try
            {
                using (Bitmap snap = new Bitmap(Math.Max(1, chart.Width), Math.Max(1, chart.Height)))
                {
                    chart.DrawToBitmap(snap, new Rectangle(0, 0, snap.Width, snap.Height));
                    g.DrawImage(snap, dest);
                }
            }
            catch
            {
                using (var br = new SolidBrush(textMuted))
                    g.DrawString("Không kết xuất được biểu đồ", Theme.FontRegular(8.5F), br, dest);
            }
        }

        private void VeTieuDeMuc(TrangIn tv, string title)
        {
            tv.Ensure(30);
            using (var font = Theme.FontSemi(12F))
            using (var br = new SolidBrush(navyDeep))
            using (var pen = new Pen(gold, 2f))
            {
                tv.G.DrawString(title, font, br, TrangIn.Margin, tv.Y);
                tv.G.DrawLine(pen, TrangIn.Margin, tv.Y + 22, TrangIn.Margin + 72, tv.Y + 22);
            }
            tv.Advance(30);
        }

        private void VeBang(TrangIn tv, int stt, string title, DataTable dt)
        {
            tv.Ensure(78);
            VeTieuDeMuc(tv, stt.ToString("00") + "  " + (title ?? "Mục"));
            if (dt == null || dt.Columns.Count == 0 || dt.Rows.Count == 0)
            {
                tv.Ensure(24);
                using (var font = Theme.FontRegular(9F))
                using (var br = new SolidBrush(textMuted))
                    tv.G.DrawString("Không có dữ liệu trong phạm vi đã chọn.", font, br, TrangIn.Margin, tv.Y);
                tv.Advance(28);
                return;
            }

            float[] widths = DoRongCot(tv.G, dt, tv.ContentWidth);
            int headerH = 32;
            VeTieuDeCot(tv, dt, widths, headerH);
            using (var font = Theme.FontRegular(7.6F))
            {
                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    int rowH = CaoDong(tv.G, dt, r, widths, font);
                    if (tv.Y + rowH > TrangIn.Bottom)
                    {
                        tv.NewPage();
                        VeTieuDeMuc(tv, (title ?? "Mục") + " (tiếp)");
                        VeTieuDeCot(tv, dt, widths, headerH);
                    }
                    int x = TrangIn.Margin;
                    Rectangle rowRect = new Rectangle(x, tv.Y, tv.ContentWidth, rowH);
                    if (r % 2 == 1)
                    {
                        using (var bg = new SolidBrush(Theme.SurfaceSoft))
                            tv.G.FillRectangle(bg, rowRect);
                    }
                    using (var br = new SolidBrush(navyDeep))
                    using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.LineLimit })
                    {
                        for (int c = 0; c < dt.Columns.Count; c++)
                        {
                            var cell = new RectangleF(x + 4, tv.Y + 3, Math.Max(8, widths[c] - 8), rowH - 4);
                            tv.G.DrawString(DinhDangGiaTri(dt.Rows[r][c], dt.Columns[c].ColumnName), font, br, cell, sf);
                            x += (int)widths[c];
                        }
                    }
                    using (var pen = new Pen(Color.FromArgb(241, 245, 249)))
                        tv.G.DrawLine(pen, TrangIn.Margin, tv.Y + rowH - 1, TrangIn.Margin + tv.ContentWidth, tv.Y + rowH - 1);
                    tv.Advance(rowH);
                }
            }
            tv.Advance(16);
        }

        private void VeTieuDeCot(TrangIn tv, DataTable dt, float[] widths, int headerH)
        {
            tv.Ensure(headerH);
            Rectangle bar = new Rectangle(TrangIn.Margin, tv.Y, tv.ContentWidth, headerH);
            using (var bg = new SolidBrush(navyMid))
                tv.G.FillRectangle(bg, bar);
            using (var font = Theme.FontMedium(7.4F))
            using (var br = new SolidBrush(Color.White))
            using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.LineLimit })
            {
                int x = TrangIn.Margin;
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    tv.G.DrawString(dt.Columns[c].ColumnName, font, br, new RectangleF(x + 4, tv.Y + 3, Math.Max(8, widths[c] - 8), headerH - 4), sf);
                    x += (int)widths[c];
                }
            }
            tv.Advance(headerH);
        }

        private static float[] DoRongCot(Graphics g, DataTable dt, int available)
        {
            int n = dt.Columns.Count;
            float[] w = new float[n];
            using (var font = Theme.FontRegular(7.6F))
            using (var header = Theme.FontMedium(7.4F))
            {
                int sample = Math.Min(40, dt.Rows.Count);
                for (int c = 0; c < n; c++)
                {
                    float max = g.MeasureString(dt.Columns[c].ColumnName, header).Width + 14;
                    for (int r = 0; r < sample; r++)
                    {
                        string text = DinhDangGiaTri(dt.Rows[r][c], dt.Columns[c].ColumnName);
                        if (text.Length > 80) text = text.Substring(0, 80);
                        max = Math.Max(max, g.MeasureString(text, font).Width + 14);
                    }
                    w[c] = Math.Min(168F, Math.Max(46F, max));
                }
            }
            float sum = 0;
            for (int i = 0; i < n; i++) sum += w[i];
            if (sum <= 0) sum = 1;
            if (Math.Abs(sum - available) > 1f)
            {
                float scale = available / sum;
                float scaled = 0;
                for (int i = 0; i < n; i++)
                {
                    w[i] = Math.Max(28F, w[i] * scale);
                    scaled += w[i];
                }
                w[n - 1] += available - scaled;
                if (w[n - 1] < 24F) w[n - 1] = 24F;
            }
            return w;
        }

        private static int CaoDong(Graphics g, DataTable dt, int row, float[] widths, Font font)
        {
            int h = 22;
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                string text = DinhDangGiaTri(dt.Rows[row][c], dt.Columns[c].ColumnName);
                if (string.IsNullOrEmpty(text)) continue;
                SizeF sz = g.MeasureString(text, font, (int)Math.Max(28, widths[c] - 8));
                int need = (int)Math.Ceiling(sz.Height) + 8;
                if (need > h) h = need;
            }
            if (h > 48) h = 48;
            return h;
        }

        private static byte[] NenJpeg(Bitmap bmp)
        {
            using (var ms = new MemoryStream())
            {
                ImageCodecInfo codec = null;
                ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
                for (int i = 0; i < codecs.Length; i++)
                {
                    if (codecs[i].FormatID == ImageFormat.Jpeg.Guid)
                    {
                        codec = codecs[i];
                        break;
                    }
                }
                if (codec == null)
                {
                    bmp.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
                using (var ep = new EncoderParameters(1))
                {
                    ep.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, 82L);
                    bmp.Save(ms, codec, ep);
                }
                return ms.ToArray();
            }
        }

        private sealed class TrangIn : IDisposable
        {
            public const int W = 794;
            public const int H = 1123;
            public const int Margin = 42;
            public const int Bottom = H - 46;

            private readonly List<byte[]> _pages = new List<byte[]>();
            private readonly string _footer;
            private Bitmap _bmp;
            private Graphics _g;
            private int _y;
            private int _pageNo;

            public TrangIn(string footer)
            {
                _footer = footer ?? "";
                NewPage();
            }

            public int Y { get { return _y; } }
            public int ContentWidth { get { return W - Margin * 2; } }
            public Graphics G { get { return _g; } }

            public void NewPage()
            {
                Flush();
                _pageNo++;
                _bmp = new Bitmap(W, H, PixelFormat.Format24bppRgb);
                _g = Graphics.FromImage(_bmp);
                _g.Clear(Color.White);
                _g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                _g.SmoothingMode = SmoothingMode.AntiAlias;
                _y = Margin;
                VeChanTrang();
            }

            private void VeChanTrang()
            {
                using (var font = new Font("Segoe UI", 8F))
                using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                using (var br = new SolidBrush(Color.FromArgb(100, 116, 139)))
                {
                    _g.DrawLine(pen, Margin, H - 34, W - Margin, H - 34);
                    _g.DrawString(_footer, font, br, Margin, H - 28);
                    string pg = "Trang " + _pageNo;
                    SizeF sz = _g.MeasureString(pg, font);
                    _g.DrawString(pg, font, br, W - Margin - sz.Width, H - 28);
                }
            }

            public void Ensure(int height)
            {
                if (_y + height > Bottom) NewPage();
            }

            public void Advance(int height)
            {
                _y += height;
            }

            public List<byte[]> Finish()
            {
                Flush();
                return _pages;
            }

            private void Flush()
            {
                if (_bmp == null) return;
                _g.Dispose();
                _g = null;
                _pages.Add(NenJpeg(_bmp));
                _bmp.Dispose();
                _bmp = null;
            }

            public void Dispose()
            {
                if (_g != null) _g.Dispose();
                if (_bmp != null) _bmp.Dispose();
                _g = null;
                _bmp = null;
            }
        }

        private static class PdfAnh
        {
            public static void Luu(string path, IList<byte[]> jpegs, int imageW, int imageH)
            {
                if (jpegs == null || jpegs.Count == 0)
                    throw new InvalidOperationException("Không có trang để xuất.");

                int n = jpegs.Count;
                int objCount = 2 + n * 3;
                byte[][] bodies = new byte[objCount + 1][];

                var kids = new StringBuilder();
                for (int i = 0; i < n; i++)
                {
                    if (i > 0) kids.Append(' ');
                    kids.Append(3 + i * 3).Append(" 0 R");
                }
                bodies[1] = Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>");
                bodies[2] = Encoding.ASCII.GetBytes("<< /Type /Pages /Count " + n + " /Kids [" + kids + "] >>");

                byte[] content = Encoding.ASCII.GetBytes("q\n595 0 0 842 0 0 cm\n/Im0 Do\nQ");
                for (int i = 0; i < n; i++)
                {
                    int pageObj = 3 + i * 3;
                    int contentObj = pageObj + 1;
                    int imageObj = pageObj + 2;
                    bodies[pageObj] = Encoding.ASCII.GetBytes(
                        "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /XObject << /Im0 " +
                        imageObj + " 0 R >> >> /Contents " + contentObj + " 0 R >>");
                    bodies[contentObj] = StreamObj(content);
                    bodies[imageObj] = ImageObj(jpegs[i], imageW, imageH);
                }

                using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    byte[] header = { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34, 0x0A, 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A };
                    fs.Write(header, 0, header.Length);
                    long[] offsets = new long[objCount + 1];
                    for (int i = 1; i <= objCount; i++)
                    {
                        offsets[i] = fs.Position;
                        byte[] mark = Encoding.ASCII.GetBytes(i + " 0 obj\n");
                        fs.Write(mark, 0, mark.Length);
                        fs.Write(bodies[i], 0, bodies[i].Length);
                        byte[] end = Encoding.ASCII.GetBytes("\nendobj\n");
                        fs.Write(end, 0, end.Length);
                    }
                    long xref = fs.Position;
                    var xrefText = new StringBuilder();
                    xrefText.Append("xref\n0 ").Append(objCount + 1).Append("\n");
                    xrefText.Append("0000000000 65535 f \n");
                    for (int i = 1; i <= objCount; i++)
                        xrefText.Append(offsets[i].ToString("D10")).Append(" 00000 n \n");
                    xrefText.Append("trailer\n<< /Size ").Append(objCount + 1)
                        .Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF");
                    byte[] xrefBytes = Encoding.ASCII.GetBytes(xrefText.ToString());
                    fs.Write(xrefBytes, 0, xrefBytes.Length);
                }
            }

            private static byte[] StreamObj(byte[] data)
            {
                byte[] head = Encoding.ASCII.GetBytes("<< /Length " + data.Length + " >>\nstream\n");
                byte[] tail = Encoding.ASCII.GetBytes("\nendstream");
                return Ghep(head, data, tail);
            }

            private static byte[] ImageObj(byte[] jpeg, int w, int h)
            {
                byte[] head = Encoding.ASCII.GetBytes(
                    "<< /Type /XObject /Subtype /Image /Width " + w + " /Height " + h +
                    " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " + jpeg.Length + " >>\nstream\n");
                byte[] tail = Encoding.ASCII.GetBytes("\nendstream");
                return Ghep(head, jpeg, tail);
            }

            private static byte[] Ghep(byte[] a, byte[] b, byte[] c)
            {
                byte[] r = new byte[a.Length + b.Length + c.Length];
                Buffer.BlockCopy(a, 0, r, 0, a.Length);
                Buffer.BlockCopy(b, 0, r, a.Length, b.Length);
                Buffer.BlockCopy(c, 0, r, a.Length + b.Length, c.Length);
                return r;
            }
        }
    }
}
