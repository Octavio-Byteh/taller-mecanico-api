using TallerMecanico.Api.Models;

namespace TallerMecanico.Api.DTOs;

/// <summary>Conversión de entidades a DTOs. Se hace a mano para no depender de librerías externas.</summary>
public static class Mapeos
{
    public static VehiculoDto ADto(this Vehiculo v) => new(
        v.Id,
        v.ClienteId,
        v.Cliente?.Nombre ?? string.Empty,
        v.Marca,
        v.Modelo,
        v.Anio,
        v.Placas,
        v.Vin,
        v.Kilometraje);

    public static DetalleDto ADto(this DetalleOrden d) => new(
        d.Id,
        d.Tipo,
        d.Descripcion,
        d.Cantidad,
        d.PrecioUnitario,
        d.Subtotal);

    public static OrdenDto ADto(this OrdenServicio o) => new(
        o.Id,
        o.VehiculoId,
        $"{o.Vehiculo.Marca} {o.Vehiculo.Modelo} {o.Vehiculo.Anio}",
        o.Vehiculo.Placas,
        o.Vehiculo.Cliente?.Nombre ?? string.Empty,
        o.Estado,
        o.FechaIngreso,
        o.FechaEntrega,
        o.DescripcionFalla,
        o.Diagnostico,
        o.KilometrajeIngreso,
        o.Total,
        o.Detalles.OrderBy(d => d.Id).Select(d => d.ADto()).ToList());
}
