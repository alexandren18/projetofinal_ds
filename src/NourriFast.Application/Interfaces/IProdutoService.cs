using NourriFast.Application.DTOs;

namespace NourriFast.Application.Interfaces;

public interface IProdutoService
{
    Task<ProdutoDto?> GetByIdAsync(int id);
    Task<IEnumerable<ProdutoDto>> GetAllAsync();
    Task<IEnumerable<ProdutoDto>> GetByCategoriaAsync(int categoriaId);
    Task<IEnumerable<ProdutoDto>> GetDisponiveisAsync();
    Task<ProdutoDto> CreateAsync(CreateProdutoDto createDto);
    Task<ProdutoDto> UpdateAsync(int id, UpdateProdutoDto updateDto);
    Task DeleteAsync(int id);
}
