USE [master]
GO
CREATE DATABASE [DB_Kuznetsov_coffeeShop]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'DB_Kuznetsov_coffeeShop', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\DB_Kuznetsov_coffeeShop.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'DB_Kuznetsov_coffeeShop_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL16.SQLEXPRESS\MSSQL\DATA\DB_Kuznetsov_coffeeShop_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET COMPATIBILITY_LEVEL = 160
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [DB_Kuznetsov_coffeeShop].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ARITHABORT OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET AUTO_CLOSE ON 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET  ENABLE_BROKER 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET  MULTI_USER 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET DB_CHAINING OFF 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
-- Настройки QUERY_STORE закомментированы: синтаксис SQL Server 2022
-- не поддерживается встроенным редактором SQL в Visual Studio,
-- а для работы приложения эти параметры не нужны.
-- ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET QUERY_STORE = ON
-- GO
-- ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
-- GO
USE [DB_Kuznetsov_coffeeShop]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Cafes](
	[CafeId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](255) NOT NULL,
	[Address] [nvarchar](255) NOT NULL,
	[Phone] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_Cafes] PRIMARY KEY CLUSTERED 
(
	[CafeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Categories](
	[CategoryId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Categories] PRIMARY KEY CLUSTERED 
(
	[CategoryId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Employees](
	[EmployeeId] [int] IDENTITY(1,1) NOT NULL,
	[FullName] [nvarchar](255) NOT NULL,
	[PositionId] [int] NOT NULL,
	[CafeId] [int] NOT NULL,
	[HireDate] [date] NOT NULL,
	[Salary] [decimal](10, 2) NOT NULL,
	[UserId] [int] NULL,
 CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED 
(
	[EmployeeId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderStatuses](
	[StatusId] [int] IDENTITY(1,1) NOT NULL,
	[StatusName] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_OrderStatuses] PRIMARY KEY CLUSTERED 
(
	[StatusId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Orders](
	[OrderId] [int] IDENTITY(1,1) NOT NULL,
	[CafeId] [int] NOT NULL,
	[UserId] [int] NOT NULL,
	[OrderDate] [datetime] NOT NULL,
	[StatusId] [int] NOT NULL,
 CONSTRAINT [PK_Orders] PRIMARY KEY CLUSTERED 
(
	[OrderId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[OrderItems](
	[OrderItemId] [int] IDENTITY(1,1) NOT NULL,
	[OrderId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[Price] [decimal](10, 2) NOT NULL,
 CONSTRAINT [PK_OrderItems] PRIMARY KEY CLUSTERED 
(
	[OrderItemId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Positions](
	[PositionId] [int] IDENTITY(1,1) NOT NULL,
	[Title] [nvarchar](100) NOT NULL,
 CONSTRAINT [PK_Positions] PRIMARY KEY CLUSTERED 
(
	[PositionId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Products](
	[ProductId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](255) NOT NULL,
	[Cost] [decimal](10, 2) NOT NULL,
	[StockQuantity] [int] NOT NULL,
	[CategoryId] [int] NOT NULL,
	[Photo] [nvarchar](255) NULL,
 CONSTRAINT [PK_Products] PRIMARY KEY CLUSTERED 
(
	[ProductId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Suppliers](
	[SupplierId] [int] IDENTITY(1,1) NOT NULL,
	[Name] [nvarchar](255) NOT NULL,
	[Phone] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](255) NULL,
 CONSTRAINT [PK_Suppliers] PRIMARY KEY CLUSTERED 
(
	[SupplierId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Supplies](
	[SupplyId] [int] IDENTITY(1,1) NOT NULL,
	[SupplierId] [int] NOT NULL,
	[CafeId] [int] NOT NULL,
	[ProductId] [int] NOT NULL,
	[Quantity] [int] NOT NULL,
	[SupplyDate] [date] NOT NULL,
 CONSTRAINT [PK_Supplies] PRIMARY KEY CLUSTERED 
(
	[SupplyId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[UserRoles](
	[RoleId] [int] IDENTITY(1,1) NOT NULL,
	[RoleName] [nvarchar](50) NOT NULL,
 CONSTRAINT [PK_UserRoles] PRIMARY KEY CLUSTERED 
(
	[RoleId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[Users](
	[UserId] [int] IDENTITY(1,1) NOT NULL,
	[Login] [nvarchar](255) NOT NULL,
	[Password] [nvarchar](255) NOT NULL,
	[RoleId] [int] NOT NULL,
	[FullName] [nvarchar](255) NOT NULL,
	[Photo] [nvarchar](255) NULL,
	[Theme] [nvarchar](10) NOT NULL,
 CONSTRAINT [PK_Users] PRIMARY KEY CLUSTERED 
(
	[UserId] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[Cafes] ON 

INSERT [dbo].[Cafes] ([CafeId], [Name], [Address], [Phone]) VALUES (1, N'Шоколадница', N'Воздвиженка', N'8-915-492-15-42')
INSERT [dbo].[Cafes] ([CafeId], [Name], [Address], [Phone]) VALUES (2, N'Кофе Хауз', N'Охотный ряд', N'8-964-577-73-42')
INSERT [dbo].[Cafes] ([CafeId], [Name], [Address], [Phone]) VALUES (3, N'Шоколадница', N'Цветной Бульвар', N'8-985-779-74-39')
SET IDENTITY_INSERT [dbo].[Cafes] OFF
GO
SET IDENTITY_INSERT [dbo].[Categories] ON 

INSERT [dbo].[Categories] ([CategoryId], [Name]) VALUES (3, N'Выпечка')
INSERT [dbo].[Categories] ([CategoryId], [Name]) VALUES (2, N'Десерты')
INSERT [dbo].[Categories] ([CategoryId], [Name]) VALUES (1, N'Кофе')
INSERT [dbo].[Categories] ([CategoryId], [Name]) VALUES (4, N'Холодные напитки')
SET IDENTITY_INSERT [dbo].[Categories] OFF
GO
SET IDENTITY_INSERT [dbo].[Employees] ON 

INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (1, N'Петров Пётр Петрович', 1, 1, CAST(N'2024-03-01' AS Date), CAST(55000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (2, N'Сидорова Анна Сергеевна', 2, 1, CAST(N'2024-06-15' AS Date), CAST(48000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (3, N'Кузнецов Олег Викторович', 3, 1, CAST(N'2023-01-10' AS Date), CAST(90000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (4, N'Смирнова Ольга Игоревна', 1, 2, CAST(N'2025-02-20' AS Date), CAST(57000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (5, N'Васильев Игорь Николаевич', 2, 2, CAST(N'2025-05-05' AS Date), CAST(47000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (6, N'Морозова Елена Павловна', 3, 2, CAST(N'2023-11-01' AS Date), CAST(95000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (7, N'Новиков Дмитрий Андреевич', 1, 3, CAST(N'2025-09-12' AS Date), CAST(52000.00 AS Decimal(10, 2)))
INSERT [dbo].[Employees] ([EmployeeId], [FullName], [PositionId], [CafeId], [HireDate], [Salary]) VALUES (8, N'Фёдорова Мария Дмитриевна', 4, 3, CAST(N'2024-08-30' AS Date), CAST(60000.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[Employees] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderStatuses] ON 

INSERT [dbo].[OrderStatuses] ([StatusId], [StatusName]) VALUES (2, N'В работе')
INSERT [dbo].[OrderStatuses] ([StatusId], [StatusName]) VALUES (3, N'Завершен')
INSERT [dbo].[OrderStatuses] ([StatusId], [StatusName]) VALUES (1, N'Новый')
INSERT [dbo].[OrderStatuses] ([StatusId], [StatusName]) VALUES (4, N'Отменен')
SET IDENTITY_INSERT [dbo].[OrderStatuses] OFF
GO
SET IDENTITY_INSERT [dbo].[Orders] ON 

INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (1, 1, 3, CAST(N'2026-10-01T10:15:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (2, 1, 4, CAST(N'2026-10-01T10:15:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (3, 2, 5, CAST(N'2026-10-10T18:45:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (4, 1, 3, CAST(N'2026-10-12T12:00:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (5, 3, 4, CAST(N'2026-10-15T16:20:00.000' AS DateTime), 4)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (6, 3, 5, CAST(N'2026-10-05T14:30:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (7, 1, 5, CAST(N'2026-10-15T16:25:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (8, 2, 6, CAST(N'2026-11-02T09:00:00.000' AS DateTime), 3)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (9, 2, 6, CAST(N'2026-11-03T12:30:00.000' AS DateTime), 2)
INSERT [dbo].[Orders] ([OrderId], [CafeId], [UserId], [OrderDate], [StatusId]) VALUES (10, 3, 4, CAST(N'2026-11-10T15:00:00.000' AS DateTime), 1)
SET IDENTITY_INSERT [dbo].[Orders] OFF
GO
SET IDENTITY_INSERT [dbo].[Positions] ON 

INSERT [dbo].[Positions] ([PositionId], [Title]) VALUES (1, N'Бариста')
INSERT [dbo].[Positions] ([PositionId], [Title]) VALUES (2, N'Кассир')
INSERT [dbo].[Positions] ([PositionId], [Title]) VALUES (4, N'Кондитер')
INSERT [dbo].[Positions] ([PositionId], [Title]) VALUES (5, N'Уборщик')
INSERT [dbo].[Positions] ([PositionId], [Title]) VALUES (3, N'Управляющий')
SET IDENTITY_INSERT [dbo].[Positions] OFF
GO
SET IDENTITY_INSERT [dbo].[Products] ON 

INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (1, N'Эспрессо', CAST(200.00 AS Decimal(10, 2)), 500, 1, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (2, N'Капучино', CAST(250.00 AS Decimal(10, 2)), 300, 1, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (3, N'Раф', CAST(400.00 AS Decimal(10, 2)), 0, 1, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (4, N'Латте', CAST(300.00 AS Decimal(10, 2)), 250, 1, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (5, N'Американо', CAST(220.00 AS Decimal(10, 2)), 400, 1, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (6, N'Торт Москва', CAST(400.00 AS Decimal(10, 2)), 20, 2, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (7, N'Чизкейк', CAST(350.00 AS Decimal(10, 2)), 15, 2, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (8, N'Эклер', CAST(180.00 AS Decimal(10, 2)), 40, 2, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (9, N'Круассан с малиной', CAST(300.00 AS Decimal(10, 2)), 25, 3, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (10, N'Синнабон', CAST(280.00 AS Decimal(10, 2)), 30, 3, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (11, N'Маффин черничный', CAST(200.00 AS Decimal(10, 2)), 35, 3, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (12, N'Молочный коктейль', CAST(320.00 AS Decimal(10, 2)), 50, 4, NULL)
INSERT [dbo].[Products] ([ProductId], [Name], [Cost], [StockQuantity], [CategoryId], [Photo]) VALUES (13, N'Лимонад домашний', CAST(250.00 AS Decimal(10, 2)), 60, 4, NULL)
SET IDENTITY_INSERT [dbo].[Products] OFF
GO
SET IDENTITY_INSERT [dbo].[OrderItems] ON 

INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (1, 1, 3, 2, CAST(400.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (2, 2, 1, 1, CAST(200.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (3, 3, 4, 3, CAST(300.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (4, 4, 6, 2, CAST(400.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (5, 5, 9, 5, CAST(300.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (6, 6, 2, 4, CAST(250.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (7, 7, 3, 8, CAST(400.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (8, 8, 7, 2, CAST(350.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (9, 9, 10, 1, CAST(280.00 AS Decimal(10, 2)))
INSERT [dbo].[OrderItems] ([OrderItemId], [OrderId], [ProductId], [Quantity], [Price]) VALUES (10, 10, 13, 3, CAST(250.00 AS Decimal(10, 2)))
SET IDENTITY_INSERT [dbo].[OrderItems] OFF
GO
SET IDENTITY_INSERT [dbo].[Suppliers] ON 

INSERT [dbo].[Suppliers] ([SupplierId], [Name], [Phone], [Email]) VALUES (1, N'Coffee Beans Рус', N'8-800-100-20-30', N'sales@coffeebeans.ru')
INSERT [dbo].[Suppliers] ([SupplierId], [Name], [Phone], [Email]) VALUES (2, N'Молочная ферма №1', N'8-495-555-44-33', N'zakaz@ferma1.ru')
INSERT [dbo].[Suppliers] ([SupplierId], [Name], [Phone], [Email]) VALUES (3, N'Сладкий дом', N'8-926-777-88-99', N'info@sweethome.ru')
SET IDENTITY_INSERT [dbo].[Suppliers] OFF
GO
SET IDENTITY_INSERT [dbo].[Supplies] ON 

INSERT [dbo].[Supplies] ([SupplyId], [SupplierId], [CafeId], [ProductId], [Quantity], [SupplyDate]) VALUES (1, 1, 1, 1, 100, CAST(N'2026-09-20' AS Date))
INSERT [dbo].[Supplies] ([SupplyId], [SupplierId], [CafeId], [ProductId], [Quantity], [SupplyDate]) VALUES (2, 1, 2, 2, 80, CAST(N'2026-09-22' AS Date))
INSERT [dbo].[Supplies] ([SupplyId], [SupplierId], [CafeId], [ProductId], [Quantity], [SupplyDate]) VALUES (3, 2, 1, 12, 30, CAST(N'2026-09-25' AS Date))
INSERT [dbo].[Supplies] ([SupplyId], [SupplierId], [CafeId], [ProductId], [Quantity], [SupplyDate]) VALUES (4, 3, 3, 6, 15, CAST(N'2026-09-28' AS Date))
INSERT [dbo].[Supplies] ([SupplyId], [SupplierId], [CafeId], [ProductId], [Quantity], [SupplyDate]) VALUES (5, 3, 1, 9, 25, CAST(N'2026-10-02' AS Date))
INSERT [dbo].[Supplies] ([SupplyId], [SupplierId], [CafeId], [ProductId], [Quantity], [SupplyDate]) VALUES (6, 1, 3, 4, 50, CAST(N'2026-10-05' AS Date))
SET IDENTITY_INSERT [dbo].[Supplies] OFF
GO
SET IDENTITY_INSERT [dbo].[UserRoles] ON 

INSERT [dbo].[UserRoles] ([RoleId], [RoleName]) VALUES (1, N'Admin')
INSERT [dbo].[UserRoles] ([RoleId], [RoleName]) VALUES (2, N'Manager')
INSERT [dbo].[UserRoles] ([RoleId], [RoleName]) VALUES (3, N'User')
SET IDENTITY_INSERT [dbo].[UserRoles] OFF
GO
SET IDENTITY_INSERT [dbo].[Users] ON 

INSERT [dbo].[Users] ([UserId], [Login], [Password], [RoleId], [FullName], [Photo], [Theme]) VALUES (1, N'admin', N'F865B53623B121FD34EE5426C792E5C33AF8C227', 1, N'Админ Админович', NULL, N'Light')
INSERT [dbo].[Users] ([UserId], [Login], [Password], [RoleId], [FullName], [Photo], [Theme]) VALUES (2, N'manager', N'F35BC30C0AB883785EB8909FE8DB729E6E591A9E', 2, N'Менеджер Менеджерович', NULL, N'Light')
INSERT [dbo].[Users] ([UserId], [Login], [Password], [RoleId], [FullName], [Photo], [Theme]) VALUES (3, N'bos', N'26EA49524298E51AE58C6293FED5FF0A36CFDE56', 1, N'Номинальный Номинал Номиналович', NULL, N'Light')
INSERT [dbo].[Users] ([UserId], [Login], [Password], [RoleId], [FullName], [Photo], [Theme]) VALUES (4, N'test', N'26EA49524298E51AE58C6293FED5FF0A36CFDE56', 3, N'Тестовый Тест Тестович', NULL, N'Light')
INSERT [dbo].[Users] ([UserId], [Login], [Password], [RoleId], [FullName], [Photo], [Theme]) VALUES (5, N'test2', N'7C4A8D09CA3762AF61E59520943DC26494F8941B', 3, N'Тестовый Тест Тестович2', NULL, N'Light')
INSERT [dbo].[Users] ([UserId], [Login], [Password], [RoleId], [FullName], [Photo], [Theme]) VALUES (6, N'user', N'95C946BF622EF93B0A211CD0FD028DFDFCF7E39E', 3, N'Иванов Иван Иванович', NULL, N'Light')
SET IDENTITY_INSERT [dbo].[Users] OFF
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Cafes] ADD  CONSTRAINT [UQ_Cafes_Address] UNIQUE NONCLUSTERED 
(
	[Address] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Categories] ADD  CONSTRAINT [UQ_Categories_Name] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[OrderStatuses] ADD  CONSTRAINT [UQ_OrderStatuses_Name] UNIQUE NONCLUSTERED 
(
	[StatusName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Positions] ADD  CONSTRAINT [UQ_Positions_Title] UNIQUE NONCLUSTERED 
(
	[Title] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Suppliers] ADD  CONSTRAINT [UQ_Suppliers_Name] UNIQUE NONCLUSTERED 
(
	[Name] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[UserRoles] ADD  CONSTRAINT [UQ_UserRoles_Name] UNIQUE NONCLUSTERED 
(
	[RoleName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
SET ANSI_PADDING ON
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [UQ_Users_Login] UNIQUE NONCLUSTERED 
(
	[Login] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Employees] ADD  CONSTRAINT [DF_Employees_HireDate]  DEFAULT (CONVERT([date],getdate())) FOR [HireDate]
GO
ALTER TABLE [dbo].[Orders] ADD  CONSTRAINT [DF_Orders_OrderDate]  DEFAULT (getdate()) FOR [OrderDate]
GO
ALTER TABLE [dbo].[Products] ADD  CONSTRAINT [DF_Products_Stock]  DEFAULT ((0)) FOR [StockQuantity]
GO
ALTER TABLE [dbo].[Supplies] ADD  CONSTRAINT [DF_Supplies_SupplyDate]  DEFAULT (CONVERT([date],getdate())) FOR [SupplyDate]
GO
ALTER TABLE [dbo].[Users] ADD  CONSTRAINT [DF_Users_Theme]  DEFAULT ('Light') FOR [Theme]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Cafes] FOREIGN KEY([CafeId])
REFERENCES [dbo].[Cafes] ([CafeId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Cafes]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Positions] FOREIGN KEY([PositionId])
REFERENCES [dbo].[Positions] ([PositionId])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Positions]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [FK_Employees_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
ON UPDATE CASCADE
ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Users]
GO
CREATE UNIQUE NONCLUSTERED INDEX [UX_Employees_UserId] ON [dbo].[Employees]
(
	[UserId] ASC
)
WHERE ([UserId] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Cafes] FOREIGN KEY([CafeId])
REFERENCES [dbo].[Cafes] ([CafeId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Cafes]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Statuses] FOREIGN KEY([StatusId])
REFERENCES [dbo].[OrderStatuses] ([StatusId])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Statuses]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY([OrderId])
REFERENCES [dbo].[Orders] ([OrderId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Orders]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
ON UPDATE CASCADE
ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Products]
GO
ALTER TABLE [dbo].[Orders]  WITH CHECK ADD  CONSTRAINT [FK_Orders_Users] FOREIGN KEY([UserId])
REFERENCES [dbo].[Users] ([UserId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Orders] CHECK CONSTRAINT [FK_Orders_Users]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [FK_Products_Categories] FOREIGN KEY([CategoryId])
REFERENCES [dbo].[Categories] ([CategoryId])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [FK_Products_Categories]
GO
ALTER TABLE [dbo].[Supplies]  WITH CHECK ADD  CONSTRAINT [FK_Supplies_Cafes] FOREIGN KEY([CafeId])
REFERENCES [dbo].[Cafes] ([CafeId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Supplies] CHECK CONSTRAINT [FK_Supplies_Cafes]
GO
ALTER TABLE [dbo].[Supplies]  WITH CHECK ADD  CONSTRAINT [FK_Supplies_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Supplies] CHECK CONSTRAINT [FK_Supplies_Products]
GO
ALTER TABLE [dbo].[Supplies]  WITH CHECK ADD  CONSTRAINT [FK_Supplies_Suppliers] FOREIGN KEY([SupplierId])
REFERENCES [dbo].[Suppliers] ([SupplierId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[Supplies] CHECK CONSTRAINT [FK_Supplies_Suppliers]
GO
ALTER TABLE [dbo].[Users]  WITH CHECK ADD  CONSTRAINT [FK_Users_UserRoles] FOREIGN KEY([RoleId])
REFERENCES [dbo].[UserRoles] ([RoleId])
ON UPDATE CASCADE
GO
ALTER TABLE [dbo].[Users] CHECK CONSTRAINT [FK_Users_UserRoles]
GO
ALTER TABLE [dbo].[Employees]  WITH CHECK ADD  CONSTRAINT [CK_Employees_Salary] CHECK  (([Salary]>=(0)))
GO
ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [CK_Employees_Salary]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_Quantity]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_Price] CHECK  (([Price]>=(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_Price]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_Cost] CHECK  (([Cost]>(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_Cost]
GO
ALTER TABLE [dbo].[Products]  WITH CHECK ADD  CONSTRAINT [CK_Products_Stock] CHECK  (([StockQuantity]>=(0)))
GO
ALTER TABLE [dbo].[Products] CHECK CONSTRAINT [CK_Products_Stock]
GO
ALTER TABLE [dbo].[Supplies]  WITH CHECK ADD  CONSTRAINT [CK_Supplies_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[Supplies] CHECK CONSTRAINT [CK_Supplies_Quantity]
GO
-- =============================================================
-- Привязка уникальных фотографий к товарам.
-- Файлы картинок лежат в ресурсах приложения: res/products/
-- =============================================================
UPDATE [dbo].[Products] SET [Photo] = N'espresso.png'    WHERE [Name] = N'Эспрессо';
UPDATE [dbo].[Products] SET [Photo] = N'cappuccino.png'  WHERE [Name] = N'Капучино';
UPDATE [dbo].[Products] SET [Photo] = N'raf.png'         WHERE [Name] = N'Раф';
UPDATE [dbo].[Products] SET [Photo] = N'latte.png'       WHERE [Name] = N'Латте';
UPDATE [dbo].[Products] SET [Photo] = N'americano.png'   WHERE [Name] = N'Американо';
UPDATE [dbo].[Products] SET [Photo] = N'cake.png'        WHERE [Name] = N'Торт Москва';
UPDATE [dbo].[Products] SET [Photo] = N'cheesecake.png'  WHERE [Name] = N'Чизкейк';
UPDATE [dbo].[Products] SET [Photo] = N'eclair.png'      WHERE [Name] = N'Эклер';
UPDATE [dbo].[Products] SET [Photo] = N'croissant.png'   WHERE [Name] = N'Круассан с малиной';
UPDATE [dbo].[Products] SET [Photo] = N'cinnabon.png'    WHERE [Name] = N'Синнабон';
UPDATE [dbo].[Products] SET [Photo] = N'muffin.png'      WHERE [Name] = N'Маффин черничный';
UPDATE [dbo].[Products] SET [Photo] = N'milkshake.png'   WHERE [Name] = N'Молочный коктейль';
UPDATE [dbo].[Products] SET [Photo] = N'lemonade.png'    WHERE [Name] = N'Лимонад домашний';
GO
USE [master]
GO
ALTER DATABASE [DB_Kuznetsov_coffeeShop] SET  READ_WRITE 
GO
