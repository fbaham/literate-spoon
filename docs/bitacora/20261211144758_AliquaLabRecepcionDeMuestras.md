# AliquaLab: recepción de muestras (subtarea 43)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu22_Recepcion`.

## Cambios

- `RecepcionService`, acceso a datos y `RecepcionForm`: tubos del día, recepción y rechazo por código,
  condiciones y subida de rechazos por FTP.

## Decisiones

- `Menu22` no importa órdenes externas ni usa Rayen, a diferencia de lo que dice el plan.
- Consultar no graba. Las muestras validadas o revisadas no se listan ni se modifican.
- "Aplicar" no regenera las etiquetas de todas las órdenes del día como hacía el legacy.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 973 de 973 correctas.

## Pendientes y limitaciones

- No se ejecutó la aplicación aparte. El FTP solo se probó con un servidor falso.
- No migrados: subida de rechazos a la base web, envío automático por temporizador y "Listar" (en el legacy
  estaba sin terminar).
