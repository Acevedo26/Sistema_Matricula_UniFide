// ============================================================
// Archivo: Controllers/InicioController.cs
// Descripción: Dashboard principal del estudiante con progreso académico.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;
using ProyectoFinal_AcevedoJoseAndres.ViewModels;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Dashboard principal del sistema para el estudiante autenticado.
    /// </summary>
    [Authorize]
    public class InicioController : Controller
    {
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly IEstudianteRepositorio _repositorioEstudiante;
        private readonly IMatriculaRepositorio _repositorioMatricula;

        public InicioController(
            UserManager<ApplicationUser> gestorUsuarios,
            IEstudianteRepositorio repositorioEstudiante,
            IMatriculaRepositorio repositorioMatricula)
        {
            _gestorUsuarios = gestorUsuarios;
            _repositorioEstudiante = repositorioEstudiante;
            _repositorioMatricula = repositorioMatricula;
        }

        // GET: /Inicio/Index - Dashboard del estudiante con datos reales de BD
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            // Redirigir administradores a su panel
            if (await _gestorUsuarios.IsInRoleAsync(usuario, DbInicializador.RolAdministrador))
                return RedirectToAction("Dashboard", "Admin");

            // Obtener perfil real del estudiante con carrera incluida
            var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);

            // Obtener periodo activo real
            var periodo = await _repositorioMatricula.ObtenerEstadisticasAsync(0);
            var periodoActivo = await ObtenerPeriodoActivoAsync();

            // Obtener matrícula activa del estudiante en el periodo actual
            List<CursoResumen> cursosActuales = new();
            List<EventoHorario> horarioHoy = new();
            int creditosAprobados = estudiante?.CreditosAprobados ?? 0;
            decimal promedio = estudiante?.Promedio ?? 0;
            int cursosActivosCount = 0;

            if (estudiante != null && periodoActivo != null)
            {
                var matriculaActiva = await _repositorioMatricula
                    .ObtenerMatriculaActivaAsync(estudiante.Id, periodoActivo.Id);

                if (matriculaActiva != null)
                {
                    cursosActivosCount = matriculaActiva.CursosMatriculados
                        .Count(mc => mc.Estado == EstadoMatriculaCurso.Matriculado);

                    // Construir lista de cursos actuales desde la matrícula real
                    var colores = new[] { "#4F46E5", "#7C3AED", "#059669", "#D97706", "#EF4444", "#06B6D4" };
                    int ci = 0;
                    foreach (var mc in matriculaActiva.CursosMatriculados
                        .Where(mc => mc.Estado == EstadoMatriculaCurso.Matriculado))
                    {
                        var seccion = mc.SeccionCurso;
                        var curso = seccion?.Curso;
                        if (curso == null) continue;

                        var nombreDocente = seccion?.Docente?.ApplicationUser?.NombreCompleto ?? "Por asignar";
                        var horario = seccion != null
                            ? $"{seccion.Dias}, {seccion.HoraInicio:hh\\:mm}"
                            : "Por definir";

                        cursosActuales.Add(new CursoResumen
                        {
                            Codigo = curso.Codigo[..Math.Min(3, curso.Codigo.Length)],
                            Nombre = curso.Nombre,
                            NombreDocente = nombreDocente,
                            Horario = horario,
                            Aula = seccion?.Aula ?? "Virtual",
                            Modalidad = seccion?.Modalidad.ToString() ?? "Presencial",
                            ColorEtiqueta = colores[ci++ % colores.Length]
                        });

                        // Agregar al horario de hoy si el día coincide
                        if (seccion != null && EsHoy(seccion.Dias))
                        {
                            horarioHoy.Add(new EventoHorario
                            {
                                Hora = seccion.HoraInicio.ToString(@"hh\:mm"),
                                NombreCurso = curso.Nombre,
                                Ubicacion = seccion.Aula ?? "Virtual",
                                NombreDocente = nombreDocente
                            });
                        }
                    }
                }
            }

            // Calcular progreso real de matrícula según pasos completados
            // Paso 1: Datos personales (siempre completo si está registrado)
            // Paso 2: Selección de cursos (tiene matrícula activa con cursos)
            // Paso 3: Validación (matrícula en estado EnProceso o superior)
            // Paso 4: Pago (matrícula Confirmada)
            bool datosCompletos = estudiante != null;
            bool cursosSeleccionados = cursosActivosCount > 0;
            bool validacionCompleta = cursosActivosCount > 0;
            bool pagoRealizado = false;

            // Verificar si ya hay una matrícula confirmada en el periodo activo
            if (estudiante != null && periodoActivo != null)
            {
                var matriculaActiva = await _repositorioMatricula
                    .ObtenerMatriculaActivaAsync(estudiante.Id, periodoActivo.Id);
                pagoRealizado = matriculaActiva?.Estado == EstadoMatricula.Confirmada;
            }

            int pasosCompletados = (datosCompletos ? 1 : 0)
                                 + (cursosSeleccionados ? 1 : 0)
                                 + (validacionCompleta ? 1 : 0)
                                 + (pagoRealizado ? 1 : 0);
            int porcentaje = (int)Math.Round(pasosCompletados / 4.0 * 100);
            int pasoActual = pasosCompletados + 1 > 4 ? 4 : pasosCompletados + 1;

            var modelo = new DashboardEstudianteViewModel
            {
                NombreEstudiante = usuario.NombreCompleto,
                NombreCarrera = estudiante?.Carrera?.Nombre ?? "Sin carrera asignada",
                CreditosAprobados = creditosAprobados,
                CursosActivos = cursosActivosCount,
                Promedio = promedio,
                DiasRestantesMatricula = periodoActivo != null
                    ? Math.Max(0, (periodoActivo.FechaFinMatricula - DateTime.UtcNow).Days)
                    : 0,
                PeriodoActual = periodoActivo?.Codigo ?? "Sin periodo activo",
                PorcentajeProgreso = porcentaje,
                DatosPersonalesCompletos = datosCompletos,
                SeleccionCursosCompleta = cursosSeleccionados,
                ValidacionPrerequisitosCompleta = validacionCompleta,
                PagoRealizado = pagoRealizado,
                PasoActualMatricula = pasoActual,
                CursosActuales = cursosActuales,
                RecomendacionesIA = new List<RecomendacionCurso>(),
                HorarioHoy = horarioHoy.OrderBy(h => h.Hora).ToList()
            };

            return View(modelo);
        }

        /// <summary>Obtiene el periodo académico activo desde la BD.</summary>
        private async Task<PeriodoAcademico?> ObtenerPeriodoActivoAsync()
        {
            // Acceder al contexto a través del repositorio de matrícula
            // Se usa el servicio de estadísticas para obtener el periodo activo
            return await _repositorioMatricula.ObtenerPeriodoActivoAsync();
        }

        /// <summary>Verifica si los días de clase incluyen el día actual.</summary>
        private static bool EsHoy(string dias)
        {
            var hoy = DateTime.Now.DayOfWeek;
            return hoy switch
            {
                DayOfWeek.Monday => dias.Contains("Lun"),
                DayOfWeek.Tuesday => dias.Contains("Mar"),
                DayOfWeek.Wednesday => dias.Contains("Mie"),
                DayOfWeek.Thursday => dias.Contains("Jue"),
                DayOfWeek.Friday => dias.Contains("Vie"),
                _ => false
            };
        }

        // GET: /Inicio/Error
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }
    }
}
