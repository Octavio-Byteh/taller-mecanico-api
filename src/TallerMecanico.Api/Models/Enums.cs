namespace TallerMecanico.Api.Models;

/// <summary>Ciclo de vida de una orden de servicio.</summary>
public enum EstadoOrden
{
    Recibida,
    EnDiagnostico,
    EnReparacion,
    Terminada,
    Entregada,
    Cancelada
}

/// <summary>Tipo de concepto que se cobra en una orden.</summary>
public enum TipoDetalle
{
    ManoDeObra,
    Refaccion
}
