# AliquaLab: PDF, visor e impresión (subtarea 14)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Generar PDF, abrirlos e imprimir sin depender de Acrobat.

## Cambios

- `IPdfService`, `IDocumentViewer`, `IPrinterService` y sus implementaciones; carpeta temporal con limpieza.
- Matriz de paridad: `impresion.cs` migrado.

## Decisiones

- D8 (usuario): abrir con el visor predeterminado de Windows.
- `PDFsharp-GDI` fijado en 6.2.4 (MIT). La 6.5.0 es AGPL-3.0: no subir.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 434 de 434 correctas.
- Impresión a "Microsoft Print to PDF" (prueba explícita): 2 páginas, revisada visualmente.

## Pendientes y limitaciones

- No hay "Guardar como" ni impresión de un PDF ya existente.
