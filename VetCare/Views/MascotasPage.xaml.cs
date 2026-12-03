using VetCare.ViewModels;

namespace VetCare.Views;

public partial class MascotasPage : ContentPage
{
    private readonly MascotasViewModel _vm;

    public MascotasPage(MascotasViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.CargarCommand.Execute(null);
    }
}
