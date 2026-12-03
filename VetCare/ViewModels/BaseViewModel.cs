using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VetCare.ViewModels;

//notifica cambios a la vista (data binding)
public abstract class BaseViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private bool _ocupado;
    public bool Ocupado
    {
        get => _ocupado;
        set => SetProperty(ref _ocupado, value);
    }

    protected bool SetProperty<T>(ref T campo, T valor, [CallerMemberName] string? propiedad = null)
    {
        if (EqualityComparer<T>.Default.Equals(campo, valor)) return false;
        campo = valor;
        OnPropertyChanged(propiedad);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propiedad = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));

    protected static Task AlertaAsync(string titulo, string mensaje)
        => Shell.Current.DisplayAlert(titulo, mensaje, "Aceptar");

    protected static Task<bool> ConfirmarAsync(string titulo, string mensaje)
        => Shell.Current.DisplayAlert(titulo, mensaje, "Sí", "No");

    //Ejecuta una acción mostrando errores de validación o de base de datos.
    protected async Task EjecutarSeguroAsync(Func<Task> accion)
    {
        if (Ocupado) return;
        try
        {
            Ocupado = true;
            await accion();
        }
        catch (ArgumentException ex)
        {
            await AlertaAsync("Dato inválido", ex.Message);
        }
        catch (Exception ex)
        {
            await AlertaAsync("Error de base de datos",
                "No se pudo completar la operación. Revisa la cadena de conexión en Configuracion.cs.\n\n" + ex.Message);
        }
        finally
        {
            Ocupado = false;
        }
    }
}
