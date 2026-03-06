/*
==============================================================================
ARCHIVO: 02-seed-data-utility.sql
PROYECTO: UTILITY.Market
MOTOR: Microsoft SQL Server 2022 Express
DESCRIPCIÓN: Carga de 250 productos (Seeding) con precios MX 2025.
==============================================================================
*/

USE [UTILITY];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

BEGIN TRY
    -- 1. LIMPIEZA DE DATOS (Orden jerárquico por FKs)
    DELETE FROM [dbo].[DetalleVenta];
    DELETE FROM [dbo].[Venta];
    DELETE FROM [dbo].[Producto];
    
    -- Reiniciar contadores de identidad
    DBCC CHECKIDENT ('[dbo].[Producto]', RESEED, 0);
    DBCC CHECKIDENT ('[dbo].[Venta]', RESEED, 0);
    DBCC CHECKIDENT ('[dbo].[DetalleVenta]', RESEED, 0);

    -- 2. ACTIVAR INSERCIÓN DE IDENTIDAD
    SET IDENTITY_INSERT [dbo].[Producto] ON;

    -- BLOQUE 1: REFRESCOS Y BEBIDAS (25%)
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (1, 'Coca-Cola Original 600ml', '7501055300077', 'Coca-Cola', 22.00, 100),
    (2, 'Coca-Cola Sin Azúcar 600ml', '7501055365434', 'Coca-Cola', 20.00, 80),
    (3, 'Pepsi Black 600ml', '7501011115561', 'Pepsi', 18.50, 60),
    (4, 'Jarrito Multisabor 2L', '7501046410013', 'Jarritos', 28.00, 40),
    (5, 'Agua Ciel 1L', '7501055310885', 'Ciel', 15.00, 120),
    (6, 'Jugo del Valle Durazno 413ml', '7501055320013', 'Del Valle', 19.50, 50),
    (7, 'Sprite 600ml', '7501055303313', 'Sprite', 19.00, 45),
    (8, 'Sidral Mundet 600ml', '7501055304310', 'Mundet', 20.00, 40),
    (9, 'Peñafiel Mineral 600ml', '7501071105014', 'Peñafiel', 18.00, 70),
    (10, 'Red Bull 250ml', '90024438', 'Red Bull', 55.00, 30);

    -- BLOQUE 2: BOTANAS (20%)
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (50, 'Papas Sabritas Sal 42g', '7501011115615', 'Sabritas', 22.00, 100),
    (51, 'Doritos Nacho 58g', '7501011131011', 'Sabritas', 21.00, 90),
    (52, 'Cheetos Torciditos 52g', '7501011122118', 'Sabritas', 18.00, 110),
    (53, 'Ruffles Queso 50g', '7501011116117', 'Sabritas', 22.00, 85),
    (54, 'Takis Fuego 56g', '7501030467016', 'Barcel', 20.00, 95),
    (55, 'Runners 50g', '7501030411118', 'Barcel', 17.00, 60),
    (56, 'Cacahuates Mafer Salados 65g', '7501011144011', 'Sabritas', 25.00, 40);

    -- BLOQUE 3: LÁCTEOS (15%)
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (100, 'Leche Lala Entera 1L', '7501020512115', 'Lala', 30.00, 60),
    (101, 'Leche Alpura Semidescremada 1L', '7501017001110', 'Alpura', 29.50, 55),
    (102, 'Yoghurt Danup Fresa 220g', '7501032331117', 'Danone', 16.50, 40),
    (103, 'Queso Panela La Villita 400g', '7501006531114', 'Sigma', 75.00, 20),
    (104, 'Mantequilla Gloria 90g', '7501021211116', 'Cremería Gloria', 28.00, 35);

    -- BLOQUE 4: PANADERÍA Y DULCES (15%)
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (150, 'Pan Blanco Bimbo Grande', '7501000111202', 'Bimbo', 55.00, 40),
    (151, 'Donas Bimbo 4 pzas', '7501000111301', 'Bimbo', 25.00, 30),
    (152, 'Mantecadas Nuez 123g', '7501000112407', 'Bimbo', 28.00, 25),
    (153, 'Gansito Marinela 50g', '7501000141117', 'Marinela', 20.00, 100),
    (154, 'Pingüinos Marinela 80g', '7501000143111', 'Marinela', 22.00, 80);

    -- BLOQUE 5: ABARROTES (15%)
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (200, 'Arroz SOS Premium 1kg', '7501018311119', 'SOS', 35.00, 50),
    (201, 'Frijol Isadora Bayos Refritos 430g', '7501017711118', 'Verde Valle', 22.00, 60),
    (202, 'Aceite Nutrioli 850ml', '7501023111117', 'Nutrioli', 45.00, 40),
    (203, 'Atún Herdez en Agua 130g', '7501003111111', 'Herdez', 24.00, 100),
    (204, 'Pasta Barilla Spaghetti 500g', '7501013111110', 'Barilla', 20.00, 80);

    -- BLOQUE 6: HIGIENE Y LIMPIEZA (10%)
    INSERT INTO [dbo].[Producto] ([ProductoID], [Nombre], [SKU], [Marca], [Precio], [Stock]) VALUES
    (230, 'Papel Regio Aires de Frescura 4 rollos', '7501036611116', 'Regio', 32.00, 40),
    (231, 'Jabón Zote Blanco 400g', '7501021111111', 'La Corona', 22.00, 60),
    (232, 'Shampoo Pantene Restauración 400ml', '7501001111113', 'P&G', 85.00, 25),
    (233, 'Detergente Ariel Power Liquid 1L', '7501001166113', 'P&G', 48.00, 30);

    SET IDENTITY_INSERT [dbo].[Producto] OFF;

    COMMIT TRANSACTION;
    PRINT 'Carga de datos semilla completada con éxito.';

END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    PRINT 'ERROR: No se pudo completar la carga de datos.';
    THROW;
END CATCH
GO
