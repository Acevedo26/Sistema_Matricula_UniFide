// ============================================================
// Archivo: Models/Carrera.cs
// Descripción: Entidad que representa una carrera universitaria.
//              Incluye relaciones con cursos y estudiantes.
// Principio SOLID: S - Una clase, una responsabilidad (datos de carrera)
// ============================================================

using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AcevedoJoseAndres.Models
{
    /// <summary>
    /// Representa una carrera universitaria en el sistema UniFidé.
    /// Las carreras pueden tener múltiples cursos y estudiantes matriculados.
    /// </summary>
    public class Carrera
    {
        // Identificador único autoincremental
        public int Id { get; set; }

        // Código único de carrera (ej: ISC, ING, ADM)
        [Required(ErrorMessage = "El código de carrera es obligatorio.")]
        [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        // Nombre completo de la carrera
        [Required(ErrorMessage = "El nombre de la carrera es obligatorio.")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres.")]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        // Descripción detallada de la carrera
        [StringLength(1000, ErrorMessage = "La descripción no puede exceder 1000 caracteres.")]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // Duración en semestres (entre 4 y 12)
        [Required(ErrorMessage = "La duración es obligatoria.")]
        [Range(4, 12, ErrorMessage = "La duración debe estar entre 4 y 12 semestres.")]
        [Display(Name = "Duración (semestres)")]
        public int DuracionSemestres { get; set; }

        // Total de créditos requeridos para graduarse
        [Required(ErrorMessage = "Los créditos totales son obligatorios.")]
        [Range(1, 500, ErrorMessage = "Los créditos deben estar entre 1 y 500.")]
        [Display(Name = "Créditos Totales")]
        public int CreditosTotales { get; set; }

        // Modalidad de la carrera (Presencial, Virtual, Híbrida)
        [Required(ErrorMessage = "La modalidad es obligatoria.")]
        [Display(Name = "Modalidad")]
        public ModalidadCarrera Modalidad { get; set; } = ModalidadCarrera.Presencial;

        // Estado activo/inactivo de la carrera
        [Display(Name = "Estado")]
        public bool EstaActiva { get; set; } = true;

        // Área de conocimiento (para filtros)
        [StringLength(100)]
        [Display(Name = "Área de Conocimiento")]
        public string? AreaConocimiento { get; set; }

        // Fecha de creación del registro
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // Usuario que creó el registro (auditoría)
        [StringLength(100)]
        public string? CreadoPor { get; set; }

        // Fecha de última modificación
        public DateTime? FechaModificacion { get; set; }

        // -------------------------------------------------------
        // Relaciones de navegación
        // -------------------------------------------------------

        // Cursos pertenecientes a esta carrera
        public virtual ICollection<Curso> Cursos { get; set; } = new List<Curso>();

        // Estudiantes matriculados en esta carrera
        public virtual ICollection<Estudiante> Estudiantes { get; set; } = new List<Estudiante>();
    }

    /// <summary>
    /// Modalidades disponibles para las carreras universitarias.
    /// </summary>
    public enum ModalidadCarrera
    {
        [Display(Name = "Presencial")]
        Presencial = 1,

        [Display(Name = "Virtual")]
        Virtual = 2,

        [Display(Name = "Híbrida")]
        Hibrida = 3
    }
}
