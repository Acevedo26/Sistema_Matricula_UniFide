// ============================================================
// Archivo: Controllers/SolicitudController.cs
// Descripción: Controlador para gestionar solicitudes especiales.
//              Implementa HU-026: Solicitudes Especiales.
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
    /// Gestiona las solicitudes especiales de los estudiantes.
    /// Implementa HU-026: Solicitudes Especiales.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class SolicitudController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<SolicitudController> _logger;

        public SolicitudController(ApplicationDbContext contexto, ILogger<SolicitudController> logger)
        {
            _contexto = contexto;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? estado)
        {
            var query = _contexto.SolicitudesEspeciales
                .Include(s => s.Estudiante).ThenInclude(e => e.Carrera)
                .Include(s => s.Estudiante).ThenInclude(e => e.ApplicationUser)
                .AsQueryable();

            if (!string.IsNullOrEmpty(estado) && Enum.TryParse<EstadoSolicitud>(estado, out var estadoEnum))
            {
                query = query.Where(s => s.Estado == estadoEnum);
            }

            var solicitudes = await query
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            return View(solicitudes);
        }

        [HttpGet]
        public async Task<IActionResult> Detalles(int id)
        {
            var solicitud = await _contexto.SolicitudesEspeciales
                .Include(s => s.Estudiante).ThenInclude(e => e.Carrera)
                .Include(s => s.Estudiante).ThenInclude(e => e.ApplicationUser)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (solicitud == null)
            {
                TempData["Error"] = "Solicitud no encontrada.";
                return RedirectToAction(nameof(Index));
            }

            return View(solicitud);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Resolver(int id, EstadoSolicitud nuevoEstado, string? justificacion)
        {
            var solicitud = await _contexto.SolicitudesEspeciales.FindAsync(id);
            if (solicitud == null)
            {
                TempData["Error"] = "Solicitud no encontrada.";
                return RedirectToAction(nameof(Index));
            }

            if (string.IsNullOrWhiteSpace(justificacion))
            {
                ModelState.AddModelError(nameof(justificacion), "La justificación es obligatoria.");
                return RedirectToAction(nameof(Detalles), new { id });
            }

            solicitud.Estado = nuevoEstado;
            solicitud.Justificacion = justificacion;
            solicitud.FechaRespuesta = DateTime.UtcNow;
            solicitud.ResolutorId = User.Identity?.Name;

            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Solicitud {Id} resuelta: {Estado}", id, nuevoEstado);
            TempData["Exito"] = $"Solicitud resuelta como '{nuevoEstado}'.";

            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Estadisticas()
        {
            var total = await _contexto.SolicitudesEspeciales.CountAsync();
            var pendientes = await _contexto.SolicitudesEspeciales.CountAsync(s => s.Estado == EstadoSolicitud.Pendiente);
            var aprobadas = await _contexto.SolicitudesEspeciales.CountAsync(s => s.Estado == EstadoSolicitud.Aprobada);
            var rechazadas = await _contexto.SolicitudesEspeciales.CountAsync(s => s.Estado == EstadoSolicitud.Rechazada);

            var porTipo = await _contexto.SolicitudesEspeciales
                .GroupBy(s => s.Tipo)
                .Select(g => new { Tipo = g.Key, Cantidad = g.Count() })
                .ToListAsync();

            ViewBag.Total = total;
            ViewBag.Pendientes = pendientes;
            ViewBag.Aprobadas = aprobadas;
            ViewBag.Rechazadas = rechazadas;
            ViewBag.PorTipo = porTipo;

            return View();
        }
    }

    /// <summary>
    /// Controlador para que estudiantes envíen solicitudes especiales.
    /// </summary>
    [Authorize(Roles = "Estudiante")]
    public class MiSolicitudController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<MiSolicitudController> _logger;

        public MiSolicitudController(ApplicationDbContext contexto, ILogger<MiSolicitudController> logger)
        {
            _contexto = contexto;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Crear()
        {
            return View(new SolicitudEspecial());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(SolicitudEspecial modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var userId = User.Identity?.Name;
            var estudiante = await _contexto.Estudiantes
                .FirstOrDefaultAsync(e => e.ApplicationUser!.UserName == userId);

            if (estudiante == null)
            {
                TempData["Error"] = "Estudiante no encontrado.";
                return View(modelo);
            }

            modelo.EstudianteId = estudiante.Id;
            modelo.Estado = EstadoSolicitud.Pendiente;
            modelo.FechaSolicitud = DateTime.UtcNow;

            _contexto.SolicitudesEspeciales.Add(modelo);
            await _contexto.SaveChangesAsync();

            _logger.LogInformation("Solicitud especial creada por estudiante {Id}. Tipo: {Tipo}", estudiante.Id, modelo.Tipo);
            TempData["Exito"] = "Solicitud enviada exitosamente.";

            return RedirectToAction("Index", "Inicio");
        }

        [HttpGet]
        public async Task<IActionResult> MisSolicitudes()
        {
            var userId = User.Identity?.Name;
            var estudiante = await _contexto.Estudiantes
                .FirstOrDefaultAsync(e => e.ApplicationUser!.UserName == userId);

            if (estudiante == null)
            {
                return RedirectToAction("Index", "Inicio");
            }

            var solicitudes = await _contexto.SolicitudesEspeciales
                .Where(s => s.EstudianteId == estudiante.Id)
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            return View(solicitudes);
        }
    }
}