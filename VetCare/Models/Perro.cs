namespace VetCare.Models;
public class Perro : Mascota
{
    private static readonly string[] Tamanos = { "Chico", "Mediano", "Grande" };
    private string _tamano = "Mediano";

    public string Tamano
    {
        get => _tamano;
        set
        {
            if (!Tamanos.Contains(value))
                throw new ArgumentException("Tamaño inválido (Chico, Mediano o Grande).");
            _tamano = value;
        }
    }
    public override string Especie => "Perro";
    public override string EtiquetaDetalle => "Tamaño";
    public override string[] OpcionesDetalle => Tamanos;
    public override string Detalle { get => Tamano; set => Tamano = value; }

    public override decimal CalcularCostoConsulta() => Tamano switch
    {
        "Chico" => 300m,
        "Mediano" => 350m,
        _ => 420m
    };
    public override string ObtenerRecomendacion()
        => base.ObtenerRecomendacion() +
           $" Paseos diarios de {(Tamano == "Grande" ? 60 : 30)} minutos y desparasitación cada 3 meses.";
}