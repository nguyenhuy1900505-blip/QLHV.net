using QLHienvatnet.Data;
using QLHienvatnet.Helpers;
using QLHienvatnet.Models;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace QLHienvatnet.Forms
{
    public partial class UcKhoHienVat : UserControl
    {
        private TextBox txtTimKiem;
        private ComboBox cboLocTrangThai;
        private TextBox txtTenKho;
        private TextBox txtViTri;
        private NumericUpDown numSucChua;
        private ComboBox cboTrangThai;
        private TextBox txtMoTa;

        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnDongBo;

        private DataGridView dgvKho;
        private DataGridView dgvHienVatTrongKho;
        private Label lblTieuDeDanhSachHV;

        private int _maKhoDangChon = 0;

        public UcKhoHienVat()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            this.Load += UcKhoHienVat_Load;
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "UcKhoHienVat";
            this.Size = new Size(1050, 680);
            this.ResumeLayout(false);
        }

        private int? LayMaNhanVienHienTai(SqlConnection conn)
        {
            try
            {
                var current = PhienDangNhap.NguoiDungHienTai;
                if (current != null && current.MaNhanVien > 0)
                    return current.MaNhanVien;
            }
            catch
            {
            }

            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 MaNhanVien FROM NhanVien ORDER BY MaNhanVien ASC", conn))
            {
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                    return Convert.ToInt32(res);
            }

            return null;
        }

        private void GuiPhieuDuyetKho(
            SqlConnection conn,
            string loaiDon,
            string hanhDong,
            string tieuDe,
            string noiDung,
            int? maDoiTuong,
            string duLieuDeXuat)
        {
            int? maNvTao = LayMaNhanVienHienTai(conn);

            using (SqlCommand cmd = new SqlCommand("dbo.sp_LapPhieuBaoCaoDuyet", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoaiDon", loaiDon);
                cmd.Parameters.AddWithValue("@BangDuLieu", "KhoHienVat");
                cmd.Parameters.AddWithValue("@HanhDong", hanhDong);
                cmd.Parameters.AddWithValue("@TieuDe", tieuDe);
                cmd.Parameters.AddWithValue("@NoiDung", noiDung);
                cmd.Parameters.AddWithValue("@MaDoiTuong", maDoiTuong.HasValue ? (object)maDoiTuong.Value : DBNull.Value);
                cmd.Parameters.AddWithValue("@DuLieuDeXuat", string.IsNullOrWhiteSpace(duLieuDeXuat) ? (object)DBNull.Value : duLieuDeXuat);
                cmd.Parameters.AddWithValue("@MaNhanVienTao", maNvTao.HasValue ? (object)maNvTao.Value : DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private string TaoDuLieuDeXuatKho(int? maKho, string tenKho, string viTri, int sucChua, string trangThai, string moTa)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            if (maKho.HasValue) sb.Append($"\"MaKho\":{maKho.Value},");
            sb.Append($"\"TenKho\":\"{EscapeJson(tenKho)}\",");
            sb.Append($"\"ViTri\":\"{EscapeJson(viTri)}\",");
            sb.Append($"\"SucChua\":{sucChua},");
            sb.Append($"\"TrangThai\":\"{EscapeJson(trangThai)}\",");
            sb.Append($"\"MoTa\":\"{EscapeJson(moTa)}\"");
            sb.Append("}");
            return sb.ToString();
        }

        private string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\r", " ").Replace("\n", " ");
        }

        private void KhoiTaoGiaoDien()
        {
            this.Dock = DockStyle.Fill;
            this.BackColor = Color.FromArgb(243, 246, 251);
            this.Font = new Font("Segoe UI", 9.5F);

            Panel pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 58,
                BackColor = Color.White,
                Padding = new Padding(16, 12, 16, 12)
            };

            Label lblSearch = new Label
            {
                Text = "Tìm kiếm:",
                AutoSize = true,
                Location = new Point(16, 19),
                ForeColor = Color.FromArgb(55, 65, 81)
            };

            txtTimKiem = new TextBox
            {
                Width = 240,
                Location = new Point(82, 16)
            };
            txtTimKiem.TextChanged += (s, e) => TaiDanhSachKho();

            cboLocTrangThai = new ComboBox
            {
                Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(336, 16)
            };
            cboLocTrangThai.Items.AddRange(new object[] { "Tất cả trạng thái", "Hoạt động", "Bảo trì", "Ngừng hoạt động" });
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachKho();

            btnDongBo = new Button
            {
                Text = "Đồng bộ sức chứa",
                Width = 145,
                Height = 30,
                Location = new Point(520, 15),
                BackColor = Color.FromArgb(30, 58, 95),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDongBo.FlatAppearance.BorderSize = 0;
            btnDongBo.Click += BtnDongBo_Click;

            pnlTop.Controls.AddRange(new Control[] { lblSearch, txtTimKiem, cboLocTrangThai, btnDongBo });

            TableLayoutPanel bodyGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Padding = new Padding(12),
                BackColor = Color.FromArgb(243, 246, 251)
            };
            bodyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 340F));
            bodyGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            bodyGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            Panel pnlLeft = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(16),
                Margin = new Padding(0, 0, 12, 0),
                AutoScroll = true
            };

            int y = 16;
            pnlLeft.Controls.Add(TaoLabel("Tên kho (*):", 16, y));
            txtTenKho = new TextBox { Location = new Point(16, y + 22), Width = 292 };
            pnlLeft.Controls.Add(txtTenKho);

            y += 60;
            pnlLeft.Controls.Add(TaoLabel("Vị trí kho:", 16, y));
            txtViTri = new TextBox { Location = new Point(16, y + 22), Width = 292 };
            pnlLeft.Controls.Add(txtViTri);

            y += 60;
            pnlLeft.Controls.Add(TaoLabel("Sức chứa tối đa:", 16, y));
            numSucChua = new NumericUpDown
            {
                Location = new Point(16, y + 22),
                Width = 138,
                Minimum = 1,
                Maximum = 100000,
                Value = 100
            };
            pnlLeft.Controls.Add(numSucChua);

            pnlLeft.Controls.Add(TaoLabel("Trạng thái:", 170, y));
            cboTrangThai = new ComboBox
            {
                Location = new Point(170, y + 22),
                Width = 138,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Bảo trì", "Ngừng hoạt động" });
            cboTrangThai.SelectedIndex = 0;
            pnlLeft.Controls.Add(cboTrangThai);

            y += 60;
            pnlLeft.Controls.Add(TaoLabel("Mô tả:", 16, y));
            txtMoTa = new TextBox
            {
                Location = new Point(16, y + 22),
                Width = 292,
                Height = 84,
                Multiline = true
            };
            pnlLeft.Controls.Add(txtMoTa);

            y += 122;
            btnThem = TaoButton("Gửi duyệt thêm", Color.FromArgb(30, 126, 92), 16, y, 140);
            btnSua = TaoButton("Gửi duyệt sửa", Color.FromArgb(33, 82, 138), 168, y, 140);
            btnThem.Click += BtnThem_Click;
            btnSua.Click += BtnSua_Click;

            y += 42;
            btnXoa = TaoButton("Gửi duyệt xóa", Color.FromArgb(185, 50, 58), 16, y, 140);
            btnLamMoi = TaoButton("Làm mới", Color.FromArgb(108, 117, 125), 168, y, 140);
            btnXoa.Click += BtnXoa_Click;
            btnLamMoi.Click += (s, e) => LamMoiForm();

            pnlLeft.Controls.AddRange(new Control[] { btnThem, btnSua, btnXoa, btnLamMoi });

            TableLayoutPanel rightGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            rightGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 55F));
            rightGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 45F));

            Panel pnlKhoGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8),
                Margin = new Padding(0, 0, 0, 10)
            };
            dgvKho = TaoGrid();
            dgvKho.SelectionChanged += DgvKho_SelectionChanged;
            pnlKhoGrid.Controls.Add(dgvKho);

            Panel pnlHvGrid = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(8)
            };
            lblTieuDeDanhSachHV = new Label
            {
                Text = "Danh sách hiện vật đang lưu trong kho:",
                Dock = DockStyle.Top,
                Height = 28,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 58, 95),
                TextAlign = ContentAlignment.MiddleLeft
            };
            dgvHienVatTrongKho = TaoGrid();
            pnlHvGrid.Controls.Add(dgvHienVatTrongKho);
            pnlHvGrid.Controls.Add(lblTieuDeDanhSachHV);

            rightGrid.Controls.Add(pnlKhoGrid, 0, 0);
            rightGrid.Controls.Add(pnlHvGrid, 0, 1);

            bodyGrid.Controls.Add(pnlLeft, 0, 0);
            bodyGrid.Controls.Add(rightGrid, 1, 0);

            this.Controls.Add(bodyGrid);
            this.Controls.Add(pnlTop);
        }

        private Label TaoLabel(string text, int x, int y)
        {
            return new Label
            {
                Text = text,
                Location = new Point(x, y),
                AutoSize = true,
                ForeColor = Color.FromArgb(40, 50, 68),
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
        }

        private Button TaoButton(string text, Color backColor, int x, int y, int width)
        {
            Button btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(x, y),
                Width = width,
                Height = 34,
                Cursor = Cursors.Hand,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold)
            };
            Theme.StyleButton(btn, backColor, Color.White);
            return btn;
        }

        private DataGridView TaoGrid()
        {
            DataGridView dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false,
                EnableHeadersVisualStyles = false,
                RowTemplate = { Height = 32 }
            };
            Theme.StyleGrid(dgv);
            return dgv;
        }

        private void UcKhoHienVat_Load(object sender, EventArgs e)
        {
            TaiDanhSachKho();
        }

        private void TaiDanhSachKho()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    string sql = @"
                        SELECT
                            k.MaKho AS [Mã kho],
                            k.TenKho AS [Tên kho],
                            k.ViTri AS [Vị trí],
                            k.SucChua AS [Sức chứa],
                            COUNT(hv.MaHienVat) AS [Đang lưu],
                            (ISNULL(k.SucChua, 0) - COUNT(hv.MaHienVat)) AS [Còn trống],
                            k.TrangThai AS [Trạng thái],
                            k.TrangThaiDuyet AS [Duyệt],
                            k.MoTa AS [Mô tả]
                        FROM KhoHienVat k
                        LEFT JOIN HienVat hv
                            ON k.MaKho = hv.MaKho
                           AND ISNULL(hv.TrangThaiXoa, 0) = 0
                           AND hv.TrangThaiViTri = N'Trong kho'
                        WHERE ISNULL(k.TrangThaiXoa, 0) = 0
                          AND (@TuKhoa = N'' OR k.TenKho LIKE N'%' + @TuKhoa + N'%' OR k.ViTri LIKE N'%' + @TuKhoa + N'%')
                          AND (@TrangThai = N'Tất cả trạng thái' OR k.TrangThai = @TrangThai)
                        GROUP BY k.MaKho, k.TenKho, k.ViTri, k.SucChua, k.TrangThai, k.TrangThaiDuyet, k.MoTa
                        ORDER BY k.MaKho DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@TuKhoa", txtTimKiem.Text.Trim());
                        cmd.Parameters.AddWithValue("@TrangThai", cboLocTrangThai.SelectedItem?.ToString() ?? "Tất cả trạng thái");

                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvKho.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách kho: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TaiHienVatTheoKho(int maKho)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    string sql = @"
                        SELECT
                            hv.MaHienVatHienThi AS [Mã HV],
                            hv.TenHienVat AS [Tên hiện vật],
                            lh.TenLoai AS [Loại],
                            hv.ChatLieu AS [Chất liệu],
                            hv.TinhTrang AS [Tình trạng],
                            hv.TrangThaiDuyet AS [Trạng thái duyệt],
                            hv.NgayTiepNhan AS [Ngày tiếp nhận]
                        FROM HienVat hv
                        LEFT JOIN LoaiHienVat lh ON hv.MaLoai = lh.MaLoai
                        WHERE hv.MaKho = @MaKho
                          AND ISNULL(hv.TrangThaiXoa, 0) = 0
                          AND hv.TrangThaiViTri = N'Trong kho'
                        ORDER BY hv.MaHienVat DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaKho", maKho);
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dgvHienVatTrongKho.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải hiện vật trong kho: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvKho_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKho.CurrentRow == null || dgvKho.CurrentRow.Cells["Mã kho"].Value == null)
                return;

            DataGridViewRow row = dgvKho.CurrentRow;
            _maKhoDangChon = Convert.ToInt32(row.Cells["Mã kho"].Value);
            txtTenKho.Text = row.Cells["Tên kho"].Value?.ToString() ?? "";
            txtViTri.Text = row.Cells["Vị trí"].Value?.ToString() ?? "";

            int sucChua = 100;
            int.TryParse(row.Cells["Sức chứa"].Value?.ToString(), out sucChua);
            numSucChua.Value = Math.Max(numSucChua.Minimum, Math.Min(numSucChua.Maximum, sucChua));

            string trangThai = row.Cells["Trạng thái"].Value?.ToString() ?? "Hoạt động";
            if (cboTrangThai.Items.Contains(trangThai))
                cboTrangThai.SelectedItem = trangThai;

            txtMoTa.Text = row.Cells["Mô tả"].Value?.ToString() ?? "";

            lblTieuDeDanhSachHV.Text = $"Danh sách hiện vật đang lưu tại: {txtTenKho.Text}";
            TaiHienVatTheoKho(_maKhoDangChon);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTenKho.Text))
            {
                MessageBox.Show("Vui lòng nhập tên kho hiện vật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenKho.Focus();
                return;
            }

            try
            {
                string tenKho = txtTenKho.Text.Trim();
                string viTri = txtViTri.Text.Trim();
                int sucChua = (int)numSucChua.Value;
                string trangThai = (cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động");
                string moTa = txtMoTa.Text.Trim();

                string jsonDeXuat = TaoDuLieuDeXuatKho(null, tenKho, viTri, sucChua, trangThai, moTa);
                string tieuDe = $"Đề nghị thêm kho hiện vật: {tenKho}";
                string noiDung = $"Đề xuất tạo kho \"{tenKho}\", vị trí \"{viTri}\", sức chứa {sucChua}, trạng thái \"{trangThai}\".";

                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    GuiPhieuDuyetKho(conn, "ThemKhoHienVat", "THEM", tieuDe, noiDung, null, jsonDeXuat);
                }

                MessageBox.Show("Đã tạo phiếu đề nghị thêm kho và gửi cho cấp trên duyệt!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamMoiForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi phiếu duyệt thêm kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (_maKhoDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn kho cần cập nhật.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenKho.Text))
            {
                MessageBox.Show("Tên kho không được để trống.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string tenKho = txtTenKho.Text.Trim();
                string viTri = txtViTri.Text.Trim();
                int sucChua = (int)numSucChua.Value;
                string trangThai = (cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động");
                string moTa = txtMoTa.Text.Trim();

                string jsonDeXuat = TaoDuLieuDeXuatKho(_maKhoDangChon, tenKho, viTri, sucChua, trangThai, moTa);
                string tieuDe = $"Đề nghị cập nhật kho #{_maKhoDangChon}: {tenKho}";
                string noiDung = $"Đề xuất cập nhật kho ID {_maKhoDangChon} -> Tên: \"{tenKho}\", Vị trí: \"{viTri}\", Sức chứa: {sucChua}, Trạng thái: \"{trangThai}\".";

                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    GuiPhieuDuyetKho(conn, "SuaKhoHienVat", "SUA", tieuDe, noiDung, _maKhoDangChon, jsonDeXuat);
                }

                MessageBox.Show("Đã tạo phiếu đề nghị cập nhật kho và gửi cho cấp trên duyệt!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi phiếu duyệt cập nhật kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (_maKhoDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn kho cần xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Gửi phiếu đề nghị xóa kho hiện vật này cho cấp trên duyệt?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    string sqlCheck = "SELECT COUNT(*) FROM HienVat WHERE MaKho = @MaKho AND ISNULL(TrangThaiXoa, 0) = 0 AND TrangThaiViTri = N'Trong kho'";
                    using (SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@MaKho", _maKhoDangChon);
                        int dangLuu = Convert.ToInt32(cmdCheck.ExecuteScalar());
                        if (dangLuu > 0)
                        {
                            MessageBox.Show($"Kho đang có {dangLuu} hiện vật lưu trữ, hãy chuyển hết hiện vật trước khi gửi duyệt xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string tenKho = txtTenKho.Text.Trim();
                    string jsonDeXuat = TaoDuLieuDeXuatKho(_maKhoDangChon, tenKho, txtViTri.Text.Trim(), (int)numSucChua.Value, (cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động"), txtMoTa.Text.Trim());
                    string tieuDe = $"Đề nghị xóa kho #{_maKhoDangChon}: {tenKho}";
                    string noiDung = $"Đề xuất xóa kho hiện vật ID {_maKhoDangChon} ({tenKho}).";

                    GuiPhieuDuyetKho(conn, "XoaKhoHienVat", "XOA", tieuDe, noiDung, _maKhoDangChon, jsonDeXuat);
                }

                MessageBox.Show("Đã tạo phiếu đề nghị xóa kho và gửi cho cấp trên duyệt!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi gửi phiếu duyệt xóa kho: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDongBo_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        UPDATE k
                        SET k.SoLuongHienTai = (
                            SELECT COUNT(*)
                            FROM HienVat hv
                            WHERE hv.MaKho = k.MaKho
                              AND ISNULL(hv.TrangThaiXoa, 0) = 0
                              AND hv.TrangThaiViTri = N'Trong kho'
                        )
                        FROM KhoHienVat k
                        WHERE ISNULL(k.TrangThaiXoa, 0) = 0";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                TaiDanhSachKho();
                MessageBox.Show("Đã đồng bộ số lượng hiện vật thực tế cho tất cả các kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đồng bộ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LamMoiForm()
        {
            _maKhoDangChon = 0;
            txtTenKho.Clear();
            txtViTri.Clear();
            numSucChua.Value = 100;
            cboTrangThai.SelectedIndex = 0;
            txtMoTa.Clear();
            dgvHienVatTrongKho.DataSource = null;
            lblTieuDeDanhSachHV.Text = "Danh sách hiện vật đang lưu trong kho:";
        }
    }
}