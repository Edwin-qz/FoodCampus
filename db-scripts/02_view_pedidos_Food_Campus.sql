/*
   Script: 02_create_view_pedidos.sql
   Descripción: Creación de vista arquitectónica para la visualización de pedidos.
   Arquitecto: Gemini CLI (DB Senior Architect)
   Estándar: 01-sql-server-architect.md
*/

USE [desarrollador_utm_scr];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- 1. Verificación de existencia para asegurar idempotencia
IF OBJECT_ID('dbo.vw_ResumenPedidos', 'V') IS NOT NULL
BEGIN
    DROP VIEW dbo.vw_ResumenPedidos;
    PRINT 'Vista anterior eliminada para actualización.';
END
GO

/*
   Vista: dbo.vw_ResumenPedidos
   Propósito: Proporcionar una interfaz de lectura para los datos maestros de pedidos,
              asegurando que los nombres de columna sean legibles para reportes.
*/
CREATE VIEW dbo.vw_ResumenPedidos AS
SELECT 
    [Id Pedido]   AS PedidoID,
    [Id Usuario]  AS UsuarioID,
    [FechaHora]   AS FechaTransaccion,
    CAST([Costo de Envio] AS DECIMAL(19,4)) AS CostoEnvio
FROM 
    dbo.Pedido;
GO

PRINT 'Vista [dbo].[vw_ResumenPedidos] creada exitosamente.';
GO

-- 2. Consulta de verificación inmediata
SELECT * FROM dbo.vw_ResumenPedidos;
