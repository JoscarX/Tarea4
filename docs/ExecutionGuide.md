# Ejecución y demostración

## Requisitos

- Windows, SDK de .NET 8 o posterior y runtime de ASP.NET Core 8.
- SQL Server Express LocalDB con la instancia `MSSQLLocalDB`, o una instancia SQL Server accesible.
- Google Chrome para la automatización y, para revisión de compatibilidad, Microsoft Edge. Selenium Manager obtiene el controlador compatible si falta. NuGet y la descarga inicial del controlador requieren acceso a Internet.

El catálogo de demostración contiene dos categorías, dos proveedores y cinco productos. La autenticación conserva los usuarios locales de demostración con `PasswordHasher<User>` y cookies. Estos usuarios no corresponden a cuentas reales.

| Usuario | Contraseña |
|---|---|
| `admin@demo.com` | `Admin12345` |
| `limite@demo.com` | `Demo1234Demo1234Demo1234Demo1234Demo1234Demo1234Demo1234Demo1234` |

## SQL Server y ejecución

El valor predeterminado usa autenticación integrada de Windows y la base `ProductManagement_Development` en `(localdb)\MSSQLLocalDB`. Desde la raíz:

```powershell
dotnet tool restore
dotnet restore
dotnet build
dotnet ef database update --project src/ProductManagement.Web
dotnet run --project src/ProductManagement.Web --no-launch-profile
```

Puedes usar una instancia SQL Server Express convencional definiendo la configuración para esa sesión antes de aplicar las migraciones:

```powershell
$env:ConnectionStrings__Inventory = 'Server=.\SQLEXPRESS;Database=ProductManagement_Development;Integrated Security=true;TrustServerCertificate=true'
dotnet ef database update --project src/ProductManagement.Web
```

Para un servidor remoto, define la cadena mediante variables de entorno o secretos de usuario y conserva la validación de certificados según tu instancia. El comando de migración necesita derechos para crear la base y aplicar el esquema. Las migraciones son el mecanismo principal. Para una revisión por un DBA, `database/database.sql` contiene el script idempotente generado desde las mismas migraciones, incluidos los datos de demostración. Se aplica sobre una base del proyecto, solo si se elige este mecanismo en lugar de `dotnet ef database update`.

La URL predeterminada es [http://localhost:5080](http://localhost:5080). Puede cambiarse con `ASPNETCORE_URLS`. Los productos se editan sin modificar el stock existente. El formulario de alta admite un stock inicial. Las entradas y salidas posteriores generan movimientos.

## Pruebas

```powershell
dotnet test --logger 'trx;LogFileName=Results.trx' --results-directory TestResults/v2.0.0
```

Un simple `dotnet test` también ejecuta la suite. Las pruebas arrancan Kestrel en un puerto libre, aplican la migración en una base única con prefijo `ProductManagement_Test_` y eliminan esa base temporal al finalizar. La conexión de pruebas usa LocalDB de forma predeterminada. Para usar una instancia diferente, define `PRODUCT_MANAGEMENT_TEST_SQL`. La suite siempre reemplaza el catálogo por uno temporal. La cuenta de SQL Server necesita permiso para crear y eliminar esa base temporal. No hay que iniciar el sitio manualmente.

Chrome es visible por defecto. Para ejecutar sin ventanas, usa `$env:PRODUCT_MANAGEMENT_HEADLESS = 'true'`. El reporte HTML y las capturas de navegador quedan en `TestResults/v2.0.0/`. Las pruebas directas de integración de SQL Server aparecen en el informe sin capturas de navegador. Para consultar el HTML en el navegador, clona o descarga el repositorio y abre Report.html conservando su carpeta Screenshots.

## Consultar versiones

```powershell
git fetch origin --tags
git switch --detach v1.0.0
dotnet run --project src/ProductManagement.Web --no-launch-profile
```

La versión original usa memoria y reinicia su catálogo al terminar. Para volver a la versión final, ejecuta `git switch --detach v2.0.0` y aplica las migraciones indicadas arriba. Los resultados originales están en `TestResults/v1.0.0/` dentro de la versión 2.0.

## Recorrido para el video

1. Muestra la rama y etiqueta originales, su lista de productos y el historial de Git. Vuelve a la versión 2.0.
2. Inicia sesión. Registra `Accesorios de demostración`, busca esa categoría y edita su descripción.
3. Registra y localiza `Proveedor de demostración`. Usa un sufijo diferente al repetir la demostración sobre la misma base.
4. Crea `Auricular de demostración` en esa categoría, con precio 1200, stock inicial 0 y mínimo 5.
5. Registra una entrada de 12 unidades de ese proveedor. Registra una salida de 7 con motivo `Pedido de demostración`. Intenta sacar 6 más y muestra el rechazo. El stock debe quedar en 5.
6. Abre Historial y filtra por ese producto. Deben verse la entrada de 12 y la salida de 7. No debe aparecer la salida rechazada. Abre Alertas de stock y comprueba que el producto esté en bajo stock al alcanzar su mínimo.
7. Abre el Dashboard. Comprueba las métricas actualizadas y los movimientos recientes. Luego ejecuta `dotnet test` y abre el reporte.
8. Abre la matriz de trazabilidad y muestra cada historia junto con su rama, pull request y casos. Si tu proyecto Jira tiene claves distintas, consulta allí sus equivalencias reales.
