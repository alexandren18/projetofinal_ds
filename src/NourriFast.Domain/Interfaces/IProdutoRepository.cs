using NourriFast.Domain.Entities;

namespace NourriFast.Domain.Interfaces;

public interface IProdutoRepository : IRepository<Produto>
{
    Task<IEnumerable<Produto>> GetByCategoriaAsync(int categoriaId);
    Task<IEnumerable<Produto>> GetDisponiveisAsync();
}
