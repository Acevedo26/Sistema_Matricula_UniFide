// ============================================================
// Archivo: Controllers/PerfilController.cs
// Descripción: Controlador para gestionar el perfil del usuario.
//              Implementa HU-004: Gestión de Perfil.
// ============================================================

using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Gestiona el perfil del usuario autenticado.
    /// Implementa HU-004: Gestión de Perfil.
    /// </summary>
    [Authorize]
    public class PerfilController : Controller
    {
        private readonly ApplicationDbContext _contexto;
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly ILogger<PerfilController> _logger;

        public PerfilController(
            ApplicationDbContext contexto,
            UserManager<ApplicationUser> gestorUsuarios,
            ILogger<PerfilController> logger)
        {
            _contexto = contexto;
            _gestorUsuarios = gestorUsuarios;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var estudiante = await _contexto.Estudiantes
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.ApplicationUserId == usuario.Id);

            var modelo = new PerfilViewModel
            {
                NombreCompleto = usuario.NombreCompleto ?? "",
                Correo = usuario.Email ?? "",
                Telefono = usuario.PhoneNumber ?? "",
                Direccion = "",
                Carne = estudiante?.Carne ?? "N/A",
                Carrera = estudiante?.Carrera?.Nombre ?? "N/A",
                SemestreActual = estudiante?.SemestreActual ?? 1,
                Promedio = estudiante?.Promedio ?? 0,
                CreditosAprobados = estudiante?.CreditosAprobados ?? 0,
                FechaIngreso = estudiante?.FechaIngreso ?? DateTime.UtcNow,
                EstadoAcademico = estudiante?.Estado.ToString() ?? "Activo"
            };

            return View(modelo);
        }

        // GET: /Perfil/Editar - Muestra el formulario con los datos actuales del usuario
        // BUG 11 CORREGIDO: antes devolvía View() vacío sin modelo, dejando el formulario en blanco.
        // Ahora carga los datos actuales del usuario y los pasa al formulario de edición.
        [HttpGet]
        public async Task<IActionResult> Editar()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null)
                return RedirectToAction("Login", "Cuenta");

            // Cargar datos actuales para pre-rellenar el formulario (HU-004)
            var modelo = new PerfilViewModel
            {
                NombreCompleto = usuario.NombreCompleto ?? "",
                Correo = usuario.Email ?? "",
                Telefono = usuario.PhoneNumber ?? "",
                Direccion = ""
            };

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(PerfilViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null)
                return RedirectToAction("Login", "Cuenta");

            var usuarioOriginal = usuario.NombreCompleto;

            if (!string.IsNullOrEmpty(modelo.NombreCompleto))
                usuario.NombreCompleto = modelo.NombreCompleto;

            if (!string.IsNullOrEmpty(modelo.Telefono))
                usuario.PhoneNumber = modelo.Telefono;

            var resultado = await _gestorUsuarios.UpdateAsync(usuario);

            if (resultado.Succeeded)
            {
                _logger.LogInformation("Perfil actualizado para {Usuario}.", usuario.UserName);
                TempData["Exito"] = "Perfil actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in resultado.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(modelo);
        }

        [HttpGet]
        public async Task<IActionResult> Historial()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var estudiante = await _contexto.Estudiantes
                .FirstOrDefaultAsync(e => e.ApplicationUserId == usuario.Id);

            if (estudiante == null)
            {
                TempData["Error"] = "Estudiante no encontrado.";
                return RedirectToAction(nameof(Index));
            }

            var historial = await _contexto.Matriculas
                .Include(m => m.PeriodoAcademico)
                .Include(m => m.CursosMatriculados)
                    .ThenInclude(mc => mc.SeccionCurso)
                    .ThenInclude(sc => sc.Curso)
                .Where(m => m.EstudianteId == estudiante.Id)
                .OrderByDescending(m => m.FechaMatricula)
                .ToListAsync();

            return View(historial);
        }
    }

    public class PerfilViewModel
    {
        public string NombreCompleto { get; set; } = string.Empty;
        public string Correo { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Carne { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
        public int SemestreActual { get; set; }
        public decimal Promedio { get; set; }
        public int CreditosAprobados { get; set; }
        public DateTime FechaIngreso { get; set; }
        public string EstadoAcademico { get; set; } = string.Empty;
    }
}