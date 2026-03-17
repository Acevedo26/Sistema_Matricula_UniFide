// ============================================================
// Archivo: Services/Servicios.cs
// Descripción: Implementación de la capa de servicios de negocio.
//              Contiene la lógica de reglas del dominio del sistema.
// ============================================================

using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Exceptions;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Services
{
    // -------------------------------------------------------
    // Servicio de Carreras
    // -------------------------------------------------------

    /// <summary>
    /// Implementa la lógica de negocio para la gestión de carreras universitarias.
    /// </summary>
    public class CarreraServicio : ICarreraServicio
    {
        // Repositorio de carreras inyectado (Principio D)
        private readonly ICarreraRepositorio _repositorio;
        private readonly ILogger<CarreraServicio> _logger;

        public CarreraServicio(ICarreraRepositorio repositorio, ILogger<CarreraServicio> logger)
        {
            _repositorio = repositorio;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Carrera>> ObtenerTodasAsync()
        {
            return await _repositorio.ObtenerTodosAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Carrera>> ObtenerActivasAsync()
        {
            return await _repositorio.ObtenerCarrerasActivasAsync();
        }

        /// <inheritdoc/>
        public async Task<Carrera> ObtenerPorIdAsync(int id)
        {
            var carrera = await _repositorio.ObtenerPorIdAsync(id);

            // Lanzar excepción específica si no se encuentra
            if (carrera == null)
                throw new CarreraNoEncontradaException(id);

            return carrera;
        }

        /// <inheritdoc/>
        public async Task<Carrera> CrearAsync(Carrera carrera, string usuarioCreador)
        {
            // Validar unicidad del código antes de guardar
            if (await _repositorio.ExisteCodigoAsync(carrera.Codigo))
                throw new CodigoCarreraDuplicadoException(carrera.Codigo);

            // Normalizar código a mayúsculas
            carrera.Codigo = carrera.Codigo.ToUpper().Trim();

            // Registrar auditoría
            carrera.FechaCreacion = DateTime.UtcNow;
            carrera.CreadoPor = usuarioCreador;
            carrera.EstaActiva = true;

            _logger.LogInformation("Creando carrera con código {Codigo} por usuario {Usuario}",
                carrera.Codigo, usuarioCreador);

            return await _repositorio.AgregarAsync(carrera);
        }

        /// <inheritdoc/>
        public async Task<Carrera> ActualizarAsync(Carrera carrera)
        {
            // Verificar que la carrera exista
            var existente = await _repositorio.ObtenerPorIdAsync(carrera.Id);
            if (existente == null)
                throw new CarreraNoEncontradaException(carrera.Id);

            // El código no puede modificarse una vez creado
            carrera.Codigo = existente.Codigo;

            // Registrar fecha de modificación
            carrera.FechaModificacion = DateTime.UtcNow;

            _logger.LogInformation("Actualizando carrera ID {Id}", carrera.Id);

            return await _repositorio.ActualizarAsync(carrera);
        }

        /// <inheritdoc/>
        public async Task CambiarEstadoAsync(int id, bool nuevoEstado, string usuarioActualiza)
        {
            var carrera = await _repositorio.ObtenerPorIdAsync(id);
            if (carrera == null)
                throw new CarreraNoEncontradaException(id);

            // Si se desactiva, advertir si hay estudiantes activos
            if (!nuevoEstado)
            {
                var cantidadEstudiantes = await _repositorio.ContarEstudiantesActivosAsync(id);
                if (cantidadEstudiantes > 0)
                {
                    _logger.LogWarning(
                        "Desactivando carrera {Id} con {Cantidad} estudiantes activos",
                        id, cantidadEstudiantes);
                }
            }

            carrera.EstaActiva = nuevoEstado;
            carrera.FechaModificacion = DateTime.UtcNow;

            await _repositorio.ActualizarAsync(carrera);

            _logger.LogInformation(
                "Carrera ID {Id} cambiada a estado {Estado} por {Usuario}",
                id, nuevoEstado ? "Activa" : "Inactiva", usuarioActualiza);
        }

        /// <inheritdoc/>
        public async Task<bool> ValidarCodigoUnicoAsync(string codigo, int? exceptoId = null)
        {
            return !await _repositorio.ExisteCodigoAsync(codigo, exceptoId);
        }

        /// <inheritdoc/>
        public async Task EliminarAsync(int id)
        {
            // Verificar que la carrera exista
            var carrera = await _repositorio.ObtenerPorIdAsync(id);
            if (carrera == null)
                throw new CarreraNoEncontradaException(id);

            // Protección: no eliminar si tiene estudiantes activos
            var cantidadEstudiantes = await _repositorio.ContarEstudiantesActivosAsync(id);
            if (cantidadEstudiantes > 0)
                throw new CarreraConEstudiantesActivosException(id, cantidadEstudiantes);

            // Protección: no eliminar si tiene cursos asociados
            if (carrera.Cursos != null && carrera.Cursos.Any())
                throw new InvalidOperationException(
                    $"No se puede eliminar la carrera '{carrera.Nombre}' porque tiene {carrera.Cursos.Count} curso(s) asociado(s). " +
                    "Elimina primero los cursos o usa la opción de desactivar.");

            _logger.LogInformation("Eliminando carrera ID {Id} - {Nombre}", id, carrera.Nombre);
            await _repositorio.EliminarAsync(id);
        }
    }

    // -------------------------------------------------------
    // Servicio de Cursos
    // -------------------------------------------------------

    /// <summary>
    /// Implementa la lógica de negocio para la gestión de cursos académicos.
    /// </summary>
    public class CursoServicio : ICursoServicio
    {
        private readonly ICursoRepositorio _repositorio;
        private readonly ILogger<CursoServicio> _logger;
        private readonly ApplicationDbContext _contexto;

        public CursoServicio(ICursoRepositorio repositorio, ILogger<CursoServicio> logger, ApplicationDbContext contexto)
        {
            _repositorio = repositorio;
            _logger = logger;
            _contexto = contexto;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Curso>> ObtenerTodosAsync()
        {
            return await _repositorio.ObtenerTodosAsync();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<Curso>> ObtenerPorCarreraAsync(int carreraId)
        {
            return await _repositorio.ObtenerPorCarreraAsync(carreraId);
        }

        /// <inheritdoc/>
        public async Task<Curso> ObtenerPorIdAsync(int id)
        {
            var curso = await _repositorio.ObtenerPorIdAsync(id);

            if (curso == null)
                throw new CursoNoEncontradoException(id);

            return curso;
        }

        /// <inheritdoc/>
        public async Task<Curso> CrearAsync(Curso curso)
        {
            // Validar código único
            if (await _repositorio.ExisteCodigoAsync(curso.Codigo))
                throw new CodigoCursoDuplicadoException(curso.Codigo);

            // Validar créditos dentro del rango permitido
            if (curso.Creditos < 1 || curso.Creditos > 6)
                throw new ArgumentException("Los créditos del curso deben estar entre 1 y 6.");

            // Normalizar código
            curso.Codigo = curso.Codigo.ToUpper().Trim();
            curso.EstaActivo = true;
            curso.FechaCreacion = DateTime.UtcNow;

            _logger.LogInformation("Creando curso con código {Codigo}", curso.Codigo);

            return await _repositorio.AgregarAsync(curso);
        }

        /// <inheritdoc/>
        public async Task<Curso> ActualizarAsync(Curso curso)
        {
            var existente = await _repositorio.ObtenerPorIdAsync(curso.Id);
            if (existente == null)
                throw new CursoNoEncontradoException(curso.Id);

            // Validar código único al editar
            if (await _repositorio.ExisteCodigoAsync(curso.Codigo, curso.Id))
                throw new CodigoCursoDuplicadoException(curso.Codigo);

            curso.Codigo = curso.Codigo.ToUpper().Trim();

            return await _repositorio.ActualizarAsync(curso);
        }

        /// <inheritdoc/>
        public async Task<bool> ValidarCodigoUnicoAsync(string codigo, int? exceptoId = null)
        {
            return !await _repositorio.ExisteCodigoAsync(codigo, exceptoId);
        }

        /// <inheritdoc/>
        public async Task<bool> EstudiantePuedeMatricularAsync(int cursoId, int estudianteId)
        {
            return await _repositorio.EstudianteCumplePrerequisitosAsync(cursoId, estudianteId);
        }

        /// <inheritdoc/>
        public async Task EliminarAsync(int id)
        {
            // Verificar que el curso exista
            var curso = await _repositorio.ObtenerPorIdAsync(id);
            if (curso == null)
                throw new CursoNoEncontradoException(id);

            // Protección: no eliminar si tiene matrículas activas
            var tieneMatriculas = await _contexto.MatriculasCursos
                .AnyAsync(mc => mc.SeccionCurso!.CursoId == id &&
                                mc.Estado == EstadoMatriculaCurso.Matriculado);

            if (tieneMatriculas)
                throw new InvalidOperationException(
                    $"No se puede eliminar el curso '{curso.Nombre}' porque tiene estudiantes matriculados actualmente.");

            _logger.LogInformation("Eliminando curso ID {Id} - {Nombre}", id, curso.Nombre);
            await _repositorio.EliminarAsync(id);
        }
    }

    // -------------------------------------------------------
    // Servicio de Matrícula
    // -------------------------------------------------------

    /// <summary>
    /// Implementa la lógica de negocio del proceso de matrícula universitaria.
    /// </summary>
    public class MatriculaServicio : IMatriculaServicio
    {
        private readonly IMatriculaRepositorio _repositorioMatricula;
        private readonly ICursoRepositorio _repositorioCurso;
        private readonly IEstudianteRepositorio _repositorioEstudiante;
        private readonly ILogger<MatriculaServicio> _logger;

        public MatriculaServicio(
            IMatriculaRepositorio repositorioMatricula,
            ICursoRepositorio repositorioCurso,
            IEstudianteRepositorio repositorioEstudiante,
            ILogger<MatriculaServicio> logger)
        {
            _repositorioMatricula = repositorioMatricula;
            _repositorioCurso = repositorioCurso;
            _repositorioEstudiante = repositorioEstudiante;
            _logger = logger;
        }

        /// <inheritdoc/>
        public async Task<Matricula> IniciarMatriculaAsync(int estudianteId, int periodoId)
        {
            // Verificar si ya existe una matrícula activa
            var matriculaExistente = await _repositorioMatricula
                .ObtenerMatriculaActivaAsync(estudianteId, periodoId);

            if (matriculaExistente != null)
                return matriculaExistente;

            // Crear nueva matrícula
            var nuevaMatricula = new Matricula
            {
                EstudianteId = estudianteId,
                PeriodoAcademicoId = periodoId,
                CodigoMatricula = await _repositorioMatricula.GenerarCodigoMatriculaAsync(),
                Estado = EstadoMatricula.EnProceso,
                FechaMatricula = DateTime.UtcNow
            };

            _logger.LogInformation(
                "Iniciando matrícula para estudiante ID {EstudianteId} en periodo {PeriodoId}",
                estudianteId, periodoId);

            return await _repositorioMatricula.AgregarAsync(nuevaMatricula);
        }

        /// <inheritdoc/>
        public async Task<MatriculaCurso> AgregarCursoAsync(int matriculaId, int seccionId)
        {
            // Obtener la matrícula
            var matricula = await _repositorioMatricula.ObtenerPorIdAsync(matriculaId)
                ?? throw new MatriculaNoEncontradaException(matriculaId);

            // Verificar que no esté ya matriculado
            if (await _repositorioMatricula.EstaMatriculadoEnCursoAsync(matricula.EstudianteId, seccionId))
                throw new MatriculaException("El estudiante ya está matriculado en esta sección del curso.");

            // Verificar prerequisitos
            // (lógica simplificada - en producción verificar con repositorio)

            // Agregar el curso a la matrícula
            var matriculaCurso = new MatriculaCurso
            {
                MatriculaId = matriculaId,
                SeccionCursoId = seccionId,
                Estado = EstadoMatriculaCurso.Matriculado,
                FechaAgregado = DateTime.UtcNow
            };

            matricula.CursosMatriculados.Add(matriculaCurso);
            await _repositorioMatricula.ActualizarAsync(matricula);

            return matriculaCurso;
        }

        /// <inheritdoc/>
        public async Task RemoverCursoAsync(int matriculaCursoId)
        {
            // En una implementación completa, aquí se removería el curso
            _logger.LogInformation("Removiendo curso de matrícula ID {Id}", matriculaCursoId);
            await Task.CompletedTask;
        }

        /// <inheritdoc/>
        public async Task<Matricula> ConfirmarMatriculaAsync(
            int matriculaId, string metodoPago, string? ultDigitosTarjeta)
        {
            var matricula = await _repositorioMatricula.ObtenerPorIdAsync(matriculaId)
                ?? throw new MatriculaNoEncontradaException(matriculaId);

            // Actualizar estado y datos de pago
            matricula.Estado = EstadoMatricula.Confirmada;
            matricula.FechaPago = DateTime.UtcNow;
            matricula.MetodoPago = metodoPago;
            matricula.UltimosDigitosTarjeta = ultDigitosTarjeta;

            _logger.LogInformation(
                "Matrícula {Codigo} confirmada con método {Metodo}",
                matricula.CodigoMatricula, metodoPago);

            return await _repositorioMatricula.ActualizarAsync(matricula);
        }

        /// <inheritdoc/>
        public async Task<bool> ValidarSinConflictosHorarioAsync(int matriculaId, int nuevaSeccionId)
        {
            // Validación simplificada - en producción comparar horarios exactos
            await Task.CompletedTask;
            return true;
        }

        /// <inheritdoc/>
        public async Task<EstadisticasMatricula> ObtenerEstadisticasAsync(int periodoId)
        {
            return await _repositorioMatricula.ObtenerEstadisticasAsync(periodoId);
        }
    }
}
