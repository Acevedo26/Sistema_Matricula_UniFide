// ============================================================
// Archivo: Models/Estudiante.cs
// Descripción: Perfil académico del estudiante con historial y progreso.
// ============================================================

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoFinal_AcevedoJoseAndres.Models
{
    /// <summary>
    /// Perfil del estudiante con datos académicos y de progreso en carrera.
    /// </summary>
    public class Estudiante
    {
        public int Id { get; set; }

        // Referencia al usuario de Identity
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;
        public virtual ApplicationUser? ApplicationUser { get; set; }

        // Carrera en la que está inscrito
        [Required(ErrorMessage = "Debe seleccionar una carrera.")]
        [Display(Name = "Carrera")]
        public int CarreraId { get; set; }
        public virtual Carrera? Carrera { get; set; }

        // Número de carné del estudiante
        [Required]
        [StringLength(20)]
        [Display(Name = "Carné")]
        public string Carne { get; set; } = string.Empty;

        // Semestre actual del estudiante
        [Range(1, 12)]
        [Display(Name = "Semestre Actual")]
        public int SemestreActual { get; set; } = 1;

        // Promedio ponderado acumulado (GPA)
        [Column(TypeName = "decimal(4,2)")]
        [Range(0, 10)]
        [Display(Name = "Promedio (GPA)")]
        public decimal Promedio { get; set; } = 0;

        // Total de créditos aprobados
        [Display(Name = "Créditos Aprobados")]
        public int CreditosAprobados { get; set; } = 0;

        // Estado del estudiante (activo, graduado, retirado)
        [Display(Name = "Estado Académico")]
        public EstadoEstudiante Estado { get; set; } = EstadoEstudiante.Activo;

        // Fecha de ingreso a la universidad
        [Display(Name = "Fecha de Ingreso")]
        public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;

        // Matrículas del estudiante
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }

    /// <summary>
    /// Estados académicos posibles para un estudiante.
    /// </summary>
    public enum EstadoEstudiante
    {
        [Display(Name = "Activo")] Activo = 1,
        [Display(Name = "Graduado")] Graduado = 2,
        [Display(Name = "Retirado")] Retirado = 3,
        [Display(Name = "Suspendido")] Suspendido = 4
    }

    // ============================================================
    // Archivo integrado: Models/Docente.cs
    // ============================================================

    /// <summary>
    /// Perfil del docente con información profesional y académica.
    /// </summary>
    public class Docente
    {
        public int Id { get; set; }

        // Referencia al usuario de Identity
        [Required]
        public string ApplicationUserId { get; set; } = string.Empty;
        public virtual ApplicationUser? ApplicationUser { get; set; }

        // Grado académico del docente
        [Required]
        [StringLength(100)]
        [Display(Name = "Grado Académico")]
        public string GradoAcademico { get; set; } = string.Empty;

        // Especialización o área de enfoque
        [StringLength(200)]
        [Display(Name = "Especialización")]
        public string? Especializacion { get; set; }

        // Tipo de contratación
        [Display(Name = "Tipo de Contratación")]
        public TipoContratacion TipoContratacion { get; set; } = TipoContratacion.TiempoCompleto;

        // Fecha de ingreso a la institución
        [Display(Name = "Fecha de Ingreso")]
        public DateTime FechaIngreso { get; set; } = DateTime.UtcNow;

        // Estado activo/inactivo
        public bool EstaActivo { get; set; } = true;

        // Secciones de cursos asignadas a este docente
        public virtual ICollection<SeccionCurso> SeccionesAsignadas { get; set; } = new List<SeccionCurso>();
    }

    /// <summary>
    /// Tipos de contratación para docentes.
    /// </summary>
    public enum TipoContratacion
    {
        [Display(Name = "Tiempo Completo")] TiempoCompleto = 1,
        [Display(Name = "Medio Tiempo")] MedioTiempo = 2,
        [Display(Name = "Por Horas")] PorHoras = 3
    }

    // ============================================================
    // Archivo integrado: Models/Matricula.cs
    // ============================================================

    /// <summary>
    /// Representa el proceso de matrícula de un estudiante en un periodo académico.
    /// </summary>
    public class Matricula
    {
        public int Id { get; set; }

        // Código único de matrícula para comprobante
        [Required]
        [StringLength(30)]
        [Display(Name = "Código de Matrícula")]
        public string CodigoMatricula { get; set; } = string.Empty;

        // Estudiante que realiza la matrícula
        [Required]
        public int EstudianteId { get; set; }
        public virtual Estudiante? Estudiante { get; set; }

        // Periodo académico al que corresponde la matrícula
        [Required]
        public int PeriodoAcademicoId { get; set; }
        public virtual PeriodoAcademico? PeriodoAcademico { get; set; }

        // Estado de la matrícula
        [Display(Name = "Estado")]
        public EstadoMatricula Estado { get; set; } = EstadoMatricula.EnProceso;

        // Total de créditos matriculados
        [Display(Name = "Total Créditos")]
        public int TotalCreditos { get; set; } = 0;

        // Monto total a pagar en colones
        [Column(TypeName = "decimal(12,2)")]
        [Display(Name = "Total a Pagar (₡)")]
        public decimal TotalAPagar { get; set; } = 0;

        // Fecha de creación de la matrícula
        [Display(Name = "Fecha Matrícula")]
        public DateTime FechaMatricula { get; set; } = DateTime.UtcNow;

        // Fecha de pago (si ya se pagó)
        [Display(Name = "Fecha de Pago")]
        public DateTime? FechaPago { get; set; }

        // Método de pago utilizado
        [StringLength(50)]
        [Display(Name = "Método de Pago")]
        public string? MetodoPago { get; set; }

        // Últimos 4 dígitos de la tarjeta (si aplica)
        [StringLength(10)]
        public string? UltimosDigitosTarjeta { get; set; }

        // Cursos matriculados en esta matrícula
        public virtual ICollection<MatriculaCurso> CursosMatriculados { get; set; } = new List<MatriculaCurso>();
    }

    /// <summary>
    /// Estados posibles de una matrícula.
    /// </summary>
    public enum EstadoMatricula
    {
        [Display(Name = "En Proceso")] EnProceso = 1,
        [Display(Name = "Pendiente de Pago")] PendientePago = 2,
        [Display(Name = "Confirmada")] Confirmada = 3,
        [Display(Name = "Cancelada")] Cancelada = 4,
        [Display(Name = "En Lista de Espera")] ListaEspera = 5
    }

    /// <summary>
    /// Representa un curso específico dentro de una matrícula.
    /// </summary>
    public class MatriculaCurso
    {
        public int Id { get; set; }

        public int MatriculaId { get; set; }
        public virtual Matricula? Matricula { get; set; }

        public int SeccionCursoId { get; set; }
        public virtual SeccionCurso? SeccionCurso { get; set; }

        // Estado del curso en la matrícula
        public EstadoMatriculaCurso Estado { get; set; } = EstadoMatriculaCurso.Matriculado;

        // Nota final obtenida (null si aún no hay)
        [Column(TypeName = "decimal(5,2)")]
        [Range(0, 100)]
        public decimal? NotaFinal { get; set; }

        // Fecha en que se agregó a la matrícula
        public DateTime FechaAgregado { get; set; } = DateTime.UtcNow;
    }

    /// <summary>
    /// Estados de un curso dentro de una matrícula.
    /// </summary>
    public enum EstadoMatriculaCurso
    {
        [Display(Name = "Matriculado")] Matriculado = 1,
        [Display(Name = "En Lista de Espera")] ListaEspera = 2,
        [Display(Name = "Cancelado")] Cancelado = 3,
        [Display(Name = "Aprobado")] Aprobado = 4,
        [Display(Name = "Reprobado")] Reprobado = 5
    }

    // ============================================================
    // Archivo integrado: Models/PeriodoAcademico.cs
    // ============================================================

    /// <summary>
    /// Representa un periodo académico (semestre o verano) de la universidad.
    /// </summary>
    public class PeriodoAcademico
    {
        public int Id { get; set; }

        // Código único del periodo (ej: 2026-I, 2026-II)
        [Required]
        [StringLength(20)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        // Nombre descriptivo del periodo
        [Required]
        [StringLength(100)]
        [Display(Name = "Nombre")]
        public string Nombre { get; set; } = string.Empty;

        // Año académico
        [Required]
        [Range(2020, 2100)]
        [Display(Name = "Año")]
        public int Anio { get; set; }

        // Tipo de periodo
        [Display(Name = "Tipo")]
        public TipoPeriodo Tipo { get; set; } = TipoPeriodo.Regular;

        // Fecha de inicio de clases
        [Display(Name = "Inicio de Clases")]
        public DateTime FechaInicioClases { get; set; }

        // Fecha de fin de clases
        [Display(Name = "Fin de Clases")]
        public DateTime FechaFinClases { get; set; }

        // Periodo de matrícula
        [Display(Name = "Inicio Matrícula")]
        public DateTime FechaInicioMatricula { get; set; }

        [Display(Name = "Fin Matrícula")]
        public DateTime FechaFinMatricula { get; set; }

        // Periodo de ajustes
        [Display(Name = "Fin Ajustes")]
        public DateTime FechaFinAjustes { get; set; }

        // Indica si es el periodo activo actual
        [Display(Name = "Periodo Activo")]
        public bool EsActivo { get; set; } = false;

        // Matrículas en este periodo
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();

        // Secciones ofrecidas en este periodo
        public virtual ICollection<SeccionCurso> Secciones { get; set; } = new List<SeccionCurso>();
    }

    /// <summary>
    /// Tipos de periodo académico.
    /// </summary>
    public enum TipoPeriodo
    {
        [Display(Name = "Regular")] Regular = 1,
        [Display(Name = "Verano")] Verano = 2,
        [Display(Name = "Intensivo")] Intensivo = 3
    }

    // ============================================================
    // HU-022: Lista de Espera
    // ============================================================

    /// <summary>
    /// Representa la lista de espera de un curso cuando está lleno.
    /// </summary>
    public class ListaEspera
    {
        public int Id { get; set; }

        public int SeccionCursoId { get; set; }
        public virtual SeccionCurso? SeccionCurso { get; set; }

        public int EstudianteId { get; set; }
        public virtual Estudiante? Estudiante { get; set; }

        public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

        public int Posicion { get; set; }

        public bool EstaConfirmada { get; set; } = false;

        public DateTime? FechaConfirmacion { get; set; }
    }

    // ============================================================
    // HU-026: Solicitudes Especiales
    // ============================================================

    /// <summary>
    /// Representa una solicitud especial de un estudiante.
    /// </summary>
    public class SolicitudEspecial
    {
        public int Id { get; set; }

        public int EstudianteId { get; set; }
        public virtual Estudiante? Estudiante { get; set; }

        public TipoSolicitud Tipo { get; set; }

        public string Descripcion { get; set; } = string.Empty;

        public EstadoSolicitud Estado { get; set; } = EstadoSolicitud.Pendiente;

        public DateTime FechaSolicitud { get; set; } = DateTime.UtcNow;

        public DateTime? FechaRespuesta { get; set; }

        public string? Justificacion { get; set; }

        public string? ResolutorId { get; set; }
    }

    /// <summary>
    /// Tipos de solicitudes especiales.
    /// </summary>
    public enum TipoSolicitud
    {
        [Display(Name = "Cambio de Carrera")]
        CambioCarrera = 1,

        [Display(Name = "Excepción de Horario")]
        ExcepcionHorario = 2,

        [Display(Name = "Ampliación de Cupo")]
        AmpliacionCupo = 3,

        [Display(Name = "Cancelación extemporánea")]
        CancelacionExtemporanea = 4,

        [Display(Name = "Cambio de Sección")]
        CambioSeccion = 5,

        [Display(Name = "Otro")]
        Otro = 99
    }

    /// <summary>
    /// Estados de una solicitud especial.
    /// </summary>
    public enum EstadoSolicitud
    {
        [Display(Name = "Pendiente")]
        Pendiente = 1,

        [Display(Name = "Aprobada")]
        Aprobada = 2,

        [Display(Name = "Rechazada")]
        Rechazada = 3,

        [Display(Name = "En Revisión")]
        EnRevision = 4
    }
}
