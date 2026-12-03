using System.Collections.ObjectModel;
using System.Windows.Input;
using VetCare.Models;
using VetCare.Services;

namespace VetCare.ViewModels;


// Pantalla de reportes


public class ReportesViewModel : BaseViewModel
{
    private readonly MascotaRepositorio _repoMascotas;
    private readonly ConsultaRepositorio _repoConsultas;

    private CancellationTokenSource? _cts;
    private readonly object _candado = new();  // protege el diccionario compartido
    private int _procesadas;                    // contador compartido (Interlocked)

    public ObservableCollection<ConsultaDetalle> Historial { get; } = new();
    public ObservableCollection<string> Resultados { get; } = new();

    private double _progreso;
    public double Progreso { get => _progreso; set => SetProperty(ref _progreso, value); }

    private string _estado = "Presiona \"Generar\" para calcular las estadísticas.";
    public string Estado { get => _estado; set => SetProperty(ref _estado, value); }

    private bool _procesando;
    public bool Procesando
    {
        get => _procesando;
        set { if (SetProperty(ref _procesando, value)) OnPropertyChanged(nameof(NoProcesando)); }
    }
    public bool NoProcesando => !Procesando;

    public ICommand CargarHistorialCommand { get; }
    public ICommand GenerarCommand { get; }
    public ICommand CancelarCommand { get; }

    public ReportesViewModel(MascotaRepositorio repoMascotas, ConsultaRepositorio repoConsultas)
    {
        _repoMascotas = repoMascotas;
        _repoConsultas = repoConsultas;

        CargarHistorialCommand = new Command(async () => await EjecutarSeguroAsync(
            async () => Historial.Recargar(await _repoConsultas.ObtenerHistorialAsync())));
        GenerarCommand = new Command(async () => await GenerarAsync());
        CancelarCommand = new Command(() => _cts?.Cancel());
    }

    private async Task GenerarAsync()
    {
        if (Procesando) return;

        _cts = new CancellationTokenSource();
        Procesando = true;
        Progreso = 0;
        Resultados.Clear();

        // Se crea en el hilo de la UI, por eso sus reportes llegan a la UI
        IProgress<double> progreso = new Progress<double>(valor => Progreso = valor);

        try
        {
            Estado = "Leyendo mascotas de la base de datos...";
            List<Mascota> mascotas = await _repoMascotas.ObtenerTodosAsync();
            if (mascotas.Count == 0)
            {
                Estado = "No hay mascotas registradas.";
                return;
            }

            var token = _cts.Token;
            // Operación larga en un hilo de fondo: la interfaz NO se congela
            var totales = await Task.Run(() => CalcularEstadisticas(mascotas, progreso, token), token);

            foreach (var (especie, datos) in totales.OrderBy(t => t.Key))
                Resultados.Add($"{especie}: {datos.Cantidad} mascota(s) · ingreso estimado por consulta {datos.Total:C}");

            Estado = $"Reporte terminado: {mascotas.Count} mascotas analizadas.";
        }
        catch (OperationCanceledException)
        {
            Estado = "Reporte cancelado por el usuario.";
        }
        catch (Exception ex)
        {
            Estado = "Error: " + ex.Message;
        }
        finally
        {
            Procesando = false;
            _cts?.Dispose();
            _cts = null;
        }
    }

    //Se ejecuta en hilos de fondo (Task.Run + Parallel.ForEach)
    private Dictionary<string, (int Cantidad, decimal Total)> CalcularEstadisticas(
        List<Mascota> mascotas, IProgress<double> progreso, CancellationToken token)
    {
        var totales = new Dictionary<string, (int Cantidad, decimal Total)>();
        _procesadas = 0;

        var opciones = new ParallelOptions { CancellationToken = token, MaxDegreeOfParallelism = 2 };

        Parallel.ForEach(mascotas, opciones, mascota =>
        {
            // Simula un análisis pesado del expediente (≈0.8 s), se interrumpe si se cancela
            if (token.WaitHandle.WaitOne(800)) return;

            // Polimorfismo desde una colección del tipo base List<Mascota>
            decimal costo = mascota.CalcularCostoConsulta();

            // lock: varios hilos escriben en el mismo diccionario
            lock (_candado)
            {
                totales.TryGetValue(mascota.Especie, out var actual);
                totales[mascota.Especie] = (actual.Cantidad + 1, actual.Total + costo);
            }

            // Interlocked: incremento atómico del contador compartido
            int hechas = Interlocked.Increment(ref _procesadas);
            progreso.Report((double)hechas / mascotas.Count);

            // MainThread: actualizar la interfaz desde un hilo de fondo
            MainThread.BeginInvokeOnMainThread(() =>
                Estado = $"Procesando {mascota.Nombre} ({mascota.Especie})... {hechas}/{mascotas.Count}");
        });

        token.ThrowIfCancellationRequested();
        return totales;
    }
}
