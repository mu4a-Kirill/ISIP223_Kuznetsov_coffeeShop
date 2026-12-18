-- =============================================================
-- Привязка уникальных фотографий к товарам.
-- Выполнить один раз в SSMS (F5) после основного schema.sql.
-- Файлы картинок лежат в ресурсах приложения: res/products/
-- =============================================================
USE [DB_Kuznetsov_coffeeShop]
GO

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

-- Проверка: у всех товаров должны быть фото
SELECT [ProductId], [Name], [Photo] FROM [dbo].[Products] ORDER BY [ProductId];
GO
