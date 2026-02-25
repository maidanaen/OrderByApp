using System;
using System.Collections.Generic;
using System.Text;
using Application.DTOs;

namespace Application.Interfaces;

public interface IMesaService
{
    Task<IEnumerable<MesaDto>> GetAllAsync();
    Task<MesaDto> CreateAsync(MesaDto mesaDto);
    Task<bool> CambiarEstadoAsync(Guid id, string nuevoEstado);
}