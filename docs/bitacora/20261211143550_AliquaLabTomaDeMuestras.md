# AliquaLab: toma de muestras (subtarea 42)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu21_TomadeMuestras`.

## Cambios

- `TomaMuestrasService`, acceso a datos y `TomaMuestrasForm`.

## Decisiones

- Leer un código no graba. Las etiquetas ya grabadas no se regeneran.
- Un código que corresponde a varias órdenes se rechaza. No se admite fecha de toma futura.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 955 de 955 correctas.

## Pendientes y limitaciones

- No se ejecutó la aplicación aparte; la interfaz se probó con una prueba automática.
- `Ventana_TomadeMuestras` no se usa en el legacy y no se portó. Era un puente HL7/TCP que creaba órdenes en
  la base `labocenter2`: confirmar si esa función sigue vigente.
