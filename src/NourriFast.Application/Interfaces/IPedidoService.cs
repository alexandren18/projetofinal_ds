using NourriFast.Application.DTOs;
using NourriFast.Domain.Enums;

namespace NourriFast.Application.Interfaces;

public interface IPedidoService
{
    Task<PedidoDto?> GetByIdAsync(int id);
    Task<IEnumerable<PedidoDto>> GetAllAsync();
    Task<IEnumerable<PedidoDto>> GetByUsuarioAsync(int usuarioId);
    Task<IEnumerable<PedidoDto>> GetByStatusAsync(StatusPedido status);
    Task<PedidoDto> CreateAsync(int usuarioId, CreatePedidoDto createDto);
    Task<PedidoDto> UpdateStatusAsync(int id, UpdateStatusPedidoDto updateDto, int usuarioId);
    Task<PedidoDto> AplicarDescontoAsync(int id, AplicarDescontoDto descontoDto, int usuarioId);
    Task<RelatorioVendasDto> GetRelatorioVendasAsync(DateTime dataInicio, DateTime dataFim);
}
