using Microsoft.Data.SqlClient;
using VetCare.Models;

namespace VetCare.Services;

public class ConsultaRepositorio : RepositorioBase<Consulta>
{
    protected override string Tabla => "Consultas";
    protected override string ColumnaId => "IdConsulta";

    protected override Consulta Mapear(SqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("IdConsulta")),
        IdMascota = r.GetInt32(r.GetOrdinal("IdMascota")),
        Fecha = r.GetDateTime(r.GetOrdinal("Fecha")),
        Motivo = Texto(r, "Motivo"),
        Diagnostico = Texto(r, "Diagnostico"),
        Costo = r.GetDecimal(r.GetOrdinal("Costo"))
    };

    public Task<List<Consulta>> ObtenerPorMascotaAsync(int idMascota)
        => ConsultarAsync("SELECT * FROM Consultas WHERE IdMascota = @id ORDER BY Fecha DESC",
                          Mapear, P("@id", idMascota));

    public override Task<int> InsertarAsync(Consulta c)
        => InsertarYObtenerIdAsync(
            @"INSERT INTO Consultas (IdMascota, Fecha, Motivo, Diagnostico, Costo)
              VALUES (@mascota, @fecha, @motivo, @diag, @costo);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            P("@mascota", c.IdMascota), P("@fecha", c.Fecha), P("@motivo", c.Motivo),
            P("@diag", c.Diagnostico), P("@costo", c.Costo));

    public override Task ActualizarAsync(Consulta c)
        => EjecutarAsync(
            @"UPDATE Consultas SET Fecha = @fecha, Motivo = @motivo, Diagnostico = @diag, Costo = @costo
              WHERE IdConsulta = @id",
            P("@fecha", c.Fecha), P("@motivo", c.Motivo), P("@diag", c.Diagnostico),
            P("@costo", c.Costo), P("@id", c.Id));

    /// consulta join 2
    public Task<List<ConsultaDetalle>> ObtenerHistorialAsync()
        => ConsultarAsync(
            @"SELECT c.IdConsulta, c.Fecha, c.Motivo, c.Diagnostico, c.Costo,
                     m.Nombre AS Mascota, m.Especie, d.Nombre AS Dueno
              FROM Consultas c
              INNER JOIN Mascotas m ON c.IdMascota = m.IdMascota
              INNER JOIN Duenos d   ON m.IdDueno = d.IdDueno
              ORDER BY c.Fecha DESC",
            r => new ConsultaDetalle
            {
                IdConsulta = r.GetInt32(r.GetOrdinal("IdConsulta")),
                Fecha = r.GetDateTime(r.GetOrdinal("Fecha")),
                Motivo = Texto(r, "Motivo"),
                Diagnostico = Texto(r, "Diagnostico"),
                Costo = r.GetDecimal(r.GetOrdinal("Costo")),
                Mascota = Texto(r, "Mascota"),
                Especie = Texto(r, "Especie"),
                Dueno = Texto(r, "Dueno")
            });
}
