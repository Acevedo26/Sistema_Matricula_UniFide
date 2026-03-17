// ============================================================
// Archivo: Models/Curso.cs
// Descripción: Entidad que representa un curso universitario.
//              Incluye información académica, horarios y prerequisitos.
// Principio SOLID: S - Responsabilidad única (datos del curso)
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_AcevedoJoseAndres.Models
{
    /// <summary>
    /// Representa un curso académico dentro de una carrera universitaria.
    /// </summary>
    public class Curso
    {
        // Identificador único autoincremental
        public int Id { get; set; }

        // Código único del curso (ej: CS-301, MA-101)
        [Required(ErrorMessage = "El código del curso es obligatorio.")]
        [StringLength(15, ErrorMessage = "El código no puede exceder 15 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        // Nombre del curso
        [Required(ErrorMessage = "El nombre del curso es obligatorio.")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres.")]
        [Display(Name = "Nombre del Curso")]
        public string Nombre { get; set; } = string.Empty;

        // Descripción detallada del curso
        [StringLength(2000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        // Créditos del curso (entre 1 y 6)
        [Required(ErrorMessage = "Los créditos son obligatorios.")]
        [Range(1, 6, ErrorMessage = "Los créditos deben estar entre 1 y 6.")]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; }

        // Horas semanales de clase
        [Required]
        [Range(1, 20)]
        [Display(Name = "Horas Semanales")]
        public int HorasSemanales { get; set; }

        // Semestre recomendado para tomar el curso
        [Range(1, 12)]
        [Display(Name = "Semestre Recomendado")]
        public int? SemestreRecomendado { get; set; }

        // Precio del curso en colones
        [Column(TypeName = "decimal(10,2)")]
        [Display(Name = "Precio (₡)")]
        public decimal Precio { get; set; } = 0;

        // Estado del curso
        [Display(Name = "Estado")]
        public bool EstaActivo { get; set; } = true;

        // Relación con la carrera a la que pertenece
        [Required(ErrorMessage = "Debe seleccionar una carrera.")]
        [Display(Name = "Carrera")]
        public int CarreraId { get; set; }

        // Fecha de creación
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

        // -------------------------------------------------------
        // Relaciones de navegación
        // -------------------------------------------------------

        // Carrera a la que pertenece el curso
        [ForeignKey("CarreraId")]
        public virtual Carrera? Carrera { get; set; }

        // Secciones del curso (grupos con docente y horario)
        public virtual ICollection<SeccionCurso> Secciones { get; set; } = new List<SeccionCurso>();

        // Prerequisitos de este curso
        public virtual ICollection<Prerequisito> Prerequisitos { get; set; } = new List<Prerequisito>();

        // Cursos que tienen este como prerequisito
        public virtual ICollection<Prerequisito> EsPrerequisitoDe { get; set; } = new List<Prerequisito>();
    }

    /// <summary>
    /// Representa la relación de prerequisito entre dos cursos.
    /// </summary>
    public class Prerequisito
    {
        public int Id { get; set; }

        // Curso que requiere el prerequisito
        public int CursoId { get; set; }
        public virtual Curso? Curso { get; set; }

        // Curso que es el prerequisito
        public int CursoPrerequisidoId { get; set; }
        public virtual Curso? CursoPrerequisido { get; set; }

        // Nota mínima requerida (por defecto 60)
        [Range(0, 100)]
        public int NotaMinimaRequerida { get; set; } = 60;
    }

    /// <summary>
    /// Representa una sección específica de un curso con docente y horario.
    /// </summary>
    public class SeccionCurso
    {
        public int Id { get; set; }

        // Número de sección (ej: 01, 02)
        [Required]
        [StringLength(5)]
        public string NumeroSeccion { get; set; } = "01";

        // Días de clase (ej: "Lun/Mie", "Mar/Jue/Vie")
        [Required]
        [StringLength(50)]
        [Display(Name = "Días")]
        public string Dias { get; set; } = string.Empty;

        // Hora de inicio
        [Required]
        [Display(Name = "Hora Inicio")]
        public TimeSpan HoraInicio { get; set; }

        // Hora de fin
        [Required]
        [Display(Name = "Hora Fin")]
        public TimeSpan HoraFin { get; set; }

        // Aula o modalidad virtual
        [StringLength(50)]
        [Display(Name = "Aula")]
        public string? Aula { get; set; }

        // Cupo máximo de estudiantes
        [Range(1, 500)]
        [Display(Name = "Cupo Máximo")]
        public int CupoMaximo { get; set; } = 30;

        // Cupos disponibles
        [Display(Name = "Cupos Disponibles")]
        public int CuposDisponibles { get; set; } = 30;

        // Modalidad de la sección
        public ModalidadCarrera Modalidad { get; set; } = ModalidadCarrera.Presencial;

        // Estado de la sección
        public bool EstaActiva { get; set; } = true;

        // Relaciones
        public int CursoId { get; set; }
        public virtual Curso? Curso { get; set; }

        public int? DocenteId { get; set; }
        public virtual Docente? Docente { get; set; }

        public int? PeriodoAcademicoId { get; set; }
        public virtual PeriodoAcademico? PeriodoAcademico { get; set; }

        // Matrículas en esta sección
        public virtual ICollection<MatriculaCurso> Matriculas { get; set; } = new List<MatriculaCurso>();
    }
}
