using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductosController : ControllerBase
{
    private readonly IProductoService _productoService;
    // Inyectar el servicio de productos a través del constructor
    public ProductosController(IProductoService productoService)
    {
        _productoService = productoService;
    }

    // GET: api/productos
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductoDto>>> Get()
    {
        // Llamar al servicio para obtener todos los productos
        var productos = await _productoService.GetAllAsync();
        return Ok(productos);
    }
    // POST: api/productos
    [HttpPost]
    public async Task<ActionResult<ProductoDto>> Post(ProductoDto productoDto)
    {
        // Llamar al servicio para crear un nuevo producto
        var creado = await _productoService.CreateAsync(productoDto);
        return Ok(creado);
    }
}