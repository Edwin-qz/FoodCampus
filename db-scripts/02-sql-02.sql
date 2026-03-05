/*
   Script: 02-sql-02.sql
   Descripción: Inserción de datos maestros para la tabla Pedido siguiendo el estándar de 2025.
   Arquitecto: Gemini CLI
   Base de Datos: desarrollador_utm_scr
*/

USE [desarrollador_utm_scr];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1. Verificación de integridad estructural (DDL Requerido)
IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[dbo].[Pedido]') AND type in (N'U'))
BEGIN
    CREATE TABLE dbo.Pedido (
        [Id Pedido] INT IDENTITY(1,1) NOT NULL,
        [Id Usuario] INT NOT NULL,
        [FechaHora] DATETIME NOT NULL 
            CONSTRAINT DF_Pedido_FechaHora DEFAULT (GETDATE()),
        [Costo de Envio] DECIMAL(19,4) NOT NULL,
        CONSTRAINT PK_Pedido PRIMARY KEY CLUSTERED ([Id Pedido] ASC),
        CONSTRAINT CHK_CostoEnvio_NoNegativo CHECK ([Costo de Envio] >= 0)
    );
    PRINT 'Tabla [Pedido] creada con las restricciones solicitadas.';
END

-- 2. Inserción de datos de prueba (Seeder)
INSERT INTO dbo.Pedido ([Id Usuario], [Costo de Envio])
VALUES 
    (101, 15.50),
    (102, 0.00),
    (103, 45.00),
    (104, 12.75),
    (105, 100.00);

PRINT 'Datos de Pedido (02-sql-02) insertados correctamente.';

COMMIT TRANSACTION;
GO
