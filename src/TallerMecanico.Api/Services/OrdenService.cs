using Microsoft.EntityFrameworkCore;
using TallerMecanico.Api.Data;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Exceptions;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.Services;

/// <summary>
/// Reglas del negocio de las órdenes de servicio:
/// un vehículo solo puede tener una orden abierta, el kilometraje no puede retroceder,
/// los estados siguen un flujo fijo y una orden cerrada ya no se modifica.
/// </summary>
public class OrdenService(TallerDbContext db, TimeProvider reloj) : IOrdenService
{
    /// <summary>A qué estados se puede pasar desde cada estado.</summary>
    private static readonly Dictionary<EstadoOrden, EstadoOrden[]> TransicionesPermitidas = new()
    {
        [EstadoOrden.Recibida] = [EstadoOrden.EnDiagnostico, EstadoOrden.Cancelada],
        [EstadoOrden.EnDiagnostico] = [EstadoOrden.EnReparacion, EstadoOrden.Cancelada],
        [EstadoOrden.EnReparacion] = [EstadoOrden.Terminada, EstadoOrden.Cancelada],
        [EstadoOrden.Terminada] = [EstadoOrden.Entregada],
        [EstadoOrden.Entregada] = [],
        [EstadoOrden.Cancelada] = []
    };

    private DateTime Ahora => reloj.GetUtcNow().UtcDateTime;

    public async Task<IReadOnlyList<OrdenDto>> ListarAsync(EstadoOrden? estado, int? vehiculoId, CancellationToken ct = default)
    {
        var consulta = ConsultaCompleta().AsNoTracking();

        if (estado is not null)
            consulta = consulta.Where(o => o.Estado == estado);

        if (vehiculoId is not null)
            consulta = consulta.Where(o => o.VehiculoId == vehiculoId);

        var ordenes = await consulta
            .OrderByDescending(o => o.FechaIngreso)
            .ToListAsync(ct);

        return ordenes.Select(o => o.ADto()).ToList();
    }

    public async Task<OrdenDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var orden = await ObtenerEntidadAsync(id, ct);
        return orden.ADto();
    }

    public async Task<OrdenDto> CrearAsync(OrdenCrearDto dto, CancellationToken ct = default)
    {
        var vehiculo = await db.Vehiculos.FirstOrDefaultAsync(v => v.Id == dto.VehiculoId, ct)
            ?? throw new RecursoNoEncontradoException($"No existe el vehículo {dto.VehiculoId}.");

        var tieneOrdenAbierta = await db.OrdenesServicio.AnyAsync(o =>
            o.VehiculoId == dto.VehiculoId &&
            o.Estado != EstadoOrden.Entregada &&
            o.Estado != EstadoOrden.Cancelada, ct);

        if (tieneOrdenAbierta)
            throw new ReglaNegocioException($"El vehículo {vehiculo.Placas} ya tiene una orden abierta.");

        if (dto.KilometrajeIngreso < vehiculo.Kilometraje)
            throw new ReglaNegocioException(
                $"El kilometraje de ingreso ({dto.KilometrajeIngreso:N0} km) no puede ser menor al último registrado ({vehiculo.Kilometraje:N0} km).");

        var orden = new OrdenServicio
        {
            VehiculoId = vehiculo.Id,
            FechaIngreso = Ahora,
            Estado = EstadoOrden.Recibida,
            DescripcionFalla = dto.DescripcionFalla.Trim(),
            KilometrajeIngreso = dto.KilometrajeIngreso
        };

        vehiculo.Kilometraje = dto.KilometrajeIngreso;
        db.OrdenesServicio.Add(orden);
        await db.SaveChangesAsync(ct);

        return await ObtenerAsync(orden.Id, ct);
    }

    public async Task<OrdenDto> AgregarDetalleAsync(int ordenId, DetalleCrearDto dto, CancellationToken ct = default)
    {
        var orden = await ObtenerEntidadAsync(ordenId, ct);

        if (orden.Estado is EstadoOrden.Entregada or EstadoOrden.Cancelada)
            throw new ReglaNegocioException($"No se pueden agregar conceptos a una orden en estado {orden.Estado}.");

        if (dto.Cantidad <= 0)
            throw new ReglaNegocioException("La cantidad debe ser mayor a cero.");

        if (dto.PrecioUnitario < 0)
            throw new ReglaNegocioException("El precio unitario no puede ser negativo.");

        orden.Detalles.Add(new DetalleOrden
        {
            Tipo = dto.Tipo,
            Descripcion = dto.Descripcion.Trim(),
            Cantidad = dto.Cantidad,
            PrecioUnitario = dto.PrecioUnitario
        });

        await db.SaveChangesAsync(ct);
        return orden.ADto();
    }

    public async Task<OrdenDto> CambiarEstadoAsync(int ordenId, CambiarEstadoDto dto, CancellationToken ct = default)
    {
        var orden = await ObtenerEntidadAsync(ordenId, ct);

        if (!TransicionesPermitidas[orden.Estado].Contains(dto.NuevoEstado))
            throw new ReglaNegocioException($"No se puede pasar una orden de {orden.Estado} a {dto.NuevoEstado}.");

        if (dto.NuevoEstado == EstadoOrden.Terminada && orden.Detalles.Count == 0)
            throw new ReglaNegocioException("No se puede terminar una orden sin conceptos de mano de obra o refacciones.");

        if (!string.IsNullOrWhiteSpace(dto.Diagnostico))
            orden.Diagnostico = dto.Diagnostico.Trim();

        orden.Estado = dto.NuevoEstado;

        if (dto.NuevoEstado == EstadoOrden.Entregada)
            orden.FechaEntrega = Ahora;

        await db.SaveChangesAsync(ct);
        return orden.ADto();
    }

    private IQueryable<OrdenServicio> ConsultaCompleta() =>
        db.OrdenesServicio
            .Include(o => o.Vehiculo).ThenInclude(v => v.Cliente)
            .Include(o => o.Detalles);

    private async Task<OrdenServicio> ObtenerEntidadAsync(int id, CancellationToken ct) =>
        await ConsultaCompleta().FirstOrDefaultAsync(o => o.Id == id, ct)
        ?? throw new RecursoNoEncontradoException($"No existe la orden {id}.");
}
