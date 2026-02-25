using Application.DTOs;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly ICategoriaService _categoriaService;

    public CategoriasController(ICategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoriaDto>>> Get() => Ok(await _categoriaService.GetAllAsync());

    [HttpPost]
    public async Task<ActionResult<CategoriaDto>> Post(CategoriaDto dto) => Ok(await _categoriaService.CreateAsync(dto));
}