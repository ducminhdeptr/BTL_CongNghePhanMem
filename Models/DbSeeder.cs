using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using QuanAnNhatBan.Models;

namespace QuanAnNhatBan.Models
{
    public static class DbSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            // Kiểm tra xem database đã được khởi tạo chưa
            context.Database.EnsureCreated();

            // Kiểm tra xem có bị lỗi font tiếng Việt không, chưa cập nhật ảnh hoặc chưa đủ 25 món ăn
            bool needsReSeed = false;
            var testMon = context.MonAns.FirstOrDefault(m => m.MaMonAn == 1);
            var testDrink = context.MonAns.FirstOrDefault(m => m.MaMonAn == 11);
            int currentDishCount = context.MonAns.Count();

            if (testMon == null || testMon.TenMon.Contains("Ã") || testMon.TenMon.Contains("Æ") || 
                testMon.HinhAnh == null || !testMon.HinhAnh.StartsWith("http") ||
                testDrink == null || string.IsNullOrEmpty(testDrink.HinhAnh) || !testDrink.HinhAnh.StartsWith("http") ||
                currentDishCount < 25)
            {
                needsReSeed = true;
            }

            if (!needsReSeed)
            {
                return; // Đã có dữ liệu chuẩn tiếng Việt và đầy đủ hình ảnh độc nhất, không cần nạp lại
            }

            // Xóa dữ liệu cũ theo thứ tự ràng buộc khóa ngoại
            using (var transaction = context.Database.BeginTransaction())
            {
                try
                {
                    context.DanhGias.RemoveRange(context.DanhGias);
                    context.TaiKhoans.RemoveRange(context.TaiKhoans);
                    context.ChiTietDonHangs.RemoveRange(context.ChiTietDonHangs);
                    context.DonHangs.RemoveRange(context.DonHangs);
                    context.KhuyenMais.RemoveRange(context.KhuyenMais);
                    context.MonAns.RemoveRange(context.MonAns);
                    context.KhachHangs.RemoveRange(context.KhachHangs);
                    context.NhanViens.RemoveRange(context.NhanViens);
                    context.SaveChanges();

                    // 1. Nạp NhanVien (15 dòng)
                    var nhanViens = new List<NhanVien>
                    {
                        new NhanVien { MaNhanVien = 1, HoTen = "Nguyễn Hoài An", ViTri = "Admin" },
                        new NhanVien { MaNhanVien = 2, HoTen = "Trần Minh Tâm", ViTri = "Manager" },
                        new NhanVien { MaNhanVien = 3, HoTen = "Lê Thị Mai", ViTri = "Thu ngân" },
                        new NhanVien { MaNhanVien = 4, HoTen = "Phạm Quốc Bảo", ViTri = "Đầu bếp chính" },
                        new NhanVien { MaNhanVien = 5, HoTen = "Vũ Hoàng Nam", ViTri = "Phục vụ" },
                        new NhanVien { MaNhanVien = 6, HoTen = "Đỗ Thùy Chi", ViTri = "Phục vụ" },
                        new NhanVien { MaNhanVien = 7, HoTen = "Ngô Văn Đạt", ViTri = "Đầu bếp phụ" },
                        new NhanVien { MaNhanVien = 8, HoTen = "Lý Khánh Vân", ViTri = "Phục vụ" },
                        new NhanVien { MaNhanVien = 9, HoTen = "Hoàng Anh Tuấn", ViTri = "Bảo vệ" },
                        new NhanVien { MaNhanVien = 10, HoTen = "Bùi Tiến Dũng", ViTri = "Đầu bếp phụ" },
                        new NhanVien { MaNhanVien = 11, HoTen = "Phan Thanh Hằng", ViTri = "Thu ngân" },
                        new NhanVien { MaNhanVien = 12, HoTen = "Tạ Minh Quân", ViTri = "Phục vụ" },
                        new NhanVien { MaNhanVien = 13, HoTen = "Trương Mỹ Linh", ViTri = "Phục vụ" },
                        new NhanVien { MaNhanVien = 14, HoTen = "Võ Duy Mạnh", ViTri = "Pha chế" },
                        new NhanVien { MaNhanVien = 15, HoTen = "Nguyễn Bích Ngọc", ViTri = "Lao công" }
                    };
                    context.NhanViens.AddRange(nhanViens);

                    // 2. Nạp KhachHang (15 dòng)
                    var khachHangs = new List<KhachHang>
                    {
                        new KhachHang { MaKhachHang = 1, HoTen = "Phạm Minh Huy", SoDienThoai = "0901234567" },
                        new KhachHang { MaKhachHang = 2, HoTen = "Lê Thảo Vy", SoDienThoai = "0912345678" },
                        new KhachHang { MaKhachHang = 3, HoTen = "Trần Hoàng Long", SoDienThoai = "0923456789" },
                        new KhachHang { MaKhachHang = 4, HoTen = "Nguyễn Khánh Linh", SoDienThoai = "0934567890" },
                        new KhachHang { MaKhachHang = 5, HoTen = "Huỳnh Anh Tuấn", SoDienThoai = "0945678901" },
                        new KhachHang { MaKhachHang = 6, HoTen = "Vũ Ngọc Anh", SoDienThoai = "0956789012" },
                        new KhachHang { MaKhachHang = 7, HoTen = "Đặng Minh Khang", SoDienThoai = "0967890123" },
                        new KhachHang { MaKhachHang = 8, HoTen = "Đỗ Hải Yến", SoDienThoai = "0978901234" },
                        new KhachHang { MaKhachHang = 9, HoTen = "Trịnh Xuân Bách", SoDienThoai = "0989012345" },
                        new KhachHang { MaKhachHang = 10, HoTen = "Bùi Phương Thảo", SoDienThoai = "0990123456" },
                        new KhachHang { MaKhachHang = 11, HoTen = "Nguyễn Đức Anh", SoDienThoai = "0812345678" },
                        new KhachHang { MaKhachHang = 12, HoTen = "Phan Quỳnh Chi", SoDienThoai = "0823456789" },
                        new KhachHang { MaKhachHang = 13, HoTen = "Lâm Gia Bảo", SoDienThoai = "0834567890" },
                        new KhachHang { MaKhachHang = 14, HoTen = "Cao Mỹ Hạnh", SoDienThoai = "0845678901" },
                        new KhachHang { MaKhachHang = 15, HoTen = "Dương Chí Thành", SoDienThoai = "0856789012" }
                    };
                    context.KhachHangs.AddRange(khachHangs);

                    // 3. Nạp MonAn (15 dòng bao gồm 15 ảnh độc nhất chất lượng cao cho từng món)
                    var monAns = new List<MonAn>
                    {
                        new MonAn { MaMonAn = 1, TenMon = "Sashimi Cá Hồi Thượng Hạng", PhanLoai = "Sashimi", Gia = 250000, HinhAnh = "https://images.unsplash.com/photo-1534482421-64566f976cfa?auto=format&fit=crop&w=300&q=80", MoTa = "Những lát cá hồi tươi sống cắt lát mỏng tinh tế, ngọt béo tự nhiên ăn kèm mù tạt và tía tô." },
                        new MonAn { MaMonAn = 2, TenMon = "Sashimi Cá Ngừ Đại Dương", PhanLoai = "Sashimi", Gia = 280000, HinhAnh = "https://images.unsplash.com/photo-1534604973900-c43ab4c2e0ab?auto=format&fit=crop&w=300&q=80", MoTa = "Sashimi cá ngừ vây xanh tươi rói, thớ thịt đỏ hồng săn chắc ngọt đậm đà." },
                        new MonAn { MaMonAn = 3, TenMon = "Sushi Cuộn Trứng Muối & Lươn Nhật", PhanLoai = "Sushi", Gia = 190000, HinhAnh = "https://images.unsplash.com/photo-1579871494447-9811cf80d66c?auto=format&fit=crop&w=300&q=80", MoTa = "Sushi cuộn lươn nướng sốt Kabayaki đặc trưng kết hợp sốt trứng muối béo ngậy." },
                        new MonAn { MaMonAn = 4, TenMon = "Nigiri Lươn Nhật (Unagi)", PhanLoai = "Sushi", Gia = 120000, HinhAnh = "https://images.unsplash.com/photo-1617196034796-73dfa7b1fd56?auto=format&fit=crop&w=300&q=80", MoTa = "Cơm nắm dẻo thơm kết hợp lươn nướng đậm đà, rắc thêm vừng rang thơm phức." },
                        new MonAn { MaMonAn = 5, TenMon = "Mì Ramen Xương Heo Tonkotsu", PhanLoai = "Ramen", Gia = 150000, HinhAnh = "https://images.unsplash.com/photo-1569718212165-3a8278d5f624?auto=format&fit=crop&w=300&q=80", MoTa = "Sợi mì Ramen tươi dai ngon hòa quyện nước súp xương hầm béo ngậy đậm đà suốt 12 tiếng." },
                        new MonAn { MaMonAn = 6, TenMon = "Mì Ramen Hải Sản Cay", PhanLoai = "Ramen", Gia = 170000, HinhAnh = "https://images.unsplash.com/photo-1557872943-16a5ac26437e?auto=format&fit=crop&w=300&q=80", MoTa = "Mì ramen sốt cay đậm đà với tôm sú, mực tươi, nghêu và rau củ quả Nhật Bản." },
                        new MonAn { MaMonAn = 7, TenMon = "Bánh Bạch Tuộc Takoyaki", PhanLoai = "Khai vị", Gia = 80000, HinhAnh = "https://images.unsplash.com/photo-1596450514735-111a2fe02935?auto=format&fit=crop&w=300&q=80", MoTa = "Bánh tròn nhân bạch tuộc truyền thống, rắc cá bào Katsuobushi và sốt béo ngậy." },
                        new MonAn { MaMonAn = 8, TenMon = "Tempura Tôm Sú & Rau Củ", PhanLoai = "Tempura", Gia = 140000, HinhAnh = "https://images.unsplash.com/photo-1581546129824-77f6b2156828?auto=format&fit=crop&w=300&q=80", MoTa = "Tôm sú và rau củ chiên xù giòn tan rụm trong miệng ăn kèm nước sốt tempura nhạt." },
                        new MonAn { MaMonAn = 9, TenMon = "Súp Miso Rong Biển Đậu Hũ", PhanLoai = "Khai vị", Gia = 40000, HinhAnh = "https://images.unsplash.com/photo-1547592180-85f173990554?auto=format&fit=crop&w=300&q=80", MoTa = "Súp miso truyền thống thanh đạm nấu cùng đậu hũ non và rong biển Wakame." },
                        new MonAn { MaMonAn = 10, TenMon = "Salad Rong Nho Trứng Cua", PhanLoai = "Khai vị", Gia = 95000, HinhAnh = "https://images.unsplash.com/photo-1546069901-ba9599a7e63c?auto=format&fit=crop&w=300&q=80", MoTa = "Rong nho biển tươi giòn kết hợp nước sốt mè rang béo ngậy cùng trứng cua giòn tan." },
                        // Phần nước / Đồ uống (5 món)
                        new MonAn { MaMonAn = 11, TenMon = "Rượu Sake vảy vàng Premium", PhanLoai = "Đồ uống", Gia = 450000, HinhAnh = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS7Qw3i4j0lt8mLkn6wtZp3QB1DzHaUHRQac2oiLFLWVw&s=10", MoTa = "Rượu Sake truyền thống cao cấp chứa các lá vàng mỏng sang trọng, thích hợp cho tiệc lớn." },
                        new MonAn { MaMonAn = 12, TenMon = "Trà Xanh Matcha Nhật Bản", PhanLoai = "Đồ uống", Gia = 45000, HinhAnh = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRx_jPAdHGYDGVr2nJoZWZESsjt6Qb5rOfgOGL_oidsww&s=10", MoTa = "Bột matcha Uji nguyên chất pha chế với sữa tươi béo nhẹ hoặc uống nóng thanh mát cơ thể." },
                        new MonAn { MaMonAn = 13, TenMon = "Rượu Mơ Umeshu Truyền Thống", PhanLoai = "Đồ uống", Gia = 120000, HinhAnh = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcTmbzSzamaKUP4jekX6H_c42HlWvArk4LBy8sYVJoTWRA&s=10", MoTa = "Rượu mơ Nhật Bản chua ngọt dịu, nồng độ cồn nhẹ nhàng tinh tế dễ uống." },
                        new MonAn { MaMonAn = 14, TenMon = "Nước Ép Trái Cây Yuzu", PhanLoai = "Đồ uống", Gia = 55000, HinhAnh = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSmM5GhJHeiDQmHNmN5dtP4LiacaFWgIUGMslsA_gtU5w&s=10", MoTa = "Nước ép từ quả quýt Yuzu Nhật Bản thanh mát, thơm nồng nàn sảng khoái." },
                        new MonAn { MaMonAn = 15, TenMon = "Trà Oolong Thượng Hạng", PhanLoai = "Đồ uống", Gia = 35000, HinhAnh = "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcRyh1GFoFC1AgZOAHd6TQEeQ5bvXxHGO7gGfNoLWIw55A&s", MoTa = "Trà oolong ướp lạnh mát lành giúp trung hòa vị béo sau các món ăn chính." },
                        // 10 Món mới bổ sung độc nhất (mã 16 đến 25)
                        new MonAn { MaMonAn = 16, TenMon = "Sushi Cá Ngừ Nigiri", PhanLoai = "Sushi", Gia = 130000, HinhAnh = "https://images.unsplash.com/photo-1607330289024-1535c6b4e1c1?auto=format&fit=crop&w=300&q=80", MoTa = "Nắm cơm giấm dẻo kết hợp lát cá ngừ đỏ thắm thượng hạng tươi ngon." },
                        new MonAn { MaMonAn = 17, TenMon = "Mì Udon Thịt Bò Úc", PhanLoai = "Udon", Gia = 160000, HinhAnh = "https://images.unsplash.com/photo-1585032226651-759b368d7246?auto=format&fit=crop&w=300&q=80", MoTa = "Sợi mì Udon to mềm dẻo dai ăn cùng thịt bò Úc nhập khẩu và nước dùng thanh ngọt." },
                        new MonAn { MaMonAn = 18, TenMon = "Bánh Xèo Okonomiyaki kiểu Osaka", PhanLoai = "Khai vị", Gia = 95000, HinhAnh = "https://images.unsplash.com/photo-1632750435322-a9b0c2e6462e?auto=format&fit=crop&w=300&q=80", MoTa = "Bánh xèo truyền thống Nhật Bản ngập nhân hải sản, bắp cải, rưới sốt okonomi đặc trưng." },
                        new MonAn { MaMonAn = 19, TenMon = "Cơm Lươn Nướng Unadon", PhanLoai = "Cơm", Gia = 220000, HinhAnh = "https://images.unsplash.com/photo-1574484284002-952d92456975?auto=format&fit=crop&w=300&q=80", MoTa = "Bát cơm dẻo nóng hổi phủ lươn nướng sốt ngọt béo ngậy tẩm ướp chuẩn vị Nhật." },
                        new MonAn { MaMonAn = 20, TenMon = "Sashimi Sò Điệp Nhật (Hotate)", PhanLoai = "Sashimi", Gia = 320000, HinhAnh = "https://images.unsplash.com/photo-1625938146369-adc83368bda7?auto=format&fit=crop&w=300&q=80", MoTa = "Sò điệp trắng ngần tươi rói nhập từ Hokkaido, thịt ngọt thanh và mềm như bơ." },
                        new MonAn { MaMonAn = 21, TenMon = "Thịt Xiên Nướng Yakitori", PhanLoai = "Khai vị", Gia = 75000, HinhAnh = "https://images.unsplash.com/photo-1529193591184-b1d58069ecdd?auto=format&fit=crop&w=300&q=80", MoTa = "Thịt gà xiên tre nướng lò than hoa thơm phức, phết sốt Tare đặc sản ngọt mặn." },
                        new MonAn { MaMonAn = 22, TenMon = "Sủi Cảo Chiên Gyoza", PhanLoai = "Khai vị", Gia = 85000, HinhAnh = "https://images.unsplash.com/photo-1541696432-82c6da8ce7bf?auto=format&fit=crop&w=300&q=80", MoTa = "Sủi cảo nhân thịt heo băm và rau hẹ, áp chảo giòn một mặt chuẩn ẩm thực đường phố Tokyo." },
                        new MonAn { MaMonAn = 23, TenMon = "Cá Saba Nướng Muối", PhanLoai = "Món chính", Gia = 110000, HinhAnh = "https://images.unsplash.com/photo-1519708227418-c8fd9a32b7a2?auto=format&fit=crop&w=300&q=80", MoTa = "Cá saba tươi nướng muối giòn da, thịt béo thơm tự nhiên vắt thêm chanh tươi." },
                        new MonAn { MaMonAn = 24, TenMon = "Trứng Hấp Chawanmushi", PhanLoai = "Khai vị", Gia = 50000, HinhAnh = "https://images.unsplash.com/photo-1604328698692-f76ea9498e76?auto=format&fit=crop&w=300&q=80", MoTa = "Món trứng hấp mịn màng như thạch chứa tôm, thịt gà, nấm hương Nhật Bản thanh tao." },
                        new MonAn { MaMonAn = 25, TenMon = "Bánh Mochi Giọt Nước", PhanLoai = "Tráng miệng", Gia = 60000, HinhAnh = "https://images.unsplash.com/photo-1582719508461-905c673771fd?auto=format&fit=crop&w=300&q=80", MoTa = "Bánh tráng miệng trong suốt thanh mát ăn kèm bột đậu nành Kinako và sốt đường đen Kuromitsu." }
                    };
                    context.MonAns.AddRange(monAns);

                    // 4. Nạp KhuyenMai (15 dòng)
                    var khuyenMais = new List<KhuyenMai>
                    {
                        new KhuyenMai { MaKhuyenMai = 1, TenChuongTrinh = "Khuyến mãi Khai trương giảm 10%", MaGiamGia = "HELLO10", PhanTramGiam = 10.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 2, TenChuongTrinh = "Mừng ngày Quốc khánh", MaGiamGia = "QUOCKHANH", PhanTramGiam = 15.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 9, 1), NgayKetThuc = new DateTime(2026, 9, 5), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 3, TenChuongTrinh = "Voucher tri ân Khách hàng VIP", MaGiamGia = "VIPKWM", PhanTramGiam = 0.00m, SoTienGiam = 100000, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 4, TenChuongTrinh = "Giảm giá ẩm thực mùa hè", MaGiamGia = "SUMMER26", PhanTramGiam = 12.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 6, 1), NgayKetThuc = new DateTime(2026, 8, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 5, TenChuongTrinh = "Đón Trung Thu Vui Vẻ", MaGiamGia = "TRUNGTHU", PhanTramGiam = 10.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 9, 10), NgayKetThuc = new DateTime(2026, 9, 20), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 6, TenChuongTrinh = "Khuyến mãi Noel Ấm Áp", MaGiamGia = "NOEL2026", PhanTramGiam = 20.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 12, 20), NgayKetThuc = new DateTime(2026, 12, 26), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 7, TenChuongTrinh = "Mã giảm giá đặc quyền cuối tuần", MaGiamGia = "WEEKEND", PhanTramGiam = 5.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 8, TenChuongTrinh = "Kỷ niệm ngày thành lập Kiwami", MaGiamGia = "KIWAMI5Y", PhanTramGiam = 25.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 10, 10), NgayKetThuc = new DateTime(2026, 10, 15), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 9, TenChuongTrinh = "Giờ vàng giảm giá sâu", MaGiamGia = "HAPPYHOUR", PhanTramGiam = 15.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 10, TenChuongTrinh = "Giảm tiền trực tiếp hóa đơn lớn", MaGiamGia = "BIGBILL", PhanTramGiam = 0.00m, SoTienGiam = 200000, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 11, TenChuongTrinh = "Khuyến mại Chào mùa thu", MaGiamGia = "AUTUMN26", PhanTramGiam = 8.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 9, 1), NgayKetThuc = new DateTime(2026, 11, 30), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 12, TenChuongTrinh = "Voucher sinh nhật khách hàng", MaGiamGia = "BIRTHDAY", PhanTramGiam = 15.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 13, TenChuongTrinh = "Đăng ký tài khoản mới nhận ngay", MaGiamGia = "NEWMEMBER", PhanTramGiam = 0.00m, SoTienGiam = 50000, NgayBatDau = new DateTime(2026, 1, 1), NgayKetThuc = new DateTime(2026, 12, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 14, TenChuongTrinh = "Giảm giá trải nghiệm Sushi mới", MaGiamGia = "SUSHINEW", PhanTramGiam = 10.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 6, 1), NgayKetThuc = new DateTime(2026, 7, 31), TrangThai = true },
                        new KhuyenMai { MaKhuyenMai = 15, TenChuongTrinh = "Chào Xuân Mới 2027", MaGiamGia = "HAPPY2027", PhanTramGiam = 20.00m, SoTienGiam = 0, NgayBatDau = new DateTime(2026, 12, 30), NgayKetThuc = new DateTime(2027, 1, 5), TrangThai = true }
                    };
                    context.KhuyenMais.AddRange(khuyenMais);

                    // 5. Nạp DonHang (15 dòng)
                    var donHangs = new List<DonHang>
                    {
                        new DonHang { MaDonHang = 1, MaKhachHang = 1, MaNhanVien = 3, MaKhuyenMai = 1, NgayDat = new DateTime(2026, 6, 1, 18, 30, 0), TongTien = 495000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 2, MaKhachHang = 2, MaNhanVien = 3, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 2, 19, 15, 0), TongTien = 120000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 3, MaKhachHang = 3, MaNhanVien = 11, MaKhuyenMai = 3, NgayDat = new DateTime(2026, 6, 3, 12, 0, 0), TongTien = 300000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 4, MaKhachHang = 4, MaNhanVien = 11, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 10, 17, 0, 0), TongTien = 150000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 5, MaKhachHang = 5, MaNhanVien = 3, MaKhuyenMai = 7, NgayDat = new DateTime(2026, 6, 12, 20, 0, 0), TongTien = 237500, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 6, MaKhachHang = 6, MaNhanVien = 3, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 15, 11, 30, 0), TongTien = 450000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 7, MaKhachHang = 7, MaNhanVien = 11, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 18, 19, 0, 0), TongTien = 370000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 8, MaKhachHang = 8, MaNhanVien = 11, MaKhuyenMai = 4, NgayDat = new DateTime(2026, 6, 20, 18, 0, 0), TongTien = 440000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 9, MaKhachHang = 9, MaNhanVien = 3, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 21, 21, 0, 0), TongTien = 95000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 10, MaKhachHang = 10, MaNhanVien = 3, MaKhuyenMai = 10, NgayDat = new DateTime(2026, 6, 22, 12, 30, 0), TongTien = 600000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 11, MaKhachHang = 11, MaNhanVien = 11, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 24, 13, 0, 0), TongTien = 150000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 12, MaKhachHang = 12, MaNhanVien = 11, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 25, 18, 45, 0), TongTien = 250000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 13, MaKhachHang = 13, MaNhanVien = 3, MaKhuyenMai = 13, NgayDat = new DateTime(2026, 6, 26, 19, 30, 0), TongTien = 190000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 14, MaKhachHang = 14, MaNhanVien = 3, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 28, 17, 15, 0), TongTien = 280000, TrangThai = "Completed" },
                        new DonHang { MaDonHang = 15, MaKhachHang = 15, MaNhanVien = 11, MaKhuyenMai = null, NgayDat = new DateTime(2026, 6, 29, 11, 0, 0), TongTien = 80000, TrangThai = "Pending" }
                    };
                    context.DonHangs.AddRange(donHangs);

                    // 6. Nạp ChiTietDonHang (15 dòng)
                    var chiTietDonHangs = new List<ChiTietDonHang>
                    {
                        new ChiTietDonHang { MaChiTiet = 1, MaDonHang = 1, MaMonAn = 1, SoLuong = 2, DonGia = 250000 },
                        new ChiTietDonHang { MaChiTiet = 2, MaDonHang = 1, MaMonAn = 12, SoLuong = 1, DonGia = 45000 },
                        new ChiTietDonHang { MaChiTiet = 3, MaDonHang = 2, MaMonAn = 4, SoLuong = 1, DonGia = 120000 },
                        new ChiTietDonHang { MaChiTiet = 4, MaDonHang = 3, MaMonAn = 2, SoLuong = 1, DonGia = 280000 },
                        new ChiTietDonHang { MaChiTiet = 5, MaDonHang = 3, MaMonAn = 13, SoLuong = 1, DonGia = 120000 },
                        new ChiTietDonHang { MaChiTiet = 6, MaDonHang = 4, MaMonAn = 5, SoLuong = 1, DonGia = 150000 },
                        new ChiTietDonHang { MaChiTiet = 7, MaDonHang = 5, MaMonAn = 1, SoLuong = 1, DonGia = 250000 },
                        new ChiTietDonHang { MaChiTiet = 8, MaDonHang = 6, MaMonAn = 11, SoLuong = 1, DonGia = 450000 },
                        new ChiTietDonHang { MaChiTiet = 9, MaDonHang = 7, MaMonAn = 3, SoLuong = 1, DonGia = 190000 },
                        new ChiTietDonHang { MaChiTiet = 10, MaDonHang = 7, MaMonAn = 6, SoLuong = 1, DonGia = 170000 },
                        new ChiTietDonHang { MaChiTiet = 11, MaDonHang = 7, MaMonAn = 15, SoLuong = 2, DonGia = 35000 },
                        new ChiTietDonHang { MaChiTiet = 12, MaDonHang = 8, MaMonAn = 1, SoLuong = 2, DonGia = 250000 },
                        new ChiTietDonHang { MaChiTiet = 13, MaDonHang = 9, MaMonAn = 10, SoLuong = 1, DonGia = 95000 },
                        new ChiTietDonHang { MaChiTiet = 14, MaDonHang = 10, MaMonAn = 1, SoLuong = 3, DonGia = 250000 },
                        new ChiTietDonHang { MaChiTiet = 15, MaDonHang = 10, MaMonAn = 14, SoLuong = 1, DonGia = 55000 }
                    };
                    context.ChiTietDonHangs.AddRange(chiTietDonHangs);

                    // 7. Nạp TaiKhoan (15 dòng)
                    var taiKhoans = new List<TaiKhoan>
                    {
                        new TaiKhoan { MaTaiKhoan = 1, TenDangNhap = "admin_an", MatKhau = "12345", VaiTro = "Admin", TrangThai = true, MaNhanVien = 1, MaKhachHang = null },
                        new TaiKhoan { MaTaiKhoan = 2, TenDangNhap = "manager_tam", MatKhau = "12345", VaiTro = "NhanVien", TrangThai = true, MaNhanVien = 2, MaKhachHang = null },
                        new TaiKhoan { MaTaiKhoan = 3, TenDangNhap = "cashier_mai", MatKhau = "12345", VaiTro = "NhanVien", TrangThai = true, MaNhanVien = 3, MaKhachHang = null },
                        new TaiKhoan { MaTaiKhoan = 4, TenDangNhap = "chef_bao", MatKhau = "12345", VaiTro = "NhanVien", TrangThai = true, MaNhanVien = 4, MaKhachHang = null },
                        new TaiKhoan { MaTaiKhoan = 5, TenDangNhap = "huy_pham", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 1 },
                        new TaiKhoan { MaTaiKhoan = 6, TenDangNhap = "vy_le", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 2 },
                        new TaiKhoan { MaTaiKhoan = 7, TenDangNhap = "long_tran", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 3 },
                        new TaiKhoan { MaTaiKhoan = 8, TenDangNhap = "linh_nguyen", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 4 },
                        new TaiKhoan { MaTaiKhoan = 9, TenDangNhap = "tuan_huynh", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 5 },
                        new TaiKhoan { MaTaiKhoan = 10, TenDangNhap = "anh_vu", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 6 },
                        new TaiKhoan { MaTaiKhoan = 11, TenDangNhap = "khang_dang", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 7 },
                        new TaiKhoan { MaTaiKhoan = 12, TenDangNhap = "yen_do", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 8 },
                        new TaiKhoan { MaTaiKhoan = 13, TenDangNhap = "bach_trinh", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 9 },
                        new TaiKhoan { MaTaiKhoan = 14, TenDangNhap = "thao_bui", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 10 },
                        new TaiKhoan { MaTaiKhoan = 15, TenDangNhap = "duc_anh", MatKhau = "12345", VaiTro = "Customer", TrangThai = true, MaNhanVien = null, MaKhachHang = 11 }
                    };
                    context.TaiKhoans.AddRange(taiKhoans);

                    // 8. Nạp DanhGia (15 dòng)
                    var danhGias = new List<DanhGia>
                    {
                        new DanhGia { MaDanhGia = 1, MaKhachHang = 1, MaMonAn = 1, DiemSo = 5, BinhLuan = "Sashimi tươi ngon tuyệt vời, thái lát dày dặn ăn cực kỳ đã miệng!", NgayDanhGia = new DateTime(2026, 6, 10, 20, 0, 0) },
                        new DanhGia { MaDanhGia = 2, MaKhachHang = 2, MaMonAn = 4, DiemSo = 4, BinhLuan = "Lươn nướng mềm, ngon đậm đà vừa vị, cơm dẻo ngon.", NgayDanhGia = new DateTime(2026, 6, 11, 20, 15, 0) },
                        new DanhGia { MaDanhGia = 3, MaKhachHang = 3, MaMonAn = 2, DiemSo = 5, BinhLuan = "Cá ngừ đại dương rất tươi, không bị tanh một chút nào.", NgayDanhGia = new DateTime(2026, 6, 12, 13, 0, 0) },
                        new DanhGia { MaDanhGia = 4, MaKhachHang = 4, MaMonAn = 5, DiemSo = 4, BinhLuan = "Nước súp hầm ngon ngọt béo ngậy đậm chất Tonkotsu Nhật Bản.", NgayDanhGia = new DateTime(2026, 6, 14, 18, 0, 0) },
                        new DanhGia { MaDanhGia = 5, MaKhachHang = 5, MaMonAn = 1, DiemSo = 5, BinhLuan = "Tuyệt hảo! Phục vụ nhanh nhẹn nhiệt tình chu đáo.", NgayDanhGia = new DateTime(2026, 6, 15, 21, 0, 0) },
                        new DanhGia { MaDanhGia = 6, MaKhachHang = 6, MaMonAn = 11, DiemSo = 5, BinhLuan = "Sake vảy vàng uống cực sang, thơm ngon thích hợp tiếp khách.", NgayDanhGia = new DateTime(2026, 6, 16, 12, 30, 0) },
                        new DanhGia { MaDanhGia = 7, MaKhachHang = 7, MaMonAn = 3, DiemSo = 4, BinhLuan = "Sự kết hợp hoàn hảo giữa lươn và trứng muối, lạ miệng nhưng ngon.", NgayDanhGia = new DateTime(2026, 6, 19, 20, 30, 0) },
                        new DanhGia { MaDanhGia = 8, MaKhachHang = 8, MaMonAn = 12, DiemSo = 5, BinhLuan = "Trà xanh Matcha thanh mát, giữ trọn hương vị trà Uji tự nhiên.", NgayDanhGia = new DateTime(2026, 6, 20, 19, 30, 0) },
                        new DanhGia { MaDanhGia = 9, MaKhachHang = 9, MaMonAn = 10, DiemSo = 4, BinhLuan = "Salad ăn kèm chống ngấy rất tốt, rong nho tươi giòn rôm rốp.", NgayDanhGia = new DateTime(2026, 6, 21, 21, 30, 0) },
                        new DanhGia { MaDanhGia = 10, MaKhachHang = 10, MaMonAn = 14, DiemSo = 5, BinhLuan = "Nước ép quýt Yuzu chua ngọt thanh dịu giải nhiệt mùa hè cực đã.", NgayDanhGia = new DateTime(2026, 6, 23, 13, 30, 0) },
                        new DanhGia { MaDanhGia = 11, MaKhachHang = 11, MaMonAn = 6, DiemSo = 3, BinhLuan = "Mì hơi cay quá so với khẩu vị của mình, hải sản tươi ngon.", NgayDanhGia = new DateTime(2026, 6, 24, 14, 0, 0) },
                        new DanhGia { MaDanhGia = 12, MaKhachHang = 12, MaMonAn = 8, DiemSo = 4, BinhLuan = "Tempura giòn rụm không bị ngấy mỡ. Rất hài lòng.", NgayDanhGia = new DateTime(2026, 6, 26, 19, 15, 0) },
                        new DanhGia { MaDanhGia = 13, MaKhachHang = 13, MaMonAn = 13, DiemSo = 5, BinhLuan = "Rượu mơ thơm ngọt mát lạnh uống cực kỳ hợp với đồ nướng.", NgayDanhGia = new DateTime(2026, 6, 27, 20, 0, 0) },
                        new DanhGia { MaDanhGia = 14, MaKhachHang = 14, MaMonAn = 15, DiemSo = 4, BinhLuan = "Trà Oolong thơm mát nhẹ dịu, phục vụ nhanh.", NgayDanhGia = new DateTime(2026, 6, 28, 18, 0, 0) },
                        new DanhGia { MaDanhGia = 15, MaKhachHang = 15, MaMonAn = 7, DiemSo = 5, BinhLuan = "Bánh bạch tuộc ngoài giòn trong mềm, nhiều nhân bạch tuộc.", NgayDanhGia = new DateTime(2026, 6, 29, 12, 0, 0) }
                    };
                    context.DanhGias.AddRange(danhGias);

                    context.SaveChanges();
                    transaction.Commit();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
