# AliquaLab: definiciones de costos y complementarias (subtarea 26)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu64` y `Menu65`.

## Cambios

- Servicios, datos y pantallas de costos y definiciones complementarias.

## Decisiones

- Corregido un error del legacy: las altas del elemento 23 se grababan como subsección (`numero=3`).
- En costos no se permiten nombres repetidos.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 707 de 707 correctas.
- Aplicación en Release con datos inventados: altas, cambio de código, renombrar y eliminar.

## Pendientes y limitaciones

- Puede haber en la base real costos guardados como subsecciones; no se consultó.
- Fusión y examen obligatorio solo probados automáticamente.
