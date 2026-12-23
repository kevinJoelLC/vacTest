using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace vacBackend.Models;

public partial class VacacionesDbContext : DbContext
{
    public VacacionesDbContext()
    {
    }

    public VacacionesDbContext(DbContextOptions<VacacionesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<EstadosSolicitud> EstadosSolicituds { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<SolicitudesVacacione> SolicitudesVacaciones { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasIndex(e => e.Email, "UQ_Empleados_Email").IsUnique();

            entity.Property(e => e.ContrasenaHash).HasMaxLength(256);
            entity.Property(e => e.DiasDisponiblesVacaciones).HasDefaultValue(12, "DF_Empleados_DiasVacaciones");
            entity.Property(e => e.Email).HasMaxLength(256);
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_Empleados_FechaCreacion");
            entity.Property(e => e.Nombre).HasMaxLength(100);

            entity.HasOne(d => d.Rol).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.RolId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Empleados_Roles");
        });

        modelBuilder.Entity<EstadosSolicitud>(entity =>
        {
            entity.ToTable("EstadosSolicitud");

            entity.HasIndex(e => e.Nombre, "UQ_EstadosSolicitud_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasIndex(e => e.Nombre, "UQ_Roles_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<SolicitudesVacacione>(entity =>
        {
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysutcdatetime())", "DF_SolicitudesVacaciones_FechaCreacion");
            entity.Property(e => e.FechaGestion).HasPrecision(0);
            entity.Property(e => e.Motivo)
                .HasMaxLength(500)
                .HasDefaultValue("", "DF_SolicitudesVacaciones_Motivo");

            entity.HasOne(d => d.Empleado).WithMany(p => p.SolicitudesVacacioneEmpleados)
                .HasForeignKey(d => d.EmpleadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SolicitudesVacaciones_Empleados");

            entity.HasOne(d => d.Estado).WithMany(p => p.SolicitudesVacaciones)
                .HasForeignKey(d => d.EstadoId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_SolicitudesVacaciones_EstadosSolicitud");

            entity.HasOne(d => d.Manager).WithMany(p => p.SolicitudesVacacioneManagers)
                .HasForeignKey(d => d.ManagerId)
                .HasConstraintName("FK_SolicitudesVacaciones_Manager");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
