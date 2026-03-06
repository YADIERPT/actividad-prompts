/* 
Corregir longitud de Folio para evitar truncado 
*/
USE [UTILITY];
GO

ALTER TABLE [dbo].[Venta] ALTER COLUMN [Folio] VARCHAR(50) NOT NULL;
GO
