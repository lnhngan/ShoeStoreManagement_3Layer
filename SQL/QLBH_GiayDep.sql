USE QLBH;
GO
CREATE TABLE SanPham (
    MaSP NVARCHAR(5) PRIMARY KEY,
    TenSP NVARCHAR(100) NOT NULL,
    ThuongHieu NVARCHAR(50) NOT NULL,
    Gia FLOAT CHECK (Gia >= 0),
    TonKho INT CHECK (TonKho >= 0)
);

CREATE TABLE NhanVien (
    MaNV NVARCHAR(5) PRIMARY KEY,
    HoTenNV NVARCHAR(100) NOT NULL,
    NgaySinh DATE CHECK (NgaySinh <= GETDATE()),
    SDT VARCHAR(15) UNIQUE,
    QueQuan NVARCHAR(100)
);

ALTER TABLE NhanVien
ADD GioiTinh NVARCHAR(10);

CREATE TABLE HoaDon (
    MaSP NVARCHAR(5) ,
    TenSP NVARCHAR(100) NOT NULL,
    ThuongHieu NVARCHAR(50) NOT NULL,
	SoLuong INT CHECK (SoLuong >= 0),
    NgayXuat DATE CHECK (NgayXuat <= GETDATE()),
	TongTien FLOAT CHECK (TongTien >= 0)
    
);

CREATE TABLE nguoidung(
	ten nvarchar(30) not null primary key,
	matkhau varchar(50),
	quyen tinyint
)


-- Dữ liệu bảng nguoidung
INSERT INTO nguoidung VALUES(N'quantri','e99a18c428cb38d5f260853678922e03',1);	/* Mật khẩu abc123 */
INSERT INTO nguoidung VALUES(N'nhanvien','a906449d5769fa7361d7ecc6aa3f6d28',2);	/* Mật khẩu 123abc */

INSERT INTO SanPham (MaSP, TenSP, ThuongHieu, Gia, TonKho) VALUES
('NK001', N'Giày thể thao nam', N'Nike', 1500000, 20),
('AD002', N'Giày chạy bộ nữ', N'Adidas', 1800000, 25),
('VN003', N'Dép tổ ong', N'Nội địa', 25000, 100),
('GT004', N'Giày tây nam', N'Bitis', 750000, 15),
('CG005', N'Sandal nữ cao gót', N'Vascara', 920000, 10),
('GL006', N'Giày lười nam', N'Pedro', 1450000, 12),
('DK007', N'Dép kẹp nữ', N'Converse', 350000, 30),
('SK008', N'Sneaker trắng unisex', N'MLB', 1600000, 18),
('BN009', N'Giày boot nữ', N'Zara', 2100000, 8),
('DB010', N'Giày đá bóng', N'Mizuno', 1350000, 20);

INSERT INTO NhanVien (MaNV, HoTenNV, NgaySinh, SDT, QueQuan) VALUES
('NV001', N'Lê Nguyễn Hữu Ngân', '2004-11-5', '0901234567', N'An Giang'),
('NV002', N'Hoàng Văn Ba', '2000-3-12', '0912345678', N'Hải Phòng'),
('NV003', N'Lạc Hồng Thịnh', '2001-12-4', '0923456789', N'Đà Nẵng'),
('NV004', N'Huỳnh Chiến Quốc', '2005-4-30', '0934567890', N'TP.HCM')


UPDATE NhanVien
SET GioiTinh = N'Nam'
WHERE MaNV = N'NV001';

UPDATE NhanVien
SET GioiTinh = N'Nam'
WHERE MaNV = N'NV004';


UPDATE NhanVien
SET GioiTinh = N'Nam'
WHERE MaNV = N'NV002';

UPDATE NhanVien
SET GioiTinh = N'Nam'
WHERE MaNV = N'NV003';

select * from NhanVien
select * from sanpham
select * from HoaDon
select * from nguoidung













