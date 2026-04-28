// ============================================================
// Archivo: Data/ApplicationDbContext.cs
// Descripción: Contexto principal de Entity Framework Core.
//              Define las tablas de la base de datos y sus relaciones.
// ============================================================

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Data
{
    /// <summary>
    /// Contexto principal de la base de datos del sistema UniFidé.
    /// Extiende IdentityDbContext para incluir las tablas de autenticación.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        /// <summary>
        /// Constructor que recibe las opciones de configuración por inyección.
        /// </summary>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> opciones)
            : base(opciones)
        { }

        // -------------------------------------------------------
        // Tablas de la base de datos (DbSets)
        // -------------------------------------------------------

        /// <summary>Tabla de carreras universitarias.</summary>
        public DbSet<Carrera> Carreras { get; set; } = null!;

        /// <summary>Tabla de cursos académicos.</summary>
        public DbSet<Curso> Cursos { get; set; } = null!;

        /// <summary>Tabla de secciones de cursos con docente y horario.</summary>
        public DbSet<SeccionCurso> SeccionesCursos { get; set; } = null!;

        /// <summary>Tabla de prerequisitos de cursos.</summary>
        public DbSet<Prerequisito> Prerequisitos { get; set; } = null!;

        /// <summary>Tabla de perfiles de estudiantes.</summary>
        public DbSet<Estudiante> Estudiantes { get; set; } = null!;

        /// <summary>Tabla de perfiles de docentes.</summary>
        public DbSet<Docente> Docentes { get; set; } = null!;

        /// <summary>Tabla de matrículas.</summary>
        public DbSet<Matricula> Matriculas { get; set; } = null!;

        /// <summary>Tabla de cursos dentro de matrículas.</summary>
        public DbSet<MatriculaCurso> MatriculasCursos { get; set; } = null!;

        /// <summary>Tabla de periodos académicos.</summary>
        public DbSet<PeriodoAcademico> PeriodosAcademicos { get; set; } = null!;

        /// <summary>Tabla de listas de espera (HU-022).</summary>
        public DbSet<ListaEspera> ListasEspera { get; set; } = null!;

        /// <summary>Tabla de solicitudes especiales (HU-026).</summary>
        public DbSet<SolicitudEspecial> SolicitudesEspeciales { get; set; } = null!;

        // -------------------------------------------------------
        // Configuración de relaciones y restricciones con Fluent API
        // -------------------------------------------------------
        protected override void OnModelCreating(ModelBuilder constructor)
        {
            base.OnModelCreating(constructor);

            // Configuración de la entidad Carrera
            constructor.Entity<Carrera>(entidad =>
            {
                entidad.HasKey(c => c.Id);
                entidad.HasIndex(c => c.Codigo).IsUnique();
                entidad.Property(c => c.Codigo).IsRequired().HasMaxLength(10);
                entidad.Property(c => c.Nombre).IsRequired().HasMaxLength(200);
            });

            // Configuración de la entidad Curso
            constructor.Entity<Curso>(entidad =>
            {
                entidad.HasKey(c => c.Id);
                entidad.HasIndex(c => c.Codigo).IsUnique();
                entidad.Property(c => c.Precio).HasColumnType("decimal(10,2)");

                // Un curso pertenece a una carrera
                entidad.HasOne(c => c.Carrera)
                       .WithMany(ca => ca.Cursos)
                       .HasForeignKey(c => c.CarreraId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de Prerequisitos (evitar ciclos)
            constructor.Entity<Prerequisito>(entidad =>
            {
                entidad.HasKey(p => p.Id);

                entidad.HasOne(p => p.Curso)
                       .WithMany(c => c.Prerequisitos)
                       .HasForeignKey(p => p.CursoId)
                       .OnDelete(DeleteBehavior.Restrict);

                entidad.HasOne(p => p.CursoPrerequisido)
                       .WithMany(c => c.EsPrerequisitoDe)
                       .HasForeignKey(p => p.CursoPrerequisidoId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de la entidad Estudiante
            constructor.Entity<Estudiante>(entidad =>
            {
                entidad.HasKey(e => e.Id);
                entidad.HasIndex(e => e.Carne).IsUnique();
                entidad.Property(e => e.Promedio).HasColumnType("decimal(4,2)");

                // Un estudiante tiene un ApplicationUser
                entidad.HasOne(e => e.ApplicationUser)
                       .WithOne(u => u.Estudiante)
                       .HasForeignKey<Estudiante>(e => e.ApplicationUserId)
                       .OnDelete(DeleteBehavior.Cascade);

                // Un estudiante pertenece a una carrera
                entidad.HasOne(e => e.Carrera)
                       .WithMany(c => c.Estudiantes)
                       .HasForeignKey(e => e.CarreraId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de la entidad Docente
            constructor.Entity<Docente>(entidad =>
            {
                entidad.HasKey(d => d.Id);

                entidad.HasOne(d => d.ApplicationUser)
                       .WithOne(u => u.Docente)
                       .HasForeignKey<Docente>(d => d.ApplicationUserId)
                       .OnDelete(DeleteBehavior.Cascade);
            });

            // Configuración de SeccionCurso
            constructor.Entity<SeccionCurso>(entidad =>
            {
                entidad.HasKey(s => s.Id);

                entidad.HasOne(s => s.Curso)
                       .WithMany(c => c.Secciones)
                       .HasForeignKey(s => s.CursoId)
                       .OnDelete(DeleteBehavior.Cascade);

                entidad.HasOne(s => s.Docente)
                       .WithMany(d => d.SeccionesAsignadas)
                       .HasForeignKey(s => s.DocenteId)
                       .OnDelete(DeleteBehavior.SetNull);
            });

            // Configuración de Matrícula
            constructor.Entity<Matricula>(entidad =>
            {
                entidad.HasKey(m => m.Id);
                entidad.HasIndex(m => m.CodigoMatricula).IsUnique();
                entidad.Property(m => m.TotalAPagar).HasColumnType("decimal(12,2)");

                entidad.HasOne(m => m.Estudiante)
                       .WithMany(e => e.Matriculas)
                       .HasForeignKey(m => m.EstudianteId)
                       .OnDelete(DeleteBehavior.Restrict);

                entidad.HasOne(m => m.PeriodoAcademico)
                       .WithMany(p => p.Matriculas)
                       .HasForeignKey(m => m.PeriodoAcademicoId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de MatriculaCurso
            constructor.Entity<MatriculaCurso>(entidad =>
            {
                entidad.HasKey(mc => mc.Id);
                entidad.Property(mc => mc.NotaFinal).HasColumnType("decimal(5,2)");

                entidad.HasOne(mc => mc.Matricula)
                       .WithMany(m => m.CursosMatriculados)
                       .HasForeignKey(mc => mc.MatriculaId)
                       .OnDelete(DeleteBehavior.Cascade);

                entidad.HasOne(mc => mc.SeccionCurso)
                       .WithMany(s => s.Matriculas)
                       .HasForeignKey(mc => mc.SeccionCursoId)
                       .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de PeriodoAcademico
            constructor.Entity<PeriodoAcademico>(entidad =>
            {
                entidad.HasKey(p => p.Id);
                entidad.HasIndex(p => p.Codigo).IsUnique();
            });
        }
    }

}
