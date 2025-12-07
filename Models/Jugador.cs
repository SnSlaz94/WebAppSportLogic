using System;
using System.Collections.Generic;

namespace WebAppSportLogic.Models;

public partial class Jugador
{
    public int? Edad { get; set; }

    public long Id { get; set; }

    public string Email { get; set; } = null!;

    public string? EstadoFisico { get; set; }

    public string? EstadoFisicodb { get; set; }

    public string? EstadoSalud { get; set; }

    public string? Nacionalidad { get; set; }

    public string? Nombre { get; set; }

    public string? Posicion { get; set; }

    public long? UsuarioId { get; set; }

    public virtual EstadoFisico? EstadoFisicoNavigation { get; set; }

    public virtual ICollection<HistorialClinico> HistorialClinicos { get; set; } = new List<HistorialClinico>();

    public virtual ICollection<RevisionMedica> RevisionMedicas { get; set; } = new List<RevisionMedica>();

    public virtual Usuario? Usuario { get; set; }
}
