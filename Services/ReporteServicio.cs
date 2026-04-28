// ============================================================
// Archivo: Services/ReporteServicio.cs
// Descripción: Servicio para generar reportes de matrícula.
//              Implementa HU-024: Reportes de Matrícula.
// ============================================================

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Services
{
    /// <summary>
    /// Servicio para generar reportes de matrícula.
    /// Implementa HU-024: Reportes de Matrícula.
    /// </summary>
    public class ReporteServicio
    {
        private readonly ApplicationDbContext _contexto;
        private readonly ILogger<ReporteServicio> _logger;

        public ReporteServicio(ApplicationDbContext contexto, ILogger<ReporteServicio> logger)
        {
            _contexto = contexto;
            _logger = logger;
        }

        public async Task<List<ProyectoFinal_AcevedoJoseAndres.Models.Carrera>> ObtenerCarrerasAsync()
        {
            return await _contexto.Carreras
                .Where(c => c.EstaActiva)
                .OrderBy(c => c.Nombre)
                .ToListAsync();
        }

        public async Task<ReporteMatriculaResult> GenerarReportePorCarreraAsync(int? carreraId, DateTime? fechaInicio, DateTime? fechaFin)
        {
            var query = _contexto.Matriculas
                .Include(m => m.Estudiante).ThenInclude(e => e.Carrera)
                .Include(m => m.PeriodoAcademico)
                .AsQueryable();

            if (carreraId.HasValue)
                query = query.Where(m => m.Estudiante!.CarreraId == carreraId.Value);

            if (fechaInicio.HasValue)
                query = query.Where(m => m.FechaMatricula >= fechaInicio.Value);

            if (fechaFin.HasValue)
                query = query.Where(m => m.FechaMatricula <= fechaFin.Value);

            var matriculas = await query.ToListAsync();

            var resultado = new ReporteMatriculaResult
            {
                TotalMatriculas = matriculas.Count,
                TotalIngresos = matriculas.Sum(m => m.TotalAPagar),
                FechaGeneracion = DateTime.UtcNow,
                PorCarrera = new List<ReportePorItem>(),
                PorPeriodo = new List<ReportePorItem>(),
                Detalles = new List<ReporteDetalle>()
            };

            var porCarrera = matriculas
                .GroupBy(m => m.Estudiante!.CarreraId)
                .Select(g => new ReportePorItem
                {
                    Id = g.Key,
                    Nombre = g.First().Estudiante?.Carrera?.Nombre ?? "Sin carrera",
                    Cantidad = g.Count(),
                    Total = g.Sum(m => m.TotalAPagar)
                })
                .OrderByDescending(r => r.Total)
                .ToList();

            resultado.PorCarrera.AddRange(porCarrera);

            var porPeriodo = matriculas
                .GroupBy(m => m.PeriodoAcademicoId)
                .Select(g => new ReportePorItem
                {
                    Id = g.Key,
                    Nombre = g.First().PeriodoAcademico?.Codigo ?? "Sin periodo",
                    Cantidad = g.Count(),
                    Total = g.Sum(m => m.TotalAPagar)
                })
                .OrderByDescending(r => r.Total)
                .ToList();

            resultado.PorPeriodo.AddRange(porPeriodo);

            foreach (var m in matriculas.Take(100))
            {
                resultado.Detalles.Add(new ReporteDetalle
                {
                    Codigo = m.CodigoMatricula,
                    Estudiante = m.Estudiante?.Carne ?? "N/A",
                    Carrera = m.Estudiante?.Carrera?.Nombre ?? "N/A",
                    Periodo = m.PeriodoAcademico?.Codigo ?? "N/A",
                    Total = m.TotalAPagar,
                    Estado = m.Estado.ToString(),
                    Fecha = m.FechaMatricula
                });
            }

            _logger.LogInformation("Reporte generado: {Total} matrículas, ¢{Ingresos:N0}",
                resultado.TotalMatriculas, resultado.TotalIngresos);

            return resultado;
        }

        public async Task<ReporteMatriculaResult> GenerarReportePorDocenteAsync(int docenteId, DateTime? fechaInicio, DateTime? fechaFin)
        {
            var query = _contexto.MatriculasCursos
                .Include(mc => mc.SeccionCurso).ThenInclude(s => s.Docente)
                .Include(mc => mc.Matricula).ThenInclude(m => m.Estudiante).ThenInclude(e => e.Carrera)
                .Where(mc => mc.SeccionCurso!.DocenteId == docenteId)
                .AsQueryable();

            var matriculas = await query.ToListAsync();

            var resultado = new ReporteMatriculaResult
            {
                TotalMatriculas = matriculas.Count,
                TotalIngresos = 0,
                FechaGeneracion = DateTime.UtcNow,
                PorCarrera = new List<ReportePorItem>(),
                PorPeriodo = new List<ReportePorItem>(),
                Detalles = new List<ReporteDetalle>()
            };

            foreach (var mc in matriculas)
            {
                resultado.Detalles.Add(new ReporteDetalle
                {
                    Codigo = mc.Matricula?.CodigoMatricula ?? "N/A",
                    Estudiante = mc.Matricula?.Estudiante?.Carne ?? "N/A",
                    Carrera = mc.Matricula?.Estudiante?.Carrera?.Nombre ?? "N/A",
                    Periodo = mc.SeccionCurso?.Curso?.Nombre ?? "N/A",
                    Total = mc.Matricula?.TotalAPagar ?? 0,
                    Estado = mc.Estado.ToString(),
                    Fecha = mc.FechaAgregado
                });
            }

            return resultado;
        }

        public async Task<string> ExportarCsvAsync(ReporteMatriculaResult reporte)
        {
            var csv = new StringBuilder();
            csv.AppendLine("Codigo,Estudiante,Carrera,Periodo,Total,Estado,Fecha");

            foreach (var d in reporte.Detalles)
            {
                csv.AppendLine($"\"{d.Codigo}\",\"{d.Estudiante}\",\"{d.Carrera}\",\"{d.Periodo}\",{d.Total},\"{d.Estado}\",\"{d.Fecha:yyyy-MM-dd}\"");
            }

            return csv.ToString();
        }

        public async Task<byte[]> ExportarExcelAsync(ReporteMatriculaResult reporte)
        {
            using var memoryStream = new MemoryStream();
            using var writer = new StreamWriter(memoryStream, Encoding.UTF8);
            
            writer.WriteLine("<?xml version=\"1.0\"?>");
            writer.WriteLine("<?mso-application progid=\"Excel.Sheet\"?>");
            writer.WriteLine("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
            writer.WriteLine(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\">");
            writer.WriteLine(" <Worksheet ss:Name=\"Reporte\">");
            writer.WriteLine("  <Table>");

            writer.WriteLine("   <Row>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Codigo</Data></Cell>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Estudiante</Data></Cell>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Carrera</Data></Cell>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Periodo</Data></Cell>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Total</Data></Cell>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Estado</Data></Cell>");
            writer.WriteLine("    <Cell><Data ss:Type=\"String\">Fecha</Data></Cell>");
            writer.WriteLine("   </Row>");

            foreach (var d in reporte.Detalles)
            {
                writer.WriteLine("   <Row>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"String\">{d.Codigo}</Data></Cell>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"String\">{d.Estudiante}</Data></Cell>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"String\">{d.Carrera}</Data></Cell>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"String\">{d.Periodo}</Data></Cell>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"Number\">{d.Total}</Data></Cell>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"String\">{d.Estado}</Data></Cell>");
                writer.WriteLine($"    <Cell><Data ss:Type=\"String\">{d.Fecha:yyyy-MM-dd}</Data></Cell>");
                writer.WriteLine("   </Row>");
            }

            writer.WriteLine("  </Table>");
            writer.WriteLine(" </Worksheet>");
            writer.WriteLine("</Workbook>");

            await writer.FlushAsync();
            return memoryStream.ToArray();
        }
    }

    public class ReporteMatriculaResult
    {
        public int TotalMatriculas { get; set; }
        public decimal TotalIngresos { get; set; }
        public DateTime FechaGeneracion { get; set; }
        public List<ReportePorItem> PorCarrera { get; set; } = new();
        public List<ReportePorItem> PorPeriodo { get; set; } = new();
        public List<ReporteDetalle> Detalles { get; set; } = new();
    }

    public class ReportePorItem
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public int Cantidad { get; set; }
        public decimal Total { get; set; }
    }

    public class ReporteDetalle
    {
        public string Codigo { get; set; } = string.Empty;
        public string Estudiante { get; set; } = string.Empty;
        public string Carrera { get; set; } = string.Empty;
        public string Periodo { get; set; } = string.Empty;
        public decimal Total { get; set; }
        public string Estado { get; set; } = string.Empty;
        public DateTime Fecha { get; set; }
    }
}