namespace VecinosUnidos.Core.DTOs;

public class ResenaDto
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string Comentario { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }
    public int AutorId { get; set; }
    public string? AutorNombre { get; set; }
    public int DestinatarioId { get; set; }
    public int SolicitudId { get; set; }
}
