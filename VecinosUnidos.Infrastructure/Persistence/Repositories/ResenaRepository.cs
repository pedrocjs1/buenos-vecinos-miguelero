using Microsoft.EntityFrameworkCore;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Persistence.Repositories;

public class ResenaRepository : IResenaRepository
{
    private readonly VecinosUnidosDbContext _context;

    public ResenaRepository(VecinosUnidosDbContext context)
    {
        _context = context;
    }

    public Task<List<Resena>> ListByUsuarioAsync(int destinatarioId, CancellationToken ct = default) =>
        _context.Resenas
            .Include(r => r.Autor)
            .AsNoTracking()
            .Where(r => r.DestinatarioId == destinatarioId)
            .OrderByDescending(r => r.FechaCreacion)
            .ToListAsync(ct);

    public Task<bool> ExistsAsync(int autorId, int solicitudId, CancellationToken ct = default) =>
        _context.Resenas.AnyAsync(r => r.AutorId == autorId && r.SolicitudId == solicitudId, ct);

    public async Task<double> PromedioRatingAsync(int destinatarioId, CancellationToken ct = default)
    {
        var ratings = await _context.Resenas
            .Where(r => r.DestinatarioId == destinatarioId)
            .Select(r => (double)r.Rating)
            .ToListAsync(ct);

        return ratings.Count == 0 ? 0d : ratings.Average();
    }

    public async Task AddAsync(Resena resena, CancellationToken ct = default)
    {
        await _context.Resenas.AddAsync(resena, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
