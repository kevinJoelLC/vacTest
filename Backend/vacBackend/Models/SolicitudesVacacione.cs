using System;
using System.Collections.Generic;

namespace vacBackend.Models;

public partial class SolicitudesVacacione
{
    public int Id { get; set; }

    public int EmpleadoId { get; set; }

    public DateOnly FechaInicio { get; set; }

    public DateOnly FechaFin { get; set; }

    public short DiasHabiles { get; set; }

    public string Motivo { get; set; } = null!;

    public int EstadoId { get; set; }

    public int? ManagerId { get; set; }

    public DateTime? FechaGestion { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Empleado Empleado { get; set; } = null!;

    public virtual EstadosSolicitud Estado { get; set; } = null!;

    public virtual Empleado? Manager { get; set; }
}
