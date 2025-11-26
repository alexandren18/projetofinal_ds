using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;

namespace NourriFast.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _unitOfWork;

    public UsuarioService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<UsuarioDto?> GetByIdAsync(int id)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        return usuario == null ? null : MapToDto(usuario);
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var usuarios = await _unitOfWork.Usuarios.GetAllAsync();
        return usuarios.Select(MapToDto);
    }

    public async Task<UsuarioDto> CreateAsync(CreateUsuarioDto createDto)
    {
        if (await _unitOfWork.Usuarios.EmailExistsAsync(createDto.Email))
            throw new InvalidOperationException("Email já cadastrado");

        var usuario = new Usuario
        {
            Nome = createDto.Nome,
            Email = createDto.Email,
            SenhaHash = BCrypt.Net.BCrypt.HashPassword(createDto.Senha),
            Telefone = createDto.Telefone,
            Endereco = createDto.Endereco,
            TipoUsuario = createDto.TipoUsuario,
            DataCriacao = DateTime.UtcNow
        };

        await _unitOfWork.Usuarios.AddAsync(usuario);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(usuario);
    }

    public async Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto updateDto)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(id);
        if (usuario == null)
            throw new InvalidOperationException("Usuário não encontrado");

        if (updateDto.Nome != null) usuario.Nome = updateDto.Nome;
        if (updateDto.Telefone != null) usuario.Telefone = updateDto.Telefone;
        if (updateDto.Endereco != null) usuario.Endereco = updateDto.Endereco;
        if (updateDto.PossuiPendenciaFinanceira.HasValue)
            usuario.PossuiPendenciaFinanceira = updateDto.PossuiPendenciaFinanceira.Value;
        usuario.DataAtualizacao = DateTime.UtcNow;

        await _unitOfWork.Usuarios.UpdateAsync(usuario);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(usuario);
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Usuarios.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private static UsuarioDto MapToDto(Usuario usuario)
    {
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
}
