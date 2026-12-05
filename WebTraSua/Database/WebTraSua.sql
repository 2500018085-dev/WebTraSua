USE master;
GO
IF DB_ID(N'2500018085') IS NOT NULL
BEGIN
    ALTER DATABASE [2500018085] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [2500018085];
END
GO
CREATE DATABASE [2500018085];
GO
USE [2500018085];
GO

CREATE TABLE LoaiSanPham (
    MaLoai   INT IDENTITY(1,1) PRIMARY KEY,
    TenLoai  NVARCHAR(100) NOT NULL UNIQUE
);
GO

CREATE TABLE NguoiDung (
    MaNguoiDung  INT IDENTITY(1,1) PRIMARY KEY,
    TenDangNhap  NVARCHAR(50)  NOT NULL UNIQUE,
    MatKhau      VARCHAR(64)   NOT NULL,
    HoTen        NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(100) NULL,
    VaiTro       NVARCHAR(20)  NOT NULL DEFAULT N'KhachHang'
                 CHECK (VaiTro IN (N'KhachHang', N'QuanTri')),
    NgayTao      DATETIME      NOT NULL DEFAULT GETDATE()
);
GO

CREATE TABLE SanPham (
    MaSanPham   INT IDENTITY(1,1) PRIMARY KEY,
    MaLoai      INT NOT NULL,
    TenSanPham  NVARCHAR(100) NOT NULL,
    Gia         DECIMAL(18,0) NOT NULL CHECK (Gia >= 0),
    MoTa        NVARCHAR(1000) NULL,
    ConBan      BIT NOT NULL DEFAULT 1,
    HinhAnh     NVARCHAR(255) NULL,
    CONSTRAINT FK_SanPham_Loai FOREIGN KEY (MaLoai) REFERENCES LoaiSanPham(MaLoai),
    CONSTRAINT UQ_SanPham_TenSanPham UNIQUE (TenSanPham)
);
GO

CREATE TABLE GioHang (
    MaGioHang    INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung  INT NOT NULL,
    MaSanPham    INT NOT NULL,
    SoLuong      INT NOT NULL DEFAULT 1 CHECK (SoLuong > 0),
    NgayThem     DATETIME NOT NULL DEFAULT GETDATE(),
    CONSTRAINT FK_GioHang_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung),
    CONSTRAINT FK_GioHang_SanPham   FOREIGN KEY (MaSanPham)   REFERENCES SanPham(MaSanPham),
    CONSTRAINT UQ_GioHang UNIQUE (MaNguoiDung, MaSanPham)
);
GO

CREATE TABLE HoaDon (
    MaHoaDon     INT IDENTITY(1,1) PRIMARY KEY,
    MaNguoiDung  INT NOT NULL,
    NgayLap      DATETIME NOT NULL DEFAULT GETDATE(),
    TongTien     DECIMAL(18,0) NOT NULL DEFAULT 0,
    TrangThai    NVARCHAR(30) NOT NULL DEFAULT N'DaThanhToan',
    CONSTRAINT FK_HoaDon_NguoiDung FOREIGN KEY (MaNguoiDung) REFERENCES NguoiDung(MaNguoiDung)
);
GO

CREATE TABLE ChiTietHoaDon (
    MaChiTiet  INT IDENTITY(1,1) PRIMARY KEY,
    MaHoaDon   INT NOT NULL,
    MaSanPham  INT NOT NULL,
    SoLuong    INT NOT NULL CHECK (SoLuong > 0),
    DonGia     DECIMAL(18,0) NOT NULL,
    ThanhTien  AS (SoLuong * DonGia) PERSISTED,
    CONSTRAINT FK_CTHD_HoaDon  FOREIGN KEY (MaHoaDon)  REFERENCES HoaDon(MaHoaDon),
    CONSTRAINT FK_CTHD_SanPham FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham)
);
GO

CREATE INDEX IX_SanPham_Loai ON SanPham(MaLoai);
CREATE INDEX IX_GioHang_User ON GioHang(MaNguoiDung);
CREATE INDEX IX_HoaDon_User  ON HoaDon(MaNguoiDung);
CREATE INDEX IX_CTHD_HoaDon  ON ChiTietHoaDon(MaHoaDon);
GO

CREATE VIEW vw_GioHangChiTiet AS
SELECT g.MaGioHang, g.MaNguoiDung, g.MaSanPham, s.TenSanPham, s.Gia,
       g.SoLuong, (g.SoLuong * s.Gia) AS ThanhTien
FROM GioHang g
JOIN SanPham s ON s.MaSanPham = g.MaSanPham;
GO

CREATE PROCEDURE sp_ThanhToan
    @MaNguoiDung INT
AS
BEGIN
    SET NOCOUNT ON;

    IF NOT EXISTS (SELECT 1 FROM GioHang WHERE MaNguoiDung = @MaNguoiDung)
    BEGIN
        SELECT CAST(0 AS INT) AS MaHoaDon;
        RETURN;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @MaHoaDon INT;

        INSERT INTO HoaDon (MaNguoiDung, NgayLap, TongTien)
        VALUES (@MaNguoiDung, GETDATE(), 0);
        SET @MaHoaDon = SCOPE_IDENTITY();

        INSERT INTO ChiTietHoaDon (MaHoaDon, MaSanPham, SoLuong, DonGia)
        SELECT @MaHoaDon, g.MaSanPham, g.SoLuong, s.Gia
        FROM GioHang g
        JOIN SanPham s ON s.MaSanPham = g.MaSanPham
        WHERE g.MaNguoiDung = @MaNguoiDung;

        UPDATE HoaDon
        SET TongTien = (SELECT SUM(ThanhTien) FROM ChiTietHoaDon WHERE MaHoaDon = @MaHoaDon)
        WHERE MaHoaDon = @MaHoaDon;

        DELETE FROM GioHang WHERE MaNguoiDung = @MaNguoiDung;

        COMMIT TRANSACTION;
        SELECT @MaHoaDon AS MaHoaDon;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

INSERT INTO LoaiSanPham (TenLoai) VALUES
(N'Trà sữa'),
(N'Trà trái cây'),
(N'Sữa tươi & đặc biệt');
GO

INSERT INTO NguoiDung (TenDangNhap, MatKhau, HoTen, Email, VaiTro) VALUES
(N'admin', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '092007'), 2), N'Quản trị viên',     N'admin@trasua.local', N'QuanTri'),
(N'khach', CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '092007'), 2), N'Khách hàng mẫu',    N'khach@trasua.local', N'KhachHang'),
(N'hieu',  CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', '092007'), 2), N'Phạm Lê Tuấn Hiếu', N'hieu@trasua.local',  N'KhachHang');
GO

INSERT INTO SanPham (MaLoai, TenSanPham, Gia, MoTa) VALUES
(1, N'Trà sữa trân châu đen',  40000, N'Trà đen pha sữa béo, kèm trân châu đen dai mềm.'),
(1, N'Trà sữa matcha',         40000, N'Bột matcha Nhật Bản hòa cùng sữa tươi, vị thanh nhẹ.'),
(1, N'Trà sữa khoai môn',      38000, N'Khoai môn nghiền mịn, thơm ngọt, béo nhẹ.'),
(1, N'Trà sữa socola',         38000, N'Socola đậm vị kết hợp trà sữa, hợp người thích ngọt.'),
(1, N'Trà sữa Thái xanh',      38000, N'Trà Thái xanh thơm đặc trưng, vị ngọt dịu.'),
(1, N'Trà ô long sữa',         39000, N'Trà ô long rang thơm, vị chát nhẹ hậu ngọt.'),
(2, N'Trà đào cam sả',         35000, N'Trà trái cây với đào miếng, cam tươi và sả, giải nhiệt.'),
(2, N'Trà vải hoa hồng',       35000, N'Trà thơm hương hoa hồng, kèm vải ngâm.'),
(2, N'Trà dâu tằm chanh dây',  39000, N'Dâu tằm chua ngọt hòa chanh dây thơm nồng.'),
(3, N'Hồng trà macchiato',     45000, N'Hồng trà đậm vị phủ lớp kem macchiato mặn ngọt.'),
(3, N'Sữa tươi trân châu đường đen', 45000, N'Sữa tươi nguyên chất với trân châu nấu đường đen.'),
(3, N'Cà phê sữa đá',          30000, N'Cà phê phin pha sữa đặc, uống lạnh.');
GO