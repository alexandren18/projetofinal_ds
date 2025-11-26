using NourriFast.Domain.Enums;

namespace NourriFast.Domain.Entities;

public class Usuario
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Endereco { get; set; }
    public TipoUsuario TipoUsuario { get; set; }
    public bool PossuiPendenciaFinanceira { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
    public DateTime? DataAtualizacao { get; set; }

    public ICollection<Pedido> Pedidos { get; set; } = new List<Pedido>();
}
