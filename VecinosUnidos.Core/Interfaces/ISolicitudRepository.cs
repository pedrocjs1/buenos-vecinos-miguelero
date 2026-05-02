using VecinosUnidos.Core.Models;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.Interfaces;

public interface ISolicitudRepository
{
    Task<Solicitud?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Solicitud?> GetByIdWithUsuariosAsync(int id, CancellationToken ct = default);
    Task<List<Solicitud>> ListAsync(EstadoSolicitud? estado, CancellationToken ct = default);
    Task<List<Solicitud>> ListPendientesAsync(CancellationToken ct = default);
    Task AddAsync(Solicitud solicitud, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
