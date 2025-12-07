using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class Entrenador
{
    public int Edad { get; set; }

    public long Id { get; set; }

    public string? Especialidad { get; set; }

    public string? Experiencia { get; set; }

    public string? Nombre { get; set; }

    public long? UsuarioId { get; set; }

    public virtual Usuario? Usuario { get; set; }
}
