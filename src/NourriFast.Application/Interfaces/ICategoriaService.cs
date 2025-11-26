using NourriFast.Application.DTOs;

namespace NourriFast.Application.Interfaces;

public interface ICategoriaService
{
    Task<CategoriaDto?> GetByIdAsync(int id);
    Task<IEnumerable<CategoriaDto>> GetAllAsync();
    Task<IEnumerable<CategoriaDto>> GetAtivasAsync();
    Task<CategoriaDto> CreateAsync(CreateCategoriaDto createDto);
    Task<CategoriaDto> UpdateAsync(int id, UpdateCategoriaDto updateDto);
    Task DeleteAsync(int id);
}
