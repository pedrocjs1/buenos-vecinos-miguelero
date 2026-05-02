using Microsoft.EntityFrameworkCore;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Infrastructure.Persistence.Repositories;

public class SolicitudRepository : ISolicitudRepository
{
    private readonly VecinosUnidosDbContext _context;

    public SolicitudRepository(VecinosUnidosDbContext context)
    {
        _context = context;
    }

    public Task<Solicitud?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _context.Solicitudes.FirstOrDefaultAsync(s => s.Id == id, ct);

    public Task<Solicitud?> GetByIdWithUsuariosAsync(int id, CancellationToken ct = default) =>
        _context.Solicitudes
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.VoluntarioAsignado)
            .FirstOrDefaultAsync(s => s.Id == id, ct);

    public async Task<List<Solicitud>> ListAsync(EstadoSolicitud? estado, CancellationToken ct = default)
    {
        var query = _context.Solicitudes
            .Include(s => s.UsuarioSolicitante)
            .Include(s => s.VoluntarioAsignado)
            .AsNoTracking()
            .AsQueryable();

        if (estado.HasValue)
            query = query.Where(s => s.Estado == estado.Value);

        return await query.OrderByDescending(s => s.FechaCreacion).ToListAsync(ct);
    }

    public Task<List<Solicitud>> ListPendientesAsync(CancellationToken ct = default) =>
        _context.Solicitudes
            .Include(s => s.UsuarioSolicitante)
            .AsNoTracking()
            .Where(s => s.Estado == EstadoSolicitud.Pendiente)
            .ToListAsync(ct);

    public async Task AddAsync(Solicitud solicitud, CancellationToken ct = default)
    {
        await _context.Solicitudes.AddAsync(solicitud, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
