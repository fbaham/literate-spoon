# AliquaLab: proyecto de pruebas y esquema de referencia (subtarea 6)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Probar AliquaLab contra un SQL Server efímero con el esquema real y datos sintéticos.

## Cambios

- `tests/Frontend/AliquaLab.Tests` (NUnit, Testcontainers.MsSql, Respawn), agregado a `zentri-rad.slnx`:
  fixture de base de datos, pruebas del fixture, de dependencias entre capas y de value objects.
- `Infrastructure/Data/Schema/labocenter.schema.sql`: solo estructura (89 tablas: 67 no mensuales y 22
  variantes de las mensuales), generada desde vistas de catálogo.
- Corregidas tres diferencias con el legacy que las pruebas detectaron en la subtarea 4:
  - `Rut.CalculateCheckDigit` devuelve vacío con menos de 10 caracteres (antes contaba 0).
  - `Rut.ExtractNumber` lanza `FormatException` si no hay dígitos que extraer (antes devolvía 0).
  - `LegacyText.ToInteger` admite el signo al final, como VB (`"5-"` es -5).

## Decisiones

- El fixture fuerza su cadena de conexión para que el archivo DPAPI local nunca lleve una prueba a la
  base de desarrollo.
- Se reprodujo el comportamiento legacy porque la subtarea 4 lo exige de forma exacta.

## Validación

- Subtarea 5 (previa): `dotnet build` con 0 advertencias; arranque con credenciales correctas registró
  "Conexión a la base de datos OK"; con clave errónea, error 18456 y salida con código 1. La conexión se
  entregó por variable de entorno porque los user secrets de AliquaLab estaban vacíos.
- `dotnet test tests/Frontend/AliquaLab.Tests`: 176 de 176 correctas.
- El `.sql` no contiene `INSERT`, `UPDATE`, `DELETE` ni claves.

## Pendientes y limitaciones

- La prueba de arquitectura no detecta usos de constantes (el compilador las copia).
- Configurar de nuevo `ConnectionStrings:LabDb` en user secrets.
