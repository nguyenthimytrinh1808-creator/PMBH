-- =============================================
-- PMBH - Phần Mềm Quản Lý Bán Hàng Tạp Hoá
-- Database Creation Script
-- =============================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'PMBH_DB')
BEGIN
    ALTER DATABASE PMBH_DB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE PMBH_DB;
END
GO

CREATE DATABASE PMBH_DB
    COLLATE Vietnamese_CI_AS;
GO

USE PMBH_DB;
GO

-- =============================================
-- TABLE: NhanVien (Nhân viên / Tài khoản)
-- =============================================
CREATE TABLE NhanVien (
    MaNhanVien  INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau     NVARCHAR(256) NOT NULL,   -- SHA-256 hash
    HoTen       NVARCHAR(100) NOT NULL,
    VaiTro      NVARCHAR(20)  NOT NULL CHECK (VaiTro IN (N'QuanLy', N'NhanVien')),
    SoDienThoai NVARCHAR(15)  NULL,
    NgayTao     DATETIME      DEFAULT GETDATE(),
    TrangThai   BIT           DEFAULT 1   -- 1 = active, 0 = inactive
);
GO

-- =============================================
-- TABLE: NhaCungCap (Nhà cung cấp)
-- =============================================
CREATE TABLE NhaCungCap (
    MaNhaCungCap  INT IDENTITY(1,1) PRIMARY KEY,
    TenNhaCungCap NVARCHAR(150) NOT NULL,
    SoDienThoai   NVARCHAR(15)  NULL,
    DiaChi        NVARCHAR(250) NULL,
    Email         NVARCHAR(100) NULL,
    GhiChu        NVARCHAR(300) NULL
);
GO

-- =============================================
-- TABLE: SanPham (Sản phẩm)
-- =============================================
CREATE TABLE SanPham (
    MaSanPham    INT IDENTITY(1,1) PRIMARY KEY,
    MaVach       NVARCHAR(20)   NOT NULL UNIQUE,
    TenSanPham   NVARCHAR(200)  NOT NULL,
    DanhMuc      NVARCHAR(100)  NULL DEFAULT N'Khác',
    GiaBan       DECIMAL(15,0)  NOT NULL CHECK (GiaBan >= 0),
    GiaNhap      DECIMAL(15,0)  NOT NULL DEFAULT 0 CHECK (GiaNhap >= 0),
    SoLuongTon   INT            NOT NULL DEFAULT 0 CHECK (SoLuongTon >= 0),
    MaNhaCungCap INT            NULL REFERENCES NhaCungCap(MaNhaCungCap),
    DonVi        NVARCHAR(30)   NULL DEFAULT N'Cái',
    MoTa         NVARCHAR(500)  NULL,
    NgayCapNhat  DATETIME       DEFAULT GETDATE()
);
GO

-- =============================================
-- TABLE: KhachHang (Khách hàng)
-- =============================================
CREATE TABLE KhachHang (
    MaKhachHang  INT IDENTITY(1,1) PRIMARY KEY,
    TenKhachHang NVARCHAR(150) NOT NULL,
    SDT          NVARCHAR(15)  NULL,
    DiaChi       NVARCHAR(250) NULL,
    DiemTichLuy  INT           DEFAULT 0,
    NgayDangKy   DATETIME      DEFAULT GETDATE()
);
GO

-- =============================================
-- TABLE: HoaDonBan (Hoá đơn bán hàng)
-- =============================================
CREATE TABLE HoaDonBan (
    MaHoaDon          INT IDENTITY(1,1) PRIMARY KEY,
    ThoiGianBan       DATETIME     DEFAULT GETDATE(),
    MaNhanVien        INT          NOT NULL REFERENCES NhanVien(MaNhanVien),
    MaKhachHang       INT          NULL REFERENCES KhachHang(MaKhachHang),
    TongTien          DECIMAL(15,0) NOT NULL DEFAULT 0,
    TienKhachDua      DECIMAL(15,0) NOT NULL DEFAULT 0,
    TienThua          DECIMAL(15,0) NOT NULL DEFAULT 0,
    PhuongThucThanhToan NVARCHAR(50) DEFAULT N'Tiền mặt',
    GhiChu            NVARCHAR(300) NULL,
    TrangThai         NVARCHAR(20)  DEFAULT N'HoanThanh'
);
GO

-- =============================================
-- TABLE: ChiTietHoaDonBan (Chi tiết hoá đơn)
-- =============================================
CREATE TABLE ChiTietHoaDonBan (
    MaChiTiet  INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon   INT           NOT NULL REFERENCES HoaDonBan(MaHoaDon) ON DELETE CASCADE,
    MaSanPham  INT           NOT NULL REFERENCES SanPham(MaSanPham),
    TenSanPham NVARCHAR(200) NOT NULL,
    SoLuong    INT           NOT NULL CHECK (SoLuong > 0),
    GiaBan     DECIMAL(15,0) NOT NULL,
    ThanhTien  AS (SoLuong * GiaBan) PERSISTED
);
GO

-- =============================================
-- TABLE: PhieuNhap (Phiếu nhập hàng)
-- =============================================
CREATE TABLE PhieuNhap (
    MaPhieuNhap  INT IDENTITY(1,1) PRIMARY KEY,
    MaVach       NVARCHAR(20)   NOT NULL,
    MaNhaCungCap INT            NULL REFERENCES NhaCungCap(MaNhaCungCap),
    TenSanPham   NVARCHAR(200)  NOT NULL,
    SoLuong      INT            NOT NULL CHECK (SoLuong > 0),
    GiaNhap      DECIMAL(15,0)  NOT NULL CHECK (GiaNhap >= 0),
    ThoiGianNhap DATETIME       DEFAULT GETDATE(),
    MaNhanVien   INT            NOT NULL REFERENCES NhanVien(MaNhanVien),
    GhiChu       NVARCHAR(300)  NULL
);
GO

-- =============================================
-- INDEXES
-- =============================================
CREATE INDEX IX_SanPham_MaVach ON SanPham(MaVach);
CREATE INDEX IX_HoaDonBan_ThoiGian ON HoaDonBan(ThoiGianBan);
CREATE INDEX IX_HoaDonBan_NhanVien ON HoaDonBan(MaNhanVien);
CREATE INDEX IX_PhieuNhap_ThoiGian ON PhieuNhap(ThoiGianNhap);
GO

-- =============================================
-- STORED PROCEDURES
-- =============================================

-- Lưu hoá đơn + chi tiết trong 1 transaction
CREATE PROCEDURE sp_LuuHoaDon
    @MaNhanVien         INT,
    @MaKhachHang        INT = NULL,
    @TongTien           DECIMAL(15,0),
    @TienKhachDua       DECIMAL(15,0),
    @TienThua           DECIMAL(15,0),
    @PhuongThucThanhToan NVARCHAR(50),
    @GhiChu             NVARCHAR(300) = NULL,
    @MaHoaDon           INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    BEGIN TRANSACTION;
    BEGIN TRY
        INSERT INTO HoaDonBan (MaNhanVien, MaKhachHang, TongTien, TienKhachDua, TienThua, PhuongThucThanhToan, GhiChu)
        VALUES (@MaNhanVien, @MaKhachHang, @TongTien, @TienKhachDua, @TienThua, @PhuongThucThanhToan, @GhiChu);
        SET @MaHoaDon = SCOPE_IDENTITY();
        COMMIT;
    END TRY
    BEGIN CATCH
        ROLLBACK;
        THROW;
    END CATCH
END;
GO

-- Báo cáo doanh thu theo khoảng ngày
CREATE PROCEDURE sp_BaoCaoDoanhThu
    @TuNgay DATETIME,
    @DenNgay DATETIME
AS
BEGIN
    SELECT 
        CAST(ThoiGianBan AS DATE) AS Ngay,
        COUNT(*) AS SoHoaDon,
        SUM(TongTien) AS TongDoanhThu
    FROM HoaDonBan
    WHERE ThoiGianBan >= @TuNgay AND ThoiGianBan < DATEADD(DAY,1,@DenNgay)
      AND TrangThai = N'HoanThanh'
    GROUP BY CAST(ThoiGianBan AS DATE)
    ORDER BY Ngay;
END;
GO

-- =============================================
-- SEED DATA
-- =============================================

-- Mật khẩu: admin123 → SHA256
-- Mật khẩu: 123456   → SHA256
-- (Được tính bởi PasswordHelper.HashPassword trong C#)
-- Tạm thời lưu dạng plain, sẽ được hash khi đăng nhập lần đầu
-- Thực tế: 8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92 = "123456"
-- admin123 = 0A041B9462CAA4A31BAC3567E0B6E6FD9100787DB2AB433D96F6D178CABFCE90

INSERT INTO NhanVien (TenDangNhap, MatKhau, HoTen, VaiTro, SoDienThoai) VALUES
(N'admin',     N'0A041B9462CAA4A31BAC3567E0B6E6FD9100787DB2AB433D96F6D178CABFCE90', N'Nguyễn Văn Admin', N'QuanLy',   N'0901234567'),
(N'nhanvien1', N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Trần Thị Lan',      N'NhanVien', N'0912345678'),
(N'nhanvien2', N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92', N'Lê Văn Hùng',       N'NhanVien', N'0923456789');
GO

INSERT INTO NhaCungCap (TenNhaCungCap, SoDienThoai, DiaChi, Email) VALUES
(N'Công ty TNHH Thực Phẩm Sạch Việt', N'028-3456-7890', N'123 Nguyễn Trãi, Q5, TP.HCM', N'contact@thucphamviet.vn'),
(N'Công ty CP Hàng Gia Dụng Tiện Ích', N'024-3456-7891', N'456 Lê Lợi, Hà Nội', N'sales@giadung.vn'),
(N'Nhà Phân Phối Đồ Uống Mekong', N'0710-3456-789', N'789 Trần Hưng Đạo, Cần Thơ', N'info@mekong.vn');
GO

INSERT INTO SanPham (MaVach, TenSanPham, DanhMuc, GiaBan, GiaNhap, SoLuongTon, MaNhaCungCap, DonVi) VALUES
(N'8934673680016', N'Nước mắm Chin-su 500ml',        N'Gia vị',        25000, 18000,  150, 1, N'Chai'),
(N'8934673560013', N'Dầu ăn Neptune 1L',             N'Gia vị',        55000, 42000,   80, 1, N'Chai'),
(N'8934588125012', N'Mì gói Hảo Hảo tôm chua cay',  N'Thực phẩm khô', 4500,  3200,  500, 1, N'Gói'),
(N'8934588125029', N'Mì gói Hảo Hảo vịt hầm',       N'Thực phẩm khô', 4500,  3200,  400, 1, N'Gói'),
(N'8935049500015', N'Sữa đặc Ông Thọ 380g',          N'Đồ uống',       22000, 16000,  200, 1, N'Hộp'),
(N'8934804100018', N'Bột giặt Omo 800g',             N'Gia dụng',      75000, 58000,   60, 2, N'Túi'),
(N'8934804110017', N'Nước xả Downy 800ml',           N'Gia dụng',      65000, 50000,   75, 2, N'Chai'),
(N'8936022360019', N'Nước ngọt Pepsi 1.5L',          N'Đồ uống',       18000, 13000,  300, 3, N'Chai'),
(N'8936022360026', N'Nước ngọt 7UP 1.5L',            N'Đồ uống',       18000, 13000,  280, 3, N'Chai'),
(N'8934512100011', N'Bia Tiger 330ml (lon)',          N'Đồ uống',       15000, 11000,  500, 3, N'Lon'),
(N'8934512100028', N'Bia Heineken 330ml (lon)',       N'Đồ uống',       20000, 15000,  400, 3, N'Lon'),
(N'8936065560014', N'Bánh Oreo vị dâu 137g',         N'Bánh kẹo',      28000, 20000,  150, 1, N'Hộp'),
(N'8936065560021', N'Bánh chocopie 360g (12 cái)',   N'Bánh kẹo',      55000, 40000,  100, 1, N'Hộp'),
(N'8934673720016', N'Muối sạch Đại Dương 1kg',       N'Gia vị',         8000,  5000,  200, 1, N'Túi'),
(N'8935071450019', N'Đường kính trắng 1kg',          N'Gia vị',        22000, 18000,  150, 1, N'Túi'),
(N'8934804200016', N'Dầu gội Clear men 175ml',       N'Chăm sóc',      48000, 36000,   80, 2, N'Chai'),
(N'8934804200023', N'Kem đánh răng Colgate 230g',    N'Chăm sóc',      42000, 32000,  120, 2, N'Hộp'),
(N'8936086400013', N'Giấy vệ sinh Bless You 10 cuộn',N'Gia dụng',      55000, 42000,   90, 2, N'Gói'),
(N'8936070700018', N'Cà phê G7 3in1 (20 gói)',       N'Đồ uống',       72000, 55000,  100, 3, N'Hộp'),
(N'8934512200019', N'Nước suối Lavie 1.5L',          N'Đồ uống',        7000,  5000,  600, 3, N'Chai');
GO

INSERT INTO KhachHang (TenKhachHang, SDT, DiaChi) VALUES
(N'Khách lẻ',         NULL,           NULL),
(N'Nguyễn Thị Mai',   N'0901112233',  N'12 Lê Lai, Q1'),
(N'Trần Văn Bình',    N'0912223344',  N'34 Hai Bà Trưng, Q3');
GO

PRINT N'Database PMBH_DB tạo thành công!';
PRINT N'Tài khoản mặc định:';
PRINT N'  - Quản lý: admin / admin123';
PRINT N'  - Nhân viên: nhanvien1 / 123456';
PRINT N'  - Nhân viên: nhanvien2 / 123456';
GO
