# AliquaLab: inventario de Citaciones y plan hijo (subtarea 40)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Catalogar `Menu11_Citaciones` y sus ventanas.

## Cambios

- Plan hijo `docs/planes/20261211110751_MigracionCitaciones.md` con 21 subtareas. Solo análisis.
- Matriz de paridad actualizada.

## Validación

- 130 de 130 manejadores asignados, comprobado con un script.

## Pendientes y limitaciones

- Decisiones DC1 a DC7. La primera es si se usa Citaciones (sus tablas están vacías en desarrollo).
- Antes de migrarlo, la reserva de números de orden de `IOrdenData` debe considerar `citacionesL`.
- En el legacy, anular una citación ignora la respuesta "No".
