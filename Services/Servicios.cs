// ============================================================
// Archivo: Services/Servicios.cs
// Descripción: Implementación de la capa de servicios de negocio.
//              Contiene la lógica de reglas del dominio del sistema.
// ============================================================

using System;
using System.Linq;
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
        private readonly ICarreraRepositorio _repositorio;
        private readonly ILogger<CarreraServicio> _logger;

        public CarreraServicio(ICarreraRepositorio repositorio, ILogger<CarreraServicio> logger)
        {
            _repositorio = repositorio;
            _logger = logger;
        }

        public async Task<IEnumerable<Carrera>> ObtenerTodasAsync() => await _repositorio.ObtenerTodosAsync();

        public async Task<IEnumerable<Carrera>> ObtenerActivasAsync() => await _repositorio.ObtenerCarrerasActivasAsync();

        public async Task<Carrera> ObtenerPorIdAsync(int id)
        {
            var carrera = await _repositorio.ObtenerPorIdAsync(id);
            if (carrera == null) throw new CarreraNoEncontradaException(id);
            return carrera;
        }

        public async Task<Carrera> CrearAsync(Carrera carrera, string usuarioCreador)
        {
            if (await _repositorio.ExisteCodigoAsync(carrera.Codigo))
                throw new CodigoCarreraDuplicadoException(carrera.Codigo);

            carrera.Codigo = carrera.Codigo.ToUpper().Trim();
            carrera.FechaCreacion = DateTime.UtcNow;
            carrera.CreadoPor = usuarioCreador;
            carrera.EstaActiva = true;

            _logger.LogInformation("Creando carrera {Codigo}", carrera.Codigo);
            return await _repositorio.AgregarAsync(carrera);
        }

        public async Task<Carrera> ActualizarAsync(Carrera carrera)
        {
            var existente = await _repositorio.ObtenerPorIdAsync(carrera.Id);
            if (existente == null) throw new CarreraNoEncontradaException(carrera.Id);

            carrera.Codigo = existente.Codigo;
            carrera.FechaModificacion = DateTime.UtcNow;

            return await _repositorio.ActualizarAsync(carrera);
        }

        public async Task CambiarEstadoAsync(int id, bool nuevoEstado, string usuarioActualiza)
        {
            var carrera = await _repositorio.ObtenerPorIdAsync(id);
            if (carrera == null) throw new CarreraNoEncontradaException(id);

            if (!nuevoEstado)
            {
                var cantidad = await _repositorio.ContarEstudiantesActivosAsync(id);
                if (cantidad > 0)
                    _logger.LogWarning("Desactivando carrera {Id} con {Cant} estudiantes activos", id, cantidad);
            }

            carrera.EstaActiva = nuevoEstado;
            carrera.FechaModificacion = DateTime.UtcNow;
            await _repositorio.ActualizarAsync(carrera);
        }

        public async Task<bool> ValidarCodigoUnicoAsync(string codigo, int? exceptoId = null)
            => !await _repositorio.ExisteCodigoAsync(codigo, exceptoId);

        public async Task EliminarAsync(int id)
        {
            var carrera = await _repositorio.ObtenerPorIdAsync(id);
            if (carrera == null) throw new CarreraNoEncontradaException(id);

            var cantidadEstudiantes = await _repositorio.ContarEstudiantesActivosAsync(id);
            if (cantidadEstudiantes > 0)
                throw new CarreraConEstudiantesActivosException(id, cantidadEstudiantes);

            if (carrera.Cursos != null && carrera.Cursos.Any())
                throw new InvalidOperationException($"La carrera tiene {carrera.Cursos.Count} curso(s).");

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

        public async Task<IEnumerable<Curso>> ObtenerTodosAsync() => await _repositorio.ObtenerTodosAsync();

        public async Task<IEnumerable<Curso>> ObtenerPorCarreraAsync(int carreraId)
            => await _repositorio.ObtenerPorCarreraAsync(carreraId);

        public async Task<Curso> ObtenerPorIdAsync(int id)
        {
            var curso = await _repositorio.ObtenerPorIdAsync(id);
            if (curso == null) throw new CursoNoEncontradoException(id);
            return curso;
        }

        public async Task<Curso> CrearAsync(Curso curso)
        {
            if (await _repositorio.ExisteCodigoAsync(curso.Codigo))
                throw new CodigoCursoDuplicadoException(curso.Codigo);

            if (curso.Creditos < 1 || curso.Creditos > 6)
                throw new ArgumentException("Los créditos deben estar entre 1 y 6.");

            curso.Codigo = curso.Codigo.ToUpper().Trim();
            curso.EstaActivo = true;
            curso.FechaCreacion = DateTime.UtcNow;

            return await _repositorio.AgregarAsync(curso);
        }

        public async Task<Curso> ActualizarAsync(Curso curso)
        {
            var existente = await _repositorio.ObtenerPorIdAsync(curso.Id);
            if (existente == null) throw new CursoNoEncontradoException(curso.Id);

            // Proteger el código: no se permite cambiar (igual que en carreras)
            curso.Codigo = existente.Codigo;

            return await _repositorio.ActualizarAsync(curso);
        }

        public async Task<bool> ValidarCodigoUnicoAsync(string codigo, int? exceptoId = null)
            => !await _repositorio.ExisteCodigoAsync(codigo, exceptoId);

        public async Task<bool> EstudiantePuedeMatricularAsync(int cursoId, int estudianteId)
            => await _repositorio.EstudianteCumplePrerequisitosAsync(cursoId, estudianteId);

        public async Task EliminarAsync(int id)
        {
            var curso = await _repositorio.ObtenerPorIdAsync(id);
            if (curso == null) throw new CursoNoEncontradoException(id);

            var tieneMatriculas = await _contexto.MatriculasCursos
                .AnyAsync(mc => mc.SeccionCurso!.CursoId == id && mc.Estado == EstadoMatriculaCurso.Matriculado);

            if (tieneMatriculas)
                throw new InvalidOperationException("El curso tiene estudiantes matriculados.");

            await _repositorio.EliminarAsync(id);
        }
    }

    // -------------------------------------------------------
    // Servicio de Matrícula (HU-017 a HU-022)
    // -------------------------------------------------------

    /// <summary>
    /// Implementa la lógica de negocio del proceso de matrícula universitaria.
    /// Incluye HU-021 (Cancelar) y HU-022 (Lista de Espera).
    /// </summary>
    public class MatriculaServicio : IMatriculaServicio
    {
        private readonly IMatriculaRepositorio _repositorioMatricula;
        private readonly ICursoRepositorio _repositorioCurso;
        private readonly IEstudianteRepositorio _repositorioEstudiante;
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<MatriculaServicio> _logger;

        public MatriculaServicio(
            IMatriculaRepositorio repositorioMatricula,
            ICursoRepositorio repositorioCurso,
            IEstudianteRepositorio repositorioEstudiante,
            ApplicationDbContext contexto,
            ILogger<MatriculaServicio> logger)
        {
            _repositorioMatricula = repositorioMatricula;
            _repositorioCurso = repositorioCurso;
            _repositorioEstudiante = repositorioEstudiante;
            _contexto = contexto;
            _logger = logger;
        }

        public async Task<Matricula> IniciarMatriculaAsync(int estudianteId, int periodoId)
        {
            var existente = await _repositorioMatricula.ObtenerMatriculaActivaAsync(estudianteId, periodoId);
            if (existente != null) return existente;

            var nueva = new Matricula
            {
                EstudianteId = estudianteId,
                PeriodoAcademicoId = periodoId,
                CodigoMatricula = await _repositorioMatricula.GenerarCodigoMatriculaAsync(),
                Estado = EstadoMatricula.EnProceso,
                FechaMatricula = DateTime.UtcNow
            };

            return await _repositorioMatricula.AgregarAsync(nueva);
        }

        public async Task<MatriculaCurso> AgregarCursoAsync(int matriculaId, int seccionId)
        {
            var matricula = await _repositorioMatricula.ObtenerPorIdAsync(matriculaId)
                ?? throw new MatriculaNoEncontradaException(matriculaId);

            if (await _repositorioMatricula.EstaMatriculadoEnCursoAsync(matricula.EstudianteId, seccionId))
                throw new MatriculaException("Ya está matriculado en esta sección.");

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

        public async Task RemoverCursoAsync(int matriculaCursoId)
        {
            var matriculaCurso = await _contexto.MatriculasCursos
                .Include(mc => mc.SeccionCurso)
                .FirstOrDefaultAsync(mc => mc.Id == matriculaCursoId);

            if (matriculaCurso == null)
                throw new MatriculaException("Curso matriculado no encontrado.");

            if (matriculaCurso.Estado == EstadoMatriculaCurso.Cancelado)
                throw new MatriculaException("El curso ya fue cancelado.");

            var seccion = matriculaCurso.SeccionCurso;
            if (seccion != null)
                seccion.CuposDisponibles++;

            _contexto.MatriculasCursos.Remove(matriculaCurso);
            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Curso {Id} removido de la matrícula.", matriculaCursoId);
        }

        public async Task<Matricula> ConfirmarMatriculaAsync(int matriculaId, string metodoPago, string? ultDigitos)
        {
            var matricula = await _repositorioMatricula.ObtenerPorIdAsync(matriculaId)
                ?? throw new MatriculaNoEncontradaException(matriculaId);

            matricula.Estado = EstadoMatricula.Confirmada;
            matricula.FechaPago = DateTime.UtcNow;
            matricula.MetodoPago = metodoPago;
            matricula.UltimosDigitosTarjeta = ultDigitos;

            return await _repositorioMatricula.ActualizarAsync(matricula);
        }

        public async Task<bool> ValidarSinConflictosHorarioAsync(int matriculaId, int nuevaSeccionId)
        {
            return true;
        }

        public async Task<EstadisticasMatricula> ObtenerEstadisticasAsync(int periodoId)
            => await _repositorioMatricula.ObtenerEstadisticasAsync(periodoId);

        public async Task<MatriculaCurso> CancelarCursoAsync(int matriculaCursoId, string? razon)
        {
            var matriculaCurso = await _contexto.MatriculasCursos
                .Include(mc => mc.SeccionCurso)
                .Include(mc => mc.Matricula)
                .FirstOrDefaultAsync(mc => mc.Id == matriculaCursoId);

            if (matriculaCurso == null)
                throw new MatriculaException("Curso matriculado no encontrado.");

            if (matriculaCurso.Estado == EstadoMatriculaCurso.Cancelado)
                throw new MatriculaException("Ya cancelado.");

            if (matriculaCurso.Estado == EstadoMatriculaCurso.Aprobado)
                throw new MatriculaException("No puede cancelar un curso aprobado.");

            var seccion = matriculaCurso.SeccionCurso;
            if (seccion == null)
                throw new MatriculaException("Sección no encontrada.");

            var periodo = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);
            if (periodo == null)
                throw new MatriculaException("No hay periodo activo.");

            if (DateTime.UtcNow > periodo.FechaFinAjustes)
                throw new MatriculaException("Período de ajustes finalizado. Requiere aprobación.");

            var dependecias = await _contexto.Prerequisitos
                .Where(p => p.CursoPrerequisidoId == seccion.CursoId)
                .ToListAsync();

            if (dependecias.Any())
            {
                foreach (var dep in dependecias)
                {
                    var tiene = await _contexto.MatriculasCursos
                        .Include(mc => mc.Matricula).Include(mc => mc.SeccionCurso)
                        .AnyAsync(mc =>
                            mc.Matricula!.EstudianteId == matriculaCurso.Matricula!.EstudianteId &&
                            mc.SeccionCurso!.CursoId == dep.CursoId &&
                            mc.Estado == EstadoMatriculaCurso.Matriculado);

                    if (tiene)
                        throw new MatriculaException($"Otros cursos tienen '{seccion.Curso?.Nombre}' como prerequisito.");
                }
            }

            matriculaCurso.Estado = EstadoMatriculaCurso.Cancelado;
            seccion.CuposDisponibles++;
            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Curso {SeccionId} cancelado. Razón: {Razon}", seccion.Id, razon ?? "N/A");

            return matriculaCurso;
        }

        public async Task<string> UnirseAListaEsperaAsync(int seccionId, int estudianteId)
        {
            var seccion = await _contexto.SeccionesCursos.FindAsync(seccionId);
            if (seccion == null) throw new MatriculaException("Sección no encontrada.");

            if (seccion.CuposDisponibles > 0)
                throw new MatriculaException("La sección tiene cupos disponibles.");

            var yaEnLista = await _contexto.ListasEspera
                .AnyAsync(le => le.SeccionCursoId == seccionId && le.EstudianteId == estudianteId && !le.EstaConfirmada);

            if (yaEnLista) throw new MatriculaException("Ya está en la lista de espera.");

            var posicion = await _contexto.ListasEspera.CountAsync(le => le.SeccionCursoId == seccionId) + 1;

            var lista = new ListaEspera
            {
                SeccionCursoId = seccionId,
                EstudianteId = estudianteId,
                Posicion = posicion,
                FechaSolicitud = DateTime.UtcNow
            };

            _contexto.ListasEspera.Add(lista);
            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Estudiante {Id} se unió a lista de espera. Posición: {Pos}", estudianteId, posicion);

            return $"Posición #{posicion}";
        }

        public async Task<bool> ConfirmarDesdeListaEsperaAsync(int listaEsperaId)
        {
            var lista = await _contexto.ListasEspera.Include(le => le.SeccionCurso).FirstOrDefaultAsync(le => le.Id == listaEsperaId);

            if (lista == null || lista.EstaConfirmada) return false;
            if (lista.SeccionCurso == null || lista.SeccionCurso.CuposDisponibles <= 0) return false;

            lista.SeccionCurso.CuposDisponibles--;
            lista.EstaConfirmada = true;
            lista.FechaConfirmacion = DateTime.UtcNow;
            await _contexto.SaveChangesAsync();

            return true;
        }

        public async Task<bool> AbandonarListaEsperaAsync(int listaEsperaId)
        {
            var lista = await _contexto.ListasEspera.FindAsync(listaEsperaId);
            if (lista == null || lista.EstaConfirmada) return false;

            _contexto.ListasEspera.Remove(lista);
            await _contexto.SaveChangesAsync();

            return true;
        }
    }

    // -------------------------------------------------------
    // Servicio de Validación (HU-019, HU-020)
    // -------------------------------------------------------

    /// <summary>
    /// Servicio para validar prerequisitos y choques de horario.
    /// </summary>
    public class ValidacionMatriculaServicio : IValidacionMatriculaRepositorio
    {
        private readonly ICursoRepositorio _repositorioCurso;
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<ValidacionMatriculaServicio> _logger;

        public ValidacionMatriculaServicio(ICursoRepositorio repositorioCurso, ApplicationDbContext contexto, ILogger<ValidacionMatriculaServicio> logger)
        {
            _repositorioCurso = repositorioCurso;
            _contexto = contexto;
            _logger = logger;
        }

        public async Task<ValidacionPrerequisitoResult> ValidarPrerequisitosAsync(int cursoId, int estudianteId)
        {
            var resultado = new ValidacionPrerequisitoResult { EsValido = true, CursoId = cursoId, EstudianteId = estudianteId };

            var prerequisitos = await _repositorioCurso.ObtenerPrerequisitosAsync(cursoId);

            if (!prerequisitos.Any()) return resultado;

            foreach (var prereq in prerequisitos)
            {
                var cursoPrereq = await _contexto.Cursos.FindAsync(prereq.CursoPrerequisidoId);
                var cumplimiento = new PrerequisitoCumplimiento
                {
                    CursoId = prereq.CursoPrerequisidoId,
                    CursoNombre = cursoPrereq?.Nombre ?? "Desconocido",
                    NotaMinimaRequerida = prereq.NotaMinimaRequerida,
                    EstaAprobado = false
                };

                var matricula = await _contexto.MatriculasCursos
                    .Include(mc => mc.SeccionCurso).Include(mc => mc.Matricula)
                    .FirstOrDefaultAsync(mc =>
                        mc.Matricula!.EstudianteId == estudianteId &&
                        mc.SeccionCurso!.CursoId == prereq.CursoPrerequisidoId &&
                        (mc.Estado == EstadoMatriculaCurso.Aprobado || mc.Estado == EstadoMatriculaCurso.Matriculado));

                if (matricula != null)
                {
                    cumplimiento.EstaAprobado = matricula.Estado == EstadoMatriculaCurso.Aprobado && matricula.NotaFinal >= prereq.NotaMinimaRequerida;
                    cumplimiento.NotaObtenida = matricula.NotaFinal;
                }

                resultado.Prerequisitos.Add(cumplimiento);

                if (!cumplimiento.EstaAprobado)
                {
                    resultado.EsValido = false;
                    resultado.MensajesError.Add($"Debe aprobar '{cumplimiento.CursoNombre}' con nota mínima {prereq.NotaMinimaRequerida}.");
                }
            }

            return resultado;
        }

        public async Task<ValidacionHorarioResult> ValidarChoqueHorarioAsync(int nuevaSeccionId, int estudianteId, int? periodoId)
        {
            var resultado = new ValidacionHorarioResult { EsValido = true };

            var nuevaSeccion = await _contexto.SeccionesCursos.Include(s => s.Curso).FirstOrDefaultAsync(s => s.Id == nuevaSeccionId);
            if (nuevaSeccion == null) { resultado.EsValido = false; resultado.MensajeError = "Sección no encontrada."; return resultado; }

            var matricula = await _contexto.Matriculas
                .Include(m => m.CursosMatriculados).ThenInclude(mc => mc.SeccionCurso)
                .FirstOrDefaultAsync(m => m.EstudianteId == estudianteId && m.Estado == EstadoMatricula.EnProceso && m.PeriodoAcademicoId == periodoId);

            if (matricula == null) return resultado;

            var diasNuevo = nuevaSeccion.Dias.Split('/').Select(d => d.Trim()).ToList();

            foreach (var mc in matricula.CursosMatriculados)
            {
                var existente = mc.SeccionCurso;
                if (existente == null || existente.Id == nuevaSeccionId) continue;

                var diasExistente = existente.Dias.Split('/').Select(d => d.Trim()).ToList();
                if (!diasNuevo.Intersect(diasExistente).Any()) continue;

                var hayTraslape = nuevaSeccion.HoraInicio < existente.HoraFin && existente.HoraInicio < nuevaSeccion.HoraFin;
                if (!hayTraslape) continue;

                resultado.EsValido = false;
                resultado.SeccionConflictoId = existente.Id;
                resultado.SeccionConflictoNombre = $"{existente.Curso?.Codigo}-{existente.NumeroSeccion}";
                resultado.MensajeError = $"Conflicto con {resultado.SeccionConflictoNombre}: {existente.Dias} {existente.HoraInicio:hh\\:mm}-{existente.HoraFin:hh\\:mm}";
                break;
            }

            return resultado;
        }
    }
}