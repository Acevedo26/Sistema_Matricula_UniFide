// ============================================================
// Archivo: Exceptions/ExcepcionesDominio.cs
// Descripción: Excepciones personalizadas para el dominio del sistema
//              de matrícula universitaria. Facilitan el manejo de
//              errores específicos del negocio con mensajes claros.
// Principio SOLID: S - Cada excepción tiene una responsabilidad específica
// ============================================================

namespace ProyectoFinal_AcevedoJoseAndres.Exceptions
{
    // -------------------------------------------------------
    // Excepciones relacionadas con Carreras
    // -------------------------------------------------------

    /// <summary>
    /// Se lanza cuando no se encuentra una carrera con el ID o código especificado.
    /// </summary>
    public class CarreraNoEncontradaException : Exception
    {
        public int? CarreraId { get; }
        public string? Codigo { get; }

        public CarreraNoEncontradaException(int carreraId)
            : base($"No se encontró ninguna carrera con el ID {carreraId}.")
        {
            CarreraId = carreraId;
        }

        public CarreraNoEncontradaException(string codigo)
            : base($"No se encontró ninguna carrera con el código '{codigo}'.")
        {
            Codigo = codigo;
        }
    }

    /// <summary>
    /// Se lanza cuando se intenta crear una carrera con un código que ya existe.
    /// </summary>
    public class CodigoCarreraDuplicadoException : Exception
    {
        public string Codigo { get; }

        public CodigoCarreraDuplicadoException(string codigo)
            : base($"Ya existe una carrera registrada con el código '{codigo}'. Los códigos deben ser únicos.")
        {
            Codigo = codigo;
        }
    }

    /// <summary>
    /// Se lanza cuando se intenta desactivar una carrera con estudiantes activos
    /// sin confirmación previa.
    /// </summary>
    public class CarreraConEstudiantesActivosException : Exception
    {
        public int CarreraId { get; }
        public int CantidadEstudiantes { get; }

        public CarreraConEstudiantesActivosException(int carreraId, int cantidad)
            : base($"La carrera ID {carreraId} tiene {cantidad} estudiante(s) activo(s). " +
                   $"¿Desea continuar con la desactivación?")
        {
            CarreraId = carreraId;
            CantidadEstudiantes = cantidad;
        }
    }

    // -------------------------------------------------------
    // Excepciones relacionadas con Cursos
    // -------------------------------------------------------

    /// <summary>
    /// Se lanza cuando no se encuentra un curso con el ID o código especificado.
    /// </summary>
    public class CursoNoEncontradoException : Exception
    {
        public int? CursoId { get; }
        public string? Codigo { get; }

        public CursoNoEncontradoException(int cursoId)
            : base($"No se encontró ningún curso con el ID {cursoId}.")
        {
            CursoId = cursoId;
        }

        public CursoNoEncontradoException(string codigo)
            : base($"No se encontró ningún curso con el código '{codigo}'.")
        {
            Codigo = codigo;
        }
    }

    /// <summary>
    /// Se lanza cuando se intenta crear un curso con un código duplicado.
    /// </summary>
    public class CodigoCursoDuplicadoException : Exception
    {
        public string Codigo { get; }

        public CodigoCursoDuplicadoException(string codigo)
            : base($"Ya existe un curso registrado con el código '{codigo}'.")
        {
            Codigo = codigo;
        }
    }

    // -------------------------------------------------------
    // Excepciones relacionadas con Matrícula
    // -------------------------------------------------------

    /// <summary>
    /// Excepción base para errores en el proceso de matrícula.
    /// </summary>
    public class MatriculaException : Exception
    {
        public MatriculaException(string mensaje) : base(mensaje) { }
        public MatriculaException(string mensaje, Exception inner) : base(mensaje, inner) { }
    }

    /// <summary>
    /// Se lanza cuando un estudiante no cumple los prerequisitos de un curso.
    /// </summary>
    public class PrerequisitosInsuficientesException : MatriculaException
    {
        public List<string> CursosPrerequisito { get; }

        public PrerequisitosInsuficientesException(List<string> cursosFaltantes)
            : base($"No puede matricular este curso porque le faltan los siguientes prerequisitos: " +
                   string.Join(", ", cursosFaltantes))
        {
            CursosPrerequisito = cursosFaltantes;
        }
    }

    /// <summary>
    /// Se lanza cuando existe un conflicto de horario al intentar matricular un curso.
    /// </summary>
    public class ConflictoHorarioException : MatriculaException
    {
        public string CursoConflicto { get; }

        public ConflictoHorarioException(string cursoConflicto)
            : base($"El horario de este curso se cruza con '{cursoConflicto}' que ya está en su matrícula.")
        {
            CursoConflicto = cursoConflicto;
        }
    }

    /// <summary>
    /// Se lanza cuando una sección ya no tiene cupos disponibles.
    /// </summary>
    public class SinCuposDisponiblesException : MatriculaException
    {
        public string NombreCurso { get; }

        public SinCuposDisponiblesException(string nombreCurso)
            : base($"El curso '{nombreCurso}' no tiene cupos disponibles. Puede unirse a la lista de espera.")
        {
            NombreCurso = nombreCurso;
        }
    }

    /// <summary>
    /// Se lanza cuando se intenta matricular un curso fuera del periodo de matrícula.
    /// </summary>
    public class FueraDelPeriodoMatriculaException : MatriculaException
    {
        public FueraDelPeriodoMatriculaException()
            : base("El periodo de matrícula regular ha finalizado. Las modificaciones fuera de plazo requieren aprobación administrativa.")
        { }
    }

    /// <summary>
    /// Se lanza cuando no se encuentra la matrícula especificada.
    /// </summary>
    public class MatriculaNoEncontradaException : Exception
    {
        public int MatriculaId { get; }

        public MatriculaNoEncontradaException(int matriculaId)
            : base($"No se encontró la matrícula con ID {matriculaId}.")
        {
            MatriculaId = matriculaId;
        }
    }

    // -------------------------------------------------------
    // Excepciones de usuarios y autenticación
    // -------------------------------------------------------

    /// <summary>
    /// Se lanza cuando no se encuentra el perfil de un estudiante.
    /// </summary>
    public class EstudianteNoEncontradoException : Exception
    {
        public EstudianteNoEncontradoException(string userId)
            : base($"No se encontró el perfil de estudiante para el usuario con ID '{userId}'.") { }

        public EstudianteNoEncontradoException(int estudianteId)
            : base($"No se encontró el estudiante con ID {estudianteId}.") { }
    }
}
