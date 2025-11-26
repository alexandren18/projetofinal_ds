using NourriFast.Domain.Entities;
using NourriFast.Domain.Enums;

namespace NourriFast.Domain.Interfaces;

public interface IPedidoRepository : IRepository<Pedido>
{
    Task<IEnumerable<Pedido>> GetByUsuarioAsync(int usuarioId);
    Task<IEnumerable<Pedido>> GetByStatusAsync(StatusPedido status);
    Task<IEnumerable<Pedido>> GetPedidosComItensAsync();
    Task<Pedido?> GetByIdComItensAsync(int id);
    Task<IEnumerable<Pedido>> GetPedidosPorPeriodoAsync(DateTime dataInicio, DateTime dataFim);
}
