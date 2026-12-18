-- =============================================================
-- Рефакторинг имён: единый стиль PascalCase без подчёркиваний,
-- только английский, без транслита (FIO -> FullName).
-- Выполнить один раз в SSMS (F5).
-- =============================================================
USE [DB_Kuznetsov_coffeeShop]
GO

-- ===== Таблицы =====
EXEC sp_rename 'dbo.User_Roles', 'UserRoles';
GO
EXEC sp_rename 'dbo.Order_Statuses', 'OrderStatuses';
GO
EXEC sp_rename 'dbo.Order_Items', 'OrderItems';
GO

-- ===== Колонки: UserRoles =====
EXEC sp_rename 'dbo.UserRoles.Role_Id', 'RoleId', 'COLUMN';
EXEC sp_rename 'dbo.UserRoles.Role_Name', 'RoleName', 'COLUMN';
GO
-- ===== Колонки: Users =====
EXEC sp_rename 'dbo.Users.User_Id', 'UserId', 'COLUMN';
EXEC sp_rename 'dbo.Users.Role_Id', 'RoleId', 'COLUMN';
EXEC sp_rename 'dbo.Users.FIO', 'FullName', 'COLUMN';
GO
-- ===== Колонки: OrderStatuses =====
EXEC sp_rename 'dbo.OrderStatuses.Status_Id', 'StatusId', 'COLUMN';
EXEC sp_rename 'dbo.OrderStatuses.Status_Name', 'StatusName', 'COLUMN';
GO
-- ===== Колонки: Orders =====
EXEC sp_rename 'dbo.Orders.Order_Id', 'OrderId', 'COLUMN';
EXEC sp_rename 'dbo.Orders.Cafe_Id', 'CafeId', 'COLUMN';
EXEC sp_rename 'dbo.Orders.User_Id', 'UserId', 'COLUMN';
EXEC sp_rename 'dbo.Orders.Order_Date', 'OrderDate', 'COLUMN';
EXEC sp_rename 'dbo.Orders.Status_Id', 'StatusId', 'COLUMN';
GO
-- ===== Колонки: OrderItems =====
EXEC sp_rename 'dbo.OrderItems.Order_Item_Id', 'OrderItemId', 'COLUMN';
EXEC sp_rename 'dbo.OrderItems.Order_Id', 'OrderId', 'COLUMN';
EXEC sp_rename 'dbo.OrderItems.Product_Id', 'ProductId', 'COLUMN';
GO
-- ===== Колонки: Positions =====
EXEC sp_rename 'dbo.Positions.Position_Id', 'PositionId', 'COLUMN';
GO
-- ===== Колонки: Cafes =====
EXEC sp_rename 'dbo.Cafes.Cafe_Id', 'CafeId', 'COLUMN';
GO
-- ===== Колонки: Employees =====
EXEC sp_rename 'dbo.Employees.Employee_Id', 'EmployeeId', 'COLUMN';
EXEC sp_rename 'dbo.Employees.FIO', 'FullName', 'COLUMN';
EXEC sp_rename 'dbo.Employees.Position_Id', 'PositionId', 'COLUMN';
EXEC sp_rename 'dbo.Employees.Cafe_Id', 'CafeId', 'COLUMN';
EXEC sp_rename 'dbo.Employees.Hire_Date', 'HireDate', 'COLUMN';
GO
-- ===== Колонки: Categories =====
EXEC sp_rename 'dbo.Categories.Category_Id', 'CategoryId', 'COLUMN';
GO
-- ===== Колонки: Products =====
EXEC sp_rename 'dbo.Products.Product_Id', 'ProductId', 'COLUMN';
EXEC sp_rename 'dbo.Products.Category_Id', 'CategoryId', 'COLUMN';
GO
-- ===== Колонки: Suppliers =====
EXEC sp_rename 'dbo.Suppliers.Supplier_Id', 'SupplierId', 'COLUMN';
GO
-- ===== Колонки: Supplies =====
EXEC sp_rename 'dbo.Supplies.Supply_Id', 'SupplyId', 'COLUMN';
EXEC sp_rename 'dbo.Supplies.Supplier_Id', 'SupplierId', 'COLUMN';
EXEC sp_rename 'dbo.Supplies.Cafe_Id', 'CafeId', 'COLUMN';
EXEC sp_rename 'dbo.Supplies.Product_Id', 'ProductId', 'COLUMN';
EXEC sp_rename 'dbo.Supplies.Supply_Date', 'SupplyDate', 'COLUMN';
GO

-- ===== Ограничения (имена в том же стиле) =====
EXEC sp_rename 'PK_User_Roles', 'PK_UserRoles';
EXEC sp_rename 'UQ_User_Roles_Name', 'UQ_UserRoles_Name';
EXEC sp_rename 'PK_Order_Statuses', 'PK_OrderStatuses';
EXEC sp_rename 'UQ_Order_Statuses_Name', 'UQ_OrderStatuses_Name';
EXEC sp_rename 'PK_Order_Items', 'PK_OrderItems';
EXEC sp_rename 'FK_Order_Items_Orders', 'FK_OrderItems_Orders';
EXEC sp_rename 'FK_Order_Items_Products', 'FK_OrderItems_Products';
EXEC sp_rename 'CK_Order_Items_Quantity', 'CK_OrderItems_Quantity';
EXEC sp_rename 'CK_Order_Items_Price', 'CK_OrderItems_Price';
EXEC sp_rename 'FK_Users_User_Roles', 'FK_Users_UserRoles';
EXEC sp_rename 'DF_Orders_Date', 'DF_Orders_OrderDate';
EXEC sp_rename 'DF_Supplies_Date', 'DF_Supplies_SupplyDate';
GO

-- ===== Проверка: итоговая структура =====
SELECT t.name AS [Table], c.name AS [Column]
FROM sys.tables t
JOIN sys.columns c ON c.object_id = t.object_id
WHERE t.name <> 'sysdiagrams'
ORDER BY t.name, c.column_id;
GO
