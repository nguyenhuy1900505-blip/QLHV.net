using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcQuanLyTaiKhoan : UserControl
    {
        private DataGridView dgvTaiKhoan;
        private DataGridView dgvTaiKhoanKhach;
        private TabControl tabsTaiKhoan;
        private TextBox txtTimKiem;
        private TextBox txtMaTaiKhoan;
        private TextBox txtTenDangNhap;
        private TextBox txtMatKhau;
        private ComboBox cboNhanVien;
        private ComboBox cboVaiTro;
        private ComboBox cboTrangThai;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLuu;
        private Button btnHuy;
        private Button btnTimKiem;
        private Button btnLamMoi;

        private readonly bool _choPhepThaoTac;
        private string _cheDo = ""; // "THEM" hoặc "SUA"
        private int? _maTkCurrent = null;

        private string _colId = "MaTaiKhoan";
        private string _colUsername = "TenDangNhap";
        private string _colPassword = null;
        private string _colMaNv = null;
        private string _colVaiTro = null;
        private string _colTrangThai = null;

        private string _nvColPk = "MaNV";
        private string _nvColCode = "MaNhanVien";
        private string _nvColHoTen = "HoTen";

        private readonly string[] _vaiTroMacDinh = new[]
        {
            "Admin",
            "CapTren",
            "NhapLieu",
            "NhanSu"
        };

        private readonly Color navyMid = Color.FromArgb(24, 42, 70);
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Color.FromArgb(243, 246, 251);
        private readonly Color borderSubtle = Color.FromArgb(218, 225, 236);
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);

        public UcQuanLyTaiKhoan()
        {
            _choPhepThaoTac = HeThongService.CoQuyenThaoTacTaiKhoan();
            KhoiTaoGiaoDien();
            DoCauTrucCot();
            TaiDanhSachNhanVienCombo();
            TaiDanhSachTaiKhoan();
            CapNhatTrangThaiDieuKhien(dangNhapForm: false);

            if (!_choPhepThaoTac)
            {
                HeThongService.ApDungCheDoChiXem(this, false);
            }
        }

        private void TaiDanhSachTaiKhoanKhach(string tuKhoa = "")
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT tk.MaTaiKhoan,
                               tk.TenDangNhap,
                               kh.MaKhachHienThi,
                               kh.HoTen,
                               kh.SoDienThoai,
                               kh.Email,
                               tk.VaiTro,
                               tk.TrangThai
                        FROM TaiKhoan tk
                        LEFT JOIN KhachHang kh ON kh.MaTaiKhoan = tk.MaTaiKhoan
                        WHERE tk.VaiTro = N'KhachHang'
                           OR tk.VaiTro = N'Khách hàng'
                           OR tk.MaTaiKhoan IN (SELECT MaTaiKhoan FROM KhachHang)
                        ORDER BY tk.MaTaiKhoan DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        if (!string.IsNullOrWhiteSpace(tuKhoa))
                        {
                            string escaped = tuKhoa.Replace("'", "''");
                            List<string> filters = new List<string>();
                            foreach (DataColumn column in dt.Columns)
                                filters.Add("CONVERT([" + column.ColumnName + "], 'System.String') LIKE '%" + escaped + "%'");
                            dt.DefaultView.RowFilter = string.Join(" OR ", filters);
                            dgvTaiKhoanKhach.DataSource = dt.DefaultView;
                        }
                        else
                        {
                            dgvTaiKhoanKhach.DataSource = dt;
                        }
                    }
                }

                if (dgvTaiKhoanKhach.Columns.Contains("MaTaiKhoan")) dgvTaiKhoanKhach.Columns["MaTaiKhoan"].HeaderText = "Mã TK";
                if (dgvTaiKhoanKhach.Columns.Contains("TenDangNhap")) dgvTaiKhoanKhach.Columns["TenDangNhap"].HeaderText = "Tên đăng nhập";
                if (dgvTaiKhoanKhach.Columns.Contains("MaKhachHienThi")) dgvTaiKhoanKhach.Columns["MaKhachHienThi"].HeaderText = "Mã khách";
                if (dgvTaiKhoanKhach.Columns.Contains("HoTen")) dgvTaiKhoanKhach.Columns["HoTen"].HeaderText = "Họ tên";
                if (dgvTaiKhoanKhach.Columns.Contains("SoDienThoai")) dgvTaiKhoanKhach.Columns["SoDienThoai"].HeaderText = "Số điện thoại";
                if (dgvTaiKhoanKhach.Columns.Contains("VaiTro")) dgvTaiKhoanKhach.Columns["VaiTro"].HeaderText = "Vai trò";
                if (dgvTaiKhoanKhach.Columns.Contains("TrangThai")) dgvTaiKhoanKhach.Columns["TrangThai"].HeaderText = "Trạng thái";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải tài khoản khách hàng:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoiTaoGiaoDien()
        {
            Dock = DockStyle.Fill;
            BackColor = bgCanvas;
            Font = new Font("Segoe UI", 9.5F);

            TableLayoutPanel root = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                Padding = new Padding(0),
                Margin = new Padding(0)
            };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));
            Controls.Add(root);

            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(12, 8, 12, 8)
            };
            pnlTop.Paint += (s, e) => VeVienNhat(pnlTop, e.Graphics);
            root.Controls.Add(pnlTop, 0, 0);

            Label lblSearch = new Label
            {
                Text = "Tìm kiếm:",
                Location = new Point(14, 14),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = textPrimary
            };
            pnlTop.Controls.Add(lblSearch);

            txtTimKiem = new TextBox
            {
                Location = new Point(92, 11),
                Size = new Size(260, 28)
            };
            txtTimKiem.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    TaiDanhSachTheoTab(txtTimKiem.Text.Trim());
                }
            };
            pnlTop.Controls.Add(txtTimKiem);

            btnTimKiem = TaoNut("Tìm", 360, 10, 72, navyMid, Color.White);
            btnTimKiem.Click += (s, e) => TaiDanhSachTheoTab(txtTimKiem.Text.Trim());
            pnlTop.Controls.Add(btnTimKiem);

            btnLamMoi = TaoNut("Tải lại", 440, 10, 82, Color.FromArgb(226, 232, 240), textPrimary);
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                TaiDanhSachNhanVienCombo();
                TaiDanhSachTheoTab();
            };
            pnlTop.Controls.Add(btnLamMoi);

            Panel pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10),
                Padding = new Padding(10)
            };
            pnlGrid.Paint += (s, e) => VeVienNhat(pnlGrid, e.Graphics);
            root.Controls.Add(pnlGrid, 0, 1);

            dgvTaiKhoan = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            dgvTaiKhoan.SelectionChanged += DgvTaiKhoan_SelectionChanged;

            tabsTaiKhoan = new TabControl
            {
                Dock = DockStyle.Fill,
                Appearance = TabAppearance.Normal,
                Font = new Font("Segoe UI", 9.5F)
            };
            TabPage tabNhanVien = new TabPage("Tài khoản nhân viên") { BackColor = Color.White, Padding = new Padding(6) };
            TabPage tabKhach = new TabPage("Tài khoản khách hàng") { BackColor = Color.White, Padding = new Padding(6) };
            tabNhanVien.Controls.Add(dgvTaiKhoan);

            dgvTaiKhoanKhach = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false
            };
            Theme.StyleGrid(dgvTaiKhoanKhach);
            tabKhach.Controls.Add(dgvTaiKhoanKhach);
            tabsTaiKhoan.TabPages.Add(tabNhanVien);
            tabsTaiKhoan.TabPages.Add(tabKhach);
            tabsTaiKhoan.SelectedIndexChanged += (s, e) =>
            {
                if (tabsTaiKhoan.SelectedIndex == 1)
                    TaiDanhSachTaiKhoanKhach(txtTimKiem.Text.Trim());
            };
            pnlGrid.Controls.Add(tabsTaiKhoan);

            Panel pnlDetail = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16, 12, 16, 12)
            };
            pnlDetail.Paint += (s, e) => VeVienNhat(pnlDetail, e.Graphics);
            root.Controls.Add(pnlDetail, 0, 2);

            Label lblTitle = new Label
            {
                Text = "THÔNG TIN TÀI KHOẢN (XEM / TẠO ĐƠN THÊM - SỬA - XÓA GỬI CẤP TRÊN DUYỆT)",
                Location = new Point(16, 10),
                Size = new Size(720, 22),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = navyMid
            };
            pnlDetail.Controls.Add(lblTitle);

            int col1Lbl = 16, col1Txt = 135;
            int col2Lbl = 415, col2Txt = 525;
            int row1Y = 42, row2Y = 78, row3Y = 114;

            ThemNhanVaO(pnlDetail, "Mã tài khoản:", col1Lbl, row1Y, out txtMaTaiKhoan, col1Txt, 150, readOnly: true);
            ThemNhanVaO(pnlDetail, "Tên đăng nhập:", col1Lbl, row2Y, out txtTenDangNhap, col1Txt, 235);
            ThemNhanVaO(pnlDetail, "Mật khẩu:", col1Lbl, row3Y, out txtMatKhau, col1Txt, 235, isPassword: true);

            Label lblNv = new Label
            {
                Text = "Nhân viên:",
                Location = new Point(col2Lbl, row1Y + 3),
                Size = new Size(105, 22),
                ForeColor = textPrimary
            };
            pnlDetail.Controls.Add(lblNv);

            cboNhanVien = new ComboBox
            {
                Location = new Point(col2Txt, row1Y),
                Size = new Size(245, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            pnlDetail.Controls.Add(cboNhanVien);

            Label lblVaiTro = new Label
            {
                Text = "Vai trò:",
                Location = new Point(col2Lbl, row2Y + 3),
                Size = new Size(105, 22),
                ForeColor = textPrimary
            };
            pnlDetail.Controls.Add(lblVaiTro);

            cboVaiTro = new ComboBox
            {
                Location = new Point(col2Txt, row2Y),
                Size = new Size(245, 26),
                DropDownStyle = ComboBoxStyle.DropDown
            };
            cboVaiTro.Items.AddRange(_vaiTroMacDinh);
            cboVaiTro.SelectedIndex = 2;
            pnlDetail.Controls.Add(cboVaiTro);

            Label lblTrangThai = new Label
            {
                Text = "Trạng thái:",
                Location = new Point(col2Lbl, row3Y + 3),
                Size = new Size(105, 22),
                ForeColor = textPrimary
            };
            pnlDetail.Controls.Add(lblTrangThai);

            cboTrangThai = new ComboBox
            {
                Location = new Point(col2Txt, row3Y),
                Size = new Size(245, 26),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Tạm khóa" });
            cboTrangThai.SelectedIndex = 0;
            pnlDetail.Controls.Add(cboTrangThai);

            int btnY = 156;
            btnThem = TaoNut("Thêm", 135, btnY, 92, navyMid, Color.White);
            btnSua = TaoNut("Sửa", 235, btnY, 92, Color.FromArgb(30, 126, 92), Color.White);
            btnXoa = TaoNut("Xóa", 335, btnY, 92, Color.FromArgb(158, 48, 54), Color.White);
            btnLuu = TaoNut("Tạo đơn duyệt", 525, btnY, 120, gold, Color.FromArgb(20, 28, 42));
            btnHuy = TaoNut("Hủy", 653, btnY, 92, Color.FromArgb(226, 232, 240), textPrimary);

            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;
            btnXoa.Click += BtnXoa_Click;
            btnLuu.Click += BtnLuu_Click;
            btnHuy.Click += BtnHuy_Click;

            pnlDetail.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLuu, btnHuy });
        }

        private void VeVienNhat(Control ctrl, Graphics g)
        {
            using (Pen p = new Pen(borderSubtle, 1f))
            {
                g.DrawRectangle(p, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
            }
        }

        private void ThemNhanVaO(Panel parent, string labelText, int lx, int ly, out TextBox tb, int tx, int tw,
            bool readOnly = false, bool isPassword = false)
        {
            Label lbl = new Label
            {
                Text = labelText,
                Location = new Point(lx, ly + 3),
                Size = new Size(115, 22),
                ForeColor = textPrimary
            };
            parent.Controls.Add(lbl);

            tb = new TextBox
            {
                Location = new Point(tx, ly),
                Size = new Size(tw, 26),
                ReadOnly = readOnly,
                UseSystemPasswordChar = isPassword,
                BackColor = readOnly ? Color.FromArgb(241, 245, 249) : Color.White
            };
            parent.Controls.Add(tb);
        }

        private Button TaoNut(string text, int x, int y, int w, Color back, Color fore)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 34),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void DoCauTrucCot()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    var tkCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'TaiKhoan'", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read()) tkCols.Add(r.GetString(0));
                    }

                    _colId = TimCot(tkCols, "MaTaiKhoan", "MaTK", "ID") ?? "MaTaiKhoan";
                    _colUsername = TimCot(tkCols, "TenDangNhap", "Username", "TaiKhoan") ?? "TenDangNhap";
                    _colPassword = TimCot(tkCols, "MatKhau", "Password", "MatKhauHash");
                    _colMaNv = TimCot(tkCols, "MaNV", "MaNhanVien");
                    _colVaiTro = TimCot(tkCols, "VaiTro", "Quyen", "ChucVu");
                    _colTrangThai = TimCot(tkCols, "TrangThai", "HoatDong", "TrangThaiTaiKhoan");

                    var nvCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    using (SqlCommand cmdNv = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'NhanVien'", conn))
                    using (SqlDataReader rNv = cmdNv.ExecuteReader())
                    {
                        while (rNv.Read()) nvCols.Add(rNv.GetString(0));
                    }

                    _nvColPk = TimCot(nvCols, "MaNV", "MaNhanVien", "ID") ?? "MaNV";
                    _nvColCode = nvCols.Contains("MaNhanVien") ? "MaNhanVien" : _nvColPk;
                    _nvColHoTen = TimCot(nvCols, "HoTen", "TenNhanVien", "HoVaTen") ?? "HoTen";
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

        private void TaiDanhSachNhanVienCombo()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string codeExpr = string.Equals(_nvColPk, _nvColCode, StringComparison.OrdinalIgnoreCase)
                        ? $"CAST([{_nvColPk}] AS NVARCHAR(50))"
                        : $"ISNULL(CAST([{_nvColCode}] AS NVARCHAR(50)), CAST([{_nvColPk}] AS NVARCHAR(50)))";

                    string sql = $@"
                        SELECT [{_nvColPk}] AS Id,
                               {codeExpr} + N' - ' + ISNULL([{_nvColHoTen}], N'') AS HienThi
                        FROM NhanVien
                        ORDER BY [{_nvColPk}] DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        DataRow emptyRow = dt.NewRow();
                        emptyRow["Id"] = DBNull.Value;
                        emptyRow["HienThi"] = "-- Không liên kết nhân viên --";
                        dt.Rows.InsertAt(emptyRow, 0);

                        cboNhanVien.DisplayMember = "HienThi";
                        cboNhanVien.ValueMember = "Id";
                        cboNhanVien.DataSource = dt;
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu chưa có bảng NhanVien
            }
        }

        private void TaiDanhSachTheoTab(string tuKhoa = "")
        {
            if (tabsTaiKhoan != null && tabsTaiKhoan.SelectedIndex == 1)
                TaiDanhSachTaiKhoanKhach(tuKhoa);
            else
                TaiDanhSachTaiKhoan(tuKhoa);
        }

        private void TaiDanhSachTaiKhoan(string tuKhoa = "")
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string sql = $"SELECT * FROM TaiKhoan ORDER BY [{_colId}] DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        if (!string.IsNullOrWhiteSpace(tuKhoa))
                        {
                            string key = tuKhoa.Replace("'", "''");
                            var filters = new List<string> { $"CONVERT([{_colUsername}], 'System.String') LIKE '%{key}%'" };
                            if (!string.IsNullOrWhiteSpace(_colVaiTro) && dt.Columns.Contains(_colVaiTro))
                                filters.Add($"CONVERT([{_colVaiTro}], 'System.String') LIKE '%{key}%'");
                            if (!string.IsNullOrWhiteSpace(_colTrangThai) && dt.Columns.Contains(_colTrangThai))
                                filters.Add($"CONVERT([{_colTrangThai}], 'System.String') LIKE '%{key}%'");

                            dt.DefaultView.RowFilter = string.Join(" OR ", filters);
                            dgvTaiKhoan.DataSource = dt.DefaultView;
                        }
                        else
                        {
                            dgvTaiKhoan.DataSource = dt;
                        }
                    }
                }

                DinhDangCotGrid();

                if (dgvTaiKhoan.Rows.Count > 0)
                {
                    dgvTaiKhoan.Rows[0].Selected = true;
                    DoDuLieuLenForm(dgvTaiKhoan.Rows[0]);
                }
                else
                {
                    XoaTrangForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách tài khoản:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotGrid()
        {
            if (!string.IsNullOrWhiteSpace(_colPassword) && dgvTaiKhoan.Columns.Contains(_colPassword))
                dgvTaiKhoan.Columns[_colPassword].Visible = false;

            if (dgvTaiKhoan.Columns.Contains(_colId)) dgvTaiKhoan.Columns[_colId].HeaderText = "Mã TK";
            if (dgvTaiKhoan.Columns.Contains(_colUsername)) dgvTaiKhoan.Columns[_colUsername].HeaderText = "Tên đăng nhập";
            if (!string.IsNullOrWhiteSpace(_colMaNv) && dgvTaiKhoan.Columns.Contains(_colMaNv))
                dgvTaiKhoan.Columns[_colMaNv].HeaderText = "Mã NV";
            if (!string.IsNullOrWhiteSpace(_colVaiTro) && dgvTaiKhoan.Columns.Contains(_colVaiTro))
                dgvTaiKhoan.Columns[_colVaiTro].HeaderText = "Vai trò";
            if (!string.IsNullOrWhiteSpace(_colTrangThai) && dgvTaiKhoan.Columns.Contains(_colTrangThai))
                dgvTaiKhoan.Columns[_colTrangThai].HeaderText = "Trạng thái";
        }

        private string LayGiaTriCot(DataGridViewRow row, string colName)
        {
            if (row == null || string.IsNullOrWhiteSpace(colName) || !row.DataGridView.Columns.Contains(colName))
                return "";
            return row.Cells[colName]?.Value?.ToString() ?? "";
        }

        private void DgvTaiKhoan_SelectionChanged(object sender, EventArgs e)
        {
            if (_cheDo != "" || dgvTaiKhoan.CurrentRow == null) return;
            DoDuLieuLenForm(dgvTaiKhoan.CurrentRow);
        }

        private void DoDuLieuLenForm(DataGridViewRow row)
        {
            if (row == null) return;
            _maTkCurrent = int.TryParse(LayGiaTriCot(row, _colId), out int id) ? (int?)id : null;
            txtMaTaiKhoan.Text = LayGiaTriCot(row, _colId);
            txtTenDangNhap.Text = LayGiaTriCot(row, _colUsername);
            txtMatKhau.Clear();

            string maNvStr = LayGiaTriCot(row, _colMaNv);
            if (int.TryParse(maNvStr, out int maNvVal))
                cboNhanVien.SelectedValue = maNvVal;
            else if (cboNhanVien.Items.Count > 0)
                cboNhanVien.SelectedIndex = 0;

            string vt = LayGiaTriCot(row, _colVaiTro);
            cboVaiTro.Text = string.IsNullOrWhiteSpace(vt) ? "NhapLieu" : vt;

            string tt = LayGiaTriCot(row, _colTrangThai);
            if (!string.IsNullOrWhiteSpace(tt) && cboTrangThai.Items.Contains(tt))
                cboTrangThai.SelectedItem = tt;
            else
                cboTrangThai.SelectedIndex = 0;

            CapNhatTrangThaiDieuKhien(dangNhapForm: false);
        }

        private void XoaTrangForm()
        {
            _maTkCurrent = null;
            txtMaTaiKhoan.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            if (cboNhanVien.Items.Count > 0) cboNhanVien.SelectedIndex = 0;
            cboVaiTro.Text = "NhapLieu";
            cboTrangThai.SelectedIndex = 0;
        }

        private void CapNhatTrangThaiDieuKhien(bool dangNhapForm)
        {
            bool canEdit = _choPhepThaoTac && dangNhapForm;

            txtTenDangNhap.ReadOnly = !canEdit || (_cheDo == "SUA");
            txtMatKhau.ReadOnly = !canEdit || (_colPassword == null);
            cboNhanVien.Enabled = canEdit && (_colMaNv != null);
            cboVaiTro.Enabled = canEdit && (_colVaiTro != null);
            cboTrangThai.Enabled = canEdit && (_colTrangThai != null);

            btnThem.Enabled = _choPhepThaoTac && !dangNhapForm;
            btnSua.Enabled = _choPhepThaoTac && !dangNhapForm && _maTkCurrent.HasValue;
            btnXoa.Enabled = _choPhepThaoTac && !dangNhapForm && _maTkCurrent.HasValue;
            btnLuu.Enabled = _choPhepThaoTac && dangNhapForm;
            btnHuy.Enabled = _choPhepThaoTac && dangNhapForm;
            dgvTaiKhoan.Enabled = !dangNhapForm;
        }

        private static string HashMatKhau(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private int? LayMaNhanVienChon()
        {
            if (cboNhanVien.SelectedValue != null && cboNhanVien.SelectedValue != DBNull.Value
                && int.TryParse(cboNhanVien.SelectedValue.ToString(), out int v))
            {
                return v;
            }
            return null;
        }

        private Dictionary<string, object> LayDuLieuDeXuat(bool isAdd)
        {
            var dict = new Dictionary<string, object>
            {
                [_colUsername] = txtTenDangNhap.Text.Trim(),
                ["TenDangNhap"] = txtTenDangNhap.Text.Trim()
            };

            if (!string.IsNullOrWhiteSpace(_colMaNv))
            {
                int? nvId = LayMaNhanVienChon();
                dict[_colMaNv] = nvId.HasValue ? (object)nvId.Value : DBNull.Value;
                dict["MaNV"] = nvId.HasValue ? (object)nvId.Value : DBNull.Value;
            }

            if (!string.IsNullOrWhiteSpace(_colVaiTro))
            {
                string vt = string.IsNullOrWhiteSpace(cboVaiTro.Text) ? "NhapLieu" : cboVaiTro.Text.Trim();
                dict[_colVaiTro] = vt;
                dict["VaiTro"] = vt;
            }

            if (!string.IsNullOrWhiteSpace(_colTrangThai))
            {
                string tt = cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động";
                dict[_colTrangThai] = tt;
                dict["TrangThai"] = tt;
            }

            if (!string.IsNullOrWhiteSpace(_colPassword) && !string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                string hashed = HashMatKhau(txtMatKhau.Text.Trim());
                dict[_colPassword] = hashed;
                dict["MatKhau"] = hashed;
            }
            else if (isAdd && !string.IsNullOrWhiteSpace(_colPassword))
            {
                string defaultHash = HashMatKhau("123456");
                dict[_colPassword] = defaultHash;
                dict["MatKhau"] = defaultHash;
            }

            return dict;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            HeThongService.KiemTraQuyen(_choPhepThaoTac, "tạo đơn thêm tài khoản");
            _cheDo = "THEM";
            XoaTrangForm();
            CapNhatTrangThaiDieuKhien(dangNhapForm: true);
            txtTenDangNhap.Focus();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            HeThongService.KiemTraQuyen(_choPhepThaoTac, "tạo đơn sửa tài khoản");
            if (!_maTkCurrent.HasValue) return;
            _cheDo = "SUA";
            txtMatKhau.Clear();
            CapNhatTrangThaiDieuKhien(dangNhapForm: true);
            cboVaiTro.Focus();
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            HeThongService.KiemTraQuyen(_choPhepThaoTac, "tạo đơn xóa tài khoản");
            if (!_maTkCurrent.HasValue) return;

            int maTk = _maTkCurrent.Value;
            string tenTk = txtTenDangNhap.Text.Trim();
            DialogResult ans = MessageBox.Show(
                $"Tạo đơn đề nghị XÓA tài khoản \"{tenTk}\" (Mã: {maTk}) để Cấp trên duyệt?",
                "Xác nhận tạo đơn duyệt",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ans != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        var payload = new Dictionary<string, object>
                        {
                            [_colId] = maTk,
                            [_colUsername] = tenTk,
                            ["TenDangNhap"] = tenTk
                        };

                        HeThongService.GuiPhieuBaoCaoDuyet(
                            conn,
                            tran,
                            loaiDon: "DeNghiXoaTaiKhoan",
                            bangDuLieu: "TaiKhoan",
                            hanhDong: "XOA",
                            tieuDe: $"Đề nghị xóa tài khoản #{maTk} - {tenTk}",
                            noiDung: $"Người gửi: {HeThongService.TenDangNhapHienTai} tạo đơn đề nghị xóa tài khoản {tenTk} (Mã: {maTk}).",
                            maDoiTuong: maTk,
                            duLieuDeXuat: payload);

                        tran.Commit();
                    }
                }

                HeThongService.GhiNhatKy("Tạo đơn xóa TK", "TaiKhoan", maTk, $"Tạo đơn duyệt xóa tài khoản {tenTk}");
                TaiDanhSachTaiKhoan(txtTimKiem.Text.Trim());
                MessageBox.Show("Đã tạo đơn đề nghị xóa tài khoản và gửi lên Cấp trên duyệt.", "Đã tạo đơn duyệt",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo đơn duyệt xóa tài khoản:\n" + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            HeThongService.KiemTraQuyen(_choPhepThaoTac, "tạo đơn tài khoản");

            if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenDangNhap.Focus();
                return;
            }

            try
            {
                string tenTk = txtTenDangNhap.Text.Trim();
                string vaiTro = string.IsNullOrWhiteSpace(cboVaiTro.Text) ? "NhapLieu" : cboVaiTro.Text.Trim();
                bool isAdd = (_cheDo == "THEM");

                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        var payload = LayDuLieuDeXuat(isAdd);
                        if (!isAdd && _maTkCurrent.HasValue)
                            payload[_colId] = _maTkCurrent.Value;

                        HeThongService.GuiPhieuBaoCaoDuyet(
                            conn,
                            tran,
                            loaiDon: isAdd ? "DeNghiThemTaiKhoan" : "DeNghiSuaTaiKhoan",
                            bangDuLieu: "TaiKhoan",
                            hanhDong: isAdd ? "THEM" : "SUA",
                            tieuDe: isAdd
                                ? $"Đề nghị tạo tài khoản mới: {tenTk} ({vaiTro})"
                                : $"Đề nghị cập nhật tài khoản #{_maTkCurrent} - {tenTk} ({vaiTro})",
                            noiDung: $"Tên đăng nhập: {tenTk} | Vai trò: {vaiTro} | Trạng thái: {cboTrangThai.Text}.",
                            maDoiTuong: isAdd ? (int?)null : _maTkCurrent,
                            duLieuDeXuat: payload);

                        tran.Commit();
                    }
                }

                HeThongService.GhiNhatKy(
                    isAdd ? "Tạo đơn thêm TK" : "Tạo đơn sửa TK",
                    "TaiKhoan",
                    _maTkCurrent,
                    $"Tạo đơn duyệt tài khoản {tenTk} - Vai trò: {vaiTro}");

                _cheDo = "";
                TaiDanhSachTaiKhoan(txtTimKiem.Text.Trim());
                CapNhatTrangThaiDieuKhien(dangNhapForm: false);
                MessageBox.Show("Đã tạo đơn đề nghị tài khoản và gửi lên Cấp trên duyệt.", "Đã tạo đơn duyệt",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tạo đơn duyệt tài khoản:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnHuy_Click(object sender, EventArgs e)
        {
            _cheDo = "";
            CapNhatTrangThaiDieuKhien(dangNhapForm: false);
            if (dgvTaiKhoan.CurrentRow != null)
                DoDuLieuLenForm(dgvTaiKhoan.CurrentRow);
        }
    }
}