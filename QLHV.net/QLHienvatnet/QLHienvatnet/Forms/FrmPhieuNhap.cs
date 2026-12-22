using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class FrmPhieuNhap : Form
    {
        private readonly int? _maHienVatMacDinh;
        private readonly bool _choPhepThaoTac;

        private DataGridView dgvPhieuNhap;
        private DataGridView dgvChiTiet;
        private TextBox txtTimKiem;
        private ComboBox cboLocTrangThai;
        private Button btnTim;
        private Button btnLamMoi;
        private Button btnXem;
        private Button btnThem;   // CHỈ nút Thêm phiếu nhập hiện bên ngoài
        private Label lblKpiTong;
        private Label lblKpiChoDuyet;
        private Label lblKpiDaDuyet;
        private Label lblKpiTuChoi;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color borderSubtle = Theme.Border;
        private readonly Color textPrimary = Theme.Text;
        private readonly Color textMuted = Theme.Muted;

        public FrmPhieuNhap(int? maHienVatMacDinh = null, bool choPhepThaoTac = true)
        {
            _maHienVatMacDinh = maHienVatMacDinh;
            _choPhepThaoTac = choPhepThaoTac;
            KhoiTaoGiaoDien();
            Theme.ApplyControlTree(this);
            TaiDanhSachPhieuNhap();
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Phiếu nhập";
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96F, 96F);
            BackColor = bgCanvas;
            Font = new Font("Segoe UI", 9.5F);
            Padding = new Padding(0);

            TableLayoutPanel layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = bgCanvas,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));  // KPI
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));  // Toolbar
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));   // Grid
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));   // Detail
            Controls.Add(layout);

            // KPI row
            Panel pnlKpi = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(0, 0, 0, 10) };
            layout.Controls.Add(pnlKpi, 0, 0);
            BuildKpiRow(pnlKpi);

            // Toolbar
            Panel pnlToolbar = new Panel { Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(0, 0, 0, 10) };
            pnlToolbar.Paint += (s, e) => Theme.DrawCardBorder(pnlToolbar, e.Graphics, 3, gold);
            layout.Controls.Add(pnlToolbar, 0, 1);

            Label lblTim = new Label
            {
                Text = "TỪ KHÓA", Location = new Point(14, 10), AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold), ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblTim);

            txtTimKiem = new TextBox
            {
                Location = new Point(14, 28), Size = new Size(190, 28),
                ForeColor = textPrimary, Font = new Font("Segoe UI", 9.5F)
            };
            txtTimKiem.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) TaiDanhSachPhieuNhap(); };
            pnlToolbar.Controls.Add(txtTimKiem);

            Label lblTt = new Label
            {
                Text = "TRẠNG THÁI", Location = new Point(214, 10), AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold), ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblTt);

            cboLocTrangThai = new ComboBox
            {
                Location = new Point(214, 28), Size = new Size(130, 28),
                DropDownStyle = ComboBoxStyle.DropDownList, ForeColor = textPrimary, Font = new Font("Segoe UI", 9.5F)
            };
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "ChoDuyet", "DaDuyet", "TuChoi" });
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachPhieuNhap();
            pnlToolbar.Controls.Add(cboLocTrangThai);

            FlowLayoutPanel actionFlow = new FlowLayoutPanel
            {
                Dock = DockStyle.Right, Width = 560, FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false, BackColor = Color.Transparent, Padding = new Padding(0, 14, 10, 0)
            };
            pnlToolbar.Controls.Add(actionFlow);

            // CHỈ hiển thị THÊM bên ngoài; XEM + SỬA/XÓA nằm trong phần XEM chi tiết.
            btnThem = TaoNutToolbar("+ Thêm phiếu nhập", 140, Theme.Success, Color.White);
            btnThem.Margin = new Padding(6, 0, 0, 0);
            btnThem.Click += BtnThem_Click;
            actionFlow.Controls.Add(btnThem);

            btnXem = TaoNutToolbar("Xem chi tiết", 100, navyDeep, Color.White);
            btnXem.Margin = new Padding(6, 0, 0, 0);
            btnXem.Click += BtnXem_Click;
            actionFlow.Controls.Add(btnXem);

            btnLamMoi = TaoNutToolbar("Làm mới", 84, Theme.Neutral, textPrimary);
            btnLamMoi.Margin = new Padding(6, 0, 0, 0);
            btnLamMoi.Click += (s, e) => { txtTimKiem.Clear(); cboLocTrangThai.SelectedIndex = 0; TaiDanhSachPhieuNhap(); };
            actionFlow.Controls.Add(btnLamMoi);

            btnTim = TaoNutToolbar("Tìm kiếm", 88, navyMid, Color.White);
            btnTim.Margin = new Padding(6, 0, 0, 0);
            btnTim.Click += (s, e) => TaiDanhSachPhieuNhap();
            actionFlow.Controls.Add(btnTim);

            if (!_choPhepThaoTac)
            {
                btnThem.Enabled = false; btnThem.BackColor = Theme.Neutral; btnThem.ForeColor = Theme.Muted;
            }

            // Grid top
            Panel pnlTopCard = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(12), Margin = new Padding(0, 0, 0, 10) };
            pnlTopCard.Paint += (s, e) => Theme.DrawCardBorder(pnlTopCard, e.Graphics);
            layout.Controls.Add(pnlTopCard, 0, 2);

            Label lblDs = new Label
            {
                Text = "DANH SÁCH PHIẾU NHẬP",
                Dock = DockStyle.Top, Height = 28,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = navyDeep
            };
            pnlTopCard.Controls.Add(lblDs);

            dgvPhieuNhap = TaoGrid();
            dgvPhieuNhap.SelectionChanged += (s, e) => TaiChiTietPhieuDangChon();
            dgvPhieuNhap.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnXem_Click(s, e); };
            dgvPhieuNhap.CellClick += (s, e) => { if (e.RowIndex >= 0) TaiChiTietPhieuDangChon(); }; // click -> chi tiết
            pnlTopCard.Controls.Add(dgvPhieuNhap);
            dgvPhieuNhap.BringToFront();

            // Detail bottom
            Panel pnlBottomCard = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(12), Margin = new Padding(0) };
            pnlBottomCard.Paint += (s, e) => Theme.DrawCardBorder(pnlBottomCard, e.Graphics);
            layout.Controls.Add(pnlBottomCard, 0, 3);

            Label lblCt = new Label
            {
                Text = "CHI TIẾT HIỆN VẬT TRONG PHIẾU",
                Dock = DockStyle.Top, Height = 28,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), ForeColor = navyDeep
            };
            pnlBottomCard.Controls.Add(lblCt);

            dgvChiTiet = TaoGrid();
            pnlBottomCard.Controls.Add(dgvChiTiet);
            dgvChiTiet.BringToFront();
        }

        private void BuildKpiRow(Panel host)
        {
            TableLayoutPanel grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 1,
                Margin = new Padding(0), Padding = new Padding(0), BackColor = Color.Transparent
            };
            for (int i = 0; i < 4; i++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            host.Controls.Add(grid);

            lblKpiTong = TaoKpiCard(grid, 0, "TỔNG PHIẾU NHẬP", "0", Theme.Info, "Tất cả phiếu trong hệ thống");
            lblKpiChoDuyet = TaoKpiCard(grid, 1, "CHỜ DUYỆT", "0", Theme.Warning, "Cần xử lý phê duyệt");
            lblKpiDaDuyet = TaoKpiCard(grid, 2, "ĐÃ DUYỆT", "0", Theme.Success, "Phiếu đã được phê duyệt");
            lblKpiTuChoi = TaoKpiCard(grid, 3, "TỪ CHỐI", "0", Theme.Danger, "Phiếu bị từ chối");
        }

        private Label TaoKpiCard(TableLayoutPanel grid, int col, string title, string value, Color accent, string hint)
        {
            Panel card = new Panel
            {
                Dock = DockStyle.Fill, BackColor = surface,
                Margin = new Padding(col == 0 ? 0 : 6, 0, col == 3 ? 0 : 6, 0)
            };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Theme.DrawCardBorder(card, e.Graphics, 3, accent);
                using (SolidBrush b = new SolidBrush(Color.FromArgb(14, accent)))
                    e.Graphics.FillEllipse(b, card.Width - 62, 12, 48, 48);
            };
            Label lblT = new Label
            {
                Text = title, Location = new Point(14, 12), AutoSize = true,
                Font = new Font("Segoe UI", 7.8F, FontStyle.Bold), ForeColor = textMuted, BackColor = Color.Transparent
            };
            card.Controls.Add(lblT);
            Label lblV = new Label
            {
                Text = value, Location = new Point(12, 30), Size = new Size(160, 34),
                Font = new Font("Segoe UI", 20F, FontStyle.Bold), ForeColor = navyDeep, BackColor = Color.Transparent
            };
            card.Controls.Add(lblV);
            Label lblH = new Label
            {
                Text = hint, Location = new Point(14, 64), Size = new Size(200, 16),
                Font = new Font("Segoe UI", 8F), ForeColor = accent, BackColor = Color.Transparent
            };
            card.Controls.Add(lblH);
            grid.Controls.Add(card, col, 0);
            return lblV;
        }

        private Button TaoNutToolbar(string text, int w, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text, Size = new Size(w, 34), FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            Theme.StyleButton(btn, back, fore);
            return btn;
        }

        private DataGridView TaoGrid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = surface,
                BorderStyle = BorderStyle.FixedSingle,
                GridColor = borderSubtle,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToResizeRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                EnableHeadersVisualStyles = false
            };
            Theme.StyleGrid(g);
            g.RowTemplate.Height = 32;
            return g;
        }

        private Button TaoNut(string text, int x, int y, int w, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(w, 30),
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold), Cursor = Cursors.Hand
            };
            Theme.StyleButton(btn, back, fore);
            return btn;
        }

        private bool LayPhieuDangChon(out string maPhieu, out string soPhieu, out string trangThai)
        {
            maPhieu = null;
            soPhieu = null;
            trangThai = null;

            if (dgvPhieuNhap.CurrentRow == null || !dgvPhieuNhap.Columns.Contains("Mã phiếu"))
                return false;

            object val = dgvPhieuNhap.CurrentRow.Cells["Mã phiếu"].Value;
            if (val == null || val == DBNull.Value)
                return false;

            maPhieu = val.ToString().Trim();
            if (dgvPhieuNhap.Columns.Contains("Số phiếu"))
                soPhieu = dgvPhieuNhap.CurrentRow.Cells["Số phiếu"].Value?.ToString()?.Trim();
            if (dgvPhieuNhap.Columns.Contains("Trạng thái"))
                trangThai = dgvPhieuNhap.CurrentRow.Cells["Trạng thái"].Value?.ToString()?.Trim();

            return !string.IsNullOrWhiteSpace(maPhieu);
        }

        public void TaiDanhSachPhieuNhap()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    var colsPn = LayDanhSachCot(conn, "PhieuNhap");
                    if (colsPn.Count == 0) return;

                    string pkPn = TimCot(colsPn, "MaPhieu", "MaPhieuNhap", "ID");
                    string soPn = TimCot(colsPn, "SoPhieu", "MaPhieuHienThi", "MaHienThi");
                    string ngayPn = TimCot(colsPn, "NgayNhap", "NgayTao", "NgayLap");
                    string ngCol = TimCot(colsPn, "MaNguoiGiao", "NguoiGiao");
                    string nvCol = TimCot(colsPn, "MaNhanVien", "MaNV", "NguoiTiepNhan");
                    string ttCol = TimCot(colsPn, "TrangThaiDuyet", "TrangThai");
                    string gcCol = TimCot(colsPn, "GhiChu", "NoiDung");

                    var selectParts = new List<string>();
                    if (!string.IsNullOrWhiteSpace(pkPn)) selectParts.Add($"pn.[{pkPn}] AS [Mã phiếu]");
                    if (!string.IsNullOrWhiteSpace(soPn)) selectParts.Add($"pn.[{soPn}] AS [Số phiếu]");
                    if (!string.IsNullOrWhiteSpace(ngayPn)) selectParts.Add($"pn.[{ngayPn}] AS [Ngày nhập]");

                    string joinNg = "";
                    if (!string.IsNullOrWhiteSpace(ngCol) && LayDanhSachCot(conn, "NguoiGiao").Count > 0)
                    {
                        var colsNg = LayDanhSachCot(conn, "NguoiGiao");
                        string idNg = TimCot(colsNg, "MaNguoiGiao", "ID", "MaNG");
                        string nameNg = TimCot(colsNg, "HoTen", "TenNguoiGiao", "DonViHienTang", "TenDonVi", "Ten");
                        if (!string.IsNullOrWhiteSpace(idNg) && !string.IsNullOrWhiteSpace(nameNg))
                        {
                            joinNg = $" LEFT JOIN [NguoiGiao] ng ON pn.[{ngCol}] = ng.[{idNg}]";
                            selectParts.Add($"ISNULL(ng.[{nameNg}], CAST(pn.[{ngCol}] AS NVARCHAR(100))) AS [Người giao]");
                        }
                    }

                    string joinNv = "";
                    if (!string.IsNullOrWhiteSpace(nvCol) && LayDanhSachCot(conn, "NhanVien").Count > 0)
                    {
                        var colsNv = LayDanhSachCot(conn, "NhanVien");
                        string idNv = TimCot(colsNv, "MaNhanVien", "MaNV", "ID");
                        string nameNv = TimCot(colsNv, "HoTen", "TenNhanVien", "TenNV");
                        if (!string.IsNullOrWhiteSpace(idNv) && !string.IsNullOrWhiteSpace(nameNv))
                        {
                            joinNv = $" LEFT JOIN [NhanVien] nv ON pn.[{nvCol}] = nv.[{idNv}]";
                            selectParts.Add($"ISNULL(nv.[{nameNv}], CAST(pn.[{nvCol}] AS NVARCHAR(100))) AS [Nhân viên TN]");
                        }
                    }

                    if (!string.IsNullOrWhiteSpace(ttCol)) selectParts.Add($"ISNULL(pn.[{ttCol}], N'ChoDuyet') AS [Trạng thái]");
                    if (!string.IsNullOrWhiteSpace(gcCol)) selectParts.Add($"pn.[{gcCol}] AS [Ghi chú]");

                    string sql = $"SELECT {string.Join(", ", selectParts)} FROM [PhieuNhap] pn{joinNg}{joinNv} WHERE 1 = 1";
                    var cmd = new SqlCommand { Connection = conn };

                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                    {
                        string kwCol = !string.IsNullOrWhiteSpace(soPn) ? $"pn.[{soPn}]" : $"CAST(pn.[{pkPn}] AS NVARCHAR(50))";
                        sql += $" AND ({kwCol} LIKE @Kw" + (!string.IsNullOrWhiteSpace(gcCol) ? $" OR pn.[{gcCol}] LIKE @Kw" : "") + ")";
                        cmd.Parameters.AddWithValue("@Kw", "%" + txtTimKiem.Text.Trim() + "%");
                    }

                    string tt = cboLocTrangThai.SelectedItem?.ToString();
                    if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả" && !string.IsNullOrWhiteSpace(ttCol))
                    {
                        sql += $" AND pn.[{ttCol}] = @TT";
                        cmd.Parameters.AddWithValue("@TT", tt);
                    }

                    if (!string.IsNullOrWhiteSpace(pkPn))
                        sql += $" ORDER BY pn.[{pkPn}] DESC";

                    cmd.CommandText = sql;
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);

                    dgvPhieuNhap.DataSource = dt;
                    DinhDangCotPhieuNhap();
                    CapNhatKpiPhieuNhap();
                    TaiChiTietPhieuDangChon();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách phiếu nhập:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotPhieuNhap()
        {
            if (dgvPhieuNhap == null || dgvPhieuNhap.Columns.Count == 0) return;
            void Set(string col, string header, int w)
            {
                if (!dgvPhieuNhap.Columns.Contains(col)) return;
                dgvPhieuNhap.Columns[col].HeaderText = header;
                dgvPhieuNhap.Columns[col].FillWeight = w;
            }
            Set("Mã phiếu", "Mã phiếu", 80);
            Set("Số phiếu", "Số phiếu", 110);
            Set("Ngày nhập", "Ngày nhập", 100);
            Set("Người giao", "Người giao", 160);
            Set("Nhân viên TN", "Nhân viên tiếp nhận", 150);
            Set("Trạng thái", "Trạng thái", 100);
            Set("Ghi chú", "Ghi chú", 200);
            if (dgvPhieuNhap.Columns.Contains("Ngày nhập"))
                dgvPhieuNhap.Columns["Ngày nhập"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }

        private void CapNhatKpiPhieuNhap()
        {
            if (lblKpiTong == null) return;
            int tong = 0, cho = 0, da = 0, tu = 0;
            if (dgvPhieuNhap?.DataSource is DataTable dt)
            {
                tong = dt.Rows.Count;
                foreach (DataRow r in dt.Rows)
                {
                    string tt = (r.Table.Columns.Contains("Trạng thái") ? r["Trạng thái"]?.ToString() : "") ?? "";
                    tt = tt.Trim();
                    if (string.Equals(tt, "ChoDuyet", StringComparison.OrdinalIgnoreCase) || tt.IndexOf("Chờ", StringComparison.OrdinalIgnoreCase) >= 0) cho++;
                    else if (string.Equals(tt, "DaDuyet", StringComparison.OrdinalIgnoreCase) || tt.IndexOf("Đã duyệt", StringComparison.OrdinalIgnoreCase) >= 0) da++;
                    else if (string.Equals(tt, "TuChoi", StringComparison.OrdinalIgnoreCase) || tt.IndexOf("Từ chối", StringComparison.OrdinalIgnoreCase) >= 0) tu++;
                }
            }
            lblKpiTong.Text = tong.ToString("N0");
            lblKpiChoDuyet.Text = cho.ToString("N0");
            lblKpiDaDuyet.Text = da.ToString("N0");
            lblKpiTuChoi.Text = tu.ToString("N0");
        }

        private void TaiChiTietPhieuDangChon()
        {
            if (!LayPhieuDangChon(out string maPhieu, out _, out _))
            {
                dgvChiTiet.DataSource = null;
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    var colsCt = LayDanhSachCot(conn, "ChiTietPhieuNhap");
                    if (colsCt.Count == 0) return;
                    var colTypesCt = LayKieuDuLieuCot(conn, "ChiTietPhieuNhap");

                    string colMp = TimCot(colsCt, "MaPhieu", "MaPhieuNhap");
                    string colHv = TimCot(colsCt, "MaHienVat", "mahienvat");
                    string colSl = TimCot(colsCt, "SoLuong", "SL");
                    string colDg = TimCot(colsCt, "DonGia", "GiaNhap", "GiaTri");

                    var colsHv = LayDanhSachCot(conn, "HienVat");
                    string pkHv = TimCot(colsHv, "MaHienVat", "mahienvat", "ID");
                    string tenHv = TimCot(colsHv, "TenHienVat", "TenHV");

                    string sql = $"SELECT ct.[{colHv}] AS [Mã HV]" +
                                 (!string.IsNullOrWhiteSpace(tenHv) ? $", hv.[{tenHv}] AS [Tên hiện vật]" : "") +
                                 (!string.IsNullOrWhiteSpace(colSl) ? $", ct.[{colSl}] AS [Số lượng]" : "") +
                                 (!string.IsNullOrWhiteSpace(colDg) ? $", ct.[{colDg}] AS [Đơn giá]" : "") +
                                 $" FROM [ChiTietPhieuNhap] ct" +
                                 (!string.IsNullOrWhiteSpace(pkHv) ? $" LEFT JOIN [HienVat] hv ON ct.[{colHv}] = hv.[{pkHv}]" : "") +
                                 $" WHERE ct.[{colMp}] = @MaPhieu";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaPhieu", EpKieuTheoCot(maPhieu, colTypesCt[colMp]));
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);
                        dgvChiTiet.DataSource = dt;
                    }
                }
            }
            catch
            {
            }
        }

        private void BtnXem_Click(object sender, EventArgs e)
        {
            if (!LayPhieuDangChon(out string maPhieu, out string soPhieu, out _))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để xem.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (DlgPhieuNhap dlg = new DlgPhieuNhap(CheDoPhieu.Xem, maPhieu, soPhieu, _maHienVatMacDinh))
            {
                var r = dlg.ShowDialog(this);
                if (r == DialogResult.OK) TaiDanhSachPhieuNhap();
                if (r == DialogResult.Yes) BtnXoa_Click(sender, e); // Xóa bên trong XEM -> dùng logic hiện có
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            using (DlgPhieuNhap dlg = new DlgPhieuNhap(CheDoPhieu.Them, null, null, _maHienVatMacDinh))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    TaiDanhSachPhieuNhap();
                }
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (!LayPhieuDangChon(out string maPhieu, out string soPhieu, out _))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để sửa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (DlgPhieuNhap dlg = new DlgPhieuNhap(CheDoPhieu.Sua, maPhieu, soPhieu, _maHienVatMacDinh))
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    TaiDanhSachPhieuNhap();
                }
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (!LayPhieuDangChon(out string maPhieu, out string soPhieu, out _))
            {
                MessageBox.Show("Vui lòng chọn một phiếu nhập để đề xuất xóa.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string labelPhieu = !string.IsNullOrWhiteSpace(soPhieu) ? soPhieu : ("#" + maPhieu);
            if (MessageBox.Show($"Gửi yêu cầu duyệt xóa phiếu nhập {labelPhieu}?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            var colsPn = LayDanhSachCot(conn, "PhieuNhap", tran);
                            var typesPn = LayKieuDuLieuCot(conn, "PhieuNhap", tran);
                            string pkPn = TimCot(colsPn, "MaPhieu", "MaPhieuNhap", "ID");
                            string ttCol = TimCot(colsPn, "TrangThaiDuyet", "TrangThai");

                            if (!string.IsNullOrWhiteSpace(pkPn) && !string.IsNullOrWhiteSpace(ttCol))
                            {
                                using (SqlCommand cmd = new SqlCommand($"UPDATE [PhieuNhap] SET [{ttCol}] = N'ChoDuyet' WHERE [{pkPn}] = @Id", conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@Id", EpKieuTheoCot(maPhieu, typesPn[pkPn]));
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            DlgPhieuNhap.TaoDonDuyetKhongTrungStatic(
                                conn, tran,
                                maPhieu,
                                string.IsNullOrWhiteSpace(soPhieu) ? ("PN" + maPhieu.PadLeft(6, '0')) : soPhieu,
                                "XOA",
                                null,
                                $"Đề xuất xóa phiếu nhập {labelPhieu}");

                            tran.Commit();
                            MessageBox.Show($"Đã gửi đơn duyệt xóa phiếu nhập {labelPhieu}.", "Thành công",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                            TaiDanhSachPhieuNhap();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi đơn duyệt xóa phiếu nhập:\n" + ex.Message, "Lỗi giao dịch",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal static HashSet<string> LayDanhSachCot(SqlConnection conn, string tableName, SqlTransaction tran = null)
        {
            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            const string sql = @"
                SELECT COLUMN_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        cols.Add(rd.GetString(0));
                }
            }
            return cols;
        }

        internal static Dictionary<string, string> LayKieuDuLieuCot(SqlConnection conn, string tableName, SqlTransaction tran = null)
        {
            var types = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            const string sql = @"
                SELECT COLUMN_NAME, DATA_TYPE
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        types[rd.GetString(0)] = rd.IsDBNull(1) ? "" : rd.GetString(1);
                }
            }
            return types;
        }

        internal static string TimCot(HashSet<string> cols, params string[] candidates)
        {
            foreach (string c in candidates)
            {
                if (!string.IsNullOrWhiteSpace(c) && cols.Contains(c))
                    return c;
            }
            return null;
        }

        internal static object EpKieuTheoCot(string raw, string dataType)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DBNull.Value;
            string t = (dataType ?? "").Trim().ToLowerInvariant();
            string s = raw.Trim();

            if (t == "int" || t == "smallint" || t == "tinyint")
                return int.TryParse(s, out int v) ? (object)v : DBNull.Value;
            if (t == "bigint")
                return long.TryParse(s, out long v) ? (object)v : DBNull.Value;
            if (t == "decimal" || t == "numeric" || t == "money" || t == "smallmoney" || t == "float" || t == "real")
            {
                string cleaned = s.Replace(".", "").Replace(",", "");
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d1)) return d1;
                if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d2)) return d2;
                return DBNull.Value;
            }
            if (t.Contains("date") || t.Contains("time"))
                return DateTime.TryParse(s, out DateTime dt) ? (object)dt : DBNull.Value;
            if (t == "bit")
            {
                string low = s.ToLowerInvariant();
                if (low == "1" || low == "true") return true;
                if (low == "0" || low == "false") return false;
                return DBNull.Value;
            }
            return s;
        }
    }

    public enum CheDoPhieu
    {
        Xem,
        Them,
        Sua
    }

    public class DlgPhieuNhap : Form
    {
        private readonly CheDoPhieu _cheDo;
        private readonly string _maPhieuSua;
        private readonly string _soPhieuBanDau;
        private readonly int? _maHienVatMacDinh;

        private TextBox txtSoPhieu;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cboNguoiGiao;
        private TextBox txtNhanVienTiepNhan;
        private object _maNhanVienTiepNhan = DBNull.Value;
        private ComboBox cboHienVat;
        private NumericUpDown numSoLuong;
        private NumericUpDown numDonGia;
        private TextBox txtGhiChu;
        private Button btnLuu;
        private Button btnHuy;
        private FlowLayoutPanel pnlButtons;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color borderSubtle = Theme.Border;
        private readonly Color textPrimary = Theme.Text;
        private readonly Color textMuted = Theme.Muted;

        public DlgPhieuNhap(CheDoPhieu cheDo, string maPhieuSua = null, string soPhieuBanDau = null, int? maHienVatMacDinh = null)
        {
            _cheDo = cheDo;
            _maPhieuSua = maPhieuSua;
            _soPhieuBanDau = soPhieuBanDau;
            _maHienVatMacDinh = maHienVatMacDinh;

            KhoiTaoForm();
            TaiDanhMuc();
            if (_cheDo != CheDoPhieu.Them && !string.IsNullOrWhiteSpace(_maPhieuSua))
                NapDuLieuPhieu();
            ApDungCheDo();
        }

        private void KhoiTaoForm()
        {
            Text = _cheDo == CheDoPhieu.Them ? "Thêm phiếu nhập hiện vật"
                 : _cheDo == CheDoPhieu.Sua ? "Sửa phiếu nhập hiện vật"
                 : "Chi tiết phiếu nhập hiện vật";
            Size = new Size(640, 500);
            MinimumSize = new Size(420, 320); // không cố định; to nhỏ linh hoạt
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            BackColor = bgCanvas;
            Font = new Font("Segoe UI", 9.5F);
            AutoScroll = true;
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96F, 96F);

            Panel header = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = navyDeep };
            header.Paint += (s, e) =>
            {
                using (var b = new System.Drawing.Drawing2D.LinearGradientBrush(header.ClientRectangle,
                    navyDeep, Color.FromArgb(34, 58, 94), System.Drawing.Drawing2D.LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(b, header.ClientRectangle);
                using (var br = new SolidBrush(gold)) e.Graphics.FillRectangle(br, 0, header.Height - 3, header.Width, 3);
            };
            Controls.Add(header);

            Label lblH = new Label
            {
                Text = Text.ToUpperInvariant(),
                Location = new Point(20, 12), AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White, BackColor = Color.Transparent
            };
            header.Controls.Add(lblH);
            Label lblSub = new Label
            {
                Text = _cheDo == CheDoPhieu.Xem ? "Xem thông tin phiếu và chi tiết hiện vật" : "Nhập đầy đủ thông tin để tạo hoặc cập nhật phiếu nhập",
                Location = new Point(20, 38), AutoSize = true,
                Font = new Font("Segoe UI", 8.8F), ForeColor = Color.FromArgb(190, 205, 225), BackColor = Color.Transparent
            };
            header.Controls.Add(lblSub);

            Panel card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(20, 18, 20, 16),
                Margin = new Padding(14, 12, 14, 14)
            };
            card.Paint += (s, e) => Theme.DrawCardBorder(card, e.Graphics);
            Controls.Add(card);
            card.BringToFront();

            TableLayoutPanel form = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 4,
                RowCount = 7,
                BackColor = Color.Transparent
            };
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 90F));
            form.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < 7; i++) form.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            card.Controls.Add(form);

            txtSoPhieu = ThemText(form, "Số phiếu", 0, 0, 3);
            txtSoPhieu.ReadOnly = true;
            txtSoPhieu.BackColor = Theme.SurfaceSoft;
            txtSoPhieu.Text = !string.IsNullOrWhiteSpace(_soPhieuBanDau) ? _soPhieuBanDau : "PN" + DateTime.Now.ToString("yyMMddHHmmss");

            dtpNgayNhap = ThemDate(form, "Ngày nhập (*)", 1, 0, 1);
            dtpNgayNhap.Value = DateTime.Now;
            form.Controls.Add(new Label { Text = "", AutoSize = true }, 2, 1);
            form.Controls.Add(new Label { Text = "", AutoSize = true }, 3, 1);

            cboNguoiGiao = ThemCombo(form, "Người giao (*)", 2, 0, 3);
            txtNhanVienTiepNhan = ThemText(form, "Nhân viên TN", 3, 0, 3);
            txtNhanVienTiepNhan.ReadOnly = true;
            txtNhanVienTiepNhan.BackColor = Theme.SurfaceSoft;
            cboHienVat = ThemCombo(form, "Hiện vật (*)", 4, 0, 3);

            numSoLuong = ThemNum(form, "Số lượng", 5, 0);
            numDonGia = ThemNum(form, "Đơn giá", 5, 2);

            txtGhiChu = ThemText(form, "Ghi chú", 6, 0, 3);
            txtGhiChu.Multiline = true;
            txtGhiChu.Height = 64;
            txtGhiChu.ScrollBars = ScrollBars.Vertical;

            pnlButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 52,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 8, 0, 0)
            };
            card.Controls.Add(pnlButtons);

            btnHuy = new Button
            {
                Text = _cheDo == CheDoPhieu.Xem ? "Đóng" : "Hủy",
                Size = new Size(96, 36), FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(8, 0, 0, 0)
            };
            Theme.StyleButton(btnHuy, Theme.Neutral, textPrimary);
            btnHuy.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnlButtons.Controls.Add(btnHuy);

            btnLuu = new Button
            {
                Text = _cheDo == CheDoPhieu.Sua ? "Lưu & gửi duyệt" : "Lưu phiếu nhập",
                Size = new Size(160, 36), FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Cursor = Cursors.Hand, Margin = new Padding(0)
            };
            Theme.StyleButton(btnLuu, navyMid, Color.White);
            btnLuu.Click += BtnLuu_Click;
            pnlButtons.Controls.Add(btnLuu);
        }

        private void ApDungCheDo()
        {
            bool chiXem = _cheDo == CheDoPhieu.Xem;
            dtpNgayNhap.Enabled = !chiXem;
            cboNguoiGiao.Enabled = !chiXem;
            cboHienVat.Enabled = !chiXem;
            numSoLuong.Enabled = !chiXem;
            numDonGia.Enabled = !chiXem;
            txtGhiChu.ReadOnly = chiXem;
            btnLuu.Visible = !chiXem;

            // Trong phần XEM: hiện SỬA + XÓA (không ở bên ngoài). 
            if (chiXem)
            {
                var btnSua = new Button { Text = "Sửa", Size = new Size(96, 36), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(8, 0, 0, 0) };
                Theme.StyleButton(btnSua, Theme.Warning, Color.White);
                btnSua.Click += (s, e) =>
                {
                    using (var f = new DlgPhieuNhap(CheDoPhieu.Sua, _maPhieuSua, _soPhieuBanDau, _maHienVatMacDinh))
                        if (f.ShowDialog(this) == DialogResult.OK) { DialogResult = DialogResult.OK; Close(); }
                };
                pnlButtons.Controls.Add(btnSua);

                var btnXoa = new Button { Text = "Xóa", Size = new Size(96, 36), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Margin = new Padding(8, 0, 0, 0) };
                Theme.StyleButton(btnXoa, Theme.Danger, Color.White);
                btnXoa.Click += (s, e) =>
                {
                    if (MessageBox.Show("Xóa/gửi duyệt xóa phiếu nhập này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    { DialogResult = DialogResult.Yes; Close(); }
                };
                pnlButtons.Controls.Add(btnXoa);
            }
        }

        private Label TaoLabel(string text)
        {
            return new Label
            {
                Text = text, AutoSize = true, Anchor = AnchorStyles.Left,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = textPrimary,
                Margin = new Padding(0, 8, 8, 4)
            };
        }

        private TextBox ThemText(TableLayoutPanel form, string lbl, int row, int col, int colSpan)
        {
            form.Controls.Add(TaoLabel(lbl), col, row);
            var tb = new TextBox { Dock = DockStyle.Top, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 4, col + colSpan >= 4 ? 0 : 12, 4) };
            form.Controls.Add(tb, col + 1, row);
            form.SetColumnSpan(tb, colSpan);
            return tb;
        }

        private ComboBox ThemCombo(TableLayoutPanel form, string lbl, int row, int col, int colSpan)
        {
            form.Controls.Add(TaoLabel(lbl), col, row);
            var cb = new ComboBox { Dock = DockStyle.Top, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 4, col + colSpan >= 4 ? 0 : 12, 4) };
            form.Controls.Add(cb, col + 1, row);
            form.SetColumnSpan(cb, colSpan);
            return cb;
        }

        private DateTimePicker ThemDate(TableLayoutPanel form, string lbl, int row, int col, int colSpan)
        {
            form.Controls.Add(TaoLabel(lbl), col, row);
            var dtp = new DateTimePicker { Dock = DockStyle.Top, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 4, 12, 4) };
            form.Controls.Add(dtp, col + 1, row);
            form.SetColumnSpan(dtp, colSpan);
            return dtp;
        }

        private NumericUpDown ThemNum(TableLayoutPanel form, string lbl, int row, int col)
        {
            form.Controls.Add(TaoLabel(lbl), col, row);
            var num = new NumericUpDown { Dock = DockStyle.Top, Minimum = 0, Maximum = 999999999999, ThousandsSeparator = true, Font = new Font("Segoe UI", 9.5F), Margin = new Padding(0, 4, col == 0 ? 12 : 0, 4) };
            if (lbl.Contains("Số lượng")) { num.Minimum = 1; num.Maximum = 99999; num.Value = 1; }
            form.Controls.Add(num, col + 1, row);
            return num;
        }

        private void TaiDanhMuc()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    var colsNg = FrmPhieuNhap.LayDanhSachCot(conn, "NguoiGiao");
                    if (colsNg.Count > 0)
                    {
                        string idNg = FrmPhieuNhap.TimCot(colsNg, "MaNguoiGiao", "ID", "MaNG");
                        string nameNg = FrmPhieuNhap.TimCot(colsNg, "HoTen", "TenNguoiGiao", "DonViHienTang", "TenDonVi", "Ten");
                        DataTable dtNg = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter($"SELECT [{idNg}], [{nameNg}] FROM [NguoiGiao]", conn))
                            da.Fill(dtNg);
                        cboNguoiGiao.DisplayMember = nameNg;
                        cboNguoiGiao.ValueMember = idNg;
                        cboNguoiGiao.DataSource = dtNg;
                    }

                    var colsHv = FrmPhieuNhap.LayDanhSachCot(conn, "HienVat");
                    if (colsHv.Count > 0)
                    {
                        string idHv = FrmPhieuNhap.TimCot(colsHv, "MaHienVat", "mahienvat", "ID");
                        string nameHv = FrmPhieuNhap.TimCot(colsHv, "TenHienVat", "TenHV");
                        DataTable dtHv = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter($"SELECT [{idHv}], [{nameHv}] FROM [HienVat] WHERE ISNULL(TrangThaiXoa, 0) = 0 ORDER BY [{idHv}] DESC", conn))
                            da.Fill(dtHv);
                        cboHienVat.DisplayMember = nameHv;
                        cboHienVat.ValueMember = idHv;
                        cboHienVat.DataSource = dtHv;

                        if (_maHienVatMacDinh.HasValue)
                            cboHienVat.SelectedValue = _maHienVatMacDinh.Value;
                    }

                    txtNhanVienTiepNhan.Text = LayNhanVienTiepNhan(conn, out _maNhanVienTiepNhan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục phiếu nhập:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void NapDuLieuPhieu()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    var colsPn = FrmPhieuNhap.LayDanhSachCot(conn, "PhieuNhap");
                    var typesPn = FrmPhieuNhap.LayKieuDuLieuCot(conn, "PhieuNhap");
                    string pkPn = FrmPhieuNhap.TimCot(colsPn, "MaPhieu", "MaPhieuNhap", "ID");
                    string soPn = FrmPhieuNhap.TimCot(colsPn, "SoPhieu", "MaPhieuHienThi", "MaHienThi");
                    string ngayPn = FrmPhieuNhap.TimCot(colsPn, "NgayNhap", "NgayTao", "NgayLap");
                    string ngCol = FrmPhieuNhap.TimCot(colsPn, "MaNguoiGiao", "NguoiGiao");
                    string gcCol = FrmPhieuNhap.TimCot(colsPn, "GhiChu", "NoiDung");

                    using (SqlCommand cmd = new SqlCommand($"SELECT * FROM [PhieuNhap] WHERE [{pkPn}] = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", FrmPhieuNhap.EpKieuTheoCot(_maPhieuSua, typesPn[pkPn]));
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                if (!string.IsNullOrWhiteSpace(soPn) && colsPn.Contains(soPn) && rd[soPn] != DBNull.Value)
                                    txtSoPhieu.Text = rd[soPn].ToString().Trim();
                                if (!string.IsNullOrWhiteSpace(ngayPn) && colsPn.Contains(ngayPn) && rd[ngayPn] != DBNull.Value && DateTime.TryParse(rd[ngayPn].ToString(), out DateTime d))
                                    dtpNgayNhap.Value = d;
                                if (!string.IsNullOrWhiteSpace(ngCol) && colsPn.Contains(ngCol) && rd[ngCol] != DBNull.Value)
                                    cboNguoiGiao.SelectedValue = rd[ngCol];
                                if (!string.IsNullOrWhiteSpace(gcCol) && colsPn.Contains(gcCol) && rd[gcCol] != DBNull.Value)
                                    txtGhiChu.Text = rd[gcCol].ToString();
                            }
                        }
                    }

                    var colsCt = FrmPhieuNhap.LayDanhSachCot(conn, "ChiTietPhieuNhap");
                    if (colsCt.Count > 0)
                    {
                        var typesCt = FrmPhieuNhap.LayKieuDuLieuCot(conn, "ChiTietPhieuNhap");
                        string colMp = FrmPhieuNhap.TimCot(colsCt, "MaPhieu", "MaPhieuNhap");
                        string colHv = FrmPhieuNhap.TimCot(colsCt, "MaHienVat", "mahienvat");
                        string colSl = FrmPhieuNhap.TimCot(colsCt, "SoLuong", "SL");
                        string colDg = FrmPhieuNhap.TimCot(colsCt, "DonGia", "GiaNhap", "GiaTri");

                        using (SqlCommand cmdCt = new SqlCommand($"SELECT TOP 1 * FROM [ChiTietPhieuNhap] WHERE [{colMp}] = @Mp", conn))
                        {
                            cmdCt.Parameters.AddWithValue("@Mp", FrmPhieuNhap.EpKieuTheoCot(_maPhieuSua, typesCt[colMp]));
                            using (SqlDataReader rdCt = cmdCt.ExecuteReader())
                            {
                                if (rdCt.Read())
                                {
                                    if (!string.IsNullOrWhiteSpace(colHv) && rdCt[colHv] != DBNull.Value)
                                        cboHienVat.SelectedValue = rdCt[colHv];
                                    if (!string.IsNullOrWhiteSpace(colSl) && rdCt[colSl] != DBNull.Value && decimal.TryParse(rdCt[colSl].ToString(), out decimal sl))
                                        numSoLuong.Value = Math.Max(numSoLuong.Minimum, Math.Min(numSoLuong.Maximum, sl));
                                    if (!string.IsNullOrWhiteSpace(colDg) && rdCt[colDg] != DBNull.Value && decimal.TryParse(rdCt[colDg].ToString(), out decimal dg))
                                        numDonGia.Value = Math.Max(numDonGia.Minimum, Math.Min(numDonGia.Maximum, dg));
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được chi tiết phiếu nhập:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private string LayNhanVienTiepNhan(SqlConnection conn, out object maNvVal)
        {
            maNvVal = DBNull.Value;
            string tenDn = HeThongService.TenDangNhapHienTai ?? "";
            int? maNvHienTai = HeThongService.MaNhanVienHienTai;

            try
            {
                var colsNv = FrmPhieuNhap.LayDanhSachCot(conn, "NhanVien");
                string idNv = FrmPhieuNhap.TimCot(colsNv, "MaNhanVien", "MaNV", "ID");
                string nameNv = FrmPhieuNhap.TimCot(colsNv, "HoTen", "TenNhanVien", "TenNV");

                if (maNvHienTai.HasValue && maNvHienTai.Value > 0 && !string.IsNullOrWhiteSpace(idNv))
                {
                    using (SqlCommand cmd = new SqlCommand(
                        $"SELECT TOP 1 [{idNv}]" + (!string.IsNullOrWhiteSpace(nameNv) ? $", [{nameNv}]" : "") +
                        $" FROM [NhanVien] WHERE [{idNv}] = @MaNv", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNv", maNvHienTai.Value);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                maNvVal = rd[0];
                                string hoTen = rd.FieldCount > 1 && rd[1] != DBNull.Value ? rd[1].ToString().Trim() : "";
                                if (!string.IsNullOrWhiteSpace(hoTen) && !string.IsNullOrWhiteSpace(tenDn)) return $"{hoTen} ({tenDn})";
                                if (!string.IsNullOrWhiteSpace(hoTen)) return hoTen;
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            return !string.IsNullOrWhiteSpace(tenDn) ? tenDn : "Nhân viên tiếp nhận";
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (_cheDo == CheDoPhieu.Xem) return;

            if (cboNguoiGiao.SelectedValue == null || cboNguoiGiao.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn Người giao.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboHienVat.SelectedValue == null || cboHienVat.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn Hiện vật.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnLuu.Enabled = false;
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            string maHv = cboHienVat.SelectedValue.ToString();
                            if (_cheDo == CheDoPhieu.Them)
                            {
                                string maPhieu = TaoPhieuNhap(conn, tran);
                                GhiChiTietPhieuNhap(conn, tran, maPhieu, maHv, thayTheChiTiet: false);
                                TaoDonDuyetKhongTrungStatic(conn, tran, maPhieu, txtSoPhieu.Text.Trim(), "THEM", maHv,
                                    $"Người giao: {cboNguoiGiao.Text.Trim()} | Nhân viên TN: {txtNhanVienTiepNhan.Text.Trim()}");
                                MessageBox.Show($"Đã lưu phiếu nhập #{maPhieu} và tạo đơn duyệt.", "Thành công",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                CapNhatPhieuNhap(conn, tran, _maPhieuSua);
                                GhiChiTietPhieuNhap(conn, tran, _maPhieuSua, maHv, thayTheChiTiet: true);
                                TaoDonDuyetKhongTrungStatic(conn, tran, _maPhieuSua, txtSoPhieu.Text.Trim(), "SUA", maHv,
                                    $"Cập nhật phiếu nhập #{_maPhieuSua} ({txtSoPhieu.Text.Trim()}) - {cboHienVat.Text.Trim()}");
                                MessageBox.Show($"Đã cập nhật phiếu nhập #{_maPhieuSua} và tạo đơn duyệt.", "Thành công",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }

                            tran.Commit();
                            DialogResult = DialogResult.OK;
                            Close();
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu phiếu nhập:\n" + ex.Message, "Lỗi giao dịch",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLuu.Enabled = true;
            }
        }

        private string TaoPhieuNhap(SqlConnection conn, SqlTransaction tran)
        {
            var cols = FrmPhieuNhap.LayDanhSachCot(conn, "PhieuNhap", tran);
            var colTypes = FrmPhieuNhap.LayKieuDuLieuCot(conn, "PhieuNhap", tran);
            var data = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            string colNgay = FrmPhieuNhap.TimCot(cols, "NgayNhap", "NgayTao", "NgayLap");
            if (!string.IsNullOrWhiteSpace(colNgay)) data[colNgay] = dtpNgayNhap.Value.Date;

            string colNg = FrmPhieuNhap.TimCot(cols, "MaNguoiGiao", "NguoiGiao");
            if (!string.IsNullOrWhiteSpace(colNg)) data[colNg] = FrmPhieuNhap.EpKieuTheoCot(cboNguoiGiao.SelectedValue.ToString(), colTypes[colNg]);

            string colNv = FrmPhieuNhap.TimCot(cols, "MaNhanVien", "MaNV", "NguoiTiepNhan");
            if (!string.IsNullOrWhiteSpace(colNv) && _maNhanVienTiepNhan != null && _maNhanVienTiepNhan != DBNull.Value)
                data[colNv] = FrmPhieuNhap.EpKieuTheoCot(_maNhanVienTiepNhan.ToString(), colTypes[colNv]);

            string colGc = FrmPhieuNhap.TimCot(cols, "GhiChu", "NoiDung");
            if (!string.IsNullOrWhiteSpace(colGc)) data[colGc] = txtGhiChu.Text.Trim();

            string colTt = FrmPhieuNhap.TimCot(cols, "TrangThaiDuyet", "TrangThai");
            if (!string.IsNullOrWhiteSpace(colTt)) data[colTt] = "ChoDuyet";

            string pk = FrmPhieuNhap.TimCot(cols, "MaPhieu", "MaPhieuNhap", "ID");
            var insCols = new List<string>();
            var insParams = new List<string>();
            using (SqlCommand cmd = new SqlCommand { Connection = conn, Transaction = tran })
            {
                int i = 0;
                foreach (var kv in data)
                {
                    if (!string.IsNullOrWhiteSpace(pk) && string.Equals(kv.Key, pk, StringComparison.OrdinalIgnoreCase)) continue;
                    string pName = "@P" + (i++);
                    insCols.Add($"[{kv.Key}]");
                    insParams.Add(pName);
                    cmd.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                }

                cmd.CommandText = $"INSERT INTO [PhieuNhap] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)}); SELECT SCOPE_IDENTITY();";
                object newId = cmd.ExecuteScalar();
                if (newId == null || newId == DBNull.Value)
                    throw new InvalidOperationException("Không lấy được MaPhieu vừa tạo.");

                string maPhieu = Convert.ToInt64(newId).ToString(CultureInfo.InvariantCulture);
                string colSo = FrmPhieuNhap.TimCot(cols, "SoPhieu", "MaPhieuHienThi", "MaHienThi");
                if (!string.IsNullOrWhiteSpace(colSo) && !string.IsNullOrWhiteSpace(pk))
                {
                    object pkParam = FrmPhieuNhap.EpKieuTheoCot(maPhieu, colTypes[pk]);
                    using (SqlCommand cmdChk = new SqlCommand($"SELECT [{colSo}] FROM [PhieuNhap] WHERE [{pk}] = @Id", conn, tran))
                    {
                        cmdChk.Parameters.AddWithValue("@Id", pkParam);
                        object cur = cmdChk.ExecuteScalar();
                        if (cur == null || cur == DBNull.Value || string.IsNullOrWhiteSpace(cur.ToString()))
                        {
                            string so = "PN" + maPhieu.PadLeft(6, '0');
                            using (SqlCommand cmdUpd = new SqlCommand($"UPDATE [PhieuNhap] SET [{colSo}] = @So WHERE [{pk}] = @Id", conn, tran))
                            {
                                cmdUpd.Parameters.AddWithValue("@So", so);
                                cmdUpd.Parameters.AddWithValue("@Id", pkParam);
                                cmdUpd.ExecuteNonQuery();
                            }
                            txtSoPhieu.Text = so;
                        }
                        else
                        {
                            txtSoPhieu.Text = cur.ToString().Trim();
                        }
                    }
                }
                return maPhieu;
            }
        }

        private void CapNhatPhieuNhap(SqlConnection conn, SqlTransaction tran, string maPhieu)
        {
            var cols = FrmPhieuNhap.LayDanhSachCot(conn, "PhieuNhap", tran);
            var colTypes = FrmPhieuNhap.LayKieuDuLieuCot(conn, "PhieuNhap", tran);
            string pk = FrmPhieuNhap.TimCot(cols, "MaPhieu", "MaPhieuNhap", "ID");
            if (string.IsNullOrWhiteSpace(pk)) return;

            var sets = new List<string>();
            using (SqlCommand cmd = new SqlCommand { Connection = conn, Transaction = tran })
            {
                string colNgay = FrmPhieuNhap.TimCot(cols, "NgayNhap", "NgayTao", "NgayLap");
                if (!string.IsNullOrWhiteSpace(colNgay))
                {
                    sets.Add($"[{colNgay}] = @Ngay");
                    cmd.Parameters.AddWithValue("@Ngay", dtpNgayNhap.Value.Date);
                }

                string colNg = FrmPhieuNhap.TimCot(cols, "MaNguoiGiao", "NguoiGiao");
                if (!string.IsNullOrWhiteSpace(colNg))
                {
                    sets.Add($"[{colNg}] = @Ng");
                    cmd.Parameters.AddWithValue("@Ng", FrmPhieuNhap.EpKieuTheoCot(cboNguoiGiao.SelectedValue.ToString(), colTypes[colNg]));
                }

                string colGc = FrmPhieuNhap.TimCot(cols, "GhiChu", "NoiDung");
                if (!string.IsNullOrWhiteSpace(colGc))
                {
                    sets.Add($"[{colGc}] = @Gc");
                    cmd.Parameters.AddWithValue("@Gc", txtGhiChu.Text.Trim());
                }

                string colTt = FrmPhieuNhap.TimCot(cols, "TrangThaiDuyet", "TrangThai");
                if (!string.IsNullOrWhiteSpace(colTt))
                {
                    sets.Add($"[{colTt}] = @Tt");
                    cmd.Parameters.AddWithValue("@Tt", "ChoDuyet");
                }

                if (sets.Count == 0) return;
                cmd.Parameters.AddWithValue("@Id", FrmPhieuNhap.EpKieuTheoCot(maPhieu, colTypes[pk]));
                cmd.CommandText = $"UPDATE [PhieuNhap] SET {string.Join(", ", sets)} WHERE [{pk}] = @Id";
                cmd.ExecuteNonQuery();
            }
        }

        private void GhiChiTietPhieuNhap(SqlConnection conn, SqlTransaction tran, string maPhieu, string maHv, bool thayTheChiTiet)
        {
            var cols = FrmPhieuNhap.LayDanhSachCot(conn, "ChiTietPhieuNhap", tran);
            if (cols.Count == 0) return;
            var colTypes = FrmPhieuNhap.LayKieuDuLieuCot(conn, "ChiTietPhieuNhap", tran);

            string colMp = FrmPhieuNhap.TimCot(cols, "MaPhieu", "MaPhieuNhap");
            string colHv = FrmPhieuNhap.TimCot(cols, "MaHienVat", "mahienvat");

            if (thayTheChiTiet && !string.IsNullOrWhiteSpace(colMp))
            {
                using (SqlCommand cmdDel = new SqlCommand($"DELETE FROM [ChiTietPhieuNhap] WHERE [{colMp}] = @Mp", conn, tran))
                {
                    cmdDel.Parameters.AddWithValue("@Mp", FrmPhieuNhap.EpKieuTheoCot(maPhieu, colTypes[colMp]));
                    cmdDel.ExecuteNonQuery();
                }
            }

            var insCols = new List<string> { $"[{colMp}]", $"[{colHv}]" };
            var insParams = new List<string> { "@MaPhieu", "@MaHv" };
            var sqlParams = new List<SqlParameter>
            {
                new SqlParameter("@MaPhieu", FrmPhieuNhap.EpKieuTheoCot(maPhieu, colTypes[colMp])),
                new SqlParameter("@MaHv", FrmPhieuNhap.EpKieuTheoCot(maHv, colTypes[colHv]))
            };

            string colSl = FrmPhieuNhap.TimCot(cols, "SoLuong", "SL");
            if (!string.IsNullOrWhiteSpace(colSl))
            {
                insCols.Add($"[{colSl}]");
                insParams.Add("@Sl");
                sqlParams.Add(new SqlParameter("@Sl", FrmPhieuNhap.EpKieuTheoCot(numSoLuong.Value.ToString(CultureInfo.InvariantCulture), colTypes[colSl])));
            }

            string colDg = FrmPhieuNhap.TimCot(cols, "DonGia", "GiaNhap", "GiaTri");
            if (!string.IsNullOrWhiteSpace(colDg))
            {
                insCols.Add($"[{colDg}]");
                insParams.Add("@Dg");
                sqlParams.Add(new SqlParameter("@Dg", FrmPhieuNhap.EpKieuTheoCot(numDonGia.Value.ToString(CultureInfo.InvariantCulture), colTypes[colDg])));
            }

            string sql = $"INSERT INTO [ChiTietPhieuNhap] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)})";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                foreach (SqlParameter p in sqlParams) cmd.Parameters.Add(p);
                cmd.ExecuteNonQuery();
            }
        }

        internal static void TaoDonDuyetKhongTrungStatic(
            SqlConnection conn,
            SqlTransaction tran,
            string maPhieu,
            string soPhieu,
            string hanhDong,
            string maHv,
            string noiDung)
        {
            var cols = FrmPhieuNhap.LayDanhSachCot(conn, "DonDuyet", tran);
            if (cols.Count == 0) return;
            var colTypes = FrmPhieuNhap.LayKieuDuLieuCot(conn, "DonDuyet", tran);

            string maDtCol = FrmPhieuNhap.TimCot(cols, "MaDoiTuong", "MaPhieu", "MaPhieuNhap", "SoPhieu");
            string ttCol = FrmPhieuNhap.TimCot(cols, "TrangThaiDuyet", "TrangThai");
            string hdCol = FrmPhieuNhap.TimCot(cols, "HanhDong", "LoaiDon");

            if (!string.IsNullOrWhiteSpace(maDtCol))
            {
                string chkSql = $"SELECT COUNT(*) FROM [DonDuyet] WHERE [{maDtCol}] = @MaDT";
                if (!string.IsNullOrWhiteSpace(ttCol))
                    chkSql += $" AND ([{ttCol}] IN (N'ChoDuyet', N'Chờ duyệt', N'CHO_DUYET') OR [{ttCol}] IS NULL)";
                if (!string.IsNullOrWhiteSpace(hdCol))
                    chkSql += $" AND ([{hdCol}] = @Hd OR [{hdCol}] LIKE @HdLike)";

                using (SqlCommand cmdChk = new SqlCommand(chkSql, conn, tran))
                {
                    cmdChk.Parameters.AddWithValue("@MaDT", maPhieu);
                    if (!string.IsNullOrWhiteSpace(hdCol))
                    {
                        cmdChk.Parameters.AddWithValue("@Hd", hanhDong);
                        cmdChk.Parameters.AddWithValue("@HdLike", "%" + hanhDong + "%");
                    }
                    if (Convert.ToInt32(cmdChk.ExecuteScalar()) > 0) return;
                }
            }

            string json = "{\"BangDuLieu\":\"PhieuNhap\",\"HanhDong\":\"" + hanhDong + "\",\"MaPhieu\":\"" + maPhieu + "\",\"MaHienVat\":\"" + (maHv ?? "") + "\",\"TrangThaiDuyet\":\"ChoDuyet\"}";
            var insCols = new List<string>();
            var insParams = new List<string>();
            var sqlParams = new List<SqlParameter>();

            void Add(string col, object val, string p)
            {
                if (!cols.Contains(col)) return;
                insCols.Add($"[{col}]");
                insParams.Add(p);
                object v = val ?? DBNull.Value;
                if (v != DBNull.Value && colTypes.TryGetValue(col, out string dt))
                    v = FrmPhieuNhap.EpKieuTheoCot(v.ToString(), dt);
                sqlParams.Add(new SqlParameter(p, v ?? DBNull.Value));
            }

            Add("SoPhieu", soPhieu, "@SoPhieu");
            Add("LoaiDon", "PhieuNhap_" + hanhDong, "@LoaiDon");
            Add("BangDuLieu", "PhieuNhap", "@BangDuLieu");
            Add("HanhDong", hanhDong, "@HanhDong");
            Add("TieuDe", $"[{hanhDong}] Phiếu nhập #{maPhieu}", "@TieuDe");
            Add("NoiDung", noiDung, "@NoiDung");
            Add("MaDoiTuong", maPhieu, "@MaDoiTuong");
            Add("MaPhieu", maPhieu, "@MaPhieu");
            Add("MaPhieuNhap", maPhieu, "@MaPhieuNhap");
            Add("DuLieuDeXuat", json, "@Payload");
            Add("Payload", json, "@Payload");
            Add("ChiTietJson", json, "@Payload");
            Add("TrangThai", "ChoDuyet", "@TrangThai");
            Add("TrangThaiDuyet", "ChoDuyet", "@TrangThai");
            Add("NgayLap", DateTime.Now, "@NgayLap");
            Add("NgayTao", DateTime.Now, "@NgayLap");

            if (insCols.Count == 0) return;
            string sql = $"INSERT INTO [DonDuyet] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)})";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                foreach (SqlParameter p in sqlParams) cmd.Parameters.Add(p);
                cmd.ExecuteNonQuery();
            }
        }
    }
}