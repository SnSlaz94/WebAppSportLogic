using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class Entrenamiento
{
    public DateTime? FechaHora { get; set; }

    public long Id { get; set; }

    public long? jugadorid { get; set; }

    public virtual Jugador? jugador { get; set; } = null!;
    public string? Descripcion { get; set; }

    public string? Lugar { get; set; }

    public string? Titulo { get; set; }
}
