using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Models;
using TallerMecanico.Api.Services;

namespace TallerMecanico.Api.Controllers;

[ApiController]
[Route("api/ordenes")]
[Produces("application/json")]
public class OrdenesController(IOrdenService ordenes) : ControllerBase
{
    /// <summary>Lista las órdenes de servicio. Se puede filtrar por estado.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrdenDto>>> Listar([FromQuery] EstadoOrden? estado, CancellationToken ct) =>
        Ok(await ordenes.ListarAsync(estado, vehiculoId: null, ct));

    /// <summary>Obtiene una orden con sus conceptos y total.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenDto>> Obtener(int id, CancellationToken ct) =>
        Ok(await ordenes.ObtenerAsync(id, ct));

    /// <summary>Abre una orden de servicio cuando el vehículo llega al taller.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenDto>> Crear(OrdenCrearDto dto, CancellationToken ct)
    {
        var orden = await ordenes.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = orden.Id }, orden);
    }

    /// <summary>Agrega un concepto de mano de obra o una refacción a la orden.</summary>
    [HttpPost("{id:int}/detalles")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenDto>> AgregarDetalle(int id, DetalleCrearDto dto, CancellationToken ct) =>
        Ok(await ordenes.AgregarDetalleAsync(id, dto, ct));

    /// <summary>
    /// Avanza la orden en su flujo: Recibida → EnDiagnostico → EnReparacion → Terminada → Entregada.
    /// Se puede cancelar antes de terminarla.
    /// </summary>
    [HttpPatch("{id:int}/estado")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrdenDto>> CambiarEstado(int id, CambiarEstadoDto dto, CancellationToken ct) =>
        Ok(await ordenes.CambiarEstadoAsync(id, dto, ct));
}
