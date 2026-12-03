namespace VetCare.Models;

public class Dueno : EntidadBase
{
    private string _nombre = string.Empty;
    private string _telefono = string.Empty;
    private string _email = string.Empty;

    public string Nombre
    {
        get => _nombre;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("El nombre del dueño es obligatorio.");
            _nombre = value.Trim();
        }
    }

    public string Telefono
    {
        get => _telefono;
        set
        {
            var tel = value?.Trim() ?? string.Empty;
            if (tel.Length != 10 || !tel.All(char.IsDigit))
                throw new ArgumentException("El teléfono debe tener exactamente 10 dígitos.");
            _telefono = tel;
        }
    }

    public string Email
    {
        get => _email;
        set
        {
            var correo = value?.Trim() ?? string.Empty;
            if (correo.Length > 0 && !correo.Contains('@'))
                throw new ArgumentException("El correo electrónico no es válido.");
            _email = correo;
        }
    }

    public override string Resumen => $"{Nombre} - Tel. {Telefono}";

    public override string ToString() => Nombre;

    public override bool EsValido(out string error)
    {
        error = string.Empty;
        if (string.IsNullOrEmpty(_nombre)) error = "Falta el nombre del dueño.";
        else if (string.IsNullOrEmpty(_telefono)) error = "Falta el teléfono.";
        return error.Length == 0;
    }
}
