using VetCare.ViewModels;

namespace VetCare.Views;

public partial class DuenosPage : ContentPage
{
    private readonly DuenosViewModel _vm;

    public DuenosPage(DuenosViewModel vm)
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
