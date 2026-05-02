using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Settings;
using VecinosUnidos.Infrastructure.Persistence;
using VecinosUnidos.Infrastructure.Persistence.Repositories;
using VecinosUnidos.Infrastructure.Security;
using VecinosUnidos.Infrastructure.Services;

namespace VecinosUnidos.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' no configurada.");

        services.AddDbContext<VecinosUnidosDbContext>(options =>
            options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

        services.Configure<JwtSettings>(configuration.GetSection(JwtSettings.SectionName));

        services.AddScoped<IUsuarioRepository, UsuarioRepository>();
        services.AddScoped<ISolicitudRepository, SolicitudRepository>();
        services.AddScoped<IResenaRepository, ResenaRepository>();

        services.AddScoped<IPasswordHasher, BCryptPasswordHasher>();
        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUsuarioService, UsuarioService>();
        services.AddScoped<ISolicitudService, SolicitudService>();
        services.AddScoped<IResenaService, ResenaService>();

        return services;
    }
}
