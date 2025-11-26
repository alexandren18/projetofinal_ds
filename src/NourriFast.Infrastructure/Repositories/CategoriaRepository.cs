using Microsoft.EntityFrameworkCore;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;
using NourriFast.Infrastructure.Data;

namespace NourriFast.Infrastructure.Repositories;

public class CategoriaRepository : Repository<Categoria>, ICategoriaRepository
{
    public CategoriaRepository(NourriFastDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Categoria>> GetAtivasAsync()
    {
        return await _dbSet.Where(c => c.Ativo).ToListAsync();
    }
}
