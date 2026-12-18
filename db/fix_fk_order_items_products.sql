-- =============================================================
-- Исправление после ошибки 1785 (множественные каскадные пути).
-- Выполнить в SSMS (F5), если основной update_order_items.sql
-- уже отработал, но FK_OrderItems_Products не создался.
-- =============================================================
USE [DB_Kuznetsov_coffeeShop]
GO
ALTER TABLE [dbo].[OrderItems]  WITH CHECK ADD  CONSTRAINT [FK_OrderItems_Products] FOREIGN KEY([ProductId])
REFERENCES [dbo].[Products] ([ProductId])
ON UPDATE CASCADE
ON DELETE NO ACTION
GO
ALTER TABLE [dbo].[OrderItems] CHECK CONSTRAINT [FK_OrderItems_Products]
GO
-- Проверка: оба внешних ключа на месте
SELECT name FROM sys.foreign_keys WHERE parent_object_id = OBJECT_ID('dbo.OrderItems')
GO
