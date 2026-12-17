using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Services;

namespace TallerMecanico.Api.Controllers;

[ApiController]
[Route("api/reportes")]
[Produces("application/json")]
public class ReportesController(IReporteService reportes) : ControllerBase
{
    /// <summary>
    /// Órdenes entregadas e ingresos de cada mes del año.
    /// Se calcula con el procedimiento almacenado sp_ReporteIngresosMensuales.
    /// </summary>
    [HttpGet("ingresos-mensuales/{anio:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<IngresoMensualDto>>> IngresosMensuales(int anio, CancellationToken ct) =>
        Ok(await reportes.IngresosMensualesAsync(anio, ct));
}
