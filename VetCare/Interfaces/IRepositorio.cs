using VetCare.Models;

namespace VetCare.Interfaces;

/// interface 3
public interface IRepositorio<T> where T : EntidadBase
{
    Task<List<T>> ObtenerTodosAsync();
    Task<T?> ObtenerPorIdAsync(int id);
    Task<int> InsertarAsync(T entidad);
    Task ActualizarAsync(T entidad);
    Task EliminarAsync(int id);
}
