using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.Services;

public interface IClienteService
{
    Task<IReadOnlyList<ClienteDto>> ListarAsync(string? buscar, CancellationToken ct = default);
    Task<ClienteDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<ClienteDto> CrearAsync(ClienteCrearDto dto, CancellationToken ct = default);
}

public interface IVehiculoService
{
    Task<IReadOnlyList<VehiculoDto>> ListarPorClienteAsync(int clienteId, CancellationToken ct = default);
    Task<VehiculoDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<VehiculoDto> CrearAsync(VehiculoCrearDto dto, CancellationToken ct = default);
}

public interface IOrdenService
{
    Task<IReadOnlyList<OrdenDto>> ListarAsync(EstadoOrden? estado, int? vehiculoId, CancellationToken ct = default);
    Task<OrdenDto> ObtenerAsync(int id, CancellationToken ct = default);
    Task<OrdenDto> CrearAsync(OrdenCrearDto dto, CancellationToken ct = default);
    Task<OrdenDto> AgregarDetalleAsync(int ordenId, DetalleCrearDto dto, CancellationToken ct = default);
    Task<OrdenDto> CambiarEstadoAsync(int ordenId, CambiarEstadoDto dto, CancellationToken ct = default);
}

public interface IReporteService
{
    Task<IReadOnlyList<IngresoMensualDto>> IngresosMensualesAsync(int anio, CancellationToken ct = default);
}
