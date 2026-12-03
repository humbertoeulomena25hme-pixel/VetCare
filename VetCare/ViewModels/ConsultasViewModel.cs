using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Windows.Input;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.ViewModels;

public class ConsultasViewModel : BaseViewModel
{
    private readonly ConsultaRepositorio _repoConsultas;
    private readonly MascotaRepositorio _repoMascotas;

    public ObservableCollection<ConsultaDetalle> Consultas { get; } = new();
    public ObservableCollection<Mascota> Mascotas { get; } = new();

    private ConsultaDetalle? _seleccionado;
    public ConsultaDetalle? Seleccionado
    {
        get => _seleccionado;
        set => SetProperty(ref _seleccionado, value);
    }

    private bool _mostrarFormulario;
    public bool MostrarFormulario
    {
        get => _mostrarFormulario;
        set
        {
            if (SetProperty(ref _mostrarFormulario, value))
                OnPropertyChanged(nameof(MostrarLista));
        }
    }

    public bool MostrarLista => !MostrarFormulario;

    private bool _esNueva = true;
    public bool EsNueva
    {
        get => _esNueva;
        set => SetProperty(ref _esNueva, value);
    }

    private Mascota? _mascotaSeleccionada;
    public Mascota? MascotaSeleccionada
    {
        get => _mascotaSeleccionada;
        set
        {
            if (SetProperty(ref _mascotaSeleccionada, value))
            {
                Costo = value?.CalcularCostoConsulta() ?? 0;
                Recomendacion = value?.ObtenerRecomendacion() ?? string.Empty;
            }
        }
    }

    private DateTime _fecha = DateTime.Today;
    public DateTime Fecha
    {
        get => _fecha;
        set => SetProperty(ref _fecha, value);
    }

    private string _motivo = string.Empty;
    public string Motivo
    {
        get => _motivo;
        set => SetProperty(ref _motivo, value);
    }

    private string _diagnostico = string.Empty;
    public string Diagnostico
    {
        get => _diagnostico;
        set => SetProperty(ref _diagnostico, value);
    }

    private decimal _costo;
    public decimal Costo
    {
        get => _costo;
        set => SetProperty(ref _costo, value);
    }

    private string _recomendacion = string.Empty;
    public string Recomendacion
    {
        get => _recomendacion;
        set => SetProperty(ref _recomendacion, value);
    }

    private int _idConsulta;

    public ICommand CargarCommand { get; }
    public ICommand AgregarCommand { get; }
    public ICommand EditarCommand { get; }
    public ICommand EliminarCommand { get; }
    public ICommand GuardarCommand { get; }
    public ICommand LimpiarCommand { get; }

    public ConsultasViewModel(
        ConsultaRepositorio repoConsultas,
        MascotaRepositorio repoMascotas)
    {
        _repoConsultas = repoConsultas;
        _repoMascotas = repoMascotas;

        CargarCommand = new Command(async () =>
            await EjecutarSeguroAsync(CargarAsync));

        AgregarCommand = new Command(async () =>
            await EjecutarSeguroAsync(AgregarAsync));

        EditarCommand = new Command(async () =>
            await EjecutarSeguroAsync(EditarAsync));

        EliminarCommand = new Command(async () =>
            await EjecutarSeguroAsync(EliminarAsync));

        GuardarCommand = new Command(async () =>
            await EjecutarSeguroAsync(GuardarAsync));

        LimpiarCommand = new Command(Limpiar);
    }

    // lee
    private async Task CargarAsync()
    {
        Limpiar();

        Mascotas.Recargar(
            await _repoMascotas.ObtenerTodosAsync());

        Consultas.Recargar(
            await _repoConsultas.ObtenerHistorialAsync());
    }

    // Mostrar formulario para una nueva consulta
    private async Task AgregarAsync()
    {
        Limpiar();

        if (Mascotas.Count == 0)
        {
            await AlertaAsync("Aviso",
                "Primero debes registrar una mascota.");
            return;
        }

        MostrarFormulario = true;
    }

    // Recuperar datos para editar
    private async Task EditarAsync()
    {
        if (Seleccionado is null)
        {
            await AlertaAsync("Aviso",
                "Selecciona una consulta.");
            return;
        }

        var consulta = await _repoConsultas
            .ObtenerPorIdAsync(Seleccionado.IdConsulta);

        if (consulta is null)
        {
            await AlertaAsync("Aviso",
                "La consulta ya no existe.");
            return;
        }

        _idConsulta = consulta.Id;
        EsNueva = false;

        MascotaSeleccionada = Mascotas.FirstOrDefault(
            m => m.Id == consulta.IdMascota);

        Fecha = consulta.Fecha;
        Motivo = consulta.Motivo;
        Diagnostico = consulta.Diagnostico;
        Costo = consulta.Costo;

        MostrarFormulario = true;
    }

    // Crear y actualizar
    private async Task GuardarAsync()
    {
        if (MascotaSeleccionada is null)
        {
            await AlertaAsync("Aviso",
                "Selecciona una mascota.");
            return;
        }

        var consulta = new Consulta
        {
            Id = _idConsulta,
            IdMascota = MascotaSeleccionada.Id,
            Fecha = Fecha,
            Motivo = Motivo,
            Diagnostico = Diagnostico?.Trim() ?? string.Empty,
            Costo = Costo
        };

        if (!consulta.EsValido(out var error))
        {
            await AlertaAsync("Dato inválido", error);
            return;
        }

        if (EsNueva)
            await _repoConsultas.InsertarAsync(consulta);
        else
            await _repoConsultas.ActualizarAsync(consulta);

        await CargarAsync();

        await AlertaAsync("Listo",
            "La consulta se guardó correctamente.");
    }

    // Elminiar
    private async Task EliminarAsync()
    {
        if (Seleccionado is null)
        {
            await AlertaAsync("Aviso",
                "Selecciona una consulta.");
            return;
        }

        int id = Seleccionado.IdConsulta;

        if (!await ConfirmarAsync("Eliminar",
            $"¿Eliminar la consulta de {Seleccionado.Mascota}?"))
            return;

        await _repoConsultas.EliminarAsync(id);

        await CargarAsync();
    }

    // Limpiar y ocultar formulario
    private void Limpiar()
    {
        Seleccionado = null;
        MascotaSeleccionada = null;
        _idConsulta = 0;
        EsNueva = true;
        Fecha = DateTime.Today;
        Motivo = string.Empty;
        Diagnostico = string.Empty;
        Costo = 0;
        Recomendacion = string.Empty;
        MostrarFormulario = false;
    }
}