# AliquaLab: formatos de informes y distribución (subtarea 34)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu54` y `Ventana_Distribucion`.

## Cambios

- `FormatoInformeService`, acceso a datos, pantalla y diálogo de distribución, con vista previa PDF.
- El modelo de PDF admite imágenes desde memoria.

## Decisiones

- La posición se indica por columna y fila, en vez de arrastrar.
- No se elimina un formato usado por una procedencia.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 802 de 802 correctas.
- Aplicación en Release con datos inventados: vista previa del membrete y guardado de distribución.

## Pendientes y limitaciones

- La vista previa del pie de firma (Usuarios) sigue pendiente.
- La subtarea 33 sigue pendiente: falta decidir quién accede a Soporte.
