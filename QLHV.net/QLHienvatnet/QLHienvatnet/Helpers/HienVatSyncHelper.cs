using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using QLHienvatnet.Data;

namespace QLHienvatnet.Helpers
{
    public static class HienVatSyncHelper
    {
        public static void DongBoDuLieuDonDuyetVaoHienVat(DataRow rowDonDuyet)
        {
            if (rowDonDuyet == null) return;

            var d = MauPhieuRenderer.DocPayload(
                MauPhieuRenderer.LayGiaTri(null, rowDonDuyet, "DuLieuDeXuat", "Payload", "ChiTietJson"));

            string bang = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "BangDuLieu", "PhanHe", "TenBang").Trim();
            string loaiDon = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "LoaiDon").Trim();

            string bangChuan = XacDinhBangDichHienVat(bang, loaiDon);
            if (string.IsNullOrWhiteSpace(bangChuan))
                return;

            string hanhDong = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "HanhDong", "ThaoTac").Trim().ToUpperInvariant();
            if (string.IsNullOrWhiteSpace(hanhDong))
                hanhDong = "THEM";

            string maDoiTuong = MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaDoiTuong", "ID", "MaHienVat", "SoDangKy");

            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();

                var colTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var identityCols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                string sqlCols = @"
                    SELECT c.COLUMN_NAME, c.DATA_TYPE,
                           COLUMNPROPERTY(OBJECT_ID(QUOTENAME(c.TABLE_SCHEMA) + '.' + QUOTENAME(c.TABLE_NAME)), c.COLUMN_NAME, 'IsIdentity') AS IsId
                    FROM INFORMATION_SCHEMA.COLUMNS c
                    WHERE c.TABLE_NAME = @TableName
                    ORDER BY c.ORDINAL_POSITION";

                string firstCol = null;
                using (SqlCommand cmdC = new SqlCommand(sqlCols, conn))
                {
                    cmdC.Parameters.AddWithValue("@TableName", bangChuan);
                    using (SqlDataReader r = cmdC.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string colName = r.GetString(0);
                            if (firstCol == null) firstCol = colName;
                            colTypes[colName] = r.IsDBNull(1) ? "" : r.GetString(1);
                            if (!r.IsDBNull(2) && Convert.ToInt32(r.GetValue(2)) == 1)
                                identityCols.Add(colName);
                        }
                    }
                }

                if (colTypes.Count == 0)
                    return;

                var cols = new HashSet<string>(colTypes.Keys, StringComparer.OrdinalIgnoreCase);
                string keyCol = TimCot(cols, "ID", "MaHienVat", "MaHV", "SoDangKy", "MaLoaiHienVat", "MaPhongTrungBay", "MaKhoHienVat", "MaPhieuNhap") ?? firstCol;

                if (hanhDong == "XOA")
                {
                    if (!string.IsNullOrWhiteSpace(maDoiTuong) && !string.IsNullOrWhiteSpace(keyCol))
                    {
                        object keyParam = EpKieuTheoCot(maDoiTuong, colTypes[keyCol]);
                        using (SqlCommand cmdDel = new SqlCommand($"DELETE FROM [{bangChuan}] WHERE [{keyCol}] = @KeyVal", conn))
                        {
                            cmdDel.Parameters.AddWithValue("@KeyVal", keyParam ?? DBNull.Value);
                            cmdDel.ExecuteNonQuery();
                        }
                    }
                    return;
                }

                var fieldMap = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                void GanGiaTri(string rawVal, params string[] ungVienCot)
                {
                    if (string.IsNullOrWhiteSpace(rawVal)) return;
                    string col = TimCot(cols, ungVienCot);
                    if (string.IsNullOrWhiteSpace(col)) return;
                    if (identityCols.Contains(col)) return;
                    if (string.Equals(col, keyCol, StringComparison.OrdinalIgnoreCase) && hanhDong == "THEM") return;

                    fieldMap[col] = EpKieuTheoCot(rawVal, colTypes[col]);
                }

                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "SoDangKy", "MaHienVat", "MaHV"), "SoDangKy", "MaHienVat", "MaHV");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "SoChatLieu"), "SoChatLieu");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "TenHienVat", "TenHV", "TenLoaiHienVat", "TenPhongTrungBay", "TenKhoHienVat", "TieuDe"),
                    "TenHienVat", "TenHV", "TenLoaiHienVat", "TenPhongTrungBay", "TenKhoHienVat", "Ten");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "TomTatNoiDung", "MoTa", "NoiDung"),
                    "TomTatNoiDung", "MoTa", "NoiDung");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "NguonGoc", "XuatXu"), "NguonGoc", "XuatXu");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "ThoiGianSuuTam", "NgayNhap"), "ThoiGianSuuTam", "NgayNhap");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "TaiLieuKemTheo", "HoSoKemTheo"), "TaiLieuKemTheo", "HoSoKemTheo");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "DonViKiemKe"), "DonViKiemKe");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "SoLuongBaoQuan", "SoLuong"), "SoLuongBaoQuan", "SoLuong");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "ChatLieuKyThuat", "ChatLieu", "KyThuatCheTac"),
                    "ChatLieuKyThuat", "ChatLieu", "KyThuatCheTac");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "DacDiem", "DacDiemNhanDang"), "DacDiem", "DacDiemNhanDang");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "ThoiGianSanXuat", "NienDai"), "ThoiGianSanXuat", "NienDai");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "NoiSanXuat", "DiaDiemSanXuat"), "NoiSanXuat", "DiaDiemSanXuat");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "KichThuocTrongLuong", "KichThuoc", "TrongLuong"),
                    "KichThuocTrongLuong", "KichThuoc", "TrongLuong");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "TinhTrang", "TinhTrangBaoQuan"), "TinhTrang", "TinhTrangBaoQuan");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaLoaiHienVat", "MaLoai"), "MaLoaiHienVat", "MaLoai");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaPhongTrungBay", "PhongTrungBay"), "MaPhongTrungBay", "PhongTrungBay");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "MaKhoHienVat", "KhoHienVat"), "MaKhoHienVat", "KhoHienVat");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "SuuTap", "ViTri"), "SuuTap", "ViTri");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "TrangThai"), "TrangThai");
                GanGiaTri(MauPhieuRenderer.LayGiaTri(d, rowDonDuyet, "GhiChu"), "GhiChu");

                string anhPath = MauPhieuRenderer.LayDuongDanAnh(rowDonDuyet);
                GanGiaTri(anhPath, "AnhHienVat", "HinhAnh", "AnhDaiDien", "Anh");

                bool daTonTai = false;
                object keyObj = null;

                if (!string.IsNullOrWhiteSpace(maDoiTuong) && !string.IsNullOrWhiteSpace(keyCol))
                {
                    keyObj = EpKieuTheoCot(maDoiTuong, colTypes[keyCol]);
                    using (SqlCommand cmdChk = new SqlCommand($"SELECT COUNT(*) FROM [{bangChuan}] WHERE [{keyCol}] = @KeyVal", conn))
                    {
                        cmdChk.Parameters.AddWithValue("@KeyVal", keyObj ?? DBNull.Value);
                        daTonTai = Convert.ToInt32(cmdChk.ExecuteScalar()) > 0;
                    }
                }

                if (hanhDong == "SUA" && daTonTai && fieldMap.Count > 0)
                {
                    var setClauses = new List<string>();
                    using (SqlCommand cmdUpd = new SqlCommand())
                    {
                        cmdUpd.Connection = conn;
                        int idx = 0;
                        foreach (var kv in fieldMap)
                        {
                            string pName = "@P" + (idx++);
                            setClauses.Add($"[{kv.Key}] = {pName}");
                            cmdUpd.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                        }
                        cmdUpd.Parameters.AddWithValue("@KeyVal", keyObj ?? DBNull.Value);
                        cmdUpd.CommandText = $"UPDATE [{bangChuan}] SET {string.Join(", ", setClauses)} WHERE [{keyCol}] = @KeyVal";
                        cmdUpd.ExecuteNonQuery();
                    }
                }
                else if (fieldMap.Count > 0)
                {
                    var insCols = new List<string>();
                    var insVals = new List<string>();
                    using (SqlCommand cmdIns = new SqlCommand())
                    {
                        cmdIns.Connection = conn;
                        int idx = 0;
                        foreach (var kv in fieldMap)
                        {
                            string pName = "@P" + (idx++);
                            insCols.Add($"[{kv.Key}]");
                            insVals.Add(pName);
                            cmdIns.Parameters.AddWithValue(pName, kv.Value ?? DBNull.Value);
                        }
                        cmdIns.CommandText = $"INSERT INTO [{bangChuan}] ({string.Join(", ", insCols)}) VALUES ({string.Join(", ", insVals)})";
                        cmdIns.ExecuteNonQuery();
                    }
                }
            }
        }

        private static string XacDinhBangDichHienVat(string bang, string loaiDon)
        {
            string b = (bang ?? "").Trim().ToUpperInvariant();
            string l = (loaiDon ?? "").Trim().ToUpperInvariant();

            if (b == "HIENVAT" || l.Contains("HIENVAT") && !l.Contains("LOAIHIENVAT")) return "HienVat";
            if (b == "LOAIHIENVAT" || l.Contains("LOAIHIENVAT")) return "LoaiHienVat";
            if (b == "PHONGTRUNGBAY" || l.Contains("PHONGTRUNGBAY")) return "PhongTrungBay";
            if (b == "KHOHIENVAT" || l.Contains("KHOHIENVAT")) return "KhoHienVat";
            if (b == "PHIEUNHAP" || l.Contains("PHIEUNHAP")) return "PhieuNhap";

            return "";
        }

        private static string TimCot(HashSet<string> cols, params string[] ungVien)
        {
            foreach (var c in ungVien)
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

            if (t == "int" || t == "smallint" || t == "tinyint")
            {
                if (int.TryParse(raw.Trim(), out int v)) return v;
                return DBNull.Value;
            }
            if (t == "bigint")
            {
                if (long.TryParse(raw.Trim(), out long v)) return v;
                return DBNull.Value;
            }
            if (t == "decimal" || t == "numeric" || t == "money" || t == "smallmoney" || t == "float" || t == "real")
            {
                string cleaned = raw.Replace(".", "").Replace(",", "").Trim();
                if (decimal.TryParse(raw.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d1)) return d1;
                if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d2)) return d2;
                return DBNull.Value;
            }
            if (t.Contains("date") || t.Contains("time"))
            {
                if (DateTime.TryParse(raw.Trim(), out DateTime dt)) return dt;
                return DBNull.Value;
            }
            if (t == "bit")
            {
                string s = raw.Trim().ToLowerInvariant();
                if (s == "1" || s == "true") return true;
                if (s == "0" || s == "false") return false;
                return DBNull.Value;
            }

            return raw.Trim();
        }
    }
}