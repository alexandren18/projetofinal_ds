using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NourriFast.Application.DTOs;
using NourriFast.Application.Interfaces;
using NourriFast.Domain.Enums;
using System.Security.Claims;

namespace NourriFast.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
[Produces("application/json")]
public class PedidosController : ControllerBase
{
    private readonly IPedidoService _pedidoService;

    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }

    private int GetUsuarioId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.Parse(userIdClaim ?? "0");
    }

    /// <summary>
    /// Obtém todos os pedidos (Atendentes e Gerentes)
    /// </summary>
    /// <returns>Lista de pedidos</returns>
    [HttpGet]
    [Authorize(Roles = "Atendente,Gerente")]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> GetAll()
    {
        var pedidos = await _pedidoService.GetAllAsync();
        return Ok(pedidos);
    }

    /// <summary>
    /// Obtém pedido por ID
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <returns>Dados do pedido</returns>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> GetById(int id)
    {
        var pedido = await _pedidoService.GetByIdAsync(id);
        if (pedido == null)
            return NotFound();

        return Ok(pedido);
    }

    /// <summary>
    /// Obtém pedidos do usuário logado
    /// </summary>
    /// <returns>Lista de pedidos do usuário</returns>
    [HttpGet("meus-pedidos")]
    [Authorize(Roles = "Cliente")]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> GetMeusPedidos()
    {
        var usuarioId = GetUsuarioId();
        var pedidos = await _pedidoService.GetByUsuarioAsync(usuarioId);
        return Ok(pedidos);
    }

    /// <summary>
    /// Obtém pedidos por status
    /// </summary>
    /// <param name="status">Status do pedido</param>
    /// <returns>Lista de pedidos com o status especificado</returns>
    [HttpGet("status/{status}")]
    [Authorize(Roles = "Atendente,Gerente")]
    [ProducesResponseType(typeof(IEnumerable<PedidoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<PedidoDto>>> GetByStatus(StatusPedido status)
    {
        var pedidos = await _pedidoService.GetByStatusAsync(status);
        return Ok(pedidos);
    }

    /// <summary>
    /// Cria um novo pedido
    /// </summary>
    /// <param name="createDto">Dados do pedido</param>
    /// <returns>Pedido criado</returns>
    /// <response code="201">Pedido criado com sucesso</response>
    /// <response code="400">Dados inválidos ou cliente com pendência financeira</response>
    [HttpPost]
    [Authorize(Roles = "Cliente")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PedidoDto>> Create([FromBody] CreatePedidoDto createDto)
    {
        var usuarioId = GetUsuarioId();
        var pedido = await _pedidoService.CreateAsync(usuarioId, createDto);
        return CreatedAtAction(nameof(GetById), new { id = pedido.Id }, pedido);
    }

    /// <summary>
    /// Atualiza o status de um pedido
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <param name="updateDto">Novo status</param>
    /// <returns>Pedido atualizado</returns>
    [HttpPatch("{id}/status")]
    [Authorize(Roles = "Atendente,Gerente")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PedidoDto>> UpdateStatus(int id, [FromBody] UpdateStatusPedidoDto updateDto)
    {
        var usuarioId = GetUsuarioId();
        var pedido = await _pedidoService.UpdateStatusAsync(id, updateDto, usuarioId);
        return Ok(pedido);
    }

    /// <summary>
    /// Aplica desconto em um pedido (Gerentes podem aplicar qualquer desconto, Atendentes até 10%)
    /// </summary>
    /// <param name="id">ID do pedido</param>
    /// <param name="descontoDto">Valor do desconto</param>
    /// <returns>Pedido atualizado</returns>
    [HttpPatch("{id}/desconto")]
    [Authorize(Roles = "Atendente,Gerente")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PedidoDto>> AplicarDesconto(int id, [FromBody] AplicarDescontoDto descontoDto)
    {
        var usuarioId = GetUsuarioId();
        var pedido = await _pedidoService.AplicarDescontoAsync(id, descontoDto, usuarioId);
        return Ok(pedido);
    }

    /// <summary>
    /// Obtém relatório de vendas por período
    /// </summary>
    /// <param name="dataInicio">Data inicial</param>
    /// <param name="dataFim">Data final</param>
    /// <returns>Relatório de vendas</returns>
    [HttpGet("relatorio")]
    [Authorize(Roles = "Gerente")]
    [ProducesResponseType(typeof(RelatorioVendasDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RelatorioVendasDto>> GetRelatorio([FromQuery] DateTime dataInicio, [FromQuery] DateTime dataFim)
    {
        var relatorio = await _pedidoService.GetRelatorioVendasAsync(dataInicio, dataFim);
        return Ok(relatorio);
    }
}
