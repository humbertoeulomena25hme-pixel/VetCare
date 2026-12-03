namespace VetCare.Views;

public partial class IndexPage : ContentPage
{
    public IndexPage()
    {
        InitializeComponent();
    }

    private async void IrMascotas(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//mascotas");
    }

    private async void IrPropietarios(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//duenos");
    }

    private async void IrConsultas(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//consultas");
    }

    private async void IrReportes(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//reportes");
    }
}