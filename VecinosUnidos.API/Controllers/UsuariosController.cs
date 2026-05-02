using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VecinosUnidos.Core.DTOs;
using VecinosUnidos.Core.Interfaces;

namespace VecinosUnidos.API.Controllers;

[ApiController]
[Route("api/usuarios")]
[Authorize]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarios;

    public UsuariosController(IUsuarioService usuarios)
    {
        _usuarios = usuarios;
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> GetPerfil(int id, CancellationToken ct)
    {
        var usuario = await _usuarios.GetPerfilAsync(id, ct);
        return Ok(usuario);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> Actualizar(int id, [FromBody] ActualizarUsuarioDto dto, CancellationToken ct)
    {
        var actualizado = await _usuarios.ActualizarPerfilAsync(id, dto, ct);
        return Ok(actualizado);
    }

    [HttpGet("{id:int}/reputacion")]
    [ProducesResponseType(typeof(ReputacionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ReputacionDto>> GetReputacion(int id, CancellationToken ct)
    {
        var reputacion = await _usuarios.GetReputacionAsync(id, ct);
        return Ok(reputacion);
    }
}
