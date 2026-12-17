using System.ComponentModel.DataAnnotations;
using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.DTOs;

// ---------- Clientes ----------

public record ClienteCrearDto(
    [Required, StringLength(120, MinimumLength = 3)] string Nombre,
    [Required, Phone, StringLength(20)] string Telefono,
    [EmailAddress, StringLength(150)] string? Email);

public record ClienteDto(int Id, string Nombre, string Telefono, string? Email, int TotalVehiculos);

// ---------- Vehículos ----------

public record VehiculoCrearDto(
    [Range(1, int.MaxValue)] int ClienteId,
    [Required, StringLength(50)] string Marca,
    [Required, StringLength(50)] string Modelo,
    [Range(1950, 2100)] int Anio,
    [Required, StringLength(15, MinimumLength = 5)] string Placas,
    [StringLength(17, MinimumLength = 17)] string? Vin,
    [Range(0, 2_000_000)] int Kilometraje);

public record VehiculoDto(
    int Id,
    int ClienteId,
    string Cliente,
    string Marca,
    string Modelo,
    int Anio,
    string Placas,
    string? Vin,
    int Kilometraje);

// ---------- Órdenes de servicio ----------

public record OrdenCrearDto(
    [Range(1, int.MaxValue)] int VehiculoId,
    [Required, StringLength(500, MinimumLength = 5)] string DescripcionFalla,
    [Range(0, 2_000_000)] int KilometrajeIngreso);

public record DetalleCrearDto(
    TipoDetalle Tipo,
    [Required, StringLength(200, MinimumLength = 3)] string Descripcion,
    [Range(0.01, 9999)] decimal Cantidad,
    [Range(0, 1_000_000)] decimal PrecioUnitario);

public record CambiarEstadoDto(
    EstadoOrden NuevoEstado,
    [StringLength(1000)] string? Diagnostico);

public record DetalleDto(
    int Id,
    TipoDetalle Tipo,
    string Descripcion,
    decimal Cantidad,
    decimal PrecioUnitario,
    decimal Subtotal);

public record OrdenDto(
    int Id,
    int VehiculoId,
    string Vehiculo,
    string Placas,
    string Cliente,
    EstadoOrden Estado,
    DateTime FechaIngreso,
    DateTime? FechaEntrega,
    string DescripcionFalla,
    string? Diagnostico,
    int KilometrajeIngreso,
    decimal Total,
    IReadOnlyList<DetalleDto> Detalles);

// ---------- Reportes ----------

/// <summary>Una fila del procedimiento almacenado sp_ReporteIngresosMensuales.</summary>
public class IngresoMensualDto
{
    public int Mes { get; set; }
    public int OrdenesEntregadas { get; set; }
    public decimal Ingresos { get; set; }
}
