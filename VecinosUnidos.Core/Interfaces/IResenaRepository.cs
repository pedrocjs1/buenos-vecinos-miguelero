using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Core.Interfaces;

public interface IResenaRepository
{
    Task<List<Resena>> ListByUsuarioAsync(int destinatarioId, CancellationToken ct = default);
    Task<bool> ExistsAsync(int autorId, int solicitudId, CancellationToken ct = default);
    Task<double> PromedioRatingAsync(int destinatarioId, CancellationToken ct = default);
    Task AddAsync(Resena resena, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
