/*
   Script: 02-sql-03.sql
   Descripción: Seeder de integración para Detalle de Pedido (Estándar 2025).
   Integrador: Gemini CLI
   Base de Datos: desarrollador_utm_scr
*/

USE [desarrollador_utm_scr];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1. Asegurar integridad estructural de Detalle de Pedido
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Detalle de Pedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.[Detalle de Pedido] (
        [Id Detalle] INT IDENTITY(1,1) NOT NULL,
        [Id Pedido] INT NOT NULL,
        [Id Platillo] INT NOT NULL,
        [Cantidad] INT NOT NULL,
        [Subtotal] DECIMAL(19,4) NOT NULL,
        CONSTRAINT PK_DetallePedido PRIMARY KEY CLUSTERED ([Id Detalle] ASC),
        CONSTRAINT FK_Detalle_Pedido FOREIGN KEY ([Id Pedido]) REFERENCES dbo.Pedido ([Id Pedido]),
        CONSTRAINT CHK_Cantidad_Positiva CHECK ([Cantidad] > 0)
    );
    PRINT 'Tabla [Detalle de Pedido] creada con las restricciones solicitadas.';
END

-- 2. Carga de datos de prueba (Seeder)
DECLARE @LastPedido INT = (SELECT MAX([Id Pedido]) FROM dbo.Pedido);

IF @LastPedido IS NOT NULL
BEGIN
    INSERT INTO dbo.[Detalle de Pedido] ([Id Pedido], [Id Platillo], [Cantidad], [Subtotal])
    VALUES 
        (@LastPedido, 10, 1, 150.0000),
        (@LastPedido, 5, 2, 80.0000),
        (@LastPedido - 1, 3, 1, 45.5000),
        (@LastPedido - 2, 12, 3, 300.0000);
    
    PRINT 'Datos de Detalle de Pedido (02-sql-03) insertados correctamente.';
END
ELSE
BEGIN
    PRINT 'ADVERTENCIA: No se encontraron Pedidos previos para relacionar los detalles.';
END

COMMIT TRANSACTION;
GO
