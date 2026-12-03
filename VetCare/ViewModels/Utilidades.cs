using System.Collections.ObjectModel;

namespace VetCare.ViewModels;

public static class Utilidades
{
    /// Método genérico de extensión
    public static void Recargar<T>(this ObservableCollection<T> coleccion, IEnumerable<T> datos)
    {
        coleccion.Clear();
        foreach (var item in datos)
            coleccion.Add(item);
    }
}
