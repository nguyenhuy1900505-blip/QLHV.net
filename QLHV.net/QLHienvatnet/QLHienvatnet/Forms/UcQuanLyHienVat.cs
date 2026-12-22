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
    public class UcQuanLyHienVat : UserControl
    {
        private TextBox txtTimKiem;
        private ComboBox cboLocLoai;
        private ComboBox cboLocTrangThai;
        private Button btnTim;
        private Button btnThem;   // CHỈ Thêm mới hiện bên ngoài
        private Button btnXem;    // Xem chi tiết; Sửa/Xóa nằm bên trong
        private Button btnLamMoi;
        // Đã bỏ nút Thêm/Sửa ảnh & Xóa ảnh; chỉ giữ Xem. Ảnh hiển thị ở cuối bảng.
        private DataGridView dgvHienVat;
        private Label lblTongSo;

        private readonly List<Image> _gridBitmaps = new List<Image>();
        private Image _anhMacDinh;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color borderSubtle = Theme.Border;
        private readonly Color textPrimary = Theme.Text;
        private readonly Color textMuted = Theme.Muted;
        private readonly Color danger = Theme.Danger;

        public UcQuanLyHienVat()
        {
            KhoiTaoGiaoDien();
            TaiBoLocLoai();
            TaiDanhSachHienVat();

            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible)
                {
                    TaiDanhSachHienVat();
                }
            };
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
                {
                    e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
                }
                using (SolidBrush b = new SolidBrush(gold))
                {
                    e.Graphics.FillRectangle(b, 0, 0, pnlToolbar.Width, 3);
                }
            };
            Controls.Add(pnlToolbar);

            Label lblSearch = new Label
            {
                Text = "Tìm kiếm (Mã HV / Tên / Xuất xứ)",
                Location = new Point(18, 12),
                Size = new Size(215, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblSearch);

            txtTimKiem = new TextBox
            {
                Location = new Point(18, 32),
                Size = new Size(220, 28),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            txtTimKiem.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) TaiDanhSachHienVat(); };
            pnlToolbar.Controls.Add(txtTimKiem);

            Label lblLoai = new Label
            {
                Text = "Loại hiện vật",
                Location = new Point(248, 12),
                Size = new Size(150, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblLoai);

            cboLocLoai = new ComboBox
            {
                Location = new Point(248, 32),
                Size = new Size(165, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = textPrimary
            };
            cboLocLoai.SelectedIndexChanged += (s, e) => TaiDanhSachHienVat();
            pnlToolbar.Controls.Add(cboLocLoai);

            Label lblTT = new Label
            {
                Text = "Tình trạng",
                Location = new Point(423, 12),
                Size = new Size(140, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblTT);

            cboLocTrangThai = new ComboBox
            {
                Location = new Point(423, 32),
                Size = new Size(150, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = textPrimary
            };
            cboLocTrangThai.Items.AddRange(new object[]
            {
                "Tất cả",
                "Đang lưu kho",
                "Đang trưng bày",
                "Đang bảo quản",
                "Chờ duyệt"
            });
            cboLocTrangThai.SelectedIndex = 0;
            cboLocTrangThai.SelectedIndexChanged += (s, e) => TaiDanhSachHienVat();
            pnlToolbar.Controls.Add(cboLocTrangThai);

            btnTim = TaoNut("Lọc", 583, 31, 68, navyMid, Color.White);
            btnTim.Click += (s, e) => TaiDanhSachHienVat();
            pnlToolbar.Controls.Add(btnTim);

            btnLamMoi = TaoNut("Làm mới", 657, 31, 82, Color.FromArgb(236, 240, 246), textPrimary);
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboLocLoai.SelectedIndex = 0;
                cboLocTrangThai.SelectedIndex = 0;
                TaiDanhSachHienVat();
            };
            pnlToolbar.Controls.Add(btnLamMoi);

            // CHỈ hiển thị THÊM MỚI bên ngoài; SỬA & XÓA chuyển vào trong phần XEM chi tiết.
            btnThem = TaoNut("+ Thêm mới", 18, 68, 102, navyDeep, Color.White);
            btnThem.Click += BtnThem_Click;
            pnlToolbar.Controls.Add(btnThem);

            // XEM chi tiết; SỬA/XÓA nằm bên trong. (đã bỏ Thêm/Sửa ảnh & Xóa ảnh; ảnh ở cuối bảng)
            btnXem = TaoNut("Xem", 126, 68, 74, Color.FromArgb(30, 126, 92), Color.White);
            btnXem.Click += BtnXem_Click;
            pnlToolbar.Controls.Add(btnXem);

            lblTongSo = new Label
            {
                Text = "Tổng: 0 hiện vật",
                Location = new Point(582, 72),
                Size = new Size(190, 22),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = textMuted
            };
            pnlToolbar.Controls.Add(lblTongSo);

            Panel pnlGridWrap = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(0, 14, 0, 0),
                BackColor = bgCanvas
            };
            pnlGridWrap.Paint += (s, e) => Theme.DrawCardBorder(pnlGridWrap, e.Graphics);
            Controls.Add(pnlGridWrap);
            pnlGridWrap.BringToFront();

            dgvHienVat = new DataGridView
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

            dgvHienVat.ColumnHeadersDefaultCellStyle.BackColor = navyDeep;
            dgvHienVat.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvHienVat.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            dgvHienVat.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dgvHienVat.ColumnHeadersHeight = 38;

            dgvHienVat.DefaultCellStyle.BackColor = surface;
            dgvHienVat.DefaultCellStyle.ForeColor = textPrimary;
            dgvHienVat.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 239, 249);
            dgvHienVat.DefaultCellStyle.SelectionForeColor = navyDeep;
            dgvHienVat.DefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Regular);
            dgvHienVat.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
            dgvHienVat.RowTemplate.Height = 64;
            Theme.StyleGrid(dgvHienVat); // áp style grid hiện đại; ảnh & mã giữ nguyên

            dgvHienVat.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnXem_Click(s, e); };
            pnlGridWrap.Controls.Add(dgvHienVat);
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
            Theme.StyleButton(btn, backColor, foreColor);
            return btn;
        }

        private void TaiBoLocLoai()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(
                        "SELECT MaLoai, TenLoai FROM LoaiHienVat WHERE ISNULL(TrangThaiXoa, 0) = 0 ORDER BY TenLoai", conn))
                    {
                        da.Fill(dt);
                    }

                    DataRow allRow = dt.NewRow();
                    allRow["TenLoai"] = "Tất cả loại";
                    allRow["MaLoai"] = DBNull.Value;
                    dt.Rows.InsertAt(allRow, 0);

                    cboLocLoai.DisplayMember = "TenLoai";
                    cboLocLoai.ValueMember = "MaLoai";
                    cboLocLoai.DataSource = dt;
                    cboLocLoai.SelectedIndex = 0;
                }
            }
            catch
            {
            }
        }

        private void GiaiPhongAnhLuoi()
        {
            foreach (Image img in _gridBitmaps)
            {
                if (img != null) img.Dispose();
            }
            _gridBitmaps.Clear();

            if (_anhMacDinh != null)
            {
                _anhMacDinh.Dispose();
                _anhMacDinh = null;
            }
        }

        public void TaiDanhSachHienVat()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();

                    // HIỂN THỊ ĐẦY ĐỦ mọi cột đã lưu (khớp đơn Thêm mới), + LoaiHienVat + ViTriLuuTru; ảnh ở cuối.
                    string sql = @"
                        SELECT
                            hv.*,
                            ISNULL(lhv.TenLoai, N'—') AS LoaiHienVat,
                            ISNULL(khv.MaKho, hv.MaKho) AS MaKhoHienThi,
                            ISNULL(ptb.MaPhong, hv.MaPhong) AS MaPhongHienThi,
                            ISNULL(khv.TenKho, N'—') AS TenKho,
                            ISNULL(ptb.TenPhong, N'—') AS TenPhong,
                            ISNULL(ptb.TenPhong, ISNULL(khv.TenKho, N'—')) AS ViTriLuuTru
                        FROM HienVat AS hv
                        LEFT JOIN LoaiHienVat AS lhv ON hv.MaLoai = lhv.MaLoai
                        LEFT JOIN PhongTrungBay AS ptb ON hv.MaPhong = ptb.MaPhong
                        LEFT JOIN KhoHienVat AS khv ON hv.MaKho = khv.MaKho
                        WHERE ISNULL(hv.TrangThaiXoa, 0) = 0";

                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                    {
                        sql += " AND (CAST(hv.mahienvat AS NVARCHAR(50)) LIKE @Kw OR hv.TenHienVat LIKE @Kw OR hv.XuatXu LIKE @Kw)";
                    }

                    if (cboLocLoai.SelectedValue != null && cboLocLoai.SelectedValue != DBNull.Value)
                    {
                        sql += " AND hv.MaLoai = @MaLoai";
                    }

                    string tt = cboLocTrangThai.SelectedItem?.ToString();
                    if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả")
                    {
                        sql += " AND hv.tinhtrang = @tinhtrang";
                    }

                    sql += " ORDER BY hv.mahienvat DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                        {
                            cmd.Parameters.AddWithValue("@Kw", "%" + txtTimKiem.Text.Trim() + "%");
                        }

                        if (cboLocLoai.SelectedValue != null && cboLocLoai.SelectedValue != DBNull.Value)
                        {
                            cmd.Parameters.AddWithValue("@MaLoai", cboLocLoai.SelectedValue);
                        }

                        if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả")
                        {
                            cmd.Parameters.AddWithValue("@tinhtrang", tt);
                        }

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        GiaiPhongAnhLuoi();
                        dgvHienVat.DataSource = dt;
                        NapCotHinhAnh();
                        DinhDangCotBang();
                        lblTongSo.Text = $"Tổng: {dt.Rows.Count} hiện vật";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách hiện vật:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void NapCotHinhAnh()
        {
            if (!dgvHienVat.Columns.Contains("HinhAnh")) return;
            dgvHienVat.Columns["HinhAnh"].Visible = false;

            if (!dgvHienVat.Columns.Contains("AnhHienVat"))
            {
                DataGridViewImageColumn imgCol = new DataGridViewImageColumn
                {
                    Name = "AnhHienVat",
                    HeaderText = "Hình ảnh",
                    ImageLayout = DataGridViewImageCellLayout.Zoom,
                    AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                    Width = 84
                };
                // Đặt cột hình ảnh ở CUỐI bảng hiện vật.
                dgvHienVat.Columns.Insert(dgvHienVat.Columns.Count, imgCol);
            }

            _anhMacDinh = TaoAnhMacDinh();

            foreach (DataGridViewRow row in dgvHienVat.Rows)
            {
                row.Height = 64;
                object raw = row.Cells["HinhAnh"].Value;
                Image imgLoaded = TaiAnhAnToan(raw);
                if (imgLoaded != null)
                {
                    _gridBitmaps.Add(imgLoaded);
                    row.Cells["AnhHienVat"].Value = imgLoaded;
                }
                else
                {
                    row.Cells["AnhHienVat"].Value = _anhMacDinh;
                }
            }
        }

        internal static Image TaiAnhAnToan(object raw)
        {
            if (raw == null || raw == DBNull.Value) return null;

            if (raw is byte[] bytes && bytes.Length > 0)
            {
                try
                {
                    using (var ms = new MemoryStream(bytes))
                    using (var temp = Image.FromStream(ms))
                    {
                        return new Bitmap(temp);
                    }
                }
                catch
                {
                    return null;
                }
            }

            string path = raw.ToString()?.Trim();
            if (string.IsNullOrWhiteSpace(path)) return null;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                path,
                Path.IsPathRooted(path) ? path : Path.Combine(baseDir, path.TrimStart('\\', '/')),
                Path.Combine(baseDir, "AnhHienVat", Path.GetFileName(path)),
                Path.Combine(baseDir, "AnhNhanVien", Path.GetFileName(path))
            };

            foreach (string candidate in candidates)
            {
                if (string.IsNullOrWhiteSpace(candidate) || !File.Exists(candidate)) continue;
                try
                {
                    using (var fs = new FileStream(candidate, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                    using (var temp = Image.FromStream(fs))
                    {
                        return new Bitmap(temp);
                    }
                }
                catch
                {
                }
            }

            return null;
        }

        private Image TaoAnhMacDinh()
        {
            Bitmap bmp = new Bitmap(72, 52);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(245, 247, 250));
                using (Pen p = new Pen(borderSubtle, 1f))
                {
                    g.DrawRectangle(p, 0, 0, bmp.Width - 1, bmp.Height - 1);
                }
                using (Font f = new Font("Segoe UI", 7.5F, FontStyle.Regular))
                using (SolidBrush b = new SolidBrush(textMuted))
                {
                    StringFormat sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString("Không ảnh", f, b, new RectangleF(0, 0, bmp.Width, bmp.Height), sf);
                }
            }
            return bmp;
        }

        private void DinhDangCotBang()
        {
            if (dgvHienVat.Columns.Count == 0) return;

            SetHeader("mahienvat", "Mã hiện vật", 100);
            SetHeader("TenHienVat", "Tên hiện vật", 205);
            SetHeader("LoaiHienVat", "Loại hiện vật", 125);
            SetHeader("NienDai", "Niên đại", 105);
            SetHeader("XuatXu", "Xuất xứ", 115);
            SetHeader("ChatLieu", "Chất liệu", 105);
            SetHeader("MaKhoHienThi", "Mã kho", 85);
            SetHeader("MaPhongHienThi", "Mã phòng", 85);
            SetHeader("TenKho", "Kho", 120);
            SetHeader("TenPhong", "Phòng/khu vực", 130);
            SetHeader("ViTriLuuTru", "Vị trí lưu trữ", 140);
            SetHeader("GiaTriUocTinh", "Giá trị ước tính", 120);
            SetHeader("tinhtrang", "Tình trạng", 120);

            if (dgvHienVat.Columns.Contains("GiaTriUocTinh"))
            {
                dgvHienVat.Columns["GiaTriUocTinh"].DefaultCellStyle.Format = "N0";
                dgvHienVat.Columns["GiaTriUocTinh"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            // Tối ưu hiển thị: ẩn cột kỹ thuật/ảnh thô/nhiễu, giữ dữ liệu chính; ảnh ở cuối; chi tiết khi bấm Xem.
            string[] hide = {
                "HinhAnh","AnhHienVat","Anh","TrangThaiXoa","MaTaiKhoanTao","MaTaiKhoanSua",
                "NgayTao","NgayCapNhat","NgaySua","NgayTiepNhan","MaNhanVienTao","MaNhanVienSua",
                "TrangThaiViTri","TrangThaiDuyet","MaDonDuyet","MaPhieu","MaPhieuNhap","MaPhongTrungBay","MaLoaiHienVat"
            };
            foreach (DataGridViewColumn c in dgvHienVat.Columns)
                if (Array.IndexOf(hide, c.Name) >= 0) c.Visible = false;
        }

        private void SetHeader(string colName, string headerText, int fillWeight)
        {
            if (dgvHienVat.Columns.Contains(colName))
            {
                dgvHienVat.Columns[colName].HeaderText = headerText;
                dgvHienVat.Columns[colName].FillWeight = fillWeight;
            }
        }

        private int? LayIdDangChon()
        {
            if (dgvHienVat.CurrentRow == null || dgvHienVat.CurrentRow.Index < 0) return null;
            object val = dgvHienVat.CurrentRow.Cells["mahienvat"].Value;
            if (val == null || val == DBNull.Value) return null;
            return int.TryParse(val.ToString(), out int id) ? (int?)id : null;
        }

        private void BtnXem_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một hiện vật để xem chi tiết!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                using (FrmXemHienVat frm = new FrmXemHienVat(id.Value))
                {
                    // Nếu trong phần XEM thực hiện Sửa/Xóa -> làm mới lại danh sách.
                    if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                        TaiDanhSachHienVat();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở khung xem chi tiết hiện vật:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Thêm mới: mở FrmHienVatChiTiet; lưu -> reload. Có catch để không nuốt lỗi.
        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmHienVatChiTiet frm = new FrmHienVatChiTiet())
                {
                    if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                        TaiDanhSachHienVat();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thêm mới được hiện vật:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một hiện vật cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (FrmHienVatChiTiet frm = new FrmHienVatChiTiet(id))
            {
                if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    TaiDanhSachHienVat();
                }
            }
        }

        private void BtnThemSuaAnh_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một hiện vật để thêm hoặc sửa ảnh!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn hình ảnh hiện vật";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return;

                try
                {
                    byte[] imgBytes = File.ReadAllBytes(ofd.FileName);
                    CapNhatHinhAnhCsdl(id.Value, imgBytes);
                    TaiDanhSachHienVat();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể cập nhật ảnh hiện vật:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void BtnXoaAnh_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một hiện vật cần xóa ảnh!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tenHv = dgvHienVat.CurrentRow.Cells["TenHienVat"]?.Value?.ToString() ?? "";
            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa ảnh của hiện vật \"{tenHv}\" không?",
                "Xác nhận xóa ảnh",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            try
            {
                CapNhatHinhAnhCsdl(id.Value, null);
                TaiDanhSachHienVat();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa ảnh hiện vật:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CapNhatHinhAnhCsdl(int maHienVat, byte[] imgBytes)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand("UPDATE HienVat SET HinhAnh = @HinhAnh WHERE mahienvat = @mahienvat", conn))
                {
                    SqlParameter pImg = cmd.Parameters.Add("@HinhAnh", SqlDbType.VarBinary, -1);
                    pImg.Value = (imgBytes == null || imgBytes.Length == 0) ? (object)DBNull.Value : imgBytes;
                    cmd.Parameters.AddWithValue("@mahienvat", maHienVat);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một hiện vật cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string tenHv = dgvHienVat.CurrentRow.Cells["TenHienVat"]?.Value?.ToString() ?? "";
            DialogResult confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa hiện vật \"{tenHv}\" (Mã: {id.Value}) không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM HienVat WHERE mahienvat = @Id", conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", id.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                TaiDanhSachHienVat();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show(
                    "Không thể xóa hiện vật này vì đang có dữ liệu liên quan (phiếu nhập, đơn duyệt, đấu giá, hình ảnh...).",
                    "Ràng buộc dữ liệu",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa hiện vật:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                GiaiPhongAnhLuoi();
            }
            base.Dispose(disposing);
        }
    }

    public class FrmXemHienVat : Form
    {
        private readonly int _maHienVat;
        private Image _detailImage;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color gold = Theme.Gold;
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);
        private readonly Color textMuted = Color.FromArgb(110, 123, 142);
        private readonly Color borderSubtle = Color.FromArgb(218, 225, 236);

        public FrmXemHienVat(int maHienVat)
        {
            _maHienVat = maHienVat;
            KhoiTaoForm();
            TaiChiTietHienVat();
        }

        private void KhoiTaoForm()
        {
            Text = $"Chi tiết hiện vật #{_maHienVat}";
            Size = new Size(760, 460);
            StartPosition = FormStartPosition.CenterParent;
            // KHÔNG cố định: có thể to nhỏ, maximize, resize linh hoạt theo DPI/người dùng.
            FormBorderStyle = FormBorderStyle.Sizable;
            MaximizeBox = true;
            MinimizeBox = true;
            MinimumSize = new Size(360, 280);
            AutoScroll = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9.5F);
            AutoScaleMode = AutoScaleMode.Dpi; AutoScaleDimensions = new SizeF(96F, 96F);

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
                Text = $"HỒ SƠ CHI TIẾT HIỆN VẬT #{_maHienVat}",
                Location = new Point(20, 14),
                Size = new Size(560, 26),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White
            });

            Panel pnlAnh = new Panel
            {
                Location = new Point(22, 74),
                Size = new Size(240, 290),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left,
                BackColor = Color.FromArgb(247, 249, 253)
            };
            pnlAnh.Paint += (s, e) =>
            {
                using (Pen p = new Pen(borderSubtle, 1f))
                    e.Graphics.DrawRectangle(p, 0, 0, pnlAnh.Width - 1, pnlAnh.Height - 1);
            };
            Controls.Add(pnlAnh);

            PictureBox picAnh = new PictureBox
            {
                Name = "picAnhChiTiet",
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.Transparent
            };
            pnlAnh.Controls.Add(picAnh);

            Panel pnlInfo = new Panel
            {
                Location = new Point(280, 74),
                Size = new Size(442, 290),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoScroll = true,
                BackColor = Color.White
            };
            Controls.Add(pnlInfo);

            Button btnDong = new Button
            {
                Text = "Đóng",
                Location = new Point(638, 380),
                Size = new Size(84, 32),
                BackColor = navyDeep,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.Click += (s, e) => Close();
            Controls.Add(btnDong);

            // SỬA + XÓA trong phần XEM (không còn ở thanh ngoài). Chỉ hiện khi đã chọn hiện vật.
            Button btnSua = new Button
            {
                Text = "Sửa", Location = new Point(438, 380), Size = new Size(96, 32),
                BackColor = Theme.Warning, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnSua.FlatAppearance.BorderSize = 0;
            Theme.StyleButton(btnSua, Theme.Warning, Color.White);
            btnSua.Click += (s, e) =>
            {
                using (FrmHienVatChiTiet f = new FrmHienVatChiTiet(_maHienVat))
                {
                    if (f.ShowDialog(this) == DialogResult.OK) { DialogResult = DialogResult.OK; Close(); }
                }
            };
            Controls.Add(btnSua);

            Button btnXoa = new Button
            {
                Text = "Xóa", Location = new Point(540, 380), Size = new Size(84, 32),
                BackColor = Theme.Danger, ForeColor = Color.White, Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat, Cursor = Cursors.Hand
            };
            btnXoa.FlatAppearance.BorderSize = 0;
            Theme.StyleButton(btnXoa, Theme.Danger, Color.White);
            btnXoa.Click += BtnXoaChiTiet_Click;
            Controls.Add(btnXoa);
        }

        // Xóa mềm hiện vật từ phần XEM (không đổi dữ liệu ngoài bảng).
        private void BtnXoaChiTiet_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show($"Bạn có chắc muốn xóa hiện vật #{_maHienVat} không?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            try
            {
                using (var conn = Db.GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand("UPDATE HienVat SET TrangThaiXoa=1 WHERE MaHienVat=@id", conn))
                    { cmd.Parameters.AddWithValue("@id", _maHienVat); cmd.ExecuteNonQuery(); }
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa hiện vật:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void TaiChiTietHienVat()
        {
            Panel pnlInfo = null;
            foreach (Control c in Controls)
            {
                if (c is Panel p && p.AutoScroll)
                {
                    pnlInfo = p;
                    break;
                }
            }
            if (pnlInfo == null) return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    // SELECT đầy đủ mọi cột của Hiện vật + tên loại/kho/khu vực để hiển thị full chi tiết.
                    const string sql = @"
                        SELECT hv.*,
                               ISNULL(lhv.TenLoai, N'—') AS TenLoai,
                               ISNULL(khv.MaKho, hv.MaKho) AS MaKhoHienThi,
                               ISNULL(ptb.MaPhong, hv.MaPhong) AS MaPhongHienThi,
                               ISNULL(khv.TenKho, N'—') AS TenKho,
                               ISNULL(ptb.TenPhong, N'—') AS TenPhong
                        FROM HienVat AS hv
                        LEFT JOIN LoaiHienVat AS lhv ON hv.MaLoai = lhv.MaLoai
                        LEFT JOIN PhongTrungBay AS ptb ON hv.MaPhong = ptb.MaPhong
                        LEFT JOIN KhoHienVat AS khv ON hv.MaKho = khv.MaKho
                        WHERE hv.mahienvat = @Id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@Id", _maHienVat);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (!rd.Read()) return;

                            PictureBox pic = Controls.Find("picAnhChiTiet", true)[0] as PictureBox;
                            if (pic != null)
                            {
                                try { _detailImage = UcQuanLyHienVat.TaiAnhAnToan(rd["HinhAnh"]); pic.Image = _detailImage; } catch { }
                            }

                            // FILL ĐỦ DỮ LIỆU: duyệt mọi cột trả về, không cắt bớt; hiện "—" khi rỗng.
                            pnlInfo.Controls.Clear();
                            int y = 6;
                            string[] skipImg = { "HinhAnh", "AnhHienVat", "Anh", "HinhAnhBytes" };
                            string[] money = { "GiaTriUocTinh", "GiaMua", "GiaTriThucTe" };
                            for (int i = 0; i < rd.FieldCount; i++)
                            {
                                string name = rd.GetName(i);
                                if (Array.IndexOf(skipImg, name) >= 0) continue; // ảnh hiển thị riêng
                                string val = rd[i] == DBNull.Value ? "—" : (rd[i]?.ToString() ?? "—");
                                if (string.IsNullOrWhiteSpace(val)) val = "—";
                                if (Array.IndexOf(money, name) >= 0 && decimal.TryParse(val, out decimal d)) val = d.ToString("N0") + " VNĐ";

                                var lblKey = new Label { Text = name + ":", Location = new Point(6, y), Size = new Size(150, 22), Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = textMuted };
                                var lblVal = new Label { Text = val, Location = new Point(160, y), AutoSize = true, MaximumSize = new Size(300, 0), Font = new Font("Segoe UI", 9F), ForeColor = textPrimary };
                                pnlInfo.Controls.Add(lblKey); pnlInfo.Controls.Add(lblVal);
                                y += Math.Max(24, lblVal.Height + 6);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được chi tiết hiện vật:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && _detailImage != null)
            {
                _detailImage.Dispose();
                _detailImage = null;
            }
            base.Dispose(disposing);
        }
    }
}