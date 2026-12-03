using System.Collections.ObjectModel;
using System.Windows.Input;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.ViewModels;

public class DuenosViewModel : BaseViewModel
{
    private readonly DuenoRepositorio _repo;

    public ObservableCollection<Dueno> Duenos { get; } = new();

    private Dueno? _seleccionado;

    public Dueno? Seleccionado
    {
        get => _seleccionado;
        set
        {
            if (!SetProperty(ref _seleccionado, value)) return;

            Nombre = value?.Nombre ?? string.Empty;
            Telefono = value?.Telefono ?? string.Empty;
            Email = value?.Email ?? string.Empty;

            OnPropertyChanged(nameof(HaySeleccion));
            OnPropertyChanged(nameof(TituloFormulario));
        }
    }

    private string _nombre = string.Empty;
    public string Nombre
    {
        get => _nombre;
        set => SetProperty(ref _nombre, value);
    }

    private string _telefono = string.Empty;
    public string Telefono
    {
        get => _telefono;
        set => SetProperty(ref _telefono, value);
    }

    private string _email = string.Empty;
    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    // Control de visibilidad del formulario

    private bool _mostrarFormulario;

    public bool MostrarFormulario
    {
        get => _mostrarFormulario;
        set
        {
            if (SetProperty(ref _mostrarFormulario, value))
            {
                OnPropertyChanged(nameof(MostrarLista));
            }
        }
    }

    public bool MostrarLista => !MostrarFormulario;

    public bool HaySeleccion => Seleccionado is not null;

    public string TituloFormulario =>
        HaySeleccion ? "Editar propietario" : "Nuevo propietario";

    public ICommand CargarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand LimpiarCommand { get; }
    public ICommand AgregarCommand { get; }
    public ICommand EditarCommand { get; }

    public DuenosViewModel(DuenoRepositorio repo)
    {
        _repo = repo;

        CargarCommand = new Command(
            async () => await EjecutarSeguroAsync(CargarAsync));

        GuardarCommand = new Command(
            async () => await EjecutarSeguroAsync(GuardarAsync));

        EliminarCommand = new Command(
            async () => await EjecutarSeguroAsync(EliminarAsync));

        AgregarCommand = new Command(() =>
        {
            LimpiarFormulario();
            MostrarFormulario = true;
        });

        EditarCommand = new Command(async () =>
        {
            if (Seleccionado is null)
            {
                await AlertaAsync("Aviso",
                    "Selecciona un propietario.");
                return;
            }

            MostrarFormulario = true;
        });

        LimpiarCommand = new Command(() =>
        {
            LimpiarFormulario();
            MostrarFormulario = false;
        });
    }

    private void LimpiarFormulario()
    {
        Seleccionado = null;
        Nombre = string.Empty;
        Telefono = string.Empty;
        Email = string.Empty;
    }

    // leer

    private async Task CargarAsync()
    {
        Duenos.Recargar(await _repo.ObtenerTodosAsync());
    }

    // }crear y actualizar

    private async Task GuardarAsync()
    {
        var dueno = new Dueno
        {
            Id = Seleccionado?.Id ?? 0,
            Nombre = Nombre,
            Telefono = Telefono,
            Email = Email
        };

        if (!dueno.EsValido(out var error))
        {
            await AlertaAsync("Dato inválido", error);
            return;
        }

        if (dueno.EsNuevo)
            await _repo.InsertarAsync(dueno);
        else
            await _repo.ActualizarAsync(dueno);

        LimpiarFormulario();
        MostrarFormulario = false;

        await CargarAsync();

        await AlertaAsync("Listo",
            "Propietario guardado correctamente.");
    }

    // eliminar

    private async Task EliminarAsync()
    {
        if (Seleccionado is null)
        {
            await AlertaAsync("Aviso",
                "Selecciona un propietario.");
            return;
        }

        bool ok = await ConfirmarAsync("Eliminar",
            $"¿Eliminar a {Seleccionado.Nombre}? También se borrarán sus mascotas y consultas.");

        if (!ok) return;

        await _repo.EliminarAsync(Seleccionado.Id);

        LimpiarFormulario();
        MostrarFormulario = false;

        await CargarAsync();
    }
}