# AliquaLab: inventario de Estadísticas y plan hijo (subtarea 46)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Catalogar `Menu41`, `Menu42`, `Menu43`, `Ventana_FormatoEG2` y `Ventana_RelacionesEst`.

## Cambios

- Plan hijo `docs/planes/20261211153002_MigracionEstadisticas.md` con 30 subtareas. Solo análisis.
- Matriz de paridad actualizada.

## Validación

- 212 de 212 manejadores asignados, comprobado con un script. No se consultó la base real: se usó el esquema de
  referencia del repositorio.

## Pendientes y limitaciones

- El plan hijo es una propuesta, con siete decisiones (DE1 a DE7). DE1 es D7 (`labcliente`).
- Gran parte del código es inalcanzable u oculto: "Rem 10", el panel de sensibilidad y el de formas de pago.
- Riesgo de rendimiento: consultas por mes sin índices ni tiempo límite.
- Corrección al plan padre: `Ventana_FormatoEG2` la abren `Menu41` y `Menu43`, no `Menu42`.
- Hay credenciales e IP escritas en el código legacy (único uso de `labcliente`): rotarlas.
