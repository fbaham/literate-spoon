# AliquaLab: clientes SOAP de intercambio e informes (subtarea 16)

Plan: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Objetivo

Reemplazar las copias de proxies SOAP por dos clientes configurables por destino.

## Cambios

- `ILabExchangeClient`, `IReportDeliveryClient`, transporte SOAP común e `IntegrationOptions`.
- `appsettings.json`: 12 destinos de intercambio y 10 de informes, sin credenciales.

## Decisiones

- Cada destino configura su `Namespace`; solo dos reciben `subdominio` (`SendsSubdomain`).
- Solo se reintenta `TraerDesdeLab`; las demás podrían duplicar o perder mensajes.

## Validación

- `dotnet test tests/Frontend/AliquaLab.Tests`: 495 de 495 correctas, solo contra un servidor falso.

## Pendientes y limitaciones

- Las URL heredadas son HTTP sin autenticación y transportan datos de pacientes: confirmar si admiten HTTPS.
- Falta mapear `idweb` a destino y migrar los llamadores.
