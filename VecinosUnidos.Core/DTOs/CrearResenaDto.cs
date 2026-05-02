using System.ComponentModel.DataAnnotations;

namespace VecinosUnidos.Core.DTOs;

public class CrearResenaDto
{
    [Range(1, 5)]
    public int Rating { get; set; }

    [StringLength(1000)]
    public string Comentario { get; set; } = string.Empty;

    [Required]
    public int DestinatarioId { get; set; }

    [Required]
    public int SolicitudId { get; set; }
}
