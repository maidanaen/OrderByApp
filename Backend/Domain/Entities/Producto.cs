using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Producto
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool EstaDisponible { get; set; } = true;
    public string? ImagenUrl { get; set; } // Para el menú digital/QR

    // Relación con Categoría 
    public Guid CategoriaId { get; set; }
    public Categoria? Categoria { get; set; } // Propiedad de navegación
}