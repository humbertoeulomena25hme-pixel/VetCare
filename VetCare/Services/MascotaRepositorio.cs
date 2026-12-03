using Microsoft.Data.SqlClient;
using VetCare.Models;

namespace VetCare.Services;

public class MascotaRepositorio : RepositorioBase<Mascota>
{
    protected override string Tabla => "Mascotas";
    protected override string ColumnaId => "IdMascota";

    protected override Mascota Mapear(SqlDataReader r)
    {
        // La fábrica crea un Perro, Gato o Ave según la columna Especie
        var m = Mascota.Crear(Texto(r, "Especie"));
        m.Id = r.GetInt32(r.GetOrdinal("IdMascota"));
        m.IdDueno = r.GetInt32(r.GetOrdinal("IdDueno"));
        m.Nombre = Texto(r, "Nombre");
        m.Raza = Texto(r, "Raza");
        m.FechaNacimiento = r.GetDateTime(r.GetOrdinal("FechaNacimiento"));
        m.Peso = r.GetDecimal(r.GetOrdinal("Peso"));
        m.Detalle = Texto(r, "Detalle");
        return m;
    }

    public override Task<int> InsertarAsync(Mascota m)
        => InsertarYObtenerIdAsync(
            @"INSERT INTO Mascotas (IdDueno, Nombre, Especie, Raza, FechaNacimiento, Peso, Detalle)
              VALUES (@dueno, @nombre, @especie, @raza, @fecha, @peso, @detalle);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            Parametros(m));

    public override Task ActualizarAsync(Mascota m)
        => EjecutarAsync(
            @"UPDATE Mascotas SET IdDueno = @dueno, Nombre = @nombre, Especie = @especie,
                     Raza = @raza, FechaNacimiento = @fecha, Peso = @peso, Detalle = @detalle
              WHERE IdMascota = @id",
            [.. Parametros(m), P("@id", m.Id)]);

    private static SqlParameter[] Parametros(Mascota m) =>
    [
        P("@dueno", m.IdDueno), P("@nombre", m.Nombre), P("@especie", m.Especie),
        P("@raza", m.Raza), P("@fecha", m.FechaNacimiento), P("@peso", m.Peso),
        P("@detalle", m.Detalle)
    ];

    /// consulta join 1
    public Task<List<MascotaConDueno>> ObtenerConDuenoAsync(string filtro)
        => ConsultarAsync(
            @"SELECT m.IdMascota, m.Nombre, m.Especie, m.Raza, m.Detalle,
                     d.Nombre AS Dueno, d.Telefono, COUNT(c.IdConsulta) AS TotalConsultas
              FROM Mascotas m
              INNER JOIN Duenos d    ON m.IdDueno = d.IdDueno
              LEFT  JOIN Consultas c ON c.IdMascota = m.IdMascota
              WHERE m.Nombre LIKE @filtro OR d.Nombre LIKE @filtro
              GROUP BY m.IdMascota, m.Nombre, m.Especie, m.Raza, m.Detalle, d.Nombre, d.Telefono
              ORDER BY m.Nombre",
            r => new MascotaConDueno
            {
                IdMascota = r.GetInt32(r.GetOrdinal("IdMascota")),
                Nombre = Texto(r, "Nombre"),
                Especie = Texto(r, "Especie"),
                Raza = Texto(r, "Raza"),
                Detalle = Texto(r, "Detalle"),
                Dueno = Texto(r, "Dueno"),
                Telefono = Texto(r, "Telefono"),
                TotalConsultas = r.GetInt32(r.GetOrdinal("TotalConsultas"))
            },
            P("@filtro", $"%{filtro.Trim()}%"));
}
