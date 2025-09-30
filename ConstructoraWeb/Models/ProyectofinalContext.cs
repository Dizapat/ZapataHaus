using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ConstructoraWeb.Models;

public partial class ProyectofinalContext : DbContext
{
    public ProyectofinalContext()
    {
    }

    public ProyectofinalContext(DbContextOptions<ProyectofinalContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Empleado> Empleados { get; set; }

    public virtual DbSet<Proyecto> Proyectos { get; set; }

    public virtual DbSet<ProyectosCompletado> ProyectosCompletados { get; set; }

    public virtual DbSet<ProyectosEnCurso> ProyectosEnCursos { get; set; }

    public virtual DbSet<ProyectosPendiente> ProyectosPendientes { get; set; }

    public virtual DbSet<ProyectosVendido> ProyectosVendidos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=DESKTOP-BSDGG84\\SQLEXPRESS01;Database=PROYECTOFINAL;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Clientes__3214EC07DB04996B");

            entity.Property(e => e.Direccion).HasMaxLength(200);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.NombreCliente).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);
        });

        modelBuilder.Entity<Empleado>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Empleado__3214EC07EF108154");

            entity.Property(e => e.Cargo).HasMaxLength(100);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Telefono).HasMaxLength(20);

            entity.HasOne(d => d.Usuario).WithMany(p => p.Empleados)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK__Empleados__Usuar__4E88ABD4");
        });

        modelBuilder.Entity<Proyecto>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Proyecto__3214EC072F0FDA45");

            entity.Property(e => e.Descripcion).HasMaxLength(500);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.NombreProyecto).HasMaxLength(100);

            entity.HasOne(d => d.Responsable).WithMany(p => p.Proyectos)
                .HasForeignKey(d => d.ResponsableId)
                .HasConstraintName("FK__Proyectos__Respo__534D60F1");

            entity.HasMany(d => d.Clientes).WithMany(p => p.Proyectos)
                .UsingEntity<Dictionary<string, object>>(
                    "ProyectoCliente",
                    r => r.HasOne<Cliente>().WithMany()
                        .HasForeignKey("ClienteId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ProyectoC__Clien__5812160E"),
                    l => l.HasOne<Proyecto>().WithMany()
                        .HasForeignKey("ProyectoId")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK__ProyectoC__Proye__571DF1D5"),
                    j =>
                    {
                        j.HasKey("ProyectoId", "ClienteId").HasName("PK__Proyecto__A83EA06D3B27FC88");
                        j.ToTable("ProyectoClientes");
                    });
        });

        modelBuilder.Entity<ProyectosCompletado>(entity =>
        {
            entity.HasKey(e => e.ProyectoId).HasName("PK__Proyecto__CF241D650F5B61F9");

            entity.ToTable("Proyectos_Completados");

            entity.Property(e => e.ProyectoId).ValueGeneratedNever();
            entity.Property(e => e.CargoResponsable).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.NombreProyecto).HasMaxLength(100);
            entity.Property(e => e.Responsable).HasMaxLength(100);
        });

        modelBuilder.Entity<ProyectosEnCurso>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Proyecto__3214EC07E804606D");

            entity.ToTable("Proyectos_EnCurso");

            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Responsable).HasMaxLength(100);
        });

        modelBuilder.Entity<ProyectosPendiente>(entity =>
        {
            entity.HasKey(e => e.ProyectoId).HasName("PK__Proyecto__CF241D6554D77D0B");

            entity.ToTable("Proyectos_Pendientes");

            entity.Property(e => e.ProyectoId).ValueGeneratedNever();
            entity.Property(e => e.CargoResponsable).HasMaxLength(100);
            entity.Property(e => e.Descripcion).HasMaxLength(255);
            entity.Property(e => e.Estado).HasMaxLength(50);
            entity.Property(e => e.NombreProyecto).HasMaxLength(100);
            entity.Property(e => e.Responsable).HasMaxLength(100);
        });

        modelBuilder.Entity<ProyectosVendido>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Proyecto__3214EC079688FFF7");

            entity.Property(e => e.NombreCliente).HasMaxLength(150);
            entity.Property(e => e.NombreProyecto).HasMaxLength(150);
            entity.Property(e => e.Precio).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Ubicacion).HasMaxLength(200);
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC0770DFF4B2");

            entity.HasIndex(e => e.Usuario1, "UQ__Usuarios__E3237CF754868233").IsUnique();

            entity.Property(e => e.Activo).HasDefaultValue(true);
            entity.Property(e => e.Contrasena).HasMaxLength(255);
            entity.Property(e => e.NombreCompleto).HasMaxLength(100);
            entity.Property(e => e.Rol).HasMaxLength(20);
            entity.Property(e => e.Usuario1)
                .HasMaxLength(50)
                .HasColumnName("Usuario");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
