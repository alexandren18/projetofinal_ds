using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;

namespace NourriFast.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Realiza login no sistema
    /// </summary>
    /// <param name="loginDto">Credenciais de acesso</param>
    /// <returns>Token JWT e dados do usuário</returns>
    /// <response code="200">Login realizado com sucesso</response>
    /// <response code="401">Email ou senha inválidos</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginDto loginDto)
    {
        var result = await _authService.LoginAsync(loginDto);
        return Ok(result);
    }

    /// <summary>
    /// Registra um novo usuário no sistema
    /// </summary>
    /// <param name="createDto">Dados do usuário</param>
    /// <returns>Usuário criado</returns>
    /// <response code="201">Usuário criado com sucesso</response>
    /// <response code="400">Dados inválidos</response>
    [HttpPost("register")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(UsuarioDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UsuarioDto>> Register([FromBody] CreateUsuarioDto createDto)
    {
        var usuario = await _authService.RegisterAsync(createDto);
        return CreatedAtAction(nameof(Register), new { id = usuario.Id }, usuario);
    }
}
