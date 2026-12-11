# AliquaLab: inventario de Atención y plan hijo (subtarea 38)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Catalogar `Menu23_Atencion` y sus ventanas.

## Cambios

- Plan hijo `docs/planes/20261211104858_MigracionAtencion.md` con 37 subtareas. Solo análisis.
- Matriz de paridad actualizada.

## Validación

- 415 de 415 manejadores asignados, comprobado con un script.

## Pendientes y limitaciones

- El plan hijo es una propuesta, con doce decisiones (DA1 a DA12).
- El legacy no usa transacciones, bloquea con una marca no atómica y puede duplicar correlativos.
- Hay credenciales y direcciones IP escritas en el código legacy: rotarlas.
