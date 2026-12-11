# AliquaLab: definiciones básicas, datos y servicio (subtarea 23)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Maestros de `Menu61_DefinicionesBasicas`.

## Cambios

- Entidades, `IDefinicionesBasicasService`, `IDefinicionesData` y su acceso a datos (centros y agrupaciones).

## Decisiones

- `Menu61` solo maneja el elemento 1; los otros que listaba el plan pertenecen a las subtareas 25 y 26.
- Cambiar código y fusionar centros actualizan también `agrupacionesL`.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 663 de 663 correctas.

## Pendientes y limitaciones

- No portado: replicar el centro en la base `histopatologia`, procedencias en la base web, exportar
  `procedencias.lab` y borrado masivo.
- Por decidir: si cambiar o fusionar un centro debe actualizar citaciones, cotizaciones, presupuestos y
  órdenes eliminadas (el legacy no lo hace).
