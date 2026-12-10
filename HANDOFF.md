# HANDOFF

## Estado actual
- Rama `main`, último commit `799e1c4 se agrega proyecto legacy` (nada commiteado en esta sesión).
- Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`. Subtareas 1-5 hechas y marcadas `[x]`.
- Funciona: host genérico + DI + Serilog, núcleo Application, value objects de Domain, conexión SQL Server.
- `dotnet build src/Frontend/AliquaLab/AliquaLab.csproj`: pasó, 0 advertencias (tras la subtarea 5).
- `dotnet run` con user secrets: log "Conexión a la base de datos OK", sin procesos vivos.
- Con clave errónea: log de error 18456, salida con código 1.
- Sin pruebas escritas todavía (ClinicalCalendar y value objects "no verificado" con tests).

## Archivos modificados
- `src/Frontend/AliquaLab/` (nuevo, sin seguimiento): Program.cs (host, Serilog, health check, `AddUserSecrets` en Debug),
  Domain/ValueObjects (Rut, PeriodoMensual, FechaLegacy, Edad, NombrePersona, DecimalLegacy), Application/Common
  (excepciones, FluentValidation, ClinicalCalendar, modelos, IDbConnectionFactory), Infrastructure (DatabaseOptions, DPAPI
  store, SqlConnectionFactory, DatabaseHealthCheck).
- `docs/aliqualab/MatrizParidad.md` (nuevo): 103 archivos de `Nobel/` + 8 grupos de proxies.
- `zentri-rad.slnx`, `docker/` (previos a la sesión; no tocar).

## Decisiones / Restricciones
- D1 Dapper + SqlClient sobre esquema actual de `labocenter` sin cambios; D3 appsettings sin secretos + user secrets + DPAPI;
  D6 sin Jet/Access (Excel con ClosedXML); D4 crear `tests/Frontend/AliquaLab.Tests`. D2, D5, D7, D8, D9 siguen pendientes.
- Todo el código nuevo vive en AliquaLab; no referenciar el legacy. Sin secretos en archivos versionados.
- Cadena de conexión en user secrets `ConnectionStrings:LabDb` (ya configurada). Nunca leer filas de pacientes.
- Hallazgo: `Class4.mensual` NO produce `AAAAMM`; verificar en subtarea 7 cómo arma el legacy el nombre de la tabla mensual.
- Plan dice 14/11 carpetas SOAP; reales 12 `.il` y 10 `.ei`.
- Subagentes con Sonnet (skills `/ejecutar` y `/retomar` sin cambios respecto a git).

## Siguiente subtarea inmediata
- Plan `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`, **Subtarea 6**: proyecto `tests/Frontend/AliquaLab.Tests`
  (NUnit + Testcontainers.MsSql + Respawn), `labocenter.schema.sql` sin datos, pruebas de arquitectura y de value objects
  (casos borde legacy en el informe de la subtarea 4). Requiere Docker. Agregarlo a `zentri-rad.slnx`.
