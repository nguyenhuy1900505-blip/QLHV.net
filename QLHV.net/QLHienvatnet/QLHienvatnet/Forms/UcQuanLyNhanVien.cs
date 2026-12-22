using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcQuanLyNhanVien : UserControl
    {
        private DataGridView dgvNhanVien;
        private TextBox txtMaNv;
        private ComboBox cboTrangThai;
        private PictureBox picAnhNv;
        private TextBox txtDuongDanAnh;
        private Button btnChonAnh;
        private Button btnBoAnh;

        private TextBox txtHoTen;
        private DateTimePicker dtpNgaySinh;
        private ComboBox cboGioiTinh;
        private TextBox txtCccd;
        private DateTimePicker dtpNgayCap;
        private TextBox txtNoiCap;
        private TextBox txtGhiChu;
        private TextBox txtQueQuan;
        private TextBox txtDanToc;
        private TextBox txtTonGiao;
        private TextBox txtTrinhDoHocVan;
        private TextBox txtTinhTrangHonNhan;
        private TextBox txtHoanCanhGiaDinh;
        private TextBox txtCongTacChinhTri;

        private ComboBox cboPhongBan;
        private ComboBox cboChucVu;
        private TextBox txtDienThoai;
        private TextBox txtEmail;
        private TextBox txtDiaChi;
        private DateTimePicker dtpNgayVaoLam;
        private ComboBox cboLoaiHd;
        private NumericUpDown numLuong;

        private CheckedListBox clbChucNang;
        private CheckBox chkChoPhepThaoTac;

        private CheckBox chkLienKetTk;
        private TextBox txtTenDn;
        private TextBox txtMatKhau;
        private ComboBox cboVaiTroTk;

        private Button btnThemDeXuat;
        private Button btnSuaDeXuat;
        private Button btnXoaDeXuat;
        private Button btnLamMoi;

        private DataTable _dtNhanVien;
        private readonly List<Image> _gridImages = new List<Image>();
        private HashSet<string> _nvCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private string _colIdNv = "ID";
        private string _colMaNvHienThi = null;
        private string _colAnhNv = null;

        private readonly Color navyDark = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color borderSubtle = Theme.Border;
        private readonly Color textPrimary = Theme.Text;

        public UcQuanLyNhanVien()
        {
            HeThongService.NhanVienDaCapNhat += HeThongService_NhanVienDaCapNhat;
            Disposed += (s, e) => HeThongService.NhanVienDaCapNhat -= HeThongService_NhanVienDaCapNhat;
            DoCauTrucBangNhanVien();
            KhoiTaoGiaoDien();
            TaiDanhMucCombobox();
            TaiDanhSachNhanVien();
        }

        private void HeThongService_NhanVienDaCapNhat(object sender, EventArgs e)
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(TaiDanhSachNhanVien));
                return;
            }
            TaiDanhSachNhanVien();
        }

        private void DoCauTrucBangNhanVien()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    _nvCols.Clear();
                    string firstCol = null;

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'NhanVien' ORDER BY ORDINAL_POSITION", conn))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string col = r.GetString(0);
                            if (firstCol == null) firstCol = col;
                            _nvCols.Add(col);
                        }
                    }

                    _colIdNv = TimCot(_nvCols, "ID", "MaNhanVien", "MaNV") ?? firstCol ?? "ID";
                    _colMaNvHienThi = TimCot(_nvCols, "MaNhanVienHienThi", "MaNV", "MaNhanVien");
                    _colAnhNv = TimCot(_nvCols, "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh");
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
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            Controls.Add(root);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(12, 6, 12, 6),
                Margin = new Padding(0, 0, 0, 6)
            };
            pnlHeader.Paint += (s, e) => Theme.DrawCardBorder(pnlHeader, e.Graphics, 3, Theme.Gold);
            root.Controls.Add(pnlHeader, 0, 0);

            pnlHeader.Controls.Add(new Label
            {
                Text = "QUẢN LÝ NHÂN VIÊN",
                Location = new Point(12, 6),
                AutoSize = true,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = navyDark
            });
            pnlHeader.Controls.Add(new Label
            {
                Text = "Quản lý thông tin cán bộ, phòng ban, chức vụ và gửi đơn duyệt",
                Location = new Point(12, 28),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(100, 116, 139)
            });

            Panel pnlGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(6),
                Margin = new Padding(0, 0, 0, 6)
            };
            pnlGrid.Paint += (s, e) => Theme.DrawCardBorder(pnlGrid, e.Graphics);
            root.Controls.Add(pnlGrid, 0, 1);

            dgvNhanVien = new DataGridView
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
                RowHeadersVisible = false,
                RowTemplate = { Height = 52 }
            };
            Theme.StyleGrid(dgvNhanVien);
            dgvNhanVien.SelectionChanged += DgvNhanVien_SelectionChanged;
            dgvNhanVien.CellDoubleClick += DgvNhanVien_CellDoubleClick; // click đúp -> xem chi tiết nhân viên
            pnlGrid.Controls.Add(dgvNhanVien);

            Panel pnlForm = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10),
                AutoScroll = true,
                Margin = new Padding(0, 0, 0, 6)
            };
            pnlForm.Paint += (s, e) => Theme.DrawCardBorder(pnlForm, e.Graphics);
            root.Controls.Add(pnlForm, 0, 2);

            pnlForm.Controls.Add(new Label
            {
                Text = "THÔNG TIN NHÂN VIÊN, PHÂN QUYỀN & TÀI KHOẢN LIÊN KẾT (TẠO ĐƠN GỬI CẤP TRÊN DUYỆT)",
                Location = new Point(10, 4),
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = navyDark
            });

            Panel pnlTopCard = new Panel
            {
                Dock = DockStyle.Top, Height = 140, // không cố định width; Anchor phải
                Location = new Point(10, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                BackColor = Theme.SurfaceSoft
            };
            pnlTopCard.Paint += (s, e) => Theme.DrawCardBorder(pnlTopCard, e.Graphics);
            pnlForm.Controls.Add(pnlTopCard);

            pnlTopCard.Controls.Add(new Label { Text = "Mã NV:", Location = new Point(14, 18), AutoSize = true });
            txtMaNv = new TextBox { Location = new Point(92, 15), Size = new Size(155, 24), ReadOnly = true, BackColor = Color.FromArgb(241, 245, 249) };
            pnlTopCard.Controls.Add(txtMaNv);

            pnlTopCard.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(14, 56), AutoSize = true });
            cboTrangThai = new ComboBox { Location = new Point(92, 53), Size = new Size(155, 24), DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "Đang làm việc", "Tạm nghỉ", "Nghỉ việc" });
            cboTrangThai.SelectedIndex = 0;
            pnlTopCard.Controls.Add(cboTrangThai);

            picAnhNv = new PictureBox
            {
                Location = new Point(265, 10),
                Size = new Size(88, 108),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White
            };
            pnlTopCard.Controls.Add(picAnhNv);

            pnlTopCard.Controls.Add(new Label { Text = "Ảnh nhân viên:", Location = new Point(366, 18), AutoSize = true, Font = new Font("Segoe UI", 8.8F, FontStyle.Bold) });
            txtDuongDanAnh = new TextBox { Location = new Point(456, 15), Size = new Size(340, 24), ReadOnly = true, BackColor = Color.White };
            pnlTopCard.Controls.Add(txtDuongDanAnh);

            btnChonAnh = TaoNut("Chọn ảnh", 366, 52, 92, navyDark, Color.White);
            btnChonAnh.Click += BtnChonAnh_Click;
            pnlTopCard.Controls.Add(btnChonAnh);

            btnBoAnh = TaoNut("Bỏ ảnh", 466, 52, 82, Color.FromArgb(226, 232, 240), textPrimary);
            btnBoAnh.Click += BtnBoAnh_Click;
            pnlTopCard.Controls.Add(btnBoAnh);

            TableLayoutPanel bottomCards = new TableLayoutPanel
            {
                Dock = DockStyle.Top, Height = 410, // không cố định width
                Location = new Point(10, 162),
                ColumnCount = 4,
                RowCount = 2,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            bottomCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            bottomCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 27F));
            bottomCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            bottomCards.RowStyles.Add(new RowStyle(SizeType.Absolute, 250F));
            bottomCards.RowStyles.Add(new RowStyle(SizeType.Absolute, 150F));
            bottomCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            pnlForm.Controls.Add(bottomCards);

            GroupBox gb1 = new GroupBox { Text = "1. Hồ sơ & CCCD", Dock = DockStyle.Fill, Padding = new Padding(8) };
            bottomCards.Controls.Add(gb1, 0, 0);

            int y1 = 22;
            txtHoTen = ThemFieldText(gb1, "Họ và tên:", ref y1);
            dtpNgaySinh = ThemFieldDate(gb1, "Ngày sinh:", ref y1);
            cboGioiTinh = ThemFieldCombo(gb1, "Giới tính:", new[] { "Nam", "Nữ", "Khác" }, ref y1);
            txtCccd = ThemFieldText(gb1, "CCCD:", ref y1);
            dtpNgayCap = ThemFieldDate(gb1, "Ngày cấp:", ref y1);
            txtNoiCap = ThemFieldText(gb1, "Nơi cấp:", ref y1);
            txtGhiChu = ThemFieldText(gb1, "Ghi chú:", ref y1);

            GroupBox gb2 = new GroupBox { Text = "2. Công tác & Liên hệ", Dock = DockStyle.Fill, Padding = new Padding(8) };
            bottomCards.Controls.Add(gb2, 1, 0);

            int y2 = 22;
            cboPhongBan = ThemFieldCombo(gb2, "Phòng ban:", new string[0], ref y2);
            cboChucVu = ThemFieldCombo(gb2, "Chức vụ:", new string[0], ref y2);
            txtDienThoai = ThemFieldText(gb2, "Điện thoại:", ref y2);
            txtEmail = ThemFieldText(gb2, "Email:", ref y2);
            txtDiaChi = ThemFieldText(gb2, "Địa chỉ:", ref y2);
            dtpNgayVaoLam = ThemFieldDate(gb2, "Ngày vào làm:", ref y2);
            cboLoaiHd = ThemFieldCombo(gb2, "Loại HĐ:", new[] { "Không xác định thời hạn", "Có thời hạn", "Thử việc" }, ref y2);

            gb2.Controls.Add(new Label { Text = "Lương:", Location = new Point(10, y2 + 3), Size = new Size(86, 20) });
            numLuong = new NumericUpDown
            {
                Location = new Point(100, y2),
                Size = new Size(165, 22),
                Maximum = 999999999999,
                ThousandsSeparator = true
            };
            gb2.Controls.Add(numLuong);

            GroupBox gb3 = new GroupBox { Text = "3. Phân quyền", Dock = DockStyle.Fill, Padding = new Padding(8) };
            bottomCards.Controls.Add(gb3, 2, 0);

            gb3.Controls.Add(new Label { Text = "Chức năng được phép truy cập:", Location = new Point(10, 20), AutoSize = true });
            clbChucNang = new CheckedListBox
            {
                Location = new Point(10, 40),
                Size = new Size(235, 165),
                CheckOnClick = true
            };
            clbChucNang.Items.AddRange(new object[]
            {
                "Quản lý hiện vật",
                "Loại hiện vật",
                "Phòng trưng bày",
                "Kho hiện vật",
                "Quản lý nhân sự",
                "Phiếu nhập",
                "Đơn duyệt",
                "Tài khoản",
                "Thống kê báo cáo"
            });
            gb3.Controls.Add(clbChucNang);

            chkChoPhepThaoTac = new CheckBox
            {
                Text = "Cho phép thao tác (bỏ chọn = Chỉ xem)",
                Location = new Point(10, 212),
                Size = new Size(245, 22),
                Checked = true
            };
            gb3.Controls.Add(chkChoPhepThaoTac);

            GroupBox gb4 = new GroupBox { Text = "4. Tài khoản liên kết", Dock = DockStyle.Fill, Padding = new Padding(8) };
            bottomCards.Controls.Add(gb4, 3, 0);

            chkLienKetTk = new CheckBox
            {
                Text = "Liên kết tạo TK khi thêm NV mới",
                Location = new Point(10, 22),
                Size = new Size(245, 22)
            };
            gb4.Controls.Add(chkLienKetTk);

            int y4 = 50;
            txtTenDn = ThemFieldText(gb4, "Tên ĐN:", ref y4);
            txtMatKhau = ThemFieldText(gb4, "Mật khẩu:", ref y4);
            txtMatKhau.UseSystemPasswordChar = true;
            cboVaiTroTk = ThemFieldCombo(gb4, "Vai trò TK:", new[] { "NhapLieu", "QuanTri", "CapTren" }, ref y4);

            gb4.Controls.Add(new Label
            {
                Text = "Mặc định mật khẩu 123456 nếu để trống khi tạo tài khoản mới.",
                Location = new Point(10, y4 + 6),
                Size = new Size(245, 36),
                ForeColor = Color.FromArgb(71, 85, 105),
                Font = new Font("Segoe UI", 8.2F)
            });

            GroupBox gb5 = new GroupBox { Text = "5. Thông tin mở rộng", Dock = DockStyle.Fill, Padding = new Padding(8) };
            bottomCards.Controls.Add(gb5, 0, 1);
            bottomCards.SetColumnSpan(gb5, 4);

            TableLayoutPanel extraGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 4,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            extraGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
            extraGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            extraGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            extraGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            for (int i = 0; i < 4; i++) extraGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 25F));
            gb5.Controls.Add(extraGrid);

            txtQueQuan = ThemFieldExtra(extraGrid, 0, "Quê quán:");
            txtDanToc = ThemFieldExtra(extraGrid, 1, "Dân tộc:");
            txtTonGiao = ThemFieldExtra(extraGrid, 2, "Tôn giáo:");
            txtTrinhDoHocVan = ThemFieldExtra(extraGrid, 3, "Trình độ học vấn:");
            txtTinhTrangHonNhan = ThemFieldExtra(extraGrid, 4, "Tình trạng hôn nhân:");
            txtHoanCanhGiaDinh = ThemFieldExtra(extraGrid, 5, "Hoàn cảnh gia đình:");
            txtCongTacChinhTri = ThemFieldExtra(extraGrid, 6, "Công tác chính trị:");

            Panel pnlActions = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(10, 7, 10, 7)
            };
            pnlActions.Paint += (s, e) => VeVien(pnlActions, e.Graphics);
            root.Controls.Add(pnlActions, 0, 3);

            btnThemDeXuat = TaoNut("Gửi đơn thêm NV", 10, 8, 130, navyMid, Color.White);
            btnThemDeXuat.Click += BtnThemDeXuat_Click;
            pnlActions.Controls.Add(btnThemDeXuat);

            btnSuaDeXuat = TaoNut("Gửi đơn sửa NV", 148, 8, 130, Color.FromArgb(30, 64, 175), Color.White);
            btnSuaDeXuat.Click += BtnSuaDeXuat_Click;
            pnlActions.Controls.Add(btnSuaDeXuat);

            btnXoaDeXuat = TaoNut("Gửi đơn xóa NV", 286, 8, 130, Color.FromArgb(158, 48, 54), Color.White);
            btnXoaDeXuat.Click += BtnXoaDeXuat_Click;
            pnlActions.Controls.Add(btnXoaDeXuat);

            btnLamMoi = TaoNut("Làm mới", 424, 8, 96, Color.FromArgb(226, 232, 240), textPrimary);
            btnLamMoi.Click += (s, e) => XoaTrangForm();
            pnlActions.Controls.Add(btnLamMoi);
        }

        private TextBox ThemFieldExtra(TableLayoutPanel host, int index, string label)
        {
            int row = index / 2;
            int col = (index % 2) * 2;
            Label lbl = new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Margin = new Padding(4, 2, 4, 2)
            };
            TextBox tb = new TextBox
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(4, 2, 8, 2)
            };
            host.Controls.Add(lbl, col, row);
            host.Controls.Add(tb, col + 1, row);
            return tb;
        }

        private TextBox ThemFieldText(Control parent, string label, ref int y)
        {
            parent.Controls.Add(new Label { Text = label, Location = new Point(10, y + 3), Size = new Size(86, 20) });
            TextBox tb = new TextBox { Location = new Point(100, y), Size = new Size(165, 22) };
            parent.Controls.Add(tb);
            y += 28;
            return tb;
        }

        private DateTimePicker ThemFieldDate(Control parent, string label, ref int y)
        {
            parent.Controls.Add(new Label { Text = label, Location = new Point(10, y + 3), Size = new Size(86, 20) });
            DateTimePicker dtp = new DateTimePicker
            {
                Location = new Point(100, y),
                Size = new Size(165, 22),
                Format = DateTimePickerFormat.Short
            };
            parent.Controls.Add(dtp);
            y += 28;
            return dtp;
        }

        private ComboBox ThemFieldCombo(Control parent, string label, string[] items, ref int y)
        {
            parent.Controls.Add(new Label { Text = label, Location = new Point(10, y + 3), Size = new Size(86, 20) });
            ComboBox cb = new ComboBox
            {
                Location = new Point(100, y),
                Size = new Size(165, 22),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            if (items != null && items.Length > 0)
            {
                cb.Items.AddRange(items.Cast<object>().ToArray());
                cb.SelectedIndex = 0;
            }
            parent.Controls.Add(cb);
            y += 28;
            return cb;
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

        private void VeVien(Control ctrl, Graphics g)
        {
            using (Pen p = new Pen(borderSubtle, 1f))
            {
                g.DrawRectangle(p, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
            }
        }

        private void TaiDanhMucCombobox()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (BangTonTai(conn, "PhongBan"))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM PhongBan", conn))
                        {
                            DataTable dtPb = new DataTable();
                            da.Fill(dtPb);
                            if (dtPb.Rows.Count > 0)
                            {
                                string valCol = dtPb.Columns.Contains("MaPhongBan") ? "MaPhongBan" : dtPb.Columns[0].ColumnName;
                                string dispCol = dtPb.Columns.Contains("TenPhongBan") ? "TenPhongBan" : valCol;
                                cboPhongBan.DataSource = dtPb;
                                cboPhongBan.ValueMember = valCol;
                                cboPhongBan.DisplayMember = dispCol;
                            }
                        }
                    }

                    if (BangTonTai(conn, "ChucVu"))
                    {
                        using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM ChucVu", conn))
                        {
                            DataTable dtCv = new DataTable();
                            da.Fill(dtCv);
                            if (dtCv.Rows.Count > 0)
                            {
                                string valCol = dtCv.Columns.Contains("MaChucVu") ? "MaChucVu" : dtCv.Columns[0].ColumnName;
                                string dispCol = dtCv.Columns.Contains("TenChucVu") ? "TenChucVu" : valCol;
                                cboChucVu.DataSource = dtCv;
                                cboChucVu.ValueMember = valCol;
                                cboChucVu.DisplayMember = dispCol;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu chưa có bảng danh mục
            }
        }

        // Ẩn cột kỹ thuật/ảnh thô; ưu tiên mã nhân viên lên đầu.
        private void AnCotKyThuatNhanVien()
        {
            if (dgvNhanVien.Columns == null) return;
            string[] hide = { "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh", "TrangThaiXoa", "MatKhau", "Password", "PasswordHash" };
            foreach (DataGridViewColumn c in dgvNhanVien.Columns)
                if (hide.Any(h => c.Name.Equals(h, StringComparison.OrdinalIgnoreCase))) c.Visible = false;
            // Mã nhân viên: hiện, đứng trước ảnh.
            if (!string.IsNullOrWhiteSpace(_colMaNvHienThi) && dgvNhanVien.Columns.Contains(_colMaNvHienThi))
            {
                dgvNhanVien.Columns[_colMaNvHienThi].Visible = true;
                dgvNhanVien.Columns[_colMaNvHienThi].DisplayIndex = 0;
            }
            else if (dgvNhanVien.Columns.Contains(_colIdNv))
            {
                dgvNhanVien.Columns[_colIdNv].Visible = true;
                dgvNhanVien.Columns[_colIdNv].DisplayIndex = 0;
            }
        }

        private static bool BangTonTai(SqlConnection conn, string tableName)
        {
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE='BASE TABLE' AND TABLE_NAME=@T", conn))
            {
                cmd.Parameters.AddWithValue("@T", tableName);
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private void GiaiPhongAnhLuoi()
        {
            foreach (var img in _gridImages)
            {
                if (img != null) img.Dispose();
            }
            _gridImages.Clear();
        }

        public void TaiDanhSachNhanVien()
        {
            try
            {
                DoCauTrucBangNhanVien();
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string orderCol = _nvCols.Contains(_colIdNv) ? $" ORDER BY [{_colIdNv}] DESC" : "";
                    using (SqlDataAdapter da = new SqlDataAdapter($"SELECT * FROM [NhanVien]{orderCol}", conn))
                    {
                        _dtNhanVien = new DataTable();
                        da.Fill(_dtNhanVien);
                    }
                }

                dgvNhanVien.DataSource = null;
                dgvNhanVien.Columns.Clear();
                GiaiPhongAnhLuoi();

                dgvNhanVien.DataSource = _dtNhanVien;
                AnCotKyThuatNhanVien();
                ChuyenCotAnhThanhHinhAnh();

                if (dgvNhanVien.Rows.Count > 0)
                {
                    dgvNhanVien.Rows[0].Selected = true;
                    DataRowView drv = dgvNhanVien.Rows[0].DataBoundItem as DataRowView;
                    if (drv != null)
                        DoDuLieuLenForm(drv.Row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách nhân viên:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Chuyển cột ảnh nhân viên thành ẢNH; bỏ trùng; đặt ngay sau mã nhân viên; chỉ giữ 1 ảnh.
        private void ChuyenCotAnhThanhHinhAnh()
        {
            if (dgvNhanVien.DataSource == null || _dtNhanVien == null) return;

            var anhCols = dgvNhanVien.Columns.Cast<DataGridViewColumn>()
                .Where(c => c.Name.IndexOf("Anh", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            c.Name.IndexOf("Hinh", StringComparison.OrdinalIgnoreCase) >= 0 ||
                            c.HeaderText.IndexOf("Ảnh", StringComparison.OrdinalIgnoreCase) >= 0)
                .Select(c => c.Name).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
            foreach (var name in anhCols) if (dgvNhanVien.Columns.Contains(name)) dgvNhanVien.Columns.Remove(name);

            string anhColName = _colAnhNv ??
                _dtNhanVien.Columns.Cast<DataColumn>()
                    .FirstOrDefault(c => c.ColumnName.IndexOf("Anh", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         c.ColumnName.IndexOf("Hinh", StringComparison.OrdinalIgnoreCase) >= 0)?.ColumnName;
            if (string.IsNullOrWhiteSpace(anhColName) || !_dtNhanVien.Columns.Contains(anhColName)) return;

            DataGridViewImageColumn imgCol = new DataGridViewImageColumn
            {
                Name = "__AnhNhanVien",
                DataPropertyName = "",
                HeaderText = "Ảnh",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 64, MinimumWidth = 64,
                DefaultCellStyle = new DataGridViewCellStyle { NullValue = null }
            };
            dgvNhanVien.Columns.Insert(0, imgCol);

            foreach (DataGridViewRow row in dgvNhanVien.Rows)
            {
                DataRowView drv = row.DataBoundItem as DataRowView;
                if (drv == null) continue;
                string rawPath = drv.Row[anhColName]?.ToString() ?? "";
                Image loaded = MauPhieuRenderer.TaiAnhAnToan(rawPath);
                if (loaded != null) { _gridImages.Add(loaded); row.Cells["__AnhNhanVien"].Value = loaded; }
                else row.Cells["__AnhNhanVien"].Value = null;
            }

            int maIdx = -1;
            foreach (DataGridViewColumn c in dgvNhanVien.Columns)
            {
                if (c.Name.Equals(_colMaNvHienThi, StringComparison.OrdinalIgnoreCase) ||
                    c.Name.Equals(_colIdNv, StringComparison.OrdinalIgnoreCase) ||
                    c.HeaderText.IndexOf("Mã NV", StringComparison.OrdinalIgnoreCase) >= 0 ||
                    c.HeaderText.IndexOf("MaNhanVien", StringComparison.OrdinalIgnoreCase) >= 0)
                { maIdx = c.DisplayIndex; break; }
            }
            if (maIdx >= 0) dgvNhanVien.Columns["__AnhNhanVien"].DisplayIndex = Math.Min(maIdx + 1, dgvNhanVien.Columns.Count - 1);
            else dgvNhanVien.Columns["__AnhNhanVien"].DisplayIndex = 0;
        }

        // Xem chi tiết nhân viên khi nhấp đúp.
        private void DgvNhanVien_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var drv = dgvNhanVien.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;
            var sb = new System.Text.StringBuilder();
            foreach (DataColumn col in drv.Row.Table.Columns)
            {
                string v = drv.Row[col] == null || drv.Row[col] == DBNull.Value ? "—" : drv.Row[col].ToString();
                if (v.Contains("Anh") || v.Contains("Hinh")) continue;
                sb.AppendLine($"{col.ColumnName}: {v}");
            }
            MessageBox.Show(sb.ToString(), "Chi tiết nhân viên", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvNhanVien_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;
            DataRowView drv = dgvNhanVien.CurrentRow.DataBoundItem as DataRowView;
            if (drv != null)
            {
                DoDuLieuLenForm(drv.Row);
            }
        }

        private void DoDuLieuLenForm(DataRow row)
        {
            if (row == null) return;

            string idVal = LayCot(row, _colIdNv, "ID", "MaNhanVien", "MaNV");
            string maHienThi = LayCot(row, _colMaNvHienThi ?? "MaNhanVienHienThi", "MaNV", "MaNhanVien");
            txtMaNv.Text = !string.IsNullOrWhiteSpace(maHienThi)
                ? maHienThi
                : (!string.IsNullOrWhiteSpace(idVal) ? "NV" + idVal.PadLeft(6, '0') : "");

            txtHoTen.Text = LayCot(row, "HoTen", "TenNhanVien");
            if (DateTime.TryParse(LayCot(row, "NgaySinh"), out DateTime ns))
                dtpNgaySinh.Value = ns;

            string gt = LayCot(row, "GioiTinh");
            if (!string.IsNullOrWhiteSpace(gt) && cboGioiTinh.Items.Contains(gt))
                cboGioiTinh.SelectedItem = gt;

            txtCccd.Text = LayCot(row, "CCCD", "CMND");
            if (DateTime.TryParse(LayCot(row, "NgayCapCCCD", "NgayCap"), out DateTime nc))
                dtpNgayCap.Value = nc;
            txtNoiCap.Text = LayCot(row, "NoiCapCCCD", "NoiCap");
            txtGhiChu.Text = LayCot(row, "GhiChu");
            txtQueQuan.Text = LayCot(row, "QueQuan");
            txtDanToc.Text = LayCot(row, "DanToc");
            txtTonGiao.Text = LayCot(row, "TonGiao");
            txtTrinhDoHocVan.Text = LayCot(row, "TrinhDoHocVan");
            txtTinhTrangHonNhan.Text = LayCot(row, "TinhTrangHonNhan");
            txtHoanCanhGiaDinh.Text = LayCot(row, "HoanCanhGiaDinh");
            txtCongTacChinhTri.Text = LayCot(row, "CongTacChinhTri");

            string pb = LayCot(row, "MaPhongBan", "PhongBan");
            if (!string.IsNullOrWhiteSpace(pb))
                ChonGiaTriCombo(cboPhongBan, pb);

            string cv = LayCot(row, "MaChucVu", "ChucVu");
            if (!string.IsNullOrWhiteSpace(cv))
                ChonGiaTriCombo(cboChucVu, cv);

            txtDienThoai.Text = LayCot(row, "DienThoai", "SoDienThoai");
            txtEmail.Text = LayCot(row, "Email");
            txtDiaChi.Text = LayCot(row, "DiaChi");

            if (DateTime.TryParse(LayCot(row, "NgayVaoLam"), out DateTime nvl))
                dtpNgayVaoLam.Value = nvl;

            string lhd = LayCot(row, "LoaiHopDong");
            if (!string.IsNullOrWhiteSpace(lhd) && cboLoaiHd.Items.Contains(lhd))
                cboLoaiHd.SelectedItem = lhd;

            if (decimal.TryParse(LayCot(row, "Luong"), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal luong) ||
                decimal.TryParse(LayCot(row, "Luong"), NumberStyles.Any, CultureInfo.GetCultureInfo("vi-VN"), out luong))
            {
                numLuong.Value = Math.Min(numLuong.Maximum, Math.Max(numLuong.Minimum, luong));
            }
            else
            {
                numLuong.Value = 0;
            }

            string tt = LayCot(row, "TrangThai");
            if (!string.IsNullOrWhiteSpace(tt) && cboTrangThai.Items.Contains(tt))
                cboTrangThai.SelectedItem = tt;

            string anhCol = _colAnhNv ?? "AnhDaiDien";
            string anhPath = LayCot(row, anhCol, "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh");
            txtDuongDanAnh.Text = anhPath;

            if (picAnhNv.Image != null)
            {
                var old = picAnhNv.Image;
                picAnhNv.Image = null;
                old.Dispose();
            }
            picAnhNv.Image = MauPhieuRenderer.TaiAnhAnToan(anhPath);
        }

        private static string LayCot(DataRow row, params string[] cols)
        {
            if (row == null || row.Table == null) return "";
            foreach (var c in cols)
            {
                if (!string.IsNullOrWhiteSpace(c) && row.Table.Columns.Contains(c) && row[c] != DBNull.Value)
                {
                    return row[c]?.ToString()?.Trim() ?? "";
                }
            }
            return "";
        }

        private static void ChonGiaTriCombo(ComboBox cb, string val)
        {
            if (cb == null || cb.Items.Count == 0) return;
            if (!string.IsNullOrWhiteSpace(cb.ValueMember))
            {
                cb.SelectedValue = val;
                if (cb.SelectedIndex >= 0) return;
            }
            for (int i = 0; i < cb.Items.Count; i++)
            {
                if (string.Equals(cb.Items[i].ToString(), val, StringComparison.OrdinalIgnoreCase))
                {
                    cb.SelectedIndex = i;
                    return;
                }
            }
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh nhân viên";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AnhNhanVien");
                        Directory.CreateDirectory(dir);
                        string ext = Path.GetExtension(ofd.FileName);
                        string ma = string.IsNullOrWhiteSpace(txtMaNv.Text) ? "NV" : txtMaNv.Text.Trim();
                        string dest = Path.Combine(dir, $"{ma}_{DateTime.Now:yyyyMMddHHmmss}{ext}");
                        File.Copy(ofd.FileName, dest, overwrite: true);

                        txtDuongDanAnh.Text = dest;
                        if (picAnhNv.Image != null)
                        {
                            var old = picAnhNv.Image;
                            picAnhNv.Image = null;
                            old.Dispose();
                        }
                        picAnhNv.Image = MauPhieuRenderer.TaiAnhAnToan(dest);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi lưu ảnh:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnBoAnh_Click(object sender, EventArgs e)
        {
            txtDuongDanAnh.Clear();
            if (picAnhNv.Image != null)
            {
                var old = picAnhNv.Image;
                picAnhNv.Image = null;
                old.Dispose();
            }
        }

        private void XoaTrangForm()
        {
            txtMaNv.Clear();
            txtHoTen.Clear();
            txtCccd.Clear();
            txtNoiCap.Clear();
            txtGhiChu.Clear();
            txtQueQuan.Clear();
            txtDanToc.Clear();
            txtTonGiao.Clear();
            txtTrinhDoHocVan.Clear();
            txtTinhTrangHonNhan.Clear();
            txtHoanCanhGiaDinh.Clear();
            txtCongTacChinhTri.Clear();
            txtDienThoai.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();
            numLuong.Value = 0;
            cboTrangThai.SelectedIndex = 0;
            BtnBoAnh_Click(null, EventArgs.Empty);
            for (int i = 0; i < clbChucNang.Items.Count; i++)
                clbChucNang.SetItemChecked(i, false);
        }

        private string LayChuoiQuyenChon()
        {
            var checkedItems = clbChucNang.CheckedItems.Cast<object>().Select(x => x.ToString()).ToList();
            return string.Join(",", checkedItems);
        }

        private void BtnThemDeXuat_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ và tên nhân viên.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            string payload = TaoJsonPayload("THEM", "");
            GuiDonDuyet("THEM", "Đề xuất thêm mới nhân viên: " + txtHoTen.Text.Trim(), txtMaNv.Text.Trim(), payload);
        }

        private void BtnSuaDeXuat_Click(object sender, EventArgs e)
        {
            DataRowView drv = dgvNhanVien.CurrentRow != null ? dgvNhanVien.CurrentRow.DataBoundItem as DataRowView : null;
            if (drv == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần sửa.", "Chưa chọn bản ghi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDoiTuong = LayCot(drv.Row, _colIdNv, "ID", "MaNhanVien", "MaNV");
            string payload = TaoJsonPayload("SUA", maDoiTuong);
            GuiDonDuyet("SUA", "Đề xuất cập nhật nhân viên: " + txtHoTen.Text.Trim(), maDoiTuong, payload);
        }

        private void BtnXoaDeXuat_Click(object sender, EventArgs e)
        {
            DataRowView drv = dgvNhanVien.CurrentRow != null ? dgvNhanVien.CurrentRow.DataBoundItem as DataRowView : null;
            if (drv == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên cần xóa.", "Chưa chọn bản ghi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string maDoiTuong = LayCot(drv.Row, _colIdNv, "ID", "MaNhanVien", "MaNV");
            string payload = TaoJsonPayload("XOA", maDoiTuong);
            GuiDonDuyet("XOA", "Đề xuất xóa nhân viên: " + txtHoTen.Text.Trim(), maDoiTuong, payload);
        }

        private string TaoJsonPayload(string hanhDong, string maDoiTuong)
        {
            string pbVal = cboPhongBan.SelectedValue != null ? cboPhongBan.SelectedValue.ToString() : cboPhongBan.Text;
            string cvVal = cboChucVu.SelectedValue != null ? cboChucVu.SelectedValue.ToString() : cboChucVu.Text;

            var dict = new Dictionary<string, string>
            {
                ["BangDuLieu"] = "NhanVien",
                ["HanhDong"] = hanhDong,
                ["MaDoiTuong"] = maDoiTuong,
                ["MaNhanVienHienThi"] = txtMaNv.Text.Trim(),
                ["HoTen"] = txtHoTen.Text.Trim(),
                ["NgaySinh"] = dtpNgaySinh.Value.ToString("yyyy-MM-dd"),
                ["GioiTinh"] = cboGioiTinh.Text,
                ["CCCD"] = txtCccd.Text.Trim(),
                ["NgayCapCCCD"] = dtpNgayCap.Value.ToString("yyyy-MM-dd"),
                ["NoiCapCCCD"] = txtNoiCap.Text.Trim(),
                ["QueQuan"] = txtQueQuan.Text.Trim(),
                ["DanToc"] = txtDanToc.Text.Trim(),
                ["TonGiao"] = txtTonGiao.Text.Trim(),
                ["TrinhDoHocVan"] = txtTrinhDoHocVan.Text.Trim(),
                ["TinhTrangHonNhan"] = txtTinhTrangHonNhan.Text.Trim(),
                ["HoanCanhGiaDinh"] = txtHoanCanhGiaDinh.Text.Trim(),
                ["CongTacChinhTri"] = txtCongTacChinhTri.Text.Trim(),
                ["PhongBan"] = cboPhongBan.Text,
                ["MaPhongBan"] = pbVal,
                ["ChucVu"] = cboChucVu.Text,
                ["MaChucVu"] = cvVal,
                ["DienThoai"] = txtDienThoai.Text.Trim(),
                ["Email"] = txtEmail.Text.Trim(),
                ["DiaChi"] = txtDiaChi.Text.Trim(),
                ["NgayVaoLam"] = dtpNgayVaoLam.Value.ToString("yyyy-MM-dd"),
                ["LoaiHopDong"] = cboLoaiHd.Text,
                ["Luong"] = numLuong.Value.ToString(CultureInfo.InvariantCulture),
                ["TrangThai"] = cboTrangThai.Text,
                ["GhiChu"] = txtGhiChu.Text.Trim(),
                ["QuyenChucNang"] = LayChuoiQuyenChon(),
                ["ChoPhepThaoTac"] = chkChoPhepThaoTac.Checked ? "1" : "0",
                ["TaoTaiKhoan"] = chkLienKetTk.Checked ? "1" : "0",
                ["TenDangNhap"] = txtTenDn.Text.Trim(),
                ["MatKhau"] = txtMatKhau.Text,
                ["VaiTro"] = cboVaiTroTk.Text,
                ["AnhDaiDien"] = txtDuongDanAnh.Text.Trim(),
                ["HinhAnh"] = txtDuongDanAnh.Text.Trim()
            };

            var sb = new StringBuilder();
            sb.Append("{");
            bool first = true;
            foreach (var kv in dict)
            {
                if (!first) sb.Append(",");
                first = false;
                string escVal = (kv.Value ?? "")
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "")
                    .Replace("\n", "\\n");
                sb.Append($"\"{kv.Key}\":\"{escVal}\"");
            }
            sb.Append("}");
            return sb.ToString();
        }

        private static object LayGiaTriMaNhanVienTao(SqlConnection conn, string dataType)
        {
            bool isNumeric = !string.IsNullOrWhiteSpace(dataType) &&
                             (dataType.IndexOf("int", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              dataType.IndexOf("num", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              dataType.IndexOf("dec", StringComparison.OrdinalIgnoreCase) >= 0);

            try
            {
                var svcType = typeof(HeThongService);
                string[] propNames = { "MaNhanVienHienTai", "MaNhanVien", "IDNhanVien", "MaNVHienTai", "MaNV", "UserId" };
                foreach (var name in propNames)
                {
                    var p = svcType.GetProperty(name, BindingFlags.Public | BindingFlags.Static);
                    if (p != null)
                    {
                        var val = p.GetValue(null, null);
                        if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                        {
                            if (isNumeric && int.TryParse(val.ToString(), out int idInt))
                                return idInt;
                            if (!isNumeric)
                                return val.ToString().Trim();
                        }
                    }
                    var f = svcType.GetField(name, BindingFlags.Public | BindingFlags.Static);
                    if (f != null)
                    {
                        var val = f.GetValue(null);
                        if (val != null && !string.IsNullOrWhiteSpace(val.ToString()))
                        {
                            if (isNumeric && int.TryParse(val.ToString(), out int idInt))
                                return idInt;
                            if (!isNumeric)
                                return val.ToString().Trim();
                        }
                    }
                }
            }
            catch
            {
                // Fallback DB
            }

            try
            {
                string tenDn = "";
                try { tenDn = HeThongService.TenDangNhapHienTai ?? ""; } catch { }

                if (!string.IsNullOrWhiteSpace(tenDn) && BangTonTai(conn, "TaiKhoan"))
                {
                    using (SqlCommand cmdTk = new SqlCommand("SELECT TOP 1 * FROM [TaiKhoan] WHERE [TenDangNhap] = @U", conn))
                    {
                        cmdTk.Parameters.AddWithValue("@U", tenDn);
                        using (SqlDataReader rTk = cmdTk.ExecuteReader())
                        {
                            if (rTk.Read())
                            {
                                for (int i = 0; i < rTk.FieldCount; i++)
                                {
                                    string colN = rTk.GetName(i);
                                    if (colN.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        colN.IndexOf("NV", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        if (rTk[i] != DBNull.Value && !string.IsNullOrWhiteSpace(rTk[i].ToString()))
                                        {
                                            if (isNumeric && int.TryParse(rTk[i].ToString(), out int idInt))
                                                return idInt;
                                            if (!isNumeric)
                                                return rTk[i].ToString().Trim();
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (BangTonTai(conn, "NhanVien"))
                {
                    using (SqlCommand cmdNv = new SqlCommand("SELECT TOP 1 * FROM [NhanVien]", conn))
                    using (SqlDataReader rNv = cmdNv.ExecuteReader())
                    {
                        if (rNv.Read() && rNv[0] != DBNull.Value)
                        {
                            if (isNumeric && int.TryParse(rNv[0].ToString(), out int firstId))
                                return firstId;
                            if (!isNumeric)
                                return rNv[0].ToString().Trim();
                        }
                    }
                }
            }
            catch
            {
                // Bỏ qua
            }

            return isNumeric ? (object)1 : "NV000001";
        }

        private void GuiDonDuyet(string hanhDong, string tieuDe, string maDoiTuong, string payloadJson)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    var colTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                    using (SqlCommand cmdC = new SqlCommand(
                        "SELECT COLUMN_NAME, DATA_TYPE FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'DonDuyet'", conn))
                    using (SqlDataReader r = cmdC.ExecuteReader())
                    {
                        while (r.Read())
                            colTypes[r.GetString(0)] = r.IsDBNull(1) ? "" : r.GetString(1);
                    }

                    var cols = new HashSet<string>(colTypes.Keys, StringComparer.OrdinalIgnoreCase);
                    var insertCols = new List<string>();
                    var paramNames = new List<string>();
                    var sqlParams = new List<SqlParameter>();

                    void AddIfExists(string col, object val, string paramName)
                    {
                        if (cols.Contains(col))
                        {
                            insertCols.Add($"[{col}]");
                            paramNames.Add(paramName);
                            sqlParams.Add(new SqlParameter(paramName, val ?? DBNull.Value));
                        }
                    }

                    string nguoiLap = "";
                    try { nguoiLap = HeThongService.TenDangNhapHienTai ?? ""; } catch { }

                    object maNvTao = LayGiaTriMaNhanVienTao(conn, colTypes.ContainsKey("MaNhanVienTao") ? colTypes["MaNhanVienTao"] : "int");

                    AddIfExists("SoPhieu", "DD" + DateTime.Now.ToString("yyMMddHHmmss"), "@SoPhieu");
                    AddIfExists("LoaiDon", "NhanVien_" + hanhDong, "@LoaiDon");
                    AddIfExists("BangDuLieu", "NhanVien", "@BangDuLieu");
                    AddIfExists("HanhDong", hanhDong, "@HanhDong");
                    AddIfExists("TieuDe", tieuDe, "@TieuDe");
                    AddIfExists("NoiDung", tieuDe, "@NoiDung");
                    AddIfExists("MaDoiTuong", string.IsNullOrWhiteSpace(maDoiTuong) ? (object)DBNull.Value : maDoiTuong, "@MaDoiTuong");
                    AddIfExists("DuLieuDeXuat", payloadJson, "@Payload");
                    AddIfExists("Payload", payloadJson, "@Payload");
                    AddIfExists("ChiTietJson", payloadJson, "@Payload");
                    AddIfExists("TrangThai", "ChoDuyet", "@TrangThai");
                    AddIfExists("TrangThaiDuyet", "ChoDuyet", "@TrangThai");
                    AddIfExists("NguoiLap", nguoiLap, "@NguoiLap");
                    AddIfExists("NguoiTao", nguoiLap, "@NguoiLap");
                    AddIfExists("MaNhanVienTao", maNvTao, "@MaNhanVienTao");
                    AddIfExists("NgayLap", DateTime.Now, "@NgayLap");
                    AddIfExists("NgayTao", DateTime.Now, "@NgayLap");

                    if (insertCols.Count == 0)
                        throw new InvalidOperationException("Không xác định được cột hợp lệ trên bảng DonDuyet.");

                    string sql = $"INSERT INTO [DonDuyet] ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", paramNames)})";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        foreach (var p in sqlParams) cmd.Parameters.Add(p);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Đã gửi đơn duyệt thành công.", "Gửi đơn duyệt",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi đơn duyệt:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public static void DongBoDuLieuDonDuyetVaoNhanVien(DataRow rowDonDuyet)
        {
            if (rowDonDuyet == null) return;

            var d = MauPhieuRenderer.DocPayload(
                MauPhieuRenderer.LayGiaTri(null, rowDonDuyet, "DuLieuDeXuat", "Payload", "ChiTietJson"));

            string bang = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "BangDuLieu", "PhanHe");
            if (!string.Equals(bang, "NhanVien", StringComparison.OrdinalIgnoreCase))
                return;

            string hanhDong = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "HanhDong", "ThaoTac").ToUpperInvariant();
            string maDoiTuong = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaDoiTuong");

            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();
                var nvCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                using (SqlCommand cmdC = new SqlCommand(
                    "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'NhanVien'", conn))
                using (SqlDataReader r = cmdC.ExecuteReader())
                {
                    while (r.Read()) nvCols.Add(r.GetString(0));
                }

                string idCol = TimCot(nvCols, "ID", "MaNhanVien", "MaNV");

                if (hanhDong == "XOA" && !string.IsNullOrWhiteSpace(maDoiTuong) && !string.IsNullOrWhiteSpace(idCol))
                {
                    using (SqlCommand cmdDel = new SqlCommand($"DELETE FROM [NhanVien] WHERE [{idCol}] = @Id", conn))
                    {
                        cmdDel.Parameters.AddWithValue("@Id", maDoiTuong);
                        cmdDel.ExecuteNonQuery();
                    }
                    return;
                }

                var fieldMap = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                void SetColIfExist(object val, params string[] candidates)
                {
                    string col = TimCot(nvCols, candidates);
                    if (!string.IsNullOrWhiteSpace(col) && !string.Equals(col, idCol, StringComparison.OrdinalIgnoreCase))
                    {
                        fieldMap[col] = val ?? DBNull.Value;
                    }
                }

                string hoTen = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "HoTen", "TenNhanVien");
                string ngaySinhStr = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "NgaySinh");
                string gioiTinh = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "GioiTinh");
                string cccd = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "CCCD", "CMND");
                string ngayCapStr = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "NgayCapCCCD", "NgayCap");
                string noiCap = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "NoiCapCCCD", "NoiCap");
                string dienThoai = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "DienThoai", "SoDienThoai");
                string email = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "Email");
                string diaChi = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "DiaChi");
                string maPb = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaPhongBan", "PhongBan");
                string maCv = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaChucVu", "ChucVu");
                string ngayVaoLamStr = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "NgayVaoLam");
                string loaiHd = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "LoaiHopDong");
                string luongStr = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "Luong");
                string trangThai = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "TrangThai");
                string ghiChu = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "GhiChu");
                string anhPath = MauPhieuRenderer.LayDuongDanAnh(rowDonDuyet);
                string maNvHienThi = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaNhanVienHienThi", "MaNV");

                SetColIfExist(string.IsNullOrWhiteSpace(maNvHienThi) ? (object)DBNull.Value : maNvHienThi, "MaNhanVienHienThi", "MaNV");
                SetColIfExist(hoTen, "HoTen", "TenNhanVien");
                SetColIfExist(DateTime.TryParse(ngaySinhStr, out DateTime ns) ? (object)ns : DBNull.Value, "NgaySinh");
                SetColIfExist(gioiTinh, "GioiTinh");
                SetColIfExist(cccd, "CCCD", "CMND");
                SetColIfExist(DateTime.TryParse(ngayCapStr, out DateTime nc) ? (object)nc : DBNull.Value, "NgayCapCCCD", "NgayCap");
                SetColIfExist(noiCap, "NoiCapCCCD", "NoiCap");
                SetColIfExist(dienThoai, "DienThoai", "SoDienThoai");
                SetColIfExist(email, "Email");
                SetColIfExist(diaChi, "DiaChi");
                SetColIfExist(string.IsNullOrWhiteSpace(maPb) ? (object)DBNull.Value : maPb, "MaPhongBan", "PhongBan");
                SetColIfExist(string.IsNullOrWhiteSpace(maCv) ? (object)DBNull.Value : maCv, "MaChucVu", "ChucVu");
                SetColIfExist(DateTime.TryParse(ngayVaoLamStr, out DateTime nvl) ? (object)nvl : DBNull.Value, "NgayVaoLam");
                SetColIfExist(loaiHd, "LoaiHopDong");

                if (decimal.TryParse(luongStr, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal luong) ||
                    decimal.TryParse(luongStr, NumberStyles.Any, CultureInfo.GetCultureInfo("vi-VN"), out luong))
                {
                    SetColIfExist(luong, "Luong");
                }

                SetColIfExist(string.IsNullOrWhiteSpace(trangThai) ? "Đang làm việc" : trangThai, "TrangThai");
                SetColIfExist(ghiChu, "GhiChu");
                SetColIfExist(string.IsNullOrWhiteSpace(anhPath) ? (object)DBNull.Value : anhPath, "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh");

                bool exists = false;
                if (!string.IsNullOrWhiteSpace(maDoiTuong) && !string.IsNullOrWhiteSpace(idCol))
                {
                    using (SqlCommand cmdChk = new SqlCommand($"SELECT COUNT(*) FROM [NhanVien] WHERE [{idCol}] = @Id", conn))
                    {
                        cmdChk.Parameters.AddWithValue("@Id", maDoiTuong);
                        exists = Convert.ToInt32(cmdChk.ExecuteScalar()) > 0;
                    }
                }

                if (exists && !string.IsNullOrWhiteSpace(idCol))
                {
                    var setClauses = new List<string>();
                    using (SqlCommand cmdUpd = new SqlCommand())
                    {
                        cmdUpd.Connection = conn;
                        int idx = 0;
                        foreach (var kv in fieldMap)
                        {
                            string pName = "@P" + (idx++);
                            setClauses.Add($"[{kv.Key}] = {pName}");
                            cmdUpd.Parameters.AddWithValue(pName, kv.Value);
                        }
                        cmdUpd.Parameters.AddWithValue("@Id", maDoiTuong);
                        cmdUpd.CommandText = $"UPDATE [NhanVien] SET {string.Join(", ", setClauses)} WHERE [{idCol}] = @Id";
                        cmdUpd.ExecuteNonQuery();
                    }
                }
                else if (fieldMap.Count > 0)
                {
                    var colsSql = new List<string>();
                    var valsSql = new List<string>();
                    using (SqlCommand cmdIns = new SqlCommand())
                    {
                        cmdIns.Connection = conn;
                        int idx = 0;
                        foreach (var kv in fieldMap)
                        {
                            string pName = "@P" + (idx++);
                            colsSql.Add($"[{kv.Key}]");
                            valsSql.Add(pName);
                            cmdIns.Parameters.AddWithValue(pName, kv.Value);
                        }
                        cmdIns.CommandText = $"INSERT INTO [NhanVien] ({string.Join(", ", colsSql)}) VALUES ({string.Join(", ", valsSql)})";
                        cmdIns.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}