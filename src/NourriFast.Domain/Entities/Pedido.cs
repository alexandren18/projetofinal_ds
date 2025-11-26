using NourriFast.Domain.Enums;

namespace NourriFast.Domain.Entities;

public class Pedido
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;
    public StatusPedido Status { get; set; } = StatusPedido.Pendente;
    public FormaPagamento FormaPagamento { get; set; }
    public decimal ValorTotal { get; set; }
    public decimal? Desconto { get; set; }
    public decimal ValorFinal => ValorTotal - (Desconto ?? 0);
    public string? Observacoes { get; set; }
    public DateTime DataPedido { get; set; } = DateTime.UtcNow;
    public DateTime? DataConfirmacao { get; set; }
    public DateTime? DataEntrega { get; set; }
    public int? TempoPreparoEstimadoMinutos { get; set; }

    public ICollection<ItemPedido> Itens { get; set; } = new List<ItemPedido>();

    public void CalcularValorTotal()
    {
        ValorTotal = Itens.Sum(i => i.SubTotal);
    }

    public void CalcularTempoPreparoEstimado()
    {
        if (Itens.Any())
        {
            TempoPreparoEstimadoMinutos = Itens.Max(i => i.Produto.TempoPreparoMinutos);
        }
    }
}
