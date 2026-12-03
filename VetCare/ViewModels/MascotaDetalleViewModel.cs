using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.ViewModels;

public class MascotaDetalleViewModel : BaseViewModel, IQueryAttributable
{
    private readonly MascotaRepositorio _repoMascotas;
    private readonly DuenoRepositorio _repoDuenos;

    private Mascota? _mascota;

    public ObservableCollection<Dueno> Duenos { get; } = new();

    public string[] Especies => Mascota.Especies;

    // Propiedades del formulario

    private string _titulo = "Nueva mascota";
    public string Titulo
    {
        get => _titulo;
        set => SetProperty(ref _titulo, value);
    }

    private bool _esNueva = true;
    public bool EsNueva
    {
        get => _esNueva;
        set
        {
            if (SetProperty(ref _esNueva, value))
                OnPropertyChanged(nameof(EsExistente));
        }
    }

    public bool EsExistente => !EsNueva;

    private string _especie = "Perro";
    public string EspecieSeleccionada
    {
        get => _especie;
        set
        {
            if (value is null || !SetProperty(ref _especie, value))
                return;

            var muestra = Mascota.Crear(value);

            EtiquetaDetalle = muestra.EtiquetaDetalle;
            OpcionesDetalle = muestra.OpcionesDetalle;
            DetalleSeleccionado = muestra.Detalle;
        }
    }

    private string _etiquetaDetalle = "Tamaño";
    public string EtiquetaDetalle
    {
        get => _etiquetaDetalle;
        set => SetProperty(ref _etiquetaDetalle, value);
    }

    private string[] _opcionesDetalle =
        Mascota.Crear("Perro").OpcionesDetalle;

    public string[] OpcionesDetalle
    {
        get => _opcionesDetalle;
        set => SetProperty(ref _opcionesDetalle, value);
    }

    private string _detalle = "Mediano";
    public string DetalleSeleccionado
    {
        get => _detalle;
        set => SetProperty(ref _detalle, value);
    }

    private string _nombre = string.Empty;
    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    private string _raza = string.Empty;
    public string Raza
    {
        get => _raza;
        set => SetProperty(ref _raza, value);
    }

    private string _peso = string.Empty;
    public string Peso
    {
        get => _peso;
        set => SetProperty(ref _peso, value);
    }

    private DateTime _fechaNacimiento =
        DateTime.Today.AddYears(-1);

    public DateTime FechaNacimiento
    {
        get => _fechaNacimiento;
        set => SetProperty(ref _fechaNacimiento, value);
    }

    private Dueno? _dueno;
    public Dueno? DuenoSeleccionado
    {
        get => _dueno;
        set => SetProperty(ref _dueno, value);
    }

    // Comandos

    public ICommand GuardarCommand { get; }
    public ICommand EliminarCommand { get; }

    public MascotaDetalleViewModel(
        MascotaRepositorio repoMascotas,
        DuenoRepositorio repoDuenos)
    {
        _repoMascotas = repoMascotas;
        _repoDuenos = repoDuenos;

        GuardarCommand = new Command(async () =>
            await EjecutarSeguroAsync(GuardarAsync));

        EliminarCommand = new Command(async () =>
            await EjecutarSeguroAsync(EliminarAsync));
    }

    // Navegación Shell con parámetros

    public void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        int id = query.TryGetValue("id", out var valor)
            ? Convert.ToInt32(valor)
            : 0;

        _ = EjecutarSeguroAsync(() => CargarAsync(id));
    }

    // leer

    private async Task CargarAsync(int id)
    {
        Duenos.Recargar(
            await _repoDuenos.ObtenerTodosAsync());

        if (id == 0)
        {
            EsNueva = true;
            Titulo = "Nueva mascota";
            return;
        }

        _mascota = await _repoMascotas.ObtenerPorIdAsync(id)
            ?? throw new InvalidOperationException(
                "La mascota ya no existe.");

        EsNueva = false;
        Titulo = _mascota.Nombre;
        EspecieSeleccionada = _mascota.Especie;
        DetalleSeleccionado = _mascota.Detalle;
        Nombre = _mascota.Nombre;
        Raza = _mascota.Raza;

        Peso = _mascota.Peso.ToString(
            CultureInfo.InvariantCulture);

        FechaNacimiento = _mascota.FechaNacimiento;

        DuenoSeleccionado = Duenos.FirstOrDefault(
            d => d.Id == _mascota.IdDueno);
    }

    // crear y actualizar

    private async Task GuardarAsync()
    {
        if (!decimal.TryParse(
            (Peso ?? string.Empty).Replace(',', '.'),
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var peso))
        {
            throw new ArgumentException(
                "El peso debe ser un número, por ejemplo 12.5");
        }

        var m = Mascota.Crear(EspecieSeleccionada);

        m.Id = _mascota?.Id ?? 0;
        m.IdDueno = DuenoSeleccionado?.Id ?? 0;
        m.Nombre = Nombre;
        m.Raza = Raza?.Trim() ?? string.Empty;
        m.Peso = peso;
        m.FechaNacimiento = FechaNacimiento;
        m.Detalle = DetalleSeleccionado;

        if (!m.EsValido(out var error))
        {
            await AlertaAsync("Dato inválido", error);
            return;
        }

        if (m.EsNuevo)
            m.Id = await _repoMascotas.InsertarAsync(m);
        else
            await _repoMascotas.ActualizarAsync(m);

        _mascota = m;
        EsNueva = false;
        Titulo = m.Nombre;

        await AlertaAsync(
            "Listo",
            $"{m.Nombre} se guardó correctamente.");

        await Shell.Current.GoToAsync("..");
    }

    // eliminar

    private async Task EliminarAsync()
    {
        if (_mascota is null)
            return;

        if (!await ConfirmarAsync(
            "Eliminar",
            $"¿Eliminar a {_mascota.Nombre} y todas sus consultas?"))
        {
            return;
        }

        await _repoMascotas.EliminarAsync(_mascota.Id);

        await Shell.Current.GoToAsync("..");
    }
}