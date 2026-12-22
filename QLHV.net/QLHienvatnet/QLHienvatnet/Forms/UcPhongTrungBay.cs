using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcPhongTrungBay : UserControl
    {
        private TextBox txtTimKiem;
        private ComboBox cboLocTrangThai;
        private Button btnTim;
        private Button btnLamMoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvPhong;
        private DataGridView dgvHienVatTrongPhong;
        private Label lblTongSo;
        private Label lblTieuDeHienVatPhong;

        private bool _dangNapPhong;

        // Khu vực trưng bày: dùng chung bảng màu Theme như Kho hiện vật (UcKhoHienVat).
        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color borderSubtle = Theme.Border;
        private readonly Color textPrimary = Theme.Text;
        private readonly Color textMuted = Theme.Muted;
        private readonly Color danger = Theme.Danger;

        public UcPhongTrungBay()
        {
            KhoiTaoGiaoDien();
            TaiDanhSachPhong();
        }

        private void KhoiTaoGiaoDien()
        {
            Dock = DockStyle.Fill;
            BackColor = bgCanvas;
            Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);

            Panel pnlToolbar = new Panel
            {
                Dock = DockStyle.Top,
                Height = 106,
                BackColor = surface,
                Padding = new Padding(18, 12, 18, 12)
            };
            pnlToolbar.Paint += (s, e) =>
            {
                using (Pen p = new Pen(borderSubtle, 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
                using (SolidBrush b = new SolidBrush(gold))
                    e.Graphics.FillRectangle(b, 0, 0, pnlToolbar.Width, 3);
            };
            Controls.Add(pnlToolbar);

            pnlToolbar.Controls.Add(new Label
            {
                Text = "Tìm kiếm (Tên phòng / Vị trí / Mô tả)",
                Location = new Point(18, 12),
                Size = new Size(240, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            });

            txtTimKiem = new TextBox
            {
                Location = new Point(18, 32),
                Size = new Size(240, 28),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            txtTimKiem.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) TaiDanhSachPhong(); };
            pnlToolbar.Controls.Add(txtTimKiem);

            pnlToolbar.Controls.Add(new Label
            {
                Text = "Trạng thái phòng",
                Location = new Point(270, 12),
                Size = new Size(160, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            });

            cboLocTrangThai = new ComboBox
            {
                Location = new Point(270, 32),
                Size = new Size(165, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = textPrimary
            };
            cboLocTrangThai.Items.AddRange(new object[]
            {
                "Tất cả",
                "Đang mở cửa",
                "Đang bảo trì",
                "Tạm đóng cửa"
            });
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachPhong();
            pnlToolbar.Controls.Add(cboLocTrangThai);

            btnTim = TaoNut("Lọc", 445, 31, 70, navyMid, Color.White);
            btnTim.Click += (s, e) => TaiDanhSachPhong();
            pnlToolbar.Controls.Add(btnTim);

            btnLamMoi = TaoNut("Làm mới", 522, 31, 84, Color.FromArgb(236, 240, 246), textPrimary);
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboLocTrangThai.SelectedIndex = 0;
                TaiDanhSachPhong();
            };
            pnlToolbar.Controls.Add(btnLamMoi);

            btnThem = TaoNut("+ Thêm mới", 18, 68, 108, navyDeep, Color.White);
            btnThem.Click += BtnThem_Click;
            pnlToolbar.Controls.Add(btnThem);

            btnSua = TaoNut("Sửa", 134, 68, 76, Theme.Warning, Color.White);
            btnSua.Click += BtnSua_Click;
            pnlToolbar.Controls.Add(btnSua);

            btnXoa = TaoNut("Xóa", 218, 68, 76, danger, Color.White);
            btnXoa.Click += BtnXoa_Click;
            pnlToolbar.Controls.Add(btnXoa);

            lblTongSo = new Label
            {
                Text = "Tổng: 0 phòng trưng bày",
                Location = new Point(312, 72),
                Size = new Size(300, 22),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblTongSo);

            SplitContainer splitMain = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Horizontal,
                BackColor = bgCanvas,
                Padding = new Padding(0, 12, 0, 0),
                SplitterWidth = 10
            };
            splitMain.Panel1.Padding = new Padding(0);
            splitMain.Panel2.Padding = new Padding(0);
            Controls.Add(splitMain);
            splitMain.BringToFront();

            ShownOrLayoutInit(splitMain);

            dgvPhong = TaoDataGridView(34);
            dgvPhong.SelectionChanged += DgvPhong_SelectionChanged;
            dgvPhong.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, e); };
            splitMain.Panel1.Controls.Add(dgvPhong);

            Panel pnlChiTietPhong = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = surface,
                Padding = new Padding(0)
            };
            pnlChiTietPhong.Paint += (s, e) =>
            {
                using (Pen p = new Pen(borderSubtle, 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlChiTietPhong.Width - 1, pnlChiTietPhong.Height - 1);
            };
            splitMain.Panel2.Controls.Add(pnlChiTietPhong);

            Panel pnlSubHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 36,
                BackColor = Color.FromArgb(247, 249, 253),
                Padding = new Padding(14, 0, 14, 0)
            };
            pnlSubHeader.Paint += (s, e) =>
            {
                using (Pen p = new Pen(borderSubtle, 1f))
                    e.Graphics.DrawLine(p, 0, pnlSubHeader.Height - 1, pnlSubHeader.Width, pnlSubHeader.Height - 1);
                using (SolidBrush b = new SolidBrush(gold))
                    e.Graphics.FillRectangle(b, 0, 6, 4, pnlSubHeader.Height - 12);
            };
            pnlChiTietPhong.Controls.Add(pnlSubHeader);

            lblTieuDeHienVatPhong = new Label
            {
                Text = "Hiện vật đang trưng bày trong phòng: Chọn một phòng ở bảng trên",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 9.2F, FontStyle.Bold),
                ForeColor = textPrimary
            };
            pnlSubHeader.Controls.Add(lblTieuDeHienVatPhong);

            dgvHienVatTrongPhong = TaoDataGridView(64);
            dgvHienVatTrongPhong.BorderStyle = BorderStyle.None;
            pnlChiTietPhong.Controls.Add(dgvHienVatTrongPhong);
            dgvHienVatTrongPhong.BringToFront();
        }

        private void ShownOrLayoutInit(SplitContainer splitMain)
        {
            splitMain.Layout += (s, e) =>
            {
                if (splitMain.Height > 260)
                {
                    int target = (int)(splitMain.Height * 0.42);
                    int min1 = 115;
                    int min2 = 150;
                    if (splitMain.Height - min2 > min1)
                    {
                        splitMain.Panel1MinSize = min1;
                        splitMain.Panel2MinSize = min2;
                        splitMain.SplitterDistance = Math.Max(min1, Math.Min(target, splitMain.Height - min2));
                    }
                }
            };
        }

        private DataGridView TaoDataGridView(int rowHeight)
        {
            DataGridView dgv = new DataGridView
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

            dgv.ColumnHeadersDefaultCellStyle.BackColor = navyDeep;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            dgv.ColumnHeadersHeight = 36;

            dgv.DefaultCellStyle.BackColor = surface;
            dgv.DefaultCellStyle.ForeColor = textPrimary;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 239, 249);
            dgv.DefaultCellStyle.SelectionForeColor = navyDeep;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
            dgv.RowTemplate.Height = rowHeight;

            return dgv;
        }

        private Button TaoNut(string text, int x, int y, int width, Color backColor, Color foreColor)
        {
            Button btn = new Button
            {
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, 30),
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private Image ChuyenByteSangAnh(object rawData)
        {
            if (rawData == null || rawData == DBNull.Value) return null;
            if (rawData is byte[] bytes && bytes.Length > 0)
            {
                try
                {
                    using (MemoryStream ms = new MemoryStream(bytes))
                    using (Image imgTemp = Image.FromStream(ms))
                    {
                        return new Bitmap(imgTemp);
                    }
                }
                catch
                {
                    return null;
                }
            }
            return null;
        }

        public void TaiDanhSachPhong()
        {
            _dangNapPhong = true;
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT
                            ptb.MaPhong,
                            ptb.TenPhong,
                            ISNULL(ptb.ViTri, N'—') AS ViTri,
                            ISNULL(ptb.SucChua, 0) AS SucChua,
                            (
                                SELECT COUNT(1)
                                FROM HienVat hv
                                WHERE hv.MaPhong = ptb.MaPhong
                                  AND ISNULL(hv.TrangThaiXoa, 0) = 0
                            ) AS SoHienVat,
                            ISNULL(ptb.TrangThai, N'Đang mở cửa') AS TrangThai,
                            ISNULL(ptb.MoTa, N'—') AS MoTa
                        FROM PhongTrungBay AS ptb
                        WHERE ISNULL(ptb.TrangThaiXoa, 0) = 0";

                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                        sql += " AND (ptb.TenPhong LIKE @Kw OR ISNULL(ptb.ViTri, N'') LIKE @Kw OR ISNULL(ptb.MoTa, N'') LIKE @Kw)";

                    string tt = cboLocTrangThai.SelectedItem?.ToString();
                    if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả")
                        sql += " AND ptb.TrangThai = @TrangThai";

                    sql += " ORDER BY ptb.MaPhong DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                            cmd.Parameters.AddWithValue("@Kw", "%" + txtTimKiem.Text.Trim() + "%");

                        if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả")
                            cmd.Parameters.AddWithValue("@TrangThai", tt);

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);

                        dgvPhong.DataSource = dt;
                        DinhDangCotPhong();
                        lblTongSo.Text = $"Tổng: {dt.Rows.Count} phòng trưng bày";

                        if (dt.Rows.Count > 0 && dgvPhong.CurrentRow != null)
                        {
                            int? id = LayIdDangChon();
                            string ten = dgvPhong.CurrentRow.Cells["TenPhong"]?.Value?.ToString() ?? "";
                            TaiHienVatTheoPhong(id, ten);
                        }
                        else
                        {
                            TaiHienVatTheoPhong(null);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách phòng trưng bày:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _dangNapPhong = false;
            }
        }

        private void DgvPhong_SelectionChanged(object sender, EventArgs e)
        {
            if (_dangNapPhong) return;
            int? id = LayIdDangChon();
            string ten = dgvPhong.CurrentRow?.Cells["TenPhong"]?.Value?.ToString() ?? "";
            TaiHienVatTheoPhong(id, ten);
        }

        private void TaiHienVatTheoPhong(int? maPhong, string tenPhong = "")
        {
            if (dgvHienVatTrongPhong == null || lblTieuDeHienVatPhong == null) return;

            if (!maPhong.HasValue)
            {
                dgvHienVatTrongPhong.DataSource = null;
                lblTieuDeHienVatPhong.Text = "Hiện vật đang trưng bày trong phòng: Chọn một phòng ở bảng trên";
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    const string sql = @"
                        SELECT
                            hv.mahienvat,
                            hv.HinhAnh,
                            hv.TenHienVat,
                            ISNULL(lhv.TenLoai, N'—') AS LoaiHienVat,
                            ISNULL(hv.NienDai, N'—') AS NienDai,
                            ISNULL(hv.XuatXu, N'—') AS XuatXu,
                            ISNULL(hv.ChatLieu, N'—') AS ChatLieu,
                            ISNULL(hv.tinhtrang, N'Chưa cập nhật') AS tinhtrang,
                            ISNULL(hv.TrangThaiDuyet, N'ChoDuyet') AS TrangThaiDuyet
                        FROM HienVat AS hv
                        LEFT JOIN LoaiHienVat AS lhv ON hv.MaLoai = lhv.MaLoai
                        WHERE hv.MaPhong = @MaPhong
                          AND ISNULL(hv.TrangThaiXoa, 0) = 0
                        ORDER BY hv.mahienvat DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaPhong", maPhong.Value);
                        DataTable dtRaw = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dtRaw);

                        DataTable dtDisplay = new DataTable();
                        dtDisplay.Columns.Add("mahienvat", typeof(int));
                        dtDisplay.Columns.Add("AnhHienVat", typeof(Image));
                        dtDisplay.Columns.Add("TenHienVat", typeof(string));
                        dtDisplay.Columns.Add("LoaiHienVat", typeof(string));
                        dtDisplay.Columns.Add("NienDai", typeof(string));
                        dtDisplay.Columns.Add("XuatXu", typeof(string));
                        dtDisplay.Columns.Add("ChatLieu", typeof(string));
                        dtDisplay.Columns.Add("tinhtrang", typeof(string));
                        dtDisplay.Columns.Add("TrangThaiDuyet", typeof(string));

                        foreach (DataRow r in dtRaw.Rows)
                        {
                            dtDisplay.Rows.Add(
                                Convert.ToInt32(r["mahienvat"]),
                                ChuyenByteSangAnh(r["HinhAnh"]),
                                r["TenHienVat"]?.ToString() ?? "",
                                r["LoaiHienVat"]?.ToString() ?? "—",
                                r["NienDai"]?.ToString() ?? "—",
                                r["XuatXu"]?.ToString() ?? "—",
                                r["ChatLieu"]?.ToString() ?? "—",
                                r["tinhtrang"]?.ToString() ?? "Chưa cập nhật",
                                r["TrangThaiDuyet"]?.ToString() ?? "ChoDuyet"
                            );
                        }

                        dgvHienVatTrongPhong.DataSource = dtDisplay;
                        DinhDangCotHienVatTrongPhong();

                        lblTieuDeHienVatPhong.Text = string.IsNullOrWhiteSpace(tenPhong)
                            ? $"Hiện vật đang trưng bày trong phòng #{maPhong.Value}: {dtDisplay.Rows.Count} hiện vật"
                            : $"Hiện vật đang trưng bày tại \"{tenPhong}\": {dtDisplay.Rows.Count} hiện vật";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách hiện vật trong phòng:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCotPhong()
        {
            if (dgvPhong.Columns.Count == 0) return;

            SetCol(dgvPhong, "MaPhong", "Mã phòng", 75);
            SetCol(dgvPhong, "TenPhong", "Tên phòng trưng bày", 185);
            SetCol(dgvPhong, "ViTri", "Vị trí / Tầng", 130);
            SetCol(dgvPhong, "SucChua", "Sức chứa", 85);
            SetCol(dgvPhong, "SoHienVat", "Đang trưng bày", 105);
            SetCol(dgvPhong, "TrangThai", "Trạng thái", 115);
            SetCol(dgvPhong, "MoTa", "Mô tả", 210);

            if (dgvPhong.Columns.Contains("SucChua"))
                dgvPhong.Columns["SucChua"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            if (dgvPhong.Columns.Contains("SoHienVat"))
                dgvPhong.Columns["SoHienVat"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void DinhDangCotHienVatTrongPhong()
        {
            if (dgvHienVatTrongPhong.Columns.Count == 0) return;

            SetCol(dgvHienVatTrongPhong, "mahienvat", "Mã HV", 70);
            SetCol(dgvHienVatTrongPhong, "AnhHienVat", "Ảnh", 85);
            SetCol(dgvHienVatTrongPhong, "TenHienVat", "Tên hiện vật", 205);
            SetCol(dgvHienVatTrongPhong, "LoaiHienVat", "Loại hiện vật", 135);
            SetCol(dgvHienVatTrongPhong, "NienDai", "Niên đại", 110);
            SetCol(dgvHienVatTrongPhong, "XuatXu", "Xuất xứ", 120);
            SetCol(dgvHienVatTrongPhong, "ChatLieu", "Chất liệu", 115);
            SetCol(dgvHienVatTrongPhong, "tinhtrang", "Tình trạng", 120);
            SetCol(dgvHienVatTrongPhong, "TrangThaiDuyet", "Trạng thái duyệt", 115);

            if (dgvHienVatTrongPhong.Columns["AnhHienVat"] is DataGridViewImageColumn imgCol)
            {
                imgCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                imgCol.DefaultCellStyle.NullValue = null;
            }
        }

        private void SetCol(DataGridView dgv, string colName, string header, int fillWeight)
        {
            if (dgv.Columns.Contains(colName))
            {
                dgv.Columns[colName].HeaderText = header;
                dgv.Columns[colName].FillWeight = fillWeight;
            }
        }

        private int? LayIdDangChon()
        {
            if (dgvPhong.CurrentRow == null || dgvPhong.CurrentRow.Index < 0) return null;
            object val = dgvPhong.CurrentRow.Cells["MaPhong"]?.Value;
            if (val == null || val == DBNull.Value) return null;
            return int.TryParse(val.ToString(), out int id) ? (int?)id : null;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmPhongTrungBayChiTiet frm = new FrmPhongTrungBayChiTiet())
                {
                    if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                        TaiDanhSachPhong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được phiếu thêm phòng trưng bày:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một phòng trưng bày cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ten = dgvPhong.CurrentRow.Cells["TenPhong"]?.Value?.ToString() ?? "";
            string viTri = dgvPhong.CurrentRow.Cells["ViTri"]?.Value?.ToString() ?? "";
            int sucChua = int.TryParse(dgvPhong.CurrentRow.Cells["SucChua"]?.Value?.ToString(), out int sc) ? sc : 0;
            string trangThai = dgvPhong.CurrentRow.Cells["TrangThai"]?.Value?.ToString() ?? "Đang mở cửa";
            string moTa = dgvPhong.CurrentRow.Cells["MoTa"]?.Value?.ToString() ?? "";

            if (viTri == "—") viTri = "";
            if (moTa == "—") moTa = "";

            try
            {
                using (FrmPhongTrungBayChiTiet frm = new FrmPhongTrungBayChiTiet(id.Value, ten, viTri, sucChua, trangThai, moTa))
                {
                    if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                        TaiDanhSachPhong();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được phiếu sửa phòng trưng bày:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một phòng trưng bày cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ten = dgvPhong.CurrentRow.Cells["TenPhong"]?.Value?.ToString() ?? "";
            DialogResult confirm = MessageBox.Show(
                $"Lập phiếu đề nghị xóa phòng trưng bày \"{ten}\" (Mã: {id.Value}) gửi Admin / Cấp trên duyệt?",
                "Xác nhận đề nghị xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        HeThongService.GuiPhieuBaoCaoDuyet(
                            conn, tran, "XoaPhongTrungBay", "PhongTrungBay", "XOA",
                            $"Đề nghị duyệt xóa phòng trưng bày: {ten}",
                            $"Xóa phòng trưng bày #{id.Value} - {ten}",
                            id.Value, null);

                        tran.Commit();
                    }
                }

                MessageBox.Show("Đã gửi phiếu đề nghị xóa phòng trưng bày chờ duyệt!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachPhong();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi phiếu đề nghị xóa:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class FrmPhongTrungBayChiTiet : Form
    {
        private readonly int? _maPhong;
        private TextBox txtTenPhong;
        private TextBox txtViTri;
        private NumericUpDown numSucChua;
        private ComboBox cboTrangThai;
        private TextBox txtMoTa;
        private Button btnLuu;
        private Button btnHuy;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color gold = Theme.Gold;
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);
        private readonly Color textMuted = Color.FromArgb(110, 123, 142);

        public FrmPhongTrungBayChiTiet(
            int? maPhong = null,
            string tenPhong = "",
            string viTri = "",
            int sucChua = 50,
            string trangThai = "Đang mở cửa",
            string moTa = "")
        {
            _maPhong = maPhong;
            KhoiTaoForm();

            txtTenPhong.Text = tenPhong ?? "";
            txtViTri.Text = viTri ?? "";
            numSucChua.Value = Math.Max(0, Math.Min(numSucChua.Maximum, sucChua));
            if (cboTrangThai.Items.Contains(trangThai))
                cboTrangThai.SelectedItem = trangThai;
            else
                cboTrangThai.SelectedIndex = 0;
            txtMoTa.Text = moTa ?? "";
        }

        private void KhoiTaoForm()
        {
            bool laSua = _maPhong.HasValue;
            Text = laSua ? "Phiếu đề nghị sửa phòng trưng bày" : "Phiếu đề nghị thêm phòng trưng bày";
            Size = new Size(500, 410);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);

            Panel pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 54,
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
                Text = laSua ? "PHIẾU ĐỀ NGHỊ SỬA PHÒNG TRƯNG BÀY" : "PHIẾU ĐỀ NGHỊ THÊM PHÒNG TRƯNG BÀY",
                Location = new Point(20, 14),
                Size = new Size(440, 26),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White
            });

            Controls.Add(new Label
            {
                Text = "Tên phòng trưng bày (*)",
                Location = new Point(22, 70),
                Size = new Size(240, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });
            txtTenPhong = new TextBox
            {
                Location = new Point(22, 92),
                Size = new Size(440, 28),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            Controls.Add(txtTenPhong);

            Controls.Add(new Label
            {
                Text = "Vị trí / Tầng / Khu vực",
                Location = new Point(22, 128),
                Size = new Size(210, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });
            txtViTri = new TextBox
            {
                Location = new Point(22, 150),
                Size = new Size(210, 28),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            Controls.Add(txtViTri);

            Controls.Add(new Label
            {
                Text = "Sức chứa (hiện vật)",
                Location = new Point(244, 128),
                Size = new Size(100, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });
            numSucChua = new NumericUpDown
            {
                Location = new Point(244, 150),
                Size = new Size(96, 28),
                Minimum = 0,
                Maximum = 100000,
                Value = 50
            };
            Controls.Add(numSucChua);

            Controls.Add(new Label
            {
                Text = "Trạng thái",
                Location = new Point(350, 128),
                Size = new Size(112, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });
            cboTrangThai = new ComboBox
            {
                Location = new Point(350, 150),
                Size = new Size(112, 28),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboTrangThai.Items.AddRange(new object[]
            {
                "Đang mở cửa",
                "Đang bảo trì",
                "Tạm đóng cửa"
            });
            cboTrangThai.SelectedIndex = 0;
            Controls.Add(cboTrangThai);

            Controls.Add(new Label
            {
                Text = "Mô tả phòng trưng bày",
                Location = new Point(22, 188),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });
            txtMoTa = new TextBox
            {
                Location = new Point(22, 210),
                Size = new Size(440, 84),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            Controls.Add(txtMoTa);

            btnLuu = new Button
            {
                Text = "Gửi phiếu duyệt",
                Location = new Point(236, 314),
                Size = new Size(134, 34),
                BackColor = navyDeep,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnLuu.FlatAppearance.BorderSize = 0;
            btnLuu.Click += BtnLuu_Click;
            Controls.Add(btnLuu);

            btnHuy = new Button
            {
                Text = "Hủy",
                Location = new Point(378, 314),
                Size = new Size(84, 34),
                BackColor = Color.FromArgb(236, 240, 246),
                ForeColor = textPrimary,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            Controls.Add(btnHuy);

            AcceptButton = btnLuu;
            CancelButton = btnHuy;
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            string tenPhong = txtTenPhong.Text.Trim();
            string viTri = txtViTri.Text.Trim();
            int sucChua = (int)numSucChua.Value;
            string trangThai = cboTrangThai.SelectedItem?.ToString() ?? "Đang mở cửa";
            string moTa = txtMoTa.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenPhong))
            {
                MessageBox.Show("Vui lòng nhập tên phòng trưng bày!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenPhong.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        if (!_maPhong.HasValue)
                        {
                            int newId;
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO PhongTrungBay (TenPhong, ViTri, SucChua, TrangThai, MoTa, TrangThaiDuyet, TrangThaiXoa)
                                OUTPUT INSERTED.MaPhong
                                VALUES (@Ten, @ViTri, @SucChua, @TrangThai, @MoTa, N'ChoDuyet', 0)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ten", tenPhong);
                                cmd.Parameters.AddWithValue("@ViTri", string.IsNullOrWhiteSpace(viTri) ? (object)DBNull.Value : viTri);
                                cmd.Parameters.AddWithValue("@SucChua", sucChua);
                                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa);
                                newId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            HeThongService.GuiPhieuBaoCaoDuyet(
                                conn, tran, "ThemPhongTrungBay", "PhongTrungBay", "THEM",
                                $"Đề nghị duyệt thêm phòng trưng bày: {tenPhong}",
                                $"Thêm mới phòng trưng bày #{newId} - {tenPhong}",
                                newId, null);
                        }
                        else
                        {
                            var payload = new Dictionary<string, object>
                            {
                                ["TenPhong"] = tenPhong,
                                ["ViTri"] = viTri,
                                ["SucChua"] = sucChua,
                                ["TrangThai"] = trangThai,
                                ["MoTa"] = moTa
                            };

                            HeThongService.GuiPhieuBaoCaoDuyet(
                                conn, tran, "SuaPhongTrungBay", "PhongTrungBay", "SUA",
                                $"Đề nghị duyệt sửa phòng trưng bày: {tenPhong}",
                                $"Cập nhật phòng trưng bày #{_maPhong.Value} - {tenPhong}",
                                _maPhong.Value, payload);
                        }

                        tran.Commit();
                    }
                }

                MessageBox.Show("Đã lập phiếu và gửi Admin / Cấp trên xét duyệt!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu phiếu phòng trưng bày:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}