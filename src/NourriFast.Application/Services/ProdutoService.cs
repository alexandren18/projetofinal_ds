using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;

namespace NourriFast.Application.Services;

public class ProdutoService : IProdutoService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProdutoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProdutoDto?> GetByIdAsync(int id)
    {
        var produto = await _unitOfWork.Produtos.GetByIdAsync(id);
        return produto == null ? null : MapToDto(produto);
    }

    public async Task<IEnumerable<ProdutoDto>> GetAllAsync()
    {
        var produtos = await _unitOfWork.Produtos.GetAllAsync();
        return produtos.Select(MapToDto);
    }

    public async Task<IEnumerable<ProdutoDto>> GetByCategoriaAsync(int categoriaId)
    {
        var produtos = await _unitOfWork.Produtos.GetByCategoriaAsync(categoriaId);
        return produtos.Select(MapToDto);
    }

    public async Task<IEnumerable<ProdutoDto>> GetDisponiveisAsync()
    {
        var produtos = await _unitOfWork.Produtos.GetDisponiveisAsync();
        return produtos.Select(MapToDto);
    }

    public async Task<ProdutoDto> CreateAsync(CreateProdutoDto createDto)
    {
        var produto = new Produto
        {
            Nome = createDto.Nome,
            Descricao = createDto.Descricao,
            Preco = createDto.Preco,
            CategoriaId = createDto.CategoriaId,
            ImagemUrl = createDto.ImagemUrl,
            TempoPreparoMinutos = createDto.TempoPreparoMinutos,
            DataCriacao = DateTime.UtcNow
        };

        await _unitOfWork.Produtos.AddAsync(produto);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(produto);
    }

    public async Task<ProdutoDto> UpdateAsync(int id, UpdateProdutoDto updateDto)
    {
        var produto = await _unitOfWork.Produtos.GetByIdAsync(id);
        if (produto == null)
            throw new InvalidOperationException("Produto não encontrado");

        if (updateDto.Nome != null) produto.Nome = updateDto.Nome;
        if (updateDto.Descricao != null) produto.Descricao = updateDto.Descricao;
        if (updateDto.Preco.HasValue) produto.Preco = updateDto.Preco.Value;
        if (updateDto.CategoriaId.HasValue) produto.CategoriaId = updateDto.CategoriaId.Value;
        if (updateDto.ImagemUrl != null) produto.ImagemUrl = updateDto.ImagemUrl;
        if (updateDto.Disponivel.HasValue) produto.Disponivel = updateDto.Disponivel.Value;
        if (updateDto.TempoPreparoMinutos.HasValue) produto.TempoPreparoMinutos = updateDto.TempoPreparoMinutos.Value;
        produto.DataAtualizacao = DateTime.UtcNow;

        await _unitOfWork.Produtos.UpdateAsync(produto);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(produto);
    }

    public async Task DeleteAsync(int id)
    {
        await _unitOfWork.Produtos.DeleteAsync(id);
        await _unitOfWork.SaveChangesAsync();
    }

    private static ProdutoDto MapToDto(Produto produto)
    {
        return new ProdutoDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Descricao = produto.Descricao,
            Preco = produto.Preco,
            CategoriaId = produto.CategoriaId,
            CategoriaNome = produto.Categoria?.Nome,
            ImagemUrl = produto.ImagemUrl,
            Disponivel = produto.Disponivel,
            TempoPreparoMinutos = produto.TempoPreparoMinutos
        };
    }
}
