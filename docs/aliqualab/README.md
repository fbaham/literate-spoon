# AliquaLab

Aplicación de escritorio (Windows Forms, `net11.0-windows`) que reemplaza gradualmente a Neolab 2.0, el sistema legacy de
laboratorio clínico. Código en `src/Frontend/AliquaLab`; pruebas en `tests/Frontend/AliquaLab.Tests`. La paridad con el
legacy se sigue en [`MatrizParidad.md`](MatrizParidad.md) y el plan en `docs/planes/20261210154406_MigracionNeolabAliquaLab.md`.

## Advertencias

- **La base real contiene datos de pacientes.** Nunca se usa en pruebas ni en desarrollo sin autorización. Las pruebas
  levantan su propio SQL Server efímero.
- **Convive con Neolab.** Ambos programas usan la misma base (D1: sin cambios de esquema). AliquaLab respeta la marca de
  bloqueo del legacy al grabar órdenes (toma de muestras, recepción, transferencias) y no crea ni altera tablas.
- Ningún archivo versionado contiene cadenas de conexión ni claves. No agregues secretos a `appsettings.json`.

## Configuración

`appsettings.json` solo trae valores no secretos (direcciones de servicios, puertos). Las secciones son `Database`,
`Logging`, `Help` e `Integrations`.

### Base de datos

La cadena de conexión es `ConnectionStrings:LabDb`. Se entrega por:

1. **User secrets** (proyecto `AliquaLab`, `UserSecretsId` del `.csproj`), solo en compilaciones Debug:
   `dotnet user-secrets set "ConnectionStrings:LabDb" "<cadena>" --project src/Frontend/AliquaLab`.
2. **Variable de entorno** `ConnectionStrings__LabDb`.
3. Alternativa sin cadena completa: sección `Database` (`Server`, `Database`, `IntegratedSecurity`, `User`, `Password`,
   `Encrypt`, `TrustServerCertificate`). `User` y `Password` van también por user secrets o variables de entorno
   (`Database__Password`), nunca en el archivo.

Orden de prioridad (la última fuente gana):

1. Variables de entorno y `appsettings.json`.
2. En **Debug**, los user secrets pisan a las variables de entorno (en Release no se cargan).
3. El archivo protegido con DPAPI `%LOCALAPPDATA%\AliquaLab\connection.dat` (cifrado para el usuario de Windows) **tiene
   prioridad sobre toda la configuración anterior** si existe y se puede leer. Si hay una cadena inesperada, revisa ese
   archivo antes que los secretos.

Si falta la configuración, el arranque se cancela con un mensaje y se registra en la bitácora técnica.

### Claves de integraciones

Las claves FTP y de correo se guardan cifradas con DPAPI en `%LOCALAPPDATA%\AliquaLab\credentials.dat` (los accesos remotos
se capturan desde Parametrización del sistema; no se muestran). Si no hay clave allí, se leen de user secrets o variables de
entorno (por ejemplo `Integrations__Mail__Password`). Nunca de `appsettings.json`.

Claves de `appsettings.json` que existen hoy:

| Clave | Contenido |
|---|---|
| `Integrations:Exchanges:<dominio>` | `Url`, `Namespace` y `SendsSubdomain` de los servicios de intercambio (12 destinos). |
| `Integrations:Reports:<dominio>` | `Url` y `Namespace` del envío de informes (10 destinos). |
| `Integrations:Rayen` | `Environment` (vacío: no se envía nada; valores `produccion`, `pruebas` o `pruebas-plataforma`) y `Environments:<nombre>:Url`. |
| `Integrations:HospitalCastro:Services` | `Admission`, `BkLab` y `Fonasa` (`Url`, `Namespace`). |
| `Integrations:Ftp` | Vacío. Cada destino (`web`, `web2`, `web0`) se define como `Integrations:Ftp:<nombre>` con `Host`, `Port`, `BaseDirectory`, `Security`, `UserName`. |
| `Integrations:Mail` | `Host`, `Port` (587), `Security`; además `FromAddress`, `FromName` y `UserName` si se necesitan. |
| `Integrations:Devices` (sin valores en el archivo) | `BindAddress` (por omisión `127.0.0.1`), `MaxConnections`, `MaxMessageBytes`, `TimeoutSeconds`. |
| `Integrations:HospitalCastro:AdmissionUser` (sin valor en el archivo) | Usuario de admisión: user secrets o entorno. |
| `Help:ManualsPath` | Carpeta de manuales PDF; vacía usa la carpeta por omisión. |

Archivos locales en `%LOCALAPPDATA%\AliquaLab`: `logs` (bitácora técnica, sin datos de pacientes), `tmp` (documentos
temporales), `cola-equipos` (cola de lo recibido de los equipos), `connection.dat` y `credentials.dat`.

## Ejecución

```powershell
dotnet build src/Frontend/AliquaLab/AliquaLab.csproj
dotnet run --project src/Frontend/AliquaLab
```

La aplicación inicia sesión con el usuario del legacy y resuelve la estación por nombre de equipo. El menú muestra cada
módulo habilitado, "Sin permiso" o "Pendiente de migración" (deshabilitado). `dotnet build zentri-rad.slnx` incluye el
proyecto legacy `legacy/Neolab2.0_src`, que no compila con el SDK actual (`ResGen.exe not supported on .NET Core MSBuild`);
ese fallo no viene de AliquaLab: construye el `.csproj` de AliquaLab directamente.

## Pruebas

```powershell
dotnet test tests/Frontend/AliquaLab.Tests
```

Requieren **Docker**: usan Testcontainers (`Testcontainers.MsSql`) con un SQL Server efímero al que se aplica solo la
estructura de referencia, sin datos. Nunca apuntes las pruebas a una base real. Solo asserts nativos de NUnit.

## Estado por módulo

| Módulo | Estado |
|---|---|
| Shell, login, sesión, estación y permisos | Migrado |
| Pacientes (búsqueda, alta, modificación, importación, histórico) | Parcial: faltan eliminar, fusionar y unificar, recálculo de grupo etario, RUT ficticio, prefijo de red y grupos etarios |
| Usuarios | Parcial: falta la vista previa del pie de firma |
| Definiciones básicas, adicionales, constituyentes, complementarias y costos | Migrado |
| Valorización de prestaciones | Migrado |
| Definición de prestaciones | Pendiente: plan hijo Prestaciones (solo hay lectura de datos) |
| Parametrización del sistema y local | Migrado (mantención de la base web pendiente de decisión) |
| Formatos (informes, planillas, listados, etiquetas, comprobantes) | Migrado |
| Conexión y comunicación con equipos | Migrado |
| Control de calidad | Migrado |
| Cotizaciones, toma de muestras, recepción | Migrado |
| Transferencias e intercambios, auditoría de sesiones | Migrado |
| Respaldos | Descartado (a cargo del DBA, D9) |
| Ayuda | Migrado |
| Atención de rutina | Pendiente: plan hijo Atención |
| Citaciones | Pendiente: plan hijo Citaciones |
| Estadísticas (general, específica, valorizada) | Pendiente: plan hijo Estadísticas |
| Soporte y servidor | Pendiente de decisión (subtarea 33) |
| Ventanas Estaciones y Rayen, recursos gráficos | Sin subtarea asignada; ver `MatrizParidad.md` |

Los clientes de integración (SOAP de intercambio, informes, Rayen y Hospital de Castro; FTP; correo; TCP y puerto serie)
están implementados como servicios; su uso en pantalla depende de los módulos pendientes.

## Planes hijos

Siguen sin ejecutar y el plan principal permanece en `docs/planes`:

- `docs/planes/20261210233502_MigracionPrestaciones.md`
- `docs/planes/20261211104858_MigracionAtencion.md`
- `docs/planes/20261211110751_MigracionCitaciones.md`
- `docs/planes/20261211153002_MigracionEstadisticas.md`
