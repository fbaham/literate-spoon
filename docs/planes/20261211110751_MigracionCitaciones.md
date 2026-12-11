# Plan: Migración de Citaciones (Menu11 y sus ventanas) a AliquaLab

- **Plan padre:** `docs/planes/20261210154406_MigracionNeolabAliquaLab.md` (subtarea 40).
- **Origen:** `legacy/Neolab2.0_src/Nobel/Menu11_Citaciones.cs` y las 12 ventanas del mapa del plan padre: BusquedaC,
  BusquedaCit, BusquedaS, Calendario, Exclusiones, Fechas, FechasconDetalle, Historico, HistoricoP, HistoricoPaciente,
  MantencionCitaciones y PlanillaLocal. `Historico` e `HistoricoP` en realidad solo las abre Atención (quedan en A20).
- **Estado:** propuesta. Nada implementado.

## Objetivo

Reescribir el agendamiento (citar, modificar, anular y confirmar una citación como orden de atención, cupos, días
excluidos, listados y comprobantes) sobre el esquema actual de `labocenter`, sin cambiarlo y conviviendo con Neolab.

## Alcance

**Incluye:** todo lo alcanzable desde un manejador de eventos de esos 13 archivos.

**No incluye:** el modelo de orden (subtarea 39, aquí solo se amplía), el resto de Atención (plan
`20261211104858_MigracionAtencion.md`), Cotizaciones (41), Toma de muestras (42), Recepción (43) ni las copias de
citaciones entre bases de `Ventana_Soporte` (33).

**Ya migrado y que solo se conecta:** pacientes (`IPacienteService`, `PacienteEditDialog`, `PacienteSearchDialog`,
`PacienteHistoryDialog`), `IOrdenData`, `IPrestacionService`, `IValorizacionService`, lookups, `CalendarDialog`,
formatos de comprobantes y etiquetas, PDF/visor/impresión, Excel, `ILabelPrinter`, `ILabExchangeClient`,
`IRayenClient`, permisos y tablas mensuales.

**Depende del plan de Atención:** A2 (numeración y marca de bloqueo), A3 (trazas), A6 (paciente), A7 (reglas de
exámenes), A9 (crear orden), A27 (recibos) y A28 (etiquetas). Citaciones los reutiliza; no los duplica.

## Hallazgos

### Tamaño
- `Menu11_Citaciones.cs`: 90.733 líneas, 191 métodos, **87 manejadores**, unos 290 literales SQL. Las 12 ventanas
  suman 43 manejadores. Total: **130**.
- No alcanzables desde ningún manejador (no se portan): `PrepararComprobante`, `LeerRutRayenPre`, `AgrupacionDe`,
  `OrdenDe`; `FechasconDetalle.LeerCitaciones0` y `LeerExamenes`; `PlanillaLocal.LeerArchivo0` y `NumerodeLineas`;
  `BusquedaS.BuscarPacientes0`; `Historico*.BuscarHistorico0`.
- `CHP01_CheckedChanged` (4.537 líneas) es el mismo panel rápido de exámenes de Atención; `ContarExamenes` y
  `TotalSeleccionados` (2.191 líneas cada uno) lo cuentan. Se reemplazan por una lista alimentada por datos.

### Datos (solo metadatos `sys.*`)
- `citacionesL`: 73 columnas, `examen1`..`examen50` (colección en dominio), `idpaciente` nvarchar, estados `Citado`,
  `Atendido`, `Anulado`. El legacy lee los exámenes **por posición** de columna.
- `citacionesL`, `exclusionesL` y `cuposL` tienen **0 filas** en la base de desarrollo, y ninguna tiene índices (ver
  DC1).
- **`cuposL` (examen, procedencia, cupos) no la usa ningún código.** Los cupos reales son `parametrosgloL.cupos`
  (-1 sin cupos, 0 por examen, N>0 por día), `parametrosgloL.enter` (máximo de urgentes por día; 0 sin límite) y
  `examenesdefL.cupos` (por examen; 0 sin límite).
- No hay tabla de feriados: feriados y fines de semana son filas de `exclusionesL` (`fecha` AAAAMMDD, `dia` 0-6).

### Críticos
1. **Anular ignora la respuesta "No":** `BAnular_Click` solo se detiene si el diálogo devuelve `None`, así que anula
   igual las citaciones marcadas.
2. **Sin transacciones.** Confirmar escribe paciente, correlativos, trazas (las mueve de mes con `INSERT ... SELECT *`
   y `DELETE`), índice, orden, peticiones y al final la citación; un fallo intermedio deja la orden creada y la
   citación `Citado`, que se puede confirmar otra vez (orden duplicada).
3. **Los cupos no se validan al grabar:** solo en los diálogos de fecha. La fecha se puede digitar directamente, y dos
   estaciones pueden tomar el último cupo. Al grabar solo se revisan los urgentes (y se limitan a desmarcar la casilla).
4. **`BTraer_Click` queda en un ciclo sin fin** si `idweb` no es "18" (la variable de respuesta nunca se vacía).
5. En numeración `unico`, `ConfirmarCitacion` verifica duplicados sobre otra variable: no verifica nada.
6. **`IOrdenData.CreateAsync` no sirve tal cual:** la orden confirmada debe conservar el `unico` de la citación, y la
   actualización de `citacionesL` debe ir en la misma transacción. Además la reserva de número interno de
   `OrdenData.Numeracion` no revisa `citacionesL`, y comparten la secuencia `U`/`N`.
7. Urgentes: `Ventana_Fechas` los cuenta para la fecha inicial de la lista y no para la fila elegida; el conteo incluye
   anuladas y compara por igualdad exacta.
8. Exclusión de fines de semana: la verificación de duplicado recibe la fecha como texto `dd.MM.yyyy` y no coincide.
9. En modo base web, citaciones y pacientes van al servidor web, pero correlativos, marca de bloqueo y verificación de
   duplicados quedan en la base local.
10. SQL concatenado con datos digitados y con el contenido de archivos y servicios externos; rutas fijas
    (`c:\nobel1.0`); Excel por Interop.

## Reglas de negocio implícitas

A confirmar leyendo el detalle en cada subtarea; son el punto de partida de sus pruebas.

| # | Regla | Dónde | Subtarea |
|---|---|---|---|
| RC1 | Permiso 1 da acceso a citar y modificar; Exclusiones y Mantención exigen el atributo 64 o administrador. El permiso 2 (eliminación) no se consulta dentro del módulo | `Citaciones_Load` | C1 |
| RC2 | Al citar, la fecha de atención debe ser de hoy en adelante y no excluida; al modificar solo se exige no excluida | `IngresarCitacion`, `ModificarCitacion` | C7, C8 |
| RC3 | Nombre obligatorio; documento obligatorio si está configurado; nacimiento no futuro y con año completo; al confirmar se exigen además todos los obligatorios configurados | `IngresarCitacion`, `ConfirmarCitacion` | C7, C11 |
| RC4 | Citar sin exámenes se permite solo con `sinexs`; confirmar exige al menos un examen. Máximo 50 por citación; una orden sin exámenes graba la petición `0000000` | idem, `GrabarLineaE` | C6, C11 |
| RC5 | Paciente ya citado con la misma fecha de citación: advertencia, no bloqueo | `CitacionDePaciente` | C13 |
| RC6 | Sin documento y con cuenta corriente activa se genera RUT ficticio `99` + procedencia + correlativo `F` + dígito verificador | `IngresarCitacion` | C7 |
| RC7 | La citación toma número interno (`unico`, secuencia `U`/`N`) y número de citación (`C`), globales o por estación; el `unico` pasa a la orden | `SiguienteCorrelativo` | C7, C11 |
| RC8 | Cupos por día: se cuentan citaciones no anuladas, opcionalmente por procedencia, sobre 15 días no excluidos. Cupos por examen: se cuenta cada examen citado contra `examenesdefL.cupos`. Sin cupo solo se toma como urgente y hasta el máximo de urgentes | `Ventana_Fechas*` | C4, C5 |
| RC9 | Una citación `Atendido` no se modifica ni se confirma. `Anulado` no se bloquea en el legacy (DC6) | `BModPac_Click`, `ConfirmarCitacion` | C8, C11 |
| RC10 | Confirmar: orden en el mes de recepción, número según `ncorrel` (manual exige número no usado), trazas movidas del mes de atención al de recepción, citación a `Atendido` con fecha, hora y orden | `ConfirmarCitacion` | C11 |
| RC11 | Con `ingreso = 1` en la estación la fecha de recepción es fija (hoy) | `HabilitarIngresoPaciente` | C10, C11 |
| RC12 | Exámenes: repetibles, aviso por antigüedad, rango de edad, grupos, selectivos de elementos 5 a 7 según procedencia (igual que Atención A7) | `AgregarPrestaciones`, `CBEle1_SelectedValueChanged` | C6 |
| RC13 | `ingunico` de la estación encadena automáticamente la siguiente citación o confirmación | `BAceptar_Click` | C9 |
| RC14 | Planilla local: crea pacientes y médicos al vuelo, agrega el examen a la citación existente del paciente para esa fecha mientras esté `Citado` | `IncorporarPlanillaPropia` | C18 |

## Tablas escritas, transacción y bloqueo

| Tabla | Operaciones | Unidad atómica / bloqueo | Subtarea |
|---|---|---|---|
| `citacionesL` | I, U | por `unico`; con paciente, correlativos y trazas | C7, C8, C11, C12, C18, C19 |
| `exclusionesL` | I, D | una transacción por operación (también la grupal y el borrado por rango) | C3 |
| `parametrosgloL.cupos`, `.enter` | U | sola | C4 |
| `parametrosgloL.bloqueo`, `elementos1L.bloqueo` | U | marca de compatibilidad con Neolab; liberar siempre | C7, C11 (A2) |
| `correlativosL` | I, U | dentro de la transacción de la citación u orden | C7, C11 |
| `pacientesL` | I, U | con la citación; vía `IPacienteData` | C7, C8, C11, C18, C19 |
| `elementosdetL` | I (médicos y otros creados al vuelo) | con la incorporación | C17, C18 |
| `logsLAAAAMM` | I, D (traslado de mes) | misma transacción que la citación; copia con columnas explícitas | C7, C8, C11 |
| `ordenesL`, `ordenesLAAAAMM`, `peticionesLAAAAMM` | I, U | transacción única con `citacionesL` | C11 |
| `etiquetasL`, `peticionesLAAAAMM` (marca de etiqueta) | I, U | tras imprimir, fuera de la transacción | C16 |
| `ordenesLU`, `ordenesLUU`, `peticionesLU`, `pacientesLU`, `logsLU` | I, U, D | base web; fuera de la transacción local, después del `commit` | C20 |

`cuposL` no se escribe.

## Decisiones pendientes (requieren al usuario)

| Id | Decisión | Recomendación | Bloquea |
|---|---|---|---|
| DC1 | ¿El laboratorio usa Citaciones? Sus tablas están vacías en la base de desarrollo | Confirmar contra producción antes de implementar; si no se usa, marcar el módulo `descartado` | Todo |
| DC2 | Integraciones en uso: Rayen (`integracion` 4/14), planilla local (8), envío/recepción SOAP (fijo a `idweb` 18) y archivo `citaciones.txt` | Migrar solo las usadas; el resto `descartado` | C17 a C19 |
| DC3 | Citaciones en base web (`margen3 = 1`) y copia automática de la orden confirmada al servidor web | Solo base local; el envío se decide junto con DA1 de Atención | C20 |
| DC4 | ¿Validar cupos al grabar, además del diálogo? | Sí, dentro de la transacción y con bloqueo por fecha; urgente como excepción hasta su máximo | C4, C7, C8 |
| DC5 | ¿Quién puede anular? Hoy basta el atributo 64 | Exigir además el permiso 2 (Eliminación de citaciones) | C12 |
| DC6 | ¿Se puede modificar o confirmar una citación anulada? | No | C8, C11 |
| DC7 | Comprobante por impresora serie además de PDF | PDF/impresora de Windows; serie solo si la estación la usa | C15 |

La marca de bloqueo pegada y los correlativos cruzados siguen DA6 y DA7 del plan de Atención.

## Diseño

Sigue "Diseño" y "Patrones" del plan padre. SQL parametrizado, tablas mensuales solo vía `IMonthlyTableResolver`,
tiempo con `TimeProvider`/`ClinicalCalendar`, sin `MessageBox` en servicios: avisos y confirmaciones (duplicado, cupo,
urgente) se devuelven como resultado y el servicio se vuelve a invocar con la confirmación. `examen1..50` y
`elementoN` son colecciones.

Rutas abreviadas: `App/` = `src/Frontend/AliquaLab/Application/Features/Citaciones/`, `Data/` =
`src/Frontend/AliquaLab/Infrastructure/Data/Features/Citaciones/`, `UI/` =
`src/Frontend/AliquaLab/Presentation/Features/Citaciones/`, `Tests/` =
`tests/Frontend/AliquaLab.Tests/Features/Citaciones/`. Los puertos `I*Service` / `I*Data` van en
`Application/Common/Interfaces`. Cada subtarea registra en DI, actualiza la matriz y deja bitácora.
`T(x)` = `dotnet test tests/Frontend/AliquaLab.Tests --filter "FullyQualifiedName~x"`. Pruebas solo con datos
sintéticos.

## Fase A — Base

### - [ ] C1: Configuración y permisos (depende de DC1)
- **Objetivo:** opciones tipadas con lo que leen `LeerParametrizacion`, `LeerElementos` y `LeerCombos`
  (`parametrosgloL`, `parametroslocL`, `usuariosL.ingresos`) y capacidades según perfil (RC1).
- **Archivos:** `App/Models/CitacionOptions.cs`, `App/Services/CitacionSettingsService.cs`,
  `Data/CitacionSettingsData.cs`.
- **Restricciones:** reutilizar `AtencionOptions` (A1) en lo común si ya existe; no usar posiciones de perfil fuera de
  `Permission`.
- **Verificación:** `T(CitacionSettings)`.

### - [ ] C2: Modelo y lectura de citaciones
- **Objetivo:** entidad `Citacion` con sus exámenes y consultas: por `unico`, por documento (historial de citaciones),
  última no anulada, duplicada por fecha, y por estado/rango de fechas.
- **Archivos:** `Domain/Entities/Citacion.cs`, `Domain/Enums/EstadoCitacion.cs`,
  `Application/Common/Interfaces/ICitacionData.cs`, `Data/CitacionData.cs`.
- **Restricciones:** columnas por nombre, nunca por posición; tolerar nulos; paginar.
- **Verificación:** `T(CitacionData)`.

## Fase B — Agenda

### - [ ] C3: Días excluidos
- **Objetivo:** listar, agregar una fecha, excluir sábados y domingos de un rango, quitar una, un rango o todas, y
  consultar si una fecha está excluida.
- **Archivos:** `App/Services/ExclusionService.cs`, `Data/ExclusionData.cs`, `UI/ExclusionesDialog.cs`.
- **Restricciones:** sin duplicados (corrige hallazgo 8); borrar todo pide confirmación; exige RC1.
- **Verificación:** `T(Exclusion)` (incluye rango que cruza de año) + prueba manual.

### - [ ] C4: Cupos y disponibilidad (depende de DC4)
- **Objetivo:** leer y grabar la modalidad de cupos y urgentes; calcular disponibilidad por día (con procedencia) y por
  examen (RC8).
- **Archivos:** `App/Services/CupoService.cs`, `Data/CupoData.cs`, `UI/CuposConfigDialog.cs`.
- **Restricciones:** solo citaciones no anuladas, también para urgentes; saltar excluidas; no usar `cuposL`.
- **Verificación:** `T(Cupo)` con las tres modalidades, límite exacto y urgentes.

### - [ ] C5: Selección de fecha con cupos
- **Objetivo:** reemplazar `Ventana_Fechas` (15 días con cupos, citados y libres; "siguientes") y
  `Ventana_FechasconDetalle` (cupos de los exámenes elegidos en un día; anterior/siguiente).
- **Archivos:** `UI/FechaCupoDialog.cs`, `UI/FechaCupoExamenDialog.cs`.
- **Restricciones:** devuelven la fecha tomada, sin estado global; urgentes de la fecha elegida (hallazgo 7); según la
  modalidad se redirige de un diálogo al otro como hoy.
- **Verificación:** compilación + prueba manual en las tres modalidades.

## Fase C — Citación

### - [ ] C6: Exámenes de la citación (depende de A7)
- **Objetivo:** aplicar las reglas de agregado de exámenes (RC4, RC12) a una citación.
- **Archivos:** `App/Services/CitacionExamenService.cs`.
- **Restricciones:** reutilizar el servicio de A7; sin copiar reglas; tope de 50.
- **Verificación:** `T(CitacionExamen)`.

### - [ ] C7: Crear citación (depende de C2 a C4, C6, A2, A3, A6)
- **Objetivo:** grabar paciente, correlativos (interno y citación), RUT ficticio, citación y trazas (RC2, RC3, RC6,
  RC7).
- **Archivos:** `App/Services/CitacionService.Create.cs`, `App/Validation/CitacionInputValidator.cs`,
  `Data/CitacionData.Write.cs`.
- **Restricciones:** una transacción; marca de bloqueo legacy y `UPDLOCK, HOLDLOCK`; cupo revalidado dentro (DC4);
  números sin duplicar contra `citacionesL`.
- **Verificación:** `T(CitacionCreate)` incluyendo concurrencia por el último cupo y rollback.

### - [ ] C8: Modificar citación (depende de C7, DC6)
- **Objetivo:** actualizar paciente, fechas, elementos, observación, urgencia y exámenes; trasladar trazas si cambia el
  mes de atención (RC9).
- **Archivos:** `App/Services/CitacionService.Update.cs`, `Data/CitacionData.Write.cs`.
- **Restricciones:** una transacción; rechazar `Atendido` releyendo el estado dentro de ella; traslado de trazas con
  columnas explícitas.
- **Verificación:** `T(CitacionUpdate)` con cambio de mes.

### - [ ] C9: Pantalla principal de Citaciones
- **Objetivo:** formulario con los modos citar, modificar, modificar otra y confirmar; aceptar, cancelar, refrescar y
  encadenado de `ingunico` (RC13).
- **Archivos:** `UI/CitacionesForm.cs`, `Presentation/Shell/ShellForm.cs`.
- **Restricciones:** `FormBase`; habilita el módulo en el menú; sin temporizador de reloj propio.
- **Verificación:** compilación + prueba manual de los cuatro modos.

### - [ ] C10: Edición de datos y exámenes
- **Objetivo:** datos del paciente, elementos (incluidos selectivos), urgencia, horas y grilla de exámenes con
  búsqueda, selección rápida y eliminación/recuperación de líneas.
- **Archivos:** `UI/CitacionEditorControl.cs`.
- **Restricciones:** reutilizar los controles de A11 si existen; lista de exámenes rápidos desde datos.
- **Verificación:** compilación + prueba manual.

### - [ ] C11: Confirmar citación como orden (depende de C8, A9, DC6)
- **Objetivo:** crear la orden con el `unico` de la citación, trasladar trazas y marcar `Atendido` (RC3, RC9 a RC11).
- **Archivos:** `App/Services/CitacionService.Confirm.cs`, `Application/Common/Interfaces/IOrdenData.cs`,
  `Infrastructure/Data/Features/Ordenes/OrdenData.cs` y `OrdenData.Numeracion.cs`.
- **Restricciones:** transacción única que incluye `citacionesL` y falla si ya no está `Citado`; ampliar `IOrdenData`
  para aceptar el `unico` reservado y revisar `citacionesL` al reservar internos; construir las peticiones con A9;
  efectos externos después del `commit`.
- **Verificación:** `T(CitacionConfirm)` y `T(Orden)`: doble confirmación concurrente crea una sola orden.

### - [ ] C12: Mantención y anulación (depende de DC5)
- **Objetivo:** listar por estado y rango, marcar y anular citaciones pendientes.
- **Archivos:** `App/Services/CitacionService.Void.cs`, `UI/MantencionCitacionesDialog.cs`.
- **Restricciones:** "No" no anula (hallazgo 1); solo `Citado`; una transacción; dejar traza.
- **Verificación:** `T(CitacionVoid)` + prueba manual cancelando el diálogo.

### - [ ] C13: Búsquedas e histórico
- **Objetivo:** conectar `PacienteSearchDialog` (documento y nombre) y `PacienteHistoryDialog`, y crear la búsqueda de
  citaciones de un paciente; avisar la citación duplicada (RC5).
- **Archivos:** `UI/CitacionSearchDialog.cs`, `UI/CitacionesForm.cs`.
- **Restricciones:** no duplicar los diálogos de pacientes; el histórico respeta su permiso.
- **Verificación:** compilación + prueba manual.

## Fase D — Documentos

### - [ ] C14: Listados de citaciones en PDF
- **Objetivo:** listado de un día por fecha de citación o de atención, con exámenes y total de urgentes.
- **Archivos:** `App/Services/CitacionListadoService.cs`, `UI/CitacionesForm.cs`.
- **Restricciones:** `CalendarDialog`, `IPdfService`, `IDocumentViewer`; archivo temporal, no `listado.pdf` fijo.
- **Verificación:** `T(CitacionListado)` + revisión del PDF con datos sintéticos.

### - [ ] C15: Comprobante de citación (depende de DC7, A27)
- **Objetivo:** comprobante con el formato configurado (`elementosinfL`, sección R) e indicaciones de los exámenes,
  solo para citaciones `Citado`.
- **Archivos:** `App/Services/CitacionComprobanteService.cs`.
- **Restricciones:** mismo compositor que A27.
- **Verificación:** `T(CitacionComprobante)` + revisión manual.

### - [ ] C16: Etiquetas al confirmar (depende de C11, A28)
- **Objetivo:** imprimir etiquetas de la orden recién creada cuando la opción está marcada.
- **Archivos:** `App/Services/CitacionService.Confirm.cs`.
- **Restricciones:** reutilizar A28; un fallo de impresión no revierte la orden.
- **Verificación:** `T(CitacionConfirm)` con impresora falsa.

## Fase E — Integraciones

### - [ ] C17: Orden desde Rayen (depende de DC2, A33)
- **Objetivo:** cargar en la citación una orden Rayen por número o documento.
- **Archivos:** `App/Services/CitacionRayenService.cs`, `UI/CitacionesForm.cs`.
- **Restricciones:** `IRayenClient` con el mismo mapeo de A33; médicos nuevos en la misma transacción de la citación.
- **Verificación:** `T(CitacionRayen)` con cliente falso.

### - [ ] C18: Planilla local (depende de DC2)
- **Objetivo:** previsualizar la planilla diaria en Excel e incorporarla como citaciones (RC14).
- **Archivos:** `App/Services/CitacionPlanillaService.cs`, `UI/PlanillaLocalDialog.cs`.
- **Restricciones:** `ISpreadsheetService` y selector de archivo (`.xlsx`), sin Interop ni rutas fijas; filas
  rechazadas informadas; una transacción.
- **Verificación:** `T(CitacionPlanilla)` con planilla sintética.

### - [ ] C19: Enviar y traer citaciones (depende de DC2)
- **Objetivo:** enviar las pendientes y recibir pacientes y citaciones por `ILabExchangeClient` o archivo de texto.
- **Archivos:** `App/Services/CitacionIntercambioService.cs`.
- **Restricciones:** sin condición fija por instalación; lectura con tope de iteraciones (hallazgo 4); entrada externa
  validada y parametrizada; sin reescritura del año "2020".
- **Verificación:** `T(CitacionIntercambio)` con cliente falso y entradas malformadas.

### - [ ] C20: Base web de citaciones (depende de DC3)
- **Objetivo:** si se aprueba, agenda contra la base web y copia de la orden confirmada.
- **Archivos:** `Data/CitacionWebData.cs`.
- **Restricciones:** después del `commit` local, con reintento; resolver dónde viven correlativos y bloqueo (hallazgo
  9). Si no se aprueba, `descartado`.
- **Verificación:** `T(CitacionWeb)` contra un segundo contenedor.

## Cierre

### - [ ] C21: Paridad y cierre
- **Objetivo:** matriz sin filas `pendiente` de los archivos de este plan y plan movido a `docs/planes/historico/`.
- **Archivos:** `docs/aliqualab/MatrizParidad.md`, este plan, bitácora.
- **Restricciones:** cada función descartada lleva su motivo.
- **Verificación:** `dotnet build zentri-rad.slnx` y `T(Citacion)` en verde.

## Orden sugerido

DC1; C1, C2, C3, C4, C5; luego A2, A3, A6, A7, C6, C7, C8, C9, C10, C12, C13; después A9, C11 (flujo completo); C14 a
C16; C17 a C20 según decisiones; C21.

## Riesgos y limitaciones

- Inventario estático por script; no se ejecutó el legacy. Un manejador puede tener ramas de otra subtarea
  (`BBuscarFRTH_Click` es Rayen o histórico según la instalación; `Citaciones_Load` también habilita botones).
- Sin datos en las tablas del módulo no hay referencia real de uso para validar paridad.
- Respuesta a R15 del plan de Atención: el único camino alcanzable que marca una citación como atendida es
  `ConfirmarCitacion`; las actualizaciones desde Atención están en métodos no alcanzables.
- Convivencia: sin índices ni claves, la unicidad depende de respetar la marca de bloqueo y el orden de escritura.

## Anexo: manejador → subtarea

Generado por script sobre los métodos con firma `(object, *EventArgs)` de los 13 archivos. Cada manejador aparece
una sola vez. `Shell` = navegación, reloj y cierre ya cubiertos (subtarea 11). `Descartado` = manejadores vacíos.
C2, C6 a C8, C11, C16, C20 y C21 no tienen manejadores propios: son servicios invocados desde otros.

**C1** (2)
- Menu11: `Citaciones_Load`, `Citaciones_Activated`

**C3** (6)
- Menu11: `BExcluir_Click`
- Exclusiones: `Exclusiones_Load`, `BExcluir_Click`, `BBorrar_Click`, `BGrupal_Click`, `DGVExc_CellContentClick`

**C4** (3)
- MantencionCitaciones: `BModificar_Click`, `BAceptar_Click`, `BCancelar_Click`

**C5** (11)
- Menu11: `BBuscarP_Click`, `BBuscarE_Click`
- Fechas: `Fechas_Load`, `BAplicar_Click`, `BSgte_Click`, `DGVCitaciones_CellContentClick`
- FechasconDetalle: `Fechas_Load`, `DTPFecha_ValueChanged`, `BSgte_Click`, `BAnterior_Click`, `BTomar_Click`

**C9** (9)
- Menu11: `OperacionOrd_KeyUp`, `Me_FormClosing`, `BCitar_Click`, `BModPac_Click`, `BModOtra_Click`, `BConfirmar_Click`, `BAceptar_Click`, `BCancelar_Click`, `TSMIRefresco_Click`

**C10** (23)
- Menu11: `BEdad_Click`, `CBEle1_SelectedValueChanged`, `DGVExamenes_GotFocus`, `DGVExamenes_LostFocus`, `DGVExamenes_CellBeginEdit`, `DGVExamenes_CellEndEdit`, `DGVExamenes_CellContentClick`, `DGVExamenes_Click`, `DGVExamenes_CellValueChanged`, `LBExamenes_Click`, `LBExamenes_KeyPress`, `LBExamenes_LostFocus`, `CBExamenes_KeyUp`, `CBExamenes_TextChanged`, `CBExamenes_KeyPress`, `CBExamenes_LostFocus`, `CHCompletar_CheckedChanged`, `CHSelM_CheckedChanged`, `CHP01_CheckedChanged`, `TBCedula_GotFocus`, `TBCedula_LostFocus`, `TBCedula_KeyPress`, `TBFNac_KeyPress`

**C12** (6)
- Menu11: `BMantener_Click`
- MantencionCitaciones: `Fechas_Load`, `BAplicar_Click`, `BAnular_Click`, `CHTodos_CheckedChanged`, `DGVCitaciones_CellBeginEdit`

**C13** (19)
- Menu11: `BBuscarRut_Click`, `BBuscarS_Click`, `BBuscarFRTH_Click`, `BBuscarFTH_Click`
- BusquedaC: `VentanaBusquedaC_Load`, `Ventana_Busqueda_Activated`, `DGVPacientes_CellContentClick`, `DGVRuts_CellContentClick`
- BusquedaCit: `VentanaBusquedaCit_Load`, `DGVCitaciones_CellContentClick`
- BusquedaS: `VentanaBusqueda_Load`, `Ventana_Busqueda_Activated`, `BBuscar_Click`, `BAsignar_Click`, `DGVPacientes_CurrentCellChanged`, `DGVPacientes_CellContentClick`, `TBNombre_KeyPress`
- HistoricoPaciente: `Ventana_HistoricoP_Load`, `BCerrar_Click`

**C14** (3)
- Menu11: `BMostrarC_Click`, `BMostrarA_Click`
- Calendario: `MCal_DateSelected`

**C15** (1)
- Menu11: `BImprimir_Click`

**C17** (1)
- Menu11: `BBuscarNR_Click`

**C18** (3)
- Menu11: `BIncorporar_Click`
- PlanillaLocal: `BK_Load`, `BIncorporar_Click`

**C19** (2)
- Menu11: `BEnviar_Click`, `BTraer_Click`

**Atención A20** (3)
- Historico: `OperacionOrd_Load`
- HistoricoP: `Ventana_HistoricoP_Load`, `BCerrar_Click`

**Descartado** (4)
- Menu11: `BMostrarR_Click`, `CHUrgente_CheckedChanged`, `CHUrgente_Click`, `TSMICertificados_Click`

**Shell** (34)
- Menu11: `Timer_Tick`, `TSMICierre_Click`, `TSMISalida_Click`, `TSMICotizaciones_Click`, `TSMIToma_Click`, `TSMIRecepcion_Click`, `TSMIAtencion_Click`, `TSMITransferencias_Click`, `TSMIRespaldos_Click`, `TSMIIntercambios_Click`, `TSMIGeneral_Click`, `TSMIEspecifica_Click`, `TSMIValorizada_Click`, `TSMICalidad_Click`, `TSMIGlobal_Click`, `TSMILocal_Click`, `TSMIFormatosInf_Click`, `TSMIPlanillas_Click`, `TSMIListados_Click`, `TSMIRecibos_Click`, `TSMIEtiquetas_Click`, `TSMIBasicos_Click`, `TSMIAdicionales_Click`, `TSMIComplementarios_Click`, `TSMIConstituyentes_Click`, `TSMICostos_Click`, `TSMIUsuarios_Click`, `TSMIPacientes_Click`, `TSMIPrestacionesDef_Click`, `TSMIPrestacionesVal_Click`, `TSMIConfiguracion_Click`, `TSMIRegistro_Click`, `TSMIAyuda_Click`, `BMenuP_Click`

**Total: 130 de 130 manejadores (87 de `Menu11_Citaciones` y 43 de las 12 ventanas). Sin asignar: 0.**
