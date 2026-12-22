using System;
using System.Data;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using QLHienvatnet.Helpers;

namespace QLHienvatnet.Forms
{
    public class UcThongBao : UserControl
    {
        public event Action ThongBaoThayDoi;

        private DataGridView dgv;
        private Label lblTong, lblChiTiet;
        private Button btnDocTatCa, btnLamMoi, btnXemChiTiet;
        private readonly Color navyDeep = Theme.NavyDeep;
        private readonly Color navyMid = Theme.Navy;
        private readonly Color gold = Theme.Gold;
        private readonly Color bgCanvas = Theme.Background;
        private readonly Color surface = Theme.Surface;
        private readonly Color textMuted = Theme.Muted;

        public UcThongBao()
        {
            Dock = DockStyle.Fill; BackColor = bgCanvas;
            BuildUI();
            TaiThongBao();
        }

        private void BuildUI()
        {
            TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3, BackColor = bgCanvas };
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
            root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            root.RowStyles.Add(new RowStyle(SizeType.Absolute, 72F));
            Controls.Add(root);

            Panel header = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(14, 10, 14, 10), Margin = new Padding(0, 0, 0, 8) };
            header.Paint += (s, e) => Theme.DrawCardBorder(header, e.Graphics, 3, gold);
            root.Controls.Add(header, 0, 0);
            header.Controls.Add(new Label { Text = "THÔNG BÁO CÁ NHÂN", AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = navyDeep, Location = new Point(12, 10) });
            header.Controls.Add(new Label { Text = "Theo dõi kết quả duyệt phiếu. Click vào thông báo để xem chi tiết đơn duyệt.", AutoSize = true, Font = new Font("Segoe UI", 9F), ForeColor = textMuted, Location = new Point(12, 34) });

            btnLamMoi = TaoNutHeader("Làm mới", 430, 24, 90, Color.FromArgb(226, 232, 240), navyDeep);
            btnLamMoi.Click += (s, e) => TaiThongBao(); header.Controls.Add(btnLamMoi);
            btnDocTatCa = TaoNutHeader("Đánh dấu đã đọc", 526, 24, 130, navyMid, Color.White);
            btnDocTatCa.Click += (s, e) =>
            {
                if (HeThongService.LaKhachHang() && HeThongService.MaTaiKhoanHienTai.HasValue)
                    HeThongService.DanhDauThongBaoTaiKhoanDaDoc(HeThongService.MaTaiKhoanHienTai.Value);
                else if (HeThongService.MaNhanVienHienTai.HasValue)
                    HeThongService.DanhDauThongBaoDaDoc(HeThongService.MaNhanVienHienTai.Value);
                TaiThongBao();
            };
            header.Controls.Add(btnDocTatCa);
            btnXemChiTiet = TaoNutHeader("Xem chi tiết đơn", 662, 24, 130, gold, Color.White);
            btnXemChiTiet.Click += (s, e) => MoChiTietDonDuyetTuDongDangChon();
            header.Controls.Add(btnXemChiTiet);

            Panel gridHost = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(10), Margin = new Padding(0, 0, 0, 8) };
            gridHost.Paint += (s, e) => Theme.DrawCardBorder(gridHost, e.Graphics);
            root.Controls.Add(gridHost, 0, 1);
            dgv = new DataGridView
            {
                Dock = DockStyle.Fill, BackgroundColor = surface, BorderStyle = BorderStyle.None, ReadOnly = true,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false
            };
            Theme.StyleGrid(dgv);
            dgv.CellClick += Dgv_CellClick;
            dgv.SelectionChanged += (s, e) => HienThiChiTiet();
            dgv.CellDoubleClick += Dgv_CellDoubleClick;
            gridHost.Controls.Add(dgv);

            Panel bottom = new Panel { Dock = DockStyle.Fill, BackColor = surface, Padding = new Padding(10, 8, 10, 8) };
            bottom.Paint += (s, e) => Theme.DrawCardBorder(bottom, e.Graphics);
            root.Controls.Add(bottom, 0, 2);
            lblTong = new Label { Dock = DockStyle.Top, Height = 22, Font = new Font("Segoe UI", 9F, FontStyle.Bold), ForeColor = navyDeep, Text = "Tổng: 0" };
            lblChiTiet = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 9F), ForeColor = textMuted, Text = "Chọn thông báo để xem chi tiết.", AutoEllipsis = true };
            bottom.Controls.Add(lblChiTiet); bottom.Controls.Add(lblTong); lblChiTiet.BringToFront();
        }

        private Button TaoNutHeader(string text, int x, int y, int w, Color bg, Color fg)
        {
            var btn = new Button { Text = text, Size = new Size(w, 32), Location = new Point(x, y), FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Cursor = Cursors.Hand };
            Theme.StyleButton(btn, bg, fg);
            return btn;
        }

        public void TaiThongBao()
        {
            try
            {
                DataTable dt = null;
                bool laKhach = HeThongService.LaKhachHang();
                if (laKhach)
                {
                    if (!HeThongService.MaTaiKhoanHienTai.HasValue)
                    { dgv.DataSource = null; lblTong.Text = "Không xác định được tài khoản khách hàng."; return; }
                    dt = HeThongService.LayThongBaoTaiKhoan(HeThongService.MaTaiKhoanHienTai.Value, 200);
                }
                else
                {
                    if (!HeThongService.MaNhanVienHienTai.HasValue)
                    { dgv.DataSource = null; lblTong.Text = "Không xác định được nhân viên hiện tại."; return; }
                    dt = HeThongService.LayThongBao(HeThongService.MaNhanVienHienTai.Value, 200);
                }
                dgv.DataSource = dt;
                if (dgv.Columns.Contains("MaThongBao")) { dgv.Columns["MaThongBao"].HeaderText = "Mã"; dgv.Columns["MaThongBao"].FillWeight = 45; }
                if (dgv.Columns.Contains("TieuDe")) { dgv.Columns["TieuDe"].HeaderText = "Tiêu đề"; dgv.Columns["TieuDe"].FillWeight = 140; }
                if (dgv.Columns.Contains("NoiDung")) { dgv.Columns["NoiDung"].HeaderText = "Nội dung"; dgv.Columns["NoiDung"].FillWeight = 260; }
                if (dgv.Columns.Contains("LienKet")) { dgv.Columns["LienKet"].HeaderText = "Liên kết"; dgv.Columns["LienKet"].FillWeight = 90; }
                if (dgv.Columns.Contains("DaDoc")) { dgv.Columns["DaDoc"].HeaderText = "Đã đọc"; dgv.Columns["DaDoc"].FillWeight = 55; }
                if (dgv.Columns.Contains("NgayTao")) { dgv.Columns["NgayTao"].HeaderText = "Ngày tạo"; dgv.Columns["NgayTao"].FillWeight = 110; dgv.Columns["NgayTao"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm"; }

                int unread = 0;
                foreach (DataRow r in dt.Rows) if (r["DaDoc"] == DBNull.Value || Convert.ToInt32(r["DaDoc"]) == 0) unread++;
                lblTong.Text = $"Tổng: {dt.Rows.Count} thông báo • Chưa đọc: {unread}";
                HienThiChiTiet();
                ThongBaoThayDoi?.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được thông báo:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void HienThiChiTiet()
        {
            if (dgv.CurrentRow == null) { lblChiTiet.Text = "Chọn thông báo để xem chi tiết."; return; }
            var r = dgv.CurrentRow;
            string tg = r.Cells["NgayTao"].Value is DateTime dt ? dt.ToString("dd/MM/yyyy HH:mm") : "";
            lblChiTiet.Text = $"[{tg}] {r.Cells["TieuDe"].Value} — {r.Cells["NoiDung"].Value}";
        }

        private void Dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            HienThiChiTiet();
            XuLyMoThongBaoDangChon();
        }

        private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            HienThiChiTiet();
            XuLyMoThongBaoDangChon();
        }

        private void XuLyMoThongBaoDangChon()
        {
            if (dgv.CurrentRow == null) return;
            DanhDauDaDocDongDangChon();
            MoChiTietDonDuyetTuDongDangChon();
        }

        private void DanhDauDaDocDongDangChon()
        {
            if (dgv.CurrentRow == null) return;
            try
            {
                if (!dgv.Columns.Contains("MaThongBao") || !dgv.Columns.Contains("DaDoc")) return;
                object v = dgv.CurrentRow.Cells["MaThongBao"].Value;
                object daDoc = dgv.CurrentRow.Cells["DaDoc"].Value;
                int isRead = daDoc == DBNull.Value ? 0 : Convert.ToInt32(daDoc);
                if (isRead == 1 || v == null || v == DBNull.Value) return;

                int maTb = Convert.ToInt32(v);
                if (HeThongService.LaKhachHang() && HeThongService.MaTaiKhoanHienTai.HasValue)
                    HeThongService.DanhDauThongBaoTaiKhoanDaDoc(HeThongService.MaTaiKhoanHienTai.Value, maTb);
                else if (HeThongService.MaNhanVienHienTai.HasValue)
                    HeThongService.DanhDauThongBaoDaDoc(HeThongService.MaNhanVienHienTai.Value, maTb);
                else return;
                dgv.CurrentRow.Cells["DaDoc"].Value = 1;
                CapNhatTongChuaDoc();
            }
            catch { }
        }

        private void CapNhatTongChuaDoc()
        {
            int total = dgv.Rows.Count;
            int unread = 0;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                if (r.IsNewRow || !dgv.Columns.Contains("DaDoc")) continue;
                object daDoc = r.Cells["DaDoc"].Value;
                if (daDoc == DBNull.Value || Convert.ToInt32(daDoc) == 0) unread++;
            }
            lblTong.Text = $"Tổng: {total} thông báo • Chưa đọc: {unread}";
            ThongBaoThayDoi?.Invoke();
        }

        private void MoChiTietDonDuyetTuDongDangChon()
        {
            if (dgv.CurrentRow == null) return;
            try
            {
                string lienKet = dgv.Columns.Contains("LienKet") ? dgv.CurrentRow.Cells["LienKet"].Value?.ToString() : null;
                int maDon = TrichMaDonTuLienKet(lienKet);
                if (maDon <= 0)
                {
                    // Thông báo khách hàng/phiên đấu giá có thể không có đơn duyệt - chỉ xem nội dung
                    return;
                }

                DataRow row = HeThongService.LayDonDuyetTheoMa(maDon);
                if (row == null)
                {
                    MessageBox.Show("Không tìm thấy chi tiết đơn duyệt #" + maDon + ".", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using (Form dlg = new Form())
                {
                    dlg.Text = "Chi tiết đơn duyệt #" + maDon;
                    dlg.Size = new Size(980, 740);
                    dlg.StartPosition = FormStartPosition.CenterParent;
                    dlg.BackColor = Color.White;

                    WebBrowser wb = new WebBrowser
                    {
                        Dock = DockStyle.Fill,
                        ScriptErrorsSuppressed = true,
                        DocumentText = MauPhieuRenderer.TaoHtmlPhieu(row)
                    };

                    Panel pnlBot = new Panel { Dock = DockStyle.Bottom, Height = 46, BackColor = Color.FromArgb(248, 250, 252), Padding = new Padding(10, 6, 10, 6) };
                    Button btnIn = TaoNutHeader("In phiếu", 10, 7, 96, navyMid, Color.White);
                    btnIn.Click += (s, e) => MauPhieuRenderer.InPhieu(row);
                    Button btnXuat = TaoNutHeader("Xuất file", 114, 7, 105, gold, Color.White);
                    btnXuat.Click += (s, e) => MauPhieuRenderer.XuatPhieuRaFile(row);
                    Button btnDong = TaoNutHeader("Đóng", 227, 7, 86, Color.FromArgb(226, 232, 240), navyDeep);
                    btnDong.Click += (s, e) => dlg.Close();
                    pnlBot.Controls.AddRange(new Control[] { btnIn, btnXuat, btnDong });

                    dlg.Controls.Add(wb);
                    dlg.Controls.Add(pnlBot);
                    dlg.ShowDialog(FindForm());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không mở được chi tiết đơn duyệt:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int TrichMaDonTuLienKet(string lienKet)
        {
            if (string.IsNullOrWhiteSpace(lienKet)) return 0;
            Match m = Regex.Match(lienKet, @"(\d+)");
            if (m.Success && int.TryParse(m.Groups[1].Value, out int id)) return id;
            return 0;
        }
    }
}
