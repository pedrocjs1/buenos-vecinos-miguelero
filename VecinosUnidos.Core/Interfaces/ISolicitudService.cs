using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.Interfaces;

public interface ISolicitudService
{
    Task<SolicitudDto> CrearAsync(CrearSolicitudDto dto, CancellationToken ct = default);
    Task<List<SolicitudDto>> ListarAsync(EstadoSolicitud? estado, CancellationToken ct = default);
    Task<List<SolicitudCercanaDto>> ListarCercanasAsync(double lat, double lng, double distanciaKm, CancellationToken ct = default);
    Task<SolicitudDto> AceptarAsync(int id, CancellationToken ct = default);
    Task<SolicitudDto> AtenderAsync(int id, CancellationToken ct = default);
    Task<SolicitudDto> CancelarAsync(int id, CancellationToken ct = default);
}
