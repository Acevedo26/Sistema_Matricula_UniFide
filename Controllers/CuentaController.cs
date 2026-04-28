// ============================================================
// Archivo: Controllers/CuentaController.cs
// Descripción: Controlador que gestiona autenticación de usuarios:
//              inicio de sesión, registro y cierre de sesión.
// ============================================================

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;
using ProyectoFinal_AcevedoJoseAndres.Services;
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
        // Servicios de Identity inyectados
        private readonly UserManager<ApplicationUser> _gestorUsuarios;
        private readonly SignInManager<ApplicationUser> _gestorSesion;
        private readonly RoleManager<IdentityRole> _gestorRoles;
        private readonly ICarreraServicio _servicioCarrera;
        private readonly IEstudianteRepositorio _repositorioEstudiante;
        private readonly ICorreoServicio _servicioCorreo;
        private readonly ILogger<CuentaController> _logger;

        public CuentaController(
            UserManager<ApplicationUser> gestorUsuarios,
            SignInManager<ApplicationUser> gestorSesion,
            RoleManager<IdentityRole> gestorRoles,
            ICarreraServicio servicioCarrera,
            IEstudianteRepositorio repositorioEstudiante,
            ICorreoServicio servicioCorreo,
            ILogger<CuentaController> logger)
        {
            _gestorUsuarios = gestorUsuarios;
            _gestorSesion = gestorSesion;
            _gestorRoles = gestorRoles;
            _servicioCarrera = servicioCarrera;
            _repositorioEstudiante = repositorioEstudiante;
            _servicioCorreo = servicioCorreo;
            _logger = logger;
        }

        // -------------------------------------------------------
        // GET: /Cuenta/Login
        // -------------------------------------------------------
        /// <summary>Muestra el formulario de inicio de sesión.</summary>
        [HttpGet]
        public IActionResult Login(string? urlRetorno = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                if (User.IsInRole(DbInicializador.RolAdministrador))
                    return RedirectToAction("Dashboard", "Admin");
                if (User.IsInRole(DbInicializador.RolDocente))
                    return RedirectToAction("Index", "Docente");
                return RedirectToAction("Index", "Inicio");
            }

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
                    else if (await _gestorUsuarios.IsInRoleAsync(usuario, DbInicializador.RolDocente))
                        return RedirectToAction("Index", "Docente");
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

                // Enviar correo de bienvenida con el carné asignado (HU-001)
                if (!string.IsNullOrEmpty(nuevoUsuario.Email))
                    await _servicioCorreo.EnviarBienvenidaAsync(
                        nuevoUsuario.Email, modelo.NombreCompleto, carne);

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
        // GET: /Cuenta/Recuperacion
        // -------------------------------------------------------
        /// <summary>Muestra el formulario de recuperación de contraseña (HU-003).</summary>
        [HttpGet]
        public IActionResult Recuperacion()
        {
            return View(new RecuperacionContrasenaViewModel());
        }

        // -------------------------------------------------------
        // POST: /Cuenta/Recuperacion
        // -------------------------------------------------------
        /// <summary>Procesa la solicitud de recuperación de contraseña (HU-003).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recuperacion(RecuperacionContrasenaViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            var usuario = await _gestorUsuarios.FindByEmailAsync(modelo.Email);
            
            // Nunca revelar si el correo existe (HU-003 criterio 6)
            if (usuario == null)
            {
                TempData["Mensaje"] = "Si el correo existe en el sistema, recibirá el enlace de recuperación.";
                return View(nameof(Recuperacion), modelo);
            }

            // Generar token de recuperación
            var token = await _gestorUsuarios.GeneratePasswordResetTokenAsync(usuario);

            // Construir el enlace de recuperación con el token y email codificados
            var enlace = Url.Action(
                "NuevaContrasena", "Cuenta",
                new { token = Uri.EscapeDataString(token), email = Uri.EscapeDataString(usuario.Email ?? "") },
                Request.Scheme);

            // Enviar correo con el enlace real (HU-003)
            if (!string.IsNullOrEmpty(usuario.Email) && !string.IsNullOrEmpty(enlace))
                await _servicioCorreo.EnviarRecuperacionAsync(usuario.Email, enlace);

            _logger.LogInformation("Enlace de recuperación enviado a {Email}", usuario.Email);

            TempData["Mensaje"] = "Si el correo existe en el sistema, recibirá el enlace de recuperación.";
            return View(nameof(Recuperacion), modelo);
        }

        // -------------------------------------------------------
        // GET: /Cuenta/NuevaContrasena
        // -------------------------------------------------------
        /// <summary>Muestra el formulario para establecer nueva contraseña (HU-003).</summary>
        [HttpGet]
        public IActionResult NuevaContrasena(string token)
        {
            if (string.IsNullOrEmpty(token))
                return BadRequest("Token requerido.");

            return View(new NuevaContrasenaViewModel { Token = token });
        }

        // -------------------------------------------------------
        // POST: /Cuenta/NuevaContrasena
        // -------------------------------------------------------
        /// <summary>Procesa el cambio de contraseña (HU-003).</summary>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> NuevaContrasena(NuevaContrasenaViewModel modelo)
        {
            if (!ModelState.IsValid)
                return View(modelo);

            // Buscar usuario por email incluido en el token (flujo correcto de reset)
            // El token de Identity contiene el userId codificado
            ApplicationUser? usuario = null;

            // Intentar obtener el usuario del claim si está logueado
            if (User.Identity?.IsAuthenticated == true)
                usuario = await _gestorUsuarios.GetUserAsync(HttpContext.User);

            // Si no está logueado, buscar por email enviado en el modelo
            if (usuario == null && !string.IsNullOrEmpty(modelo.Email))
                usuario = await _gestorUsuarios.FindByEmailAsync(modelo.Email);

            if (usuario == null)
            {
                ModelState.AddModelError(string.Empty, "Token inválido o expirado.");
                return View(modelo);
            }

            var resultado = await _gestorUsuarios.ResetPasswordAsync(usuario, modelo.Token, modelo.NuevaContrasena);

            if (resultado.Succeeded)
            {
                await _gestorSesion.SignOutAsync();
                _logger.LogInformation("Contraseña cambiada para {Email}", usuario.Email);
                TempData["Exito"] = "Contraseña cambiada exitosamente. Por favor inicie sesión.";
                return RedirectToAction(nameof(Login));
            }

            foreach (var error in resultado.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            return View(modelo);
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
