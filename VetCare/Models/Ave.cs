namespace VetCare.Models;

public class Ave : Mascota
{
    private static readonly string[] Opciones = { "Vuela", "No vuela" };
    public bool PuedeVolar { get; set; } = true;
    public override string Especie => "Ave";
    public override string EtiquetaDetalle => "Vuelo";
    public override string[] OpcionesDetalle => Opciones;
    public override string Detalle
    {
        get => PuedeVolar ? "Vuela" : "No vuela";
        set
        {
            if (!Opciones.Contains(value))
                throw new ArgumentException("Opción inválida (Vuela o No vuela).");
            PuedeVolar = value == "Vuela";
        }
    }
    public override decimal CalcularCostoConsulta() => 380m;
    public override string ObtenerRecomendacion()
        => "Revisión con especialista en exóticos cada 6 meses." + (PuedeVolar
            ? " Supervisar los vuelos dentro de casa."
            : " Jaula amplia con perchas a baja altura.");
}