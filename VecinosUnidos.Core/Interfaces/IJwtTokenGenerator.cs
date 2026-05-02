using VecinosUnidos.Core.Models;

namespace VecinosUnidos.Core.Interfaces;

public record JwtToken(string Token, DateTime ExpiraEn);

public interface IJwtTokenGenerator
{
    JwtToken Generate(Usuario usuario);
}
