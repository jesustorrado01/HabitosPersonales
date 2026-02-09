using System;
using System.Collections.Generic;
using Rutina.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Rutina.Infrastructure.Data;

public partial class HabitoUsuarioContext : DbContext
{
    public HabitoUsuarioContext()
    {
    }

    public HabitoUsuarioContext(DbContextOptions<HabitoUsuarioContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Frecuencium> Frecuencia { get; set; }

    public virtual DbSet<Habito> Habitos { get; set; }

    public virtual DbSet<RegistroDiario> RegistroDiarios { get; set; }

    public virtual DbSet<RegistroHabito> RegistroHabitos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Frecuencium>(entity =>
        {
            entity.HasKey(e => e.IdFrecuencia).HasName("PK__Frecuenc__CEAE124AB6C0C17D");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(50);
        });

        modelBuilder.Entity<Habito>(entity =>
        {
            entity.HasKey(e => e.IdHabito).HasName("PK__Habito__F712A0C8A1F423BF");

            entity.ToTable("Habito");

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.ObjetivoNumerico).HasDefaultValue(1);

            entity.HasOne(d => d.IdFrecuenciaNavigation).WithMany(p => p.Habitos)
                .HasForeignKey(d => d.IdFrecuencia)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habito_Frecuencia");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Habitos)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Habito_Usuario");
        });

        modelBuilder.Entity<RegistroDiario>(entity =>
        {
            entity.HasKey(e => e.IdRegistroDiario).HasName("PK__Registro__5216A510554C05D3");

            entity.ToTable("RegistroDiario");

            entity.HasIndex(e => new { e.IdUsuario, e.Fecha }, "UQ_Usuario_Fecha").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nota).HasMaxLength(1000);

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.RegistroDiarios)
                .HasForeignKey(d => d.IdUsuario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistroDiario_Usuario");
        });

        modelBuilder.Entity<RegistroHabito>(entity =>
        {
            entity.HasKey(e => e.IdRegistroHabito).HasName("PK__Registro__E129DF53A08BF860");

            entity.ToTable("RegistroHabito");

            entity.HasIndex(e => new { e.IdRegistroDiario, e.IdHabito }, "UQ_Registro_Unico_Por_Habito").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Cumplido).HasDefaultValue(false);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.IdHabitoNavigation).WithMany(p => p.RegistroHabitos)
                .HasForeignKey(d => d.IdHabito)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistroHabito_Habito");

            entity.HasOne(d => d.IdRegistroDiarioNavigation).WithMany(p => p.RegistroHabitos)
                .HasForeignKey(d => d.IdRegistroDiario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RegistroHabito_Diario");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__Usuario__5B65BF9706DC8414");

            entity.ToTable("Usuario");

            entity.HasIndex(e => e.CorreoElectronico, "UQ__Usuario__531402F32EF4B2E2").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.CorreoElectronico).HasMaxLength(255);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
