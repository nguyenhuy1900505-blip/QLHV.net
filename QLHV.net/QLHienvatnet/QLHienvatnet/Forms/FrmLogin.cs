using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;
using QLHienvatnet.Models;

namespace QLHienvatnet.Forms
{
    public class FrmLogin : Form
    {
        private TextBox txtTaiKhoan;
        private TextBox txtMatKhau;
        private Button btnDangNhap;
        private Button btnHienMatKhau;
        private Panel pnlTrai;
        private Panel pnlPhai;
        private Panel card;
        private Label lblTrangThaiHeThong;

        private readonly Color xanhTham = Theme.NavyDeep;
        private readonly Color xanhVua = Theme.Navy;
        private readonly Color vangDong = Theme.Gold;
        private readonly Color vangDongSang = Theme.GoldSoft;
        private readonly Color nenSang = Theme.Background;
        private readonly Color vienNhat = Theme.Border;
        private readonly Color chuPhu = Theme.Muted;

        public FrmLogin()
        {
            KhoiTaoGiaoDien();
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Đăng nhập - Hệ thống Quản lý Hiện vật Bảo tàng";
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            ClientSize = new Size(1160, 660);
            MinimumSize = new Size(920, 580);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = nenSang;
            Font = new Font("Segoe UI", 10);
            DoubleBuffered = true;

            TableLayoutPanel layoutChinh = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };
            layoutChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutChinh.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            layoutChinh.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            Controls.Add(layoutChinh);

            pnlTrai = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = xanhTham,
                Margin = new Padding(0)
            };
            pnlTrai.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (LinearGradientBrush brush = new LinearGradientBrush(
                    pnlTrai.ClientRectangle,
                    xanhTham,
                    xanhVua,
                    LinearGradientMode.Vertical))
                {
                    e.Graphics.FillRectangle(brush, pnlTrai.ClientRectangle);
                }

                if (pnlTrai.Width > 80 && pnlTrai.Height > 80)
                {
                    using (Pen penKhung = new Pen(Color.FromArgb(75, vangDong), 1.2f))
                    {
                        e.Graphics.DrawRectangle(
                            penKhung,
                            22,
                            22,
                            pnlTrai.Width - 45,
                            pnlTrai.Height - 45);
                    }
                }

                using (Pen penAccent = new Pen(vangDong, 2.5f))
                {
                    e.Graphics.DrawLine(penAccent, 56, 336, 136, 336);
                }
            };
            pnlTrai.Resize += (s, e) =>
            {
                if (lblTrangThaiHeThong != null)
                {
                    lblTrangThaiHeThong.Location = new Point(
                        56,
                        Math.Max(420, pnlTrai.ClientSize.Height - 68));
                }
                pnlTrai.Invalidate();
            };
            layoutChinh.Controls.Add(pnlTrai, 0, 0);

            Panel badgeIcon = new Panel
            {
                Size = new Size(86, 86),
                Location = new Point(56, 102),
                BackColor = Color.FromArgb(32, 58, 96)
            };
            badgeIcon.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen p = new Pen(vangDong, 1.5f))
                {
                    e.Graphics.DrawRectangle(p, 0, 0, badgeIcon.Width - 1, badgeIcon.Height - 1);
                }
            };
            pnlTrai.Controls.Add(badgeIcon);

            Label lblIcon = new Label
            {
                Text = "🏛",
                Font = new Font("Segoe UI Emoji", 36),
                ForeColor = vangDongSang,
                AutoSize = true,
                Location = new Point(11, 8),
                BackColor = Color.Transparent
            };
            badgeIcon.Controls.Add(lblIcon);

            Label lblSubBrand = new Label
            {
                Text = "MUSEUM HERITAGE ARCHIVE",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                ForeColor = vangDong,
                AutoSize = true,
                Location = new Point(56, 210),
                BackColor = Color.Transparent
            };
            pnlTrai.Controls.Add(lblSubBrand);

            Label lblTen = new Label
            {
                Text = "QUẢN LÝ\nHIỆN VẬT",
                Font = new Font("Segoe UI", 30, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(54, 234),
                BackColor = Color.Transparent
            };
            pnlTrai.Controls.Add(lblTen);

            Label lblMoTa = new Label
            {
                Text = "Nền tảng quản trị hiện vật cao cấp — lưu trữ, kiểm kê,\ntrưng bày, phê duyệt và đấu giá trong một hệ thống.",
                Font = new Font("Segoe UI", 10.5f),
                ForeColor = Color.FromArgb(210, 222, 238),
                AutoSize = true,
                Location = new Point(56, 350),
                BackColor = Color.Transparent
            };
            pnlTrai.Controls.Add(lblMoTa);

            lblTrangThaiHeThong = new Label
            {
                Text = "●  Cổng xác thực an toàn cho cán bộ, quản trị & khách hàng",
                Font = new Font("Segoe UI", 9.5f),
                ForeColor = vangDongSang,
                AutoSize = true,
                Location = new Point(56, 540),
                BackColor = Color.Transparent
            };
            pnlTrai.Controls.Add(lblTrangThaiHeThong);

            pnlPhai = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(238, 242, 248),
                Margin = new Padding(0)
            };
            pnlPhai.Paint += (s, e) =>
            {
                using (var br = new LinearGradientBrush(pnlPhai.ClientRectangle, Color.FromArgb(244, 247, 252), Color.FromArgb(228, 235, 245), LinearGradientMode.ForwardDiagonal))
                    e.Graphics.FillRectangle(br, pnlPhai.ClientRectangle);
            };
            pnlPhai.Resize += (s, e) => CapNhatBoCucCard();
            layoutChinh.Controls.Add(pnlPhai, 1, 0);

            card = new Panel
            {
                Size = new Size(440, 470),
                BackColor = Color.White
            };
            card.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var shadow = new SolidBrush(Color.FromArgb(20, 15, 23, 42)))
                    e.Graphics.FillRectangle(shadow, 6, 6, card.Width - 2, card.Height - 2);
                using (var bgB = new SolidBrush(Color.White))
                    e.Graphics.FillRectangle(bgB, 0, 0, card.Width - 8, card.Height - 8);
                using (Pen penBorder = new Pen(Color.FromArgb(226, 232, 240), 1f))
                    e.Graphics.DrawRectangle(penBorder, 0, 0, card.Width - 9, card.Height - 9);
                using (var br = new LinearGradientBrush(new Rectangle(0, 0, card.Width - 8, 5), Theme.Gold, Theme.GoldSoft, LinearGradientMode.Horizontal))
                    e.Graphics.FillRectangle(br, 0, 0, card.Width - 8, 5);
            };
            pnlPhai.Controls.Add(card);

            Label lblChao = new Label
            {
                Text = "Chào mừng trở lại",
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = Theme.NavyDeep,
                AutoSize = true,
                Location = new Point(38, 34)
            };
            card.Controls.Add(lblChao);

            // Nhãn hướng dẫn ngắn dưới tiêu đề đăng nhập.
            Label lblHuongDan = new Label
            {
                Text = "Nhập thông tin tài khoản để truy cập hệ thống",
                Font = new Font("Segoe UI", 10),
                ForeColor = chuPhu,
                AutoSize = true,
                Location = new Point(40, 80)
            };
            card.Controls.Add(lblHuongDan);

            Label lblTaiKhoan = new Label
            {
                Text = "Tên đăng nhập",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = xanhTham,
                Location = new Point(40, 130),
                AutoSize = true
            };
            card.Controls.Add(lblTaiKhoan);

            Panel pnlTaiKhoan = TaoKhungNhap(40, 158, 350, 42);
            pnlTaiKhoan.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.Add(pnlTaiKhoan);

            txtTaiKhoan = new TextBox
            {
                Font = new Font("Segoe UI", 11.5f),
                ForeColor = xanhTham,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Location = new Point(12, 10),
                Size = new Size(326, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            txtTaiKhoan.Enter += (s, e) => pnlTaiKhoan.BackColor = Color.FromArgb(252, 250, 245);
            txtTaiKhoan.Leave += (s, e) => pnlTaiKhoan.BackColor = Color.White;
            pnlTaiKhoan.Controls.Add(txtTaiKhoan);

            Label lblMatKhau = new Label
            {
                Text = "Mật khẩu",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = xanhTham,
                Location = new Point(40, 218),
                AutoSize = true
            };
            card.Controls.Add(lblMatKhau);

            Panel pnlMatKhau = TaoKhungNhap(40, 246, 350, 42);
            pnlMatKhau.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            card.Controls.Add(pnlMatKhau);

            txtMatKhau = new TextBox
            {
                Font = new Font("Segoe UI", 11.5f),
                ForeColor = xanhTham,
                BackColor = Color.White,
                BorderStyle = BorderStyle.None,
                Location = new Point(12, 10),
                Size = new Size(268, 24),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                UseSystemPasswordChar = true
            };
            txtMatKhau.Enter += (s, e) => pnlMatKhau.BackColor = Color.FromArgb(252, 250, 245);
            txtMatKhau.Leave += (s, e) => pnlMatKhau.BackColor = Color.White;
            pnlMatKhau.Controls.Add(txtMatKhau);

            btnHienMatKhau = new Button
            {
                Text = "Hiện",
                Font = new Font("Segoe UI", 9, FontStyle.Bold),
                ForeColor = xanhVua,
                BackColor = Color.FromArgb(241, 245, 250),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(56, 28),
                Location = new Point(286, 7),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnHienMatKhau.FlatAppearance.BorderSize = 0;
            btnHienMatKhau.Click += (s, e) =>
            {
                txtMatKhau.UseSystemPasswordChar = !txtMatKhau.UseSystemPasswordChar;
                btnHienMatKhau.Text = txtMatKhau.UseSystemPasswordChar ? "Hiện" : "Ẩn";
            };
            pnlMatKhau.Controls.Add(btnHienMatKhau);

            btnDangNhap = new Button
            {
                Text = "ĐĂNG NHẬP HỆ THỐNG",
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = xanhTham,
                FlatStyle = FlatStyle.Flat,
                Size = new Size(350, 48),
                Location = new Point(40, 322),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                Cursor = Cursors.Hand
            };
            btnDangNhap.FlatAppearance.BorderSize = 0;
            btnDangNhap.MouseEnter += (s, e) =>
            {
                btnDangNhap.BackColor = xanhVua;
                btnDangNhap.ForeColor = vangDongSang;
            };
            btnDangNhap.MouseLeave += (s, e) =>
            {
                btnDangNhap.BackColor = xanhTham;
                btnDangNhap.ForeColor = Color.White;
            };
            btnDangNhap.Click += BtnDangNhap_Click;
            card.Controls.Add(btnDangNhap);

            // Tạo tài khoản khách hàng (không cần duyệt). 
            LinkLabel lnkDangKy = new LinkLabel
            {
                Text = "Chưa có tài khoản? Tạo tài khoản khách hàng",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                LinkColor = Theme.Info, ActiveLinkColor = Theme.Gold,
                AutoSize = true, Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            lnkDangKy.LinkClicked += (s, e) => HienThiDangKyKhachHang();
            card.Controls.Add(lnkDangKy);

            Label lblFooter = new Label
            {
                Text = "© 2026  •  Hệ thống Quản lý Hiện vật Bảo tàng",
                Font = new Font("Segoe UI", 9),
                ForeColor = chuPhu,
                AutoSize = true
            };
            card.Controls.Add(lblFooter);

            card.Resize += (s, e) =>
            {
                lnkDangKy.Location = new Point(Math.Max(16, (card.ClientSize.Width - lnkDangKy.Width) / 2), 384);
                lblFooter.Location = new Point(
                    Math.Max(16, (card.ClientSize.Width - lblFooter.Width) / 2),
                    412);
                card.Invalidate();
            };

            AcceptButton = btnDangNhap;
            CapNhatBoCucCard();
            Theme.ApplyControlTree(this);
        }

        private void CapNhatBoCucCard()
        {
            if (pnlPhai == null || card == null) return;

            int marginX = 24;
            int maxCardWidth = 430;
            int minCardWidth = 300;

            int desiredWidth = Math.Max(minCardWidth, pnlPhai.ClientSize.Width - marginX * 2);
            card.Width = Math.Min(maxCardWidth, desiredWidth);

            int x = Math.Max(12, (pnlPhai.ClientSize.Width - card.Width) / 2);
            int y = Math.Max(12, (pnlPhai.ClientSize.Height - card.Height) / 2);
            card.Location = new Point(x, y);
        }

        private Panel TaoKhungNhap(int x, int y, int width, int height)
        {
            Panel pnl = new Panel
            {
                Location = new Point(x, y),
                Size = new Size(width, height),
                BackColor = Color.White
            };
            pnl.Paint += (s, e) =>
            {
                using (Pen pen = new Pen(vienNhat, 1f))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
                }
            };
            pnl.Resize += (s, e) => pnl.Invalidate();
            return pnl;
        }

        private void BtnDangNhap_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTaiKhoan.Text) ||
                string.IsNullOrWhiteSpace(txtMatKhau.Text))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                NguoiDung nguoiDung = KiemTraDangNhap(
                    txtTaiKhoan.Text.Trim(),
                    txtMatKhau.Text);

                if (nguoiDung == null)
                {
                    MessageBox.Show(
                        "Tên đăng nhập hoặc mật khẩu không chính xác!",
                        "Đăng nhập thất bại",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    txtMatKhau.Clear();
                    txtMatKhau.Focus();
                    return;
                }

                PhienDangNhap.NguoiDungHienTai = nguoiDung;
                HeThongService.DangNhap(
                    nguoiDung.MaNhanVien,
                    nguoiDung.TenDangNhap,
                    nguoiDung.VaiTro,
                    nguoiDung.HoTen);

                FrmMain frm = new FrmMain(nguoiDung.HoTen, nguoiDung.VaiTro);
                frm.Show();
                Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối hoặc truy vấn dữ liệu!\n" + ex.Message,
                    "Lỗi hệ thống",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private NguoiDung KiemTraDangNhap(string tenDangNhap, string matKhau)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();

                string sql = @"
                    SELECT TOP 1
                        tk.MaTaiKhoan,
                        tk.TenDangNhap,
                        tk.VaiTro,
                        tk.MaNhanVien,
                        ISNULL(nv.HoTen, ISNULL(kh.HoTen, tk.TenDangNhap)) AS HoTen
                    FROM TaiKhoan AS tk
                    LEFT JOIN NhanVien AS nv
                        ON tk.MaNhanVien = nv.MaNhanVien
                    LEFT JOIN KhachHang AS kh
                        ON kh.MaTaiKhoan = tk.MaTaiKhoan
                    WHERE tk.TenDangNhap = @TenDangNhap
                        AND (tk.MatKhau = @MatKhau OR tk.MatKhau = @MatKhauHash)
                        AND tk.TrangThai = N'Hoạt động'";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@TenDangNhap", tenDangNhap);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                    cmd.Parameters.AddWithValue("@MatKhauHash", HeThongService.HashMatKhau(matKhau));

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new NguoiDung
                            {
                                MaTaiKhoan = Convert.ToInt32(reader["MaTaiKhoan"]),
                                TenDangNhap = reader["TenDangNhap"].ToString(),
                                VaiTro = reader["VaiTro"].ToString(),
                                MaNhanVien = reader["MaNhanVien"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["MaNhanVien"]),
                                HoTen = reader["HoTen"].ToString()
                            };
                        }
                    }
                }
            }

            return null;
        }

        // ================= TẠO TÀI KHOẢN KHÁCH HÀNG (KHÔNG CẦN DUYỆT) =================
        // Đăng ký khách hàng tự tạo; sau khi lưu, TrangThai = N'Hoạt động' ngay => đăng nhập được, không chờ duyệt.
        private void HienThiDangKyKhachHang()
        {
            using (var dlg = new Form())
            {
                dlg.Text = "Tạo tài khoản khách hàng";
                dlg.Size = new Size(460, 560);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.Sizable; dlg.MaximizeBox = false; dlg.MinimizeBox = false;
                dlg.BackColor = nenSang; dlg.Font = new Font("Segoe UI", 9.5F);
                dlg.AutoScaleMode = AutoScaleMode.Dpi; dlg.AutoScaleDimensions = new SizeF(96F, 96F);
                dlg.AutoScroll = true; dlg.MinimumSize = new Size(380, 420);

                Panel card2 = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };
                card2.Paint += (s, e) => { using (Pen p = new Pen(vienNhat)) e.Graphics.DrawRectangle(p, 0, 0, card2.Width - 1, card2.Height - 1); };
                dlg.Controls.Add(card2);

                card2.Controls.Add(new Label { Text = "TẠO TÀI KHOẢN KHÁCH HÀNG", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = xanhTham, Location = new Point(20, 14), AutoSize = true });
                card2.Controls.Add(new Label { Text = "Khách hàng tự tạo — KHÔNG CẦN DUYỆT, kích hoạt ngay.", Font = new Font("Segoe UI", 9F), ForeColor = Theme.Muted, Location = new Point(22, 42), AutoSize = true });

                var tl = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Location = new Point(20, 70), Width = 400, AutoSize = true, Margin = new Padding(0) };
                card2.Controls.Add(tl);

                TextBox txtUser = ThemO(tl, "Tên đăng nhập *");
                TextBox txtPass = ThemO(tl, "Mật khẩu *", true);
                TextBox txtPass2 = ThemO(tl, "Nhập lại mật khẩu *", true);
                TextBox txtHoTen = ThemO(tl, "Họ tên *");
                TextBox txtSdt = ThemO(tl, "Số điện thoại");
                TextBox txtEmail = ThemO(tl, "Email");
                TextBox txtCccd = ThemO(tl, "CCCD");
                TextBox txtDiaChi = ThemO(tl, "Địa chỉ");

                FlowLayoutPanel fp = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 56, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(10) };
                card2.Controls.Add(fp);
                Button btnHuy = new Button { Text = "Hủy", Size = new Size(96, 38), FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnHuy, Theme.Neutral, Theme.Text); btnHuy.Click += (s, e) => dlg.Close(); fp.Controls.Add(btnHuy);
                Button btnTao = new Button { Text = "Tạo tài khoản", Size = new Size(140, 38), FlatStyle = FlatStyle.Flat }; Theme.StyleButton(btnTao, xanhTham, Color.White); fp.Controls.Add(btnTao);

                btnTao.Click += (s, e) =>
                {
                    if (string.IsNullOrWhiteSpace(txtUser.Text) || string.IsNullOrWhiteSpace(txtPass.Text) || string.IsNullOrWhiteSpace(txtHoTen.Text))
                    { MessageBox.Show("Nhập tên đăng nhập, mật khẩu, họ tên.", "Thông báo"); return; }
                    if (txtPass.Text != txtPass2.Text) { MessageBox.Show("Mật khẩu nhập lại không khớp.", "Thông báo"); return; }
                    try
                    {
                        string user = txtUser.Text.Trim();
                        using (SqlConnection conn = Db.GetConnection())
                        {
                            conn.Open();
                            using (SqlTransaction tran = conn.BeginTransaction())
                            {
                                try
                                {
                                    using (SqlCommand chk = new SqlCommand("SELECT COUNT(*) FROM TaiKhoan WHERE TenDangNhap=@U", conn, tran)) { chk.Parameters.AddWithValue("@U", user); if (Convert.ToInt32(chk.ExecuteScalar()) > 0) { tran.Rollback(); MessageBox.Show("Tên đăng nhập đã tồn tại.", "Thông báo"); return; } }

                                    int maTk;
                                    using (SqlCommand ins = new SqlCommand(@"INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, MaNhanVien, TrangThai, NgayTao)
                                                                             VALUES (@U,@P,N'KhachHang',NULL,N'Hoạt động',GETDATE()); SELECT CAST(SCOPE_IDENTITY() AS INT);", conn, tran))
                                    {
                                        ins.Parameters.AddWithValue("@U", user);
                                        ins.Parameters.AddWithValue("@P", HeThongService.HashMatKhau(txtPass.Text));
                                        object id = ins.ExecuteScalar(); maTk = id == null || id == DBNull.Value ? 0 : Convert.ToInt32(id);
                                    }

                                    // Khách hàng không cần duyệt; có bản ghi KhachHang ngay.
                                    using (SqlCommand insK = new SqlCommand(@"INSERT INTO KhachHang (MaKhachHienThi, MaTaiKhoan, HoTen, SoDienThoai, Email, CCCD, DiaChi, NgayTao)
                                                                              VALUES (@MKH,@MaTK,@HT,@SDT,@Email,@CCCD,@DC,GETDATE())", conn, tran))
                                    {
                                        insK.Parameters.AddWithValue("@MKH", "KH" + maTk.ToString().PadLeft(6, '0'));
                                        insK.Parameters.AddWithValue("@MaTK", maTk);
                                        insK.Parameters.AddWithValue("@HT", txtHoTen.Text.Trim());
                                        insK.Parameters.AddWithValue("@SDT", string.IsNullOrWhiteSpace(txtSdt.Text) ? (object)DBNull.Value : txtSdt.Text.Trim());
                                        insK.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(txtEmail.Text) ? (object)DBNull.Value : txtEmail.Text.Trim());
                                        insK.Parameters.AddWithValue("@CCCD", string.IsNullOrWhiteSpace(txtCccd.Text) ? (object)DBNull.Value : txtCccd.Text.Trim());
                                        insK.Parameters.AddWithValue("@DC", string.IsNullOrWhiteSpace(txtDiaChi.Text) ? (object)DBNull.Value : txtDiaChi.Text.Trim());
                                        insK.ExecuteNonQuery();
                                    }

                                    tran.Commit();
                                }
                                catch { tran.Rollback(); throw; }
                            }
                        }
                        MessageBox.Show("Đã tạo tài khoản khách hàng. KHÔNG CẦN DUYỆT — bạn có thể đăng nhập ngay.", "Thành công");
                        txtTaiKhoan.Text = user; txtMatKhau.Clear(); txtMatKhau.Focus();
                        dlg.Close();
                    }
                    catch (Exception ex) { MessageBox.Show("Không tạo được tài khoản:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
                };

                dlg.ShowDialog(this);
            }
        }

        // Thêm một ô nhập + nhãn vào TableLayoutPanel.
        private TextBox ThemO(TableLayoutPanel tl, string label, bool password = false)
        {
            tl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tl.Controls.Add(new Label { Text = label, AutoSize = true, ForeColor = xanhTham, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Margin = new Padding(0, 8, 0, 2) });
            var tb = new TextBox { Width = 380, Margin = new Padding(0, 0, 0, 4), UseSystemPasswordChar = password };
            tl.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tl.Controls.Add(tb);
            return tb;
        }
    }
}