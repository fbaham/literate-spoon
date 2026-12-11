# AliquaLab: ventana principal, ingreso y navegación (subtarea 11)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reemplazar `Menu00_Base` como ventana principal.

## Cambios

- `LoginForm`, `ShellForm`, `ModuleRegistration`, `IFormFactory` / `FormFactory`; `Program.cs` hace
  ingreso → menú. Eliminado `Form1`.

## Decisiones

- La verificación se hizo contra un SQL Server efímero con datos sintéticos, no contra el contenedor de
  desarrollo que pide el plan, porque este tiene datos reales.
- Un equipo no registrado no puede ingresar y no se escribe nada en la base.
- Los módulos sin permiso se muestran deshabilitados ("Sin permiso") en vez de ocultarse.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 358 de 358 correctas.
- Aplicación real en Release manejada por UI Automation: ingreso, menú según perfil y cierre, con
  `ingresosL` actualizado.

## Pendientes y limitaciones

- No migrados: registro de estaciones, cierre remoto desde auditoría, cierre al cambiar el día, lista de
  usuarios en el ingreso.
- No probados: cierre por apagado de Windows, fallo de red al cerrar sesión, uso manual con teclado.
- En Debug los user secrets pisan la variable de entorno `ConnectionStrings__LabDb`.
