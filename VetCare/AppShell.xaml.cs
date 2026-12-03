using VetCare.Views;

namespace VetCare;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute("detalle", typeof(MascotaDetallePage));
    }
}
