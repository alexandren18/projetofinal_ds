namespace NourriFast.Application.DTOs;

public class ProdutoDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int CategoriaId { get; set; }
    public string? CategoriaNome { get; set; }
    public string? ImagemUrl { get; set; }
    public bool Disponivel { get; set; }
    public int TempoPreparoMinutos { get; set; }
}

public class CreateProdutoDto
{
    public string Nome { get; set; } = string.Empty;
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int CategoriaId { get; set; }
    public string? ImagemUrl { get; set; }
    public int TempoPreparoMinutos { get; set; } = 15;
}

public class UpdateProdutoDto
{
    public string? Nome { get; set; }
    public string? Descricao { get; set; }
    public decimal? Preco { get; set; }
    public int? CategoriaId { get; set; }
    public string? ImagemUrl { get; set; }
    public bool? Disponivel { get; set; }
    public int? TempoPreparoMinutos { get; set; }
}
