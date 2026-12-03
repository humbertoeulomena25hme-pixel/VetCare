namespace VetCare.Models;
public class Gato : Mascota
{
    private static readonly string[] Opciones = { "Interior", "Exterior" };

    public bool EsDeInterior { get; set; } = true;

    public override string Especie => "Gato";
    public override string EtiquetaDetalle => "Hábitat";
    public override string[] OpcionesDetalle => Opciones;

    public override string Detalle
    {
        get => EsDeInterior ? "Interior" : "Exterior";
        set
        {
            if (!Opciones.Contains(value))
                throw new ArgumentException("Hábitat inválido (Interior o Exterior).");
            EsDeInterior = value == "Interior";
        }
    }
    public override decimal CalcularCostoConsulta() => EsDeInterior ? 280m : 330m;

    public override string ObtenerRecomendacion()
        => base.ObtenerRecomendacion() + (EsDeInterior
            ? " Cepillado semanal y control de bolas de pelo."
            : " Vacuna contra leucemia felina y revisar heridas por peleas.");
}
