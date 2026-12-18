-- =============================================================
-- Миграция: позиции заказа (OrderItems).
-- Теперь один заказ может содержать несколько товаров
-- с количеством и ценой на момент заказа (классическая 3НФ).
-- Выполнить один раз в SSMS (F5) поверх существующей БД.
-- =============================================================
USE [DB_Kuznetsov_coffeeShop]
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
-- Переносим существующие позиции из шапки Orders в OrderItems.
-- Цену фиксируем по текущему прайсу товара.
INSERT INTO [dbo].[OrderItems] ([OrderId], [ProductId], [Quantity], [Price])
SELECT o.[OrderId], o.[ProductId], o.[Quantity], p.[Cost]
FROM [dbo].[Orders] o
JOIN [dbo].[Products] p ON p.[ProductId] = o.[ProductId]
GO
-- Ключи и ограничения новой таблицы
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY([OrderId])
REFERENCES [dbo].[Orders] ([OrderId])
ON UPDATE CASCADE
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Orders]
GO
-- Связь с товарами — БЕЗ каскадного удаления:
-- иначе SQL Server видит множественные каскадные пути
-- (Cafes->Orders->OrderItems и Cafes->Supplies->Products->OrderItems).
-- Плюс это защищает историю продаж: товар из заказов удалить нельзя.
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
ON UPDATE CASCADE
ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Products]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_Quantity] CHECK  (([Quantity]>(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_Quantity]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [CK_OrderItems_Price] CHECK  (([Price]>=(0)))
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [CK_OrderItems_Price]
GO
-- Убираем товар из шапки заказа: сначала старые ограничения, потом колонки
ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [FK_Orders_Products]
GO
ALTER TABLE [dbo].[Orders] DROP CONSTRAINT [CK_Orders_Quantity]
GO
ALTER TABLE [dbo].[Orders] DROP COLUMN [ProductId]
GO
ALTER TABLE [dbo].[Orders] DROP COLUMN [Quantity]
GO
-- Проверка: все позиции на месте
SELECT oi.[OrderItemId], oi.[OrderId], p.[Name], oi.[Quantity], oi.[Price]
FROM [dbo].[OrderItems] oi
JOIN [dbo].[Products] p ON p.[ProductId] = oi.[ProductId]
ORDER BY oi.[OrderId]
GO
