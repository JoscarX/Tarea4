# Casos automatizados

La suite de v2.0.0 ejecuta 60 casos de navegador y cuatro casos SQL. Cada caso se prepara en una base temporal. Los casos funcionales se autentican con la cuenta de demostración cuando requieren una sesión. La entrada, la acción y las aserciones están versionadas en el [código de pruebas](../tests/ProductManagement.Tests/Tests). El [reporte final](../TestResults/v2.0.0/Report.html) contiene el resultado, el tiempo y la captura aplicable por caso.

| Caso | Historia | Escenario | Resultado esperado |
|---|---|---|---|
| CP-01 | HU-01 | Credenciales válidas | Acceso al listado. |
| CP-02 | HU-01 | Contraseña incorrecta | Acceso rechazado. |
| CP-03 | HU-01 | Contraseña válida de 64 caracteres | Acceso permitido. |
| CP-04 | HU-02 | Registrar producto válido | Producto visible en el listado. |
| CP-05 | HU-02 | Registrar producto con precio negativo | Registro rechazado. |
| CP-06 | HU-02 | Registrar nombre de 100 caracteres | Registro permitido. |
| CP-07 | HU-03 | Buscar producto existente | Mostrar coincidencias. |
| CP-08 | HU-03 | Buscar producto inexistente | Mostrar mensaje sin resultados. |
| CP-09 | HU-03 | Consultar listado con cero productos | Mostrar estado vacío. |
| CP-10 | HU-04 | Actualizar producto válido | Cambios almacenados. |
| CP-11 | HU-04 | Actualizar con nombre vacío | Actualización rechazada. |
| CP-12 | HU-04 | Actualizar nombre con 101 caracteres | Actualización rechazada. |
| CP-13 | HU-05 | Confirmar eliminación | Producto eliminado. |
| CP-14 | HU-05 | Cancelar eliminación | Producto conservado. |
| CP-15 | HU-05 | Eliminar el último producto | Listado vacío. |
| CP-006-01 | HU-06 | Registrar una categoría válida | La categoría normalizada se guarda y aparece la confirmación. |
| CP-006-02 | HU-06 | Rechazar una categoría sin nombre | El nombre en blanco se rechaza como obligatorio. |
| CP-006-03 | HU-06 | Rechazar una categoría duplicada | La variante de mayúsculas y espacios se rechaza. |
| CP-006-04 | HU-06 | Seleccionar una categoría nueva en productos | El producto se guarda con la nueva categoría seleccionada. |
| IT-03 | HU-06 | Índice único de nombres normalizados | SQL Server rechaza un nombre normalizado que ya existe. |
| CP-007-01 | HU-07 | Consultar categorías en orden alfabético | Se muestran General y Periféricos en orden. |
| CP-007-02 | HU-07 | Filtrar categorías por nombre parcial | La búsqueda sin distinguir mayúsculas devuelve Periféricos. |
| CP-007-03 | HU-07 | Consultar una búsqueda sin coincidencias | Se muestra el estado vacío y no hay filas. |
| CP-008-01 | HU-08 | Actualizar una categoría | El formulario conserva los datos previos y la lista muestra el cambio. |
| CP-008-02 | HU-08 | Rechazar una actualización sin nombre | El formulario valida el nombre y la categoría conserva el valor original. |
| CP-008-03 | HU-08 | Rechazar un nombre perteneciente a otra categoría | Se rechaza el duplicado y se conservan los nombres originales. |
| CP-008-04 | HU-08 | Conservar relación entre producto y categoría | El monitor conserva la categoría editada y muestra su nuevo nombre. |
| CP-009-01 | HU-09 | Registrar un proveedor válido | El proveedor se guarda con todos sus datos. |
| CP-009-02 | HU-09 | Rechazar proveedor sin nombre | Se muestra la validación de nombre obligatorio. |
| CP-009-03 | HU-09 | Rechazar correo de proveedor inválido | La interfaz muestra la validación de formato. |
| CP-009-04 | HU-09 | Rechazar proveedor duplicado | Se rechaza una variante del nombre normalizado. |
| CP-010-01 | HU-10 | Consultar proveedores registrados | Se ordenan por nombre y se señalan los campos opcionales vacíos. |
| CP-010-02 | HU-10 | Buscar proveedores por nombre | El filtro parcial devuelve la coincidencia y limpiar restaura la lista. |
| CP-010-03 | HU-10 | Mostrar búsqueda de proveedores sin coincidencias | El estado vacío indica que no hay proveedores coincidentes. |
| CP-011-01 | HU-11 | Registrar una entrada válida | La aplicación confirma la entrada y muestra el stock actualizado. |
| CP-011-02 | HU-11 | Rechazar una entrada con cantidad cero | La validación rechaza cero unidades. |
| CP-011-03 | HU-11 | Rechazar una entrada con cantidad negativa | La validación rechaza una cantidad negativa. |
| CP-011-04 | HU-11 | Verificar el incremento exacto de stock | El listado muestra 17 unidades después de agregar 7 a las 10 existentes. |
| CP-011-05 | HU-11 | Verificar el movimiento de entrada | El historial persistido contiene el producto, el proveedor, la cantidad y una fecha UTC. |
| CP-011-06 | HU-11 | Verificar que una entrada inválida no modifica el inventario | El stock persiste y no se crea un movimiento. |
| IT-02 | HU-11 | Revertir actualización con movimiento inválido | La clave foránea inválida revierte la actualización del producto y deja el historial vacío. |
| CP-012-01 | HU-12 | Registrar una salida válida | El stock baja a 7 y se confirma el registro. |
| CP-012-02 | HU-12 | Rechazar una salida mayor al stock | El mensaje indica las 10 unidades disponibles. |
| CP-012-03 | HU-12 | Rechazar una salida con cantidad cero | Se exige una cantidad positiva. |
| CP-012-04 | HU-12 | Rechazar una salida sin motivo | El motivo en blanco se rechaza. |
| CP-012-05 | HU-12 | Retirar todas las existencias | El producto queda con stock cero y el movimiento conserva su motivo. |
| CP-012-06 | HU-12 | Verificar atomicidad de una salida rechazada | La salida anterior permanece y la rechazada no altera su stock ni el historial. |
| IT-01 | HU-12 | Conflicto con dos lecturas del mismo stock | La segunda escritura recibe el conflicto, conserva las tres unidades y no agrega un movimiento. |
| IT-04 | HU-12 | Restricción de stock no negativo | SQL Server rechaza una modificación directa por debajo de cero. |
| CP-013-01 | HU-13 | Consultar las entradas y salidas | Las 3 filas aparecen de la más reciente a la más antigua. |
| CP-013-02 | HU-13 | Filtrar movimientos por producto | Solo aparecen los dos movimientos del monitor. |
| CP-013-03 | HU-13 | Filtrar movimientos por tipo | Solo se muestra la entrada. |
| CP-013-04 | HU-13 | Filtrar un rango UTC combinado | El límite superior incluye el día indicado y conserva los demás filtros. |
| CP-013-05 | HU-13 | Rechazar rango invertido | Aparece el error y no se muestran movimientos. |
| CP-014-01 | HU-14 | Identificar stock por debajo del mínimo | Se muestran 2 unidades y el estado Bajo stock. |
| CP-014-02 | HU-14 | Identificar stock igual al mínimo | Cambiar el mínimo a 6 activa la alerta al quedar exactamente en 6 unidades. |
| CP-014-03 | HU-14 | Excluir productos por encima del mínimo | Solo se muestran los tres productos con alerta y se ordenan por stock. |
| CP-014-04 | HU-14 | Identificar productos agotados | El producto de stock cero se distingue como Agotado. |
| CP-014-05 | HU-14 | Actualizar las alertas después de un movimiento | Al reponer el monitor sale del listado y permanecen las otras alertas. |
| CP-015-01 | HU-15 | Calcular indicadores con datos conocidos | Se muestran cinco productos, 25 unidades, 2 categorías, 2 proveedores, 2 alertas y 1 agotado. |
| CP-015-02 | HU-15 | Actualizar indicadores después de una entrada | Las unidades suben a 86 y el gráfico representa cuatro entradas. |
| CP-015-03 | HU-15 | Actualizar indicadores después de una salida | Las existencias bajan a 17, se actualizan las alertas y el gráfico muestra ocho salidas. |
| CP-015-04 | HU-15 | Mostrar los cinco movimientos más recientes | Aparecen únicamente las cinco últimas entradas en orden descendente. |
| CP-015-05 | HU-15 | Consultar un dashboard sin registros | Los indicadores son cero y se muestran ambos estados vacíos. |
