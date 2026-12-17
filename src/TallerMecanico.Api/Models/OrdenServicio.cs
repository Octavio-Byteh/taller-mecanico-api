namespace TallerMecanico.Api.Models;

public class OrdenServicio
{
    public int Id { get; set; }
    public int VehiculoId { get; set; }
    public Vehiculo Vehiculo { get; set; } = null!;

    public DateTime FechaIngreso { get; set; }
    public DateTime? FechaEntrega { get; set; }
    public EstadoOrden Estado { get; set; } = EstadoOrden.Recibida;

    public string DescripcionFalla { get; set; } = string.Empty;
    public string? Diagnostico { get; set; }
    public int KilometrajeIngreso { get; set; }

    public ICollection<DetalleOrden> Detalles { get; set; } = new List<DetalleOrden>();

    /// <summary>Suma de los subtotales. Se calcula; no se guarda en la base de datos.</summary>
    public decimal Total => Detalles.Sum(d => d.Subtotal);
}
