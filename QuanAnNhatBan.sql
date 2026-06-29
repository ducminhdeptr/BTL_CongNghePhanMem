-- =========================================================
-- SCRIPT KHỞI TẠO CƠ SỞ DỮ LIỆU VÀ CHÈN DỮ LIỆU MẪU (15 DÒNG/BẢNG)
-- HỆ THỐNG WEBSITE NHÀ HÀNG NHẬT BẢN CAO CẤP "KIWAMI"
-- =========================================================

USE master;
GO

-- 1. Tạo Database
IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'QuanAnNhatBan')
BEGIN
    CREATE DATABASE QuanAnNhatBan;
END
GO

USE QuanAnNhatBan;
GO

-- 2. Xóa các bảng cũ theo thứ tự khóa ngoại để tránh xung đột
IF OBJECT_ID('dbo.DanhGia', 'U') IS NOT NULL DROP TABLE dbo.DanhGia;
IF OBJECT_ID('dbo.TaiKhoan', 'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID('dbo.ChiTietDonHang', 'U') IS NOT NULL DROP TABLE dbo.ChiTietDonHang;
IF OBJECT_ID('dbo.DonHang', 'U') IS NOT NULL DROP TABLE dbo.DonHang;
IF OBJECT_ID('dbo.KhuyenMai', 'U') IS NOT NULL DROP TABLE dbo.KhuyenMai;
IF OBJECT_ID('dbo.MonAn', 'U') IS NOT NULL DROP TABLE dbo.MonAn;
IF OBJECT_ID('dbo.KhachHang', 'U') IS NOT NULL DROP TABLE dbo.KhachHang;
IF OBJECT_ID('dbo.NhanVien', 'U') IS NOT NULL DROP TABLE dbo.NhanVien;
GO

-- 3. Tạo bảng NhanVien
CREATE TABLE dbo.NhanVien (
    MaNhanVien INT PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    ViTri NVARCHAR(50) NOT NULL
);

-- 4. Tạo bảng KhachHang
CREATE TABLE dbo.KhachHang (
    MaKhachHang INT PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai NVARCHAR(15) NOT NULL
);

-- 5. Tạo bảng MonAn (Thực đơn)
CREATE TABLE dbo.MonAn (
    MaMonAn INT PRIMARY KEY,
    TenMon NVARCHAR(100) NOT NULL,
    PhanLoai NVARCHAR(50) NOT NULL,
    Gia DECIMAL(18, 0) NOT NULL,
    HinhAnh NVARCHAR(MAX) NULL,
    MoTa NVARCHAR(MAX) NULL
);

-- 6. Tạo bảng KhuyenMai
CREATE TABLE dbo.KhuyenMai (
    MaKhuyenMai INT PRIMARY KEY,
    TenChuongTrinh NVARCHAR(100) NOT NULL,
    MaGiamGia NVARCHAR(20) NULL UNIQUE,
    PhanTramGiam DECIMAL(5, 2) NOT NULL,
    SoTienGiam DECIMAL(18, 0) NOT NULL,
    NgayBatDau DATETIME NOT NULL,
    NgayKetThuc DATETIME NOT NULL,
    TrangThai BIT NOT NULL DEFAULT 1
);

-- 7. Tạo bảng DonHang
CREATE TABLE dbo.DonHang (
    MaDonHang INT PRIMARY KEY,
    MaKhachHang INT NOT NULL,
    MaNhanVien INT NOT NULL,
    MaKhuyenMai INT NULL,
    NgayDat DATETIME NOT NULL,
    TongTien DECIMAL(18, 0) NOT NULL,
    TrangThai NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang),
    FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien),
    FOREIGN KEY (MaKhuyenMai) REFERENCES dbo.KhuyenMai(MaKhuyenMai) ON DELETE SET NULL
);

-- 8. Tạo bảng ChiTietDonHang
CREATE TABLE dbo.ChiTietDonHang (
    MaChiTiet INT PRIMARY KEY,
    MaDonHang INT NOT NULL,
    MaMonAn INT NOT NULL,
    SoLuong INT NOT NULL,
    DonGia DECIMAL(18, 0) NOT NULL,
    FOREIGN KEY (MaDonHang) REFERENCES dbo.DonHang(MaDonHang) ON DELETE CASCADE,
    FOREIGN KEY (MaMonAn) REFERENCES dbo.MonAn(MaMonAn)
);

-- 9. Tạo bảng TaiKhoan
CREATE TABLE dbo.TaiKhoan (
    MaTaiKhoan INT PRIMARY KEY,
    TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
    MatKhau NVARCHAR(255) NOT NULL,
    VaiTro NVARCHAR(20) NOT NULL DEFAULT 'Customer',
    TrangThai BIT NOT NULL DEFAULT 1,
    MaNhanVien INT NULL,
    MaKhachHang INT NULL,
    FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien),
    FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang) ON DELETE SET NULL
);

-- 10. Tạo bảng DanhGia
CREATE TABLE dbo.DanhGia (
    MaDanhGia INT PRIMARY KEY,
    MaKhachHang INT NOT NULL,
    MaMonAn INT NOT NULL,
    DiemSo INT NOT NULL CHECK (DiemSo BETWEEN 1 AND 5),
    BinhLuan NVARCHAR(500) NULL,
    NgayDanhGia DATETIME NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang) ON DELETE CASCADE,
    FOREIGN KEY (MaMonAn) REFERENCES dbo.MonAn(MaMonAn) ON DELETE CASCADE
);
GO

-- =========================================================
-- CHÈN DỮ LIỆU MẪU (MỖI BẢNG 15 DÒNG)
-- =========================================================

-- 1. Chèn dữ liệu bảng NhanVien (15 dòng)
INSERT INTO dbo.NhanVien (MaNhanVien, HoTen, ViTri) VALUES
(1, N'Nguyễn Hoài An', N'Admin'),
(2, N'Trần Minh Tâm', N'Manager'),
(3, N'Lê Thị Mai', N'Thu ngân'),
(4, N'Phạm Quốc Bảo', N'Đầu bếp chính'),
(5, N'Vũ Hoàng Nam', N'Phục vụ'),
(6, N'Đỗ Thùy Chi', N'Phục vụ'),
(7, N'Ngô Văn Đạt', N'Đầu bếp phụ'),
(8, N'Lý Khánh Vân', N'Phục vụ'),
(9, N'Hoàng Anh Tuấn', N'Bảo vệ'),
(10, N'Bùi Tiến Dũng', N'Đầu bếp phụ'),
(11, N'Phan Thanh Hằng', N'Thu ngân'),
(12, N'Tạ Minh Quân', N'Phục vụ'),
(13, N'Trương Mỹ Linh', N'Phục vụ'),
(14, N'Võ Duy Mạnh', N'Pha chế'),
(15, N'Nguyễn Bích Ngọc', N'Lao công');

-- 2. Chèn dữ liệu bảng KhachHang (15 dòng)
INSERT INTO dbo.KhachHang (MaKhachHang, HoTen, SoDienThoai) VALUES
(1, N'Phạm Minh Huy', '0901234567'),
(2, N'Lê Thảo Vy', '0912345678'),
(3, N'Trần Hoàng Long', '0923456789'),
(4, N'Nguyễn Khánh Linh', '0934567890'),
(5, N'Huỳnh Anh Tuấn', '0945678901'),
(6, N'Vũ Ngọc Anh', '0956789012'),
(7, N'Đặng Minh Khang', '0967890123'),
(8, N'Đỗ Hải Yến', '0978901234'),
(9, N'Trịnh Xuân Bách', '0989012345'),
(10, N'Bùi Phương Thảo', '0990123456'),
(11, N'Nguyễn Đức Anh', '0812345678'),
(12, N'Phan Quỳnh Chi', '0823456789'),
(13, N'Lâm Gia Bảo', '0834567890'),
(14, N'Cao Mỹ Hạnh', '0845678901'),
(15, N'Dương Chí Thành', '0856789012');

-- 3. Chèn dữ liệu bảng MonAn (15 dòng bao gồm phần nước / Đồ uống có hình ảnh độc nhất)
INSERT INTO dbo.MonAn (MaMonAn, TenMon, PhanLoai, Gia, HinhAnh, MoTa) VALUES
-- Món ăn chính & Khai vị (10 món)
(1, N'Sashimi Cá Hồi Thượng Hạng', N'Sashimi', 250000, 'https://images.unsplash.com/photo-1534482421-64566f976cfa?auto=format&fit=crop&w=300&q=80', N'Những lát cá hồi tươi sống cắt lát mỏng tinh tế, ngọt béo tự nhiên ăn kèm mù tạt và tía tô.'),
(2, N'Sashimi Cá Ngừ Đại Dương', N'Sashimi', 280000, 'https://images.unsplash.com/photo-1534604973900-c43ab4c2e0ab?auto=format&fit=crop&w=300&q=80', N'Sashimi cá ngừ vây xanh tươi rói, thớ thịt đỏ hồng săn chắc ngọt đậm đà.'),
(3, N'Sushi Cuộn Trứng Muối & Lươn Nhật', N'Sushi', 190000, 'https://images.unsplash.com/photo-1579871494447-9811cf80d66c?auto=format&fit=crop&w=300&q=80', N'Sushi cuộn lươn nướng sốt Kabayaki đặc trưng kết hợp sốt trứng muối béo ngậy.'),
(4, N'Nigiri Lươn Nhật (Unagi)', N'Sushi', 120000, 'https://images.unsplash.com/photo-1617196034796-73dfa7b1fd56?auto=format&fit=crop&w=300&q=80', N'Cơm nắm dẻo thơm kết hợp lươn nướng đậm đà, rắc thêm vừng rang thơm phức.'),
(5, N'Mì Ramen Xương Heo Tonkotsu', N'Ramen', 150000, 'https://images.unsplash.com/photo-1569718212165-3a8278d5f624?auto=format&fit=crop&w=300&q=80', N'Sợi mì Ramen tươi dai ngon hòa quyện nước súp xương hầm béo ngậy đậm đà suốt 12 tiếng.'),
(6, N'Mì Ramen Hải Sản Cay', N'Ramen', 170000, 'https://images.unsplash.com/photo-1557872943-16a5ac26437e?auto=format&fit=crop&w=300&q=80', N'Mì ramen sốt cay đậm đà với tôm sú, mực tươi, nghêu và rau củ quả Nhật Bản.'),
(7, N'Bánh Bạch Tuộc Takoyaki', N'Khai vị', 80000, 'https://images.unsplash.com/photo-1596450514735-111a2fe02935?auto=format&fit=crop&w=300&q=80', N'Bánh tròn nhân bạch tuộc truyền thống, rắc cá bào Katsuobushi và sốt béo ngậy.'),
(8, N'Tempura Tôm Sú & Rau Củ', N'Tempura', 140000, 'https://images.unsplash.com/photo-1581546129824-77f6b2156828?auto=format&fit=crop&w=300&q=80', N'Tôm sú và rau củ chiên xù giòn tan rụm trong miệng ăn kèm nước sốt tempura nhạt.'),
(9, N'Súp Miso Rong Biển Đậu Hũ', N'Khai vị', 40000, 'https://images.unsplash.com/photo-1547592180-85f173990554?auto=format&fit=crop&w=300&q=80', N'Súp miso truyền thống thanh đạm nấu cùng đậu hũ non và rong biển Wakame.'),
(10, N'Salad Rong Nho Trứng Cua', N'Khai vị', 95000, 'https://images.unsplash.com/photo-1546069901-ba9599a7e63c?auto=format&fit=crop&w=300&q=80', N'Rong nho biển tươi giòn kết hợp nước sốt mè rang béo ngậy cùng trứng cua giòn tan.'),
-- Phần nước / Đồ uống (5 món)
(11, N'Rượu Sake vảy vàng Premium', N'Đồ uống', 450000, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS7Qw3i4j0lt8mLkn6wtZp3QB1DzHaUHRQac2oiLFLWVw&s=10', N'Rượu Sake truyền thống cao cấp chứa các lá vàng mỏng sang trọng, thích hợp cho tiệc lớn.'),
(12, N'Trà Xanh Matcha Nhật Bản', N'Đồ uống', 45000, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRx_jPAdHGYDGVr2nJoZWZESsjt6Qb5rOfgOGL_oidsww&s=10', N'Bột matcha Uji nguyên chất pha chế với sữa tươi béo nhẹ hoặc uống nóng thanh mát cơ thể.'),
(13, N'Rượu Mơ Umeshu Truyền Thống', N'Đồ uống', 120000, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTmbzSzamaKUP4jekX6H_c42HlWvArk4LBy8sYVJoTWRA&s=10', N'Rượu mơ Nhật Bản chua ngọt dịu, nồng độ cồn nhẹ nhàng tinh tế dễ uống.'),
(14, N'Nước Ép Trái Cây Yuzu', N'Đồ uống', 55000, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSmM5GhJHeiDQmHNmN5dtP4LiacaFWgIUGMslsA_gtU5w&s=10', N'Nước ép từ quả quýt Yuzu Nhật Bản thanh mát, thơm nồng nàn sảng khoái.'),
(15, N'Trà Oolong Thượng Hạng', N'Đồ uống', 35000, 'https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRyh1GFoFC1AgZOAHd6TQEeQ5bvXxHGO7gGfNoLWIw55A&s', N'Trà oolong ướp lạnh mát lành giúp trung hòa vị béo sau các món ăn chính.'),
-- 10 Món mới bổ sung độc nhất (mã 16 đến 25)
(16, N'Sushi Cá Ngừ Nigiri', N'Sushi', 130000, 'https://images.unsplash.com/photo-1607330289024-1535c6b4e1c1?auto=format&fit=crop&w=300&q=80', N'Nắm cơm giấm dẻo kết hợp lát cá ngừ đỏ thắm thượng hạng tươi ngon.'),
(17, N'Mì Udon Thịt Bò Úc', N'Udon', 160000, 'https://images.unsplash.com/photo-1585032226651-759b368d7246?auto=format&fit=crop&w=300&q=80', N'Sợi mì Udon to mềm dẻo dai ăn cùng thịt bò Úc nhập khẩu và nước dùng thanh ngọt.'),
(18, N'Bánh Xèo Okonomiyaki kiểu Osaka', N'Khai vị', 95000, 'https://images.unsplash.com/photo-1632750435322-a9b0c2e6462e?auto=format&fit=crop&w=300&q=80', N'Bánh xèo truyền thống Nhật Bản ngập nhân hải sản, bắp cải, rưới sốt okonomi đặc trưng.'),
(19, N'Cơm Lươn Nướng Unadon', N'Cơm', 220000, 'https://images.unsplash.com/photo-1574484284002-952d92456975?auto=format&fit=crop&w=300&q=80', N'Bát cơm dẻo nóng hổi phủ lươn nướng sốt ngọt béo ngậy tẩm ướp chuẩn vị Nhật.'),
(20, N'Sashimi Sò Điệp Nhật (Hotate)', N'Sashimi', 320000, 'https://images.unsplash.com/photo-1625938146369-adc83368bda7?auto=format&fit=crop&w=300&q=80', N'Sò điệp trắng ngần tươi rói nhập từ Hokkaido, thịt ngọt thanh và mềm như bơ.'),
(21, N'Thịt Xiên Nướng Yakitori', N'Khai vị', 75000, 'https://images.unsplash.com/photo-1529193591184-b1d58069ecdd?auto=format&fit=crop&w=300&q=80', N'Thịt gà xiên tre nướng lò than hoa thơm phức, phết sốt Tare đặc sản ngọt mặn.'),
(22, N'Sủi Cảo Chiên Gyoza', N'Khai vị', 85000, 'https://images.unsplash.com/photo-1541696432-82c6da8ce7bf?auto=format&fit=crop&w=300&q=80', N'Sủi cảo nhân thịt heo băm và rau hẹ, áp chảo giòn một mặt chuẩn ẩm thực đường phố Tokyo.'),
(23, N'Cá Saba Nướng Muối', N'Món chính', 110000, 'https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?auto=format&fit=crop&w=300&q=80', N'Cá saba tươi nướng muối giòn da, thịt béo thơm tự nhiên vắt thêm chanh tươi.'),
(24, N'Trứng Hấp Chawanmushi', N'Khai vị', 50000, 'https://images.unsplash.com/photo-1604328698692-f76ea9498e76?auto=format&fit=crop&w=300&q=80', N'Món trứng hấp mịn màng như thạch chứa tôm, thịt gà, nấm hương Nhật Bản thanh tao.'),
(25, N'Bánh Mochi Giọt Nước', N'Tráng miệng', 60000, 'https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=300&q=80', N'Bánh tráng miệng trong suốt thanh mát ăn kèm bột đậu nành Kinako và sốt đường đen Kuromitsu.');

-- 4. Chèn dữ liệu bảng KhuyenMai (15 dòng)
INSERT INTO dbo.KhuyenMai (MaKhuyenMai, TenChuongTrinh, MaGiamGia, PhanTramGiam, SoTienGiam, NgayBatDau, NgayKetThuc, TrangThai) VALUES
(1, N'Khuyến mãi Khai trương giảm 10%', 'HELLO10', 10.00, 0, '2026-01-01', '2026-12-31', 1),
(2, N'Mừng ngày Quốc khánh', 'QUOCKHANH', 15.00, 0, '2026-09-01', '2026-09-05', 1),
(3, N'Voucher tri ân Khách hàng VIP', 'VIPKWM', 0.00, 100000, '2026-01-01', '2026-12-31', 1),
(4, N'Giảm giá ẩm thực mùa hè', 'SUMMER26', 12.00, 0, '2026-06-01', '2026-08-31', 1),
(5, N'Đón Trung Thu Vui Vẻ', 'TRUNGTHU', 10.00, 0, '2026-09-10', '2026-09-20', 1),
(6, N'Khuyến mãi Noel Ấm Áp', 'NOEL2026', 20.00, 0, '2026-12-20', '2026-12-26', 1),
(7, N'Mã giảm giá đặc quyền cuối tuần', 'WEEKEND', 5.00, 0, '2026-01-01', '2026-12-31', 1),
(8, N'Kỷ niệm ngày thành lập Kiwami', 'KIWAMI5Y', 25.00, 0, '2026-10-10', '2026-10-15', 1),
(9, N'Giờ vàng giảm giá sâu', 'HAPPYHOUR', 15.00, 0, '2026-01-01', '2026-12-31', 1),
(10, N'Giảm tiền trực tiếp hóa đơn lớn', 'BIGBILL', 0.00, 200000, '2026-01-01', '2026-12-31', 1),
(11, N'Khuyến mại Chào mùa thu', 'AUTUMN26', 8.00, 0, '2026-09-01', '2026-11-30', 1),
(12, N'Voucher sinh nhật khách hàng', 'BIRTHDAY', 15.00, 0, '2026-01-01', '2026-12-31', 1),
(13, N'Đăng ký tài khoản mới nhận ngay', 'NEWMEMBER', 0.00, 50000, '2026-01-01', '2026-12-31', 1),
(14, N'Giảm giá trải nghiệm Sushi mới', 'SUSHINEW', 10.00, 0, '2026-06-01', '2026-07-31', 1),
(15, N'Chào Xuân Mới 2027', 'HAPPY2027', 20.00, 0, '2026-12-30', '2027-01-05', 1);

-- 5. Chèn dữ liệu bảng DonHang (15 dòng)
INSERT INTO dbo.DonHang (MaDonHang, MaKhachHang, MaNhanVien, MaKhuyenMai, NgayDat, TongTien, TrangThai) VALUES
(1, 1, 3, 1, '2026-06-01 18:30:00', 495000, 'Completed'),
(2, 2, 3, NULL, '2026-06-02 19:15:00', 120000, 'Completed'),
(3, 3, 11, 3, '2026-06-03 12:00:00', 300000, 'Completed'),
(4, 4, 11, NULL, '2026-06-10 17:00:00', 150000, 'Completed'),
(5, 5, 3, 7, '2026-06-12 20:00:00', 237500, 'Completed'),
(6, 6, 3, NULL, '2026-06-15 11:30:00', 450000, 'Completed'),
(7, 7, 11, NULL, '2026-06-18 19:00:00', 370000, 'Completed'),
(8, 8, 11, 4, '2026-06-20 18:00:00', 440000, 'Completed'),
(9, 9, 3, NULL, '2026-06-21 21:00:00', 95000, 'Completed'),
(10, 10, 3, 10, '2026-06-22 12:30:00', 600000, 'Completed'),
(11, 11, 11, NULL, '2026-06-24 13:00:00', 150000, 'Completed'),
(12, 12, 11, NULL, '2026-06-25 18:45:00', 250000, 'Completed'),
(13, 13, 3, 13, '2026-06-26 19:30:00', 190000, 'Completed'),
(14, 14, 3, NULL, '2026-06-28 17:15:00', 280000, 'Completed'),
(15, 15, 11, NULL, '2026-06-29 11:00:00', 80000, 'Pending');

-- 6. Chèn dữ liệu bảng ChiTietDonHang (15 dòng)
INSERT INTO dbo.ChiTietDonHang (MaChiTiet, MaDonHang, MaMonAn, SoLuong, DonGia) VALUES
(1, 1, 1, 2, 250000), -- 2 Sashimi Cá Hồi (500k trước KM)
(2, 1, 12, 1, 45000), -- 1 Trà Xanh (45k)
(3, 2, 4, 1, 120000), -- 1 Nigiri Lươn Nhật
(4, 3, 2, 1, 280000), -- 1 Sashimi Cá Ngừ (400k trước KM)
(5, 3, 13, 1, 120000), -- 1 Rượu Mơ
(6, 4, 5, 1, 150000), -- 1 Mì Ramen Xương Heo
(7, 5, 1, 1, 250000), -- 1 Sashimi Cá Hồi
(8, 6, 11, 1, 450000), -- 1 Rượu Sake vảy vàng
(9, 7, 3, 1, 190000), -- 1 Sushi Cuộn Trứng Muối & Lươn Nhật
(10, 7, 6, 1, 170000), -- 1 Mì Ramen Hải Sản
(11, 7, 15, 2, 35000), -- 2 Trà Oolong (70k)
(12, 8, 1, 2, 250000), -- 2 Sashimi Cá Hồi
(13, 9, 10, 1, 95000), -- 1 Salad Rong Nho
(14, 10, 1, 3, 250000), -- 3 Sashimi Cá Hồi (800k trước KM)
(15, 10, 14, 1, 55000); -- 1 Nước Ép Trái Cây Yuzu

-- 7. Chèn dữ liệu bảng TaiKhoan (15 dòng gồm 1 Admin, 3 NhanVien, 11 KhachHang)
INSERT INTO dbo.TaiKhoan (MaTaiKhoan, TenDangNhap, MatKhau, VaiTro, TrangThai, MaNhanVien, MaKhachHang) VALUES
-- Admin
(1, 'admin_an', '12345', 'Admin', 1, 1, NULL),
-- Nhân viên
(2, 'manager_tam', '12345', 'NhanVien', 1, 2, NULL),
(3, 'cashier_mai', '12345', 'NhanVien', 1, 3, NULL),
(4, 'chef_bao', '12345', 'NhanVien', 1, 4, NULL),
-- Khách hàng
(5, 'huy_pham', '12345', 'Customer', 1, NULL, 1),
(6, 'vy_le', '12345', 'Customer', 1, NULL, 2),
(7, 'long_tran', '12345', 'Customer', 1, NULL, 3),
(8, 'linh_nguyen', '12345', 'Customer', 1, NULL, 4),
(9, 'tuan_huynh', '12345', 'Customer', 1, NULL, 5),
(10, 'anh_vu', '12345', 'Customer', 1, NULL, 6),
(11, 'khang_dang', '12345', 'Customer', 1, NULL, 7),
(12, 'yen_do', '12345', 'Customer', 1, NULL, 8),
(13, 'bach_trinh', '12345', 'Customer', 1, NULL, 9),
(14, 'thao_bui', '12345', 'Customer', 1, NULL, 10),
(15, 'duc_anh', '12345', 'Customer', 1, NULL, 11);

-- 8. Chèn dữ liệu bảng DanhGia (15 dòng)
INSERT INTO dbo.DanhGia (MaDanhGia, MaKhachHang, MaMonAn, DiemSo, BinhLuan, NgayDanhGia) VALUES
(1, 1, 1, 5, N'Sashimi tươi ngon tuyệt vời, thái lát dày dặn ăn cực kỳ đã miệng!', '2026-06-10 20:00:00'),
(2, 2, 4, 4, N'Lươn nướng mềm, ngon đậm đà vừa vị, cơm dẻo ngon.', '2026-06-11 20:15:00'),
(3, 3, 2, 5, N'Cá ngừ đại dương rất tươi, không bị tanh một chút nào.', '2026-06-12 13:00:00'),
(4, 4, 5, 4, N'Nước súp hầm ngon ngọt béo ngậy đậm chất Tonkotsu Nhật Bản.', '2026-06-14 18:00:00'),
(5, 5, 1, 5, N'Tuyệt hảo! Phục vụ nhanh nhẹn nhiệt tình chu đáo.', '2026-06-15 21:00:00'),
(6, 6, 11, 5, N'Sake vảy vàng uống cực sang, thơm ngon thích hợp tiếp khách.', '2026-06-16 12:30:00'),
(7, 7, 3, 4, N'Sự kết hợp hoàn hảo giữa lươn và trứng muối, lạ miệng nhưng ngon.', '2026-06-19 20:30:00'),
(8, 8, 12, 5, N'Trà xanh Matcha thanh mát, giữ trọn hương vị trà Uji tự nhiên.', '2026-06-20 19:30:00'),
(9, 9, 10, 4, N'Salad ăn kèm chống ngấy rất tốt, rong nho tươi giòn rôm rốp.', '2026-06-21 21:30:00'),
(10, 10, 14, 5, N'Nước ép quýt Yuzu chua ngọt thanh dịu giải nhiệt mùa hè cực đã.', '2026-06-23 13:30:00'),
(11, 11, 6, 3, N'Mì hơi cay quá so với khẩu vị của mình, hải sản tươi ngon.', '2026-06-24 14:00:00'),
(12, 12, 8, 4, N'Tempura giòn rụm không bị ngấy mỡ. Rất hài lòng.', '2026-06-26 19:15:00'),
(13, 13, 13, 5, N'Rượu mơ thơm ngọt mát lạnh uống cực kỳ hợp với đồ nướng.', '2026-06-27 20:00:00'),
(14, 14, 15, 4, N'Trà Oolong thơm mát nhẹ dịu, phục vụ nhanh.', '2026-06-28 18:00:00'),
(15, 15, 7, 5, N'Bánh bạch tuộc ngoài giòn trong mềm, nhiều nhân bạch tuộc.', '2026-06-29 12:00:00');
GO
