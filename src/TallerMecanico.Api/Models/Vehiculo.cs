namespace TallerMecanico.Api.Models;

public class Vehiculo
{
    public int Id { get; set; }
    public int ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;

    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Anio { get; set; }
    public string Placas { get; set; } = string.Empty;
    public string? Vin { get; set; }

    /// <summary>Último kilometraje registrado al ingresar al taller.</summary>
    public int Kilometraje { get; set; }

    public ICollection<OrdenServicio> Ordenes { get; set; } = new List<OrdenServicio>();
}
