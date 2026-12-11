# AliquaLab: interfaz de pacientes (subtarea 21)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Formulario de pacientes y diálogos de búsqueda reutilizables.

## Cambios

- `PacientesForm`, diálogos de edición, búsqueda e histórico; módulo habilitado en el menú.
- Corregido en el servicio: editar un paciente ya no borra un `fnacimiento` antiguo no interpretable.

## Decisiones

- La verificación usó un SQL Server efímero con datos inventados, no el contenedor de desarrollo.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 613 de 613 correctas.
- Aplicación en Release: ingreso, búsqueda, edición y apertura del histórico.

## Pendientes y limitaciones

- Alta, importación, diálogo de búsqueda e histórico con órdenes solo probados automáticamente.
- `Menu67` queda parcial (ver subtarea 20).
