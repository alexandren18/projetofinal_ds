using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Enums;
using NourriFast.Domain.Interfaces;

namespace NourriFast.Application.Services;

public class PedidoService : IPedidoService
{
    private readonly IUnitOfWork _unitOfWork;

    public PedidoService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PedidoDto?> GetByIdAsync(int id)
    {
        var pedido = await _unitOfWork.Pedidos.GetByIdComItensAsync(id);
        return pedido == null ? null : MapToDto(pedido);
    }

    public async Task<IEnumerable<PedidoDto>> GetAllAsync()
    {
        var pedidos = await _unitOfWork.Pedidos.GetPedidosComItensAsync();
        return pedidos.Select(MapToDto);
    }

    public async Task<IEnumerable<PedidoDto>> GetByUsuarioAsync(int usuarioId)
    {
        var pedidos = await _unitOfWork.Pedidos.GetByUsuarioAsync(usuarioId);
        return pedidos.Select(MapToDto);
    }

    public async Task<IEnumerable<PedidoDto>> GetByStatusAsync(StatusPedido status)
    {
        var pedidos = await _unitOfWork.Pedidos.GetByStatusAsync(status);
        return pedidos.Select(MapToDto);
    }

    public async Task<PedidoDto> CreateAsync(int usuarioId, CreatePedidoDto createDto)
    {
        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(usuarioId);
        if (usuario == null)
            throw new InvalidOperationException("Usuário não encontrado");

        if (usuario.PossuiPendenciaFinanceira)
            throw new InvalidOperationException("Cliente possui pendência financeira. Não é possível criar novo pedido (RN01)");

        if (!createDto.Itens.Any())
            throw new InvalidOperationException("Pedido deve conter pelo menos um item");

        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var pedido = new Pedido
            {
                UsuarioId = usuarioId,
                FormaPagamento = createDto.FormaPagamento,
                Observacoes = createDto.Observacoes,
                DataPedido = DateTime.UtcNow,
                Status = StatusPedido.Pendente
            };

            foreach (var itemDto in createDto.Itens)
            {
                var produto = await _unitOfWork.Produtos.GetByIdAsync(itemDto.ProdutoId);
                if (produto == null)
                    throw new InvalidOperationException($"Produto {itemDto.ProdutoId} não encontrado");

                if (!produto.Disponivel)
                    throw new InvalidOperationException($"Produto {produto.Nome} não está disponível");

                pedido.Itens.Add(new ItemPedido
                {
                    ProdutoId = itemDto.ProdutoId,
                    Produto = produto,
                    Quantidade = itemDto.Quantidade,
                    PrecoUnitario = produto.Preco,
                    Observacoes = itemDto.Observacoes
                });
            }

            pedido.CalcularValorTotal();
            pedido.CalcularTempoPreparoEstimado();

            await _unitOfWork.Pedidos.AddAsync(pedido);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitTransactionAsync();

            var pedidoCriado = await _unitOfWork.Pedidos.GetByIdComItensAsync(pedido.Id);
            return MapToDto(pedidoCriado!);
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<PedidoDto> UpdateStatusAsync(int id, UpdateStatusPedidoDto updateDto, int usuarioId)
    {
        var pedido = await _unitOfWork.Pedidos.GetByIdAsync(id);
        if (pedido == null)
            throw new InvalidOperationException("Pedido não encontrado");

        if (pedido.Status == StatusPedido.Cancelado)
            throw new InvalidOperationException("Não é possível atualizar pedido cancelado");

        if (updateDto.Status == StatusPedido.Entregue && pedido.Status != StatusPedido.Confirmado)
            throw new InvalidOperationException("Pedido deve ser confirmado antes de ser marcado como entregue (RN02)");

        pedido.Status = updateDto.Status;

        if (updateDto.Status == StatusPedido.Confirmado)
            pedido.DataConfirmacao = DateTime.UtcNow;
        else if (updateDto.Status == StatusPedido.Entregue)
            pedido.DataEntrega = DateTime.UtcNow;

        await _unitOfWork.Pedidos.UpdateAsync(pedido);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(pedido);
    }

    public async Task<PedidoDto> AplicarDescontoAsync(int id, AplicarDescontoDto descontoDto, int usuarioId)
    {
        var pedido = await _unitOfWork.Pedidos.GetByIdAsync(id);
        if (pedido == null)
            throw new InvalidOperationException("Pedido não encontrado");

        var usuario = await _unitOfWork.Usuarios.GetByIdAsync(usuarioId);
        if (usuario == null)
            throw new InvalidOperationException("Usuário não encontrado");

        var percentualDesconto = (descontoDto.Desconto / pedido.ValorTotal) * 100;

        if (percentualDesconto > 10 && usuario.TipoUsuario != TipoUsuario.Gerente)
            throw new UnauthorizedAccessException("Descontos acima de 10% só podem ser aprovados por gerente (RN02)");

        pedido.Desconto = descontoDto.Desconto;
        await _unitOfWork.Pedidos.UpdateAsync(pedido);
        await _unitOfWork.SaveChangesAsync();

        return MapToDto(pedido);
    }

    public async Task<RelatorioVendasDto> GetRelatorioVendasAsync(DateTime dataInicio, DateTime dataFim)
    {
        var pedidos = await _unitOfWork.Pedidos.GetPedidosPorPeriodoAsync(dataInicio, dataFim);
        var pedidosEntregues = pedidos.Where(p => p.Status == StatusPedido.Entregue).ToList();

        var produtosMaisVendidos = pedidosEntregues
            .SelectMany(p => p.Itens)
            .GroupBy(i => new { i.ProdutoId, i.Produto.Nome })
            .Select(g => new ProdutoMaisVendidoDto
            {
                ProdutoId = g.Key.ProdutoId,
                NomeProduto = g.Key.Nome,
                Quantidade = g.Sum(i => i.Quantidade),
                ValorTotal = g.Sum(i => i.SubTotal)
            })
            .OrderByDescending(p => p.Quantidade)
            .Take(10)
            .ToList();

        var temposMediosPreparo = pedidosEntregues
            .Where(p => p.DataConfirmacao.HasValue && p.DataEntrega.HasValue)
            .Select(p => (p.DataEntrega!.Value - p.DataConfirmacao!.Value).TotalMinutes)
            .ToList();

        return new RelatorioVendasDto
        {
            DataInicio = dataInicio,
            DataFim = dataFim,
            TotalPedidos = pedidosEntregues.Count,
            ValorTotalVendas = pedidosEntregues.Sum(p => p.ValorFinal),
            ValorMedioPedido = pedidosEntregues.Any() ? pedidosEntregues.Average(p => p.ValorFinal) : 0,
            TempoMedioPreparoMinutos = temposMediosPreparo.Any() ? (int)temposMediosPreparo.Average() : 0,
            ProdutosMaisVendidos = produtosMaisVendidos
        };
    }

    private static PedidoDto MapToDto(Pedido pedido)
    {
        return new PedidoDto
        {
            Id = pedido.Id,
            UsuarioId = pedido.UsuarioId,
            NomeUsuario = pedido.Usuario?.Nome,
            Status = pedido.Status,
            FormaPagamento = pedido.FormaPagamento,
            ValorTotal = pedido.ValorTotal,
            Desconto = pedido.Desconto,
            ValorFinal = pedido.ValorFinal,
            Observacoes = pedido.Observacoes,
            DataPedido = pedido.DataPedido,
            DataConfirmacao = pedido.DataConfirmacao,
            DataEntrega = pedido.DataEntrega,
            TempoPreparoEstimadoMinutos = pedido.TempoPreparoEstimadoMinutos,
            Itens = pedido.Itens.Select(i => new ItemPedidoDto
            {
                Id = i.Id,
                ProdutoId = i.ProdutoId,
                NomeProduto = i.Produto?.Nome,
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                SubTotal = i.SubTotal,
                Observacoes = i.Observacoes
            }).ToList()
        };
    }
}
