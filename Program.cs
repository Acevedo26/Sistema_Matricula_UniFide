// ============================================================
// Archivo: Program.cs
// Descripción: Punto de entrada del sistema UniFidé.
//              Configura los servicios, la base de datos,
//              la autenticación.
// Autor: Jose Andres Acevedo Fallas
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Data;
using ProyectoFinal_AcevedoJoseAndres.Interfaces;
using ProyectoFinal_AcevedoJoseAndres.Models;
using ProyectoFinal_AcevedoJoseAndres.Repositories;
using ProyectoFinal_AcevedoJoseAndres.Services;

var builder = WebApplication.CreateBuilder(args);

// -------------------------------------------------------
// Configuración del contexto de base de datos
// Se usa SQL Server con la cadena de conexión del appsettings
// -------------------------------------------------------
builder.Services.AddDbContext<ApplicationDbContext>(opciones =>
    opciones.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// -------------------------------------------------------
// Configuración de ASP.NET Identity para autenticación
// Permite gestionar usuarios, roles y contraseñas
// -------------------------------------------------------
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(opciones =>
{
    // Políticas de contraseña
    opciones.Password.RequireDigit = true;
    opciones.Password.RequiredLength = 8;
    opciones.Password.RequireNonAlphanumeric = true;
    opciones.Password.RequireUppercase = true;

    // Política de bloqueo de cuenta tras intentos fallidos
    opciones.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
    opciones.Lockout.MaxFailedAccessAttempts = 5;

    // El correo electrónico debe ser único
    opciones.User.RequireUniqueEmail = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// -------------------------------------------------------
// Configuración de la cookie de autenticación
// -------------------------------------------------------
builder.Services.ConfigureApplicationCookie(opciones =>
{
    opciones.LoginPath = "/Cuenta/Login";
    opciones.LogoutPath = "/Cuenta/Logout";
    opciones.AccessDeniedPath = "/Cuenta/AccesoDenegado";
    opciones.ExpireTimeSpan = TimeSpan.FromHours(2);
    opciones.SlidingExpiration = true;
});

// -------------------------------------------------------
// Registro de repositorios
// Se registran las interfaces y sus implementaciones concretas
// -------------------------------------------------------
builder.Services.AddScoped<ICarreraRepositorio, CarreraRepositorio>();
builder.Services.AddScoped<ICursoRepositorio, CursoRepositorio>();
builder.Services.AddScoped<IEstudianteRepositorio, EstudianteRepositorio>();
builder.Services.AddScoped<IDocenteRepositorio, DocenteRepositorio>();
builder.Services.AddScoped<IMatriculaRepositorio, MatriculaRepositorio>();

// -------------------------------------------------------
// Registro de servicios de negocio
// -------------------------------------------------------
builder.Services.AddScoped<ICarreraServicio, CarreraServicio>();
builder.Services.AddScoped<ICursoServicio, CursoServicio>();
builder.Services.AddScoped<IMatriculaServicio, MatriculaServicio>();
builder.Services.AddScoped<IValidacionMatriculaRepositorio, ValidacionMatriculaServicio>();

// Registrar controladores con vistas Razor
builder.Services.AddControllersWithViews();

// Habilitar sesiones (necesario para persistir selección de cursos)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(opciones =>
{
    opciones.IdleTimeout = TimeSpan.FromMinutes(30);
    opciones.Cookie.HttpOnly = true;
    opciones.Cookie.IsEssential = true;
});

// Registrar ReporteServicio
builder.Services.AddScoped<ProyectoFinal_AcevedoJoseAndres.Services.ReporteServicio>();

// Registrar servicio de correo electrónico (SMTP configurado en appsettings.json → sección "Correo")
builder.Services.AddScoped<ProyectoFinal_AcevedoJoseAndres.Services.ICorreoServicio,
                           ProyectoFinal_AcevedoJoseAndres.Services.CorreoServicio>();

var app = builder.Build();

// -------------------------------------------------------
// Pipeline de middleware
// -------------------------------------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Inicio/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// BUG 1 CORREGIDO: UseSession() debe ir ANTES de UseAuthentication y UseAuthorization.
// Si va después, HttpContext.Session es null cuando los controladores de matrícula
// intentan leer/escribir la sesión (GuardarSeleccion, Pago, Verificando).
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// -------------------------------------------------------
// Configuración de rutas
// -------------------------------------------------------
app.MapControllerRoute(
    name: "areaAdmin",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "predeterminada",
    pattern: "{controller=Cuenta}/{action=Login}/{id?}");

// -------------------------------------------------------
// Inicialización de la base de datos con datos de prueba
// -------------------------------------------------------
using (var scope = app.Services.CreateScope())
{
    var servicios = scope.ServiceProvider;
    try
    {
        var contexto = servicios.GetRequiredService<ApplicationDbContext>();
        var gestorUsuarios = servicios.GetRequiredService<UserManager<ApplicationUser>>();
        var gestorRoles = servicios.GetRequiredService<RoleManager<IdentityRole>>();

        // Aplicar migraciones pendientes
        await contexto.Database.MigrateAsync();

        // Inicializar datos semilla
        await DbInicializador.InicializarAsync(contexto, gestorUsuarios, gestorRoles);
    }
    catch (Exception ex)
    {
        var logger = servicios.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "Ocurrió un error al inicializar la base de datos.");
    }
}

app.Run();
