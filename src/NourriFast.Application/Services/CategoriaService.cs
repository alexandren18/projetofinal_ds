using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;

namespace NourriFast.Application.Services;

public class CategoriaService : ICategoriaService
{
    private readonly IUnitOfWork _unitOfWork;

    public CategoriaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<CategoriaDto?> GetByIdAsync(int id)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        return categoria == null ? null : MapToDto(categoria);
    }

    public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
    {
        var categorias = await _unitOfWork.Categorias.GetAllAsync();
        return categorias.Select(MapToDto);
    }

    public async Task<IEnumerable<CategoriaDto>> GetAtivasAsync()
    {
        var categorias = await _unitOfWork.Categorias.GetAtivasAsync();
        return categorias.Select(MapToDto);
    }

    public async Task<CategoriaDto> CreateAsync(CreateCategoriaDto createDto)
    {
        var categoria = new Categoria
        {
            Nome = createDto.Nome,
            Descricao = createDto.Descricao,
            DataCriacao = DateTime.UtcNow
        };

        await _unitOfWork.Categorias.AddAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(categoria);
    }

    public async Task<CategoriaDto> UpdateAsync(int id, UpdateCategoriaDto updateDto)
    {
        var categoria = await _unitOfWork.Categorias.GetByIdAsync(id);
        if (categoria == null)
            throw new InvalidOperationException("Categoria não encontrada");

        if (updateDto.Nome != null) categoria.Nome = updateDto.Nome;
        if (updateDto.Descricao != null) categoria.Descricao = updateDto.Descricao;
        if (updateDto.Ativo.HasValue) categoria.Ativo = updateDto.Ativo.Value;
        categoria.DataAtualizacao = DateTime.UtcNow;

        await _unitOfWork.Categorias.UpdateAsync(categoria);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(categoria);
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Categorias.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private static CategoriaDto MapToDto(Categoria categoria)
    {
        return new CategoriaDto
        {
            Id = categoria.Id,
            Nome = categoria.Nome,
            Descricao = categoria.Descricao,
            Ativo = categoria.Ativo
        };
    }
}
