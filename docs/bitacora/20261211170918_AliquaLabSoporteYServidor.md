# AliquaLab: soporte y servidor (subtarea 33)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar solo las funciones legítimas y seguras de `Ventana_Soporte` y `Ventana_Servidor`.

## Cambios

- `SoporteService`, acceso de solo lectura a metadatos, `SoporteForm` y `ConnectionSettingsDialog`.
- Diagnóstico: versión de la aplicación y del servidor, conexión en uso sin clave y su origen, y estado de 21
  tablas fijas y de las tablas mensuales del mes actual.
- Cambio de conexión: prueba antes de guardar, pide confirmación, guarda cifrado con DPAPI y avisa que requiere
  reiniciar. La clave no se muestra, no se precarga y no se registra. Se puede quitar la conexión guardada.

## Decisiones

- Acceso (decisión del usuario): la pantalla queda disponible para los **administradores**, no solo para soporte,
  porque las cuentas de soporte del legacy no pueden iniciar sesión en AliquaLab.
- Descartado, con motivo en la matriz: importaciones desde otras bases con borrado masivo, intercambio de
  citaciones con otra base, hosting web (incluye `CREATE TABLE`, prohibido por D1), reparaciones masivas sin
  transacción y cadenas OLE DB con clave en claro.
- `Ventana_Servidor` solo cambiaba la ubicación de la base: no mostraba el estado del servidor TCP.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 1131 de 1131 correctas.
- Aplicación en Release con datos inventados: diagnóstico, clave incorrecta rechazada, guardado con DPAPI,
  reinicio con el archivo protegido por encima de la variable de entorno y quitar la conexión guardada.
- Archivo de conexión de prueba eliminado al terminar. Sin contenedores de prueba pendientes.

## Pendientes y limitaciones

- El plan sigue abierto por los planes hijos (Prestaciones, Atención, Citaciones, Estadísticas), no ejecutados.
