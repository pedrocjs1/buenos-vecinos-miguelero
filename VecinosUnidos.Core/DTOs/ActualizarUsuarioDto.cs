using System.ComponentModel.DataAnnotations;

namespace VecinosUnidos.Core.DTOs;

public class ActualizarUsuarioDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string Telefono { get; set; } = string.Empty;
}
