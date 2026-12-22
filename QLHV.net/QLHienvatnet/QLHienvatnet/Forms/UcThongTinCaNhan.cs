using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcThongTinCaNhan : UserControl
    {
        private readonly Color navy = Theme.NavyDeep, gold = Theme.Gold, bg = Theme.Background, surface = Theme.Surface, muted = Theme.Muted, text = Theme.Text;
        private PictureBox picAvatar;
        private Label lblName, lblRole, lblSub, lblMeta;
        private Button btnCapNhat, btnDoiAnh;
        private Panel _scroll;
        private FlowLayoutPanel _stack;
        private Panel _fields;
        private Control _hero;
        private bool _dangXep;
        private Font _fontTrong;
        private DataRow _nhanVienRow;
        private int? _maNv;
        private Image _anhBitmap;
        private string _duongDanAnh = "";
        private string _cotAnh = "AnhDaiDien";
        private static readonly string[] CotAnhUngVien = { "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh" };

        public UcThongTinCaNhan()
        {
            Dock = DockStyle.Fill; BackColor = bg;
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96F, 96F);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
            UpdateStyles();
            Disposed += (s, e) =>
            {
                if (_anhBitmap != null) { _anhBitmap.Dispose(); _anhBitmap = null; }
                if (_fontTrong != null) { _fontTrong.Dispose(); _fontTrong = null; }
            };
            BuildUI();
            LoadData();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Reflow();
        }

        private void BuildUI()
        {
            _scroll = new VungCuon { Dock = DockStyle.Fill, AutoScroll = true, BackColor = bg, Padding = new Padding(16, 12, 18, 16) };
            _scroll.Resize += (s, e) => Reflow();
            Controls.Add(_scroll);

            _stack = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                BackColor = bg,
                Margin = new Padding(0),
                Padding = new Padding(0),
                Width = 960
            };
            _scroll.Controls.Add(_stack);

            var hero = new TableLayoutPanel
            {
                Width = 960,
                Height = 148,
                AutoSize = false,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = surface,
                Padding = new Padding(14, 12, 14, 10),
                Margin = new Padding(0, 0, 0, 10)
            };
            hero.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94));
            hero.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            hero.RowStyles.Add(new RowStyle(SizeType.Absolute, 82));
            hero.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            hero.Paint += (s, e) => Theme.DrawCardBorder(hero, e.Graphics, 3, gold);
            _hero = hero;
            _stack.Controls.Add(hero);

            picAvatar = new PictureBox
            {
                Size = new Size(74, 74),
                Margin = new Padding(1, 3, 0, 0),
                BackColor = surface,
                Cursor = Cursors.Hand
            };
            picAvatar.Paint += (s, e) => VeAnhTron(e.Graphics, picAvatar.ClientRectangle, _anhBitmap, LayChuCaiDau(lblName == null ? "" : lblName.Text), surface, gold);
            picAvatar.Click += (s, e) =>
            {
                if (_anhBitmap != null) MoXemAnhDaiDien();
                else DoiAnhDaiDien();
            };
            hero.Controls.Add(picAvatar, 0, 0);

            var identity = new Panel { Height = 82, Dock = DockStyle.Fill, BackColor = surface, Margin = new Padding(4, 0, 0, 0) };
            lblName = new Label
            {
                Text = "Thông tin cá nhân",
                Dock = DockStyle.Top,
                Height = 28,
                Font = Theme.FontSemi(15F),
                ForeColor = text,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            var chipRow = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 24,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = surface,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            lblRole = new Label
            {
                Text = "Người dùng",
                AutoSize = true,
                Font = Theme.FontMedium(8.2F),
                ForeColor = Theme.PrimaryHover,
                BackColor = Theme.GoldPale,
                Padding = new Padding(8, 3, 8, 3),
                Margin = new Padding(0, 1, 6, 0)
            };
            lblMeta = new Label
            {
                Text = "",
                AutoSize = true,
                Font = Theme.FontRegular(9F),
                ForeColor = muted,
                Margin = new Padding(0, 3, 0, 0)
            };
            chipRow.Controls.Add(lblRole);
            chipRow.Controls.Add(lblMeta);
            lblSub = new Label
            {
                Text = "Hồ sơ cá nhân và ảnh đại diện",
                Dock = DockStyle.Top,
                Height = 20,
                Font = Theme.FontRegular(8.7F),
                ForeColor = muted,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft
            };
            identity.Controls.Add(lblSub);
            identity.Controls.Add(chipRow);
            identity.Controls.Add(lblName);
            hero.Controls.Add(identity, 1, 0);

            var actions = new FlowLayoutPanel
            {
                Tag = "actions",
                Dock = DockStyle.Fill,
                AutoSize = false,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = true,
                BackColor = surface,
                Margin = new Padding(0, 4, 0, 0),
                Padding = new Padding(0),
                Height = 40
            };
            btnCapNhat = TaoNut("Cập nhật thông tin", 168, true);
            btnCapNhat.Click += (s, e) => MoChinhSua();
            btnDoiAnh = TaoNut("Đổi ảnh", 96, false);
            btnDoiAnh.Click += (s, e) => DoiAnhDaiDien();
            var btnXoaAnh = TaoNut("Xóa ảnh", 92, false);
            Theme.StyleOutlineButton(btnXoaAnh, Color.FromArgb(252, 165, 165), Theme.Danger);
            btnXoaAnh.Click += (s, e) => XoaAnhDaiDien();
            actions.Controls.Add(btnCapNhat);
            actions.Controls.Add(btnDoiAnh);
            actions.Controls.Add(btnXoaAnh);
            hero.Controls.Add(actions, 0, 1);
            hero.SetColumnSpan(actions, 2);
        }

        private static Button TaoNut(string text, int width, bool chinh)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(width, 34),
                Margin = new Padding(0, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            if (chinh) Theme.StyleButton(btn, Theme.Gold, Theme.NavyDeep);
            else Theme.StyleOutlineButton(btn, Theme.Border, Theme.NavyDeep);
            return btn;
        }

        private int ContentWidth()
        {
            int view = _scroll == null ? 0 : _scroll.ClientSize.Width;
            if (view < 240) view = Width > 240 ? Width : 1000;
            int pad = _scroll == null ? 42 : _scroll.Padding.Horizontal;
            return Math.Max(360, view - pad - SystemInformation.VerticalScrollBarWidth - 8);
        }

        private void Reflow()
        {
            if (_dangXep || _stack == null) return;
            _dangXep = true;
            _stack.SuspendLayout();
            try
            {
                int w = ContentWidth();
                _stack.MaximumSize = new Size(w, 0);
                _stack.Width = w;
                XepHero(w);
                foreach (Control card in _stack.Controls)
                {
                    if (card == _hero) continue;
                    XepThe(card, w);
                }
            }
            finally
            {
                _stack.ResumeLayout(true);
                _dangXep = false;
            }
        }

        private void XepHero(int w)
        {
            if (_hero == null) return;
            _hero.Width = w;
            FlowLayoutPanel actions = null;
            foreach (Control c in _hero.Controls)
                if (c is FlowLayoutPanel f && Equals(f.Tag, "actions")) actions = f;
            _hero.PerformLayout();
            int nutCao = 40;
            if (actions != null)
            {
                foreach (Control b in actions.Controls)
                    nutCao = Math.Max(nutCao, b.Bottom + b.Margin.Bottom);
            }
            _hero.Height = _hero.Padding.Vertical + 82 + nutCao + 4;
        }

        private static void XepThe(Control card, int w)
        {
            card.Width = w;
            Label title = null;
            Panel fields = null;
            foreach (Control child in card.Controls)
            {
                if (Equals(child.Tag, "title") && child is Label lb) title = lb;
                if (Equals(child.Tag, "fields") && child is Panel panel) fields = panel;
            }
            if (fields == null) return;
            int inner = Math.Max(220, w - card.Padding.Horizontal);
            if (title != null)
            {
                title.SetBounds(card.Padding.Left, 9, inner, 22);
            }
            fields.SetBounds(card.Padding.Left, 36, inner, 0);
            fields.Width = inner;
            int gap = 8;
            int cols = inner >= 680 ? 2 : 1;
            int tileW = cols == 1 ? inner : (inner - gap) / 2;
            foreach (Control tile in fields.Controls)
                DatKichThuocO(tile, tileW);
            int y = 0;
            int rowHeight = 0;
            int index = 0;
            foreach (Control tile in fields.Controls)
            {
                int col = cols == 1 ? 0 : index % 2;
                if (col == 0 && index > 0)
                {
                    y += rowHeight;
                    rowHeight = 0;
                }
                tile.Location = new Point(col * (tileW + gap), y);
                rowHeight = Math.Max(rowHeight, tile.Height);
                index++;
            }
            fields.Height = y + rowHeight;
            card.Height = fields.Top + fields.Height + 10;
        }

        private static void DatKichThuocO(Control tile, int width)
        {
            tile.Width = Math.Max(160, width);
            Label val = null;
            foreach (Control c in tile.Controls)
            {
                if (!(c is Label lb)) continue;
                lb.Width = Math.Max(80, tile.Width - 24);
                if (Equals(lb.Tag, "value")) val = lb;
            }
            if (val == null) return;
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPadding;
            int textH = TextRenderer.MeasureText(val.Text, val.Font, new Size(val.Width, int.MaxValue), flags).Height;
            val.Height = Math.Max(20, textH + 2);
            tile.Height = val.Top + val.Height + 7;
        }

        private void ClearSections()
        {
            if (_stack == null) return;
            for (int i = _stack.Controls.Count - 1; i >= 0; i--)
            {
                if (_stack.Controls[i] == _hero) continue;
                Control c = _stack.Controls[i];
                _stack.Controls.RemoveAt(i);
                c.Dispose();
            }
            _fields = null;
        }

        private string DongPhuDe()
        {
            if (HeThongService.LaKhachHang())
                return string.IsNullOrWhiteSpace(_duongDanAnh) ? "Hồ sơ khách hàng · chưa có ảnh đại diện" : "Hồ sơ khách hàng · đã có ảnh đại diện";
            if (!_maNv.HasValue)
                return "Tài khoản chưa liên kết hồ sơ nhân viên";
            return string.IsNullOrWhiteSpace(_duongDanAnh)
                ? "Hồ sơ nhân viên · chọn Đổi ảnh để thêm ảnh đại diện"
                : "Hồ sơ nhân viên · công tác, gia đình và thông tin cá nhân";
        }

        private Font FontTrong()
        {
            if (_fontTrong == null) _fontTrong = new Font("Segoe UI", 9.3F, FontStyle.Italic);
            return _fontTrong;
        }

        private static Color MauGiaTri(string label, string value)
        {
            if (string.IsNullOrWhiteSpace(label) || string.IsNullOrWhiteSpace(value)) return Theme.Text;
            bool laTrangThai = label.IndexOf("Trạng thái", StringComparison.OrdinalIgnoreCase) >= 0
                || string.Equals(label, "Lỗi", StringComparison.OrdinalIgnoreCase);
            if (!laTrangThai) return Theme.Text;
            string v = value.ToLowerInvariant();
            if (v.Contains("lỗi") || v.Contains("khóa") || v.Contains("nghỉ") || v.Contains("từ chối") || v.Contains("hủy") || v.Contains("không"))
                return Theme.Danger;
            if (v.Contains("chờ") || v.Contains("tạm"))
                return Theme.Warning;
            if (v.Contains("hoạt") || v.Contains("duyệt") || v.Contains("làm việc") || v.Contains("mở"))
                return Theme.Success;
            return Theme.Text;
        }

        private void LoadData()
        {
            ClearSections();
            _nhanVienRow = null; _maNv = HeThongService.MaNhanVienHienTai;
            try
            {
                bool laKhach = HeThongService.LaKhachHang();
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    if (HeThongService.MaTaiKhoanHienTai.HasValue) LoadTaiKhoan(conn, HeThongService.MaTaiKhoanHienTai.Value);
                    if (laKhach) LoadKhachHang(conn);
                    else LoadNhanVien(conn);
                }
                bool khach = HeThongService.LaKhachHang();
                lblName.Text = string.IsNullOrWhiteSpace(HeThongService.HoTenHienTai)
                    ? (string.IsNullOrWhiteSpace(HeThongService.TenDangNhapHienTai) ? "Thông tin cá nhân" : HeThongService.TenDangNhapHienTai)
                    : HeThongService.HoTenHienTai;
                lblRole.Text = string.IsNullOrWhiteSpace(HeThongService.VaiTroHienTai) ? "Người dùng" : HeThongService.VaiTroHienTai;
                lblMeta.Text = string.IsNullOrWhiteSpace(HeThongService.TenDangNhapHienTai) ? "" : HeThongService.TenDangNhapHienTai;
                lblSub.Text = DongPhuDe();
                if (btnCapNhat != null) btnCapNhat.Text = khach ? "Đổi ảnh đại diện" : "Cập nhật thông tin";
                if (btnDoiAnh != null) btnDoiAnh.Visible = !khach;
                picAvatar.Invalidate();
                Reflow();
                CapNhatAnhTrenKhungChinh();
            }
            catch (Exception ex)
            {
                AddSection("Không tải được hồ sơ");
                AddRow("Lỗi", ex.Message);
                Reflow();
            }
        }

        private void LoadTaiKhoan(SqlConnection conn, int maTk)
        {
            AddSection("Thông tin tài khoản");
            if (!BangTonTai(conn, "TaiKhoan")) { AddRow("Tên đăng nhập", HeThongService.TenDangNhapHienTai); AddRow("Vai trò", HeThongService.VaiTroHienTai); return; }
            using (var cmd = new SqlCommand("SELECT TOP 1 TenDangNhap, VaiTro, TrangThai, NgayTao, LanDangNhapCuoi FROM TaiKhoan WHERE MaTaiKhoan=@MaTK", conn))
            {
                cmd.Parameters.AddWithValue("@MaTK", maTk);
                DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                if (dt.Rows.Count == 0) { AddRow("Tên đăng nhập", HeThongService.TenDangNhapHienTai); return; }
                DataRow r = dt.Rows[0];
                AddRow("Tên đăng nhập", V(r, "TenDangNhap"));
                AddRow("Vai trò", V(r, "VaiTro"));
                AddRow("Trạng thái", V(r, "TrangThai"));
                AddRow("Ngày tạo", D(r, "NgayTao"));
                AddRow("Lần đăng nhập cuối", D(r, "LanDangNhapCuoi", "dd/MM/yyyy HH:mm:ss"));
            }
        }

        private void LoadNhanVien(SqlConnection conn)
        {
            if (!_maNv.HasValue) { AddSection("Nhân viên"); AddRow("Trạng thái", "Không liên kết nhân viên."); return; }
            if (!BangTonTai(conn, "NhanVien")) { AddSection("Nhân viên"); AddRow("Trạng thái", "Bảng NhanVien không tồn tại."); return; }

            DamBaoCotMoRongNhanVien(conn);
            bool coPb = BangTonTai(conn, "PhongBan"), coCv = BangTonTai(conn, "ChucVu");
            string sql = $@"SELECT nv.*, {(coPb ? "ISNULL(pb.TenPhongBan,N'')" : "N''")} AS TenPhongBan, {(coCv ? "ISNULL(cv.TenChucVu,N'')" : "N''")} AS TenChucVu
                            FROM NhanVien nv
                            {(coPb ? "LEFT JOIN PhongBan pb ON nv.MaPhongBan=pb.MaPhongBan" : "")}
                            {(coCv ? "LEFT JOIN ChucVu cv ON nv.MaChucVu=cv.MaChucVu" : "")}
                            WHERE nv.MaNhanVien=@MaNV";
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaNV", _maNv.Value);
                DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                if (dt.Rows.Count == 0) { AddSection("Nhân viên"); AddRow("Trạng thái", "Không tìm thấy dữ liệu."); return; }
                _nhanVienRow = dt.Rows[0];
                _cotAnh = ChonCotAnh(_nhanVienRow);
                LoadAvatar(LayAnhTuRow(_nhanVienRow));

                AddSection("Thông tin cơ bản");
                AddRow("Mã nhân viên", V(_nhanVienRow, "MaNhanVienHienThi", "MaNhanVien"));
                AddRow("Họ tên", V(_nhanVienRow, "HoTen"));
                AddRow("Ngày sinh", D(_nhanVienRow, "NgaySinh"));
                AddRow("Giới tính", V(_nhanVienRow, "GioiTinh"));
                AddRow("CCCD", V(_nhanVienRow, "CCCD"));
                AddRow("Số điện thoại", V(_nhanVienRow, "SoDienThoai", "DienThoai"));
                AddRow("Email", V(_nhanVienRow, "Email"));
                AddRow("Địa chỉ", V(_nhanVienRow, "DiaChi"));
                AddRow("Quê quán", V(_nhanVienRow, "QueQuan"));
                AddRow("Dân tộc", V(_nhanVienRow, "DanToc"));
                AddRow("Tôn giáo", V(_nhanVienRow, "TonGiao"));
                AddRow("Trình độ học vấn", V(_nhanVienRow, "TrinhDoHocVan"));

                AddSection("Công tác");
                AddRow("Phòng ban", V(_nhanVienRow, "TenPhongBan"));
                AddRow("Chức vụ", V(_nhanVienRow, "TenChucVu"));
                AddRow("Ngày vào làm", D(_nhanVienRow, "NgayVaoLam"));
                AddRow("Trạng thái", V(_nhanVienRow, "TrangThai"));
                AddRow("Trạng thái duyệt", V(_nhanVienRow, "TrangThaiDuyet"));

                AddSection("Hoàn cảnh gia đình");
                AddRow("Tình trạng hôn nhân", V(_nhanVienRow, "TinhTrangHonNhan"));
                AddRow("Hoàn cảnh / thông tin gia đình", V(_nhanVienRow, "HoanCanhGiaDinh"));

                AddSection("Công tác chính trị");
                AddRow("Thông tin công tác chính trị", V(_nhanVienRow, "CongTacChinhTri"));
            }
        }

        private void LoadKhachHang(SqlConnection conn)
        {
            AddSection("Hồ sơ khách hàng");
            if (!BangTonTai(conn, "KhachHang") || !HeThongService.MaTaiKhoanHienTai.HasValue)
            {
                AddRow("Họ tên", HeThongService.HoTenHienTai);
                LoadAvatar("");
                return;
            }
            _cotAnh = DamBaoCotAnh(conn, "KhachHang");
            using (var cmd = new SqlCommand("SELECT TOP 1 * FROM KhachHang WHERE MaTaiKhoan=@MaTK", conn))
            {
                cmd.Parameters.AddWithValue("@MaTK", HeThongService.MaTaiKhoanHienTai.Value);
                DataTable dt = new DataTable(); using (var da = new SqlDataAdapter(cmd)) da.Fill(dt);
                if (dt.Rows.Count == 0) { AddRow("Họ tên", HeThongService.HoTenHienTai); LoadAvatar(""); return; }
                DataRow r = dt.Rows[0];
                _cotAnh = ChonCotAnh(r);
                LoadAvatar(LayAnhTuRow(r));
                AddRow("Mã khách hàng", V(r, "MaKhachHienThi", "MaKhachHang"));
                AddRow("Họ tên", V(r, "HoTen"));
                AddRow("Số điện thoại", V(r, "SoDienThoai"));
                AddRow("Email", V(r, "Email"));
                AddRow("CCCD", V(r, "CCCD"));
                AddRow("Địa chỉ", V(r, "DiaChi"));
                AddRow("Ngày tạo hồ sơ", D(r, "NgayTao"));
            }
        }

        private void MoChinhSua()
        {
            if (HeThongService.LaKhachHang())
            {
                DoiAnhDaiDien();
                return;
            }
            if (!_maNv.HasValue || _nhanVienRow == null) { MessageBox.Show("Không tìm thấy hồ sơ nhân viên để cập nhật.", "Thông báo"); return; }

            using (Form dlg = new Form())
            {
                var area = Screen.FromControl(this).WorkingArea;
                dlg.Text = "Cập nhật thông tin cá nhân";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.Sizable;
                dlg.MinimizeBox = false;
                dlg.ClientSize = new Size(Math.Min(860, Math.Max(620, area.Width - 100)), Math.Min(660, Math.Max(460, area.Height - 100)));
                dlg.MinimumSize = new Size(660, 500);
                dlg.BackColor = bg;
                dlg.Font = Theme.FontRegular(9.5F);

                var root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2, BackColor = bg, Margin = new Padding(0), Padding = new Padding(0) };
                root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                root.RowStyles.Add(new RowStyle(SizeType.Absolute, 60));
                dlg.Controls.Add(root);

                var scroll = new VungCuon { Dock = DockStyle.Fill, AutoScroll = true, BackColor = bg, Padding = new Padding(16, 12, 16, 6) };
                root.Controls.Add(scroll, 0, 0);

                var body = new FlowLayoutPanel
                {
                    FlowDirection = FlowDirection.TopDown,
                    WrapContents = false,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    BackColor = bg,
                    Width = 720,
                    Margin = new Padding(0),
                    Padding = new Padding(0)
                };
                scroll.Controls.Add(body);

                string anhTam = _duongDanAnh ?? "";
                bool doiAnh = false;
                Image anhDlg = string.IsNullOrWhiteSpace(anhTam) ? null : MauPhieuRenderer.TaiAnhAnToan(anhTam);
                dlg.FormClosed += (s, e) => { if (anhDlg != null) anhDlg.Dispose(); };

                var photo = new Panel { Width = 720, Height = 100, BackColor = surface, Margin = new Padding(0, 0, 0, 8) };
                photo.Paint += (s, e) => Theme.DrawCardBorder(photo, e.Graphics, 3, gold);
                var picEdit = new PictureBox { Size = new Size(72, 72), Location = new Point(14, 14), BackColor = surface, Cursor = Cursors.Hand };
                picEdit.Paint += (s, e) => VeAnhTron(e.Graphics, picEdit.ClientRectangle, anhDlg, LayChuCaiDau(V(_nhanVienRow, "HoTen")), surface, gold);
                var btnChonAnh = TaoNut("Chọn ảnh", 108, true);
                btnChonAnh.Location = new Point(100, 20);
                var btnXoaAnhDlg = TaoNut("Xóa ảnh", 92, false);
                Theme.StyleOutlineButton(btnXoaAnhDlg, Color.FromArgb(252, 165, 165), Theme.Danger);
                btnXoaAnhDlg.Location = new Point(216, 20);
                var lblAnhHint = new Label
                {
                    Text = "JPG, PNG hoặc BMP · tối đa 8 MB · tối thiểu 32×32 px",
                    AutoSize = true,
                    ForeColor = muted,
                    Font = Theme.FontRegular(8.6F),
                    Location = new Point(102, 58)
                };
                btnChonAnh.Click += (s, e) =>
                {
                    try
                    {
                        string p = ChonVaLuuFileAnh();
                        if (p == null) return;
                        anhTam = p;
                        doiAnh = true;
                        if (anhDlg != null) anhDlg.Dispose();
                        anhDlg = MauPhieuRenderer.TaiAnhAnToan(p);
                        picEdit.Invalidate();
                    }
                    catch (Exception ex) { MessageBox.Show("Không chọn được ảnh:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                };
                picEdit.Click += (s, e) => btnChonAnh.PerformClick();
                btnXoaAnhDlg.Click += (s, e) =>
                {
                    anhTam = "";
                    doiAnh = true;
                    if (anhDlg != null) { anhDlg.Dispose(); anhDlg = null; }
                    picEdit.Invalidate();
                };
                photo.Controls.Add(picEdit);
                photo.Controls.Add(btnChonAnh);
                photo.Controls.Add(btnXoaAnhDlg);
                photo.Controls.Add(lblAnhHint);
                body.Controls.Add(photo);

                var grid = new TableLayoutPanel
                {
                    ColumnCount = 2,
                    AutoSize = true,
                    AutoSizeMode = AutoSizeMode.GrowAndShrink,
                    Width = 720,
                    BackColor = bg,
                    Margin = new Padding(0),
                    Padding = new Padding(0),
                    GrowStyle = TableLayoutPanelGrowStyle.AddRows
                };
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                int row = 0;
                void Sec(string t)
                {
                    grid.RowCount = row + 1;
                    grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    var l = new Label
                    {
                        Text = t,
                        AutoSize = true,
                        Font = Theme.FontSemi(11F),
                        ForeColor = navy,
                        Margin = new Padding(0, 5, 0, 5)
                    };
                    grid.Controls.Add(l, 0, row);
                    grid.SetColumnSpan(l, 2);
                    row++;
                }
                TextBox O(string label, string val, int col, int span = 1, bool multi = false)
                {
                    grid.RowCount = Math.Max(grid.RowCount, row + 1);
                    while (grid.RowStyles.Count <= row) grid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                    var host = new Panel
                    {
                        Height = multi ? 94 : 56,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0, 0, col == 0 && span == 1 ? 8 : 0, 7),
                        BackColor = bg
                    };
                    var lb = new Label
                    {
                        Text = label,
                        Dock = DockStyle.Top,
                        Height = 18,
                        ForeColor = muted,
                        Font = Theme.FontMedium(8.2F),
                        TextAlign = ContentAlignment.BottomLeft
                    };
                    var tb = new TextBox
                    {
                        Text = val ?? "",
                        Dock = DockStyle.Top,
                        Height = multi ? 64 : 27,
                        Font = Theme.FontRegular(10F),
                        BorderStyle = BorderStyle.FixedSingle,
                        BackColor = surface
                    };
                    if (multi)
                    {
                        tb.Multiline = true;
                        tb.ScrollBars = ScrollBars.Vertical;
                        tb.AcceptsReturn = true;
                    }
                    host.Controls.Add(tb);
                    host.Controls.Add(lb);
                    grid.Controls.Add(host, col, row);
                    if (span > 1) grid.SetColumnSpan(host, span);
                    return tb;
                }

                Sec("Thông tin cá nhân");
                var tbHoTen = O("Họ tên", V(_nhanVienRow, "HoTen"), 0);
                var tbNgaySinh = O("Ngày sinh (dd/MM/yyyy)", D(_nhanVienRow, "NgaySinh"), 1);
                row++;
                var tbGioiTinh = O("Giới tính", V(_nhanVienRow, "GioiTinh"), 0);
                var tbCCCD = O("CCCD", V(_nhanVienRow, "CCCD"), 1);
                row++;
                var tbSDT = O("Số điện thoại", V(_nhanVienRow, "SoDienThoai", "DienThoai"), 0);
                var tbEmail = O("Email", V(_nhanVienRow, "Email"), 1);
                row++;
                var tbQueQuan = O("Quê quán", V(_nhanVienRow, "QueQuan"), 0);
                var tbDanToc = O("Dân tộc", V(_nhanVienRow, "DanToc"), 1);
                row++;
                var tbTonGiao = O("Tôn giáo", V(_nhanVienRow, "TonGiao"), 0);
                var tbHocVan = O("Trình độ học vấn", V(_nhanVienRow, "TrinhDoHocVan"), 1);
                row++;
                var tbDiaChi = O("Địa chỉ", V(_nhanVienRow, "DiaChi"), 0, 2, true);
                row++;

                Sec("Hoàn cảnh gia đình");
                var tbHonNhan = O("Tình trạng hôn nhân", V(_nhanVienRow, "TinhTrangHonNhan"), 0, 2);
                row++;
                var tbGiaDinh = O("Hoàn cảnh / thông tin gia đình", V(_nhanVienRow, "HoanCanhGiaDinh"), 0, 2, true);
                row++;

                Sec("Công tác chính trị");
                var tbChinhTri = O("Thông tin công tác chính trị", V(_nhanVienRow, "CongTacChinhTri"), 0, 2, true);
                body.Controls.Add(grid);

                void XepDialog()
                {
                    int extra = scroll.VerticalScroll.Visible ? SystemInformation.VerticalScrollBarWidth : 0;
                    int w = Math.Max(420, scroll.ClientSize.Width - scroll.Padding.Horizontal - extra);
                    body.Width = w;
                    photo.Width = w;
                    grid.Width = w;
                }
                scroll.Resize += (s, e) => XepDialog();
                dlg.Shown += (s, e) => XepDialog();

                var foot = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(14, 0, 10, 0) };
                foot.Paint += (s, e) => { using (var p = new Pen(Theme.Border)) e.Graphics.DrawLine(p, 0, 0, foot.Width, 0); };
                var btnPanel = new FlowLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    FlowDirection = FlowDirection.RightToLeft,
                    WrapContents = false,
                    BackColor = surface,
                    Padding = new Padding(0, 10, 4, 0)
                };
                foot.Controls.Add(btnPanel);
                root.Controls.Add(foot, 0, 1);
                var btnSave = new Button { Text = "Lưu thay đổi", Width = 132, Height = 36, Margin = new Padding(8, 0, 0, 0), FlatStyle = FlatStyle.Flat };
                Theme.StyleButton(btnSave, gold, navy);
                var btnCancel = new Button { Text = "Hủy", Width = 96, Height = 36, Margin = new Padding(0), FlatStyle = FlatStyle.Flat };
                Theme.StyleOutlineButton(btnCancel, Theme.Border, navy);
                btnCancel.Click += (s, e) => dlg.Close();
                btnSave.Click += (s, e) =>
                {
                    try
                    {
                        LuuThongTinNhanVien(tbHoTen.Text, tbNgaySinh.Text, tbGioiTinh.Text, tbCCCD.Text, tbSDT.Text, tbEmail.Text, tbDiaChi.Text,
                            tbQueQuan.Text, tbDanToc.Text, tbTonGiao.Text, tbHocVan.Text, tbHonNhan.Text, tbGiaDinh.Text, tbChinhTri.Text);
                        if (doiAnh) LuuDuongDanAnh(anhTam);
                        dlg.DialogResult = DialogResult.OK; dlg.Close();
                        LoadData();
                        MessageBox.Show("Đã cập nhật thông tin cá nhân.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Không lưu được:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                };
                btnPanel.Controls.Add(btnSave); btnPanel.Controls.Add(btnCancel);
                dlg.AcceptButton = btnSave;
                dlg.CancelButton = btnCancel;
                dlg.ShowDialog(this);
            }
        }

        private void LuuThongTinNhanVien(string hoTen, string ngaySinhStr, string gioiTinh, string cccd, string sdt, string email, string diaChi,
            string queQuan, string danToc, string tonGiao, string hocVan, string honNhan, string giaDinh, string chinhTri)
        {
            if (!_maNv.HasValue) throw new InvalidOperationException("Không xác định nhân viên.");
            DateTime? ngaySinh = null;
            if (!string.IsNullOrWhiteSpace(ngaySinhStr))
            {
                if (DateTime.TryParseExact(ngaySinhStr.Trim(), new[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" }, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var d))
                    ngaySinh = d;
                else if (DateTime.TryParse(ngaySinhStr, out var d2)) ngaySinh = d2;
                else throw new InvalidOperationException("Ngày sinh không hợp lệ (dd/MM/yyyy).");
            }

            using (var conn = Db.GetConnection())
            {
                conn.Open();
                DamBaoCotMoRongNhanVien(conn);
                string sql = @"UPDATE NhanVien SET HoTen=@HoTen, NgaySinh=@NgaySinh, GioiTinh=@GioiTinh, CCCD=@CCCD, SoDienThoai=@SDT, Email=@Email, DiaChi=@DiaChi,
                                QueQuan=@QueQuan, DanToc=@DanToc, TonGiao=@TonGiao, TrinhDoHocVan=@HocVan, TinhTrangHonNhan=@HonNhan, HoanCanhGiaDinh=@GiaDinh, CongTacChinhTri=@ChinhTri
                                WHERE MaNhanVien=@MaNV";
                using (var cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@MaNV", _maNv.Value);
                    cmd.Parameters.AddWithValue("@HoTen", (object)NullIfEmpty(hoTen) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@NgaySinh", (object)ngaySinh ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@GioiTinh", (object)NullIfEmpty(gioiTinh) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@CCCD", (object)NullIfEmpty(cccd) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@SDT", (object)NullIfEmpty(sdt) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Email", (object)NullIfEmpty(email) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DiaChi", (object)NullIfEmpty(diaChi) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@QueQuan", (object)NullIfEmpty(queQuan) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@DanToc", (object)NullIfEmpty(danToc) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@TonGiao", (object)NullIfEmpty(tonGiao) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HocVan", (object)NullIfEmpty(hocVan) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@HonNhan", (object)NullIfEmpty(honNhan) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@GiaDinh", (object)NullIfEmpty(giaDinh) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@ChinhTri", (object)NullIfEmpty(chinhTri) ?? DBNull.Value);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Không tìm thấy nhân viên để cập nhật.");
                }
            }
            HeThongService.HoTenHienTai = NullIfEmpty(hoTen) ?? HeThongService.HoTenHienTai;
            HeThongService.ThongBaoNhanVienDaCapNhat();
            FrmMain main = FindForm() as FrmMain;
            if (main != null) main.LamMoiThongTinNguoiDung();
        }

        private void MoXemAnhDaiDien()
        {
            if (_anhBitmap == null)
            {
                DoiAnhDaiDien();
                return;
            }

            using (var dlg = new Form())
            {
                dlg.Text = "Ảnh đại diện";
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.Sizable;
                dlg.MinimizeBox = false;
                dlg.MaximizeBox = true;
                dlg.ClientSize = new Size(520, 520);
                dlg.MinimumSize = new Size(320, 360);
                dlg.BackColor = Color.Black;

                var viewer = new PictureBox
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Black,
                    SizeMode = PictureBoxSizeMode.Zoom,
                    Image = _anhBitmap,
                    Cursor = Cursors.Hand
                };
                viewer.Click += (s, e) => dlg.Close();
                dlg.Controls.Add(viewer);
                dlg.ShowDialog(FindForm());
            }
        }

        private void DoiAnhDaiDien()
        {
            if (!CoTheLuuAnh(out string loi)) { MessageBox.Show(loi, "Thông báo"); return; }
            try
            {
                string rel = ChonVaLuuFileAnh();
                if (rel == null) return;
                LuuDuongDanAnh(rel);
                LoadData();
                MessageBox.Show("Đã cập nhật ảnh đại diện.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Không cập nhật được ảnh:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void XoaAnhDaiDien()
        {
            if (string.IsNullOrWhiteSpace(_duongDanAnh)) { MessageBox.Show("Chưa có ảnh đại diện.", "Thông báo"); return; }
            if (!CoTheLuuAnh(out string loi)) { MessageBox.Show(loi, "Thông báo"); return; }
            if (MessageBox.Show("Xóa ảnh đại diện hiện tại?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                LuuDuongDanAnh("");
                LoadData();
                MessageBox.Show("Đã xóa ảnh đại diện.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Không xóa được ảnh:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private string ChonVaLuuFileAnh()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return null;

                var fi = new FileInfo(ofd.FileName);
                if (fi.Length > 8 * 1024 * 1024)
                    throw new InvalidOperationException("Ảnh lớn hơn 8 MB. Hãy chọn ảnh nhỏ hơn.");

                using (var fs = new FileStream(ofd.FileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var img = Image.FromStream(fs))
                {
                    if (img.Width < 32 || img.Height < 32)
                        throw new InvalidOperationException("Ảnh quá nhỏ. Chọn ảnh tối thiểu 32×32 px.");
                }

                bool khach = HeThongService.LaKhachHang();
                string dirName = khach ? Path.Combine("Uploads", "Avatars") : "AnhNhanVien";
                string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, dirName);
                Directory.CreateDirectory(dir);
                string ext = Path.GetExtension(ofd.FileName);
                if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";
                string prefix = khach ? "kh" : "nv";
                int id = khach ? (HeThongService.MaTaiKhoanHienTai ?? 0) : (_maNv ?? 0);
                string fileName = $"{prefix}_{id}_{DateTime.Now:yyyyMMddHHmmss}{ext}";
                File.Copy(ofd.FileName, Path.Combine(dir, fileName), true);
                return Path.Combine(dirName, fileName);
            }
        }

        private bool CoTheLuuAnh(out string loi)
        {
            if (HeThongService.LaKhachHang())
            {
                if (!HeThongService.MaTaiKhoanHienTai.HasValue)
                {
                    loi = "Không xác định tài khoản khách hàng để gắn ảnh đại diện.";
                    return false;
                }
                loi = null;
                return true;
            }
            if (!_maNv.HasValue)
            {
                loi = "Không xác định nhân viên để gắn ảnh đại diện.";
                return false;
            }
            loi = null;
            return true;
        }

        private void LuuDuongDanAnh(string relPath)
        {
            bool khach = HeThongService.LaKhachHang();
            string table = khach ? "KhachHang" : "NhanVien";
            string where = khach ? "MaTaiKhoan=@Id" : "MaNhanVien=@Id";
            int id = khach ? HeThongService.MaTaiKhoanHienTai.Value : _maNv.Value;

            using (var conn = Db.GetConnection())
            {
                conn.Open();
                if (!BangTonTai(conn, table))
                    throw new InvalidOperationException("Không tìm thấy hồ sơ để lưu ảnh đại diện.");
                var cols = new System.Collections.Generic.List<string>();
                foreach (string c in CotAnhUngVien)
                    if (CotTonTai(conn, table, c)) cols.Add(c);
                if (cols.Count == 0) cols.Add(DamBaoCotAnh(conn, table));
                string setSql = string.Join(", ", cols.ConvertAll(c => "[" + c + "]=@A"));
                using (var cmd = new SqlCommand($"UPDATE dbo.[{table}] SET {setSql} WHERE {where}", conn))
                {
                    cmd.Parameters.AddWithValue("@A", string.IsNullOrWhiteSpace(relPath) ? (object)DBNull.Value : relPath);
                    cmd.Parameters.AddWithValue("@Id", id);
                    if (cmd.ExecuteNonQuery() == 0)
                        throw new InvalidOperationException("Không tìm thấy hồ sơ để lưu ảnh đại diện.");
                }
                _cotAnh = cols[0];
            }
            LoadAvatar(relPath);
        }

        private void LoadAvatar(string path)
        {
            _duongDanAnh = path ?? "";
            if (_anhBitmap != null) { var old = _anhBitmap; _anhBitmap = null; old.Dispose(); }
            _anhBitmap = string.IsNullOrWhiteSpace(_duongDanAnh) ? null : MauPhieuRenderer.TaiAnhAnToan(_duongDanAnh);
            if (picAvatar != null) picAvatar.Invalidate();
            CapNhatAnhTrenKhungChinh();
        }

        private void DamBaoCotMoRongNhanVien(SqlConnection conn)
        {
            EnsureColumn(conn, "NhanVien", "QueQuan", "NVARCHAR(300) NULL");
            EnsureColumn(conn, "NhanVien", "DanToc", "NVARCHAR(50) NULL");
            EnsureColumn(conn, "NhanVien", "TonGiao", "NVARCHAR(50) NULL");
            EnsureColumn(conn, "NhanVien", "TrinhDoHocVan", "NVARCHAR(200) NULL");
            EnsureColumn(conn, "NhanVien", "TinhTrangHonNhan", "NVARCHAR(50) NULL");
            EnsureColumn(conn, "NhanVien", "HoanCanhGiaDinh", "NVARCHAR(1000) NULL");
            EnsureColumn(conn, "NhanVien", "CongTacChinhTri", "NVARCHAR(1000) NULL");
            EnsureColumn(conn, "NhanVien", "AnhDaiDien", "NVARCHAR(500) NULL");
        }

        private string DamBaoCotAnh(SqlConnection conn, string table)
        {
            foreach (string col in CotAnhUngVien)
            {
                if (CotTonTai(conn, table, col)) return col;
            }
            EnsureColumn(conn, table, "AnhDaiDien", "NVARCHAR(500) NULL");
            return "AnhDaiDien";
        }

        private static bool CotTonTai(SqlConnection conn, string table, string col)
        {
            using (var cmd = new SqlCommand("SELECT COL_LENGTH(@T, @C)", conn))
            {
                cmd.Parameters.AddWithValue("@T", "dbo." + table);
                cmd.Parameters.AddWithValue("@C", col);
                object o = cmd.ExecuteScalar();
                return o != null && o != DBNull.Value;
            }
        }

        private static string ChonCotAnh(DataRow r)
        {
            if (r != null)
            {
                foreach (string c in CotAnhUngVien)
                {
                    if (r.Table.Columns.Contains(c) && r[c] != DBNull.Value && !string.IsNullOrWhiteSpace(r[c].ToString()))
                        return c;
                }
                foreach (string c in CotAnhUngVien)
                    if (r.Table.Columns.Contains(c)) return c;
            }
            return "AnhDaiDien";
        }

        private static string LayAnhTuRow(DataRow r)
        {
            if (r == null) return "";
            foreach (string c in CotAnhUngVien)
            {
                if (r.Table.Columns.Contains(c) && r[c] != DBNull.Value)
                {
                    string v = r[c].ToString().Trim();
                    if (!string.IsNullOrWhiteSpace(v)) return v;
                }
            }
            return "";
        }

        private void CapNhatAnhTrenKhungChinh()
        {
            var main = FindForm() as FrmMain;
            if (main == null || main.IsDisposed) return;
            string ten = lblName == null || string.IsNullOrWhiteSpace(lblName.Text) ? HeThongService.HoTenHienTai : lblName.Text;
            main.HienThiAnhDaiDien(_duongDanAnh, LayChuCaiDau(ten));
        }

        private void VeAnhTron(Graphics g, Rectangle bounds, Image image, string chuCai, Color nen, Color vien)
        {
            if (bounds.Width < 8 || bounds.Height < 8) return;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            using (var nenBrush = new SolidBrush(nen)) g.FillRectangle(nenBrush, bounds);

            int pad = Math.Max(2, bounds.Width / 28);
            var rect = new Rectangle(bounds.X + pad, bounds.Y + pad, bounds.Width - pad * 2 - 1, bounds.Height - pad * 2 - 1);
            using (var path = new GraphicsPath())
            {
                path.AddEllipse(rect);
                g.SetClip(path);
                if (image != null)
                {
                    float scale = Math.Max(rect.Width / (float)image.Width, rect.Height / (float)image.Height);
                    float w = image.Width * scale;
                    float h = image.Height * scale;
                    g.DrawImage(image, rect.X + (rect.Width - w) / 2f, rect.Y + (rect.Height - h) / 2f, w, h);
                }
                else
                {
                    using (var br = new LinearGradientBrush(rect, Color.FromArgb(236, 240, 245), Color.FromArgb(203, 213, 225), LinearGradientMode.ForwardDiagonal))
                        g.FillEllipse(br, rect);
                    using (var f = new Font("Segoe UI", Math.Max(9f, rect.Width / 3.4f), FontStyle.Bold))
                    using (var br = new SolidBrush(navy))
                        g.DrawString(string.IsNullOrWhiteSpace(chuCai) ? "HV" : chuCai, f, br, rect,
                            new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                }
                g.ResetClip();
            }
            using (var pen = new Pen(vien, Math.Max(2f, bounds.Width / 28f))) g.DrawEllipse(pen, rect);
        }

        private static string LayChuCaiDau(string hoTen)
        {
            if (string.IsNullOrWhiteSpace(hoTen)) return "HV";
            string[] parts = hoTen.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return "HV";
            string dau = parts[0].Substring(0, 1);
            string cuoi = parts.Length == 1 ? "" : parts[parts.Length - 1].Substring(0, 1);
            return (dau + cuoi).ToUpper(new System.Globalization.CultureInfo("vi-VN"));
        }

        private static void EnsureColumn(SqlConnection conn, string table, string col, string type)
        {
            try
            {
                string sql = $"IF COL_LENGTH('dbo.{table}','{col}') IS NULL ALTER TABLE dbo.{table} ADD [{col}] {type}";
                using (var cmd = new SqlCommand(sql, conn)) cmd.ExecuteNonQuery();
            }
            catch { }
        }

        private void AddSection(string title)
        {
            int w = ContentWidth();
            var card = new Panel
            {
                Width = w,
                Height = 64,
                BackColor = surface,
                Margin = new Padding(0, 0, 0, 8),
                Padding = new Padding(12, 9, 12, 9),
                Tag = "section"
            };
            card.Paint += (s, e) =>
            {
                Theme.DrawCardBorder(card, e.Graphics);
                using (var b = new SolidBrush(gold))
                    e.Graphics.FillRectangle(b, 0, 11, 3, 15);
            };
            card.Controls.Add(new Label
            {
                Text = title,
                AutoSize = false,
                Location = new Point(12, 9),
                Size = new Size(Math.Max(180, w - 24), 22),
                Font = Theme.FontSemi(10.5F),
                ForeColor = navy,
                Tag = "title"
            });
            _fields = new Panel
            {
                Tag = "fields",
                Location = new Point(12, 36),
                Size = new Size(Math.Max(180, w - 24), 22),
                BackColor = surface,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            card.Controls.Add(_fields);
            _stack.Controls.Add(card);
        }

        private void AddRow(string label, string value)
        {
            if (_fields == null) AddSection("Thông tin");
            bool trong = string.IsNullOrWhiteSpace(value);
            string hien = trong ? "Chưa cập nhật" : value.Trim();
            var tile = new Panel
            {
                Width = 280,
                Height = 62,
                BackColor = Theme.SurfaceSoft,
                Margin = new Padding(0, 0, 8, 7)
            };
            tile.Paint += (s, e) =>
            {
                var p = (Control)s;
                using (var pen = new Pen(Theme.Border))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
            tile.Controls.Add(new Label
            {
                Text = label,
                AutoSize = false,
                Location = new Point(10, 6),
                Size = new Size(256, 15),
                Font = Theme.FontMedium(7.7F),
                ForeColor = muted,
                Tag = "cap"
            });
            tile.Controls.Add(new Label
            {
                Text = hien,
                AutoSize = false,
                Location = new Point(10, 22),
                Size = new Size(256, 20),
                Font = trong ? FontTrong() : Theme.FontRegular(9.1F),
                ForeColor = trong ? Theme.MutedLight : MauGiaTri(label, hien),
                Tag = "value"
            });
            _fields.Controls.Add(tile);
        }

        private sealed class VungCuon : Panel
        {
            public VungCuon()
            {
                SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
                UpdateStyles();
            }
        }

        private static string V(DataRow r, params string[] cols) { foreach (var c in cols) if (r.Table.Columns.Contains(c) && r[c] != DBNull.Value) return r[c].ToString(); return ""; }
        private static string D(DataRow r, string col, string fmt = "dd/MM/yyyy") { if (!r.Table.Columns.Contains(col) || r[col] == DBNull.Value) return ""; if (r[col] is DateTime dt) return dt.ToString(fmt); return r[col].ToString(); }
        private static bool BangTonTai(SqlConnection conn, string tableName) { using (var cmd = new SqlCommand("SELECT OBJECT_ID(@T,'U')", conn)) { cmd.Parameters.AddWithValue("@T", "dbo." + tableName); object o = cmd.ExecuteScalar(); return o != null && o != DBNull.Value; } }
        private static string NullIfEmpty(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }
    }
}

