# AliquaLab: usuarios, autenticación y sesión (subtarea 9)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Ingreso, sesión actual y registro de ingresos y cierres en `ingresosL`.

## Cambios

- Entidad `Usuario`, `IAuthenticationService`, `ICurrentSession`, `IPasswordHasher` y su puerto de datos.
- `AuthenticationService`, `AuthenticationData` y `LegacyPasswordHasher`; registros de DI.

## Decisiones

- D2 (usuario): mantener el formato legacy, sin cambiar el esquema.
- El plan dice que las claves usan `Class4.Codif`, pero el ingreso del legacy compara `usuariosL.acceso`
  en texto plano sin distinguir mayúsculas; `Codif` solo se usa en archivos de configuración. Se implementó
  el formato real. El texto del plan no se modificó.
- No se portaron las vías de ingreso ocultas del legacy (claves derivadas de la fecha, clave maestra,
  ingreso automático por archivo local).

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 280 de 280 correctas.

## Pendientes y limitaciones

- Las cuentas de soporte (`admin >= 2`) y los administradores con clave de menos de 4 caracteres no pueden
  ingresar en AliquaLab; definir cómo se dará soporte.
- Las claves siguen en texto plano en la base y las vías ocultas siguen activas en Neolab.
- Bloqueo por intentos fallidos, lista de usuarios y permisos por perfil quedan para las subtareas 10 y 11.
- La ejecución se detiene antes de la subtarea 10, que depende de la decisión D5.
