CREATE DATABASE quanlyhv1;
GO

USE quanlyhv1;
GO

/* ============================================================
   1. PHONG BAN
   ============================================================ */

CREATE TABLE PhongBan (
    MaPhongBan INT IDENTITY(1,1) PRIMARY KEY,
    TenPhongBan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    TrangThai BIT DEFAULT 1
);
GO

/* ============================================================
   2. CHUC VU
   ============================================================ */

CREATE TABLE ChucVu (
    MaChucVu INT IDENTITY(1,1) PRIMARY KEY,
    TenChucVu NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(500),
    TrangThai BIT DEFAULT 1
);
GO

/* ============================================================
   3. NHAN VIEN
   ============================================================ */

CREATE TABLE NhanVien (
    MaNhanVien INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVienHienThi VARCHAR(20) NULL,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh NVARCHAR(10),
    CCCD VARCHAR(20),
    NgayCapCCCD DATE,
    NoiCapCCCD NVARCHAR(200),
    SoDienThoai VARCHAR(15),
    Email VARCHAR(100),
    DiaChi NVARCHAR(300),
    MaPhongBan INT,
    MaChucVu INT,
    NgayVaoLam DATE,
    LoaiHopDong NVARCHAR(50),
    Luong DECIMAL(18,2) DEFAULT 0,
    AnhDaiDien NVARCHAR(500),
    TrangThai NVARCHAR(30) DEFAULT N'Đang làm việc',
    TrangThaiDuyet NVARCHAR(20) NOT NULL DEFAULT N'DaDuyet',
    TrangThaiXoa BIT NOT NULL DEFAULT 0,
    GhiChu NVARCHAR(500),
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaPhongBan) REFERENCES PhongBan(MaPhongBan),
    FOREIGN KEY (MaChucVu) REFERENCES ChucVu(MaChucVu),

    CHECK (TrangThai IN (N'Đang làm việc', N'Nghỉ việc', N'Tạm nghỉ')),
    CHECK (TrangThaiDuyet IN (N'ChoDuyet', N'DaDuyet', N'TuChoi')),
    CHECK (Luong >= 0)
);
GO

/* ============================================================
   4. LOAI HIEN VAT
   ============================================================ */

CREATE TABLE LoaiHienVat (
    MaLoai INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai NVARCHAR(150) NOT NULL,
    MoTa NVARCHAR(500),
    TrangThaiDuyet NVARCHAR(20) DEFAULT N'DaDuyet',
    TrangThaiXoa BIT NOT NULL DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

/* ============================================================
   5. PHONG TRUNG BAY
   ============================================================ */

CREATE TABLE PhongTrungBay (
    MaPhong INT IDENTITY(1,1) PRIMARY KEY,
    TenPhong NVARCHAR(150) NOT NULL,
    ViTri NVARCHAR(200),
    SucChua INT,
    MoTa NVARCHAR(500),
    TrangThai NVARCHAR(50) DEFAULT N'Đang sử dụng',
    TrangThaiDuyet NVARCHAR(20) DEFAULT N'DaDuyet',
    TrangThaiXoa BIT NOT NULL DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

/* ============================================================
   6. KHO HIEN VAT
   ============================================================ */

CREATE TABLE KhoHienVat (
    MaKho INT IDENTITY(1,1) PRIMARY KEY,
    TenKho NVARCHAR(150) NOT NULL,
    ViTri NVARCHAR(200),
    SucChua INT,
    SoLuongHienTai INT DEFAULT 0,
    MoTa NVARCHAR(500),
    TrangThai NVARCHAR(50) DEFAULT N'Hoạt động',
    TrangThaiDuyet NVARCHAR(20) DEFAULT N'DaDuyet',
    TrangThaiXoa BIT NOT NULL DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

/* ============================================================
   7. NGUOI GIAO / DON VI HIEN TANG
   ============================================================ */

CREATE TABLE NguoiGiao (
    MaNguoiGiao INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(150) NOT NULL,
    SoDienThoai VARCHAR(15),
    DiaChi NVARCHAR(300),
    Email VARCHAR(100),
    AnhDaiDien NVARCHAR(500),
    NgayTao DATETIME DEFAULT GETDATE()
);
GO

/* ============================================================
   8. TAI KHOAN (BAO GOM KHACH HANG DAU GIA)
   ============================================================ */

CREATE TABLE TaiKhoan (
    MaTaiKhoan INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap VARCHAR(50) UNIQUE NOT NULL,
    MatKhau VARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(30) NOT NULL,
    MaNhanVien INT NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Hoạt động',
    NgayTao DATETIME DEFAULT GETDATE(),
    LanDangNhapCuoi DATETIME,

    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),

    CHECK (VaiTro IN (
        N'Admin',
        N'NhanSu',
        N'CapTren',
        N'NhanVienNhapLieu',
        N'KhachHang'
    )),

    CHECK (TrangThai IN (N'Hoạt động', N'Tạm khóa'))
);
GO

/* ============================================================
   9. KHACH HANG THAM GIA DAU GIA
   ============================================================ */

CREATE TABLE KhachHang (
    MaKhachHang INT IDENTITY(1,1) PRIMARY KEY,
    MaKhachHienThi VARCHAR(20) NULL,
    MaTaiKhoan INT NOT NULL UNIQUE,
    HoTen NVARCHAR(120) NOT NULL,
    SoDienThoai VARCHAR(20),
    Email VARCHAR(120),
    CCCD VARCHAR(20),
    DiaChi NVARCHAR(300),
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan)
);
GO

/* ============================================================
   10. HIEN VAT (CO SAN COT HinhAnh)
   ============================================================ */

CREATE TABLE HienVat (
    MaHienVat INT IDENTITY(1,1) PRIMARY KEY,
    MaHienVatHienThi VARCHAR(20) NULL,
    TenHienVat NVARCHAR(200) NOT NULL,
    MaLoai INT,
    ChatLieu NVARCHAR(150),
    NienDai NVARCHAR(150),
    ThoiKy NVARCHAR(150),
    XuatXu NVARCHAR(200),
    KichThuoc NVARCHAR(200),
    TrongLuong NVARCHAR(100),
    HinhAnh NVARCHAR(500) NULL,
    MoTa NVARCHAR(MAX),
    TinhTrang NVARCHAR(500),

    HinhThucTiepNhan NVARCHAR(50) NOT NULL,
    MaNguoiGiao INT,

    GiaTriUocTinh DECIMAL(18,2) DEFAULT 0,
    GiaMua DECIMAL(18,2) DEFAULT 0,
    GiaTriThucTe DECIMAL(18,2) DEFAULT 0,
    DonViTienTe NVARCHAR(10) DEFAULT N'VND',

    NgayDinhGia DATE,
    DonViDinhGia NVARCHAR(200),

    TrangThaiViTri NVARCHAR(50) DEFAULT N'Trong kho',
    MaPhong INT,
    MaKho INT,

    MaNhanVienNhap INT,
    MaNhanVienDuyet INT,

    TrangThaiDuyet NVARCHAR(20) DEFAULT N'ChoDuyet',
    TrangThaiXoa BIT NOT NULL DEFAULT 0,
    NgayTiepNhan DATE DEFAULT GETDATE(),
    GhiChu NVARCHAR(1000),
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaLoai) REFERENCES LoaiHienVat(MaLoai),
    FOREIGN KEY (MaNguoiGiao) REFERENCES NguoiGiao(MaNguoiGiao),
    FOREIGN KEY (MaPhong) REFERENCES PhongTrungBay(MaPhong),
    FOREIGN KEY (MaKho) REFERENCES KhoHienVat(MaKho),
    FOREIGN KEY (MaNhanVienNhap) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaNhanVienDuyet) REFERENCES NhanVien(MaNhanVien),

    CHECK (HinhThucTiepNhan IN (
        N'HienTang',
        N'TangCho',
        N'DauGia',
        N'MuaTrucTiep',
        N'KhaiQuat',
        N'ChuyenGiao',
        N'Khac'
    )),

    CHECK (TrangThaiDuyet IN (N'ChoDuyet', N'DaDuyet', N'TuChoi')),

    CHECK (GiaTriUocTinh >= 0 AND GiaMua >= 0 AND GiaTriThucTe >= 0),

    CHECK (
        HinhThucTiepNhan <> N'DauGia'
        OR GiaMua > 0
    ),

    CHECK (
        HinhThucTiepNhan NOT IN (N'HienTang', N'TangCho')
        OR ISNULL(GiaMua, 0) = 0
    )
);
GO

/* ============================================================
   11. CHI TIET DAU GIA & PHIEN DAU GIA TRUC TUYEN
   ============================================================ */

CREATE TABLE ChiTietDauGia (
    MaDauGia INT IDENTITY(1,1) PRIMARY KEY,
    MaHienVat INT NOT NULL UNIQUE,
    DonViToChuc NVARCHAR(200),
    NgayDauGia DATE,
    PhienDauGia NVARCHAR(100),
    GiaKhoiDiem DECIMAL(18,2) DEFAULT 0,
    BuocGia DECIMAL(18,2) DEFAULT 0,
    GiaCaoNhat DECIMAL(18,2) DEFAULT 0,
    GiaTrungDauGia DECIMAL(18,2) DEFAULT 0,
    NguoiMua NVARCHAR(150),
    TrangThai NVARCHAR(50) DEFAULT N'ChuaDauGia',
    GhiChu NVARCHAR(500),

    FOREIGN KEY (MaHienVat) REFERENCES HienVat(MaHienVat),

    CHECK (GiaKhoiDiem >= 0),
    CHECK (BuocGia >= 0),
    CHECK (GiaCaoNhat >= 0),
    CHECK (GiaTrungDauGia >= 0)
);
GO

CREATE TABLE PhienDauGia (
    MaPhien INT IDENTITY(1,1) PRIMARY KEY,
    MaPhienHienThi VARCHAR(20) NULL,
    TenPhien NVARCHAR(200) NOT NULL,
    MaHienVat INT NOT NULL,
    GiaKhoiDiem DECIMAL(18,2) NOT NULL DEFAULT 0,
    BuocGia DECIMAL(18,2) NOT NULL DEFAULT 100000,
    GiaHienTai DECIMAL(18,2) NOT NULL DEFAULT 0,
    ThoiGianBatDau DATETIME NOT NULL,
    ThoiGianKetThuc DATETIME NOT NULL,
    TrangThai NVARCHAR(30) NOT NULL DEFAULT N'DangMo',
    MaNguoiTao INT NOT NULL,
    MaKhachThang INT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaHienVat) REFERENCES HienVat(MaHienVat),
    FOREIGN KEY (MaNguoiTao) REFERENCES TaiKhoan(MaTaiKhoan),
    FOREIGN KEY (MaKhachThang) REFERENCES TaiKhoan(MaTaiKhoan),

    CHECK (TrangThai IN (N'SapMo', N'DangMo', N'DaKetThuc', N'DaHuy')),
    CHECK (GiaKhoiDiem >= 0 AND BuocGia > 0 AND GiaHienTai >= 0),
    CHECK (ThoiGianKetThuc > ThoiGianBatDau)
);
GO

CREATE TABLE LuotDauGia (
    MaLuot INT IDENTITY(1,1) PRIMARY KEY,
    MaPhien INT NOT NULL,
    MaTaiKhoanKhach INT NOT NULL,
    GiaTra DECIMAL(18,2) NOT NULL,
    ThoiGianTra DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaPhien) REFERENCES PhienDauGia(MaPhien),
    FOREIGN KEY (MaTaiKhoanKhach) REFERENCES TaiKhoan(MaTaiKhoan),

    CHECK (GiaTra > 0)
);
GO

/* ============================================================
   12. DON DUYET (PHIEU BAO CAO CHO ADMIN / CAP TREN DUYET)
   ============================================================ */

CREATE TABLE DonDuyet (
    MaDon INT IDENTITY(1,1) PRIMARY KEY,
    MaDonHienThi VARCHAR(20) NULL,
    LoaiDon NVARCHAR(50) NOT NULL,
    BangDuLieu NVARCHAR(50) NULL,
    HanhDong NVARCHAR(20) NULL,
    TieuDe NVARCHAR(200) NOT NULL,
    NoiDung NVARCHAR(MAX),
    MaDoiTuong INT,
    DuLieuDeXuat NVARCHAR(MAX) NULL,
    MaNhanVienTao INT NOT NULL,
    NgayTao DATETIME DEFAULT GETDATE(),
    TrangThai NVARCHAR(20) DEFAULT N'ChoDuyet',
    MaNhanVienDuyet INT,
    NgayDuyet DATETIME,
    LyDoTuChoi NVARCHAR(500),
    GhiChu NVARCHAR(500),

    FOREIGN KEY (MaNhanVienTao) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaNhanVienDuyet) REFERENCES NhanVien(MaNhanVien),

    CHECK (TrangThai IN (N'ChoDuyet', N'DaDuyet', N'TuChoi'))
);
GO

/* ============================================================
   13. PHIEU NHAP
   ============================================================ */

CREATE TABLE PhieuNhap (
    MaPhieu INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuHienThi VARCHAR(20) NULL,
    NgayNhap DATE DEFAULT GETDATE(),
    MaNguoiGiao INT NOT NULL,
    MaNhanVien INT NOT NULL,
    MaDonDuyet INT,
    GhiChu NVARCHAR(500),
    TrangThai NVARCHAR(20) DEFAULT N'ChoDuyet',

    FOREIGN KEY (MaNguoiGiao) REFERENCES NguoiGiao(MaNguoiGiao),
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
    FOREIGN KEY (MaDonDuyet) REFERENCES DonDuyet(MaDon),

    CHECK (TrangThai IN (N'ChoDuyet', N'DaDuyet', N'TuChoi'))
);
GO

/* ============================================================
   14. CHI TIET PHIEU NHAP
   ============================================================ */

CREATE TABLE ChiTietPhieuNhap (
    MaPhieu INT NOT NULL,
    MaHienVat INT NOT NULL,
    SoLuong INT DEFAULT 1,
    GhiChu NVARCHAR(500),

    PRIMARY KEY (MaPhieu, MaHienVat),

    FOREIGN KEY (MaPhieu) REFERENCES PhieuNhap(MaPhieu),
    FOREIGN KEY (MaHienVat) REFERENCES HienVat(MaHienVat),

    CHECK (SoLuong > 0)
);
GO

/* ============================================================
   15. LICH SU DANG NHAP
   ============================================================ */

CREATE TABLE LichSuDangNhap (
    MaLichSu INT IDENTITY(1,1) PRIMARY KEY,
    MaTaiKhoan INT NOT NULL,
    ThoiGian DATETIME DEFAULT GETDATE(),
    DiaChiIP VARCHAR(50),
    TrangThai NVARCHAR(50),
    GhiChu NVARCHAR(500),

    FOREIGN KEY (MaTaiKhoan) REFERENCES TaiKhoan(MaTaiKhoan)
);
GO

/* ============================================================
   16. NHAT KY HE THONG
   ============================================================ */

CREATE TABLE NhatKyHeThong (
    MaNhatKy INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVien INT,
    HanhDong NVARCHAR(100),
    DoiTuong NVARCHAR(100),
    MaDoiTuong INT,
    NoiDung NVARCHAR(1000),
    ThoiGian DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);
GO

/* ============================================================
   17. THONG BAO NOI BO
   ============================================================ */

CREATE TABLE ThongBao (
    MaThongBao INT IDENTITY(1,1) PRIMARY KEY,
    MaNhanVienNhan INT NOT NULL,
    TieuDe NVARCHAR(200) NOT NULL,
    NoiDung NVARCHAR(1000),
    LienKet NVARCHAR(300),
    DaDoc BIT DEFAULT 0,
    NgayTao DATETIME DEFAULT GETDATE(),

    FOREIGN KEY (MaNhanVienNhan) REFERENCES NhanVien(MaNhanVien)
);
GO

/* ============================================================
   18. TRIGGER TU DONG TAO MA HIEN THI
   ============================================================ */

CREATE TRIGGER TR_NhanVien_TaoMa
ON NhanVien
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE nv
    SET MaNhanVienHienThi =
        'NV' + RIGHT('000000' + CAST(nv.MaNhanVien AS VARCHAR(6)), 6)
    FROM NhanVien nv
    INNER JOIN inserted i ON nv.MaNhanVien = i.MaNhanVien
    WHERE nv.MaNhanVienHienThi IS NULL;
END;
GO

CREATE TRIGGER TR_HienVat_TaoMa
ON HienVat
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE hv
    SET MaHienVatHienThi =
        'HV' + RIGHT('000000' + CAST(hv.MaHienVat AS VARCHAR(6)), 6)
    FROM HienVat hv
    INNER JOIN inserted i ON hv.MaHienVat = i.MaHienVat
    WHERE hv.MaHienVatHienThi IS NULL;
END;
GO

CREATE TRIGGER TR_DonDuyet_TaoMa
ON DonDuyet
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dd
    SET MaDonHienThi =
        'DD' + RIGHT('000000' + CAST(dd.MaDon AS VARCHAR(6)), 6)
    FROM DonDuyet dd
    INNER JOIN inserted i ON dd.MaDon = i.MaDon
    WHERE dd.MaDonHienThi IS NULL;
END;
GO

CREATE TRIGGER TR_PhieuNhap_TaoMa
ON PhieuNhap
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE pn
    SET MaPhieuHienThi =
        'PN' + RIGHT('000000' + CAST(pn.MaPhieu AS VARCHAR(6)), 6)
    FROM PhieuNhap pn
    INNER JOIN inserted i ON pn.MaPhieu = i.MaPhieu
    WHERE pn.MaPhieuHienThi IS NULL;
END;
GO

CREATE TRIGGER TR_PhienDauGia_TaoMa
ON PhienDauGia
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE p
    SET MaPhienHienThi =
        'DG' + RIGHT('000000' + CAST(p.MaPhien AS VARCHAR(6)), 6)
    FROM PhienDauGia p
    INNER JOIN inserted i ON p.MaPhien = i.MaPhien
    WHERE p.MaPhienHienThi IS NULL;
END;
GO

CREATE TRIGGER TR_KhachHang_TaoMa
ON KhachHang
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE k
    SET MaKhachHienThi =
        'KH' + RIGHT('000000' + CAST(k.MaKhachHang AS VARCHAR(6)), 6)
    FROM KhachHang k
    INNER JOIN inserted i ON k.MaKhachHang = i.MaKhachHang
    WHERE k.MaKhachHienThi IS NULL;
END;
GO

/* ============================================================
   19. STORED PROCEDURE LAP PHIEU DUYET & GHI NHAT KY
   ============================================================ */

CREATE OR ALTER PROCEDURE dbo.sp_LapPhieuBaoCaoDuyet
    @LoaiDon NVARCHAR(50),
    @BangDuLieu NVARCHAR(50),
    @HanhDong NVARCHAR(20),
    @TieuDe NVARCHAR(200),
    @NoiDung NVARCHAR(MAX),
    @MaDoiTuong INT = NULL,
    @DuLieuDeXuat NVARCHAR(MAX) = NULL,
    @MaNhanVienTao INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @NvTao INT = @MaNhanVienTao;
    IF @NvTao IS NULL OR NOT EXISTS (SELECT 1 FROM dbo.NhanVien WHERE MaNhanVien = @NvTao)
        SELECT TOP 1 @NvTao = MaNhanVien FROM dbo.NhanVien ORDER BY MaNhanVien ASC;

    IF @NvTao IS NULL RETURN;

    DECLARE @DonMoi TABLE (MaDon INT);

    INSERT INTO dbo.DonDuyet (
        LoaiDon, BangDuLieu, HanhDong, TieuDe, NoiDung,
        MaDoiTuong, DuLieuDeXuat, MaNhanVienTao, TrangThai
    )
    OUTPUT INSERTED.MaDon INTO @DonMoi(MaDon)
    VALUES (
        @LoaiDon, @BangDuLieu, @HanhDong, @TieuDe, @NoiDung,
        @MaDoiTuong, @DuLieuDeXuat, @NvTao, N'ChoDuyet'
    );

    DECLARE @MaDonMoi INT = (SELECT TOP 1 MaDon FROM @DonMoi);

    INSERT INTO dbo.ThongBao (MaNhanVienNhan, TieuDe, NoiDung, LienKet)
    SELECT DISTINCT
        tk.MaNhanVien,
        LEFT(N'Phiếu chờ duyệt: ' + @TieuDe, 200),
        LEFT(@NoiDung, 1000),
        N'/DonDuyet/' + CAST(@MaDonMoi AS NVARCHAR(20))
    FROM dbo.TaiKhoan tk
    INNER JOIN dbo.NhanVien nv ON tk.MaNhanVien = nv.MaNhanVien
    WHERE tk.VaiTro IN (N'CapTren', N'Admin')
      AND tk.TrangThai = N'Hoạt động';

    INSERT INTO dbo.NhatKyHeThong (MaNhanVien, HanhDong, DoiTuong, MaDoiTuong, NoiDung)
    VALUES (@NvTao, @HanhDong + N' (Gửi duyệt)', @BangDuLieu, @MaDoiTuong, LEFT(@NoiDung, 1000));
END;
GO

/* ============================================================
   20. UNIQUE FILTERED INDEX
   ============================================================ */

CREATE UNIQUE INDEX UX_NhanVien_MaHienThi
ON NhanVien(MaNhanVienHienThi)
WHERE MaNhanVienHienThi IS NOT NULL;
GO

CREATE UNIQUE INDEX UX_HienVat_MaHienThi
ON HienVat(MaHienVatHienThi)
WHERE MaHienVatHienThi IS NOT NULL;
GO

CREATE UNIQUE INDEX UX_DonDuyet_MaHienThi
ON DonDuyet(MaDonHienThi)
WHERE MaDonHienThi IS NOT NULL;
GO

CREATE UNIQUE INDEX UX_PhieuNhap_MaHienThi
ON PhieuNhap(MaPhieuHienThi)
WHERE MaPhieuHienThi IS NOT NULL;
GO

CREATE UNIQUE INDEX UX_PhienDauGia_MaHienThi
ON PhienDauGia(MaPhienHienThi)
WHERE MaPhienHienThi IS NOT NULL;
GO

CREATE UNIQUE INDEX UX_KhachHang_MaHienThi
ON KhachHang(MaKhachHienThi)
WHERE MaKhachHienThi IS NOT NULL;
GO

/* ============================================================
   21. DU LIEU MAU PHONG BAN
   ============================================================ */

INSERT INTO PhongBan (TenPhongBan, MoTa)
VALUES
(N'Ban Giám đốc', N'Quản lý và điều hành bảo tàng'),
(N'Phòng Hành chính - Nhân sự', N'Quản lý nhân sự và hành chính'),
(N'Phòng Sưu tầm', N'Tìm kiếm và tiếp nhận hiện vật'),
(N'Phòng Kiểm kê', N'Quản lý hồ sơ và kiểm kê hiện vật'),
(N'Phòng Bảo quản', N'Bảo quản và phục chế hiện vật'),
(N'Phòng Trưng bày', N'Tổ chức trưng bày hiện vật'),
(N'Phòng Nghiên cứu', N'Nghiên cứu lịch sử hiện vật'),
(N'Phòng Truyền thông', N'Quản lý thông tin và truyền thông'),
(N'Phòng Kế toán', N'Quản lý tài chính');
GO

/* ============================================================
   22. DU LIEU MAU CHUC VU
   ============================================================ */

INSERT INTO ChucVu (TenChucVu, MoTa)
VALUES
(N'Giám đốc', N'Quản lý toàn bộ hoạt động bảo tàng'),
(N'Phó giám đốc', N'Hỗ trợ giám đốc điều hành'),
(N'Trưởng phòng', N'Quản lý phòng ban'),
(N'Phó trưởng phòng', N'Hỗ trợ trưởng phòng'),
(N'Quản lý nhân sự', N'Quản lý hồ sơ nhân viên'),
(N'Nhân viên nhân sự', N'Thực hiện nghiệp vụ nhân sự'),
(N'Nhân viên sưu tầm', N'Tìm kiếm và tiếp nhận hiện vật'),
(N'Nhân viên kiểm kê', N'Kiểm kê hiện vật'),
(N'Nhân viên bảo quản', N'Bảo quản hiện vật'),
(N'Chuyên viên phục chế', N'Phục chế hiện vật'),
(N'Nhân viên trưng bày', N'Quản lý khu vực trưng bày'),
(N'Hướng dẫn viên', N'Hướng dẫn khách tham quan'),
(N'Chuyên viên nghiên cứu', N'Nghiên cứu hiện vật'),
(N'Nhân viên truyền thông', N'Quản lý nội dung truyền thông'),
(N'Kế toán trưởng', N'Quản lý tài chính'),
(N'Nhân viên kế toán', N'Thực hiện nghiệp vụ kế toán'),
(N'Quản trị hệ thống', N'Quản lý hệ thống phần mềm'),
(N'Nhân viên nhập liệu', N'Nhập dữ liệu hệ thống'),
(N'Nhân viên kho', N'Quản lý kho hiện vật');
GO

/* ============================================================
   23. DU LIEU MAU NHAN VIEN
   ============================================================ */

INSERT INTO NhanVien
(
    HoTen, NgaySinh, GioiTinh, CCCD,
    SoDienThoai, Email, DiaChi,
    MaPhongBan, MaChucVu, NgayVaoLam,
    LoaiHopDong, Luong, TrangThai
)
VALUES
(N'Nguyễn Văn An', '1985-05-10', N'Nam', '001085000001',
 '0901000001', 'an@example.com', N'Việt Trì, Phú Thọ',
 1, 1, '2015-01-01', N'Không xác định thời hạn', 25000000, N'Đang làm việc'),

(N'Trần Thị Bình', '1990-08-15', N'Nữ', '001090000002',
 '0901000002', 'binh@example.com', N'Việt Trì, Phú Thọ',
 2, 5, '2018-03-01', N'Không xác định thời hạn', 15000000, N'Đang làm việc'),

(N'Lê Văn Cường', '1988-02-20', N'Nam', '001088000003',
 '0901000003', 'cuong@example.com', N'Việt Trì, Phú Thọ',
 3, 7, '2019-06-01', N'Có thời hạn', 13000000, N'Đang làm việc'),

(N'Phạm Thị Dung', '1992-11-12', N'Nữ', '001092000004',
 '0901000004', 'dung@example.com', N'Việt Trì, Phú Thọ',
 4, 8, '2020-04-01', N'Có thời hạn', 12000000, N'Đang làm việc'),

(N'Hoàng Văn Nam', '1987-09-09', N'Nam', '001087000005',
 '0901000005', 'nam@example.com', N'Việt Trì, Phú Thọ',
 5, 9, '2017-02-01', N'Không xác định thời hạn', 14000000, N'Đang làm việc'),

(N'Đỗ Thị Hoa', '1995-04-18', N'Nữ', '001095000006',
 '0901000006', 'hoa@example.com', N'Việt Trì, Phú Thọ',
 6, 11, '2021-01-01', N'Có thời hạn', 11000000, N'Đang làm việc'),

(N'Bùi Văn Long', '1991-07-22', N'Nam', '001091000007',
 '0901000007', 'long@example.com', N'Việt Trì, Phú Thọ',
 7, 13, '2020-08-01', N'Có thời hạn', 12500000, N'Đang làm việc'),

(N'Vũ Thị Mai', '1993-12-05', N'Nữ', '001093000008',
 '0901000008', 'mai@example.com', N'Việt Trì, Phú Thọ',
 8, 14, '2022-05-01', N'Có thời hạn', 10000000, N'Đang làm việc');
GO

/* ============================================================
   24. DU LIEU MAU LOAI HIEN VAT
   ============================================================ */

INSERT INTO LoaiHienVat (TenLoai, MoTa)
VALUES
(N'Đồ gốm sứ', N'Hiện vật làm từ gốm và sứ'),
(N'Đồ đồng', N'Hiện vật làm từ đồng'),
(N'Đồ gỗ', N'Hiện vật làm từ gỗ'),
(N'Vũ khí cổ', N'Các loại vũ khí lịch sử'),
(N'Tài liệu cổ', N'Sách, giấy tờ và tài liệu cổ'),
(N'Tượng và phù điêu', N'Tượng và phù điêu nghệ thuật'),
(N'Hiện vật khảo cổ', N'Hiện vật khai quật khảo cổ');
GO

/* ============================================================
   25. DU LIEU MAU PHONG TRUNG BAY
   ============================================================ */

INSERT INTO PhongTrungBay (TenPhong, ViTri, SucChua, MoTa)
VALUES
(N'Phòng lịch sử', N'Tầng 1', 100, N'Trưng bày hiện vật lịch sử'),
(N'Phòng văn hóa', N'Tầng 1', 80, N'Trưng bày hiện vật văn hóa'),
(N'Phòng khảo cổ', N'Tầng 2', 60, N'Trưng bày hiện vật khảo cổ'),
(N'Phòng nghệ thuật', N'Tầng 2', 50, N'Trưng bày tác phẩm nghệ thuật');
GO

/* ============================================================
   26. DU LIEU MAU KHO
   ============================================================ */

INSERT INTO KhoHienVat (TenKho, ViTri, SucChua, MoTa)
VALUES
(N'Kho số 1', N'Tầng hầm A', 200, N'Kho lưu trữ hiện vật'),
(N'Kho số 2', N'Tầng hầm B', 150, N'Kho bảo quản hiện vật'),
(N'Kho phục chế', N'Tầng 1 khu B', 50, N'Kho phục chế và bảo quản');
GO

/* ============================================================
   27. DU LIEU MAU NGUOI GIAO
   ============================================================ */

INSERT INTO NguoiGiao (HoTen, SoDienThoai, DiaChi, Email)
VALUES
(N'Nguyễn Văn Minh', '0912000001', N'Việt Trì, Phú Thọ', 'minh@example.com'),
(N'Trần Văn Hùng', '0912000002', N'Hà Nội', 'hung@example.com'),
(N'Bảo tàng tỉnh Phú Thọ', '02103800000', N'Phú Thọ', 'baotang@example.com'),
(N'Công ty đấu giá ABC', '0912000004', N'Hà Nội', 'abc@example.com');
GO

/* ============================================================
   28. DU LIEU MAU TAI KHOAN & KHACH HANG
   ============================================================ */

INSERT INTO TaiKhoan (TenDangNhap, MatKhau, VaiTro, MaNhanVien)
VALUES
('admin', '123456', N'Admin', 1),
('nhansu', '123456', N'NhanSu', 2),
('captren', '123456', N'CapTren', 1),
('nhanvien1', '123456', N'NhanVienNhapLieu', 3),
('nhanvien2', '123456', N'NhanVienNhapLieu', 4),
('khach1', '123456', N'KhachHang', NULL);
GO

INSERT INTO KhachHang (MaTaiKhoan, HoTen, SoDienThoai, Email, CCCD, DiaChi)
SELECT MaTaiKhoan, N'Khách hàng đấu giá 01', '0988000001', 'khach1@example.com', '001199000001', N'Việt Trì, Phú Thọ'
FROM TaiKhoan WHERE TenDangNhap = 'khach1';
GO

/* ============================================================
   29. DU LIEU MAU HIEN VAT (BAO GOM HinhAnh)
   ============================================================ */

INSERT INTO HienVat
(
    TenHienVat, MaLoai, ChatLieu, NienDai, ThoiKy,
    XuatXu, KichThuoc, HinhAnh, MoTa, TinhTrang,
    HinhThucTiepNhan, MaNguoiGiao,
    GiaTriUocTinh, GiaMua, GiaTriThucTe,
    NgayDinhGia, DonViDinhGia,
    TrangThaiViTri, MaPhong, MaKho,
    MaNhanVienNhap, TrangThaiDuyet, GhiChu
)
VALUES
(
    N'Bình gốm cổ', 1, N'Gốm', N'Thế kỷ XIX',
    N'Triều Nguyễn', N'Việt Nam', N'Cao 40cm',
    N'Images/HienVat/binhgom.jpg',
    N'Bình gốm cổ được hiến tặng cho bảo tàng',
    N'Tốt', N'HienTang', 1,
    50000000, 0, 50000000,
    '2026-01-10', N'Hội đồng định giá',
    N'Đang trưng bày', 1, NULL,
    3, N'DaDuyet', N'Hiện vật hiến tặng'
),
(
    N'Bộ sắc phong triều Nguyễn', 5, N'Giấy dó',
    N'Thế kỷ XIX', N'Triều Nguyễn',
    N'Việt Nam', N'30x50cm',
    N'Images/HienVat/sacphong.jpg',
    N'Bộ sắc phong có giá trị lịch sử',
    N'Cần bảo quản đặc biệt', N'TangCho', 2,
    80000000, 0, 80000000,
    '2026-02-15', N'Hội đồng định giá',
    N'Trong kho', NULL, 2,
    4, N'DaDuyet', N'Hiện vật được tặng cho'
),
(
    N'Tượng đồng cổ', 6, N'Đồng',
    N'Thế kỷ XVIII', N'Thời phong kiến',
    N'Việt Nam', N'Cao 60cm',
    N'Images/HienVat/tuongdong.jpg',
    N'Tượng đồng cổ được mua trực tiếp',
    N'Tốt', N'MuaTrucTiep', 3,
    30000000, 25000000, 30000000,
    '2026-03-01', N'Đơn vị thẩm định',
    N'Đang trưng bày', 2, NULL,
    5, N'DaDuyet', N'Đã mua trực tiếp'
),
(
    N'Phù điêu đá cổ', 6, N'Đá',
    N'Thế kỷ XIX', N'Triều Nguyễn',
    N'Việt Nam', N'100x80cm',
    N'Images/HienVat/phuondieu.jpg',
    N'Phù điêu đá được mua thông qua đấu giá',
    N'Tốt', N'DauGia', 4,
    200000000, 250000000, 250000000,
    '2026-03-15', N'Hội đồng định giá',
    N'Đang trưng bày', 3, NULL,
    6, N'DaDuyet', N'Hiện vật trúng đấu giá'
);
GO

/* ============================================================
   30. DU LIEU MAU DAU GIA & PHIEN DAU GIA
   ============================================================ */

INSERT INTO ChiTietDauGia
(
    MaHienVat, DonViToChuc, NgayDauGia,
    PhienDauGia, GiaKhoiDiem, BuocGia,
    GiaCaoNhat, GiaTrungDauGia,
    NguoiMua, TrangThai, GhiChu
)
VALUES
(
    4, N'Công ty đấu giá ABC', '2026-03-15',
    N'Phiên đấu giá số 01',
    180000000, 5000000,
    250000000, 250000000,
    N'Người mua A', N'DaDauGia',
    N'Đã đấu giá thành công'
);
GO

INSERT INTO PhienDauGia
(
    TenPhien, MaHienVat, GiaKhoiDiem, BuocGia, GiaHienTai,
    ThoiGianBatDau, ThoiGianKetThuc, TrangThai, MaNguoiTao
)
SELECT
    N'Phiên đấu giá Phù điêu đá cổ',
    4, 200000000, 5000000, 200000000,
    GETDATE(), DATEADD(DAY, 7, GETDATE()), N'DangMo',
    MaTaiKhoan
FROM TaiKhoan WHERE TenDangNhap = 'admin';
GO

/* ============================================================
   31. DON DUYET, PHIEU NHAP, NHAT KY, THONG BAO MAU
   ============================================================ */

INSERT INTO DonDuyet
(
    LoaiDon, BangDuLieu, HanhDong, TieuDe, NoiDung,
    MaDoiTuong, MaNhanVienTao, TrangThai,
    MaNhanVienDuyet, NgayDuyet
)
VALUES
(
    N'ThemHienVat', N'HienVat', N'THEM', N'Đề nghị tiếp nhận bình gốm cổ',
    N'Đề nghị tiếp nhận hiện vật bình gốm cổ',
    1, 3, N'DaDuyet', 1, GETDATE()
),
(
    N'ThemHienVat', N'HienVat', N'THEM', N'Đề nghị tiếp nhận sắc phong',
    N'Đề nghị tiếp nhận bộ sắc phong triều Nguyễn',
    2, 4, N'DaDuyet', 1, GETDATE()
),
(
    N'ThemHienVat', N'HienVat', N'THEM', N'Đề nghị tiếp nhận tượng đồng',
    N'Đề nghị tiếp nhận tượng đồng cổ',
    3, 5, N'ChoDuyet', NULL, NULL
);
GO

INSERT INTO PhieuNhap
(
    NgayNhap, MaNguoiGiao, MaNhanVien,
    MaDonDuyet, GhiChu, TrangThai
)
VALUES
('2026-01-10', 1, 3, 1, N'Nhập bình gốm cổ', N'DaDuyet'),
('2026-02-15', 2, 4, 2, N'Nhập bộ sắc phong', N'DaDuyet'),
('2026-03-01', 3, 5, 3, N'Nhập tượng đồng cổ', N'ChoDuyet');
GO

INSERT INTO ChiTietPhieuNhap (MaPhieu, MaHienVat, SoLuong, GhiChu)
VALUES
(1, 1, 1, N'Bình gốm cổ'),
(2, 2, 1, N'Bộ sắc phong'),
(3, 3, 1, N'Tượng đồng cổ');
GO

INSERT INTO NhatKyHeThong
(MaNhanVien, HanhDong, DoiTuong, MaDoiTuong, NoiDung)
VALUES
(1, N'Tạo dữ liệu', N'HienVat', 1, N'Tạo hiện vật bình gốm cổ'),
(3, N'Tiếp nhận', N'HienVat', 2, N'Tiếp nhận bộ sắc phong'),
(4, N'Cập nhật', N'HienVat', 3, N'Cập nhật thông tin tượng đồng');
GO

INSERT INTO LichSuDangNhap
(MaTaiKhoan, DiaChiIP, TrangThai, GhiChu)
VALUES
(1, '127.0.0.1', N'Thành công', N'Đăng nhập quản trị'),
(2, '127.0.0.1', N'Thành công', N'Đăng nhập nhân sự'),
(3, '127.0.0.1', N'Thành công', N'Đăng nhập cấp trên');
GO

INSERT INTO ThongBao
(MaNhanVienNhan, TieuDe, NoiDung, LienKet)
VALUES
(3, N'Chào mừng', N'Chào mừng bạn đến với hệ thống quản lý hiện vật.', N'/'),
(4, N'Đơn cần duyệt', N'Có đơn tiếp nhận hiện vật cần xử lý.', N'/Duyet');
GO

/* ============================================================
   32. VIEW THONG TIN & BAO CAO TONG HOP
   ============================================================ */

CREATE VIEW vw_NhanVienChiTiet
AS
SELECT
    nv.MaNhanVien,
    nv.MaNhanVienHienThi,
    nv.HoTen,
    nv.NgaySinh,
    nv.GioiTinh,
    nv.CCCD,
    nv.SoDienThoai,
    nv.Email,
    nv.DiaChi,
    pb.TenPhongBan,
    cv.TenChucVu,
    nv.NgayVaoLam,
    nv.LoaiHopDong,
    nv.Luong,
    nv.TrangThai,
    nv.TrangThaiDuyet
FROM NhanVien nv
LEFT JOIN PhongBan pb ON nv.MaPhongBan = pb.MaPhongBan
LEFT JOIN ChucVu cv ON nv.MaChucVu = cv.MaChucVu
WHERE ISNULL(nv.TrangThaiXoa, 0) = 0;
GO

CREATE VIEW vw_HienVatChiTiet
AS
SELECT
    hv.MaHienVat,
    hv.MaHienVatHienThi,
    hv.TenHienVat,
    lh.TenLoai,
    hv.ChatLieu,
    hv.NienDai,
    hv.ThoiKy,
    hv.XuatXu,
    hv.HinhAnh,
    hv.HinhThucTiepNhan,
    ng.HoTen AS NguoiGiao,
    hv.GiaTriUocTinh,
    hv.GiaMua,
    hv.GiaTriThucTe,
    hv.DonViTienTe,
    hv.NgayDinhGia,
    hv.DonViDinhGia,
    hv.TrangThaiViTri,
    p.TenPhong,
    k.TenKho,
    nv.HoTen AS NhanVienNhap,
    hv.TrangThaiDuyet,
    hv.NgayTiepNhan
FROM HienVat hv
LEFT JOIN LoaiHienVat lh ON hv.MaLoai = lh.MaLoai
LEFT JOIN NguoiGiao ng ON hv.MaNguoiGiao = ng.MaNguoiGiao
LEFT JOIN PhongTrungBay p ON hv.MaPhong = p.MaPhong
LEFT JOIN KhoHienVat k ON hv.MaKho = k.MaKho
LEFT JOIN NhanVien nv ON hv.MaNhanVienNhap = nv.MaNhanVien
WHERE ISNULL(hv.TrangThaiXoa, 0) = 0;
GO

CREATE VIEW vw_HienVatDauGia
AS
SELECT
    hv.MaHienVat,
    hv.MaHienVatHienThi,
    hv.TenHienVat,
    hv.HinhAnh,
    hv.GiaTriUocTinh,
    hv.GiaMua,
    hv.GiaTriThucTe,
    dg.DonViToChuc,
    dg.NgayDauGia,
    dg.PhienDauGia,
    dg.GiaKhoiDiem,
    dg.GiaCaoNhat,
    dg.GiaTrungDauGia,
    dg.NguoiMua,
    dg.TrangThai
FROM HienVat hv
INNER JOIN ChiTietDauGia dg
    ON hv.MaHienVat = dg.MaHienVat
WHERE ISNULL(hv.TrangThaiXoa, 0) = 0;
GO

CREATE VIEW vw_BaoCaoThongKeTongHop
AS
SELECT
    (SELECT COUNT(*) FROM HienVat WHERE TrangThaiDuyet = N'DaDuyet' AND ISNULL(TrangThaiXoa, 0) = 0) AS TongHienVatDaDuyet,
    (SELECT COUNT(*) FROM HienVat WHERE TrangThaiDuyet = N'ChoDuyet' AND ISNULL(TrangThaiXoa, 0) = 0) AS TongHienVatChoDuyet,
    (SELECT ISNULL(SUM(GiaTriUocTinh), 0) FROM HienVat WHERE TrangThaiDuyet = N'DaDuyet' AND ISNULL(TrangThaiXoa, 0) = 0) AS TongGiaTriUocTinh,
    (SELECT COUNT(*) FROM DonDuyet WHERE TrangThai = N'ChoDuyet') AS TongPhieuChoDuyet,
    (SELECT COUNT(*) FROM PhienDauGia WHERE TrangThai = N'DangMo') AS TongPhienDauGiaDangMo,
    (SELECT COUNT(*) FROM KhachHang) AS TongKhachHangDauGia,
    (SELECT COUNT(*) FROM NhatKyHeThong) AS TongHoatDongGhiNhan;
GO

PRINT N'TAO DATABASE QUANLYHV HOAN TAT!';
GO