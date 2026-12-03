using VetCare.Interfaces;

namespace VetCare.Models;

/// Clase abstracta 2
public abstract class Mascota : EntidadBase, ICalculableCosto
{
    public static readonly string[] Especies = { "Perro", "Gato", "Ave" };

    private string _nombre = string.Empty;
    private decimal _peso;
    private DateTime _fechaNacimiento = DateTime.Today;

    public int IdDueno { get; set; }

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre de la mascota es obligatorio.");
            _nombre = value.Trim();
        }
    }

    public string Raza { get; set; } = string.Empty;

    public decimal Peso
    {
        get => _peso;
        set
        {
            if (value <= 0 || value > 200)
                throw new ArgumentException("El peso debe ser mayor a 0 y menor a 200 kg.");
            _peso = value;
        }
    }

    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set
        {
            if (value.Date > DateTime.Today)
                throw new ArgumentException("La fecha de nacimiento no puede ser futura.");
            _fechaNacimiento = value.Date;
        }
    }

    public int Edad
    {
        get
        {
            int edad = DateTime.Today.Year - FechaNacimiento.Year;
            if (FechaNacimiento.Date > DateTime.Today.AddYears(-edad)) edad--;
            return Math.Max(edad, 0);
        }
    }

    // ---- Miembros abstractos: cada clase derivada los implementa ----
    public abstract string Especie { get; }
    public abstract string EtiquetaDetalle { get; }     
    public abstract string[] OpcionesDetalle { get; }    
    public abstract string Detalle { get; set; }         // dato propio guardado en BD
    public abstract decimal CalcularCostoConsulta();

    // ---- Miembro virtual: las hijas lo pueden sobrescribir ----
    public virtual string ObtenerRecomendacion()
        => "Revisión general una vez al año y vacunas al día.";

    public override string Resumen => $"{Nombre} ({Especie}, {Edad} años)";

    public override bool EsValido(out string error)
    {
        error = string.Empty;
        if (string.IsNullOrEmpty(_nombre)) error = "Falta el nombre de la mascota.";
        else if (IdDueno <= 0) error = "Selecciona un dueño.";
        else if (_peso <= 0) error = "Captura el peso.";
        return error.Length == 0;
    }

    public static Mascota Crear(string especie) => especie switch
    {
        "Perro" => new Perro(),
        "Gato" => new Gato(),
        "Ave" => new Ave(),
        _ => throw new ArgumentException($"Especie desconocida: {especie}")
    };
}
