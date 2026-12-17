/* =============================================================
   Taller Mecánico - Datos de prueba
   Clientes, vehículos y órdenes ficticios para probar la API.
   ============================================================= */

USE TallerMecanico;
GO

SET NOCOUNT ON;

INSERT INTO dbo.Clientes (Nombre, Telefono, Email) VALUES
    (N'Juan Pérez López',      N'2381000001', N'juan.perez@ejemplo.com'),
    (N'María Hernández Ruiz',  N'2381000002', N'maria.hdz@ejemplo.com'),
    (N'Transportes del Valle', N'2381000003', NULL);

INSERT INTO dbo.Vehiculos (ClienteId, Marca, Modelo, Anio, Placas, Vin, Kilometraje) VALUES
    (1, N'Nissan',     N'Versa',    2019, N'TXA1234', NULL, 81500),
    (2, N'Volkswagen', N'Jetta',    2017, N'TXB5678', NULL, 120300),
    (3, N'Ford',       N'Ranger',   2021, N'TXC9012', NULL, 64000),
    (3, N'Chevrolet',  N'Aveo',     2020, N'TXD3456', NULL, 98000);

-- Órdenes entregadas en 2026 (alimentan el reporte de ingresos)
INSERT INTO dbo.OrdenesServicio
    (VehiculoId, FechaIngreso, FechaEntrega, Estado, DescripcionFalla, Diagnostico, KilometrajeIngreso)
VALUES
    (1, '2026-03-02 09:15', '2026-03-03 17:40', N'Entregada', N'Ruido al frenar',             N'Balatas delanteras desgastadas', 78000),
    (2, '2026-04-10 10:00', '2026-04-12 13:20', N'Entregada', N'Testigo de check engine',     N'Sensor de oxígeno dañado',       118900),
    (3, '2026-06-18 08:30', '2026-06-18 16:00', N'Entregada', N'Servicio de 60,000 km',       N'Mantenimiento preventivo',       60100),
    (1, '2026-09-05 11:45', '2026-09-06 12:10', N'Entregada', N'Afinación mayor',             N'Afinación y cambio de bujías',   81500);

-- Orden abierta (el vehículo sigue en el taller)
INSERT INTO dbo.OrdenesServicio
    (VehiculoId, FechaIngreso, Estado, DescripcionFalla, KilometrajeIngreso)
VALUES
    (4, '2026-11-28 09:00', N'EnReparacion', N'Se calienta el motor', 98000);

INSERT INTO dbo.DetallesOrden (OrdenServicioId, Tipo, Descripcion, Cantidad, PrecioUnitario) VALUES
    (1, N'ManoDeObra', N'Cambio de balatas delanteras',     1, 450.00),
    (1, N'Refaccion',  N'Juego de balatas delanteras',      1, 780.00),
    (2, N'ManoDeObra', N'Diagnóstico por escáner',          1, 350.00),
    (2, N'Refaccion',  N'Sensor de oxígeno',                1, 1250.00),
    (2, N'ManoDeObra', N'Reemplazo de sensor',              1, 300.00),
    (3, N'ManoDeObra', N'Servicio de mantenimiento',        1, 900.00),
    (3, N'Refaccion',  N'Aceite sintético 5W-30 (litro)',   6, 165.00),
    (3, N'Refaccion',  N'Filtro de aceite',                 1, 210.00),
    (4, N'ManoDeObra', N'Afinación mayor',                  1, 1100.00),
    (4, N'Refaccion',  N'Bujía de iridio',                  4, 240.00),
    (5, N'ManoDeObra', N'Diagnóstico de sistema de enfriamiento', 1, 400.00),
    (5, N'Refaccion',  N'Termostato',                       1, 520.00);

PRINT N'Datos de prueba cargados.';
GO
