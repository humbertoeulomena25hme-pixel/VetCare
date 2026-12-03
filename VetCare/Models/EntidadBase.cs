using VetCare.Interfaces;

namespace VetCare.Models;

/// Clase abstracta 1
public abstract class EntidadBase : IValidable
{
    private int _id; // campo privado (encapsulamiento)

    public int Id
    {
        get => _id;
        set
        {
            if (value < 0)
                throw new ArgumentException("El Id no puede ser negativo.");
            _id = value;
        }
    }

    public bool EsNuevo => Id == 0;

    public abstract string Resumen { get; }

    public abstract bool EsValido(out string error);
}
