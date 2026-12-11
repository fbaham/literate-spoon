# AliquaLab: usuarios (subtarea 22)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Alta, perfil, firma, habilitación, procedencias web y listado de usuarios.

## Cambios

- `UsuarioService`, acceso a datos y pantallas; `IPasswordHasher.Hash` en formato legacy.
- La firma se guarda como el legacy: `imagenesL` y `usuariosL.ubicacion`.

## Decisiones

- Solo administradores con el atributo Usuarios. Un administrador no puede quitarse su propio acceso.
- El listado PDF es nuevo (el legacy no lo tenía).
- No portados: borrado masivo, "Subir" a la base web y acceso web por defecto.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 645 de 645 correctas.
- Aplicación en Release con datos inventados: alta, edición e ingreso con el usuario creado.

## Pendientes y limitaciones

- Sin probar en la aplicación real: eliminar, firma, listado PDF y procedencias web.
- Falta configurar `Integrations:Ftp:web` para procedencias web.
- La vista previa del pie de firma queda para la subtarea 34.
