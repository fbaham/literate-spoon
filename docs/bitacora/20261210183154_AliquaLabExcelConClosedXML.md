# AliquaLab: Excel con ClosedXML (subtarea 13)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reemplazar Office Interop y la lectura Jet/ACE de planillas.

## Cambios

- `ISpreadsheetService` y `ClosedXmlSpreadsheetService`; paquete ClosedXML 0.105.1 (MIT; dependencias MIT o
  Apache-2.0).

## Decisiones

- El texto se exporta siempre como texto (sin inyección de fórmulas, conserva ceros a la izquierda).
- Solo `.xlsx`.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 411 de 411 correctas.

## Pendientes y limitaciones

- El legacy lee sobre todo `.xls` (pacientes, atención, intercambios, estadísticas, planilla local):
  confirmar si hace falta seguir leyéndolo.
- No subir `SixLabors.Fonts` por encima de la versión resuelta (1.0.0) sin revisar su licencia.
- Informes con formato y plantillas quedan para cada módulo.
- La ejecución se detiene antes de la subtarea 14, que depende de la decisión D8.
