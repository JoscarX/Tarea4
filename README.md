# ProductManagement 2.0

Aplicación web en español para gestionar productos, categorías, proveedores y movimientos de inventario. Utiliza .NET 8, ASP.NET Core MVC y SQL Server. Incluye una suite Selenium/NUnit que inicia su propia instancia web y una base SQL Server temporal.

## Ejecutar en Windows

Instala el SDK de .NET 8 o posterior con ASP.NET Core 8, SQL Server Express LocalDB y Google Chrome. Desde la raíz del repositorio:

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update --project src/ProductManagement.Web
dotnet run --project src/ProductManagement.Web --no-launch-profile
```

Abre [ProductManagement](http://localhost:5080). Usuario de demostración `admin@demo.com`, contraseña `Admin12345`.

Para ejecutar todas las pruebas desde una terminal en la raíz:

```powershell
dotnet test
```

- [Guía de ejecución y demostración](docs/ExecutionGuide.md)
- [Versión original y su verificación](docs/Baseline.md)
- [Notas de la versión 2.0](docs/ReleaseNotes.md)
- [Casos de prueba](docs/TestCases.md)
- [Resultados manuales](docs/ManualTestResults.md)
- [Matriz de trazabilidad](docs/TraceabilityMatrix.md)
- [Reportes 1.0](TestResults/v1.0.0/) y [reportes 2.0](TestResults/v2.0.0/)
