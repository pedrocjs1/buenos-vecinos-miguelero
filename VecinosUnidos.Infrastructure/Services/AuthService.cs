using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Exceptions;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _usuarios;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenGenerator _jwt;

    public AuthService(IUsuarioRepository usuarios, IPasswordHasher hasher, IJwtTokenGenerator jwt)
    {
        _usuarios = usuarios;
        _hasher = hasher;
        _jwt = jwt;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _usuarios.ExistsByEmailAsync(email, ct))
            throw new ConflictException("El email ya está registrado.");

        var usuario = new Usuario
        {
            Nombre = dto.Nombre.Trim(),
            Email = email,
            PasswordHash = _hasher.Hash(dto.Password),
            Telefono = dto.Telefono.Trim(),
            Rol = dto.Rol,
            FechaRegistro = DateTime.UtcNow,
            PromedioReputacion = 0
        };

        await _usuarios.AddAsync(usuario, ct);
        await _usuarios.SaveChangesAsync(ct);

        return BuildResponse(usuario);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken ct = default)
    {
        var email = dto.Email.Trim().ToLowerInvariant();
        var usuario = await _usuarios.GetByEmailAsync(email, ct)
            ?? throw new UnauthorizedDomainException("Credenciales inválidas.");

        if (!_hasher.Verify(dto.Password, usuario.PasswordHash))
            throw new UnauthorizedDomainException("Credenciales inválidas.");

        return BuildResponse(usuario);
    }

    private AuthResponseDto BuildResponse(Usuario usuario)
    {
        var token = _jwt.Generate(usuario);
        return new AuthResponseDto
        {
            Token = token.Token,
            ExpiraEn = token.ExpiraEn,
            UsuarioId = usuario.Id,
            Nombre = usuario.Nombre,
            Email = usuario.Email,
            Rol = usuario.Rol
        };
    }
}
