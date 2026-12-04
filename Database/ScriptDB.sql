-- ============================================================================
-- HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ (BILLIARDS CLUB MANAGEMENT SYSTEM)
-- Sinh viên: Lại Thành Long - MSSV: 24810310231 - Lớp: D19CNPM3
-- SQL Server Instance: ADMIN-PC\KTEAM
-- Database: BilliardsDB
-- ============================================================================

USE master;
GO

IF DB_ID(N'BilliardsDB') IS NOT NULL
BEGIN
    ALTER DATABASE BilliardsDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE BilliardsDB;
END
GO

CREATE DATABASE BilliardsDB;
GO

USE BilliardsDB;
GO

-- ============================================================================
-- 1. TẠO 4 BẢNG CHÍNH & CÁC RÀNG BUỘC TOÀN VẸN
-- ============================================================================

-- Bảng 1: BanBida
CREATE TABLE BanBida (
    MaBan INT PRIMARY KEY IDENTITY(1,1),
    TenBan NVARCHAR(50) NOT NULL,
    LoaiBan NVARCHAR(30) NOT NULL,
    GiaTheoGio DECIMAL(18,2) NOT NULL CHECK (GiaTheoGio >= 0),
    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'Trống'
        CHECK (TrangThai IN (N'Trống', N'Đang chơi', N'Bảo trì'))
);
GO

-- Bảng 2: MenuDichVu
CREATE TABLE MenuDichVu (
    MaDV INT PRIMARY KEY IDENTITY(1,1),
    TenDV NVARCHAR(100) NOT NULL,
    LoaiDV NVARCHAR(30) NOT NULL
        CHECK (LoaiDV IN (N'Đồ uống', N'Đồ ăn', N'Phụ kiện')),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    TonKho INT NOT NULL DEFAULT 0 CHECK (TonKho >= 0)
);
GO

-- Bảng 3: HoaDon
CREATE TABLE HoaDon (
    MaHD INT PRIMARY KEY IDENTITY(1,1),
    MaBan INT NOT NULL FOREIGN KEY REFERENCES BanBida(MaBan),
    GioBatDau DATETIME NOT NULL,
    GioKetThuc DATETIME NULL,
    TienGioChoi DECIMAL(18,2) NOT NULL DEFAULT 0,
    TienDichVu DECIMAL(18,2) NOT NULL DEFAULT 0,
    GiamGia DECIMAL(18,2) NOT NULL DEFAULT 0,
    TrangThai BIT NOT NULL DEFAULT 0 -- 0: Đang mở, 1: Đã thanh toán
);
GO

-- Bảng 4: ChiTietHoaDon
CREATE TABLE ChiTietHoaDon (
    MaHD INT NOT NULL FOREIGN KEY REFERENCES HoaDon(MaHD),
    MaDV INT NOT NULL FOREIGN KEY REFERENCES MenuDichVu(MaDV),
    SoLuong INT NOT NULL CHECK (SoLuong > 0),
    DonGia DECIMAL(18,2) NOT NULL CHECK (DonGia >= 0),
    PRIMARY KEY (MaHD, MaDV)
);
GO

-- ============================================================================
-- 2. DỮ LIỆU MẪU BÀN BIDA (8 BÀN - ĐỦ 3 LOẠI & 3 TRẠNG THÁI)
-- ============================================================================
INSERT INTO BanBida (TenBan, LoaiBan, GiaTheoGio, TrangThai) VALUES
(N'Bàn Lỗ 01',          N'Pool (Lỗ)',      60000,  N'Đang chơi'), -- MaBan = 1
(N'Bàn Lỗ 02',          N'Pool (Lỗ)',      60000,  N'Trống'),     -- MaBan = 2
(N'Bàn Lỗ 03',          N'Pool (Lỗ)',      60000,  N'Trống'),     -- MaBan = 3
(N'Bàn Lỗ 04',          N'Pool (Lỗ)',      60000,  N'Trống'),     -- MaBan = 4
(N'Bàn Carom 01',       N'Carom (Phăng)',  80000,  N'Đang chơi'), -- MaBan = 5
(N'Bàn Carom 02',       N'Carom (Phăng)',  80000,  N'Trống'),     -- MaBan = 6
(N'Bàn Snooker VIP 01', N'Snooker',       120000,  N'Trống'),     -- MaBan = 7
(N'Bàn Lỗ 05',          N'Pool (Lỗ)',      60000,  N'Bảo trì');   -- MaBan = 8
GO

-- ============================================================================
-- 3. DỮ LIỆU MẪU DỊCH VỤ (8 MÓN - CÓ 4 MÓN TỒN KHO <= 10 ĐỂ CẢNH BÁO)
-- ============================================================================
INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES
(N'Nước tăng lực Sting Dâu', N'Đồ uống',  15000,  4), -- MaDV = 1 (Sắp hết)
(N'Bò húc RedBull',          N'Đồ uống',  18000,  7), -- MaDV = 2 (Sắp hết)
(N'Mì xào bò trứng',         N'Đồ ăn',    35000,  3), -- MaDV = 3 (Sắp hết)
(N'Khăn lạnh cao cấp',       N'Đồ uống',   5000,  9), -- MaDV = 4 (Sắp hết)
(N'Trà đá',                  N'Đồ uống',   5000, 50), -- MaDV = 5
(N'Nước suối Aquafina',      N'Đồ uống',  10000, 40), -- MaDV = 6
(N'Thuê gậy Carbon Pro',     N'Phụ kiện', 50000, 12), -- MaDV = 7
(N'Phấn bida cao cấp',       N'Phụ kiện', 20000, 15); -- MaDV = 8
GO

-- ============================================================================
-- 4. DỮ LIỆU MẪU 22 HÓA ĐƠN ĐÃ THANH TOÁN TRONG 7 NGÀY GẦN NHẤT
--    Phân bổ đều các ngày (-6..0), đủ 3 loại bàn & đủ 5 khung giờ
-- ============================================================================
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

-- Helper: tạo mốc thời gian theo ngày lệch và giờ:phút
-- Ngày -6 (3 hóa đơn)
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(MINUTE,  9*60 + 15, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(MINUTE, 10*60 + 45, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)),  90000,  53000,     0, 1), -- HD 1: 1.5h Pool (08h-12h)
(5, DATEADD(MINUTE, 14*60 + 00, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(MINUTE, 16*60 + 00, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 160000, 101000,     0, 1), -- HD 2: 2.0h Carom (12h-16h)
(7, DATEADD(MINUTE, 19*60 + 30, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), DATEADD(MINUTE, 21*60 + 30, CAST(DATEADD(DAY, -6, @Today) AS DATETIME)), 240000, 140000, 20000, 1), -- HD 3: 2.0h Snooker (19h-23h)

-- Ngày -5 (3 hóa đơn)
(2, DATEADD(MINUTE, 10*60 + 00, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(MINUTE, 11*60 + 30, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)),  90000,  40000,     0, 1), -- HD 4: 1.5h Pool (08h-12h)
(6, DATEADD(MINUTE, 17*60 + 15, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(MINUTE, 19*60 + 00, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 140000,  86000,     0, 1), -- HD 5: 1.75h Carom (16h-19h)
(3, DATEADD(MINUTE, 20*60 + 00, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), DATEADD(MINUTE, 22*60 + 30, CAST(DATEADD(DAY, -5, @Today) AS DATETIME)), 150000,  95000,     0, 1), -- HD 6: 2.5h Pool (19h-23h)

-- Ngày -4 (3 hóa đơn)
(4, DATEADD(MINUTE, 13*60 + 30, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(MINUTE, 15*60 + 15, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 105000,  66000,     0, 1), -- HD 7: 1.75h Pool (12h-16h)
(7, DATEADD(MINUTE, 19*60 + 45, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(MINUTE, 22*60 + 15, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 300000, 156000, 10000, 1), -- HD 8: 2.5h Snooker (19h-23h)
(5, DATEADD(MINUTE, 23*60 + 10, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), DATEADD(MINUTE, 24*60 + 40, CAST(DATEADD(DAY, -4, @Today) AS DATETIME)), 120000,  73000,     0, 1), -- HD 9: 1.5h Carom (Sau 23h)

-- Ngày -3 (3 hóa đơn)
(1, DATEADD(MINUTE,  8*60 + 45, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(MINUTE, 10*60 + 15, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)),  90000,  45000,     0, 1), -- HD 10: 1.5h Pool (08h-12h)
(6, DATEADD(MINUTE, 16*60 + 30, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(MINUTE, 18*60 + 30, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 160000, 108000,     0, 1), -- HD 11: 2.0h Carom (16h-19h)
(2, DATEADD(MINUTE, 20*60 + 15, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), DATEADD(MINUTE, 22*60 + 45, CAST(DATEADD(DAY, -3, @Today) AS DATETIME)), 150000,  90000,     0, 1), -- HD 12: 2.5h Pool (19h-23h)

-- Ngày -2 (4 hóa đơn)
(3, DATEADD(MINUTE, 12*60 + 30, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(MINUTE, 14*60 + 00, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)),  90000,  55000,     0, 1), -- HD 13: 1.5h Pool (12h-16h)
(5, DATEADD(MINUTE, 17*60 + 00, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(MINUTE, 19*60 + 30, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 200000, 121000, 10000, 1), -- HD 14: 2.5h Carom (16h-19h)
(7, DATEADD(MINUTE, 20*60 + 00, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(MINUTE, 22*60 + 00, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), 240000, 165000,     0, 1), -- HD 15: 2.0h Snooker (19h-23h)
(4, DATEADD(MINUTE, 23*60 + 15, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)), DATEADD(MINUTE, 24*60 + 30, CAST(DATEADD(DAY, -2, @Today) AS DATETIME)),  75000,  46000,     0, 1), -- HD 16: 1.25h Pool (Sau 23h)

-- Ngày -1 (4 hóa đơn)
(2, DATEADD(MINUTE,  9*60 + 30, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(MINUTE, 11*60 + 30, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 120000,  65000,     0, 1), -- HD 17: 2.0h Pool (08h-12h)
(6, DATEADD(MINUTE, 14*60 + 15, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(MINUTE, 16*60 + 15, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 160000,  95000,     0, 1), -- HD 18: 2.0h Carom (12h-16h)
(1, DATEADD(MINUTE, 19*60 + 15, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(MINUTE, 21*60 + 45, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 150000, 118000,     0, 1), -- HD 19: 2.5h Pool (19h-23h)
(7, DATEADD(MINUTE, 20*60 + 30, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), DATEADD(MINUTE, 23*60 + 00, CAST(DATEADD(DAY, -1, @Today) AS DATETIME)), 300000, 180000, 20000, 1), -- HD 20: 2.5h Snooker (19h-23h)

-- Hôm nay (2 hóa đơn đã thanh toán trước đó trong ngày)
(3, DATEADD(MINUTE,  8*60 + 30, CAST(@Today AS DATETIME)),                   DATEADD(MINUTE, 10*60 + 00, CAST(@Today AS DATETIME)),                    90000,  58000,     0, 1), -- HD 21: 1.5h Pool (08h-12h)
(7, DATEADD(MINUTE,  9*60 + 00, CAST(@Today AS DATETIME)),                   DATEADD(MINUTE, 10*60 + 15, CAST(@Today AS DATETIME)),                   150000, 105000,     0, 1); -- HD 22: 1.25h Snooker (08h-12h)
GO

-- Chi tiết hóa đơn cho 22 hóa đơn đã thanh toán (tổng khớp chính xác với HoaDon.TienDichVu)
INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
-- HD 1: 2*15k + 1*18k + 1*5k = 53,000
(1, 1, 2, 15000), (1, 2, 1, 18000), (1, 4, 1, 5000),
-- HD 2: 2*18k + 1*35k + 2*10k + 2*5k = 101,000
(2, 2, 2, 18000), (2, 3, 1, 35000), (2, 6, 2, 10000), (2, 5, 2, 5000),
-- HD 3: 2*15k + 1*50k + 1*35k + 1*20k + 1*5k = 140,000
(3, 1, 2, 15000), (3, 7, 1, 50000), (3, 3, 1, 35000), (3, 8, 1, 20000), (3, 4, 1, 5000),
-- HD 4: 2*15k + 2*5k = 40,000
(4, 1, 2, 15000), (4, 5, 2, 5000),
-- HD 5: 2*18k + 1*50k = 86,000
(5, 2, 2, 18000), (5, 7, 1, 50000),
-- HD 6: 3*15k + 1*35k + 3*5k = 95,000
(6, 1, 3, 15000), (6, 3, 1, 35000), (6, 4, 3, 5000),
-- HD 7: 2*18k + 2*10k + 2*5k = 66,000
(7, 2, 2, 18000), (7, 6, 2, 10000), (7, 5, 2, 5000),
-- HD 8: 2*18k + 2*35k + 1*50k = 156,000
(8, 2, 2, 18000), (8, 3, 2, 35000), (8, 7, 1, 50000),
-- HD 9: 1*18k + 1*35k + 2*10k = 73,000
(9, 2, 1, 18000), (9, 3, 1, 35000), (9, 6, 2, 10000),
-- HD 10: 2*15k + 1*10k + 1*5k = 45,000
(10, 1, 2, 15000), (10, 6, 1, 10000), (10, 5, 1, 5000),
-- HD 11: 3*18k + 1*35k + 1*10k + 1*9? -> 3*18k(54k) + 1*35k(35k) + 1*15k(15k)... let's make exact: 1*18k + 2*15k + 1*50k + 2*5k = 108,000
(11, 2, 1, 18000), (11, 1, 2, 15000), (11, 7, 1, 50000), (11, 4, 2, 5000),
-- HD 12: 2*15k + 1*35k + 2*10k + 1*5k = 90,000
(12, 1, 2, 15000), (12, 3, 1, 35000), (12, 6, 2, 10000), (12, 5, 1, 5000),
-- HD 13: 3*15k + 2*5k = 55,000
(13, 1, 3, 15000), (13, 4, 2, 5000),
-- HD 14: 2*18k + 1*35k + 1*50k = 121,000
(14, 2, 2, 18000), (14, 3, 1, 35000), (14, 7, 1, 50000),
-- HD 15: 3*15k + 2*35k + 1*50k = 165,000
(15, 1, 3, 15000), (15, 3, 2, 35000), (15, 7, 1, 50000),
-- HD 16: 2*18k + 2*5k = 46,000
(16, 2, 2, 18000), (16, 5, 2, 5000),
-- HD 17: 2*15k + 1*35k = 65,000
(17, 1, 2, 15000), (17, 3, 1, 35000),
-- HD 18: 2*15k + 1*35k + 2*10k + 2*5k = 95,000
(18, 1, 2, 15000), (18, 3, 1, 35000), (18, 6, 2, 10000), (18, 4, 2, 5000),
-- HD 19: 3*15k + 1*18k + 1*35k + 1*20k = 118,000
(19, 1, 3, 15000), (19, 2, 1, 18000), (19, 3, 1, 35000), (19, 8, 1, 20000),
-- HD 20: 4*15k + 2*35k + 1*50k = 180,000
(20, 1, 4, 15000), (20, 3, 2, 35000), (20, 7, 1, 50000),
-- HD 21: 2*15k + 1*18k + 2*5k = 58,000
(21, 1, 2, 15000), (21, 2, 1, 18000), (21, 5, 2, 5000),
-- HD 22: 1*50k + 1*35k + 2*10k = 105,000
(22, 7, 1, 50000), (22, 3, 1, 35000), (22, 6, 2, 10000);
GO

-- ============================================================================
-- 5. DỮ LIỆU MẪU 2 HÓA ĐƠN ĐANG MỞ (TrangThai = 0) CHO 2 BÀN ĐANG CHƠI
--    Bàn Lỗ 01 (MaBan = 1) và Bàn Carom 01 (MaBan = 5)
-- ============================================================================
INSERT INTO HoaDon (MaBan, GioBatDau, GioKetThuc, TienGioChoi, TienDichVu, GiamGia, TrangThai) VALUES
(1, DATEADD(MINUTE, -48, GETDATE()), NULL, 0, 53000, 0, 0), -- HD 23: Bàn Lỗ 01 đang chơi ~48 phút
(5, DATEADD(MINUTE, -75, GETDATE()), NULL, 0, 88000, 0, 0); -- HD 24: Bàn Carom 01 đang chơi ~75 phút
GO

INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES
-- HD 23 (Bàn Lỗ 01): 2 Sting Dâu (30k) + 1 RedBull (18k) + 1 Khăn lạnh (5k) = 53,000
(23, 1, 2, 15000),
(23, 2, 1, 18000),
(23, 4, 1,  5000),
-- HD 24 (Bàn Carom 01): 1 Thuê gậy Carbon Pro (50k) + 1 Mì xào bò trứng (35k) + 1 Trà đá? Wait: 50k + 35k? Let's make 1 RedBull(18k)+1 Phấn(20k)+1 Gậy(50k) = 88,000
(24, 7, 1, 50000),
(24, 8, 1, 20000),
(24, 2, 1, 18000);
GO

PRINT N'Khởi tạo CSDL BilliardsDB thành công!';
GO
