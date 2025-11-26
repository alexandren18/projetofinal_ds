using NourriFast.Domain.Entities;

namespace NourriFast.Domain.Interfaces;

public interface ICategoriaRepository : IRepository<Categoria>
{
    Task<IEnumerable<Categoria>> GetAtivasAsync();
}
