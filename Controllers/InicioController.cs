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

        // GET: /Inicio/Index - Dashboard del estudiante
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            // Redirigir administradores a su panel
            if (await _gestorUsuarios.IsInRoleAsync(usuario, DbInicializador.RolAdministrador))
                return RedirectToAction("Dashboard", "Admin");

            // Obtener perfil del estudiante
            var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);

            // Construir el ViewModel del dashboard con datos reales o demo
            var modelo = new DashboardEstudianteViewModel
            {
                NombreEstudiante = usuario.NombreCompleto,
                NombreCarrera = estudiante?.Carrera?.Nombre ?? "Ingeniería de Software",
                CreditosAprobados = estudiante?.CreditosAprobados ?? 85,
                CursosActivos = 4,
                Promedio = estudiante?.Promedio ?? 3.8m,
                DiasRestantesMatricula = 5,
                PeriodoActual = "2026-I",
                PorcentajeProgreso = 80,
                DatosPersonalesCompletos = true,
                SeleccionCursosCompleta = true,
                ValidacionPrerequisitosCompleta = true,
                PasoActualMatricula = 3,
                // Cursos actuales del semestre (datos de ejemplo para la demo)
                CursosActuales = new List<CursoResumen>
                {
                    new() { Codigo="CA", Nombre="Cálculo Avanzado", NombreDocente="Prof. Mendez",
                             Horario="Lun - Mie, 10:00 AM", Aula="Aula 304",
                             Modalidad="Presencial", ColorEtiqueta="#4F46E5" },
                    new() { Codigo="BD", Nombre="Bases de Datos", NombreDocente="Prof. Torres",
                             Horario="Mar - Jue, 2:00 PM", Aula="Zoom",
                             Modalidad="Virtual", ColorEtiqueta="#7C3AED" },
                    new() { Codigo="PO", Nombre="Programación Orientada a Objetos", NombreDocente="Prof. Ruiz",
                             Horario="Vie, 8:00 AM", Aula="Lab 2",
                             Modalidad="Presencial", ColorEtiqueta="#059669" },
                    new() { Codigo="RE", Nombre="Ingeniería de Requerimientos", NombreDocente="Prof. Salas",
                             Horario="Lun, 4:00 PM", Aula="Aula 101",
                             Modalidad="Híbrido", ColorEtiqueta="#D97706" }
                },
                RecomendacionesIA = new List<RecomendacionCurso>
                {
                    new() { Nombre="Advanced Python", Tipo="Electiva", Creditos=3 },
                    new() { Nombre="Data Ethics", Tipo="Humanidades", Creditos=2 },
                    new() { Nombre="Cloud Computing", Tipo="Técnica", Creditos=4 }
                },
                HorarioHoy = new List<EventoHorario>
                {
                    new() { Hora="10:00 AM", NombreCurso="Cálculo Avanzado",
                             Ubicacion="Aula 304", NombreDocente="Prof. Mendez" },
                    new() { Hora="02:00 PM", NombreCurso="Bases de Datos",
                             Ubicacion="Zoom", NombreDocente="Prof. Torres" },
                    new() { Hora="04:00 PM", NombreCurso="Tiempo libre", Ubicacion="", NombreDocente="" }
                }
            };

            return View(modelo);
        }

        // GET: /Inicio/Error
        [AllowAnonymous]
        public IActionResult Error()
        {
            return View();
        }
    }
}
