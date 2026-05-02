using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.Models;

public class Usuario
{
    public int Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public RolUsuario Rol { get; set; }
    public DateTime FechaRegistro { get; set; }
    public double PromedioReputacion { get; set; }

    public ICollection<Solicitud> SolicitudesCreadas { get; set; } = new List<Solicitud>();
    public ICollection<Solicitud> SolicitudesAceptadas { get; set; } = new List<Solicitud>();
    public ICollection<Resena> ResenasEscritas { get; set; } = new List<Resena>();
    public ICollection<Resena> ResenasRecibidas { get; set; } = new List<Resena>();
}
