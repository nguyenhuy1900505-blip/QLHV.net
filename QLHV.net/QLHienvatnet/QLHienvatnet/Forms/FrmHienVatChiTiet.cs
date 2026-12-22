using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class FrmHienVatChiTiet : Form
    {
        private readonly int? _maHienVatSua;
        private Image _previewImage;
        private DataTable _dtNguoiGiao;

        // Khu vực 1: Thông tin hiện vật
        private TextBox txtMaHienVatHienThi;
        private TextBox txtTenHienVat;
        private ComboBox cboLoaiHienVat;
        private TextBox txtChatLieu;
        private TextBox txtNienDai;
        private TextBox txtThoiKy;
        private TextBox txtXuatXu;
        private TextBox txtKichThuoc;
        private TextBox txtTrongLuong;
        private PictureBox picHinhAnh;
        private TextBox txtDuongDanAnh;
        private Button btnChonAnh;
        private Button btnXoaAnh;
        private TextBox txtMoTa;
        private ComboBox cboTinhTrang;
        private ComboBox cboHinhThucTiepNhan;
        private NumericUpDown numGiaTriUocTinh;
        private NumericUpDown numGiaMua;
        private NumericUpDown numGiaTriThucTe;
        private DateTimePicker dtpNgayDinhGia;
        private TextBox txtDonViDinhGia;
        private ComboBox cboKhoHienVat;
        private ComboBox cboPhongTrungBay;
        private TextBox txtGhiChuHv;

        // Khu vực 2: Thông tin phiếu nhập
        private TextBox txtMaPhieuTuDong;
        private DateTimePicker dtpNgayNhap;
        private ComboBox cboNguoiGiao;
        private Button btnThemNguoiGiao;
        private Label lblChiTietNguoiGiao;
        private TextBox txtNhanVienTiepNhan;
        private object _maNhanVienTiepNhan = DBNull.Value;
        private TextBox txtGhiChuPhieuNhap;
        private Label lblTrangThaiPhieu;

        private Button btnLuu;
        private Button btnHuy;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Color.FromArgb(24, 42, 70);
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Color.FromArgb(243, 246, 251);
        private readonly Color surface = Color.White;
        private readonly Color borderSubtle = Color.FromArgb(218, 225, 236);
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);
        private readonly Color textMuted = Color.FromArgb(100, 116, 139);

        public FrmHienVatChiTiet(int? maHienVatSua = null)
        {
            _maHienVatSua = maHienVatSua;
            KhoiTaoGiaoDien();
            Theme.ApplyControlTree(this);
            TaiDuLieuDanhMuc();
            KhoiTaoGiaTriMacDinh();

            if (_maHienVatSua.HasValue)
            {
                TaiThongTinHienVatSua(_maHienVatSua.Value);
            }
        }

        private void KhoiTaoGiaoDien()
        {
            Text = _maHienVatSua.HasValue
                ? $"Cập nhật hiện vật #{_maHienVatSua.Value} & Tạo phiếu nhập"
                : "Thêm hiện vật mới & Tạo phiếu nhập";
            Size = new Size(1180, 820);
            MinimumSize = new Size(1000, 680);
            StartPosition = FormStartPosition.CenterParent;
            BackColor = bgCanvas;
            Font = new Font("Segoe UI", 9.2F);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = navyDeep
            };
            pnlHeader.Paint += (s, e) =>
            {
                using (SolidBrush b = new SolidBrush(gold))
                    e.Graphics.FillRectangle(b, 0, pnlHeader.Height - 3, pnlHeader.Width, 3);
            };
            Controls.Add(pnlHeader);

            pnlHeader.Controls.Add(new Label
            {
                Text = _maHienVatSua.HasValue
                    ? "CẬP NHẬT HIỆN VẬT & TẠO PHIẾU NHẬP (CHỜ PHÊ DUYỆT)"
                    : "THÊM HIỆN VẬT & TẠO PHIẾU NHẬP (CHỜ PHÊ DUYỆT)",
                Location = new Point(18, 14),
                Size = new Size(860, 24),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White
            });

            Panel pnlFooter = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 54,
                BackColor = surface,
                Padding = new Padding(16, 10, 16, 10)
            };
            pnlFooter.Paint += (s, e) =>
            {
                using (Pen p = new Pen(borderSubtle, 1f))
                    e.Graphics.DrawLine(p, 0, 0, pnlFooter.Width, 0);
            };
            Controls.Add(pnlFooter);

            lblTrangThaiPhieu = new Label
            {
                Text = "Trạng thái phiếu nhập: CHỜ DUYỆT (Cấp trên/Admin phê duyệt mới áp dụng chính thức)",
                Location = new Point(18, 16),
                Size = new Size(640, 22),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = Theme.Warning
            };
            pnlFooter.Controls.Add(lblTrangThaiPhieu);

            btnHuy = TaoNut("Hủy bỏ", 0, 10, 96, Color.FromArgb(226, 232, 240), textPrimary);
            btnHuy.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnHuy.Location = new Point(pnlFooter.Width - 116, 10);
            btnHuy.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            pnlFooter.Controls.Add(btnHuy);

            btnLuu = TaoNut("Lưu & Gửi duyệt", 0, 10, 144, navyMid, Color.White);
            btnLuu.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            btnLuu.Location = new Point(pnlFooter.Width - 268, 10);
            btnLuu.Click += BtnLuu_Click;
            pnlFooter.Controls.Add(btnLuu);

            pnlFooter.Resize += (s, e) =>
            {
                btnHuy.Location = new Point(pnlFooter.Width - btnHuy.Width - 18, 10);
                btnLuu.Location = new Point(btnHuy.Left - btnLuu.Width - 10, 10);
            };

            Panel pnlMain = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(12),
                BackColor = bgCanvas
            };
            Controls.Add(pnlMain);
            pnlMain.BringToFront();

            // KHU VỰC 1: THÔNG TIN HIỆN VẬT
            GroupBox gbHv = new GroupBox
            {
                Text = "KHU VỰC 1: THÔNG TIN HIỆN VẬT",
                Location = new Point(12, 8),
                Size = new Size(1120, 515),
                BackColor = surface,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = navyDeep,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlMain.Controls.Add(gbHv);

            int col1Lbl = 14, col1Inp = 132, col1W = 215;
            int col2Lbl = 365, col2Inp = 483, col2W = 215;
            int col3Lbl = 716;
            int y = 26;

            txtMaHienVatHienThi = ThemText(gbHv, "Mã hiện vật:", col1Lbl, col1Inp, y, col1W);
            txtMaHienVatHienThi.ReadOnly = true;
            txtMaHienVatHienThi.BackColor = Color.FromArgb(241, 245, 249);
            txtMaHienVatHienThi.Text = _maHienVatSua.HasValue ? _maHienVatSua.Value.ToString() : "(Tự động khi lưu)";

            cboLoaiHienVat = ThemCombo(gbHv, "Loại hiện vật *:", col2Lbl, col2Inp, y, col2W);

            picHinhAnh = new PictureBox
            {
                Location = new Point(col3Lbl, 24),
                Size = new Size(128, 152),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 250, 252)
            };
            gbHv.Controls.Add(picHinhAnh);

            btnChonAnh = TaoNut("Chọn ảnh", col3Lbl + 136, 26, 102, navyDeep, Color.White);
            btnChonAnh.Click += BtnChonAnh_Click;
            gbHv.Controls.Add(btnChonAnh);

            btnXoaAnh = TaoNut("Bỏ ảnh", col3Lbl + 136, 62, 102, Color.FromArgb(226, 232, 240), textPrimary);
            btnXoaAnh.Click += BtnXoaAnh_Click;
            gbHv.Controls.Add(btnXoaAnh);

            gbHv.Controls.Add(new Label
            {
                Text = "Đường dẫn (tương đối):",
                Location = new Point(col3Lbl + 136, 100),
                Size = new Size(180, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            });
            txtDuongDanAnh = new TextBox
            {
                Location = new Point(col3Lbl + 136, 120),
                Size = new Size(240, 24),
                ReadOnly = true,
                BackColor = Color.FromArgb(248, 250, 252),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular)
            };
            gbHv.Controls.Add(txtDuongDanAnh);

            y += 32;
            txtTenHienVat = ThemText(gbHv, "Tên hiện vật *:", col1Lbl, col1Inp, y, col1W);
            txtChatLieu = ThemText(gbHv, "Chất liệu:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            txtNienDai = ThemText(gbHv, "Niên đại:", col1Lbl, col1Inp, y, col1W);
            txtThoiKy = ThemText(gbHv, "Thời kỳ:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            txtXuatXu = ThemText(gbHv, "Xuất xứ:", col1Lbl, col1Inp, y, col1W);
            txtKichThuoc = ThemText(gbHv, "Kích thước:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            txtTrongLuong = ThemText(gbHv, "Trọng lượng:", col1Lbl, col1Inp, y, col1W);
            cboTinhTrang = ThemCombo(gbHv, "Tình trạng *:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            cboHinhThucTiepNhan = ThemCombo(gbHv, "Hình thức TN *:", col1Lbl, col1Inp, y, col1W);
            numGiaTriUocTinh = ThemTien(gbHv, "Giá trị ước tính:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            numGiaMua = ThemTien(gbHv, "Giá mua:", col1Lbl, col1Inp, y, col1W);
            numGiaTriThucTe = ThemTien(gbHv, "Giá trị thực tế:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            dtpNgayDinhGia = ThemDate(gbHv, "Ngày định giá:", col1Lbl, col1Inp, y, col1W);
            txtDonViDinhGia = ThemText(gbHv, "Đơn vị định giá:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            cboKhoHienVat = ThemCombo(gbHv, "Kho lưu trữ:", col1Lbl, col1Inp, y, col1W);
            cboPhongTrungBay = ThemCombo(gbHv, "Phòng trưng bày:", col2Lbl, col2Inp, y, col2W);

            y += 32;
            txtGhiChuHv = ThemText(gbHv, "Ghi chú:", col1Lbl, col1Inp, y, 566);

            // Mô tả chi tiết nhiều ký tự bên phải
            gbHv.Controls.Add(new Label
            {
                Text = "Mô tả chi tiết (nhiều ký tự):",
                Location = new Point(col3Lbl, 184),
                Size = new Size(280, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textPrimary
            });
            txtMoTa = new TextBox
            {
                Location = new Point(col3Lbl, 206),
                Size = new Size(376, 218),
                Multiline = true,
                AcceptsReturn = true,
                AcceptsTab = true,
                MaxLength = 0,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = textPrimary
            };
            gbHv.Controls.Add(txtMoTa);

            // KHU VỰC 2: THÔNG TIN PHIẾU NHẬP
            GroupBox gbPn = new GroupBox
            {
                Text = "KHU VỰC 2: THÔNG TIN PHIẾU NHẬP (TRẠNG THÁI CHỜ DUYỆT)",
                Location = new Point(12, 532),
                Size = new Size(1120, 178),
                BackColor = surface,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = navyDeep,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            pnlMain.Controls.Add(gbPn);

            int pnY = 28;
            txtMaPhieuTuDong = ThemText(gbPn, "Mã phiếu nhập:", 14, 138, pnY, 210);
            txtMaPhieuTuDong.ReadOnly = true;
            txtMaPhieuTuDong.BackColor = Color.FromArgb(241, 245, 249);

            dtpNgayNhap = ThemDate(gbPn, "Ngày nhập *:", 372, 476, pnY, 195);

            cboNguoiGiao = ThemCombo(gbPn, "Người giao / ĐV:", 695, 822, pnY, 226);
            cboNguoiGiao.SelectedIndexChanged += (s, e) => CapNhatChiTietNguoiGiao();

            btnThemNguoiGiao = TaoNut("+ Thêm", 954, pnY - 1, 74, navyMid, Color.White);
            btnThemNguoiGiao.Click += BtnThemNguoiGiao_Click;
            gbPn.Controls.Add(btnThemNguoiGiao);

            pnY += 34;
            gbPn.Controls.Add(new Label
            {
                Text = "Thông tin NG:",
                Location = new Point(14, pnY + 3),
                Size = new Size(118, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textPrimary
            });
            lblChiTietNguoiGiao = new Label
            {
                Text = "SĐT: — | Địa chỉ / Đơn vị: —",
                Location = new Point(138, pnY + 3),
                Size = new Size(890, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Regular),
                ForeColor = textMuted
            };
            gbPn.Controls.Add(lblChiTietNguoiGiao);

            pnY += 34;
            txtNhanVienTiepNhan = ThemText(gbPn, "Nhân viên TN:", 14, 138, pnY, 354);
            txtNhanVienTiepNhan.ReadOnly = true;
            txtNhanVienTiepNhan.BackColor = Color.FromArgb(241, 245, 249);

            txtGhiChuPhieuNhap = ThemText(gbPn, "Ghi chú phiếu:", 392, 496, pnY, 532);

            gbHv.Resize += (s, e) =>
            {
                int rightW = Math.Max(220, gbHv.Width - col3Lbl - 18);
                txtMoTa.Size = new Size(rightW, Math.Max(140, gbHv.Height - 230));
                txtDuongDanAnh.Size = new Size(Math.Max(140, rightW - 136), 24);
            };
        }

        private TextBox ThemText(Control parent, string label, int lx, int ix, int y, int w)
        {
            parent.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(lx, y + 3),
                Size = new Size(Math.Max(90, ix - lx - 4), 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textPrimary
            });
            var tb = new TextBox
            {
                Location = new Point(ix, y),
                Size = new Size(w, 24),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = textPrimary
            };
            parent.Controls.Add(tb);
            return tb;
        }

        private ComboBox ThemCombo(Control parent, string label, int lx, int ix, int y, int w)
        {
            parent.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(lx, y + 3),
                Size = new Size(Math.Max(90, ix - lx - 4), 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textPrimary
            });
            var cb = new ComboBox
            {
                Location = new Point(ix, y),
                Size = new Size(w, 24),
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = textPrimary
            };
            parent.Controls.Add(cb);
            return cb;
        }

        private DateTimePicker ThemDate(Control parent, string label, int lx, int ix, int y, int w)
        {
            parent.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(lx, y + 3),
                Size = new Size(Math.Max(90, ix - lx - 4), 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textPrimary
            });
            var dtp = new DateTimePicker
            {
                Location = new Point(ix, y),
                Size = new Size(w, 24),
                Format = DateTimePickerFormat.Short,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            parent.Controls.Add(dtp);
            return dtp;
        }

        private NumericUpDown ThemTien(Control parent, string label, int lx, int ix, int y, int w)
        {
            parent.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(lx, y + 3),
                Size = new Size(Math.Max(90, ix - lx - 4), 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textPrimary
            });
            var num = new NumericUpDown
            {
                Location = new Point(ix, y),
                Size = new Size(w, 24),
                Maximum = 9999999999999,
                ThousandsSeparator = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular)
            };
            parent.Controls.Add(num);
            return num;
        }

        private Button TaoNut(string text, int x, int y, int w, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(w, 28),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private HashSet<string> LayDanhSachCot(SqlConnection conn, SqlTransaction tran, string tableName)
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

        private Dictionary<string, string> LayKieuDuLieuCot(SqlConnection conn, SqlTransaction tran, string tableName)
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

        private static string TimCot(HashSet<string> cols, params string[] candidates)
        {
            foreach (string c in candidates)
            {
                if (!string.IsNullOrWhiteSpace(c) && cols.Contains(c))
                    return c;
            }
            return null;
        }

        private static object EpKieuTheoCot(string raw, string dataType)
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

        private string LayTenTaiKhoanDangNhap()
        {
            try
            {
                foreach (Form f in Application.OpenForms)
                {
                    if (f == null || f == this) continue;
                    Type ft = f.GetType();
                    string[] propNames = { "TenDangNhap", "CurrentUser", "TaiKhoanDangNhap", "Username" };
                    foreach (string pName in propNames)
                    {
                        PropertyInfo pi = ft.GetProperty(pName, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
                        if (pi != null)
                        {
                            object v = pi.GetValue(pi.GetGetMethod(true)?.IsStatic == true ? null : f, null);
                            if (v != null && !string.IsNullOrWhiteSpace(v.ToString()))
                                return v.ToString().Trim();
                        }
                    }
                }
            }
            catch
            {
            }
            return "";
        }

        private string LayThongTinNhanVienTiepNhan(SqlConnection conn, SqlTransaction tran, out object maNhanVienVal)
        {
            maNhanVienVal = DBNull.Value;
            string tenDn = LayTenTaiKhoanDangNhap();
            string hoTenNv = "";

            try
            {
                var nvCols = LayDanhSachCot(conn, tran, "NhanVien");
                string nvIdCol = TimCot(nvCols, "MaNhanVien", "MaNV", "ID");
                string nvNameCol = TimCot(nvCols, "HoTen", "TenNhanVien", "TenNV");

                if (!string.IsNullOrWhiteSpace(tenDn) && LayDanhSachCot(conn, tran, "TaiKhoan").Count > 0)
                {
                    using (SqlCommand cmdTk = new SqlCommand("SELECT TOP 1 * FROM [TaiKhoan] WHERE [TenDangNhap] = @U", conn, tran))
                    {
                        cmdTk.Parameters.AddWithValue("@U", tenDn);
                        using (SqlDataReader rd = cmdTk.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                for (int i = 0; i < rd.FieldCount; i++)
                                {
                                    string colN = rd.GetName(i);
                                    if (colN.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        colN.IndexOf("NV", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        if (rd[i] != DBNull.Value && !string.IsNullOrWhiteSpace(rd[i].ToString()))
                                        {
                                            maNhanVienVal = rd[i];
                                            break;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (maNhanVienVal != DBNull.Value && !string.IsNullOrWhiteSpace(nvIdCol) && !string.IsNullOrWhiteSpace(nvNameCol))
                {
                    using (SqlCommand cmdNv = new SqlCommand($"SELECT TOP 1 [{nvNameCol}] FROM [NhanVien] WHERE [{nvIdCol}] = @Id", conn, tran))
                    {
                        cmdNv.Parameters.AddWithValue("@Id", maNhanVienVal);
                        object resName = cmdNv.ExecuteScalar();
                        if (resName != null && resName != DBNull.Value)
                            hoTenNv = resName.ToString().Trim();
                    }
                }

                if (maNhanVienVal == DBNull.Value && !string.IsNullOrWhiteSpace(nvIdCol))
                {
                    using (SqlCommand cmdFirst = new SqlCommand(
                        $"SELECT TOP 1 [{nvIdCol}]" + (!string.IsNullOrWhiteSpace(nvNameCol) ? $", [{nvNameCol}]" : "") + " FROM [NhanVien]",
                        conn, tran))
                    using (SqlDataReader rdFirst = cmdFirst.ExecuteReader())
                    {
                        if (rdFirst.Read() && rdFirst[0] != DBNull.Value)
                        {
                            maNhanVienVal = rdFirst[0];
                            if (string.IsNullOrWhiteSpace(hoTenNv) && rdFirst.FieldCount > 1 && rdFirst[1] != DBNull.Value)
                                hoTenNv = rdFirst[1].ToString().Trim();
                        }
                    }
                }
            }
            catch
            {
            }

            if (!string.IsNullOrWhiteSpace(hoTenNv) && !string.IsNullOrWhiteSpace(tenDn))
                return $"{hoTenNv} ({tenDn})";
            if (!string.IsNullOrWhiteSpace(hoTenNv))
                return hoTenNv;
            if (!string.IsNullOrWhiteSpace(tenDn))
                return tenDn;
            return "Nhân viên tiếp nhận";
        }

        private void TaiDuLieuDanhMuc()
        {
            cboTinhTrang.Items.Clear();
            cboTinhTrang.Items.AddRange(new object[]
            {
                "Tốt",
                "Cần bảo quản",
                "Hư hỏng nhẹ",
                "Đang lưu kho",
                "Đang trưng bày",
                "Đang bảo quản"
            });
            cboTinhTrang.SelectedIndex = 0;

            cboHinhThucTiepNhan.Items.Clear();
            cboHinhThucTiepNhan.Items.AddRange(new object[]
            {
                "Sưu tầm",
                "Hiến tặng",
                "Mua",
                "Tiếp nhận bàn giao",
                "Khác"
            });
            cboHinhThucTiepNhan.SelectedIndex = 0;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    var colsLoai = LayDanhSachCot(conn, null, "LoaiHienVat");
                    if (colsLoai.Count > 0)
                    {
                        string idL = TimCot(colsLoai, "MaLoai", "MaLoaiHienVat", "ID");
                        string nameL = TimCot(colsLoai, "TenLoai", "TenLoaiHienVat", "Ten");
                        string sqlL = $"SELECT [{idL}], [{nameL}] FROM [LoaiHienVat] ORDER BY [{nameL}]";
                        DataTable dtL = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(sqlL, conn)) da.Fill(dtL);
                        cboLoaiHienVat.DisplayMember = nameL;
                        cboLoaiHienVat.ValueMember = idL;
                        cboLoaiHienVat.DataSource = dtL;
                    }

                    // Kho lưu trữ
                    var colsKho = LayDanhSachCot(conn, null, "KhoHienVat");
                    if (colsKho.Count > 0)
                    {
                        string idK = TimCot(colsKho, "MaKho", "MaKhoHienVat", "ID");
                        string nameK = TimCot(colsKho, "TenKho", "TenKhoHienVat", "Ten");
                        if (!string.IsNullOrWhiteSpace(idK) && !string.IsNullOrWhiteSpace(nameK))
                        {
                            DataTable dtKho = new DataTable();
                            using (SqlDataAdapter daK = new SqlDataAdapter($"SELECT [{idK}], [{nameK}] FROM [KhoHienVat] ORDER BY [{nameK}]", conn))
                                daK.Fill(dtKho);

                            DataRow rNoneK = dtKho.NewRow();
                            rNoneK[nameK] = "— Không chọn kho —";
                            rNoneK[idK] = DBNull.Value;
                            dtKho.Rows.InsertAt(rNoneK, 0);

                            cboKhoHienVat.DisplayMember = nameK;
                            cboKhoHienVat.ValueMember = idK;
                            cboKhoHienVat.DataSource = dtKho;
                            cboKhoHienVat.SelectedIndex = 0;
                        }
                    }

                    // Phòng trưng bày
                    var colsPhong = LayDanhSachCot(conn, null, "PhongTrungBay");
                    if (colsPhong.Count > 0)
                    {
                        string idP = TimCot(colsPhong, "MaPhong", "MaPhongTrungBay", "ID");
                        string nameP = TimCot(colsPhong, "TenPhong", "TenPhongTrungBay", "Ten");
                        if (!string.IsNullOrWhiteSpace(idP) && !string.IsNullOrWhiteSpace(nameP))
                        {
                            DataTable dtPhong = new DataTable();
                            using (SqlDataAdapter daP = new SqlDataAdapter($"SELECT [{idP}], [{nameP}] FROM [PhongTrungBay] ORDER BY [{nameP}]", conn))
                                daP.Fill(dtPhong);

                            DataRow rNoneP = dtPhong.NewRow();
                            rNoneP[nameP] = "— Không chọn phòng —";
                            rNoneP[idP] = DBNull.Value;
                            dtPhong.Rows.InsertAt(rNoneP, 0);

                            cboPhongTrungBay.DisplayMember = nameP;
                            cboPhongTrungBay.ValueMember = idP;
                            cboPhongTrungBay.DataSource = dtPhong;
                            cboPhongTrungBay.SelectedIndex = 0;
                        }
                    }

                    TaiDanhSachNguoiGiao(conn);
                    txtNhanVienTiepNhan.Text = LayThongTinNhanVienTiepNhan(conn, null, out _maNhanVienTiepNhan);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh mục dữ liệu:\n" + ex.Message, "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TaiDanhSachNguoiGiao(SqlConnection conn = null)
        {
            bool closeConn = false;
            if (conn == null)
            {
                conn = Db.GetConnection();
                conn.Open();
                closeConn = true;
            }

            try
            {
                var colsNg = LayDanhSachCot(conn, null, "NguoiGiao");
                if (colsNg.Count == 0) return;

                string idNg = TimCot(colsNg, "MaNguoiGiao", "ID", "MaNG");
                string nameNg = TimCot(colsNg, "HoTen", "TenNguoiGiao", "DonViHienTang", "TenDonVi", "Ten");
                string dvNg = TimCot(colsNg, "DonVi", "DonViHienTang", "ToChuc", "DiaChi");
                string sdtNg = TimCot(colsNg, "SoDienThoai", "SDT", "DienThoai", "Phone");
                string dcNg = TimCot(colsNg, "DiaChi", "NoiO");

                string selectExpr = !string.IsNullOrWhiteSpace(dvNg) && !string.Equals(dvNg, nameNg, StringComparison.OrdinalIgnoreCase)
                    ? $"[{idNg}], CASE WHEN [{dvNg}] IS NULL OR LTRIM(RTRIM([{dvNg}])) = N'' THEN [{nameNg}] ELSE [{nameNg}] + N' (' + [{dvNg}] + N')' END AS TenNguoiGiaoHienThi"
                    : $"[{idNg}], [{nameNg}] AS TenNguoiGiaoHienThi";

                if (!string.IsNullOrWhiteSpace(sdtNg))
                    selectExpr += $", [{sdtNg}] AS _SDT";
                if (!string.IsNullOrWhiteSpace(dcNg))
                    selectExpr += $", [{dcNg}] AS _DiaChi";

                _dtNguoiGiao = new DataTable();
                using (SqlDataAdapter daNg = new SqlDataAdapter($"SELECT {selectExpr} FROM [NguoiGiao]", conn))
                    daNg.Fill(_dtNguoiGiao);

                cboNguoiGiao.DisplayMember = "TenNguoiGiaoHienThi";
                cboNguoiGiao.ValueMember = idNg;
                cboNguoiGiao.DataSource = _dtNguoiGiao;
                CapNhatChiTietNguoiGiao();
            }
            finally
            {
                if (closeConn && conn != null) conn.Dispose();
            }
        }

        private void CapNhatChiTietNguoiGiao()
        {
            if (lblChiTietNguoiGiao == null) return;
            if (_dtNguoiGiao == null || cboNguoiGiao.SelectedIndex < 0 || cboNguoiGiao.SelectedIndex >= _dtNguoiGiao.Rows.Count)
            {
                lblChiTietNguoiGiao.Text = "SĐT: — | Địa chỉ / Đơn vị: —";
                return;
            }

            DataRow r = _dtNguoiGiao.Rows[cboNguoiGiao.SelectedIndex];
            string sdt = r.Table.Columns.Contains("_SDT") && r["_SDT"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["_SDT"].ToString())
                ? r["_SDT"].ToString().Trim()
                : "—";
            string dc = r.Table.Columns.Contains("_DiaChi") && r["_DiaChi"] != DBNull.Value && !string.IsNullOrWhiteSpace(r["_DiaChi"].ToString())
                ? r["_DiaChi"].ToString().Trim()
                : "—";

            lblChiTietNguoiGiao.Text = $"SĐT: {sdt} | Địa chỉ: {dc}";
        }

        private void BtnThemNguoiGiao_Click(object sender, EventArgs e)
        {
            using (Form dlg = new Form())
            {
                dlg.Text = "Thêm người giao / đơn vị hiến tặng";
                dlg.Size = new Size(430, 240);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = surface;
                dlg.Font = new Font("Segoe UI", 9.2F);

                var txtHoTenNg = ThemText(dlg, "Họ tên / ĐV *:", 14, 125, 18, 270);
                var txtSdtNg = ThemText(dlg, "Số điện thoại:", 14, 125, 52, 270);
                var txtDonViNg = ThemText(dlg, "Đơn vị / Địa chỉ:", 14, 125, 86, 270);

                var btnOk = TaoNut("Lưu", 215, 142, 85, navyMid, Color.White);
                var btnCancel = TaoNut("Hủy", 310, 142, 85, Color.FromArgb(226, 232, 240), textPrimary);
                btnCancel.Click += (s2, e2) => { dlg.DialogResult = DialogResult.Cancel; dlg.Close(); };

                btnOk.Click += (s2, e2) =>
                {
                    if (string.IsNullOrWhiteSpace(txtHoTenNg.Text))
                    {
                        MessageBox.Show("Vui lòng nhập Họ tên hoặc Đơn vị người giao.", "Thiếu thông tin",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    try
                    {
                        using (SqlConnection conn = Db.GetConnection())
                        {
                            conn.Open();
                            var cols = LayDanhSachCot(conn, null, "NguoiGiao");
                            var colTypes = LayKieuDuLieuCot(conn, null, "NguoiGiao");
                            string pk = TimCot(cols, "MaNguoiGiao", "ID", "MaNG");
                            string colName = TimCot(cols, "HoTen", "TenNguoiGiao", "DonViHienTang", "TenDonVi", "Ten");
                            string colSdt = TimCot(cols, "SoDienThoai", "SDT", "DienThoai", "Phone");
                            string colDv = TimCot(cols, "DonVi", "DonViHienTang", "ToChuc");
                            string colDc = TimCot(cols, "DiaChi", "NoiO");

                            var insCols = new List<string>();
                            var insParams = new List<string>();
                            using (SqlCommand cmd = new SqlCommand { Connection = conn })
                            {
                                if (!string.IsNullOrWhiteSpace(colName))
                                {
                                    insCols.Add($"[{colName}]");
                                    insParams.Add("@Ten");
                                    cmd.Parameters.AddWithValue("@Ten", txtHoTenNg.Text.Trim());
                                }
                                if (!string.IsNullOrWhiteSpace(colSdt))
                                {
                                    insCols.Add($"[{colSdt}]");
                                    insParams.Add("@Sdt");
                                    cmd.Parameters.AddWithValue("@Sdt", string.IsNullOrWhiteSpace(txtSdtNg.Text) ? (object)DBNull.Value : txtSdtNg.Text.Trim());
                                }
                                if (!string.IsNullOrWhiteSpace(colDv) && !string.Equals(colDv, colName, StringComparison.OrdinalIgnoreCase))
                                {
                                    insCols.Add($"[{colDv}]");
                                    insParams.Add("@Dv");
                                    cmd.Parameters.AddWithValue("@Dv", string.IsNullOrWhiteSpace(txtDonViNg.Text) ? (object)DBNull.Value : txtDonViNg.Text.Trim());
                                }
                                if (!string.IsNullOrWhiteSpace(colDc) && !string.Equals(colDc, colDv, StringComparison.OrdinalIgnoreCase))
                                {
                                    insCols.Add($"[{colDc}]");
                                    insParams.Add("@Dc");
                                    cmd.Parameters.AddWithValue("@Dc", string.IsNullOrWhiteSpace(txtDonViNg.Text) ? (object)DBNull.Value : txtDonViNg.Text.Trim());
                                }

                                if (insCols.Count == 0) return;
                                cmd.CommandText = $"INSERT INTO [NguoiGiao] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)}); SELECT SCOPE_IDENTITY();";
                                object newIdObj = cmd.ExecuteScalar();
                                TaiDanhSachNguoiGiao(conn);
                                if (newIdObj != null && newIdObj != DBNull.Value && !string.IsNullOrWhiteSpace(pk))
                                {
                                    cboNguoiGiao.SelectedValue = EpKieuTheoCot(Convert.ToInt64(newIdObj).ToString(), colTypes[pk]);
                                }
                            }
                        }

                        dlg.DialogResult = DialogResult.OK;
                        dlg.Close();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể thêm người giao:\n" + ex.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                };

                dlg.Controls.Add(btnOk);
                dlg.Controls.Add(btnCancel);
                dlg.ShowDialog(this);
            }
        }

        private void KhoiTaoGiaTriMacDinh()
        {
            txtMaPhieuTuDong.Text = "PN" + DateTime.Now.ToString("yyMMddHHmmss");
            dtpNgayNhap.Value = DateTime.Now;
            dtpNgayDinhGia.Value = DateTime.Now;
        }

        private void TaiThongTinHienVatSua(int maHv)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 * FROM [HienVat] WHERE [MaHienVat] = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", maHv);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) return;

                            txtMaHienVatHienThi.Text = maHv.ToString();
                            txtTenHienVat.Text = rd["TenHienVat"]?.ToString() ?? "";
                            if (cboLoaiHienVat.DataSource != null && HasCol(rd, "MaLoai") && rd["MaLoai"] != DBNull.Value)
                                cboLoaiHienVat.SelectedValue = rd["MaLoai"];

                            SetTextIfColExists(rd, "ChatLieu", txtChatLieu);
                            SetTextIfColExists(rd, "NienDai", txtNienDai);
                            SetTextIfColExists(rd, "ThoiKy", txtThoiKy);
                            SetTextIfColExists(rd, "XuatXu", txtXuatXu);
                            SetTextIfColExists(rd, "KichThuoc", txtKichThuoc);
                            SetTextIfColExists(rd, "TrongLuong", txtTrongLuong);
                            SetTextIfColExists(rd, "MoTa", txtMoTa);
                            SetTextIfColExists(rd, "DonViDinhGia", txtDonViDinhGia);
                            SetTextIfColExists(rd, "GhiChu", txtGhiChuHv);

                            if (HasCol(rd, "TinhTrang") && rd["TinhTrang"] != DBNull.Value)
                            {
                                string tt = rd["TinhTrang"].ToString();
                                if (!cboTinhTrang.Items.Contains(tt)) cboTinhTrang.Items.Add(tt);
                                cboTinhTrang.SelectedItem = tt;
                            }

                            if (HasCol(rd, "HinhThucTiepNhan") && rd["HinhThucTiepNhan"] != DBNull.Value)
                            {
                                string ht = rd["HinhThucTiepNhan"].ToString();
                                if (!cboHinhThucTiepNhan.Items.Contains(ht)) cboHinhThucTiepNhan.Items.Add(ht);
                                cboHinhThucTiepNhan.SelectedItem = ht;
                            }

                            SetMoneyIfColExists(rd, "GiaTriUocTinh", numGiaTriUocTinh);
                            SetMoneyIfColExists(rd, "GiaMua", numGiaMua);
                            SetMoneyIfColExists(rd, "GiaTriThucTe", numGiaTriThucTe);

                            if (HasCol(rd, "NgayDinhGia") && rd["NgayDinhGia"] != DBNull.Value &&
                                DateTime.TryParse(rd["NgayDinhGia"].ToString(), out DateTime ndg))
                            {
                                dtpNgayDinhGia.Value = ndg;
                            }

                            if (cboKhoHienVat.DataSource != null && HasCol(rd, "MaKho") && rd["MaKho"] != DBNull.Value)
                                cboKhoHienVat.SelectedValue = rd["MaKho"];

                            if (cboPhongTrungBay.DataSource != null && HasCol(rd, "MaPhong") && rd["MaPhong"] != DBNull.Value)
                                cboPhongTrungBay.SelectedValue = rd["MaPhong"];

                            if (HasCol(rd, "HinhAnh") && rd["HinhAnh"] != DBNull.Value)
                            {
                                string relPath = rd["HinhAnh"].ToString().Trim();
                                txtDuongDanAnh.Text = relPath;
                                HienThiAnhXemTruoc(relPath);
                            }
                        }
                    }
                }
            }
            catch
            {
            }
        }

        private static bool HasCol(SqlDataReader rd, string colName)
        {
            for (int i = 0; i < rd.FieldCount; i++)
            {
                if (string.Equals(rd.GetName(i), colName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }

        private static void SetTextIfColExists(SqlDataReader rd, string colName, TextBox tb)
        {
            if (HasCol(rd, colName) && rd[colName] != DBNull.Value)
                tb.Text = rd[colName].ToString();
        }

        private static void SetMoneyIfColExists(SqlDataReader rd, string colName, NumericUpDown num)
        {
            if (HasCol(rd, colName) && rd[colName] != DBNull.Value &&
                decimal.TryParse(rd[colName].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                num.Value = Math.Min(num.Maximum, Math.Max(num.Minimum, val));
            }
        }

        private void BtnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh hiện vật";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    string relFolder = "AnhHienVat";
                    string absFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relFolder);
                    Directory.CreateDirectory(absFolder);

                    string ext = Path.GetExtension(ofd.FileName);
                    string fileName = $"HV_{DateTime.Now:yyyyMMddHHmmssfff}{ext}";
                    string absDest = Path.Combine(absFolder, fileName);
                    File.Copy(ofd.FileName, absDest, overwrite: true);

                    string relPath = Path.Combine(relFolder, fileName).Replace("\\", "/");
                    txtDuongDanAnh.Text = relPath;
                    HienThiAnhXemTruoc(absDest);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi sao chép ảnh hiện vật:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnXoaAnh_Click(object sender, EventArgs e)
        {
            txtDuongDanAnh.Clear();
            if (_previewImage != null)
            {
                picHinhAnh.Image = null;
                _previewImage.Dispose();
                _previewImage = null;
            }
        }

        private void HienThiAnhXemTruoc(string pathOrRel)
        {
            if (_previewImage != null)
            {
                picHinhAnh.Image = null;
                _previewImage.Dispose();
                _previewImage = null;
            }

            if (string.IsNullOrWhiteSpace(pathOrRel)) return;
            string fullPath = Path.IsPathRooted(pathOrRel)
                ? pathOrRel
                : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, pathOrRel.TrimStart('\\', '/'));

            if (!File.Exists(fullPath)) return;

            try
            {
                using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var temp = Image.FromStream(fs))
                {
                    _previewImage = new Bitmap(temp);
                    picHinhAnh.Image = _previewImage;
                }
            }
            catch
            {
            }
        }

        private bool KiemTraHopLe()
        {
            if (string.IsNullOrWhiteSpace(txtTenHienVat.Text))
            {
                MessageBox.Show("Vui lòng nhập Tên hiện vật.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenHienVat.Focus();
                return false;
            }

            if (cboLoaiHienVat.SelectedValue == null || cboLoaiHienVat.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn Loại hiện vật.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboLoaiHienVat.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboTinhTrang.Text))
            {
                MessageBox.Show("Vui lòng chọn Tình trạng hiện vật.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboTinhTrang.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(cboHinhThucTiepNhan.Text))
            {
                MessageBox.Show("Vui lòng chọn Hình thức tiếp nhận.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboHinhThucTiepNhan.Focus();
                return false;
            }

            if (cboNguoiGiao.SelectedValue == null || cboNguoiGiao.SelectedValue == DBNull.Value)
            {
                MessageBox.Show("Vui lòng chọn Người giao hoặc đơn vị hiến tặng.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboNguoiGiao.Focus();
                return false;
            }

            return true;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            if (!KiemTraHopLe()) return;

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
                            string maHienVatTaoRa = LuuHienVatTrongTransaction(conn, tran);
                            string maPhieuTaoRa = TaoPhieuNhapTrongTransaction(conn, tran);
                            ThemChiTietPhieuNhapTrongTransaction(conn, tran, maPhieuTaoRa, maHienVatTaoRa);
                            TaoDonDuyetChoPhieuNhapKhongTrung(conn, tran, maPhieuTaoRa, maHienVatTaoRa);

                            tran.Commit();

                            MessageBox.Show(
                                $"Đã lưu hiện vật (Mã: {maHienVatTaoRa}) và tạo phiếu nhập (Mã: {maPhieuTaoRa}) ở trạng thái CHỜ DUYỆT.",
                                "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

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
                MessageBox.Show("Lỗi khi lưu hiện vật và phiểu nhập (đã hoàn tác giao dịch):\n" + ex.Message,
                    "Lỗi giao dịch CSDL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnLuu.Enabled = true;
            }
        }

        private string LuuHienVatTrongTransaction(SqlConnection conn, SqlTransaction tran)
        {
            var cols = LayDanhSachCot(conn, tran, "HienVat");
            var colTypes = LayKieuDuLieuCot(conn, tran, "HienVat");

            object maKhoVal = DBNull.Value;
            string colKho = TimCot(cols, "MaKho", "MaKhoHienVat");
            if (!string.IsNullOrWhiteSpace(colKho) && cboKhoHienVat.SelectedValue != null && cboKhoHienVat.SelectedValue != DBNull.Value)
                maKhoVal = EpKieuTheoCot(cboKhoHienVat.SelectedValue.ToString(), colTypes[colKho]);

            object maPhongVal = DBNull.Value;
            string colPhong = TimCot(cols, "MaPhong", "MaPhongTrungBay");
            if (!string.IsNullOrWhiteSpace(colPhong) && cboPhongTrungBay.SelectedValue != null && cboPhongTrungBay.SelectedValue != DBNull.Value)
                maPhongVal = EpKieuTheoCot(cboPhongTrungBay.SelectedValue.ToString(), colTypes[colPhong]);

            string relAnh = string.IsNullOrWhiteSpace(txtDuongDanAnh.Text) ? null : txtDuongDanAnh.Text.Trim().Replace("\\", "/");
            string colAnh = TimCot(cols, "HinhAnh", "AnhHienVat", "Anh");
            object anhParamVal = DBNull.Value;
            if (!string.IsNullOrWhiteSpace(relAnh) && !string.IsNullOrWhiteSpace(colAnh))
            {
                if (colTypes[colAnh].IndexOf("binary", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    string absImg = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relAnh.TrimStart('/', '\\'));
                    if (File.Exists(absImg)) anhParamVal = File.ReadAllBytes(absImg);
                }
                else
                {
                    anhParamVal = relAnh;
                }
            }

            var data = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            void SetField(string valStr, params string[] candidates)
            {
                string c = TimCot(cols, candidates);
                if (string.IsNullOrWhiteSpace(c)) return;
                data[c] = EpKieuTheoCot(valStr, colTypes[c]);
            }

            SetField(txtTenHienVat.Text.Trim(), "TenHienVat", "TenHV");
            SetField(cboLoaiHienVat.SelectedValue?.ToString(), "MaLoai", "MaLoaiHienVat");
            SetField(txtChatLieu.Text.Trim(), "ChatLieu");
            SetField(txtNienDai.Text.Trim(), "NienDai");
            SetField(txtThoiKy.Text.Trim(), "ThoiKy");
            SetField(txtXuatXu.Text.Trim(), "XuatXu", "NguonGoc");
            SetField(txtKichThuoc.Text.Trim(), "KichThuoc");
            SetField(txtTrongLuong.Text.Trim(), "TrongLuong");
            SetField(txtMoTa.Text, "MoTa");
            SetField(cboTinhTrang.Text.Trim(), "TinhTrang", "tinhtrang");
            SetField(cboHinhThucTiepNhan.Text.Trim(), "HinhThucTiepNhan");
            SetField(numGiaTriUocTinh.Value.ToString(CultureInfo.InvariantCulture), "GiaTriUocTinh");
            SetField(numGiaMua.Value.ToString(CultureInfo.InvariantCulture), "GiaMua");
            SetField(numGiaTriThucTe.Value.ToString(CultureInfo.InvariantCulture), "GiaTriThucTe");
            SetField(dtpNgayDinhGia.Value.ToString("yyyy-MM-dd"), "NgayDinhGia");
            SetField(txtDonViDinhGia.Text.Trim(), "DonViDinhGia");
            SetField(txtGhiChuHv.Text.Trim(), "GhiChu");

            if (!string.IsNullOrWhiteSpace(colKho)) data[colKho] = maKhoVal;
            if (!string.IsNullOrWhiteSpace(colPhong)) data[colPhong] = maPhongVal;
            if (!string.IsNullOrWhiteSpace(colAnh)) data[colAnh] = anhParamVal;

            string colTrangThaiDuyet = TimCot(cols, "TrangThaiDuyet");
            if (!string.IsNullOrWhiteSpace(colTrangThaiDuyet) && !_maHienVatSua.HasValue)
                data[colTrangThaiDuyet] = "ChoDuyet";

            string colTrangThaiXoa = TimCot(cols, "TrangThaiXoa");
            if (!string.IsNullOrWhiteSpace(colTrangThaiXoa))
                data[colTrangThaiXoa] = 0;

            string pkCol = TimCot(cols, "MaHienVat", "mahienvat", "ID");

            if (_maHienVatSua.HasValue && !string.IsNullOrWhiteSpace(pkCol))
            {
                var setList = new List<string>();
                using (SqlCommand cmdUpd = new SqlCommand { Connection = conn, Transaction = tran })
                {
                    int i = 0;
                    foreach (var kv in data)
                    {
                        if (string.Equals(kv.Key, pkCol, StringComparison.OrdinalIgnoreCase)) continue;
                        string pName = "@H" + (i++);
                        setList.Add($"[{kv.Key}] = {pName}");
                        cmdUpd.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                    }
                    cmdUpd.Parameters.AddWithValue("@PkId", _maHienVatSua.Value);
                    cmdUpd.CommandText = $"UPDATE [HienVat] SET {string.Join(", ", setList)} WHERE [{pkCol}] = @PkId";
                    cmdUpd.ExecuteNonQuery();
                }
                return _maHienVatSua.Value.ToString();
            }
            else
            {
                var insCols = new List<string>();
                var insParams = new List<string>();
                using (SqlCommand cmdIns = new SqlCommand { Connection = conn, Transaction = tran })
                {
                    int i = 0;
                    foreach (var kv in data)
                    {
                        if (!string.IsNullOrWhiteSpace(pkCol) && string.Equals(kv.Key, pkCol, StringComparison.OrdinalIgnoreCase))
                            continue;
                        string pName = "@H" + (i++);
                        insCols.Add($"[{kv.Key}]");
                        insParams.Add(pName);
                        cmdIns.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                    }

                    cmdIns.CommandText = $"INSERT INTO [HienVat] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)}); SELECT SCOPE_IDENTITY();";
                    object newId = cmdIns.ExecuteScalar();
                    if (newId == null || newId == DBNull.Value)
                        throw new InvalidOperationException("Không lấy được MaHienVat vừa tạo.");

                    return Convert.ToInt64(newId).ToString(CultureInfo.InvariantCulture);
                }
            }
        }

        private string TaoPhieuNhapTrongTransaction(SqlConnection conn, SqlTransaction tran)
        {
            var cols = LayDanhSachCot(conn, tran, "PhieuNhap");
            var colTypes = LayKieuDuLieuCot(conn, tran, "PhieuNhap");
            var data = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            string colNgayNhap = TimCot(cols, "NgayNhap", "NgayTao", "NgayLap");
            if (!string.IsNullOrWhiteSpace(colNgayNhap))
                data[colNgayNhap] = dtpNgayNhap.Value.Date;

            string colNg = TimCot(cols, "MaNguoiGiao", "NguoiGiao");
            if (!string.IsNullOrWhiteSpace(colNg) && cboNguoiGiao.SelectedValue != null)
                data[colNg] = EpKieuTheoCot(cboNguoiGiao.SelectedValue.ToString(), colTypes[colNg]);

            string colNv = TimCot(cols, "MaNhanVien", "MaNV", "NguoiTiepNhan", "MaNhanVienTiepNhan");
            if (!string.IsNullOrWhiteSpace(colNv) && _maNhanVienTiepNhan != null && _maNhanVienTiepNhan != DBNull.Value)
                data[colNv] = EpKieuTheoCot(_maNhanVienTiepNhan.ToString(), colTypes[colNv]);

            string colGhiChu = TimCot(cols, "GhiChu", "NoiDung", "MoTa");
            if (!string.IsNullOrWhiteSpace(colGhiChu))
                data[colGhiChu] = txtGhiChuPhieuNhap.Text.Trim();

            string colTrangThai = TimCot(cols, "TrangThaiDuyet", "TrangThai");
            if (!string.IsNullOrWhiteSpace(colTrangThai))
                data[colTrangThai] = "ChoDuyet";

            string pkCol = TimCot(cols, "MaPhieu", "MaPhieuNhap", "ID");

            var insCols = new List<string>();
            var insParams = new List<string>();
            using (SqlCommand cmdIns = new SqlCommand { Connection = conn, Transaction = tran })
            {
                int i = 0;
                foreach (var kv in data)
                {
                    if (!string.IsNullOrWhiteSpace(pkCol) && string.Equals(kv.Key, pkCol, StringComparison.OrdinalIgnoreCase))
                        continue;
                    string pName = "@P" + (i++);
                    insCols.Add($"[{kv.Key}]");
                    insParams.Add(pName);
                    cmdIns.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                }

                cmdIns.CommandText = $"INSERT INTO [PhieuNhap] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)}); SELECT SCOPE_IDENTITY();";
                object newId = cmdIns.ExecuteScalar();
                if (newId == null || newId == DBNull.Value)
                    throw new InvalidOperationException("Không lấy được MaPhieu vừa tạo.");

                string maPhieuTao = Convert.ToInt64(newId).ToString(CultureInfo.InvariantCulture);

                string colMaHienThi = TimCot(cols, "SoPhieu", "MaPhieuHienThi", "MaHienThi");
                if (!string.IsNullOrWhiteSpace(colMaHienThi) && !string.IsNullOrWhiteSpace(pkCol))
                {
                    object pkParam = EpKieuTheoCot(maPhieuTao, colTypes[pkCol]);
                    using (SqlCommand cmdChk = new SqlCommand($"SELECT [{colMaHienThi}] FROM [PhieuNhap] WHERE [{pkCol}] = @Id", conn, tran))
                    {
                        cmdChk.Parameters.AddWithValue("@Id", pkParam);
                        object curCode = cmdChk.ExecuteScalar();
                        if (curCode == null || curCode == DBNull.Value || string.IsNullOrWhiteSpace(curCode.ToString()))
                        {
                            string fallbackCode = "PN" + maPhieuTao.PadLeft(6, '0');
                            using (SqlCommand cmdUpdCode = new SqlCommand($"UPDATE [PhieuNhap] SET [{colMaHienThi}] = @Code WHERE [{pkCol}] = @Id", conn, tran))
                            {
                                cmdUpdCode.Parameters.AddWithValue("@Code", fallbackCode);
                                cmdUpdCode.Parameters.AddWithValue("@Id", pkParam);
                                cmdUpdCode.ExecuteNonQuery();
                            }
                            txtMaPhieuTuDong.Text = fallbackCode;
                        }
                        else
                        {
                            txtMaPhieuTuDong.Text = curCode.ToString().Trim();
                        }
                    }
                }
                else
                {
                    txtMaPhieuTuDong.Text = "PN" + maPhieuTao.PadLeft(6, '0');
                }

                return maPhieuTao;
            }
        }

        private void ThemChiTietPhieuNhapTrongTransaction(SqlConnection conn, SqlTransaction tran, string maPhieu, string maHienVat)
        {
            var cols = LayDanhSachCot(conn, tran, "ChiTietPhieuNhap");
            if (cols.Count == 0) return;

            var colTypes = LayKieuDuLieuCot(conn, tran, "ChiTietPhieuNhap");
            string colMaPhieu = TimCot(cols, "MaPhieu", "MaPhieuNhap");
            string colMaHv = TimCot(cols, "MaHienVat", "mahienvat");

            if (string.IsNullOrWhiteSpace(colMaPhieu) || string.IsNullOrWhiteSpace(colMaHv))
                throw new InvalidOperationException("Bảng ChiTietPhieuNhap thiếu cột liên kết MaPhieu hoặc MaHienVat.");

            var insCols = new List<string> { $"[{colMaPhieu}]", $"[{colMaHv}]" };
            var insParams = new List<string> { "@MaPhieu", "@MaHienVat" };
            var sqlParams = new List<SqlParameter>
            {
                new SqlParameter("@MaPhieu", EpKieuTheoCot(maPhieu, colTypes[colMaPhieu])),
                new SqlParameter("@MaHienVat", EpKieuTheoCot(maHienVat, colTypes[colMaHv]))
            };

            string colSoLuong = TimCot(cols, "SoLuong", "SL");
            if (!string.IsNullOrWhiteSpace(colSoLuong))
            {
                insCols.Add($"[{colSoLuong}]");
                insParams.Add("@SoLuong");
                sqlParams.Add(new SqlParameter("@SoLuong", EpKieuTheoCot("1", colTypes[colSoLuong])));
            }

            string colDonGia = TimCot(cols, "DonGia", "GiaNhap", "GiaTri");
            if (!string.IsNullOrWhiteSpace(colDonGia))
            {
                insCols.Add($"[{colDonGia}]");
                insParams.Add("@DonGia");
                decimal gia = numGiaMua.Value > 0 ? numGiaMua.Value : numGiaTriUocTinh.Value;
                sqlParams.Add(new SqlParameter("@DonGia", EpKieuTheoCot(gia.ToString(CultureInfo.InvariantCulture), colTypes[colDonGia])));
            }

            string colGhiChu = TimCot(cols, "GhiChu");
            if (!string.IsNullOrWhiteSpace(colGhiChu))
            {
                insCols.Add($"[{colGhiChu}]");
                insParams.Add("@GhiChu");
                sqlParams.Add(new SqlParameter("@GhiChu", txtGhiChuPhieuNhap.Text.Trim()));
            }

            string sql = $"INSERT INTO [ChiTietPhieuNhap] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insParams)})";
            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                foreach (SqlParameter p in sqlParams) cmd.Parameters.Add(p);
                cmd.ExecuteNonQuery();
            }
        }

        private void TaoDonDuyetChoPhieuNhapKhongTrung(SqlConnection conn, SqlTransaction tran, string maPhieu, string maHienVat)
        {
            var cols = LayDanhSachCot(conn, tran, "DonDuyet");
            if (cols.Count == 0) return;

            var colTypes = LayKieuDuLieuCot(conn, tran, "DonDuyet");
            string maDoiTuongCol = TimCot(cols, "MaDoiTuong", "MaPhieu", "MaPhieuNhap", "SoPhieu");
            string ttCol = TimCot(cols, "TrangThaiDuyet", "TrangThai");

            if (!string.IsNullOrWhiteSpace(maDoiTuongCol) && !string.IsNullOrWhiteSpace(maPhieu))
            {
                string checkSql = $"SELECT COUNT(*) FROM [DonDuyet] WHERE [{maDoiTuongCol}] = @MaDT";
                if (!string.IsNullOrWhiteSpace(ttCol))
                    checkSql += $" AND ([{ttCol}] IN (N'ChoDuyet', N'Chờ duyệt', N'CHO_DUYET') OR [{ttCol}] IS NULL)";

                using (SqlCommand cmdChk = new SqlCommand(checkSql, conn, tran))
                {
                    cmdChk.Parameters.AddWithValue("@MaDT", maPhieu);
                    if (Convert.ToInt32(cmdChk.ExecuteScalar()) > 0) return;
                }
            }

            string nguoiGiaoText = cboNguoiGiao.Text.Trim();
            string nhanVienText = txtNhanVienTiepNhan.Text.Trim();
            string nguoiLap = LayTenTaiKhoanDangNhap();
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = nhanVienText;

            string tenKho = cboKhoHienVat.SelectedIndex > 0 ? cboKhoHienVat.Text.Trim() : "";
            string tenPhong = cboPhongTrungBay.SelectedIndex > 0 ? cboPhongTrungBay.Text.Trim() : "";
            string viTriTongHop = string.Join(" | ", new[]
            {
                !string.IsNullOrWhiteSpace(tenKho) ? "Kho: " + tenKho : "",
                !string.IsNullOrWhiteSpace(tenPhong) ? "Phòng: " + tenPhong : ""
            }).Trim(' ', '|');

            var payload = new Dictionary<string, string>
            {
                ["BangDuLieu"] = "HienVat",
                ["HanhDong"] = _maHienVatSua.HasValue ? "SUA" : "THEM",
                ["MaDoiTuong"] = maHienVat,
                ["MaPhieu"] = maPhieu,
                ["TenHienVat"] = txtTenHienVat.Text.Trim(),
                ["LoaiHienVat"] = cboLoaiHienVat.Text.Trim(),
                ["ChatLieu"] = txtChatLieu.Text.Trim(),
                ["NienDai"] = txtNienDai.Text.Trim(),
                ["ThoiKy"] = txtThoiKy.Text.Trim(),
                ["XuatXu"] = txtXuatXu.Text.Trim(),
                ["KichThuoc"] = txtKichThuoc.Text.Trim(),
                ["TrongLuong"] = txtTrongLuong.Text.Trim(),
                ["MoTa"] = txtMoTa.Text,
                ["TinhTrang"] = cboTinhTrang.Text.Trim(),
                ["HinhThucTiepNhan"] = cboHinhThucTiepNhan.Text.Trim(),
                ["GiaTriUocTinh"] = numGiaTriUocTinh.Value.ToString(CultureInfo.InvariantCulture),
                ["GiaMua"] = numGiaMua.Value.ToString(CultureInfo.InvariantCulture),
                ["GiaTriThucTe"] = numGiaTriThucTe.Value.ToString(CultureInfo.InvariantCulture),
                ["NgayDinhGia"] = dtpNgayDinhGia.Value.ToString("yyyy-MM-dd"),
                ["DonViDinhGia"] = txtDonViDinhGia.Text.Trim(),
                ["KhoLuuTru"] = tenKho,
                ["PhongTrungBay"] = tenPhong,
                ["ViTriLuuTru"] = viTriTongHop,
                ["NguoiGiao"] = nguoiGiaoText,
                ["ChiTietNguoiGiao"] = lblChiTietNguoiGiao.Text.Trim(),
                ["NhanVienTiepNhan"] = nhanVienText,
                ["NgayNhap"] = dtpNgayNhap.Value.ToString("yyyy-MM-dd"),
                ["AnhHienVat"] = txtDuongDanAnh.Text.Trim(),
                ["HinhAnh"] = txtDuongDanAnh.Text.Trim(),
                ["GhiChu"] = txtGhiChuHv.Text.Trim(),
                ["GhiChuPhieuNhap"] = txtGhiChuPhieuNhap.Text.Trim(),
                ["TrangThaiDuyet"] = "ChoDuyet"
            };
            string jsonPayload = BuildJson(payload);

            var insertCols = new List<string>();
            var paramNames = new List<string>();
            var sqlParams = new List<SqlParameter>();

            void AddCol(string colName, object val, string pName)
            {
                if (!cols.Contains(colName)) return;
                insertCols.Add($"[{colName}]");
                paramNames.Add(pName);

                object finalVal = val ?? DBNull.Value;
                if (finalVal != DBNull.Value && colTypes.TryGetValue(colName, out string dt))
                    finalVal = EpKieuTheoCot(finalVal.ToString(), dt);

                sqlParams.Add(new SqlParameter(pName, finalVal ?? DBNull.Value));
            }

            AddCol("SoPhieu", txtMaPhieuTuDong.Text.Trim(), "@SoPhieu");
            AddCol("LoaiDon", "PhieuNhap_THEM", "@LoaiDon");
            AddCol("BangDuLieu", "PhieuNhap", "@BangDuLieu");
            AddCol("HanhDong", "THEM", "@HanhDong");
            AddCol("TieuDe", $"Phiếu nhập hiện vật: {txtTenHienVat.Text.Trim()} (Mã HV: {maHienVat})", "@TieuDe");
            AddCol("NoiDung", $"Người giao/hiến tặng: {nguoiGiaoText} ({lblChiTietNguoiGiao.Text}) | Nhân viên TN: {nhanVienText}", "@NoiDung");
            AddCol("MaDoiTuong", maPhieu, "@MaDoiTuong");
            AddCol("MaPhieu", maPhieu, "@MaPhieu");
            AddCol("MaPhieuNhap", maPhieu, "@MaPhieuNhap");
            AddCol("DuLieuDeXuat", jsonPayload, "@Payload");
            AddCol("Payload", jsonPayload, "@Payload");
            AddCol("ChiTietJson", jsonPayload, "@Payload");
            AddCol("TrangThai", "ChoDuyet", "@TrangThai");
            AddCol("TrangThaiDuyet", "ChoDuyet", "@TrangThai");
            AddCol("NguoiLap", nguoiLap, "@NguoiLap");
            AddCol("NguoiTao", nguoiLap, "@NguoiLap");
            AddCol("MaNhanVienTao", _maNhanVienTiepNhan, "@MaNhanVienTao");
            AddCol("NgayLap", DateTime.Now, "@NgayLap");
            AddCol("NgayTao", DateTime.Now, "@NgayLap");

            if (insertCols.Count == 0) return;

            string sqlIns = $"INSERT INTO [DonDuyet] ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", paramNames)})";
            using (SqlCommand cmdIns = new SqlCommand(sqlIns, conn, tran))
            {
                foreach (SqlParameter p in sqlParams) cmdIns.Parameters.Add(p);
                cmdIns.ExecuteNonQuery();
            }
        }

        private static string BuildJson(Dictionary<string, string> dict)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            bool first = true;
            foreach (var kv in dict)
            {
                if (!first) sb.Append(",");
                first = false;
                string val = (kv.Value ?? "")
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "")
                    .Replace("\n", "\\n");
                sb.Append($"\"{kv.Key}\":\"{val}\"");
            }
            sb.Append("}");
            return sb.ToString();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _previewImage != null)
            {
                picHinhAnh.Image = null;
                _previewImage.Dispose();
                _previewImage = null;
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // FrmHienVatChiTiet
            // 
            this.ClientSize = new System.Drawing.Size(638, 346);
            this.Name = "FrmHienVatChiTiet";
            this.ResumeLayout(false);

        }
    }
}