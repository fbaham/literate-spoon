# AliquaLab: comunicación TCP con equipos y estaciones (subtarea 19)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reemplazar `Servidor.cs` / `Cliente.cs` por un servicio asíncrono.

## Cambios

- `IDeviceChannel`, servidor, cliente y fábrica TCP. El canal de impresoras pasó a `ILabelPortChannel`.

## Decisiones

- El servidor escucha por defecto solo en 127.0.0.1; para equipos en red, `Integrations:Devices:BindAddress`.
- Límites de 10 conexiones y 1 MiB.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 571 de 571 correctas.

## Pendientes y limitaciones

- Sin autenticación ni TLS, como el legacy.
- El armado HL7 y su ACK (`Ventana_TomadeMuestras`) quedan para la subtarea 42.
- No probado con equipos reales.
