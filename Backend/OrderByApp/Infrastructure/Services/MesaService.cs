using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services;

public class MesaService : IMesaService
{
    private readonly ApplicationDbContext _context;

    public MesaService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<MesaDto>> GetAllAsync()
    {
        return await _context.Set<Mesa>()
            .Select(m => new MesaDto
            {
                Id = m.Id,
                Numero = m.Numero,
                Capacidad = m.Capacidad,
                Estado = m.Estado.ToString() // Convertimos el Enum a texto
            })
            .ToListAsync();
    }

    public async Task<MesaDto> CreateAsync(MesaDto dto)
    {
        var mesa = new Mesa
        {
            Numero = dto.Numero,
            Capacidad = dto.Capacidad
        };
        _context.Set<Mesa>().Add(mesa);
        await _context.SaveChangesAsync();
        dto.Id = mesa.Id;
        return dto;
    }

    public async Task<bool> CambiarEstadoAsync(Guid id, string nuevoEstado)
    {
        var mesa = await _context.Set<Mesa>().FindAsync(id);
        if (mesa == null) return false;

        if (Enum.TryParse<EstadoMesa>(nuevoEstado, true, out var estado))
        {
            mesa.Estado = estado;
            await _context.SaveChangesAsync();
            return true;
        }
        return false;
    }
}