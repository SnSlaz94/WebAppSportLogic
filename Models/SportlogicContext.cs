using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace WebAppSportLogic.Models;

public partial class SportlogicContext : DbContext
{
    public SportlogicContext()
    {
    }

    public SportlogicContext(DbContextOptions<SportlogicContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Entrenador> Entrenadors { get; set; }

    public virtual DbSet<Entrenamiento> Entrenamientos { get; set; }

    public virtual DbSet<EstadoFisico> EstadoFisicos { get; set; }

    public virtual DbSet<HistorialClinico> HistorialClinicos { get; set; }

    public virtual DbSet<Jugador> Jugadors { get; set; }

    public virtual DbSet<RevisionMedica> RevisionMedicas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_general_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Entrenador>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("entrenador");

            entity.HasIndex(e => e.UsuarioId, "usuario_id").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Edad)
                .HasColumnType("int(11)")
                .HasColumnName("edad");
            entity.Property(e => e.Especialidad)
                .HasMaxLength(255)
                .HasColumnName("especialidad");
            entity.Property(e => e.Experiencia)
                .HasMaxLength(255)
                .HasColumnName("experiencia");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
            entity.Property(e => e.UsuarioId)
                .HasColumnType("bigint(20)")
                .HasColumnName("usuario_id");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Entrenador)
                .HasForeignKey<Entrenador>(d => d.UsuarioId)
                .HasConstraintName("fk_entrenador_usuario");
        });

        modelBuilder.Entity<Entrenamiento>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("entrenamientos");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.FechaHora)
                .HasMaxLength(6)
                .HasColumnName("fecha_hora");
            entity.Property(e => e.Lugar)
                .HasMaxLength(255)
                .HasColumnName("lugar");
            entity.Property(e => e.Titulo)
                .HasMaxLength(255)
                .HasColumnName("titulo");
        });

        modelBuilder.Entity<EstadoFisico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("estado_fisico");

            entity.HasIndex(e => e.JugadorId, "UK_gdbt5c8jy2rybdt68vkpi9xkj").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.JugadorId)
                .HasColumnType("bigint(20)")
                .HasColumnName("jugador_id");
            entity.Property(e => e.Nivel)
                .HasMaxLength(255)
                .HasColumnName("nivel");

            entity.HasOne(d => d.Jugador).WithOne(p => p.EstadoFisicoNavigation)
                .HasForeignKey<EstadoFisico>(d => d.JugadorId)
                .HasConstraintName("FKa7o8qdfujtxtcp18htw8e89gw");
        });

        modelBuilder.Entity<HistorialClinico>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("historial_clinico");

            entity.HasIndex(e => e.JugadorId, "FK5m1qa3owv9gmg1lkd3c0u7r6v");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .HasColumnName("descripcion");
            entity.Property(e => e.Diagnostico)
                .HasMaxLength(255)
                .HasColumnName("diagnostico");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.JugadorId)
                .HasColumnType("bigint(20)")
                .HasColumnName("jugador_id");
            entity.Property(e => e.Tratamiento)
                .HasMaxLength(255)
                .HasColumnName("tratamiento");

            entity.HasOne(d => d.Jugador).WithMany(p => p.HistorialClinicos)
                .HasForeignKey(d => d.JugadorId)
                .HasConstraintName("FK5m1qa3owv9gmg1lkd3c0u7r6v");
        });

        modelBuilder.Entity<Jugador>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("jugador");

            entity.HasIndex(e => e.Email, "UK_og9ynu9wuxcsc8rxew31e9qn0").IsUnique();

            entity.HasIndex(e => e.UsuarioId, "usuario_id").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Edad)
                .HasColumnType("int(11)")
                .HasColumnName("edad");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.EstadoFisico)
                .HasMaxLength(255)
                .HasColumnName("estado_fisico");
            entity.Property(e => e.EstadoFisicodb)
                .HasMaxLength(255)
                .HasColumnName("estado_fisicodb");
            entity.Property(e => e.EstadoSalud)
                .HasMaxLength(255)
                .HasColumnName("estado_salud");
            entity.Property(e => e.Nacionalidad)
                .HasMaxLength(255)
                .HasColumnName("nacionalidad");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
            entity.Property(e => e.Posicion)
                .HasMaxLength(255)
                .HasColumnName("posicion");
            entity.Property(e => e.UsuarioId)
                .HasColumnType("bigint(20)")
                .HasColumnName("usuario_id");

            entity.HasOne(d => d.Usuario).WithOne(p => p.Jugador)
                .HasForeignKey<Jugador>(d => d.UsuarioId)
                .HasConstraintName("fk_jugador_usuario");
        });

        modelBuilder.Entity<RevisionMedica>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("revision_medica");

            entity.HasIndex(e => e.JugadorId, "FK4rlpsbwvmnm31w0g8pernx1cg");

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Diagnostico)
                .HasMaxLength(255)
                .HasColumnName("diagnostico");
            entity.Property(e => e.EstadoSalud)
                .HasMaxLength(255)
                .HasColumnName("estado_salud");
            entity.Property(e => e.Fecha).HasColumnName("fecha");
            entity.Property(e => e.JugadorId)
                .HasColumnType("bigint(20)")
                .HasColumnName("jugador_id");
            entity.Property(e => e.Observaciones)
                .HasMaxLength(255)
                .HasColumnName("observaciones");

            entity.HasOne(d => d.Jugador).WithMany(p => p.RevisionMedicas)
                .HasForeignKey(d => d.JugadorId)
                .HasConstraintName("FK4rlpsbwvmnm31w0g8pernx1cg");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "UK_5171l57faosmj8myawaucatdw").IsUnique();

            entity.Property(e => e.Id)
                .HasColumnType("bigint(20)")
                .HasColumnName("id");
            entity.Property(e => e.Email).HasColumnName("email");
            entity.Property(e => e.Nombre)
                .HasMaxLength(255)
                .HasColumnName("nombre");
            entity.Property(e => e.Password)
                .HasMaxLength(255)
                .HasColumnName("password");
            entity.Property(e => e.Rol)
                .HasMaxLength(255)
                .HasColumnName("rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
