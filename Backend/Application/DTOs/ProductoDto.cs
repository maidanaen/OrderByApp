using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;
public class ProductoDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public decimal Precio { get; set; }
    public bool EstaDisponible { get; set; }
    public Guid CategoriaId { get; set; }
    public string? NombreCategoria { get; set; }
}
