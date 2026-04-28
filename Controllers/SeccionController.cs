// ============================================================
// Archivo: Controllers/DocenteController.cs
// Descripción: Controlador para gestionar secciones de cursos y asignación de docentes.
//              Implementa HU-010: Asignar Docente.
// ============================================================

using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;
using ProyectoFinal_AcevedoJoseAndres.ViewModels;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Gestiona la asignación de docentes a secciones de cursos.
    /// Implementa HU-010: Asignar Docente.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class SeccionController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<SeccionController> _logger;

        public SeccionController(ApplicationDbContext contexto, ILogger<SeccionController> logger)
        {
            _contexto = contexto;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Asignar(int? cursoId)
        {
            var modelo = new AsignacionDocenteViewModel
            {
                DocentesDisponibles = await _contexto.Docentes
                    .Include(d => d.ApplicationUser)
                    .Where(d => d.EstaActivo)
                    .ToListAsync(),
                CursosDisponibles = await _contexto.Cursos
                    .Where(c => c.EstaActivo)
                    .OrderBy(c => c.Nombre)
                    .ToListAsync(),
                PeriodosDisponibles = await _contexto.PeriodosAcademicos
                    .Where(p => p.EsActivo)
                    .ToListAsync()
            };

            if (cursoId.HasValue)
            {
                modelo.CursoId = cursoId.Value;
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Asignar(AsignacionDocenteViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                modelo.DocentesDisponibles = await _contexto.Docentes.Include(d => d.ApplicationUser).ToListAsync();
                modelo.CursosDisponibles = await _contexto.Cursos.Where(c => c.EstaActivo).ToListAsync();
                modelo.PeriodosDisponibles = await _contexto.PeriodosAcademicos.Where(p => p.EsActivo).ToListAsync();
                return View(modelo);
            }

            var curso = await _contexto.Cursos.FindAsync(modelo.CursoId);
            var docente = await _contexto.Docentes.FindAsync(modelo.DocenteId);

            if (curso == null || docente == null)
            {
                ModelState.AddModelError(string.Empty, "Curso o docente no encontrado.");
                return View(modelo);
            }

            var hayConflictoDocente = await _contexto.SeccionesCursos
                .AnyAsync(s =>
                    s.DocenteId == modelo.DocenteId &&
                    s.PeriodoAcademicoId == modelo.PeriodoAcademicoId &&
                    s.Dias == modelo.Dias &&
                    ((s.HoraInicio <= modelo.HoraInicio && modelo.HoraInicio < s.HoraFin) ||
                     (s.HoraInicio < modelo.HoraFin && modelo.HoraFin <= s.HoraFin)));

            if (hayConflictoDocente)
            {
                ModelState.AddModelError(string.Empty, "El docente tiene conflicto de horario en ese horario.");
                modelo.DocentesDisponibles = await _contexto.Docentes.Include(d => d.ApplicationUser).ToListAsync();
                modelo.CursosDisponibles = await _contexto.Cursos.Where(c => c.EstaActivo).ToListAsync();
                modelo.PeriodosDisponibles = await _contexto.PeriodosAcademicos.Where(p => p.EsActivo).ToListAsync();
                return View(modelo);
            }

            var seccion = new SeccionCurso
            {
                CursoId = modelo.CursoId,
                DocenteId = modelo.DocenteId,
                NumeroSeccion = modelo.NumeroSeccion,
                Dias = modelo.Dias,
                HoraInicio = modelo.HoraInicio,
                HoraFin = modelo.HoraFin,
                Aula = modelo.Aula,
                CupoMaximo = modelo.CupoMaximo,
                CuposDisponibles = modelo.CupoMaximo,
                Modalidad = modelo.Modalidad,
                PeriodoAcademicoId = modelo.PeriodoAcademicoId,
                EstaActiva = true
            };

            _contexto.SeccionesCursos.Add(seccion);
            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Sección {Seccion} asignada a docente {Docente} para curso {Curso}",
                modelo.NumeroSeccion, docente.ApplicationUser?.NombreCompleto, curso.Nombre);

            TempData["Exito"] = $"Sección '{modelo.NumeroSeccion}' asignada exitosamente.";
            return RedirectToAction(nameof(Asignar));
        }

        [HttpGet]
        public async Task<IActionResult> Lista(int? periodoId)
        {
            var secciones = await _contexto.SeccionesCursos
                .Include(s => s.Curso).ThenInclude(c => c.Carrera)
                .Include(s => s.Docente).ThenInclude(d => d.ApplicationUser)
                .Include(s => s.PeriodoAcademico)
                .Where(s => s.EstaActiva)
                .OrderBy(s => s.Curso!.Nombre)
                .ToListAsync();

            if (periodoId.HasValue)
            {
                secciones = secciones.Where(s => s.PeriodoAcademicoId == periodoId.Value).ToList();
            }

            return View(secciones);
        }
    }
}