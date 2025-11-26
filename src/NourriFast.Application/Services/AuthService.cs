using Microsoft.IdentityModel.Tokens;
using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BCrypt.Net;

namespace NourriFast.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly string _jwtSecret;
    private readonly string _jwtIssuer;
    private readonly string _jwtAudience;

    public AuthService(IUnitOfWork unitOfWork, string jwtSecret, string jwtIssuer, string jwtAudience)
    {
        _unitOfWork = unitOfWork;
        _jwtSecret = jwtSecret;
        _jwtIssuer = jwtIssuer;
        _jwtAudience = jwtAudience;
    }

    public async Task<LoginResponseDto> LoginAsync(LoginDto loginDto)
    {
        var usuario = await _unitOfWork.Usuarios.GetByEmailAsync(loginDto.Email);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDto.Senha, usuario.SenhaHash))
        {
            throw new UnauthorizedAccessException("Email ou senha inválidos");
        }

        if (!usuario.Ativo)
        {
            throw new UnauthorizedAccessException("Usuário inativo");
        }

        var token = GenerateJwtToken(usuario.Id, usuario.Email, usuario.TipoUsuario.ToString());

        return new LoginResponseDto
        {
            Token = token,
            Usuario = new UsuarioDto
            {
                Id = usuario.Id,
                Nome = usuario.Nome,
                Email = usuario.Email,
                Telefone = usuario.Telefone,
                Endereco = usuario.Endereco,
                TipoUsuario = usuario.TipoUsuario,
                PossuiPendenciaFinanceira = usuario.PossuiPendenciaFinanceira,
                Ativo = usuario.Ativo
            }
        };
    }

    public async Task<UsuarioDto> RegisterAsync(CreateUsuarioDto createUsuarioDto)
    {
        if (await _unitOfWork.Usuarios.EmailExistsAsync(createUsuarioDto.Email))
        {
            throw new InvalidOperationException("Email já cadastrado");
        }

        var usuario = new Usuario
        {
            Nome = createUsuarioDto.Nome,
            Email = createUsuarioDto.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(createUsuarioDto.Senha),
            Telefone = createUsuarioDto.Telefone,
            Endereco = createUsuarioDto.Endereco,
            TipoUsuario = createUsuarioDto.TipoUsuario,
            DataCriacao = DateTime.UtcNow
        };

        await _unitOfWork.Usuarios.AddAsync(usuario);
        await _unitOfWork.SaveChangesAsync();

        return new UsuarioDto
        {
            Id = usuario.Id,
            Nome = usuario.Nome,
            Email = usuario.Email,
            Telefone = usuario.Telefone,
            Endereco = usuario.Endereco,
            TipoUsuario = usuario.TipoUsuario,
            PossuiPendenciaFinanceira = usuario.PossuiPendenciaFinanceira,
            Ativo = usuario.Ativo
        };
    }

    public string GenerateJwtToken(int usuarioId, string email, string tipoUsuario)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSecret);

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.NameIdentifier, usuarioId.ToString()),
                new Claim(ClaimTypes.Email, email),
                new Claim(ClaimTypes.Role, tipoUsuario)
            }),
            Expires = DateTime.UtcNow.AddHours(8),
            Issuer = _jwtIssuer,
            Audience = _jwtAudience,
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }
}
