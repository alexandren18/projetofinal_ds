namespace NourriFast.Application.DTOs;

public class ItemPedidoDto
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string? NomeProduto { get; set; }
    public int Quantidade { get; set; }
    public decimal PrecoUnitario { get; set; }
    public decimal SubTotal { get; set; }
    public string? Observacoes { get; set; }
}

public class CreateItemPedidoDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; }
    public string? Observacoes { get; set; }
}
