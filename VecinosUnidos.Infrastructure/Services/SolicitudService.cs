using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Exceptions;
using VecinosUnidos.Core.Helpers;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Infrastructure.Services;

public class SolicitudService : ISolicitudService
{
    private readonly ISolicitudRepository _solicitudes;
    private readonly ICurrentUserService _currentUser;

    public SolicitudService(ISolicitudRepository solicitudes, ICurrentUserService currentUser)
    {
        _solicitudes = solicitudes;
        _currentUser = currentUser;
    }

    public async Task<SolicitudDto> CrearAsync(CrearSolicitudDto dto, CancellationToken ct = default)
    {
        var userId = RequireUserId();

        if (_currentUser.Rol != RolUsuario.Solicitante)
            throw new UnauthorizedDomainException("Solo los Solicitantes pueden crear solicitudes.");

        var solicitud = new Solicitud
        {
            Titulo = dto.Titulo.Trim(),
            Descripcion = dto.Descripcion.Trim(),
            Latitud = dto.Latitud,
            Longitud = dto.Longitud,
            Estado = EstadoSolicitud.Pendiente,
            FechaCreacion = DateTime.UtcNow,
            UsuarioSolicitanteId = userId
        };

        await _solicitudes.AddAsync(solicitud, ct);
        await _solicitudes.SaveChangesAsync(ct);

        var hidratada = await _solicitudes.GetByIdWithUsuariosAsync(solicitud.Id, ct);
        return Map(hidratada!);
    }

    public async Task<List<SolicitudDto>> ListarAsync(EstadoSolicitud? estado, CancellationToken ct = default)
    {
        var lista = await _solicitudes.ListAsync(estado, ct);
        return lista.Select(Map).ToList();
    }

    public async Task<List<SolicitudCercanaDto>> ListarCercanasAsync(double lat, double lng, double distanciaKm, CancellationToken ct = default)
    {
        if (distanciaKm <= 0) distanciaKm = 5;

        var pendientes = await _solicitudes.ListPendientesAsync(ct);

        return pendientes
            .Select(s => new
            {
                Solicitud = s,
                Distancia = GeoHelper.HaversineKm(lat, lng, s.Latitud, s.Longitud)
            })
            .Where(x => x.Distancia <= distanciaKm)
            .OrderBy(x => x.Distancia)
            .Select(x =>
            {
                var dto = MapCercana(x.Solicitud);
                dto.DistanciaKm = Math.Round(x.Distancia, 3);
                return dto;
            })
            .ToList();
    }

    public async Task<SolicitudDto> AceptarAsync(int id, CancellationToken ct = default)
    {
        var userId = RequireUserId();
        if (_currentUser.Rol != RolUsuario.Voluntario)
            throw new UnauthorizedDomainException("Solo los Voluntarios pueden aceptar solicitudes.");

        var solicitud = await _solicitudes.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Solicitud {id} no encontrada.");

        if (solicitud.Estado != EstadoSolicitud.Pendiente)
            throw new DomainException("La solicitud no está disponible para aceptarse.");

        solicitud.Estado = EstadoSolicitud.Aceptada;
        solicitud.VoluntarioAsignadoId = userId;

        await _solicitudes.SaveChangesAsync(ct);
        var hidratada = await _solicitudes.GetByIdWithUsuariosAsync(id, ct);
        return Map(hidratada!);
    }

    public async Task<SolicitudDto> AtenderAsync(int id, CancellationToken ct = default)
    {
        var userId = RequireUserId();

        var solicitud = await _solicitudes.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Solicitud {id} no encontrada.");

        if (solicitud.VoluntarioAsignadoId != userId)
            throw new UnauthorizedDomainException("Solo el voluntario asignado puede marcar como atendida.");

        if (solicitud.Estado != EstadoSolicitud.Aceptada)
            throw new DomainException("La solicitud debe estar Aceptada para marcarse como Atendida.");

        solicitud.Estado = EstadoSolicitud.Atendida;
        await _solicitudes.SaveChangesAsync(ct);

        var hidratada = await _solicitudes.GetByIdWithUsuariosAsync(id, ct);
        return Map(hidratada!);
    }

    public async Task<SolicitudDto> CancelarAsync(int id, CancellationToken ct = default)
    {
        var userId = RequireUserId();

        var solicitud = await _solicitudes.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Solicitud {id} no encontrada.");

        if (solicitud.UsuarioSolicitanteId != userId)
            throw new UnauthorizedDomainException("Solo el solicitante creador puede cancelar la solicitud.");

        if (solicitud.Estado == EstadoSolicitud.Atendida || solicitud.Estado == EstadoSolicitud.Cancelada)
            throw new DomainException("La solicitud no se puede cancelar en su estado actual.");

        solicitud.Estado = EstadoSolicitud.Cancelada;
        await _solicitudes.SaveChangesAsync(ct);

        var hidratada = await _solicitudes.GetByIdWithUsuariosAsync(id, ct);
        return Map(hidratada!);
    }

    private int RequireUserId() =>
        _currentUser.UserId ?? throw new UnauthorizedDomainException("Usuario no autenticado.");

    private static SolicitudDto Map(Solicitud s) => new()
    {
        Id = s.Id,
        Titulo = s.Titulo,
        Descripcion = s.Descripcion,
        Latitud = s.Latitud,
        Longitud = s.Longitud,
        Estado = s.Estado,
        FechaCreacion = s.FechaCreacion,
        UsuarioSolicitanteId = s.UsuarioSolicitanteId,
        UsuarioSolicitanteNombre = s.UsuarioSolicitante?.Nombre,
        VoluntarioAsignadoId = s.VoluntarioAsignadoId,
        VoluntarioAsignadoNombre = s.VoluntarioAsignado?.Nombre
    };

    private static SolicitudCercanaDto MapCercana(Solicitud s) => new()
    {
        Id = s.Id,
        Titulo = s.Titulo,
        Descripcion = s.Descripcion,
        Latitud = s.Latitud,
        Longitud = s.Longitud,
        Estado = s.Estado,
        FechaCreacion = s.FechaCreacion,
        UsuarioSolicitanteId = s.UsuarioSolicitanteId,
        UsuarioSolicitanteNombre = s.UsuarioSolicitante?.Nombre,
        VoluntarioAsignadoId = s.VoluntarioAsignadoId,
        VoluntarioAsignadoNombre = s.VoluntarioAsignado?.Nombre
    };
}
