# AliquaLab: modelo de orden y peticiones (subtarea 39)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Núcleo de órdenes compartido por Atención, Recepción, Toma de muestras y Citaciones.

## Cambios

- Entidades `Orden`, `Peticion`, `ResultadoExamen`, `IOrdenData` y acceso transaccional.
- Corregido el histórico de pacientes: con numeración única mostraba la clave en vez del número visible.

## Decisiones

- Se respeta la marca de bloqueo de Neolab, sin forzarla nunca, además de los bloqueos de SQL Server.
- Los correlativos saltan números ya usados. Para `gmensual`/`gsemanal` se aplicó la recomendación de DA6,
  que sigue pendiente de confirmación.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 926 de 926 correctas.

## Pendientes y limitaciones

- No probado contra Neolab: queda una ventana de números duplicados que AliquaLab no puede cerrar solo.
- Si la aplicación muere con la marca tomada, hay que desbloquear a mano.
- Con índices anuales (`parametrosgloL.volumen` distinto de 0) no se pueden crear órdenes.
- Sin índices, cada alta recorre ~900 mil filas dentro del bloqueo: medir con volumen real.
