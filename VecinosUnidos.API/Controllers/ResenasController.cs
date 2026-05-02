using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Interfaces;

namespace VecinosUnidos.API.Controllers;

[ApiController]
[Route("api/resenas")]
[Authorize]
public class ResenasController : ControllerBase
{
    private readonly IResenaService _resenas;

    public ResenasController(IResenaService resenas)
    {
        _resenas = resenas;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResenaDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ResenaDto>> Crear([FromBody] CrearResenaDto dto, CancellationToken ct)
    {
        var creada = await _resenas.CrearAsync(dto, ct);
        return CreatedAtAction(nameof(Crear), new { id = creada.Id }, creada);
    }

    [HttpGet("usuario/{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(List<ResenaDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<ResenaDto>>> ListarPorUsuario(int id, CancellationToken ct)
    {
        var lista = await _resenas.ListarPorUsuarioAsync(id, ct);
        return Ok(lista);
    }
}
