// ============================================================
// Archivo: Controllers/CarreraController.cs
// Descripción: CRUD completo de carreras universitarias.
//              Solo accesible para administradores.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Exceptions;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;
using ProyectoFinal_AcevedoJoseAndres.Services;
using ProyectoFinal_AcevedoJoseAndres.ViewModels;

namespace ProyectoFinal_AcevedoJoseAndres.Controllers
{
    /// <summary>
    /// Controlador CRUD para la gestión de carreras universitarias.
    /// Solo accesible para usuarios con rol Administrador.
    /// Implementa HU-005, HU-006, HU-007, HU-008.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class CarreraController : Controller
    {
        private readonly ICarreraServicio _servicio;
        private readonly ICarreraRepositorio _repositorioCarrera;
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly ILogger<CarreraController> _logger;

        public CarreraController(
            ICarreraServicio servicio,
            ICarreraRepositorio repositorioCarrera,
            UserManager<ApplicationUser> gestorUsuarios,
            ILogger<CarreraController> logger)
        {
            _servicio = servicio;
            _repositorioCarrera = repositorioCarrera;
            _gestorUsuarios = gestorUsuarios;
            _logger = logger;
        }

        // GET: /Carrera - Lista todas las carreras (HU-007)
        [HttpGet]
        [AllowAnonymous] // Estudiantes también pueden ver carreras
        public async Task<IActionResult> Index()
        {
            var carreras = await _servicio.ObtenerTodasAsync();
            return View(carreras);
        }

        // GET: /Carrera/Publico - Vista pública de carreras para estudiantes
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Publico()
        {
            var carreras = await _servicio.ObtenerActivasAsync();
            return View(carreras);
        }

        // GET: /Carrera/Crear - Formulario de nueva carrera (HU-005)
        [HttpGet]
        public IActionResult Crear()
        {
            return View(new CarreraViewModel());
        }

        // POST: /Carrera/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CarreraViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            try
            {
                var carrera = MapearDesdeViewModel(modelo);
                var usuarioActual = User.Identity?.Name ?? "Sistema";
                var creada = await _servicio.CrearAsync(carrera, usuarioActual);

                TempData["Exito"] = $"Carrera '{creada.Nombre}' creada exitosamente con código {creada.Codigo}.";
                return RedirectToAction(nameof(Index));
            }
            catch (CodigoCarreraDuplicadoException ex)
            {
                // Error específico de negocio: código duplicado
                ModelState.AddModelError(nameof(modelo.Codigo), ex.Message);
                return View(modelo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear carrera");
                ModelState.AddModelError(string.Empty, "Ocurrió un error inesperado al crear la carrera.");
                return View(modelo);
            }
        }

        // GET: /Carrera/Editar/{id} - Formulario de edición (HU-006)
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var carrera = await _servicio.ObtenerPorIdAsync(id);
                var modelo = MapearAViewModel(carrera);
                // BUG 9 CORREGIDO: cargar cantidad de estudiantes activos para mostrar advertencia
                modelo.EstudiantesActivos = await _repositorioCarrera.ContarEstudiantesActivosAsync(id);
                return View(modelo);
            }
            catch (CarreraNoEncontradaException)
            {
                TempData["Error"] = "La carrera solicitada no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Carrera/Editar/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, CarreraViewModel modelo)
        {
            if (id != modelo.Id)
                return BadRequest("El identificador de la carrera no coincide.");

            if (!ModelState.IsValid)
            {
                modelo.EstudiantesActivos = await _repositorioCarrera.ContarEstudiantesActivosAsync(id);
                return View(modelo);
            }

            try
            {
                var carrera = MapearDesdeViewModel(modelo);
                await _servicio.ActualizarAsync(carrera);

                TempData["Exito"] = $"Carrera '{carrera.Nombre}' actualizada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (CarreraNoEncontradaException)
            {
                TempData["Error"] = "La carrera no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar carrera {Id}", id);
                modelo.EstudiantesActivos = await _repositorioCarrera.ContarEstudiantesActivosAsync(id);
                ModelState.AddModelError(string.Empty, "Ocurrió un error al actualizar la carrera.");
                return View(modelo);
            }
        }

        // POST: /Carrera/CambiarEstado/{id} - Activar/Desactivar (HU-008)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CambiarEstado(int id, bool nuevoEstado)
        {
            try
            {
                var usuarioActual = User.Identity?.Name ?? "Sistema";
                await _servicio.CambiarEstadoAsync(id, nuevoEstado, usuarioActual);

                var estado = nuevoEstado ? "activada" : "desactivada";
                TempData["Exito"] = $"La carrera fue {estado} exitosamente.";
            }
            catch (CarreraNoEncontradaException)
            {
                TempData["Error"] = "La carrera no fue encontrada.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cambiar estado de carrera {Id}", id);
                TempData["Error"] = "Ocurrió un error al cambiar el estado de la carrera.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Carrera/Eliminar/{id} - Confirmación de eliminación
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var carrera = await _servicio.ObtenerPorIdAsync(id);
                return View(MapearAViewModel(carrera));
            }
            catch (CarreraNoEncontradaException)
            {
                TempData["Error"] = "La carrera no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Carrera/Eliminar/{id}
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                await _servicio.EliminarAsync(id);
                TempData["Exito"] = "Carrera eliminada exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (CarreraNoEncontradaException)
            {
                TempData["Error"] = "La carrera no fue encontrada.";
            }
            catch (CarreraConEstudiantesActivosException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar carrera {Id}", id);
                TempData["Error"] = "Ocurrió un error inesperado al intentar eliminar la carrera.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: /Carrera/Detalle/{id}
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var carrera = await _servicio.ObtenerPorIdAsync(id);
                return View(carrera);
            }
            catch (CarreraNoEncontradaException)
            {
                TempData["Error"] = "La carrera no fue encontrada.";
                return RedirectToAction(nameof(Index));
            }
        }

        // -------------------------------------------------------
        // Métodos privados de mapeo
        // -------------------------------------------------------

        private static Carrera MapearDesdeViewModel(CarreraViewModel vm) => new()
        {
            Id = vm.Id,
            Codigo = vm.Codigo,
            Nombre = vm.Nombre,
            Descripcion = vm.Descripcion,
            DuracionSemestres = vm.DuracionSemestres,
            CreditosTotales = vm.CreditosTotales,
            Modalidad = vm.Modalidad,
            AreaConocimiento = vm.AreaConocimiento,
            EstaActiva = vm.EstaActiva
        };

        private static CarreraViewModel MapearAViewModel(Carrera c) => new()
        {
            Id = c.Id,
            Codigo = c.Codigo,
            Nombre = c.Nombre,
            Descripcion = c.Descripcion,
            DuracionSemestres = c.DuracionSemestres,
            CreditosTotales = c.CreditosTotales,
            Modalidad = c.Modalidad,
            AreaConocimiento = c.AreaConocimiento,
            EstaActiva = c.EstaActiva,
            TotalCursos = c.Cursos?.Count ?? 0,
            TotalEstudiantes = c.Estudiantes?.Count ?? 0
            // EstudiantesActivos se carga por separado en el GET Editar (BUG 9)
        };
    }

    // ============================================================
    // Archivo: Controllers/AdminController.cs
    // ============================================================

    /// <summary>
    /// Panel de control administrativo del sistema UniFidé.
    /// Implementa HU-023: Dashboard Administrativo.
    /// </summary>
    [Authorize(Roles = "Administrador")]
    public class AdminController : Controller
    {
        private readonly Data.ApplicationDbContext _contexto;

        public AdminController(Data.ApplicationDbContext contexto)
        {
            _contexto = contexto;
        }

        // GET: /Admin/Dashboard
        // Carga todos los KPIs, tablas y datos reales desde la base de datos.
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            // Obtener el periodo activo real
            var periodoActivo = await _contexto.PeriodosAcademicos
                .FirstOrDefaultAsync(p => p.EsActivo);
            var periodoId = periodoActivo?.Id ?? 0;

            // --- KPIs desde BD ---
            var totalEstudiantes = await _contexto.Estudiantes
                .CountAsync(e => e.Estado == EstadoEstudiante.Activo);

            var totalCursos = periodoId > 0
                ? await _contexto.SeccionesCursos.CountAsync(s => s.PeriodoAcademicoId == periodoId && s.EstaActiva)
                : 0;

            var ingresos = periodoId > 0
                ? await _contexto.Matriculas
                    .Where(m => m.PeriodoAcademicoId == periodoId && m.Estado == EstadoMatricula.Confirmada)
                    .SumAsync(m => (decimal?)m.TotalAPagar) ?? 0
                : 0;

            var solicitudesPendientes = await _contexto.SolicitudesEspeciales
                .CountAsync(s => s.Estado == EstadoSolicitud.Pendiente);

            var matriculasActivas = periodoId > 0
                ? await _contexto.Matriculas
                    .CountAsync(m => m.PeriodoAcademicoId == periodoId &&
                                    (m.Estado == EstadoMatricula.EnProceso || m.Estado == EstadoMatricula.Confirmada))
                : 0;

            // --- Cursos más demandados: top 4 por cantidad de matrículas en el periodo ---
            List<(string Nombre, int Porcentaje)> listaDemandados = new();
            if (periodoId > 0)
            {
                var cursosDemandados = await _contexto.MatriculasCursos
                    .Include(mc => mc.SeccionCurso).ThenInclude(s => s!.Curso)
                    .Where(mc => mc.SeccionCurso!.PeriodoAcademicoId == periodoId &&
                                 mc.Estado == EstadoMatriculaCurso.Matriculado)
                    .GroupBy(mc => mc.SeccionCurso!.CursoId)
                    .Select(g => new
                    {
                        Nombre = g.First().SeccionCurso!.Curso!.Nombre,
                        Total = g.Count()
                    })
                    .OrderByDescending(x => x.Total)
                    .Take(4)
                    .ToListAsync();

                var maxDemanda = cursosDemandados.Any() ? cursosDemandados.Max(c => c.Total) : 1;
                listaDemandados = cursosDemandados
                    .Select(c => (c.Nombre, (int)Math.Round((double)c.Total / maxDemanda * 100)))
                    .ToList();
            }

            // --- Estudiantes recientes (10 últimos registrados) ---
            var estudiantesRecientes = await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Include(e => e.Carrera)
                .OrderByDescending(e => e.FechaIngreso)
                .Take(10)
                .Select(e => new EstudianteResumenAdmin
                {
                    Id = e.Id,
                    Carne = e.Carne,
                    NombreCompleto = e.ApplicationUser!.NombreCompleto,
                    Carrera = e.Carrera!.Nombre,
                    Estado = e.Estado.ToString(),
                    FechaIngreso = e.FechaIngreso
                })
                .ToListAsync();

            // --- Matrículas recientes (10 últimas) ---
            var matriculasRecientes = periodoId > 0
                ? await _contexto.Matriculas
                    .Include(m => m.Estudiante).ThenInclude(e => e!.ApplicationUser)
                    .Include(m => m.Estudiante).ThenInclude(e => e!.Carrera)
                    .Where(m => m.PeriodoAcademicoId == periodoId)
                    .OrderByDescending(m => m.FechaMatricula)
                    .Take(10)
                    .Select(m => new MatriculaResumenAdmin
                    {
                        Id = m.Id,
                        Codigo = m.CodigoMatricula,
                        Estudiante = m.Estudiante!.ApplicationUser!.NombreCompleto,
                        Carrera = m.Estudiante.Carrera!.Nombre,
                        Estado = m.Estado.ToString(),
                        Total = m.TotalAPagar,
                        Fecha = m.FechaMatricula
                    })
                    .ToListAsync()
                : new List<MatriculaResumenAdmin>();

            // --- Alertas dinámicas según estado real del sistema ---
            var alertas = new List<AlertaSistema>();
            if (solicitudesPendientes > 0)
                alertas.Add(new AlertaSistema
                {
                    Titulo = $"{solicitudesPendientes} Solicitudes Pendientes",
                    Descripcion = "Hay solicitudes especiales de estudiantes esperando resolución.",
                    Nivel = NivelAlerta.Advertencia
                });
            if (periodoActivo == null)
                alertas.Add(new AlertaSistema
                {
                    Titulo = "Sin Periodo Activo",
                    Descripcion = "No hay ningún periodo académico activo. Los estudiantes no pueden matricularse.",
                    Nivel = NivelAlerta.Error
                });
            if (!alertas.Any())
                alertas.Add(new AlertaSistema
                {
                    Titulo = "Sistema Operando Normalmente",
                    Descripcion = "No hay alertas críticas en este momento.",
                    Nivel = NivelAlerta.Info
                });

            var modelo = new DashboardAdminViewModel
            {
                TotalEstudiantesActivos = totalEstudiantes,
                TotalCursosAbiertos = totalCursos,
                IngresosTotal = ingresos,
                SolicitudesPendientes = solicitudesPendientes,
                TotalMatriculasActivas = matriculasActivas,
                PeriodoActual = periodoActivo?.Codigo ?? "Sin periodo activo",
                PeriodoActivoId = periodoId,
                CursosMasDemandados = listaDemandados,
                Alertas = alertas,
                EstudiantesRecientes = estudiantesRecientes,
                MatriculasRecientes = matriculasRecientes
            };

            return View(modelo);
        }

        // GET: /Admin/Estudiantes - Lista completa de estudiantes con buscador
        [HttpGet]
        public async Task<IActionResult> Estudiantes(string? buscar, int? carreraId)
        {
            var query = _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Include(e => e.Carrera)
                .AsQueryable();

            // Filtro por búsqueda: nombre, carné o correo
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var termino = buscar.ToLower();
                query = query.Where(e =>
                    e.Carne.ToLower().Contains(termino) ||
                    e.ApplicationUser!.NombreCompleto.ToLower().Contains(termino) ||
                    e.ApplicationUser.Email!.ToLower().Contains(termino));
            }

            // Filtro por carrera
            if (carreraId.HasValue)
                query = query.Where(e => e.CarreraId == carreraId.Value);

            var estudiantes = await query
                .OrderByDescending(e => e.FechaIngreso)
                .Select(e => new EstudianteResumenAdmin
                {
                    Id = e.Id,
                    Carne = e.Carne,
                    NombreCompleto = e.ApplicationUser!.NombreCompleto,
                    Carrera = e.Carrera!.Nombre,
                    Estado = e.Estado.ToString(),
                    FechaIngreso = e.FechaIngreso
                })
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.CarreraId = carreraId;
            ViewBag.Carreras = await _contexto.Carreras
                .Where(c => c.EstaActiva).OrderBy(c => c.Nombre).ToListAsync();

            return View(estudiantes);
        }

        // GET: /Admin/MatriculasActivas - Lista de matrículas del periodo activo
        [HttpGet]
        public async Task<IActionResult> MatriculasActivas(string? buscar, string? estado)
        {
            var periodo = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);
            if (periodo == null)
            {
                TempData["Error"] = "No hay periodo académico activo.";
                return RedirectToAction(nameof(Dashboard));
            }

            var query = _contexto.Matriculas
                .Include(m => m.Estudiante).ThenInclude(e => e!.ApplicationUser)
                .Include(m => m.Estudiante).ThenInclude(e => e!.Carrera)
                .Include(m => m.CursosMatriculados)
                .Where(m => m.PeriodoAcademicoId == periodo.Id)
                .AsQueryable();

            // Filtro por búsqueda: código o nombre de estudiante
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                var termino = buscar.ToLower();
                query = query.Where(m =>
                    m.CodigoMatricula.ToLower().Contains(termino) ||
                    m.Estudiante!.ApplicationUser!.NombreCompleto.ToLower().Contains(termino) ||
                    m.Estudiante.Carne.ToLower().Contains(termino));
            }

            // Filtro por estado
            if (!string.IsNullOrEmpty(estado) && Enum.TryParse<EstadoMatricula>(estado, out var estadoEnum))
                query = query.Where(m => m.Estado == estadoEnum);

            var matriculas = await query
                .OrderByDescending(m => m.FechaMatricula)
                .Select(m => new MatriculaResumenAdmin
                {
                    Id = m.Id,
                    Codigo = m.CodigoMatricula,
                    Estudiante = m.Estudiante!.ApplicationUser!.NombreCompleto,
                    Carrera = m.Estudiante.Carrera!.Nombre,
                    Estado = m.Estado.ToString(),
                    Total = m.TotalAPagar,
                    Fecha = m.FechaMatricula
                })
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.Estado = estado;
            ViewBag.PeriodoCodigo = periodo.Codigo;

            return View(matriculas);
        }

        // GET: /Admin/BuscarEstudiante - AJAX para el buscador del topbar
        [HttpGet]
        public async Task<IActionResult> BuscarEstudiante(string q)
        {
            if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
                return Json(new List<object>());

            var termino = q.ToLower();
            var resultados = await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Include(e => e.Carrera)
                .Where(e =>
                    e.Carne.ToLower().Contains(termino) ||
                    e.ApplicationUser!.NombreCompleto.ToLower().Contains(termino))
                .Take(8)
                .Select(e => new
                {
                    id = e.Id,
                    carne = e.Carne,
                    nombre = e.ApplicationUser!.NombreCompleto,
                    carrera = e.Carrera!.Nombre
                })
                .ToListAsync();

            return Json(resultados);
        }

        // GET: /Admin/EditarEstudiante/{id} - Formulario de edición de estudiante
        [HttpGet]
        public async Task<IActionResult> EditarEstudiante(int id)
        {
            var estudiante = await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .Include(e => e.Carrera)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estudiante == null)
            {
                TempData["Error"] = "Estudiante no encontrado.";
                return RedirectToAction(nameof(Estudiantes));
            }

            ViewBag.Carreras = await _contexto.Carreras
                .Where(c => c.EstaActiva).OrderBy(c => c.Nombre).ToListAsync();

            return View(estudiante);
        }

        // POST: /Admin/EditarEstudiante/{id} - Guardar cambios del estudiante
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarEstudiante(int id, int semestreActual,
            EstadoEstudiante estado, int carreraId)
        {
            var estudiante = await _contexto.Estudiantes
                .Include(e => e.ApplicationUser)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (estudiante == null)
            {
                TempData["Error"] = "Estudiante no encontrado.";
                return RedirectToAction(nameof(Estudiantes));
            }

            // Solo se permite editar semestre, estado y carrera (no datos de identidad)
            estudiante.SemestreActual = semestreActual;
            estudiante.Estado = estado;
            estudiante.CarreraId = carreraId;

            await _contexto.SaveChangesAsync();

            TempData["Exito"] = $"Estudiante '{estudiante.ApplicationUser?.NombreCompleto}' actualizado.";
            return RedirectToAction(nameof(Estudiantes));
        }

        // GET: /Admin/PerfilAdmin - Perfil del administrador
        [HttpGet]
        public async Task<IActionResult> PerfilAdmin()
        {
            var usuario = await _contexto.Users
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

            if (usuario == null)
                return RedirectToAction(nameof(Dashboard));

            return View(usuario);
        }

        // POST: /Admin/PerfilAdmin - Actualizar datos del administrador
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PerfilAdmin(string nombreCompleto, string? telefono)
        {
            var usuario = await _contexto.Users
                .FirstOrDefaultAsync(u => u.UserName == User.Identity!.Name);

            if (usuario == null)
                return RedirectToAction(nameof(Dashboard));

            if (!string.IsNullOrWhiteSpace(nombreCompleto))
                usuario.NombreCompleto = nombreCompleto;

            if (telefono != null)
                usuario.PhoneNumber = telefono;

            await _contexto.SaveChangesAsync();

            TempData["Exito"] = "Perfil actualizado exitosamente.";
            return RedirectToAction(nameof(PerfilAdmin));
        }
    } // fin AdminController

    // ============================================================
    // Archivo: Controllers/CursoController.cs
    // ============================================================

    /// <summary>
    /// Gestiona el CRUD de cursos académicos.
    /// Implementa HU-009, HU-011, HU-012.
/// </summary>
    [Authorize(Roles = "Administrador")]
    public class CursoController : Controller
    {
        private readonly ICursoServicio _servicio;
        private readonly ICarreraServicio _servicioCarrera;
        private readonly ILogger<CursoController> _logger;

        public CursoController(
            ICursoServicio servicio,
            ICarreraServicio servicioCarrera,
            ILogger<CursoController> logger)
        {
            _servicio = servicio;
            _servicioCarrera = servicioCarrera;
            _logger = logger;
        }

        // GET: /Curso - Lista de cursos
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Index(int? carreraId)
        {
            IEnumerable<Curso> cursos;

            if (carreraId.HasValue)
                cursos = await _servicio.ObtenerPorCarreraAsync(carreraId.Value);
            else
                cursos = await _servicio.ObtenerTodosAsync();

            ViewBag.CarreraId = carreraId;
            return View(cursos);
        }

        // GET: /Curso/Detalle/{id} - Ver detalle del curso (HU-012)
        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> Detalle(int id)
        {
            try
            {
                var curso = await _servicio.ObtenerPorIdAsync(id);
                return View(curso);
            }
            catch (CursoNoEncontradoException)
            {
                TempData["Error"] = "Curso no encontrado.";
                return RedirectToAction(nameof(Index));
            }
}

        // GET: /Curso/Crear - Formulario de nuevo curso (HU-009)
        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            var carreras = await _servicioCarrera.ObtenerActivasAsync();
            var modelo = new CursoViewModel
            {
                CarrerasDisponibles = carreras.ToList()
            };
            return View(modelo);
        }

        // POST: /Curso/Crear
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CursoViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                modelo.CarrerasDisponibles = (await _servicioCarrera.ObtenerActivasAsync()).ToList();
                return View(modelo);
            }

            try
            {
                var curso = new Curso
                {
                    Codigo = modelo.Codigo,
                    Nombre = modelo.Nombre,
                    Descripcion = modelo.Descripcion,
                    Creditos = modelo.Creditos,
                    HorasSemanales = modelo.HorasSemanales,
                    SemestreRecomendado = modelo.SemestreRecomendado,
                    Precio = modelo.Precio,
                    CarreraId = modelo.CarreraId,
                    EstaActivo = true
                };

                var creado = await _servicio.CrearAsync(curso);
                TempData["Exito"] = $"Curso '{creado.Nombre}' creado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (CodigoCursoDuplicadoException ex)
            {
                ModelState.AddModelError(nameof(modelo.Codigo), ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear curso");
                ModelState.AddModelError(string.Empty, "Error al crear el curso.");
            }

            modelo.CarrerasDisponibles = (await _servicioCarrera.ObtenerActivasAsync()).ToList();
            return View(modelo);
        }

        // GET: /Curso/Editar/{id}
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            try
            {
                var curso = await _servicio.ObtenerPorIdAsync(id);
                var carreras = await _servicioCarrera.ObtenerActivasAsync();

                var modelo = new CursoViewModel
                {
                    Id = curso.Id,
                    Codigo = curso.Codigo,
                    Nombre = curso.Nombre,
                    Descripcion = curso.Descripcion,
                    Creditos = curso.Creditos,
                    HorasSemanales = curso.HorasSemanales,
                    SemestreRecomendado = curso.SemestreRecomendado,
                    Precio = curso.Precio,
                    CarreraId = curso.CarreraId,
                    EstaActivo = curso.EstaActivo,
                    CarrerasDisponibles = carreras.ToList()
                };

                return View(modelo);
            }
            catch (CursoNoEncontradoException)
            {
                TempData["Error"] = "El curso no fue encontrado.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Curso/Editar/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, CursoViewModel modelo)
        {
            if (id != modelo.Id) return BadRequest();

            if (!ModelState.IsValid)
            {
                modelo.CarrerasDisponibles = (await _servicioCarrera.ObtenerActivasAsync()).ToList();
                return View(modelo);
            }

            try
            {
                var curso = new Curso
                {
                    Id = modelo.Id,
                    Codigo = modelo.Codigo,
                    Nombre = modelo.Nombre,
                    Descripcion = modelo.Descripcion,
                    Creditos = modelo.Creditos,
                    HorasSemanales = modelo.HorasSemanales,
                    SemestreRecomendado = modelo.SemestreRecomendado,
                    Precio = modelo.Precio,
                    CarreraId = modelo.CarreraId,
                    EstaActivo = modelo.EstaActivo
                };

                await _servicio.ActualizarAsync(curso);
                TempData["Exito"] = "Curso actualizado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (CursoNoEncontradoException)
            {
                TempData["Error"] = "El curso no fue encontrado.";
                return RedirectToAction(nameof(Index));
            }
        }
        // GET: /Curso/Eliminar/{id}
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            try
            {
                var curso = await _servicio.ObtenerPorIdAsync(id);
                return View(new CursoViewModel
                {
                    Id = curso.Id,
                    Codigo = curso.Codigo,
                    Nombre = curso.Nombre,
                    Descripcion = curso.Descripcion,
                    Creditos = curso.Creditos,
                    CarreraId = curso.CarreraId,
                    EstaActivo = curso.EstaActivo
                });
            }
            catch (CursoNoEncontradoException)
            {
                TempData["Error"] = "El curso no fue encontrado.";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: /Curso/Eliminar/{id}
        [HttpPost, ActionName("Eliminar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EliminarConfirmado(int id)
        {
            try
            {
                await _servicio.EliminarAsync(id);
                TempData["Exito"] = "Curso eliminado exitosamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (CursoNoEncontradoException)
            {
                TempData["Error"] = "El curso no fue encontrado.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar curso {Id}", id);
                TempData["Error"] = "Ocurrió un error inesperado al intentar eliminar el curso.";
            }

            return RedirectToAction(nameof(Index));
        }
    }

    // ============================================================
    // Controlador de Matrícula
    // ============================================================

    /// <summary>
    /// Gestiona el proceso completo de matrícula del estudiante.
    /// Implementa HU-017, HU-018, HU-019, HU-020.
    /// </summary>
    [Authorize(Roles = "Estudiante,Administrador")]
    public class MatriculaController : Controller
    {
        private readonly IMatriculaServicio _servicio;
        private readonly IEstudianteRepositorio _repositorioEstudiante;
        private readonly ICursoServicio _servicioCurso;
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly Data.ApplicationDbContext _contexto;
        private readonly ICorreoServicio _servicioCorreo;

        public MatriculaController(
            IMatriculaServicio servicio,
            IEstudianteRepositorio repositorioEstudiante,
            ICursoServicio servicioCurso,
            UserManager<ApplicationUser> gestorUsuarios,
            Data.ApplicationDbContext contexto,
            ICorreoServicio servicioCorreo)
        {
            _servicio = servicio;
            _repositorioEstudiante = repositorioEstudiante;
            _servicioCurso = servicioCurso;
            _gestorUsuarios = gestorUsuarios;
            _contexto = contexto;
            _servicioCorreo = servicioCorreo;
        }

        // GET: /Matricula - Página principal de matrícula (Página 3 prototipo)
        // Carga los cursos reales de la carrera del estudiante para el catálogo.
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);
            var periodo = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);

            // Datos del periodo para el banner
            ViewBag.NombreCarrera = estudiante?.Carrera?.Nombre ?? "Su Carrera";
            ViewBag.PeriodoCodigo = periodo?.Codigo ?? "Sin periodo";

            // Calcular semana actual dentro del periodo de matrícula
            int semanaActual = 1, totalSemanas = 1;
            if (periodo != null)
            {
                var duracionTotal = (periodo.FechaFinMatricula - periodo.FechaInicioMatricula).TotalDays;
                var diasTranscurridos = (DateTime.UtcNow - periodo.FechaInicioMatricula).TotalDays;
                totalSemanas = Math.Max(1, (int)Math.Ceiling(duracionTotal / 7.0));
                semanaActual = Math.Max(1, Math.Min(totalSemanas, (int)Math.Ceiling(diasTranscurridos / 7.0)));
            }
            ViewBag.SemanaActual = semanaActual;
            ViewBag.TotalSemanas = totalSemanas;

            // Progreso real del estudiante en el periodo
            int cursosMatriculados = 0;
            bool pagoConfirmado = false;
            if (estudiante != null && periodo != null)
            {
                var matricula = await _contexto.Matriculas
                    .Include(m => m.CursosMatriculados)
                    .FirstOrDefaultAsync(m => m.EstudianteId == estudiante.Id &&
                                              m.PeriodoAcademicoId == periodo.Id &&
                                              m.Estado != EstadoMatricula.Cancelada);
                cursosMatriculados = matricula?.CursosMatriculados
                    .Count(mc => mc.Estado == EstadoMatriculaCurso.Matriculado) ?? 0;
                pagoConfirmado = matricula?.Estado == EstadoMatricula.Confirmada;
            }
            ViewBag.CursosMatriculados = cursosMatriculados;
            ViewBag.PagoConfirmado = pagoConfirmado;
            ViewBag.PorcentajeProgreso = pagoConfirmado ? 100 : cursosMatriculados > 0 ? 75 : 0;

            // Cursos reales de la carrera del estudiante
            var cursos = estudiante != null
                ? await _servicioCurso.ObtenerPorCarreraAsync(estudiante.CarreraId)
                : new List<Curso>();
            ViewBag.CursosCarrera = cursos;

            return View();
        }

        // GET: /Matricula/Tradicional - Selección manual de cursos (Página 4)
        // Carga las secciones reales del periodo activo para la carrera del estudiante.
        // BUG 6 CORREGIDO: si el estudiante no tiene perfil en BD, se muestra mensaje claro.
        [HttpGet]
        public async Task<IActionResult> Tradicional()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);

            if (estudiante == null)
            {
                TempData["Error"] = "No se encontró tu perfil de estudiante. Contacta a soporte académico.";
                return View(new List<Curso>());
            }

            // Obtener cursos activos de la carrera del estudiante
            var cursos = await _servicioCurso.ObtenerPorCarreraAsync(estudiante.CarreraId);

            // Obtener periodo activo para mostrar secciones con horario real
            var periodo = await _contexto.PeriodosAcademicos
                .FirstOrDefaultAsync(p => p.EsActivo);

            if (periodo != null)
            {
                // Cargar secciones del periodo activo para cada curso
                var cursosConSecciones = await _contexto.Cursos
                    .Include(c => c.Secciones.Where(s => s.PeriodoAcademicoId == periodo.Id && s.EstaActiva))
                        .ThenInclude(s => s.Docente)
                            .ThenInclude(d => d!.ApplicationUser)
                    .Where(c => c.CarreraId == estudiante.CarreraId && c.EstaActivo)
                    .OrderBy(c => c.SemestreRecomendado)
                    .ToListAsync();

                ViewBag.PeriodoId = periodo.Id;
                ViewBag.PeriodoCodigo = periodo.Codigo;
                return View(cursosConSecciones);
            }

            return View(cursos.ToList());
        }

        // GET: /Matricula/IA - Asistente de matrícula con IA (Página 7)
        [HttpGet]
        public IActionResult IA()
        {
            return View();
        }

        // GET: /Matricula/Verificando - Pantalla de validación (Página 5)
        // BUG 5 CORREGIDO: antes la vista mostraba siempre los mismos 4 cursos hardcodeados.
        // Ahora se leen los cursos reales desde la sesión y se pasan a la vista.
        [HttpGet]
        public IActionResult Verificando()
        {
            var cursosJson = HttpContext.Session.GetString("CursosSeleccionados");

            // Si no hay cursos en sesión, redirigir a selección
            if (string.IsNullOrEmpty(cursosJson))
                return RedirectToAction(nameof(Tradicional));

            // Deserializar y pasar los cursos reales a la vista para mostrar en la tabla
            var cursos = System.Text.Json.JsonSerializer.Deserialize<List<CursoEnMatricula>>(cursosJson)
                         ?? new List<CursoEnMatricula>();

            return View(cursos);
        }

        // GET: /Matricula/Pago - Formulario de pago (Página 6)
        // BUG 7 CORREGIDO: el navbar apuntaba directo aquí saltando el flujo.
        // Si se llega sin cursos en sesión, se redirige a Index en lugar de mostrar datos demo.
        [HttpGet]
        public IActionResult Pago()
        {
            var cursosJson = HttpContext.Session.GetString("CursosSeleccionados");
            List<CursoEnMatricula> cursos;

            if (!string.IsNullOrEmpty(cursosJson))
            {
                // Leer cursos reales desde la sesión
                cursos = System.Text.Json.JsonSerializer.Deserialize<List<CursoEnMatricula>>(cursosJson)
                         ?? new List<CursoEnMatricula>();
            }
            else
            {
                // BUG 7: si no hay sesión activa de selección, redirigir al inicio de matrícula
                // en lugar de mostrar cursos demo que confunden al estudiante
                TempData["Error"] = "Debes seleccionar tus cursos antes de proceder al pago.";
                return RedirectToAction(nameof(Index));
            }

            var total = cursos.Sum(c => c.Precio);
            var matriculaId = HttpContext.Session.GetInt32("MatriculaId") ?? 0;

            var modelo = new PagoMatriculaViewModel
            {
                MatriculaId = matriculaId,
                CursosSeleccionados = cursos,
                TotalCursos = total,
                CargosAdministrativos = 0,
                TotalAPagar = total
            };

            return View(modelo);
        }

        // POST: /Matricula/GuardarSeleccion
        // Persiste los cursos seleccionados en sesión Y crea/actualiza la Matricula en BD.
        // Recibe SeccionIds para poder vincular las secciones reales al registro de matrícula.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> GuardarSeleccion([FromBody] GuardarSeleccionRequest request)
        {
            if (request?.Cursos == null || !request.Cursos.Any())
                return BadRequest("Debe seleccionar al menos un curso.");

            // Guardar resumen en sesión para las vistas de Verificando y Pago
            var json = System.Text.Json.JsonSerializer.Serialize(request.Cursos);
            HttpContext.Session.SetString("CursosSeleccionados", json);

            // Persistir matrícula real en BD si hay secciones seleccionadas
            if (request.SeccionIds != null && request.SeccionIds.Any())
            {
                var usuario = await _gestorUsuarios.GetUserAsync(User);
                if (usuario != null)
                {
                    var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);
                    var periodo = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);

                    if (estudiante != null && periodo != null)
                    {
                        // Crear o recuperar la matrícula activa del estudiante en este periodo
                        var matricula = await _servicio.IniciarMatriculaAsync(estudiante.Id, periodo.Id);

                        // Agregar cada sección seleccionada a la matrícula
                        foreach (var seccionId in request.SeccionIds)
                        {
                            try { await _servicio.AgregarCursoAsync(matricula.Id, seccionId); }
                            catch { /* ignorar duplicados */ }
                        }

                        // Actualizar totales en la matrícula
                        matricula.TotalCreditos = request.Cursos.Sum(c => c.Creditos);
                        matricula.TotalAPagar = request.Cursos.Sum(c => c.Precio);
                        await _contexto.SaveChangesAsync();

                        HttpContext.Session.SetInt32("MatriculaId", matricula.Id);
                    }
                }
            }

            return Ok();
        }

        // POST: /Matricula/Pago - Procesar el pago y redirigir al comprobante
        // El método de pago llega desde el hidden input actualizado por JS al seleccionar opción.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pago(PagoMatriculaViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            try
            {
                // Extraer últimos 4 dígitos de tarjeta si el método es tarjeta
                var ultimosDigitos = modelo.MetodoPagoSeleccionado == MetodoPago.TarjetaCredito
                    && modelo.NumeroTarjeta?.Length >= 4
                        ? modelo.NumeroTarjeta[^4..]
                        : null;

                var metodoPago = modelo.MetodoPagoSeleccionado.ToString();

                // Si MatriculaId es 0 (flujo demo sin BD), confirmar sin persistir
                if (modelo.MatriculaId > 0)
                    await _servicio.ConfirmarMatriculaAsync(modelo.MatriculaId, metodoPago, ultimosDigitos);

                // Guardar datos del comprobante en TempData para la vista de confirmación
                TempData["MetodoPago"] = metodoPago;
                TempData["UltimosDigitos"] = ultimosDigitos ?? "";
                TempData["TotalPagado"] = modelo.TotalAPagar.ToString("N0");
                TempData["TotalCursos"] = modelo.CursosSeleccionados.Count.ToString();

                // BUG 10: guardar nombre real del usuario para el comprobante
                var usuario = await _gestorUsuarios.GetUserAsync(User);
                TempData["NombreEstudiante"] = usuario?.NombreCompleto ?? usuario?.Email?.Split('@')[0] ?? "Estudiante";

                // Enviar comprobante de matrícula por correo (HU-017)
                var periodoActivo = await _contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);
                if (usuario?.Email != null)
                    await _servicioCorreo.EnviarComprobanteMatriculaAsync(
                        usuario.Email,
                        usuario.NombreCompleto,
                        $"PAG-{DateTime.UtcNow.Year}-{modelo.MatriculaId:D7}",
                        periodoActivo?.Codigo ?? "2026-I",
                        modelo.TotalAPagar);

                // Limpiar sesión de selección al finalizar el pago
                HttpContext.Session.Remove("CursosSeleccionados");
                HttpContext.Session.Remove("MatriculaId");

                return RedirectToAction(nameof(Confirmacion));
            }
            catch (MatriculaException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(modelo);
            }
        }

        // GET: /Matricula/Confirmacion - Comprobante de matrícula (Página 8)
        // BUG 10 CORREGIDO: el nombre del estudiante se mostraba como el email partido.
        // Ahora se pasa el nombre real desde TempData para mostrarlo en el comprobante.
        [HttpGet]
        public IActionResult Confirmacion()
        {
            ViewBag.MetodoPago = TempData["MetodoPago"]?.ToString() ?? "TarjetaCredito";
            ViewBag.UltimosDigitos = TempData["UltimosDigitos"]?.ToString() ?? "****";
            ViewBag.TotalPagado = TempData["TotalPagado"]?.ToString() ?? "0";
            ViewBag.TotalCursos = TempData["TotalCursos"]?.ToString() ?? "0";
            // Nombre real del estudiante para el comprobante
            ViewBag.NombreEstudiante = TempData["NombreEstudiante"]?.ToString() ?? User.Identity?.Name?.Split('@')[0] ?? "Estudiante";
            return View();
        }
    }

    // ============================================================
    // Controlador de Calendario
    // ============================================================

    /// <summary>
    /// Muestra el calendario académico del estudiante.
    /// Corresponde a la Página 9 del prototipo.
    /// </summary>
    [Authorize]
    public class CalendarioController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
    }

    // -------------------------------------------------------
    // DTO para recibir la selección de cursos con sus SeccionIds
    // -------------------------------------------------------

    /// <summary>
    /// Payload del POST GuardarSeleccion: incluye el resumen de cursos
    /// para la sesión y los IDs de secciones para persistir en BD.
    /// </summary>
    public class GuardarSeleccionRequest
    {
        /// <summary>Resumen de cursos para mostrar en Verificando y Pago.</summary>
        public List<CursoEnMatricula> Cursos { get; set; } = new();

        /// <summary>IDs de SeccionCurso seleccionados para persistir en BD.</summary>
        public List<int> SeccionIds { get; set; } = new();
    }
}
