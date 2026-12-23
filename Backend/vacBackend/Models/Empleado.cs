using System;
using System.Collections.Generic;

namespace vacBackend.Models;

public partial class Empleado
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string ContrasenaHash { get; set; } = null!;

    public int RolId { get; set; }

    public int DiasDisponiblesVacaciones { get; set; }

    public DateTime FechaCreacion { get; set; }

    public virtual Role Rol { get; set; } = null!;

    public virtual ICollection<SolicitudesVacacione> SolicitudesVacacioneEmpleados { get; set; } = new List<SolicitudesVacacione>();

    public virtual ICollection<SolicitudesVacacione> SolicitudesVacacioneManagers { get; set; } = new List<SolicitudesVacacione>();
}
