# AliquaLab: comunicación con equipos (subtarea 37)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Recibir tramas de analizadores y cargar resultados a las peticiones.

## Cambios

- `EquipoCommunicationService`, intérpretes (BF-6800, Advia 560, H9, Vitros 250), cola local cifrada, canales
  y `ComunicacionEquiposForm`.

## Decisiones

- Toda carga es manual, con vista previa y confirmación.
- No se cargan valores truncados o no numéricos, identificaciones repetidas, ni peticiones validadas,
  impresas o transmitidas.
- Como el legacy, sí se sobrescribe un resultado aún no validado.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 899 de 899 correctas, con tramas sintéticas.

## Pendientes y limitaciones

- **Antes de producción:** validar cada intérprete con tramas reales de cada equipo.
- La recepción es pasiva (sin ACK). En el legacy recibía un programa externo que no está en el código; si un
  analizador exige protocolo de respuesta, ese programa sigue siendo necesario.
- No migrados: controles de calidad, carga automática, Vitros sobre tramas capturadas por AliquaLab.
