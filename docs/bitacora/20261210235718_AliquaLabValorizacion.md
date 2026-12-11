# AliquaLab: valorización de prestaciones (subtarea 29)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu72`: listas de precios, relaciones, descuentos e importación/exportación Excel.

## Cambios

- `ValorizacionService`, acceso a datos y `ValorizacionForm`; módulo habilitado.

## Decisiones

- Calcular una lista ya no borra precios sin base: los conserva e informa cuántos.
- Un precio no numérico se rechaza en vez de borrar o grabar 0.
- No se elimina una lista usada por otra o por relaciones.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 742 de 742 correctas.
- Aplicación en Release con datos inventados: listas, relación, descuento, exportar, reimportar y calcular.

## Pendientes y limitaciones

- Edición de celdas solo probada automáticamente.
- No portados: vista previa de planilla e importación exclusiva de un servidor específico.
