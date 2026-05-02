using VecinosUnidos.Core.DTOs;

namespace VecinosUnidos.Core.Interfaces;

public interface IResenaService
{
    Task<ResenaDto> CrearAsync(CrearResenaDto dto, CancellationToken ct = default);
    Task<List<ResenaDto>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct = default);
}
