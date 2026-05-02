using VecinosUnidos.Core.DTOs;

namespace VecinosUnidos.Core.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioDto> GetPerfilAsync(int id, CancellationToken ct = default);
    Task<UsuarioDto> ActualizarPerfilAsync(int id, ActualizarUsuarioDto dto, CancellationToken ct = default);
    Task<ReputacionDto> GetReputacionAsync(int id, CancellationToken ct = default);
}
