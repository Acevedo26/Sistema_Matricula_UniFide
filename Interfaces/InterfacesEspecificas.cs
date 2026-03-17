// ============================================================
// Archivo: Interfaces/InterfacesEspecificas.cs
// Descripción: Interfaces específicas para cada repositorio del sistema.
//              Extienden la interfaz base con operaciones particulares.
// ============================================================

using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Interfaces
{
    // -------------------------------------------------------
    // Interfaz del repositorio de Carreras
    // -------------------------------------------------------
    /// <summary>
    /// Contrato para operaciones específicas del repositorio de carreras.
    /// </summary>
    public interface ICarreraRepositorio : IRepositorio<Carrera>
    {
        ///<summary>Obtiene todas las carreras activas disponibles.</summary>
        Task<IEnumerable<Carrera>> ObtenerCarrerasActivasAsync();

        /// <summary>Busca una carrera por su código único.</summary>
        Task<Carrera?> ObtenerPorCodigoAsync(string codigo);

        /// <summary>Filtra carreras por área de conocimiento.</summary>
        Task<IEnumerable<Carrera>> FiltrarPorAreaAsync(string area);

        /// <summary>Verifica si ya existe una carrera con el código dado.</summary>
        Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId = null);

        /// <summary>Obtiene las carreras con sus cursos incluidos.</summary>
        Task<IEnumerable<Carrera>> ObtenerConCursosAsync();

        /// <summary>Cuenta el total de estudiantes activos por carrera.</summary>
        Task<int> ContarEstudiantesActivosAsync(int carreraId);

        /// <summary>Elimina una carrera solo si no tiene datos dependientes.</summary>
        Task EliminarAsync(int id);
    }

    // -------------------------------------------------------
    // Interfaz del repositorio de Cursos
    // -------------------------------------------------------
    /// <summary>
    /// Contrato para operaciones específicas del repositorio de cursos.
    /// </summary>
    public interface ICursoRepositorio : IRepositorio<Curso>
    {
        /// <summary>Obtiene los cursos de una carrera específica.</summary>
        Task<IEnumerable<Curso>> ObtenerPorCarreraAsync(int carreraId);

        /// <summary>Busca un curso por su código único.</summary>
        Task<Curso?> ObtenerPorCodigoAsync(string codigo);

        /// <summary>Verifica si ya existe un código de curso.</summary>
        Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId = null);

        /// <summary>Obtiene los cursos con sus secciones disponibles para un periodo.</summary>
        Task<IEnumerable<Curso>> ObtenerConSeccionesAsync(int periodoId);

        /// <summary>Verifica si un estudiante tiene los prerequisitos de un curso.</summary>
        Task<bool> EstudianteCumplePrerequisitosAsync(int cursoId, int estudianteId);

        /// <summary>Obtiene los prerequisitos de un curso.</summary>
        Task<IEnumerable<Prerequisito>> ObtenerPrerequisitosAsync(int cursoId);

        /// <summary>Elimina un curso solo si no tiene matrículas activas.</summary>
        Task EliminarAsync(int id);
    }

    // -------------------------------------------------------
    // Interfaz del repositorio de Estudiantes
    // -------------------------------------------------------
    /// <summary>
    /// Contrato para operaciones específicas del repositorio de estudiantes.
    /// </summary>
    public interface IEstudianteRepositorio : IRepositorio<Estudiante>
    {
        /// <summary>Busca un estudiante por su carné.</summary>
        Task<Estudiante?> ObtenerPorCarneAsync(string carne);

        /// <summary>Obtiene el estudiante vinculado a un ApplicationUser.</summary>
        Task<Estudiante?> ObtenerPorUsuarioIdAsync(string userId);

        /// <summary>Obtiene el historial de matrículas de un estudiante.</summary>
        Task<IEnumerable<Matricula>> ObtenerHistorialMatriculasAsync(int estudianteId);

        /// <summary>Obtiene los cursos aprobados de un estudiante.</summary>
        Task<IEnumerable<MatriculaCurso>> ObtenerCursosAprobadosAsync(int estudianteId);

        /// <summary>Obtiene estudiantes por carrera.</summary>
        Task<IEnumerable<Estudiante>> ObtenerPorCarreraAsync(int carreraId);
    }

    // -------------------------------------------------------
    // Interfaz del repositorio de Docentes
    // -------------------------------------------------------
    /// <summary>
    /// Contrato para operaciones específicas del repositorio de docentes.
    /// </summary>
    public interface IDocenteRepositorio : IRepositorio<Docente>
    {
        /// <summary>Obtiene el docente vinculado a un ApplicationUser.</summary>
        Task<Docente?> ObtenerPorUsuarioIdAsync(string userId);

        /// <summary>Obtiene los cursos asignados a un docente en el periodo actual.</summary>
        Task<IEnumerable<SeccionCurso>> ObtenerSeccionesAsignadasAsync(int docenteId, int periodoId);

        /// <summary>Verifica si un docente tiene conflicto de horario.</summary>
        Task<bool> TieneConflictoHorarioAsync(int docenteId, TimeSpan inicio, TimeSpan fin, string dias);
    }

    // -------------------------------------------------------
    // Interfaz del repositorio de Matrículas
    // -------------------------------------------------------
    /// <summary>
    /// Contrato para operaciones específicas del repositorio de matrículas.
    /// </summary>
    public interface IMatriculaRepositorio : IRepositorio<Matricula>
    {
        /// <summary>Obtiene la matrícula activa de un estudiante en el periodo actual.</summary>
        Task<Matricula?> ObtenerMatriculaActivaAsync(int estudianteId, int periodoId);

        /// <summary>Genera un código único de matrícula.</summary>
        Task<string> GenerarCodigoMatriculaAsync();

        /// <summary>Verifica si el estudiante ya está matriculado en un curso.</summary>
        Task<bool> EstaMatriculadoEnCursoAsync(int estudianteId, int seccionId);

        /// <summary>Obtiene estadísticas de matrícula para el dashboard admin.</summary>
        Task<EstadisticasMatricula> ObtenerEstadisticasAsync(int periodoId);
    }

    // -------------------------------------------------------
    // Interfaces de Servicios de negocio
    // -------------------------------------------------------

    /// <summary>
    /// Contrato para la lógica de negocio de carreras.
    /// Principio SOLID: I - Interfaz segregada para el servicio de carreras
    /// </summary>
    public interface ICarreraServicio
    {
        Task<IEnumerable<Carrera>> ObtenerTodasAsync();
        Task<IEnumerable<Carrera>> ObtenerActivasAsync();
        Task<Carrera> ObtenerPorIdAsync(int id);
        Task<Carrera> CrearAsync(Carrera carrera, string usuarioCreador);
        Task<Carrera> ActualizarAsync(Carrera carrera);
        Task CambiarEstadoAsync(int id, bool nuevoEstado, string usuarioActualiza);
        Task<bool> ValidarCodigoUnicoAsync(string codigo, int? exceptoId = null);
        Task EliminarAsync(int id);
    }

    /// <summary>
    /// Contrato para la lógica de negocio de cursos.
    /// </summary>
    public interface ICursoServicio
    {
        Task<IEnumerable<Curso>> ObtenerTodosAsync();
        Task<IEnumerable<Curso>> ObtenerPorCarreraAsync(int carreraId);
        Task<Curso> ObtenerPorIdAsync(int id);
        Task<Curso> CrearAsync(Curso curso);
        Task<Curso> ActualizarAsync(Curso curso);
        Task<bool> ValidarCodigoUnicoAsync(string codigo, int? exceptoId = null);
        Task<bool> EstudiantePuedeMatricularAsync(int cursoId, int estudianteId);
        Task EliminarAsync(int id);
    }

    /// <summary>
    /// Contrato para la lógica de negocio del proceso de matrícula.
    /// </summary>
    public interface IMatriculaServicio
    {
        Task<Matricula> IniciarMatriculaAsync(int estudianteId, int periodoId);
        Task<MatriculaCurso> AgregarCursoAsync(int matriculaId, int seccionId);
        Task RemoverCursoAsync(int matriculaCursoId);
        Task<Matricula> ConfirmarMatriculaAsync(int matriculaId, string metodoPago, string? ultDigitosTarjeta);
        Task<bool> ValidarSinConflictosHorarioAsync(int matriculaId, int nuevaSeccionId);
        Task<EstadisticasMatricula> ObtenerEstadisticasAsync(int periodoId);
    }

    // -------------------------------------------------------
    // Clase auxiliar para estadísticas
    // -------------------------------------------------------
    /// <summary>
    /// Datos estadísticos del proceso de matrícula para el dashboard.
    /// </summary>
    public class EstadisticasMatricula
    {
        public int TotalEstudiantesActivos { get; set; }
        public int TotalCursosAbiertos { get; set; }
        public decimal IngresosTotal { get; set; }
        public int SolicitudesPendientes { get; set; }
        public List<(string Curso, int Porcentaje)> CursosMasDemandados { get; set; } = new();
    }
}
