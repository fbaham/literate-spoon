# AliquaLab: prestaciones, núcleo de datos y servicio (subtarea 28)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Lectura de la definición de exámenes y prestaciones, base para Atención y Citaciones.

## Cambios

- Entidad `Examen`, `IPrestacionService` / `IPrestacionData` (solo lectura, por código y lista paginada).

## Decisiones

- Pueden leer quienes tengan acceso a Prestaciones, Citaciones, Cotizaciones, muestras o Atención
  (criterio propuesto, por confirmar).

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 720 de 720 correctas.

## Pendientes y limitaciones

- Búsquedas y escritura quedan para el plan hijo. `Examen` no mapea las 87 columnas: no pisar las demás.
