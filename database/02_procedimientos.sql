/* =============================================================
   Taller Mecánico - Procedimientos almacenados
   ============================================================= */

USE TallerMecanico;
GO

/* -------------------------------------------------------------
   sp_ReporteIngresosMensuales
   Órdenes entregadas e ingresos por mes de un año.
   Siempre devuelve los 12 meses, aunque alguno no tenga ventas.

   Notas de rendimiento:
   - El filtro de fechas usa un rango (>= inicio y < fin) en lugar de
     YEAR(FechaEntrega) = @Anio, para que SQL Server pueda usar el
     índice IX_OrdenesServicio_Estado_FechaEntrega (consulta SARGable).
   - El total por orden se agrega antes de unir con los meses, así no
     se cuentan órdenes duplicadas.
   ------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ReporteIngresosMensuales
    @Anio INT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Inicio DATETIME2(0) = DATEFROMPARTS(@Anio, 1, 1);
    DECLARE @Fin    DATETIME2(0) = DATEFROMPARTS(@Anio + 1, 1, 1);

    WITH Meses AS
    (
        SELECT 1 AS Mes
        UNION ALL
        SELECT Mes + 1 FROM Meses WHERE Mes < 12
    ),
    TotalPorOrden AS
    (
        SELECT
            o.Id,
            MONTH(o.FechaEntrega)                              AS Mes,
            ISNULL(SUM(d.Cantidad * d.PrecioUnitario), 0)      AS Total
        FROM dbo.OrdenesServicio AS o
        LEFT JOIN dbo.DetallesOrden AS d ON d.OrdenServicioId = o.Id
        WHERE o.Estado = N'Entregada'
          AND o.FechaEntrega >= @Inicio
          AND o.FechaEntrega <  @Fin
        GROUP BY o.Id, MONTH(o.FechaEntrega)
    )
    SELECT
        m.Mes,
        CAST(COUNT(t.Id) AS INT)                        AS OrdenesEntregadas,
        CAST(ISNULL(SUM(t.Total), 0) AS DECIMAL(14,2))  AS Ingresos
    FROM Meses AS m
    LEFT JOIN TotalPorOrden AS t ON t.Mes = m.Mes
    GROUP BY m.Mes
    ORDER BY m.Mes;
END
GO

/* -------------------------------------------------------------
   sp_ConceptosMasCobrados
   Los conceptos (servicios o refacciones) que más ingresos generaron
   en un rango de fechas. Útil para saber qué refacciones tener en stock.
   ------------------------------------------------------------- */
CREATE OR ALTER PROCEDURE dbo.sp_ConceptosMasCobrados
    @Desde DATE,
    @Hasta DATE,
    @Top   INT = 10
AS
BEGIN
    SET NOCOUNT ON;

    IF @Hasta < @Desde
    BEGIN
        RAISERROR(N'La fecha final no puede ser menor a la inicial.', 16, 1);
        RETURN;
    END;

    SELECT TOP (@Top)
        d.Tipo,
        d.Descripcion,
        SUM(d.Cantidad)                                  AS CantidadTotal,
        CAST(SUM(d.Cantidad * d.PrecioUnitario) AS DECIMAL(14,2)) AS Ingresos,
        COUNT(DISTINCT o.Id)                             AS Ordenes
    FROM dbo.DetallesOrden AS d
    INNER JOIN dbo.OrdenesServicio AS o ON o.Id = d.OrdenServicioId
    WHERE o.Estado = N'Entregada'
      AND o.FechaEntrega >= @Desde
      AND o.FechaEntrega <  DATEADD(DAY, 1, @Hasta)
    GROUP BY d.Tipo, d.Descripcion
    ORDER BY Ingresos DESC;
END
GO
