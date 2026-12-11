# Plan: Migración de Neolab 2.0 (legacy) a AliquaLab con Clean Architecture

- **Rama:** `main`
- **Commit base:** `799e1c4 se agrega proyecto legacy`
- **Origen:** `legacy/Neolab2.0_src/Neolab 2.0.csproj` (ensamblado `Nobel`, WinForms .NET 2.0, x86).
- **Destino:** `src/Frontend/AliquaLab/AliquaLab.csproj` (WinForms `net11.0-windows`, hoy solo la plantilla `Form1`).
- **Datos:** SQL Server 2022 de `docker/sqlserver/docker-compose.yml` (contenedor `sqlserver`, puerto 1433) con
  las bases `labocenter` y `labcliente` restauradas desde `docker/sqlserver/sqlserver_data/*.bak`.
- **Referencia de arquitectura:** `src/Backend/ZentriRad.*` (capas Domain / Application / Infrastructure, servicios
  sin CQRS, DTOs con proyección explícita, validadores FluentValidation invocados dentro del servicio, excepciones de
  Application mapeadas en un único punto).

## Objetivo

Reescribir **todas** las funcionalidades de Neolab 2.0 dentro del proyecto AliquaLab, separando dominio, aplicación,
infraestructura y presentación en carpetas del mismo proyecto WinForms, con servicios inyectados, acceso a datos
parametrizado, configuración sin secretos en archivos versionados y librerías modernas con licencia permisiva. El
legacy queda solo como referencia de comportamiento: no se modifica ni se referencia desde AliquaLab.

## Alcance

**Incluye:** los 34 módulos de menú (`Menu00`…`Menu91`), las ~65 ventanas auxiliares (`Ventana_*`), las utilidades
(`Class4`, `impresion`, `Servidor`/`Cliente`), las integraciones SOAP, FTP, correo, puertos serie y TCP con equipos,
exportación/importación Excel, generación y visualización de PDF, impresión de etiquetas e informes.

**No incluye:** cambios al esquema de `labocenter` (ver decisión D1), reescritura del legacy, despliegue/instalador,
migración de datos históricos, y la base `labcliente` salvo lo que confirme la decisión D7.

**Restricción del usuario:** todo el código nuevo de la aplicación vive en `src/Frontend/AliquaLab`. La única
excepción propuesta es el proyecto de pruebas (decisión D4).

---

## Hallazgos de la exploración

### Código legacy
- Es código **descompilado** (ILSpy) de VB.NET: `Microsoft.VisualBasic.CompilerServices`, `Strings.Mid` (base 1),
  `Operators.CompareString`, `ProjectData`, campos `__ENCList`, formularios por `MyProject.Forms.X` (instancias
  globales). Sin comentarios ni nombres originales de variables locales (`text3`, `num7`…).
- Tamaño: 507 archivos `.cs`, ~800 mil líneas. 103 archivos en `Nobel/` concentran la lógica; el resto son proxies
  SOAP generados.
- Los formularios mezclan UI, reglas y SQL: `Menu23_Atencion.cs` tiene 183.853 líneas (diseñador hasta la ~39.750),
  763 métodos, 230 handlers y ~1.470 sentencias SQL literales. Le siguen `Menu11_Citaciones` (90.733),
  `Ventana_FormatoInformeSE` (36.208), `Menu41_EstadisticaGeneral` (27.908) y `Menu00_Base` (22.679, ~610 SQL).
- Acceso a datos: `OleDbConnection` con `Provider=SQLOLEDB` (o Jet/Access `.mdb` en "modo demo"), SQL armado por
  **concatenación de texto** (riesgo de inyección), sin transacciones visibles.
- Conexión: se lee de archivos locales con codificación propia (`Class4.LeerUbicacion2(ruta, archivo)`,
  `LeerUbicacion0(ruta, "lab.lab")`) y se puede reconfigurar desde `Ventana_Servidor` / `Ventana_Soporte`.
- **Credenciales embebidas** en el código legacy (`Nobel.My/MySettings.cs`, `Ventana_TomadeMuestras.cs`,
  `Menu61_DefinicionesBasicas.cs`): usuario `sa` con clave en texto plano hacia IPs públicas y privadas. No se copian
  a AliquaLab; se recomienda rotarlas (están en el historial de git desde `799e1c4`).
- Claves de usuario (`usuariosL.clave`) con codificación reversible (`Class4.Codif`: cada carácter +64). No es hash.
- Arranque (`Menu00_Base`): verifica conexión, ejecuta actualizaciones de esquema `ActualizarP1..P3` si cambió la
  versión, busca administrador, resuelve la **estación** por hostname (`parametroslocL`), valida **licencia**
  (`BuscarLicencia`/`ComprobarRegistro`, `Class4.FVencimiento`, `LeerSerieLogica` vía WMI), modo consulta, servidor
  web, y abre el módulo de "ingreso predeterminado" del usuario.
- Mapa de módulos y ventanas auxiliares que usa cada uno:

| Módulo | Archivo | Ventanas que abre |
|---|---|---|
| Base / inicio | `Menu00_Base` | Estaciones, Rayen, Servidor, Soporte |
| Citaciones | `Menu11_Citaciones` | BusquedaC, BusquedaCit, BusquedaS, Calendario, Exclusiones, Fechas, FechasconDetalle, Historico, HistoricoP, HistoricoPaciente, MantencionCitaciones, PlanillaLocal |
| Cotizaciones | `Menu12_Cotizaciones` | — |
| Toma de muestras | `Menu21_TomadeMuestras` | (TomadeMuestras, por confirmar) |
| Recepción | `Menu22_Recepcion` | — |
| Atención | `Menu23_Atencion` | ActualizarPaciente, BK, BusquedaC, BusquedaS, Colores, CorreoE, Eliminados, Etiquetas, Historico*, Imagenes, ImagenesRes, NumerosdeOrden, Ordenes, PdfsBK, TrazasHistorico |
| Transferencias / Respaldos / Intercambios / Auditoría | `Menu31`, `Menu32`, `Menu33`, `Menu35` | Archivos |
| Estadística general / específica / valorizada | `Menu41`, `Menu42`, `Menu43` | FormatoEG2, RelacionesEst, Archivos |
| Control de calidad | `Menu44` | Controles, Limites, Lotes, NumerosdeControles, Perfiles, Reglas, Sesgos |
| Parametrización sistema / local | `Menu51`, `Menu52` | Configuracion, ConfiguracionWebFtp, Imagenes, ImagenesPropias, MantencionWeb, Periodos, Soporte, Archivos |
| Formatos (informes, planillas, listados, etiquetas, comprobantes) | `Menu54`…`Menu58` | Distribucion |
| Definiciones (básicas, adicionales, constituyentes, costos, complementarias) | `Menu61`…`Menu65` | ProcedenciasWeb, MedicosWeb |
| Usuarios / Pacientes | `Menu66`, `Menu67` | ProcedenciasWeb, Archivos |
| Prestaciones definición / valorización | `Menu71`, `Menu72` | Estructuras, EstructurasPre, FormatoInformeCE/SE, FormatoIngreso, FormatoPlanilla, Grupos, SubGrupos, Similes, OrdenImpresion, Archivos |
| Equipos: conexión / comunicación | `Menu81`, `Menu82` | Equipos, EquiposWeb |
| Ayuda | `Menu91` | — |

  Sin referencia directa `Forms.X` (posible código muerto o instanciadas con `new`): `Ventana_ArchivosWeb`,
  `Ventana_Creacion`, `Ventana_EstadisticaSel`, `Ventana_Rutas`, `Ventana_TomadeMuestras`, `Form1C`, `Form1S`.
- Dependencias técnicas y en qué módulos aparecen:
  - Puerto serie (`SerialPort`): 11, 23, 52, Etiquetas, NumerosdeControles, Perfiles (impresoras de etiquetas y equipos).
  - TCP propio (`Servidor`/`Cliente`, hilos + `TcpListener`): comunicación entre estaciones/equipos.
  - FTP: 23, ArchivosWeb, MedicosWeb, ProcedenciasWeb. SMTP: CorreoE.
  - Excel por **Interop de Office** (11 archivos) y lectura de `.xls/.xlsx` por Jet/ACE OLEDB.
  - PDF: PdfSharp (8 archivos) y visor ActiveX `AxAcroPDF` (Ayuda, PdfsBK). Impresión `PrintDocument` (impresion, 23, 52).
  - `Process.Start` para abrir PDFs generados. Timers en 34 formularios (refrescos y relojes).
- Proxies SOAP (`SoapHttpClientProtocol`) duplicados por cliente con **el mismo contrato**:
  - `IntercambiosLocales` (14 copias, p. ej. `Nobel.cl.weblab.www.il`): `EnviarDatosLab`, `TraerDatosLab`,
    `EnviarDesdeLab`, `TraerDesdeLab`.
  - `EnvioInformes` (11 copias, `*.www.ei`): `InformeDesdeLab`.
  - `Laboratorio` de Rayen / Salud en Red (producción, pruebas y 3 variantes de `wsintegraciones`):
    `ObtenerOrdenesXFecha`, `ObtenerOrdenExamenPorNumero/PorPaciente`, `NotificarAceptacionOrden`,
    `NotificarRechazoOrden`, `NotificarPreInforme`, `NotificarResultados`.
  - Hospital de Castro: `swconsultaadmision` (admisión, epicrisis, traslados, protocolos), `procesosbklab`
    (envío/recepción de archivos de examen), `ServicioCertificadoFonasa`.

### Bases de datos (contenedor `sqlserver`)
- `labocenter` (compatibilidad 120, ~3 GB): **320 tablas, ninguna con clave primaria**, sin vistas ni
  procedimientos. Es la base que usa Neolab.
  - Tablas particionadas **por mes con nombre dinámico**: `ordenesLAAAAMM`, `peticionesLAAAAMM`, `logsLAAAAMM`,
    `instanciaslogLAAAAMM`, `cargaslogLAAAAMM`, `comandosLAAAAMM`. Además índices globales (`ordenesL`, ~900 mil filas;
    `_ordenesLhistorico`, `ordenesLbak`).
  - **El esquema cambia entre meses**: `peticionesL` tiene 80, 85, 86 o 133 columnas según el período;
    `ordenesL` 31, 35 o 39.
  - Muy desnormalizada: `peticionesL*` con `resultado1..resultado100`; `ordenesL*` con `elemento1..elemento16`;
    `parametrosgloL` con 144 columnas y una fila; `bloqueosL` con 251 columnas.
  - Datos reales de pacientes (`pacientesL`: 1,3 millones de filas). **Nunca** se usan en pruebas, logs ni bitácoras.
- `labcliente` (compatibilidad 100): 218 tablas, 113 procedimientos (`Medicenter_*`, `RAN_*`, `KL_*`, `GLW_*`),
  tablas `movMMAA`/`refMMAA` hasta 2016. El legacy apenas la menciona (`Ventana_Soporte`, `Menu41`): parece otro
  sistema o un histórico.

### AliquaLab (estado real)
- `AliquaLab.csproj`: `net11.0-windows`, `Nullable` e `ImplicitUsings` habilitados, sin paquetes.
- Solo `Program.cs` (plantilla) y `Form1`. Ya está en `zentri-rad.slnx` bajo `/src/Frontend/`.
- No existe proyecto de pruebas para AliquaLab.

---

## Decisiones pendientes (preguntar antes de ejecutar las subtareas que dependen de ellas)

| Id | Decisión | Recomendación | Bloquea |
|---|---|---|---|
| D1 | ¿AliquaLab trabaja sobre el esquema actual de `labocenter` sin modificarlo (convivencia con Neolab) o sobre un esquema nuevo con migración de datos? | **Esquema actual, sin cambios**, para convivir con Neolab durante la transición. Acceso con **Dapper + Microsoft.Data.SqlClient** (EF Core no encaja: no hay claves primarias y las tablas mensuales cambian de nombre y columnas). | Todas desde la 5 |
| D2 | Claves de usuario: ¿mantener la codificación reversible del legacy o migrar a hash? | Mientras convivan, **verificar con el formato legacy** detrás de `IPasswordHasher`; migrar a hash (PBKDF2 de .NET) cuando se retire Neolab, con una columna nueva (requiere romper D1). | 9 |
| D3 | Configuración de conexión: ¿leer los archivos cifrados del legacy (`lab.lab` y similares) o configurar de nuevo? | Configuración nueva en `appsettings.json` (sin secretos) + user secrets en desarrollo + archivo local protegido con **DPAPI** en producción. Un importador opcional lee una vez el archivo legacy. | 4 |
| D4 | Pruebas: el pedido dice "solo AliquaLab", pero `CLAUDE.md` exige pruebas. | Crear `tests/Frontend/AliquaLab.Tests` (NUnit + Testcontainers.MsSql con esquema sin datos). Es código de prueba, no de la aplicación. Si se rechaza, las verificaciones quedan en compilación + prueba manual documentada. | 6 en adelante |
| D5 | Licenciamiento del legacy (registro, vencimiento, serie de hardware por WMI): ¿se migra? | No migrar la protección anticopia; conservar solo el nombre de cliente y los datos que se muestran. | 10 |
| D6 | Modo Access/Jet (`.mdb`, "demo") y lectura de Excel por Jet/ACE: ¿se conservan? | **Eliminar** Jet: solo SQL Server; Excel con ClosedXML. | 4, 14 |
| D7 | Base `labcliente`: ¿forma parte del alcance? | Fuera de alcance salvo las consultas puntuales que usen `Menu41`/`Ventana_Soporte`; confirmar con el usuario. | 41 |
| D8 | Visor de PDF embebido (reemplazo de `AxAcroPDF`). | Abrir con el visor predeterminado del sistema; si se requiere embebido, WebView2 (evaluar licencia del runtime). | 15 |
| D9 | `Menu32_Respaldos` hace respaldos de base desde el cliente. ¿Se mantiene en la app? | Mantener solo exportaciones funcionales; los respaldos de SQL Server los hace el DBA. | 39 |

---

## Diseño

### Estructura de carpetas dentro de `src/Frontend/AliquaLab`

```
AliquaLab/
  Program.cs                      host genérico + DI; arranca el Shell
  appsettings.json                configuración sin secretos (copiada a la salida)
  Domain/
    Common/                       ValueObject, excepciones de dominio
    ValueObjects/                 Rut, PeriodoMensual, FechaLegacy, NombrePersona, Edad
    Entities/                     Paciente, Orden, Peticion, Examen, Usuario, Estacion, ...
    Enums/                        EstadoOrden, TipoElemento, Modulo, ...
  Application/
    Common/
      Interfaces/                 I<Feature>Service, I<Feature>Data, IDbConnectionFactory, ICurrentSession,
                                  IPdfService, ISpreadsheetService, IPrinterService, IMailSender, IFileTransfer, ...
      Exceptions/                 ValidationException, NotFoundException, ForbiddenAccessException, ConflictException
      Models/                     PaginatedList<T>, Result, LookupItem
      Time/                       ClinicalCalendar (America/Santiago)
      Validation/                 ValidatorExtensions
      Security/                   Permission, Modulo, reglas de perfil
    Features/<Feature>/{Services,Dtos,Validation,Models}
    DependencyInjection.cs
  Infrastructure/
    Configuration/                opciones tipadas, almacén DPAPI
    Data/
      SqlConnectionFactory.cs
      Legacy/                     MonthlyTableResolver, LegacySchemaCatalog, conversores de fechas/strings legacy
      Features/<Feature>/         implementaciones I<Feature>Data con Dapper (SQL parametrizado)
      Schema/labocenter.schema.sql  DDL de referencia, sin datos
    Documents/                    Pdf (PDFsharp), Spreadsheets (ClosedXML), Printing, Labels
    Integrations/
      Soap/                       IntercambiosLocales, EnvioInformes, Rayen, HospitalCastro
      Ftp/, Mail/, Devices/       (puerto serie, TCP)
    DependencyInjection.cs
  Presentation/
    Shell/                        LoginForm, ShellForm (menú), barra de estado
    Common/                       FormBase, IFormFactory, diálogos (Fechas, Período, Calendario, Archivos)
    Features/<Feature>/           formularios y controles por funcionalidad
    DependencyInjection.cs
```

Namespaces `AliquaLab.Domain`, `AliquaLab.Application`, `AliquaLab.Infrastructure`, `AliquaLab.Presentation`.
**Ojo:** el namespace `AliquaLab.Application` oculta `System.Windows.Forms.Application` dentro de `AliquaLab.*`; en
`Program.cs` y donde haga falta usa `global::System.Windows.Forms.Application`.

### Reglas de dependencia (sin proyectos separados, se cuidan por convención y por prueba)
- `Domain` no usa nada de `Application`, `Infrastructure`, `Presentation`, WinForms ni SqlClient.
- `Application` no usa `Infrastructure`, `Presentation`, WinForms, Dapper ni SqlClient.
- `Presentation` solo habla con interfaces de `Application/Common/Interfaces`; nunca con SQL.
- Una prueba de arquitectura (reflexión sobre namespaces) falla si se rompe alguna regla (subtarea 6).

### Patrones
- **Servicios por funcionalidad**, sin CQRS, sin MediatR ni AutoMapper (igual que la API de referencia).
- Acceso a datos: como no hay `DbContext`, cada funcionalidad define en Application un puerto de datos
  `I<Feature>Data` (consultas y comandos de esa funcionalidad, no un repositorio por entidad) implementado en
  `Infrastructure/Data/Features/<Feature>` con Dapper. Todo SQL **parametrizado**; los nombres de tabla mensual solo
  salen de `MonthlyTableResolver` (lista blanca + verificación en `sys.tables`).
- Escrituras compuestas en transacción; correlativos (`correlativosL`) con `UPDLOCK, HOLDLOCK` para no duplicar
  números mientras Neolab siga escribiendo en la misma base.
- DTOs con proyección explícita; validadores FluentValidation invocados dentro del servicio.
- Errores: el servicio lanza excepciones de Application; `FormBase` las traduce a mensajes en español en un solo
  lugar. Nada de `MessageBox` en servicios.
- Tiempo: `TimeProvider` inyectado y `ClinicalCalendar`; nunca `DateTime.Now`.
- UI: formularios creados por `IFormFactory` con un scope de DI por formulario (se libera al cerrar); handlers
  `async` sin bloquear el hilo de UI; se reemplazan las instancias globales `MyProject.Forms.X`.
- Sin `Microsoft.VisualBasic`: al portar, traducir `Strings.Mid` (base 1), `CompareString(..., TextCompare:false)`
  (ordinal) y `Conversions.*` con su semántica exacta.
- Textos de UI y mensajes en español; identificadores en inglés o en el término de negocio ya establecido
  (`Peticion`, `Prestacion`), de forma consistente.

### Paquetes propuestos (validar licencia al agregarlos)
`Microsoft.Extensions.Hosting` (MIT), `Microsoft.Data.SqlClient` (MIT), `Dapper` (Apache-2.0), `FluentValidation`
(Apache-2.0), `PDFsharp` 6 (MIT), `ClosedXML` (MIT), `System.IO.Ports` (MIT), `FluentFTP` (MIT), `MailKit` (MIT),
`System.ServiceModel.Http` (MIT), `Serilog.Extensions.Hosting` + `Serilog.Sinks.File` (Apache-2.0). Pruebas:
`NUnit`, `Testcontainers.MsSql` (MIT), `Respawn` (Apache-2.0). Sin FluentAssertions.

### Matriz de paridad
`docs/aliqualab/MatrizParidad.md` lista cada archivo legacy de `Nobel/` (y cada grupo de proxies) con su
funcionalidad destino, subtarea y estado (`pendiente` / `migrado` / `descartado (motivo)`). Es la fuente para
afirmar que se migró "la totalidad". Cada subtarea funcional la actualiza.

### Planes hijos
`Menu23_Atencion`, `Menu11_Citaciones`, `Menu71` + sus ventanas de formato, y `Menu41`/`Menu42` son demasiado
grandes para planificarlos a ciegas. Cada uno tiene una subtarea de **inventario de casos de uso** que genera un plan
hijo en `docs/planes/` con sus propias subtareas atómicas. Este plan solo cubre el inventario y la base común de esos
módulos.

### Skills y pasos de `CLAUDE.md`
- `actualizar-docs-api` y `actualizar-permisos-keycloak`: **no aplican** (AliquaLab no expone API ni usa Keycloak).
- Migraciones EF: **no aplican** bajo D1. Si se aprueba cambiar el esquema (p. ej. D2), se hará con scripts SQL
  versionados en `Infrastructure/Data/Schema/Changes/` y una subtarea propia.
- Bitácora obligatoria al terminar cada subtarea (`docs/bitacora/AAAAMMDDHHMMSS_Titulo.md`).

---

## Fase 1 — Fundaciones

### - [x] Subtarea 1: Estructura de carpetas, paquetes base y host genérico
- **Objetivo:** AliquaLab arranca con `Microsoft.Extensions.Hosting`, DI y logging, y tiene las carpetas de capas.
- **Archivos:**
  - `src/Frontend/AliquaLab/AliquaLab.csproj`: paquetes `Microsoft.Extensions.Hosting`, `Serilog.Extensions.Hosting`,
    `Serilog.Sinks.File`; `UserSecretsId`; `appsettings.json` con `CopyToOutputDirectory`.
  - `src/Frontend/AliquaLab/Program.cs`: `Host.CreateApplicationBuilder`, `AddApplication()`, `AddInfrastructure()`,
    `AddPresentation()`; `global::System.Windows.Forms.Application.Run(...)` con el formulario resuelto por DI; captura
    de excepciones no controladas (`ThreadException`, `UnhandledException`) hacia el log.
  - `src/Frontend/AliquaLab/Application/DependencyInjection.cs`, `Infrastructure/DependencyInjection.cs`,
    `Presentation/DependencyInjection.cs`: métodos de extensión vacíos sobre `IHostApplicationBuilder`.
  - `src/Frontend/AliquaLab/appsettings.json`: secciones vacías `Database`, `Logging`, `Integrations` (sin secretos).
- **Restricciones:** mantener `Form1` hasta la subtarea 11; no referenciar el proyecto legacy; logs en
  `%LOCALAPPDATA%\AliquaLab\logs`, nunca con datos de pacientes.
- **Verificación:** `dotnet build src/Frontend/AliquaLab/AliquaLab.csproj` sin advertencias nuevas y
  `dotnet run --project src/Frontend/AliquaLab` abre la ventana y crea el archivo de log.

### - [x] Subtarea 2: Matriz de paridad
- **Objetivo:** inventario completo legacy → destino para controlar la migración total.
- **Archivos:** `docs/aliqualab/MatrizParidad.md` (crear) con una fila por archivo de `legacy/Neolab2.0_src/Nobel/`
  y una por grupo de proxies SOAP: archivo, líneas, módulo destino (`Features/<Feature>`), subtarea, estado.
- **Restricciones:** marcar como "por confirmar" las ventanas sin referencia directa (`Ventana_ArchivosWeb`,
  `Ventana_Creacion`, `Ventana_EstadisticaSel`, `Ventana_Rutas`, `Ventana_TomadeMuestras`, `Form1C`, `Form1S`) tras
  buscar `new Ventana_X` en el legacy; `Class1` (efecto fade) se marca "descartado: cosmético".
- **Verificación:** el número de filas de archivos coincide con
  `(Get-ChildItem legacy/Neolab2.0_src/Nobel -Filter *.cs).Count` (103).

### - [x] Subtarea 3: Núcleo común de Application
- **Objetivo:** excepciones, validación, tiempo y modelos compartidos, como en la API de referencia.
- **Archivos:**
  - `Application/Common/Exceptions/{ValidationException,NotFoundException,ForbiddenAccessException,ConflictException}.cs`.
  - `Application/Common/Validation/ValidatorExtensions.cs` (`ValidateAndThrowAsync`), paquete `FluentValidation`.
  - `Application/Common/Time/ClinicalCalendar.cs` (America/Santiago, límites de día seguros ante cambio de horario);
    registrar `TimeProvider.System` en `Application/DependencyInjection.cs`.
  - `Application/Common/Models/{PaginatedList,LookupItem}.cs`.
- **Restricciones:** copiar la forma de `src/Backend/ZentriRad.Application/Common`, no el namespace; sin
  dependencias de WinForms.
- **Verificación:** `dotnet build src/Frontend/AliquaLab/AliquaLab.csproj`.

### - [x] Subtarea 4: Value objects del dominio portados de `Class4`
- **Objetivo:** llevar las funciones puras de `Class4` a tipos de dominio probables.
- **Archivos:**
  - `Domain/ValueObjects/Rut.cs`: `DigitoVerificador`, `RutsinPuntos`, `RutsinFormato`, `RutconFormato`,
    `SoloNumeros`; `TryParse` y formato.
  - `Domain/ValueObjects/PeriodoMensual.cs`: año-mes, `ToTableSuffix()` → `AAAAMM`, desde fecha (`Class4.mensual`).
  - `Domain/ValueObjects/FechaLegacy.cs`: conversión de los formatos de texto legacy (`FechaconFormato`,
    `FAbsoluta`/`FAbsolutaF`, `HAbsoluta`, `FechaLegible`, `HoraLegible`) a `DateOnly`/`TimeOnly`.
  - `Domain/ValueObjects/Edad.cs`: `edad`, `EdadActual`, `EdadActualAA`, `DiasCumplidos`; y `NombrePersona.cs`
    (`NombreLegible`, `NombreFiltrado`).
- **Restricciones:** reproducir exactamente la semántica legacy (base 1, rangos, casos borde de fechas inválidas);
  la fecha actual entra como parámetro, nunca `DateTime.Now`.
- **Verificación:** compilación; si D4 se aprueba, sus pruebas se escriben en la subtarea 6.

### - [x] Subtarea 5: Configuración y conexión a SQL Server (depende de D1, D3, D6)
- **Objetivo:** conexión segura y configurable, sin secretos en archivos versionados.
- **Archivos:**
  - `Application/Common/Interfaces/IDbConnectionFactory.cs` (`Task<DbConnection> OpenAsync(CancellationToken)`).
  - `Infrastructure/Configuration/DatabaseOptions.cs` (servidor, base, autenticación; validación de opciones al inicio).
  - `Infrastructure/Configuration/ProtectedSettingsStore.cs`: guarda/lee la cadena con DPAPI (`CurrentUser`) en
    `%LOCALAPPDATA%\AliquaLab`; en desarrollo se usan user secrets (`ConnectionStrings:LabDb`).
  - `Infrastructure/Data/SqlConnectionFactory.cs` y registro en `Infrastructure/DependencyInjection.cs`
    (paquetes `Microsoft.Data.SqlClient`, `Dapper`).
- **Restricciones:** `TrustServerCertificate` solo en desarrollo; nunca loguear la cadena; sin Jet/OLEDB.
- **Verificación:** con el contenedor arriba y user secrets configurados, un chequeo de inicio
  (`SELECT 1` + existencia de `parametrosgloL`) registra "conexión OK" en el log; con credenciales erróneas muestra
  un mensaje claro y no se cae.

### - [x] Subtarea 6: Proyecto de pruebas y esquema de referencia sin datos (depende de D4)
- **Objetivo:** probar servicios contra un SQL Server efímero con el esquema real y datos sintéticos.
- **Archivos:**
  - `src/Frontend/AliquaLab/Infrastructure/Data/Schema/labocenter.schema.sql`: DDL generado desde el contenedor
    (solo estructura: tablas no mensuales + una tabla por cada variante de columnas de las mensuales). Sin `INSERT`.
  - `tests/Frontend/AliquaLab.Tests/AliquaLab.Tests.csproj` (`net11.0-windows`, NUnit, Testcontainers.MsSql, Respawn)
    y agregarlo a `zentri-rad.slnx`.
  - `tests/Frontend/AliquaLab.Tests/Infrastructure/LabDatabaseFixture.cs`: levanta MsSql, aplica el esquema, reinicia
    por prueba, helpers para semillas sintéticas y para resolver servicios en un scope.
  - `tests/Frontend/AliquaLab.Tests/Architecture/LayerDependencyTests.cs` y
    `tests/Frontend/AliquaLab.Tests/Domain/ValueObjectsTests.cs` (cubre la subtarea 4).
- **Restricciones:** nunca apuntar al contenedor de desarrollo ni copiar filas reales; solo asserts nativos de NUnit;
  `await` en `Assert.ThrowsAsync`.
- **Verificación:** `dotnet test tests/Frontend/AliquaLab.Tests` en verde (requiere Docker).

### - [x] Subtarea 7: Tablas mensuales y catálogo de esquema legacy
- **Objetivo:** resolver de forma segura `ordenesLAAAAMM`, `peticionesLAAAAMM`, `logsLAAAAMM`, etc., y tolerar las
  diferencias de columnas entre meses.
- **Archivos:**
  - `Application/Common/Interfaces/IMonthlyTableResolver.cs`.
  - `Infrastructure/Data/Legacy/MonthlyTableResolver.cs`: lista blanca de prefijos (`ordenesL`, `peticionesL`,
    `logsL`, `instanciaslogL`, `cargaslogL`, `comandosL`) + sufijo `PeriodoMensual`; verifica en `sys.tables` con caché;
    rangos de períodos para consultas que cruzan meses; creación de la tabla del mes nuevo copiando la estructura de
    la última, si el legacy lo hace (confirmar en `Menu00_Base`/`Menu23`).
  - `Infrastructure/Data/Legacy/LegacySchemaCatalog.cs`: columnas disponibles por tabla (caché) para armar `SELECT`
    solo con columnas existentes.
  - `tests/Frontend/AliquaLab.Tests/Infrastructure/MonthlyTableResolverTests.cs`.
- **Restricciones:** un nombre fuera de la lista blanca o inexistente lanza excepción; nunca concatenar texto de
  usuario en SQL.
- **Verificación:** `dotnet test tests/Frontend/AliquaLab.Tests --filter "FullyQualifiedName~MonthlyTableResolver"`.

### - [x] Subtarea 8: Servicios de lookup comunes (`NombreDe`, `CodigoDe`)
- **Objetivo:** reemplazar `Class4.NombreDe/CodigoDe/OrdenDe/NombreDeUsuario/CodigoDeUsuario` (consultas repetidas
  en todos los formularios) por un servicio cacheado.
- **Archivos:** `Application/Common/Interfaces/ILookupService.cs`, `Application/Features/Lookups/Services/LookupService.cs`,
  `Application/Common/Interfaces/ILookupData.cs`, `Infrastructure/Data/Features/Lookups/LookupData.cs`, prueba en
  `tests/.../Features/Lookups/LookupServiceTests.cs`.
- **Restricciones:** los 10 tipos de elemento de `Menu00_Base` (Centro, Sección, SubSección, Categoría, Programa,
  Previsión, Médico, Servicio, Toma de Muestra, Convenio) como enum `TipoElemento`; invalidar caché al editar maestros.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Lookups"`.

### - [x] Subtarea 9: Usuarios, autenticación y sesión (depende de D2)
- **Objetivo:** login, sesión actual y registro de ingresos/cierres equivalentes a `ingresosL` y `Class4.IngresoDe`,
  `CierrePara`, `CerrarSesion`, `EsAdmin`, `EsSoporte`, `EsEspecialista`.
- **Archivos:**
  - `Domain/Entities/Usuario.cs` (mapeo lógico de `usuariosL`: código, nombre, perfil, habilitado, función, correo).
  - `Application/Common/Interfaces/{ICurrentSession,IPasswordHasher,IAuthenticationService}.cs`.
  - `Application/Features/Authentication/Services/AuthenticationService.cs` (+ `Dtos`, `Validation`).
  - `Infrastructure/Data/Features/Authentication/AuthenticationData.cs` y
    `Infrastructure/Security/LegacyPasswordHasher.cs` (verificación compatible con `Codif`).
- **Restricciones:** comparación de claves en tiempo constante; mensaje genérico ante usuario o clave inválidos;
  nunca loguear la clave; usuario deshabilitado no entra.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Authentication"` (éxito, clave inválida,
  usuario deshabilitado, registro en `ingresosL`).

### - [x] Subtarea 10: Estación, parámetros globales/locales y permisos por perfil (depende de D5)
- **Objetivo:** resolver la estación por hostname, leer `parametrosgloL`/`parametroslocL`, modo consulta y el
  modelo de permisos por módulo.
- **Archivos:**
  - `Application/Common/Security/{Modulo,Permission}.cs` y `Application/Common/Interfaces/IAuthorizationService.cs`
    (interpretar `usuariosL.perfil`/`acceso`/`admin` tal como lo hace el legacy; documentar el formato hallado).
  - `Application/Features/Workstation/Services/WorkstationService.cs` (`BuscarNombreEstacion`, `EsServidor`,
    `InteraccionDe`, `EstadoCliente`, ingreso predeterminado).
  - `Infrastructure/Data/Features/Workstation/WorkstationData.cs`.
  - prueba `tests/.../Features/Workstation/WorkstationServiceTests.cs`.
- **Restricciones:** no portar `ActualizarP1..P3` (cambios de esquema desde el cliente) ni la licencia (D5) sin
  aprobación; `parametrosgloL` se mapea solo con las columnas que usen las funcionalidades (catálogo de la
  subtarea 7).
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Workstation"`.

### - [x] Subtarea 11: Shell, login y navegación
- **Objetivo:** reemplazar `Menu00_Base` como ventana principal.
- **Archivos:**
  - `Presentation/Shell/LoginForm.cs` (+ `.Designer.cs`).
  - `Presentation/Shell/ShellForm.cs` (+ `.Designer.cs`): menú con los grupos del legacy (Operaciones, Procesos,
    Estadísticas, Parametrización, Formatos, Definiciones, Prestaciones, Equipos, Ayuda), habilitado según
    `IAuthorizationService`; barra de estado con estación, usuario, fecha y servidor; abre el ingreso predeterminado.
  - `Presentation/Common/IFormFactory.cs` + `FormFactory.cs` (scope de DI por formulario).
  - `Program.cs`: login → shell; eliminar `Form1.*`.
- **Restricciones:** un solo formulario por módulo abierto a la vez (como las instancias globales del legacy) pero
  sin estado estático; los módulos aún no migrados aparecen deshabilitados con "Pendiente de migración".
- **Verificación:** `dotnet run --project src/Frontend/AliquaLab` contra el contenedor: login con un usuario de
  prueba creado para desarrollo, el menú respeta el perfil y el cierre registra la salida en `ingresosL`.

### - [x] Subtarea 12: Base de formularios y diálogos comunes
- **Objetivo:** infraestructura de UI reutilizable.
- **Archivos:**
  - `Presentation/Common/FormBase.cs`: carga asíncrona, indicador de ocupado, cancelación al cerrar, traducción de
    excepciones de Application a mensajes en español.
  - `Presentation/Common/Dialogs/DateRangeDialog.cs` (reemplaza `Ventana_Fechas` y `Ventana_FechasconDetalle`),
    `PeriodDialog.cs` (`Ventana_Periodos`), `CalendarDialog.cs` (`Ventana_Calendario`).
  - `Presentation/Common/Dialogs/IFileDialogService.cs` + implementación (`Ventana_Archivos`).
- **Restricciones:** controles estándar de WinForms, sin suites de terceros de pago; textos en español.
- **Verificación:** compilación y prueba manual de cada diálogo desde un menú de desarrollo en `ShellForm`
  (visible solo en Debug).

## Fase 2 — Infraestructura transversal

### - [x] Subtarea 13: Excel con ClosedXML (depende de D6)
- **Objetivo:** reemplazar Office Interop y la lectura Jet/ACE de planillas.
- **Archivos:** `Application/Common/Interfaces/ISpreadsheetService.cs` (exportar `IEnumerable<T>`/tabla, importar
  filas con encabezado), `Infrastructure/Documents/Spreadsheets/ClosedXmlSpreadsheetService.cs`, registro DI, prueba
  `tests/.../Infrastructure/SpreadsheetServiceTests.cs`.
- **Restricciones:** no requerir Office instalado; leer `.xlsx`; `.xls` antiguo solo si se confirma necesidad.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Spreadsheet"` (ida y vuelta de un archivo sintético).

### - [x] Subtarea 14: PDF, visor e impresión (depende de D8)
- **Objetivo:** generación de PDF (PDFsharp 6), apertura del documento y abstracción de impresión.
- **Archivos:** `Application/Common/Interfaces/{IPdfService,IDocumentViewer,IPrinterService}.cs`,
  `Infrastructure/Documents/Pdf/PdfSharpService.cs`, `Infrastructure/Documents/Printing/WinFormsPrinterService.cs`
  (port de `impresion.cs`), `Infrastructure/Documents/ShellDocumentViewer.cs`.
- **Restricciones:** archivos temporales en `%LOCALAPPDATA%\AliquaLab\tmp` y limpieza al salir; no depender de
  Acrobat; los PDF con datos de pacientes no se dejan en carpetas compartidas.
- **Verificación:** prueba que genera un PDF sintético y valida páginas/tamaño; prueba manual de impresión a
  "Microsoft Print to PDF".

### - [x] Subtarea 15: Impresión de etiquetas y dispositivos serie
- **Objetivo:** etiquetas de código de barras por puerto serie / impresora (`Ventana_Etiquetas`, `etiquetasL`
  `cmd1..cmd15`, `Menu52` puertos).
- **Archivos:** `Application/Common/Interfaces/ILabelPrinter.cs`, `Infrastructure/Integrations/Devices/SerialPortChannel.cs`
  (`System.IO.Ports`), `Infrastructure/Documents/Labels/LabelPrinter.cs` (plantilla `etiquetasL` → comandos),
  prueba con canal falso.
- **Restricciones:** puerto y formato desde `parametroslocL` de la estación; timeouts y reintentos acotados; sin
  bloquear la UI.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~LabelPrinter"` (comandos generados para una
  plantilla sintética).

### - [x] Subtarea 16: Cliente SOAP `IntercambiosLocales` y `EnvioInformes` consolidados
- **Objetivo:** reemplazar 25 copias de proxies por dos clientes configurables por destino.
- **Archivos:** `Application/Common/Interfaces/{ILabExchangeClient,IReportDeliveryClient}.cs`,
  `Infrastructure/Integrations/Soap/IntercambiosLocales/IntercambiosLocalesClient.cs`,
  `Infrastructure/Integrations/Soap/EnvioInformes/EnvioInformesClient.cs`, `Infrastructure/Configuration/IntegrationOptions.cs`
  (`Integrations:Exchanges:<nombre>:Url`, uno por cada dominio legacy).
- **Restricciones:** mismos `SoapAction` y namespace (`http://www.examenesenlinea.cl/`); `HttpClient` con timeout y
  reintentos; credenciales, si las hay, fuera de archivos versionados; pruebas con servidor falso, nunca contra los
  servicios reales.
- **Verificación:** prueba que valida el sobre SOAP generado y el parseo de una respuesta sintética por operación.

### - [x] Subtarea 17: Clientes SOAP Rayen / Salud en Red y Hospital de Castro
- **Objetivo:** consolidar `RayenWebReference`, `RayenWebReferencePruebas`, `saludenred.*` (4 variantes) y los 3
  servicios de Hospital de Castro.
- **Archivos:** `Application/Common/Interfaces/{IRayenClient,IHospitalCastroClient}.cs`,
  `Infrastructure/Integrations/Soap/Rayen/RayenClient.cs` (+ tipos `Type*`/`Parametro*`/`Respuesta*` como DTOs),
  `Infrastructure/Integrations/Soap/HospitalCastro/HospitalCastroClient.cs`.
- **Restricciones:** ambiente (producción/pruebas) por configuración, no por clase duplicada; las variantes
  `prepwsintegraciones`/`wsintegraciones` se comparan antes de unificarlas.
- **Verificación:** pruebas de serialización con respuestas sintéticas.

### - [x] Subtarea 18: FTP y correo
- **Objetivo:** reemplazar `FtpWebRequest` (23, MedicosWeb, ProcedenciasWeb, ArchivosWeb) y `SmtpClient` (CorreoE).
- **Archivos:** `Application/Common/Interfaces/{IFileTransfer,IMailSender}.cs`,
  `Infrastructure/Integrations/Ftp/FluentFtpFileTransfer.cs`, `Infrastructure/Integrations/Mail/MailKitMailSender.cs`,
  opciones en `IntegrationOptions`.
- **Restricciones:** FTPS/SMTP con TLS cuando el servidor lo admita; credenciales vía almacén protegido.
- **Verificación:** pruebas con dobles; prueba manual opcional contra un servidor local de desarrollo.

### - [x] Subtarea 19: Comunicación TCP con equipos y estaciones
- **Objetivo:** reemplazar `Servidor.cs`/`Cliente.cs` (hilos manuales) por un servicio asíncrono.
- **Archivos:** `Application/Common/Interfaces/IDeviceChannel.cs`, `Infrastructure/Integrations/Devices/TcpDeviceServer.cs`,
  `TcpDeviceClient.cs` (`TcpListener`/`TcpClient` async, `CancellationToken`, eventos de conexión, datos y cierre).
- **Restricciones:** apagar limpio al cerrar la app; protocolo idéntico al legacy (revisar `Form1C`/`Form1S`).
- **Verificación:** prueba de ida y vuelta local servidor ↔ cliente.

## Fase 3 — Maestros y definiciones

Patrón de cada funcionalidad: subtarea "datos y servicio" (entidad/DTOs, `I<F>Service`, `I<F>Data`, validadores,
pruebas) y subtarea "UI" (formulario en `Presentation/Features/<F>`, cableado en el Shell, matriz de paridad).

### - [x] Subtarea 20: Pacientes — datos y servicio
- **Objetivo:** búsqueda, alta, edición e histórico de pacientes (`Menu67_Pacientes`, `Ventana_ActualizarPaciente`,
  `Ventana_HistoricoPaciente`, `Ventana_BusquedaS/C`).
- **Archivos:** `Domain/Entities/Paciente.cs`, `Application/Features/Pacientes/{Services/PacienteService.cs,Dtos/PacienteDtos.cs,Validation/*}`,
  `Application/Common/Interfaces/{IPacienteService,IPacienteData}.cs`, `Infrastructure/Data/Features/Pacientes/PacienteData.cs`,
  `tests/.../Features/Pacientes/PacienteServiceTests.cs`.
- **Restricciones:** búsqueda paginada (1,3 millones de filas) por RUT/nombre/pasaporte; RUT validado con `Rut`;
  identidad del paciente (`id`/`cedula`) sin duplicar; nada de datos reales en pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Pacientes"` (crear, validar RUT inválido, buscar).

### - [x] Subtarea 21: Pacientes — UI
- **Objetivo:** formulario de pacientes y diálogos de búsqueda reutilizables por Citaciones y Atención.
- **Archivos:** `Presentation/Features/Pacientes/{PacientesForm,PacienteEditDialog,PacienteSearchDialog,PacienteHistoryDialog}.cs`
  (+ diseñadores), registro en `Presentation/DependencyInjection.cs`.
- **Restricciones:** la importación desde planilla de `Menu67` usa `ISpreadsheetService`.
- **Verificación:** prueba manual contra el contenedor (buscar, editar en una base de desarrollo) y matriz actualizada.

### - [x] Subtarea 22: Usuarios — datos, servicio y UI
- **Objetivo:** `Menu66_Usuarios` (alta, perfil, firma/imagen, habilitación, procedencias web vía
  `Ventana_ProcedenciasWeb`, listado PDF).
- **Archivos:** `Application/Features/Usuarios/Services/UsuarioService.cs` (+ DTOs y validación),
  `Infrastructure/Data/Features/Usuarios/UsuarioData.cs`, `Presentation/Features/Usuarios/UsuariosForm.cs`,
  pruebas `UsuarioServiceTests.cs`.
- **Restricciones:** solo administradores; las claves se guardan con `IPasswordHasher`; la imagen de firma se guarda
  como lo hace el legacy (columna o archivo, confirmar).
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Usuarios"` + prueba manual.

### - [x] Subtarea 23: Definiciones básicas — datos y servicio
- **Objetivo:** maestros de elementos (`Menu61`: `elementosdefL`, `elementos1L`, `elementosdetL`, `elementosinfL`,
  `elementosestL`, comunas, países).
- **Archivos:** `Domain/Entities/Elemento.cs`, `Application/Features/Definiciones/Services/DefinicionesBasicasService.cs`
  (+ DTOs, validación), `Application/Common/Interfaces/IDefinicionesData.cs`,
  `Infrastructure/Data/Features/Definiciones/DefinicionesData.cs`, pruebas.
- **Restricciones:** invalidar la caché de `ILookupService`; ignorar las cadenas de conexión fijas de
  `Menu61` (`servidorl`/`servidorh`): averiguar su propósito (base `histopatologia`) y registrarlo como pendiente.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~DefinicionesBasicas"`.

### - [x] Subtarea 24: Definiciones básicas — UI
- **Archivos:** `Presentation/Features/Definiciones/DefinicionesBasicasForm.cs` (+ diseñador), cableado en Shell.
- **Verificación:** prueba manual y matriz actualizada.

### - [x] Subtarea 25: Definiciones adicionales y constituyentes
- **Objetivo:** `Menu62` (+ `Ventana_MedicosWeb`) y `Menu63`.
- **Archivos:** `Application/Features/Definiciones/Services/{DefinicionesAdicionalesService,ConstituyentesService}.cs`,
  datos en `DefinicionesData` (partial por responsabilidad), `Presentation/Features/Definiciones/{DefinicionesAdicionalesForm,ConstituyentesForm}.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Definiciones"` + prueba manual.

### - [x] Subtarea 26: Definiciones de costos y complementarias
- **Objetivo:** `Menu64` y `Menu65`.
- **Archivos:** `Application/Features/Definiciones/Services/{CostosService,ComplementariasService}.cs`, datos,
  `Presentation/Features/Definiciones/{CostosForm,ComplementariasForm}.cs`, pruebas.
- **Verificación:** igual que la subtarea 25.

### - [x] Subtarea 27: Prestaciones — inventario y plan hijo
- **Objetivo:** catalogar los casos de uso de `Menu71_PrestacionesDefinicion` y sus 10 ventanas (Estructuras,
  EstructurasPre, FormatoInformeCE/SE, FormatoIngreso, FormatoPlanilla, Grupos, SubGrupos, Similes, OrdenImpresion).
- **Archivos:** `docs/planes/<marca>_MigracionPrestaciones.md` (plan hijo con subtareas atómicas: definición de
  examen `examenesdefL` de 87 columnas, componentes, estructuras de informe, formatos), `docs/aliqualab/MatrizParidad.md`.
- **Restricciones:** solo análisis; sin código.
- **Verificación:** cada handler público de esos archivos aparece en el plan hijo asignado a una subtarea.

### - [x] Subtarea 28: Prestaciones — núcleo de datos y servicio
- **Objetivo:** definición de examen/prestación y su lectura, base para Atención y Citaciones.
- **Archivos:** `Domain/Entities/Examen.cs`, `Application/Features/Prestaciones/Services/PrestacionService.cs`
  (+ DTOs, validación), `Application/Common/Interfaces/{IPrestacionService,IPrestacionData}.cs`,
  `Infrastructure/Data/Features/Prestaciones/PrestacionData.cs`, pruebas.
- **Restricciones:** el resto de `Menu71` sigue el plan hijo de la subtarea 27.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Prestaciones"`.

### - [x] Subtarea 29: Valorización de prestaciones
- **Objetivo:** `Menu72` (precios por previsión/convenio, importación/exportación Excel).
- **Archivos:** `Application/Features/Prestaciones/Services/ValorizacionService.cs`, datos (partial),
  `Presentation/Features/Prestaciones/ValorizacionForm.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Valorizacion"` + prueba manual.

## Fase 4 — Parametrización, formatos y equipos

### - [x] Subtarea 30: Parametrización del sistema — datos y servicio
- **Objetivo:** `Menu51` (+ Configuracion, ConfiguracionWebFtp, Imagenes, ImagenesPropias, MantencionWeb, Periodos).
- **Archivos:** `Application/Features/Parametrizacion/Services/ParametrizacionSistemaService.cs` (+ DTOs,
  validación), `Infrastructure/Data/Features/Parametrizacion/ParametrizacionData.cs`, pruebas.
- **Restricciones:** credenciales FTP/web van al almacén protegido, no a `parametrosgloL` en claro (si el legacy las
  guarda ahí, mantener lectura compatible y registrarlo como pendiente de seguridad).
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~ParametrizacionSistema"`.

### - [x] Subtarea 31: Parametrización del sistema — UI
- **Archivos:** `Presentation/Features/Parametrizacion/{ParametrizacionSistemaForm,ImagenesDialog,PeriodosDialog}.cs`.
- **Verificación:** prueba manual y matriz actualizada.

### - [x] Subtarea 32: Parametrización local (estación)
- **Objetivo:** `Menu52` (impresoras, puertos, márgenes, comportamiento por estación).
- **Archivos:** `Application/Features/Parametrizacion/Services/ParametrizacionLocalService.cs`, datos (partial),
  `Presentation/Features/Parametrizacion/ParametrizacionLocalForm.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~ParametrizacionLocal"` + prueba manual de impresora.

### - [x] Subtarea 33: Soporte y servidor
- **Objetivo:** las funciones legítimas de `Ventana_Soporte` (15 mil líneas, ~500 SQL) y `Ventana_Servidor`:
  cambio de conexión, diagnóstico. Revisar y descartar operaciones peligrosas (SQL libre, cambios de esquema).
- **Archivos:** `Application/Features/Soporte/Services/SoporteService.cs`, datos,
  `Presentation/Features/Soporte/{SoporteForm,ConnectionSettingsDialog}.cs`.
- **Restricciones:** solo perfil soporte; cada operación descartada queda justificada en la matriz.
- **Verificación:** prueba manual de cambio de conexión con DPAPI; matriz actualizada.

### - [x] Subtarea 34: Formatos de informes y distribución
- **Objetivo:** `Menu54` (+ `Ventana_Distribucion`), `formatosL`.
- **Archivos:** `Application/Features/Formatos/Services/FormatoInformeService.cs`, datos,
  `Presentation/Features/Formatos/{FormatoInformesForm,DistribucionDialog}.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~FormatoInforme"` + vista previa PDF manual.

### - [x] Subtarea 35: Formatos de planillas, listados, etiquetas y comprobantes
- **Objetivo:** `Menu55`, `Menu56`, `Menu57`, `Menu58`.
- **Archivos:** `Application/Features/Formatos/Services/{FormatoPlanillaService,FormatoListadoService,FormatoEtiquetaService,FormatoComprobanteService}.cs`
  y un formulario por formato en `Presentation/Features/Formatos/`. Si excede 5 archivos al ejecutar, dividir en dos
  sesiones (planillas+listados / etiquetas+comprobantes).
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Formatos"` + prueba manual.

### - [x] Subtarea 36: Conexión de equipos
- **Objetivo:** `Menu81` (+ Equipos, EquiposWeb): `instanciasdefL`, `analizadoresL`, protocolos y puertos.
- **Archivos:** `Application/Features/Equipos/Services/EquipoConfigService.cs`, datos,
  `Presentation/Features/Equipos/ConexionEquiposForm.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~EquipoConfig"`.

### - [x] Subtarea 37: Comunicación con equipos
- **Objetivo:** `Menu82`: recepción de resultados desde analizadores (serie/TCP), `instanciaslogLAAAAMM`,
  `comandosLAAAAMM`, carga a peticiones.
- **Archivos:** `Application/Features/Equipos/Services/EquipoCommunicationService.cs` (servicio en segundo plano),
  datos, `Presentation/Features/Equipos/ComunicacionEquiposForm.cs`, pruebas con canal falso.
- **Restricciones:** idempotente ante tramas repetidas; no perder resultados si la UI se cierra (cola y reintento).
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~EquipoCommunication"`.

## Fase 5 — Flujo operacional

### - [x] Subtarea 38: Atención — inventario y plan hijo
- **Objetivo:** catalogar los 763 métodos / ~1.470 SQL de `Menu23_Atencion` y sus 15 ventanas en casos de uso:
  ingreso de orden, peticiones, resultados, validación, informes, impresión, etiquetas, correo, PDFs BK, eliminados,
  trazas, numeración (`correlativosL`), envío web.
- **Archivos:** `docs/planes/<marca>_MigracionAtencion.md` (plan hijo), `docs/aliqualab/MatrizParidad.md`.
- **Restricciones:** solo análisis; identificar reglas de negocio implícitas y cada tabla escrita (para
  transacciones y bloqueos).
- **Verificación:** cada handler de `Menu23_Atencion` y de sus ventanas queda asignado en el plan hijo.

### - [x] Subtarea 39: Atención — modelo de orden y peticiones
- **Objetivo:** núcleo de dominio y datos que comparten Atención, Recepción, Toma de muestras y Citaciones.
- **Archivos:** `Domain/Entities/{Orden,Peticion,ResultadoExamen}.cs`, `Domain/Enums/EstadoOrden.cs`,
  `Application/Common/Interfaces/IOrdenData.cs`, `Infrastructure/Data/Features/Ordenes/OrdenData.cs` (lectura/escritura
  en `ordenesL` + `ordenesLAAAAMM` + `peticionesLAAAAMM`, correlativos con bloqueo), pruebas.
- **Restricciones:** `resultado1..100` se mapean a una colección en dominio; escritura en transacción única; números
  de orden sin duplicados bajo concurrencia (prueba con tareas paralelas).
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Orden"`. El resto de Atención sigue el plan hijo.

### - [x] Subtarea 40: Citaciones — inventario y plan hijo
- **Objetivo:** catalogar `Menu11_Citaciones` (90 mil líneas, 12 ventanas): agenda, cupos (`cuposL`), exclusiones,
  feriados, planilla local, búsquedas e histórico.
- **Archivos:** `docs/planes/<marca>_MigracionCitaciones.md`, matriz.
- **Verificación:** cada handler asignado en el plan hijo.

### - [x] Subtarea 41: Cotizaciones
- **Objetivo:** `Menu12_Cotizaciones` (`cotizacionesL`, `presupuestosL`), con PDF del presupuesto.
- **Archivos:** `Application/Features/Cotizaciones/Services/CotizacionService.cs` (+ DTOs, validación), datos,
  `Presentation/Features/Cotizaciones/CotizacionesForm.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Cotizaciones"` + prueba manual.

### - [x] Subtarea 42: Toma de muestras
- **Objetivo:** `Menu21_TomadeMuestras` (+ `Ventana_TomadeMuestras` si está viva): registro de toma, etiquetas.
- **Archivos:** `Application/Features/TomaMuestras/Services/TomaMuestrasService.cs`, datos,
  `Presentation/Features/TomaMuestras/TomaMuestrasForm.cs`, pruebas.
- **Restricciones:** ignorar la cadena fija hacia `labocenter2` de `Ventana_TomadeMuestras`; averiguar su función y
  registrarla como pendiente.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~TomaMuestras"`.

### - [x] Subtarea 43: Recepción
- **Objetivo:** `Menu22_Recepcion` (recepción de muestras, órdenes externas desde servidor web/Rayen).
- **Archivos:** `Application/Features/Recepcion/Services/RecepcionService.cs`, datos,
  `Presentation/Features/Recepcion/RecepcionForm.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Recepcion"`.

## Fase 6 — Procesos y estadísticas

### - [x] Subtarea 44: Transferencias e intercambios
- **Objetivo:** `Menu31_Transferencias` y `Menu33_Intercambios` usando los clientes de las subtareas 16 y 17.
- **Archivos:** `Application/Features/Intercambios/Services/{TransferenciaService,IntercambioService}.cs`, datos,
  `Presentation/Features/Intercambios/{TransferenciasForm,IntercambiosForm}.cs`, pruebas con clientes falsos.
- **Restricciones:** reintentos idempotentes; marcar transmitidos solo tras confirmación del destino.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Intercambio"`.

### - [x] Subtarea 45: Respaldos y auditoría de sesiones (depende de D9)
- **Objetivo:** `Menu32_Respaldos` (según D9) y `Menu35_AuditoriaSesiones` (`ingresosL`, `logsLAAAAMM`, PDF).
- **Archivos:** `Application/Features/Auditoria/Services/AuditoriaService.cs`, datos,
  `Presentation/Features/Auditoria/AuditoriaSesionesForm.cs`, `Presentation/Features/Respaldos/RespaldosForm.cs`, pruebas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~Auditoria"`.

### - [x] Subtarea 46: Estadísticas — inventario y plan hijo
- **Objetivo:** catalogar `Menu41` (general), `Menu42` (específica, con importaciones Excel), `Menu43` (valorizada),
  `Ventana_FormatoEG2`, `Ventana_RelacionesEst`, y el uso de `labcliente` (D7).
- **Archivos:** `docs/planes/<marca>_MigracionEstadisticas.md`, matriz.
- **Restricciones:** las consultas cruzan muchas tablas mensuales: diseñar consultas por rango de períodos con
  `MonthlyTableResolver` y considerar rendimiento (paginación, `CommandTimeout`).
- **Verificación:** cada handler asignado en el plan hijo.

### - [x] Subtarea 47: Control de calidad — datos y servicio
- **Objetivo:** `Menu44` y ventanas Controles, Limites, Lotes, NumerosdeControles, Perfiles, Reglas, Sesgos
  (`controles*L`).
- **Archivos:** `Application/Features/ControlCalidad/Services/ControlCalidadService.cs` (+ reglas en dominio
  `Domain/Entities/ControlCalidad.cs`), datos, pruebas de reglas.
- **Verificación:** `dotnet test ... --filter "FullyQualifiedName~ControlCalidad"`.

### - [x] Subtarea 48: Control de calidad — UI
- **Archivos:** `Presentation/Features/ControlCalidad/{ControlCalidadForm,ControlesDialog,LotesDialog,ReglasDialog}.cs`.
- **Verificación:** prueba manual (gráfico de control, exportación Excel/PDF) y matriz actualizada.

### - [x] Subtarea 49: Ayuda
- **Objetivo:** `Menu91_Ayuda` (manuales PDF, información de versión y soporte).
- **Archivos:** `Presentation/Features/Ayuda/AyudaForm.cs` usando `IDocumentViewer`.
- **Verificación:** prueba manual.

## Fase 7 — Cierre

### - [x] Subtarea 50: Paridad, limpieza y documentación
- **Objetivo:** confirmar que la matriz no tiene filas `pendiente` fuera de los planes hijos, retirar menús de
  desarrollo y documentar operación.
- **Archivos:** `docs/aliqualab/MatrizParidad.md`, `docs/aliqualab/README.md` (configuración, user secrets, DPAPI,
  ejecución, pruebas), `README.md` del repo (sección AliquaLab), bitácora final; mover este plan a
  `docs/planes/historico/` cuando todos los planes hijos estén cerrados.
- **Verificación:** `dotnet build zentri-rad.slnx` y `dotnet test tests/Frontend/AliquaLab.Tests` en verde;
  revisión de que ningún archivo bajo `src/Frontend/AliquaLab` contiene cadenas de conexión ni claves
  (`rg -i "password=|pwd=|user id=sa" src/Frontend/AliquaLab` sin resultados).

---

## Riesgos y limitaciones

- **Volumen:** ~800 mil líneas descompiladas sin nombres originales; la paridad exacta de `Menu23` y `Menu11`
  requiere los planes hijos y validación con usuarios del laboratorio.
- **Convivencia con Neolab:** escribir en la misma base exige respetar formatos de texto, correlativos y tablas
  mensuales exactamente; cualquier desviación rompe al legacy.
- **Sin claves primarias:** las actualizaciones deben filtrar por la clave lógica que usa el legacy (p. ej. `unico`
  + `linea`); identificarla por tabla antes de escribir.
- **Datos sensibles:** la base de desarrollo contiene datos reales de pacientes; capturas, logs y bitácoras no deben
  mostrarlos.
- **Credenciales del legacy expuestas en git:** fuera del alcance de este plan, pero se recomienda rotarlas.
