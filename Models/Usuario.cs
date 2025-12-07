using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class Usuario
{
    public long Id { get; set; }

    public string? Email { get; set; }

    public string? Nombre { get; set; }

    public string? Password { get; set; }

    public string? Rol { get; set; }

    public virtual Entrenador? Entrenador { get; set; }

    public virtual Jugador? Jugador { get; set; }
}
