using Microsoft.EntityFrameworkCore;
using TallerMecanico.Api.Data;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Exceptions;

namespace TallerMecanico.Api.Services;

/// <summary>
/// Los reportes se resuelven en SQL Server con procedimientos almacenados:
/// la agregación se hace donde están los datos y solo viajan 12 filas.
/// </summary>
public class ReporteService(TallerDbContext db) : IReporteService
{
    public async Task<IReadOnlyList<IngresoMensualDto>> IngresosMensualesAsync(int anio, CancellationToken ct = default)
    {
        if (anio < 2000 || anio > 2100)
            throw new ReglaNegocioException("El año debe estar entre 2000 y 2100.");

        // SqlQuery con interpolación genera un parámetro (@p0): no hay riesgo de inyección SQL
        return await db.Database
            .SqlQuery<IngresoMensualDto>($"EXEC dbo.sp_ReporteIngresosMensuales @Anio = {anio}")
            .ToListAsync(ct);
    }
}
