namespace TallerMecanico.Api.Exceptions;

/// <summary>Se lanza cuando el registro solicitado no existe. Se responde con 404.</summary>
public class RecursoNoEncontradoException(string mensaje) : Exception(mensaje);

/// <summary>Se lanza cuando una operación viola una regla del negocio. Se responde con 400.</summary>
public class ReglaNegocioException(string mensaje) : Exception(mensaje);
