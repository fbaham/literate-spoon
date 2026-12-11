# AliquaLab: servicios de lookup comunes (subtarea 8)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reemplazar las consultas `NombreDe`, `CodigoDe`, `OrdenDe` y de usuarios de `Class4` por un servicio cacheado.

## Cambios

- `ILookupService` / `LookupService`, `ILookupData` / `LookupData` (SQL parametrizado) y enum `TipoElemento`.
- Registro como singleton en Application e Infrastructure.

## Decisiones

- No encontrado o vacío devuelve cadena vacía, como el legacy; un usuario inexistente devuelve su código.
- `E3`, `E4` y `E17` se resuelven contra su elemento. El legacy los buscaba por error en `examenesdefL`;
  revisar al portar Prestaciones (subtareas 27 y 28).
- El id de paciente se compara como texto (tipo de la columna), no como número.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 241 de 241 correctas.

## Pendientes y limitaciones

- La caché no expira: los cambios hechos desde Neolab u otra estación se ven al reiniciar.
- Quien edite maestros o usuarios debe llamar `ILookupService.Invalidate()`.
- Seguridad: `Class4.LeerUbicacionWeb0` del legacy tiene otra credencial en texto plano que no figura en el
  plan; incluirla en la rotación.
- La ejecución se detiene antes de la subtarea 9, que depende de la decisión D2.
