# AliquaLab: parametrización del sistema, datos y servicio (subtarea 30)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Lógica de `Menu51` y sus ventanas.

## Cambios

- `ParametrizacionSistemaService`, acceso a datos, validadores. Todo exige administrador.

## Decisiones

- Las claves FTP y de base web nuevas van al almacén protegido; las columnas antiguas solo se leen.
- No portados: borrados masivos, períodos anuales, licencia y los usuarios especiales que abren menús.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 756 de 756 correctas.

## Pendientes y limitaciones

- Seguridad: `parametrosgloL` sigue teniendo claves en claro, y Neolab no ve los cambios de clave hechos
  desde AliquaLab. El almacén protegido es local a cada equipo.
- Por decidir si se necesita `Ventana_MantencionWeb` (mantención de una base web remota).
