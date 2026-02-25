using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class PedidoService : IPedidoService
{
    private readonly ApplicationDbContext _context;
    private readonly IMesaService _mesaService;

    public PedidoService(ApplicationDbContext context, IMesaService mesaService)
    {
        _context = context;
        _mesaService = mesaService;
    }

    public async Task<Guid> CrearPedidoAsync(PedidoDto dto)
    {
        // 1. Validar que la mesa existe
        var mesa = await _context.Mesas.FindAsync(dto.MesaId);
        if (mesa == null) throw new Exception("La mesa no existe.");

        // 1.2. Crear el pedido
        var nuevoPedido = new Pedido
        {
            MesaId = dto.MesaId,
            Fecha = DateTimeOffset.Now,
            Total = 0,
            Detalles = new List<PedidoDetalle>()
        };

        decimal acumuladoTotal = 0;

        // 2. Procesar cada producto enviado
        foreach (var item in dto.items)
        {
            var producto = await _context.Productos.FindAsync(item.ProductoId);
            if (producto == null) continue;

            var detalle = new PedidoDetalle
            {
                ProductoId = item.ProductoId,
                Cantidad = item.Cantidad,
                PrecioUnitario = producto.Precio // <--- Congelamos el precio actual
            };

            acumuladoTotal += (detalle.PrecioUnitario * detalle.Cantidad);
            nuevoPedido.Detalles.Add(detalle);
        }

        nuevoPedido.Total = acumuladoTotal;

        // 3. Guardar pedido y actualizar estado de mesa
        _context.Pedidos.Add(nuevoPedido);

        // Usamos el servicio de mesa que ya tenías para pasarla a "Ocupada"
        await _mesaService.CambiarEstadoAsync(mesa.Id, "Ocupada");

        await _context.SaveChangesAsync();

        return nuevoPedido.Id;
    }
    // Método para obtener el pedido activo de una mesa
    public async Task<object> GetPedidoActivoPorMesaAsync(Guid mesaId)
    {
        var pedido = await _context.Pedidos
            .Include(p => p.Detalles)
            .ThenInclude(d => d.Producto)
            .Where(p => p.MesaId == mesaId && !p.EstaPagado)
            .OrderByDescending(p => p.Fecha)
            .Select(p => new
            {
                p.Id,
                p.Total,
                p.Fecha,
                Items = p.Detalles.Select(d => new
                {
                    Producto = d.Producto!.Nombre,
                    d.Cantidad,
                    Subtotal = d.PrecioUnitario * d.Cantidad
                })
            })
            .FirstOrDefaultAsync();

        return pedido!;
    }
    // Método para finalizar el pedido (marcar como pagado y liberar la mesa)
    public async Task<bool> FinalizarPedidoAsync(Guid pedidoId)
    {
        var pedido = await _context.Pedidos.FindAsync(pedidoId);

        if (pedido == null || pedido.EstaPagado) return false;

        // 1. Marcamos como pagado
        pedido.EstaPagado = true;

        // 2. Liberamos la mesa
        await _mesaService.CambiarEstadoAsync(pedido.MesaId, "Libre");

        await _context.SaveChangesAsync();
        return true;
    }
}