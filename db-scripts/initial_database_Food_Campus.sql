/*
   Script: initial_database_Food_Campus.sql
   Descripción: Creación de tablas Restaurante, Pedido y Detalle de Pedido.
   Versión: SQL Server 2022 Express
   Base de Datos: desarrollador_utm_scr
*/

USE [desarrollador_utm_scr];
GO

-- 1. Tabla Restaurante
IF OBJECT_ID('dbo.Restaurante', 'U') IS NOT NULL
    DROP TABLE dbo.Restaurante;
GO

CREATE TABLE dbo.Restaurante (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Nombre] NVARCHAR(150) NOT NULL,
    [Especialidad] NVARCHAR(100) NULL,
    [Horario de Apertura] TIME NOT NULL,
    [Horario de Cierre] TIME NOT NULL,
    CONSTRAINT PK_Restaurante PRIMARY KEY CLUSTERED ([Id])
);
GO

-- 2. Tabla Pedido
IF OBJECT_ID('dbo.Pedido', 'U') IS NOT NULL
    DROP TABLE dbo.Pedido;
GO

CREATE TABLE dbo.Pedido (
    [Id Pedido] INT IDENTITY(1,1) NOT NULL,
    [Id Usuario] INT NOT NULL,
    [FechaHora] DATETIME NOT NULL DEFAULT GETDATE(),
    [Costo de Envio] DECIMAL(10, 2) NOT NULL,
    CONSTRAINT PK_Pedido PRIMARY KEY CLUSTERED ([Id Pedido]),
    CONSTRAINT CHK_CostoEnvio CHECK ([Costo de Envio] >= 0)
);
GO

-- 3. Tabla Detalle de Pedido
IF OBJECT_ID('dbo.[Detalle de Pedido]', 'U') IS NOT NULL
    DROP TABLE dbo.[Detalle de Pedido];
GO

CREATE TABLE dbo.[Detalle de Pedido] (
    [Id Detalle] INT IDENTITY(1,1) NOT NULL,
    [Id Pedido] INT NOT NULL,
    [Id Platillo] INT NOT NULL,
    [Cantidad] INT NOT NULL,
    [Subtotal] DECIMAL(10, 2) NOT NULL,
    CONSTRAINT PK_DetallePedido PRIMARY KEY CLUSTERED ([Id Detalle]),
    CONSTRAINT FK_Pedido_Detalle FOREIGN KEY ([Id Pedido]) 
        REFERENCES dbo.Pedido ([Id Pedido]),
    CONSTRAINT CHK_Cantidad CHECK ([Cantidad] > 0)
);
GO
