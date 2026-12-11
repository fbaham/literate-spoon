# AliquaLab: estación, parámetros y permisos por perfil (subtarea 10)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Resolver la estación por nombre de equipo, leer parámetros y modelar los permisos por módulo.

## Cambios

- `Permission`, `Modulo`, `AuthorizationService`; `WorkstationService` y su puerto de datos.
- El formato de `usuariosL.perfil` (100 posiciones) quedó documentado en `Permission.cs`.

## Decisiones

- D5 (usuario): no migrar la protección anticopia. Tampoco la consulta remota de clientes excluidos.
- Una posición ausente en el perfil se considera denegada.
- El ingreso predeterminado solo se abre si el perfil permite ese módulo.
- No se portó el respaldo que registraba el nombre del equipo desde un archivo local.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 353 de 353 correctas.

## Pendientes y limitaciones

- La subtarea 33 supone un perfil de soporte que hoy nadie puede usar (ver subtarea 9).
- Conviene revisar en la base real los usuarios con clave fija que crea el legacy.
