// ============================================================
// Archivo: Models/ApplicationUser.cs
// Descripción: Extensión del usuario de Identity con datos
//              específicos del sistema de matrícula universitaria.
// Principio SOLID: S - Responsabilidad única (solo datos de usuario)
// ============================================================

using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace ProyectoFinal_AcevedoJoseAndres.Models
{
    /// <summary>
    /// Usuario del sistema UniFidé que extiende la identidad de ASP.NET.
    /// Puede ser Estudiante, Docente o Administrador según su rol.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        // Nombre completo del usuario
        [Required(ErrorMessage = "El nombre completo es obligatorio.")]
        [StringLength(150, ErrorMessage = "El nombre no puede exceder 150 caracteres.")]
        [Display(Name = "Nombre Completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        // Número de identificación (cédula)
        [Required(ErrorMessage = "La identificación es obligatoria.")]
        [StringLength(20, ErrorMessage = "La identificación no puede exceder 20 caracteres.")]
        [Display(Name = "Número de Identificación")]
        public string NumeroIdentificacion { get; set; } = string.Empty;

        // Tipo de usuario para control de acceso diferenciado
        [Required]
        public TipoUsuario TipoUsuario { get; set; } = TipoUsuario.Estudiante;

        // Fecha de registro en el sistema
        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;

        // Estado activo/inactivo del usuario
        public bool EstaActivo { get; set; } = true;

        // URL de foto de perfil (opcional)
        [StringLength(500)]
        public string? FotoPerfil { get; set; }

        // Relación con el perfil de estudiante (si aplica)
        public virtual Estudiante? Estudiante { get; set; }

        // Relación con el perfil de docente (si aplica)
        public virtual Docente? Docente { get; set; }
    }

    /// <summary>
    /// Enumera los tipos de usuario disponibles en el sistema.
    /// </summary>
    public enum TipoUsuario
    {
        Estudiante = 1,
        Docente = 2,
        Administrador = 3
    }
}
