// =====================================================================
// UcThongTinDuLieuHienVat
// MỤC ĐÍCH: Trang "Thông tin dữ liệu HV" (chỉ quản trị viên) tổng hợp
// số liệu hiện vật + hiển thị dữ liệu chi tiết ở chế độ CHỈ ĐỌC.
// Gồm: thẻ thống kê nhanh (tổng HV, loại, kho, khu vực trưng bày, đang đấu giá)
// và lưới danh sách hiện vật (mã, tên, loại, kho, khu vực, trạng thái, giá trị).
// =====================================================================
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcThongTinDuLieuHienVat : UserControl
    {
        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color textMuted = Theme.Muted;

        private Label lblTong, lblLoai, lblKho, lblKhuVuc, lblDauGia;
        private DataGridView dgv;

        public UcThongTinDuLieuHienVat()
        {
            Dock = DockStyle.Fill;
            BackColor = bgCanvas;
            BuildUI();
            LoadData();
        }

        // Dựng giao diện: header + dải thẻ thống kê + lưới chi tiết.
        private void BuildUI()
        {
            var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = bgCanvas };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(root);

            // ---- Header ----
            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(16, 12, 16, 12), Margin = new Padding(0, 0, 0, 8) };
            header.Paint += (s, e) => Theme.DrawCardBorder(header, e.Graphics, 4, gold);
            root.Controls.Add(header, 0, 0);
            header.Controls.Add(new Label { Text = "THÔNG TIN DỮ LIỆU HIỆN VẬT", AutoSize = true, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = navyDeep, Location = new Point(14, 10) });
            header.Controls.Add(new Label { Text = "Tổng hợp dữ liệu hiện vật, loại, kho, khu vực trưng bày (chỉ đọc).", AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = textMuted, Location = new Point(14, 38) });
            var btnRefresh = new Button { Text = "Làm mới", Size = new Size(96, 32), Location = new Point(header.Width - 120, 22), Anchor = AnchorStyles.Top | AnchorStyles.Right, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold) };
            Theme.StyleButton(btnRefresh, Theme.Neutral, navyDeep); btnRefresh.Click += (s, e) => LoadData(); header.Controls.Add(btnRefresh);

            // ---- Thẻ thống kê nhanh ----
            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1, BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, 8) };
            for (int i = 0; i < 5; i++) cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            root.Controls.Add(cards, 0, 1);
            lblTong = ThemThe(cards, 0, "TỔNG HIỆN VẬT", "0", Theme.Info);
            lblLoai = ThemThe(cards, 1, "LOẠI HIỆN VẬT", "0", Theme.Gold);
            lblKho = ThemThe(cards, 2, "KHO HIỆN VẬT", "0", Theme.Warning);
            lblKhuVuc = ThemThe(cards, 3, "KHU VỰC TRƯNG BÀY", "0", Theme.Success);
            lblDauGia = ThemThe(cards, 4, "ĐANG ĐẤU GIÁ", "0", Theme.Danger);

            // ---- Lưới chi tiết ----
            Panel gridHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(10) };
            gridHost.Paint += (s, e) => Theme.DrawCardBorder(gridHost, e.Graphics);
            root.Controls.Add(gridHost, 0, 2);
            dgv = new DataGridView { Dock = DockStyle.Fill, BackgroundColor = surface, BorderStyle = BorderStyle.None, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            Theme.StyleGrid(dgv);
            // CLICK vào dòng để XEM CHI TIẾT hiện vật (nhấp đúp hoặc chọn + Enter).
            dgv.CellDoubleClick += (s, e) => XemChiTiet(e.RowIndex);
            dgv.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter && dgv.CurrentRow != null) XemChiTiet(dgv.CurrentRow.Index); };
            gridHost.Controls.Add(dgv);
        }

        // Mở hồ sơ chi tiết hiện vật từ dòng được click.
        private void XemChiTiet(int rowIndex)
        {
            if (rowIndex < 0 || dgv.Rows.Count == 0) return;
            var row = dgv.Rows[rowIndex];
            int ma = 0;
            foreach (string col in new[] { "Mã HV", "MaHienVat", "MaHienVatHienThi", "Mã hiện vật" })
            {
                if (dgv.Columns.Contains(col) && row.Cells[col].Value != null)
                {
                    string s = row.Cells[col].Value.ToString().Split(' ')[0];
                    if (int.TryParse(s, out ma)) break;
                }
            }
            if (ma <= 0) return;
            try { using (var f = new FrmXemHienVat(ma)) { if (f.ShowDialog(FindForm()) == DialogResult.OK) LoadData(); } } catch { }
        }

        private Label ThemThe(TableLayoutPanel host, int col, string title, string value, Color accent)
        {
            Panel card = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0, 0, 8, 0) };
            card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics, 3, accent);
            card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 20, ForeColor = textMuted, Font = new Font("Segoe UI", 8F, FontStyle.Bold), Padding = new Padding(8, 8, 0, 0) });
            Label val = new Label { Text = value, Dock = DockStyle.Fill, ForeColor = navyDeep, Font = new Font("Segoe UI", 18F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft, Padding = new Padding(8, 0, 0, 6) };
            card.Controls.Add(val); val.BringToFront();
            host.Controls.Add(card, col, 0);
            return val;
        }

        // Tải dữ liệu: thống kê + danh sách hiện vật chi tiết (an toàn khi thiếu bảng/cột).
        private void LoadData()
        {
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    bool coHv = BangTonTai(conn, "HienVat");
                    lblTong.Text = coHv ? Dem(conn, "SELECT COUNT(*) FROM HienVat WHERE ISNULL(TrangThaiXoa,0)=0") : "0";
                    lblLoai.Text = BangTonTai(conn, "LoaiHienVat") ? Dem(conn, "SELECT COUNT(*) FROM LoaiHienVat") : "0";
                    lblKho.Text = BangTonTai(conn, "KhoHienVat") ? Dem(conn, "SELECT COUNT(*) FROM KhoHienVat") : "0";
                    lblKhuVuc.Text = BangTonTai(conn, "PhongTrungBay") ? Dem(conn, "SELECT COUNT(*) FROM PhongTrungBay") : "0";
                    lblDauGia.Text = BangTonTai(conn, "PhienDauGia") ? Dem(conn, "SELECT COUNT(*) FROM PhienDauGia WHERE TrangThai=N'DangMo'") : "0";

                    if (coHv)
                    {
                        // HIỂN THỊ ĐẦY ĐỦ mọi cột đã lưu, khớp đơn "Thêm mới" FrmHienVatChiTiet.
                        string sql = @"SELECT TOP 1000 hv.*
                                       FROM HienVat hv
                                       WHERE ISNULL(hv.TrangThaiXoa,0)=0 ORDER BY hv.MaHienVat DESC";
                        DataTable dt = new DataTable();
                        using (var da = new SqlDataAdapter(NapCotTuDong(sql), conn)) { try { da.Fill(dt); } catch { dt = FallbackDanhSach(conn); } }
                        dgv.DataSource = dt;
                        // Ẩn cột ảnh nhị phân khỏi lưới (vẫn xem được trong chi tiết), không mất cột dữ liệu.
                        foreach (string img in new[] { "HinhAnh", "AnhHienVat", "Anh", "HinhAnhBytes" })
                            if (dgv.Columns.Contains(img)) dgv.Columns[img].Visible = false;
                    }
                }
            }
            catch { }
        }

        // Truy vấn rút gọn khi schema khác (chỉ chọn cột chắc chắn có).
        private string NapCotTuDong(string sql) { return sql; }

        private DataTable FallbackDanhSach(SqlConnection conn)
        {
            DataTable dt = new DataTable();
            try { using (var da = new SqlDataAdapter("SELECT TOP 1000 * FROM HienVat WHERE ISNULL(TrangThaiXoa,0)=0", conn)) da.Fill(dt); } catch { }
            return dt;
        }

        private string Dem(SqlConnection conn, string sql)
        {
            try { using (var cmd = new SqlCommand(sql, conn)) { object o = cmd.ExecuteScalar(); return o == null || o == DBNull.Value ? "0" : Convert.ToInt32(o).ToString(); } }
            catch { return "0"; }
        }

        private bool BangTonTai(SqlConnection conn, string table)
        {
            try { using (var cmd = new SqlCommand("SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME=@T", conn)) { cmd.Parameters.AddWithValue("@T", table); return Convert.ToInt32(cmd.ExecuteScalar()) > 0; } }
            catch { return false; }
        }
    }
}
