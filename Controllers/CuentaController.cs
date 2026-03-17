// ============================================================
// Archivo: Controllers/CuentaController.cs
// Descripción: Controlador que gestiona autenticación de usuarios:
//              inicio de sesión, registro y cierre de sesión.
// Principio SOLID: S - Solo maneja autenticación
//                  D - Depende de UserManager e interfaces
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
    /// Gestiona el flujo de autenticación del sistema UniFidé.
    /// Maneja login, registro y logout para todos los tipos de usuario.
    /// </summary>
    [AllowAnonymous]
    public class CuentaController : Controller
    {
        // Servicios de Identity inyectados (Principio D)
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly SignInManager<ApplicationUser> _gestorSesion;
        private readonly RoleManager<IdentityRole> _gestorRoles;
        private readonly ICarreraServicio _servicioCarrera;
        private readonly IEstudianteRepositorio _repositorioEstudiante;
        private readonly ILogger<CuentaController> _logger;

        public CuentaController(
            UserManager<ApplicationUser> gestorUsuarios,
            SignInManager<ApplicationUser> gestorSesion,
            RoleManager<IdentityRole> gestorRoles,
            ICarreraServicio servicioCarrera,
            IEstudianteRepositorio repositorioEstudiante,
            ILogger<CuentaController> logger)
        {
            _gestorUsuarios = gestorUsuarios;
            _gestorSesion = gestorSesion;
            _gestorRoles = gestorRoles;
            _servicioCarrera = servicioCarrera;
            _repositorioEstudiante = repositorioEstudiante;
            _logger = logger;
        }

        // -------------------------------------------------------
        // GET: /Cuenta/Login
        // -------------------------------------------------------
        /// <summary>Muestra el formulario de inicio de sesión.</summary>
        [HttpGet]
        public IActionResult Login(string? urlRetorno = null)
        {
            // Si ya está autenticado, redirigir al dashboard
            if (User.Identity?.IsAuthenticated == true)
                return RedirectToAction("Index", "Inicio");

            var modelo = new LoginViewModel { UrlRetorno = urlRetorno };
            return View(modelo);
        }

        // -------------------------------------------------------
        // POST: /Cuenta/Login
        // -------------------------------------------------------
        /// <summary>Procesa el intento de inicio de sesión.</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            // Intentar iniciar sesión con las credenciales proporcionadas
            var resultado = await _gestorSesion.PasswordSignInAsync(
                modelo.Email,
                modelo.Contrasena,
                modelo.RecordarSesion,
                lockoutOnFailure: true); // Bloquear tras intentos fallidos

            if (resultado.Succeeded)
            {
                _logger.LogInformation("Usuario {Email} inició sesión exitosamente.", modelo.Email);

                // Obtener el usuario para determinar el rol y redirigir
                var usuario = await _gestorUsuarios.FindByEmailAsync(modelo.Email);
                if (usuario != null)
                {
                    if (await _gestorUsuarios.IsInRoleAsync(usuario, DbInicializador.RolAdministrador))
                        return RedirectToAction("Dashboard", "Admin");
                    else
                        return RedirectToLocal(modelo.UrlRetorno);
                }
            }

            if (resultado.IsLockedOut)
            {
                _logger.LogWarning("Cuenta {Email} bloqueada por intentos fallidos.", modelo.Email);
                ModelState.AddModelError(string.Empty,
                    "Su cuenta ha sido bloqueada temporalmente por múltiples intentos fallidos. " +
                    "Intente nuevamente en 15 minutos.");
                return View(modelo);
            }

            // Mensaje genérico (no revelar si el correo existe o no - HU-002)
            ModelState.AddModelError(string.Empty,
                "Las credenciales ingresadas no son válidas. Por favor verifique su correo y contraseña.");

            return View(modelo);
        }

        // -------------------------------------------------------
        // GET: /Cuenta/Registro
        // -------------------------------------------------------
        /// <summary>Muestra el formulario de registro de nuevo estudiante.</summary>
        [HttpGet]
        public async Task<IActionResult> Registro()
        {
            var carrerasActivas = await _servicioCarrera.ObtenerActivasAsync();

            var modelo = new RegistroViewModel
            {
                CarrerasDisponibles = carrerasActivas.ToList()
            };

            return View(modelo);
        }

        // -------------------------------------------------------
        // POST: /Cuenta/Registro
        // -------------------------------------------------------
        /// <summary>Procesa el registro de un nuevo estudiante (HU-001).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Registro(RegistroViewModel modelo)
        {
            if (!ModelState.IsValid)
            {
                // Recargar carreras para el dropdown
                modelo.CarrerasDisponibles = (await _servicioCarrera.ObtenerActivasAsync()).ToList();
                return View(modelo);
            }

            // Crear el usuario de Identity
            var nuevoUsuario = new ApplicationUser
            {
                UserName = modelo.Email,
                Email = modelo.Email,
                NombreCompleto = modelo.NombreCompleto,
                NumeroIdentificacion = modelo.NumeroIdentificacion,
                TipoUsuario = TipoUsuario.Estudiante,
                EmailConfirmed = true // En producción enviar correo de confirmación
            };

            var resultado = await _gestorUsuarios.CreateAsync(nuevoUsuario, modelo.Contrasena);

            if (resultado.Succeeded)
            {
                // Asignar rol de estudiante
                await _gestorUsuarios.AddToRoleAsync(nuevoUsuario, DbInicializador.RolEstudiante);

                // Generar número de carné automático
                var carne = $"EST-{DateTime.UtcNow.Year}-{new Random().Next(10000, 99999)}";

                // Crear perfil de estudiante vinculado al usuario
                var perfil = new Estudiante
                {
                    ApplicationUserId = nuevoUsuario.Id,
                    CarreraId = modelo.CarreraId,
                    Carne = carne,
                    SemestreActual = 1,
                    Estado = EstadoEstudiante.Activo,
                    FechaIngreso = DateTime.UtcNow
                };

                await _repositorioEstudiante.AgregarAsync(perfil);

                _logger.LogInformation("Nuevo estudiante registrado: {Email} con carné {Carne}",
                    modelo.Email, carne);

                // Iniciar sesión automáticamente tras el registro
                await _gestorSesion.SignInAsync(nuevoUsuario, isPersistent: false);

                TempData["RegistroExitoso"] = $"¡Bienvenido/a {modelo.NombreCompleto}! " +
                    $"Tu carné es: {carne}";

                return RedirectToAction("Index", "Inicio");
            }

            // Mostrar errores de Identity (contraseña débil, email duplicado, etc.)
            foreach (var error in resultado.Errors)
            {
                // Traducir mensajes de error comunes
                var mensajeError = TraducirErrorIdentity(error.Code, error.Description);
                ModelState.AddModelError(string.Empty, mensajeError);
            }

            modelo.CarrerasDisponibles = (await _servicioCarrera.ObtenerActivasAsync()).ToList();
            return View(modelo);
        }

        // -------------------------------------------------------
        // POST: /Cuenta/Logout
        // -------------------------------------------------------
        /// <summary>Cierra la sesión del usuario actual.</summary>
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var nombreUsuario = User.Identity?.Name;
            await _gestorSesion.SignOutAsync();
            _logger.LogInformation("Usuario {Usuario} cerró sesión.", nombreUsuario);
            return RedirectToAction("Login");
        }

        // -------------------------------------------------------
        // GET: /Cuenta/AccesoDenegado
        // -------------------------------------------------------
        /// <summary>Muestra la página de acceso denegado.</summary>
        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        // -------------------------------------------------------
        // Métodos privados auxiliares
        // -------------------------------------------------------

        /// <summary>Redirige a la URL local o al dashboard por defecto.</summary>
        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Inicio");
        }

        /// <summary>Traduce los mensajes de error de Identity al español.</summary>
        private static string TraducirErrorIdentity(string codigo, string descripcionOriginal)
        {
            return codigo switch
            {
                "DuplicateEmail" => "El correo electrónico ingresado ya está registrado en el sistema.",
                "DuplicateUserName" => "Este nombre de usuario ya está en uso.",
                "PasswordTooShort" => "La contraseña debe tener al menos 8 caracteres.",
                "PasswordRequiresDigit" => "La contraseña debe contener al menos un número.",
                "PasswordRequiresUpper" => "La contraseña debe contener al menos una letra mayúscula.",
                "PasswordRequiresNonAlphanumeric" => "La contraseña debe contener al menos un carácter especial (!@#$...).",
                _ => descripcionOriginal
            };
        }
    }
}
