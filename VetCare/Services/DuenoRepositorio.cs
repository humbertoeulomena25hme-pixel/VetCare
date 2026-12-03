using Microsoft.Data.SqlClient;
using VetCare.Models;

namespace VetCare.Services;

public class DuenoRepositorio : RepositorioBase<Dueno>
{
    protected override string Tabla => "Duenos";
    protected override string ColumnaId => "IdDueno";

    protected override Dueno Mapear(SqlDataReader r) => new()
    {
        Id = r.GetInt32(r.GetOrdinal("IdDueno")),
        Nombre = Texto(r, "Nombre"),
        Telefono = Texto(r, "Telefono"),
        Email = Texto(r, "Email")
    };

    public override Task<List<Dueno>> ObtenerTodosAsync()
        => ConsultarAsync("SELECT * FROM Duenos ORDER BY Nombre", Mapear);

    public override Task<int> InsertarAsync(Dueno d)
        => InsertarYObtenerIdAsync(
            @"INSERT INTO Duenos (Nombre, Telefono, Email) VALUES (@nombre, @tel, @email);
              SELECT CAST(SCOPE_IDENTITY() AS INT);",
            P("@nombre", d.Nombre), P("@tel", d.Telefono),
            P("@email", string.IsNullOrEmpty(d.Email) ? null : d.Email));

    public override Task ActualizarAsync(Dueno d)
        => EjecutarAsync(
            @"UPDATE Duenos SET Nombre = @nombre, Telefono = @tel, Email = @email
              WHERE IdDueno = @id",
            P("@nombre", d.Nombre), P("@tel", d.Telefono),
            P("@email", string.IsNullOrEmpty(d.Email) ? null : d.Email), P("@id", d.Id));
}
