using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.DTOs;

public class UsuarioDto
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public DateTime FechaRegistro { get; set; }
    public double PromedioReputacion { get; set; }
}
