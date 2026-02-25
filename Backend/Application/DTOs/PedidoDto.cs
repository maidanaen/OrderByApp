using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class PedidoDto
{
    public Guid MesaId { get; set; }
    public List<PedidoDetalleDto> items { get; set; } = new();
}

public class PedidoDetalleDto
{
    public Guid ProductoId { get; set; }
    public int Cantidad { get; set; }
}