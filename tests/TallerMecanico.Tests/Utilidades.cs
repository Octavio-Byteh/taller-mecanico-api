using Microsoft.EntityFrameworkCore;
using TallerMecanico.Api.Data;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Tests;

/// <summary>Reloj fijo para que las fechas de las pruebas sean predecibles.</summary>
internal sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => ahora;
}

internal static class Utilidades
{
    public static readonly DateTimeOffset FechaPrueba = new(2026, 12, 1, 15, 0, 0, TimeSpan.Zero);

    /// <summary>Base de datos en memoria, nueva en cada prueba, con un cliente y un vehículo.</summary>
    public static TallerDbContext CrearContexto()
    {
        var opciones = new DbContextOptionsBuilder<TallerDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        var db = new TallerDbContext(opciones);

        var cliente = new Cliente
        {
            Nombre = "Juan Pérez",
            Telefono = "2381234567",
            FechaRegistro = FechaPrueba.UtcDateTime
        };
        cliente.Vehiculos.Add(new Vehiculo
        {
            Marca = "Nissan",
            Modelo = "Versa",
            Anio = 2019,
            Placas = "TXA1234",
            Kilometraje = 80_000
        });

        db.Clientes.Add(cliente);
        db.SaveChanges();
        return db;
    }
}
