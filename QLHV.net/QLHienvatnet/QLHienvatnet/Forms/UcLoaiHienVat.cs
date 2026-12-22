using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using QLHienvatnet.Data;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcLoaiHienVat : UserControl
    {
        private TextBox txtTimKiem;
        private ComboBox cboTrangThaiDuyet;
        private Button btnTim;
        private Button btnLamMoi;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private DataGridView dgvLoai;
        private Label lblTongSo;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Color.FromArgb(24, 42, 70);
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Color.FromArgb(243, 246, 251);
        private readonly Color surface = Color.White;
        private readonly Color borderSubtle = Color.FromArgb(218, 225, 236);
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);
        private readonly Color textMuted = Color.FromArgb(110, 123, 142);
        private readonly Color danger = Color.FromArgb(158, 48, 54);

        public UcLoaiHienVat()
        {
            KhoiTaoGiaoDien();
            TaiDanhSachLoai();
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
                Text = "Tìm kiếm (Tên loại / Mô tả)",
                Location = new Point(18, 12),
                Size = new Size(220, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            });

            txtTimKiem = new TextBox
            {
                Location = new Point(18, 32),
                Size = new Size(230, 28),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            txtTimKiem.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) TaiDanhSachLoai(); };
            pnlToolbar.Controls.Add(txtTimKiem);

            pnlToolbar.Controls.Add(new Label
            {
                Text = "Trạng thái duyệt",
                Location = new Point(260, 12),
                Size = new Size(160, 18),
                Font = new Font("Segoe UI", 8.2F, FontStyle.Bold),
                ForeColor = textMuted
            });

            cboTrangThaiDuyet = new ComboBox
            {
                Location = new Point(260, 32),
                Size = new Size(165, 28),
                DropDownStyle = ComboBoxStyle.DropDownList,
                ForeColor = textPrimary
            };
            cboTrangThaiDuyet.Items.AddRange(new object[]
            {
                "Tất cả",
                "DaDuyet",
                "ChoDuyet",
                "TuChoi"
            });
            cboTrangThaiDuyet.SelectedIndex = 0;
            cboTrangThaiDuyet.SelectedIndexChanged += (s, e) => TaiDanhSachLoai();
            pnlToolbar.Controls.Add(cboTrangThaiDuyet);

            btnTim = TaoNut("Lọc", 435, 31, 70, navyMid, Color.White);
            btnTim.Click += (s, e) => TaiDanhSachLoai();
            pnlToolbar.Controls.Add(btnTim);

            btnLamMoi = TaoNut("Làm mới", 512, 31, 84, Color.FromArgb(236, 240, 246), textPrimary);
            btnLamMoi.Click += (s, e) =>
            {
                txtTimKiem.Clear();
                cboTrangThaiDuyet.SelectedIndex = 0;
                TaiDanhSachLoai();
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
                Text = "Tổng: 0 loại hiện vật",
                Location = new Point(312, 72),
                Size = new Size(280, 22),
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
            Controls.Add(pnlGridWrap);
            pnlGridWrap.BringToFront();

            dgvLoai = new DataGridView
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

            dgvLoai.ColumnHeadersDefaultCellStyle.BackColor = navyDeep;
            dgvLoai.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLoai.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            dgvLoai.ColumnHeadersHeight = 38;

            dgvLoai.DefaultCellStyle.BackColor = surface;
            dgvLoai.DefaultCellStyle.ForeColor = textPrimary;
            dgvLoai.DefaultCellStyle.SelectionBackColor = Color.FromArgb(232, 239, 249);
            dgvLoai.DefaultCellStyle.SelectionForeColor = navyDeep;
            dgvLoai.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(249, 251, 254);
            dgvLoai.RowTemplate.Height = 36;

            dgvLoai.CellDoubleClick += (s, e) => { if (e.RowIndex >= 0) BtnSua_Click(s, e); };
            pnlGridWrap.Controls.Add(dgvLoai);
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

        public void TaiDanhSachLoai()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    string sql = @"
                        SELECT
                            MaLoai,
                            TenLoai,
                            ISNULL(MoTa, N'—') AS MoTa,
                            ISNULL(TrangThaiDuyet, N'ChoDuyet') AS TrangThaiDuyet,
                            NgayTao
                        FROM LoaiHienVat
                        WHERE ISNULL(TrangThaiXoa, 0) = 0";

                    if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                        sql += " AND (TenLoai LIKE @Kw OR ISNULL(MoTa, N'') LIKE @Kw)";

                    string tt = cboTrangThaiDuyet.SelectedItem?.ToString();
                    if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả")
                        sql += " AND TrangThaiDuyet = @TrangThaiDuyet";

                    sql += " ORDER BY MaLoai DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(txtTimKiem.Text))
                            cmd.Parameters.AddWithValue("@Kw", "%" + txtTimKiem.Text.Trim() + "%");

                        if (!string.IsNullOrWhiteSpace(tt) && tt != "Tất cả")
                            cmd.Parameters.AddWithValue("@TrangThaiDuyet", tt);

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                            da.Fill(dt);

                        dgvLoai.DataSource = dt;
                        DinhDangCot();
                        lblTongSo.Text = $"Tổng: {dt.Rows.Count} loại hiện vật";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách loại hiện vật:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DinhDangCot()
        {
            if (dgvLoai.Columns.Count == 0) return;

            if (dgvLoai.Columns.Contains("MaLoai"))
            {
                dgvLoai.Columns["MaLoai"].HeaderText = "Mã loại";
                dgvLoai.Columns["MaLoai"].FillWeight = 70;
            }
            if (dgvLoai.Columns.Contains("TenLoai"))
            {
                dgvLoai.Columns["TenLoai"].HeaderText = "Tên loại hiện vật";
                dgvLoai.Columns["TenLoai"].FillWeight = 180;
            }
            if (dgvLoai.Columns.Contains("MoTa"))
            {
                dgvLoai.Columns["MoTa"].HeaderText = "Mô tả";
                dgvLoai.Columns["MoTa"].FillWeight = 240;
            }
            if (dgvLoai.Columns.Contains("TrangThaiDuyet"))
            {
                dgvLoai.Columns["TrangThaiDuyet"].HeaderText = "Trạng thái duyệt";
                dgvLoai.Columns["TrangThaiDuyet"].FillWeight = 110;
            }
            if (dgvLoai.Columns.Contains("NgayTao"))
            {
                dgvLoai.Columns["NgayTao"].HeaderText = "Ngày tạo";
                dgvLoai.Columns["NgayTao"].FillWeight = 115;
                dgvLoai.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
        }

        private int? LayIdDangChon()
        {
            if (dgvLoai.CurrentRow == null || dgvLoai.CurrentRow.Index < 0) return null;
            object val = dgvLoai.CurrentRow.Cells["MaLoai"]?.Value;
            if (val == null || val == DBNull.Value) return null;
            return int.TryParse(val.ToString(), out int id) ? (int?)id : null;
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmLoaiHienVatChiTiet frm = new FrmLoaiHienVatChiTiet())
                {
                    if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        TaiDanhSachLoai();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được phiếu thêm loại hiện vật:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một loại hiện vật cần sửa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ten = dgvLoai.CurrentRow.Cells["TenLoai"]?.Value?.ToString() ?? "";
            string moTa = dgvLoai.CurrentRow.Cells["MoTa"]?.Value?.ToString() ?? "";
            if (moTa == "—") moTa = "";

            try
            {
                using (FrmLoaiHienVatChiTiet frm = new FrmLoaiHienVatChiTiet(id.Value, ten, moTa))
                {
                    if (frm.ShowDialog(FindForm()) == DialogResult.OK)
                    {
                        TaiDanhSachLoai();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được phiếu sửa loại hiện vật:\n" + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            int? id = LayIdDangChon();
            if (!id.HasValue)
            {
                MessageBox.Show("Vui lòng chọn một loại hiện vật cần xóa!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ten = dgvLoai.CurrentRow.Cells["TenLoai"]?.Value?.ToString() ?? "";
            DialogResult confirm = MessageBox.Show(
                $"Lập phiếu đề nghị xóa loại hiện vật \"{ten}\" (Mã: {id.Value}) gửi Admin / Cấp trên duyệt?",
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
                            conn, tran, "XoaLoaiHienVat", "LoaiHienVat", "XOA",
                            $"Đề nghị duyệt xóa loại hiện vật: {ten}",
                            $"Xóa loại hiện vật #{id.Value} - {ten}",
                            id.Value, null);

                        tran.Commit();
                    }
                }

                MessageBox.Show("Đã gửi phiếu đề nghị xóa loại hiện vật chờ duyệt!", "Thành công",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                TaiDanhSachLoai();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi gửi phiếu đề nghị xóa:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    public class FrmLoaiHienVatChiTiet : Form
    {
        private readonly int? _maLoai;
        private TextBox txtTenLoai;
        private TextBox txtMoTa;
        private Button btnLuu;
        private Button btnHuy;

        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color gold = Theme.Gold;
        private readonly Color textPrimary = Color.FromArgb(22, 34, 52);
        private readonly Color textMuted = Color.FromArgb(110, 123, 142);

        public FrmLoaiHienVatChiTiet(int? maLoai = null, string tenLoai = "", string moTa = "")
        {
            _maLoai = maLoai;
            KhoiTaoForm();
            txtTenLoai.Text = tenLoai ?? "";
            txtMoTa.Text = moTa ?? "";
        }

        private void KhoiTaoForm()
        {
            bool laSua = _maLoai.HasValue;
            Text = laSua ? "Phiếu đề nghị sửa loại hiện vật" : "Phiếu đề nghị thêm loại hiện vật";
            Size = new Size(480, 320);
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
                Text = laSua ? "PHIẾU ĐỀ NGHỊ SỬA LOẠI HIỆN VẬT" : "PHIẾU ĐỀ NGHỊ THÊM LOẠI HIỆN VẬT",
                Location = new Point(20, 14),
                Size = new Size(420, 26),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                ForeColor = Color.White
            });

            Controls.Add(new Label
            {
                Text = "Tên loại hiện vật (*)",
                Location = new Point(22, 72),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });

            txtTenLoai = new TextBox
            {
                Location = new Point(22, 95),
                Size = new Size(418, 28),
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            Controls.Add(txtTenLoai);

            Controls.Add(new Label
            {
                Text = "Mô tả chi tiết",
                Location = new Point(22, 134),
                Size = new Size(260, 20),
                Font = new Font("Segoe UI", 8.8F, FontStyle.Bold),
                ForeColor = textMuted
            });

            txtMoTa = new TextBox
            {
                Location = new Point(22, 157),
                Size = new Size(418, 66),
                Multiline = true,
                BorderStyle = BorderStyle.FixedSingle,
                ForeColor = textPrimary
            };
            Controls.Add(txtMoTa);

            btnLuu = new Button
            {
                Text = "Gửi phiếu duyệt",
                Location = new Point(214, 238),
                Size = new Size(134, 32),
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
                Location = new Point(356, 238),
                Size = new Size(84, 32),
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
            string tenLoai = txtTenLoai.Text.Trim();
            string moTa = txtMoTa.Text.Trim();

            if (string.IsNullOrWhiteSpace(tenLoai))
            {
                MessageBox.Show("Vui lòng nhập tên loại hiện vật!", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTenLoai.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        if (!_maLoai.HasValue)
                        {
                            int newId;
                            using (SqlCommand cmd = new SqlCommand(@"
                                INSERT INTO LoaiHienVat (TenLoai, MoTa, TrangThaiDuyet, TrangThaiXoa)
                                OUTPUT INSERTED.MaLoai
                                VALUES (@Ten, @MoTa, N'ChoDuyet', 0)", conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Ten", tenLoai);
                                cmd.Parameters.AddWithValue("@MoTa", string.IsNullOrWhiteSpace(moTa) ? (object)DBNull.Value : moTa);
                                newId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            HeThongService.GuiPhieuBaoCaoDuyet(
                                conn, tran, "ThemLoaiHienVat", "LoaiHienVat", "THEM",
                                $"Đề nghị duyệt thêm loại hiện vật: {tenLoai}",
                                $"Thêm mới loại hiện vật #{newId} - {tenLoai}",
                                newId, null);
                        }
                        else
                        {
                            var payload = new Dictionary<string, object>
                            {
                                ["TenLoai"] = tenLoai,
                                ["MoTa"] = moTa
                            };

                            HeThongService.GuiPhieuBaoCaoDuyet(
                                conn, tran, "SuaLoaiHienVat", "LoaiHienVat", "SUA",
                                $"Đề nghị duyệt sửa loại hiện vật: {tenLoai}",
                                $"Cập nhật loại hiện vật #{_maLoai.Value} - {tenLoai}",
                                _maLoai.Value, payload);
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
                MessageBox.Show("Lỗi khi lưu phiếu loại hiện vật:\n" + ex.Message, "Lỗi CSDL",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}