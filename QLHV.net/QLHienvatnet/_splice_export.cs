        private void XuatTatCaCsv()
        {
            var sections = LayTatCaBangBaoCao();
            if (sections.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo thống kê CSV";
                sfd.Filter = "CSV (*.csv)|*.csv";
                sfd.FileName = "BaoCaoThongKe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".csv";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine(CsvDong("Mục", "Thông tin"));
                    sb.AppendLine(CsvDong("Loại báo cáo", "Báo cáo thống kê quản trị — tổng hợp toàn bộ dữ liệu"));
                    sb.AppendLine(CsvDong("Thời gian xuất", DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss")));
                    sb.AppendLine(CsvDong("Phạm vi", PhamViBaoCao()));
                    sb.AppendLine(CsvDong("Tiêu chuẩn tham chiếu", "Sản phẩm nghiên cứu và phát triển sinh viên — tham chiếu ISO 9001:2015 (không giá trị thương mại)"));
                    sb.AppendLine();

                    sb.AppendLine(CsvDong("=== MỤC LỤC ==="));
                    sb.AppendLine(CsvDong("STT", "Mục báo cáo", "Số dòng", "Số cột"));
                    for (int i = 0; i < sections.Count; i++)
                    {
                        DataTable dt = sections[i].table;
                        sb.AppendLine(CsvDong(
                            (i + 1).ToString(),
                            sections[i].title,
                            (dt == null ? 0 : dt.Rows.Count).ToString(),
                            (dt == null ? 0 : dt.Columns.Count).ToString()));
                    }
                    sb.AppendLine();

                    for (int i = 0; i < sections.Count; i++)
                    {
                        var sec = sections[i];
                        DataTable dt = sec.table;
                        sb.AppendLine(CsvDong("=== MỤC " + (i + 1) + ": " + (sec.title ?? "").ToUpperInvariant() + " ==="));
                        sb.AppendLine(CsvDong("Mục", sec.title));
                        sb.AppendLine(CsvDong("Số bản ghi", (dt == null ? 0 : dt.Rows.Count).ToString()));
                        if (dt == null || dt.Columns.Count == 0)
                        {
                            sb.AppendLine(CsvDong("(Không có dữ liệu)"));
                            sb.AppendLine();
                            continue;
                        }

                        var headers = new string[dt.Columns.Count];
                        for (int c = 0; c < dt.Columns.Count; c++) headers[c] = dt.Columns[c].ColumnName;
                        sb.AppendLine(CsvDong(headers));
                        foreach (DataRow row in dt.Rows)
                        {
                            var cells = new string[dt.Columns.Count];
                            for (int c = 0; c < dt.Columns.Count; c++)
                                cells[c] = DinhDangGiaTri(row[c], dt.Columns[c].ColumnName);
                            sb.AppendLine(CsvDong(cells));
                        }
                        sb.AppendLine();
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString(), new UTF8Encoding(true));
                    MessageBox.Show("Đã xuất báo cáo CSV:\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được CSV:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void XuatTatCaPdf()
        {
            var sections = LayTatCaBangBaoCao();
            if (sections.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất báo cáo thống kê PDF";
                sfd.Filter = "PDF (*.pdf)|*.pdf";
                sfd.FileName = "BaoCaoThongKe_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".pdf";
                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    List<byte[]> pages = VeBaoCaoPdf(sections);
                    PdfAnh.Luu(sfd.FileName, pages, TrangIn.W, TrangIn.H);
                    MessageBox.Show("Đã xuất báo cáo PDF (" + pages.Count + " trang):\n" + sfd.FileName, "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được PDF:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private string PhamViBaoCao()
        {
            string ky = cboPeriod != null && cboPeriod.SelectedItem != null ? cboPeriod.SelectedItem.ToString() : "Tất cả";
            string ngay = chkLocNgay != null && chkLocNgay.Checked
                ? string.Format("Từ {0:dd/MM/yyyy} đến {1:dd/MM/yyyy}", dtpTuNgay.Value, dtpDenNgay.Value)
                : "Toàn bộ dữ liệu";
            return "Kỳ " + ky + " • " + ngay;
        }

        private DataTable BangChiSo()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Chỉ số");
            dt.Columns.Add("Giá trị");
            ThemChiSo(dt, "Hiện vật đã duyệt", lblTongHienVat);
            ThemChiSo(dt, "Hiện vật chờ duyệt", lblHienVatChoDuyet);
            ThemChiSo(dt, "Tổng giá trị ước tính", lblTongGiaTri);
            ThemChiSo(dt, "Đơn chờ duyệt", lblPhieuChoDuyet);
            ThemChiSo(dt, "Phiếu nhập", lblTongPhieuNhap);
            ThemChiSo(dt, "Nhân viên đang làm", lblTongNhanVien);
            return dt;
        }

        private static void ThemChiSo(DataTable dt, string ten, Label lbl)
        {
            DataRow row = dt.NewRow();
            row[0] = ten;
            row[1] = lbl == null ? "" : lbl.Text;
            dt.Rows.Add(row);
        }

        private List<(string title, DataTable table)> LayTatCaBangBaoCao()
        {
            var list = new List<(string, DataTable)>();
            list.Add(("Chỉ số tổng hợp", BangChiSo()));
            ThemBang(list, "Thống kê theo kỳ", dgvTheoThoiGian, false);
            ThemBang(list, "Tổng hợp theo loại hiện vật", dgvTheoLoai, false);
            ThemBang(list, "Thống kê theo trạng thái hiện vật", dgvTheoTrangThai, false);
            ThemBang(list, "Thống kê theo kho / phòng", dgvTheoViTri, false);
            ThemBang(list, "Danh sách hiện vật", dgvHienVat, false);
            ThemBang(list, "Danh sách nhân viên", dgvNhanVien, false);
            ThemBang(list, "Danh sách tài khoản", dgvTaiKhoan, false);
            ThemBang(list, "Chi tiết nhân viên theo tài khoản đang chọn", dgvChiTietNhanVien, true);
            ThemBang(list, "Danh sách phiếu nhập", dgvPhieuNhap, false);
            ThemBang(list, "Danh sách đơn duyệt", dgvDonDuyet, false);
            ThemBang(list, "Danh sách đấu giá", dgvDauGia, false);
            return list;
        }

        private static void ThemBang(List<(string title, DataTable table)> list, string title, DataGridView grid, bool boQuaNeuTrong)
        {
            if (grid == null) return;
            DataTable dt = GridSangBang(grid);
            if (boQuaNeuTrong && dt.Rows.Count == 0) return;
            list.Add((title, dt));
        }

        private static DataTable GridSangBang(DataGridView grid)
        {
            DataTable dt = new DataTable();
            if (grid == null) return dt;
            var cols = new List<DataGridViewColumn>();
            foreach (DataGridViewColumn c in grid.Columns)
            {
                if (!c.Visible) continue;
                cols.Add(c);
                string name = string.IsNullOrWhiteSpace(c.HeaderText) ? c.Name : c.HeaderText;
                if (string.IsNullOrWhiteSpace(name)) name = "Cột " + (cols.Count);
                string unique = name;
                int n = 2;
                while (dt.Columns.Contains(unique))
                {
                    unique = name + " " + n;
                    n++;
                }
                dt.Columns.Add(unique);
            }
            foreach (DataGridViewRow r in grid.Rows)
            {
                if (r.IsNewRow) continue;
                DataRow row = dt.NewRow();
                for (int i = 0; i < cols.Count; i++)
                {
                    var cell = r.Cells[cols[i].Index];
                    object raw = cell.Value;
                    string formatted = cell.FormattedValue == null ? "" : Convert.ToString(cell.FormattedValue);
                    if (raw == null || raw == DBNull.Value || raw is DateTime || raw is decimal || raw is double || raw is float)
                        row[i] = DinhDangGiaTri(raw, dt.Columns[i].ColumnName);
                    else
                        row[i] = formatted ?? "";
                }
                dt.Rows.Add(row);
            }
            return dt;
        }

        private static string DinhDangGiaTri(object value, string columnName)
        {
            if (value == null || value == DBNull.Value) return "";
            if (value is DateTime dt)
            {
                if (dt.Year < 1901) return "";
                return dt.TimeOfDay == TimeSpan.Zero ? dt.ToString("dd/MM/yyyy") : dt.ToString("dd/MM/yyyy HH:mm");
            }
            string col = columnName ?? "";
            bool tiLe = col.IndexOf("%", StringComparison.Ordinal) >= 0
                || col.IndexOf("Tỷ lệ", StringComparison.OrdinalIgnoreCase) >= 0
                || col.IndexOf("Ty le", StringComparison.OrdinalIgnoreCase) >= 0;
            if (value is decimal || value is double || value is float)
            {
                decimal so = Convert.ToDecimal(value);
                return tiLe ? so.ToString("0.##") : so.ToString("N0");
            }
            return Convert.ToString(value) ?? "";
        }

        private static string CsvDong(params string[] cells)
        {
            var sb = new StringBuilder();
            for (int i = 0; i < cells.Length; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append(EscapeCsv(cells[i]));
            }
            return sb.ToString();
        }

        private static string EscapeCsv(string value)
        {
            if (value == null) value = "";
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        private List<byte[]> VeBaoCaoPdf(List<(string title, DataTable table)> sections)
        {
            using (var tv = new TrangIn("Bảo tàng — Báo cáo thống kê • " + DateTime.Now.ToString("dd/MM/yyyy HH:mm")))
            {
                VeTrangBia(tv, sections);
                VeCharts(tv);
                for (int i = 0; i < sections.Count; i++)
                    VeBang(tv, i + 1, sections[i].title, sections[i].table);
                return tv.Finish();
            }
        }

        private void VeTrangBia(TrangIn tv, List<(string title, DataTable table)> sections)
        {
            Graphics g = tv.G;
            using (var bar = new SolidBrush(gold))
                g.FillRectangle(bar, 0, 0, TrangIn.W, 8);
            using (var fontKicker = Theme.FontMedium(8.5F))
            using (var fontTitle = Theme.FontSemi(26F))
            using (var fontSub = Theme.FontRegular(11F))
            using (var fontSmall = Theme.FontRegular(9.5F))
            using (var brushMuted = new SolidBrush(textMuted))
            using (var brushText = new SolidBrush(navyDeep))
            {
                g.DrawString("BÁO CÁO QUẢN TRỊ", fontKicker, new SolidBrush(gold), TrangIn.Margin, tv.Y);
                tv.Advance(22);
                g.DrawString("Báo cáo thống kê", fontTitle, brushText, TrangIn.Margin, tv.Y);
                tv.Advance(40);
                g.DrawString("Hệ thống quản lý hiện vật bảo tàng", fontSub, brushMuted, new RectangleF(TrangIn.Margin, tv.Y, tv.ContentWidth, 22));
                tv.Advance(28);
                g.DrawString(PhamViBaoCao(), fontSmall, brushText, new RectangleF(TrangIn.Margin, tv.Y, tv.ContentWidth, 22));
                tv.Advance(22);
                g.DrawString("Xuất lúc " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + "  •  Kết xuất trực tiếp, không cần máy in", fontSmall, brushMuted, new RectangleF(TrangIn.Margin, tv.Y, tv.ContentWidth, 22));
                tv.Advance(34);
            }

            VeTieuDeMuc(tv, "Chỉ số tổng hợp");
            DataTable kpi = sections.Count > 0 ? sections[0].table : BangChiSo();
            int cols = 3;
            int boxW = (tv.ContentWidth - 16) / cols;
            int boxH = 58;
            int count = kpi == null ? 0 : kpi.Rows.Count;
            for (int i = 0; i < count; i++)
            {
                if (i % cols == 0)
                {
                    if (i > 0) tv.Advance(boxH + 8);
                    tv.Ensure(boxH + 4);
                }
                int col = i % cols;
                int x = TrangIn.Margin + col * (boxW + 8);
                Rectangle box = new Rectangle(x, tv.Y, boxW, boxH);
                using (var bg = new SolidBrush(Theme.SurfaceSoft))
                    g.FillRectangle(bg, box);
                using (var pen = new Pen(borderSubtle))
                    g.DrawRectangle(pen, box);
                using (var acc = new SolidBrush(gold))
                    g.FillRectangle(acc, box.X, box.Y, 4, box.Height);
                using (var fCap = Theme.FontRegular(8F))
                using (var fVal = Theme.FontSemi(13F))
                using (var brCap = new SolidBrush(textMuted))
                using (var brVal = new SolidBrush(navyDeep))
                {
                    g.DrawString(Convert.ToString(kpi.Rows[i][0]), fCap, brCap, new RectangleF(box.X + 12, box.Y + 8, box.Width - 18, 18));
                    g.DrawString(Convert.ToString(kpi.Rows[i][1]), fVal, brVal, new RectangleF(box.X + 12, box.Y + 26, box.Width - 18, 24));
                }
            }
            if (count > 0) tv.Advance(boxH + 22);

            VeTieuDeMuc(tv, "Mục lục");
            using (var font = Theme.FontRegular(9.5F))
            using (var brush = new SolidBrush(navyDeep))
            using (var muted = new SolidBrush(textMuted))
            {
                for (int i = 0; i < sections.Count; i++)
                {
                    tv.Ensure(22);
                    DataTable dt = sections[i].table;
                    int rows = dt == null ? 0 : dt.Rows.Count;
                    g.DrawString((i + 1).ToString("00"), font, new SolidBrush(gold), TrangIn.Margin, tv.Y);
                    g.DrawString(sections[i].title ?? "", font, brush, new RectangleF(TrangIn.Margin + 36, tv.Y, tv.ContentWidth - 120, 20));
                    string meta = rows + " dòng";
                    SizeF sz = g.MeasureString(meta, font);
                    g.DrawString(meta, font, muted, TrangIn.W - TrangIn.Margin - sz.Width, tv.Y);
                    tv.Advance(22);
                }
            }
            tv.Advance(8);
        }

        private void VeCharts(TrangIn tv)
        {
            Chart[] charts = { chartLoai, chartTrangThai, chartPhieuNhap, chartDonDuyet };
            string[] titles = { "Hiện vật theo loại", "Trạng thái duyệt", "Phiếu nhập theo tháng", "Đơn duyệt theo trạng thái" };
            bool coChart = false;
            for (int i = 0; i < charts.Length; i++)
            {
                if (charts[i] != null && charts[i].Width > 20 && charts[i].Height > 20) coChart = true;
            }
            if (!coChart) return;

            tv.Ensure(36);
            VeTieuDeMuc(tv, "Biểu đồ");
            int boxW = (tv.ContentWidth - 12) / 2;
            int boxH = 214;
            for (int i = 0; i < charts.Length; i += 2)
            {
                tv.Ensure(boxH + 8);
                VeKhungChart(tv, charts[i], titles[i], TrangIn.Margin, tv.Y, boxW, boxH);
                if (i + 1 < charts.Length)
                    VeKhungChart(tv, charts[i + 1], titles[i + 1], TrangIn.Margin + boxW + 12, tv.Y, boxW, boxH);
                tv.Advance(boxH + 12);
            }
            tv.Advance(6);
        }

        private void VeKhungChart(TrangIn tv, Chart chart, string title, int x, int y, int w, int h)
        {
            Graphics g = tv.G;
            using (var pen = new Pen(borderSubtle))
                g.DrawRectangle(pen, x, y, w, h);
            using (var acc = new SolidBrush(gold))
                g.FillRectangle(acc, x, y, w, 3);
            using (var font = Theme.FontSemi(8.5F))
            using (var br = new SolidBrush(navyDeep))
                g.DrawString(title, font, br, new RectangleF(x + 8, y + 8, w - 16, 18));

            Rectangle dest = new Rectangle(x + 8, y + 28, w - 16, h - 36);
            if (chart == null || chart.Width < 8 || chart.Height < 8)
            {
                using (var br = new SolidBrush(textMuted))
                    g.DrawString("Chưa có biểu đồ", Theme.FontRegular(8.5F), br, dest);
                return;
            }
            try
            {
                using (Bitmap snap = new Bitmap(Math.Max(1, chart.Width), Math.Max(1, chart.Height)))
                {
                    chart.DrawToBitmap(snap, new Rectangle(0, 0, snap.Width, snap.Height));
                    g.DrawImage(snap, dest);
                }
            }
            catch
            {
                using (var br = new SolidBrush(textMuted))
                    g.DrawString("Không kết xuất được biểu đồ", Theme.FontRegular(8.5F), br, dest);
            }
        }

        private void VeTieuDeMuc(TrangIn tv, string title)
        {
            tv.Ensure(30);
            using (var font = Theme.FontSemi(12F))
            using (var br = new SolidBrush(navyDeep))
            using (var pen = new Pen(gold, 2f))
            {
                tv.G.DrawString(title, font, br, TrangIn.Margin, tv.Y);
                tv.G.DrawLine(pen, TrangIn.Margin, tv.Y + 22, TrangIn.Margin + 72, tv.Y + 22);
            }
            tv.Advance(30);
        }

        private void VeBang(TrangIn tv, int stt, string title, DataTable dt)
        {
            tv.Ensure(78);
            VeTieuDeMuc(tv, stt.ToString("00") + "  " + (title ?? "Mục"));
            if (dt == null || dt.Columns.Count == 0 || dt.Rows.Count == 0)
            {
                tv.Ensure(24);
                using (var font = Theme.FontRegular(9F))
                using (var br = new SolidBrush(textMuted))
                    tv.G.DrawString("Không có dữ liệu trong phạm vi đã chọn.", font, br, TrangIn.Margin, tv.Y);
                tv.Advance(28);
                return;
            }

            float[] widths = DoRongCot(tv.G, dt, tv.ContentWidth);
            int headerH = 32;
            VeTieuDeCot(tv, dt, widths, headerH);
            using (var font = Theme.FontRegular(7.6F))
            {
                for (int r = 0; r < dt.Rows.Count; r++)
                {
                    int rowH = CaoDong(tv.G, dt, r, widths, font);
                    if (tv.Y + rowH > TrangIn.Bottom)
                    {
                        tv.NewPage();
                        VeTieuDeMuc(tv, (title ?? "Mục") + " (tiếp)");
                        VeTieuDeCot(tv, dt, widths, headerH);
                    }
                    int x = TrangIn.Margin;
                    Rectangle rowRect = new Rectangle(x, tv.Y, tv.ContentWidth, rowH);
                    if (r % 2 == 1)
                    {
                        using (var bg = new SolidBrush(Theme.SurfaceSoft))
                            tv.G.FillRectangle(bg, rowRect);
                    }
                    using (var br = new SolidBrush(navyDeep))
                    using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.LineLimit })
                    {
                        for (int c = 0; c < dt.Columns.Count; c++)
                        {
                            var cell = new RectangleF(x + 4, tv.Y + 3, Math.Max(8, widths[c] - 8), rowH - 4);
                            tv.G.DrawString(DinhDangGiaTri(dt.Rows[r][c], dt.Columns[c].ColumnName), font, br, cell, sf);
                            x += (int)widths[c];
                        }
                    }
                    using (var pen = new Pen(Color.FromArgb(241, 245, 249)))
                        tv.G.DrawLine(pen, TrangIn.Margin, tv.Y + rowH - 1, TrangIn.Margin + tv.ContentWidth, tv.Y + rowH - 1);
                    tv.Advance(rowH);
                }
            }
            tv.Advance(16);
        }

        private void VeTieuDeCot(TrangIn tv, DataTable dt, float[] widths, int headerH)
        {
            tv.Ensure(headerH);
            Rectangle bar = new Rectangle(TrangIn.Margin, tv.Y, tv.ContentWidth, headerH);
            using (var bg = new SolidBrush(navyMid))
                tv.G.FillRectangle(bg, bar);
            using (var font = Theme.FontMedium(7.4F))
            using (var br = new SolidBrush(Color.White))
            using (var sf = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.LineLimit })
            {
                int x = TrangIn.Margin;
                for (int c = 0; c < dt.Columns.Count; c++)
                {
                    tv.G.DrawString(dt.Columns[c].ColumnName, font, br, new RectangleF(x + 4, tv.Y + 3, Math.Max(8, widths[c] - 8), headerH - 4), sf);
                    x += (int)widths[c];
                }
            }
            tv.Advance(headerH);
        }

        private static float[] DoRongCot(Graphics g, DataTable dt, int available)
        {
            int n = dt.Columns.Count;
            float[] w = new float[n];
            using (var font = Theme.FontRegular(7.6F))
            using (var header = Theme.FontMedium(7.4F))
            {
                int sample = Math.Min(40, dt.Rows.Count);
                for (int c = 0; c < n; c++)
                {
                    float max = g.MeasureString(dt.Columns[c].ColumnName, header).Width + 14;
                    for (int r = 0; r < sample; r++)
                    {
                        string text = DinhDangGiaTri(dt.Rows[r][c], dt.Columns[c].ColumnName);
                        if (text.Length > 80) text = text.Substring(0, 80);
                        max = Math.Max(max, g.MeasureString(text, font).Width + 14);
                    }
                    w[c] = Math.Min(168F, Math.Max(46F, max));
                }
            }
            float sum = 0;
            for (int i = 0; i < n; i++) sum += w[i];
            if (sum <= 0) sum = 1;
            if (Math.Abs(sum - available) > 1f)
            {
                float scale = available / sum;
                float scaled = 0;
                for (int i = 0; i < n; i++)
                {
                    w[i] = Math.Max(28F, w[i] * scale);
                    scaled += w[i];
                }
                w[n - 1] += available - scaled;
                if (w[n - 1] < 24F) w[n - 1] = 24F;
            }
            return w;
        }

        private static int CaoDong(Graphics g, DataTable dt, int row, float[] widths, Font font)
        {
            int h = 22;
            for (int c = 0; c < dt.Columns.Count; c++)
            {
                string text = DinhDangGiaTri(dt.Rows[row][c], dt.Columns[c].ColumnName);
                if (string.IsNullOrEmpty(text)) continue;
                SizeF sz = g.MeasureString(text, font, (int)Math.Max(28, widths[c] - 8));
                int need = (int)Math.Ceiling(sz.Height) + 8;
                if (need > h) h = need;
            }
            if (h > 48) h = 48;
            return h;
        }

        private static byte[] NenJpeg(Bitmap bmp)
        {
            using (var ms = new MemoryStream())
            {
                ImageCodecInfo codec = null;
                ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
                for (int i = 0; i < codecs.Length; i++)
                {
                    if (codecs[i].FormatID == ImageFormat.Jpeg.Guid)
                    {
                        codec = codecs[i];
                        break;
                    }
                }
                if (codec == null)
                {
                    bmp.Save(ms, ImageFormat.Jpeg);
                    return ms.ToArray();
                }
                using (var ep = new EncoderParameters(1))
                {
                    ep.Param[0] = new EncoderParameter(Encoder.Quality, 82L);
                    bmp.Save(ms, codec, ep);
                }
                return ms.ToArray();
            }
        }

        private sealed class TrangIn : IDisposable
        {
            public const int W = 794;
            public const int H = 1123;
            public const int Margin = 42;
            public const int Bottom = H - 46;

            private readonly List<byte[]> _pages = new List<byte[]>();
            private readonly string _footer;
            private Bitmap _bmp;
            private Graphics _g;
            private int _y;
            private int _pageNo;

            public TrangIn(string footer)
            {
                _footer = footer ?? "";
                NewPage();
            }

            public int Y { get { return _y; } }
            public int ContentWidth { get { return W - Margin * 2; } }
            public Graphics G { get { return _g; } }

            public void NewPage()
            {
                Flush();
                _pageNo++;
                _bmp = new Bitmap(W, H, PixelFormat.Format24bppRgb);
                _g = Graphics.FromImage(_bmp);
                _g.Clear(Color.White);
                _g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                _g.SmoothingMode = SmoothingMode.AntiAlias;
                _y = Margin;
                VeChanTrang();
            }

            private void VeChanTrang()
            {
                using (var font = new Font("Segoe UI", 8F))
                using (var pen = new Pen(Color.FromArgb(226, 232, 240)))
                using (var br = new SolidBrush(Color.FromArgb(100, 116, 139)))
                {
                    _g.DrawLine(pen, Margin, H - 34, W - Margin, H - 34);
                    _g.DrawString(_footer, font, br, Margin, H - 28);
                    string pg = "Trang " + _pageNo;
                    SizeF sz = _g.MeasureString(pg, font);
                    _g.DrawString(pg, font, br, W - Margin - sz.Width, H - 28);
                }
            }

            public void Ensure(int height)
            {
                if (_y + height > Bottom) NewPage();
            }

            public void Advance(int height)
            {
                _y += height;
            }

            public List<byte[]> Finish()
            {
                Flush();
                return _pages;
            }

            private void Flush()
            {
                if (_bmp == null) return;
                _g.Dispose();
                _g = null;
                _pages.Add(NenJpeg(_bmp));
                _bmp.Dispose();
                _bmp = null;
            }

            public void Dispose()
            {
                if (_g != null) _g.Dispose();
                if (_bmp != null) _bmp.Dispose();
                _g = null;
                _bmp = null;
            }
        }

        private static class PdfAnh
        {
            public static void Luu(string path, IList<byte[]> jpegs, int imageW, int imageH)
            {
                if (jpegs == null || jpegs.Count == 0)
                    throw new InvalidOperationException("Không có trang để xuất.");

                int n = jpegs.Count;
                int objCount = 2 + n * 3;
                byte[][] bodies = new byte[objCount + 1][];

                var kids = new StringBuilder();
                for (int i = 0; i < n; i++)
                {
                    if (i > 0) kids.Append(' ');
                    kids.Append(3 + i * 3).Append(" 0 R");
                }
                bodies[1] = Encoding.ASCII.GetBytes("<< /Type /Catalog /Pages 2 0 R >>");
                bodies[2] = Encoding.ASCII.GetBytes("<< /Type /Pages /Count " + n + " /Kids [" + kids + "] >>");

                byte[] content = Encoding.ASCII.GetBytes("q\n595 0 0 842 0 0 cm\n/Im0 Do\nQ");
                for (int i = 0; i < n; i++)
                {
                    int pageObj = 3 + i * 3;
                    int contentObj = pageObj + 1;
                    int imageObj = pageObj + 2;
                    bodies[pageObj] = Encoding.ASCII.GetBytes(
                        "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Resources << /XObject << /Im0 " +
                        imageObj + " 0 R >> >> /Contents " + contentObj + " 0 R >>");
                    bodies[contentObj] = StreamObj(content);
                    bodies[imageObj] = ImageObj(jpegs[i], imageW, imageH);
                }

                using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
                {
                    byte[] header = { 0x25, 0x50, 0x44, 0x46, 0x2D, 0x31, 0x2E, 0x34, 0x0A, 0x25, 0xE2, 0xE3, 0xCF, 0xD3, 0x0A };
                    fs.Write(header, 0, header.Length);
                    long[] offsets = new long[objCount + 1];
                    for (int i = 1; i <= objCount; i++)
                    {
                        offsets[i] = fs.Position;
                        byte[] mark = Encoding.ASCII.GetBytes(i + " 0 obj\n");
                        fs.Write(mark, 0, mark.Length);
                        fs.Write(bodies[i], 0, bodies[i].Length);
                        byte[] end = Encoding.ASCII.GetBytes("\nendobj\n");
                        fs.Write(end, 0, end.Length);
                    }
                    long xref = fs.Position;
                    var xrefText = new StringBuilder();
                    xrefText.Append("xref\n0 ").Append(objCount + 1).Append("\n");
                    xrefText.Append("0000000000 65535 f \n");
                    for (int i = 1; i <= objCount; i++)
                        xrefText.Append(offsets[i].ToString("D10")).Append(" 00000 n \n");
                    xrefText.Append("trailer\n<< /Size ").Append(objCount + 1)
                        .Append(" /Root 1 0 R >>\nstartxref\n").Append(xref).Append("\n%%EOF");
                    byte[] xrefBytes = Encoding.ASCII.GetBytes(xrefText.ToString());
                    fs.Write(xrefBytes, 0, xrefBytes.Length);
                }
            }

            private static byte[] StreamObj(byte[] data)
            {
                byte[] head = Encoding.ASCII.GetBytes("<< /Length " + data.Length + " >>\nstream\n");
                byte[] tail = Encoding.ASCII.GetBytes("\nendstream");
                return Ghep(head, data, tail);
            }

            private static byte[] ImageObj(byte[] jpeg, int w, int h)
            {
                byte[] head = Encoding.ASCII.GetBytes(
                    "<< /Type /XObject /Subtype /Image /Width " + w + " /Height " + h +
                    " /ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length " + jpeg.Length + " >>\nstream\n");
                byte[] tail = Encoding.ASCII.GetBytes("\nendstream");
                return Ghep(head, jpeg, tail);
            }

            private static byte[] Ghep(byte[] a, byte[] b, byte[] c)
            {
                byte[] r = new byte[a.Length + b.Length + c.Length];
                Buffer.BlockCopy(a, 0, r, 0, a.Length);
                Buffer.BlockCopy(b, 0, r, a.Length, b.Length);
                Buffer.BlockCopy(c, 0, r, a.Length + b.Length, c.Length);
                return r;
            }
        }
