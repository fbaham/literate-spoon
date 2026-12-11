# AliquaLab: tablas mensuales y catálogo de esquema (subtarea 7)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Resolver de forma segura las tablas mensuales de `labocenter` y tolerar sus diferencias de columnas.

## Cambios

- `IMonthlyTableResolver` y `MonthlyTableResolver`: lista blanca de familias, verificación en `sys.tables`
  con caché, rangos de meses y creación del mes nuevo.
- `LegacySchemaCatalog`: columnas disponibles por tabla, con caché.
- Registro de ambos en `Infrastructure/DependencyInjection.cs`.

## Decisiones

- El sufijo es `AAAAMM` (confirmado en el legacy). `Class4.mensual` genera otro código y no se usa.
- El mes nuevo copia la estructura del último mes, no el DDL fijo del legacy, que está atrasado.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 202 de 202 correctas.

## Pendientes y limitaciones

- `CreatePeriodAsync` aún no se llama; falta decidir en qué momento (el legacy lo hace al iniciar sesión
  según el perfil). Su bloqueo coordina instancias de AliquaLab, no a Neolab.
- Las columnas quedan en caché hasta reiniciar la aplicación.
- Algunos tipos cambian entre meses (`ordenesL.idpaciente`: `bigint` o `nvarchar(15)`).
- Las tablas anuales `ordenesLAAAA` que crea el legacy quedan fuera.
