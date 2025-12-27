using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ReservaHora.Models;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Reservas> Reservas { get; set; }

    public virtual DbSet<Servicios> Servicios { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reservas>(entity =>
        {
            entity.HasKey(e => e.IdReserva);

            entity.HasIndex(e => new { e.CorreoUsuario, e.FechaReserva, e.HoraReserva }, "IX_Reservas_Correo").IsDescending(false, true, true);

            entity.HasIndex(e => new { e.IdServicio, e.FechaReserva, e.HoraReserva }, "IX_Reservas_ServicioFecha");

            entity.HasIndex(e => new { e.IdServicio, e.FechaReserva, e.HoraReserva }, "UX_Reservas_UnicaConfirmada")
                .IsUnique()
                .HasFilter("([EstadoReserva]='Confirmada')");

            entity.Property(e => e.Comentario)
                .HasMaxLength(300)
                .IsUnicode(false);
            entity.Property(e => e.CorreoUsuario)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.EstadoReserva)
                .HasMaxLength(15)
                .IsUnicode(false)
                .HasDefaultValue("Confirmada", "DF_Reservas_Estado");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Reservas_FechaCreacion");
            entity.Property(e => e.HoraReserva).HasPrecision(0);
            entity.Property(e => e.NombreUsuario)
                .HasMaxLength(120)
                .IsUnicode(false);
            entity.Property(e => e.TelefonoUsuario)
                .HasMaxLength(30)
                .IsUnicode(false);

            entity.HasOne(d => d.IdServicioNavigation).WithMany(p => p.Reservas)
                .HasForeignKey(d => d.IdServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Reservas_Servicios");
        });

        modelBuilder.Entity<Servicios>(entity =>
        {
            entity.HasKey(e => e.IdServicio);

            entity.HasIndex(e => e.NombreServicio, "UX_Servicios_NombreServicio").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true, "DF_Servicios_Activo");
            entity.Property(e => e.FechaCreacion)
                .HasPrecision(0)
                .HasDefaultValueSql("(sysdatetime())", "DF_Servicios_FechaCreacion");
            entity.Property(e => e.NombreServicio)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
