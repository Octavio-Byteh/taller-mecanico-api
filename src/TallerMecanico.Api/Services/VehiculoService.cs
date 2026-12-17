using Microsoft.EntityFrameworkCore;
using TallerMecanico.Api.Data;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Exceptions;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.Services;

public class VehiculoService(TallerDbContext db) : IVehiculoService
{
    public async Task<IReadOnlyList<VehiculoDto>> ListarPorClienteAsync(int clienteId, CancellationToken ct = default)
    {
        if (!await db.Clientes.AnyAsync(c => c.Id == clienteId, ct))
            throw new RecursoNoEncontradoException($"No existe el cliente {clienteId}.");

        var vehiculos = await db.Vehiculos
            .AsNoTracking()
            .Include(v => v.Cliente)
            .Where(v => v.ClienteId == clienteId)
            .OrderBy(v => v.Marca).ThenBy(v => v.Modelo)
            .ToListAsync(ct);

        return vehiculos.Select(v => v.ADto()).ToList();
    }

    public async Task<VehiculoDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        var vehiculo = await db.Vehiculos
            .AsNoTracking()
            .Include(v => v.Cliente)
            .FirstOrDefaultAsync(v => v.Id == id, ct)
            ?? throw new RecursoNoEncontradoException($"No existe el vehículo {id}.");

        return vehiculo.ADto();
    }

    public async Task<VehiculoDto> CrearAsync(VehiculoCrearDto dto, CancellationToken ct = default)
    {
        var cliente = await db.Clientes.FirstOrDefaultAsync(c => c.Id == dto.ClienteId, ct)
            ?? throw new RecursoNoEncontradoException($"No existe el cliente {dto.ClienteId}.");

        // Las placas se guardan sin espacios ni guiones y en mayúsculas para evitar duplicados disfrazados
        var placas = NormalizarPlacas(dto.Placas);
        if (await db.Vehiculos.AnyAsync(v => v.Placas == placas, ct))
            throw new ReglaNegocioException($"Ya existe un vehículo registrado con las placas {placas}.");

        var vehiculo = new Vehiculo
        {
            ClienteId = cliente.Id,
            Cliente = cliente,
            Marca = dto.Marca.Trim(),
            Modelo = dto.Modelo.Trim(),
            Anio = dto.Anio,
            Placas = placas,
            Vin = string.IsNullOrWhiteSpace(dto.Vin) ? null : dto.Vin.Trim().ToUpperInvariant(),
            Kilometraje = dto.Kilometraje
        };

        db.Vehiculos.Add(vehiculo);
        await db.SaveChangesAsync(ct);

        return vehiculo.ADto();
    }

    public static string NormalizarPlacas(string placas) =>
        new string(placas.Where(char.IsLetterOrDigit).ToArray()).ToUpperInvariant();
}
