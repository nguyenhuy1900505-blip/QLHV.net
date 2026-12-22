using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcDauGia : UserControl
    {
        private DataGridView dgvPhien, dgvLuot, dgvBaiDang;
        private Label lblTong, lblTongBaiDang;
        private ComboBox cboTrangThai;
        private TextBox txtTim;
        private NumericUpDown numGiaTra;
        private Button btnTaoPhien, btnTaoBaiDang, btnTraGia;
        private TabControl tabs;
        private readonly bool _laKhach;
        private readonly bool _coTheTaoPhien;
        private readonly bool _coTheDangBai;

        private readonly Color navyDeep = Theme.NavyDeep, navyMid = Theme.Navy, gold = Theme.Gold, bgCanvas = Theme.Background, surface = Theme.Surface, textMuted = Theme.Muted;

        public UcDauGia()
        {
            _laKhach = HeThongService.LaKhachHang();
            _coTheTaoPhien = HeThongService.LaAdminHoacCapTren();
            _coTheDangBai = HeThongService.LaNhapLieu() || HeThongService.LaAdminHoacCapTren();
            Dock = DockStyle.Fill; BackColor = bgCanvas;
            BuildUI(); LoadData(); LoadBaiDang();
        }

        private void BuildUI()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = bgCanvas };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(16, 12, 16, 12), Margin = new Padding(0, 0, 0, 8) };
            header.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Theme.DrawCardBorder(header, e.Graphics, 4, gold);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, header.Width, 4), gold, Theme.GoldSoft, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(br, 0, 0, header.Width, 4);
            };
            root.Controls.Add(header, 0, 0);
            header.Controls.Add(new Label { Text = _laKhach ? "ĐẤU GIÁ HIỆN VẬT" : "TRUNG TÂM ĐẤU GIÁ & BÀI ĐĂNG", AutoSize = true, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = navyDeep, Location = new Point(14, 12) });
            header.Controls.Add(new Label { Text = _laKhach ? "Theo dõi phiên đấu giá, đọc bài đăng hiện vật và đặt giá trực tiếp." : "Admin/Cấp trên tạo phiên; Nhân viên nhập liệu tạo bài đăng thông tin hiện vật đấu giá.", AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = textMuted, Location = new Point(14, 40) });

            // Admin/Cấp trên: nút TẠO PHIÊN ĐẤU GIÁ (tối đa 5 hiện vật/phiên). Nút luôn hiện cho vai trò này.
            if (_coTheTaoPhien)
            {
                btnTaoPhien = new Button { Text = "+ Tạo phiên đấu giá", Size = new Size(170, 34), Location = new Point(header.Width - 370, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                Theme.StyleButton(btnTaoPhien, navyMid, Color.White);
                btnTaoPhien.Click += (s, e) => TaoPhien();
                header.Controls.Add(btnTaoPhien);
                btnTaoPhien.BringToFront();
            }
            if (_coTheDangBai)
            {
                btnTaoBaiDang = new Button { Text = "+ Tạo bài đăng", Size = new Size(140, 34), Location = new Point(header.Width - 190, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                Theme.StyleButton(btnTaoBaiDang, gold, Color.White);
                btnTaoBaiDang.Click += (s, e) => TaoBaiDang();
                header.Controls.Add(btnTaoBaiDang);
                btnTaoBaiDang.BringToFront();
            }

            // Căn lại vị trí nút khi header thay đổi kích thước.
            header.Resize += (s, e) =>
            {
                int right = header.ClientSize.Width;
                if (btnTaoBaiDang != null) { btnTaoBaiDang.Left = right - btnTaoBaiDang.Width - 14; btnTaoBaiDang.Top = 30; }
                if (btnTaoPhien != null) { btnTaoPhien.Left = right - btnTaoPhien.Width - (btnTaoBaiDang != null ? btnTaoBaiDang.Width + 22 : 14); btnTaoPhien.Top = 30; }
            };

            tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9.5F) };
            root.Controls.Add(tabs, 0, 1);
            tabs.TabPages.Add(TaoTabPhien());
            tabs.TabPages.Add(TaoTabBaiDang());
        }

        private TabPage TaoTabPhien()
        {
            TabPage page = new TabPage("Phiên đấu giá") { BackColor = bgCanvas, Padding = new Padding(6) };
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = bgCanvas };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            page.Controls.Add(root);

            Panel filter = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0, 0, 0, 6) };
            filter.Paint += (s, e) => Theme.DrawCardBorder(filter, e.Graphics);
            root.Controls.Add(filter, 0, 0);
            filter.Controls.Add(new Label { Text = "Tìm kiếm", Location = new Point(12, 16), AutoSize = true, ForeColor = textMuted, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
            txtTim = new TextBox { Location = new Point(72, 12), Size = new Size(200, 28) };
            txtTim.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; LoadData(); } };
            filter.Controls.Add(txtTim);
            filter.Controls.Add(new Label { Text = "Trạng thái", Location = new Point(286, 16), AutoSize = true, ForeColor = textMuted, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) });
            cboTrangThai = new ComboBox { Location = new Point(356, 12), Size = new Size(130, 28), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "SapMo", "DangMo", "DaKetThuc", "DaHuy" });
            cboTrangThai.SelectedIndex = _laKhach ? 2 : 0;
            filter.Controls.Add(cboTrangThai);
            var btnLoc = new Button { Text = "Lọc", Location = new Point(496, 11), Size = new Size(70, 30), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            Theme.StyleButton(btnLoc, navyMid, Color.White); btnLoc.Click += (s, e) => LoadData(); filter.Controls.Add(btnLoc);
            var btnMoi = new Button { Text = "Làm mới", Location = new Point(572, 11), Size = new Size(80, 30), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            Theme.StyleButton(btnMoi, Theme.Neutral, navyDeep); btnMoi.Click += (s, e) => { txtTim.Clear(); cboTrangThai.SelectedIndex = _laKhach ? 2 : 0; LoadData(); }; filter.Controls.Add(btnMoi);
            lblTong = new Label { Location = new Point(670, 16), AutoSize = true, Text = "0 phiên", Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = navyDeep };
            filter.Controls.Add(lblTong);
            // Admin/Cấp trên: nút TẠO PHIÊN ĐẤU GIÁ rõ ràng trong tab (tối đa 5 hiện vật/phiên).
            if (_coTheTaoPhien || HeThongService.LaAdminHoacCapTren())
            {
                var btnTao = new Button { Text = "+ Tạo phiên đấu giá", Size = new Size(170, 30), Anchor = AnchorStyles.Top | AnchorStyles.Right, Location = new Point(filter.Width - 185, 11), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                Theme.StyleButton(btnTao, navyMid, Color.White);
                btnTao.Click += (s, e) => TaoPhien();
                filter.Controls.Add(btnTao);
                btnTao.BringToFront();
                filter.Resize += (s, e) => btnTao.Left = filter.ClientSize.Width - btnTao.Width - 12;
            }

            Panel gridHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(10), Margin = new Padding(0, 0, 0, 6) };
            gridHost.Paint += (s, e) => Theme.DrawCardBorder(gridHost, e.Graphics);
            root.Controls.Add(gridHost, 0, 1);
            dgvPhien = TaoGrid(); dgvPhien.SelectionChanged += (s, e) => LoadLuot(); dgvPhien.CellClick += (s, e) => LoadLuot(); gridHost.Controls.Add(dgvPhien);

            Panel bottom = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
            root.Controls.Add(bottom, 0, 2);
            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 450, BackColor = Color.Transparent };
            bottom.Controls.Add(split);

            Panel luotHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(10) };
            luotHost.Paint += (s, e) => Theme.DrawCardBorder(luotHost, e.Graphics);
            split.Panel1.Controls.Add(luotHost);
            luotHost.Controls.Add(new Label { Text = "LƯỢT TRẢ GIÁ", Dock = DockStyle.Top, Height = 24, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = navyDeep });
            dgvLuot = TaoGrid(); luotHost.Controls.Add(dgvLuot); dgvLuot.BringToFront();

            Panel bidHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(16) };
            bidHost.Paint += (s, e) => Theme.DrawCardBorder(bidHost, e.Graphics);
            split.Panel2.Controls.Add(bidHost);
            bidHost.Controls.Add(new Label { Text = "ĐẶT GIÁ / THÔNG TIN PHIÊN", Dock = DockStyle.Top, Height = 28, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = navyDeep });
            var info = new Label { Name = "lblBidInfo", Text = _laKhach ? "Chọn phiên đang mở, nhập giá cao hơn giá hiện tại + bước giá." : "Chọn phiên để xem chi tiết lượt trả giá. Admin/Cấp trên có thể tạo phiên mới.", Dock = DockStyle.Top, Height = 44, ForeColor = textMuted };
            bidHost.Controls.Add(info); info.BringToFront();
            if (_laKhach)
            {
                var pnlBid = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, FlowDirection = FlowDirection.LeftToRight, Padding = new Padding(0, 6, 0, 0) };
                pnlBid.Controls.Add(new Label { Text = "Giá trả (VNĐ):", AutoSize = true, Margin = new Padding(0, 8, 8, 0), ForeColor = navyDeep, Font = new Font("Segoe UI", 9F, FontStyle.Bold) });
                numGiaTra = new NumericUpDown { Width = 180, ThousandsSeparator = true, Maximum = 1000000000000, Minimum = 0, Font = new Font("Segoe UI", 10F), Margin = new Padding(0, 4, 8, 0) };
                pnlBid.Controls.Add(numGiaTra);
                btnTraGia = new Button { Text = "Đặt giá", Size = new Size(110, 34), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
                Theme.StyleButton(btnTraGia, Theme.Success, Color.White);
                btnTraGia.Click += (s, e) => DatGia();
                pnlBid.Controls.Add(btnTraGia);
                bidHost.Controls.Add(pnlBid); pnlBid.BringToFront();
            }
            return page;
        }

        private TabPage TaoTabBaiDang()
        {
            TabPage page = new TabPage("Bài đăng đấu giá") { BackColor = bgCanvas, Padding = new Padding(6) };
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = bgCanvas };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            page.Controls.Add(root);

            Panel top = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0, 0, 0, 6) };
            top.Paint += (s, e) => Theme.DrawCardBorder(top, e.Graphics);
            root.Controls.Add(top, 0, 0);
            lblTongBaiDang = new Label { Text = "Bài đăng hiện vật đấu giá cho khách hàng theo dõi", Location = new Point(12, 15), AutoSize = true, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = navyDeep };
            top.Controls.Add(lblTongBaiDang);
            var btnRefresh = new Button { Text = "Làm mới", Size = new Size(90, 30), Location = new Point(680, 10), Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat };
            Theme.StyleButton(btnRefresh, Theme.Neutral, navyDeep); btnRefresh.Click += (s, e) => LoadBaiDang(); top.Controls.Add(btnRefresh);
            var btnXem = new Button { Text = "Xem chi tiết", Size = new Size(100, 30), Location = new Point(776, 10), Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat };
            Theme.StyleButton(btnXem, navyMid, Color.White); btnXem.Click += (s, e) => XemChiTietBaiDang(); top.Controls.Add(btnXem);

            Panel gridHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(10) };
            gridHost.Paint += (s, e) => Theme.DrawCardBorder(gridHost, e.Graphics);
            root.Controls.Add(gridHost, 0, 1);
            dgvBaiDang = TaoGrid();
            dgvBaiDang.CellDoubleClick += (s, e) => XemChiTietBaiDang();
            gridHost.Controls.Add(dgvBaiDang);
            return page;
        }

        private DataGridView TaoGrid()
        {
            var g = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = surface, BorderStyle = BorderStyle.None, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            Theme.StyleGrid(g); return g;
        }

        private void LoadData()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "PhienDauGia"))
                    { dgvPhien.DataSource = TaoBangRong("Chưa có bảng PhienDauGia."); lblTong.Text = "  Chưa có dữ liệu phiên đấu giá."; dgvLuot.DataSource = null; return; }

                    bool coHv = BangTonTai(conn, "HienVat");
                    bool coTk = BangTonTai(conn, "TaiKhoan");
                    string sql = @"
                        SELECT TOP 300 p.MaPhien, ISNULL(p.MaPhienHienThi,'') AS MaPhienHienThi, p.TenPhien,
                               " + (coHv ? "ISNULL(hv.TenHienVat,N'—')" : "N'—'") + @" AS TenHienVat,
                               p.GiaKhoiDiem, p.BuocGia, p.GiaHienTai, p.ThoiGianBatDau, p.ThoiGianKetThuc,
                               ISNULL(p.TrangThai,N'') AS TrangThai,
                               " + (coTk ? "ISNULL(nt.TenDangNhap,N'—')" : "N'—'") + @" AS NguoiTao
                        FROM PhienDauGia p
                        " + (coHv ? "LEFT JOIN HienVat hv ON p.MaHienVat=hv.MaHienVat" : "") + @"
                        " + (coTk ? "LEFT JOIN TaiKhoan nt ON p.MaNguoiTao=nt.MaTaiKhoan" : "") + @"
                        WHERE 1=1";
                    if (!string.IsNullOrWhiteSpace(txtTim.Text))
                        sql += " AND (p.TenPhien LIKE @Kw OR ISNULL(p.MaPhienHienThi,'') LIKE @Kw" + (coHv ? " OR ISNULL(hv.TenHienVat,'') LIKE @Kw" : "") + ")";
                    if (cboTrangThai.SelectedIndex > 0) sql += " AND p.TrangThai=@TT";
                    sql += " ORDER BY p.NgayTao DESC, p.MaPhien DESC";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtTim.Text)) cmd.Parameters.AddWithValue("@Kw", "%" + txtTim.Text.Trim() + "%");
                        if (cboTrangThai.SelectedIndex > 0) cmd.Parameters.AddWithValue("@TT", cboTrangThai.SelectedItem.ToString());
                        DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        dgvPhien.DataSource = dt; FormatPhien();
                        lblTong.Text = $"  {dt.Rows.Count} phiên đấu giá — chọn phiên để xem lượt trả giá";
                        LoadLuot();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Không tải được đấu giá:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void FormatPhien()
        {
            SetCol(dgvPhien, "MaPhien", "Mã", 45); SetCol(dgvPhien, "MaPhienHienThi", "Mã hiển thị", 90); SetCol(dgvPhien, "TenPhien", "Tên phiên", 180);
            SetCol(dgvPhien, "TenHienVat", "Hiện vật", 160); SetCol(dgvPhien, "GiaKhoiDiem", "Giá khởi điểm", 100, "N0"); SetCol(dgvPhien, "BuocGia", "Bước giá", 90, "N0");
            SetCol(dgvPhien, "GiaHienTai", "Giá hiện tại", 100, "N0"); SetCol(dgvPhien, "ThoiGianBatDau", "Bắt đầu", 110, "dd/MM/yyyy HH:mm");
            SetCol(dgvPhien, "ThoiGianKetThuc", "Kết thúc", 110, "dd/MM/yyyy HH:mm"); SetCol(dgvPhien, "TrangThai", "Trạng thái", 90); SetCol(dgvPhien, "NguoiTao", "Người tạo", 100);
        }

        private static void SetCol(DataGridView g, string c, string h, int w, string fmt = null)
        { if (!g.Columns.Contains(c)) return; g.Columns[c].HeaderText = h; g.Columns[c].FillWeight = w; if (fmt != null) g.Columns[c].DefaultCellStyle.Format = fmt; }

        private void LoadLuot()
        {
            try
            {
                if (dgvPhien.CurrentRow == null || !dgvPhien.Columns.Contains("MaPhien")) { dgvLuot.DataSource = null; return; }
                int maPhien = Convert.ToInt32(dgvPhien.CurrentRow.Cells["MaPhien"].Value);
                decimal giaHienTai = ToDecimal(dgvPhien.CurrentRow.Cells["GiaHienTai"].Value);
                decimal buoc = ToDecimal(dgvPhien.CurrentRow.Cells["BuocGia"].Value);
                if (numGiaTra != null) { decimal suggest = giaHienTai + (buoc > 0 ? buoc : 100000); numGiaTra.Value = Math.Min(numGiaTra.Maximum, Math.Max(numGiaTra.Minimum, suggest)); }

                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "LuotDauGia")) { dgvLuot.DataSource = null; return; }
                    bool coTk = BangTonTai(conn, "TaiKhoan");
                    string sql = @"
                        SELECT TOP 200 l.MaLuot, l.ThoiGianTra, " + (coTk ? "ISNULL(tk.TenDangNhap,N'—')" : "N'—'") + @" AS NguoiTraGia, l.GiaTra
                        FROM LuotDauGia l " + (coTk ? "LEFT JOIN TaiKhoan tk ON l.MaTaiKhoanKhach=tk.MaTaiKhoan" : "") + @"
                        WHERE l.MaPhien=@P ORDER BY l.ThoiGianTra DESC, l.MaLuot DESC";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@P", maPhien);
                        DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        dgvLuot.DataSource = dt;
                        SetCol(dgvLuot, "MaLuot", "Mã lượt", 60); SetCol(dgvLuot, "ThoiGianTra", "Thời gian", 130, "dd/MM/yyyy HH:mm:ss");
                        SetCol(dgvLuot, "NguoiTraGia", "Người trả giá", 160); SetCol(dgvLuot, "GiaTra", "Giá trả", 120, "N0");
                    }
                }
            }
            catch { dgvLuot.DataSource = null; }
        }

        // TỐI ĐA 5 HIỆN VẬT CHO MỘT PHIÊN ĐẤU GIÁ.
        private const int MAX_HIENVAT_PHIEN = 5;

        // Admin/Cấp trên: tạo phiên đấu giá. Cho phép chọn 1..5 hiện vật/phiên.
        private void TaoPhien()
        {
            if (!_coTheTaoPhien) return;
            using (var dlg = new Form())
            {
                dlg.Text = "Tạo phiên đấu giá";
                dlg.Size = new Size(700, 520);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.Sizable; dlg.MaximizeBox = true; dlg.MinimizeBox = true; dlg.AutoScroll = true; // không cố định kích thước
                dlg.BackColor = bgCanvas; dlg.Font = new Font("Segoe UI", 9.5F);

                Panel card = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(16) };
                card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics, 3, gold);
                dlg.Controls.Add(card);

                var tl = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 4 };
                tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130)); tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110)); tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                for (int i = 0; i < 6; i++) tl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                card.Controls.Add(tl);

                Label L(string t) => new Label { Text = t, AutoSize = true, ForeColor = navyDeep, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Margin = new Padding(0, 8, 8, 4) };
                TextBox txtTen = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 4, 0, 4) };
                // Chọn hiện vật: CheckedListBox, tối đa 5 hiện vật/phiên.
                CheckedListBox clbHv = new CheckedListBox { Height = 150, CheckOnClick = true, IntegralHeight = false, Margin = new Padding(0, 4, 0, 4), BorderStyle = BorderStyle.FixedSingle };
                NumericUpDown numGiaKD = new NumericUpDown { Dock = DockStyle.Top, Maximum = 1000000000000, ThousandsSeparator = true, Margin = new Padding(0, 4, 10, 4) };
                NumericUpDown numBuoc = new NumericUpDown { Dock = DockStyle.Top, Maximum = 1000000000000, Minimum = 1000, Value = 100000, ThousandsSeparator = true, Margin = new Padding(0, 4, 0, 4) };
                DateTimePicker dtBd = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Margin = new Padding(0, 4, 10, 4), Value = DateTime.Now };
                DateTimePicker dtKt = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy HH:mm", Margin = new Padding(0, 4, 0, 4), Value = DateTime.Now.AddDays(1) };
                ComboBox cboTt = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 4) };
                cboTt.Items.AddRange(new object[] { "DangMo", "SapMo" }); cboTt.SelectedIndex = 0;

                tl.Controls.Add(L("Tên phiên"), 0, 0); tl.Controls.Add(txtTen, 1, 0); tl.SetColumnSpan(txtTen, 3);
                tl.Controls.Add(L("Hiện vật (tối đa 5)"), 0, 1); tl.Controls.Add(clbHv, 1, 1); tl.SetColumnSpan(clbHv, 3);
                tl.Controls.Add(L("Giá khởi điểm"), 0, 2); tl.Controls.Add(numGiaKD, 1, 2);
                tl.Controls.Add(L("Bước giá"), 2, 2); tl.Controls.Add(numBuoc, 3, 2);
                tl.Controls.Add(L("Bắt đầu"), 0, 3); tl.Controls.Add(dtBd, 1, 3);
                tl.Controls.Add(L("Kết thúc"), 2, 3); tl.Controls.Add(dtKt, 3, 3);
                tl.Controls.Add(L("Trạng thái"), 0, 4); tl.Controls.Add(cboTt, 1, 4);

                // Chặn chọn quá 5 hiện vật.
                clbHv.ItemCheck += (s, e) =>
                {
                    int willChecked = clbHv.CheckedItems.Count + (e.NewValue == CheckState.Checked ? 1 : 0) - (e.CurrentValue == CheckState.Checked ? 1 : 0);
                    if (willChecked > MAX_HIENVAT_PHIEN) e.NewValue = CheckState.Unchecked;
                };

                LoadHienVatToCheckedList(clbHv);

                FlowLayoutPanel fp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 48, FlowDirection = FlowDirection.RightToLeft };
                card.Controls.Add(fp);
                Button btnHuy = new Button { Text = "Hủy", Size = new Size(90, 34), FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnHuy, Color.FromArgb(226, 232, 240), navyDeep); btnHuy.Click += (s, e) => dlg.Close(); fp.Controls.Add(btnHuy);
                Button btnLuu = new Button { Text = "Tạo phiên", Size = new Size(120, 34), FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnLuu, navyMid, Color.White); fp.Controls.Add(btnLuu);
                btnLuu.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtTen.Text)) { MessageBox.Show("Nhập tên phiên."); return; }
                    var chon = clbHv.CheckedItems.Cast<HienVatChon>().ToList();
                    if (chon.Count == 0) { MessageBox.Show("Chọn ít nhất 1 hiện vật."); return; }
                    if (chon.Count > MAX_HIENVAT_PHIEN) { MessageBox.Show($"Tối đa {MAX_HIENVAT_PHIEN} hiện vật cho một phiên đấu giá."); return; }
                    if (dtKt.Value <= dtBd.Value) { MessageBox.Show("Thời gian kết thúc phải sau bắt đầu."); return; }
                    try
                    {
                        using (var conn = Db.GetConnection())
                        {
                            conn.Open();
                            if (!BangTonTai(conn, "PhienDauGia")) { MessageBox.Show("Thiếu bảng PhienDauGia."); return; }
                            int maTk = HeThongService.MaTaiKhoanHienTai ?? LayMaTaiKhoanFallback(conn);
                            if (maTk <= 0) { MessageBox.Show("Không xác định được tài khoản tạo phiên."); return; }

                            int maPhien;
                            // Hiện vật đầu tiên lưu vào PhienDauGia.MaHienVat; danh sách đầy đủ lưu ở bảng nối.
                            string sql = @"INSERT INTO PhienDauGia (TenPhien, MaHienVat, GiaKhoiDiem, BuocGia, GiaHienTai, ThoiGianBatDau, ThoiGianKetThuc, TrangThai, MaNguoiTao, NgayTao)
                                           VALUES (@Ten,@Hv,@GKD,@Buoc,@GKD,@BD,@KT,@TT,@NguoiTao,GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);";
                            using (var cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@Ten", txtTen.Text.Trim());
                                cmd.Parameters.AddWithValue("@Hv", chon[0].MaHienVat);
                                cmd.Parameters.AddWithValue("@GKD", numGiaKD.Value);
                                cmd.Parameters.AddWithValue("@Buoc", numBuoc.Value);
                                cmd.Parameters.AddWithValue("@BD", dtBd.Value);
                                cmd.Parameters.AddWithValue("@KT", dtKt.Value);
                                cmd.Parameters.AddWithValue("@TT", cboTt.SelectedItem.ToString());
                                cmd.Parameters.AddWithValue("@NguoiTao", maTk);
                                object id = cmd.ExecuteScalar();
                                maPhien = id == null || id == DBNull.Value ? 0 : Convert.ToInt32(id);
                            }

                            // Lưu tối đa 5 hiện vật/phiên vào bảng nối (tạo bảng nếu thiếu).
                            DamBaoBangPhienDauGiaHienVat(conn);
                            if (maPhien > 0)
                            {
                                using (var clear = new SqlCommand("DELETE FROM PhienDauGia_HienVat WHERE MaPhien=@P", conn)) { clear.Parameters.AddWithValue("@P", maPhien); clear.ExecuteNonQuery(); }
                                foreach (var hv in chon)
                                    using (var ins = new SqlCommand("INSERT INTO PhienDauGia_HienVat (MaPhien, MaHienVat) VALUES (@P,@H)", conn)) { ins.Parameters.AddWithValue("@P", maPhien); ins.Parameters.AddWithValue("@H", hv.MaHienVat); ins.ExecuteNonQuery(); }
                            }
                        }
                        dlg.DialogResult = DialogResult.OK; dlg.Close();
                        LoadData();
                        MessageBox.Show($"Đã tạo phiên đấu giá với {chon.Count} hiện vật.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Không tạo được phiên:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                };
                dlg.ShowDialog(FindForm());
            }
        }

        // Danh sách hiện vật để chọn (mã + tên).
        private sealed class HienVatChon
        {
            public int MaHienVat { get; set; }
            public string Ten { get; set; }
            public override string ToString() => Ten;
        }

        private void LoadHienVatToCheckedList(CheckedListBox clb)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "HienVat")) return;
                    string sql = "SELECT MaHienVat, CAST(MaHienVat AS NVARCHAR(20)) + N' - ' + ISNULL(TenHienVat,N'') AS Ten FROM HienVat WHERE ISNULL(TrangThaiXoa,0)=0 ORDER BY MaHienVat DESC";
                    DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
                    foreach (DataRow r in dt.Rows)
                        clb.Items.Add(new HienVatChon { MaHienVat = Convert.ToInt32(r["MaHienVat"]), Ten = r["Ten"].ToString() });
                }
            }
            catch { }
        }

        // Tạo bảng nối PhienDauGia_HienVat nếu thiếu (tối đa 5 hiện vật/phiên).
        private void DamBaoBangPhienDauGiaHienVat(SqlConnection conn)
        {
            try
            {
                using (var cmd = new SqlCommand(@"IF OBJECT_ID('dbo.PhienDauGia_HienVat','U') IS NULL
                    CREATE TABLE dbo.PhienDauGia_HienVat (MaPhien INT NOT NULL, MaHienVat INT NOT NULL, CONSTRAINT PK_PhienDauGia_HienVat PRIMARY KEY (MaPhien, MaHienVat))", conn))
                { cmd.ExecuteNonQuery(); }
            }
            catch { }
        }

        private void LoadHienVatToCombo(ComboBox cbo)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "HienVat")) { cbo.DataSource = null; return; }
                    string sql = "SELECT MaHienVat, CAST(MaHienVat AS NVARCHAR(20)) + N' - ' + ISNULL(TenHienVat,N'') AS Ten FROM HienVat WHERE ISNULL(TrangThaiXoa,0)=0 ORDER BY MaHienVat DESC";
                    DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
                    cbo.DataSource = dt; cbo.DisplayMember = "Ten"; cbo.ValueMember = "MaHienVat";
                }
            }
            catch { cbo.DataSource = null; }
        }

        private void LoadPhienToCombo(ComboBox cbo)
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "PhienDauGia")) { cbo.DataSource = null; return; }
                    string sql = @"SELECT MaPhien, CAST(MaPhien AS NVARCHAR(20)) + N' - ' + ISNULL(TenPhien,N'') + N' [' + ISNULL(TrangThai,N'') + N']' AS Ten
                                   FROM PhienDauGia ORDER BY CASE WHEN TrangThai=N'DangMo' THEN 0 WHEN TrangThai=N'SapMo' THEN 1 ELSE 2 END, NgayTao DESC";
                    DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
                    DataRow r = dt.NewRow(); r["MaPhien"] = DBNull.Value; r["Ten"] = "(Không gắn phiên cụ thể / đấu giá tiếp theo)";
                    dt.Rows.InsertAt(r, 0);
                    cbo.DataSource = dt; cbo.DisplayMember = "Ten"; cbo.ValueMember = "MaPhien";
                }
            }
            catch { cbo.DataSource = null; }
        }

        private void TaoBaiDang()
        {
            if (!_coTheDangBai) return;
            using (var dlg = new Form())
            {
                dlg.Text = "Tạo bài đăng đấu giá";
                dlg.Size = new Size(760, 640);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = bgCanvas; dlg.Font = new Font("Segoe UI", 9.5F);

                Panel card = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(16), AutoScroll = true };
                card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics, 3, gold);
                dlg.Controls.Add(card);

                var tl = new TableLayoutPanel { Dock = DockStyle.Top, AutoSize = true, ColumnCount = 2, Width = 700 };
                tl.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170));
                tl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                card.Controls.Add(tl);
                int r = 0;
                Label L(string t) { var l = new Label { Text = t, Dock = DockStyle.Fill, ForeColor = navyDeep, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Margin = new Padding(0, 8, 8, 4) }; return l; }
                void Add(string text, Control c) { tl.RowStyles.Add(new RowStyle(SizeType.AutoSize)); tl.Controls.Add(L(text), 0, r); tl.Controls.Add(c, 1, r); r++; }

                TextBox txtTieuDe = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 4, 0, 4) };
                ComboBox cboPhien = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 4) };
                ComboBox cboHv = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 4) };
                TextBox txtAnh = new TextBox { Dock = DockStyle.Top, Margin = new Padding(0, 4, 0, 4), ReadOnly = true };
                Button btnAnh = new Button { Text = "Chọn ảnh...", Width = 110, Height = 30, FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnAnh, Theme.Neutral, navyDeep);
                FlowLayoutPanel fpAnh = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 36, AutoSize = true }; fpAnh.Controls.Add(txtAnh); fpAnh.Controls.Add(btnAnh); txtAnh.Width = 430;
                TextBox txtNoiDung = new TextBox { Dock = DockStyle.Top, Height = 220, Multiline = true, ScrollBars = ScrollBars.Vertical, Margin = new Padding(0, 4, 0, 4) };
                ComboBox cboTT = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Margin = new Padding(0, 4, 0, 4) };
                cboTT.Items.AddRange(new object[] { "DaDang", "Nhap" }); cboTT.SelectedIndex = 0;

                Add("Tiêu đề *", txtTieuDe);
                Add("Phiên đấu giá", cboPhien);
                Add("Hiện vật đấu giá", cboHv);
                Add("Ảnh đại diện", fpAnh);
                Add("Nội dung bài đăng", txtNoiDung);
                Add("Trạng thái", cboTT);

                LoadPhienToCombo(cboPhien); LoadHienVatToCombo(cboHv);
                btnAnh.Click += (s, e) => { using (var ofd = new OpenFileDialog { Filter = "Ảnh|*.jpg;*.jpeg;*.png;*.bmp" }) { if (ofd.ShowDialog() == DialogResult.OK) txtAnh.Text = ofd.FileName; } };

                FlowLayoutPanel fpBtn = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 52, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
                dlg.Controls.Add(fpBtn);
                Button btnHuy = new Button { Text = "Hủy", Size = new Size(90, 36), FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnHuy, Theme.Neutral, navyDeep); btnHuy.Click += (s, e) => dlg.Close();
                Button btnLuu = new Button { Text = "Đăng bài", Size = new Size(120, 36), FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnLuu, navyMid, Color.White);
                fpBtn.Controls.Add(btnLuu); fpBtn.Controls.Add(btnHuy);

                btnLuu.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtTieuDe.Text)) { MessageBox.Show("Nhập tiêu đề bài đăng."); return; }
                    try
                    {
                        string savedPath = LuuAnhBaiDang(txtAnh.Text);
                        using (var conn = Db.GetConnection())
                        {
                            conn.Open();
                            HeThongService.DamBaoBangBaiDangDauGia(conn);
                            int maNv = HeThongService.MaNhanVienHienTai ?? 0;
                            string sql = @"INSERT INTO BaiDangDauGia (TieuDe, NoiDung, MaPhien, MaHienVat, AnhDaiDien, MaNhanVienTao, NgayDang, TrangThai)
                                           VALUES (@TD,@ND,@MaPhien,@MaHv,@Anh,@MaNV,GETDATE(),@TT)";
                            using (var cmd = new SqlCommand(sql, conn))
                            {
                                cmd.Parameters.AddWithValue("@TD", txtTieuDe.Text.Trim());
                                cmd.Parameters.AddWithValue("@ND", (object)txtNoiDung.Text.Trim() ?? DBNull.Value);
                                object maPhien = (cboPhien.SelectedValue == null || cboPhien.SelectedValue == DBNull.Value) ? (object)DBNull.Value : cboPhien.SelectedValue;
                                object maHv = (cboHv.SelectedValue == null || cboHv.SelectedValue == DBNull.Value) ? (object)DBNull.Value : cboHv.SelectedValue;
                                cmd.Parameters.AddWithValue("@MaPhien", maPhien);
                                cmd.Parameters.AddWithValue("@MaHv", maHv);
                                cmd.Parameters.AddWithValue("@Anh", (object)savedPath ?? DBNull.Value);
                                cmd.Parameters.AddWithValue("@MaNV", maNv > 0 ? (object)maNv : DBNull.Value);
                                cmd.Parameters.AddWithValue("@TT", cboTT.SelectedItem?.ToString() ?? "DaDang");
                                cmd.ExecuteNonQuery();
                            }
                        }
                        dlg.DialogResult = DialogResult.OK; dlg.Close();
                        LoadBaiDang();
                        if (tabs != null && tabs.TabCount > 1) tabs.SelectedIndex = 1;
                        MessageBox.Show("Đã tạo bài đăng đấu giá.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Không tạo được bài đăng:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                };
                dlg.ShowDialog(FindForm());
            }
        }

        private string LuuAnhBaiDang(string sourcePath)
        {
            if (string.IsNullOrWhiteSpace(sourcePath) || !File.Exists(sourcePath)) return null;
            string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads", "AuctionPosts");
            Directory.CreateDirectory(dir);
            string ext = Path.GetExtension(sourcePath);
            string file = $"auction_{DateTime.Now:yyyyMMddHHmmssfff}{ext}";
            string dest = Path.Combine(dir, file);
            File.Copy(sourcePath, dest, true);
            return Path.Combine("Uploads", "AuctionPosts", file);
        }

        private void LoadBaiDang()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    HeThongService.DamBaoBangBaiDangDauGia(conn);
                    if (!BangTonTai(conn, "BaiDangDauGia")) { dgvBaiDang.DataSource = null; return; }
                    bool coPhien = BangTonTai(conn, "PhienDauGia");
                    bool coHv = BangTonTai(conn, "HienVat");
                    bool coNv = BangTonTai(conn, "NhanVien");
                    string sql = $@"
                        SELECT TOP 200 b.MaBaiDang, b.NgayDang, b.TieuDe,
                               {(coHv ? "ISNULL(hv.TenHienVat,N'—')" : "N'—'")} AS TenHienVat,
                               {(coPhien ? "ISNULL(p.TenPhien,N'Đấu giá tiếp theo')" : "N'Đấu giá tiếp theo'")} AS TenPhien,
                               {(coPhien ? "ISNULL(p.TrangThai,N'')" : "N''")} AS TrangThaiPhien,
                               {(coNv ? "ISNULL(nv.HoTen,N'—')" : "N'—'")} AS NguoiDang,
                               ISNULL(b.TrangThai,N'') AS TrangThai, ISNULL(b.NoiDung,N'') AS NoiDung, ISNULL(b.AnhDaiDien,N'') AS AnhDaiDien
                        FROM BaiDangDauGia b
                        {(coHv ? "LEFT JOIN HienVat hv ON b.MaHienVat=hv.MaHienVat" : "")}
                        {(coPhien ? "LEFT JOIN PhienDauGia p ON b.MaPhien=p.MaPhien" : "")}
                        {(coNv ? "LEFT JOIN NhanVien nv ON b.MaNhanVienTao=nv.MaNhanVien" : "")}
                        ORDER BY b.NgayDang DESC, b.MaBaiDang DESC";
                    DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(sql, conn)) da.Fill(dt);
                    dgvBaiDang.DataSource = dt;
                    SetCol(dgvBaiDang, "MaBaiDang", "Mã", 50);
                    SetCol(dgvBaiDang, "NgayDang", "Ngày đăng", 120, "dd/MM/yyyy HH:mm");
                    SetCol(dgvBaiDang, "TieuDe", "Tiêu đề", 260);
                    SetCol(dgvBaiDang, "TenHienVat", "Hiện vật", 180);
                    SetCol(dgvBaiDang, "TenPhien", "Phiên đấu giá", 180);
                    SetCol(dgvBaiDang, "TrangThaiPhien", "TT phiên", 90);
                    SetCol(dgvBaiDang, "NguoiDang", "Người đăng", 140);
                    SetCol(dgvBaiDang, "TrangThai", "Trạng thái", 90);
                    if (dgvBaiDang.Columns.Contains("NoiDung")) dgvBaiDang.Columns["NoiDung"].Visible = false;
                    if (dgvBaiDang.Columns.Contains("AnhDaiDien")) dgvBaiDang.Columns["AnhDaiDien"].Visible = false;
                    lblTongBaiDang.Text = $"{dt.Rows.Count} bài đăng đấu giá — nhấp đúp để xem chi tiết cho khách hàng";
                }
            }
            catch (Exception ex) { lblTongBaiDang.Text = "Không tải được bài đăng: " + ex.Message; }
        }

        private void XemChiTietBaiDang()
        {
            if (dgvBaiDang?.CurrentRow == null) return;
            var row = dgvBaiDang.CurrentRow;
            string tieuDe = row.Cells["TieuDe"].Value?.ToString();
            string noiDung = dgvBaiDang.Columns.Contains("NoiDung") ? row.Cells["NoiDung"].Value?.ToString() : "";
            string anh = dgvBaiDang.Columns.Contains("AnhDaiDien") ? row.Cells["AnhDaiDien"].Value?.ToString() : "";
            string hv = row.Cells["TenHienVat"].Value?.ToString();
            string phien = row.Cells["TenPhien"].Value?.ToString();

            using (var dlg = new Form())
            {
                dlg.Text = "Chi tiết bài đăng đấu giá";
                dlg.Size = new Size(860, 620);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = bgCanvas;
                var pnl = new Panel { Dock = DockStyle.Fill, Padding = new Padding(16), AutoScroll = true, BackColor = surface };
                pnl.Paint += (s, e) => Theme.DrawCardBorder(pnl, e.Graphics, 3, gold);
                dlg.Controls.Add(pnl);
                var pic = new PictureBox { Size = new Size(360, 240), Location = new Point(16, 16), SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.FromArgb(241, 245, 249) };
                try { string p = anh; if (!string.IsNullOrWhiteSpace(p) && !Path.IsPathRooted(p)) p = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, p); if (File.Exists(p)) using (var fs = new FileStream(p, FileMode.Open, FileAccess.Read)) pic.Image = new Bitmap(Image.FromStream(fs)); } catch { }
                pnl.Controls.Add(pic);
                pnl.Controls.Add(new Label { Text = tieuDe, Location = new Point(390, 16), Size = new Size(420, 60), Font = new Font("Segoe UI", 16F, FontStyle.Bold), ForeColor = navyDeep });
                pnl.Controls.Add(new Label { Text = "Hiện vật: " + hv, Location = new Point(392, 86), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Theme.Info });
                pnl.Controls.Add(new Label { Text = "Phiên: " + phien, Location = new Point(392, 112), AutoSize = true, Font = new Font("Segoe UI", 10F), ForeColor = textMuted });
                var txt = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Location = new Point(16, 280), Size = new Size(800, 260), Text = noiDung, Font = new Font("Segoe UI", 10F), BackColor = Color.White };
                pnl.Controls.Add(txt);
                dlg.ShowDialog(FindForm());
            }
        }

        private void DatGia()
        {
            if (!_laKhach) return;
            if (dgvPhien.CurrentRow == null) { MessageBox.Show("Chọn phiên đấu giá."); return; }
            if (!HeThongService.MaTaiKhoanHienTai.HasValue) { MessageBox.Show("Không xác định tài khoản khách hàng."); return; }
            int maPhien = Convert.ToInt32(dgvPhien.CurrentRow.Cells["MaPhien"].Value);
            string trangThai = dgvPhien.CurrentRow.Cells["TrangThai"].Value?.ToString() ?? "";
            decimal giaHienTai = ToDecimal(dgvPhien.CurrentRow.Cells["GiaHienTai"].Value);
            decimal buoc = ToDecimal(dgvPhien.CurrentRow.Cells["BuocGia"].Value);
            decimal minGia = giaHienTai + (buoc > 0 ? buoc : 1000);
            if (!string.Equals(trangThai, "DangMo", StringComparison.OrdinalIgnoreCase))
            { MessageBox.Show("Chỉ có thể trả giá cho phiên đang mở."); return; }
            if (numGiaTra.Value < minGia) { MessageBox.Show($"Giá trả phải >= {minGia:N0}."); return; }

            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "LuotDauGia") || !BangTonTai(conn, "PhienDauGia")) { MessageBox.Show("Thiếu bảng đấu giá."); return; }
                    using (var tran = conn.BeginTransaction())
                    {
                        decimal current = 0; decimal step = 0; string tt = "";
                        using (var cmd = new SqlCommand("SELECT GiaHienTai, BuocGia, TrangThai FROM PhienDauGia WHERE MaPhien=@P", conn, tran))
                        { cmd.Parameters.AddWithValue("@P", maPhien); using (var rd = cmd.ExecuteReader()) { if (!rd.Read()) throw new Exception("Phiên không tồn tại."); current = ToDecimal(rd[0]); step = ToDecimal(rd[1]); tt = rd[2]?.ToString(); } }
                        decimal need = current + (step > 0 ? step : 1000);
                        if (!string.Equals(tt, "DangMo", StringComparison.OrdinalIgnoreCase)) throw new Exception("Phiên không còn mở.");
                        if (numGiaTra.Value < need) throw new Exception($"Giá trả phải >= {need:N0}.");

                        using (var cmd = new SqlCommand("INSERT INTO LuotDauGia (MaPhien, MaTaiKhoanKhach, GiaTra, ThoiGianTra) VALUES (@P,@TK,@Gia,GETDATE())", conn, tran))
                        { cmd.Parameters.AddWithValue("@P", maPhien); cmd.Parameters.AddWithValue("@TK", HeThongService.MaTaiKhoanHienTai.Value); cmd.Parameters.AddWithValue("@Gia", numGiaTra.Value); cmd.ExecuteNonQuery(); }
                        using (var cmd = new SqlCommand("UPDATE PhienDauGia SET GiaHienTai=@Gia, MaKhachThang=@TK WHERE MaPhien=@P", conn, tran))
                        { cmd.Parameters.AddWithValue("@Gia", numGiaTra.Value); cmd.Parameters.AddWithValue("@TK", HeThongService.MaTaiKhoanHienTai.Value); cmd.Parameters.AddWithValue("@P", maPhien); cmd.ExecuteNonQuery(); }
                        tran.Commit();
                    }
                }
                try
                {
                    HeThongService.TaoThongBaoTaiKhoan(HeThongService.MaTaiKhoanHienTai.Value,
                        "Đặt giá đấu giá thành công",
                        $"Bạn đã đặt giá {numGiaTra.Value:N0} cho phiên #{maPhien}. Hệ thống sẽ thông báo khi phiên kết thúc.",
                        "/DauGia/" + maPhien);
                }
                catch { }
                LoadData();
                MessageBox.Show("Đặt giá thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Không đặt được giá:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private static int LayMaTaiKhoanFallback(SqlConnection conn)
        {
            using (var cmd = new SqlCommand("SELECT TOP 1 MaTaiKhoan FROM TaiKhoan WHERE TenDangNhap=@U", conn))
            {
                cmd.Parameters.AddWithValue("@U", HeThongService.TenDangNhapHienTai ?? "");
                object o = cmd.ExecuteScalar(); return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
            }
        }

        private static decimal ToDecimal(object v) { return v == null || v == DBNull.Value ? 0 : Convert.ToDecimal(v); }
        private static DataTable TaoBangRong(string msg) { var dt = new DataTable(); dt.Columns.Add("Thông báo"); dt.Rows.Add(msg); return dt; }
        private static bool BangTonTai(SqlConnection conn, string tableName)
        { using (var cmd = new SqlCommand("SELECT OBJECT_ID(@T,'U')", conn)) { cmd.Parameters.AddWithValue("@T", "dbo." + tableName); object o = cmd.ExecuteScalar(); return o != null && o != DBNull.Value; } }
    }
}