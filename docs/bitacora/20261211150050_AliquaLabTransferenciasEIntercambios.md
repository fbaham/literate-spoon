# AliquaLab: transferencias e intercambios (subtarea 44)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Migrar `Menu31_Transferencias` y `Menu33_Intercambios`.

## Cambios

- `TransferenciaService` e `IntercambioService`, acceso a datos y dos formularios.
- Transferencias: exportar e importar `ordenes.txt` en el formato legacy.
- Intercambios: exportar definiciones a archivos `.lab` e importar desde Excel.

## Decisiones

- Ninguno de los dos menús llama a SOAP ni a FTP (el plan lo suponía). Por eso no usan los clientes de las
  subtareas 16 y 17 ni existe una marca de "transmitido".
- Importar nunca pisa una orden existente, así que no se pisan resultados validados. Cada orden se graba
  completa o no se graba.
- Repetir una importación no duplica prestaciones ni pacientes, a diferencia del legacy.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 990 de 990 correctas.

## Pendientes y limitaciones

- No se ejecutó la aplicación aparte.
- No migrado: todo lo que borraba tablas completas (portapapeles y base web), exportar formatos de informe y
  pacientes a la web, importar resultados históricos desde Excel y los botones sin acción.
- El sexo de pacientes importados se graba "Femenino"/"Masculino" (el legacy usaba "F"/"M").
