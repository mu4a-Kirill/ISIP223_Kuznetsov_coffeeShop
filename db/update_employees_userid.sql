-- =============================================================
-- Связь один-к-одному между Employees и Users (опциональная).
-- UserId NULL: не у каждого сотрудника есть аккаунт.
-- UNIQUE: один аккаунт принадлежит не более чем одному сотруднику.
-- DELETE NO ACTION: удаление аккаунта не удаляет кадровую карточку.
-- =============================================================
USE [DB_Kuznetsov_coffeeShop]
GO

ALTER TABLE [dbo].[Employees] ADD [UserId] [int] NULL;
GO

ALTER TABLE [dbo].[Employees] WITH CHECK ADD CONSTRAINT [FK_Employees_Users]
FOREIGN KEY ([UserId]) REFERENCES [dbo].[Users] ([UserId])
ON UPDATE CASCADE
ON DELETE NO ACTION;
GO

ALTER TABLE [dbo].[Employees] CHECK CONSTRAINT [FK_Employees_Users];
GO

-- Фильтрованный уникальный индекс: NULL допускается у многих строк,
-- а непустые UserId уникальны (обычный UNIQUE в SQL Server пропускает лишь один NULL).
CREATE UNIQUE NONCLUSTERED INDEX [UX_Employees_UserId]
ON [dbo].[Employees] ([UserId] ASC)
WHERE [UserId] IS NOT NULL;
GO
