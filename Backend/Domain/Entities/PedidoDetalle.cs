using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class PedidoDetalle
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Cantidad { get; set; }
    public decimal PrecioUnitario { get; set; } // Guardamos el precio del momento

    // Relación con Pedido
    public Guid PedidoId { get; set; }
    public Pedido? Pedido { get; set; }

    // Relación con Producto
    public Guid ProductoId { get; set; }
    public Producto? Producto { get; set; }
}