CREATE DATABASE QLVanDongVien;
GO
USE QLVanDongVien;
GO
CREATE TABLE VanDongVien (
    MaVDV nvarchar(10) NOT NULL PRIMARY KEY,
    TenVDV nvarchar(100) NOT NULL,
    GioiTinh bit NOT NULL,
    QuocGia nvarchar(50) NOT NULL
);
CREATE TABLE NoiDungThiDau (
    MaNoiDung int IDENTITY(1,1) PRIMARY KEY,
    TenNoiDung nvarchar(100) NOT NULL,
    MonThi nvarchar(50) NULL
);
CREATE TABLE HuyChuong (
    MaHuyChuong int IDENTITY(1,1) PRIMARY KEY,
    MaVDV nvarchar(10) NOT NULL REFERENCES VanDongVien(MaVDV),
    MaNoiDung int NOT NULL REFERENCES NoiDungThiDau(MaNoiDung),
    LoaiHuyChuong nvarchar(20) NULL,
    UNIQUE (MaVDV, MaNoiDung)
);
