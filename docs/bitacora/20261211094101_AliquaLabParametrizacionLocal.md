# AliquaLab: parametrización local de la estación (subtarea 32)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu52`: impresoras, puertos, márgenes y comportamiento por estación.

## Cambios

- `ParametrizacionLocalService`, acceso a datos, catálogo de puertos serie y `ParametrizacionLocalForm`.

## Decisiones

- No portados: cambio de conexión (escribía la clave en un archivo), limpiezas masivas, renumerar
  estaciones, parámetros de licencia y cambiar la impresora predeterminada de Windows.
- Las marcas de `interaccion` no visibles se conservan.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 788 de 788 correctas.
- Aplicación en Release con datos inventados: guardado, etiqueta a la cola de red y página de prueba a
  "Microsoft Print to PDF".

## Pendientes y limitaciones

- Sin prueba con impresora física ni puerto serie.
- No se avisa a las sesiones abiertas de los cambios.
