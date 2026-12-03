namespace VetCare.Models;

public class Consulta : EntidadBase
{
    private string _motivo = string.Empty;
    private decimal _costo;

    public int IdMascota { get; set; }
    public DateTime Fecha { get; set; } = DateTime.Now;
    public string Diagnostico { get; set; } = string.Empty;

    public string Motivo
    {
        get => _motivo;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El motivo de la consulta es obligatorio.");
            _motivo = value.Trim();
        }
    }

    public decimal Costo
    {
        get => _costo;
        set
        {
            if (value < 0)
                throw new ArgumentException("El costo no puede ser negativo.");
            _costo = value;
        }
    }

    public override string Resumen => $"{Fecha:dd/MM/yyyy} - {Motivo} ({Costo:C})";

    public override bool EsValido(out string error)
    {
        error = string.Empty;
        if (IdMascota <= 0) error = "La consulta debe pertenecer a una mascota.";
        else if (string.IsNullOrEmpty(_motivo)) error = "Falta el motivo.";
        return error.Length == 0;
    }
}
