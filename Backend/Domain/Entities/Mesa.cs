using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities;

public class Mesa
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public int Numero { get; set; }
    public int Capacidad { get; set; }
    public EstadoMesa Estado { get; set; } = EstadoMesa.Libre;
}