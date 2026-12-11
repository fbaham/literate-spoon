# AliquaLab: etiquetas y dispositivos serie (subtarea 15)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Imprimir etiquetas de código de barras por puerto serie o impresora.

## Cambios

- `ILabelPrinter`, generador EPL2, canales serie y paralelo/compartido y su acceso a datos.
- Paquete `System.IO.Ports` 11.0.1 (MIT).

## Decisiones

- La plantilla está en `elementosinfL` (sección `B`), no en `etiquetasL`, que es la cola de impresión en red.
- Los textos se escapan; un código de barras con caracteres no permitidos se rechaza.
- Reintentos solo al abrir el puerto, para no duplicar etiquetas.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 463 de 463 correctas, sin hardware.

## Pendientes y limitaciones

- Sin prueba con impresora real (serie, LPT ni compartida).
- No migrados: la cola de red, la segunda impresora serie (`puerto2`), la interfaz de etiquetas.
