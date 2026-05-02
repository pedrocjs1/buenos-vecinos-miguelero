using System.ComponentModel.DataAnnotations;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.DTOs;

public class RegisterDto
{
    [Required]
    [StringLength(100, MinimumLength = 2)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [StringLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [Phone]
    [StringLength(30)]
    public string Telefono { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(RolUsuario))]
    public RolUsuario Rol { get; set; }
}
