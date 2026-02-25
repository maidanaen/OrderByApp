using Application.DTOs;
using Application.Interfaces;
using Infrastructure.Persistence;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class ProductoService : IProductoService
{
    private readonly ApplicationDbContext _context;

    public ProductoService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProductoDto>> GetAllAsync()
    {
        return await _context.Productos
            .Include(p => p.Categoria)
            .Select(p => new ProductoDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Descripcion = p.Descripcion,
                Precio = p.Precio,
                EstaDisponible = p.EstaDisponible,
                CategoriaId = p.CategoriaId,
                NombreCategoria = p.Categoria != null ? p.Categoria.Nombre : "Sin Categoría"
            })
            .ToListAsync();
    }

    public async Task<ProductoDto> CreateAsync(ProductoDto dto)
    {
        var nuevoProducto = new Producto
        {
            Nombre = dto.Nombre,
            Descripcion = dto.Descripcion,
            Precio = dto.Precio,
            EstaDisponible = dto.EstaDisponible,
            CategoriaId = dto.CategoriaId
        };

        _context.Productos.Add(nuevoProducto);
        await _context.SaveChangesAsync();

        dto.Id = nuevoProducto.Id;
        return dto;
    }
}