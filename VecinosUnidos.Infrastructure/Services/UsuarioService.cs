using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Exceptions;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IResenaRepository _resenas;
    private readonly ICurrentUserService _currentUser;

    public UsuarioService(IUsuarioRepository usuarios, IResenaRepository resenas, ICurrentUserService currentUser)
    {
        _usuarios = usuarios;
        _resenas = resenas;
        _currentUser = currentUser;
    }

    public async Task<UsuarioDto> GetPerfilAsync(int id, CancellationToken ct = default)
    {
        var usuario = await _usuarios.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Usuario {id} no encontrado.");
        return Map(usuario);
    }

    public async Task<UsuarioDto> ActualizarPerfilAsync(int id, ActualizarUsuarioDto dto, CancellationToken ct = default)
    {
        if (_currentUser.UserId != id)
            throw new UnauthorizedDomainException("Solo podés actualizar tu propio perfil.");

        var usuario = await _usuarios.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Usuario {id} no encontrado.");

        usuario.Nombre = dto.Nombre.Trim();
        usuario.Telefono = dto.Telefono.Trim();

        await _usuarios.SaveChangesAsync(ct);
        return Map(usuario);
    }

    public async Task<ReputacionDto> GetReputacionAsync(int id, CancellationToken ct = default)
    {
        var usuario = await _usuarios.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Usuario {id} no encontrado.");

        var resenas = await _resenas.ListByUsuarioAsync(id, ct);

        return new ReputacionDto
        {
            UsuarioId = id,
            Promedio = usuario.PromedioReputacion,
            CantidadResenas = resenas.Count
        };
    }

    private static UsuarioDto Map(Usuario u) => new()
    {
        Id = u.Id,
        Nombre = u.Nombre,
        Email = u.Email,
        Telefono = u.Telefono,
        Rol = u.Rol,
        FechaRegistro = u.FechaRegistro,
        PromedioReputacion = u.PromedioReputacion
    };
}
