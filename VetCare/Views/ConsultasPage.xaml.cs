using VetCare.ViewModels;

namespace VetCare.Views;

public partial class ConsultasPage : ContentPage
{
    private readonly ConsultasViewModel _vm;

    public ConsultasPage(ConsultasViewModel vm)
    {
        InitializeComponent();

        _vm = vm;
        BindingContext = _vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _vm.CargarCommand.Execute(null);
    }
}