using System.ComponentModel.DataAnnotations;

namespace ec.edu.espe.trackfast.DTOs.Entregas.Entrada;

public sealed class CrearRecorridoDto
{
    [Required(ErrorMessage = "El repartidor es obligatorio.")]
    public Guid IdRepartidorRef { get; set; }

    public DateOnly? Fecha { get; set; }

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar 500 caracteres.")]
    public string? Observaciones { get; set; }
}
