using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Reflection;
using System.Text;
using QLHienvatnet.Data;

namespace QLHienvatnet.Helpers
{
    public static class PhieuNhapSyncHelper
    {
        public static HashSet<string> LayDanhSachCot(SqlConnection conn, SqlTransaction tran, string tableName)
        {
            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            const string sql = @"
                SELECT COLUMN_NAME
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        cols.Add(rd.GetString(0));
                    }
                }
            }
            return cols;
        }

        public static Dictionary<string, string> LayKieuDuLieuCot(SqlConnection conn, SqlTransaction tran, string tableName)
        {
            var types = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            const string sql = @"
                SELECT COLUMN_NAME, DATA_TYPE
                FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_NAME = @TableName";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@TableName", tableName);
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        types[rd.GetString(0)] = rd.IsDBNull(1) ? "" : rd.GetString(1);
                    }
                }
            }
            return types;
        }

        public static string TimCot(HashSet<string> cols, params string[] candidates)
        {
            foreach (string c in candidates)
            {
                if (!string.IsNullOrWhiteSpace(c) && cols.Contains(c))
                    return c;
            }
            return null;
        }

        public static object EpKieuTheoCot(string raw, string dataType)
        {
            if (string.IsNullOrWhiteSpace(raw)) return DBNull.Value;
            string t = (dataType ?? "").Trim().ToLowerInvariant();
            string s = raw.Trim();

            if (t == "int" || t == "smallint" || t == "tinyint")
            {
                return int.TryParse(s, out int v) ? (object)v : DBNull.Value;
            }
            if (t == "bigint")
            {
                return long.TryParse(s, out long v) ? (object)v : DBNull.Value;
            }
            if (t == "decimal" || t == "numeric" || t == "money" || t == "smallmoney" || t == "float" || t == "real")
            {
                string cleaned = s.Replace(".", "").Replace(",", "");
                if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d1)) return d1;
                if (decimal.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d2)) return d2;
                return DBNull.Value;
            }
            if (t.Contains("date") || t.Contains("time"))
            {
                return DateTime.TryParse(s, out DateTime dt) ? (object)dt : DBNull.Value;
            }
            if (t == "bit")
            {
                string low = s.ToLowerInvariant();
                if (low == "1" || low == "true") return true;
                if (low == "0" || low == "false") return false;
                return DBNull.Value;
            }

            return s;
        }

        public static string LayTenTaiKhoanDangNhap()
        {
            try
            {
                var svcType = typeof(HeThongService);
                string[] propNames = { "TenDangNhapHienTai", "TenDangNhap", "CurrentUser", "Username" };
                foreach (string pName in propNames)
                {
                    PropertyInfo p = svcType.GetProperty(pName, BindingFlags.Public | BindingFlags.Static);
                    if (p != null)
                    {
                        object v = p.GetValue(null, null);
                        if (v != null && !string.IsNullOrWhiteSpace(v.ToString()))
                            return v.ToString().Trim();
                    }
                    FieldInfo f = svcType.GetField(pName, BindingFlags.Public | BindingFlags.Static);
                    if (f != null)
                    {
                        object v = f.GetValue(null);
                        if (v != null && !string.IsNullOrWhiteSpace(v.ToString()))
                            return v.ToString().Trim();
                    }
                }
            }
            catch
            {
            }
            return "";
        }

        public static string LayThongTinNhanVienTiepNhan(SqlConnection conn, SqlTransaction tran, out object maNhanVienVal)
        {
            maNhanVienVal = DBNull.Value;
            string tenDn = LayTenTaiKhoanDangNhap();
            string hoTenNv = "";

            try
            {
                var nvCols = LayDanhSachCot(conn, tran, "NhanVien");
                string nvIdCol = TimCot(nvCols, "MaNhanVien", "MaNV", "ID");
                string nvNameCol = TimCot(nvCols, "HoTen", "TenNhanVien", "TenNV");

                if (!string.IsNullOrWhiteSpace(tenDn) && LayDanhSachCot(conn, tran, "TaiKhoan").Count > 0)
                {
                    using (SqlCommand cmdTk = new SqlCommand("SELECT TOP 1 * FROM [TaiKhoan] WHERE [TenDangNhap] = @U", conn, tran))
                    {
                        cmdTk.Parameters.AddWithValue("@U", tenDn);
                        using (SqlDataReader rd = cmdTk.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                for (int i = 0; i < rd.FieldCount; i++)
                                {
                                    string colN = rd.GetName(i);
                                    if (colN.IndexOf("NhanVien", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                        colN.IndexOf("NV", StringComparison.OrdinalIgnoreCase) >= 0)
                                    {
                                        if (rd[i] != DBNull.Value && !string.IsNullOrWhiteSpace(rd[i].ToString()))
                                        {
                                            maNhanVienVal = rd[i];
                                            break;
                                        }
                                    }
                                }
                                if (maNhanVienVal == DBNull.Value && !string.IsNullOrWhiteSpace(nvNameCol))
                                {
                                    for (int i = 0; i < rd.FieldCount; i++)
                                    {
                                        string colN = rd.GetName(i);
                                        if (colN.IndexOf("HoTen", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                            colN.IndexOf("Ten", StringComparison.OrdinalIgnoreCase) >= 0)
                                        {
                                            if (rd[i] != DBNull.Value && !string.IsNullOrWhiteSpace(rd[i].ToString()))
                                            {
                                                hoTenNv = rd[i].ToString().Trim();
                                                break;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                if (maNhanVienVal != DBNull.Value && !string.IsNullOrWhiteSpace(nvIdCol) && !string.IsNullOrWhiteSpace(nvNameCol))
                {
                    using (SqlCommand cmdNv = new SqlCommand($"SELECT TOP 1 [{nvNameCol}] FROM [NhanVien] WHERE [{nvIdCol}] = @Id", conn, tran))
                    {
                        cmdNv.Parameters.AddWithValue("@Id", maNhanVienVal);
                        object resName = cmdNv.ExecuteScalar();
                        if (resName != null && resName != DBNull.Value)
                            hoTenNv = resName.ToString().Trim();
                    }
                }

                if (maNhanVienVal == DBNull.Value && !string.IsNullOrWhiteSpace(nvIdCol))
                {
                    using (SqlCommand cmdFirst = new SqlCommand($"SELECT TOP 1 [{nvIdCol}]" + (!string.IsNullOrWhiteSpace(nvNameCol) ? $", [{nvNameCol}]" : "") + " FROM [NhanVien]", conn, tran))
                    using (SqlDataReader rdFirst = cmdFirst.ExecuteReader())
                    {
                        if (rdFirst.Read() && rdFirst[0] != DBNull.Value)
                        {
                            maNhanVienVal = rdFirst[0];
                            if (string.IsNullOrWhiteSpace(hoTenNv) && rdFirst.FieldCount > 1 && rdFirst[1] != DBNull.Value)
                                hoTenNv = rdFirst[1].ToString().Trim();
                        }
                    }
                }
            }
            catch
            {
            }

            if (!string.IsNullOrWhiteSpace(hoTenNv) && !string.IsNullOrWhiteSpace(tenDn))
                return $"{hoTenNv} ({tenDn})";
            if (!string.IsNullOrWhiteSpace(hoTenNv))
                return hoTenNv;
            if (!string.IsNullOrWhiteSpace(tenDn))
                return tenDn;
            return "Nhân viên tiếp nhận";
        }

        public static void TaoDonDuyetChoPhieuNhapKhongTrung(
            SqlConnection conn,
            SqlTransaction tran,
            string maPhieu,
            string maHienVat,
            string tenHienVat,
            string nguoiGiaoText,
            string nhanVienText,
            object maNhanVienTao,
            string payloadJson)
        {
            var cols = LayDanhSachCot(conn, tran, "DonDuyet");
            if (cols.Count == 0) return;

            var colTypes = LayKieuDuLieuCot(conn, tran, "DonDuyet");
            string maDoiTuongCol = TimCot(cols, "MaDoiTuong", "MaPhieu", "MaPhieuNhap", "SoPhieu");

            if (!string.IsNullOrWhiteSpace(maDoiTuongCol) && !string.IsNullOrWhiteSpace(maPhieu))
            {
                string checkSql = $"SELECT COUNT(*) FROM [DonDuyet] WHERE [{maDoiTuongCol}] = @MaDT";
                string ttCol = TimCot(cols, "TrangThaiDuyet", "TrangThai");
                if (!string.IsNullOrWhiteSpace(ttCol))
                {
                    checkSql += $" AND ([{ttCol}] IN (N'ChoDuyet', N'Chờ duyệt', N'CHO_DUYET') OR [{ttCol}] IS NULL)";
                }

                using (SqlCommand cmdChk = new SqlCommand(checkSql, conn, tran))
                {
                    cmdChk.Parameters.AddWithValue("@MaDT", maPhieu);
                    int count = Convert.ToInt32(cmdChk.ExecuteScalar());
                    if (count > 0) return;
                }
            }

            string tieuDe = $"Phiếu nhập hiện vật: {tenHienVat} (Mã HV: {maHienVat}, Phiếu: {maPhieu})";
            string noiDung = $"Người giao/hiến tặng: {nguoiGiaoText} | Nhân viên tiếp nhận: {nhanVienText}";
            string nguoiLap = LayTenTaiKhoanDangNhap();
            if (string.IsNullOrWhiteSpace(nguoiLap)) nguoiLap = nhanVienText;

            var insertCols = new List<string>();
            var paramNames = new List<string>();
            var sqlParams = new List<SqlParameter>();

            void AddCol(string colName, object val, string pName)
            {
                if (!cols.Contains(colName)) return;
                insertCols.Add($"[{colName}]");
                paramNames.Add(pName);

                object finalVal = val ?? DBNull.Value;
                if (finalVal != DBNull.Value && colTypes.TryGetValue(colName, out string dt))
                {
                    finalVal = EpKieuTheoCot(finalVal.ToString(), dt);
                }
                sqlParams.Add(new SqlParameter(pName, finalVal ?? DBNull.Value));
            }

            AddCol("SoPhieu", maPhieu, "@SoPhieu");
            AddCol("LoaiDon", "PhieuNhap_THEM", "@LoaiDon");
            AddCol("BangDuLieu", "PhieuNhap", "@BangDuLieu");
            AddCol("HanhDong", "THEM", "@HanhDong");
            AddCol("TieuDe", tieuDe, "@TieuDe");
            AddCol("NoiDung", noiDung, "@NoiDung");
            AddCol("MaDoiTuong", maPhieu, "@MaDoiTuong");
            AddCol("MaPhieu", maPhieu, "@MaPhieu");
            AddCol("MaPhieuNhap", maPhieu, "@MaPhieuNhap");
            AddCol("DuLieuDeXuat", payloadJson, "@Payload");
            AddCol("Payload", payloadJson, "@Payload");
            AddCol("ChiTietJson", payloadJson, "@Payload");
            AddCol("TrangThai", "ChoDuyet", "@TrangThai");
            AddCol("TrangThaiDuyet", "ChoDuyet", "@TrangThai");
            AddCol("NguoiLap", nguoiLap, "@NguoiLap");
            AddCol("NguoiTao", nguoiLap, "@NguoiLap");
            AddCol("MaNhanVienTao", maNhanVienTao, "@MaNhanVienTao");
            AddCol("NgayLap", DateTime.Now, "@NgayLap");
            AddCol("NgayTao", DateTime.Now, "@NgayLap");

            if (insertCols.Count == 0) return;

            string sqlIns = $"INSERT INTO [DonDuyet] ({string.Join(", ", insertCols)}) VALUES ({string.Join(", ", paramNames)})";
            using (SqlCommand cmdIns = new SqlCommand(sqlIns, conn, tran))
            {
                foreach (SqlParameter p in sqlParams) cmdIns.Parameters.Add(p);
                cmdIns.ExecuteNonQuery();
            }
        }

        public static string BuildJson(Dictionary<string, string> dict)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            bool first = true;
            foreach (var kv in dict)
            {
                if (!first) sb.Append(",");
                first = false;
                string val = (kv.Value ?? "")
                    .Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "")
                    .Replace("\n", "\\n");
                sb.Append($"\"{kv.Key}\":\"{val}\"");
            }
            sb.Append("}");
            return sb.ToString();
        }
    }
}