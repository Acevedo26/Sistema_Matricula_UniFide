// ============================================================
// Archivo: Interfaces/IRepositorio.cs
// Descripción: Interfaz base genérica para operaciones CRUD.
//              Principio SOLID: I - Segregación de interfaces
//                              D - Inversión de dependencias
// ============================================================

namespace ProyectoFinal_AcevedoJoseAndres.Interfaces
{
    /// <summary>
    /// Contrato base para todas las operaciones de repositorio.
    /// Utiliza genéricos para máxima reutilización.
    /// </summary>
    /// <typeparam name="T">Tipo de entidad que maneja el repositorio.</typeparam>
    public interface IRepositorio<T> where T : class
    {
        /// <summary>Obtiene todos los registros de la entidad.</summary>
        Task<IEnumerable<T>> ObtenerTodosAsync();

        /// <summary>Obtiene un registro por su identificador único.</summary>
        Task<T?> ObtenerPorIdAsync(int id);

        /// <summary>Agrega un nuevo registro a la base de datos.</summary>
        Task<T> AgregarAsync(T entidad);

        /// <summary>Actualiza un registro existente en la base de datos.</summary>
        Task<T> ActualizarAsync(T entidad);

        /// <summary>Elimina un registro por su identificador.</summary>
        Task EliminarAsync(int id);

        /// <summary>Verifica si existe un registro con el identificador dado.</summary>
        Task<bool> ExisteAsync(int id);
    }
}
