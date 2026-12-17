using Microsoft.EntityFrameworkCore;
using TallerMecanico.Api.Data;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Exceptions;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.Services;

public class ClienteService(TallerDbContext db, TimeProvider reloj) : IClienteService
{
    public async Task<IReadOnlyList<ClienteDto>> ListarAsync(string? buscar, CancellationToken ct = default)
    {
        IQueryable<Cliente> consulta = db.Clientes.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            var texto = buscar.Trim();
            consulta = consulta.Where(c => c.Nombre.Contains(texto) || c.Telefono.Contains(texto));
        }

        // Proyección directa: SQL Server solo devuelve las columnas que se usan
        return await consulta
            .OrderBy(c => c.Nombre)
            .Select(c => new ClienteDto(c.Id, c.Nombre, c.Telefono, c.Email, c.Vehiculos.Count))
            .ToListAsync(ct);
    }

    public async Task<ClienteDto> ObtenerAsync(int id, CancellationToken ct = default)
    {
        return await db.Clientes
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new ClienteDto(c.Id, c.Nombre, c.Telefono, c.Email, c.Vehiculos.Count))
            .FirstOrDefaultAsync(ct)
            ?? throw new RecursoNoEncontradoException($"No existe el cliente {id}.");
    }

    public async Task<ClienteDto> CrearAsync(ClienteCrearDto dto, CancellationToken ct = default)
    {
        var cliente = new Cliente
        {
            Nombre = dto.Nombre.Trim(),
            Telefono = dto.Telefono.Trim(),
            Email = string.IsNullOrWhiteSpace(dto.Email) ? null : dto.Email.Trim().ToLowerInvariant(),
            FechaRegistro = reloj.GetUtcNow().UtcDateTime
        };

        db.Clientes.Add(cliente);
        await db.SaveChangesAsync(ct);

        return new ClienteDto(cliente.Id, cliente.Nombre, cliente.Telefono, cliente.Email, 0);
    }
}
