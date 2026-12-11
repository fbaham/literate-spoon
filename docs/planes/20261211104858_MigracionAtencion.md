# Plan: Migración de Atención (Menu23 y sus ventanas) a AliquaLab

- **Plan padre:** `docs/planes/20261210154406_MigracionNeolabAliquaLab.md` (subtarea 38).
- **Origen:** `legacy/Neolab2.0_src/Nobel/Menu23_Atencion.cs` y 16 ventanas que abre: ActualizarPaciente, BK,
  BusquedaC, BusquedaS, Colores, CorreoE, Eliminados, Etiquetas, Historico, HistoricoP, HistoricoPaciente,
  ImagenesRes, NumerosdeOrden, Ordenes, PdfsBK y TrazasHistorico (el plan padre habla de 15).
- **Estado:** propuesta. Nada implementado.

## Objetivo

Reescribir el flujo operacional de Atención (ingreso de órdenes, resultados, validación, informes, impresiones, envíos
e integraciones) sobre el esquema actual de `labocenter`, sin cambiarlo y conviviendo con Neolab.

## Alcance

**Incluye:** todo lo alcanzable desde un manejador de eventos de esos 17 archivos.

**No incluye:** entidades `Orden` / `Peticion` / `ResultadoExamen`, enum `EstadoOrden`, puerto `IOrdenData`, su
implementación (lectura y escritura de `ordenesL`, `ordenesLAAAAMM`, `peticionesLAAAAMM`) y la toma de correlativos con
bloqueo: son la **subtarea 39 del plan padre**, requisito de este plan (aquí solo se amplían). Tampoco Citaciones (40),
Toma de muestras (42), Recepción (43), Transferencias/Intercambios de `Menu31`/`Menu33` (44) ni la comunicación con
equipos ya migrada (37).

**Ya migrado y que solo se conecta:** pacientes (`IPacienteService`, `PacienteEditDialog`, `PacienteSearchDialog`,
`PacienteHistoryDialog`), lookups, prestaciones y precios (`IPrestacionService`, `IValorizacionService`), formatos
(subtareas 34 y 35), PDF/visor/impresión (`IPdfService`, `IDocumentViewer`, `IPrinterService`), Excel
(`ISpreadsheetService`), etiquetas (`ILabelPrinter`), FTP y correo (`IFileTransfer`, `IMailSender`), SOAP
(`ILabExchangeClient`, `IReportDeliveryClient`, `IRayenClient`, `IHospitalCastroClient`), permisos (`Permission`) y
tablas mensuales (`IMonthlyTableResolver`).

## Hallazgos

### Tamaño
- `Menu23_Atencion.cs`: 763 métodos (762 más el constructor), **345 manejadores** y 1.517 literales SQL. Las 16
  ventanas suman 70 manejadores. Total: **415**.
- **75 métodos (unas 24 mil líneas, 304 literales SQL) no son alcanzables** desde ningún manejador (análisis estático):
  variantes antiguas (`*0`, `*V2`, `PrepararHojasV0/V1/Hx`, `ReEnviaraWeb0`, `GenerarInformesWebDual0`,
  `IncorporarOrdenes`, `IncorporarDesdeHL7`, `ActualizarOL`, etc.). No se portan.
- `CHP01_CheckedChanged` (4.534 líneas, 546 casillas) es un panel rápido de exámenes configurado desde la base: se
  reemplaza por una lista alimentada por datos. `IngresarOrden` tiene 7.313 líneas y `ModificarOrden` 2.400.

### Críticos (afectan integridad de datos)
1. **Sin transacciones** (ni un `BeginTransaction`) y **sin ningún índice ni clave en toda la base** (`sys.indexes`).
2. **El bloqueo del legacy es una marca de aplicación:** según `parametrosgloL.tipobloqueo`, `IngresarOrden` y
   `ModificarOrden` usan `parametrosgloL.bloqueo` (global) o `elementos1L.bloqueo` (por procedencia): leen 0, escriben
   1 en otra sentencia (no atómico), y tras 3 esperas ofrecen forzar. AliquaLab debe respetar esa marca (tomarla con un
   `UPDATE ... WHERE bloqueo = 0` atómico) además de su propio bloqueo; `UPDLOCK, HOLDLOCK` solo no coordina con Neolab.
3. **`SiguienteCorrelativo` lee y escribe `correlativosL` en conexiones separadas** (números repetibles). Además, en
   `gmensual` el `SELECT` filtra por `ss` (semana) pero las filas se graban con `mm`: no encuentra la fila y reinicia
   en 1. `gsemanal` tiene el cruce inverso. Tipos: `P` paciente, `U` interno/único, `N` interno por estación, `D`,
   `S`, `M`, `A`, `GD`, `GS`, `GM`, `GA`, `GU`, `F` ficticio, `C` cédula, `I` imagen (`Ventana_ImagenesRes`).
4. **Eliminación definitiva incompatible con el esquema actual:** copia con `INSERT INTO xxxdelL SELECT * FROM xxxL...`
   pero `peticionesdelL` tiene 84 columnas y `peticionesL202612` 133; `ordenesdelL` 30 y `ordenesL202612` 39;
   `logsdelL` 12 y `logsL202612` 11 (y esta no tiene `eliminacion`, que el legacy actualiza). Fallaría a mitad de
   camino, después de haber borrado el índice en `ordenesL`.
5. **Efectos externos dentro de la grabación:** `IngresarOrden`, `ModificarOrden` y `GrabarResultados` llaman SOAP y
   suben por FTP mientras escriben. En AliquaLab van después del `commit`, con reintento, y su fallo no revierte.
6. **La auditoría es editable:** `Ventana_TrazasHistorico` modifica y borra filas de `logsLAAAAMM` y cambia a mano el
   estado de un examen.
7. SQL concatenado con datos digitados y de archivos/servicios externos; credenciales y direcciones IP literales en el
   código (no se copian; rotar).
8. 63 ramas condicionadas a una instalación concreta (IP en la cadena de conexión, nombre de sistema, id web).

### Tablas ausentes en `labocenter`
`atencioneslab`, `atencionesL`, `exameneslab`, `historicosPA`, `ingresos`, `ingresoslab`, `ingresoshis`, `ingresosbak`,
`logsLU`, `ordenesLU`, `ordenesLUU`, `pacientesLU`, `peticionesLU`, `procedenciasL`, `resultadosL`. Pertenecen a bases
web/externas o a modos que esta instalación no usa. `peticionesL*` tiene 80, 85, 86 o 133 columnas según el período.

## Reglas de negocio implícitas

A confirmar leyendo el detalle en cada subtarea; son el punto de partida de sus pruebas.

| # | Regla | Dónde | Subtarea |
|---|---|---|---|
| R1 | El perfil (posiciones 5 a 8, 13 a 18, 22, 24 a 26) habilita ingreso, modificación, eliminación, validación, desvalidación, históricos, restringidos, informes y web | `LeerAtributos` y manejadores | A1 |
| R2 | La numeración de la orden depende de `ncorrel` (diaria, semanal, mensual, anual o por grupo), con rango por procedencia (`elementos1L.inicial`, `cupo`, `alternativa`) y modo por estación; hay cédula ficticia y N° de paciente correlativos | `SiguienteCorrelativo`, `SgteOrdenManual` | A2 |
| R3 | Un examen no repetible no se agrega dos veces; si se pidió hace menos de N días se avisa (el signo de `aviso` cambia el trato); grupos y elementos de la orden (E5 a E10, E16) agregan exámenes solos; hay adjuntos, asociados, insumos y deshabilitados | `AgregarPrestaciones`, `AvisoDe`, `FechaMenor` | A7 |
| R4 | La lista de precios sale de `relacionesL` según los elementos de la orden; hay costo adjunto, descuentos, forma de pago y recálculo | `DeterminarLista`, `ValorActualizadoDe` | A8 |
| R5 | Estados de petición: Ingresado, Recepcionado, Digitado, Validado, Revisado, Eliminado (más Pendiente, Recibido, Solicitado, Procesado, Rechazado en integraciones). La orden guarda contadores `examenes`, `validados`, `transmitidos` | varios | A9, A15 |
| R6 | Validar exige perfil 13, parámetros obligatorios completos y confirmación ante valores críticos (`<<`, `>>`). Con doble validación, un segundo usuario deja el examen en `Revisado` | `GrabarResultados` | A15 |
| R7 | Desvalidar exige perfil 14 y vuelve a `Digitado`; solo exámenes marcados desvalidables | `BDesvalidarO`, `EsDesValidable` | A15 |
| R8 | Eliminar exige perfil 8; con resultados validados exige además perfil 14. Lógica por defecto; definitiva si lo dice la parametrización o la casilla especial de administrador/soporte | `BEliminar`, `CHEsp` | A12 |
| R9 | Referencias y críticos dependen de edad y sexo; fórmulas, condiciones y equivalencias recalculan otros parámetros (sintaxis definida en el formato de examen, P19 del plan de Prestaciones) | `EvaluarResultados`, `CalcularFormula`, `EvaluarCondicion` | A14 |
| R10 | Exámenes VIH: orden o informe aparte, nombre codificado del paciente y ocultamiento según parámetros | `vihaparte`, `vihoculto`, `vihorden`, `NombreCompuestoDe` | A7, A23 |
| R11 | Exámenes restringidos para ingreso, impresión o web según perfil y definición | `Restringido*`, `Imprimible`, `SubibleWeb` | A15, A24, A29 |
| R12 | Imprimir marca `impreso = 1`; enviar incrementa `transmitido`; cada PDF web usa un índice (`indiceweb`, `indiceweb2`) | `MarcarImpreso`, `MarcarSubido`, `SgteNI` | A24, A29, A31 |
| R13 | Cada acción deja traza con secuencia por orden/examen (ingreso, modificación, validación, desvalidación, eliminación, recepción, impresión, envío) | `GrabarLog*`, `SgteSec` | A3 |
| R14 | Al crear la orden o recibirla de otra sede se prepara la carga a equipos (`instanciaslogLAAAAMM`) | `PrepararCarga` | A36 |
| R15 | Tomar una orden originada en citación actualiza `citacionesL.estado` solo en métodos no alcanzables; confirmar con Citaciones | `IncorporarOrdenes` | 40 |

## Tablas escritas, transacción y bloqueo

| Tabla | Operaciones | Unidad atómica / bloqueo | Subtarea |
|---|---|---|---|
| `correlativosL` | I, U | dentro de la transacción de la orden; bloqueo por (tipo, período, elemento) y marca legacy | 39, A2, A19 |
| `parametrosgloL.bloqueo`, `elementos1L.bloqueo` | U | marca de compatibilidad; liberar siempre | A2 |
| `ordenesL` (índice) | I, D | con la orden mensual | 39, A9, A12 |
| `ordenesLAAAAMM` | I, U, D | por orden (`unico`) | 39, A9, A10, A12, A15, A21, A29, A31 |
| `peticionesLAAAAMM` | I, U, D | por orden (`unico`, `linea`); contadores de la orden en la misma transacción | 39, A9, A10, A15, A24, A28, A29 |
| `pacientesL`, `pacientesregL` | I, U | con la orden; reutilizar `IPacienteService`/`IPacienteData` | A6, A9 |
| `elementosdetL` | I (códigos creados al vuelo: médico, etc.) | con la orden o la incorporación | A6, A9, A32 a A34 |
| `logsLAAAAMM` | I, U, D | en la misma transacción que el cambio auditado | A3, A21 |
| `ordenesdelL`, `peticionesdelL`, `logsdelL` | I, U | transacción única de eliminación, columnas explícitas | A12 |
| `etiquetasL` | I | tras imprimir | A28 |
| `instanciaslogLAAAAMM` | I, D | reutilizar servicio de equipos (37) | A36 |
| `imagenesL` | I, U | fila nueva por imagen | A19 |
| `coloresL`, `ingresosL.estado` | I, U | aviso de refresco entre sesiones; ver DA10 | A5 |
| `citacionesL` | U | con la orden | 40 |
| `examenesdefL`, `examenesdetL` | D, I (al traer de otra sede) | ver DA3 | A35 |
| Externas (`*LU`, `ingresos*`, `atencioneslab`, `historicosPA`, `procedenciasL`, `resultadosL`) | I, U, D | base remota; no participa en la transacción local | A33 a A35 |

## Decisiones pendientes (requieren al usuario)

| Id | Decisión | Recomendación | Bloquea |
|---|---|---|---|
| DA1 | ¿Qué integraciones siguen en uso? `integracion`: 1 BK (txt/Excel), 3 Excel, 4/14 Rayen, 5 HL7, 6 CCM, 7 solicitudes web, 8, 11 PDFs externos; medios BD, FTP, servicio web y texto | Migrar solo las que use el laboratorio; el resto `descartado` | A31 a A35 |
| DA2 | Ramas fijas por instalación (63) | No portarlas; lo que sea necesario pasa a configuración | A29, A31 a A36 |
| DA3 | Al traer de otra sede se reemplazan definiciones de examen (`examenesdefL`/`det`) | No hacerlo desde Atención | A35 |
| DA4 | Eliminación definitiva | Solo eliminación lógica; si se exige la definitiva, copia con columnas explícitas y en transacción | A12 |
| DA5 | Editar/borrar trazas y cambiar estado a mano | Trazas inmutables (solo agregar comentarios); cambio de estado solo administrador y auditado | A21 |
| DA6 | Corregir `gmensual`/`gsemanal` o imitarlo mientras convivan | Corregir leyendo y grabando por la misma columna; antes revisar con el usuario si se usan | A2 |
| DA7 | Forzar el desbloqueo cuando la marca queda pegada | Solo administrador, con aviso | A2 |
| DA8 | Dictado directo (usuarios con ingreso 13/23, texto con N° de placa) | Confirmar si se usa; si no, descartar | A22 |
| DA9 | Procesos automáticos por temporizador en cualquier estación | Una sola estación designada, con estado visible | A36 |
| DA10 | Colores por estación y refresco forzado entre sesiones | Descartar colores; mantener refresco manual y periódico | A5 |
| DA11 | Fidelidad de informes, planillas y recibos: idénticos al legacy o rediseño | Mismas posiciones y paginación (usa los formatos configurados), validado con muestras sintéticas | A23 a A27 |
| DA12 | Agregar índices a `labocenter` (rompe D1) para rendimiento y unicidad | Evaluarlo con el DBA; el plan no lo asume | 39, A4 |

## Diseño

Sigue "Diseño" y "Patrones" del plan padre: `Application/Features/Atencion/{Services,Dtos,Validation,Models}`, datos en
`Infrastructure/Data/Features/Atencion` (y ampliaciones de `Ordenes/OrdenData` como parciales), UI en
`Presentation/Features/Atencion`. SQL parametrizado, tablas mensuales solo vía `IMonthlyTableResolver`, tiempo con
`TimeProvider`/`ClinicalCalendar`, sin `MessageBox` en servicios: las confirmaciones (críticos, avisos, duplicados) se
devuelven como resultado y el servicio se vuelve a invocar con la confirmación. `resultado1..100` y `elementoN` se
tratan como colecciones. Servicios grandes se parten en clases parciales.

Rutas abreviadas: `App/` = `src/Frontend/AliquaLab/Application/Features/Atencion/`, `Data/` =
`src/Frontend/AliquaLab/Infrastructure/Data/Features/Atencion/`, `UI/` =
`src/Frontend/AliquaLab/Presentation/Features/Atencion/`, `Tests/` = `tests/Frontend/AliquaLab.Tests/Features/Atencion/`.
Los puertos `I*Service` / `I*Data` van en `Application/Common/Interfaces` junto con su servicio. Cada subtarea registra
en DI, actualiza la matriz y deja bitácora. `T(x)` =
`dotnet test tests/Frontend/AliquaLab.Tests --filter "FullyQualifiedName~x"`. Pruebas solo con datos sintéticos.

## Fase A — Base

### - [ ] A1: Configuración de Atención y permisos
- **Objetivo:** opciones tipadas con lo que usan `LeerParametrizacion`, `LeerAtributos`, `LeerElementos` y
  `LeerCombos` (`parametrosgloL`, `parametroslocL`, `elementosdefL`, `usuariosL`) y capacidades según perfil (R1).
- **Archivos:** `App/Models/AtencionOptions.cs`, `App/Services/AtencionSettingsService.cs`,
  `Data/AtencionSettingsData.cs`, `Tests/AtencionSettingsTests.cs`.
- **Restricciones:** solo lectura; reutilizar parametrización (30, 32) y `ILookupService`; documentar cada opción usada.
- **Verificación:** `T(AtencionSettings)`.

### - [ ] A2: Política de numeración (depende de DA6, DA7 y subtarea 39)
- **Objetivo:** qué correlativos asigna cada orden y paciente (R2) y compatibilidad con la marca de bloqueo legacy.
- **Archivos:** `App/Services/NumeracionService.cs`, `Data/NumeracionData.cs`, `Tests/NumeracionTests.cs`.
- **Restricciones:** amplía la toma de correlativos de la 39, no la reescribe; marca atómica y liberada ante error.
- **Verificación:** `T(Numeracion)`: cada tipo, rango agotado con salto a alternativa, marca tomada y paralelismo.

### - [ ] A3: Trazas
- **Objetivo:** registrar y leer trazas de orden y de examen con su secuencia (R13).
- **Archivos:** `App/Services/TrazaService.cs`, `Data/TrazaData.cs`, `Tests/TrazaTests.cs`.
- **Restricciones:** participa en la transacción del llamador; mismos textos de `accion` que el legacy; tolerar columnas
  distintas por período.
- **Verificación:** `T(Traza)`.

### - [ ] A4: Selección de órdenes (consulta)
- **Objetivo:** unificar `LeerSeleccionC/NC/AA` y `LeerOrden`: filtros por fecha, rango de número, elementos,
  agrupación, grupo de exámenes, paciente, cédula y estado; vistas por orden y por examen; anterior/siguiente.
- **Archivos:** `App/Dtos/SeleccionDtos.cs`, `App/Services/SeleccionOrdenesService.cs`, `Data/SeleccionData.cs`,
  `Tests/SeleccionOrdenesTests.cs`.
- **Restricciones:** paginado; rango multimes con `IMonthlyTableResolver`; sin N+1 (el legacy consulta por celda).
- **Verificación:** `T(SeleccionOrdenes)` con dos períodos de esquema distinto.

### - [ ] A5: Pantalla principal de Atención
- **Objetivo:** filtros, grillas, selección múltiple, alternar vistas, atajos y acceso a las demás pantallas.
- **Archivos:** `UI/AtencionForm.cs` (+ diseñador), `UI/AtencionFiltrosControl.cs`, `UI/NumerosOrdenDialog.cs`,
  registro en el Shell.
- **Restricciones:** habilitación según A1; los menús `TSMI*` y "Menú principal" los cubre el Shell.
- **Verificación:** prueba manual contra la base de desarrollo, sin capturar datos.

## Fase B — Órdenes

### - [ ] A6: Paciente de la orden
- **Objetivo:** identificar, crear o actualizar el paciente desde la orden (RUT, N° alternativo, cuenta, cédula
  ficticia, edad, elementos 11 a 15, órdenes previas).
- **Archivos:** `App/Services/PacienteOrdenService.cs`, `UI/PacienteOrdenControl.cs`, `Tests/PacienteOrdenTests.cs`.
- **Restricciones:** reutilizar `IPacienteService` y sus diálogos; no duplicar su SQL.
- **Verificación:** `T(PacienteOrden)`.

### - [ ] A7: Exámenes de la orden: agregado y reglas
- **Objetivo:** agregar por código, sigla, nombre, grupo, panel rápido y elementos de la orden (R3, R10).
- **Archivos:** `App/Services/ArmadoPeticionesService.cs`, `App/Models/AvisoPeticion.cs`, `Data/ArmadoData.cs`,
  `Tests/ArmadoPeticionesTests.cs`.
- **Restricciones:** puro respecto de la UI; los avisos se devuelven, no se muestran.
- **Verificación:** `T(ArmadoPeticiones)`: duplicado, grupo, aviso por plazo, deshabilitado, VIH.

### - [ ] A8: Valorización y pagos de la orden
- **Objetivo:** lista aplicable, costo por examen, adjuntos, total, forma de pago, prestador, documento y recálculo (R4).
- **Archivos:** `App/Services/ValorOrdenService.cs`, `Data/ValorOrdenData.cs`, `Tests/ValorOrdenTests.cs`.
- **Restricciones:** reutilizar `IValorizacionService`; permiso `Pagos`.
- **Verificación:** `T(ValorOrden)`.

### - [ ] A9: Crear orden (depende de A2, A3, A6 a A8 y subtarea 39)
- **Objetivo:** `IngresarOrden`: paciente, numeración, orden, peticiones, componentes iniciales y trazas.
- **Archivos:** `App/Services/OrdenService.Create.cs`, `App/Validation/OrdenInputValidator.cs`,
  `Data/OrdenAtencionData.cs`, `Tests/OrdenCreateTests.cs`.
- **Restricciones:** una transacción; idempotente ante doble clic; integraciones solo como evento posterior.
- **Verificación:** `T(OrdenCreate)`: orden completa, falla intermedia revierte, paralelo sin números repetidos.

### - [ ] A10: Modificar orden y sus exámenes
- **Objetivo:** `ModificarOrden`, `ModificarOrdenB`, y agregar o reemplazar un examen desde resultados (traspasando
  resultados).
- **Archivos:** `App/Services/OrdenService.Update.cs`, `Data/OrdenAtencionData.Update.cs`, `Tests/OrdenUpdateTests.cs`.
- **Restricciones:** permisos 6 y 7; no tocar exámenes validados sin desvalidar; transacción y traza.
- **Verificación:** `T(OrdenUpdate)`.

### - [ ] A11: Pantalla de ingreso y modificación de orden
- **Objetivo:** formulario único sobre A6 a A10, con navegación por teclado, anterior/siguiente y limpiar.
- **Archivos:** `UI/OrdenForm.cs` (+ diseñador), `UI/OrdenElementosControl.cs`, `UI/OrdenExamenesControl.cs`.
- **Restricciones:** un control repetido para los elementos E1, E5 a E10 y E16; sin lógica de negocio.
- **Verificación:** prueba manual: crear, modificar y comparar las filas con una orden sintética creada en el legacy.

### - [ ] A12: Eliminación de órdenes y exámenes (depende de DA4)
- **Objetivo:** eliminar órdenes o exámenes seleccionados (R8).
- **Archivos:** `App/Services/EliminacionService.cs`, `Data/EliminacionData.cs`, `Tests/EliminacionTests.cs`.
- **Restricciones:** una transacción; formato legacy de la columna `eliminacion`.
- **Verificación:** `T(Eliminacion)`: lógica, permiso con validados, reversión ante falla.

### - [ ] A13: Consulta de eliminados
- **Objetivo:** `Ventana_Eliminados` (órdenes, exámenes, resultados y trazas eliminados).
- **Archivos:** `App/Services/EliminadosQueryService.cs`, `Data/EliminadosData.cs`, `UI/EliminadosDialog.cs`,
  `Tests/EliminadosTests.cs`.
- **Restricciones:** incluir también los eliminados lógicos; paginado.
- **Verificación:** `T(Eliminados)`.

## Fase C — Resultados

### - [ ] A14: Evaluación de resultados
- **Objetivo:** formato, rangos, referencias, críticos, fórmulas, condiciones y equivalencias (R9).
- **Archivos:** `Domain/Entities/EvaluadorResultado.cs`, `App/Services/EvaluacionService.cs`,
  `App/Models/FormulaEvaluator.cs`, `Tests/EvaluacionTests.cs`.
- **Restricciones:** coordinar con P11 y P19 del plan de Prestaciones; semántica numérica de `DecimalLegacy`.
- **Verificación:** `T(Evaluacion)` con casos sintéticos por tipo de fórmula, sexo y edad.

### - [ ] A15: Grabar, validar y desvalidar
- **Objetivo:** `GrabarResultados`, `GrabarResultadosO/O5/Bloque` unificados (R5 a R7, R11).
- **Archivos:** `App/Services/ResultadoService.cs`, `App/Services/ResultadoService.Validacion.cs`,
  `Data/ResultadoData.cs`, `Tests/ResultadoTests.cs`.
- **Restricciones:** una transacción por orden con contadores recalculados; detectar cambio concurrente antes de pisar;
  traza por examen.
- **Verificación:** `T(Resultado)`: digitar, validar, doble validación, desvalidar, crítico sin confirmar.

### - [ ] A16: Resultados por orden (UI)
- **Objetivo:** buscar orden, lista de exámenes, grilla de resultados, evaluar, validar, agregar/reemplazar.
- **Archivos:** `UI/ResultadosOrdenForm.cs` (+ diseñador), `UI/ResultadosGridControl.cs`.
- **Restricciones:** la grilla se reutiliza en A17; permiso 9.
- **Verificación:** prueba manual.

### - [ ] A17: Resultados por paciente y revisión (UI)
- **Objetivo:** recorrido por las órdenes seleccionadas (`IngresaroRevisarResultadosPaciente`), modo solo ver.
- **Archivos:** `UI/ResultadosPacienteForm.cs` (+ diseñador).
- **Restricciones:** permiso 10; avisar cambios sin grabar.
- **Verificación:** prueba manual.

### - [ ] A18: Resultados grupales (filas y columnas)
- **Objetivo:** ingreso y validación en bloque.
- **Archivos:** `App/Services/ResultadoService.Bloque.cs`, `UI/ResultadosBloqueForm.cs`, `Tests/ResultadoBloqueTests.cs`.
- **Restricciones:** mismas reglas de A15; permisos 11 y 12.
- **Verificación:** `T(ResultadoBloque)` + prueba manual.

### - [ ] A19: Predefinidos, ayudas, texto largo e imágenes de resultado
- **Objetivo:** listas predefinidas, selección múltiple, ayuda por parámetro y `Ventana_ImagenesRes`.
- **Archivos:** `App/Services/AyudaResultadoService.cs`, `Data/AyudaResultadoData.cs`, `UI/PredefinidosControl.cs`,
  `UI/ImagenResultadoDialog.cs`, `Tests/AyudaResultadoTests.cs`.
- **Restricciones:** imagen elegida con diálogo; correlativo `I` en la transacción de la imagen.
- **Verificación:** `T(AyudaResultado)` + prueba manual.

### - [ ] A20: Historial de resultados
- **Objetivo:** histórico de un parámetro (`Ventana_Historico`), del examen (`HistoricoP`) y del paciente.
- **Archivos:** `App/Services/HistorialResultadoService.cs`, `Data/HistorialData.cs`,
  `UI/HistoricoResultadoDialog.cs`, `Tests/HistorialResultadoTests.cs`.
- **Restricciones:** el del paciente ya existe (`PacienteHistoryDialog`); permisos 15 y 16.
- **Verificación:** `T(HistorialResultado)`.

### - [ ] A21: Detalle de orden, condiciones y trazas (depende de DA5)
- **Objetivo:** `Ventana_Ordenes` y `Ventana_TrazasHistorico`: ver trazas, agregar comentario, cambiar condición y
  estado, imprimir.
- **Archivos:** `App/Services/CondicionOrdenService.cs`, `UI/DetalleOrdenDialog.cs`, `UI/TrazasDialog.cs`,
  `Tests/CondicionOrdenTests.cs`.
- **Restricciones:** usa A3; `condicionesL`, `fh3d`; permiso 17 para comentarios.
- **Verificación:** `T(CondicionOrden)` + prueba manual.

### - [ ] A22: Dictado directo (depende de DA8)
- **Objetivo:** pantalla de texto libre que identifica la muestra por N° de placa, recupera y graba.
- **Archivos:** `App/Services/DictadoService.cs`, `UI/DictadoForm.cs`, `Tests/DictadoTests.cs`.
- **Restricciones:** no grabar si no se identifica una única muestra.
- **Verificación:** `T(Dictado)`.

## Fase D — Documentos

### - [ ] A23: Composición del informe de resultados
- **Objetivo:** modelo de páginas con membrete, encabezado, cuerpo (incluido extendido e imágenes), pie y firmas, según
  formatos (`elementosinfL`, `formatosL`, `examenesdetL`).
- **Archivos:** `App/Models/InformeDocumento.cs`, `App/Services/InformeComposer.cs`,
  `App/Services/InformeComposer.Cuerpo.cs`, `Data/InformeData.cs`, `Tests/InformeComposerTests.cs`.
- **Restricciones:** una sola implementación para impresión, vista previa, web y correo; produce `PrintableDocument`.
- **Verificación:** `T(InformeComposer)`: paginación y saltos con exámenes sintéticos; comparación visual (DA11).

### - [ ] A24: Imprimir informes
- **Objetivo:** individual y grupal, vista previa, marcar impreso y trazar (R11, R12).
- **Archivos:** `App/Services/InformeService.cs`, `UI/ImprimirInformesDialog.cs`, `Tests/InformeServiceTests.cs`.
- **Restricciones:** la vista previa no marca; permiso 22; marcar solo si la salida tuvo éxito.
- **Verificación:** `T(InformeService)` + prueba manual.

### - [ ] A25: Planillas de trabajo
- **Objetivo:** `PrepararHojasH`, `PrepararHojasV` y `PrepararHojasHV`.
- **Archivos:** `App/Services/PlanillaTrabajoService.cs`, `App/Models/PlanillaTrabajoLayout.cs`,
  `Data/PlanillaData.cs`, `Tests/PlanillaTrabajoTests.cs`.
- **Restricciones:** usa los formatos de la subtarea 35; permiso 21.
- **Verificación:** `T(PlanillaTrabajo)` + prueba manual.

### - [ ] A26: Listados resumen
- **Objetivo:** listado de órdenes en PDF y Excel.
- **Archivos:** `App/Services/ListadoOrdenesService.cs`, `UI/ListadoOrdenesDialog.cs`, `Tests/ListadoOrdenesTests.cs`.
- **Restricciones:** `IPdfService`, `ISpreadsheetService`; sin Interop.
- **Verificación:** `T(ListadoOrdenes)`.

### - [ ] A27: Recibos y comprobantes
- **Objetivo:** `PrepararReciboPdf`, `PrepararReciboSecuencial` y la impresión directa (`PrintDocument1_PrintPage`).
- **Archivos:** `App/Services/ReciboService.cs`, `App/Models/ReciboLayout.cs`, `Data/ReciboData.cs`,
  `Tests/ReciboTests.cs`.
- **Restricciones:** impresora de la estación sin cambiar la predeterminada de Windows; permiso 20.
- **Verificación:** `T(Recibo)` + prueba manual.

### - [ ] A28: Etiquetas de código de barras
- **Objetivo:** `PrepararEtiquetas` (qué tubos y etiquetas corresponden) e impresión manual (`Ventana_Etiquetas`).
- **Archivos:** `App/Services/EtiquetaOrdenService.cs`, `Data/EtiquetaOrdenData.cs`, `UI/EtiquetaManualDialog.cs`,
  `Tests/EtiquetaOrdenTests.cs`.
- **Restricciones:** imprimir con `ILabelPrinter`; registrar `etiquetasL`; permiso 19.
- **Verificación:** `T(EtiquetaOrden)` con impresora falsa + prueba manual.

## Fase E — Envíos e integraciones

Todas: clientes ya migrados, credenciales del almacén protegido, pruebas con clientes falsos, operaciones idempotentes
y marcar como enviado solo tras confirmación.

### - [ ] A29: Envío de informes a la web
- **Objetivo:** generar PDF, subirlo (FTP o `EnvioInformes`), avisar resultados y eliminar PDFs publicados.
- **Archivos:** `App/Services/PublicacionInformeService.cs`, `UI/EnvioWebDialog.cs`, `Tests/PublicacionInformeTests.cs`.
- **Restricciones:** usa A23; permiso 24; fallos visibles y reintentables.
- **Verificación:** `T(PublicacionInforme)`.

### - [ ] A30: Informe por correo
- **Objetivo:** `Ventana_CorreoE`: destinatario, asunto, adjunto y envío.
- **Archivos:** `App/Services/CorreoInformeService.cs`, `UI/CorreoInformeDialog.cs`, `Tests/CorreoInformeTests.cs`.
- **Restricciones:** `IMailSender`; confirmar destinatario; dejar traza.
- **Verificación:** `T(CorreoInforme)`.

### - [ ] A31: PDFs externos (depende de DA1)
- **Objetivo:** `Ventana_PdfsBK`: asociar PDFs de un derivador a órdenes y subirlos (`indiceweb2`).
- **Archivos:** `App/Services/PdfExternoService.cs`, `UI/PdfExternoDialog.cs`, `Tests/PdfExternoTests.cs`.
- **Restricciones:** no borrar el archivo local hasta confirmar la subida.
- **Verificación:** `T(PdfExterno)`.

### - [ ] A32: Incorporación desde archivos (depende de DA1)
- **Objetivo:** `Ventana_BK` (resultados desde texto/Excel) y órdenes desde Excel o texto.
- **Archivos:** `App/Services/ImportacionArchivoService.cs`, `App/Models/FormatosImportacion.cs`,
  `UI/ImportacionDialog.cs`, `Tests/ImportacionArchivoTests.cs`.
- **Restricciones:** validar todo antes de escribir; previsualizar; transacción por orden; no sobrescribir validados.
- **Verificación:** `T(ImportacionArchivo)`.

### - [ ] A33: Rayen (depende de DA1)
- **Objetivo:** traer órdenes, aceptar o rechazar, notificar preinforme y resultados.
- **Archivos:** `App/Services/RayenOrdenService.cs`, `Data/RayenData.cs`, `UI/RayenDialog.cs`, `Tests/RayenOrdenTests.cs`.
- **Restricciones:** `IRayenClient`; las notificaciones no se reintentan a ciegas.
- **Verificación:** `T(RayenOrden)`.

### - [ ] A34: HL7, CCM, Fonasa y cuenta corriente (depende de DA1)
- **Objetivo:** incorporar órdenes HL7 y CCM, certificar Fonasa y consultar cuenta/admisión.
- **Archivos:** `App/Services/IngresoExternoService.cs`, `App/Models/Hl7OrdenParser.cs`, `Data/IngresoExternoData.cs`,
  `Tests/IngresoExternoTests.cs`.
- **Restricciones:** `IHospitalCastroClient`; crear órdenes solo por A9.
- **Verificación:** `T(IngresoExterno)` con mensajes sintéticos.

### - [ ] A35: Intercambio entre sedes y servidor web (depende de DA1 a DA3; coordinar con subtarea 44)
- **Objetivo:** botones "Incorporar desde Web", "Actualizar hacia/desde medio externo" por BD, FTP, servicio web y texto.
- **Archivos:** `App/Services/SincronizacionService.cs`, `App/Services/SincronizacionService.Recibir.cs`,
  `Data/SincronizacionData.cs`, `UI/SincronizacionDialog.cs`, `Tests/SincronizacionTests.cs`.
- **Restricciones:** un protocolo común con transportes intercambiables; si quedan más de dos transportes, una sesión
  por transporte; nunca borrar en origen sin confirmar en destino.
- **Verificación:** `T(Sincronizacion)`.

### - [ ] A36: Procesos automáticos y carga a equipos (depende de DA9)
- **Objetivo:** temporizadores de envío, incorporación y actualización (`Timer_Tick`, `TimerIS_Tick`) y preparación de
  carga a equipos (R14).
- **Archivos:** `App/Services/AutomatizacionService.cs`, `App/Services/CargaEquiposService.cs`,
  `UI/AutomatizacionControl.cs`, `Tests/AutomatizacionTests.cs`.
- **Restricciones:** sin solapar ejecuciones; reutiliza A29, A33 a A35 y el servicio de equipos (37).
- **Verificación:** `T(Automatizacion)` con `TimeProvider` falso.

## Cierre

### - [ ] A37: Paridad y cierre
- **Objetivo:** matriz sin filas `pendiente` de estos 17 archivos y plan movido a `docs/planes/historico/`.
- **Archivos:** `docs/aliqualab/MatrizParidad.md`, este plan, bitácora.
- **Restricciones:** cada función descartada lleva su motivo.
- **Verificación:** `dotnet build zentri-rad.slnx` y `T(Atencion)` en verde.

## Orden sugerido

Subtarea 39, A1, A3, A2, A4, A5, A6 a A12, A14, A15, A16, A23, A24, A28 (con esto hay un flujo completo utilizable);
luego A17 a A21, A13, A25 a A27, A29, A30; A22 y A31 a A36 según decisiones; A37.

## Riesgos y limitaciones

- Inventario estático (nombres, cableado de eventos, llamadas y SQL por script); no se ejecutó el legacy. Un manejador
  asignado a una subtarea puede contener ramas que correspondan a otra (`OperacionOrd_KeyUp`, `BBuscarF_Click`,
  `BWeb2_Click`).
- Las grillas del legacy usan columnas por índice (`Cells[30]`): su significado hay que deducirlo en A14 y A15.
- Convivencia: sin índices ni claves, la unicidad depende solo de respetar la marca de bloqueo y el orden de escritura.

## Anexo: manejador → subtarea

Generado por script sobre los métodos con firma `(object, *EventArgs)` de los 17 archivos. Cada manejador aparece una
sola vez. `Shell` = navegación ya cubierta por el Shell (subtarea 11). `Descartado` = botones ocultos de desarrollo
(`Button1` a `Button3`, `BEspecial1`) y `Ventana_Colores` (DA10). A2, A3, A9, A23 y A37 no tienen manejadores propios:
son servicios invocados desde otros.

**A1** (2)
- Menu23: `OperacionOrd_Load`, `OperacionOrd_Activated`

**A4** (7)
- Menu23: `BAplicar_Click`, `BAplicarO_Click`, `BAplicarS_Click`, `BAnteriorO_Click`, `BSgteO_Click`, `TBOrdenO_TextChanged`, `TBOrdenO_KeyPress`

**A5** (51)
- Menu23: `OperacionOrd_KeyUp`, `Me_FormClosing`, `BVerSel_Click`, `BIngPac2_MouseDown`, `BAmpliar_Click`, `BAmpliarR_Click`, `BAlternar_Click`, `BLimpiar_Click`, `BNombre_Click`, `BMes_Click`, `BMesA_Click`, `BMesS_Click`, `BInicio_Click`, `BBuscarO_Click`, `CHSelM_CheckedChanged`, `CHTodos_CheckedChanged`, `CBElemento0_SelectedValueChanged`, `CBElemento1_SelectedValueChanged`, `CBElemento1G_SelectedValueChanged`, `CBElemento5_SelectedValueChanged`, `CBElemento6_SelectedValueChanged`, `CBElemento7_SelectedValueChanged`, `CBElemento8_SelectedValueChanged`, `CBElemento9_SelectedValueChanged`, `CBElemento10_SelectedValueChanged`, `CBElemento16_SelectedValueChanged`, `CBElemento2_SelectedValueChanged`, `CBElemento3_SelectedValueChanged`, `CBElemento4_SelectedValueChanged`, `TBCedulaS_TextChanged`, `TBNombreS_TextChanged`, `DTPDesde_KeyPress`, `DTPHasta_KeyPress`, `TBDesde_KeyPress`, `TBHasta_KeyPress`, `CHModPacM_CheckedChanged`, `CHModPacR_CheckedChanged`, `CHIngResM_CheckedChanged`, `CHIngResP_CheckedChanged`, `CHIngResF_CheckedChanged`, `CHIngResC_CheckedChanged`, `CHRes_CheckedChanged`, `CHSoloRes_CheckedChanged`, `CHEnC_CheckedChanged`, `CHVPI_CheckedChanged`, `CHEnW_CheckedChanged`, `CBInicio_SelectedValueChanged`, `TSMIRefresco_Click`, `BRefresco_Click`
- NumerosdeOrden: `NumerosOrden_Load`, `BSeleccionar_Click`

**A6** (57)
- Menu23: `BActualizar_Click`, `BIngresar_Click`, `BCambiar_Click`, `BCrearP_Click`, `BBuscarP_Click`, `BEdad_Click`, `BVih_Click`, `TBCedula_GotFocus`, `TBCedula_LostFocus`, `TBCedula_KeyPress`, `TBNombre_GotFocus`, `TBNombre_LostFocus`, `TBNombre_KeyPress`, `TBApellidos_GotFocus`, `TBApellidos_LostFocus`, `TBApellidos_KeyPress`, `CBSexo_GotFocus`, `CBSexo_LostFocus`, `CBSexo_KeyPress`, `TBFNac_GotFocus`, `TBFNac_LostFocus`, `TBFNac_KeyPress`, `TBEdad_GotFocus`, `TBEdad_LostFocus`, `TBEdad_KeyPress`, `TBEle11_GotFocus`, `TBEle11_LostFocus`, `TBElemento11_KeyPress`, `TBEle12_GotFocus`, `TBEle12_LostFocus`, `TBElemento12_KeyPress`, `TBEle13_GotFocus`, `TBEle13_LostFocus`, `TBElemento13_KeyPress`, `TBEle14_GotFocus`, `TBEle14_LostFocus`, `TBElemento14_KeyPress`, `TBEle15_GotFocus`, `TBEle15_LostFocus`, `TBElemento15_KeyPress`
- ActualizarPaciente: `ActualizarPacientes_Load`, `BAceptar_Click`, `BCancelar_Click`, `BEdad_Click`, `TBCedula_KeyPress`, `TBNombre_KeyPress`
- BusquedaC: `VentanaBusquedaC_Load`, `Ventana_Busqueda_Activated`, `DGVPacientes_CellContentClick`, `DGVRuts_CellContentClick`
- BusquedaS: `VentanaBusqueda_Load`, `Ventana_Busqueda_Activated`, `BBuscar_Click`, `BAsignar_Click`, `DGVPacientes_CurrentCellChanged`, `DGVPacientes_CellContentClick`, `TBNombre_KeyPress`

**A7** (17)
- Menu23: `DGVExamenes_GotFocus`, `DGVExamenes_LostFocus`, `DGVExamenes_CellBeginEdit`, `DGVExamenes_CellEndEdit`, `DGVExamenes_CellContentClick`, `DGVExamenes_Click`, `LBCodigos_Click`, `LBCodigos_KeyPress`, `LBCodigos_LostFocus`, `LBExamenes_Click`, `LBExamenes_KeyPress`, `LBExamenes_LostFocus`, `CBExamenes_KeyUp`, `CBExamenes_TextChanged`, `CBExamenes_KeyPress`, `CBExamenes_LostFocus`, `CHP01_CheckedChanged`

**A8** (11)
- Menu23: `BRecalc_Click`, `BCtaCte_Click`, `BAsignar_Click`, `DGVExamenes_CellValueChanged`, `LBFormas_Click`, `LBFormas_KeyPress`, `LBFormas_LostFocus`, `LBPrestadores_Click`, `LBPrestadores_KeyPress`, `LBPrestadores_LostFocus`, `CHTodosC_CheckedChanged`

**A10** (4)
- Menu23: `BAgregarIR_Click`, `BAgregarO_Click`, `BReemplazarIR_Click`, `BReemplazarO_Click`

**A11** (67)
- Menu23: `BIngPac_Click`, `BIngPac2_Click`, `BModificar_Click`, `BModPacIR_Click`, `BModOtra_Click`, `BRevPac2_Click`, `BModPac2_Click`, `BAceptarIP_Click`, `BCancelarIP_Click`, `BSgteIP_Click`, `BAnteriorIP_Click`, `BOrden_Click`, `BCrear5_Click`, `BCrear6_Click`, `BCrear7_Click`, `BCrear8_Click`, `BCrear9_Click`, `BCrear10_Click`, `BCrear16_Click`, `BLimpíarI_Click`, `DTPAtencion_KeyPress`, `TBOrden_KeyPress`, `TBCE1_KeyPress`, `CBEle1_GotFocus`, `CBEle1_LostFocus`, `CBEle1_KeyPress`, `CBEle1_SelectedValueChanged`, `CBEle1B_SelectedValueChanged`, `TBCE5_KeyPress`, `CBEle5_GotFocus`, `CBEle5_LostFocus`, `CBEle5_KeyPress`, `CBEle5_SelectedValueChanged`, `TBCE6_KeyPress`, `CBEle6_GotFocus`, `CBEle6_LostFocus`, `CBEle6_KeyPress`, `CBEle6_SelectedValueChanged`, `TBCE7_KeyPress`, `CBEle7_GotFocus`, `CBEle7_LostFocus`, `CBEle7_KeyUp`, `CBEle7_KeyPress`, `CBEle7_SelectedValueChanged`, `TBCE8_KeyPress`, `CBEle8_GotFocus`, `CBEle8_LostFocus`, `CBEle8_KeyPress`, `CBEle8_SelectedValueChanged`, `TBCE9_KeyPress`, `CBEle9_GotFocus`, `CBEle9_LostFocus`, `CBEle9_KeyPress`, `CBEle9_SelectedValueChanged`, `TBCE10_KeyPress`, `CBEle10_GotFocus`, `CBEle10_LostFocus`, `CBEle10_KeyPress`, `CBEle10_SelectedValueChanged`, `TBCE16_KeyPress`, `CBEle16_SelectedValueChanged`, `CBEle16_GotFocus`, `CBEle16_LostFocus`, `CBEle16_KeyPress`, `TBObs_GotFocus`, `TBObs_LostFocus`, `TBObs_KeyPress`

**A12** (3)
- Menu23: `BEliminar_Click`, `BEliminarO_Click`, `CHEsp_CheckedChanged`

**A13** (6)
- Menu23: `BAuditar_Click`
- Eliminados: `OperacionOrd_Load`, `BBuscar_Click`, `BInicio_Click`, `DGVOrdenes_CurrentCellChanged`, `DGVPeticiones_CurrentCellChanged`

**A14** (2)
- Menu23: `BEvaluarIR_Click`, `BEvaluarO_Click`

**A15** (5)
- Menu23: `BValidar_Click`, `BAceptarIR_Click`, `BAceptarO_Click`, `BVAlidarO_Click`, `BDesvalidarO_Click`

**A16** (8)
- Menu23: `BIngResOrden_Click`, `chkVal_CheckedChanged`, `DGVResultadosO_CellContentClick`, `DGVResultadosO_CellEndEdit`, `DGVExamenesO_CellBeginEdit`, `DGVExamenesO_CellContentClick`, `DGVExamenesO_CurrentCellChanged`, `CHTodosO_CheckedChanged`

**A17** (14)
- Menu23: `BIngRes_Click`, `BIngResIR_Click`, `BIngRes2P_Click`, `BRevRes2P_Click`, `BCancelarIR_Click`, `BSgteIR_Click`, `BAnteriorIR_Click`, `DGVSeleccionE_CellBeginEdit`, `DGVSeleccionEO_CellBeginEdit`, `DGVResultados_CellBeginEdit`, `DGVResultados_CellContentClick`, `DGVResultados_CellEndEdit`, `DGVResultados_CurrentCellChanged`, `CHCompletar_CheckedChanged`

**A18** (7)
- Menu23: `BIngRes2F_Click`, `BAceptarB_Click`, `BValidarB_Click`, `BCancelarB_Click`, `DGVBloque_CellBeginEdit`, `DGVBloque_CellContentClick`, `CHValB_CheckedChanged`

**A19** (36)
- Menu23: `BAyudaResH_Click`, `BAyudaMueH_Click`, `LBPredef_Click`, `LBPredef_KeyPress`, `LBPredef_LostFocus`, `LBPredefB_Click`, `LBPredefB_KeyPress`, `LBPredefB_LostFocus`, `LBPredefO_Click`, `LBPredefO_KeyPress`, `LBPredefO_LostFocus`, `LBSeleccion_Click`, `LBSeleccion_KeyPress`, `LBseleccion_LostFocus`, `LBSeleccionO_Click`, `LBSeleccionO_KeyPress`, `LBseleccionO_LostFocus`, `DGVPredef_CellBeginEdit`, `DGVPredef_CellContentClick`, `DGVPredefO_CellBeginEdit`, `DGVPredefO_CellContentClick`, `PPredef_LostFocus`, `PPredefO_LostFocus`, `BGuardar_Click`, `BGuardarO_Click`, `BAyuda_Click`, `BAyudaO_Click`, `BSeleccionar_Click`, `BSeleccionarO_Click`, `TBCodMueH_KeyPress`
- ImagenesRes: `VentanaImagenes_Load`, `Ventana_ImagenesRes_Activated`, `BAgregar_Click`, `BAceptar_Click`, `BAlternar_Click`, `ListBox1_SelectedIndexChanged`

**A20** (7)
- Menu23: `DGVResultados_CellContentDoubleClick`, `DGVResultadosO_CellContentDoubleClick`
- Historico: `OperacionOrd_Load`
- HistoricoP: `Ventana_HistoricoP_Load`, `BCerrar_Click`
- HistoricoPaciente: `Ventana_HistoricoP_Load`, `BCerrar_Click`

**A21** (21)
- Menu23: `DGVSeleccionE_CellContentClick`, `DGVSeleccionEO_CellContentClick`, `DGVSeleccionP_CellContentClick`, `DGVSeleccionPO_CellContentClick`, `DGVBloque_CellContentDoubleClick`, `DGVExamenesO_CellContentDoubleClick`
- Ordenes: `OperacionOrd_Load`, `BAgregar_Click`, `BCambiarC_Click`, `BImprimir_Click`, `CHTodos_CheckedChanged`
- TrazasHistorico: `OperacionOrd_Load`, `BAgregar_Click`, `BCambiarC_Click`, `BCambiarE_Click`, `BImprimir_Click`, `BModificar_Click`, `BAceptar_Click`, `BCancelar_Click`, `BEliminar_Click`, `TabControl1_Selected`

**A22** (7)
- Menu23: `BIniciarD_Click`, `BGuardarD_Click`, `BNoGuardarD_Click`, `BBorrarD_Click`, `BRecuperarD_Click`, `BAnteriorD_Click`, `BSgteD_Click`

**A24** (3)
- Menu23: `BImpInf2_Click`, `BImpInfO_Click`, `BImpVPO_Click`

**A25** (1)
- Menu23: `BImpPla2_Click`

**A26** (1)
- Menu23: `BImpLis2_Click`

**A27** (2)
- Menu23: `BImpCom_Click`, `PrintDocument1_PrintPage`

**A28** (7)
- Menu23: `BImpEti_Click`, `BManual_Click`, `BImpEti2_Click`
- Etiquetas: `Ventana_Activated`, `BImprimir_Click`, `BLimpiar_Click`, `TBEtq_KeyPress`

**A29** (3)
- Menu23: `BEnvInfO_Click`, `BWeb1_Click`, `BEliminarPdfWeb_Click`

**A30** (2)
- CorreoE: `Ventana_CorreoE_Activated`, `BEnviar_Click`

**A31** (5)
- PdfsBK: `VentanaPdfs_Load`, `ListBox1_SelectedIndexChanged`, `Button1_Click`, `DGVSeleccion_CellContentClick`, `BNombre_Click`

**A32** (4)
- BK: `BK_Load`, `BIncorporar_Click`, `BLeerTxt_Click`, `BLeerExc_Click`

**A34** (5)
- Menu23: `BBuscarF_Click`, `BBuscarCC_Click`, `TBCtaCte_GotFocus`, `TBCtaCte_LostFocus`, `TBCtaCte_KeyPress`

**A35** (3)
- Menu23: `BWeb2_Click`, `BWeb3_Click`, `BWeb4_Click`

**A36** (3)
- Menu23: `CHAutoI_CheckedChanged`, `TimerIS_Tick`, `Timer_Tick`

**Descartado** (9)
- Menu23: `Button1_Click`, `BEspecial1_Click`, `Button2_Click`, `Button3_Click`
- Colores: `VentanaColores_Load`, `LBC_SelectedIndexChanged`, `BAplicar_Click`, `RBN_CheckedChanged`, `RBB_CheckedChanged`

**Shell** (35)
- Menu23: `TSMICierre_Click`, `TSMISalida_Click`, `TSMICitaciones_Click`, `TSMICotizaciones_Click`, `TSMICitacion_Click`, `TSMIToma_Click`, `TSMIRecepcion_Click`, `TSMIAtencion_Click`, `TSMITransferencias_Click`, `TSMIRespaldos_Click`, `TSMIIntercambios_Click`, `TSMIGeneral_Click`, `TSMIEspecifica_Click`, `TSMIValorizada_Click`, `TSMICalidad_Click`, `TSMIGlobal_Click`, `TSMILocal_Click`, `TSMIFormatosInf_Click`, `TSMIPlanillas_Click`, `TSMIListados_Click`, `TSMIRecibos_Click`, `TSMIEtiquetas_Click`, `TSMIBasicos_Click`, `TSMIAdicionales_Click`, `TSMIComplementarios_Click`, `TSMIConstituyentes_Click`, `TSMICostos_Click`, `TSMIUsuarios_Click`, `TSMIPacientes_Click`, `TSMIPrestacionesDef_Click`, `TSMIPrestacionesVal_Click`, `TSMIConfiguracion_Click`, `TSMIRegistro_Click`, `TSMIAyuda_Click`, `BMenuP_Click`

**Total: 415 de 415 manejadores (345 de `Menu23_Atencion` y 70 de las 16 ventanas). Sin asignar: 0.**
