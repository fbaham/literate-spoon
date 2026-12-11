# AliquaLab: conexión de equipos (subtarea 36)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu81` y `Ventana_Equipos`.

## Cambios

- `EquipoConfigService`, acceso a datos y `ConexionEquiposForm`.

## Decisiones

- `Ventana_EquiposWeb` descartada: borraba tablas completas.
- Corregidos errores del legacy al grabar `registro`, el analizador y `subcategoria`/`pertenencia`.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 861 de 861 correctas.

## Pendientes y limitaciones

- No se ejecutó la aplicación aparte.
- `carga`: el legacy graba 1/2 pero lee 0/1; confirmar el significado.
- `instanciasdetL.estacion` se graba `00` y `Menu82` filtra por la estación actual.
