# AliquaLab: control de calidad, datos y servicio (subtarea 47)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reglas, datos y servicio de `Menu44` y sus ventanas (lotes, controles, perfiles, límites, sesgos, números de
controles). La interfaz es la subtarea 48.

## Cambios

- `ControlCalidadService`, acceso a datos y reglas puras en dominio (Westgard, CuSum, coeficiente de variación,
  error total, límites).

## Decisiones

- Se conservan con pruebas defectos del legacy: 4/1s y 10/x avisan solo en el resultado exacto; el umbral de
  CuSum usa siempre la desviación del proveedor; los límites salen de valores ya redondeados; un CV de
  exactamente 0,25 queda sin clasificar.
- Se corrigen: preferencia desconocida, ausencia de mediciones, renombrar a un lote existente (el legacy
  borraba sus definiciones) y sesgo duplicado.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 1086 de 1086 correctas, con números inventados.

## Pendientes y limitaciones

- No migrados: borrado masivo de lotes y resultados, y la rama destructiva de rectificar.
- Sin interfaz (subtarea 48).
