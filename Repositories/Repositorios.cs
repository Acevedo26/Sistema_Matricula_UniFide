// ============================================================
// Archivo: Repositories/Repositorios.cs
// Descripción: Implementaciones de los repositorios del sistema.
//              Siguen el patrón Repository para separar el acceso
//              a datos de la lógica de negocio.
// ============================================================

using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Exceptions;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Repositories
{
    // -------------------------------------------------------
    // Repositorio Base Genérico
    // -------------------------------------------------------

    /// <summary>
    /// Repositorio base que implementa las operaciones CRUD genéricas.
    /// Todas las entidades del sistema comparten esta implementación base.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad que maneja el repositorio.</typeparam>
    public abstract class RepositorioBase<T> : IRepositorio<T> where T : class
    {
        // Contexto de base de datos inyectado
        protected readonly ApplicationDbContext _contexto;

        /// <summary>Constructor con inyección del contexto de base de datos.</summary>
        protected RepositorioBase(ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }

        /// <inheritdoc/>
        public virtual async Task<IEnumerable<T>> ObtenerTodosAsync()
        {
            return await _contexto.Set<T>().ToListAsync();
        }

        /// <inheritdoc/>
        public virtual async Task<T?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Set<T>().FindAsync(id);
        }

        /// <inheritdoc/>
        public virtual async Task<T> AgregarAsync(T entidad)
        {
            await _contexto.Set<T>().AddAsync(entidad);
            await _contexto.SaveChangesAsync();
            return entidad;
        }

        /// <inheritdoc/>
        public virtual async Task<T> ActualizarAsync(T entidad)
        {
            _contexto.ChangeTracker.Clear();
            _contexto.Set<T>().Update(entidad);
            await _contexto.SaveChangesAsync();
            return entidad;
        }

        /// <inheritdoc/>
        public virtual async Task EliminarAsync(int id)
        {
            var entidad = await ObtenerPorIdAsync(id);
            if (entidad != null)
            {
                _contexto.Set<T>().Remove(entidad);
                await _contexto.SaveChangesAsync();
            }
        }

        /// <inheritdoc/>
        public virtual async Task<bool> ExisteAsync(int id)
        {
            return await _contexto.Set<T>().FindAsync(id) != null;
        }
    }

    // -------------------------------------------------------
    // Repositorio de Carreras
    // -------------------------------------------------------

  
    public class CarreraRepositorio : RepositorioBase<Carrera>, ICarreraRepositorio
    {
        public CarreraRepositorio(ApplicationDbContext contexto) : base(contexto) { }

        /// <inheritdoc/>
        public async Task<IEnumerable<Carrera>> ObtenerCarrerasActivasAsync()
        {
            return await _contexto.Carreras
                .Where(c => c.EstaActiva)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<Carrera?> ObtenerPorCodigoAsync(string codigo)
        {
            return await _contexto.Carreras
                .FirstOrDefaultAsync(c => c.Codigo == codigo.ToUpper());
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Carrera>> FiltrarPorAreaAsync(string area)
        {
            return await _contexto.Carreras
                .Where(c => c.AreaConocimiento == area && c.EstaActiva)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId = null)
        {
            var consulta = _contexto.Carreras
                .Where(c => c.Codigo == codigo.ToUpper());

            // Si se especifica exceptoId, excluir ese registro (para ediciones)
            if (exceptoId.HasValue)
                consulta = consulta.Where(c => c.Id != exceptoId.Value);

            return await consulta.AnyAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Carrera>> ObtenerConCursosAsync()
        {
            return await _contexto.Carreras
                .Include(c => c.Cursos.Where(cu => cu.EstaActivo))
                .Where(c => c.EstaActiva)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<int> ContarEstudiantesActivosAsync(int carreraId)
        {
            return await _contexto.Estudiantes
                .CountAsync(e => e.CarreraId == carreraId &&
                                 e.Estado == EstadoEstudiante.Activo);
        }

        /// <inheritdoc/>
        public override async Task<Carrera?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Carreras
                .Include(c => c.Cursos)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        /// <inheritdoc/>
        public new async Task EliminarAsync(int id)
        {
            var carrera = await _contexto.Carreras
                .Include(c => c.Cursos)
                .Include(c => c.Estudiantes)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (carrera != null)
            {
                _contexto.Carreras.Remove(carrera);
                await _contexto.SaveChangesAsync();
            }
        }
    }

    // -------------------------------------------------------
    // Repositorio de Cursos
    // -------------------------------------------------------

    /// <summary>
    /// Repositorio para operaciones de datos de cursos académicos.
    /// </summary>
    public class CursoRepositorio : RepositorioBase<Curso>, ICursoRepositorio
    {
        public CursoRepositorio(ApplicationDbContext contexto) : base(contexto) { }

        /// <inheritdoc/>
        public async Task<IEnumerable<Curso>> ObtenerPorCarreraAsync(int carreraId)
        {
            return await _contexto.Cursos
                .Include(c => c.Carrera)
                .Where(c => c.CarreraId == carreraId && c.EstaActivo)
                .OrderBy(c => c.SemestreRecomendado)
                .ThenBy(c => c.Nombre)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<Curso?> ObtenerPorCodigoAsync(string codigo)
        {
            return await _contexto.Cursos
                .Include(c => c.Carrera)
                .FirstOrDefaultAsync(c => c.Codigo == codigo.ToUpper());
        }

        /// <inheritdoc/>
        public async Task<bool> ExisteCodigoAsync(string codigo, int? exceptoId = null)
        {
            var consulta = _contexto.Cursos
                .Where(c => c.Codigo == codigo.ToUpper());

            if (exceptoId.HasValue)
                consulta = consulta.Where(c => c.Id != exceptoId.Value);

            return await consulta.AnyAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Curso>> ObtenerConSeccionesAsync(int periodoId)
        {
            return await _contexto.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Secciones.Where(s => s.PeriodoAcademicoId == periodoId && s.EstaActiva))
                    .ThenInclude(s => s.Docente)
                        .ThenInclude(d => d!.ApplicationUser)
                .Where(c => c.EstaActivo)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> EstudianteCumplePrerequisitosAsync(int cursoId, int estudianteId)
        {
            // Obtener los prerequisitos del curso
            var prerequisitos = await _contexto.Prerequisitos
                .Where(p => p.CursoId == cursoId)
                .ToListAsync();

            // Si no hay prerequisitos, el estudiante puede matricular
            if (!prerequisitos.Any())
                return true;

            // Verificar si el estudiante aprobó todos los prerequisitos
            foreach (var prereq in prerequisitos)
            {
                var aprobado = await _contexto.MatriculasCursos
                    .Include(mc => mc.SeccionCurso)
                    .Include(mc => mc.Matricula)
                    .AnyAsync(mc =>
                        mc.Matricula!.EstudianteId == estudianteId &&
                        mc.SeccionCurso!.CursoId == prereq.CursoPrerequisidoId &&
                        mc.Estado == EstadoMatriculaCurso.Aprobado &&
                        mc.NotaFinal >= prereq.NotaMinimaRequerida);

                if (!aprobado) return false;
            }

            return true;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Prerequisito>> ObtenerPrerequisitosAsync(int cursoId)
        {
            return await _contexto.Prerequisitos
                .Include(p => p.CursoPrerequisido)
                .Where(p => p.CursoId == cursoId)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public override async Task<Curso?> ObtenerPorIdAsync(int id)
        {
            return await _contexto.Cursos
                .Include(c => c.Carrera)
                .Include(c => c.Prerequisitos)
                    .ThenInclude(p => p.CursoPrerequisido)
                .Include(c => c.Secciones)
                    .ThenInclude(s => s.Docente)
                        .ThenInclude(d => d!.ApplicationUser)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // BUG CORREGIDO: ObtenerTodosAsync del base no hace Include de Carrera,
        // por eso la columna Carrera en Curso/Index mostraba "—" (null).
        // Se sobreescribe para incluir siempre la carrera relacionada.
        public override async Task<IEnumerable<Curso>> ObtenerTodosAsync()
        {
            return await _contexto.Cursos
                .Include(c => c.Carrera)
                .OrderBy(c => c.Carrera!.Nombre)
                .ThenBy(c => c.SemestreRecomendado)
                .ThenBy(c => c.Nombre)
                .ToListAsync();
        }
    }

    // -------------------------------------------------------
    // Repositorio de Estudiantes
    // -------------------------------------------------------

    /// <summary>
    /// Repositorio para operaciones de datos de estudiantes.
    /// </summary>
    public class EstudianteRepositorio : RepositorioBase<Estudiante>, IEstudianteRepositorio
    {
        public EstudianteRepositorio(ApplicationDbContext contexto) : base(contexto) { }

        /// <inheritdoc/>
        public async Task<Estudiante?> ObtenerPorCarneAsync(string carne)
        {
            return await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.Carne == carne);
        }

        /// <inheritdoc/>
        public async Task<Estudiante?> ObtenerPorUsuarioIdAsync(string userId)
        {
            return await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.ApplicationUserId == userId);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Matricula>> ObtenerHistorialMatriculasAsync(int estudianteId)
        {
            return await _contexto.Matriculas
                .Include(m => m.PeriodoAcademico)
                .Include(m => m.CursosMatriculados)
                    .ThenInclude(mc => mc.SeccionCurso)
                        .ThenInclude(s => s!.Curso)
                .Where(m => m.EstudianteId == estudianteId)
                .OrderByDescending(m => m.FechaMatricula)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<MatriculaCurso>> ObtenerCursosAprobadosAsync(int estudianteId)
        {
            return await _contexto.MatriculasCursos
                .Include(mc => mc.SeccionCurso)
                    .ThenInclude(s => s!.Curso)
                .Include(mc => mc.Matricula)
                .Where(mc =>
                    mc.Matricula!.EstudianteId == estudianteId &&
                    mc.Estado == EstadoMatriculaCurso.Aprobado)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Estudiante>> ObtenerPorCarreraAsync(int carreraId)
        {
            return await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Where(e => e.CarreraId == carreraId && e.Estado == EstadoEstudiante.Activo)
                .OrderBy(e => e.ApplicationUser!.NombreCompleto)
                .ToListAsync();
        }
    }

    // -------------------------------------------------------
    // Repositorio de Docentes
    // -------------------------------------------------------

    /// <summary>
    /// Repositorio para operaciones de datos de docentes.
    /// </summary>
    public class DocenteRepositorio : RepositorioBase<Docente>, IDocenteRepositorio
    {
        public DocenteRepositorio(ApplicationDbContext contexto) : base(contexto) { }

        /// <inheritdoc/>
        public async Task<Docente?> ObtenerPorUsuarioIdAsync(string userId)
        {
            return await _contexto.Docentes
                .Include(d => d.ApplicationUser)
                .FirstOrDefaultAsync(d => d.ApplicationUserId == userId);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<SeccionCurso>> ObtenerSeccionesAsignadasAsync(int docenteId, int periodoId)
        {
            return await _contexto.SeccionesCursos
                .Include(s => s.Curso)
                .Include(s => s.Matriculas)
                .Where(s => s.DocenteId == docenteId &&
                            s.PeriodoAcademicoId == periodoId &&
                            s.EstaActiva)
                .ToListAsync();
        }

        /// <inheritdoc/>
        public async Task<bool> TieneConflictoHorarioAsync(int docenteId, TimeSpan inicio, TimeSpan fin, string dias)
        {
            // Verificar si el docente tiene otra clase que se solape en el mismo horario
            return await _contexto.SeccionesCursos
                .AnyAsync(s =>
                    s.DocenteId == docenteId &&
                    s.EstaActiva &&
                    s.Dias == dias &&
                    s.HoraInicio < fin &&
                    s.HoraFin > inicio);
        }
    }

    // -------------------------------------------------------
    // Repositorio de Matrículas
    // -------------------------------------------------------

    /// <summary>
    /// Repositorio para operaciones de datos del proceso de matrícula.
    /// </summary>
    public class MatriculaRepositorio : RepositorioBase<Matricula>, IMatriculaRepositorio
    {
        public MatriculaRepositorio(ApplicationDbContext contexto) : base(contexto) { }

        /// <inheritdoc/>
        public async Task<Matricula?> ObtenerMatriculaActivaAsync(int estudianteId, int periodoId)
        {
            return await _contexto.Matriculas
                .Include(m => m.CursosMatriculados)
                    .ThenInclude(mc => mc.SeccionCurso)
                        .ThenInclude(s => s!.Curso)
                .Include(m => m.PeriodoAcademico)
                .FirstOrDefaultAsync(m =>
                    m.EstudianteId == estudianteId &&
                    m.PeriodoAcademicoId == periodoId &&
                    m.Estado != EstadoMatricula.Cancelada);
        }

        /// <inheritdoc/>
        public async Task<string> GenerarCodigoMatriculaAsync()
        {
            // Formato: MAT-YYYY-XXXXXXXX
            var anio = DateTime.UtcNow.Year;
            var consecutivo = await _contexto.Matriculas.CountAsync() + 1;
            return $"PAG-{anio}-{consecutivo:D7}";
        }

        /// <inheritdoc/>
        public async Task<bool> EstaMatriculadoEnCursoAsync(int estudianteId, int seccionId)
        {
            return await _contexto.MatriculasCursos
                .Include(mc => mc.Matricula)
                .AnyAsync(mc =>
                    mc.Matricula!.EstudianteId == estudianteId &&
                    mc.SeccionCursoId == seccionId &&
                    mc.Estado == EstadoMatriculaCurso.Matriculado);
        }

        /// <inheritdoc/>
        public async Task<EstadisticasMatricula> ObtenerEstadisticasAsync(int periodoId)
        {
            var totalEstudiantes = await _contexto.Estudiantes
                .CountAsync(e => e.Estado == EstadoEstudiante.Activo);

            var totalCursos = await _contexto.SeccionesCursos
                .CountAsync(s => s.PeriodoAcademicoId == periodoId && s.EstaActiva);

            var ingresos = await _contexto.Matriculas
                .Where(m => m.PeriodoAcademicoId == periodoId &&
                            m.Estado == EstadoMatricula.Confirmada)
                .SumAsync(m => m.TotalAPagar);

            var pendientes = await _contexto.Matriculas
                .CountAsync(m => m.PeriodoAcademicoId == periodoId &&
                                 m.Estado == EstadoMatricula.PendientePago);

            return new EstadisticasMatricula
            {
                TotalEstudiantesActivos = totalEstudiantes,
                TotalCursosAbiertos = totalCursos,
                IngresosTotal = ingresos,
                SolicitudesPendientes = pendientes
            };
        }

        /// <inheritdoc/>
        public async Task<PeriodoAcademico?> ObtenerPeriodoActivoAsync()
        {
            return await _contexto.PeriodosAcademicos
                .FirstOrDefaultAsync(p => p.EsActivo);
        }
    }
}
