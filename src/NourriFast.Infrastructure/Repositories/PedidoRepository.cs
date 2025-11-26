using Microsoft.EntityFrameworkCore;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Enums;
using NourriFast.Domain.Interfaces;
using NourriFast.Infrastructure.Data;

namespace NourriFast.Infrastructure.Repositories;

public class PedidoRepository : Repository<Pedido>, IPedidoRepository
{
    public PedidoRepository(NourriFastDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Pedido>> GetByUsuarioAsync(int usuarioId)
    {
        return await _dbSet
            .Include(p => p.Usuario)
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Where(p => p.UsuarioId == usuarioId)
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<IEnumerable<Pedido>> GetByStatusAsync(StatusPedido status)
    {
        return await _dbSet
            .Include(p => p.Usuario)
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Where(p => p.Status == status)
            .OrderBy(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<IEnumerable<Pedido>> GetPedidosComItensAsync()
    {
        return await _dbSet
            .Include(p => p.Usuario)
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .OrderByDescending(p => p.DataPedido)
            .ToListAsync();
    }

    public async Task<Pedido?> GetByIdComItensAsync(int id)
    {
        return await _dbSet
            .Include(p => p.Usuario)
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<IEnumerable<Pedido>> GetPedidosPorPeriodoAsync(DateTime dataInicio, DateTime dataFim)
    {
        return await _dbSet
            .Include(p => p.Usuario)
            .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
            .Where(p => p.DataPedido >= dataInicio && p.DataPedido <= dataFim)
            .OrderBy(p => p.DataPedido)
            .ToListAsync();
    }
}
