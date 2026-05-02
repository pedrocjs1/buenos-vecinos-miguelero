using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Interfaces;
using VecinosUnidos.Core.Models.Enums;

namespace VecinosUnidos.API.Controllers;

[ApiController]
[Route("api/solicitudes")]
[Authorize]
public class SolicitudesController : ControllerBase
{
    private readonly ISolicitudService _solicitudes;

    public SolicitudesController(ISolicitudService solicitudes)
    {
        _solicitudes = solicitudes;
    }

    [HttpPost]
    [Authorize(Roles = "Solicitante")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SolicitudDto>> Crear([FromBody] CrearSolicitudDto dto, CancellationToken ct)
    {
        var creada = await _solicitudes.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Crear), new { id = creada.Id }, creada);
    }

    [HttpGet]
    [ProducesResponseType(typeof(List<SolicitudDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SolicitudDto>>> Listar([FromQuery] EstadoSolicitud? estado, CancellationToken ct)
    {
        var lista = await _solicitudes.ListarAsync(estado, ct);
        return Ok(lista);
    }

    [HttpGet("cercanas")]
    [ProducesResponseType(typeof(List<SolicitudCercanaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<SolicitudCercanaDto>>> Cercanas(
        [FromQuery] double lat,
        [FromQuery] double lng,
        [FromQuery] double distanciaKm = 5,
        CancellationToken ct = default)
    {
        var lista = await _solicitudes.ListarCercanasAsync(lat, lng, distanciaKm, ct);
        return Ok(lista);
    }

    [HttpPut("{id:int}/aceptar")]
    [Authorize(Roles = "Voluntario")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SolicitudDto>> Aceptar(int id, CancellationToken ct)
    {
        var actualizada = await _solicitudes.AceptarAsync(id, ct);
        return Ok(actualizada);
    }

    [HttpPut("{id:int}/atender")]
    [Authorize(Roles = "Voluntario")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SolicitudDto>> Atender(int id, CancellationToken ct)
    {
        var actualizada = await _solicitudes.AtenderAsync(id, ct);
        return Ok(actualizada);
    }

    [HttpPut("{id:int}/cancelar")]
    [Authorize(Roles = "Solicitante")]
    [ProducesResponseType(typeof(SolicitudDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<SolicitudDto>> Cancelar(int id, CancellationToken ct)
    {
        var actualizada = await _solicitudes.CancelarAsync(id, ct);
        return Ok(actualizada);
    }
}
