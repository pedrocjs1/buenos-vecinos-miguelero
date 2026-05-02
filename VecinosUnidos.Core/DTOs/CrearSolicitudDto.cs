using System.ComponentModel.DataAnnotations;

namespace VecinosUnidos.Core.DTOs;

public class CrearSolicitudDto
{
    [Required]
    [StringLength(150, MinimumLength = 3)]
    public string Titulo { get; set; } = string.Empty;

    [Required]
    [StringLength(2000, MinimumLength = 5)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(-90, 90)]
    public double Latitud { get; set; }

    [Range(-180, 180)]
    public double Longitud { get; set; }
}
