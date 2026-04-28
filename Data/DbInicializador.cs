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
                await contexto.SaveChangesAsync();
            }

            // Insertar periodo académico activo si no existe
            if (!await contexto.PeriodosAcademicos.AnyAsync())
            {
                await InsertarPeriodoAcademicoActual(contexto);
                await contexto.SaveChangesAsync();
            }

            // Insertar docente de prueba si no existe
            if (!await contexto.Docentes.AnyAsync())
            {
                await InsertarDocentePruebaAsync(gestorUsuarios, contexto);
                await contexto.SaveChangesAsync();
            }

            // Insertar cursos y secciones de prueba si no existen
            if (!await contexto.Cursos.AnyAsync())
            {
                await InsertarCursosYSeccionesAsync(contexto);
                await contexto.SaveChangesAsync();
            }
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

        /// <summary>
        /// Crea un usuario docente de prueba y su perfil Docente en BD.
        /// </summary>
        private static async Task InsertarDocentePruebaAsync(
            UserManager<ApplicationUser> gestorUsuarios,
            ApplicationDbContext contexto)
        {
            const string emailDocente = "docente@unifide.edu.cr";
            if (await gestorUsuarios.FindByEmailAsync(emailDocente) != null) return;

            var usuarioDocente = new ApplicationUser
            {
                UserName = emailDocente,
                Email = emailDocente,
                NombreCompleto = "Dr. Carlos Mejía",
                NumeroIdentificacion = "200020002",
                TipoUsuario = TipoUsuario.Docente,
                EmailConfirmed = true,
                EstaActivo = true
            };

            var resultado = await gestorUsuarios.CreateAsync(usuarioDocente, "Docente@12345!");
            if (!resultado.Succeeded) return;

            await gestorUsuarios.AddToRoleAsync(usuarioDocente, RolDocente);

            var perfilDocente = new Docente
            {
                ApplicationUserId = usuarioDocente.Id,
                GradoAcademico = "Doctorado en Ciencias de la Computación",
                Especializacion = "Ingeniería de Software y Bases de Datos",
                TipoContratacion = TipoContratacion.TiempoCompleto,
                FechaIngreso = new DateTime(2020, 1, 15),
                EstaActivo = true
            };

            await contexto.Docentes.AddAsync(perfilDocente);
        }

        /// <summary>
        /// Inserta cursos reales para cada carrera y crea secciones con horario
        /// vinculadas al periodo activo y al docente de prueba.
        /// </summary>
        private static async Task InsertarCursosYSeccionesAsync(ApplicationDbContext contexto)
        {
            // Obtener entidades necesarias
            var carreras = await contexto.Carreras.ToListAsync();
            var periodo = await contexto.PeriodosAcademicos.FirstOrDefaultAsync(p => p.EsActivo);
            var docente = await contexto.Docentes.FirstOrDefaultAsync();

            if (periodo == null || docente == null || !carreras.Any()) return;

            var carreraISC = carreras.FirstOrDefault(c => c.Codigo == "ISC");
            var carreraADM = carreras.FirstOrDefault(c => c.Codigo == "ADM");
            var carreraDIG = carreras.FirstOrDefault(c => c.Codigo == "DIG");

            var cursos = new List<Curso>();

            // --- Cursos de Ingeniería en Sistemas ---
            if (carreraISC != null)
            {
                cursos.AddRange(new[]
                {
                    new Curso { Codigo="ISC-101", Nombre="Fundamentos de Programación",
                        Descripcion="Introducción a la lógica de programación y algoritmos.",
                        Creditos=4, HorasSemanales=5, SemestreRecomendado=1,
                        Precio=55000, CarreraId=carreraISC.Id, EstaActivo=true },
                    new Curso { Codigo="ISC-102", Nombre="Matemática Discreta",
                        Descripcion="Lógica proposicional, conjuntos, grafos y combinatoria.",
                        Creditos=3, HorasSemanales=4, SemestreRecomendado=1,
                        Precio=45000, CarreraId=carreraISC.Id, EstaActivo=true },
                    new Curso { Codigo="ISC-201", Nombre="Estructuras de Datos",
                        Descripcion="Listas, pilas, colas, árboles y grafos en la práctica.",
                        Creditos=4, HorasSemanales=5, SemestreRecomendado=2,
                        Precio=55000, CarreraId=carreraISC.Id, EstaActivo=true },
                    new Curso { Codigo="ISC-202", Nombre="Bases de Datos I",
                        Descripcion="Diseño relacional, SQL y normalización.",
                        Creditos=4, HorasSemanales=5, SemestreRecomendado=2,
                        Precio=55000, CarreraId=carreraISC.Id, EstaActivo=true },
                    new Curso { Codigo="ISC-301", Nombre="Ingeniería de Software",
                        Descripcion="Metodologías ágiles, patrones de diseño y arquitectura.",
                        Creditos=4, HorasSemanales=5, SemestreRecomendado=3,
                        Precio=60000, CarreraId=carreraISC.Id, EstaActivo=true },
                    new Curso { Codigo="ISC-302", Nombre="Redes de Computadoras",
                        Descripcion="Protocolos TCP/IP, configuración de redes y seguridad.",
                        Creditos=3, HorasSemanales=4, SemestreRecomendado=3,
                        Precio=50000, CarreraId=carreraISC.Id, EstaActivo=true },
                });
            }

            // --- Cursos de Administración ---
            if (carreraADM != null)
            {
                cursos.AddRange(new[]
                {
                    new Curso { Codigo="ADM-101", Nombre="Introducción a la Administración",
                        Descripcion="Principios básicos de gestión empresarial.",
                        Creditos=3, HorasSemanales=4, SemestreRecomendado=1,
                        Precio=42000, CarreraId=carreraADM.Id, EstaActivo=true },
                    new Curso { Codigo="ADM-102", Nombre="Contabilidad General",
                        Descripcion="Principios contables, estados financieros y registros.",
                        Creditos=4, HorasSemanales=5, SemestreRecomendado=1,
                        Precio=50000, CarreraId=carreraADM.Id, EstaActivo=true },
                    new Curso { Codigo="ADM-201", Nombre="Mercadeo y Ventas",
                        Descripcion="Estrategias de marketing digital y ventas modernas.",
                        Creditos=3, HorasSemanales=4, SemestreRecomendado=2,
                        Precio=45000, CarreraId=carreraADM.Id, EstaActivo=true },
                });
            }

            // --- Cursos de Diseño Gráfico ---
            if (carreraDIG != null)
            {
                cursos.AddRange(new[]
                {
                    new Curso { Codigo="DIG-101", Nombre="Fundamentos del Diseño",
                        Descripcion="Teoría del color, tipografía y composición visual.",
                        Creditos=3, HorasSemanales=4, SemestreRecomendado=1,
                        Precio=48000, CarreraId=carreraDIG.Id, EstaActivo=true },
                    new Curso { Codigo="DIG-102", Nombre="Ilustración Digital",
                        Descripcion="Técnicas de ilustración con herramientas digitales.",
                        Creditos=3, HorasSemanales=4, SemestreRecomendado=1,
                        Precio=48000, CarreraId=carreraDIG.Id, EstaActivo=true },
                });
            }

            await contexto.Cursos.AddRangeAsync(cursos);
            await contexto.SaveChangesAsync();

            // Crear una sección por cada curso en el periodo activo
            var secciones = new List<SeccionCurso>();
            var horaBase = new TimeSpan(8, 0, 0);
            var diasOpciones = new[] { "Lun/Mie", "Mar/Jue", "Lun/Mie/Vie", "Mar/Jue/Vie" };
            int idx = 0;

            foreach (var curso in cursos)
            {
                var horaInicio = horaBase.Add(TimeSpan.FromHours(idx % 4 * 2));
                secciones.Add(new SeccionCurso
                {
                    CursoId = curso.Id,
                    NumeroSeccion = "01",
                    Dias = diasOpciones[idx % diasOpciones.Length],
                    HoraInicio = horaInicio,
                    HoraFin = horaInicio.Add(TimeSpan.FromHours(2)),
                    Aula = $"Aula {100 + idx}",
                    CupoMaximo = 30,
                    CuposDisponibles = 30,
                    Modalidad = ModalidadCarrera.Presencial,
                    EstaActiva = true,
                    DocenteId = docente.Id,
                    PeriodoAcademicoId = periodo.Id
                });
                idx++;
            }

            await contexto.SeccionesCursos.AddRangeAsync(secciones);
        }
    }
}
