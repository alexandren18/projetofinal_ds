namespace NourriFast.Application.DTOs;

public class RelatorioVendasDto
{
    public DateTime DataInicio { get; set; }
    public DateTime DataFim { get; set; }
    public int TotalPedidos { get; set; }
    public decimal ValorTotalVendas { get; set; }
    public decimal ValorMedioPedido { get; set; }
    public int TempoMedioPreparoMinutos { get; set; }
    public List<ProdutoMaisVendidoDto> ProdutosMaisVendidos { get; set; } = new();
}

public class ProdutoMaisVendidoDto
{
    public int ProdutoId { get; set; }
    public string NomeProduto { get; set; } = string.Empty;
    public int Quantidade { get; set; }
    public decimal ValorTotal { get; set; }
}
