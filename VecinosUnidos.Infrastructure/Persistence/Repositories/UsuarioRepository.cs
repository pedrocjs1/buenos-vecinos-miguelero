using Microsoft.EntityFrameworkCore;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Persistence.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly VecinosUnidosDbContext _context;

    public UsuarioRepository(VecinosUnidosDbContext context)
    {
        _context = context;
    }

    public Task<Usuario?> GetByIdAsync(int id, CancellationToken ct = default) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id, ct);

    public Task<Usuario?> GetByEmailAsync(string email, CancellationToken ct = default) =>
        _context.Usuarios.FirstOrDefaultAsync(u => u.Email == email, ct);

    public Task<bool> ExistsByEmailAsync(string email, CancellationToken ct = default) =>
        _context.Usuarios.AnyAsync(u => u.Email == email, ct);

    public async Task AddAsync(Usuario usuario, CancellationToken ct = default)
    {
        await _context.Usuarios.AddAsync(usuario, ct);
    }

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
