// ============================================================
// Archivo: Controllers/ReporteController.cs
// Descripción: Controlador para generar reportes.
//              Implementa HU-024: Reportes de Matrícula.
// ============================================================

using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AcevedoJoseAndres.Services;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Controlador para generar reportes de matrícula.
    /// Implementa HU-024: Reportes de Matrícula.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class ReporteController : Controller
    {
        private readonly ReporteServicio _servicioReporte;
        private readonly ILogger<ReporteController> _logger;

        public ReporteController(ReporteServicio servicioReporte, ILogger<ReporteController> logger)
        {
            _servicioReporte = servicioReporte;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? carreraId, DateTime? fechaInicio, DateTime? fechaFin)
        {
            // Cargar carreras para el selector de filtros
            var carreras = await _servicioReporte.ObtenerCarrerasAsync();

            var filtro = new ProyectoFinal_AcevedoJoseAndres.ViewModels.FiltroReporteViewModel
            {
                CarreraId = carreraId,
                FechaInicio = fechaInicio,
                FechaFin = fechaFin,
                Carreras = carreras
            };

            // Si hay filtros aplicados, generar el reporte
            ProyectoFinal_AcevedoJoseAndres.Services.ReporteMatriculaResult? reporte = null;
            if (carreraId.HasValue || fechaInicio.HasValue || fechaFin.HasValue)
                reporte = await _servicioReporte.GenerarReportePorCarreraAsync(carreraId, fechaInicio, fechaFin);

            ViewBag.Reporte = reporte;
            return View(filtro);
        }

        [HttpGet]
        public async Task<IActionResult> PorCarrera(int? carreraId, DateTime? fechaInicio, DateTime? fechaFin)
        {
            var reporte = await _servicioReporte.GenerarReportePorCarreraAsync(carreraId, fechaInicio, fechaFin);
            return View(reporte);
        }

        [HttpGet]
        public async Task<IActionResult> PorDocente(int docenteId, DateTime? fechaInicio, DateTime? fechaFin)
        {
            var reporte = await _servicioReporte.GenerarReportePorDocenteAsync(docenteId, fechaInicio, fechaFin);
            return View(reporte);
        }

        [HttpGet]
        public async Task<IActionResult> ExportarCsv(int? carreraId, string formato)
        {
            var reporte = await _servicioReporte.GenerarReportePorCarreraAsync(carreraId, null, null);
            var csv = await _servicioReporte.ExportarCsvAsync(reporte);

            return File(System.Text.Encoding.UTF8.GetBytes(csv), "text/csv", $"reporte_{DateTime.Now:yyyyMMdd}.csv");
        }

        [HttpGet]
        public async Task<IActionResult> ExportarExcel(int? carreraId)
        {
            var reporte = await _servicioReporte.GenerarReportePorCarreraAsync(carreraId, null, null);
            var excel = await _servicioReporte.ExportarExcelAsync(reporte);

            return File(excel, "application/vnd.ms-excel", $"reporte_{DateTime.Now:yyyyMMdd}.xls");
        }
    }
}