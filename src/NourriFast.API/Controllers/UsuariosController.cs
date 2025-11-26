using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using System.Security.Claims;

namespace NourriFast.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _usuarioService;

    public UsuariosController(IUsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    private int GetUsuarioId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    /// <summary>
    /// Obtém todos os usuários
    /// </summary>
    [HttpGet]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(typeof(IEnumerable<UsuarioDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<UsuarioDto>>> GetAll()
    {
        var usuarios = await _usuarioService.GetAllAsync();
        return Ok(usuarios);
    }

    /// <summary>
    /// Obtém usuário por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UsuarioDto>> GetById(int id)
    {
        var usuario = await _usuarioService.GetByIdAsync(id);
        if (usuario == null)
            return NotFound();

        return Ok(usuario);
    }

    /// <summary>
    /// Obtém dados do usuário logado
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UsuarioDto>> GetMe()
    {
        var usuarioId = GetUsuarioId();
        var usuario = await _usuarioService.GetByIdAsync(usuarioId);
        return Ok(usuario);
    }

    /// <summary>
    /// Atualiza usuário
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<UsuarioDto>> Update(int id, [FromBody] UpdateUsuarioDto updateDto)
    {
        var usuario = await _usuarioService.UpdateAsync(id, updateDto);
        return Ok(usuario);
    }

    /// <summary>
    /// Deleta usuário
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await _usuarioService.DeleteAsync(id);
        return NoContent();
    }
}
