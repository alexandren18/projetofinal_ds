using Microsoft.EntityFrameworkCore;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;
using NourriFast.Infrastructure.Data;

namespace NourriFast.Infrastructure.Repositories;

public class ProdutoRepository : Repository<Produto>, IProdutoRepository
{
    public ProdutoRepository(NourriFastDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Produto>> GetByCategoriaAsync(int categoriaId)
    {
        return await _dbSet
            .Include(p => p.Categoria)
            .Where(p => p.CategoriaId == categoriaId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Produto>> GetDisponiveisAsync()
    {
        return await _dbSet
            .Include(p => p.Categoria)
            .Where(p => p.Disponivel)
            .ToListAsync();
    }

    public override async Task<Produto?> GetByIdAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Categoria)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public override async Task<IEnumerable<Produto>> GetAllAsync()
    {
        return await _dbSet
            .Include(p => p.Categoria)
            .ToListAsync();
    }
}
