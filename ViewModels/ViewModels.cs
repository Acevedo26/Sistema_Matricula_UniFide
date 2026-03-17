// ============================================================
// Archivo: ViewModels/ViewModels.cs
// Descripción: Modelos de vista (ViewModel) para transferir datos
//              entre controladores y vistas Razor del sistema.
// Principio SOLID: S - Cada ViewModel tiene un propósito específico
// ============================================================

using System.ComponentModel.DataAnnotations;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.ViewModels
{
    // -------------------------------------------------------
    // ViewModels de Autenticación
    // -------------------------------------------------------

    /// <summary>
    /// Datos necesarios para el formulario de inicio de sesión.
    /// Corresponde a la pantalla de Login (Página 1 del prototipo).
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El correo institucional es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [Display(Name = "Correo Institucional")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        [Display(Name = "Mantener sesión activa")]
        public bool RecordarSesion { get; set; } = false;

        // URL de retorno tras el login exitoso
        public string? UrlRetorno { get; set; }
    }

    /// <summary>
    /// Datos necesarios para el formulario de registro de nuevo estudiante.
    /// Corresponde a HU-001: Registro de Estudiante.
    /// </summary>
    public class RegistroViewModel
    {
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres.")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de identificación es obligatorio.")]
        [StringLength(20)]
        [Display(Name = "Número de Identificación")]
        public string NumeroIdentificacion { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo institucional es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [Display(Name = "Correo Institucional")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria.")]
        [StringLength(100, MinimumLength = 8,
            ErrorMessage = "La contraseña debe tener entre 8 y 100 caracteres.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme su contraseña.")]
        [DataType(DataType.Password)]
        [Compare("Contrasena", ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar Contraseña")]
        public string ConfirmacionContrasena { get; set; } = string.Empty;

        [Required(ErrorMessage = "Debe seleccionar una carrera.")]
        [Display(Name = "Carrera")]
        public int CarreraId { get; set; }

        // Lista de carreras para el dropdown del formulario
        public List<Carrera> CarrerasDisponibles { get; set; } = new();
    }

    // -------------------------------------------------------
    // ViewModels de Carrera
    // -------------------------------------------------------

    /// <summary>
    /// ViewModel para crear o editar una carrera universitaria.
    /// Incluye validaciones del formulario administrativo.
    /// </summary>
    public class CarreraViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(10, ErrorMessage = "El código no puede exceder 10 caracteres.")]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(200, ErrorMessage = "El nombre no puede exceder 200 caracteres.")]
        [Display(Name = "Nombre de la Carrera")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(1000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "La duración es obligatoria.")]
        [Range(4, 12, ErrorMessage = "La duración debe estar entre 4 y 12 semestres.")]
        [Display(Name = "Duración (semestres)")]
        public int DuracionSemestres { get; set; }

        [Required(ErrorMessage = "Los créditos son obligatorios.")]
        [Range(1, 500)]
        [Display(Name = "Créditos Totales")]
        public int CreditosTotales { get; set; }

        [Required(ErrorMessage = "La modalidad es obligatoria.")]
        [Display(Name = "Modalidad")]
        public ModalidadCarrera Modalidad { get; set; }

        [StringLength(100)]
        [Display(Name = "Área de Conocimiento")]
        public string? AreaConocimiento { get; set; }

        public bool EstaActiva { get; set; } = true;

        // Estadísticas para mostrar en la vista de detalle
        public int TotalEstudiantes { get; set; }
        public int TotalCursos { get; set; }
    }

    // -------------------------------------------------------
    // ViewModels de Curso
    // -------------------------------------------------------

    /// <summary>
    /// ViewModel para crear o editar un curso académico.
    /// </summary>
    public class CursoViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El código es obligatorio.")]
        [StringLength(15)]
        [Display(Name = "Código")]
        public string Codigo { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [StringLength(200)]
        [Display(Name = "Nombre del Curso")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(2000)]
        [Display(Name = "Descripción")]
        public string? Descripcion { get; set; }

        [Required]
        [Range(1, 6, ErrorMessage = "Los créditos deben estar entre 1 y 6.")]
        [Display(Name = "Créditos")]
        public int Creditos { get; set; }

        [Required]
        [Range(1, 20)]
        [Display(Name = "Horas Semanales")]
        public int HorasSemanales { get; set; }

        [Range(1, 12)]
        [Display(Name = "Semestre Recomendado")]
        public int? SemestreRecomendado { get; set; }

        [Display(Name = "Precio (₡)")]
        [Range(0, 999999.99)]
        public decimal Precio { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una carrera.")]
        [Display(Name = "Carrera")]
        public int CarreraId { get; set; }

        public bool EstaActivo { get; set; } = true;

        // Lista de carreras para el selector
        public List<Carrera> CarrerasDisponibles { get; set; } = new();

        // Lista de cursos disponibles para prerequisitos
        public List<Curso> CursosDisponiblesPrerequisito { get; set; } = new();

        // IDs de prerequisitos seleccionados
        public List<int> IdsPrerequisitosSeleccionados { get; set; } = new();
    }

    // -------------------------------------------------------
    // ViewModels del Dashboard Estudiantil
    // -------------------------------------------------------

    /// <summary>
    /// ViewModel para el dashboard principal del estudiante.
    /// Corresponde a la Página 2 del prototipo (Dashboard).
    /// </summary>
    public class DashboardEstudianteViewModel
    {
        // Nombre del estudiante para el saludo
        public string NombreEstudiante { get; set; } = string.Empty;

        // Nombre de la carrera
        public string NombreCarrera { get; set; } = string.Empty;

        // Métricas académicas
        public int CreditosAprobados { get; set; }
        public int CursosActivos { get; set; }
        public decimal Promedio { get; set; }
        public int DiasRestantesMatricula { get; set; }

        // Progreso de la matrícula actual
        public int PasoActualMatricula { get; set; } = 1;
        public int TotalPasosMatricula { get; set; } = 5;
        public int PorcentajeProgreso { get; set; }
        public bool DatosPersonalesCompletos { get; set; }
        public bool SeleccionCursosCompleta { get; set; }
        public bool ValidacionPrerequisitosCompleta { get; set; }
        public bool PagoRealizado { get; set; }

        // Cursos matriculados en el semestre actual
        public List<CursoResumen> CursosActuales { get; set; } = new();

        // Recomendaciones de la IA
        public List<RecomendacionCurso> RecomendacionesIA { get; set; } = new();

        // Nombre del periodo académico activo
        public string PeriodoActual { get; set; } = string.Empty;

        // Horario del día actual
        public List<EventoHorario> HorarioHoy { get; set; } = new();
    }

    /// <summary>Resumen simplificado de un curso para el dashboard.</summary>
    public class CursoResumen
    {
        public string Codigo { get; set; } = string.Empty;
        public string Nombre { get; set; } = string.Empty;
        public string NombreDocente { get; set; } = string.Empty;
        public string Horario { get; set; } = string.Empty;
        public string Aula { get; set; } = string.Empty;
        public string Modalidad { get; set; } = string.Empty;
        public string ColorEtiqueta { get; set; } = "#4F46E5"; // Color para el avatar
    }

    /// <summary>Recomendación de curso por el asistente IA.</summary>
    public class RecomendacionCurso
    {
        public string Nombre { get; set; } = string.Empty;
        public string Tipo { get; set; } = string.Empty; // Electiva, Humanidades, Técnica
        public int Creditos { get; set; }
    }

    /// <summary>Evento del horario del día actual.</summary>
    public class EventoHorario
    {
        public string Hora { get; set; } = string.Empty;
        public string NombreCurso { get; set; } = string.Empty;
        public string Ubicacion { get; set; } = string.Empty;
        public string NombreDocente { get; set; } = string.Empty;
    }

    // -------------------------------------------------------
    // ViewModels del Dashboard Administrativo
    // -------------------------------------------------------

    /// <summary>
    /// ViewModel para el dashboard del administrador.
    /// Corresponde a la Página 10 del prototipo (Panel del Administrador).
    /// </summary>
    public class DashboardAdminViewModel
    {
        // KPIs principales
        public int TotalEstudiantesActivos { get; set; }
        public int TotalCursosAbiertos { get; set; }
        public decimal IngresosTotal { get; set; }
        public int SolicitudesPendientes { get; set; }

        // Variaciones porcentuales vs periodo anterior
        public double VariacionEstudiantes { get; set; } = 5;
        public double VariacionCursos { get; set; } = 12;
        public double VariacionIngresos { get; set; } = 8;

        // Cursos con mayor demanda
        public List<(string Nombre, int Porcentaje)> CursosMasDemandados { get; set; } = new();

        // Alertas del sistema
        public List<AlertaSistema> Alertas { get; set; } = new();

        // Periodo académico actual
        public string PeriodoActual { get; set; } = string.Empty;
    }

    /// <summary>Alerta del sistema IA para el panel administrativo.</summary>
    public class AlertaSistema
    {
        public string Titulo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public NivelAlerta Nivel { get; set; }
    }

    /// <summary>Niveles de alerta del sistema.</summary>
    public enum NivelAlerta
    {
        Info = 0,
        Advertencia = 1,
        Error = 2,
        Critico = 3
    }

    // -------------------------------------------------------
    // ViewModel del Proceso de Matrícula
    // -------------------------------------------------------

    /// <summary>
    /// ViewModel para el proceso de pago de matrícula.
    /// Corresponde a la Página 6 del prototipo (Pago).
    /// </summary>
    public class PagoMatriculaViewModel
    {
        public int MatriculaId { get; set; }

        // Resumen de cursos seleccionados
        public List<CursoEnMatricula> CursosSeleccionados { get; set; } = new();

        // Totales
        public decimal TotalCursos { get; set; }
        public decimal CargosAdministrativos { get; set; } = 0;
        public decimal TotalAPagar { get; set; }

        // Método de pago seleccionado
        public MetodoPago MetodoPagoSeleccionado { get; set; } = MetodoPago.TarjetaCredito;

        // Datos de tarjeta (si aplica)
        [StringLength(19)]
        [Display(Name = "Número de Tarjeta")]
        public string? NumeroTarjeta { get; set; }

        [StringLength(7)]
        [Display(Name = "Fecha de Expiración")]
        public string? FechaExpiracion { get; set; }

        [StringLength(4)]
        [Display(Name = "CVC / CVV")]
        public string? CvvTarjeta { get; set; }

        [StringLength(100)]
        [Display(Name = "Nombre en la Tarjeta")]
        public string? NombreTarjeta { get; set; }
    }

    /// <summary>Curso incluido en una matrícula con sus datos de pago.</summary>
    public class CursoEnMatricula
    {
        public string Nombre { get; set; } = string.Empty;
        public int Creditos { get; set; }
        public decimal Precio { get; set; }
    }

    /// <summary>Métodos de pago disponibles en el sistema.</summary>
    public enum MetodoPago
    {
        [Display(Name = "Tarjeta de Crédito / Débito")]
        TarjetaCredito = 1,

        [Display(Name = "SINPE Móvil")]
        SinpeMovil = 2,

        [Display(Name = "Cajas de la Universidad")]
        CajasUniversidad = 3
    }
}
