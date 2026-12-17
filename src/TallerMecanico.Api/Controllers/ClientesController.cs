using Microsoft.AspNetCore.Mvc;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Services;

namespace TallerMecanico.Api.Controllers;

[ApiController]
[Route("api/clientes")]
[Produces("application/json")]
public class ClientesController(IClienteService clientes, IVehiculoService vehiculos) : ControllerBase
{
    /// <summary>Lista los clientes. Se puede filtrar por nombre o teléfono.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ClienteDto>>> Listar([FromQuery] string? buscar, CancellationToken ct) =>
        Ok(await clientes.ListarAsync(buscar, ct));

    /// <summary>Obtiene un cliente por su id.</summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ClienteDto>> Obtener(int id, CancellationToken ct) =>
        Ok(await clientes.ObtenerAsync(id, ct));

    /// <summary>Registra un cliente nuevo.</summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClienteDto>> Crear(ClienteCrearDto dto, CancellationToken ct)
    {
        var cliente = await clientes.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Obtener), new { id = cliente.Id }, cliente);
    }

    /// <summary>Lista los vehículos de un cliente.</summary>
    [HttpGet("{id:int}/vehiculos")]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<VehiculoDto>>> Vehiculos(int id, CancellationToken ct) =>
        Ok(await vehiculos.ListarPorClienteAsync(id, ct));
}
