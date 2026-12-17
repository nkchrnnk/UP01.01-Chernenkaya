-- ===================================================================
-- ObuvDB database (Obuv Shop) — structure and data
-- DB: Microsoft SQL Server (T-SQL), 3NF
-- Tables renamed from Shoe1 schema for ObuvShop project
-- ===================================================================

USE master;
GO

IF DB_ID(N'ObuvDB') IS NOT NULL
BEGIN
    ALTER DATABASE [ObuvDB] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [ObuvDB];
END
GO

CREATE DATABASE [ObuvDB] COLLATE Cyrillic_General_CI_AS;
GO

USE [ObuvDB];
GO

-- ============================
-- Roles table
-- ============================
CREATE TABLE [dbo].[Roles] (
    [RoleId] INT IDENTITY(1,1) NOT NULL,
    [RoleName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_Roles] PRIMARY KEY ([RoleId]),
    CONSTRAINT [UQ_Roles_RoleName] UNIQUE ([RoleName])
);
GO

-- ============================
-- Users table
-- ============================
CREATE TABLE [dbo].[Users] (
    [UserId] INT IDENTITY(1,1) NOT NULL,
    [RoleId] INT NOT NULL,
    [LastName] NVARCHAR(100) NOT NULL,
    [FirstName] NVARCHAR(100) NOT NULL,
    [MiddleName] NVARCHAR(100) NULL,
    [Email] NVARCHAR(150) NOT NULL,
    [Password] NVARCHAR(255) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([UserId]),
    CONSTRAINT [UQ_Users_Email] UNIQUE ([Email]),
    CONSTRAINT [FK_Users_Roles] FOREIGN KEY ([RoleId]) REFERENCES [dbo].[Roles] ([RoleId])
);
GO

-- ============================
-- Units table
-- ============================
CREATE TABLE [dbo].[Units] (
    [UnitId] INT IDENTITY(1,1) NOT NULL,
    [UnitTitle] NVARCHAR(20) NOT NULL,
    CONSTRAINT [PK_Units] PRIMARY KEY ([UnitId]),
    CONSTRAINT [UQ_Units_UnitTitle] UNIQUE ([UnitTitle])
);
GO

-- ============================
-- Suppliers table
-- ============================
CREATE TABLE [dbo].[Suppliers] (
    [SupplierId] INT IDENTITY(1,1) NOT NULL,
    [SupplierName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Suppliers] PRIMARY KEY ([SupplierId]),
    CONSTRAINT [UQ_Suppliers_SupplierName] UNIQUE ([SupplierName])
);
GO

-- ============================
-- Brands table
-- ============================
CREATE TABLE [dbo].[Brands] (
    [BrandId] INT IDENTITY(1,1) NOT NULL,
    [BrandName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Brands] PRIMARY KEY ([BrandId]),
    CONSTRAINT [UQ_Brands_BrandName] UNIQUE ([BrandName])
);
GO

-- ============================
-- Categories table
-- ============================
CREATE TABLE [dbo].[Categories] (
    [CategoryId] INT IDENTITY(1,1) NOT NULL,
    [CategoryName] NVARCHAR(100) NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId]),
    CONSTRAINT [UQ_Categories_CategoryName] UNIQUE ([CategoryName])
);
GO

-- ============================
-- Sizes table
-- ============================
CREATE TABLE [dbo].[Sizes] (
    [SizeId] INT IDENTITY(1,1) NOT NULL,
    [SizeValue] DECIMAL(4,1) NOT NULL,
    CONSTRAINT [PK_Sizes] PRIMARY KEY ([SizeId]),
    CONSTRAINT [UQ_Sizes_SizeValue] UNIQUE ([SizeValue]),
    CONSTRAINT [CK_Sizes_SizeValue] CHECK ([SizeValue] > 0)
);
GO

-- ============================
-- Products table
-- ============================
CREATE TABLE [dbo].[Products] (
    [ProductId] INT IDENTITY(1,1) NOT NULL,
    [Article] NVARCHAR(20) NOT NULL,
    [Title] NVARCHAR(100) NOT NULL,
    [UnitId] INT NOT NULL,
    [Price] DECIMAL(10,2) NOT NULL,
    [SupplierId] INT NOT NULL,
    [BrandId] INT NOT NULL,
    [CategoryId] INT NOT NULL,
    [Discount] TINYINT NOT NULL CONSTRAINT [DF_Products_Discount] DEFAULT (0),
    [Description] NVARCHAR(1000) NULL,
    [ImagePath] NVARCHAR(255) NULL,
    CONSTRAINT [PK_Products] PRIMARY KEY ([ProductId]),
    CONSTRAINT [UQ_Products_Article] UNIQUE ([Article]),
    CONSTRAINT [CK_Products_Price] CHECK ([Price] >= 0),
    CONSTRAINT [CK_Products_Discount] CHECK ([Discount] BETWEEN 0 AND 100),
    CONSTRAINT [FK_Products_Units] FOREIGN KEY ([UnitId]) REFERENCES [dbo].[Units] ([UnitId]),
    CONSTRAINT [FK_Products_Suppliers] FOREIGN KEY ([SupplierId]) REFERENCES [dbo].[Suppliers] ([SupplierId]),
    CONSTRAINT [FK_Products_Brands] FOREIGN KEY ([BrandId]) REFERENCES [dbo].[Brands] ([BrandId]),
    CONSTRAINT [FK_Products_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[Categories] ([CategoryId])
);
GO

-- ============================
-- StockBalances table
-- ============================
CREATE TABLE [dbo].[StockBalances] (
    [BalanceId] INT IDENTITY(1,1) NOT NULL,
    [ProductId] INT NOT NULL,
    [SizeId] INT NOT NULL,
    [Quantity] INT NOT NULL CONSTRAINT [DF_StockBalances_Quantity] DEFAULT (0),
    CONSTRAINT [PK_StockBalances] PRIMARY KEY ([BalanceId]),
    CONSTRAINT [UQ_StockBalances_Product_Size] UNIQUE ([ProductId], [SizeId]),
    CONSTRAINT [CK_StockBalances_Quantity] CHECK ([Quantity] >= 0),
    CONSTRAINT [FK_StockBalances_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId]) ON DELETE CASCADE,
    CONSTRAINT [FK_StockBalances_Sizes] FOREIGN KEY ([SizeId]) REFERENCES [dbo].[Sizes] ([SizeId])
);
GO

-- ============================
-- PickupPoints table
-- ============================
CREATE TABLE [dbo].[PickupPoints] (
    [PointId] INT IDENTITY(1,1) NOT NULL,
    [ZipCode] CHAR(6) NOT NULL,
    [CityName] NVARCHAR(100) NOT NULL,
    [StreetName] NVARCHAR(150) NOT NULL,
    [HouseNumber] NVARCHAR(20) NULL,
    CONSTRAINT [PK_PickupPoints] PRIMARY KEY ([PointId]),
    CONSTRAINT [CK_PickupPoints_ZipCode] CHECK ([ZipCode] LIKE '[0-9][0-9][0-9][0-9][0-9][0-9]')
);
GO

-- ============================
-- OrderStatuses table
-- ============================
CREATE TABLE [dbo].[OrderStatuses] (
    [StatusId] INT IDENTITY(1,1) NOT NULL,
    [StatusName] NVARCHAR(50) NOT NULL,
    CONSTRAINT [PK_OrderStatuses] PRIMARY KEY ([StatusId]),
    CONSTRAINT [UQ_OrderStatuses_StatusName] UNIQUE ([StatusName])
);
GO

-- ============================
-- Orders table
-- ============================
CREATE TABLE [dbo].[Orders] (
    [OrderId] INT IDENTITY(1,1) NOT NULL,
    [OrderNumber] INT NOT NULL,
    [UserId] INT NOT NULL,
    [PointId] INT NOT NULL,
    [StatusId] INT NOT NULL,
    [OrderDate] DATE NOT NULL,
    [IssueDate] DATE NOT NULL,
    [PickupCode] INT NOT NULL,
    CONSTRAINT [PK_Orders] PRIMARY KEY ([OrderId]),
    CONSTRAINT [UQ_Orders_OrderNumber] UNIQUE ([OrderNumber]),
    CONSTRAINT [CK_Orders_Dates] CHECK ([IssueDate] >= [OrderDate]),
    CONSTRAINT [FK_Orders_Users] FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId]),
    CONSTRAINT [FK_Orders_PickupPoints] FOREIGN KEY ([PointId]) REFERENCES [dbo].[PickupPoints] ([PointId]),
    CONSTRAINT [FK_Orders_OrderStatuses] FOREIGN KEY ([StatusId]) REFERENCES [dbo].[OrderStatuses] ([StatusId])
);
GO

-- ============================
-- OrderLines table
-- ============================
CREATE TABLE [dbo].[OrderLines] (
    [OrderLineId] INT IDENTITY(1,1) NOT NULL,
    [OrderId] INT NOT NULL,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL CONSTRAINT [DF_OrderLines_Quantity] DEFAULT (1),
    CONSTRAINT [PK_OrderLines] PRIMARY KEY ([OrderLineId]),
    CONSTRAINT [UQ_OrderLines_Order_Product] UNIQUE ([OrderId], [ProductId]),
    CONSTRAINT [CK_OrderLines_Quantity] CHECK ([Quantity] > 0),
    CONSTRAINT [FK_OrderLines_Orders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders] ([OrderId]) ON DELETE CASCADE,
    CONSTRAINT [FK_OrderLines_Products] FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Products] ([ProductId])
);
GO

-- ============================ DATA INSERTION ============================

BEGIN TRANSACTION;

-- ============================
-- Insert Roles
-- ============================
SET IDENTITY_INSERT [dbo].[Roles] ON;
INSERT INTO [dbo].[Roles] ([RoleId], [RoleName]) VALUES
    (1, N'Администратор'),
    (2, N'Менеджер'),
    (3, N'Авторизованный клиент');
SET IDENTITY_INSERT [dbo].[Roles] OFF;

-- ============================
-- Insert Users
-- ============================
SET IDENTITY_INSERT [dbo].[Users] ON;
INSERT INTO [dbo].[Users] ([UserId], [RoleId], [LastName], [FirstName], [MiddleName], [Email], [Password]) VALUES
    (1, 1, N'Никифорова', N'Весения', N'Николаевна', N'94d5ous@gmail.com', N'uzWC67'),
    (2, 1, N'Сазонов', N'Руслан', N'Германович', N'uth4iz@mail.com', N'2L6KZG'),
    (3, 1, N'Одинцов', N'Серафим', N'Артемович', N'yzls62@outlook.com', N'JlFRCZ'),
    (4, 2, N'Степанов', N'Михаил', N'Артемович', N'1diph5e@tutanota.com', N'8ntwUp'),
    (5, 2, N'Ворсин', N'Петр', N'Евгеньевич', N'tjde7c@yahoo.com', N'YOyhfR'),
    (6, 2, N'Старикова', N'Елена', N'Павловна', N'wpmrc3do@tutanota.com', N'RSbvHv'),
    (7, 3, N'Михайлюк', N'Анна', N'Вячеславовна', N'5d4zbu@tutanota.com', N'rwVDh9'),
    (8, 3, N'Ситдикова', N'Елена', N'Анатольевна', N'ptec8ym@yahoo.com', N'LdNyos'),
    (9, 3, N'Ворсин', N'Петр', N'Евгеньевич', N'1qz4kw@mail.com', N'gynQMT'),
    (10, 3, N'Старикова', N'Елена', N'Павловна', N'4np6se@mail.com', N'AtnDjr'),
    (11, 3, N'Тестовый', N'Клиент', NULL, N'user', N'user123'),
    (12, 2, N'Тестовый', N'Менеджер', NULL, N'manager', N'manager123'),
    (13, 1, N'Тестовый', N'Администратор', NULL, N'admin', N'admin123');
SET IDENTITY_INSERT [dbo].[Users] OFF;

-- ============================
-- Insert Units
-- ============================
SET IDENTITY_INSERT [dbo].[Units] ON;
INSERT INTO [dbo].[Units] ([UnitId], [UnitTitle]) VALUES
    (1, N'шт.');
SET IDENTITY_INSERT [dbo].[Units] OFF;

-- ============================
-- Insert Suppliers
-- ============================
SET IDENTITY_INSERT [dbo].[Suppliers] ON;
INSERT INTO [dbo].[Suppliers] ([SupplierId], [SupplierName]) VALUES
    (1, N'Kari'),
    (2, N'Obuv' dlya vas');
SET IDENTITY_INSERT [dbo].[Suppliers] OFF;

-- ============================
-- Insert Brands
-- ============================
SET IDENTITY_INSERT [dbo].[Brands] ON;
INSERT INTO [dbo].[Brands] ([BrandId], [BrandName]) VALUES
    (1, N'Kari'),
    (2, N'Marco Tozzi'),
    (3, N'Ross'),
    (4, n'Rieker'),
    (5, n'Alessio Nesca'),
    (6, n'CROSBY');
SET IDENTITY_INSERT [dbo].[Brands] OFF;

-- ============================
-- Insert Categories
-- ============================
SET IDENTITY_INSERT [dbo].[Categories] ON;
INSERT INTO [dbo].[Categories] ([CategoryId], [CategoryName]) VALUES
    (1, N'Zhenskaya obuv''),
    (2, N'Muzhskaya obuv'');
SET IDENTITY_INSERT [dbo].[Categories] OFF;

-- ============================
-- Insert Sizes
-- ============================
SET IDENTITY_INSERT [dbo].[Sizes] ON;
INSERT INTO [dbo].[Sizes] ([SizeId], [SizeValue]) VALUES
    (1, 36.0),
    (2, 36.5),
    (3, 37.0),
    (4, 37.5),
    (5, 38.0),
    (6, 38.5),
    (7, 39.0),
    (8, 39.5),
    (9, 40.0),
    (10, 40.5),
    (11, 41.0),
    (12, 41.5),
    (13, 42.0),
    (14, 42.5),
    (15, 43.0),
    (16, 43.5),
    (17, 44.0),
    (18, 44.5),
    (19, 45.0);
SET IDENTITY_INSERT [dbo].[Sizes] OFF;

-- ============================
-- Insert Products (FootwearCatalog data adapted)
-- ============================
SET IDENTITY_INSERT [dbo].[Products] ON;
INSERT INTO [dbo].[Products] ([ProductId], [Article], [Title], [UnitId], [Price], [SupplierId], [BrandId], [CategoryId], [Discount], [Description], [ImagePath]) VALUES
    (1, N'А112Т4', N'Ботинки', 1, 4990.0, 1, 1, 1, 3, N'Zhenskie Botinki demi-sezonnye kari', N'1.png'),
    (2, N'F635R4', N'Ботинки', 1, 3244.0, 2, 2, 1, 2, N'Botinki Marco Tozzi zhenskie demi-sezonnye, razmer 39, tsvet bezhevy', N'2.png'),
    (3, N'H782T5', N'Туфли', 1, 4499.0, 1, 1, 2, 4, N'Tufli kari muzhskie klassika MYZ21AW-450A, razmer 43, tsvet: cherniy', N'3.png'),
    (4, N'G783F5', N'Ботинки', 1, 5900.0, 1, 3, 2, 2, N'Muzhskie botini Ross-Obuv' koshnayi s naturnym mehom', N'4.png'),
    (5, N'J384T6', N'Ботинки', 1, 3800.0, 2, 4, 2, 2, n'B3430/14 Polubotinki muzhskie Rieker', N'5.png'),
    (6, N'D572U8', N'Krossovki', 1, 4100.0, 2, 3, 2, 3, N'129615-4 Krossovki muzhskie', N'6.png'),
    (7, N'F572H7', N'Туфли', 1, 2700.0, 1, 2, 1, 2, N'Tufli Marco Tozzi zhenskiye letnie, razmer 39, tsvet cherniy', N'7.png'),
    (8, N'D329H3', N'Polubotinki', 1, 1890.0, 2, 5, 1, 4, N'Polubotinki Alessio Nesca zhenskie 3-30797-47, razmer 37, tsvet: bordoviy', N'8.png'),
    (9, N'B320R5', N'Туфли', 1, 4300.0, 1, 4, 1, 2, N'Tufli Rieker zhenskie demi-sezonnye, razmer 41, tsvet korichnevyi', N'9.jpg'),
    (10, N'G432E4', N'Туфли', 1, 2800.0, 1, 1, 1, 3, N'Tufli kari zhenskie TR-YR-413017, razmer 37, tsvet: cherniy', N'10.jpg'),
    (11, N'S213E3', N'Polubotinki', 1, 2156.0, 2, 6, 2, 3, N'407700/01-01 Polubotinki muzhskie CROSBY', NULL),
    (12, N'E482R4', N'Polubotinki', 1, 1800.0, 1, 1, 1, 2, N'Polubotinki kari zhenskie MYZ20S-149, razmer 41, tsvet: cherniy', NULL),
    (13, N'S634B5', N'Kedy', 1, 5500.0, 2, 6, 2, 3, N'Kedy Caprice muzhskie demi-sezonnye, razmer 42, tsvet cherniy', NULL),
    (14, N'K345R4', N'Polubotinki', 1, 2100.0, 2, 6, 2, 2, N'407700/01-02 Polubotinki muzhskie CROSBY', NULL),
    (15, N'O754F4', N'Туфли', 1, 5400.0, 2, 4, 1, 4, N'Tufli zhenskie demi-sezonnye Rieker artikl 55073-68/37', NULL),
    (16, N'G531F4', N'Ботинки', 1, 6600.0, 1, 1, 1, 12, N'Botinki zhenskie zimniye ROMER art. 893167-01 Cherniy', NULL),
    (17, N'J542F5', N'Tapochki', 1, 500.0, 1, 1, 2, 13, N'Tapochki muzhskie Art.70701-55-67sin r.41', NULL),
    (18, N'B431R5', N'Ботинки', 1, 2700.0, 2, 4, 2, 2, N'Muzhskie kozhanye botinki/muzhskie botinki', NULL),
    (19, N'P764G4', N'Туфли', 1, 6800.0, 1, 6, 1, 15, N'Tufli zhenskie, ARGO, razmer 38', N'11.png'),
    (20, N'C436G5', N'Ботинки', 1, 10200.0, 1, 5, 1, 15, N'Botinki zhenskie, ARGO, razmer 40', NULL),
    (21, N'F427R5', N'Ботинки', 1, 11800.0, 2, 4, 1, 15, N'Botinki na molniye s dekorativnoy privazkoy FRAU', NULL),
    (22, N'N457T5', N'Polubotinki', 1, 4600.0, 1, 6, 1, 3, N'Polubotinki Ботинki cherniye zimniye, mekh', NULL),
    (23, N'D364R4', N'Туфли', 1, 12400.0, 1, 1, 1, 16, N'Tufli Luiza Belly zhenskie Kate-lazo chernye iz naturnoy zamshi', NULL),
    (24, N'S326R5', N'Tapochki', 1, 9900.0, 2, 6, 2, 17, N'Muzhskie kozhanye tapochki "Profil S.Dali"', NULL),
    (25, N'L754R4', N'Polubotinki', 1, 1700.0, 1, 1, 1, 2, N'Polubotinki kari zhenskie WB2020SS-26, razmer 38, tsvet: cherniy', NULL),
    (26, N'M542T5', N'Krossovki', 1, 2800.0, 2, 4, 2, 18, N'Krossovki muzhskie TOFA', NULL),
    (27, N'D268G5', N'Туфли', 1, 4399.0, 2, 4, 1, 3, N'Tufli Rieker zhenskie demi-sezonnye, razmer 36, tsvet korichnevyi', NULL),
    (28, N'T324F5', N'Saпоги', 1, 4699.0, 1, 6, 1, 2, N'Saпigi zamsha Tsvet: siniy', N'12.png'),
    (29, N'K358H6', N'Tapochki', 1, 599.0, 1, 4, 2, 20, N'Tapochki muzhcine syn r.41', NULL),
    (30, N'H535R5', N'Botinki', 1, 2300.0, 2, 4, 1, 2, N'Zhenskiye Botinki demi-sezonnye');
SET IDENTITY_INSERT [dbo].[Products] OFF;

-- ============================
-- Insert StockBalances (WarehouseBalances data adapted)
-- ============================
SET IDENTITY_INSERT [dbo].[StockBalances] ON;
INSERT INTO [dbo].[StockBalances] ([BalanceId], [ProductId], [SizeId], [Quantity]) VALUES
    (1, 1, 3, 2),
    (2, 1, 5, 4),
    (3, 1, 1, 10),
    (4, 1, 2, 5),
    (5, 2, 5, 5),
    (6, 2, 7, 8),
    (7, 2, 3, 5),
    (8, 2, 4, 5),
    (9, 3, 13, 2),
    (10, 3, 15, 3),
    (11, 3, 9, 5),
    (12, 3, 17, 5),
    (13, 4, 11, 3),
    (14, 4, 13, 5),
    (15, 4, 14, 5),
    (16, 4, 19, 5),
    (17, 5, 13, 6),
    (18, 5, 15, 10),
    (19, 5, 17, 5),
    (20, 5, 19, 10),
    (21, 6, 11, 2),
    (22, 6, 17, 4),
    (23, 6, 9, 5),
    (24, 6, 14, 10),
    (25, 7, 5, 6),
    (26, 7, 7, 8),
    (27, 7, 6, 5),
    (28, 7, 8, 5),
    (29, 8, 3, 4),
    (30, 8, 2, 5),
    (31, 8, 7, 10),
    (32, 9, 9, 2),
    (33, 9, 11, 4),
    (34, 9, 2, 10),
    (35, 9, 6, 10),
    (36, 10, 3, 10),
    (37, 10, 5, 5),
    (38, 10, 1, 5),
    (39, 10, 10, 10),
    (40, 11, 11, 3),
    (41, 11, 13, 3),
    (42, 11, 10, 10),
    (43, 11, 15, 5),
    (44, 12, 9, 6),
    (45, 12, 11, 8),
    (46, 12, 1, 5),
    (47, 12, 2, 10),
    (48, 13, 13, 0),
    (49, 13, 10, 5),
    (50, 13, 12, 10),
    (51, 14, 15, 3),
    (52, 14, 13, 10),
    (53, 14, 17, 5),
    (54, 15, 3, 9),
    (55, 15, 5, 9),
    (56, 15, 8, 5),
    (57, 15, 11, 10),
    (58, 16, 5, 4),
    (59, 16, 7, 5),
    (60, 16, 2, 5),
    (61, 16, 3, 5),
    (62, 17, 11, 0),
    (63, 17, 16, 10),
    (64, 17, 17, 5),
    (65, 18, 13, 5),
    (66, 18, 9, 5),
    (67, 18, 15, 5),
    (68, 19, 5, 10),
    (69, 19, 7, 5),
    (70, 19, 8, 10),
    (71, 19, 9, 5),
    (72, 20, 7, 4),
    (73, 20, 9, 5),
    (74, 20, 4, 5),
    (75, 20, 6, 10),
    (76, 21, 3, 5),
    (77, 21, 5, 6),
    (78, 21, 9, 5),
    (79, 21, 10, 10),
    (80, 22, 5, 6),
    (81, 22, 7, 7),
    (82, 22, 3, 10),
    (83, 22, 4, 10),
    (84, 23, 3, 5),
    (85, 23, 8, 10),
    (86, 23, 11, 5),
    (87, 24, 13, 7),
    (88, 24, 15, 8),
    (89, 24, 11, 5),
    (90, 24, 18, 5),
    (91, 25, 5, 7),
    (92, 25, 2, 5),
    (93, 25, 3, 10),
    (94, 26, 13, 3),
    (95, 26, 10, 10),
    (96, 26, 19, 10),
    (97, 27, 1, 6),
    (98, 27, 3, 6),
    (99, 27, 7, 5),
    (100, 27, 10, 5),
    (101, 28, 5, 5),
    (102, 28, 6, 10),
    (103, 28, 10, 5),
    (104, 29, 11, 2),
    (105, 29, 14, 5),
    (106, 29, 16, 10),
    (107, 30, 3, 3),
    (108, 30, 5, 4),
    (109, 30, 1, 5),
    (110, 30, 7, 5);
SET IDENTITY_INSERT [dbo].[StockBalances] OFF;

-- ============================
-- Insert PickupPoints
-- ============================
SET IDENTITY_INSERT [dbo].[PickupPoints] ON;
INSERT INTO [dbo].[PickupPoints] ([PointId], [ZipCode], [CityName], [StreetName], [HouseNumber]) VALUES
    (1, N'420151', N'Lesnoy', N'ul. Vishneva', N'32'),
    (2, N'125061', N'Lesnoy', N'ul. Podgornaya', N'8'),
    (3, N'630370', N'Lesnoy', N'ul. Shosseynaya', N'24'),
    (4, N'400562', N'Lesnoy', N'ul. Zelenaya', N'32'),
    (5, N'614510', N'Lesnoy', N'ul. Makarova', N'47'),
    (6, N'410542', N'Lesnoy', N'ul. Svetlaya', N'46'),
    (7, N'620839', N'Lesnoy', N'ul. Tsvetnaya', N'8'),
    (8, N'443890', N'Lesnoy', N'ul. Kommunisticheskaya', N'1'),
    (9, N'603379', N'Lesnoy', N'ul. Sportivnaya', N'46'),
    (10, N'603721', N'Lesnoy', N'ul. Gogoly', N'41'),
    (11, N'410172', N'Lesnoy', N'ul. Severnaya', N'13'),
    (12, N'614611', N'Lesnoy', N'ul. Molodezhnaya', N'50'),
    (13, N'454311', N'Lesnoy', N'ul. Novaya', N'19'),
    (14, N'660007', N'Lesnoy', N'ul. Oktyabrskaya', N'19'),
    (15, N'603036', N'Lesnoy', N'ul. Sadovaya', N'4'),
    (16, N'394060', N'Lesnoy', N'ul. Frunze', N'43'),
    (17, N'410661', N'Lesnoy', N'ul. Shkolnaya', N'50'),
    (18, N'625590', N'Lesnoy', N'ul. Kommunisticheskaya', N'20'),
    (19, N'625683', N'Lesnoy', N'ul. 8 Marta', NULL),
    (20, N'450983', N'Lesnoy', N'ul. Komsomolskaya', N'26'),
    (21, N'394782', N'Lesnoy', N'ul. Chekhova', N'3'),
    (22, N'603002', N'Lesnoy', N'ul. Dzerzhinskogo', N'28'),
    (23, N'450558', N'Lesnoy', N'ul. Naberezhnaya', N'30'),
    (24, N'344288', N'Lesnoy', N'ul. Chekhova', N'1'),
    (25, N'614164', N'Lesnoy', N'ul. Stepnaya', N'30'),
    (26, N'394242', N'Lesnoy', N'ul. Kommunisticheskaya', N'43'),
    (27, N'660540', N'Lesnoy', N'ul. Solnechnaya', N'25'),
    (28, N'125837', N'Lesnoy', N'ul. Shosseynaya', N'40'),
    (29, N'125703', N'Lesnoy', N'ul. Partizanskaya', N'49'),
    (30, N'625283', N'Lesnoy', Nul. Pobedy', N'46'),
    (31, N'614753', N'Lesnoy', Nul. Polevaya', N'35'),
    (32, N'426030', N'Lesnoy', Nul. Makarova', N'44'),
    (33, N'450375', N'Lesnoy', Nul. Klubnaya', N'44'),
    (34, N'625560', N'Lesnoy', Nul. Nekrasova', N'12'),
    (35, N'630201', N'Lesnoy', Nul. Komsomolskaya', N'17'),
    (36, N'190949', N'Lesnoy', Nul. Michurina', N'26');
SET IDENTITY_INSERT [dbo].[PickupPoints] OFF;

-- ============================
-- Insert OrderStatuses
-- ============================
SET IDENTITY_INSERT [dbo].[OrderStatuses] ON;
INSERT INTO [dbo].[OrderStatuses] ([StatusId], [StatusName]) VALUES
    (1, N'Zakryl'),
    (2, N'Noviy');
SET IDENTITY_INSERT [dbo].[OrderStatuses] OFF;

-- ============================
-- Insert Orders (CustomerOrders data adapted)
-- ============================
SET IDENTITY_INSERT [dbo].[Orders] ON;
INSERT INTO [dbo].[Orders] ([OrderId], [OrderNumber], [UserId], [PointId], [StatusId], [OrderDate], [IssueDate], [PickupCode]) VALUES
    (1, 1, 4, 1, 1, N'2025-02-27', N'2025-04-20', 901),
    (2, 2, 1, 11, 1, N'2022-09-28', N'2025-04-21', 902),
    (3, 3, 2, 2, 1, N'2025-03-21', N'2025-04-22', 903),
    (4, 4, 3, 11, 1, N'2025-02-20', N'2025-04-23', 904),
    (5, 5, 4, 2, 1, N'2025-03-17', N'2025-04-24', 905),
    (6, 6, 1, 15, 1, N'2025-03-01', N'2025-04-25', 906),
    (7, 7, 2, 3, 1, N'2025-02-28', N'2025-04-26', 907),
    (8, 8, 3, 19, 2, N'2025-03-31', N'2025-04-27', 908),
    (9, 9, 4, 5, 2, N'2025-04-02', N'2025-04-28', 909);
SET IDENTITY_INSERT [dbo].[Orders] OFF;

-- ============================
-- Insert OrderLines (OrderProducts data adapted)
-- ============================
SET IDENTITY_INSERT [dbo].[OrderLines] ON;
INSERT INTO [dbo].[OrderLines] ([OrderLineId], [OrderId], [ProductId], [Quantity]) VALUES
    (1, 1, 1, 2),
    (2, 1, 2, 2),
    (3, 2, 3, 1),
    (4, 2, 4, 1),
    (5, 3, 5, 10),
    (6, 3, 6, 10),
    (7, 4, 7, 5),
    (8, 4, 8, 4),
    (9, 5, 1, 2),
    (10, 5, 2, 2),
    (11, 6, 3, 1),
    (12, 6, 4, 1),
    (13, 7, 5, 10),
    (14, 7, 6, 10),
    (15, 8, 7, 5),
    (16, 8, 8, 4),
    (17, 9, 9, 5),
    (18, 9, 10, 1);
SET IDENTITY_INSERT [dbo].[OrderLines] OFF;

COMMIT TRANSACTION;
GO