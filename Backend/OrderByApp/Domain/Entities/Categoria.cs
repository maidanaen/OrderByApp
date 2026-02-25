using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Categoria
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nombre { get; set; } = string.Empty;

    // Relación: Una categoría tiene muchos productos
    public ICollection<Producto> Productos { get; set; } = new List<Producto>();
}