using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Core.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? Email { get; }
    RolUsuario? Rol { get; }
    bool IsAuthenticated { get; }
}
