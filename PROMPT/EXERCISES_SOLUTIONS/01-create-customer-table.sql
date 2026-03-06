/*
==============================================================================
ARCHIVO: 01-create-customer-table.sql
PROYECTO: UTILITY.Market
MOTOR: Microsoft SQL Server 2022
DESCRIPCIÓN: Script DDL para la creación de la tabla Cliente.
==============================================================================
*/

USE [UTILITY];
GO

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Cliente]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Cliente] (
        [CustomerId] INT IDENTITY(1,1) NOT NULL,
        [FullName]   NVARCHAR(150) NOT NULL,
        [Email]      NVARCHAR(100) NOT NULL,
        [IsActive]   BIT           NOT NULL DEFAULT 1,
        
        CONSTRAINT [PK_Cliente] PRIMARY KEY CLUSTERED ([CustomerId] ASC),
        CONSTRAINT [UQ_Cliente_Email] UNIQUE ([Email])
    );
    PRINT 'Tabla [Cliente] creada exitosamente.';
END
GO
