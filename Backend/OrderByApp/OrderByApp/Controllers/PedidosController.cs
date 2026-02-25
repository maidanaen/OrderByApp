using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
// Controlador para manejar operaciones relacionadas con pedidos
public class PedidosController : ControllerBase
{
    // Inyectamos el servicio de pedidos para manejar la lógica de negocio
    private readonly IPedidoService _pedidoService;
    // Constructor para inicializar el servicio de pedidos
    public PedidosController(IPedidoService pedidoService)
    {
        _pedidoService = pedidoService;
    }
    // Acción para crear un nuevo pedido
    [HttpPost]
    public async Task<ActionResult<Guid>> Post(PedidoDto dto)
    {
        // Intentamos crear el pedido utilizando el servicio y devolvemos el ID del nuevo pedido
        try
        {
            var id = await _pedidoService.CrearPedidoAsync(dto);
            return Ok(id);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    // Acción para finalizar un pedido existente
    [HttpPatch("{id}/finalizar")]
    public async Task<IActionResult> Finalizar(Guid id)
    {
        var resultado = await _pedidoService.FinalizarPedidoAsync(id);
        if (!resultado) return BadRequest("No se pudo finalizar el pedido o ya estaba pagado.");

        return Ok("Pedido finalizado y mesa liberada con éxito.");
    }
    // En API/Controllers/PedidosController.cs

    [HttpGet("mesa/{mesaId}")]
    public async Task<ActionResult<object>> GetPorMesa(Guid mesaId)
    {
        var pedido = await _pedidoService.GetPedidoActivoPorMesaAsync(mesaId);

        if (pedido == null)
            return NotFound("No hay pedidos activos para esta mesa.");

        return Ok(pedido);
    }
}