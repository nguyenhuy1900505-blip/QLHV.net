using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcNhatKyHeThong : UserControl
    {
        private TabControl tabs;
        private DataGridView dgvNhatKy, dgvDangNhap;
        private TextBox txtTimKiem, txtTimDangNhap;
        private ComboBox cboHanhDong, cboDoiTuong, cboTrangThaiDn;
        private DateTimePicker dtpTuNgay, dtpDenNgay, dtpDnTu, dtpDnDen;
        private CheckBox chkLocNgay, chkLocNgayDn;
        private Label lblTongSo, lblChiTiet, lblTongDn, lblChiTietDn;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color textPrimary = Theme.Text;
        private readonly Color textMuted = Theme.Muted;

        public UcNhatKyHeThong()
        {
            InitializeComponent();
            TaiDanhSachNhatKy();
            TaiLichSuDangNhap();
        }

        private void InitializeComponent()
        {
            Dock = DockStyle.Fill;
            BackColor = bgCanvas;

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = bgCanvas, Margin = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            Panel hero = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(16, 10, 16, 10), Margin = new Padding(0, 0, 0, 8) };
            hero.Paint += (s, e) => Theme.DrawCardBorder(hero, e.Graphics, 3, gold);
            root.Controls.Add(hero, 0, 0);
            hero.Controls.Add(new Label { Text = "NHẬT KÝ HỆ THỐNG", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = navyDeep, Location = new Point(14, 10) });
            hero.Controls.Add(new Label { Text = "Tách riêng theo dõi: lịch sử đăng nhập và nhật ký thao tác nghiệp vụ/phê duyệt.", AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = textMuted, Location = new Point(14, 36) });

            tabs = new TabControl { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F) };
            root.Controls.Add(tabs, 0, 1);
            tabs.TabPages.Add(TaoTabDangNhap());
            tabs.TabPages.Add(TaoTabNhatKy());
        }

        private TabPage TaoTabNhatKy()
        {
            TabPage page = new TabPage("Nhật ký thao tác") { BackColor = bgCanvas, Padding = new Padding(0) };
            TableLayoutPanel tl = TaoLayoutTab(page);
            Panel filter = TaoPanel(tl, 0, 112);
            BuildFilterNhatKy(filter);
            Panel gridHost = TaoPanel(tl, 1, 0, true);
            dgvNhatKy = TaoGrid();
            dgvNhatKy.CellClick += (s, e) => HienThiChiTiet(dgvNhatKy, lblChiTiet, new[] { "ThoiGian", "NguoiThucHien", "HanhDong", "DoiTuong", "MaDoiTuong", "NoiDung" });
            dgvNhatKy.SelectionChanged += (s, e) => HienThiChiTiet(dgvNhatKy, lblChiTiet, new[] { "ThoiGian", "NguoiThucHien", "HanhDong", "DoiTuong", "MaDoiTuong", "NoiDung" });
            gridHost.Controls.Add(dgvNhatKy);
            Panel bottom = TaoPanel(tl, 2, 72);
            BuildBottom(bottom, out lblTongSo, out lblChiTiet);
            return page;
        }

        private TabPage TaoTabDangNhap()
        {
            TabPage page = new TabPage("Lịch sử đăng nhập") { BackColor = bgCanvas, Padding = new Padding(0) };
            TableLayoutPanel tl = TaoLayoutTab(page);
            Panel filter = TaoPanel(tl, 0, 112);
            BuildFilterDangNhap(filter);
            Panel gridHost = TaoPanel(tl, 1, 0, true);
            dgvDangNhap = TaoGrid();
            dgvDangNhap.CellClick += (s, e) => HienThiChiTietDangNhap();
            dgvDangNhap.SelectionChanged += (s, e) => HienThiChiTietDangNhap();
            gridHost.Controls.Add(dgvDangNhap);
            Panel bottom = TaoPanel(tl, 2, 72);
            BuildBottom(bottom, out lblTongDn, out lblChiTietDn);
            return page;
        }

        private TableLayoutPanel TaoLayoutTab(TabPage page)
        {
            var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = bgCanvas, Margin = new Padding(0) };
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 112F));
            tl.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tl.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            page.Controls.Add(tl);
            return tl;
        }

        private Panel TaoPanel(TableLayoutPanel root, int row, int height, bool fill = false)
        {
            Panel pnl = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0, 0, 0, row < 2 ? 8 : 0), Padding = new Padding(10) };
            if (height > 0 && !fill) pnl.Height = height;
            pnl.Paint += (s, e) => Theme.DrawCardBorder(pnl, e.Graphics);
            root.Controls.Add(pnl, 0, row);
            return pnl;
        }

        private DataGridView TaoGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = surface, BorderStyle = BorderStyle.None,
                ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false
            };
            Theme.StyleGrid(g);
            return g;
        }

        private void BuildBottom(Panel host, out Label lblTotal, out Label lblDetail)
        {
            lblTotal = new Label { Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = navyDeep, Text = "Tổng: 0 bản ghi" };
            lblDetail = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), ForeColor = textMuted, Text = "Chọn một dòng để xem chi tiết.", AutoEllipsis = true };
            host.Controls.Add(lblDetail);
            host.Controls.Add(lblTotal);
            lblDetail.BringToFront();
        }

        private void BuildFilterNhatKy(Panel host)
        {
            int y = 58, x = 10;
            host.Controls.Add(TaoLabel("Từ khóa", x, y - 18));
            txtTimKiem = new TextBox { Location = new Point(x, y), Size = new Size(210, 30), Font = new Font("Segoe UI", 9.5F) };
            txtTimKiem.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; TaiDanhSachNhatKy(); } };
            host.Controls.Add(txtTimKiem); x += 220;
            host.Controls.Add(TaoLabel("Hành động", x, y - 18));
            cboHanhDong = new ComboBox { Location = new Point(x, y), Size = new Size(150, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cboHanhDong.Items.AddRange(new object[] { "Tất cả", "Thêm", "Sửa", "Xóa", "Duyệt phiếu", "Từ chối phiếu", "Đăng nhập", "Khác" });
            cboHanhDong.SelectedIndex = 0; host.Controls.Add(cboHanhDong); x += 160;
            host.Controls.Add(TaoLabel("Đối tượng", x, y - 18));
            cboDoiTuong = new ComboBox { Location = new Point(x, y), Size = new Size(140, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cboDoiTuong.Items.AddRange(new object[] { "Tất cả", "HienVat", "NhanVien", "TaiKhoan", "DonDuyet", "PhieuNhap", "LoaiHienVat", "KhoHienVat", "PhongTrungBay" });
            cboDoiTuong.SelectedIndex = 0; host.Controls.Add(cboDoiTuong); x += 150;
            chkLocNgay = new CheckBox { Text = "Lọc ngày", Location = new Point(x, y + 3), AutoSize = true };
            chkLocNgay.CheckedChanged += (s, e) => { dtpTuNgay.Enabled = dtpDenNgay.Enabled = chkLocNgay.Checked; };
            host.Controls.Add(chkLocNgay); x += 85;
            dtpTuNgay = TaoDate(x, y, DateTime.Today.AddDays(-30)); host.Controls.Add(dtpTuNgay); x += 126;
            dtpDenNgay = TaoDate(x, y, DateTime.Today); host.Controls.Add(dtpDenNgay); x += 132;
            Button btnTim = TaoNut("Tìm", x, y - 1, 70, navyMid, Color.White); btnTim.Click += (s, e) => TaiDanhSachNhatKy(); host.Controls.Add(btnTim);
            Button btnLamMoi = TaoNut("Làm mới", x + 76, y - 1, 80, Color.FromArgb(226, 232, 240), textPrimary);
            btnLamMoi.Click += (s, e) => { txtTimKiem.Clear(); cboHanhDong.SelectedIndex = 0; cboDoiTuong.SelectedIndex = 0; chkLocNgay.Checked = false; dtpTuNgay.Value = DateTime.Today.AddDays(-30); dtpDenNgay.Value = DateTime.Today; TaiDanhSachNhatKy(); };
            host.Controls.Add(btnLamMoi);
            Button btnXuat = TaoNut("Xuất CSV", x + 162, y - 1, 80, Color.FromArgb(146, 108, 43), Color.White); btnXuat.Click += (s, e) => XuatCsv(dgvNhatKy, "NhatKyHeThong"); host.Controls.Add(btnXuat);
        }

        private void BuildFilterDangNhap(Panel host)
        {
            int y = 58, x = 10;
            host.Controls.Add(TaoLabel("Từ khóa", x, y - 18));
            txtTimDangNhap = new TextBox { Location = new Point(x, y), Size = new Size(220, 30), Font = new Font("Segoe UI", 9.5F) };
            txtTimDangNhap.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; TaiLichSuDangNhap(); } };
            host.Controls.Add(txtTimDangNhap); x += 230;
            host.Controls.Add(TaoLabel("Trạng thái", x, y - 18));
            cboTrangThaiDn = new ComboBox { Location = new Point(x, y), Size = new Size(150, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThaiDn.Items.AddRange(new object[] { "Tất cả", "Thành công", "Thất bại" }); cboTrangThaiDn.SelectedIndex = 0; host.Controls.Add(cboTrangThaiDn); x += 160;
            chkLocNgayDn = new CheckBox { Text = "Lọc ngày", Location = new Point(x, y + 3), AutoSize = true };
            chkLocNgayDn.CheckedChanged += (s, e) => { dtpDnTu.Enabled = dtpDnDen.Enabled = chkLocNgayDn.Checked; };
            host.Controls.Add(chkLocNgayDn); x += 85;
            dtpDnTu = TaoDate(x, y, DateTime.Today.AddDays(-30)); host.Controls.Add(dtpDnTu); x += 126;
            dtpDnDen = TaoDate(x, y, DateTime.Today); host.Controls.Add(dtpDnDen); x += 132;
            Button btnTim = TaoNut("Tìm", x, y - 1, 70, navyMid, Color.White); btnTim.Click += (s, e) => TaiLichSuDangNhap(); host.Controls.Add(btnTim);
            Button btnLamMoi = TaoNut("Làm mới", x + 76, y - 1, 80, Color.FromArgb(226, 232, 240), textPrimary);
            btnLamMoi.Click += (s, e) => { txtTimDangNhap.Clear(); cboTrangThaiDn.SelectedIndex = 0; chkLocNgayDn.Checked = false; dtpDnTu.Value = DateTime.Today.AddDays(-30); dtpDnDen.Value = DateTime.Today; TaiLichSuDangNhap(); };
            host.Controls.Add(btnLamMoi);
            Button btnXuat = TaoNut("Xuất CSV", x + 162, y - 1, 80, Color.FromArgb(146, 108, 43), Color.White); btnXuat.Click += (s, e) => XuatCsv(dgvDangNhap, "LichSuDangNhap"); host.Controls.Add(btnXuat);
        }

        private DateTimePicker TaoDate(int x, int y, DateTime value)
        {
            return new DateTimePicker { Location = new Point(x, y), Size = new Size(120, 30), Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", Enabled = false, Font = new Font("Segoe UI", 9F), Value = value };
        }

        private Label TaoLabel(string text, int x, int y)
        {
            return new Label { Text = text, Location = new Point(x, y), AutoSize = true, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = textMuted };
        }

        private Button TaoNut(string text, int x, int y, int w, Color bg, Color fg)
        {
            Button btn = new Button { Text = text, Location = new Point(x, y), Size = new Size(w, 32), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            Theme.StyleButton(btn, bg, fg);
            return btn;
        }

        private void TaiDanhSachNhatKy()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "NhatKyHeThong")) { dgvNhatKy.DataSource = null; lblTongSo.Text = "Bảng NhatKyHeThong chưa tồn tại."; return; }
                    bool coNhanVien = BangTonTai(conn, "NhanVien");
                    string sql = @"
                        SELECT TOP 500 nk.MaNhatKy, nk.ThoiGian,
                            " + (coNhanVien ? "ISNULL(nv.HoTen, N'—')" : "N'—'") + @" AS NguoiThucHien,
                            ISNULL(nk.HanhDong, N'') AS HanhDong, ISNULL(nk.DoiTuong, N'') AS DoiTuong,
                            nk.MaDoiTuong, ISNULL(nk.NoiDung, N'') AS NoiDung
                        FROM NhatKyHeThong nk
                        " + (coNhanVien ? "LEFT JOIN NhanVien nv ON nk.MaNhanVien = nv.MaNhanVien" : "") + " WHERE 1=1";
                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                        sql += " AND (nk.HanhDong LIKE @Kw OR nk.DoiTuong LIKE @Kw OR nk.NoiDung LIKE @Kw OR CAST(ISNULL(nk.MaDoiTuong,0) AS NVARCHAR(20)) LIKE @Kw)";
                    if (cboHanhDong.SelectedIndex > 0)
                    {
                        if (cboHanhDong.SelectedItem.ToString() == "Khác")
                            sql += " AND nk.HanhDong NOT LIKE N'%Thêm%' AND nk.HanhDong NOT LIKE N'%Sửa%' AND nk.HanhDong NOT LIKE N'%Xóa%' AND nk.HanhDong NOT LIKE N'%Duyệt%' AND nk.HanhDong NOT LIKE N'%Từ chối%' AND nk.HanhDong NOT LIKE N'%Đăng nhập%'";
                        else sql += " AND nk.HanhDong LIKE @HanhDong";
                    }
                    if (cboDoiTuong.SelectedIndex > 0) sql += " AND nk.DoiTuong = @DoiTuong";
                    if (chkLocNgay.Checked) sql += " AND nk.ThoiGian >= @TuNgay AND nk.ThoiGian < @DenNgaySau";
                    sql += " ORDER BY nk.ThoiGian DESC, nk.MaNhatKy DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text)) cmd.Parameters.AddWithValue("@Kw", "%" + txtTimKiem.Text.Trim() + "%");
                        if (cboHanhDong.SelectedIndex > 0 && cboHanhDong.SelectedItem.ToString() != "Khác") cmd.Parameters.AddWithValue("@HanhDong", "%" + cboHanhDong.SelectedItem + "%");
                        if (cboDoiTuong.SelectedIndex > 0) cmd.Parameters.AddWithValue("@DoiTuong", cboDoiTuong.SelectedItem.ToString());
                        if (chkLocNgay.Checked) { cmd.Parameters.AddWithValue("@TuNgay", dtpTuNgay.Value.Date); cmd.Parameters.AddWithValue("@DenNgaySau", dtpDenNgay.Value.Date.AddDays(1)); }
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        dgvNhatKy.DataSource = dt;
                        DinhDangNhatKy();
                        lblTongSo.Text = $"Tổng: {dt.Rows.Count} bản ghi" + (dt.Rows.Count >= 500 ? " (500 mới nhất)" : "");
                        HienThiChiTiet(dgvNhatKy, lblChiTiet, new[] { "ThoiGian", "NguoiThucHien", "HanhDong", "DoiTuong", "MaDoiTuong", "NoiDung" });
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Không tải được nhật ký:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void TaiLichSuDangNhap()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "LichSuDangNhap")) { dgvDangNhap.DataSource = null; lblTongDn.Text = "Bảng LichSuDangNhap chưa tồn tại."; return; }
                    bool coTk = BangTonTai(conn, "TaiKhoan");
                    bool coNv = BangTonTai(conn, "NhanVien");
                    string sql = @"
                        SELECT TOP 500 ls.MaLichSu, ls.ThoiGian,
                            " + (coTk ? "ISNULL(tk.TenDangNhap, N'—')" : "N'—'") + @" AS TenDangNhap,
                            " + (coTk && coNv ? "ISNULL(nv.HoTen, N'—')" : "N'—'") + @" AS HoTen,
                            ISNULL(ls.TrangThai, N'') AS TrangThai, ISNULL(ls.DiaChiIP, N'') AS DiaChiIP,
                            ISNULL(ls.GhiChu, N'') AS GhiChu
                        FROM LichSuDangNhap ls
                        " + (coTk ? "LEFT JOIN TaiKhoan tk ON ls.MaTaiKhoan = tk.MaTaiKhoan" : "") + @"
                        " + (coTk && coNv ? "LEFT JOIN NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien" : "") + @"
                        WHERE 1=1";
                    if (!string.IsNullOrWhiteSpace(txtTimDangNhap.Text))
                        sql += " AND (ISNULL(ls.TrangThai,N'') LIKE @Kw OR ISNULL(ls.DiaChiIP,N'') LIKE @Kw OR ISNULL(ls.GhiChu,N'') LIKE @Kw"
                            + (coTk ? " OR ISNULL(tk.TenDangNhap,N'') LIKE @Kw" : "") + (coTk && coNv ? " OR ISNULL(nv.HoTen,N'') LIKE @Kw" : "") + ")";
                    if (cboTrangThaiDn.SelectedIndex > 0) sql += " AND ISNULL(ls.TrangThai,N'') LIKE @TT";
                    if (chkLocNgayDn.Checked) sql += " AND ls.ThoiGian >= @TuNgay AND ls.ThoiGian < @DenNgaySau";
                    sql += " ORDER BY ls.ThoiGian DESC, ls.MaLichSu DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtTimDangNhap.Text)) cmd.Parameters.AddWithValue("@Kw", "%" + txtTimDangNhap.Text.Trim() + "%");
                        if (cboTrangThaiDn.SelectedIndex > 0) cmd.Parameters.AddWithValue("@TT", "%" + cboTrangThaiDn.SelectedItem + "%");
                        if (chkLocNgayDn.Checked) { cmd.Parameters.AddWithValue("@TuNgay", dtpDnTu.Value.Date); cmd.Parameters.AddWithValue("@DenNgaySau", dtpDnDen.Value.Date.AddDays(1)); }
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        dgvDangNhap.DataSource = dt;
                        DinhDangDangNhap();
                        lblTongDn.Text = $"Tổng: {dt.Rows.Count} bản ghi" + (dt.Rows.Count >= 500 ? " (500 mới nhất)" : "");
                        HienThiChiTietDangNhap();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Không tải được lịch sử đăng nhập:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DinhDangNhatKy()
        {
            SetCol(dgvNhatKy, "MaNhatKy", "Mã", 55);
            SetCol(dgvNhatKy, "ThoiGian", "Thời gian", 120, "dd/MM/yyyy HH:mm:ss");
            SetCol(dgvNhatKy, "NguoiThucHien", "Người thực hiện", 130);
            SetCol(dgvNhatKy, "HanhDong", "Hành động", 120);
            SetCol(dgvNhatKy, "DoiTuong", "Đối tượng", 100);
            SetCol(dgvNhatKy, "MaDoiTuong", "Mã ĐT", 65);
            SetCol(dgvNhatKy, "NoiDung", "Nội dung", 320);
        }

        private void DinhDangDangNhap()
        {
            SetCol(dgvDangNhap, "MaLichSu", "Mã", 55);
            SetCol(dgvDangNhap, "ThoiGian", "Thời gian", 130, "dd/MM/yyyy HH:mm:ss");
            SetCol(dgvDangNhap, "TenDangNhap", "Tên đăng nhập", 120);
            SetCol(dgvDangNhap, "HoTen", "Họ tên", 150);
            SetCol(dgvDangNhap, "TrangThai", "Trạng thái", 100);
            SetCol(dgvDangNhap, "DiaChiIP", "Địa chỉ IP", 110);
            SetCol(dgvDangNhap, "GhiChu", "Ghi chú", 220);
        }

        private static void SetCol(DataGridView dgv, string col, string header, int weight, string fmt = null)
        {
            if (!dgv.Columns.Contains(col)) return;
            dgv.Columns[col].HeaderText = header;
            dgv.Columns[col].FillWeight = weight;
            if (fmt != null) dgv.Columns[col].DefaultCellStyle.Format = fmt;
        }

        private void HienThiChiTiet(DataGridView dgv, Label lbl, string[] cols)
        {
            if (dgv.CurrentRow == null || dgv.CurrentRow.Index < 0) { lbl.Text = "Chọn một dòng để xem chi tiết."; return; }
            var row = dgv.CurrentRow;
            string tg = row.Cells["ThoiGian"].Value is DateTime dt ? dt.ToString("dd/MM/yyyy HH:mm:ss") : "";
            lbl.Text = $"[{tg}] {Val(row,"NguoiThucHien")} — {Val(row,"HanhDong")} {Val(row,"DoiTuong")} #{Val(row,"MaDoiTuong")}: {Val(row,"NoiDung")}";
        }

        private void HienThiChiTietDangNhap()
        {
            if (dgvDangNhap.CurrentRow == null || dgvDangNhap.CurrentRow.Index < 0) { lblChiTietDn.Text = "Chọn một dòng để xem chi tiết."; return; }
            var row = dgvDangNhap.CurrentRow;
            string tg = row.Cells["ThoiGian"].Value is DateTime dt ? dt.ToString("dd/MM/yyyy HH:mm:ss") : "";
            lblChiTietDn.Text = $"[{tg}] {Val(row,"TenDangNhap")} ({Val(row,"HoTen")}) — {Val(row,"TrangThai")} — IP: {Val(row,"DiaChiIP")} — {Val(row,"GhiChu")}";
        }

        private static string Val(DataGridViewRow row, string col) { return row.DataGridView.Columns.Contains(col) ? row.Cells[col].Value?.ToString() ?? "" : ""; }

        private void XuatCsv(DataGridView dgv, string prefix)
        {
            if (dgv.Rows.Count == 0) { MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            using (SaveFileDialog sfd = new SaveFileDialog { Title = "Xuất dữ liệu", Filter = "CSV (*.csv)|*.csv", FileName = prefix + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv" })
            {
                if (sfd.ShowDialog() != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder(); sb.Append('\uFEFF');
                    for (int i = 0; i < dgv.Columns.Count; i++) { if (i > 0) sb.Append(','); sb.Append(EscapeCsv(dgv.Columns[i].HeaderText)); }
                    sb.AppendLine();
                    foreach (DataGridViewRow row in dgv.Rows)
                    {
                        if (row.IsNewRow) continue;
                        for (int i = 0; i < dgv.Columns.Count; i++)
                        {
                            if (i > 0) sb.Append(',');
                            object val = row.Cells[i].Value;
                            string text = val == null || val == DBNull.Value ? "" : val.ToString();
                            if (val is DateTime dt) text = dt.ToString("dd/MM/yyyy HH:mm:ss");
                            sb.Append(EscapeCsv(text));
                        }
                        sb.AppendLine();
                    }
                    System.IO.File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Đã xuất file:\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Không xuất được:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
            }
        }

        private static string EscapeCsv(string value)
        {
            if (value == null) return "";
            bool q = value.Contains(",") || value.Contains("\"") || value.Contains("\n") || value.Contains("\r");
            string esc = value.Replace("\"", "\"\"");
            return q ? "\"" + esc + "\"" : esc;
        }

        private static bool BangTonTai(SqlConnection conn, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT OBJECT_ID(@T,'U')", conn))
            {
                cmd.Parameters.AddWithValue("@T", "dbo." + tableName);
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value;
            }
        }
    }
}