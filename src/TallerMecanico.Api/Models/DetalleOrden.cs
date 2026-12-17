namespace TallerMecanico.Api.Models;

/// <summary>Un concepto cobrado en la orden: mano de obra o refacción.</summary>
public class DetalleOrden
{
    public int Id { get; set; }
    public int OrdenServicioId { get; set; }
    public OrdenServicio OrdenServicio { get; set; } = null!;

    public TipoDetalle Tipo { get; set; }
    public string Descripcion { get; set; } = string.Empty;
    public decimal Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; }

    public decimal Subtotal => Cantidad * PrecioUnitario;
}
