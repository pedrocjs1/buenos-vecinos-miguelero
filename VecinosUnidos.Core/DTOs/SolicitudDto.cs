using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.DTOs;

public class SolicitudDto
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public double Latitud { get; set; }
    public double Longitud { get; set; }
    public EstadoSolicitud Estado { get; set; }
    public DateTime FechaCreacion { get; set; }

    public int UsuarioSolicitanteId { get; set; }
    public string? UsuarioSolicitanteNombre { get; set; }

    public int? VoluntarioAsignadoId { get; set; }
    public string? VoluntarioAsignadoNombre { get; set; }
}
