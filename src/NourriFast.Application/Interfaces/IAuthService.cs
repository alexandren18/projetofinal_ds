using NourriFast.Application.DTOs;

namespace NourriFast.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponseDto> LoginAsync(LoginDto loginDto);
    Task<UsuarioDto> RegisterAsync(CreateUsuarioDto createUsuarioDto);
    string GenerateJwtToken(int usuarioId, string email, string tipoUsuario);
}
