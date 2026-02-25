using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs;

public class MesaDto
{
    public Guid Id { get; set; }
    public int Numero { get; set; }
    public int Capacidad { get; set; }
    public string Estado { get; set; } = "Libre";
}