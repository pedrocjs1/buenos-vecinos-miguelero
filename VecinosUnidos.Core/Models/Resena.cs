namespace VecinosUnidos.Core.Models;

public class Resena
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string Comentario { get; set; } = string.Empty;
    public DateTime FechaCreacion { get; set; }

    public int AutorId { get; set; }
    public Usuario? Autor { get; set; }

    public int DestinatarioId { get; set; }
    public Usuario? Destinatario { get; set; }

    public int SolicitudId { get; set; }
    public Solicitud? Solicitud { get; set; }
}
