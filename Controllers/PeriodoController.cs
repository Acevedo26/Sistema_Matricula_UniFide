// ============================================================
// Archivo: Controllers/PeriodoController.cs
// Descripción: Controlador para gestionar periodos académicos.
//              Implementa HU-025: Periodos Académicos.
// ============================================================

using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Gestiona los periodos académicos del sistema.
    /// Implementa HU-025: Periodos Académicos.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class PeriodoController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<PeriodoController> _logger;

        public PeriodoController(ApplicationDbContext contexto, ILogger<PeriodoController> logger)
        {
            _contexto = contexto;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var periodos = await _contexto.PeriodosAcademicos
                .OrderByDescending(p => p.Anio)
                .ThenByDescending(p => p.Tipo)
                .ToListAsync();

            return View(periodos);
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new PeriodoAcademico());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(PeriodoAcademico modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var existe = await _contexto.PeriodosAcademicos
                .AnyAsync(p => p.Codigo == modelo.Codigo);

            if (existe)
            {
                ModelState.AddModelError(nameof(modelo.Codigo), "Ya existe un periodo con este código.");
                return View(modelo);
            }

            if (modelo.FechaInicioClases >= modelo.FechaFinClases)
            {
                ModelState.AddModelError(nameof(modelo.FechaFinClases), "La fecha fin debe ser mayor que la fecha inicio.");
                return View(modelo);
            }

            if (modelo.FechaInicioMatricula >= modelo.FechaFinMatricula)
            {
                ModelState.AddModelError(nameof(modelo.FechaFinMatricula), "La fecha fin de matrícula debe ser mayor.");
                return View(modelo);
            }

            _contexto.PeriodosAcademicos.Add(modelo);
            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Periodo {Codigo} creado exitosamente.", modelo.Codigo);
            TempData["Exito"] = $"Periodo '{modelo.Codigo}' creado exitosamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            var periodo = await _contexto.PeriodosAcademicos.FindAsync(id);
            if (periodo == null)
            {
                TempData["Error"] = "Periodo no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            return View(periodo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PeriodoAcademico modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var existente = await _contexto.PeriodosAcademicos.FindAsync(modelo.Id);
            if (existente == null)
            {
                TempData["Error"] = "Periodo no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            // BUG 12 CORREGIDO: el mensaje tenía caracteres cirílicos (периодо) por error de encoding.
            if (existente.EsActivo && !modelo.EsActivo)
            {
                ModelState.AddModelError(nameof(modelo.EsActivo), "No puede desactivar el periodo activo.");
                return View(modelo);
            }

            existente.Nombre = modelo.Nombre;
            existente.FechaInicioClases = modelo.FechaInicioClases;
            existente.FechaFinClases = modelo.FechaFinClases;
            existente.FechaInicioMatricula = modelo.FechaInicioMatricula;
            existente.FechaFinMatricula = modelo.FechaFinMatricula;
            existente.FechaFinAjustes = modelo.FechaFinAjustes;
            existente.EsActivo = modelo.EsActivo;

            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Periodo {Id} actualizado.", modelo.Id);
            TempData["Exito"] = "Periodo actualizado exitosamente.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Activar(int id)
        {
            var periodoActual = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);
            if (periodoActual != null)
            {
                periodoActual.EsActivo = false;
            }

            var periodo = await _contexto.PeriodosAcademicos.FindAsync(id);
            if (periodo != null)
            {
                periodo.EsActivo = true;
                await _contexto.SaveChangesAsync();

                _logger.LogInformation("Periodo {Id} activado como activo.", id);
                TempData["Exito"] = "Periodo activado como el actual.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Clonar(int id)
        {
            var original = await _contexto.PeriodosAcademicos.FindAsync(id);
            if (original == null)
            {
                TempData["Error"] = "Periodo no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            var nuevo = new PeriodoAcademico
            {
                Codigo = original.Codigo + "-COPY",
                Nombre = original.Nombre + " (Copia)",
                Anio = original.Anio,
                Tipo = original.Tipo,
                FechaInicioClases = original.FechaInicioClases.AddYears(1),
                FechaFinClases = original.FechaFinClases.AddYears(1),
                FechaInicioMatricula = original.FechaInicioMatricula.AddYears(1),
                FechaFinMatricula = original.FechaFinMatricula.AddYears(1),
                FechaFinAjustes = original.FechaFinAjustes.AddYears(1),
                EsActivo = false
            };

            _contexto.PeriodosAcademicos.Add(nuevo);
            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"Periodo clonado como '{nuevo.Codigo}'.";
            return RedirectToAction(nameof(Index));
        }
    }
}