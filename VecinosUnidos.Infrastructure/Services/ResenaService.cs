using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Exceptions;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.Infrastructure.Services;

public class ResenaService : IResenaService
{
    private readonly IResenaRepository _resenas;
    private readonly ISolicitudRepository _solicitudes;
    private readonly IUsuarioRepository _usuarios;
    private readonly ICurrentUserService _currentUser;

    public ResenaService(
        IResenaRepository resenas,
        ISolicitudRepository solicitudes,
        IUsuarioRepository usuarios,
        ICurrentUserService currentUser)
    {
        _resenas = resenas;
        _solicitudes = solicitudes;
        _usuarios = usuarios;
        _currentUser = currentUser;
    }

    public async Task<ResenaDto> CrearAsync(CrearResenaDto dto, CancellationToken ct = default)
    {
        var autorId = _currentUser.UserId
            ?? throw new UnauthorizedDomainException("Usuario no autenticado.");

        if (autorId == dto.DestinatarioId)
            throw new DomainException("No podés calificarte a vos mismo.");

        var solicitud = await _solicitudes.GetByIdAsync(dto.SolicitudId, ct)
            ?? throw new NotFoundException($"Solicitud {dto.SolicitudId} no encontrada.");

        if (solicitud.Estado != EstadoSolicitud.Atendida)
            throw new DomainException("Solo se pueden reseñar solicitudes en estado Atendida.");

        var participantes = new[] { solicitud.UsuarioSolicitanteId, solicitud.VoluntarioAsignadoId };

        if (!participantes.Contains(autorId))
            throw new UnauthorizedDomainException("Solo participantes de la solicitud pueden dejar reseña.");

        if (!participantes.Contains(dto.DestinatarioId))
            throw new DomainException("El destinatario no participó en esta solicitud.");

        if (await _resenas.ExistsAsync(autorId, dto.SolicitudId, ct))
            throw new ConflictException("Ya dejaste una reseña para esta solicitud.");

        var destinatario = await _usuarios.GetByIdAsync(dto.DestinatarioId, ct)
            ?? throw new NotFoundException($"Usuario {dto.DestinatarioId} no encontrado.");

        var resena = new Resena
        {
            Rating = dto.Rating,
            Comentario = dto.Comentario?.Trim() ?? string.Empty,
            FechaCreacion = DateTime.UtcNow,
            AutorId = autorId,
            DestinatarioId = dto.DestinatarioId,
            SolicitudId = dto.SolicitudId
        };

        await _resenas.AddAsync(resena, ct);
        await _resenas.SaveChangesAsync(ct);

        destinatario.PromedioReputacion = await _resenas.PromedioRatingAsync(dto.DestinatarioId, ct);
        await _usuarios.SaveChangesAsync(ct);

        return Map(resena, autorNombre: null);
    }

    public async Task<List<ResenaDto>> ListarPorUsuarioAsync(int usuarioId, CancellationToken ct = default)
    {
        var lista = await _resenas.ListByUsuarioAsync(usuarioId, ct);
        return lista.Select(r => Map(r, r.Autor?.Nombre)).ToList();
    }

    private static ResenaDto Map(Resena r, string? autorNombre) => new()
    {
        Id = r.Id,
        Rating = r.Rating,
        Comentario = r.Comentario,
        FechaCreacion = r.FechaCreacion,
        AutorId = r.AutorId,
        AutorNombre = autorNombre ?? r.Autor?.Nombre,
        DestinatarioId = r.DestinatarioId,
        SolicitudId = r.SolicitudId
    };
}
