# Plan de pruebas

## Alcance y aceptación

Se verifica autenticación, CRUD, búsqueda, categorías, proveedores, movimientos, historial, alertas y dashboard. Una prueba pasa cuando los resultados observados coinciden con los esperados y persisten en la base. Una operación inválida debe mostrar un error entendible y preservar existencias, relaciones e historial. Una prueba pendiente no cuenta como aprobada.

## Entorno y estrategia

NUnit y Selenium con Chrome ejecutan escenarios de punta a punta y conservan capturas y un reporte ExtentReports. La suite levanta Kestrel en un puerto libre y usa una base SQL Server temporal. Cuatro pruebas de integración verifican concurrencia, transacciones, clave foránea y restricciones SQL. Las pruebas manuales revisan navegación, diseño responsivo, validaciones, persistencia al reiniciar y compatibilidad con Edge. Se usan datos ficticios reproducibles.

| Etapa | Verificación ejecutada |
|---|---|
| Línea base | Restauración, compilación y las 15 pruebas originales |
| Infraestructura | Migración en LocalDB y regresión de los 15 casos |
| Sprint 1 | Pruebas por historia e integración de 33 escenarios de catálogo y regresión |
| Sprint 2 | Ejecuciones por historia para inventario, alertas y dashboard |
| Cierre | Regresión completa, pruebas SQL y verificaciones registradas en los resultados manuales |

Las ejecuciones y su fecha real quedan en los reportes HTML y TRX. Codex realizó la implementación y las verificaciones documentadas como asistencia técnica. No se atribuyen revisiones ni aprobaciones a terceros.

La ejecución requiere un motor SQL Server local o accesible y un navegador compatible. Se controla el riesgo de interferencia utilizando catálogos temporales y se conservan resultados fallidos cuando documentan un defecto relevante.
