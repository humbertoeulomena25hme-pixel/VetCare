using Microsoft.Data.SqlClient;
using VetCare.Interfaces;
using VetCare.Models;

namespace VetCare.Services;

/// Clase genérica con restricción where
public abstract class RepositorioBase<T> : IRepositorio<T> where T : EntidadBase
{
    protected abstract string Tabla { get; }
    protected abstract string ColumnaId { get; }

    protected abstract T Mapear(SqlDataReader lector);

    public abstract Task<int> InsertarAsync(T entidad);
    public abstract Task ActualizarAsync(T entidad);

    // -leer y eliminar comunes

    public virtual Task<List<T>> ObtenerTodosAsync()
        => ConsultarAsync($"SELECT * FROM {Tabla} ORDER BY {ColumnaId}", Mapear);

    public async Task<T?> ObtenerPorIdAsync(int id)
    {
        var lista = await ConsultarAsync($"SELECT * FROM {Tabla} WHERE {ColumnaId} = @id",
                                         Mapear, P("@id", id));
        return lista.FirstOrDefault();
    }

    public Task EliminarAsync(int id)
        => EjecutarAsync($"DELETE FROM {Tabla} WHERE {ColumnaId} = @id", P("@id", id));

    protected static SqlConnection CrearConexion() => new(Configuracion.CadenaConexion);

    protected static SqlParameter P(string nombre, object? valor)
        => new(nombre, valor ?? DBNull.Value);

    /// MÉTODO GENÉRICO: ejecuta un SELECT y mapea cada fila a TResultado.
 
    protected static async Task<List<TResultado>> ConsultarAsync<TResultado>(
        string sql, Func<SqlDataReader, TResultado> mapeo, params SqlParameter[] parametros)
    {
        var lista = new List<TResultado>();
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        await using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            lista.Add(mapeo(lector));
        return lista;
    }

    protected static async Task<int> EjecutarAsync(string sql, params SqlParameter[] parametros)
    {
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        return await comando.ExecuteNonQueryAsync();
    }

    // Ejecuta un INSERT que termina con SELECT SCOPE_IDENTITY() y devuelve el nuevo Id
    protected static async Task<int> InsertarYObtenerIdAsync(string sql, params SqlParameter[] parametros)
    {
        await using var conexion = CrearConexion();
        await conexion.OpenAsync();
        await using var comando = new SqlCommand(sql, conexion);
        comando.Parameters.AddRange(parametros);
        var resultado = await comando.ExecuteScalarAsync();
        return Convert.ToInt32(resultado);
    }

    protected static string Texto(SqlDataReader r, string columna)
    {
        int i = r.GetOrdinal(columna);
        return r.IsDBNull(i) ? string.Empty : r.GetString(i);
    }
}
