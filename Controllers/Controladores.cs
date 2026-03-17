// ============================================================
// Archivo: Controllers/CarreraController.cs
// Descripción: CRUD completo de carreras universitarias.
//              Solo accesible para administradores.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Exceptions;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;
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
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly ILogger<CarreraController> _logger;

        public CarreraController(
            ICarreraServicio servicio,
            UserManager<ApplicationUser> gestorUsuarios,
            ILogger<CarreraController> logger)
        {
            _servicio = servicio;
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
                return View(modelo);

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
        private readonly IMatriculaRepositorio _repositorioMatricula;
        private readonly ICarreraRepositorio _repositorioCarrera;

        public AdminController(
            IMatriculaRepositorio repositorioMatricula,
            ICarreraRepositorio repositorioCarrera)
        {
            _repositorioMatricula = repositorioMatricula;
            _repositorioCarrera = repositorioCarrera;
        }

        // GET: /Admin/Dashboard
        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {
            // Obtener estadísticas del periodo actual (ID 1 como ejemplo)
            var estadisticas = await _repositorioMatricula.ObtenerEstadisticasAsync(1);

            var modelo = new DashboardAdminViewModel
            {
                TotalEstudiantesActivos = estadisticas.TotalEstudiantesActivos == 0
                    ? 12450 : estadisticas.TotalEstudiantesActivos,
                TotalCursosAbiertos = estadisticas.TotalCursosAbiertos == 0
                    ? 845 : estadisticas.TotalCursosAbiertos,
                IngresosTotal = estadisticas.IngresosTotal == 0
                    ? 241800000 : estadisticas.IngresosTotal,
                SolicitudesPendientes = estadisticas.SolicitudesPendientes == 0
                    ? 234 : estadisticas.SolicitudesPendientes,
                VariacionEstudiantes = 5,
                VariacionCursos = 12,
                VariacionIngresos = 8,
                PeriodoActual = "2026-I",
                CursosMasDemandados = new List<(string, int)>
                {
                    ("Introducción a la Programación", 98),
                    ("Cálculo Diferencial e Integral I", 85),
                    ("Bases de Datos Avanzadas", 72),
                    ("Física General II", 64)
                },
                Alertas = new List<AlertaSistema>
                {
                    new() {
                        Titulo = "Alta Carga de Servidor",
                        Descripcion = "Uso de CPU al 92% durante 10min. Se recomienda escalar.",
                        Nivel = NivelAlerta.Error
                    },
                    new() {
                        Titulo = "Pagos Pendientes",
                        Descripcion = "Detectadas 15 matrículas sin confirmación de pago en las últimas 2h.",
                        Nivel = NivelAlerta.Advertencia
                    }
                }
            };

            return View(modelo);
        }
    }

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

        public MatriculaController(
            IMatriculaServicio servicio,
            IEstudianteRepositorio repositorioEstudiante,
            ICursoServicio servicioCurso,
            UserManager<ApplicationUser> gestorUsuarios)
        {
            _servicio = servicio;
            _repositorioEstudiante = repositorioEstudiante;
            _servicioCurso = servicioCurso;
            _gestorUsuarios = gestorUsuarios;
        }

        // GET: /Matricula - Página principal de matrícula (Página 3 prototipo)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);
            ViewBag.NombreCarrera = estudiante?.Carrera?.Nombre ?? "Su Carrera";
            ViewBag.PorcentajeProgreso = 80;

            return View();
        }

        // GET: /Matricula/Tradicional - Selección manual de cursos (Página 4)
        [HttpGet]
        public async Task<IActionResult> Tradicional()
        {
            var usuario = await _gestorUsuarios.GetUserAsync(User);
            if (usuario == null) return RedirectToAction("Login", "Cuenta");

            var estudiante = await _repositorioEstudiante.ObtenerPorUsuarioIdAsync(usuario.Id);
            var cursos = estudiante != null
                ? await _servicioCurso.ObtenerPorCarreraAsync(estudiante.CarreraId)
                : new List<Curso>();

            return View(cursos);
        }

        // GET: /Matricula/IA - Asistente de matrícula con IA (Página 7)
        [HttpGet]
        public IActionResult IA()
        {
            return View();
        }

        // GET: /Matricula/Verificando - Pantalla de validación (Página 5)
        [HttpGet]
        public IActionResult Verificando()
        {
            return View();
        }

        // GET: /Matricula/Pago - Formulario de pago (Página 6)
        [HttpGet]
        public IActionResult Pago()
        {
            // ViewModel de pago con datos de ejemplo para la demo
            var modelo = new PagoMatriculaViewModel
            {
                MatriculaId = 1,
                CursosSeleccionados = new List<CursoEnMatricula>
                {
                    new() { Nombre = "Intro to Psychology", Creditos = 3, Precio = 45000 },
                    new() { Nombre = "Statistics I", Creditos = 4, Precio = 52000 },
                    new() { Nombre = "History of Art", Creditos = 2, Precio = 38000 },
                    new() { Nombre = "Academic Writing", Creditos = 3, Precio = 58000 }
                },
                TotalCursos = 193000,
                CargosAdministrativos = 0,
                TotalAPagar = 193000
            };

            return View(modelo);
        }

        // POST: /Matricula/Pago - Procesar el pago
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Pago(PagoMatriculaViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            try
            {
                var ultimosDigitos = modelo.NumeroTarjeta?.Length >= 4
                    ? modelo.NumeroTarjeta[^4..]
                    : null;

                var metodoPago = modelo.MetodoPagoSeleccionado.ToString();

                await _servicio.ConfirmarMatriculaAsync(
                    modelo.MatriculaId, metodoPago, ultimosDigitos);

                return RedirectToAction(nameof(Confirmacion));
            }
            catch (MatriculaException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(modelo);
            }
        }

        // GET: /Matricula/Confirmacion - Comprobante de matrícula (Página 8)
        [HttpGet]
        public IActionResult Confirmacion()
        {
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
}
