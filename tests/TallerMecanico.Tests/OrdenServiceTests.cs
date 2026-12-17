using TallerMecanico.Api.Data;
using TallerMecanico.Api.DTOs;
using TallerMecanico.Api.Exceptions;
using TallerMecanico.Api.Models;
using TallerMecanico.Api.Services;

namespace TallerMecanico.Tests;

public class OrdenServiceTests
{
    private readonly TallerDbContext _db = Utilidades.CrearContexto();
    private readonly OrdenService _servicio;
    private readonly int _vehiculoId;

    public OrdenServiceTests()
    {
        _servicio = new OrdenService(_db, new RelojFijo(Utilidades.FechaPrueba));
        _vehiculoId = _db.Vehiculos.Single().Id;
    }

    private Task<OrdenDto> CrearOrdenAsync(int kilometraje = 81_000) =>
        _servicio.CrearAsync(new OrdenCrearDto(_vehiculoId, "Ruido al frenar", kilometraje));

    private Task<OrdenDto> AgregarManoDeObraAsync(int ordenId, decimal precio = 450m) =>
        _servicio.AgregarDetalleAsync(ordenId, new DetalleCrearDto(TipoDetalle.ManoDeObra, "Cambio de balatas", 1, precio));

    // ---------- Crear ----------

    [Fact]
    public async Task CrearAsync_VehiculoValido_CreaOrdenRecibidaYActualizaKilometraje()
    {
        var orden = await CrearOrdenAsync(81_000);

        Assert.Equal(EstadoOrden.Recibida, orden.Estado);
        Assert.Equal(Utilidades.FechaPrueba.UtcDateTime, orden.FechaIngreso);
        Assert.Equal("TXA1234", orden.Placas);
        Assert.Equal("Juan Pérez", orden.Cliente);
        Assert.Equal(0m, orden.Total);
        Assert.Equal(81_000, _db.Vehiculos.Single().Kilometraje);
    }

    [Fact]
    public async Task CrearAsync_VehiculoInexistente_LanzaRecursoNoEncontrado()
    {
        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() =>
            _servicio.CrearAsync(new OrdenCrearDto(999, "Falla de prueba", 1_000)));
    }

    [Fact]
    public async Task CrearAsync_VehiculoConOrdenAbierta_LanzaReglaNegocio()
    {
        await CrearOrdenAsync();

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearOrdenAsync(81_500));
        Assert.Contains("orden abierta", error.Message);
    }

    [Fact]
    public async Task CrearAsync_KilometrajeMenorAlRegistrado_LanzaReglaNegocio()
    {
        await Assert.ThrowsAsync<ReglaNegocioException>(() => CrearOrdenAsync(79_000));
    }

    [Fact]
    public async Task CrearAsync_OrdenAnteriorEntregada_PermiteNuevaOrden()
    {
        var primera = await CrearOrdenAsync();
        await LlevarHastaEntregadaAsync(primera.Id);

        var segunda = await CrearOrdenAsync(82_000);

        Assert.Equal(EstadoOrden.Recibida, segunda.Estado);
    }

    // ---------- Detalles ----------

    [Fact]
    public async Task AgregarDetalleAsync_VariosConceptos_CalculaSubtotalesYTotal()
    {
        var orden = await CrearOrdenAsync();

        await AgregarManoDeObraAsync(orden.Id, 450m);
        var resultado = await _servicio.AgregarDetalleAsync(orden.Id,
            new DetalleCrearDto(TipoDetalle.Refaccion, "Balata delantera", 2, 180m));

        Assert.Equal(2, resultado.Detalles.Count);
        Assert.Equal(360m, resultado.Detalles[1].Subtotal);
        Assert.Equal(810m, resultado.Total);
    }

    [Fact]
    public async Task AgregarDetalleAsync_CantidadCero_LanzaReglaNegocio()
    {
        var orden = await CrearOrdenAsync();

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _servicio.AgregarDetalleAsync(orden.Id, new DetalleCrearDto(TipoDetalle.Refaccion, "Filtro", 0, 100m)));
    }

    [Fact]
    public async Task AgregarDetalleAsync_OrdenEntregada_LanzaReglaNegocio()
    {
        var orden = await CrearOrdenAsync();
        await LlevarHastaEntregadaAsync(orden.Id);

        await Assert.ThrowsAsync<ReglaNegocioException>(() => AgregarManoDeObraAsync(orden.Id));
    }

    // ---------- Estados ----------

    [Theory]
    [InlineData(EstadoOrden.EnReparacion)]
    [InlineData(EstadoOrden.Terminada)]
    [InlineData(EstadoOrden.Entregada)]
    public async Task CambiarEstadoAsync_SaltarPasosDesdeRecibida_LanzaReglaNegocio(EstadoOrden destino)
    {
        var orden = await CrearOrdenAsync();

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _servicio.CambiarEstadoAsync(orden.Id, new CambiarEstadoDto(destino, null)));
    }

    [Fact]
    public async Task CambiarEstadoAsync_TerminarSinConceptos_LanzaReglaNegocio()
    {
        var orden = await CrearOrdenAsync();
        await _servicio.CambiarEstadoAsync(orden.Id, new CambiarEstadoDto(EstadoOrden.EnDiagnostico, null));
        await _servicio.CambiarEstadoAsync(orden.Id, new CambiarEstadoDto(EstadoOrden.EnReparacion, null));

        var error = await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _servicio.CambiarEstadoAsync(orden.Id, new CambiarEstadoDto(EstadoOrden.Terminada, null)));
        Assert.Contains("sin conceptos", error.Message);
    }

    [Fact]
    public async Task CambiarEstadoAsync_FlujoCompleto_RegistraDiagnosticoYFechaEntrega()
    {
        var orden = await CrearOrdenAsync();

        var entregada = await LlevarHastaEntregadaAsync(orden.Id, "Balatas desgastadas");

        Assert.Equal(EstadoOrden.Entregada, entregada.Estado);
        Assert.Equal("Balatas desgastadas", entregada.Diagnostico);
        Assert.Equal(Utilidades.FechaPrueba.UtcDateTime, entregada.FechaEntrega);
    }

    [Fact]
    public async Task CambiarEstadoAsync_CancelarOrdenEntregada_LanzaReglaNegocio()
    {
        var orden = await CrearOrdenAsync();
        await LlevarHastaEntregadaAsync(orden.Id);

        await Assert.ThrowsAsync<ReglaNegocioException>(() =>
            _servicio.CambiarEstadoAsync(orden.Id, new CambiarEstadoDto(EstadoOrden.Cancelada, null)));
    }

    [Fact]
    public async Task CambiarEstadoAsync_OrdenInexistente_LanzaRecursoNoEncontrado()
    {
        await Assert.ThrowsAsync<RecursoNoEncontradoException>(() =>
            _servicio.CambiarEstadoAsync(999, new CambiarEstadoDto(EstadoOrden.EnDiagnostico, null)));
    }

    // ---------- Consultas ----------

    [Fact]
    public async Task ListarAsync_FiltroPorEstado_DevuelveSoloCoincidencias()
    {
        var orden = await CrearOrdenAsync();
        await _servicio.CambiarEstadoAsync(orden.Id, new CambiarEstadoDto(EstadoOrden.EnDiagnostico, null));

        var enDiagnostico = await _servicio.ListarAsync(EstadoOrden.EnDiagnostico, null);
        var recibidas = await _servicio.ListarAsync(EstadoOrden.Recibida, null);

        Assert.Single(enDiagnostico);
        Assert.Empty(recibidas);
    }

    private async Task<OrdenDto> LlevarHastaEntregadaAsync(int ordenId, string? diagnostico = null)
    {
        await _servicio.CambiarEstadoAsync(ordenId, new CambiarEstadoDto(EstadoOrden.EnDiagnostico, diagnostico));
        await _servicio.CambiarEstadoAsync(ordenId, new CambiarEstadoDto(EstadoOrden.EnReparacion, null));
        await AgregarManoDeObraAsync(ordenId);
        await _servicio.CambiarEstadoAsync(ordenId, new CambiarEstadoDto(EstadoOrden.Terminada, null));
        return await _servicio.CambiarEstadoAsync(ordenId, new CambiarEstadoDto(EstadoOrden.Entregada, null));
    }
}
