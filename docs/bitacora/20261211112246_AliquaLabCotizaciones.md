# AliquaLab: cotizaciones (subtarea 41)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Cotizaciones con PDF del presupuesto.

## Cambios

- `CotizacionService`, acceso a datos y `CotizacionesForm`.

## Decisiones

- `Menu12_Cotizaciones` nunca se implementó en el legacy: la pantalla, el PDF y la forma de guardar son
  diseño nuevo, **por confirmar con el usuario**.
- Los precios siguen las reglas de ingreso de órdenes de `Menu23`. Se graba en `presupuestosL`; anular no
  borra.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 937 de 937 correctas.
- Aplicación en Release con datos inventados: crear una cotización con descuento y anularla.

## Pendientes y limitaciones

- No incluye copago ni valorización dual.
