# AliquaLab: auditoría de sesiones (subtarea 45)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu35_AuditoriaSesiones`. Por la decisión D9, `Menu32_Respaldos` queda fuera.

## Cambios

- `AuditoriaService`, acceso de solo lectura y `AuditoriaSesionesForm`.
- Pestaña de ingresos del día por estación y pestaña de historial de acciones, con PDF.

## Decisiones

- D9 (usuario): los respaldos de SQL Server los hace el DBA, no la aplicación.
- El historial se limita a 92 días y 5000 filas, con aviso de truncado.
- No se portó "Provocar cierre de sesión": escribía en `ingresosL`, lo que contradice una auditoría de solo
  lectura. Confirmar que no se necesita.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 1003 de 1003 correctas.

## Pendientes y limitaciones

- No se ejecutó la aplicación aparte. Los tipos de columna salen del esquema de referencia del repositorio.
- `Menu32` no respalda SQL Server: exporta e importa datos funcionales (configuración, órdenes por rango de
  fechas, costos, destinos web, Access, texto y Excel, y una exportación semanal automática). Nada de eso está
  migrado; Menu31 y Menu33 solo cubren una parte. Decidir si se necesita.
