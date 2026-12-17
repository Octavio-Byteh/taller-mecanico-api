using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Services;

namespace TallerMecanico.Api.Controllers;

[ApiController]
[Route("api/vehiculos")]
[Produces("application/json")]
public class VehiculosController(IVehiculoService vehiculos, IOrdenService ordenes) : ControllerBase
{
    /// <summary>Obtiene un vehículo por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehiculoDto>> Obtener(int id, CancellationToken ct) =>
        Ok(await vehiculos.ObtenerAsync(id, ct));

    /// <summary>Registra un vehículo para un cliente. Las placas no se pueden repetir.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VehiculoDto>> Crear(VehiculoCrearDto dto, CancellationToken ct)
    {
        var vehiculo = await vehiculos.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = vehiculo.Id }, vehiculo);
    }

    /// <summary>Historial de servicio del vehículo, de la orden más reciente a la más antigua.</summary>
    [HttpGet("{id:int}/historial")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<OrdenDto>>> Historial(int id, CancellationToken ct)
    {
        await vehiculos.ObtenerAsync(id, ct); // 404 si el vehículo no existe
        return Ok(await ordenes.ListarAsync(estado: null, vehiculoId: id, ct));
    }
}
