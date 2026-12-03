using VetCare.ViewModels;

namespace VetCare.Views;

public partial class MascotaDetallePage : ContentPage
{
    public MascotaDetallePage(MascotaDetalleViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
