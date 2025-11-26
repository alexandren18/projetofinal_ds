using NourriFast.Application.DTOs;

namespace NourriFast.Application.Interfaces;

public interface IUsuarioService
{
    Task<UsuarioDto?> GetByIdAsync(int id);
    Task<IEnumerable<UsuarioDto>> GetAllAsync();
    Task<UsuarioDto> CreateAsync(CreateUsuarioDto createDto);
    Task<UsuarioDto> UpdateAsync(int id, UpdateUsuarioDto updateDto);
    Task DeleteAsync(int id);
}
