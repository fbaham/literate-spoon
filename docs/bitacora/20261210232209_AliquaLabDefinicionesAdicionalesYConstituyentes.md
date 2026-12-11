# AliquaLab: definiciones adicionales y constituyentes (subtarea 25)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu62`, `Ventana_MedicosWeb` y `Menu63`.

## Cambios

- Servicios, datos y pantallas de definiciones adicionales, constituyentes y médicos web.
- El diálogo de accesos web se comparte con procedencias web.

## Decisiones

- Médicos web exige administrador y permisos específicos.
- Cambiar código y fusionar van en una sola transacción sobre todas las tablas mensuales.
- No portados: borrado masivo, accesos en la base web y claves por defecto.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 691 de 691 correctas.
- Aplicación en Release con datos inventados: altas, renombrar elemento y cambio de código.

## Pendientes y limitaciones

- Fusión, eliminación y médicos web solo probados automáticamente.
