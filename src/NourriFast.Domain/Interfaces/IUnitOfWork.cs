namespace NourriFast.Domain.Interfaces;

public interface IUnitOfWork : IDisposable
{
    IUsuarioRepository Usuarios { get; }
    IProdutoRepository Produtos { get; }
    ICategoriaRepository Categorias { get; }
    IPedidoRepository Pedidos { get; }

    Task<int> SaveChangesAsync();
    Task BeginTransactionAsync();
    Task CommitTransactionAsync();
    Task RollbackTransactionAsync();
}
