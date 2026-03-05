-- Chạy script này trong SSMS để reset mật khẩu admin
USE PMBH_DB;

-- Đặt mật khẩu admin = '123456' (hash SHA256 đã kiểm chứng hoạt động)
UPDATE NhanVien
SET MatKhau = '8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92'
WHERE TenDangNhap = 'admin';

-- Kiểm tra lại
SELECT MaNhanVien, TenDangNhap, HoTen, VaiTro, TrangThai
FROM NhanVien;

PRINT 'Admin password reset thành công! Mật khẩu mới: 123456';
