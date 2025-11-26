using NourriFast.Domain.Enums;

namespace NourriFast.Application.DTOs;

public class UsuarioDto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Endereco { get; set; }
    public TipoUsuario TipoUsuario { get; set; }
    public bool PossuiPendenciaFinanceira { get; set; }
    public bool Ativo { get; set; }
}

public class CreateUsuarioDto
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Senha { get; set; } = string.Empty;
    public string? Telefone { get; set; }
    public string? Endereco { get; set; }
    public TipoUsuario TipoUsuario { get; set; } = TipoUsuario.Cliente;
}

public class UpdateUsuarioDto
{
    public string? Nome { get; set; }
    public string? Telefone { get; set; }
    public string? Endereco { get; set; }
    public bool? PossuiPendenciaFinanceira { get; set; }
}
