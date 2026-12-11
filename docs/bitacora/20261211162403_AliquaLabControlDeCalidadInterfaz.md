# AliquaLab: control de calidad, interfaz (subtarea 48)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Pantalla de control de calidad sobre el servicio de la subtarea 47.

## Cambios

- `ControlCalidadForm` con gráfico de Levey-Jennings dibujado con GDI+, exportación a Excel y PDF.
- Diálogos de lotes, controles, límites, sesgos, perfiles, números de controles y reglas.

## Decisiones

- Los tres modos (por sección, por lote y examen más lote) reemplazan las pestañas del legacy.
- El texto de "Reglas" es de redacción propia: el recurso original no viene en el código fuente.
- Revisar la serie deshabilita o elimina las mediciones marcadas, con confirmación.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 1100 de 1100 correctas.
- Aplicación en Release con datos inventados: análisis de 12 filas con avisos de regla, gráfico y exportación a
  Excel. El PDF y la impresión solo se probaron con visor e impresora falsos.

## Pendientes y limitaciones

- No migrados: borrados masivos, reloj, botón "Perfilar" e impresión directa (se reemplaza por PDF).
