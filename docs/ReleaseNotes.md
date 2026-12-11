# Notas de ProductManagement 2.0.0

- HU-06 a HU-08. Registro, búsqueda y actualización de categorías con unicidad del nombre normalizado. Los productos conservan la relación al renombrar una categoría.
- HU-09 y HU-10. Registro y búsqueda de proveedores con correo opcional validado y soporte para entradas de inventario.
- HU-11 y HU-12. Entradas y salidas atómicas con `rowversion`, validación de disponibilidad y mensajes de conflicto.
- HU-13. Historial conservado con filtros combinables por producto, tipo y fechas UTC.
- HU-14. Stock mínimo por producto y alertas separadas para bajo stock y agotados.
- HU-15. Dashboard con seis indicadores, gráfico de unidades de entradas y salidas en Chart.js y los cinco movimientos más recientes.
- El nuevo catálogo persiste en SQL Server mediante EF Core. Se conservan la autenticación y las operaciones originales de productos. El retiro del catálogo usa eliminación lógica para preservar los movimientos. El stock existente se modifica mediante movimientos y la creación admite un saldo inicial.
- En la revisión de Edge se corrigió el contraste del menú y de los distintivos de inventario en Bootstrap 5.1. Se estabilizó la espera de Selenium al volver al listado después de asignar una categoría.
- La suite conserva los 15 casos originales, añade 45 escenarios de navegador y cuatro pruebas directas de SQL Server.

El acceso es de demostración. Las claves de Jira solo se pueden incorporar cuando se proporcione el proyecto real.
