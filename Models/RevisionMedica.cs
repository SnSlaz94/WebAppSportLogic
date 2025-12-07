using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class RevisionMedica
{
    public DateOnly? Fecha { get; set; }

    public long Id { get; set; }

    public long? JugadorId { get; set; }

    public string? Diagnostico { get; set; }

    public string? EstadoSalud { get; set; }

    public string? Observaciones { get; set; }

    public virtual Jugador? Jugador { get; set; }
}
