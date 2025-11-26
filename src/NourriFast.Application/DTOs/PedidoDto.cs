using NourriFast.Domain.Enums;

namespace NourriFast.Application.DTOs;

public class PedidoDto
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public string? NomeUsuario { get; set; }
    public StatusPedido Status { get; set; }
    public FormaPagamento FormaPagamento { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal? Desconto { get; set; }
    public decimal ValorFinal { get; set; }
    public string? Observacoes { get; set; }
    public DateTime DataPedido { get; set; }
    public DateTime? DataConfirmacao { get; set; }
    public DateTime? DataEntrega { get; set; }
    public int? TempoPreparoEstimadoMinutos { get; set; }
    public List<ItemPedidoDto> Itens { get; set; } = new();
}

public class CreatePedidoDto
{
    public FormaPagamento FormaPagamento { get; set; }
    public string? Observacoes { get; set; }
    public List<CreateItemPedidoDto> Itens { get; set; } = new();
}

public class UpdateStatusPedidoDto
{
    public StatusPedido Status { get; set; }
}

public class AplicarDescontoDto
{
    public decimal Desconto { get; set; }
}
