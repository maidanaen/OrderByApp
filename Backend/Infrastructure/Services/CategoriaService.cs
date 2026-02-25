using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class CategoriaService : ICategoriaService
{
    private readonly ApplicationDbContext _context;
    // Inyectamos el contexto de la base de datos para acceder a las entidades
    public CategoriaService(ApplicationDbContext context)
    {
        _context = context;
    }
    // Implementamos el método para obtener todas las categorías, proyectando a DTOs
    public async Task<IEnumerable<CategoriaDto>> GetAllAsync()
    {
        return await _context.Set<Categoria>()
            .Select(c => new CategoriaDto
            {
                Id = c.Id,
                Nombre = c.Nombre
            })
            .ToListAsync();
    }
    // Implementamos el método para crear una nueva categoría a partir de un DTO
    public async Task<CategoriaDto> CreateAsync(CategoriaDto dto)
    {
        // Creamos una nueva entidad de categoría usando los datos del DTO
        var nueva = new Categoria { Nombre = dto.Nombre };
        _context.Set<Categoria>().Add(nueva);
        await _context.SaveChangesAsync();
        // Actualizamos el DTO con el ID generado por la base de datos
        dto.Id = nueva.Id;
        return dto;
    }
}