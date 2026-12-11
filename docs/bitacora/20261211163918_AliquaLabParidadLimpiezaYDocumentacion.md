# AliquaLab: paridad, limpieza y documentación (subtarea 50)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Cerrar el plan: revisar la matriz de paridad, retirar lo de desarrollo y documentar la operación.

## Cambios

- Nuevo `docs/aliqualab/README.md` (configuración, secretos, ejecución, pruebas, estado por módulo) y sección
  AliquaLab en el `README.md` del repositorio.
- Matriz recalculada por script: 47 migrados, 3 descartados, 46 pendientes y 7 por confirmar (103 filas).
- Retirado el menú "Desarrollo" (solo Debug) y su prueba.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 1106 de 1106 correctas.
- `dotnet build src/Frontend/AliquaLab/AliquaLab.csproj`: 0 advertencias, 0 errores.
- `dotnet build zentri-rad.slnx`: falla solo en el proyecto legacy (`ResGen.exe`), igual que en HEAD.
- Búsqueda de `password=|pwd=|user id=sa` en `src/Frontend/AliquaLab`: sin resultados.

## Pendientes y limitaciones

- El plan **no** pasa a `historico`: la subtarea 33 sigue pendiente y los planes hijos (Prestaciones, Atención,
  Citaciones, Estadísticas) no se han ejecutado.
- Filas sin dueño: partes faltantes de Usuarios y Pacientes, `Ventana_Estaciones`, `Ventana_Rayen` y los
  recursos. `Class4` y `Menu00_Base` no se marcaron migradas sin comparar método por método.
- Nada se probó contra la base real de pacientes.
