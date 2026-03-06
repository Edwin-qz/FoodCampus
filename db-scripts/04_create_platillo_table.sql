/*
   Script: 04_create_platillo_table.sql
   Descripción: Creación de la tabla Platillo y carga de datos iniciales (2-3 platillos por restaurante).
   Base de Datos: desarrollador_utm_scr
*/

USE [desarrollador_utm_scr];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRANSACTION;

-- 1. Crear tabla Platillo si no existe
IF OBJECT_ID('dbo.Platillo', 'U') IS NOT NULL
    DROP TABLE dbo.Platillo;
GO

CREATE TABLE dbo.Platillo (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [IdRestaurante] INT NOT NULL,
    [Nombre] NVARCHAR(150) NOT NULL,
    [Descripcion] NVARCHAR(500) NULL,
    [Precio] DECIMAL(10, 2) NOT NULL,
    CONSTRAINT PK_Platillo PRIMARY KEY CLUSTERED ([Id]),
    CONSTRAINT FK_Platillo_Restaurante FOREIGN KEY ([IdRestaurante]) 
        REFERENCES dbo.Restaurante ([Id]) ON DELETE CASCADE,
    CONSTRAINT CHK_Precio_Positivo CHECK ([Precio] >= 0)
);
GO

-- 2. Carga de datos iniciales (3 platillos por cada uno de los 15 restaurantes)
INSERT INTO dbo.Platillo ([IdRestaurante], [Nombre], [Descripcion], [Precio])
VALUES 
-- La Terraza Central (1)
(1, N'Menú Ejecutivo', N'Sopa, plato fuerte del día, postre y agua fresca.', 85.00),
(1, N'Chilaquiles Verdes', N'Con pollo, crema, queso y frijoles.', 65.00),
(1, N'Enchiladas Suizas', N'Rellenas de pollo bañadas en salsa verde y queso gratinado.', 75.00),

-- El Rincón del Taco (2)
(2, N'Orden de Tacos al Pastor', N'5 tacos con piña, cebolla y cilantro.', 55.00),
(2, N'Gringa de Asada', N'Tortilla de harina con queso y carne asada.', 45.00),
(2, N'Quesabirria', N'Tortilla con queso y birria de res.', 30.00),

-- Pasta & Grill (3)
(3, N'Fettuccine Alfredo', N'Pasta en salsa blanca con pollo a la parrilla.', 110.00),
(3, N'Lasaña Boloñesa', N'Capas de pasta con carne y salsa roja.', 95.00),
(3, N'Corte New York', N'Corte de 300g con papas y vegetales.', 220.00),

-- Green Garden (4)
(4, N'Ensalada César', N'Lechuga, crutones, queso parmesano y aderezo.', 70.00),
(4, N'Bowl de Quinoa', N'Quinoa, aguacate, garbanzos y aderezo de limón.', 85.00),
(4, N'Smoothie Detox', N'Espinaca, manzana verde y piña.', 40.00),

-- Sushi Campus (5)
(5, N'California Roll', N'Surimi, pepino y aguacate.', 80.00),
(5, N'Ebi Furai Roll', N'Camarón empanizado y queso crema.', 95.00),
(5, N'Ramen Shoyu', N'Sopa de fideos con cerdo y huevo.', 120.00),

-- Cafetería Magna (6)
(6, N'Cappuccino Grande', N'Café espresso con leche espumada.', 45.00),
(6, N'Muffin de Arándanos', N'Recién horneado.', 35.00),
(6, N'Rebanada de Pastel de Chocolate', N'Casero y esponjoso.', 50.00),

-- Burguer Point (7)
(7, N'Clásica Burguer', N'Carne de res, queso, lechuga y tomate.', 75.00),
(7, N'Bacon BBQ Burguer', N'Con tocino crujiente y salsa BBQ.', 95.00),
(7, N'Papas Fritas Grandes', N'Con sazonador de la casa.', 40.00),

-- Wok University (8)
(8, N'Pollo Kung Pao', N'Pollo con cacahuates y verduras al wok.', 90.00),
(8, N'Arroz Frito Especial', N'Con pollo, res y camarón.', 85.00),
(8, N'Rollitos Primavera', N'3 piezas con salsa agridulce.', 35.00),

-- Pizzería L’Ateneo (9)
(9, N'Pizza Pepperoni', N'Masa artesanal y abundante pepperoni.', 130.00),
(9, N'Pizza Margarita', N'Tomate, albahaca y mozzarella.', 115.00),
(9, N'Calzone de Jamón', N'Relleno de queso y jamón.', 85.00),

-- Deli & Sandwich (10)
(10, N'Baguette de Roast Beef', N'Con cebolla caramelizada y aderezo.', 90.00),
(10, N'Club Sandwich', N'Pollo, tocino, jamón, queso y papas.', 85.00),
(10, N'Panini de Pavo', N'Pavo, queso panela y espinaca.', 75.00),

-- Smoothie Station (11)
(11, N'Acai Bowl', N'Con granola, fresa y plátano.', 95.00),
(11, N'Smoothie Tropical', N'Mango, fresa y naranja.', 50.00),
(11, N'Jugo de Naranja Natural', N'Recién exprimido.', 30.00),

-- El Fogón Universitario (12)
(12, N'Parrillada Individual', N'Arrachera, pollo, chorizo y guarniciones.', 150.00),
(12, N'Taco de Arrachera', N'En tortilla de maíz recién hecha.', 35.00),
(12, N'Frijoles Charros', N'Orden individual.', 25.00),

-- Healthy Hub (13)
(13, N'Avena con Frutas', N'Con miel y frutos secos.', 55.00),
(13, N'Omelette de Claras', N'Con espinacas y champiñones.', 70.00),
(13, N'Tostadas de Aguacate', N'Con huevo ponché.', 65.00),

-- Tacos El Güero Univ (14)
(14, N'Taco de Suadero', N'Bien doradito con cebolla y cilantro.', 20.00),
(14, N'Taco de Longaniza', N'Con salsa roja especial.', 20.00),
(14, N'Consomé de Res', N'Plato chico.', 15.00),

-- Donas & Más (15)
(15, N'Dona Glaseada', N'Clásica y suave.', 18.00),
(15, N'Concha de Vainilla', N'Pan dulce tradicional.', 15.00),
(15, N'Garibaldi', N'Pan con mermelada y chochitos.', 20.00);

PRINT '45 Platillos insertados correctamente (3 por restaurante).';

-- 3. Actualizar Detalle de Pedido para usar IDs de platillos reales si es necesario
-- (Opcional, pero recomendable para que los IDs coincidan con los del seeder anterior)
-- En el script anterior se usaron IDs como 10, 15, 5, 22, 3, 8. 
-- Como insertamos 45 platillos, estos IDs ahora son válidos.

COMMIT TRANSACTION;
GO
