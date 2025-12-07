using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class HistorialClinico
{
    public DateOnly? Fecha { get; set; }

    public long Id { get; set; }

    public long? JugadorId { get; set; }

    public string? Descripcion { get; set; }

    public string? Diagnostico { get; set; }

    public string? Tratamiento { get; set; }

    public virtual Jugador? Jugador { get; set; }
}
