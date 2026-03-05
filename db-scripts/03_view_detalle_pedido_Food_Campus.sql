/*
   Script: 03_view_detalle_pedido_Food_Campus.sql (Actualizado)
   Descripción: Vista arquitectónica y Sinónimo para acceso simplificado.
   Arquitecto: Gemini CLI (DB Senior Architect)
   Estándar: 01-sql-server-architect.md
*/

USE [desarrollador_utm_scr];
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

-- 1. Limpieza de objetos previos para asegurar idempotencia
IF OBJECT_ID('dbo.DetallePedido', 'SN') IS NOT NULL DROP SYNONYM dbo.DetallePedido;
IF OBJECT_ID('dbo.vw_ResumenDetallePedido', 'V') IS NOT NULL DROP VIEW dbo.vw_ResumenDetallePedido;
GO

/*
   Objeto Técnico: dbo.vw_ResumenDetallePedido
   Propósito: Capa de abstracción para visualización de detalles.
*/
CREATE VIEW dbo.vw_ResumenDetallePedido AS
SELECT 
    [Id Detalle]  AS DetalleID,
    [Id Pedido]   AS PedidoID,
    [Id Platillo] AS PlatilloID,
    [Cantidad]    AS CantidadSolicitada,
    CAST([Subtotal] AS DECIMAL(19,4)) AS SubtotalLinea
FROM 
    dbo.[Detalle de Pedido];
GO

/*
   Sinónimo: dbo.DetallePedido
   Propósito: Acceso simplificado para el usuario final.
*/
CREATE SYNONYM dbo.DetallePedido FOR dbo.vw_ResumenDetallePedido;
GO

PRINT 'Arquitectura actualizada. Ahora puede consultar usando el nombre corto [DetallePedido].';
GO

-- Verificación inmediata
SELECT * FROM DetallePedido;
