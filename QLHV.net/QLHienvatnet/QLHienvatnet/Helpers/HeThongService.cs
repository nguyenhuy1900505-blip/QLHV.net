using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using QLHienvatnet.Data;

namespace QLHienvatnet.Helpers
{
    public static class HeThongService
    {
        public static string VaiTroHienTai { get; set; } = "Admin";
        public static string TenDangNhapHienTai { get; set; } = "admin";
        public static string HoTenHienTai { get; set; } = "";
        public static int? MaNhanVienHienTai { get; set; } = 1;
        public static int? MaTaiKhoanHienTai { get; set; } = null;
        public static event EventHandler NhanVienDaCapNhat;

        public static HashSet<string> QuyenTuyChinhHienTai { get; private set; }
        public static bool? ThaoTacTuyChinhHienTai { get; private set; }

        public static void DangNhap(int? maNhanVien, string tenDangNhap, string vaiTro, string hoTen = "", string chucVu = "", int? maTaiKhoan = null)
        {
            MaNhanVienHienTai = maNhanVien;
            MaTaiKhoanHienTai = maTaiKhoan;
            TenDangNhapHienTai = tenDangNhap ?? "";
            VaiTroHienTai = vaiTro ?? "";
            HoTenHienTai = hoTen ?? "";
            TaiQuyenTheoChucVu(chucVu);
        }

        public static void ThongBaoNhanVienDaCapNhat()
        {
            EventHandler handler = NhanVienDaCapNhat;
            if (handler != null) handler(null, EventArgs.Empty);
        }

        public static void DangXuat()
        {
            MaNhanVienHienTai = null;
            MaTaiKhoanHienTai = null;
            TenDangNhapHienTai = "";
            VaiTroHienTai = "";
            HoTenHienTai = "";
            QuyenTuyChinhHienTai = null;
            ThaoTacTuyChinhHienTai = null;
        }

        public static string LayDuongDanAnhDaiDienHienTai()
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (MaNhanVienHienTai.HasValue && BangTonTai(conn, "NhanVien"))
                    {
                        string path = DocDuongDanAnh(conn, "NhanVien", "MaNhanVien=@Id", MaNhanVienHienTai.Value);
                        if (!string.IsNullOrWhiteSpace(path)) return path;
                    }

                    if (LaKhachHang() && MaTaiKhoanHienTai.HasValue && BangTonTai(conn, "KhachHang"))
                        return DocDuongDanAnh(conn, "KhachHang", "MaTaiKhoan=@Id", MaTaiKhoanHienTai.Value);
                }
            }
            catch { }
            return "";
        }

        private static string DocDuongDanAnh(SqlConnection conn, string table, string where, int id)
        {
            var cols = new System.Collections.Generic.List<string>();
            foreach (string col in new[] { "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh" })
            {
                using (SqlCommand chk = new SqlCommand("SELECT COL_LENGTH(@T, @C)", conn))
                {
                    chk.Parameters.AddWithValue("@T", "dbo." + table);
                    chk.Parameters.AddWithValue("@C", col);
                    object o = chk.ExecuteScalar();
                    if (o != null && o != DBNull.Value) cols.Add(col);
                }
            }
            if (cols.Count == 0) return "";

            string expr = string.Join(", ", cols.ConvertAll(c => "NULLIF(LTRIM(RTRIM(CAST([" + c + "] AS NVARCHAR(500)))), '')"));
            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 COALESCE(" + expr + ") FROM dbo.[" + table + "] WHERE " + where, conn))
            {
                cmd.Parameters.AddWithValue("@Id", id);
                object o = cmd.ExecuteScalar();
                return o == null || o == DBNull.Value ? "" : o.ToString();
            }
        }

        /// <summary>
        /// Hash mật khẩu theo cùng định dạng (SHA256/hex thường) dùng ở form quản lý tài khoản.
        /// </summary>
        public static string HashMatKhau(string plain)
        {
            if (string.IsNullOrEmpty(plain)) return "";
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(plain));
                var sb = new StringBuilder();
                foreach (byte b in bytes) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static void TaiQuyenTheoChucVu(string tenChucVu)
        {
            QuyenTuyChinhHienTai = null;
            ThaoTacTuyChinhHienTai = null;

            if (string.IsNullOrWhiteSpace(tenChucVu)) return;

            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (conn.State != ConnectionState.Open) return;

                    using (SqlCommand chk = new SqlCommand("SELECT OBJECT_ID('dbo.PhanQuyenChucVu', 'U')", conn))
                    {
                        if (chk.ExecuteScalar() == DBNull.Value) return;
                    }

                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT TOP 1 QuyenChucNang, ChoPhepThaoTac FROM dbo.PhanQuyenChucVu WHERE TenChucVu = @Ten", conn))
                    {
                        cmd.Parameters.AddWithValue("@Ten", tenChucVu.Trim());
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                string dsQuyen = r["QuyenChucNang"]?.ToString() ?? "";
                                var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                foreach (string part in dsQuyen.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries))
                                {
                                    set.Add(part.Trim());
                                }
                                QuyenTuyChinhHienTai = set;
                                ThaoTacTuyChinhHienTai = r["ChoPhepThaoTac"] != DBNull.Value && Convert.ToBoolean(r["ChoPhepThaoTac"]);
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback theo vai trò chuẩn
            }
        }

        public static bool CoQuyenXemChucNang(string menuKey, bool macDinh)
        {
            if (string.Equals(menuKey, "TongQuan", StringComparison.OrdinalIgnoreCase))
                return true;

            if (QuyenTuyChinhHienTai != null && QuyenTuyChinhHienTai.Count > 0)
                return QuyenTuyChinhHienTai.Contains(menuKey);

            return macDinh;
        }

        public static bool CoQuyenThaoTacTuyChinh(bool macDinh)
        {
            if (ThaoTacTuyChinhHienTai.HasValue)
                return ThaoTacTuyChinhHienTai.Value;

            return macDinh;
        }

        private static string ChuanHoaVaiTro()
        {
            string raw = (VaiTroHienTai ?? "").Trim().ToLowerInvariant();
            if (raw == "admin" || raw == "quản trị" || raw == "quan tri")
                return "ADMIN";
            if (raw == "captren" || raw == "cap tren" || raw == "cấp trên" || raw == "lanh dao" || raw == "lãnh đạo")
                return "CAP_TREN";
            if (raw == "nhaplieu" || raw == "nhap lieu" || raw == "nhân viên nhập liệu" || raw == "nhan vien nhap lieu")
                return "NHAP_LIEU";
            if (raw.Contains("nhaplieu") || raw.Contains("nhap lieu") || raw.Contains("nhập liệu"))
                return "NHAP_LIEU";
            if (raw == "nhansu" || raw == "nhan su" || raw == "nhân sự" || raw.Contains("nhansu"))
                return "NHAN_SU";
            if (raw == "khachhang" || raw == "khach hang" || raw == "khách hàng" || raw.Contains("khachhang") || raw.Contains("khách hàng"))
                return "KHACH_HANG";
            if (raw == "quantri" || raw == "quan tri" || raw == "quản trị")
                return "ADMIN";
            return raw.ToUpperInvariant();
        }

        public static bool LaAdmin() => ChuanHoaVaiTro() == "ADMIN";
        public static bool LaCapTren() => ChuanHoaVaiTro() == "CAP_TREN";
        public static bool LaNhapLieu() => ChuanHoaVaiTro() == "NHAP_LIEU";
        public static bool LaNhanSu() => ChuanHoaVaiTro() == "NHAN_SU";
        public static bool LaKhachHang() => ChuanHoaVaiTro() == "KHACH_HANG";

        public static bool LaAdminHoacCapTren()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN";
        }

        // ================= QUYỀN XEM =================
        public static bool CoQuyenXemHienVat()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN" || vt == "NHAP_LIEU";
        }

        public static bool CoQuyenXemPhieuNhap()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "NHAP_LIEU";
        }

        public static bool CoQuyenXemNhanVien()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN" || vt == "NHAN_SU";
        }

        public static bool CoQuyenXemTaiKhoan()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "NHAN_SU";
        }

        public static bool CoQuyenXemBaoCaoThongKe()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN";
        }

        public static bool CoQuyenXemPheDuyetDon()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN";
        }

        // ================= QUYỀN THAO TÁC =================
        public static bool CoQuyenThaoTacHienVat()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAP_LIEU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacLoaiHienVat()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAP_LIEU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacKhoHienVat()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAP_LIEU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacPhongTrungBay()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAP_LIEU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacPhieuNhap()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAP_LIEU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacNhanVien()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAN_SU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacTaiKhoan()
        {
            string vt = ChuanHoaVaiTro();
            bool baseQuy = vt == "ADMIN" || vt == "NHAN_SU";
            return CoQuyenThaoTacTuyChinh(baseQuy);
        }

        public static bool CoQuyenThaoTacBaoCaoThongKe()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN";
        }

        public static bool CoQuyenThaoTacPheDuyetDon()
        {
            string vt = ChuanHoaVaiTro();
            return vt == "ADMIN" || vt == "CAP_TREN";
        }

        public static void KiemTraQuyen(bool coQuyen, string moTaQuyen)
        {
            if (!coQuyen)
                throw new UnauthorizedAccessException($"Tài khoản '{TenDangNhapHienTai}' ({VaiTroHienTai}) không có quyền: {moTaQuyen}.");
        }

        public static void ApDungCheDoChiXem(Control parent, bool choPhepThaoTac)
        {
            if (parent == null || choPhepThaoTac) return;

            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    string txt = (btn.Text ?? "").Trim().ToLowerInvariant();
                    string name = (btn.Name ?? "").Trim().ToLowerInvariant();

                    bool laNutThaoTac =
                        txt.Contains("thêm") || txt.Contains("sửa") || txt.Contains("xóa") || txt.Contains("xoá") ||
                        txt.Contains("lưu") || txt.Contains("lập phiếu") || txt.Contains("tạo phiếu") ||
                        txt.Contains("nhập") || txt.Contains("duyệt") || txt.Contains("từ chối") || txt.Contains("hủy") ||
                        txt.Contains("gửi duyệt") || txt.Contains("tạo đơn") ||
                        name.Contains("them") || name.Contains("sua") || name.Contains("xoa") ||
                        name.Contains("luu") || name.Contains("lapphieu") || name.Contains("add") ||
                        name.Contains("edit") || name.Contains("delete") || name.Contains("save");

                    if (laNutThaoTac)
                    {
                        btn.Enabled = false;
                        btn.BackColor = Color.FromArgb(203, 213, 225);
                        btn.ForeColor = Color.FromArgb(100, 116, 139);
                    }
                }
                else if (c is TextBoxBase tb)
                {
                    tb.ReadOnly = true;
                }
                else if (c is ComboBox ||
                         c is DateTimePicker ||
                         c is NumericUpDown ||
                         c is CheckBox ||
                         c is CheckedListBox ||
                         c is RadioButton)
                {
                    c.Enabled = false;
                }

                if (c.HasChildren)
                {
                    ApDungCheDoChiXem(c, choPhepThaoTac);
                }
            }
        }

        public static int LayMaTaiKhoanHienTai(SqlConnection conn, SqlTransaction tran = null)
        {
            const string sql = @"
                SELECT TOP 1 MaTaiKhoan
                FROM TaiKhoan
                WHERE TenDangNhap = @User
                ORDER BY MaTaiKhoan ASC";

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                cmd.Parameters.AddWithValue("@User", TenDangNhapHienTai ?? "admin");
                object res = cmd.ExecuteScalar();
                if (res != null && res != DBNull.Value)
                    return Convert.ToInt32(res);
            }

            using (SqlCommand cmdFallback = new SqlCommand("SELECT TOP 1 MaTaiKhoan FROM TaiKhoan ORDER BY MaTaiKhoan ASC", conn, tran))
            {
                object res = cmdFallback.ExecuteScalar();
                return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 1;
            }
        }

        public static int LayMaNhanVienHienTai(SqlConnection conn, SqlTransaction tran = null)
        {
            if (MaNhanVienHienTai.HasValue && MaNhanVienHienTai.Value > 0)
            {
                using (SqlCommand chk = new SqlCommand("SELECT COUNT(1) FROM NhanVien WHERE MaNhanVien = @Id", conn, tran))
                {
                    chk.Parameters.AddWithValue("@Id", MaNhanVienHienTai.Value);
                    if (Convert.ToInt32(chk.ExecuteScalar()) > 0)
                        return MaNhanVienHienTai.Value;
                }
            }

            using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 MaNhanVien FROM NhanVien ORDER BY MaNhanVien ASC", conn, tran))
            {
                object res = cmd.ExecuteScalar();
                return res != null && res != DBNull.Value ? Convert.ToInt32(res) : 1;
            }
        }

        /// <summary>
        /// Tạo đơn đề nghị (Thêm / Sửa / Xóa) gửi vào DonDuyet để Cấp trên / Admin phê duyệt.
        /// </summary>
        public static void GuiPhieuBaoCaoDuyet(
            SqlConnection conn,
            SqlTransaction tran,
            string loaiDon,
            string bangDuLieu,
            string hanhDong,
            string tieuDe,
            string noiDung,
            int? maDoiTuong,
            Dictionary<string, object> duLieuDeXuat)
        {
            int maNvTao = LayMaNhanVienHienTai(conn, tran);
            string jsonPayload = duLieuDeXuat != null ? SerializeDict(duLieuDeXuat) : null;

            using (SqlCommand cmd = new SqlCommand("dbo.sp_LapPhieuBaoCaoDuyet", conn, tran))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@LoaiDon", loaiDon);
                cmd.Parameters.AddWithValue("@BangDuLieu", bangDuLieu);
                cmd.Parameters.AddWithValue("@HanhDong", hanhDong);
                cmd.Parameters.AddWithValue("@TieuDe", tieuDe);
                cmd.Parameters.AddWithValue("@NoiDung", (object)noiDung ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaDoiTuong", (object)maDoiTuong ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DuLieuDeXuat", (object)jsonPayload ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@MaNhanVienTao", maNvTao);
                cmd.ExecuteNonQuery();
            }
        }

        public static void GhiLichSuDangNhap(int maTaiKhoan, bool thanhCong, string ghiChu = "")
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "LichSuDangNhap")) return;
                    var cols = LayDanhSachCotBang(conn, null, "LichSuDangNhap");
                    bool coIp = ChonCot(cols, "DiaChiIP") != null;
                    bool coGhiChu = ChonCot(cols, "GhiChu") != null;
                    string sql = "INSERT INTO LichSuDangNhap (MaTaiKhoan, ThoiGian, TrangThai"
                        + (coIp ? ", DiaChiIP" : "")
                        + (coGhiChu ? ", GhiChu" : "")
                        + ") VALUES (@MaTK, GETDATE(), @TT"
                        + (coIp ? ", @IP" : "")
                        + (coGhiChu ? ", @GC" : "")
                        + ")";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", maTaiKhoan);
                        cmd.Parameters.AddWithValue("@TT", thanhCong ? "Thành công" : "Thất bại");
                        if (coIp) cmd.Parameters.AddWithValue("@IP", LayDiaChiIPMay());
                        if (coGhiChu) cmd.Parameters.AddWithValue("@GC", (object)(ghiChu ?? "") ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private static void DamBaoBangThongBaoTaiKhoan(SqlConnection conn)
        {
            try
            {
                if (BangTonTai(conn, "ThongBaoTaiKhoan")) return;
                using (SqlCommand cmd = new SqlCommand(@"
                    IF OBJECT_ID('dbo.ThongBaoTaiKhoan','U') IS NULL
                    CREATE TABLE dbo.ThongBaoTaiKhoan (
                        MaThongBao INT IDENTITY(1,1) PRIMARY KEY,
                        MaTaiKhoanNhan INT NOT NULL,
                        TieuDe NVARCHAR(200) NOT NULL,
                        NoiDung NVARCHAR(1000) NULL,
                        LienKet NVARCHAR(300) NULL,
                        DaDoc BIT DEFAULT 0,
                        NgayTao DATETIME DEFAULT GETDATE()
                    )", conn))
                { cmd.ExecuteNonQuery(); }
            }
            catch { }
        }

        public static void TaoThongBao(int maNhanVienNhan, string tieuDe, string noiDung, string lienKet = null)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "ThongBao")) return;
                    using (SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO ThongBao (MaNhanVienNhan, TieuDe, NoiDung, LienKet, DaDoc, NgayTao)
                        VALUES (@MaNV, @TD, @ND, @LK, 0, GETDATE())", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", maNhanVienNhan);
                        cmd.Parameters.AddWithValue("@TD", (object)(tieuDe ?? "") ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ND", (object)(noiDung ?? "") ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@LK", (object)lienKet ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public static void TaoThongBaoTaiKhoan(int maTaiKhoanNhan, string tieuDe, string noiDung, string lienKet = null)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    DamBaoBangThongBaoTaiKhoan(conn);
                    if (!BangTonTai(conn, "ThongBaoTaiKhoan")) return;
                    using (SqlCommand cmd = new SqlCommand(@"
                        INSERT INTO ThongBaoTaiKhoan (MaTaiKhoanNhan, TieuDe, NoiDung, LienKet, DaDoc, NgayTao)
                        VALUES (@MaTK, @TD, @ND, @LK, 0, GETDATE())", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", maTaiKhoanNhan);
                        cmd.Parameters.AddWithValue("@TD", (object)(tieuDe ?? "") ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ND", (object)(noiDung ?? "") ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@LK", (object)lienKet ?? DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public static void DamBaoBangBaiDangDauGia(SqlConnection conn)
        {
            try
            {
                if (BangTonTai(conn, "BaiDangDauGia")) return;
                using (SqlCommand cmd = new SqlCommand(@"
                    IF OBJECT_ID('dbo.BaiDangDauGia','U') IS NULL
                    CREATE TABLE dbo.BaiDangDauGia (
                        MaBaiDang INT IDENTITY(1,1) PRIMARY KEY,
                        TieuDe NVARCHAR(300) NOT NULL,
                        NoiDung NVARCHAR(MAX) NULL,
                        MaPhien INT NULL,
                        MaHienVat INT NULL,
                        AnhDaiDien NVARCHAR(500) NULL,
                        MaNhanVienTao INT NULL,
                        NgayDang DATETIME DEFAULT GETDATE(),
                        TrangThai NVARCHAR(50) DEFAULT N'DaDang',
                        GhiChu NVARCHAR(500) NULL
                    )", conn))
                { cmd.ExecuteNonQuery(); }
            }
            catch { }
        }

        public static int DemThongBaoChuaDoc(int maNhanVien)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "ThongBao")) return 0;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM ThongBao WHERE MaNhanVienNhan=@MaNV AND ISNULL(DaDoc,0)=0", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", maNhanVien);
                        object o = cmd.ExecuteScalar();
                        return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
                    }
                }
            }
            catch { return 0; }
        }

        public static int DemThongBaoChuaDocTaiKhoan(int maTaiKhoan)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    DamBaoBangThongBaoTaiKhoan(conn);
                    if (!BangTonTai(conn, "ThongBaoTaiKhoan")) return 0;
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT COUNT(*) FROM ThongBaoTaiKhoan WHERE MaTaiKhoanNhan=@MaTK AND ISNULL(DaDoc,0)=0", conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", maTaiKhoan);
                        object o = cmd.ExecuteScalar();
                        return o == null || o == DBNull.Value ? 0 : Convert.ToInt32(o);
                    }
                }
            }
            catch { return 0; }
        }

        public static DataTable LayThongBao(int maNhanVien, int top = 100)
        {
            var dt = new DataTable();
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "ThongBao")) return dt;
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP (@Top) MaThongBao, TieuDe, NoiDung, LienKet, ISNULL(DaDoc,0) AS DaDoc, NgayTao
                        FROM ThongBao WHERE MaNhanVienNhan=@MaNV
                        ORDER BY ISNULL(DaDoc,0) ASC, NgayTao DESC, MaThongBao DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@Top", top);
                        cmd.Parameters.AddWithValue("@MaNV", maNhanVien);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    }
                }
            }
            catch { }
            return dt;
        }

        public static DataTable LayThongBaoTaiKhoan(int maTaiKhoan, int top = 100)
        {
            var dt = new DataTable();
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    DamBaoBangThongBaoTaiKhoan(conn);
                    if (!BangTonTai(conn, "ThongBaoTaiKhoan")) return dt;
                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT TOP (@Top) MaThongBao, TieuDe, NoiDung, LienKet, ISNULL(DaDoc,0) AS DaDoc, NgayTao
                        FROM ThongBaoTaiKhoan WHERE MaTaiKhoanNhan=@MaTK
                        ORDER BY ISNULL(DaDoc,0) ASC, NgayTao DESC, MaThongBao DESC", conn))
                    {
                        cmd.Parameters.AddWithValue("@Top", top);
                        cmd.Parameters.AddWithValue("@MaTK", maTaiKhoan);
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                    }
                }
            }
            catch { }
            return dt;
        }

        public static void DanhDauThongBaoDaDoc(int maNhanVien, int? maThongBao = null)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "ThongBao")) return;
                    string sql = "UPDATE ThongBao SET DaDoc=1 WHERE MaNhanVienNhan=@MaNV" + (maThongBao.HasValue ? " AND MaThongBao=@MaTB" : "");
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaNV", maNhanVien);
                        if (maThongBao.HasValue) cmd.Parameters.AddWithValue("@MaTB", maThongBao.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public static void DanhDauThongBaoTaiKhoanDaDoc(int maTaiKhoan, int? maThongBao = null)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    DamBaoBangThongBaoTaiKhoan(conn);
                    if (!BangTonTai(conn, "ThongBaoTaiKhoan")) return;
                    string sql = "UPDATE ThongBaoTaiKhoan SET DaDoc=1 WHERE MaTaiKhoanNhan=@MaTK" + (maThongBao.HasValue ? " AND MaThongBao=@MaTB" : "");
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaTK", maTaiKhoan);
                        if (maThongBao.HasValue) cmd.Parameters.AddWithValue("@MaTB", maThongBao.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        public static DataRow LayDonDuyetTheoMa(int maDon)
        {
            try
            {
                using (SqlConnection conn = Db.GetConnection())
                {
                    conn.Open();
                    if (!BangTonTai(conn, "DonDuyet")) return null;
                    bool coNv = BangTonTai(conn, "NhanVien");
                    string sql = @"
                        SELECT TOP 1 dd.*,
                               " + (coNv ? "ISNULL(nvTao.HoTen, N'—')" : "N'—'") + @" AS NguoiLap,
                               " + (coNv ? "ISNULL(nvDuyet.HoTen, N'—')" : "N'—'") + @" AS NguoiDuyet
                        FROM DonDuyet dd
                        " + (coNv ? "LEFT JOIN NhanVien nvTao ON dd.MaNhanVienTao = nvTao.MaNhanVien LEFT JOIN NhanVien nvDuyet ON dd.MaNhanVienDuyet = nvDuyet.MaNhanVien" : "") + @"
                        WHERE dd.MaDon = @MaDon";
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaDon", maDon);
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd)) da.Fill(dt);
                        return dt.Rows.Count > 0 ? dt.Rows[0] : null;
                    }
                }
            }
            catch { return null; }
        }

        private static bool BangTonTai(SqlConnection conn, string tableName)
        {
            try
            {
                using (SqlCommand cmd = new SqlCommand("SELECT OBJECT_ID(@T,'U')", conn))
                {
                    cmd.Parameters.AddWithValue("@T", "dbo." + tableName);
                    object o = cmd.ExecuteScalar();
                    return o != null && o != DBNull.Value;
                }
            }
            catch { return false; }
        }

        private static string LayDiaChiIPMay()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork) return ip.ToString();
            }
            catch { }
            return "127.0.0.1";
        }

        public static void GhiNhatKy(string hanhDong, string doiTuong, int? maDoiTuong, string noiDung)
        {
            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();
                int maNv = LayMaNhanVienHienTai(conn, null);

                using (SqlCommand cmd = new SqlCommand(@"
                    INSERT INTO NhatKyHeThong (MaNhanVien, HanhDong, DoiTuong, MaDoiTuong, NoiDung)
                    VALUES (@Nv, @Hd, @Dt, @MaDt, @Nd)", conn))
                {
                    cmd.Parameters.AddWithValue("@Nv", maNv);
                    cmd.Parameters.AddWithValue("@Hd", hanhDong);
                    cmd.Parameters.AddWithValue("@Dt", doiTuong);
                    cmd.Parameters.AddWithValue("@MaDt", (object)maDoiTuong ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Nd", (object)noiDung ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static void PheDuyetPhieu(int maDon, bool chapNhan, string lyDoTuChoi)
        {
            KiemTraQuyen(CoQuyenThaoTacPheDuyetDon(), "phê duyệt hoặc từ chối phiếu");

            using (SqlConnection conn = Db.GetConnection())
            {
                conn.Open();
                using (SqlTransaction tran = conn.BeginTransaction())
                {
                    int maNvDuyet = LayMaNhanVienHienTai(conn, tran);

                    string bangDuLieu, hanhDong, tieuDe, jsonPayload;
                    int? maDoiTuong, maNhanVienTao;

                    using (SqlCommand cmdGet = new SqlCommand(@"
                        SELECT BangDuLieu, HanhDong, TieuDe, MaDoiTuong, DuLieuDeXuat, MaNhanVienTao
                        FROM DonDuyet
                        WHERE MaDon = @MaDon AND TrangThai = N'ChoDuyet'", conn, tran))
                    {
                        cmdGet.Parameters.AddWithValue("@MaDon", maDon);
                        using (SqlDataReader r = cmdGet.ExecuteReader())
                        {
                            if (!r.Read())
                                throw new InvalidOperationException("Phiếu không tồn tại hoặc đã được xử lý.");

                            bangDuLieu = r["BangDuLieu"]?.ToString();
                            hanhDong = r["HanhDong"]?.ToString();
                            tieuDe = r["TieuDe"]?.ToString();
                            maDoiTuong = r["MaDoiTuong"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaDoiTuong"]);
                            jsonPayload = r["DuLieuDeXuat"] == DBNull.Value ? null : r["DuLieuDeXuat"].ToString();
                            maNhanVienTao = r["MaNhanVienTao"] == DBNull.Value ? (int?)null : Convert.ToInt32(r["MaNhanVienTao"]);
                        }
                    }

                    if (chapNhan && string.Equals(bangDuLieu, "HienVat", StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase) && maDoiTuong.HasValue)
                        {
                            using (SqlCommand cmdApp = new SqlCommand(
                                "UPDATE HienVat SET TrangThaiDuyet = N'DaDuyet', MaNhanVienDuyet = @Nv WHERE MaHienVat = @Id", conn, tran))
                            {
                                cmdApp.Parameters.AddWithValue("@Nv", maNvDuyet);
                                cmdApp.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                cmdApp.ExecuteNonQuery();
                            }
                        }
                        else if (string.Equals(hanhDong, "SUA", StringComparison.OrdinalIgnoreCase)
                            && maDoiTuong.HasValue
                            && !string.IsNullOrWhiteSpace(jsonPayload))
                        {
                            var data = DeserializeDict(jsonPayload);
                            if (data != null)
                            {
                                using (SqlCommand cmdUpd = new SqlCommand(@"
                                    UPDATE HienVat SET
                                        TenHienVat = @TenHienVat,
                                        MaLoai = @MaLoai,
                                        HinhThucTiepNhan = @HinhThucTiepNhan,
                                        MaNguoiGiao = @MaNguoiGiao,
                                        MaPhong = @MaPhong,
                                        MaKho = @MaKho,
                                        ThoiKy = @ThoiKy,
                                        NienDai = @NienDai,
                                        XuatXu = @XuatXu,
                                        ChatLieu = @ChatLieu,
                                        KichThuoc = @KichThuoc,
                                        TrongLuong = @TrongLuong,
                                        HinhAnh = @HinhAnh,
                                        GiaTriUocTinh = @GiaTriUocTinh,
                                        GiaMua = @GiaMua,
                                        GiaTriThucTe = @GiaTriThucTe,
                                        TinhTrang = @TinhTrang,
                                        MoTa = @MoTa,
                                        TrangThaiDuyet = N'DaDuyet',
                                        MaNhanVienDuyet = @MaNhanVienDuyet
                                    WHERE MaHienVat = @MaHienVat", conn, tran))
                                {
                                    cmdUpd.Parameters.AddWithValue("@TenHienVat", LayChuoi(data, "TenHienVat") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@MaLoai", LayIntNull(data, "MaLoai") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@HinhThucTiepNhan", LayChuoi(data, "HinhThucTiepNhan") ?? "HienTang");
                                    cmdUpd.Parameters.AddWithValue("@MaNguoiGiao", LayIntNull(data, "MaNguoiGiao") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@MaPhong", LayIntNull(data, "MaPhong") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@MaKho", LayIntNull(data, "MaKho") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@ThoiKy", LayChuoi(data, "ThoiKy") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@NienDai", LayChuoi(data, "NienDai") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@XuatXu", LayChuoi(data, "XuatXu") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@ChatLieu", LayChuoi(data, "ChatLieu") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@KichThuoc", LayChuoi(data, "KichThuoc") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@TrongLuong", LayChuoi(data, "TrongLuong") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@HinhAnh", LayChuoi(data, "HinhAnh") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@GiaTriUocTinh", LayDecimal(data, "GiaTriUocTinh"));
                                    cmdUpd.Parameters.AddWithValue("@GiaMua", LayDecimal(data, "GiaMua"));
                                    cmdUpd.Parameters.AddWithValue("@GiaTriThucTe", LayDecimal(data, "GiaTriThucTe"));
                                    cmdUpd.Parameters.AddWithValue("@TinhTrang", LayChuoi(data, "TinhTrang") ?? "Tốt");
                                    cmdUpd.Parameters.AddWithValue("@MoTa", LayChuoi(data, "MoTa") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@MaNhanVienDuyet", maNvDuyet);
                                    cmdUpd.Parameters.AddWithValue("@MaHienVat", maDoiTuong.Value);
                                    cmdUpd.ExecuteNonQuery();
                                }
                            }
                        }
                        else if (string.Equals(hanhDong, "XOA", StringComparison.OrdinalIgnoreCase) && maDoiTuong.HasValue)
                        {
                            using (SqlCommand cmdDel = new SqlCommand(
                                "UPDATE HienVat SET TrangThaiXoa = 1, MaNhanVienDuyet = @Nv WHERE MaHienVat = @Id", conn, tran))
                            {
                                cmdDel.Parameters.AddWithValue("@Nv", maNvDuyet);
                                cmdDel.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                cmdDel.ExecuteNonQuery();
                            }
                        }
                    }
                    else if (chapNhan && string.Equals(bangDuLieu, "LoaiHienVat", StringComparison.OrdinalIgnoreCase))
                    {
                        if (string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase) && maDoiTuong.HasValue)
                        {
                            using (SqlCommand cmdApp = new SqlCommand(
                                "UPDATE LoaiHienVat SET TrangThaiDuyet = N'DaDuyet' WHERE MaLoai = @Id", conn, tran))
                            {
                                cmdApp.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                cmdApp.ExecuteNonQuery();
                            }
                        }
                        else if (string.Equals(hanhDong, "SUA", StringComparison.OrdinalIgnoreCase)
                            && maDoiTuong.HasValue
                            && !string.IsNullOrWhiteSpace(jsonPayload))
                        {
                            var data = DeserializeDict(jsonPayload);
                            if (data != null)
                            {
                                using (SqlCommand cmdUpd = new SqlCommand(@"
                                    UPDATE LoaiHienVat SET
                                        TenLoai = @TenLoai,
                                        MoTa = @MoTa,
                                        TrangThaiDuyet = N'DaDuyet'
                                    WHERE MaLoai = @MaLoai", conn, tran))
                                {
                                    cmdUpd.Parameters.AddWithValue("@TenLoai", LayChuoi(data, "TenLoai") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@MoTa", LayChuoi(data, "MoTa") ?? (object)DBNull.Value);
                                    cmdUpd.Parameters.AddWithValue("@MaLoai", maDoiTuong.Value);
                                    cmdUpd.ExecuteNonQuery();
                                }
                            }
                        }
                        else if (string.Equals(hanhDong, "XOA", StringComparison.OrdinalIgnoreCase) && maDoiTuong.HasValue)
                        {
                            using (SqlCommand cmdDel = new SqlCommand(
                                "UPDATE LoaiHienVat SET TrangThaiXoa = 1 WHERE MaLoai = @Id", conn, tran))
                            {
                                cmdDel.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                cmdDel.ExecuteNonQuery();
                            }
                        }
                    }
                    else if (string.Equals(bangDuLieu, "NhanVien", StringComparison.OrdinalIgnoreCase))
                    {
                        var data = !string.IsNullOrWhiteSpace(jsonPayload)
                            ? DeserializeDict(jsonPayload)
                            : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

                        if (chapNhan)
                            ApDungDonNhanVien(conn, tran, data, hanhDong, maDoiTuong);

                        string chucVuMoi = LayChuoi(data, "ChucVu");
                        string quyenChucNang = LayChuoi(data, "QuyenChucNang");
                        bool choPhepThaoTacMoi = LayIntNull(data, "ChoPhepThaoTac") == 1;

                        if (chapNhan && !string.IsNullOrWhiteSpace(chucVuMoi) && !string.IsNullOrWhiteSpace(quyenChucNang))
                        {
                            using (SqlCommand cmdRole = new SqlCommand(@"
                                IF OBJECT_ID('dbo.PhanQuyenChucVu', 'U') IS NOT NULL
                                BEGIN
                                    IF EXISTS (SELECT 1 FROM dbo.PhanQuyenChucVu WHERE TenChucVu = @TenCV)
                                        UPDATE dbo.PhanQuyenChucVu
                                        SET QuyenChucNang = @Quyen, ChoPhepThaoTac = @ThaoTac
                                        WHERE TenChucVu = @TenCV;
                                    ELSE
                                        INSERT INTO dbo.PhanQuyenChucVu (TenChucVu, VaiTroGoc, QuyenChucNang, ChoPhepThaoTac)
                                        VALUES (@TenCV, N'NhapLieu', @Quyen, @ThaoTac);
                                END", conn, tran))
                            {
                                cmdRole.Parameters.AddWithValue("@TenCV", chucVuMoi.Trim());
                                cmdRole.Parameters.AddWithValue("@Quyen", quyenChucNang.Trim());
                                cmdRole.Parameters.AddWithValue("@ThaoTac", choPhepThaoTacMoi ? 1 : 0);
                                cmdRole.ExecuteNonQuery();
                            }
                        }
                    }
                    else if (string.Equals(bangDuLieu, "TaiKhoan", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(bangDuLieu, "PhongTrungBay", StringComparison.OrdinalIgnoreCase) ||
                             string.Equals(bangDuLieu, "KhoHienVat", StringComparison.OrdinalIgnoreCase))
                    {
                        var data = !string.IsNullOrWhiteSpace(jsonPayload)
                            ? DeserializeDict(jsonPayload)
                            : new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
                        ApDungDonDuyetBang(conn, tran, bangDuLieu, data, hanhDong, maDoiTuong, chapNhan);
                    }
                    else if (string.Equals(bangDuLieu, "PhieuNhap", StringComparison.OrdinalIgnoreCase))
                    {
                        if (maDoiTuong.HasValue)
                        {
                            var cols = LayDanhSachCotBang(conn, tran, "PhieuNhap");
                            string colId = ChonCot(cols, "MaPhieu", "MaPhieuNhap", "ID");
                            string colTt = ChonCot(cols, "TrangThai");
                            if (colId != null && colTt != null)
                            {
                                using (SqlCommand cmd = new SqlCommand(
                                    $"UPDATE PhieuNhap SET [{colTt}] = @Tt WHERE [{colId}] = @Id", conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@Tt", chapNhan ? "DaDuyet" : "TuChoi");
                                    cmd.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                        }
                    }
                    else if (!chapNhan)
                    {
                        if (string.Equals(bangDuLieu, "HienVat", StringComparison.OrdinalIgnoreCase)
                            && string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase)
                            && maDoiTuong.HasValue)
                        {
                            using (SqlCommand cmdRej = new SqlCommand(
                                "UPDATE HienVat SET TrangThaiDuyet = N'TuChoi', MaNhanVienDuyet = @Nv WHERE MaHienVat = @Id", conn, tran))
                            {
                                cmdRej.Parameters.AddWithValue("@Nv", maNvDuyet);
                                cmdRej.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                cmdRej.ExecuteNonQuery();
                            }
                        }
                        else if (string.Equals(bangDuLieu, "LoaiHienVat", StringComparison.OrdinalIgnoreCase)
                            && string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase)
                            && maDoiTuong.HasValue)
                        {
                            using (SqlCommand cmdRej = new SqlCommand(
                                "UPDATE LoaiHienVat SET TrangThaiDuyet = N'TuChoi' WHERE MaLoai = @Id", conn, tran))
                            {
                                cmdRej.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                                cmdRej.ExecuteNonQuery();
                            }
                        }
                    }

                    using (SqlCommand cmdDon = new SqlCommand(@"
                        UPDATE DonDuyet SET
                            TrangThai = @TrangThai,
                            MaNhanVienDuyet = @Nv,
                            NgayDuyet = GETDATE(),
                            LyDoTuChoi = @LyDo
                        WHERE MaDon = @MaDon", conn, tran))
                    {
                        cmdDon.Parameters.AddWithValue("@TrangThai", chapNhan ? "DaDuyet" : "TuChoi");
                        cmdDon.Parameters.AddWithValue("@Nv", maNvDuyet);
                        cmdDon.Parameters.AddWithValue("@LyDo", chapNhan ? (object)DBNull.Value : (string.IsNullOrWhiteSpace(lyDoTuChoi) ? (object)DBNull.Value : lyDoTuChoi.Trim()));
                        cmdDon.Parameters.AddWithValue("@MaDon", maDon);
                        cmdDon.ExecuteNonQuery();
                    }

                    using (SqlCommand cmdLog = new SqlCommand(@"
                        INSERT INTO NhatKyHeThong (MaNhanVien, HanhDong, DoiTuong, MaDoiTuong, NoiDung)
                        VALUES (@Nv, @Hd, @Dt, @MaDt, @Nd)", conn, tran))
                    {
                        cmdLog.Parameters.AddWithValue("@Nv", maNvDuyet);
                        cmdLog.Parameters.AddWithValue("@Hd", chapNhan ? "Duyệt phiếu" : "Từ chối phiếu");
                        cmdLog.Parameters.AddWithValue("@Dt", "DonDuyet");
                        cmdLog.Parameters.AddWithValue("@MaDt", maDon);
                        cmdLog.Parameters.AddWithValue("@Nd", chapNhan ? $"Đã duyệt phiếu #{maDon}: {tieuDe}" : $"Từ chối phiếu #{maDon}: {lyDoTuChoi}");
                        cmdLog.ExecuteNonQuery();
                    }

                    if (maNhanVienTao.HasValue && maNhanVienTao.Value > 0)
                    {
                        string td = chapNhan ? "Phiếu của bạn đã được duyệt" : "Phiếu của bạn bị từ chối";
                        string nd = chapNhan
                            ? $"Phiếu #{maDon} - {tieuDe} đã được duyệt."
                            : $"Phiếu #{maDon} - {tieuDe} bị từ chối. Lý do: {(string.IsNullOrWhiteSpace(lyDoTuChoi) ? "Không có" : lyDoTuChoi.Trim())}";
                        if (BangTonTai(conn, "ThongBao"))
                        {
                            using (SqlCommand cmdTb = new SqlCommand(@"
                                INSERT INTO ThongBao (MaNhanVienNhan, TieuDe, NoiDung, LienKet, DaDoc, NgayTao)
                                VALUES (@MaNV, @TD, @ND, @LK, 0, GETDATE())", conn, tran))
                            {
                                cmdTb.Parameters.AddWithValue("@MaNV", maNhanVienTao.Value);
                                cmdTb.Parameters.AddWithValue("@TD", td);
                                cmdTb.Parameters.AddWithValue("@ND", nd);
                                cmdTb.Parameters.AddWithValue("@LK", "/DonDuyet/" + maDon);
                                cmdTb.ExecuteNonQuery();
                            }
                        }
                    }

                    tran.Commit();
                }
            }
        }

        private static string LayTenCotNhanVien(SqlConnection conn, SqlTransaction tran, params string[] candidates)
        {
            return ChonCot(LayDanhSachCotBang(conn, tran, "NhanVien"), candidates);
        }

        private static HashSet<string> LayDanhSachCotBang(SqlConnection conn, SqlTransaction tran, string tableName)
        {
            var cols = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @Table", conn, tran))
            {
                cmd.Parameters.AddWithValue("@Table", tableName);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        cols.Add(r.GetString(0));
                }
            }
            return cols;
        }

        private static string ChonCot(HashSet<string> cols, params string[] candidates)
        {
            foreach (var c in candidates)
            {
                if (cols.Contains(c)) return c;
            }
            return null;
        }

        /// <summary>
        /// Áp dụng đơn duyệt của TaiKhoan / PhongTrungBay / KhoHienVat vào bảng tương ứng
        /// trong cùng transaction với DonDuyet.
        /// </summary>
        private static void ApDungDonDuyetBang(
            SqlConnection conn,
            SqlTransaction tran,
            string bangDuLieu,
            Dictionary<string, object> data,
            string hanhDong,
            int? maDoiTuong,
            bool chapNhan)
        {
            bool laTaiKhoan = string.Equals(bangDuLieu, "TaiKhoan", StringComparison.OrdinalIgnoreCase);
            string table = laTaiKhoan ? "TaiKhoan"
                : string.Equals(bangDuLieu, "PhongTrungBay", StringComparison.OrdinalIgnoreCase) ? "PhongTrungBay"
                : "KhoHienVat";

            var cols = LayDanhSachCotBang(conn, tran, table);
            if (cols.Count == 0) return;

            string colId = laTaiKhoan
                ? ChonCot(cols, "MaTaiKhoan", "ID")
                : table == "PhongTrungBay"
                    ? ChonCot(cols, "MaPhong", "ID")
                    : ChonCot(cols, "MaKho", "ID");
            if (colId == null) return;
            string colDuyet = ChonCot(cols, "TrangThaiDuyet");

            if (!chapNhan)
            {
                // Từ chối: chỉ đánh dấu trạng thái, không áp dữ liệu đề xuất.
                if (colDuyet != null && maDoiTuong.HasValue)
                {
                    using (SqlCommand cmd = new SqlCommand(
                        $"UPDATE {table} SET [{colDuyet}] = N'TuChoi' WHERE [{colId}] = @Id", conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                        cmd.ExecuteNonQuery();
                    }
                }
                return;
            }

            if (string.Equals(hanhDong, "XOA", StringComparison.OrdinalIgnoreCase) && maDoiTuong.HasValue)
            {
                string colXoa = ChonCot(cols, "TrangThaiXoa");
                string sql;
                if (colXoa != null)
                    sql = $"UPDATE {table} SET [{colXoa}] = 1 WHERE [{colId}] = @Id";
                else if (laTaiKhoan)
                    sql = $"UPDATE {table} SET [TrangThai] = N'Tạm khóa' WHERE [{colId}] = @Id";
                else
                    sql = $"DELETE FROM {table} WHERE [{colId}] = @Id";
                using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                    cmd.ExecuteNonQuery();
                }
                return;
            }

            var fields = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            if (laTaiKhoan)
            {
                GanTruongChuoi(fields, cols, LayChuoi(data, "TenDangNhap"), "TenDangNhap", "TenTK", "Username");
                GanTruongChuoi(fields, cols,
                    string.IsNullOrWhiteSpace(LayChuoi(data, "MatKhau")) ? "123456" : LayChuoi(data, "MatKhau"), "MatKhau");
                GanTruongChuoi(fields, cols, ChuanHoaVaiTroDuLieu(LayChuoi(data, "VaiTro")), "VaiTro");
                GanTruongChuoi(fields, cols,
                    string.IsNullOrWhiteSpace(LayChuoi(data, "TrangThai")) ? "Hoạt động" : LayChuoi(data, "TrangThai"), "TrangThai");
                string maNv = LayChuoi(data, "MaNhanVien");
                int maNvInt;
                if (!string.IsNullOrWhiteSpace(maNv) && int.TryParse(maNv, out maNvInt))
                    GanTruongGiaTri(fields, cols, maNvInt, "MaNhanVien");
            }
            else
            {
                string tenCot = table == "PhongTrungBay" ? "TenPhong" : "TenKho";
                GanTruongChuoi(fields, cols, LayChuoi(data, tenCot), tenCot);
                GanTruongChuoi(fields, cols, LayChuoi(data, "ViTri"), "ViTri");
                GanTruongChuoi(fields, cols, LayChuoi(data, "MoTa"), "MoTa");
                GanTruongChuoi(fields, cols,
                    string.IsNullOrWhiteSpace(LayChuoi(data, "TrangThai")) ? null : LayChuoi(data, "TrangThai"), "TrangThai");
                string sucChua = LayChuoi(data, "SucChua");
                int sucChuaInt;
                if (!string.IsNullOrWhiteSpace(sucChua) && int.TryParse(sucChua, out sucChuaInt))
                    GanTruongGiaTri(fields, cols, sucChuaInt, "SucChua");
                if (colDuyet != null)
                    fields[colDuyet] = "DaDuyet";
            }

            // Phòng trưng bày được tạo sẵn ở trạng thái Chờ duyệt nên luôn UPDATE theo MaPhong.
            bool capNhat = maDoiTuong.HasValue &&
                (!string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase) ||
                 !laTaiKhoan && table == "PhongTrungBay");

            if (fields.Count == 0) return;

            if (capNhat)
            {
                var setClauses = new List<string>();
                int idx = 0;
                foreach (var kv in fields)
                    setClauses.Add($"[{kv.Key}] = @p" + idx++);
                using (SqlCommand cmd = new SqlCommand(
                    $"UPDATE {table} SET {string.Join(", ", setClauses)} WHERE [{colId}] = @Id", conn, tran))
                {
                    idx = 0;
                    foreach (var kv in fields)
                        cmd.Parameters.AddWithValue("@p" + idx++, kv.Value ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                    cmd.ExecuteNonQuery();
                }
            }
            else
            {
                var tenCot = new List<string>();
                var thamSo = new List<string>();
                int idx = 0;
                foreach (var kv in fields)
                {
                    tenCot.Add($"[{kv.Key}]");
                    thamSo.Add("@p" + idx++);
                }
                using (SqlCommand cmd = new SqlCommand(
                    $"INSERT INTO {table} ({string.Join(", ", tenCot)}) VALUES ({string.Join(", ", thamSo)})", conn, tran))
                {
                    idx = 0;
                    foreach (var kv in fields)
                        cmd.Parameters.AddWithValue("@p" + idx++, kv.Value ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static string ChuanHoaVaiTroDuLieu(string vaiTro)
        {
            if (string.IsNullOrWhiteSpace(vaiTro)) return null;
            string raw = vaiTro.Trim().ToLowerInvariant();
            if (raw == "admin" || raw.Contains("quantri") || raw.Contains("quản trị")) return "Admin";
            if (raw.Contains("captren") || raw.Contains("cấp trên")) return "CapTren";
            if (raw.Contains("nhansu") || raw.Contains("nhân sự")) return "NhanSu";
            if (raw.Contains("nhaplieu") || raw.Contains("nhập liệu")) return "NhanVienNhapLieu";
            if (raw.Contains("khachhang") || raw.Contains("khách hàng")) return "KhachHang";
            return vaiTro.Trim();
        }

        /// <summary>
        /// Áp dụng nội dung đơn duyệt nhân viên vào bảng NhanVien trong cùng transaction
        /// với DonDuyet, tránh ghi đôi từ giao diện và đảm bảo rollback nếu có lỗi.
        /// </summary>
        private static void ApDungDonNhanVien(
            SqlConnection conn,
            SqlTransaction tran,
            Dictionary<string, object> data,
            string hanhDong,
            int? maDoiTuong)
        {
            var cols = LayDanhSachCotBang(conn, tran, "NhanVien");
            string colId = ChonCot(cols, "MaNhanVien", "MaNV", "ID");
            if (colId == null) return;

            if (string.Equals(hanhDong, "XOA", StringComparison.OrdinalIgnoreCase) && maDoiTuong.HasValue)
            {
                // Xoá mềm để không phá vỡ khoá ngoại của TaiKhoan/HienVat/DonDuyet.
                string colXoa = ChonCot(cols, "TrangThaiXoa");
                string lenhXoa = colXoa != null
                    ? $"UPDATE NhanVien SET [{colXoa}] = 1 WHERE [{colId}] = @Id"
                    : $"DELETE FROM NhanVien WHERE [{colId}] = @Id";
                using (SqlCommand cmd = new SqlCommand(lenhXoa, conn, tran))
                {
                    cmd.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                    cmd.ExecuteNonQuery();
                }
                return;
            }

            if (!string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(hanhDong, "SUA", StringComparison.OrdinalIgnoreCase))
                return;

            if (string.Equals(hanhDong, "SUA", StringComparison.OrdinalIgnoreCase) && !maDoiTuong.HasValue)
                return;

            var fields = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);

            GanTruongChuoi(fields, cols, LayChuoi(data, "HoTen", "TenNhanVien", "HoVaTen"), "HoTen", "TenNhanVien", "HoVaTen");
            GanTruongGiaTri(fields, cols, DocNgay(data, "NgaySinh"), "NgaySinh");
            GanTruongChuoi(fields, cols, LayChuoi(data, "GioiTinh"), "GioiTinh");
            GanTruongChuoi(fields, cols, LayChuoi(data, "CCCD", "CMND"), "CCCD", "CMND");
            GanTruongGiaTri(fields, cols, DocNgay(data, "NgayCapCCCD", "NgayCap"), "NgayCapCCCD", "NgayCap");
            GanTruongChuoi(fields, cols, LayChuoi(data, "NoiCapCCCD", "NoiCap"), "NoiCapCCCD", "NoiCap");
            GanTruongChuoi(fields, cols, LayChuoi(data, "DienThoai", "SoDienThoai", "SDT"), "DienThoai", "SoDienThoai", "SDT");
            GanTruongChuoi(fields, cols, LayChuoi(data, "Email"), "Email");
            GanTruongChuoi(fields, cols, LayChuoi(data, "DiaChi"), "DiaChi");

            int soNguyen;
            string maPb = LayChuoi(data, "MaPhongBan");
            if (!string.IsNullOrWhiteSpace(maPb) && int.TryParse(maPb, out soNguyen))
                GanTruongGiaTri(fields, cols, soNguyen, "MaPhongBan");
            else
                GanTruongChuoi(fields, cols, LayChuoi(data, "PhongBan"), "PhongBan", "BoPhan", "DonVi");

            string maCv = LayChuoi(data, "MaChucVu");
            if (!string.IsNullOrWhiteSpace(maCv) && int.TryParse(maCv, out soNguyen))
                GanTruongGiaTri(fields, cols, soNguyen, "MaChucVu");
            else
                GanTruongChuoi(fields, cols, LayChuoi(data, "ChucVu"), "ChucVu", "ChucDanh");

            GanTruongGiaTri(fields, cols, DocNgay(data, "NgayVaoLam"), "NgayVaoLam");
            GanTruongChuoi(fields, cols, LayChuoi(data, "LoaiHopDong"), "LoaiHopDong");
            GanTruongChuoi(fields, cols, LayChuoi(data, "GhiChu"), "GhiChu");
            GanTruongChuoi(fields, cols, LayChuoi(data, "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh"), "AnhDaiDien", "HinhAnh", "AnhNhanVien", "Anh");

            decimal luong;
            string luongStr = LayChuoi(data, "Luong");
            if (!string.IsNullOrWhiteSpace(luongStr) &&
                (decimal.TryParse(luongStr, NumberStyles.Any, CultureInfo.InvariantCulture, out luong) ||
                 decimal.TryParse(luongStr, NumberStyles.Any, GetCulture("vi-VN"), out luong)))
                GanTruongGiaTri(fields, cols, luong, "Luong");

            GanTruongChuoi(fields, cols,
                string.IsNullOrWhiteSpace(LayChuoi(data, "TrangThai")) ? "Đang làm việc" : LayChuoi(data, "TrangThai"),
                "TrangThai", "TrangThaiLamViec", "TinhTrang");

            if (fields.Count == 0) return;

            var tenCot = new List<string>();
            var tenThamSo = new List<string>();
            int idx = 0;
            foreach (var kv in fields)
            {
                tenCot.Add($"[{kv.Key}]");
                tenThamSo.Add("@p" + idx++);
            }

            string sql;
            if (string.Equals(hanhDong, "THEM", StringComparison.OrdinalIgnoreCase))
            {
                sql = $"INSERT INTO NhanVien ({string.Join(", ", tenCot)}) VALUES ({string.Join(", ", tenThamSo)})";
            }
            else
            {
                var capNhat = new List<string>();
                idx = 0;
                foreach (var kv in fields)
                    capNhat.Add($"[{kv.Key}] = @p" + idx++);
                sql = $"UPDATE NhanVien SET {string.Join(", ", capNhat)} WHERE [{colId}] = @Id";
            }

            using (SqlCommand cmd = new SqlCommand(sql, conn, tran))
            {
                idx = 0;
                foreach (var kv in fields)
                    cmd.Parameters.AddWithValue("@p" + idx++, kv.Value ?? DBNull.Value);
                if (string.Equals(hanhDong, "SUA", StringComparison.OrdinalIgnoreCase))
                    cmd.Parameters.AddWithValue("@Id", maDoiTuong.Value);
                cmd.ExecuteNonQuery();
            }
        }

        private static CultureInfo GetCulture(string name)
        {
            try { return CultureInfo.GetCultureInfo(name); }
            catch { return CultureInfo.InvariantCulture; }
        }

        private static object DocNgay(Dictionary<string, object> data, params string[] keys)
        {
            string text = LayChuoi(data, keys);
            if (string.IsNullOrWhiteSpace(text)) return DBNull.Value;

            DateTime ngay;
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out ngay) ||
                DateTime.TryParse(text, GetCulture("vi-VN"), DateTimeStyles.None, out ngay))
                return ngay;
            return DBNull.Value;
        }

        private static void GanTruongChuoi(
            IDictionary<string, object> fields,
            HashSet<string> cols,
            string value,
            params string[] candidates)
        {
            GanTruongGiaTri(fields, cols, string.IsNullOrWhiteSpace(value) ? DBNull.Value : (object)value.Trim(), candidates);
        }

        private static void GanTruongGiaTri(
            IDictionary<string, object> fields,
            HashSet<string> cols,
            object value,
            params string[] candidates)
        {
            string col = ChonCot(cols, candidates);
            if (col == null || fields.ContainsKey(col)) return;
            fields[col] = value ?? DBNull.Value;
        }

        private static string SerializeDict(Dictionary<string, object> dict)
        {
            var sb = new StringBuilder();
            sb.Append("{");
            bool first = true;
            foreach (var kv in dict)
            {
                if (!first) sb.Append(",");
                first = false;
                sb.Append("\"").Append(EscapeJson(kv.Key)).Append("\":");
                if (kv.Value == null || kv.Value == DBNull.Value)
                {
                    sb.Append("null");
                }
                else if (kv.Value is decimal dec)
                {
                    sb.Append(dec.ToString(CultureInfo.InvariantCulture));
                }
                else if (kv.Value is int || kv.Value is long)
                {
                    sb.Append(kv.Value);
                }
                else
                {
                    sb.Append("\"").Append(EscapeJson(kv.Value.ToString())).Append("\"");
                }
            }
            sb.Append("}");
            return sb.ToString();
        }

        private static Dictionary<string, object> DeserializeDict(string json)
        {
            var result = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
            if (string.IsNullOrWhiteSpace(json)) return result;

            int i = 0;
            int n = json.Length;
            SkipWs(json, ref i, n);
            if (i >= n || json[i] != '{') return result;
            i++;

            while (i < n)
            {
                SkipWs(json, ref i, n);
                if (i < n && json[i] == '}') break;
                if (i >= n || json[i] != '"') break;

                string key = ReadJsonString(json, ref i, n);
                SkipWs(json, ref i, n);
                if (i < n && json[i] == ':') i++;
                SkipWs(json, ref i, n);

                object val = ReadJsonValue(json, ref i, n);
                result[key] = val;

                SkipWs(json, ref i, n);
                if (i < n && json[i] == ',') i++;
            }

            return result;
        }

        private static void SkipWs(string s, ref int i, int n)
        {
            while (i < n && char.IsWhiteSpace(s[i])) i++;
        }

        private static string ReadJsonString(string s, ref int i, int n)
        {
            if (i < n && s[i] == '"') i++;
            var sb = new StringBuilder();
            while (i < n)
            {
                char c = s[i++];
                if (c == '"') break;
                if (c == '\\' && i < n)
                {
                    char esc = s[i++];
                    switch (esc)
                    {
                        case '"': sb.Append('"'); break;
                        case '\\': sb.Append('\\'); break;
                        case '/': sb.Append('/'); break;
                        case 'n': sb.Append('\n'); break;
                        case 'r': sb.Append('\r'); break;
                        case 't': sb.Append('\t'); break;
                        default: sb.Append(esc); break;
                    }
                }
                else
                {
                    sb.Append(c);
                }
            }
            return sb.ToString();
        }

        private static object ReadJsonValue(string s, ref int i, int n)
        {
            if (i >= n) return null;
            if (s[i] == '"') return ReadJsonString(s, ref i, n);

            int start = i;
            while (i < n && s[i] != ',' && s[i] != '}') i++;
            string token = s.Substring(start, i - start).Trim();

            if (string.Equals(token, "null", StringComparison.OrdinalIgnoreCase)) return null;
            if (decimal.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal d)) return d;
            return token;
        }

        private static string EscapeJson(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            return input
                .Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n")
                .Replace("\t", "\\t");
        }

        private static string LayChuoi(Dictionary<string, object> d, string key)
        {
            if (!d.ContainsKey(key) || d[key] == null) return null;
            string s = d[key].ToString();
            return string.IsNullOrWhiteSpace(s) ? null : s;
        }

        private static string LayChuoi(Dictionary<string, object> d, params string[] keys)
        {
            foreach (string key in keys)
            {
                string s = LayChuoi(d, key);
                if (s != null) return s;
            }
            return null;
        }

        private static int? LayIntNull(Dictionary<string, object> d, string key)
        {
            if (!d.ContainsKey(key) || d[key] == null) return null;
            return int.TryParse(d[key].ToString(), out int v) ? (int?)v : null;
        }

        private static decimal LayDecimal(Dictionary<string, object> d, string key)
        {
            if (!d.ContainsKey(key) || d[key] == null) return 0m;
            return decimal.TryParse(d[key].ToString(), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal v) ? v : 0m;
        }
    }
}