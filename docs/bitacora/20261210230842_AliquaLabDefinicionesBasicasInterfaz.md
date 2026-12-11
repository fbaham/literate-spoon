# AliquaLab: definiciones básicas, interfaz (subtarea 24)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Pantalla de definiciones básicas.

## Cambios

- `DefinicionesBasicasForm` y diálogos de centro, agrupación y cambio de código; módulo habilitado.
- Matriz de paridad: `Menu61` migrado.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 667 de 667 correctas.
- Aplicación en Release con datos inventados: alta, modificación, cambio de código y agrupación.

## Pendientes y limitaciones

- Fusionar y eliminar solo probados automáticamente; el botón "Web" no se ejercitó.
- "Web" queda habilitado aunque el diálogo exija administrador.
