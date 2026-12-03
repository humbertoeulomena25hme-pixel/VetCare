using System.Collections.ObjectModel;
using System.Windows.Input;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.ViewModels;

public class MascotasViewModel : BaseViewModel
{
    private readonly MascotaRepositorio _repo;

    public ObservableCollection<MascotaConDueno> Mascotas { get; } = new();

    private string _filtro = string.Empty;
    public string Filtro
    {
        get => _filtro;
        set => SetProperty(ref _filtro, value);
    }

    private MascotaConDueno? _seleccionado;
    public MascotaConDueno? Seleccionado
    {
        get => _seleccionado;
        set => SetProperty(ref _seleccionado, value);
    }

    public ICommand CargarCommand { get; }
    public ICommand NuevaCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }

    public MascotasViewModel(MascotaRepositorio repo)
    {
        _repo = repo;

        CargarCommand = new Command(async () =>
            await EjecutarSeguroAsync(CargarAsync));

        NuevaCommand = new Command(async () =>
            await Shell.Current.GoToAsync("detalle?id=0"));

        EditarCommand = new Command(async () =>
            await EjecutarSeguroAsync(EditarAsync));

        EliminarCommand = new Command(async () =>
            await EjecutarSeguroAsync(EliminarAsync));
    }

    // leer - Consulta JOIN
    private async Task CargarAsync()
    {
        Seleccionado = null;

        Mascotas.Recargar(
            await _repo.ObtenerConDuenoAsync(Filtro ?? string.Empty));
    }

    // Abrir formulario para editar
    private async Task EditarAsync()
    {
        if (Seleccionado is null)
        {
            await AlertaAsync("Aviso",
                "Selecciona una mascota.");
            return;
        }

        await Shell.Current.GoToAsync(
            $"detalle?id={Seleccionado.IdMascota}");
    }

    // eliminar
    private async Task EliminarAsync()
    {
        if (Seleccionado is null)
        {
            await AlertaAsync("Aviso",
                "Selecciona una mascota.");
            return;
        }

        int id = Seleccionado.IdMascota;
        string nombre = Seleccionado.Nombre;

        if (!await ConfirmarAsync("Eliminar",
            $"¿Eliminar a {nombre} y todas sus consultas?"))
        {
            return;
        }

        await _repo.EliminarAsync(id);

        await CargarAsync();

        await AlertaAsync("Listo",
            "La mascota se eliminó correctamente.");
    }
}