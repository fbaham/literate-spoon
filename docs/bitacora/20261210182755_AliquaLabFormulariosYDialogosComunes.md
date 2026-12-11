# AliquaLab: base de formularios y diálogos comunes (subtarea 12)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Infraestructura de interfaz reutilizable.

## Cambios

- `FormBase`, `DialogBase`, `DateRangeDialog`, `PeriodDialog`, `CalendarDialog`, `IFileDialogService` y un
  menú "Desarrollo" solo en Debug.
- `NotFoundException` sin argumentos ahora tiene mensaje en español.
- Matriz de paridad: `Ventana_Archivos`, `Ventana_Calendario` y `Ventana_Periodos` migradas.

## Decisiones

- El filtro de Excel es solo `.xlsx`.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 379 de 379 correctas. Diálogos probados en STA.

## Pendientes y limitaciones

- `Ventana_Fechas` y `Ventana_FechasconDetalle` no son rangos de fechas: eligen una fecha con cupos para
  Citaciones. Siguen pendientes; conviene asignarlas a la subtarea 40.
- Sin prueba manual de los diálogos.
- `dotnet build zentri-rad.slnx` falla por el proyecto legacy (`ResGen.exe`), que ya estaba en la solución.
