# AliquaLab: formatos de planillas, listados, etiquetas y comprobantes (subtarea 35)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu55`, `Menu56`, `Menu57` y `Menu58`.

## Cambios

- Un servicio y una pantalla por formato. Se ejecutó en dos partes, como permite el plan.

## Decisiones

- Las posiciones se indican con números en vez de arrastrar.
- No se elimina un formato de etiquetas usado por una estación.
- Corregido un error del legacy: reemplazar el logo dejaba al otro comprobante sin logo.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 845 de 845 correctas.
- Aplicación en Release con datos inventados: abrir y guardar los cuatro formularios.

## Pendientes y limitaciones

- Crear formato y elegir logo solo probados automáticamente. Sin pruebas con impresora real.
- No portados: zoom, filtro "no visibles" y el panel de listados resumen sin código en el legacy.
