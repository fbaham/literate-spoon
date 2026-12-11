# AliquaLab: clientes SOAP Rayen y Hospital de Castro (subtarea 17)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Consolidar los proxies de Rayen / Salud en Red y de Hospital de Castro.

## Cambios

- `IRayenClient`, `IHospitalCastroClient`, sus DTOs e implementaciones; ajustes al transporte SOAP.

## Decisiones

- `Integrations:Rayen:Environment` viene vacío: sin elegir ambiente no se envía nada.
- El usuario de admisión escrito en el legacy no se copió; va en `Integrations:HospitalCastro:AdmissionUser`.
- No se reintentan operaciones que puedan consumir o emitir datos.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 527 de 527 correctas, solo contra un servidor falso.

## Pendientes y limitaciones

- Formatos de respuesta deducidos del código legacy; validar contra un ambiente de pruebas real.
- Confirmar si Rayen de pruebas exige autenticación Windows (no soportada).
- Los servicios de Hospital de Castro usan HTTP sin cifrar con datos de pacientes.
