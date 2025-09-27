using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Sabores.Models.Entities;

public partial class BebidasContext : DbContext
{
    public BebidasContext()
    {
    }

    public BebidasContext(DbContextOptions<BebidasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bebidas> Bebidas { get; set; }

    public virtual DbSet<Paises> Paises { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;user=root;password=root;database=bebidas", Microsoft.EntityFrameworkCore.ServerVersion.Parse("9.4.0-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Bebidas>(entity =>
        {
            entity.HasKey(e => e.IdBebida).HasName("PRIMARY");

            entity.ToTable("bebidas");

            entity.HasIndex(e => e.PaisId, "pais_id");

            entity.Property(e => e.IdBebida).HasColumnName("id_bebida");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.GraduacionAlcoholica)
                .HasMaxLength(20)
                .HasColumnName("graduacion_alcoholica");
            entity.Property(e => e.IngredientesPrincipales)
                .HasColumnType("text")
                .HasColumnName("ingredientes_principales");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.PaisId).HasColumnName("pais_id");
            entity.Property(e => e.RegionOrigen)
                .HasMaxLength(150)
                .HasColumnName("region_origen");
            entity.Property(e => e.TipoBebida)
                .HasMaxLength(100)
                .HasColumnName("tipo_bebida");

            entity.HasOne(d => d.Pais).WithMany(p => p.Bebidas)
                .HasForeignKey(d => d.PaisId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("bebidas_ibfk_1");
        });

        modelBuilder.Entity<Paises>(entity =>
        {
            entity.HasKey(e => e.IdPais).HasName("PRIMARY");

            entity.ToTable("paises");

            entity.Property(e => e.IdPais).HasColumnName("id_pais");
            entity.Property(e => e.Descripcion)
                .HasColumnType("text")
                .HasColumnName("descripcion");
            entity.Property(e => e.Iso)
                .HasMaxLength(2)
                .IsFixedLength()
                .HasColumnName("iso");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .HasColumnName("nombre");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
