using Microsoft.EntityFrameworkCore;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Interfaces;
using NourriFast.Infrastructure.Data;

namespace NourriFast.Infrastructure.Repositories;

public class UsuarioRepository : Repository<Usuario>, IUsuarioRepository
{
    public UsuarioRepository(NourriFastDbContext context) : base(context)
    {
    }

    public async Task<Usuario?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet.AnyAsync(u => u.Email == email);
    }
}
