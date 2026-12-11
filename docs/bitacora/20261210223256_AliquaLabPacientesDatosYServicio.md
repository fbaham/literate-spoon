# AliquaLab: pacientes, datos y servicio (subtarea 20)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Búsqueda, alta, edición, importación e histórico de pacientes.

## Cambios

- Entidad `Paciente`, `IPacienteService` / `IPacienteData`, DTOs, validadores y acceso con Dapper.

## Decisiones

- La búsqueda exige un criterio y pagina (máximo 200).
- El RUT se valida según `parametrosgloL.digito`; al editar, solo si cambia.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 604 de 604 correctas.

## Pendientes y limitaciones

- Las tablas no tienen índices: cada búsqueda recorre 1,3 millones de filas y un alta retiene el bloqueo del
  correlativo mientras tanto. Medir antes de producción; indexar requiere cambiar el esquema (D1).
- Neolab no usa transacciones y aún puede duplicar un RUT en paralelo.
- No migrados: eliminar, fusionar o unificar pacientes, recálculo masivo de grupo etario, RUT ficticio,
  prefijo de red, mantención de grupos etarios y candidatos no registrados.
