using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcPheDuyetDon : UserControl
    {
        private ComboBox cboTrangThaiLoc;
        private TextBox txtTimKiem;
        private Button btnTimKiem;
        private Button btnLamMoi;

        private DataGridView dgvDonDuyet;

        private Label lblSoPhieuBanner;
        private Label lblTrangThaiBanner;
        private Label lblThongTinChung;
        private Label lblTrichYeu;
        private RichTextBox rtbChiTiet;

        private Label lblTieuDeAnh;
        private PictureBox picAnhPhieu;
        private Label lblChuThichAnh;
        private Button btnXemAnhPhongTo;

        private TextBox txtLyDoTuChoi;
        private Button btnDuyet;
        private Button btnTuChoi;
        private Button btnXemDon;
        private Button btnSaoChep;
        private Button btnInPhieu;
        private Button btnXuatPhieu;

        private string _tableDon = "DonDuyet";
        private HashSet<string> _donCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private string _colId = null;
        private string _colSoPhieu = null;
        private string _colLoaiDon = null;
        private string _colBangDuLieu = null;
        private string _colHanhDong = null;
        private string _colTieuDe = null;
        private string _colNoiDung = null;
        private string _colMaDoiTuong = null;
        private string _colPayload = null;
        private string _colTrangThai = null;
        private string _colNguoiLap = null;
        private string _colNgayLap = null;
        private string _colNguoiDuyet = null;
        private string _colNgayDuyet = null;
        private string _colLyDo = null;

        private DataRow _currentRow = null;
        private string _currentAnhPath = "";
        private readonly bool _coQuyenPheDuyet;

        private readonly Color navyDark = Theme.NavyDeep;
        private readonly Color navyMid = Color.FromArgb(24, 42, 70);
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Color.FromArgb(243, 246, 251);
        private readonly Color borderSubtle = Color.FromArgb(218, 225, 236);
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);

        public UcPheDuyetDon()
        {
            _coQuyenPheDuyet = KiemTraQuyenPheDuyet();
            DoCauTrucBangDonDuyet();
            KhoiTaoGiaoDien();
            TaiDanhSachDon();

            VisibleChanged += (s, e) =>
            {
                if (Visible)
                    TaiDanhSachDon(txtTimKiem != null ? txtTimKiem.Text.Trim() : "");
            };
        }

        private bool KiemTraQuyenPheDuyet()
        {
            try
            {
                string role = (HeThongService.VaiTroHienTai ?? "").Trim();
                if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(role, "QuanTri", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(role, "CapTren", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(role, "LanhDao", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(role, "GiamDoc", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            catch
            {
                // Fallback
            }

            return HeThongService.CoQuyenThaoTacPheDuyetDon();
        }

        private void KhoiTaoGiaoDien()
        {
            Dock = DockStyle.Fill;
            BackColor = bgCanvas;
            Font = new Font("Segoe UI", 9F);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                Padding = new Padding(8),
                Margin = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 26F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 74F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
            Controls.Add(root);

            // 1. Thanh lọc & tìm kiếm
            Panel pnlFilter = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(10, 7, 10, 7)
            };
            pnlFilter.Paint += (s, e) => VeVien(pnlFilter, e.Graphics);
            root.Controls.Add(pnlFilter, 0, 0);

            pnlFilter.Controls.Add(new Label
            {
                Text = "Trạng thái:",
                Location = new Point(12, 13),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = textPrimary
            });

            cboTrangThaiLoc = new ComboBox
            {
                Location = new Point(92, 10),
                Size = new Size(155, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTrangThaiLoc.Items.AddRange(new object[] { "Tất cả", "ChoDuyet", "DaDuyet", "TuChoi" });
            cboTrangThaiLoc.SelectedIndex = 0;
            cboTrangThaiLoc.SelectedIndexChanged += (s, e) => TaiDanhSachDon(txtTimKiem.Text.Trim());
            pnlFilter.Controls.Add(cboTrangThaiLoc);

            pnlFilter.Controls.Add(new Label
            {
                Text = "Tìm kiếm:",
                Location = new Point(262, 13),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = textPrimary
            });

            txtTimKiem = new TextBox
            {
                Location = new Point(336, 10),
                Size = new Size(230, 26)
            };
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    TaiDanhSachDon(txtTimKiem.Text.Trim());
                }
            };
            pnlFilter.Controls.Add(txtTimKiem);

            btnTimKiem = TaoNut("Tìm", 574, 9, 72, navyMid, Color.White);
            btnTimKiem.Click += (s, e) => TaiDanhSachDon(txtTimKiem.Text.Trim());
            pnlFilter.Controls.Add(btnTimKiem);

            btnLamMoi = TaoNut("Tải lại", 654, 9, 82, Color.FromArgb(226, 232, 240), textPrimary);
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboTrangThaiLoc.SelectedIndex = 0;
                TaiDanhSachDon();
            };
            pnlFilter.Controls.Add(btnLamMoi);

            // 2. Bảng danh sách đơn duyệt
            Panel pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(6)
            };
            pnlGrid.Paint += (s, e) => VeVien(pnlGrid, e.Graphics);
            root.Controls.Add(pnlGrid, 0, 1);

            dgvDonDuyet = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells,
                RowHeadersVisible = false
            };
            dgvDonDuyet.SelectionChanged += DgvDonDuyet_SelectionChanged;
            pnlGrid.Controls.Add(dgvDonDuyet);

            // 3. Khung chứng từ đề nghị phê duyệt
            Panel pnlCert = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 6),
                Padding = new Padding(8)
            };
            pnlCert.Paint += (s, e) => VeVien(pnlCert, e.Graphics);
            root.Controls.Add(pnlCert, 0, 2);

            TableLayoutPanel certLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            certLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            certLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            certLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlCert.Controls.Add(certLayout);

            Panel pnlBanner = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = navyDark,
                Padding = new Padding(12, 6, 12, 6),
                Margin = new Padding(0, 0, 0, 4)
            };
            certLayout.Controls.Add(pnlBanner, 0, 0);

            pnlBanner.Controls.Add(new Label
            {
                Text = "BẢO TÀNG LƯU TRỮ • CHỨNG TỪ ĐỀ NGHỊ PHÊ DUYỆT",
                Location = new Point(12, 5),
                Size = new Size(520, 16),
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = gold
            });

            lblSoPhieuBanner = new Label
            {
                Text = "SỐ PHIẾU: ---",
                Location = new Point(12, 22),
                Size = new Size(560, 28),
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White
            };
            pnlBanner.Controls.Add(lblSoPhieuBanner);

            lblTrangThaiBanner = new Label
            {
                Text = "ChoDuyet",
                Size = new Size(135, 32),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(254, 249, 195),
                ForeColor = Color.FromArgb(133, 77, 14),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            pnlBanner.Controls.Add(lblTrangThaiBanner);
            pnlBanner.Resize += (s, e) =>
            {
                lblTrangThaiBanner.Location = new Point(Math.Max(12, pnlBanner.Width - lblTrangThaiBanner.Width - 12), 13);
            };

            // Thanh nút thao tác chứng từ: Xem đơn | Sao chép | In phiếu | Xuất phiếu
            Panel pnlDocToolbar = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(4, 3, 4, 3)
            };
            certLayout.Controls.Add(pnlDocToolbar, 0, 1);

            FlowLayoutPanel flpDocButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            pnlDocToolbar.Controls.Add(flpDocButtons);

            btnXuatPhieu = TaoNut("Xuất phiếu", 0, 0, 105, Color.FromArgb(146, 108, 43), Color.White);
            btnXuatPhieu.Margin = new Padding(6, 2, 0, 2);
            btnXuatPhieu.Click += (s, e) =>
            {
                if (_currentRow != null) MauPhieuRenderer.XuatPhieuRaFile(_currentRow);
            };

            btnInPhieu = TaoNut("In phiếu", 0, 0, 96, navyMid, Color.White);
            btnInPhieu.Margin = new Padding(6, 2, 0, 2);
            btnInPhieu.Click += (s, e) =>
            {
                if (_currentRow != null) MauPhieuRenderer.InPhieu(_currentRow);
            };

            btnSaoChep = TaoNut("Sao chép", 0, 0, 92, Color.White, textPrimary);
            btnSaoChep.FlatAppearance.BorderColor = borderSubtle;
            btnSaoChep.FlatAppearance.BorderSize = 1;
            btnSaoChep.Margin = new Padding(6, 2, 0, 2);
            btnSaoChep.Click += BtnSaoChep_Click;

            btnXemDon = TaoNut("Xem đơn", 0, 0, 98, Color.FromArgb(37, 99, 235), Color.White);
            btnXemDon.Margin = new Padding(6, 2, 0, 2);
            btnXemDon.Click += BtnXemDon_Click;

            flpDocButtons.Controls.AddRange(new Control[] { btnXuatPhieu, btnInPhieu, btnSaoChep, btnXemDon });

            TableLayoutPanel docBody = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            docBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            docBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            certLayout.Controls.Add(docBody, 0, 2);

            // Cột trái: Thông tin chứng từ + Trích yếu + Chi tiết trường dữ liệu
            Panel pnlLeftDoc = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(0, 0, 6, 0)
            };
            docBody.Controls.Add(pnlLeftDoc, 0, 0);

            Panel pnlMetaBox = new Panel
            {
                Dock = DockStyle.Top,
                Height = 72,
                BackColor = Color.FromArgb(248, 250, 252),
                Padding = new Padding(8)
            };
            pnlMetaBox.Paint += (s, e) => VeVien(pnlMetaBox, e.Graphics);
            pnlLeftDoc.Controls.Add(pnlMetaBox);

            lblThongTinChung = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = textPrimary
            };
            pnlMetaBox.Controls.Add(lblThongTinChung);

            Panel pnlSumBox = new Panel
            {
                Dock = DockStyle.Top,
                Height = 68,
                BackColor = Color.White,
                Margin = new Padding(0, 6, 0, 6),
                Padding = new Padding(8)
            };
            pnlSumBox.Paint += (s, e) => VeVien(pnlSumBox, e.Graphics);
            pnlLeftDoc.Controls.Add(pnlSumBox);

            lblTrichYeu = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = textPrimary
            };
            pnlSumBox.Controls.Add(lblTrichYeu);

            rtbChiTiet = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Font = new Font("Segoe UI", 9F),
                ForeColor = textPrimary
            };
            pnlLeftDoc.Controls.Add(rtbChiTiet);
            rtbChiTiet.BringToFront();

            // Cột phải: Khung ảnh theo từng phân hệ
            Panel pnlRightImg = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };
            pnlRightImg.Paint += (s, e) => VeVien(pnlRightImg, e.Graphics);
            docBody.Controls.Add(pnlRightImg, 1, 0);

            lblTieuDeAnh = new Label
            {
                Dock = DockStyle.Top,
                Height = 24,
                Text = "ẢNH ĐÍNH KÈM CHỨNG TỪ",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = navyMid
            };
            pnlRightImg.Controls.Add(lblTieuDeAnh);

            btnXemAnhPhongTo = TaoNut("Xem ảnh phóng to", 0, 0, 200, navyDark, Color.White);
            btnXemAnhPhongTo.Dock = DockStyle.Bottom;
            btnXemAnhPhongTo.Height = 32;
            btnXemAnhPhongTo.Click += BtnXemAnhPhongTo_Click;
            pnlRightImg.Controls.Add(btnXemAnhPhongTo);

            lblChuThichAnh = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 22,
                Text = "Chưa có ảnh",
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Italic),
                ForeColor = Color.FromArgb(100, 116, 139)
            };
            pnlRightImg.Controls.Add(lblChuThichAnh);

            picAnhPhieu = new PictureBox
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(248, 250, 252),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            pnlRightImg.Controls.Add(picAnhPhieu);
            picAnhPhieu.BringToFront();

            // 4. Thanh lý do từ chối & nút Duyệt / Từ chối
            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10, 6, 10, 6)
            };
            pnlFooter.Paint += (s, e) => VeVien(pnlFooter, e.Graphics);
            root.Controls.Add(pnlFooter, 0, 3);

            pnlFooter.Controls.Add(new Label
            {
                Text = "Lý do từ chối (bắt buộc nếu từ chối):",
                Location = new Point(10, 4),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = textPrimary
            });

            FlowLayoutPanel flpApproveButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                FlowDirection = FlowDirection.RightToLeft,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Padding = new Padding(0, 18, 0, 0),
                Margin = new Padding(0)
            };
            pnlFooter.Controls.Add(flpApproveButtons);

            btnTuChoi = TaoNut("Từ chối", 0, 0, 105, Color.FromArgb(158, 48, 54), Color.White);
            btnTuChoi.Margin = new Padding(8, 0, 0, 0);
            btnTuChoi.Click += BtnTuChoi_Click;

            btnDuyet = TaoNut("Duyệt đơn", 0, 0, 118, Color.FromArgb(22, 101, 52), Color.White);
            btnDuyet.Margin = new Padding(8, 0, 0, 0);
            btnDuyet.Click += BtnDuyet_Click;

            flpApproveButtons.Controls.AddRange(new Control[] { btnTuChoi, btnDuyet });

            txtLyDoTuChoi = new TextBox
            {
                Location = new Point(10, 26),
                Height = 28,
                Width = 420
            };
            pnlFooter.Controls.Add(txtLyDoTuChoi);

            pnlFooter.Resize += (s, e) =>
            {
                int availW = pnlFooter.Width - flpApproveButtons.Width - 24;
                txtLyDoTuChoi.Width = Math.Max(180, availW);
            };
        }

        private void VeVien(Control ctrl, Graphics g)
        {
            using (Pen p = new Pen(borderSubtle, 1f))
            {
                g.DrawRectangle(p, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
            }
        }

        private Button TaoNut(string text, int x, int y, int w, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 32),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void DoCauTrucBangDonDuyet()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    var tables = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    using (SqlCommand cmdT = new SqlCommand(
                        "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", conn))
                    using (SqlDataReader rT = cmdT.ExecuteReader())
                    {
                        while (rT.Read()) tables.Add(rT.GetString(0));
                    }

                    foreach (var cand in new[] { "DonDuyet", "PhieuDuyet", "YeuCauDuyet", "DonDeNghi" })
                    {
                        if (tables.Contains(cand))
                        {
                            _tableDon = cand;
                            break;
                        }
                    }

                    _donCols.Clear();
                    string firstCol = null;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @T ORDER BY ORDINAL_POSITION", conn))
                    {
                        cmd.Parameters.AddWithValue("@T", _tableDon);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            while (r.Read())
                            {
                                string colName = r.GetString(0);
                                if (firstCol == null) firstCol = colName;
                                _donCols.Add(colName);
                            }
                        }
                    }

                    _colId = TimCot(_donCols, "ID", "MaDon", "MaDonDuyet", "MaPhieu", "MaYeuCau") ?? firstCol;
                    _colSoPhieu = TimCot(_donCols, "SoPhieu", "MaPhieuHienThi", "MaDon");
                    _colLoaiDon = TimCot(_donCols, "LoaiDon", "LoaiPhieu");
                    _colBangDuLieu = TimCot(_donCols, "BangDuLieu", "PhanHe", "BangMucTieu");
                    _colHanhDong = TimCot(_donCols, "HanhDong", "ThaoTac", "LoaiThaoTac");
                    _colTieuDe = TimCot(_donCols, "TieuDe", "TenDon");
                    _colNoiDung = TimCot(_donCols, "NoiDung", "MoTa", "LyDoDeNghi");
                    _colMaDoiTuong = TimCot(_donCols, "MaDoiTuong", "MaBanGhi", "IDDoiTuong");
                    _colPayload = TimCot(_donCols, "DuLieuDeXuat", "Payload", "ChiTietJson", "DuLieuJson");
                    _colTrangThai = TimCot(_donCols, "TrangThai", "TrangThaiDuyet");
                    _colNguoiLap = TimCot(_donCols, "NguoiLap", "NguoiTao", "NguoiGui");
                    _colNgayLap = TimCot(_donCols, "NgayLap", "NgayTao", "NgayGui");
                    _colNguoiDuyet = TimCot(_donCols, "NguoiDuyet", "NguoiPheDuyet");
                    _colNgayDuyet = TimCot(_donCols, "NgayDuyet", "NgayPheDuyet");
                    _colLyDo = TimCot(_donCols, "LyDoTuChoi", "LyDo", "GhiChuDuyet");
                }
            }
            catch
            {
                // Giữ mặc định
            }
        }

        private static string TimCot(HashSet<string> cols, params string[] candidates)
        {
            foreach (var c in candidates)
            {
                if (cols.Contains(c)) return c;
            }
            return null;
        }

        private string LayTenCotKhoa(DataTable dt)
        {
            if (!string.IsNullOrWhiteSpace(_colId) &&
                (_donCols.Count == 0 || _donCols.Contains(_colId)) &&
                (dt == null || dt.Columns.Contains(_colId)))
            {
                return _colId;
            }

            if (dt != null && dt.Columns.Count > 0)
            {
                return dt.Columns[0].ColumnName;
            }

            return null;
        }

        public void TaiDanhSachDon(string tuKhoa = "")
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string orderCol = (!string.IsNullOrWhiteSpace(_colId) && _donCols.Contains(_colId))
                        ? _colId
                        : null;
                    string orderClause = orderCol != null ? $" ORDER BY [{orderCol}] DESC" : "";
                    string sql = $"SELECT * FROM [{_tableDon}]{orderClause}";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        var filters = new List<string>();
                        string ttLoc = (cboTrangThaiLoc != null && cboTrangThaiLoc.SelectedItem != null)
                            ? cboTrangThaiLoc.SelectedItem.ToString()
                            : "Tất cả";

                        if (ttLoc != "Tất cả" && _colTrangThai != null && dt.Columns.Contains(_colTrangThai))
                        {
                            string tEsc = ttLoc.Replace("'", "''");
                            filters.Add($"CONVERT([{_colTrangThai}], 'System.String') = '{tEsc}'");
                        }

                        if (!string.IsNullOrWhiteSpace(tuKhoa))
                        {
                            string k = tuKhoa.Replace("'", "''");
                            var searchCols = new List<string>();
                            if (_colSoPhieu != null && dt.Columns.Contains(_colSoPhieu))
                                searchCols.Add($"CONVERT([{_colSoPhieu}], 'System.String') LIKE '%{k}%'");
                            if (_colTieuDe != null && dt.Columns.Contains(_colTieuDe))
                                searchCols.Add($"CONVERT([{_colTieuDe}], 'System.String') LIKE '%{k}%'");
                            if (_colNguoiLap != null && dt.Columns.Contains(_colNguoiLap))
                                searchCols.Add($"CONVERT([{_colNguoiLap}], 'System.String') LIKE '%{k}%'");
                            if (_colBangDuLieu != null && dt.Columns.Contains(_colBangDuLieu))
                                searchCols.Add($"CONVERT([{_colBangDuLieu}], 'System.String') LIKE '%{k}%'");

                            if (searchCols.Count > 0)
                                filters.Add("(" + string.Join(" OR ", searchCols) + ")");
                        }

                        dt.DefaultView.RowFilter = filters.Count > 0 ? string.Join(" AND ", filters) : "";
                        dgvDonDuyet.DataSource = dt.DefaultView;
                    }
                }

                if (dgvDonDuyet.Rows.Count > 0)
                {
                    dgvDonDuyet.Rows[0].Selected = true;
                    DataRowView drv = dgvDonDuyet.Rows[0].DataBoundItem as DataRowView;
                    HienThiChiTietPhieu(drv != null ? drv.Row : null);
                }
                else
                {
                    HienThiChiTietPhieu(null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách đơn duyệt:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvDonDuyet_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDonDuyet.CurrentRow == null) return;
            DataRowView drv = dgvDonDuyet.CurrentRow.DataBoundItem as DataRowView;
            HienThiChiTietPhieu(drv != null ? drv.Row : null);
        }

        private void HienThiChiTietPhieu(DataRow row)
        {
            _currentRow = row;
            _currentAnhPath = "";

            if (picAnhPhieu.Image != null)
            {
                var old = picAnhPhieu.Image;
                picAnhPhieu.Image = null;
                old.Dispose();
            }

            if (row == null)
            {
                lblSoPhieuBanner.Text = "SỐ PHIẾU: ---";
                lblTrangThaiBanner.Text = "---";
                lblThongTinChung.Text = "";
                lblTrichYeu.Text = "";
                rtbChiTiet.Text = "";
                lblTieuDeAnh.Text = "ẢNH ĐÍNH KÈM CHỨNG TỪ";
                lblChuThichAnh.Text = "Chưa chọn phiếu";
                btnXemAnhPhongTo.Enabled = false;
                btnDuyet.Enabled = false;
                btnTuChoi.Enabled = false;
                btnXemDon.Enabled = false;
                btnInPhieu.Enabled = false;
                btnXuatPhieu.Enabled = false;
                btnSaoChep.Enabled = false;
                return;
            }

            btnXemDon.Enabled = true;
            btnInPhieu.Enabled = true;
            btnXuatPhieu.Enabled = true;
            btnSaoChep.Enabled = true;

            string colKey = LayTenCotKhoa(row.Table);
            var d = MauPhieuRenderer.DocPayload(MauPhieuRenderer.LayGiaTri(null, row, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string idStr = MauPhieuRenderer.LayGiaTri(d, row, colKey ?? "ID", "MaDon", "MaDonDuyet", "ID");
            string soPhieu = MauPhieuRenderer.LayGiaTri(d, row, "SoPhieu", "MaPhieuHienThi", "MaDon");
            if (string.IsNullOrWhiteSpace(soPhieu)) soPhieu = "DD" + (idStr ?? "").PadLeft(6, '0');

            string trangThai = MauPhieuRenderer.LayGiaTri(null, row, "TrangThaiDuyet", "TrangThai");
            if (string.IsNullOrWhiteSpace(trangThai))
                trangThai = MauPhieuRenderer.LayGiaTri(d, row, "TrangThaiDuyet", "TrangThai");
            if (string.IsNullOrWhiteSpace(trangThai))
                trangThai = "ChoDuyet";

            string bang = MauPhieuRenderer.LayGiaTri(d, row, "BangDuLieu", "PhanHe");
            string hanhDong = MauPhieuRenderer.LayGiaTri(d, row, "HanhDong", "ThaoTac");
            string nguoiLap = MauPhieuRenderer.LayGiaTri(null, row, "NguoiLap", "NguoiTao", "NguoiGui");
            if (string.IsNullOrWhiteSpace(nguoiLap))
                nguoiLap = MauPhieuRenderer.LayGiaTri(d, row, "NguoiLap", "NguoiTao", "NguoiGui");
            string ngayLap = MauPhieuRenderer.LayGiaTri(null, row, "NgayLap", "NgayTao", "NgayGui");
            if (string.IsNullOrWhiteSpace(ngayLap))
                ngayLap = MauPhieuRenderer.LayGiaTri(d, row, "NgayLap", "NgayTao", "NgayGui");
            string nguoiDuyet = MauPhieuRenderer.LayGiaTri(null, row, "NguoiDuyet", "NguoiPheDuyet");
            string ngayDuyet = MauPhieuRenderer.LayGiaTri(null, row, "NgayDuyet", "NgayPheDuyet");
            string tieuDe = MauPhieuRenderer.LayGiaTri(d, row, "TieuDe", "TenDon", "LoaiDon");
            string noiDung = MauPhieuRenderer.LayGiaTri(d, row, "NoiDung", "MoTa");

            lblSoPhieuBanner.Text = $"SỐ PHIẾU: {soPhieu}  (ID #{idStr})";
            lblTrangThaiBanner.Text = trangThai;

            if (string.Equals(trangThai, "DaDuyet", StringComparison.OrdinalIgnoreCase))
            {
                lblTrangThaiBanner.BackColor = Color.FromArgb(220, 252, 231);
                lblTrangThaiBanner.ForeColor = Color.FromArgb(22, 101, 52);
            }
            else if (string.Equals(trangThai, "TuChoi", StringComparison.OrdinalIgnoreCase))
            {
                lblTrangThaiBanner.BackColor = Color.FromArgb(254, 226, 226);
                lblTrangThaiBanner.ForeColor = Color.FromArgb(153, 27, 27);
            }
            else
            {
                lblTrangThaiBanner.BackColor = Color.FromArgb(254, 249, 195);
                lblTrangThaiBanner.ForeColor = Color.FromArgb(133, 77, 14);
            }

            lblThongTinChung.Text =
                $"Phân hệ: {bang}    |    Thao tác: {hanhDong}    |    Người lập: {nguoiLap}\n" +
                $"Ngày lập: {ngayLap}    |    Người duyệt: {(string.IsNullOrWhiteSpace(nguoiDuyet) ? "Chưa duyệt" : nguoiDuyet)}    |    Ngày duyệt: {(string.IsNullOrWhiteSpace(ngayDuyet) ? "—" : ngayDuyet)}";

            lblTrichYeu.Text = $"{tieuDe}\n{noiDung}";

            var sbChiTiet = new StringBuilder();
            foreach (var kv in d)
            {
                sbChiTiet.AppendLine($"• {kv.Key}: {kv.Value}");
            }
            rtbChiTiet.Text = sbChiTiet.ToString();

            bool isNhanVien = string.Equals(bang, "NhanVien", StringComparison.OrdinalIgnoreCase);
            bool isHienVat = !isNhanVien && (
                string.Equals(bang, "HienVat", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(bang, "LoaiHienVat", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(bang, "PhongTrungBay", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(bang, "KhoHienVat", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(bang, "PhieuNhap", StringComparison.OrdinalIgnoreCase));

            lblTieuDeAnh.Text = isNhanVien
                ? "ẢNH ĐẠI DIỆN NHÂN VIÊN"
                : (isHienVat ? "ẢNH TƯ LIỆU HIỆN VẬT" : "ẢNH ĐÍNH KÈM CHỨNG TỪ");

            string anhPath = MauPhieuRenderer.LayDuongDanAnh(row);
            Image img = MauPhieuRenderer.TaiAnhAnToan(anhPath);
            if (img != null)
            {
                _currentAnhPath = anhPath;
                picAnhPhieu.Image = img;
                lblChuThichAnh.Text = isNhanVien ? "Ảnh hồ sơ nhân viên" : "Ảnh tư liệu hiện vật";
                btnXemAnhPhongTo.Enabled = true;
            }
            else
            {
                picAnhPhieu.Image = null;
                lblChuThichAnh.Text = isNhanVien ? "Không có ảnh nhân viên" : "Không có ảnh đính kèm";
                btnXemAnhPhongTo.Enabled = false;
            }

            bool choDuyet = LaTrangThaiChoDuyet(trangThai);
            btnDuyet.Enabled = _coQuyenPheDuyet && choDuyet;
            btnTuChoi.Enabled = _coQuyenPheDuyet && choDuyet;
        }

        private static bool LaTrangThaiChoDuyet(string trangThai)
        {
            string value = (trangThai ?? "").Trim().ToLowerInvariant()
                .Replace(" ", "")
                .Replace("_", "")
                .Replace("-", "");
            return value == "choduyet" || value == "chờduyệt";
        }

        private void BtnXemDon_Click(object sender, EventArgs e)
        {
            if (_currentRow == null) return;

            var d = MauPhieuRenderer.DocPayload(MauPhieuRenderer.LayGiaTri(null, _currentRow, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string soPhieu = MauPhieuRenderer.LayGiaTri(null, _currentRow, "SoPhieu", "MaDonDuyet", "ID");
            if (string.IsNullOrWhiteSpace(soPhieu))
                soPhieu = MauPhieuRenderer.LayGiaTri(d, _currentRow, "SoPhieu", "MaDonDuyet", "ID");

            using (Form dlg = new Form())
            {
                dlg.Text = "Xem chi tiết phiếu duyệt - " + (string.IsNullOrWhiteSpace(soPhieu) ? "Chứng từ" : soPhieu);
                dlg.Size = new Size(980, 740);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.BackColor = Color.White;

                WebBrowser wb = new WebBrowser
                {
                    Dock = DockStyle.Fill,
                    DocumentText = MauPhieuRenderer.TaoHtmlPhieu(_currentRow)
                };

                Panel pnlBot = new Panel
                {
                    Dock = DockStyle.Bottom,
                    Height = 46,
                    BackColor = Color.FromArgb(248, 250, 252),
                    Padding = new Padding(10, 6, 10, 6)
                };
                pnlBot.Paint += (s2, e2) =>
                {
                    using (Pen p = new Pen(borderSubtle, 1f))
                    {
                        e2.Graphics.DrawLine(p, 0, 0, pnlBot.Width, 0);
                    }
                };

                Button btnIn = TaoNut("In phiếu", 10, 7, 96, navyMid, Color.White);
                btnIn.Click += (s2, e2) => MauPhieuRenderer.InPhieu(_currentRow);

                Button btnXuat = TaoNut("Xuất PDF", 114, 7, 105, Color.FromArgb(146, 108, 43), Color.White);
                btnXuat.Click += (s2, e2) => MauPhieuRenderer.XuatPhieuRaFile(_currentRow);

                Button btnDong = TaoNut("Đóng", 227, 7, 86, Color.FromArgb(226, 232, 240), textPrimary);
                btnDong.Click += (s2, e2) => dlg.Close();

                pnlBot.Controls.AddRange(new Control[] { btnIn, btnXuat, btnDong });

                dlg.Controls.Add(wb);
                dlg.Controls.Add(pnlBot);
                dlg.ShowDialog(this);
            }
        }

        private void BtnXemAnhPhongTo_Click(object sender, EventArgs e)
        {
            Image img = MauPhieuRenderer.TaiAnhAnToan(_currentAnhPath);
            if (img == null) return;

            using (Form dlg = new Form())
            {
                dlg.Text = lblTieuDeAnh.Text;
                dlg.Size = new Size(760, 640);
                dlg.StartPosition = FormStartPosition.CenterParent;

                PictureBox pb = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    Image = img,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    BackColor = Theme.NavyDeep
                };
                dlg.Controls.Add(pb);
                dlg.ShowDialog(this);
            }
            img.Dispose();
        }

        private void BtnSaoChep_Click(object sender, EventArgs e)
        {
            if (_currentRow == null) return;
            Clipboard.SetText(MauPhieuRenderer.TaoVanBanIn(_currentRow));
            MessageBox.Show("Đã sao chép nội dung chứng từ vào clipboard.", "Đã sao chép",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDuyet_Click(object sender, EventArgs e)
        {
            if (_currentRow == null)
            {
                MessageBox.Show("Vui lòng chọn một đơn đang chờ duyệt.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!_coQuyenPheDuyet)
            {
                MessageBox.Show("Tài khoản hiện tại không có quyền phê duyệt đơn.", "Không có quyền", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string colKey = LayTenCotKhoa(_currentRow.Table);
            if (colKey == null || !int.TryParse(_currentRow[colKey].ToString(), out int idDon))
            {
                MessageBox.Show("Không xác định được mã đơn cần duyệt.", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Xác nhận DUYỆT đơn #{idDon} và đồng bộ dữ liệu?", "Xác nhận duyệt",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                DataRow rowSnapshot = _currentRow;
                GoiPheDuyetPhieuAnToan(idDon, dongY: true, lyDoTuChoi: "");
                UcQuanLyNhanVien.DongBoDuLieuDonDuyetVaoNhanVien(rowSnapshot);
                HeThongService.GhiNhatKy("Duyệt đơn", _tableDon, idDon, $"Đã duyệt đơn #{idDon}");
                TaiDanhSachDon(txtTimKiem.Text.Trim());
                LamMoiCacManHinhLienQuan();
                MessageBox.Show("Đã duyệt đơn thành công và cập nhật đầy đủ dữ liệu.", "Hoàn tất",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi duyệt đơn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTuChoi_Click(object sender, EventArgs e)
        {
            if (_currentRow == null || !_coQuyenPheDuyet) return;
            string colKey = LayTenCotKhoa(_currentRow.Table);
            if (colKey == null || !int.TryParse(_currentRow[colKey].ToString(), out int idDon)) return;

            string lyDo = txtLyDoTuChoi.Text.Trim();
            if (string.IsNullOrWhiteSpace(lyDo))
            {
                MessageBox.Show("Vui lòng nhập lý do từ chối trước khi từ chối đơn.", "Thiếu lý do",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLyDoTuChoi.Focus();
                return;
            }

            try
            {
                GoiPheDuyetPhieuAnToan(idDon, dongY: false, lyDoTuChoi: lyDo);
                HeThongService.GhiNhatKy("Từ chối đơn", _tableDon, idDon, $"Từ chối đơn #{idDon}: {lyDo}");
                txtLyDoTuChoi.Clear();
                TaiDanhSachDon(txtTimKiem.Text.Trim());
                LamMoiCacManHinhLienQuan();
                MessageBox.Show("Đã từ chối đơn.", "Đã từ chối",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi từ chối đơn:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void GoiPheDuyetPhieuAnToan(int idDon, bool dongY, string lyDoTuChoi)
        {
            string trangThaiStr = dongY ? "DaDuyet" : "TuChoi";
            var methods = typeof(HeThongService)
                .GetMethods(BindingFlags.Public | BindingFlags.Static)
                .Where(m => m.Name == "PheDuyetPhieu")
                .ToArray();

            foreach (var m in methods)
            {
                var ps = m.GetParameters();
                object[] args = new object[ps.Length];
                bool matched = true;

                for (int i = 0; i < ps.Length; i++)
                {
                    Type pt = ps[i].ParameterType;
                    string pname = (ps[i].Name ?? "").ToLowerInvariant();

                    if (pt == typeof(int) || pt == typeof(long))
                    {
                        args[i] = Convert.ChangeType(idDon, pt);
                    }
                    else if (pt == typeof(bool))
                    {
                        args[i] = dongY;
                    }
                    else if (pt == typeof(string))
                    {
                        if (pname.Contains("lydo") || pname.Contains("ghi") || pname.Contains("reason"))
                            args[i] = lyDoTuChoi ?? "";
                        else if (pname.Contains("trangthai") || pname.Contains("ketqua") || pname.Contains("hanhdong"))
                            args[i] = trangThaiStr;
                        else
                            args[i] = dongY ? "" : (lyDoTuChoi ?? "");
                    }
                    else if (ps[i].HasDefaultValue)
                    {
                        args[i] = ps[i].DefaultValue;
                    }
                    else
                    {
                        matched = false;
                        break;
                    }
                }

                if (matched)
                {
                    m.Invoke(null, args);
                    return;
                }
            }

            throw new MissingMethodException("Không tìm thấy overload phù hợp cho HeThongService.PheDuyetPhieu.");
        }

        private void LamMoiCacManHinhLienQuan()
        {
            Form mainForm = FindForm();
            if (mainForm == null) return;

            foreach (Control c in mainForm.Controls)
            {
                LamMoiDeQuy(c);
            }
        }

        private void LamMoiDeQuy(Control parent)
        {
            if (parent == null || parent == this) return;

            UcQuanLyNhanVien ucNv = parent as UcQuanLyNhanVien;
            if (ucNv != null)
            {
                ucNv.TaiDanhSachNhanVien();
            }

            foreach (Control child in parent.Controls)
            {
                LamMoiDeQuy(child);
            }
        }
    }
}