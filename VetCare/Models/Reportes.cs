namespace VetCare.Models;

/// Resultado del JOIN Mascotas + Duenos (+ conteo de Consultas)
public class MascotaConDueno
{
    public int IdMascota { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string Raza { get; set; } = string.Empty;
    public string Detalle { get; set; } = string.Empty;
    public string Dueno { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public int TotalConsultas { get; set; }

}

public class ConsultaDetalle
{
    public int IdConsulta { get; set; }
    public DateTime Fecha { get; set; }
    public string Motivo { get; set; } = string.Empty;
    public string Diagnostico { get; set; } = string.Empty;
    public decimal Costo { get; set; }
    public string Mascota { get; set; } = string.Empty;
    public string Especie { get; set; } = string.Empty;
    public string Dueno { get; set; } = string.Empty;
}
