// ============================================================
// Archivo: Data/DbInicializador.cs
// Descripción: Crea los roles, usuarios iniciales y datos de prueba
//              para el sistema UniFidé al iniciarse por primera vez.
// ============================================================

using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using ProyectoFinal_AcevedoJoseAndres.Models;

namespace ProyectoFinal_AcevedoJoseAndres.Data
{
    /// <summary>
    /// Inicializa la base de datos con datos de prueba y configuración inicial.
    /// </summary>
    public static class DbInicializador
    {
        // Nombres de los roles del sistema
        public const string RolAdministrador = "Administrador";
        public const string RolEstudiante = "Estudiante";
        public const string RolDocente = "Docente";

        /// <summary>
        /// Método principal de inicialización. Se llama al arrancar la aplicación.
        /// </summary>
        public static async Task InicializarAsync(
            ApplicationDbContext contexto,
            UserManager<ApplicationUser> gestorUsuarios,
            RoleManager<IdentityRole> gestorRoles)
        {
            // Crear los roles del sistema si no existen
            await CrearRolesAsync(gestorRoles);

            // Crear el usuario administrador por defecto
            await CrearAdministradorPorDefectoAsync(gestorUsuarios);

            // Insertar datos semilla de carreras si la tabla está vacía
            if (!await contexto.Carreras.AnyAsync())
            {
                await InsertarCarrerasIniciales(contexto);
            }

            // Insertar periodo académico activo si no existe
            if (!await contexto.PeriodosAcademicos.AnyAsync())
            {
                await InsertarPeriodoAcademicoActual(contexto);
            }

            await contexto.SaveChangesAsync();
        }

        // -------------------------------------------------------
        // Métodos privados de inicialización
        // -------------------------------------------------------

        /// <summary>Crea los tres roles fundamentales del sistema.</summary>
        private static async Task CrearRolesAsync(RoleManager<IdentityRole> gestorRoles)
        {
            string[] roles = { RolAdministrador, RolEstudiante, RolDocente };

            foreach (var rol in roles)
            {
                if (!await gestorRoles.RoleExistsAsync(rol))
                {
                    await gestorRoles.CreateAsync(new IdentityRole(rol));
                }
            }
        }

        /// <summary>Crea el usuario administrador por defecto si no existe.</summary>
        private static async Task CrearAdministradorPorDefectoAsync(UserManager<ApplicationUser> gestorUsuarios)
        {
            const string emailAdmin = "admin@unifide.edu.cr";

            if (await gestorUsuarios.FindByEmailAsync(emailAdmin) == null)
            {
                var administrador = new ApplicationUser
                {
                    UserName = emailAdmin,
                    Email = emailAdmin,
                    NombreCompleto = "Ana Rodríguez",
                    NumeroIdentificacion = "100010001",
                    TipoUsuario = TipoUsuario.Administrador,
                    EmailConfirmed = true,
                    EstaActivo = true
                };

                // Contraseña segura para el administrador (debe cambiarse en producción)
                var resultado = await gestorUsuarios.CreateAsync(administrador, "Admin@12345!");

                if (resultado.Succeeded)
                {
                    await gestorUsuarios.AddToRoleAsync(administrador, RolAdministrador);
                }
            }
        }

        /// <summary>Inserta las carreras universitarias de prueba.</summary>
        private static async Task InsertarCarrerasIniciales(ApplicationDbContext contexto)
        {
            var carreras = new List<Carrera>
            {
                new Carrera
                {
                    Codigo = "ISC",
                    Nombre = "Ingeniería en Sistemas Computacionales",
                    Descripcion = "Carrera enfocada en el desarrollo de software, redes y sistemas de información.",
                    DuracionSemestres = 8,
                    CreditosTotales = 180,
                    Modalidad = ModalidadCarrera.Presencial,
                    AreaConocimiento = "Ingeniería",
                    EstaActiva = true,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "Sistema"
                },
                new Carrera
                {
                    Codigo = "ADM",
                    Nombre = "Administración de Empresas",
                    Descripcion = "Formación integral en gestión empresarial, finanzas y mercadeo.",
                    DuracionSemestres = 8,
                    CreditosTotales = 160,
                    Modalidad = ModalidadCarrera.Hibrida,
                    AreaConocimiento = "Negocios",
                    EstaActiva = true,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "Sistema"
                },
                new Carrera
                {
                    Codigo = "DIG",
                    Nombre = "Diseño Gráfico Digital",
                    Descripcion = "Especialización en diseño visual, UX/UI y medios digitales.",
                    DuracionSemestres = 6,
                    CreditosTotales = 120,
                    Modalidad = ModalidadCarrera.Presencial,
                    AreaConocimiento = "Arte y Diseño",
                    EstaActiva = true,
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "Sistema"
                },
                new Carrera
                {
                    Codigo = "CON",
                    Nombre = "Contaduría Pública",
                    Descripcion = "Formación en contabilidad, auditoría y finanzas corporativas.",
                    DuracionSemestres = 8,
                    CreditosTotales = 165,
                    Modalidad = ModalidadCarrera.Presencial,
                    AreaConocimiento = "Finanzas",
                    EstaActiva = false, // Carrera inactiva para pruebas
                    FechaCreacion = DateTime.UtcNow,
                    CreadoPor = "Sistema"
                }
            };

            await contexto.Carreras.AddRangeAsync(carreras);
        }

        /// <summary>Inserta el periodo académico actual.</summary>
        private static async Task InsertarPeriodoAcademicoActual(ApplicationDbContext contexto)
        {
            var periodoActual = new PeriodoAcademico
            {
                Codigo = "2026-I",
                Nombre = "I Cuatrimestre 2026",
                Anio = 2026,
                Tipo = TipoPeriodo.Regular,
                FechaInicioClases = new DateTime(2026, 1, 20),
                FechaFinClases = new DateTime(2026, 5, 30),
                FechaInicioMatricula = new DateTime(2026, 1, 5),
                FechaFinMatricula = new DateTime(2026, 1, 17),
                FechaFinAjustes = new DateTime(2026, 3, 15),
                EsActivo = true
            };

            await contexto.PeriodosAcademicos.AddAsync(periodoActual);
        }
    }
}
