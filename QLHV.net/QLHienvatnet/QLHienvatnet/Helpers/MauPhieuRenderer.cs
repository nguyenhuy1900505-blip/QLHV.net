using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;

namespace QLHienvatnet.Helpers
{
    public static class MauPhieuRenderer
    {
        public static Dictionary<string, string> DocPayload(string jsonPayload)
        {
            var res = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(jsonPayload)) return res;

            string s = jsonPayload.Trim();
            if (s.StartsWith("{") && s.EndsWith("}"))
                s = s.Substring(1, s.Length - 2);

            var pairs = new List<string>();
            var sb = new StringBuilder();
            bool inQuotes = false;
            bool escape = false;

            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (escape)
                {
                    sb.Append(c);
                    escape = false;
                    continue;
                }
                if (c == '\\')
                {
                    sb.Append(c);
                    escape = true;
                    continue;
                }
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                    sb.Append(c);
                    continue;
                }
                if (c == ',' && !inQuotes)
                {
                    pairs.Add(sb.ToString());
                    sb.Clear();
                    continue;
                }
                sb.Append(c);
            }
            if (sb.Length > 0) pairs.Add(sb.ToString());

            foreach (var item in pairs)
            {
                int colonIdx = item.IndexOf(':');
                if (colonIdx <= 0) continue;

                string rawKey = item.Substring(0, colonIdx).Trim().Trim('"');
                string rawVal = item.Substring(colonIdx + 1).Trim();

                if (string.Equals(rawVal, "null", StringComparison.OrdinalIgnoreCase))
                {
                    rawVal = "";
                }
                else if (rawVal.StartsWith("\"") && rawVal.EndsWith("\"") && rawVal.Length >= 2)
                {
                    rawVal = rawVal.Substring(1, rawVal.Length - 2);
                }

                rawVal = rawVal
                    .Replace("\\\\", "\\")
                    .Replace("\\\"", "\"")
                    .Replace("\\n", "\n")
                    .Replace("\\r", "");

                if (!string.IsNullOrWhiteSpace(rawKey))
                    res[rawKey] = rawVal;
            }

            return res;
        }

        public static string LayGiaTri(Dictionary<string, string> d, DataRow row, params string[] keys)
        {
            if (d != null)
            {
                foreach (var k in keys)
                {
                    if (d.TryGetValue(k, out string v) && !string.IsNullOrWhiteSpace(v))
                        return v.Trim();
                }
            }
            if (row != null && row.Table != null)
            {
                foreach (var k in keys)
                {
                    if (row.Table.Columns.Contains(k) && row[k] != DBNull.Value)
                    {
                        string v = row[k] != null ? row[k].ToString().Trim() : "";
                        if (!string.IsNullOrWhiteSpace(v)) return v;
                    }
                }
            }
            return "";
        }

        private static string LayGiaTriUuTienCot(DataRow row, Dictionary<string, string> d, params string[] keys)
        {
            if (row != null && row.Table != null)
            {
                foreach (var k in keys)
                {
                    if (row.Table.Columns.Contains(k) && row[k] != DBNull.Value)
                    {
                        string v = row[k] != null ? row[k].ToString().Trim() : "";
                        if (!string.IsNullOrWhiteSpace(v)) return v;
                    }
                }
            }
            if (d != null)
            {
                foreach (var k in keys)
                {
                    if (d.TryGetValue(k, out string v) && !string.IsNullOrWhiteSpace(v))
                        return v.Trim();
                }
            }
            return "";
        }

        private static string LaySoPhieuChuan(DataRow row, Dictionary<string, string> d)
        {
            string soPhieu = LayGiaTriUuTienCot(row, d, "SoPhieu", "MaPhieuHienThi", "MaDon", "MaDonDuyet", "MaPhieu");
            if (!string.IsNullOrWhiteSpace(soPhieu)) return soPhieu;

            string id = LayGiaTriUuTienCot(row, d, "ID", "MaYeuCau");
            if (string.IsNullOrWhiteSpace(id) && row != null && row.Table != null && row.Table.Columns.Count > 0)
            {
                id = row[0] != null ? row[0].ToString().Trim() : "";
            }
            return string.IsNullOrWhiteSpace(id) ? "DD000001" : "DD" + id.PadLeft(6, '0');
        }

        private static string LayTrangThaiDuyetChuan(DataRow row, Dictionary<string, string> d)
        {
            string tt = LayGiaTriUuTienCot(row, d, "TrangThaiDuyet", "TrangThai");
            if (string.IsNullOrWhiteSpace(tt)) return "CHỜ PHÊ DUYỆT";

            string norm = tt.Trim().ToLowerInvariant();
            if (norm == "choduyet" || norm == "chờ duyệt" || norm == "pending") return "CHỜ PHÊ DUYỆT";
            if (norm == "daduyet" || norm == "đã duyệt" || norm == "approved") return "ĐÃ PHÊ DUYỆT";
            if (norm == "tuchoi" || norm == "từ chối" || norm == "rejected") return "TỪ CHỐI DUYỆT";
            return tt.ToUpperInvariant();
        }

        private static string DinhDangTienTe(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "—";
            string digits = raw.Replace(".", "").Replace(",", "").Replace("VNĐ", "").Replace("VND", "").Trim();
            if (decimal.TryParse(digits, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal val))
            {
                return val.ToString("#,##0", CultureInfo.GetCultureInfo("vi-VN")) + " VNĐ";
            }
            return raw;
        }

        private static string DinhDangQuyen(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "—";
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["BaoCao"] = "Báo cáo & Thống kê",
                ["NhatKy"] = "Nhật ký hệ thống",
                ["NhapLieu"] = "Nhập liệu nghiệp vụ",
                ["HienVat"] = "Quản lý hiện vật",
                ["NhanVien"] = "Quản lý nhân sự",
                ["PheDuyet"] = "Phê duyệt chứng từ",
                ["Kho"] = "Quản lý kho bảo quản",
                ["TrungBay"] = "Quản lý trưng bày"
            };

            string[] parts = raw.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries);
            var list = new List<string>();
            foreach (string p in parts)
            {
                string key = p.Trim();
                list.Add(map.TryGetValue(key, out string label) ? label : key);
            }
            return string.Join("  •  ", list);
        }

        private static string ChuanHoaDuongDanFile(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";
            string p = raw.Trim().Trim('"').Replace("\\\\", "\\");
            if (File.Exists(p)) return p;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string combined = Path.Combine(baseDir, p.TrimStart('\\', '/'));
            if (File.Exists(combined)) return combined;

            string fileName = Path.GetFileName(p);
            if (!string.IsNullOrWhiteSpace(fileName))
            {
                string inAnhNv = Path.Combine(baseDir, "AnhNhanVien", fileName);
                if (File.Exists(inAnhNv)) return inAnhNv;

                string inAnhHv = Path.Combine(baseDir, "AnhHienVat", fileName);
                if (File.Exists(inAnhHv)) return inAnhHv;
            }

            return p;
        }

        private static string LayAnhNhanVienTuDb(Dictionary<string, string> d, DataRow rowPhieu)
        {
            string maDoiTuong = LayGiaTri(d, rowPhieu, "MaDoiTuong", "ID", "MaNhanVien", "MaNV");
            string maNvHienThi = LayGiaTri(d, rowPhieu, "MaNhanVienHienThi", "MaNV");
            if (string.IsNullOrWhiteSpace(maDoiTuong) && string.IsNullOrWhiteSpace(maNvHienThi))
                return "";

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    var tatCaCot = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    var anhCols = new List<string>();
                    using (SqlCommand cmdC = new SqlCommand(
                        "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'NhanVien'", conn))
                    using (SqlDataReader rC = cmdC.ExecuteReader())
                    {
                        while (rC.Read())
                        {
                            string c = rC.GetString(0);
                            tatCaCot.Add(c);
                            if (c.IndexOf("Anh", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                c.IndexOf("Hinh", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                anhCols.Add(c);
                            }
                        }
                    }

                    if (anhCols.Count == 0) return "";

                    string TenCot(string c) => "[" + c.Replace("]", "]]") + "]";
                    string ChonCot(params string[] candidates)
                    {
                        foreach (string c in candidates)
                        {
                            if (tatCaCot.Contains(c)) return c;
                        }
                        return null;
                    }

                    string selectCols = string.Join(", ", anhCols.ConvertAll(TenCot));

                    string DocAnh(SqlCommand cmd)
                    {
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (!r.Read()) return "";
                            for (int i = 0; i < r.FieldCount; i++)
                            {
                                string v = r[i] != DBNull.Value ? r[i].ToString().Trim() : "";
                                if (!string.IsNullOrWhiteSpace(v)) return v;
                            }
                        }
                        return "";
                    }

                    if (!string.IsNullOrWhiteSpace(maDoiTuong) && int.TryParse(maDoiTuong, out int idInt))
                    {
                        // Schema dùng MaNhanVien, không phải ID; chọn theo cột có thật trong DB.
                        string keyCol = ChonCot("MaNhanVien", "MaNV", "ID");
                        if (keyCol != null)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                $"SELECT TOP 1 {selectCols} FROM [NhanVien] WHERE {TenCot(keyCol)} = @Id", conn))
                            {
                                cmd.Parameters.AddWithValue("@Id", idInt);
                                string ketQua = DocAnh(cmd);
                                if (!string.IsNullOrWhiteSpace(ketQua)) return ketQua;
                            }
                        }
                    }

                    string maTheoChuoi = string.IsNullOrWhiteSpace(maNvHienThi) ? maDoiTuong : maNvHienThi;
                    if (!string.IsNullOrWhiteSpace(maTheoChuoi))
                    {
                        foreach (var keyCol in new[] { "MaNhanVienHienThi", "MaNV", "MaNhanVien", "ID" })
                        {
                            if (!tatCaCot.Contains(keyCol)) continue;
                            using (SqlCommand cmd = new SqlCommand(
                                $"SELECT TOP 1 {selectCols} FROM [NhanVien] WHERE {TenCot(keyCol)} = @Ma", conn))
                            {
                                cmd.Parameters.AddWithValue("@Ma", maTheoChuoi);
                                string ketQua = DocAnh(cmd);
                                if (!string.IsNullOrWhiteSpace(ketQua)) return ketQua;
                            }
                        }
                    }
                }
            }
            catch
            {
                // Bỏ qua nếu lỗi DB
            }

            return "";
        }

        public static string LayDuongDanAnh(DataRow rowPhieu)
        {
            var d = DocPayload(LayGiaTri(null, rowPhieu, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string bang = LayGiaTri(d, rowPhieu, "BangDuLieu", "PhanHe").ToUpperInvariant();
            string loaiDon = LayGiaTri(d, rowPhieu, "LoaiDon");

            bool isNv = (bang == "NHANVIEN" || loaiDon.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0);
            string raw = isNv
                ? LayGiaTri(d, rowPhieu, "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh")
                : LayGiaTri(d, rowPhieu, "AnhHienVat", "HinhAnh", "AnhDaiDien", "Anh");

            string resolved = ChuanHoaDuongDanFile(raw);
            if (!string.IsNullOrWhiteSpace(resolved) && File.Exists(resolved))
                return resolved;

            if (isNv)
            {
                string dbPath = LayAnhNhanVienTuDb(d, rowPhieu);
                string resolvedDb = ChuanHoaDuongDanFile(dbPath);
                if (!string.IsNullOrWhiteSpace(resolvedDb) && File.Exists(resolvedDb))
                    return resolvedDb;
            }

            return resolved;
        }

        public static Image TaiAnhAnToan(string rawPath)
        {
            string p = ChuanHoaDuongDanFile(rawPath);
            if (string.IsNullOrWhiteSpace(p) || !File.Exists(p)) return null;

            try
            {
                using (var fs = new FileStream(p, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (var img = Image.FromStream(fs))
                {
                    return new Bitmap(img);
                }
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Cắt/căn chỉnh ảnh theo đúng tỷ lệ 4:6 (rộng 4, cao 6) với chất lượng cao.
        /// </summary>
        private static Bitmap DinhDangAnh4x6(Image src, int width4x6 = 240, int height4x6 = 360)
        {
            Bitmap dst = new Bitmap(width4x6, height4x6);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.Clear(Color.White);

                float targetRatio = (float)width4x6 / height4x6; // 2:3 (4x6)
                float srcRatio = (float)src.Width / src.Height;

                RectangleF srcRect;
                if (srcRatio > targetRatio)
                {
                    float cropW = src.Height * targetRatio;
                    float cropX = (src.Width - cropW) / 2f;
                    srcRect = new RectangleF(cropX, 0f, cropW, src.Height);
                }
                else
                {
                    float cropH = src.Width / targetRatio;
                    float cropY = (src.Height - cropH) / 2f;
                    srcRect = new RectangleF(0f, cropY, src.Width, cropH);
                }

                g.DrawImage(src, new RectangleF(0, 0, width4x6, height4x6), srcRect, GraphicsUnit.Pixel);
            }
            return dst;
        }

        private static string TaoDataUriAnh4x6Base64(DataRow rowPhieu)
        {
            using (Image rawImg = TaiAnhAnToan(LayDuongDanAnh(rowPhieu)))
            {
                if (rawImg == null) return "";

                using (Bitmap img4x6 = DinhDangAnh4x6(rawImg, 240, 360))
                using (var ms = new MemoryStream())
                {
                    img4x6.Save(ms, ImageFormat.Jpeg);
                    return "data:image/jpeg;base64," + Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        private static string RenderKhungAnh4x6Html(string anhSrc, string altText)
        {
            if (!string.IsNullOrWhiteSpace(anhSrc))
            {
                return $"<div class='photo-frame-4x6'><img src='{anhSrc}' alt='{System.Net.WebUtility.HtmlEncode(altText)}'/></div>";
            }
            return "<div class='photo-frame-4x6 photo-missing'><span class='cross-mark'>✕</span></div>";
        }

        public static string TaoHtmlPhieu(DataRow rowPhieu)
        {
            var d = DocPayload(LayGiaTri(null, rowPhieu, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string bang = LayGiaTri(d, rowPhieu, "BangDuLieu", "PhanHe").ToUpperInvariant();
            string loaiDon = LayGiaTri(d, rowPhieu, "LoaiDon");

            if (bang == "NHANVIEN" || loaiDon.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0)
                return TaoHtmlDonNhanSu(rowPhieu, d);

            if (bang == "HIENVAT" || bang == "LOAIHIENVAT" || bang == "PHONGTRUNGBAY" ||
                bang == "KHOHIENVAT" || bang == "PHIEUNHAP" ||
                loaiDon.IndexOf("HienVat", StringComparison.OrdinalIgnoreCase) >= 0)
                return TaoHtmlDangKyHienVat(rowPhieu, d);

            return TaoHtmlMacDinh(rowPhieu, d);
        }

        private static string H(string s) => System.Net.WebUtility.HtmlEncode(string.IsNullOrWhiteSpace(s) ? "—" : s);
        private static string HRawEmpty(string s) => System.Net.WebUtility.HtmlEncode(s ?? "");

        private static string LayMauBadge(string trangThai, out string textHienThi)
        {
            string t = (trangThai ?? "").Trim().ToLowerInvariant();
            if (t.Contains("đã phê duyệt") || t.Contains("daduyet") || t.Contains("đã duyệt") || t.Contains("approved"))
            {
                textHienThi = "ĐÃ PHÊ DUYỆT";
                return "background:#dcfce7;color:#166534;border:1px solid #86efac;";
            }
            if (t.Contains("từ chối") || t.Contains("tuchoi") || t.Contains("reject"))
            {
                textHienThi = "TỪ CHỐI DUYỆT";
                return "background:#fee2e2;color:#991b1b;border:1px solid #fca5a5;";
            }
            textHienThi = string.IsNullOrWhiteSpace(trangThai) ? "CHỜ PHÊ DUYỆT" : trangThai.ToUpperInvariant();
            return "background:#fef9c3;color:#854d0e;border:1px solid #fde047;";
        }

        private static string LayMoTaHanhDong(string hanhDong)
        {
            switch ((hanhDong ?? "").Trim().ToUpperInvariant())
            {
                case "THEM": return "THÊM MỚI HỒ SƠ";
                case "SUA": return "CẬP NHẬT HỒ SƠ";
                case "XOA": return "ĐỀ NGHỊ HỦY / XÓA";
                default: return string.IsNullOrWhiteSpace(hanhDong) ? "ĐỀ NGHỊ PHÊ DUYỆT" : hanhDong.ToUpperInvariant();
            }
        }

        private static string LayBaseCss()
        {
            return @"
<style>
@page { size: A4; margin: 12mm; }
* { box-sizing: border-box; }
body {
    font-family: 'Segoe UI', Roboto, Arial, sans-serif;
    font-size: 12px;
    line-height: 1.45;
    color: #0f172a;
    background: #e9eef5;
    margin: 0;
    padding: 16px;
}
.sheet {
    max-width: 900px;
    margin: 0 auto;
    background: #ffffff;
    border: 1px solid #cbd5e1;
    border-radius: 8px;
    box-shadow: 0 10px 28px rgba(15, 23, 42, 0.09);
    overflow: hidden;
}
.banner {
    background: linear-gradient(135deg, #0f172a 0%, #1e3a5f 100%);
    color: #ffffff;
    padding: 16px 22px;
    display: flex;
    justify-content: space-between;
    align-items: center;
    border-bottom: 3.5px solid #c6a263;
}
.banner-sub {
    font-size: 10px;
    letter-spacing: 0.9px;
    text-transform: uppercase;
    color: #e6c78b;
    font-weight: 700;
    margin-bottom: 3px;
}
.banner-title {
    font-size: 16.5px;
    font-weight: 700;
    margin: 0;
    letter-spacing: 0.2px;
}
.banner-right { text-align: right; }
.badge {
    display: inline-block;
    padding: 4px 12px;
    border-radius: 999px;
    font-size: 10.5px;
    font-weight: 700;
    letter-spacing: 0.4px;
}
.doc-code {
    margin-top: 6px;
    font-size: 11.5px;
    color: #cbd5e1;
}
.doc-code b { color: #ffffff; font-size: 12.5px; }
.content { padding: 16px 22px 20px 22px; }
.meta-strip {
    display: flex;
    flex-wrap: wrap;
    justify-content: space-between;
    gap: 8px 18px;
    background: #f8fafc;
    border: 1px solid #dbe3ee;
    border-left: 4px solid #1e3a5f;
    border-radius: 6px;
    padding: 9px 14px;
    margin-bottom: 14px;
    font-size: 11.5px;
    color: #334155;
}
.meta-item b { color: #0f172a; }
.section-hd {
    font-size: 11.5px;
    font-weight: 700;
    text-transform: uppercase;
    letter-spacing: 0.5px;
    color: #1e3a5f;
    margin: 14px 0 7px 0;
    padding: 5px 10px;
    background: #f1f5f9;
    border-left: 3.5px solid #c6a263;
    border-radius: 0 4px 4px 0;
}
.section-hd:first-child { margin-top: 0; }
table.form-grid {
    width: 100%;
    border-collapse: collapse;
    margin-bottom: 12px;
    font-size: 11.5px;
}
table.form-grid th,
table.form-grid td {
    border: 1px solid #cbd5e1;
    padding: 7px 10px;
    vertical-align: middle;
}
table.form-grid td.lbl {
    width: 16%;
    background: #f8fafc;
    color: #475569;
    font-weight: 600;
    white-space: nowrap;
}
table.form-grid td.val {
    width: 24%;
    color: #0f172a;
    font-weight: 500;
}
table.form-grid td.val-wide {
    width: 34%;
    color: #0f172a;
    font-weight: 500;
}
.photo-cell {
    width: 132px;
    text-align: center;
    background: #f8fafc;
    vertical-align: middle !important;
    padding: 8px !important;
}
.photo-title {
    font-size: 10px;
    font-weight: 700;
    color: #1e3a5f;
    margin-bottom: 6px;
    text-transform: uppercase;
    letter-spacing: 0.4px;
}
.photo-frame-4x6 {
    width: 96px;
    height: 144px;
    margin: 0 auto;
    border: 1px solid #94a3b8;
    border-radius: 4px;
    background: #ffffff;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
}
.photo-frame-4x6 img {
    width: 96px;
    height: 144px;
    display: block;
    object-fit: cover;
}
.photo-missing {
    background: #f1f5f9;
    border-style: dashed;
}
.cross-mark {
    font-size: 30px;
    font-weight: 700;
    color: #991b1b;
    line-height: 1;
}
.salary-tag {
    color: #0f766e;
    font-weight: 700;
    font-size: 12px;
}
.note-box {
    background: #f8fafc;
    border: 1px solid #cbd5e1;
    border-radius: 6px;
    padding: 9px 12px;
    font-size: 11.5px;
    color: #1e293b;
    min-height: 42px;
    margin-bottom: 14px;
}
table.sign-table {
    width: 100%;
    border-collapse: collapse;
    margin-top: 12px;
}
table.sign-table td {
    border: 1px solid #cbd5e1;
    background: #fcfdff;
    text-align: center;
    padding: 10px 8px;
    vertical-align: top;
}
.sign-date {
    font-size: 10.5px;
    font-style: italic;
    color: #64748b;
    margin-bottom: 3px;
}
.sign-role {
    font-size: 11px;
    font-weight: 700;
    color: #0f172a;
}
.sign-hint {
    font-size: 10px;
    color: #64748b;
    margin-top: 2px;
}
.sign-space { height: 52px; }
.sign-line {
    width: 72%;
    margin: 0 auto;
    border-top: 1px solid #94a3b8;
    padding-top: 4px;
    font-size: 10px;
    color: #64748b;
}
.doc-footer {
    margin-top: 12px;
    padding-top: 8px;
    border-top: 1px dashed #cbd5e1;
    display: flex;
    justify-content: space-between;
    font-size: 10px;
    color: #64748b;
}
@media print {
    body { background: #ffffff; padding: 0; }
    .sheet { box-shadow: none; border: none; border-radius: 0; max-width: 100%; }
}
</style>";
        }

        private static string TaoHtmlDonNhanSu(DataRow row, Dictionary<string, string> d)
        {
            string soPhieu = LaySoPhieuChuan(row, d);
            string trangThaiDuyet = LayTrangThaiDuyetChuan(row, d);
            string nguoiLap = LayGiaTriUuTienCot(row, d, "NguoiLap", "NguoiTao", "NguoiGui");
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = "Cán bộ lập đề xuất";
            string ngayLap = LayGiaTriUuTienCot(row, d, "NgayLap", "NgayTao", "NgayGui");
            string hanhDong = LayMoTaHanhDong(LayGiaTriUuTienCot(row, d, "HanhDong", "ThaoTac"));

            string maNv = LayGiaTri(d, row, "MaNhanVienHienThi", "MaNhanVien", "MaNV", "MaDoiTuong");
            string hoTen = LayGiaTri(d, row, "HoTen", "TenNhanVien");
            string ngaySinh = LayGiaTri(d, row, "NgaySinh");
            string gioiTinh = LayGiaTri(d, row, "GioiTinh");
            string cccd = LayGiaTri(d, row, "CCCD", "CMND");
            string ngayCap = LayGiaTri(d, row, "NgayCapCCCD", "NgayCap");
            string noiCap = LayGiaTri(d, row, "NoiCapCCCD", "NoiCap");
            string dienThoai = LayGiaTri(d, row, "DienThoai", "SoDienThoai");
            string email = LayGiaTri(d, row, "Email");
            string diaChi = LayGiaTri(d, row, "DiaChi");
            string phongBan = LayGiaTri(d, row, "PhongBan", "TenPhongBan", "MaPhongBan");
            string chucVu = LayGiaTri(d, row, "ChucVu", "TenChucVu", "MaChucVu");
            string ngayVaoLam = LayGiaTri(d, row, "NgayVaoLam");
            string loaiHd = LayGiaTri(d, row, "LoaiHopDong");
            string luong = DinhDangTienTe(LayGiaTri(d, row, "Luong"));
            string trangThaiNv = d.TryGetValue("TrangThai", out string ttNv) ? ttNv : "";
            string ghiChu = LayGiaTri(d, row, "GhiChu");
            string quyen = DinhDangQuyen(LayGiaTri(d, row, "QuyenChucNang"));
            string tenDn = LayGiaTri(d, row, "TenDangNhap");
            string vaiTro = LayGiaTri(d, row, "VaiTro");

            string anhSrc = TaoDataUriAnh4x6Base64(row);
            string badgeCss = LayMauBadge(trangThaiDuyet, out string badgeText);

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset='utf-8'>");
            sb.Append(LayBaseCss());
            sb.Append("</head><body><div class='sheet'>");

            sb.Append("<div class='banner'><div>");
            sb.Append("<div class='banner-sub'>Bảo tàng lưu trữ • Hệ thống quản trị nhân sự</div>");
            sb.Append($"<h1 class='banner-title'>PHIẾU ĐỀ XUẤT &amp; DUYỆT NHÂN SỰ ({H(hanhDong)})</h1>");
            sb.Append("</div><div class='banner-right'>");
            sb.Append($"<span class='badge' style='{badgeCss}'>{H(badgeText)}</span>");
            sb.Append($"<div class='doc-code'>Số phiếu: <b>{H(soPhieu)}</b></div>");
            sb.Append("</div></div>");

            sb.Append("<div class='content'>");
            sb.Append("<div class='meta-strip'>");
            sb.Append($"<div class='meta-item'><b>Người lập phiếu:</b> {H(nguoiLap)}</div>");
            sb.Append($"<div class='meta-item'><b>Ngày lập:</b> {H(ngayLap)}</div>");
            sb.Append("<div class='meta-item'><b>Phân hệ:</b> Hồ sơ nhân sự</div>");
            sb.Append("</div>");

            sb.Append("<div class='section-hd'>I. Thông tin cá nhân &amp; định danh</div>");
            sb.Append("<table class='form-grid'><tr>");
            sb.Append($"<td class='lbl'>Mã nhân viên</td><td class='val'><b>{H(maNv)}</b></td>");
            sb.Append($"<td class='lbl'>Họ và tên</td><td class='val'><b>{H(hoTen)}</b></td>");
            sb.Append("<td class='photo-cell' rowspan='5'><div class='photo-title'>Ảnh 4×6</div>");
            sb.Append(RenderKhungAnh4x6Html(anhSrc, "Ảnh nhân viên"));
            sb.Append("</td></tr>");

            sb.Append($"<tr><td class='lbl'>Ngày sinh</td><td class='val'>{H(ngaySinh)}</td><td class='lbl'>Giới tính</td><td class='val'>{H(gioiTinh)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Số CCCD</td><td class='val'>{H(cccd)}</td><td class='lbl'>Ngày cấp</td><td class='val'>{H(ngayCap)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Nơi cấp</td><td class='val'>{H(noiCap)}</td><td class='lbl'>Điện thoại</td><td class='val'>{H(dienThoai)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Email</td><td class='val'>{H(email)}</td><td class='lbl'>Tình trạng NV</td><td class='val'>{H(trangThaiNv)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Địa chỉ</td><td colspan='4'>{H(diaChi)}</td></tr>");
            sb.Append("</table>");

            sb.Append("<div class='section-hd'>II. Vị trí công tác, chế độ &amp; phân quyền</div>");
            sb.Append("<table class='form-grid'>");
            sb.Append($"<tr><td class='lbl'>Phòng ban</td><td class='val-wide'>{H(phongBan)}</td><td class='lbl'>Chức vụ</td><td class='val-wide'>{H(chucVu)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Ngày vào làm</td><td class='val-wide'>{H(ngayVaoLam)}</td><td class='lbl'>Loại hợp đồng</td><td class='val-wide'>{H(loaiHd)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Mức lương</td><td class='val-wide'><span class='salary-tag'>{H(luong)}</span></td><td class='lbl'>Tài khoản</td><td class='val-wide'><b>{H(tenDn)}</b> {(string.IsNullOrWhiteSpace(vaiTro) ? "" : $"({H(vaiTro)})")}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Quyền chức năng</td><td colspan='3'>{H(quyen)}</td></tr>");
            sb.Append("</table>");

            sb.Append("<div class='section-hd'>III. Ghi chú &amp; ý kiến đề xuất</div>");
            sb.Append($"<div class='note-box'>{HRawEmpty(string.IsNullOrWhiteSpace(ghiChu) ? "Không có ghi chú bổ sung." : ghiChu).Replace("\n", "<br>")}</div>");

            sb.Append(@"<table class='sign-table'><tr>
<td style='width:25%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>NGƯỜI LẬP PHIẾU</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Xác nhận lập phiếu</div></td>
<td style='width:25%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>NHÂN SỰ - HÀNH CHÍNH</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Kiểm tra hồ sơ</div></td>
<td style='width:25%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>TÀI CHÍNH - KẾ TOÁN</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Đối chiếu chế độ</div></td>
<td style='width:25%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>BAN LÃNH ĐẠO</div><div class='sign-hint'>(Ký duyệt, đóng dấu)</div><div class='sign-space'></div><div class='sign-line'>Phê duyệt hồ sơ</div></td>
</tr></table>");

            sb.Append($"<div class='doc-footer'><span>Biểu mẫu nội bộ • Bảo tàng Lưu trữ</span><span>In lúc: {DateTime.Now:dd/MM/yyyy HH:mm}</span></div>");
            sb.Append("</div></div></body></html>");
            return sb.ToString();
        }

        private static string TaoHtmlDangKyHienVat(DataRow row, Dictionary<string, string> d)
        {
            string soPhieu = LaySoPhieuChuan(row, d);
            string trangThaiDuyet = LayTrangThaiDuyetChuan(row, d);
            string nguoiDangKy = LayGiaTriUuTienCot(row, d, "NguoiLap", "NguoiTao", "NguoiGui");
            if (string.IsNullOrWhiteSpace(nguoiDangKy)) nguoiDangKy = "Cán bộ kiểm kê";
            string thoiGianDk = LayGiaTriUuTienCot(row, d, "NgayLap", "NgayTao", "NgayGui");

            string soDangKy = LayGiaTri(d, row, "SoDangKy", "MaHienVat", "MaHV");
            string soChatLieu = LayGiaTri(d, row, "SoChatLieu", "MaLoaiHienVat", "MaLoai");
            string tenHienVat = LayGiaTri(d, row, "TenHienVat", "TenHV", "TieuDe");
            string tomTat = LayGiaTri(d, row, "TomTatNoiDung", "MoTa", "NoiDung");
            string nguonGoc = LayGiaTri(d, row, "NguonGoc", "XuatXu");
            string thoiGianSuuTam = LayGiaTri(d, row, "ThoiGianSuuTam", "NgayNhap");
            string taiLieuKem = LayGiaTri(d, row, "TaiLieuKemTheo", "HoSoKemTheo");
            string dvKiemKe = LayGiaTri(d, row, "DonViKiemKe", "SoLuong", "SoLuongKiemKe");
            string slBaoQuan = LayGiaTri(d, row, "SoLuongBaoQuan", "SoLuong");
            string chatLieuKyThuat = LayGiaTri(d, row, "ChatLieuKyThuat", "ChatLieu", "KyThuatCheTac");
            string dacDiem = LayGiaTri(d, row, "DacDiem", "DacDiemNhanDang");
            string thoiGianSanXuat = LayGiaTri(d, row, "ThoiGianSanXuat", "NienDai");
            string noiSanXuat = LayGiaTri(d, row, "NoiSanXuat", "DiaDiemSanXuat");
            string kichThuocTrongLuong = LayGiaTri(d, row, "KichThuocTrongLuong", "KichThuoc", "TrongLuong");
            string tinhTrang = LayGiaTri(d, row, "TinhTrang", "TinhTrangBaoQuan");
            string suuTapViTri = LayGiaTri(d, row, "SuuTap", "ViTri", "PhongTrungBay", "KhoHienVat");
            string ghiChu = LayGiaTri(d, row, "GhiChu");

            string anhSrc = TaoDataUriAnh4x6Base64(row);
            string badgeCss = LayMauBadge(trangThaiDuyet, out string badgeText);

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset='utf-8'>");
            sb.Append(LayBaseCss());
            sb.Append("</head><body><div class='sheet'>");

            sb.Append("<div class='banner'><div>");
            sb.Append("<div class='banner-sub'>Bảo tàng lưu trữ • TCVN ISO 9001:2015</div>");
            sb.Append("<h1 class='banner-title'>PHIẾU ĐĂNG KÝ &amp; KIỂM KÊ HIỆN VẬT</h1>");
            sb.Append("</div><div class='banner-right'>");
            sb.Append($"<span class='badge' style='{badgeCss}'>{H(badgeText)}</span>");
            sb.Append($"<div class='doc-code'>Số phiếu: <b>{H(soPhieu)}</b></div>");
            sb.Append("</div></div>");

            sb.Append("<div class='content'>");
            sb.Append("<div class='meta-strip'>");
            sb.Append($"<div class='meta-item'><b>Người đăng ký:</b> {H(nguoiDangKy)}</div>");
            sb.Append($"<div class='meta-item'><b>Thời gian ĐK:</b> {H(thoiGianDk)}</div>");
            sb.Append($"<div class='meta-item'><b>Số ĐK:</b> <b>{H(soDangKy)}</b></div>");
            sb.Append($"<div class='meta-item'><b>Số chất liệu:</b> <b>{H(soChatLieu)}</b></div>");
            sb.Append("</div>");

            sb.Append("<div class='section-hd'>I. Nhận diện &amp; hình ảnh tư liệu hiện vật</div>");
            sb.Append("<table class='form-grid'><tr>");
            sb.Append($"<td class='lbl'>Tên hiện vật</td><td class='val'><b>{H(tenHienVat)}</b></td>");
            sb.Append($"<td class='lbl'>Sưu tập / Vị trí</td><td class='val'>{H(suuTapViTri)}</td>");
            sb.Append("<td class='photo-cell' rowspan='5'><div class='photo-title'>Ảnh 4×6</div>");
            sb.Append(RenderKhungAnh4x6Html(anhSrc, "Ảnh hiện vật"));
            sb.Append("</td></tr>");

            sb.Append($"<tr><td class='lbl'>Nguồn gốc</td><td class='val'>{H(nguonGoc)}</td><td class='lbl'>Thời gian sưu tầm</td><td class='val'>{H(thoiGianSuuTam)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>ĐV kiểm kê</td><td class='val'>{H(dvKiemKe)}</td><td class='lbl'>SL bảo quản</td><td class='val'>{H(slBaoQuan)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Tình trạng</td><td class='val'>{H(tinhTrang)}</td><td class='lbl'>Tài liệu kèm theo</td><td class='val'>{H(taiLieuKem)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Tóm tắt nội dung</td><td colspan='3'>{HRawEmpty(tomTat).Replace("\n", "<br>")}</td></tr>");
            sb.Append("</table>");

            sb.Append("<div class='section-hd'>II. Đặc điểm kỹ thuật &amp; xuất xứ</div>");
            sb.Append("<table class='form-grid'>");
            sb.Append($"<tr><td class='lbl'>Chất liệu, kỹ thuật</td><td class='val-wide'>{H(chatLieuKyThuat)}</td><td class='lbl'>Đặc điểm nhận dạng</td><td class='val-wide'>{H(dacDiem)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Thời gian SX</td><td class='val-wide'>{H(thoiGianSanXuat)}</td><td class='lbl'>Nơi sản xuất</td><td class='val-wide'>{H(noiSanXuat)}</td></tr>");
            sb.Append($"<tr><td class='lbl'>Kích thước, TL</td><td colspan='3'>{H(kichThuocTrongLuong)}</td></tr>");
            sb.Append("</table>");

            sb.Append("<div class='section-hd'>III. Ghi chú bảo quản</div>");
            sb.Append($"<div class='note-box'>{HRawEmpty(string.IsNullOrWhiteSpace(ghiChu) ? "Không có ghi chú bổ sung." : ghiChu).Replace("\n", "<br>")}</div>");

            sb.Append(@"<table class='sign-table'><tr>
<td style='width:33.3%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>NGƯỜI ĐĂNG KÝ</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Xác nhận đăng ký</div></td>
<td style='width:33.3%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>TRƯỞNG PHÒNG KIỂM KÊ - BẢO QUẢN</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Thẩm định hiện vật</div></td>
<td style='width:33.3%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>GIÁM ĐỐC / CẤP PHÊ DUYỆT</div><div class='sign-hint'>(Ký duyệt, đóng dấu)</div><div class='sign-space'></div><div class='sign-line'>Phê duyệt nhập kho</div></td>
</tr></table>");

            sb.Append($"<div class='doc-footer'><span>TCVN ISO 9001:2015 • Bảo tàng Lưu trữ</span><span>In lúc: {DateTime.Now:dd/MM/yyyy HH:mm}</span></div>");
            sb.Append("</div></div></body></html>");
            return sb.ToString();
        }

        private static string TaoHtmlMacDinh(DataRow row, Dictionary<string, string> d)
        {
            string soPhieu = LaySoPhieuChuan(row, d);
            string tieuDe = LayGiaTri(d, row, "TieuDe", "LoaiDon");
            string noiDung = LayGiaTri(d, row, "NoiDung");
            string trangThaiDuyet = LayTrangThaiDuyetChuan(row, d);
            string nguoiLap = LayGiaTriUuTienCot(row, d, "NguoiLap", "NguoiTao", "NguoiGui");
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = "Cán bộ lập phiếu";
            string ngayLap = LayGiaTriUuTienCot(row, d, "NgayLap", "NgayTao", "NgayGui");
            string badgeCss = LayMauBadge(trangThaiDuyet, out string badgeText);

            var sb = new StringBuilder();
            sb.Append("<!DOCTYPE html><html><head><meta charset='utf-8'>");
            sb.Append(LayBaseCss());
            sb.Append("</head><body><div class='sheet'>");

            sb.Append("<div class='banner'><div>");
            sb.Append("<div class='banner-sub'>Bảo tàng lưu trữ • Hệ thống phê duyệt</div>");
            sb.Append("<h1 class='banner-title'>CHỨNG TỪ ĐỀ NGHỊ PHÊ DUYỆT</h1>");
            sb.Append("</div><div class='banner-right'>");
            sb.Append($"<span class='badge' style='{badgeCss}'>{H(badgeText)}</span>");
            sb.Append($"<div class='doc-code'>Số phiếu: <b>{H(soPhieu)}</b></div>");
            sb.Append("</div></div>");

            sb.Append("<div class='content'>");
            sb.Append("<div class='meta-strip'>");
            sb.Append($"<div class='meta-item'><b>Tiêu đề:</b> {H(tieuDe)}</div>");
            sb.Append($"<div class='meta-item'><b>Người lập:</b> {H(nguoiLap)}</div>");
            sb.Append($"<div class='meta-item'><b>Ngày lập:</b> {H(ngayLap)}</div>");
            sb.Append("</div>");

            sb.Append("<div class='section-hd'>I. Nội dung đề nghị</div>");
            sb.Append($"<div class='note-box'>{HRawEmpty(noiDung).Replace("\n", "<br>")}</div>");

            sb.Append("<div class='section-hd'>II. Chi tiết dữ liệu</div>");
            sb.Append("<table class='form-grid'><tr><th style='width:30%;background:#f1f5f9;'>Trường thông tin</th><th style='background:#f1f5f9;'>Giá trị</th></tr>");
            foreach (var kv in d)
            {
                sb.Append($"<tr><td class='lbl'>{H(kv.Key)}</td><td>{HRawEmpty(kv.Value).Replace("\n", "<br>")}</td></tr>");
            }
            sb.Append("</table>");

            sb.Append(@"<table class='sign-table'><tr>
<td style='width:33.3%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>NGƯỜI LẬP PHIẾU</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Người lập</div></td>
<td style='width:33.3%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>NGƯỜI KIỂM SOÁT</div><div class='sign-hint'>(Ký, ghi rõ họ tên)</div><div class='sign-space'></div><div class='sign-line'>Kiểm soát</div></td>
<td style='width:33.3%'><div class='sign-date'>Ngày ...../...../20......</div><div class='sign-role'>CẤP PHÊ DUYỆT</div><div class='sign-hint'>(Ký duyệt, đóng dấu)</div><div class='sign-space'></div><div class='sign-line'>Phê duyệt</div></td>
</tr></table>");

            sb.Append($"<div class='doc-footer'><span>Hệ thống chứng từ • Bảo tàng Lưu trữ</span><span>In lúc: {DateTime.Now:dd/MM/yyyy HH:mm}</span></div>");
            sb.Append("</div></div></body></html>");
            return sb.ToString();
        }

        public static string TaoVanBanIn(DataRow rowPhieu)
        {
            var d = DocPayload(LayGiaTri(null, rowPhieu, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string bang = LayGiaTri(d, rowPhieu, "BangDuLieu", "PhanHe").ToUpperInvariant();
            string loaiDon = LayGiaTri(d, rowPhieu, "LoaiDon");
            string soPhieu = LaySoPhieuChuan(rowPhieu, d);
            string trangThai = LayTrangThaiDuyetChuan(rowPhieu, d);

            var sb = new StringBuilder();
            if (bang == "NHANVIEN" || loaiDon.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                sb.AppendLine("BẢO TÀNG LƯU TRỮ - PHIẾU ĐỀ XUẤT & DUYỆT NHÂN SỰ");
                sb.AppendLine($"Số phiếu: {soPhieu} | Trạng thái: {trangThai}");
                sb.AppendLine(new string('-', 62));
                sb.AppendLine($"Mã NV: {LayGiaTri(d, rowPhieu, "MaNhanVienHienThi", "MaNhanVien", "MaNV", "MaDoiTuong")}");
                sb.AppendLine($"Họ và tên: {LayGiaTri(d, rowPhieu, "HoTen", "TenNhanVien")}");
                sb.AppendLine($"Ngày sinh: {LayGiaTri(d, rowPhieu, "NgaySinh")} | Giới tính: {LayGiaTri(d, rowPhieu, "GioiTinh")}");
                sb.AppendLine($"CCCD: {LayGiaTri(d, rowPhieu, "CCCD")} | Ngày cấp: {LayGiaTri(d, rowPhieu, "NgayCapCCCD")} | Nơi cấp: {LayGiaTri(d, rowPhieu, "NoiCapCCCD")}");
                sb.AppendLine($"Phòng ban: {LayGiaTri(d, rowPhieu, "PhongBan", "TenPhongBan", "MaPhongBan")} | Chức vụ: {LayGiaTri(d, rowPhieu, "ChucVu", "TenChucVu", "MaChucVu")}");
                sb.AppendLine($"Điện thoại: {LayGiaTri(d, rowPhieu, "DienThoai")} | Email: {LayGiaTri(d, rowPhieu, "Email")}");
                sb.AppendLine($"Địa chỉ: {LayGiaTri(d, rowPhieu, "DiaChi")}");
                sb.AppendLine($"Ngày vào làm: {LayGiaTri(d, rowPhieu, "NgayVaoLam")} | Loại HĐ: {LayGiaTri(d, rowPhieu, "LoaiHopDong")} | Lương: {DinhDangTienTe(LayGiaTri(d, rowPhieu, "Luong"))}");
                sb.AppendLine($"Quyền chức năng: {DinhDangQuyen(LayGiaTri(d, rowPhieu, "QuyenChucNang"))}");
                sb.AppendLine($"Ghi chú: {LayGiaTri(d, rowPhieu, "GhiChu")}");
            }
            else if (bang == "HIENVAT" || bang == "LOAIHIENVAT" || bang == "PHONGTRUNGBAY" ||
                     bang == "KHOHIENVAT" || bang == "PHIEUNHAP" ||
                     loaiDon.IndexOf("HienVat", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                sb.AppendLine("BẢO TÀNG LƯU TRỮ - ĐĂNG KÝ HIỆN VẬT MỚI (TCVN ISO 9001:2015)");
                sb.AppendLine($"Số phiếu: {soPhieu} | Trạng thái: {trangThai}");
                sb.AppendLine(new string('-', 62));
                sb.AppendLine($"Số đăng ký: {LayGiaTri(d, rowPhieu, "SoDangKy", "MaHienVat", "MaHV")}");
                sb.AppendLine($"Số chất liệu: {LayGiaTri(d, rowPhieu, "SoChatLieu", "MaLoaiHienVat", "MaLoai")}");
                sb.AppendLine($"Tên hiện vật: {LayGiaTri(d, rowPhieu, "TenHienVat", "TenHV", "TieuDe")}");
                sb.AppendLine($"Tóm tắt nội dung: {LayGiaTri(d, rowPhieu, "TomTatNoiDung", "MoTa", "NoiDung")}");
                sb.AppendLine($"Nguồn gốc: {LayGiaTri(d, rowPhieu, "NguonGoc")} | Thời gian sưu tầm: {LayGiaTri(d, rowPhieu, "ThoiGianSuuTam")}");
                sb.AppendLine($"Tài liệu kèm theo: {LayGiaTri(d, rowPhieu, "TaiLieuKemTheo")}");
                sb.AppendLine($"ĐV kiểm kê: {LayGiaTri(d, rowPhieu, "DonViKiemKe")} | SL bảo quản: {LayGiaTri(d, rowPhieu, "SoLuongBaoQuan", "SoLuong")}");
                sb.AppendLine($"Chất liệu & kỹ thuật SX: {LayGiaTri(d, rowPhieu, "ChatLieuKyThuat", "ChatLieu", "KyThuatCheTac")}");
                sb.AppendLine($"Đặc điểm: {LayGiaTri(d, rowPhieu, "DacDiem")}");
                sb.AppendLine($"Thời gian SX: {LayGiaTri(d, rowPhieu, "ThoiGianSanXuat")} | Nơi SX: {LayGiaTri(d, rowPhieu, "NoiSanXuat")}");
                sb.AppendLine($"Kích thước & trọng lượng: {LayGiaTri(d, rowPhieu, "KichThuocTrongLuong", "KichThuoc")}");
                sb.AppendLine($"Tình trạng: {LayGiaTri(d, rowPhieu, "TinhTrang")} | Sưu tập/Vị trí: {LayGiaTri(d, rowPhieu, "SuuTap", "ViTri")}");
                sb.AppendLine($"Ghi chú: {LayGiaTri(d, rowPhieu, "GhiChu")}");
            }
            else
            {
                sb.AppendLine($"CHỨNG TỪ ĐỀ NGHỊ PHÊ DUYỆT - {soPhieu} ({trangThai})");
                sb.AppendLine(new string('-', 62));
                sb.AppendLine($"Tiêu đề: {LayGiaTri(d, rowPhieu, "TieuDe", "LoaiDon")}");
                sb.AppendLine($"Nội dung: {LayGiaTri(d, rowPhieu, "NoiDung")}");
                foreach (var kv in d)
                    sb.AppendLine($"{kv.Key}: {kv.Value}");
            }

            sb.AppendLine(new string('-', 62));
            sb.AppendLine("Người lập phiếu               Người kiểm soát               Cấp phê duyệt");
            return sb.ToString();
        }

        public static void InPhieu(DataRow rowPhieu)
        {
            if (rowPhieu == null) return;
            string text = TaoVanBanIn(rowPhieu);
            Image rawImg = TaiAnhAnToan(LayDuongDanAnh(rowPhieu));
            Image img4x6 = rawImg != null ? DinhDangAnh4x6(rawImg, 120, 180) : null;
            if (rawImg != null) rawImg.Dispose();

            var d = DocPayload(LayGiaTri(null, rowPhieu, "DuLieuDeXuat", "Payload", "ChiTietJson"));

            using (PrintDocument pd = new PrintDocument())
            {
                pd.DocumentName = "Phieu_" + LaySoPhieuChuan(rowPhieu, d);
                pd.PrintPage += (s, e) =>
                {
                    using (Font f = new Font("Consolas", 10F))
                    {
                        float y = e.MarginBounds.Top;
                        e.Graphics.DrawString(text, f, Brushes.Black, new RectangleF(e.MarginBounds.Left, y, e.MarginBounds.Width, e.MarginBounds.Height));
                        RectangleF picRect = new RectangleF(e.MarginBounds.Right - 124, e.MarginBounds.Bottom - 184, 120, 180);
                        e.Graphics.DrawRectangle(Pens.Gray, picRect.X, picRect.Y, picRect.Width, picRect.Height);
                        if (img4x6 != null)
                        {
                            e.Graphics.DrawImage(img4x6, picRect.X, picRect.Y, picRect.Width, picRect.Height);
                        }
                        else
                        {
                            using (Font fX = new Font("Segoe UI", 24F, FontStyle.Bold))
                            {
                                e.Graphics.DrawString("✕", fX, Brushes.DarkRed, picRect,
                                    new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                            }
                        }
                    }
                    e.HasMorePages = false;
                };

                using (PrintDialog dlg = new PrintDialog { Document = pd })
                {
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        pd.Print();
                    }
                }
            }

            if (img4x6 != null) img4x6.Dispose();
        }

        public static void XuatPhieuRaFile(DataRow rowPhieu)
        {
            XuatPhieuRaPdf(rowPhieu);
        }

        public static void XuatPhieuRaPdf(DataRow rowPhieu)
        {
            if (rowPhieu == null) return;
            var d = DocPayload(LayGiaTri(null, rowPhieu, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string soPhieu = LaySoPhieuChuan(rowPhieu, d);
            string safeName = "Phieu_" + soPhieu;

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Title = "Xuất phiếu duyệt PDF";
                sfd.FileName = safeName + ".pdf";
                sfd.Filter = "PDF File (*.pdf)|*.pdf";
                sfd.DefaultExt = "pdf";
                sfd.AddExtension = true;

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string filePath = sfd.FileName;
                        if (!filePath.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                            filePath += ".pdf";

                        byte[] pdfBytes = TaoPdfPhieuDuyet(rowPhieu);
                        File.WriteAllBytes(filePath, pdfBytes);

                        MessageBox.Show("Đã xuất file PDF thành công:\n" + filePath, "Xuất PDF",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xuất file PDF:\n" + ex.Message, "Lỗi xuất PDF",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        public static byte[] TaoPdfPhieuDuyet(DataRow rowPhieu)
        {
            var d = DocPayload(LayGiaTri(null, rowPhieu, "DuLieuDeXuat", "Payload", "ChiTietJson"));
            string bang = LayGiaTri(d, rowPhieu, "BangDuLieu", "PhanHe").ToUpperInvariant();
            string loaiDon = LayGiaTri(d, rowPhieu, "LoaiDon");
            string soPhieu = LaySoPhieuChuan(rowPhieu, d);
            string trangThai = LayTrangThaiDuyetChuan(rowPhieu, d);
            string nguoiLap = LayGiaTriUuTienCot(rowPhieu, d, "NguoiLap", "NguoiTao", "NguoiGui");
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = "Cán bộ lập đề xuất";
            string ngayLap = LayGiaTriUuTienCot(rowPhieu, d, "NgayLap", "NgayTao", "NgayGui");
            string ghiChu = LayGiaTri(d, rowPhieu, "GhiChu");
            string hanhDong = LayMoTaHanhDong(LayGiaTriUuTienCot(rowPhieu, d, "HanhDong", "ThaoTac"));

            var pages = new List<Bitmap>();
            Image rawImg = TaiAnhAnToan(LayDuongDanAnh(rowPhieu));
            Bitmap img4x6 = rawImg != null ? DinhDangAnh4x6(rawImg, 240, 360) : null;
            if (rawImg != null) rawImg.Dispose();

            using (img4x6)
            {
                const int w = 794;
                const int h = 1123;
                const int margin = 34;
                int tableWidth = w - margin * 2;

                Bitmap page = new Bitmap(w, h);
                Graphics g = Graphics.FromImage(page);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                g.Clear(Color.White);

                void StartNewPage()
                {
                    pages.Add(page);
                    g.Dispose();
                    page = new Bitmap(w, h);
                    g = Graphics.FromImage(page);
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
                    g.Clear(Color.White);
                }

                using (var penOuter = new Pen(Color.FromArgb(203, 213, 225), 1f))
                {
                    g.DrawRectangle(penOuter, margin - 10, margin - 10, tableWidth + 20, h - (margin - 10) * 2);
                }

                Rectangle bannerRect = new Rectangle(margin, margin, tableWidth, 74);
                using (var brushBanner = new LinearGradientBrush(bannerRect, Color.FromArgb(15, 23, 42), Color.FromArgb(30, 58, 95), LinearGradientMode.Horizontal))
                {
                    g.FillRectangle(brushBanner, bannerRect);
                }
                using (var penGold = new Pen(Color.FromArgb(198, 162, 99), 3.5f))
                {
                    g.DrawLine(penGold, bannerRect.Left, bannerRect.Bottom, bannerRect.Right, bannerRect.Bottom);
                }

                using (var fSub = new Font("Segoe UI", 8.5F, FontStyle.Bold))
                using (var fTitle = new Font("Segoe UI", 13F, FontStyle.Bold))
                using (var fSec = new Font("Segoe UI", 9.5F, FontStyle.Bold))
                using (var fMeta = new Font("Segoe UI", 8.8F, FontStyle.Regular))
                using (var fMetaBold = new Font("Segoe UI", 9F, FontStyle.Bold))
                using (var fLbl = new Font("Segoe UI", 8.8F, FontStyle.Bold))
                using (var fVal = new Font("Segoe UI", 8.8F, FontStyle.Regular))
                using (var fValBold = new Font("Segoe UI", 8.8F, FontStyle.Bold))
                using (var penBorder = new Pen(Color.FromArgb(203, 213, 225), 1f))
                using (var brushSecBg = new SolidBrush(Color.FromArgb(241, 245, 249)))
                using (var brushRowAlt = new SolidBrush(Color.FromArgb(248, 250, 252)))
                using (var brushLbl = new SolidBrush(Color.FromArgb(71, 85, 105)))
                using (var brushDark = new SolidBrush(Color.FromArgb(15, 23, 42)))
                using (var brushNavy = new SolidBrush(Color.FromArgb(30, 58, 95)))
                using (var brushGold = new SolidBrush(Color.FromArgb(198, 162, 99)))
                {
                    bool isNhanVien = bang == "NHANVIEN" || loaiDon.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0;
                    bool isHienVat = !isNhanVien && (bang == "HIENVAT" || bang == "LOAIHIENVAT" || bang == "PHONGTRUNGBAY" ||
                                     bang == "KHOHIENVAT" || bang == "PHIEUNHAP" ||
                                     loaiDon.IndexOf("HienVat", StringComparison.OrdinalIgnoreCase) >= 0);

                    string titleDoc = isNhanVien
                        ? $"PHIẾU ĐỀ XUẤT & DUYỆT NHÂN SỰ ({hanhDong})"
                        : (isHienVat ? "PHIẾU ĐĂNG KÝ & KIỂM KÊ HIỆN VẬT" : "CHỨNG TỪ ĐỀ NGHỊ PHÊ DUYỆT");

                    g.DrawString("BẢO TÀNG LƯU TRỮ • HỆ THỐNG CHỨNG TỪ", fSub, new SolidBrush(Color.FromArgb(230, 199, 139)), bannerRect.Left + 14, bannerRect.Top + 11);
                    g.DrawString(titleDoc, fTitle, Brushes.White, bannerRect.Left + 14, bannerRect.Top + 30);

                    Color badgeBg = Color.FromArgb(254, 249, 195);
                    Color badgeFg = Color.FromArgb(133, 77, 14);
                    if (trangThai.Contains("ĐÃ PHÊ DUYỆT"))
                    {
                        badgeBg = Color.FromArgb(220, 252, 231);
                        badgeFg = Color.FromArgb(22, 101, 52);
                    }
                    else if (trangThai.Contains("TỪ CHỐI"))
                    {
                        badgeBg = Color.FromArgb(254, 226, 226);
                        badgeFg = Color.FromArgb(153, 27, 27);
                    }

                    Rectangle badgeRect = new Rectangle(bannerRect.Right - 146, bannerRect.Top + 11, 132, 22);
                    using (var bBg = new SolidBrush(badgeBg))
                    using (var bFg = new SolidBrush(badgeFg))
                    {
                        g.FillRectangle(bBg, badgeRect);
                        g.DrawString(trangThai, new Font("Segoe UI", 8F, FontStyle.Bold), bFg, badgeRect,
                            new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                    }
                    g.DrawString($"Số phiếu: {soPhieu}", fMetaBold, Brushes.White,
                        new RectangleF(bannerRect.Right - 220, bannerRect.Top + 40, 206, 20),
                        new StringFormat { Alignment = StringAlignment.Far });

                    int y = bannerRect.Bottom + 12;

                    Rectangle metaBox = new Rectangle(margin, y, tableWidth, 32);
                    g.FillRectangle(brushRowAlt, metaBox);
                    g.DrawRectangle(penBorder, metaBox);
                    g.FillRectangle(brushNavy, margin, y, 4, 32);
                    g.DrawString($"Người lập: {nguoiLap}    •    Ngày lập: {(string.IsNullOrWhiteSpace(ngayLap) ? "—" : ngayLap)}",
                        fMeta, brushDark, new RectangleF(metaBox.Left + 12, metaBox.Top + 7, metaBox.Width - 20, 20));
                    y = metaBox.Bottom + 14;

                    int DrawSectionHeader(string text, int curY)
                    {
                        Rectangle secRect = new Rectangle(margin, curY, tableWidth, 26);
                        g.FillRectangle(brushSecBg, secRect);
                        g.FillRectangle(brushGold, margin, curY, 4, 26);
                        g.DrawString(text, fSec, brushNavy, new RectangleF(margin + 12, curY + 4, tableWidth - 16, 20));
                        return secRect.Bottom + 6;
                    }

                    void DrawPairRow(int curX, int curY, int totalW, string l1, string v1, string l2, string v2, bool boldV1 = false, bool boldV2 = false, int rowH = 30)
                    {
                        int halfW = totalW / 2;
                        int rightHalfW = totalW - halfW;
                        int lblW = 112;
                        int v1W = halfW - lblW;
                        int v2W = rightHalfW - lblW;

                        g.FillRectangle(brushRowAlt, curX, curY, lblW, rowH);
                        g.DrawRectangle(penBorder, curX, curY, lblW, rowH);
                        g.DrawRectangle(penBorder, curX + lblW, curY, v1W, rowH);

                        g.FillRectangle(brushRowAlt, curX + halfW, curY, lblW, rowH);
                        g.DrawRectangle(penBorder, curX + halfW, curY, lblW, rowH);
                        g.DrawRectangle(penBorder, curX + halfW + lblW, curY, v2W, rowH);

                        StringFormat sfCell = new StringFormat { LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter };
                        g.DrawString(l1, fLbl, brushLbl, new RectangleF(curX + 7, curY, lblW - 10, rowH), sfCell);
                        g.DrawString(string.IsNullOrWhiteSpace(v1) ? "—" : v1, boldV1 ? fValBold : fVal, brushDark, new RectangleF(curX + lblW + 7, curY, v1W - 10, rowH), sfCell);

                        g.DrawString(l2, fLbl, brushLbl, new RectangleF(curX + halfW + 7, curY, lblW - 10, rowH), sfCell);
                        g.DrawString(string.IsNullOrWhiteSpace(v2) ? "—" : v2, boldV2 ? fValBold : fVal, brushDark, new RectangleF(curX + halfW + lblW + 7, curY, v2W - 10, rowH), sfCell);
                    }

                    void DrawFullRow(int curX, int curY, int totalW, string l1, string v1, int rowH = 32)
                    {
                        int lblW = 128;
                        int valW = totalW - lblW;
                        g.FillRectangle(brushRowAlt, curX, curY, lblW, rowH);
                        g.DrawRectangle(penBorder, curX, curY, lblW, rowH);
                        g.DrawRectangle(penBorder, curX + lblW, curY, valW, rowH);

                        StringFormat sfCell = new StringFormat { LineAlignment = StringAlignment.Center };
                        g.DrawString(l1, fLbl, brushLbl, new RectangleF(curX + 7, curY, lblW - 10, rowH), sfCell);
                        g.DrawString(string.IsNullOrWhiteSpace(v1) ? "—" : v1, fVal, brushDark, new RectangleF(curX + lblW + 7, curY + 2, valW - 12, rowH - 4), sfCell);
                    }

                    void DrawPhoto4x6Card(Rectangle photoCard)
                    {
                        g.FillRectangle(brushRowAlt, photoCard);
                        g.DrawRectangle(penBorder, photoCard);
                        g.DrawString("ẢNH 4×6", new Font("Segoe UI", 8F, FontStyle.Bold), brushNavy,
                            new RectangleF(photoCard.Left, photoCard.Top + 6, photoCard.Width, 16),
                            new StringFormat { Alignment = StringAlignment.Center });

                        int picH = photoCard.Height - 32;
                        int picW = (int)Math.Round(picH * (4f / 6f));
                        int maxPicW = photoCard.Width - 20;
                        if (picW > maxPicW)
                        {
                            picW = maxPicW;
                            picH = (int)Math.Round(picW * (6f / 4f));
                        }

                        RectangleF picRect = new RectangleF(
                            photoCard.Left + (photoCard.Width - picW) / 2f,
                            photoCard.Top + 24,
                            picW,
                            picH);

                        g.FillRectangle(Brushes.White, picRect);
                        g.DrawRectangle(penBorder, picRect.X, picRect.Y, picRect.Width, picRect.Height);

                        if (img4x6 != null)
                        {
                            g.DrawImage(img4x6, picRect);
                        }
                        else
                        {
                            g.DrawString("✕", new Font("Segoe UI", 22F, FontStyle.Bold),
                                new SolidBrush(Color.FromArgb(153, 27, 27)), picRect,
                                new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center });
                        }
                    }

                    if (isNhanVien)
                    {
                        y = DrawSectionHeader("I. THÔNG TIN CÁ NHÂN & ĐỊNH DANH", y);

                        int photoColW = 148;
                        int leftGridW = tableWidth - photoColW;
                        int rowH = 34;
                        int blockH = rowH * 5;

                        DrawPairRow(margin, y, leftGridW, "Mã nhân viên", LayGiaTri(d, rowPhieu, "MaNhanVienHienThi", "MaNhanVien", "MaNV", "MaDoiTuong"),
                            "Họ và tên", LayGiaTri(d, rowPhieu, "HoTen", "TenNhanVien"), true, true, rowH);
                        DrawPairRow(margin, y + rowH, leftGridW, "Ngày sinh", LayGiaTri(d, rowPhieu, "NgaySinh"),
                            "Giới tính", LayGiaTri(d, rowPhieu, "GioiTinh"), false, false, rowH);
                        DrawPairRow(margin, y + rowH * 2, leftGridW, "Số CCCD", LayGiaTri(d, rowPhieu, "CCCD", "CMND"),
                            "Ngày cấp", LayGiaTri(d, rowPhieu, "NgayCapCCCD", "NgayCap"), false, false, rowH);
                        DrawPairRow(margin, y + rowH * 3, leftGridW, "Nơi cấp", LayGiaTri(d, rowPhieu, "NoiCapCCCD", "NoiCap"),
                            "Điện thoại", LayGiaTri(d, rowPhieu, "DienThoai", "SoDienThoai"), false, false, rowH);
                        DrawPairRow(margin, y + rowH * 4, leftGridW, "Email", LayGiaTri(d, rowPhieu, "Email"),
                            "Tình trạng NV", d.TryGetValue("TrangThai", out string ttNv) ? ttNv : "", false, false, rowH);

                        DrawPhoto4x6Card(new Rectangle(margin + leftGridW, y, photoColW, blockH));

                        y += blockH;
                        DrawFullRow(margin, y, tableWidth, "Địa chỉ", LayGiaTri(d, rowPhieu, "DiaChi"), 32);
                        y += 42;

                        y = DrawSectionHeader("II. VỊ TRÍ CÔNG TÁC, CHẾ ĐỘ & PHÂN QUYỀN", y);
                        DrawPairRow(margin, y, tableWidth, "Phòng ban", LayGiaTri(d, rowPhieu, "PhongBan", "TenPhongBan", "MaPhongBan"),
                            "Chức vụ", LayGiaTri(d, rowPhieu, "ChucVu", "TenChucVu", "MaChucVu"), false, false, 32);
                        y += 32;
                        DrawPairRow(margin, y, tableWidth, "Ngày vào làm", LayGiaTri(d, rowPhieu, "NgayVaoLam"),
                            "Loại hợp đồng", LayGiaTri(d, rowPhieu, "LoaiHopDong"), false, false, 32);
                        y += 32;
                        string tk = LayGiaTri(d, rowPhieu, "TenDangNhap");
                        string vt = LayGiaTri(d, rowPhieu, "VaiTro");
                        DrawPairRow(margin, y, tableWidth, "Mức lương", DinhDangTienTe(LayGiaTri(d, rowPhieu, "Luong")),
                            "Tài khoản", string.IsNullOrWhiteSpace(tk) ? "—" : $"{tk} ({vt})", true, true, 32);
                        y += 32;
                        DrawFullRow(margin, y, tableWidth, "Quyền chức năng", DinhDangQuyen(LayGiaTri(d, rowPhieu, "QuyenChucNang")), 36);
                        y += 46;
                    }
                    else if (isHienVat)
                    {
                        y = DrawSectionHeader("I. NHẬN DIỆN & HÌNH ẢNH TƯ LIỆU HIỆN VẬT", y);

                        int photoColW = 148;
                        int leftGridW = tableWidth - photoColW;
                        int rowH = 34;
                        int blockH = rowH * 4;

                        DrawPairRow(margin, y, leftGridW, "Số đăng ký", LayGiaTri(d, rowPhieu, "SoDangKy", "MaHienVat", "MaHV"),
                            "Số chất liệu", LayGiaTri(d, rowPhieu, "SoChatLieu", "MaLoaiHienVat", "MaLoai"), true, false, rowH);
                        DrawPairRow(margin, y + rowH, leftGridW, "Tên hiện vật", LayGiaTri(d, rowPhieu, "TenHienVat", "TenHV", "TieuDe"),
                            "Sưu tập / Vị trí", LayGiaTri(d, rowPhieu, "SuuTap", "ViTri", "PhongTrungBay", "KhoHienVat"), true, false, rowH);
                        DrawPairRow(margin, y + rowH * 2, leftGridW, "Nguồn gốc", LayGiaTri(d, rowPhieu, "NguonGoc", "XuatXu"),
                            "TG sưu tầm", LayGiaTri(d, rowPhieu, "ThoiGianSuuTam", "NgayNhap"), false, false, rowH);
                        DrawPairRow(margin, y + rowH * 3, leftGridW, "ĐV kiểm kê", LayGiaTri(d, rowPhieu, "DonViKiemKe", "SoLuong", "SoLuongKiemKe"),
                            "SL bảo quản", LayGiaTri(d, rowPhieu, "SoLuongBaoQuan", "SoLuong"), false, false, rowH);

                        DrawPhoto4x6Card(new Rectangle(margin + leftGridW, y, photoColW, blockH));

                        y += blockH;
                        DrawFullRow(margin, y, tableWidth, "Tóm tắt nội dung", LayGiaTri(d, rowPhieu, "TomTatNoiDung", "MoTa", "NoiDung"), 38);
                        y += 48;

                        y = DrawSectionHeader("II. ĐẶC ĐIỂM KỸ THUẬT & XUẤT XỨ", y);
                        DrawPairRow(margin, y, tableWidth, "Chất liệu, KT", LayGiaTri(d, rowPhieu, "ChatLieuKyThuat", "ChatLieu", "KyThuatCheTac"),
                            "Đặc điểm", LayGiaTri(d, rowPhieu, "DacDiem", "DacDiemNhanDang"), false, false, 32);
                        y += 32;
                        DrawPairRow(margin, y, tableWidth, "Thời gian SX", LayGiaTri(d, rowPhieu, "ThoiGianSanXuat", "NienDai"),
                            "Nơi sản xuất", LayGiaTri(d, rowPhieu, "NoiSanXuat", "DiaDiemSanXuat"), false, false, 32);
                        y += 32;
                        DrawPairRow(margin, y, tableWidth, "Kích thước, TL", LayGiaTri(d, rowPhieu, "KichThuocTrongLuong", "KichThuoc"),
                            "Tình trạng", LayGiaTri(d, rowPhieu, "TinhTrang", "TinhTrangBaoQuan"), false, false, 32);
                        y += 42;
                    }
                    else
                    {
                        y = DrawSectionHeader("I. CHI TIẾT DỮ LIỆU CHỨNG TỪ", y);
                        foreach (var kv in d)
                        {
                            if (y + 30 > h - 180)
                            {
                                StartNewPage();
                                y = margin;
                            }
                            DrawFullRow(margin, y, tableWidth, kv.Key, kv.Value, 28);
                            y += 28;
                        }
                        y += 10;
                    }

                    y = DrawSectionHeader("III. GHI CHÚ & Ý KIẾN ĐỀ XUẤT", y);
                    string noteStr = string.IsNullOrWhiteSpace(ghiChu) ? "Không có ghi chú bổ sung." : ghiChu;
                    SizeF noteSz = g.MeasureString(noteStr, fVal, tableWidth - 20);
                    int noteH = Math.Max(46, (int)Math.Ceiling(noteSz.Height) + 18);
                    if (y + noteH + 135 > h - margin)
                    {
                        StartNewPage();
                        y = margin;
                    }

                    Rectangle noteRect = new Rectangle(margin, y, tableWidth, noteH);
                    g.FillRectangle(brushRowAlt, noteRect);
                    g.DrawRectangle(penBorder, noteRect);
                    g.DrawString(noteStr, fVal, brushDark, new RectangleF(noteRect.Left + 10, noteRect.Top + 8, noteRect.Width - 20, noteRect.Height - 14));
                    y = noteRect.Bottom + 16;

                    if (y + 110 > h - margin)
                    {
                        StartNewPage();
                        y = margin;
                    }

                    string[] roles = isNhanVien
                        ? new[] { "NGƯỜI LẬP PHIẾU", "NHÂN SỰ - HÀNH CHÍNH", "TÀI CHÍNH - KẾ TOÁN", "BAN LÃNH ĐẠO" }
                        : new[] { "NGƯỜI LẬP PHIẾU", "NGƯỜI KIỂM SOÁT", "CẤP PHÊ DUYỆT" };

                    int signColW = tableWidth / roles.Length;
                    for (int sIdx = 0; sIdx < roles.Length; sIdx++)
                    {
                        int curColW = (sIdx == roles.Length - 1) ? (tableWidth - signColW * (roles.Length - 1)) : signColW;
                        int sx = margin + sIdx * signColW;
                        Rectangle sRect = new Rectangle(sx, y, curColW, 108);
                        g.DrawRectangle(penBorder, sRect);
                        g.DrawString("Ngày ...../...../20......", new Font("Segoe UI", 8F, FontStyle.Italic), brushLbl,
                            new RectangleF(sx, y + 7, curColW, 16), new StringFormat { Alignment = StringAlignment.Center });
                        g.DrawString(roles[sIdx], fLbl, brushDark,
                            new RectangleF(sx, y + 24, curColW, 18), new StringFormat { Alignment = StringAlignment.Center });
                        g.DrawString("(Ký, ghi rõ họ tên)", new Font("Segoe UI", 8F), brushLbl,
                            new RectangleF(sx, y + 42, curColW, 16), new StringFormat { Alignment = StringAlignment.Center });
                        g.DrawLine(penBorder, sx + 22, y + 92, sx + curColW - 22, y + 92);
                    }

                    g.DrawString($"Biểu mẫu nội bộ • Bảo tàng Lưu trữ   |   Số phiếu: {soPhieu}   |   In lúc: {DateTime.Now:dd/MM/yyyy HH:mm}",
                        new Font("Segoe UI", 7.8F, FontStyle.Italic), brushLbl,
                        new RectangleF(margin, h - margin - 16, tableWidth, 16),
                        new StringFormat { Alignment = StringAlignment.Far });
                }

                pages.Add(page);
                g.Dispose();

                try
                {
                    return DongGoiBitmapThanhPdf(pages);
                }
                finally
                {
                    foreach (var bmp in pages) bmp.Dispose();
                }
            }
        }

        private static byte[] DongGoiBitmapThanhPdf(List<Bitmap> pages)
        {
            const int pageWidthPt = 595;
            const int pageHeightPt = 842;

            var orderedObjs = new Dictionary<int, byte[]>();
            int catalogObj = 1;
            int pagesObj = 2;
            int nextObj = 3;

            var pageObjIds = new List<int>();

            for (int i = 0; i < pages.Count; i++)
            {
                Bitmap bmp = pages[i];
                byte[] jpegBytes;
                using (var msImg = new MemoryStream())
                {
                    bmp.Save(msImg, ImageFormat.Jpeg);
                    jpegBytes = msImg.ToArray();
                }

                int imgId = nextObj++;
                int contentId = nextObj++;
                int pId = nextObj++;
                pageObjIds.Add(pId);

                string imgHeader =
                    $"{imgId} 0 obj\n" +
                    $"<< /Type /XObject /Subtype /Image /Width {bmp.Width} /Height {bmp.Height} " +
                    $"/ColorSpace /DeviceRGB /BitsPerComponent 8 /Filter /DCTDecode /Length {jpegBytes.Length} >>\n" +
                    "stream\n";
                byte[] imgHeadBytes = Encoding.ASCII.GetBytes(imgHeader);
                byte[] imgFootBytes = Encoding.ASCII.GetBytes("\nendstream\nendobj\n");
                byte[] imgFullObj = new byte[imgHeadBytes.Length + jpegBytes.Length + imgFootBytes.Length];
                Buffer.BlockCopy(imgHeadBytes, 0, imgFullObj, 0, imgHeadBytes.Length);
                Buffer.BlockCopy(jpegBytes, 0, imgFullObj, imgHeadBytes.Length, jpegBytes.Length);
                Buffer.BlockCopy(imgFootBytes, 0, imgFullObj, imgHeadBytes.Length + jpegBytes.Length, imgFootBytes.Length);
                orderedObjs[imgId] = imgFullObj;

                string contentStream = $"q\n{pageWidthPt} 0 0 {pageHeightPt} 0 0 cm\n/Im{i + 1} Do\nQ\n";
                byte[] cStreamBytes = Encoding.ASCII.GetBytes(contentStream);
                string cHeader =
                    $"{contentId} 0 obj\n" +
                    $"<< /Length {cStreamBytes.Length} >>\n" +
                    "stream\n";
                byte[] cHeadBytes = Encoding.ASCII.GetBytes(cHeader);
                byte[] cFootBytes = Encoding.ASCII.GetBytes("endstream\nendobj\n");
                byte[] cFullObj = new byte[cHeadBytes.Length + cStreamBytes.Length + cFootBytes.Length];
                Buffer.BlockCopy(cHeadBytes, 0, cFullObj, 0, cHeadBytes.Length);
                Buffer.BlockCopy(cStreamBytes, 0, cFullObj, cHeadBytes.Length, cStreamBytes.Length);
                Buffer.BlockCopy(cFootBytes, 0, cFullObj, cHeadBytes.Length + cStreamBytes.Length, cFootBytes.Length);
                orderedObjs[contentId] = cFullObj;

                string pageObjStr =
                    $"{pId} 0 obj\n" +
                    $"<< /Type /Page /Parent {pagesObj} 0 R /MediaBox [0 0 {pageWidthPt} {pageHeightPt}] " +
                    $"/Resources << /XObject << /Im{i + 1} {imgId} 0 R >> >> " +
                    $"/Contents {contentId} 0 R >>\n" +
                    "endobj\n";
                orderedObjs[pId] = Encoding.ASCII.GetBytes(pageObjStr);
            }

            string kids = string.Join(" ", pageObjIds.ConvertAll(id => $"{id} 0 R"));
            string pagesDict =
                $"{pagesObj} 0 obj\n" +
                $"<< /Type /Pages /Kids [{kids}] /Count {pageObjIds.Count} >>\n" +
                "endobj\n";
            orderedObjs[pagesObj] = Encoding.ASCII.GetBytes(pagesDict);

            string catalogDict =
                $"{catalogObj} 0 obj\n" +
                $"<< /Type /Catalog /Pages {pagesObj} 0 R >>\n" +
                "endobj\n";
            orderedObjs[catalogObj] = Encoding.ASCII.GetBytes(catalogDict);

            using (var ms = new MemoryStream())
            {
                byte[] pdfHeader = Encoding.ASCII.GetBytes("%PDF-1.4\n");
                ms.Write(pdfHeader, 0, pdfHeader.Length);

                var offsets = new Dictionary<int, long>();
                for (int id = 1; id < nextObj; id++)
                {
                    offsets[id] = ms.Position;
                    byte[] objBytes = orderedObjs[id];
                    ms.Write(objBytes, 0, objBytes.Length);
                }

                long xrefStart = ms.Position;
                var sbXref = new StringBuilder();
                sbXref.AppendLine("xref");
                sbXref.AppendLine($"0 {nextObj}");
                sbXref.AppendLine("0000000000 65535 f ");
                for (int id = 1; id < nextObj; id++)
                {
                    sbXref.AppendLine(offsets[id].ToString("D10", CultureInfo.InvariantCulture) + " 00000 n ");
                }
                sbXref.AppendLine("trailer");
                sbXref.AppendLine($"<< /Size {nextObj} /Root {catalogObj} 0 R >>");
                sbXref.AppendLine("startxref");
                sbXref.AppendLine(xrefStart.ToString(CultureInfo.InvariantCulture));
                sbXref.AppendLine("%%EOF");

                byte[] trailerBytes = Encoding.ASCII.GetBytes(sbXref.ToString());
                ms.Write(trailerBytes, 0, trailerBytes.Length);
                return ms.ToArray();
            }
        }
    }
}