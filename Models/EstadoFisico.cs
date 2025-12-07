using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class EstadoFisico
{
    public long Id { get; set; }

    public long? JugadorId { get; set; }

    public string? Descripcion { get; set; }

    public string? Nivel { get; set; }

    public virtual Jugador? Jugador { get; set; }
}
