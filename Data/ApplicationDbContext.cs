using Microsoft.EntityFrameworkCore;
using ColegioSanJose.Models;

namespace ColegioSanJose.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Alumno> Alumnos { get; set; }
    public DbSet<Materia> Materias { get; set; }
    public DbSet<Expediente> Expedientes { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Expediente>()
            .HasOne(e => e.Alumno)
            .WithMany(a => a.Expedientes)
            .HasForeignKey(e => e.AlumnoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Expediente>()
            .HasOne(e => e.Materia)
            .WithMany(m => m.Expedientes)
            .HasForeignKey(e => e.MateriaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Expediente>()
            .Property(e => e.NotaFinal)
            .HasPrecision(4, 2);

        // Seed data
        modelBuilder.Entity<Alumno>().HasData(
            new Alumno { Id = 1, Nombre = "Carlos", Apellido = "García", Carne = "GA210001", Correo = "cgarcia@colegio.edu" },
            new Alumno { Id = 2, Nombre = "María", Apellido = "López", Carne = "LO210002", Correo = "mlopez@colegio.edu" },
            new Alumno { Id = 3, Nombre = "José", Apellido = "Martínez", Carne = "MA210003", Correo = "jmartinez@colegio.edu" }
        );

        modelBuilder.Entity<Materia>().HasData(
            new Materia { Id = 1, Nombre = "Matemáticas", Codigo = "MAT01", Descripcion = "Álgebra y cálculo básico" },
            new Materia { Id = 2, Nombre = "Lenguaje", Codigo = "LEN01", Descripcion = "Gramática y redacción" },
            new Materia { Id = 3, Nombre = "Ciencias", Codigo = "CIE01", Descripcion = "Biología y química básica" }
        );

        modelBuilder.Entity<Expediente>().HasData(
            new Expediente { Id = 1, AlumnoId = 1, MateriaId = 1, NotaFinal = 8.5m, Observaciones = "Buen desempeño", FechaRegistro = DateTime.Parse("2024-06-01") },
            new Expediente { Id = 2, AlumnoId = 1, MateriaId = 2, NotaFinal = 7.0m, Observaciones = "Puede mejorar", FechaRegistro = DateTime.Parse("2024-06-01") },
            new Expediente { Id = 3, AlumnoId = 2, MateriaId = 1, NotaFinal = 9.0m, Observaciones = "Excelente", FechaRegistro = DateTime.Parse("2024-06-01") },
            new Expediente { Id = 4, AlumnoId = 2, MateriaId = 3, NotaFinal = 6.5m, Observaciones = "Necesita refuerzo", FechaRegistro = DateTime.Parse("2024-06-01") },
            new Expediente { Id = 5, AlumnoId = 3, MateriaId = 2, NotaFinal = 8.0m, Observaciones = "Buena participación", FechaRegistro = DateTime.Parse("2024-06-01") }
        );
    }
}
