using NourriFast.Domain.Interfaces;
using NourriFast.Infrastructure.Data;

namespace NourriFast.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly NourriFastDbContext _context;
    private IUsuarioRepository? _usuarios;
    private IProdutoRepository? _produtos;
    private ICategoriaRepository? _categorias;
    private IPedidoRepository? _pedidos;

    public UnitOfWork(NourriFastDbContext context)
    {
        _context = context;
    }

    public IUsuarioRepository Usuarios
    {
        get { return _usuarios ??= new UsuarioRepository(_context); }
    }

    public IProdutoRepository Produtos
    {
        get { return _produtos ??= new ProdutoRepository(_context); }
    }

    public ICategoriaRepository Categorias
    {
        get { return _categorias ??= new CategoriaRepository(_context); }
    }

    public IPedidoRepository Pedidos
    {
        get { return _pedidos ??= new PedidoRepository(_context); }
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }

    public async Task BeginTransactionAsync()
    {
        await _context.BeginTransactionAsync();
    }

    public async Task CommitTransactionAsync()
    {
        await _context.CommitTransactionAsync();
    }

    public async Task RollbackTransactionAsync()
    {
        await _context.RollbackTransactionAsync();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
