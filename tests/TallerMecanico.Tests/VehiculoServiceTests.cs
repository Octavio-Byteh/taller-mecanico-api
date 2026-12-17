using TallerMecanico.Api.Data;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Exceptions;
using TallerMecanico.Api.Services;

namespace TallerMecanico.Tests;

public class VehiculoServiceTests
{
    private readonly TallerDbContext _db = Utilidades.CrearContexto();
    private readonly VehiculoService _servicio;
    private readonly int _clienteId;

    public VehiculoServiceTests()
    {
        _servicio = new VehiculoService(_db);
        _clienteId = _db.Clientes.Single().Id;
    }

    private VehiculoCrearDto NuevoVehiculo(string placas, int? clienteId = null) =>
        new(clienteId ?? _clienteId, "Volkswagen", "Jetta", 2018, placas, null, 95_000);

    [Theory]
    [InlineData("txb-56-78", "TXB5678")]
    [InlineData(" TXB 5678 ", "TXB5678")]
    public void NormalizarPlacas_QuitaEspaciosYGuionesYPasaAMayusculas(string entrada, string esperado)
    {
        Assert.Equal(esperado, VehiculoService.NormalizarPlacas(entrada));
    }

    [Fact]
    public async Task CrearAsync_DatosValidos_GuardaConPlacasNormalizadas()
    {
        var vehiculo = await _servicio.CrearAsync(NuevoVehiculo("txb-5678"));

        Assert.Equal("TXB5678", vehiculo.Placas);
        Assert.Equal("Juan Pérez", vehiculo.Cliente);
        Assert.Equal(2, _db.Vehiculos.Count());
    }

    [Fact]
    public async Task CrearAsync_PlacasRepetidasConOtroFormato_LanzaReglaNegocio()
    {
        // "TXA1234" ya existe en los datos iniciales
        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _servicio.CrearAsync(NuevoVehiculo("txa-12-34")));
    }

    [Fact]
    public async Task CrearAsync_ClienteInexistente_LanzaRecursoNoEncontrado()
    {
        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() =>
            _servicio.CrearAsync(NuevoVehiculo("TXZ0001", clienteId: 999)));
    }

    [Fact]
    public async Task ListarPorClienteAsync_ClienteInexistente_LanzaRecursoNoEncontrado()
    {
        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() =>
            _servicio.ListarPorClienteAsync(999));
    }
}
