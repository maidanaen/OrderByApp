using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Pedido
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTimeOffset Fecha { get; set; } = DateTimeOffset.Now;
    public decimal Total { get; set; }
    public bool EstaPagado { get; set; } = false;

    // Relación con Mesa
    public Guid MesaId { get; set; }
    public Mesa? Mesa { get; set; }

    // Relación con los items del pedido
    public ICollection<PedidoDetalle> Detalles { get; set; } = new List<PedidoDetalle>();
}