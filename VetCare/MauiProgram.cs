using Microsoft.Extensions.Logging;
using VetCare.Services;
using VetCare.ViewModels;
using VetCare.Views;

namespace VetCare;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();

        // Repositorios (acceso a SQL Server)
        builder.Services.AddSingleton<DuenoRepositorio>();
        builder.Services.AddSingleton<MascotaRepositorio>();
        builder.Services.AddSingleton<ConsultaRepositorio>();

        // ViewModels
        builder.Services.AddTransient<DuenosViewModel>();
        builder.Services.AddTransient<MascotasViewModel>();
        builder.Services.AddTransient<MascotaDetalleViewModel>();
        builder.Services.AddTransient<ConsultasViewModel>();
        builder.Services.AddTransient<ReportesViewModel>();

        // Páginas
        builder.Services.AddTransient<DuenosPage>();
        builder.Services.AddTransient<MascotasPage>();
        builder.Services.AddTransient<MascotaDetallePage>();
        builder.Services.AddTransient<ConsultasPage>();
        builder.Services.AddTransient<ReportesPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif
        return builder.Build();
    }
}