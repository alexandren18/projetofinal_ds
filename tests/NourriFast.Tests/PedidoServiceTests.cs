using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using NourriFast.Application.DTOs;
using NourriFast.Application.Services;
using NourriFast.Domain.Entities;
using NourriFast.Domain.Enums;
using NourriFast.Domain.Interfaces;
using Xunit;

namespace NourriFast.Tests;

public class PedidoServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock;
    private readonly PedidoService _pedidoService;

    public PedidoServiceTests()
    {
        _unitOfWorkMock = new Mock<IUnitOfWork>();
        _pedidoService = new PedidoService(_unitOfWorkMock.Object);
    }

    [Fact(DisplayName = "RN01: Cliente com pendência financeira não pode fazer pedido")]
    public async Task CreatePedido_ClienteComPendenciaFinanceira_DeveLancarExcecao()
    {
        // Arrange
        var usuarioId = 1;
        var usuario = new Usuario
        {
            Id = usuarioId,
            Nome = "Cliente Teste",
            Email = "cliente@teste.com",
            PossuiPendenciaFinanceira = true,
            TipoUsuario = TipoUsuario.Cliente
        };

        _unitOfWorkMock.Setup(x => x.Usuarios.GetByIdAsync(usuarioId))
            .ReturnsAsync(usuario);

        var createDto = new CreatePedidoDto
        {
            FormaPagamento = FormaPagamento.Dinheiro,
            Itens = new List<CreateItemPedidoDto>
            {
                new CreateItemPedidoDto { ProdutoId = 1, Quantidade = 1 }
            }
        };

        // Act
        Func<Task> act = async () => await _pedidoService.CreateAsync(usuarioId, createDto);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*pendência financeira*");
    }

    [Fact(DisplayName = "RN02: Pedido deve ser confirmado antes de ser marcado como entregue")]
    public async Task UpdateStatus_PedidoNaoConfirmado_DeveLancarExcecao()
    {
        // Arrange
        var pedidoId = 1;
        var pedido = new Pedido
        {
            Id = pedidoId,
            UsuarioId = 1,
            Status = StatusPedido.Pendente,
            ValorTotal = 100
        };

        _unitOfWorkMock.Setup(x => x.Pedidos.GetByIdAsync(pedidoId))
            .ReturnsAsync(pedido);

        var updateDto = new UpdateStatusPedidoDto { Status = StatusPedido.Entregue };

        // Act
        Func<Task> act = async () => await _pedidoService.UpdateStatusAsync(pedidoId, updateDto, 1);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*confirmado antes*");
    }

    [Fact(DisplayName = "RN02: Descontos acima de 10% requerem aprovação de gerente")]
    public async Task AplicarDesconto_MaisDe10PorcentoSemGerente_DeveLancarExcecao()
    {
        // Arrange
        var pedidoId = 1;
        var usuarioAtendente = new Usuario
        {
            Id = 2,
            Nome = "Atendente",
            TipoUsuario = TipoUsuario.Atendente
        };

        var pedido = new Pedido
        {
            Id = pedidoId,
            UsuarioId = 1,
            Status = StatusPedido.Pendente,
            ValorTotal = 100
        };

        _unitOfWorkMock.Setup(x => x.Pedidos.GetByIdAsync(pedidoId))
            .ReturnsAsync(pedido);

        _unitOfWorkMock.Setup(x => x.Usuarios.GetByIdAsync(usuarioAtendente.Id))
            .ReturnsAsync(usuarioAtendente);

        var descontoDto = new AplicarDescontoDto { Desconto = 15 }; // 15% de desconto

        // Act
        Func<Task> act = async () => await _pedidoService.AplicarDescontoAsync(pedidoId, descontoDto, usuarioAtendente.Id);

        // Assert
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("*gerente*");
    }

    [Fact(DisplayName = "Criar pedido com sucesso quando não há pendências")]
    public async Task CreatePedido_SemPendencias_DeveCriarComSucesso()
    {
        // Arrange
        var usuarioId = 1;
        var usuario = new Usuario
        {
            Id = usuarioId,
            Nome = "Cliente Teste",
            Email = "cliente@teste.com",
            PossuiPendenciaFinanceira = false,
            TipoUsuario = TipoUsuario.Cliente
        };

        var produto = new Produto
        {
            Id = 1,
            Nome = "Hambúrguer",
            Preco = 25.00m,
            Disponivel = true,
            TempoPreparoMinutos = 15
        };

        var pedidoCriado = new Pedido
        {
            Id = 1,
            UsuarioId = usuarioId,
            Usuario = usuario,
            Status = StatusPedido.Pendente,
            FormaPagamento = FormaPagamento.Dinheiro,
            ValorTotal = 25.00m,
            Itens = new List<ItemPedido>
            {
                new ItemPedido
                {
                    Id = 1,
                    ProdutoId = 1,
                    Produto = produto,
                    Quantidade = 1,
                    PrecoUnitario = 25.00m
                }
            }
        };

        _unitOfWorkMock.Setup(x => x.Usuarios.GetByIdAsync(usuarioId)).ReturnsAsync(usuario);
        _unitOfWorkMock.Setup(x => x.Produtos.GetByIdAsync(1)).ReturnsAsync(produto);
        _unitOfWorkMock.Setup(x => x.Pedidos.AddAsync(It.IsAny<Pedido>())).ReturnsAsync(pedidoCriado);
        _unitOfWorkMock.Setup(x => x.Pedidos.GetByIdComItensAsync(It.IsAny<int>())).ReturnsAsync(pedidoCriado);
        _unitOfWorkMock.Setup(x => x.BeginTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.CommitTransactionAsync()).Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync()).ReturnsAsync(1);

        var createDto = new CreatePedidoDto
        {
            FormaPagamento = FormaPagamento.Dinheiro,
            Itens = new List<CreateItemPedidoDto>
            {
                new CreateItemPedidoDto { ProdutoId = 1, Quantidade = 1 }
            }
        };

        // Act
        var result = await _pedidoService.CreateAsync(usuarioId, createDto);

        // Assert
        result.Should().NotBeNull();
        result.ValorTotal.Should().Be(25.00m);
        result.Status.Should().Be(StatusPedido.Pendente);
        result.Itens.Should().HaveCount(1);
    }

    [Fact(DisplayName = "Gerente pode aplicar desconto acima de 10%")]
    public async Task AplicarDesconto_GerenteComMaisDe10Porcento_DeveAplicarComSucesso()
    {
        // Arrange
        var pedidoId = 1;
        var usuarioGerente = new Usuario
        {
            Id = 3,
            Nome = "Gerente",
            TipoUsuario = TipoUsuario.Gerente
        };

        var pedido = new Pedido
        {
            Id = pedidoId,
            UsuarioId = 1,
            Status = StatusPedido.Pendente,
            ValorTotal = 100
        };

        _unitOfWorkMock.Setup(x => x.Pedidos.GetByIdAsync(pedidoId))
            .ReturnsAsync(pedido);

        _unitOfWorkMock.Setup(x => x.Usuarios.GetByIdAsync(usuarioGerente.Id))
            .ReturnsAsync(usuarioGerente);

        _unitOfWorkMock.Setup(x => x.Pedidos.UpdateAsync(It.IsAny<Pedido>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync())
            .ReturnsAsync(1);

        var descontoDto = new AplicarDescontoDto { Desconto = 20 }; // 20% de desconto

        // Act
        var result = await _pedidoService.AplicarDescontoAsync(pedidoId, descontoDto, usuarioGerente.Id);

        // Assert
        result.Should().NotBeNull();
        result.Desconto.Should().Be(20);
    }
}
