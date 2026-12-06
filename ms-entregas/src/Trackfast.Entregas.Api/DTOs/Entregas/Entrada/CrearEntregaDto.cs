using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Entregas.Entrada;

public sealed class CrearEntregaDto
{
    [Required(ErrorMessage = "El recorrido es obligatorio.")]
    public Guid IdRecorrido { get; set; }

    [Required(ErrorMessage = "El paquete es obligatorio.")]
    public Guid IdPaqueteRef { get; set; }

    public Guid? IdClienteRef { get; set; }
}
