// ============================================================
// Archivo: Controllers/DocenteController.cs
// Descripción: Panel del docente autenticado.
//              Muestra sus secciones asignadas, horario y
//              lista de estudiantes por sección.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Panel exclusivo para usuarios con rol Docente.
    /// Permite ver secciones asignadas, horario y estudiantes.
    /// </summary>
    [Authorize(Roles = "Docente")]
    public class DocenteController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly ILogger<DocenteController> _logger;

        public DocenteController(
            ApplicationDbContext contexto,
            UserManager<ApplicationUser> gestorUsuarios,
            ILogger<DocenteController> logger)
        {
            _contexto = contexto;
            _gestorUsuarios = gestorUsuarios;
            _logger = logger;
        }

        // GET: /Docente/Index — Dashboard del docente
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            // Obtener perfil del docente
            var docente = await _contexto.Docentes
                .FirstOrDefaultAsync(d => d.ApplicationUserId == usuario.Id);

            if (docente == null)
            {
                TempData["Error"] = "No se encontró tu perfil de docente. Contacta al administrador.";
                return RedirectToAction("Login", "Cuenta");
            }

            // Obtener periodo activo
            var periodo = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);

            // Obtener secciones asignadas al docente en el periodo activo
            var secciones = periodo != null
                ? await _contexto.SeccionesCursos
                    .Include(s => s.Curso).ThenInclude(c => c.Carrera)
                    .Include(s => s.Matriculas)
                    .Where(s => s.DocenteId == docente.Id &&
                                s.PeriodoAcademicoId == periodo.Id &&
                                s.EstaActiva)
                    .OrderBy(s => s.HoraInicio)
                    .ToListAsync()
                : new List<SeccionCurso>();

            ViewBag.NombreDocente = usuario.NombreCompleto;
            ViewBag.GradoAcademico = docente.GradoAcademico;
            ViewBag.PeriodoCodigo = periodo?.Codigo ?? "Sin periodo activo";
            ViewBag.TotalEstudiantes = secciones.Sum(s => s.Matriculas.Count(
                m => m.Estado == EstadoMatriculaCurso.Matriculado));

            return View(secciones);
        }

        // GET: /Docente/Estudiantes/{seccionId} — Lista de estudiantes de una sección
        [HttpGet]
        public async Task<IActionResult> Estudiantes(int seccionId)
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var docente = await _contexto.Docentes
                .FirstOrDefaultAsync(d => d.ApplicationUserId == usuario.Id);

            if (docente == null) return RedirectToAction(nameof(Index));

            // Verificar que la sección pertenece a este docente
            var seccion = await _contexto.SeccionesCursos
                .Include(s => s.Curso).ThenInclude(c => c.Carrera)
                .Include(s => s.PeriodoAcademico)
                .FirstOrDefaultAsync(s => s.Id == seccionId && s.DocenteId == docente.Id);

            if (seccion == null)
            {
                TempData["Error"] = "Sección no encontrada o no tienes acceso.";
                return RedirectToAction(nameof(Index));
            }

            // Obtener estudiantes matriculados en esta sección
            var estudiantes = await _contexto.MatriculasCursos
                .Include(mc => mc.Matricula)
                    .ThenInclude(m => m.Estudiante)
                        .ThenInclude(e => e!.ApplicationUser)
                .Include(mc => mc.Matricula)
                    .ThenInclude(m => m.Estudiante)
                        .ThenInclude(e => e!.Carrera)
                .Where(mc => mc.SeccionCursoId == seccionId &&
                             mc.Estado == EstadoMatriculaCurso.Matriculado)
                .OrderBy(mc => mc.Matricula!.Estudiante!.ApplicationUser!.NombreCompleto)
                .ToListAsync();

            ViewBag.Seccion = seccion;
            return View(estudiantes);
        }

        // GET: /Docente/Perfil — Perfil del docente
        [HttpGet]
        public async Task<IActionResult> Perfil()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var docente = await _contexto.Docentes
                .FirstOrDefaultAsync(d => d.ApplicationUserId == usuario.Id);

            ViewBag.Docente = docente;
            return View(usuario);
        }

        // POST: /Docente/Perfil — Actualizar datos del docente
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Perfil(string nombreCompleto, string? telefono)
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            if (!string.IsNullOrWhiteSpace(nombreCompleto))
                usuario.NombreCompleto = nombreCompleto;

            if (telefono != null)
                usuario.PhoneNumber = telefono;

            await _gestorUsuarios.UpdateAsync(usuario);

            TempData["Exito"] = "Perfil actualizado exitosamente.";
            return RedirectToAction(nameof(Perfil));
        }
    }
}
