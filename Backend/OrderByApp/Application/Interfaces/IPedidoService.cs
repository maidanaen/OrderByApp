using Application.DTOs;

namespace Application.Interfaces;

public interface IPedidoService
{
    Task<Guid> CrearPedidoAsync(PedidoDto dto);
    Task<object> GetPedidoActivoPorMesaAsync(Guid mesaId);
    Task<bool> FinalizarPedidoAsync(Guid pedidoId);
}