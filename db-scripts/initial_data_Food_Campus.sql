/*
   Script: initial_data_Food_Campus.sql (RESETEO Y CARGA)
   Descripción: Limpia tablas, reinicia contadores de ID e inserta datos.
   Base de Datos: desarrollador_utm_scr
*/

USE [desarrollador_utm_scr];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1. Limpieza de datos existentes (en orden para respetar llaves foráneas)
DELETE FROM dbo.[Detalle de Pedido];
DELETE FROM dbo.Pedido;
DELETE FROM dbo.Restaurante;

-- 2. Reinicio de contadores IDENTITY a 0 (para que el próximo sea 1)
DBCC CHECKIDENT ('dbo.Restaurante', RESEED, 0);
DBCC CHECKIDENT ('dbo.Pedido', RESEED, 0);
DBCC CHECKIDENT ('dbo.[Detalle de Pedido]', RESEED, 0);

PRINT 'Tablas limpiadas y contadores reiniciados.';

-- 3. Inserción de 15 Restaurantes Universitarios
INSERT INTO dbo.Restaurante ([Nombre], [Especialidad], [Horario de Apertura], [Horario de Cierre])
VALUES 
(N'La Terraza Central', N'Comida Corrida y Menú del Día', '06:30:00', '21:00:00'),
(N'El Rincón del Taco', N'Tacos y Antojitos Mexicanos', '06:30:00', '21:00:00'),
(N'Pasta & Grill', N'Italiana y Cortes', '06:30:00', '21:00:00'),
(N'Green Garden', N'Ensaladas y Comida Saludable', '06:30:00', '21:00:00'),
(N'Sushi Campus', N'Comida Japonesa y Rolls', '06:30:00', '21:00:00'),
(N'Cafetería Magna', N'Café de Especialidad y Repostería', '06:30:00', '21:00:00'),
(N'Burguer Point', N'Hamburguesas y Snacks', '06:30:00', '21:00:00'),
(N'Wok University', N'Comida China y Woks', '06:30:00', '21:00:00'),
(N'Pizzería L’Ateneo', N'Pizzas a la Leña', '06:30:00', '21:00:00'),
(N'Deli & Sandwich', N'Baguettes y Sandwiches Gourmet', '06:30:00', '21:00:00'),
(N'Smoothie Station', N'Bebidas Frutales y Bowls', '06:30:00', '21:00:00'),
(N'El Fogón Universitario', N'Carnes Asadas y Guarniciones', '06:30:00', '21:00:00'),
(N'Healthy Hub', N'Jugoterapia y Desayunos Fit', '06:30:00', '21:00:00'),
(N'Tacos El Güero Univ', N'Tacos al Pastor y de Asada', '06:30:00', '21:00:00'),
(N'Donas & Más', N'Panadería y Dulces', '06:30:00', '21:00:00');

PRINT '15 Restaurantes insertados (IDs 1-15).';

-- 4. Inserción de 5 Pedidos con captura dinámica de IDs
DECLARE @InsertedIds TABLE (RowID INT IDENTITY(1,1), PedidoID INT);

INSERT INTO dbo.Pedido ([Id Usuario], [FechaHora], [Costo de Envio])
OUTPUT INSERTED.[Id Pedido] INTO @InsertedIds(PedidoID)
VALUES 
(101, GETDATE(), 15.50),
(102, GETDATE(), 0.00),
(103, GETDATE(), 20.00),
(104, GETDATE(), 12.00),
(105, GETDATE(), 18.00);

-- Mapeo de IDs para Detalles
DECLARE @P1 INT, @P2 INT, @P3 INT, @P4 INT, @P5 INT;
SELECT @P1 = PedidoID FROM @InsertedIds WHERE RowID = 1;
SELECT @P2 = PedidoID FROM @InsertedIds WHERE RowID = 2;
SELECT @P3 = PedidoID FROM @InsertedIds WHERE RowID = 3;
SELECT @P4 = PedidoID FROM @InsertedIds WHERE RowID = 4;
SELECT @P5 = PedidoID FROM @InsertedIds WHERE RowID = 5;

-- 5. Inserción de Detalles
INSERT INTO dbo.[Detalle de Pedido] ([Id Pedido], [Id Platillo], [Cantidad], [Subtotal])
VALUES 
(@P1, 10, 2, 120.00),
(@P1, 15, 1, 45.00),
(@P2, 5, 3, 210.00),
(@P3, 22, 1, 85.00),
(@P4, 3, 2, 150.00),
(@P5, 8, 1, 95.00);

PRINT '5 Pedidos y sus detalles insertados correctamente (IDs desde 1).';

COMMIT TRANSACTION;
GO
