-- TẠO CƠ SỞ DỮ LIỆU
CREATE DATABASE DA_QL_PHONGKHAM_FULL
GO
USE DA_QL_PHONGKHAM_FULL
GO

-- BẢNG BỆNH NHÂN
CREATE TABLE BENHNHAN(
	MABN VARCHAR(20) NOT NULL PRIMARY KEY,
	TENBN NVARCHAR(50),
	NGAYSINH DATE,
	CCCD VARCHAR(20),
	GIOITINH NVARCHAR(10),
	DIACHI NVARCHAR(50),
	SDT VARCHAR(15),
	EMAIL VARCHAR(50),
	THEBHYT VARCHAR(15)
)
GO
INSERT INTO BENHNHAN (MABN, TENBN, NGAYSINH, CCCD, GIOITINH, DIACHI, SDT, EMAIL, THEBHYT)
VALUES
('BN001', N'Nguyễn Văn An', '1990-05-12', '012345678901', N'Nam', N'Hà Nội', '0901234567', 'vana@gmail.com', 'BHYT001'),
('BN002', N'Trần Thị Bé', '1992-08-20', '012345678902', N'Nữ', N'Hồ Chí Minh', '0902234567', 'thib@gmail.com', 'BHYT002'),
('BN003', N'Lê Văn Cường', '1985-03-15', '012345678903', N'Nam', N'Đà Nẵng', '0903234567', 'vanc@gmail.com', 'BHYT003'),
('BN004', N'Phạm Thị Dương', '1998-11-30', '012345678904', N'Nữ', N'Cần Thơ', '0904234567', 'thid@gmail.com', 'BHYT004'),
('BN005', N'Hoàng Văn Em', '1987-01-10', '012345678905', N'Nam', N'Hải Phòng', '0905234567', 'vane@gmail.com', 'BHYT005'),
('BN006', N'Võ Thị Hương', '1995-07-22', '012345678906', N'Nữ', N'Bình Dương', '0906234567', 'thif@gmail.com', 'BHYT006'),
('BN007', N'Đỗ Văn G', '1983-09-25', '012345678907', N'Nam', N'Nghệ An', '0907234567', 'vang@gmail.com', 'BHYT007'),
('BN008', N'Bùi Thị H', '2000-04-05', '012345678908', N'Nữ', N'Quảng Ninh', '0908234567', 'thih@gmail.com', 'BHYT008'),
('BN009', N'Ngô Văn I', '1991-12-18', '012345678909', N'Nam', N'Thanh Hóa', '0909234567', 'vani@gmail.com', 'BHYT009'),
('BN010', N'Phan Thị K', '1989-06-07', '012345678910', N'Nữ', N'Bình Thuận', '0910234567', 'thik@gmail.com', 'BHYT010'),
('BN011', N'Nguyễn Thị L', '1993-02-14', '012345678911', N'Nữ', N'Hà Nội', '0911123456', 'l.nguyen@example.com', 'BHYT011'),
('BN012', N'Phạm Văn M', '1979-10-03', '012345678912', N'Nam', N'Hồ Chí Minh', '0912123456', 'm.pham@example.com', 'BHYT012'),
('BN013', N'Vũ Thị N', '1988-04-22', '012345678913', N'Nữ', N'Đà Nẵng', '0913123456', 'n.vu@example.com', 'BHYT013'),
('BN014', N'Ngô Thị O', '2001-08-09', '012345678914', N'Nữ', N'Cần Thơ', '0914123456', 'o.ngo@example.com', 'BHYT014'),
('BN015', N'Hoàng Văn P', '1965-12-01', '012345678915', N'Nam', N'Hải Phòng', '0915123456', 'p.hoang@example.com', 'BHYT015'),
('BN016', N'Đặng Thị Q', '1997-06-18', '012345678916', N'Nữ', N'Bình Dương', '0916123456', 'q.dang@example.com', 'BHYT016'),
('BN017', N'Lâm Văn R', '1994-09-07', '012345678917', N'Nam', N'Nghệ An', '0917123456', 'r.lam@example.com', 'BHYT017'),
('BN018', N'Bùi Thị S', '2002-11-11', '012345678918', N'Nữ', N'Quảng Ninh', '0918123456', 's.bui@example.com', 'BHYT018'),
('BN019', N'Chu Văn T', '1982-03-03', '012345678919', N'Nam', N'Thanh Hóa', '0919123456', 't.chu@example.com', 'BHYT019'),
('BN020', N'Phan Thị U', '1990-07-27', '012345678920', N'Nữ', N'Bình Thuận', '0920123456', 'u.phan@example.com', 'BHYT020')
GO


-- BẢNG PHÒNG
CREATE TABLE PHONGKHAM(
	MAPHONG VARCHAR(20) NOT NULL PRIMARY KEY,
	TENPHONG NVARCHAR(50)
)
GO
-- DỮ LIỆU MẪU CHO BẢNG PHONGKHAM
INSERT INTO PHONGKHAM (MAPHONG, TENPHONG)
VALUES
('P001', N'Phòng khám Tai Mũi Họng'),
('P002', N'Phòng khám Tai Mũi Họng'),
('P003', N'Phòng khám Tiêu hóa'),
('P004', N'Phòng khám Tiêu hóa'),
('P005', N'Phòng Răng Hàm Mặt'),
('P006', N'Phòng Răng Hàm Mặt'),
('P007', N'Phòng khám Tim mạch'),
('P008', N'Phòng khám Tim mạch'),
('P009', N'Phòng Cơ xương khớp'),
('P010', N'Phòng Cơ xương khớp'),
('P011', N'Phòng khám Tổng quát'),
('P012', N'Phòng khám Tổng quát'),
('P013', N'Phòng Da liễu'),
('P014', N'Phòng Da liễu'),
('P015', N'Phòng Phụ Khoa'),
('P016', N'Phòng Phụ Khoa'),
('P017', N'Phòng Siêu âm'),
('P018', N'Phòng Siêu âm'),
('P019', N'Phòng X-quang'),
('P020', N'Phòng X-quang'),
('P021', N'Phòng Thần kinh'),
('P022', N'Phòng Thần kinh'),
('P023', N'Phòng Tiêm chủng'),
('P024', N'Phòng Tiêm chủng'),
('P025', N'Phòng Dinh dưỡng'),
('P026', N'Phòng Dinh dưỡng'),
('P027', N'Phòng Vật lý trị liệu'),
('P028', N'Phòng Vật lý trị liệu'),
('P029', N'Phòng Dược'),
('P030', N'Phòng Dược'),
('P031', N'Phòng Nhi'),
('P032', N'Phòng Nhi'),
('P033', N'Phòng Da liễu'),
('P034', N'Phòng Da liễu '),
('P035', N'Phòng Xét nghiệm'),
('P036', N'Phòng Xét nghiệm'),
('P037', N'Phòng Tiếp nhận'),
('P038', N'Phòng Tiếp nhận'),
('P039', N'Phòng Dịch vụ khách hàng'),
('P040', N'Phòng Dịch vụ khách hàng'),
('P041', N'Phòng Thu ngân'),
('P042', N'Phòng Thu ngân');
GO



CREATE TABLE DONVI (
	MADONVI VARCHAR(20) PRIMARY KEY,
	TENDONVI NVARCHAR(50)
);
INSERT INTO DONVI (MADONVI, TENDONVI)
VALUES
('DVI001', N'Khoa Tai Mũi Họng'),
('DVI002', N'Khoa Tiêu hóa- Gan mật'),
('DVI003', N'Khoa Răng Hàm Mặt'),
('DVI004', N'Khoa Tim mạch'),
('DVI005', N'Khoa Cơ xương khớp'),
('DVI006', N'Khoa Tổng quát - Nội tiết'),
('DVI007', N'Khoa Da liễu'),
('DVI008', N'Khoa Phụ Khoa'),
('DVI009', N'Khoa Phẫu Thuật'),
('DVI010', N'Khoa Chuẩn đoán hình ảnh'),
('DVI011', N'Khoa Thần kinh'),
('DVI012', N'Khoa Tiêm chủng'),
('DVI013', N'Khoa Dinh dưỡng'),
('DVI014', N'Khoa Vật lý trị liệu'),
('DVI015', N'Khoa Nhi'),
('DVI016', N'Khoa Da liễu'),
('DVI017', N'Khoa Xét nghiệm'),
--Nhân viên
('DVI018', N'Khoa Dược'),
('DVI019', N'Bộ phận Tiếp nhận – Hành chính'),
('DVI020', N'Bộ phận Dịch vụ khách hàng'),
('DVI021', N'Phòng Thu ngân');
GO
ALTER TABLE DONVI ADD ICONPATH NVARCHAR(255) NULL;
UPDATE DONVI
SET ICONPATH = N'taimuihong.png'
WHERE MADONVI = 'DVI001';


CREATE TABLE DONVI_PHONG (
	MADONVI VARCHAR(20) NOT NULL,
	MAPHONG VARCHAR(20) NOT NULL,
	MOTA VARCHAR(255),
	PRIMARY KEY (MADONVI, MAPHONG),
	FOREIGN KEY (MADONVI) REFERENCES DONVI(MADONVI),
	FOREIGN KEY (MAPHONG) REFERENCES PHONGKHAM(MAPHONG)
);

INSERT INTO DONVI_PHONG (MADONVI, MAPHONG)
VALUES
('DVI001','P001'),('DVI001','P002'),
('DVI002','P003'),('DVI002','P004'),
('DVI003','P005'),('DVI003','P006'),
('DVI004','P007'),('DVI004','P008'),
('DVI005','P009'),('DVI005','P010'),
('DVI006','P011'),('DVI006','P012'),
('DVI007','P013'),('DVI007','P014'),
('DVI008','P015'),('DVI008','P016'),
('DVI009','P017'),('DVI009','P018'),
('DVI010','P019'),('DVI010','P020'),
('DVI011','P021'),('DVI011','P022'),
('DVI012','P023'),('DVI012','P024'),
('DVI013','P025'),('DVI013','P026'),
('DVI014','P027'),('DVI014','P028'),
('DVI015','P031'),('DVI015','P032'),
('DVI016','P033'),('DVI016','P034'),
('DVI017','P035'),('DVI017','P036'),

('DVI018','P029'),('DVI018','P030'),
('DVI019','P037'),('DVI019','P038'),
('DVI020','P039'),('DVI020','P040'),
('DVI021','P041'),('DVI021','P042');
GO




CREATE TABLE QUYEN (
    MAQUYEN VARCHAR(20) PRIMARY KEY,
    MOTAQUYEN NVARCHAR(50) UNIQUE
);
GO
INSERT INTO QUYEN (MAQUYEN, MOTAQUYEN)
VALUES 
('Q001', N'Admin'),
('Q002', N'Giám đốc'),
('Q003', N'Trưởng khoa'),
('Q004', N'Bác sĩ'),
('Q005', N'Nhân viên quản lý'),
('Q006', N'Nhân viên')
GO

-- BẢNG BÁC SĨ
CREATE TABLE BACSI(
	MABS VARCHAR(20) NOT NULL PRIMARY KEY,
	MADONVI VARCHAR(20),
    TENBS NVARCHAR(50) UNIQUE,
    GIOITINH NVARCHAR(50) CHECK (GIOITINH IN (N'Nam', N'Nữ')),
    NGAYSINH DATE CHECK (NGAYSINH < GETDATE()),
    SDT VARCHAR(11),
	MOTA VARCHAR(255),
	HINHANH VARCHAR(50),
	CONSTRAINT CK_BACSI_DIENTHOAI CHECK (
		SDT LIKE '[0-9]%' AND
		LEN(SDT) IN (10, 11)
	),

	MAQUYEN VARCHAR(20),
    EMAIL VARCHAR(50),
    CONSTRAINT CK_BACSI_EMAIL CHECK (
        EMAIL IS NOT NULL OR
        EMAIL LIKE '[A-Za-z0-9._%+-]%@[A-Za-z0-9.-]%.%' AND
        CHARINDEX(' ', EMAIL) = 0 AND
        CHARINDEX('..', EMAIL) = 0 AND
        LEFT(EMAIL, 1) <> '.' AND
        RIGHT(EMAIL, 1) <> '.'
    ),
	FOREIGN KEY (MAQUYEN) REFERENCES  QUYEN(MAQUYEN),
	MATRUONGKHOA VARCHAR(20) FOREIGN KEY (MATRUONGKHOA) REFERENCES BACSI(MABS),
	FOREIGN KEY (MADONVI) REFERENCES  DONVI(MADONVI)
)
GO
-- BẢNG BÁC SĨ TRƯỞNG KHOA
INSERT INTO BACSI (MABS, MADONVI, TENBS, GIOITINH, NGAYSINH, SDT, MAQUYEN, EMAIL, MATRUONGKHOA)
VALUES
('BS001', 'DVI001', N'Nguyễn Văn An', N'Nam', '1980-05-10', '0901234567', 'Q003', 'annv@gmail.com', NULL),
('BS002', 'DVI002', N'Trần Thị Bé', N'Nữ', '1985-07-20', '0912345678', 'Q003', 'bettt@gmail.com', NULL),
('BS003', 'DVI003', N'Lê Văn Cường', N'Nam', '1990-03-15', '0923456789', 'Q003', 'cuonglv@gmail.com', NULL),
('BS004', 'DVI004', N'Trần Văn Kiên', N'Nam', '1982-01-20', '0901340001', 'Q003', 'kientv@gmail.com', NULL),
('BS005', 'DVI005', N'Võ Thị Liên', N'Nữ', '1986-05-11', '0901340002', 'Q003', 'lientv@gmail.com', NULL),
('BS006', 'DVI006', N'Nguyễn Văn Minh', N'Nam', '1978-09-05', '0901340003', 'Q003', 'minhnv@gmail.com', NULL),
('BS007', 'DVI007', N'Phạm Thị Ngọc', N'Nữ', '1984-12-12', '0901340004', 'Q003', 'ngocpt@gmail.com', NULL),
('BS008', 'DVI008', N'Đỗ Văn Oanh', N'Nam', '1990-03-25', '0901340005', 'Q003', 'oanhdv@gmail.com', NULL),
('BS009', 'DVI009', N'Lê Thị Phương', N'Nữ', '1989-07-16', '0901340006', 'Q003', 'phuonglt@gmail.com', NULL),
('BS010', 'DVI010', N'Hoàng Văn Quang', N'Nam', '1981-11-01', '0901340007', 'Q003', 'quanghv@gmail.com', NULL),
('BS011', 'DVI011', N'Ngô Thị Hạnh', N'Nữ', '1992-02-02', '0901340008', 'Q003', 'hanhnt@gmail.com', NULL),
('BS012', 'DVI012', N'Bùi Văn Sơn', N'Nam', '1977-06-06', '0901340009', 'Q003', 'sonbv@gmail.com', NULL),
('BS013', 'DVI013', N'Chu Thị Trang', N'Nữ', '1985-08-08', '0901340010', 'Q003', 'trangct@gmail.com', NULL),
('BS014', 'DVI014', N'Đỗ Văn Thanh', N'Nam', '1990-03-25', '0901340011', 'Q003', 'thanhdv@gmail.com', NULL),
('BS015', 'DVI015', N'Hoàng Văn Quý', N'Nam', '1981-11-01', '0901340013', 'Q003', 'quyhv@gmail.com', NULL),
('BS016', 'DVI016', N'Ngô Thị Lan', N'Nữ', '1992-02-02', '0901340014', 'Q003', 'lannt@gmail.com', NULL),
('BS017', 'DVI017', N'Bùi Văn Sỹ', N'Nam', '1977-06-06', '0901340015', 'Q003', 'sybv@gmail.com', NULL);
GO

-- BÁC SĨ DƯỚI QUYỀN (3 người mỗi khoa)
INSERT INTO BACSI (MABS, MADONVI, TENBS, GIOITINH, NGAYSINH, SDT, MAQUYEN, EMAIL, MATRUONGKHOA)
VALUES
-- DVI001 - BS001
('BS018', 'DVI001', N'Trần Văn Anh', N'Nam', '1991-09-18', '0902001001', 'Q004', 'anhtv@gmail.com', 'BS001'),
('BS019', 'DVI001', N'Phạm Văn Anh', N'Nam', '1991-02-10', '0902001001', 'Q004', 'anhpv@gmail.com', 'BS001'),
('BS020', 'DVI001', N'Trần Thị Bình', N'Nữ', '1993-04-15', '0902001002', 'Q004', 'binhtt@gmail.com', 'BS001'),
('BS021', 'DVI001', N'Lê Văn Chính', N'Nam', '1995-08-20', '0902001003', 'Q004', 'chinhlv@gmail.com', 'BS001'),

-- DVI002 - BS002
('BS022', 'DVI002', N'Võ Thị Dung', N'Nữ', '1990-01-12', '0902002001', 'Q004', 'dungvt@gmail.com', 'BS002'),
('BS023', 'DVI002', N'Đỗ Văn Dũng', N'Nam', '1988-03-22', '0902002002', 'Q004', 'dungdv@gmail.com', 'BS002'),
('BS024', 'DVI002', N'Nguyễn Văn Hậu', N'Nam', '1994-05-30', '0902002003', 'Q004', 'haunv@gmail.com', 'BS002'),

-- DVI003 - BS003
('BS025', 'DVI003', N'Phan Thị Giang', N'Nữ', '1991-09-01', '0902003001', 'Q004', 'giangpt@gmail.com', 'BS003'),
('BS026', 'DVI003', N'Lý Văn Hoàng', N'Nam', '1990-12-05', '0902003002', 'Q004', 'hoanglv@gmail.com', 'BS003'),
('BS027', 'DVI003', N'Ngô Thị Hương', N'Nữ', '1992-04-20', '0902003003', 'Q004', 'huongnt@gmail.com', 'BS003'),

-- DVI004 - BS004
('BS028', 'DVI004', N'Đinh Văn Khoa', N'Nam', '1990-07-07', '0902004001', 'Q004', 'khoadv@gmail.com', 'BS004'),
('BS029', 'DVI004', N'Trương Thị Mai', N'Nữ', '1993-11-12', '0902004002', 'Q004', 'maitt@gmail.com', 'BS004'),
('BS030', 'DVI004', N'Hoàng Văn Lợi', N'Nam', '1994-01-25', '0902004003', 'Q004', 'loihv@gmail.com', 'BS004'),

-- DVI005 - BS005
('BS031', 'DVI005', N'Trần Thị Minh', N'Nữ', '1990-03-08', '0902005001', 'Q004', 'minhtt@gmail.com', 'BS005'),
('BS032', 'DVI005', N'Lâm Văn Nam', N'Nam', '1992-06-14', '0902005002', 'Q004', 'namlv@gmail.com', 'BS005'),
('BS033', 'DVI005', N'Nguyễn Thị Oanh', N'Nữ', '1991-12-20', '0902005003', 'Q004', 'oanhnv@gmail.com', 'BS005'),

-- DVI006 - BS006
('BS034', 'DVI006', N'Phạm Văn Phúc', N'Nam', '1989-09-09', '0902006001', 'Q004', 'phucpv@gmail.com', 'BS006'),
('BS035', 'DVI006', N'Lê Thị Quyên', N'Nữ', '1993-02-02', '0902006002', 'Q004', 'quyenlt@gmail.com', 'BS006'),
('BS036', 'DVI006', N'Đoàn Văn Hưng', N'Nam', '1995-07-07', '0902006003', 'Q004', 'hungdv@gmail.com', 'BS006'),

-- DVI007 - BS007
('BS037', 'DVI007', N'Ngô Thị Sang', N'Nữ', '1991-03-03', '0902007001', 'Q004', 'sangnt@gmail.com', 'BS007'),
('BS038', 'DVI007', N'Hoàng Văn Tâm', N'Nam', '1990-05-15', '0902007002', 'Q004', 'tamhv@gmail.com', 'BS007'),
('BS039', 'DVI007', N'Lưu Thị Uyên', N'Nữ', '1994-08-18', '0902007003', 'Q004', 'uyenlt@gmail.com', 'BS007'),

-- DVI008 - BS008
('BS040', 'DVI008', N'Bùi Văn Vinh', N'Nam', '1988-10-22', '0902008001', 'Q004', 'vinhbv@gmail.com', 'BS008'),
('BS041', 'DVI008', N'Trịnh Thị Hoa', N'Nữ', '1992-11-11', '0902008002', 'Q004', 'hoatt@gmail.com', 'BS008'),
('BS042', 'DVI008', N'Cao Văn Xuân', N'Nam', '1993-02-23', '0902008003', 'Q004', 'xuancv@gmail.com', 'BS008'),

-- DVI009 - BS009
('BS043', 'DVI009', N'Nguyễn Văn Yên', N'Nam', '1990-04-04', '0902009001', 'Q004', 'yennv@gmail.com', 'BS009'),
('BS044', 'DVI009', N'Lê Thị Ánh', N'Nữ', '1992-05-06', '0902009002', 'Q004', 'anhlt@gmail.com', 'BS009'),
('BS045', 'DVI009', N'Phan Văn Bắc', N'Nam', '1993-08-08', '0902009003', 'Q004', 'bacpv@gmail.com', 'BS009'),

-- DVI010 - BS010
('BS046', 'DVI010', N'Đỗ Thị Châu', N'Nữ', '1991-09-12', '0902010001', 'Q004', 'chaudt@gmail.com', 'BS010'),
('BS047', 'DVI010', N'Hoàng Văn Dũng', N'Nam', '1992-03-15', '0902010002', 'Q004', 'dunghv@gmail.com', 'BS010'),
('BS048', 'DVI010', N'Trịnh Thị Hà', N'Nữ', '1994-07-25', '0902010003', 'Q004', 'hatt@gmail.com', 'BS010'),

-- DVI011 - BS011
('BS049', 'DVI011', N'Cao Văn Hòa', N'Nam', '1991-02-02', '0902011001', 'Q004', 'hoacv@gmail.com', 'BS011'),
('BS050', 'DVI011', N'Phạm Thị Kim', N'Nữ', '1993-06-17', '0902011002', 'Q004', 'kimpt@gmail.com', 'BS011'),
('BS051', 'DVI011', N'Nguyễn Văn Long', N'Nam', '1995-09-19', '0902011003', 'Q004', 'longnv@gmail.com', 'BS011'),

-- DVI012 - BS012
('BS052', 'DVI012', N'Đặng Thị Mai', N'Nữ', '1990-04-23', '0902012001', 'Q004', 'maidt@gmail.com', 'BS012'),
('BS053', 'DVI012', N'Lưu Văn Nam', N'Nam', '1992-08-18', '0902012002', 'Q004', 'namlv@gmail.com', 'BS012'),
('BS054', 'DVI012', N'Bùi Thị Ngọc', N'Nữ', '1993-10-10', '0902012003', 'Q004', 'ngocbt@gmail.com', 'BS012'),

-- DVI013 - BS013
('BS055', 'DVI013', N'Hoàng Văn Phong', N'Nam', '1989-11-11', '0902013001', 'Q004', 'phonghv@gmail.com', 'BS013'),
('BS056', 'DVI013', N'Trần Thị Quỳnh', N'Nữ', '1991-12-15', '0902013002', 'Q004', 'quynhtt@gmail.com', 'BS013'),
('BS057', 'DVI013', N'Võ Văn Quốc', N'Nam', '1994-01-20', '0902013003', 'Q004', 'quocvv@gmail.com', 'BS013'),

-- DVI014 - BS014
('BS058', 'DVI014', N'Ngô Thị Trang', N'Nữ', '1990-05-05', '0902014001', 'Q004', 'trangnt@gmail.com', 'BS014'),
('BS059', 'DVI014', N'Lê Văn Tùng', N'Nam', '1993-09-09', '0902014002', 'Q004', 'tunglv@gmail.com', 'BS014'),
('BS060', 'DVI014', N'Đặng Thị Uyên', N'Nữ', '1995-11-20', '0902014003', 'Q004', 'uyendt@gmail.com', 'BS014'),

-- DVI016 - BS016
('BS061', 'DVI015', N'Trần Thị An', N'Nữ', '1991-03-03', '0902016001', 'Q004', 'antt@gmail.com', 'BS015'),
('BS062', 'DVI015', N'Hoàng Văn Bình', N'Nam', '1992-06-06', '0902016002', 'Q004', 'binhhv@gmail.com', 'BS015'),
('BS063', 'DVI015', N'Lê Thị Cúc', N'Nữ', '1994-09-09', '0902016003', 'Q004', 'cuclt@gmail.com', 'BS015'),

-- DVI017 - BS017
('BS064', 'DVI016', N'Đỗ Văn Duy', N'Nam', '1989-01-01', '0902017001', 'Q004', 'duydv@gmail.com', 'BS016'),
('BS065', 'DVI016', N'Nguyễn Thị Hạnh', N'Nữ', '1992-05-05', '0902017002', 'Q004', 'hanhnt@gmail.com', 'BS016'),
('BS066', 'DVI016', N'Phạm Văn Khoa', N'Nam', '1993-07-07', '0902017003', 'Q004', 'khoapv@gmail.com', 'BS016'),

-- DVI018 - BS018
('BS067', 'DVI017', N'Trần Thị Lan', N'Nữ', '1991-03-03', '0902018001', 'Q004', 'lantt@gmail.com', 'BS017'),
('BS068', 'DVI017', N'Bùi Văn Mạnh', N'Nam', '1992-06-06', '0902018002', 'Q004', 'manhbv@gmail.com', 'BS017'),
('BS069', 'DVI017', N'Hoàng Thị Như', N'Nữ', '1994-09-09', '0902018003', 'Q004', 'nhuhv@gmail.com', 'BS017');
GO




-- BẢNG LOẠI NHÂN VIÊN
CREATE TABLE LOAINHANVIEN(
    MALOAINV VARCHAR(20) NOT NULL PRIMARY KEY,
	TENLOAINV NVARCHAR(50),
)
GO
INSERT INTO LOAINHANVIEN (MALOAINV, TENLOAINV)
VALUES 
('LQ001', N'Nhân viên tiếp nhận'),
('LQ002', N'Nhân viên dịch vụ'),
('LQ003', N'Nhân viên thu ngân'),
('LQ004', N'Nhân viên cấp thuốc')
GO

-- BẢNG NHÂN VIÊN
CREATE TABLE NHANVIEN(
    MANV VARCHAR(20) NOT NULL PRIMARY KEY,
	MADONVI VARCHAR(20),
    TENNV NVARCHAR(50) UNIQUE,
    GIOITINH NVARCHAR(50) CHECK (GIOITINH IN (N'Nam', N'Nữ')),
    NGAYSINH DATE CHECK (NGAYSINH < GETDATE()),
	SDT VARCHAR(11),
	CONSTRAINT CK_NV_DIENTHOAI CHECK (
		SDT LIKE '[0-9]%' AND
		LEN(SDT) IN (10, 11)
	),
	EMAIL VARCHAR(50),
	HINHANH VARCHAR(50),
    CONSTRAINT CK_NHANVIEN_EMAIL CHECK (
        EMAIL IS NOT NULL OR
        EMAIL LIKE '[A-Za-z0-9._%+-]%@[A-Za-z0-9.-]%.%' AND
        CHARINDEX(' ', EMAIL) = 0 AND
        CHARINDEX('..', EMAIL) = 0 AND
        LEFT(EMAIL, 1) <> '.' AND
        RIGHT(EMAIL, 1) <> '.'
    ),
	MAQUYEN VARCHAR(20),
	MALOAINV VARCHAR(20),
	FOREIGN KEY (MAQUYEN) REFERENCES  QUYEN(MAQUYEN),
	MANVQL VARCHAR(20)FOREIGN KEY (MANVQL) REFERENCES NHANVIEN(MANV),
	FOREIGN KEY (MALOAINV) REFERENCES  LOAINHANVIEN(MALOAINV),
	FOREIGN KEY (MADONVI) REFERENCES  DONVI(MADONVI)
)
GO
INSERT INTO NHANVIEN (MANV, MADONVI, TENNV, GIOITINH, NGAYSINH, SDT, EMAIL, MAQUYEN, MALOAINV, MANVQL)
VALUES
('NV001', 'DVI018', N'Phạm Văn Dũng', N'Nam', '1992-09-25', '0934567890', 'dungpv@gmail.com', 'Q005', NULL, NULL),
('NV002', 'DVI019', N'Hoàng Thị Lan', N'Nữ', '1995-11-12', '0945678901', 'lanht@gmail.com', 'Q005', NULL, NULL),
('NV003', 'DVI020', N'Đỗ Văn Minh', N'Nam', '1998-04-18', '0956789012', 'minhdv@gmail.com', 'Q005', NULL, NULL),
('NV004', 'DVI021', N'Lý Thị Hương', N'Nữ', '1997-06-22', '0967890123', 'huonglt@gmail.com', 'Q005', NULL, NULL);

GO

-- Thêm nhân viên cấp dưới cho 4 người quản lý hiện có (đã chuẩn hóa tên và email)
INSERT INTO NHANVIEN (MANV, MADONVI, TENNV, GIOITINH, NGAYSINH, SDT, EMAIL, MAQUYEN,  MALOAINV, MANVQL)
VALUES
-- DVI015 – Quản lý NV001 (Phạm Văn D)
('NV005', 'DVI018', N'Nguyễn Văn Hòa', N'Nam', '1996-01-15', '0902150001', 'hoanv@gmail.com', 'Q006','LQ001', 'NV001'),
('NV006', 'DVI018', N'Lê Thị Hương', N'Nữ', '1998-03-22', '0902150002', 'huonglt@gmail.com', 'Q006','LQ001', 'NV001'),
('NV007', 'DVI018', N'Phan Văn Khánh', N'Nam', '1997-07-10', '0902150003', 'khanhpv@gmail.com', 'Q006', 'LQ001','NV001'),

-- DVI019 – Quản lý NV002 (Hoàng Thị E)
('NV008', 'DVI019', N'Trần Thị Lan', N'Nữ', '1999-02-02', '0902190001', 'lantt@gmail.com', 'Q006', 'LQ002','NV002'),
('NV009', 'DVI019', N'Ngô Văn Minh', N'Nam', '1995-08-08', '0902190002', 'minhnv@gmail.com', 'Q006','LQ002', 'NV002'),
('NV010', 'DVI019', N'Hoàng Thị Ngọc', N'Nữ', '1998-12-12', '0902190003', 'ngocht@gmail.com', 'Q006','LQ002', 'NV002'),

--DVI020 – Quản lý NV003 (Đỗ Văn F)
('NV011', 'DVI020', N'Đỗ Văn Quân', N'Nam', '1996-04-04', '0902200001', 'quandv@gmail.com', 'Q006','LQ003', 'NV003'),
('NV012', 'DVI020', N'Phạm Thị Phương', N'Nữ', '1999-10-10', '0902200002', 'phuongtp@gmail.com', 'Q006', 'LQ003','NV003'),
('NV013', 'DVI020', N'Lý Văn Quý', N'Nam', '1997-09-09', '0902200003', 'quylv@gmail.com', 'Q006','LQ003', 'NV003'),

--DVI021 – Quản lý NV004 (Lý Thị G)
('NV014', 'DVI021', N'Trịnh Thị Mai', N'Nữ', '1996-11-11', '0902210001', 'maitt@gmail.com', 'Q006','LQ004', 'NV004'),
('NV015', 'DVI021', N'Nguyễn Văn Sơn', N'Nam', '1998-05-05', '0902210002', 'sonnv@gmail.com', 'Q006','LQ004', 'NV004'),
('NV016', 'DVI021', N'Võ Thị Thu', N'Nữ', '1999-07-07', '0902210003', 'thuvt@gmail.com', 'Q006','LQ004', 'NV004');
GO


-- BẢNG TÀI KHOẢN (cập nhật đầy đủ quyền)
CREATE TABLE TAIKHOAN(
    MATK VARCHAR(20) PRIMARY KEY,
    MABS VARCHAR(20) NULL,
    MANV VARCHAR(20) NULL,
    TENDN NVARCHAR(50) NOT NULL, 
    MATKHAU VARCHAR(50) NOT NULL,
    NGAYTAO DATETIME DEFAULT GETDATE(),
    MAQUYEN VARCHAR(20) NOT NULL,
	ResetCode NVARCHAR(10) NULL,
	ResetExpiry DATETIME NULL,
    CONSTRAINT FK_TK_QUYEN FOREIGN KEY (MAQUYEN) REFERENCES QUYEN(MAQUYEN),
    CONSTRAINT FK_TK_NHANVIEN FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV),
    CONSTRAINT FK_TK_BACSI FOREIGN KEY (MABS) REFERENCES BACSI(MABS)
);
GO



-- Thêm tài khoản cho 18 bác sĩ trưởng khoa
INSERT INTO TAIKHOAN (MATK, MABS, MANV, TENDN, MATKHAU, MAQUYEN)
VALUES
('TK001', 'BS001', NULL, N'BS001', '123456', 'Q003'),
('TK002', 'BS002', NULL, N'BS002', '123456', 'Q003'),
('TK003', 'BS003', NULL, N'BS003', '123456', 'Q003'),
('TK004', 'BS004', NULL, N'BS004', '123456', 'Q003'),
('TK005', 'BS005', NULL, N'BS005', '123456', 'Q003'),
('TK006', 'BS006', NULL, N'BS006', '123456', 'Q003'),
('TK007', 'BS007', NULL, N'BS007', '123456', 'Q003'),
('TK008', 'BS008', NULL, N'BS008', '123456', 'Q003'),
('TK009', 'BS009', NULL, N'BS009', '123456', 'Q003'),
('TK010', 'BS010', NULL, N'BS010', '123456', 'Q003'),
('TK011', 'BS011', NULL, N'BS011', '123456', 'Q003'),
('TK012', 'BS012', NULL, N'BS012', '123456', 'Q003'),
('TK013', 'BS013', NULL, N'BS013', '123456', 'Q003'),
('TK014', 'BS014', NULL, N'BS014', '123456', 'Q003'),
('TK015', 'BS015', NULL, N'BS015', '123456', 'Q003'),
('TK016', 'BS016', NULL, N'BS016', '123456', 'Q003'),
('TK017', 'BS017', NULL, N'BS017', '123456', 'Q003'),

-- Tài khoản cho các bác sĩ dưới quyền
('TK019','BS019', NULL, N'BS019', '123456', 'Q004'),
('TK020','BS020', NULL, N'BS020', '123456', 'Q004'),
('TK021','BS021', NULL, N'BS021', '123456', 'Q004'),
('TK022','BS022', NULL, N'BS022', '123456', 'Q004'),
('TK023','BS023', NULL, N'BS023', '123456', 'Q004'),
('TK024','BS024', NULL, N'BS024', '123456', 'Q004'),
('TK025','BS025', NULL, N'BS025', '123456', 'Q004'),
('TK026','BS026', NULL, N'BS026', '123456', 'Q004'),
('TK027','BS027', NULL, N'BS027', '123456', 'Q004'),
('TK028','BS028', NULL, N'BS028', '123456', 'Q004'),
('TK029','BS029', NULL, N'BS029', '123456', 'Q004'),
('TK030','BS030', NULL, N'BS030', '123456', 'Q004'),
('TK031','BS031', NULL, N'BS031', '123456', 'Q004'),
('TK032','BS032', NULL, N'BS032', '123456', 'Q004'),
('TK033','BS033', NULL, N'BS033', '123456', 'Q004'),
('TK034','BS034', NULL, N'BS034', '123456', 'Q004'),
('TK035','BS035', NULL, N'BS035', '123456', 'Q004'),
('TK036','BS036', NULL, N'BS036', '123456', 'Q004'),
('TK037','BS037', NULL, N'BS037', '123456', 'Q004'),
('TK038','BS038', NULL, N'BS038', '123456', 'Q004'),
('TK039','BS039', NULL, N'BS039', '123456', 'Q004'),
('TK040','BS040', NULL, N'BS040', '123456', 'Q004'),
('TK041','BS041', NULL, N'BS041', '123456', 'Q004'),
('TK042','BS042', NULL, N'BS042', '123456', 'Q004'),
('TK043','BS043', NULL, N'BS043', '123456', 'Q004'),
('TK044','BS044', NULL, N'BS044', '123456', 'Q004'),
('TK045','BS045', NULL, N'BS045', '123456', 'Q004'),
('TK046','BS046', NULL, N'BS046', '123456', 'Q004'),
('TK047','BS047', NULL, N'BS047', '123456', 'Q004'),
('TK048','BS048', NULL, N'BS048', '123456', 'Q004'),
('TK049','BS049', NULL, N'BS049', '123456', 'Q004'),
('TK050','BS050', NULL, N'BS050', '123456', 'Q004'),
('TK051','BS051', NULL, N'BS051', '123456', 'Q004'),
('TK052','BS052', NULL, N'BS052', '123456', 'Q004'),
('TK053','BS053', NULL, N'BS053', '123456', 'Q004'),
('TK054','BS054', NULL, N'BS054', '123456', 'Q004'),
('TK055','BS055', NULL, N'BS055', '123456', 'Q004'),
('TK056','BS056', NULL, N'BS056', '123456', 'Q004'),
('TK057','BS057', NULL, N'BS057', '123456', 'Q004'),
('TK058','BS058', NULL, N'BS058', '123456', 'Q004'),
('TK059','BS059', NULL, N'BS059', '123456', 'Q004'),
('TK060','BS060', NULL, N'BS060', '123456', 'Q004'),
('TK061','BS061', NULL, N'BS061', '123456', 'Q004'),
('TK062','BS062', NULL, N'BS062', '123456', 'Q004'),
('TK063','BS063', NULL, N'BS063', '123456', 'Q004'),
('TK064','BS064', NULL, N'BS064', '123456', 'Q004'),
('TK065','BS065', NULL, N'BS065', '123456', 'Q004'),
('TK066','BS066', NULL, N'BS066', '123456', 'Q004'),
('TK067','BS067', NULL, N'BS067', '123456', 'Q004'),
('TK068','BS068', NULL, N'BS068', '123456', 'Q004'),
('TK069','BS069', NULL, N'BS069', '123456', 'Q004');
GO

INSERT INTO TAIKHOAN (MATK, MABS, MANV, TENDN, MATKHAU, MAQUYEN)
VALUES
-- Tài khoản cho nhân viên
('TK070',NULL, 'NV001', N'NV001', '123456', 'Q005'), -- Nhân viên bán thuốc
('TK071',NULL, 'NV002', N'NV002', '123456', 'Q005'), -- Nhân viên tiếp nhận
('TK072',NULL, 'NV003', N'NV003', '123456', 'Q005'), -- Nhân viên dịch vụ
('TK073',NULL, 'NV004', N'NV004', '123456', 'Q005'), -- Nhân viên thu ngân

-- DVI015 – Nhân viên dưới quyền NV001
('TK074', NULL, 'NV005', N'NV005', '123456', 'Q006'),
('TK075', NULL, 'NV006', N'NV006', '123456', 'Q006'),
('TK076', NULL, 'NV007', N'NV007', '123456', 'Q006'),

-- DVI019 – Nhân viên dưới quyền NV002
('TK077', NULL, 'NV008', N'NV008', '123456', 'Q006'),
('TK078', NULL, 'NV009', N'NV009', '123456', 'Q006'),
('TK079', NULL, 'NV010', N'NV010', '123456', 'Q006'),

-- DVI020 – Nhân viên dưới quyền NV003
('TK080', NULL, 'NV011', N'NV011', '123456', 'Q006'),
('TK081', NULL, 'NV012', N'NV012', '123456', 'Q006'),
('TK082', NULL, 'NV013', N'NV013', '123456', 'Q006'),

-- DVI021 – Nhân viên dưới quyền NV004
('TK083', NULL, 'NV014', N'NV014', '123456', 'Q006'),
('TK084', NULL, 'NV015', N'NV015', '123456', 'Q006'),
('TK085', NULL, 'NV016', N'NV016', '123456', 'Q006'),

-- Tài khoản Admin
('TK086',NULL, NULL, N'ADMIN', '123456', 'Q001'), -- Admin
('TK087',NULL, NULL, N'GIAMDOC', '123456', 'Q002'); -- Giám đốc
GO


-- BẢNG DANH MỤC THUỐC
CREATE TABLE DANHMUCTHUOC(
	MATHUOC VARCHAR(20) NOT NULL PRIMARY KEY,
	TENTHUOC NVARCHAR(50),
	HSD NVARCHAR(50),
	SOLUONGTON INT,
	DONVITINH NVARCHAR(20)
)
GO
INSERT INTO DANHMUCTHUOC VALUES 
('T001', N'Paracetamol', '2025-12-31', 100, N'viên'),
('T002', N'Amoxicillin', '2026-06-30', 50,  N'viên'),
('T003', N'Ibuprofen', '2026-03-31', 200,  N'viên'),
('T004', N'Cetirizine', '2025-11-30', 150, N'viên'),
('T005', N'Amoxicillin-Clavulanate', '2026-05-31', 80, N'viên'),
('T006', N'Omeprazole', '2027-01-31', 120, N'viên'),
('T007', N'Metformin', '2026-09-30', 90, N'viên'),
('T008', N'Atorvastatin', '2026-12-31', 70,  N'viên'),
('T009', N'Insulin (vial)', '2025-10-31', 30, N'lọ'),
('T010', N'Azithromycin', '2026-07-31', 60,  N'viên'),
('T011', N'Vitamine C', '2027-06-30', 300, N'viên'),
('T012', N'Prednisolone', '2026-02-28', 50, N'viên')
GO
-- THÊM DỮ LIỆU MỚI CHO BẢNG DANHMUCTHUOC
INSERT INTO DANHMUCTHUOC VALUES  
('T013', N'Cefnidir 20mg', '2026-12-31', 1000, N'viên'),
('T014', N'Cephalexin 52mg', '2026-12-31', 1000,  N'viên'),
('T015', N'Alimemazin 20mg', '2026-12-31', 1000,  N'viên'),
('T016', N'Loratadin 40mg', '2026-12-31', 1000, N'viên'),
('T017', N'Chlorpheniramin 20mg', '2026-12-31', 1000, N'viên'),
('T018', N'Fexofenadin 80mg', '2026-12-31', 1000, N'viên'),
('T019', N'Cetirizine 56mg', '2026-12-31', 1000,  N'viên'),
('T020', N'Omeprazol 46mg', '2026-12-31', 1000, N'viên'),
('T021', N'Esomeprazol 78mg', '2026-12-31', 1000, N'viên'),
('T022', N'Pantoprazol 80mg', '2026-12-31', 1000, N'viên'),
('T023', N'Rabeprazol 75mg', '2026-12-31', 1000, N'viên'),
('T024', N'Domperidol 56mg', '2026-12-31', 1000,  N'viên'),
('T025', N'Lansoprazol 89mg', '2026-12-31', 1000,  N'viên'),
('T026', N'Domitazol 45mg', '2026-12-31', 1000, N'viên'),
('T027', N'Rigevidon 56mg', '2026-12-31', 1000,  N'viên'),
('T028', N'Itraconazol 56mg', '2026-12-31', 1000, N'viên'),
('T029', N'Fluconazol 56mg', '2026-12-31', 1000,  N'viên'),
('T030', N'Pharmaton 56mg', '2026-12-31', 1000,N'viên'),
('T031', N'Boganic 45mg', '2026-12-31', 1000,  N'viên'),
('T032', N'Rowatinex 75mg', '2026-12-31', 1000, N'viên'),
('T033', N'Decolgen 10mg', '2026-12-31', 1000,N'viên'),
('T034', N'Daflon 10mg', '2026-12-31', 1000, N'viên'),
('T035', N'Bisacodyl 10mg', '2026-12-31', 1000, N'viên'),
('T036', N'Canesten 30mg', '2026-12-31', 1000, N'viên'),
('T037', N'Bisolvon 30mg', '2026-12-31', 1000,N'viên'),
('T038', N'Biotin Collagen 30mg', '2026-12-31', 1000, N'viên'),
('T039', N'Polygynax 46mg', '2026-12-31', 1000, N'viên'),
('T040', N'Sorbitol 46mg', '2026-12-31', 1000,  N'viên'),
('T041', N'Alaxan 46mg', '2026-12-31', 1000, N'viên'),
('T042', N'Homtamin 46mg', '2026-12-31', 1000, N'viên'),
('T043', N'Zentel 46mg', '2026-12-31', 1000, N'viên'),
('T044', N'Calcium Corbiere 85mg', '2026-12-31', 1000, N'viên'),
('T045', N'Nystatin 75mg', '2026-12-31', 1000, N'viên'),
('T046', N'Mercilon 46mg', '2026-12-31', 1000, N'viên'),
('T047', N'Buscopan 46mg', '2026-12-31', 1000, N'viên'),
('T048', N'Maalox 46mg', '2026-12-31', 1000, N'viên'),
('T049', N'Stugon 55mg', '2026-12-31', 1000,  N'viên'),
('T050', N'Lactomin 55mg', '2026-12-31', 1000,  N'viên'),
('T051', N'Pectol 55mg', '2026-12-31', 1000, N'chai'),
('T052', N'Cadumarin Fort 55mg', '2026-12-31', 1000,  N'chai'),
('T053', N'Atussin 75mg', '2026-12-31', 1000,  N'chai'),
('T054', N'Ventolin 1000mg', '2026-12-31', 1000,  N'chai'),
('T055', N'Mouthpaste 76mg', '2026-12-31', 1000, N'chai'),
('T056', N'Daktarin 89mg', '2026-12-31', 1000,  N'chai'),
('T057', N'Neodex 56mg', '2026-12-31', 1000,  N'chai'),
('T058', N'Tobradex 56mg', '2026-12-31', 1000,  N'chai'),
('T059', N'Griseofulvin 56mg', '2026-12-31', 1000,  N'chai'),
('T060', N'Newchoi 56mg', '2026-12-31', 1000,  N'viên');

CREATE TABLE DONGIA_THUOC(
	MATHUOC VARCHAR(20) REFERENCES DANHMUCTHUOC(MATHUOC),
	NGCAPNHAT DATE,
	DONGIATHUOC MONEY,
	CONSTRAINT PK_DONGIA_THUOC PRIMARY KEY (MATHUOC,NGCAPNHAT)
)
GO
INSERT INTO DONGIA_THUOC (MATHUOC, NGCAPNHAT, DONGIATHUOC) VALUES
('T001', '2025-11-01', 5000),   -- Paracetamol ~ 5.000 VND/viên
('T002', '2025-11-01', 12000),  -- Amoxicillin ~ 12.000 VND/viên
('T003', '2025-11-01', 8000),   -- Ibuprofen ~ 8.000 VND/viên
('T004', '2025-11-01', 7000),   -- Cetirizine ~ 7.000 VND/viên
('T005', '2025-11-01', 15000),  -- Amoxicillin-Clavulanate ~ 15.000 VND/viên
('T006', '2025-11-01', 20000),  -- Omeprazole ~ 20.000 VND/viên
('T007', '2025-11-01', 10000),  -- Metformin ~ 10.000 VND/viên
('T008', '2025-11-01', 14000),  -- Atorvastatin ~ 14.000 VND/viên
('T009', '2025-11-01', 30000),  -- Insulin (lọ) ~ 30.000 VND/lọ
('T010', '2025-11-01', 18000),  -- Azithromycin ~ 18.000 VND/viên
('T011', '2025-11-01', 4000),   -- Vitamin C ~ 4.000 VND/viên
('T012', '2025-11-01', 16000),  -- Prednisolone ~ 16.000 VND/viên
-- Nhóm thuốc mới
('T013', '2025-11-01', 9000),
('T014', '2025-11-01', 8500),
('T015', '2025-11-01', 9500),
('T016', '2025-11-01', 8800),
('T017', '2025-11-01', 8000),
('T018', '2025-11-01', 10000),
('T019', '2025-11-01', 7000),
('T020', '2025-11-01', 12000),
('T021', '2025-11-01', 13000),
('T022', '2025-11-01', 11000),
('T023', '2025-11-01', 11500),
('T024', '2025-11-01', 7500),
('T025', '2025-11-01', 10500),
('T026', '2025-11-01', 9500),
('T027', '2025-11-01', 9000),
('T028', '2025-11-01', 9800),
('T029', '2025-11-01', 9700),
('T030', '2025-11-01', 15000),
('T031', '2025-11-01', 8500),
('T032', '2025-11-01', 12500),
('T033', '2025-11-01', 8000),
('T034', '2025-11-01', 7800),
('T035', '2025-11-01', 8200),
('T036', '2025-11-01', 9400),
('T037', '2025-11-01', 8800),
('T038', '2025-11-01', 6700),
('T039', '2025-11-01', 9600),
('T040', '2025-11-01', 8700),
('T041', '2025-11-01', 14000),
('T042', '2025-11-01', 9200),
('T043', '2025-11-01', 9900),
('T044', '2025-11-01', 11000),
('T045', '2025-11-01', 7300),
('T046', '2025-11-01', 13000),
('T047', '2025-11-01', 8900),
('T048', '2025-11-01', 8100),
('T049', '2025-11-01', 9700),
('T050', '2025-11-01', 8600),
('T051', '2025-11-01', 5000),
('T052', '2025-11-01', 5200),
('T053', '2025-11-01', 6100),
('T054', '2025-11-01', 14500),
('T055', '2025-11-01', 8300),
('T056', '2025-11-01', 9000),
('T057', '2025-11-01', 8800),
('T058', '2025-11-01', 9600),
('T059', '2025-11-01', 10200),
('T060', '2025-11-01', 7600);
GO

-- BẢNG DANH MỤC DỊCH VỤ
CREATE TABLE DANHMUCDICHVU(
	MADV VARCHAR(20) NOT NULL PRIMARY KEY,
	TENDV NVARCHAR(50)	
)
GO
INSERT INTO DANHMUCDICHVU VALUES 
('DVU001', N'Xét nghiệm máu'),
('DVU002', N'Siêu âm'),
('DVU003', N'Chụp X-quang')
GO

CREATE TABLE DONGIA_DICHVU(
	MADV VARCHAR(20) REFERENCES DANHMUCDICHVU(MADV),
	NGCAPNHAT DATE,
	DONGIADV MONEY,
	CONSTRAINT PK_DONGIA_DV PRIMARY KEY (MADV,NGCAPNHAT)
)
INSERT INTO DONGIA_DICHVU (MADV, NGCAPNHAT, DONGIADV) VALUES
('DVU001', '2025-11-01', 120000),  -- Xét nghiệm máu cơ bản (~120.000 VND/lần)
('DVU002', '2025-11-01', 200000),  -- Siêu âm ổ bụng hoặc tổng quát (~200.000 VND/lần)
('DVU003', '2025-11-01', 250000);  -- Chụp X-quang ngực/thẳng nghiêng (~250.000 VND/lần)
GO


CREATE TABLE CT_DICHVU
(
	MACTDV VARCHAR(20)  PRIMARY KEY,
	MADV VARCHAR(20) REFERENCES DANHMUCDICHVU(MADV),
	TEN_CTDV NVARCHAR(MAX),
	MAPHONG VARCHAR(20),
	FOREIGN KEY (MAPHONG) REFERENCES PHONGKHAM(MAPHONG)
)
INSERT CT_DICHVU
VALUES
('DV001','DVU001',N'Xét nghiệm công thức máu toàn phần (CBC)','P035'),
('DV002','DVU001',N'Xét nghiệm sinh hóa máu','P036'),
('DV003','DVU002',N'Siêu âm 3D','P017'),
('DV004','DVU002',N'Siêu âm 4D','P017'),
('DV005','DVU002',N'Siêu âm Doppler','P017'),
('DV006','DVU002',N'Siêu âm tim','P017'),
('DV007','DVU002',N'Siêu âm trị liệu','P018'),
('DV008','DVU002',N'Siêu âm ổ bụng','P018'),
('DV009','DVU002',N'Siêu âm đầu dò','P018'),
('DV010','DVU002',N'Siêu âm tử cung phần phụ','P018'),
('DV011','DVU003',N'Chụp x quang xương cảng chân thẳng','P019'),
('DV012','DVU003',N'Chụp x quang xương ức thẳng, nghiêng','P019'),
('DV013','DVU003',N'Chụp x quang đỉnh phổi ưỡn','P019'),
('DV014','DVU003',N'Chụp x quang mỏm trâm','P019'),
('DV015','DVU003',N'Chụp x quang cột sống','P020'),
('DV016','DVU003',N'Chụp x quang cánh tay','P020'),
('DV017','DVU003',N'Chụp x quang khớp háng','P020'),
('DV018','DVU003',N'Chụp x quang xương đùi','P020'),
('DV019','DVU003',N'Chụp x quang khớp gối','P020')
GO

CREATE TABLE MUCPHITIEPNHAN (
    MAMUC VARCHAR(10) PRIMARY KEY,   -- Mã mức phí (ví dụ: MP001, MP002, ...)
    SOTIEN MONEY NOT NULL            -- Số tiền thu cho mức đó
);
GO
INSERT INTO MUCPHITIEPNHAN (MAMUC, SOTIEN)
VALUES
('MP001', 80000)

-- BẢNG PHIẾU TIẾP NHẬN
CREATE TABLE CHITIET_LICHKHAM(
	MAPTN VARCHAR(20) NOT NULL PRIMARY KEY,
	MABN VARCHAR(20),
	STT INT,
	TRIEUCHUNG NVARCHAR(50),
	MAPHONG VARCHAR(20) ,
	MANV VARCHAR(20) ,
	NGAYTIEPNHAN DATETIME,
	THANHTIENTN MONEY,
	TRANGTHAI  NVARCHAR(50) DEFAULT N'Chưa thanh toán' CHECK (TRANGTHAI IN (N'Chưa thanh toán',N'Đã thanh toán', N'Đã khám')),
	FOREIGN KEY (MABN) REFERENCES BENHNHAN(MABN),
	FOREIGN KEY (MAPHONG) REFERENCES PHONGKHAM(MAPHONG),
	FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV)
)
GO

--INSERT INTO CHITIET_LICHKHAM (MAPTN, MABN, STT, TRIEUCHUNG, MAPHONG, MANV, NGAYTIEPNHAN,THANHTIENTN,TRANGTHAI)
--VALUES
--('LHK001','BN001', 1, N'Đau đầu, chóng mặt', 'P014', 'NV006', GETDATE()-10,80000, N'Chưa thanh toán'),
--('LHK002','BN002', 2, N'Ho kéo dài', 'P011', 'NV007', GETDATE()-9,80000,N'Chưa thanh toán'),
--('LHK003','BN003', 3, N'Đau bụng', 'P006', 'NV008', GETDATE()-8,80000,N'Chưa thanh toán'),
--('LHK004','BN004', 4, N'Đau răng', 'P012', 'NV009', GETDATE()-7,80000,N'Chưa thanh toán'),
--('LHK005','BN005', 5, N'Khó thở khi gắng sức', 'P013', 'NV010', GETDATE()-6,80000,N'Chưa thanh toán'),
--('LHK006','BN006', 6, N'Dị ứng mẩn ngứa', 'P020', 'NV011', GETDATE()-5,80000,N'Chưa thanh toán'),
--('LHK007','BN007', 7, N'Khám tổng quát', 'P002', 'NV012', GETDATE()-4,80000,N'Chưa thanh toán'),
--('LHK008','BN008', 8, N'Tiêm phòng', 'P015', 'NV013', GETDATE()-3,80000,N'Chưa thanh toán'),
--('LHK009','BN009', 9, N'Xét nghiệm máu', 'P006', 'NV014', GETDATE()-2,80000,N'Chưa thanh toán'),
--('LHK010','BN010', 10, N'Khám nhi (bé sốt)', 'P019', 'NV015', GETDATE()-1,80000,N'Chưa thanh toán');

INSERT INTO CHITIET_LICHKHAM (MAPTN, MABN, STT, TRIEUCHUNG, MAPHONG, MANV, NGAYTIEPNHAN,THANHTIENTN,TRANGTHAI)
VALUES
('LHK021','BN001', 1, N'Đau đầu, chóng mặt', 'P001', 'NV006', GETDATE(),80000, N'Đã thanh toán'),
('LHK022','BN002', 2, N'Ho kéo dài', 'P001', 'NV007', GETDATE(),80000,N'Đã thanh toán'),
('LHK023','BN003', 3, N'Đau bụng', 'P001', 'NV008', GETDATE(),80000,N'Đã thanh toán'),
('LHK024','BN004', 4, N'Đau răng', 'P001', 'NV009', GETDATE(),80000,N'Đã thanh toán'),
('LHK025','BN005', 5, N'Khó thở khi gắng sức', 'P001', 'NV010', GETDATE(),80000,N'Đã thanh toán'),
('LHK026','BN006', 6, N'Dị ứng mẩn ngứa', 'P002', 'NV011', GETDATE(),80000,N'Đã thanh toán'),
('LHK027','BN007', 7, N'Khám tổng quát', 'P002', 'NV012', GETDATE(),80000,N'Đã thanh toán'),
('LHK028','BN008', 8, N'Tiêm phòng', 'P002', 'NV013', GETDATE(),80000,N'Đã thanh toán'),
('LHK029','BN009', 9, N'Xét nghiệm máu', 'P002', 'NV014', GETDATE(),80000,N'Đã thanh toán'),
('LHK030','BN010', 10, N'Khám nhi (bé sốt)', 'P002', 'NV015', GETDATE(),80000,N'Đã thanh toán');
GO

INSERT INTO CHITIET_LICHKHAM (MAPTN, MABN, STT, TRIEUCHUNG, MAPHONG, MANV, NGAYTIEPNHAN,THANHTIENTN,TRANGTHAI)
VALUES
('LHK012','BN004', 1, N'Đau đầu, chóng mặt', 'P002', 'NV006', GETDATE()-10,80000, N'Đã thanh toán')

-- BẢNG PHIẾU KHÁM BỆNH 
CREATE TABLE PHIEUKHAMBENH(
	MAPK VARCHAR(20) NOT NULL PRIMARY KEY,
	MABN VARCHAR(20) ,
	MABS VARCHAR(20) ,
	CHANDOAN NVARCHAR(50),
	KETLUAN NVARCHAR(50),
	NGAYKHAM DATETIME,
	FOREIGN KEY (MABN) REFERENCES BENHNHAN(MABN),
	FOREIGN KEY (MABS) REFERENCES  BACSI(MABS)
)
GO

INSERT INTO PHIEUKHAMBENH (MAPK, MABN, MABS, CHANDOAN, KETLUAN, NGAYKHAM)
VALUES
('PK001','BN001','BS004', N'Hội chứng tiền đình', N'Khuyên theo dõi + chụp MRI nếu tái diễn', '2025-10-01'),
('PK002','BN002','BS005', N'Viêm họng mạn', N'Điều trị nội khoa', '2025-10-02'),
('PK003','BN003','BS006', N'Viêm dạ dày', N'Kiểm tra nội soi nếu cần', '2025-10-03'),
('PK004','BN004','BS005', N'Răng sâu', N'Nhổ hoặc trám', '2025-10-04'),
('PK005','BN005','BS006', N'Rối loạn nhịp', N'Khuyến nghị ECG và theo dõi', '2025-10-05'),
('PK006','BN006','BS007', N'Dị ứng da', N'Cho thuốc kháng histamin', '2025-10-06'),
('PK007','BN007','BS009', N'Khám tổng quát', N'Bình thường', '2025-10-07'),
('PK008','BN008','BS011', N'Tiêm vaccine', N'Hoàn tất mũi cơ bản', '2025-10-08'),
('PK009','BN009','BS012', N'Yêu cầu xét nghiệm', N'Xét nghiệm gửi phòng lab', '2025-10-09'),
('PK010','BN020','BS013', N'Khám nhi - sốt', N'Cho thuốc hạ sốt và theo dõi', '2025-10-10');
GO
INSERT INTO PHIEUKHAMBENH (MAPK, MABN, MABS, CHANDOAN, KETLUAN, NGAYKHAM)
VALUES
('PK011','BN011','BS004', N'Cảm cúm thông thường', N'Nghỉ ngơi, uống Paracetamol', '2025-10-20'),
('PK012','BN012','BS005', N'Viêm họng cấp', N'Uống kháng sinh 5 ngày', '2025-10-21'),
('PK013','BN013','BS006', N'Đau dạ dày', N'Hạn chế đồ cay nóng', '2025-10-22'),
('PK014','BN014','BS005', N'Sâu răng', N'Trám răng', '2025-10-23'),
('PK015','BN015','BS006', N'Tăng huyết áp nhẹ', N'Theo dõi huyết áp định kỳ', '2025-10-24'),
('PK016','BN016','BS007', N'Dị ứng thời tiết', N'Uống thuốc kháng histamin', '2025-10-25'),
('PK017','BN017','BS009', N'Khám tổng quát định kỳ', N'Bình thường', '2025-10-26'),
('PK018','BN018','BS011', N'Tiêm vaccine cúm', N'Đã tiêm đủ liều', '2025-10-27'),
('PK019','BN019','BS012', N'Xét nghiệm máu tổng quát', N'Chờ kết quả', '2025-10-28'),
('PK020','BN020','BS013', N'Sốt siêu vi', N'Uống hạ sốt và theo dõi', '2025-10-29');
GO



-- BẢNG TOA THUỐC
CREATE TABLE TOATHUOC(
	MATT VARCHAR(20) NOT NULL PRIMARY KEY,
	MAPK VARCHAR(20)  UNIQUE,
	GHICHU NVARCHAR(50),
	THANHTIENTT MONEY,
	NGAYLAP DATETIME,
	TRANGTHAI  NVARCHAR(50) DEFAULT N'Chưa thanh toán' CHECK (TRANGTHAI IN ( N'Chưa thanh toán', N'Đã thanh toán', N'Đã cấp phát thuốc')),
	FOREIGN KEY (MAPK) REFERENCES PHIEUKHAMBENH(MAPK)

)
GO
--INSERT INTO TOATHUOC (MATT, MAPK, GHICHU, THANHTIENTT)
--VALUES
--('TT001','PK001', N'Điều trị triệu chứng', 50000),
--('TT002','PK002', N'Kháng sinh đơn giản', 150000),
--('TT003','PK003', N'Chữa viêm dạ dày', 200000),
--('TT004','PK004', N'Thuốc giảm đau răng', 80000),
--('TT005','PK005', N'Thuốc tim mạch', 300000),
--('TT006','PK006', N'Thuốc dị ứng', 60000),
--('TT007','PK007', N'Bổ sung dinh dưỡng', 120000),
--('TT008','PK008', N'Vaccine & hướng dẫn', 500000),
--('TT009','PK009', N'Xét nghiệm và thuốc hỗ trợ', 180000),
--('TT010','PK010', N'Thuốc hạ sốt + hướng dẫn', 70000);
--GO
INSERT INTO TOATHUOC (MATT, MAPK, GHICHU, THANHTIENTT, NGAYLAP, TRANGTHAI)
VALUES
('TT011','PK011', N'Toa thuốc trị cảm cúm', 14000, '2025-10-20', N'Chưa thanh toán'),
('TT012','PK012', N'Toa thuốc trị viêm họng cấp', 23000, '2025-10-21', N'Chưa thanh toán'),
('TT013','PK013', N'Toa thuốc đau dạ dày', 16000, '2025-10-22', N'Chưa thanh toán'),
('TT014','PK014', N'Toa thuốc giảm đau răng', 8000, '2025-10-23', N'Chưa thanh toán'),
('TT015','PK015', N'Toa thuốc huyết áp', 21000, '2025-10-24', N'Chưa thanh toán'),
('TT016','PK016', N'Toa thuốc dị ứng thời tiết', 7500, '2025-10-25', N'Chưa thanh toán'),
('TT017','PK017', N'Toa vitamin và dưỡng chất tổng quát', 11000, '2025-10-26', N'Chưa thanh toán'),
('TT018','PK018', N'Sau tiêm vaccine, bổ sung vitamin C', 3000, '2025-10-27', N'Chưa thanh toán'),
('TT019','PK019', N'Toa hỗ trợ sức khỏe sau xét nghiệm', 8000, '2025-10-28', N'Chưa thanh toán'),
('TT020','PK020', N'Toa thuốc hạ sốt, bù nước', 7000, '2025-10-29', N'Chưa thanh toán');


-- BẢNG CHI TIẾT TOA THUỐC
CREATE TABLE CHITIETTOATHUOC(
	MATT VARCHAR(20),
	MATHUOC VARCHAR(20),
	DVT NVARCHAR(50),
	SONGAYUONG INT,
	SANG INT,
	TRUA INT,
	TOI INT,
	TONGSOLUONG INT,
	CONSTRAINT PK_CT_TOATHUOC PRIMARY KEY (MATT, MATHUOC),
	FOREIGN KEY (MATT) REFERENCES TOATHUOC(MATT),
	FOREIGN KEY (MATHUOC) REFERENCES DANHMUCTHUOC(MATHUOC)
)
GO
--INSERT INTO CHITIETTOATHUOC (MATT, MATHUOC, DVT, SONGAYUONG, SANG, TRUA, TOI, TONGSOLUONG)
--VALUES
--('TT001','T003', N'viên', 5, 1, 0, 1, 10),
--('TT002','T005', N'viên', 7, 1, 0, 1, 14),
--('TT003','T006', N'viên', 14, 1, 0, 0, 14),
--('TT004','T004', N'viên', 3, 1, 0, 1, 6),
--('TT005','T008', N'viên', 30, 1, 0, 1, 60),
--('TT006','T012', N'viên', 5, 1, 0, 0, 5),
--('TT007','T011', N'viên', 30, 1, 0, 0, 30),
--('TT008','T009', N'lọ', 1, 0, 0, 0, 1),
--('TT009','T003', N'viên', 7, 1, 0, 1, 14),
--('TT010','T001', N'viên', 3, 1, 0, 1, 6);
--GO
INSERT INTO CHITIETTOATHUOC (MATT, MATHUOC, DVT, SONGAYUONG, SANG, TRUA, TOI, TONGSOLUONG) VALUES
-- Toa thuốc trị cảm cúm
('TT011', 'T001', N'viên', 3, 1, 1, 1, 9),   -- Paracetamol
('TT011', 'T004', N'viên', 3, 1, 0, 1, 6),   -- Cetirizine

-- Toa thuốc trị viêm họng cấp
('TT012', 'T002', N'viên', 5, 1, 1, 1, 15),  -- Amoxicillin
('TT012', 'T001', N'viên', 3, 1, 1, 1, 9),   -- Paracetamol

-- Toa thuốc đau dạ dày
('TT013', 'T006', N'viên', 5, 1, 1, 1, 15),  -- Omeprazole
('TT013', 'T024', N'viên', 3, 1, 0, 1, 6),   -- Domperidol

-- Toa thuốc giảm đau răng
('TT014', 'T001', N'viên', 2, 1, 1, 1, 6),   -- Paracetamol
('TT014', 'T002', N'viên', 2, 1, 1, 1, 6),   -- Amoxicillin

-- Toa thuốc huyết áp
('TT015', 'T007', N'viên', 7, 1, 1, 1, 21),  -- Metformin
('TT015', 'T008', N'viên', 7, 1, 0, 1, 14),  -- Atorvastatin

-- Toa thuốc dị ứng thời tiết
('TT016', 'T004', N'viên', 5, 1, 0, 1, 10),  -- Cetirizine
('TT016', 'T017', N'viên', 5, 1, 0, 1, 10),  -- Chlorpheniramin

-- Toa vitamin và dưỡng chất tổng quát
('TT017', 'T011', N'viên', 10, 1, 0, 1, 20), -- Vitamin C
('TT017', 'T030', N'viên', 10, 1, 0, 1, 20), -- Pharmaton

-- Sau tiêm vaccine, bổ sung vitamin C
('TT018', 'T011', N'viên', 5, 1, 0, 1, 10),  -- Vitamin C

-- Toa hỗ trợ sức khỏe sau xét nghiệm
('TT019', 'T011', N'viên', 5, 1, 0, 1, 10),  -- Vitamin C
('TT019', 'T031', N'viên', 5, 1, 0, 1, 10),  -- Boganic

-- Toa thuốc hạ sốt, bù nước
('TT020', 'T001', N'viên', 3, 1, 1, 1, 9),   -- Paracetamol
('TT020', 'T040', N'viên', 3, 1, 0, 1, 6);   -- Sorbitol
GO

-- BẢNG PHIẾU CHỈ ĐỊNH
CREATE TABLE PHIEUCHIDINH(
	MAPCD VARCHAR(20) NOT NULL PRIMARY KEY,
	MAPK VARCHAR(20) UNIQUE,
	THANHTIENCD MONEY,
	NGAYLAP DATETIME,
	TRANGTHAI  NVARCHAR(50) DEFAULT N'Chưa thanh toán' CHECK (TRANGTHAI IN ( N'Chưa thanh toán', N'Đã thanh toán', N'Đã thực hiện dịch vụ')),
	FOREIGN KEY (MAPK) REFERENCES PHIEUKHAMBENH(MAPK)
	
)
GO
--INSERT INTO PHIEUCHIDINH (MAPCD, MAPK, MAPHONG, TRANGTHAI, THANHTIENCD)
--VALUES
--('CD001','PK009', N'Chưa có', 80000),
--('CD002','PK001', N'Chưa có', 250000),
--('CD003','PK002', N'Chưa có', 150000),
--('CD004','PK003', N'Chưa có', 120000),
--('CD005','PK005', N'Chưa có', 100000),
--('CD006','PK007', N'Chưa có', 70000),
--('CD007','PK008', N'Chưa có', 300000),
--('CD008','PK004', N'Chưa có', 50000),
--('CD009','PK006', N'Chưa có', 60000),
--('CD010','PK010', N'Chưa có', 40000);
--Go
INSERT INTO PHIEUCHIDINH (MAPCD, MAPK, THANHTIENCD, NGAYLAP, TRANGTHAI)
VALUES
('CD011','PK011', 100000, '2025-10-20', N'Chưa thanh toán'),
('CD012','PK012', 150000, '2025-10-21', N'Chưa thanh toán'),
('CD013','PK013', 200000, '2025-10-22', N'Chưa thanh toán'),
('CD014','PK014', 80000,  '2025-10-23', N'Chưa thanh toán'),
('CD015','PK015', 250000, '2025-10-24', N'Chưa thanh toán'),
('CD016','PK016', 120000, '2025-10-25', N'Chưa thanh toán'),
('CD017','PK017', 90000,  '2025-10-26', N'Chưa thanh toán'),
('CD018','PK018', 300000, '2025-10-27', N'Chưa thanh toán'),
('CD019','PK019', 180000, '2025-10-28', N'Chưa thanh toán'),
('CD020','PK020', 130000, '2025-10-29', N'Chưa thanh toán');


-- BẢNG CHI TIẾT CHỈ ĐỊNH
--CREATE TABLE CHITIETCD(
--	MAPCD VARCHAR(20),
--	MADV VARCHAR(20),
--	MOTA NVARCHAR(MAX),
--	KETQUA NVARCHAR(MAX),
--	HINHANH NVARCHAR(MAX),
--	CONSTRAINT PK_CTDONDV PRIMARY KEY (MAPCD, MADV),
--	FOREIGN KEY (MAPCD) REFERENCES PHIEUCHIDINH(MAPCD),
--	FOREIGN KEY (MADV) REFERENCES DANHMUCDICHVU(MADV)
--)
--GO

--INSERT INTO CHITIETCD (MAPCD, MADV, MOTA, KETQUA, HINHANH)
--VALUES
---- Phiếu chỉ định 011: Xét nghiệm máu
--('CD011', 'DVU001', N'Xét nghiệm công thức máu toàn phần', NULL, NULL),

---- Phiếu chỉ định 012: Siêu âm
--('CD012', 'DVU002', N'Siêu âm ổ bụng tổng quát', NULL, NULL),

---- Phiếu chỉ định 013: Chụp X-quang
--('CD013', 'DVU003', N'Chụp X-quang ngực thẳng', NULL, NULL),

---- Phiếu chỉ định 014: Xét nghiệm sinh hóa máu
--('CD014', 'DVU001', N'Xét nghiệm sinh hóa máu', NULL, NULL),

---- Phiếu chỉ định 015: Siêu âm 4D
--('CD015', 'DVU002', N'Siêu âm thai 4D', NULL, NULL),

---- Phiếu chỉ định 016: Chụp X-quang xương cánh tay
--('CD016', 'DVU003', N'Chụp X-quang xương cánh tay', NULL, NULL),

---- Phiếu chỉ định 017: Xét nghiệm chức năng gan
--('CD017', 'DVU001', N'Xét nghiệm chức năng gan', NULL, NULL),

---- Phiếu chỉ định 018: Siêu âm tim
--('CD018', 'DVU002', N'Siêu âm tim', NULL, NULL),

---- Phiếu chỉ định 019: Chụp X-quang cột sống thắt lưng
--('CD019', 'DVU003', N'Chụp X-quang cột sống thắt lưng', NULL, NULL),

---- Phiếu chỉ định 020: Có 2 dịch vụ
--('CD020', 'DVU001', N'Xét nghiệm máu tổng quát', NULL, NULL),
--('CD020', 'DVU002', N'Siêu âm ổ bụng', NULL, NULL);
-- BẢNG CHI TIẾT CHỈ ĐỊNH
CREATE TABLE CHITIETCD(
	MAPCD VARCHAR(20),
	MADV VARCHAR(20),
	MACTDV VARCHAR(20),
	MOTA NVARCHAR(MAX),
	KETQUA NVARCHAR(MAX),
	HINHANH NVARCHAR(MAX),
	CONSTRAINT PK_CTDONDV PRIMARY KEY (MAPCD,MACTDV, MADV),
	FOREIGN KEY (MAPCD) REFERENCES PHIEUCHIDINH(MAPCD),
	FOREIGN KEY (MADV) REFERENCES DANHMUCDICHVU(MADV),
	FOREIGN KEY (MACTDV) REFERENCES CT_DICHVU(MACTDV)
)
GO
--INSERT INTO CHITIETCD (MAPCD, MADV,MAPHONG, MOTA, KETQUA, HINHANH)
--VALUES
--('CD001','DVU011', N'Xét nghiệm nước tiểu cơ bản', N'Chờ kết quả', NULL),
--('CD002','DVU003', N'Siêu âm tim do khó thở', N'Bình thường', NULL),
--('CD003','DVU004', N'ECG do nghi rối loạn nhịp', N'Rung nhĩ', NULL),
--('CD004','DVU011', N'Xét nghiệm nước tiểu', N'Bình thường', NULL),
--('CD005','DVU004', N'ECG đánh giá', N'Bình thường', NULL),
--('CD006','DVU005', N'Khám tổng quát', N'Bình thường', NULL),
--('CD007','DVU008', N'Tiêm vaccine theo lịch', N'Hoàn tất', NULL),
--('CD008','DVU007', N'Khám răng', N'Đề nghị trám', NULL),
--('CD009','DVU010', N'Vật lý trị liệu lần 1', N'Bắt đầu liệu trình', NULL),
--('CD010','DVU006', N'Khám nhi', N'Bình thường', NULL);
--GO
--INSERT INTO CHITIETCD (MAPCD, MADV, MOTA, KETQUA, HINHANH)
--VALUES
--('CD011','DVU001', N'Khám nội tổng quát', N'Hơi sốt nhẹ, không phát hiện bất thường', NULL),
--('CD012','DVU002', N'Xét nghiệm họng', N'Dương tính nhẹ, điều trị nội khoa', NULL),
--('CD013','DVU003', N'Nội soi dạ dày', N'Viêm niêm mạc dạ dày', NULL),
--('CD014','DVU004', N'Khám răng hàm mặt', N'Phát hiện sâu răng', NULL),
--('CD015','DVU005', N'Đo huyết áp', N'Huyết áp 140/90', NULL),
--('CD016','DVU001', N'Khám da liễu', N'Phát ban nhẹ vùng cổ', NULL),
--('CD017','DVU002', N'Khám tổng quát sức khỏe định kỳ', N'Bình thường', NULL),
--('CD018','DVU003', N'Tiêm vaccine cúm', N'Hoàn tất và an toàn', NULL),
--('CD019','DVU004', N'Xét nghiệm máu tổng quát', N'Chờ kết quả phòng lab', NULL),
--('CD020','DVU005', N'Khám nhi tổng quát', N'Sốt nhẹ, đã kê đơn', NULL);

-- BẢNG HÓA ĐƠN
 CREATE TABLE HOADON
 ( 
	 MAHD VARCHAR(20) NOT NULL PRIMARY KEY,
	 MABN VARCHAR(20), 
	 MANV VARCHAR(20) ,  
	 MAPTN VARCHAR(20),
	 MAPCD VARCHAR(20), 
	 MATT VARCHAR(20),
	 THANHTIENHD MONEY,
	 FOREIGN KEY (MABN) REFERENCES BENHNHAN(MABN),
	 FOREIGN KEY (MANV)REFERENCES NHANVIEN (MANV),
	 FOREIGN KEY (MAPTN) REFERENCES CHITIET_LICHKHAM(MAPTN),
	 FOREIGN KEY (MAPCD) REFERENCES PHIEUCHIDINH(MAPCD),
	 FOREIGN KEY (MATT) REFERENCES TOATHUOC(MATT)
 ) 
 GO
--INSERT INTO HOADON (MAHD, MABN, MANV, MAPK, MATT, THANHTIENHD)
--VALUES
--('HD011','BN011','NV006','PK001','TT001', 130000),
--('HD012','BN012','NV007','PK002','TT002', 300000),
--('HD013','BN013','NV008','PK003','TT003', 320000),
--('HD014','BN014','NV009','PK004','TT004', 130000),
--('HD015','BN015','NV010','PK005','TT005', 400000),
--('HD016','BN016','NV011','PK006','TT006', 90000),
--('HD017','BN017','NV012','PK007','TT007', 190000),
--('HD018','BN018','NV013','PK008','TT008', 600000),
--('HD019','BN019','NV014','PK009','TT009', 210000),
--('HD020','BN020','NV015','PK010','TT010', 120000);
--GO  

CREATE TABLE PHIEUHENLICHKHAM
( 
    MADK VARCHAR(20) NOT NULL PRIMARY KEY,
    MABN VARCHAR(20),  
    MABS VARCHAR(20), 
    MADONVI VARCHAR(20),
	TRIEUCHUNG NVARCHAR(255),
    NGAYGIOKHAM DATETIME, 
    NGAYGIODK DATETIME2 DEFAULT SYSDATETIME(),
    TRANGTHAI NVARCHAR(50) DEFAULT N'Chưa tiếp nhận' 
        CHECK (TRANGTHAI IN (N'Chưa tiếp nhận', N'Đã tiếp nhận', N'Đã hủy')),

    FOREIGN KEY (MABN) REFERENCES BENHNHAN(MABN),
    FOREIGN KEY (MABS) REFERENCES BACSI(MABS),
    FOREIGN KEY (MADONVI) REFERENCES DONVI(MADONVI)
);
GO
INSERT INTO PHIEUHENLICHKHAM (MADK, MABN, MABS, MADONVI,TRIEUCHUNG, TRANGTHAI)
VALUES
('DK001','BN011','BS004','DVI008',N'Đau đầu',N'Chưa tiếp nhận'),
('DK002','BN012','BS005','DVI009',N'Đau tai',N'Đã tiếp nhận'),
('DK003','BN013','BS006','DVI010',N'Đau mắt',N'Chưa tiếp nhận'),
('DK004','BN014','BS005','DVI009',N'Đau bụng',N'Chưa tiếp nhận'),
('DK005','BN015','BS006','DVI010',N'Sổ mũi',N'Chưa tiếp nhận'),
('DK006','BN016','BS007','DVI011',N'Sốt',N'Chưa tiếp nhận'),
('DK007','BN017','BS009','DVI013',N'Đau cơ',N'Chưa tiếp nhận'),
('DK008','BN018','BS011','DVI015',N'Đau họng',N'Chưa tiếp nhận'),
('DK009','BN019','BS012','DVI016',N'Đau răng',N'Đã hủy'),
('DK010','BN020','BS013','DVI017',N'Đau chân',N'Chưa tiếp nhận');

GO
CREATE TABLE CA_LAMVIEC (
    MACA VARCHAR(10) PRIMARY KEY,
    TENCA NVARCHAR(20),
    GIOBATDAU TIME,
    GIOKETTHUC TIME
);
GO

INSERT INTO CA_LAMVIEC (MACA, TENCA, GIOBATDAU, GIOKETTHUC)
VALUES
('SANG', N'Ca sáng', '07:00', '11:00'),
('CHIEU', N'Ca chiều', '13:00', '17:00')
GO
CREATE TABLE BANGNGHIPHEP (
    MANGHIPHEP VARCHAR(20) PRIMARY KEY,
    MABS VARCHAR(20),
	MANV VARCHAR(20),
    NGAYBATDAU DATE,
    NGAYKETTHUC DATE,
    LYDO NVARCHAR(255),
    TRANGTHAI NVARCHAR(50) DEFAULT N'Chờ duyệt'
        CHECK (TRANGTHAI IN (N'Chờ duyệt', N'Đã duyệt', N'Từ chối')),
		    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV),
    FOREIGN KEY (MABS) REFERENCES BACSI(MABS)
);
GO


GO

CREATE TABLE BANGPHANCONG (
    MAPC VARCHAR(20) PRIMARY KEY,                  -- Mã phân công
    MABS VARCHAR(20) NULL,                         -- Mã bác sĩ
    MANV VARCHAR(20) NULL,                         -- Mã nhân viên hỗ trợ
    MAPHONG VARCHAR(20) NOT NULL,                  -- Mã phòng khám
    NGAYLAM DATE NOT NULL,                         -- Ngày làm việc
    MACA VARCHAR(10) NOT NULL,                     -- Mã ca làm
    TRANGTHAI NVARCHAR(50) DEFAULT N'Đang làm'     -- Trạng thái phân công
        CHECK (TRANGTHAI IN (N'Đang làm', N'Nghỉ', N'Thay ca')),
    NGUOITHAY VARCHAR(20) NULL,                    -- Người thay thế (bác sĩ)
    GHI_CHU NVARCHAR(255),                         -- Ghi chú thêm

    -- Khóa ngoại
    FOREIGN KEY (MABS) REFERENCES BACSI(MABS),
    FOREIGN KEY (MANV) REFERENCES NHANVIEN(MANV),
    FOREIGN KEY (MAPHONG) REFERENCES PHONGKHAM(MAPHONG),
    FOREIGN KEY (MACA) REFERENCES CA_LAMVIEC(MACA),
    FOREIGN KEY (NGUOITHAY) REFERENCES BACSI(MABS)
);
GO



-- BẢNG MỨC BẢO HIỂM CHI TRẢ
CREATE TABLE MUCBHYT (
    MAMUC VARCHAR(10) PRIMARY KEY,         -- Mã mức bảo hiểm
    TENMUC NVARCHAR(100),                  -- Tên mức bảo hiểm (ví dụ: Hộ nghèo, Sinh viên, Lao động)
    TILECHIETKHAU DECIMAL(5,2),            -- Tỷ lệ chi trả của bảo hiểm (vd: 80, 95, 100)
    GHICHU NVARCHAR(200)                   -- Ghi chú thêm nếu cần
);
GO
INSERT INTO MUCBHYT (MAMUC, TENMUC, TILECHIETKHAU, GHICHU)
VALUES
('MBH001', N'BHYT Đúng tuyến', 100.00, N'Bảo hiểm chi trả toàn bộ chi phí khám chữa bệnh'),
('MBH002', N'BHYT Trái tuyến', 80.00, N'Bảo hiểm chi trả 80% chi phí khám chữa bệnh')
GO




--CREATE TABLE MUCBHYT (
--    MAMUC VARCHAR(10) PRIMARY KEY DEFAULT 'MBH001',
--    SOPHANTRAM DECIMAL(5,2) DEFAULT 80.00
--);
--GO

---- Chỉ một mức mặc định:
--INSERT INTO MUCBHYT (MAMUC, SOPHANTRAM)
--VALUES ('MBH001', 80.00);
--GO

--CREATE PROCEDURE sp_TinhTienHoaDon
--    @MaBN VARCHAR(20)
--AS
--BEGIN
--    SET NOCOUNT ON;

--    DECLARE @CoBHYT BIT;
--    DECLARE @TiLe DECIMAL(5,2);
--    DECLARE @TongTienPhieu MONEY = 0;
--    DECLARE @TongTienToa MONEY = 0;
--    DECLARE @TongTienCuoi MONEY = 0;

--    -- Kiểm tra bệnh nhân có thẻ BHYT không
--    SELECT @CoBHYT = CASE WHEN THEBHYT IS NOT NULL AND LTRIM(RTRIM(THEBHYT)) <> '' THEN 1 ELSE 0 END
--    FROM BENHNHAN
--    WHERE MABN = @MaBN;

--    -- Lấy phần trăm BHYT (mặc định 80%)
--    SELECT TOP 1 @TiLe = ISNULL(SOPHANTRAM, 80.00) FROM MUCBHYT;

--    -- Tính tổng tiền phiếu chỉ định
--    SELECT @TongTienPhieu = ISNULL(SUM(THANHTIENCD), 0)
--    FROM PHIEUCHIDINH PCD
--    INNER JOIN PHIEUKHAMBENH PK ON PCD.MAPK = PK.MAPK
--    WHERE PK.MABN = @MaBN AND PCD.TRANGTHAI = N'Chưa thanh toán';
--Phieu + @TongTienToa) * (1 - @TiLe / 100);
--    ELSE
--        SET @TongTienCuoi = @Tong
--    -- Tính tổng tiền toa thuốc
--    SELECT @TongTienToa = ISNULL(SUM(THANHTIENTT), 0)
--    FROM TOATHUOC TT
--    INNER JOIN PHIEUKHAMBENH PK ON TT.MAPK = PK.MAPK
--    WHERE PK.MABN = @MaBN AND TT.TRANGTHAI = N'Chưa thanh toán';

--    -- Tổng tiền cuối cùng
--    IF @CoBHYT = 1
--        SET @TongTienCuoi = (@TongTienTienPhieu + @TongTienToa;

--    SELECT 
--        @TongTienPhieu AS TongPhieuChiDinh,
--        @TongTienToa AS TongToaThuoc,
--        @TiLe AS TyLeBHYT,
--        @CoBHYT AS CoBHYT,
--        @TongTienCuoi AS TongTienThanhToan;
--END;
--GO

SELECT SYSDATETIMEOFFSET() AS WithOffset;

SELECT * FROM BANGPHANCONG

SELECT * FROM DONVI