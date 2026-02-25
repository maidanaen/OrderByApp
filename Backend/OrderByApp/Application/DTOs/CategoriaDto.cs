using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class CategoriaDto
{
    public Guid Id { get; set; }
    public string Nombre { get; set; } = string.Empty;
}