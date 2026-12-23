using System;
using System.Collections.Generic;

namespace vacBackend.Models;

public partial class EstadosSolicitud
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual ICollection<SolicitudesVacacione> SolicitudesVacaciones { get; set; } = new List<SolicitudesVacacione>();
}
