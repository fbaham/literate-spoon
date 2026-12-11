# AliquaLab: parametrización del sistema, interfaz (subtarea 31)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Pantalla de parametrización del sistema.

## Cambios

- `ParametrizacionSistemaForm`, diálogos de imágenes y períodos; módulo habilitado.

## Decisiones

- Solo se envían los accesos remotos modificados.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 759 de 759 correctas.
- Aplicación en Release con datos inventados: guardado en las 8 pestañas, creación de un período y borrado de
  una imagen.

## Pendientes y limitaciones

- No portados "Crear JPG", "Buscar" y "Recopilar" de imágenes propias.
- `Ventana_MantencionWeb` pendiente de decisión.
