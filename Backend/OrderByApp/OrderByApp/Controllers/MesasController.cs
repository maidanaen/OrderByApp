using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MesasController : ControllerBase
{
    private readonly IMesaService _mesaService;

    public MesasController(IMesaService mesaService)
    {
        _mesaService = mesaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MesaDto>>> Get()
    {
        return Ok(await _mesaService.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<MesaDto>> Post(MesaDto dto)
    {
        return Ok(await _mesaService.CreateAsync(dto));
    }

    [HttpPatch("{id}/estado")]
    public async Task<IActionResult> UpdateEstado(Guid id, [FromBody] string nuevoEstado)
    {
        var resultado = await _mesaService.CambiarEstadoAsync(id, nuevoEstado);
        if (!resultado) return BadRequest("No se pudo cambiar el estado. Verifica el ID y que el estado sea válido (Libre, Ocupada, Reservada, Sucia).");

        return NoContent();
    }
}