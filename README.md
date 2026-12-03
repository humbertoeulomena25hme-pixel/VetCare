# VetCare – Clínica Veterinaria (.NET MAUI + SQL Server)

Proyecto final de **Tecnologías de Programación** – Maestría en Sistemas Computacionales, ITS Teziutlán.

Aplicación .NET MAUI para administrar **dueños**, **mascotas** (perros, gatos y aves) y sus **consultas** veterinarias, conectada directamente a SQL Server.

## Ejecución rápida
1. Ejecuta `Database/VeterinariaDB.sql` en SQL Server Management Studio.
2. Ajusta la cadena de conexión en `VetCare/Configuracion.cs`.
3. Abre `VetCare.sln` en Visual Studio 2026 (o 2022 17.14+ con .NET 10), elige **Windows Machine** y presiona F5.

## Estructura
```
Database/            Script SQL (3 tablas relacionadas + datos de ejemplo + JOINs)
VetCare/
  Interfaces/        IValidable, ICalculableCosto, IRepositorio<T>
  Models/            EntidadBase, Mascota (abstractas), Perro, Gato, Ave, Dueno, Consulta
  Services/          RepositorioBase<T> (genérico) y repositorios con ADO.NET
  ViewModels/        MVVM, navegación con parámetros, hilos y progreso
  Views/             Páginas XAML: Mascotas, Detalle, Dueños, Reportes
```

## Lista de cotejo → archivos
| # | Tema | Archivo(s) |
|---|------|-----------|
| 1 | Clases abstractas y encapsulamiento | `Models/EntidadBase.cs`, `Models/Mascota.cs`, `Models/Dueno.cs` |
| 2 | Herencia (3 derivadas) | `Models/Perro.cs`, `Models/Gato.cs`, `Models/Ave.cs` |
| 3 | Interfaces | `Interfaces/IValidable.cs`, `Interfaces/ICalculableCosto.cs`, `Interfaces/IRepositorio.cs` |
| 4 | Polimorfismo desde colección base | `ViewModels/ReportesViewModel.cs` (`List<Mascota>`), `ViewModels/MascotaDetalleViewModel.cs` |
| 5 | Genéricos (`where` + método genérico) | `Services/RepositorioBase.cs` (`ConsultarAsync<TResultado>`), `ViewModels/Utilidades.cs` |
| 6 | XAML, binding, ObservableCollection, ViewModels | `Views/*.xaml`, `ViewModels/*` |
| 7 | Shell con parámetros y CollectionView | `AppShell.xaml(.cs)`, `ViewModels/MascotasViewModel.cs`, `Views/MascotasPage.xaml` |
| 8 | async/await y Task.Run | `ViewModels/ReportesViewModel.cs`, `Services/RepositorioBase.cs` |
| 9 | IProgress y CancellationToken | `ViewModels/ReportesViewModel.cs`, `Views/ReportesPage.xaml` |
| 10 | lock, Interlocked y MainThread | `ViewModels/ReportesViewModel.cs` |
| 11 | SQL Server (3 tablas, PK/FK, script) | `Database/VeterinariaDB.sql`, `Configuracion.cs` |
| 12 | CRUD y 2 JOIN en pantalla | `Services/*Repositorio.cs`, páginas Dueños, Detalle, Mascotas y Reportes |
