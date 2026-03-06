/*
==============================================================================
ARCHIVO: 01-create-structure-utility.sql
PROYECTO: UTILITY.Market
MOTOR: Microsoft SQL Server 2022
DESCRIPCIÓN: Script DDL para la creación de la estructura de base de datos.
==============================================================================
*/

SET NOCOUNT ON;
SET XACT_ABORT ON;

USE [UTILITY];
GO

-- 1. TABLA: Producto
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Producto]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Producto] (
        [ProductoID] INT IDENTITY(1,1) NOT NULL,
        [Nombre]     NVARCHAR(100) NOT NULL,
        [SKU]        VARCHAR(20)   NOT NULL,
        [Marca]      NVARCHAR(50)  NULL,
        [Precio]     DECIMAL(19,4) NOT NULL DEFAULT 0,
        [Stock]      INT           NOT NULL DEFAULT 0,
        
        CONSTRAINT [PK_Producto] PRIMARY KEY CLUSTERED ([ProductoID] ASC),
        CONSTRAINT [UQ_Producto_SKU] UNIQUE ([SKU]),
        CONSTRAINT [CK_Producto_Precio] CHECK ([Precio] >= 0),
        CONSTRAINT [CK_Producto_Stock]  CHECK ([Stock] >= 0)
    );
    PRINT 'Tablas [Producto] creada exitosamente.';
END
GO

-- 2. TABLA: Venta
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Venta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[Venta] (
        [VentaID]        INT IDENTITY(1,1) NOT NULL,
        [Folio]          VARCHAR(20)   NOT NULL,
        [FechaVenta]     DATETIME      NOT NULL DEFAULT GETDATE(),
        [TotalArticulos] INT           NOT NULL DEFAULT 0,
        [TotalVenta]     DECIMAL(19,4) NOT NULL DEFAULT 0,
        [Estatus]        TINYINT       NOT NULL DEFAULT 1, -- 1: Pendiente, 2: Completada, 3: Cancelada
        
        CONSTRAINT [PK_Venta] PRIMARY KEY CLUSTERED ([VentaID] ASC),
        CONSTRAINT [UQ_Venta_Folio] UNIQUE ([Folio]),
        CONSTRAINT [CK_Venta_Estatus] CHECK ([Estatus] IN (1, 2, 3))
    );
    PRINT 'Tabla [Venta] creada exitosamente.';
END
GO

-- 3. TABLA: DetalleVenta
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[DetalleVenta]') AND type in (N'U'))
BEGIN
    CREATE TABLE [dbo].[DetalleVenta] (
        [DetalleID]      INT IDENTITY(1,1) NOT NULL,
        [VentaID]        INT NOT NULL,
        [ProductoID]     INT NOT NULL,
        [PrecioUnitario] DECIMAL(19,4) NOT NULL,
        [Cantidad]       INT NOT NULL,
        [TotalDetalle]   DECIMAL(19,4) NOT NULL,
        
        CONSTRAINT [PK_DetalleVenta] PRIMARY KEY CLUSTERED ([DetalleID] ASC),
        CONSTRAINT [FK_DetalleVenta_Venta] FOREIGN KEY ([VentaID]) 
            REFERENCES [dbo].[Venta] ([VentaID]),
        CONSTRAINT [FK_DetalleVenta_Producto] FOREIGN KEY ([ProductoID]) 
            REFERENCES [dbo].[Producto] ([ProductoID]),
        CONSTRAINT [CK_DetalleVenta_Cantidad] CHECK ([Cantidad] > 0)
    );
    PRINT 'Tabla [DetalleVenta] creada exitosamente.';
END
GO
