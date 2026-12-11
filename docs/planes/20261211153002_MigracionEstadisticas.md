# Plan: Migración de Estadísticas (Menu41, Menu42, Menu43 y sus ventanas) a AliquaLab

- **Plan padre:** `docs/planes/20261210154406_MigracionNeolabAliquaLab.md` (subtarea 46).
- **Origen:** `legacy/Neolab2.0_src/Nobel/Menu41_EstadisticaGeneral.cs` (general), `Menu42_EstadisticaEspecifica.cs`
  (específica, planillas Excel), `Menu43_EstadisticaValorizada.cs` (valorizada), `Ventana_FormatoEG2.cs`,
  `Ventana_RelacionesEst.cs` y `Ventana_EstadisticaSel.cs`.
- **Estado:** propuesta. Nada implementado.

## Objetivo

Reescribir los tres informes estadísticos (resumen de exámenes y de pacientes, planillas REM y listados específicos,
y estadística valorizada con pagos) sobre el esquema actual de `labocenter`, sin cambiarlo y conviviendo con Neolab,
con consultas por rango de períodos sobre las tablas mensuales, exportación a `.xlsx` y sin Excel instalado.

## Alcance

**Incluye:** todo lo alcanzable desde un manejador de esos 6 archivos (212 manejadores) y sus métodos auxiliares
vivos. Los menús, el reloj y el cierre de sesión de cada formulario quedan en el shell (subtarea 11).

**No incluye:** la base `labcliente` (ver DE1), la definición de prestaciones y su valorización (subtareas 27 a 29,
solo se reutilizan), los formatos de informes de resultados (subtarea 34) ni el control de calidad (47 y 48).

**Ya migrado y que solo se conecta:** tablas mensuales (`IMonthlyTableResolver.ResolveRangeAsync`), lookups
(`ILookupService`, incluida la etiqueta de cada elemento), definiciones de elementos y prestaciones
(`IDefinicionesData`, `IPrestacionData`, `IValorizacionService`), `ISpreadsheetService` (solo exporta o importa una
hoja `.xlsx`: ver E9 y E17), `IFileDialogService`, `DateRangeDialog`, `PeriodDialog`, `ClinicalCalendar`,
`PaginatedList`, `FormBase`/`IFormFactory`, permisos (`Permission.EstadisticaGeneral` 59, `EstadisticaEspecifica` 60,
`EstadisticaValorizada` 61, `EstadisticaCriterios` 65).

## Hallazgos

### Qué está realmente implementado y vivo
Inventario por script: 212 manejadores (`(object, *EventArgs)`) y alcanzabilidad desde los eventos cableados en
`InitializeComponent`, los de carga y cierre, y la llamada a otros métodos (sin comentarios ni nombres originales).

| Archivo | Líneas | Métodos | Manejadores | Código muerto (no alcanzable) |
|---|---|---|---|---|
| `Menu41_EstadisticaGeneral` | 27.908 | 125 | 61 | 22 métodos, 7.768 líneas |
| `Menu42_EstadisticaEspecifica` | 17.149 | 128 | 59 | 9 métodos, 1.543 líneas |
| `Menu43_EstadisticaValorizada` | 10.990 | 88 | 60 | 1 método, 16 líneas |
| `Ventana_FormatoEG2` | 4.066 | 29 | 20 | ninguno |
| `Ventana_RelacionesEst` | 1.056 | 15 | 10 | ninguno |
| `Ventana_EstadisticaSel` | 239 | 6 | 2 | ventana sin uso |

**Funciones no implementadas u ocultas en el legacy (no se portan sin aprobación, DE4):**
1. **Menu42, "Rem 10":** `BPrepararRnE_Click` y `BGenerarRnE_Click` solo muestran "Opción en preparación".
2. **Menu42, "Estudio de Sensibilidad"** (`PSensib`: Bacteria/Antibiótico, formato individual o cuádruple): ninguno
   de sus botones (`Button8`, `Button9`, `Button10`, `Button12`, `Button23`, `Button24`, `Button25`) ni sus combos
   (`CBS*`) tiene manejador, y el panel solo se oculta (`PSensib.Visible = false`), nunca se muestra.
3. **Menu43, panel "Formas de Pago"** (`PanelFdP`: `BPrepararFdP`, `Button2` a `Button6`, `ComboBox1` a `ComboBox3` y
   `ComboBox11` a `ComboBox14`): sin manejadores y siempre oculto. Los botones "Utilizar 1" y "PreFijar 1" del panel
   de pagos (`Button14`, `Button16`) tampoco tienen manejador.
4. **Menu42 `BEjecutar_Click`** (ejecuta en lote todos los criterios marcados sobre una planilla) y **Menu43
   `BPrepararD_Click`** (detalle de atenciones con Excel directo, 467 líneas): tienen manejador pero el botón es
   `Visible = false` y nada lo muestra.
5. **Menu41 `Button1_Click` y `Button2_Click`** (botones "P" y "G", `PrepararRnN`/`GenerarRnN`): ocultos y sin forma
   de mostrarlos. Son los únicos que tocan `labcliente` (ver DE1).
6. **`Ventana_EstadisticaSel`:** sin ninguna referencia (`new` ni `Forms.`) fuera de su definición y de
   `MyProject.cs`. Es un editor de filas de `programacionesL` por código que ningún formulario abre.
7. **Opciones de combo inalcanzables:** `CBEEfectuados` tiene "totalizado por" en el código pero no en la lista de
   opciones (solo "sin distinción", "agrupado por", "solamente de").

Código muerto relevante que **no** se porta: `PrepararRtE`, `PrepararRtE0`, `PrepararRtE1`, `PrepararRn0`,
`PrepararRnE0`, `PrepararRnEAA`, `GenerarRnEV`, `GenerarRnEH`, `GenerarRnEH0`, `GenerarRnEH1`, `GenerarRnED`,
`GenerarRnED0`, `GenerarRnET`, `GenerarRnEE`, `GenerarRsEPropio`, `LeerColumnas`, `LeerExamenes`, `FormulaDe0`,
`CodigoDeSeccionDe`, `CompactoDe`, `DesglosableDe`, `UltimoDe` (Menu41); `Preparar20`, `Generar2`, `Generar2N`,
`Generar20`, `GenerarNuevaPlanilla`, `BorrarPlanillaListado0`, `SeccionDe`, `FonasaDe`, `CantidadDe` (Menu42);
`UltimoDe` (Menu43).

### Qué hace cada módulo (vivo)
- **Menu41 General.** Panel "Resumen de Exámenes" (alcance Resumen, Totales o Insumos; resumen consolidados,
  desglosados, inclusivos, integrados, multiplicados o calculados; "agrupado por" hasta 2 elementos; hasta 5 criterios
  "solamente de"; orden por Fonasa, sección o nombre; vertical u horizontal) y panel "Resumen de Pacientes" (13 modos
  de detalle, 7 elementos de agrupación más "Examen", "Agrupación" y "Cédula"; solo urgentes; enmarcar; compatible con
  tablas dinámicas). Cada uno tiene "Preparar" (vista previa en grilla) y "Generar" (Excel). Dos modalidades de
  criterios prefijados (`EGE`, `EGR`).
- **Menu42 Específica.** Tres paneles vivos: planillas REM (18A, 17A, 11A, 11G, "Propia", "Específica"; formatos 1, 2
  y 3; cobertura todos o validados; actualizar fecha) que **abren una plantilla `.xls` existente y escriben
  cantidades en las filas cuyo código empieza con "03"**; listados de pacientes con un examen (RPR, TBC, Diálisis,
  Derivados) que agregan filas a un `.xls` de listado; y criterios prefijados (`EE`, `EEG`, `ER`).
- **Menu43 Valorizada.** "Detalle de" pacientes atendidos o exámenes efectuados (fecha de atención o de pago; 7 modos
  de valorización: sin valorizar, por costo, por pago, por lista, costo y pago, lista y pago, lista de previsión) y
  "Estado de pago de órdenes" (pagos recibidos, filtro por estado de pago). La grilla de pacientes atendidos permite
  **editar y grabar costo, pago, forma, prestador, documento y fecha de pago** en `peticionesLAAAAMM`.
- **`Ventana_FormatoEG2`:** crea, selecciona, modifica y elimina formatos de columnas de estadística
  (`formatosL` con `tipo = 'estadisticas'` y `elementosestL`), con arrastrar y soltar, ancho, texto, hora y visibilidad.
  Abierta por Menu41 y Menu43 (el plan padre decía Menu41 y Menu42).
- **`Ventana_RelacionesEst`:** edita `relacionesestL` (código REM con hasta 25 pares examen y cantidad). La abren
  Menu41 y Menu42.

### Datos (leídos del DDL de referencia; el contenedor `sqlserver` está detenido y no se inició)
- `programacionesL`: `codigo` nvarchar(5), `item1`..`item50` nvarchar(50) (`item5` de 100), `numero`. Guarda los
  criterios prefijados: `EGE<n>`, `EGR<n>` (Menu41), `EE<n>`, `EEG<n>`, `ER<n>` (Menu42), `VD<n>` (Menu43). El nombre
  del criterio va en `item50`.
- `relacionesestL`: `item`, `codigo` nvarchar(15), `examen1..25` y `cantidad1..25`, `habilitado`.
- `elementosestL` (`conjunto`, `numero`, `columna`, `estadistica`, `ancho`, `contenido`; `numero = 99` son columnas de
  texto) y `formatosL`. Ninguna de estas tablas tiene claves ni índices.
- Las consultas de rango leen el índice global `ordenesL` (`fabsoluta`, `tabla`) y las tablas
  `ordenesLAAAAMM` y `peticionesLAAAAMM`, y las unen con `pacientesL`, `examenesdefL`, `examenesdetL`,
  `examenesgruL`, `agrupacionesL`, `elementosdefL`, `elementosdetL`, `elementos1L`, y `logsLAAAAMM` (modos de
  respuesta de ingreso, validación e impresión, por línea de petición).
- No hay datos reales en el entorno de pruebas ni se consultaron: no hay referencia de uso para validar paridad.

### Críticos
1. **Rendimiento y bloqueo:** sin índices, sin `CommandTimeout` (30 s por defecto en OleDb), sin paginación ni
   cancelación. `PrepararRnE` arma un `UNION` por cada mes del rango y `GenerarRsE` abre 14 conexiones y consulta
   `logsLAAAAMM` por cada línea de petición (N+1). Un rango largo puede dejar la aplicación bloqueada y a Neolab esperando por los
   bloqueos de lectura. El legacy escribe `.xls`, que tiene un tope de 65.536 filas.
2. **SQL concatenado** con textos digitados (códigos de contenido, nombre del subconjunto, cédula, documento al grabar
   pagos) y nombres de tabla armados con texto.
3. **Modificar pagos (Menu43) no es atómico:** un `UPDATE` por fila de `peticionesLAAAAMM` (por `unico` y `linea`) en
   una conexión sin transacción, concatenando `documento`; si falla a la mitad quedan filas a medias. Sin permiso
   propio ni traza (basta el acceso al módulo).
4. **Criterios prefijados:** guardar es `DELETE` y luego `INSERT` sin transacción; si el `INSERT` falla se pierde el
   criterio. Hay una condición de carrera si dos estaciones guardan el mismo número.
5. **Reemplazo de relaciones REM no atómico:** `Ventana_RelacionesEst` usa una marca `habilitado` como transacción
   improvisada (`UPDATE habilitado = 0`, insertar, borrar los 0, `UPDATE habilitado = 1`). Si falla a medias, quedan
   relaciones deshabilitadas o duplicadas.
6. **Plantillas REM:** `.xls` abierto por Jet y por Interop de Office; filas fijas (recorre hasta la 383), el código
   de fila se reconoce por los dos primeros caracteres "03", y la hoja y la ubicación se guardan como texto en
   `programacionesL`. ClosedXML no abre `.xls` (DE3).
7. **Criterios del filtro inconsistentes:** para el elemento 2 los criterios de grupo etario (45) y sexo (24) usan
   siempre `AND` aunque el operador sea "o" (y el 45 ignora el paréntesis); para los elementos 3 y 4 ocurre lo mismo con
   el sexo; el elemento 1 repite una condición (`num == 16 | num == 16`).
8. **Botones de mes:** febrero siempre tiene 28 días, así que "este mes", "<" y ">" nunca llegan al 29 en año
   bisiesto (están copiados en 18 manejadores).
9. **Credenciales embebidas:** el acceso a `labcliente` (Menu41, `PrepararRnN` y `GenerarRnN`) trae usuario `sa`,
   clave e IP en texto plano. No se copian; ver DE1 y el hallazgo del plan padre sobre rotarlas.
10. **Rutas fijas:** los resúmenes se guardan en `c:\neolab2.0\informes\resumen<fecha>.xls` (y `c:\nobel1.0\...`) y
    se abren con Excel.

## Reglas de negocio implícitas

A confirmar leyendo el detalle en cada subtarea; son el punto de partida de sus pruebas.

| # | Regla | Dónde | Subtarea |
|---|---|---|---|
| RE1 | Acceso al formulario: atributo 59 (general), 60 (específica) o 61 (valorizada). Guardar y eliminar criterios prefijados exige el atributo 65; sin él, "actualizar" y "eliminar" no hacen nada | `LeerAtributos`, `DGVPrefijados*_CellContentClick` | E1, E4 |
| RE2 | Las consultas leen el índice `ordenesL` por `fabsoluta` entre las fechas (inclusive), agrupan por `tabla` y consultan cada mes; se excluyen órdenes y peticiones `estado = 'Eliminado'`; "Validados" exige `peticionesL.estado = 'Validado'` | `PrepararRnE` y similares | E3 |
| RE3 | Hasta 5 criterios "solamente de" (elemento + contenido) unidos por "y"/"o"; "o" seguida de "y" abre un paréntesis. Elementos 1, 5 a 10 y 16 filtran `ordenesL.elementoN`; 2 y 3 filtran sección y subsección del examen; 45 el grupo etario y 24 el sexo del paciente | `PrepararRnE` | E2 |
| RE4 | "agrupado por": si el elemento 1 está vacío toma el 2; si son iguales se anula el segundo; elementos consecutivos iguales se unen con "o". "Totales" fuerza "en un solo valor" y "inclusivos" pasa a "integrados" | `BPrepararRnE_Click`, `BGenerarRnE_Click` | E11, E12 |
| RE5 | Orden y agrupación de exámenes: por código Fonasa si "Ordenar por Código Fonasa", por sección si "Agrupar por Sección", si no por nombre; "sólo registros con cantidades" oculta los ceros; subconjunto = `examenesgruL` | `GenerarRnE`, `LeerExamenesGlobal` | E10, E12 |
| RE6 | `parametrosgloL.volumen <> 0` usa la preparación "AA" del resumen de pacientes (`PrepararRsEAA`); `volumen = 2` activa `dual`; `alternativo = 1` marca Fonasa por defecto | `LeerParametrizacion`, `EstadisticaGen_Load` | E1, E14 |
| RE7 | Las seis modalidades de resumen (consolidados, desglosados, inclusivos, integrados, multiplicados, calculados) y los tres alcances no tienen comentarios; su semántica sale solo del código y debe validarse con un usuario | `GenerarRnE`, `GenerarRnEC`, `GenerarRnI` | E12, E13 (DE6) |
| RE8 | El resumen de pacientes tiene 13 modos; "Cédula" reemplaza todos los demás filtros; "Marcar sobre (hh:mm)" y "Solamente urgentes" solo aplican a algunos modos | `GenerarRsE`, `CBEElementos_SelectedValueChanged` | E14, E15 |
| RE9 | Plantilla REM: se busca en la columna elegida (`CBColumnaC`) toda celda cuyos dos primeros caracteres son "03"; su cantidad es la suma de `cantidad × número de exámenes` según `relacionesestL` (`codigo;cantidad;...` hasta 25 pares) y se escribe en la columna destino (`CBColumnaT`) | `BEjecutar_Click`, `ModificarPlanilla*` | E17 a E20 |
| RE10 | La opción "actualizar Fecha" solo se guarda y se restaura en el criterio (`item11`): ningún método vivo la lee para escribir la fecha; cobertura todos o validados se guarda como cadena de bits en `item8` (posiciones 1 y 5) | `DGVPrefijados*`, `BGenerarRnE_Click` | E4, E17 |
| RE11 | Valorización: costo desde `examenescosL` por código y lista; la lista de una previsión sale de `relacionesL` con `tipo = 'R'`; `listasL.dual` controla si hay segunda lista | `CostoDe`, `ListaDe` | E23 |
| RE12 | Al grabar pagos, forma y prestador se truncan a 5 caracteres; la fecha de pago se guarda como AAAAMMDD; solo son editables las columnas de la 11 en adelante | `BAceptarDPA_Click`, `DGVSeleccionDPA_CellBeginEdit` | E27 |
| RE13 | Formatos de estadística: máximo 25 columnas, número de conjunto = último + 1 (sin bloqueo); sin elementos con `columna > 0` el alta falla por índice | `Ventana_FormatoEG2.BCrear_Click` | E5 |
| RE14 | Botones de mes: "este mes" (día 1 a último), "<" y ">" mueven un mes la fecha desde y calculan el último día con tabla fija (febrero 28) | `BMes*_Click` | E1 |

## Tablas escritas, transacción y bloqueo

| Tabla | Operaciones | Unidad atómica / bloqueo | Subtarea |
|---|---|---|---|
| `programacionesL` | I, D | una transacción por criterio (reemplazar = borrar + insertar) con bloqueo por código | E4 |
| `formatosL` (`tipo = 'estadisticas'`), `elementosestL` | I, U, D | una transacción por alta, modificación o baja; número de conjunto con `UPDLOCK, HOLDLOCK` | E5 |
| `relacionesestL` | I, U, D | una transacción para el reemplazo completo (sin la marca `habilitado`) | E7 |
| `peticionesLAAAAMM` (`costo`, `pago`, `forma`, `prestador`, `documento`, `fpago`) | U | una transacción para todo el lote, solo las filas cambiadas, releyendo el valor original | E27 |

Todo lo demás es lectura. Los archivos `.xlsx` se escriben en una carpeta elegida por el usuario, no en rutas fijas.

## Decisiones pendientes (requieren al usuario)

| Id | Decisión | Recomendación | Bloquea |
|---|---|---|---|
| DE1 (D7 del plan padre) | ¿`labcliente` forma parte del alcance? | **Fuera de alcance.** La única referencia son `PrepararRnN` y `GenerarRnN` (tablas `mov<MMAA>`, `examenes` y `procedencias`), alcanzables solo desde los botones ocultos "P" y "G" que nada muestra; embeben IP y credencial. No se portan; D7 sigue pendiente de confirmación del usuario | E10 |
| DE2 | ¿Qué modalidades se usan en producción? (REM 18A, 17A, 11A, 11G, Propia, Específica; listados RPR, TBC, Diálisis, Derivados; pagos recibidos; criterios existentes en `programacionesL`) | Confirmar contra producción y migrar solo las usadas, igual que DC1 de Citaciones | E17 a E21, E24 a E26 |
| DE3 | Las plantillas REM del laboratorio son `.xls`; ClosedXML solo abre `.xlsx` | Solo `.xlsx` (el laboratorio convierte sus plantillas una vez); si no es posible, evaluar NPOI (Apache-2.0) solo para `.xls` | E17 |
| DE4 | Funciones no implementadas u ocultas (REM 10, estudio de sensibilidad, formas de pago, ejecutar en lote, detalle de atenciones `D`, botones "P" y "G") | `descartado (no implementado en el legacy)`; si el usuario las quiere, son funcionalidad nueva con su propio plan | E29 |
| DE5 | Modificar pagos (E27): hoy basta el acceso al módulo y no queda traza | Exigir además un atributo de edición de pagos (definir cuál) y registrar usuario y valores anteriores en `logsLAAAAMM` | E27 |
| DE6 | Semántica de las modalidades de resumen (consolidados, desglosados, inclusivos, integrados, multiplicados, calculados) y de los 13 modos de pacientes | Validar con un usuario del laboratorio y con estudios sintéticos antes de implementar E12, E13 y E15 | E12, E13, E15 |
| DE7 | Aislamiento de lectura y tope de rango: las consultas largas bloquean a Neolab | Lecturas con `READ UNCOMMITTED` solo para estadística (acepta lecturas sucias a cambio de no bloquear), `CommandTimeout` configurable (120 s), aviso sobre 12 meses y tope de 36 | E3 |

## Diseño

Sigue "Diseño" y "Patrones" del plan padre. SQL parametrizado, tablas mensuales solo vía `IMonthlyTableResolver`,
tiempo con `TimeProvider`/`ClinicalCalendar`, sin `MessageBox` en servicios. Todo resumen se calcula en **servicios
que devuelven un modelo de resultado** (`ResumenExamenes`, `ResumenPacientes`, `DetalleValorizado`,
`PlanillaRem`) y la UI solo lo pinta en la grilla o lo exporta; la vista previa y el Excel salen del mismo modelo (el
legacy calculaba dos veces, una en "Preparar" y otra en "Generar").

**Consultas por rango de períodos (E3).**
- El rango (fechas desde y hasta, ambas inclusive) se convierte en `PeriodoMensual` desde y hasta con `ClinicalCalendar`
  y se resuelve con `ResolveRangeAsync`; los meses sin tabla se omiten sin error (el legacy usaba `GROUP BY tabla` sobre
  el índice global `ordenesL`).
- **Una consulta por mes**, parametrizada, con `GROUP BY` en SQL cuando el modo lo permite, y agregación en .NET. No se
  arma un `UNION` por todos los meses (el plan de ejecución crece con el rango y el timeout lo corta).
- Los filtros usan `fabsoluta >= @desde AND fabsoluta <= @hasta` en cada tabla mensual, `estado <> 'Eliminado'` y los
  criterios de RE3 como parámetros; los nombres de columna salen de una lista blanca por elemento.
- Un solo mes a la vez (sin paralelismo) para no saturar la base mientras Neolab escribe; `CommandTimeout` y tope de
  meses por opción (DE7); `CancellationToken` y `IProgress<int>` para la barra de progreso (el legacy usaba `TSPB`).
- Resultados grandes (listado de pacientes, detalle valorizado) se paginan en memoria con `PaginatedList` para la grilla
  y se **escriben por bloques** al `.xlsx` (tope de 1.048.576 filas, sin el tope de 65.536 del `.xls`).
- Se mide con datos sintéticos en E29; si una consulta no cumple, se propone el índice necesario como cambio de esquema
  aparte (D1 lo prohíbe en este plan).

Rutas abreviadas: `App/` = `src/Frontend/AliquaLab/Application/Features/Estadisticas/`, `Data/` =
`src/Frontend/AliquaLab/Infrastructure/Data/Features/Estadisticas/`, `UI/` =
`src/Frontend/AliquaLab/Presentation/Features/Estadisticas/`, `Tests/` =
`tests/Frontend/AliquaLab.Tests/Features/Estadisticas/`. Los puertos `I*Service` / `I*Data` van en
`Application/Common/Interfaces`. Cada subtarea registra en DI, actualiza la matriz y deja bitácora.
`T(x)` = `dotnet test tests/Frontend/AliquaLab.Tests --filter "FullyQualifiedName~x"`. Pruebas solo con datos
sintéticos.

## Fase A — Base común

### - [ ] E1: Opciones, permisos y rangos de fechas
- **Objetivo:** opciones tipadas con lo que leen `LeerParametrizacion` y `LeerAtributos` (`parametrosgloL`:
  `numeracion`, `orden`, `volumen`, `vih`, `alternativo`; permisos 59, 60, 61 y 65) y los atajos de rango "este mes",
  anterior y siguiente (RE14) con `ClinicalCalendar`.
- **Archivos:** `App/Models/EstadisticaOptions.cs`, `App/Services/EstadisticaSettingsService.cs`,
  `App/Models/RangoFechas.cs`, `Data/EstadisticaSettingsData.cs`.
- **Restricciones:** el último día del mes sale del calendario (febrero bisiesto, fix del hallazgo 8); sin
  `DateTime.Now`; no usar posiciones de perfil fuera de `Permission`.
- **Verificación:** `T(EstadisticaSettings)` y `T(RangoFechas)` (año bisiesto, cambio de año).

### - [ ] E2: Filtro por criterios
- **Objetivo:** modelo `CriterioEstadistico` (hasta 5 pares elemento y contenido unidos por "y"/"o") y su traducción
  a SQL parametrizado, con los elementos 1, 5 a 10, 16, sección, subsección, grupo etario y sexo (RE3).
- **Archivos:** `App/Models/CriterioEstadistico.cs`, `App/Validation/CriterioEstadisticoValidator.cs`,
  `Data/CriterioSqlBuilder.cs`.
- **Restricciones:** paréntesis correctos para "o" seguida de "y" (corrige hallazgo 7); lista blanca de columnas; nada
  de texto digitado dentro del SQL; la descripción del alcance ("solamente de A y B") sale del mismo modelo.
- **Verificación:** `T(CriterioEstadistico)` con todas las combinaciones y/o de dos a cinco criterios.

### - [ ] E3: Motor de consultas por rango de períodos (depende de E1, DE7)
- **Objetivo:** puerto `IEstadisticaData` con la lectura por mes (órdenes, peticiones, pacientes y exámenes) según el
  diseño de consultas por rango, tope de meses, `CommandTimeout`, cancelación y progreso.
- **Archivos:** `Application/Common/Interfaces/IEstadisticaData.cs`, `App/Models/ConsultaRango.cs`,
  `Data/EstadisticaData.cs`.
- **Restricciones:** una consulta por mes; omitir meses sin tabla; sin `UNION` gigante; `READ UNCOMMITTED` según DE7;
  columnas por nombre (el esquema cambia entre meses); rango invertido o sobre el tope es `ValidationException`.
- **Verificación:** `T(EstadisticaData)` con tablas mensuales sintéticas (rango de un mes, de varios, con un mes
  ausente, cancelación y tope).

### - [ ] E4: Criterios prefijados (depende de E1)
- **Objetivo:** guardar, cargar y eliminar criterios en `programacionesL` (`EGE`, `EGR`, `EE`, `EEG`, `ER`, `VD`) con
  su nombre y sus valores `item1..item22`, `item50`, y el control de permiso 65 (RE1).
- **Archivos:** `App/Services/CriterioPrefijadoService.cs`, `App/Dtos/CriterioPrefijadoDto.cs`,
  `Data/CriterioPrefijadoData.cs`.
- **Restricciones:** reemplazar es una transacción con bloqueo por código (hallazgo 4); validar el largo de los ítems
  (50 y 100) y del nombre; código de 5 caracteres como máximo; solo `Permission.EstadisticaCriterios`.
- **Verificación:** `T(CriterioPrefijado)` (guardar, reemplazar, eliminar, concurrencia, sin permiso).

### - [ ] E5: Formatos de columnas de estadística — datos y servicio
- **Objetivo:** listar, crear, modificar y eliminar formatos (`formatosL` con `tipo = 'estadisticas'`, `elementosestL`
  con columnas de texto `numero = 99`) con las columnas de `elementosdefL` (RE13).
- **Archivos:** `App/Services/FormatoEstadisticaService.cs`, `App/Dtos/FormatoEstadisticaDto.cs`,
  `Data/FormatoEstadisticaData.cs`.
- **Restricciones:** una transacción por operación; número de conjunto con `UPDLOCK, HOLDLOCK`; máximo 25 columnas;
  alta sin elementos con `columna > 0` es un error de validación y no un fallo de índice; no eliminar un formato en
  uso por un criterio prefijado sin avisar.
- **Verificación:** `T(FormatoEstadistica)`.

### - [ ] E6: Formatos de columnas — UI y botones "Configurar" (depende de E5)
- **Objetivo:** reemplazar `Ventana_FormatoEG2` (reordenar columnas con arrastrar y soltar, ancho, texto, hora y
  visibilidad) y conectar los botones "Configurar" de los tres formularios.
- **Archivos:** `UI/FormatoEstadisticaDialog.cs`.
- **Restricciones:** `DialogBase`; devuelve el formato elegido sin estado global; un formato de columnas ordenables
  puede ser una lista con subir y bajar, mientras se conserve el orden persistido.
- **Verificación:** compilación + prueba manual (crear, mover, ocultar, eliminar).

### - [ ] E7: Relaciones REM — datos y servicio
- **Objetivo:** listar y reemplazar `relacionesestL` (código REM y hasta 25 pares examen y cantidad) y resolver la
  fórmula de un código (`FormulaDe`).
- **Archivos:** `App/Services/RelacionEstadisticaService.cs`, `Data/RelacionEstadisticaData.cs`.
- **Restricciones:** reemplazo atómico en una transacción, sin la marca `habilitado` (hallazgo 5); código y examen
  existentes; cantidad numérica; sin duplicar códigos.
- **Verificación:** `T(RelacionEstadistica)` incluyendo el rollback.

### - [ ] E8: Relaciones REM — UI (depende de E7)
- **Objetivo:** reemplazar `Ventana_RelacionesEst`: grilla de códigos REM y de pares examen y cantidad, con búsqueda de
  examen.
- **Archivos:** `UI/RelacionEstadisticaDialog.cs`.
- **Restricciones:** `DialogBase`; aceptar graba todo o nada; abrir desde Menu41 y Menu42 como el legacy.
- **Verificación:** compilación + prueba manual.

### - [ ] E9: Exportación a Excel de estadísticas (depende de E3)
- **Objetivo:** escribir un resumen o detalle en `.xlsx` con título, rango, encabezados y totales, en una carpeta
  elegida por el usuario, y abrirlo con el visor del sistema.
- **Archivos:** `Application/Common/Interfaces/ISpreadsheetService.cs` (ampliar con título y cuerpo en bloques),
  `Infrastructure/Documents/Spreadsheets/ClosedXmlSpreadsheetService.cs`, `App/Services/EstadisticaExportService.cs`.
- **Restricciones:** sin Interop ni `c:\neolab2.0\informes`; texto siempre como texto (ceros a la izquierda de
  códigos); escritura por bloques; nombre de archivo propuesto con la fecha y editable.
- **Verificación:** `T(EstadisticaExport)` y `T(ClosedXml)` con más de 65.536 filas.

## Fase B — Estadística General (Menu41)

### - [ ] E10: Catálogos del formulario general (depende de DE1)
- **Objetivo:** elementos disponibles (1, 2, 3, 5 a 10, 16 y los que lee `LeerElementos`), contenido por elemento
  (`CBEElementos_SelectedValueChanged`), subconjuntos (`examenesgruL`), categorías, secciones, desglosables y la
  lista global de exámenes (`LeerExamenesGlobal`, por Fonasa, sección o nombre).
- **Archivos:** `App/Services/EstadisticaCatalogService.cs`, `Data/EstadisticaCatalogData.cs`.
- **Restricciones:** reutilizar `ILookupService` e `IDefinicionesData`; nada de `labcliente` (DE1); lectura con caché de
  corta vida por formulario.
- **Verificación:** `T(EstadisticaCatalog)`.

### - [ ] E11: Resumen de exámenes — preparar (depende de E2, E3, E10)
- **Objetivo:** vista previa de "Resumen", "Totales" e "Insumos": cantidades por examen (y por hasta 2 elementos de
  "agrupado por") en el rango con los criterios (`PrepararRnE`, `PrepararRnI`; RE4).
- **Archivos:** `App/Services/ResumenExamenesService.Preparar.cs`, `App/Dtos/ResumenExamenesDto.cs`.
- **Restricciones:** el mismo cálculo alimenta E12; normalización de "agrupado por" como en RE4; un solo mes del rango por
  consulta.
- **Verificación:** `T(ResumenExamenes)` (un mes, varios, con criterios, con agrupación).

### - [ ] E12: Resumen de exámenes — generar (depende de E9, E11, DE6)
- **Objetivo:** salida de las modalidades consolidados, desglosados, inclusivos, integrados y multiplicados y del
  alcance "Totales" (`GenerarRnE`), con orden (RE5), vertical u horizontal y "sólo con cantidades".
- **Archivos:** `App/Services/ResumenExamenesService.Generar.cs`.
- **Restricciones:** una sola fuente de datos con E11; sin consultas por examen dentro de ciclos; semántica validada
  con el usuario (DE6).
- **Verificación:** `T(ResumenExamenesGenerar)` con estudios sintéticos conocidos.

### - [ ] E13: Resumen de exámenes — calculados e insumos (depende de E12, DE6)
- **Objetivo:** `GenerarRnEC` (calculados) y `GenerarRnI` (insumos).
- **Archivos:** `App/Services/ResumenExamenesService.Calculados.cs`, `App/Services/ResumenInsumosService.cs`.
- **Restricciones:** la matriz `cuadrado` del legacy se reemplaza por una estructura dispersa; el resultado es
  idempotente para el mismo rango.
- **Verificación:** `T(ResumenCalculados)` y `T(ResumenInsumos)`.

### - [ ] E14: Resumen de pacientes — preparar (depende de E2, E3, E10, DE6)
- **Objetivo:** vista previa de pacientes y exámenes por los 13 modos de detalle (`PrepararRsE`, `PrepararRsEAA`) con
  los criterios, cédula y solo urgentes (RE6, RE8).
- **Archivos:** `App/Services/ResumenPacientesService.Preparar.cs`, `App/Dtos/ResumenPacientesDto.cs`.
- **Restricciones:** unificar las preparaciones normal y "AA" detrás de una sola consulta paginada; los modos con
  respuesta de ingreso, validación o impresión leen `logsLAAAAMM` solo para las órdenes del rango (sin recorrer el mes).
- **Verificación:** `T(ResumenPacientes)`.

### - [ ] E15: Resumen de pacientes — generar (depende de E9, E14)
- **Objetivo:** `GenerarRsE`: distribución vertical u horizontal, enmarcar pacientes, "Marcar sobre (hh:mm)" y
  compatibilidad con tablas dinámicas.
- **Archivos:** `App/Services/ResumenPacientesService.Generar.cs`.
- **Restricciones:** escritura por bloques; las hojas compatibles con tablas dinámicas llevan una fila de encabezado
  y valores sin celdas combinadas.
- **Verificación:** `T(ResumenPacientesGenerar)` y revisión del `.xlsx`.

### - [ ] E16: Estadística General — pantalla
- **Objetivo:** `EstadisticaGeneralForm` con los dos paneles, criterios prefijados (E4), formatos (E6), exportación y
  habilitar el módulo en el menú; reglas de visibilidad de los combos (`CBEAlcance`, `CBEEfectuados`,
  `CBREfectuados`, `CBRResultados`, `CHFonasa`, `CHSeccion`).
- **Archivos:** `UI/EstadisticaGeneralForm.cs`, `Presentation/Shell/ShellForm.cs`.
- **Restricciones:** `FormBase`; los botones llaman a los servicios con progreso y cancelación sin bloquear la
  interfaz; solo con `Permission.EstadisticaGeneral`; sin "totalizado por" inalcanzable.
- **Verificación:** compilación + prueba manual de los dos paneles.

## Fase C — Estadística Específica (Menu42)

### - [ ] E17: Plantillas REM en Excel (depende de E1, E7, DE2, DE3)
- **Objetivo:** abrir una plantilla `.xlsx` existente, ubicar las filas por código en una columna, escribir cantidades
  en otra, opcionalmente actualizar la fecha, y guardar en el mismo archivo o como copia.
- **Archivos:** `Application/Common/Interfaces/ISpreadsheetTemplateEditor.cs`,
  `Infrastructure/Documents/Spreadsheets/ClosedXmlTemplateEditor.cs`, `App/Services/PlantillaRemService.cs`.
- **Restricciones:** sin recorrido fijo hasta la fila 383 ni `.xls`; reconocer el código por los dos primeros
  caracteres "03" como regla configurable; no perder formato, fórmulas ni otras hojas de la plantilla; hoja y
  ubicación validadas; archivo bloqueado es `ConflictException`.
- **Verificación:** `T(PlantillaRem)` con plantilla sintética.

### - [ ] E18: REM 18A y 17A (depende de E2, E3, E17)
- **Objetivo:** preparar y llenar las planillas REM 18A (formatos 1 a 3) y 17A (incluida la compuesta):
  `PrepararRnE`, `PrepararRnEDetallada`, `PrepararRnE17`, `PrepararRnE17Compuesta`, `ModificarPlanilla`,
  `ModificarPlanillaDetallada`, `ModificarPlanilla17`, `ModificarPlanilla17Compuesta`.
- **Archivos:** `App/Services/RemService.18A17A.cs`.
- **Restricciones:** cobertura todos o validados (RE10); la opción "actualizar Fecha" se confirma en E17; cantidades por la relación de E7 (RE9); calcular una vez y
  escribir la plantilla; informar códigos sin relación.
- **Verificación:** `T(Rem18A17A)`.

### - [ ] E19: REM 11A y 11G (depende de E18)
- **Objetivo:** `Preparar2` y `Preparar2G` (elementos 8 y 9), `Preparar2Compuesta`, `Modificar2`, `Modificar2N`,
  `Modificar2G`, `Modificar2NG` y `Generar2Compuesta`.
- **Archivos:** `App/Services/RemService.11A11G.cs`.
- **Restricciones:** igual que E18; el número de elemento (8 o 9) es un parámetro, no un método por copia.
- **Verificación:** `T(Rem11A11G)`.

### - [ ] E20: Planilla propia y específica (depende de E17)
- **Objetivo:** `PrepararPlanillaPropia`, `PrepararPlanillaEspecifica`, `ModificarPlanillaPropia` y
  `ModificarPlanillaEspecifica`: llenar una planilla del laboratorio con columnas de código y destino elegidas.
- **Archivos:** `App/Services/RemService.Propia.cs`.
- **Restricciones:** columnas obligatorias validadas (el legacy solo avisa); misma fórmula de E7; sin escribir fuera de
  las filas con código.
- **Verificación:** `T(RemPropia)`.

### - [ ] E21: Listados de pacientes con un examen (RPR, TBC, Diálisis, Derivados) (depende de E3, E17, DE2)
- **Objetivo:** `PrepararRPR`, `GenerarRPR`, `PrepararTodoDialisis`, `PrepararDerivados`, `ModificarPlanillaListado`,
  `ModificarPlanillaListado0`, `ModificarPlanillaPerfil`, `ModificarPlanillaDerivados`,
  `BorrarPlanillaListadoDialisis`, `BorrarPlanillaListadoDerivados` y `NumerodeLineas`.
- **Archivos:** `App/Services/ListadoExamenService.cs`.
- **Restricciones:** agregar filas a un `.xlsx` de listado sin duplicar las ya escritas; "Borrar" pide confirmación y
  solo limpia el rango de datos; el elemento 8 a 11 o el examen salen del criterio, no de una combinación fija.
- **Verificación:** `T(ListadoExamen)`.

### - [ ] E22: Estadística Específica — pantalla
- **Objetivo:** `EstadisticaEspecificaForm` con los paneles REM y listados, criterios prefijados (E4), formatos y
  relaciones (E6, E8), selección de archivo (`IFileDialogService`) y habilitar el módulo en el menú.
- **Archivos:** `UI/EstadisticaEspecificaForm.cs`, `Presentation/Shell/ShellForm.cs`.
- **Restricciones:** `FormBase`; sin "Rem 10" (DE4) ni el panel de sensibilidad ni "Ejecutar"; solo con
  `Permission.EstadisticaEspecifica`.
- **Verificación:** compilación + prueba manual de cada planilla.

## Fase D — Estadística Valorizada (Menu43)

### - [ ] E23: Base de valorización estadística (depende de E3)
- **Objetivo:** valorizar líneas de petición por costo, pago, lista, costo y pago, lista y pago o lista de previsión
  (RE11) reutilizando `IValorizacionService` y `IPrestacionData`.
- **Archivos:** `App/Services/ValorizacionEstadisticaService.cs`.
- **Restricciones:** cargar costos y relaciones una vez por consulta (el legacy consulta `examenescosL` por fila);
  lista inexistente es un error de validación.
- **Verificación:** `T(ValorizacionEstadistica)` con las siete modalidades.

### - [ ] E24: Pacientes atendidos (depende de E9, E23)
- **Objetivo:** `PrepararPacientesAtendidos` y `GenerarPacientesAtendidos`: detalle de órdenes con su valorización, por
  fecha de atención o de pago, con criterios y formato de columnas (E5).
- **Archivos:** `App/Services/PacientesAtendidosService.cs`, `App/Dtos/PacienteAtendidoDto.cs`.
- **Restricciones:** paginado; el mismo modelo sirve la grilla editable de E27; solo órdenes no eliminadas.
- **Verificación:** `T(PacientesAtendidos)`.

### - [ ] E25: Exámenes efectuados (depende de E9, E23)
- **Objetivo:** `PrepararExamenesEfectuados` y `GenerarExamenesEfectuados`.
- **Archivos:** `App/Services/ExamenesEfectuadosService.cs`.
- **Restricciones:** igual que E24; agrupado por los elementos `CBEElemento1` a `CBEElemento5`.
- **Verificación:** `T(ExamenesEfectuados)`.

### - [ ] E26: Pagos recibidos (depende de E9, E23, DE2)
- **Objetivo:** `PrepararPagosRecibidos` y `GenerarPagosRecibidos`: órdenes con estado de pago actual, con saldo
  pendiente, con pago recibido, con garantía o con garantía y devolución, por fecha de pago.
- **Archivos:** `App/Services/PagosRecibidosService.cs`.
- **Restricciones:** agrupado por hasta 3 elementos (`CBPElemento*`); montos con `decimal`; el filtro por tipo de
  documento (bonos, boletas, garantías) pertenece al panel de formas de pago, que no está implementado (DE4).
- **Verificación:** `T(PagosRecibidos)`.

### - [ ] E27: Modificar pagos (depende de E24, DE5)
- **Objetivo:** editar `costo`, `pago`, `forma`, `prestador`, `documento` y fecha de pago de las líneas de la grilla de
  pacientes atendidos y grabar (`BModificarDPA`, `BAceptarDPA`, `BCancelarDPA`; RE12).
- **Archivos:** `App/Services/PagoPeticionService.cs`, `Data/PagoPeticionData.cs`, `UI/PacientesAtendidosPanel.cs`.
- **Restricciones:** una transacción por lote y solo las filas cambiadas, releyendo el valor original (conflicto si
  otro usuario lo cambió); parámetros SQL; permiso y traza según DE5; solo en el modo "Pacientes atendidos".
- **Verificación:** `T(PagoPeticion)` (éxito, fila cambiada por otro, rollback, sin permiso).

### - [ ] E28: Estadística Valorizada — pantalla
- **Objetivo:** `EstadisticaValorizadaForm` con "Detalle de" y "Estado de pago de órdenes", criterios prefijados
  (`VD`, E4), formatos (E6), `CBValoriz`, `CBAtendidos` y habilitar el módulo en el menú.
- **Archivos:** `UI/EstadisticaValorizadaForm.cs`, `Presentation/Shell/ShellForm.cs`.
- **Restricciones:** `FormBase`; sin el panel de formas de pago (DE4); solo con `Permission.EstadisticaValorizada`.
- **Verificación:** compilación + prueba manual.

## Cierre

### - [ ] E29: Rendimiento y funciones no implementadas
- **Objetivo:** medir E3, E12, E15 y E24 con tablas mensuales sintéticas de volumen realista (rango de 1, 12 y 36
  meses), ajustar tope, timeout y consultas, y marcar como `descartado (no implementado en el legacy)` lo de DE4.
- **Archivos:** `Tests/EstadisticaRendimientoTests.cs`, `docs/aliqualab/MatrizParidad.md`.
- **Restricciones:** sin datos reales; los tiempos se registran en la bitácora; cualquier índice nuevo es un cambio
  de esquema aparte (no se hace aquí).
- **Verificación:** `T(EstadisticaRendimiento)`.

### - [ ] E30: Paridad y cierre
- **Objetivo:** matriz sin filas `pendiente` de los archivos de este plan y plan movido a `docs/planes/historico/`.
- **Archivos:** `docs/aliqualab/MatrizParidad.md`, este plan, bitácora.
- **Restricciones:** cada función descartada lleva su motivo.
- **Verificación:** `dotnet build zentri-rad.slnx` y `T(Estadistica)` en verde.

## Orden sugerido

DE2, DE1 y DE3; E1 a E4; E9; E10, E11, E12, E13, E14, E15, E16 (general); E5 a E8; E17, E18, E19, E20, E21, E22
(específica, según DE2); E23, E24, E25, E26, E27, E28 (valorizada); E29; E30. Las pantallas (E16, E22, E28) esperan a
E6 y E8 para los diálogos de formato y de relaciones.

## Riesgos y limitaciones

- Inventario estático por script; no se ejecutó el legacy. Un manejador puede tener ramas de otra subtarea
  (los despachadores `BPrepararRnE_Click` y `BGenerarRnE_Click` de Menu42 y los de Menu43 llaman a varias).
- La semántica de las modalidades de resumen no está documentada: sin validación con usuarios y estudios sintéticos
  conocidos, la paridad exacta de los conteos no se puede afirmar (DE6).
- El contenedor `sqlserver` estaba detenido: no se consultaron metadatos reales, solo el DDL de referencia. Sin datos no
  hay referencia de uso de las modalidades ni de los criterios prefijados (DE2).
- Los tiempos reales de las consultas sobre tablas mensuales sin índices dependen del volumen de producción; E29
  reduce el riesgo pero no lo elimina.
- Las plantillas REM del laboratorio pueden traer macros o formatos que ClosedXML no conserva (DE3).

## Anexo: manejador → subtarea

Generado por script sobre los métodos con firma `(object, *EventArgs)` de los 6 archivos. Cada manejador aparece una
sola vez. `Shell` = navegación, reloj, volver al menú principal y cierre ya cubiertos (subtarea 11).
`Descartado` = ocultos o sin uso (ver Hallazgos y DE4). E2, E3, E5, E7, E9, E11 a E15, E17 a E20, E23 a E26 y E29 a E30
no tienen manejadores propios: son servicios invocados desde otros.

**Shell** (108)
- Menu41: `Me_FormClosing`, `Timer_Tick`, `BMenuP_Click` y 33 `TSMI*_Click`
- Menu42: `Me_FormClosing`, `Timer_Tick`, `BMenuP_Click` y 33 `TSMI*_Click`
- Menu43: `Me_FormClosing`, `Timer_Tick`, `BMenuP_Click` y 33 `TSMI*_Click`

**E1** (24)
- Menu41: `EstadisticaGen_Load`, `EstadisticasGen_Activated`, `BMesE_Click`, `BMesAE_Click`, `BMesSE_Click`, `BMesR_Click`, `BMesAR_Click`, `BMesSR_Click`
- Menu42: `EstadisticaEsp_Load`, `EstadisticasEsp_Activated`, `BMes_Click`, `BMesA_Click`, `BMesS_Click`, `BMesV_Click`, `BMesVA_Click`, `BMesVS_Click`
- Menu43: `EstadisticaVal_Load`, `EstadisticaVal_Activated`, `BMesE_Click`, `BMesP_Click`, `BMesAE_Click`, `BMesAP_Click`, `BMesSE_Click`, `BMesSP_Click`

**E4** (6)
- Menu41: `DGVPrefijados1_CellContentClick`, `DGVPrefijados2_CellContentClick`
- Menu42: `DGVPrefijados1_CellContentClick`, `DGVPrefijados0_CellContentClick`, `DGVPrefijados2_CellContentClick`
- Menu43: `DGVPrefijados1_CellContentClick`

**E6** (24)
- Menu41: `BConfigurarRnE_Click`, `BConfigurarRsE_Click`
- Menu42: `BConfigurar_Click`
- Menu43: `BConfigurar_Click`
- FormatoEG2: `FormatoEG2_Load`, `Ventana_FormatoEG2_Activated`, `FormatoEG2_FormClosed`, `FormatoEG2_KeyUp`, `Panel1_DragEnter`, `Panel1_DragOver`, `Buttons_MouseDown`, `BCancelar_Click`, `BAceptar_Click`, `CHVisible_CheckedChanged`, `CHDV_CheckedChanged`, `CHHora_CheckedChanged`, `CHSolo_CheckedChanged`, `TBAncho_TextChanged`, `TBTexto_TextChanged`, `CHNoVisibles_CheckedChanged`, `BCrear_Click`, `BSelec_Click`, `BEliminar_Click`, `BModificar_Click`

**E8** (10)
- RelacionesEst: `Operacion_Load`, `Operacion_KeyUp`, `BModificar_Click`, `BAceptar_Click`, `BCancelar_Click`, `DGVRegistros_CellBeginEdit`, `DGVRegistros_CellContentClick`, `LBExamenes1_Click`, `LBExamenes1_KeyPress`, `LBExamenes1_LostFocus`

**E10** (1)
- Menu41: `CBEElementos_SelectedValueChanged`

**E16** (10)
- Menu41: `BPrepararRnE_Click`, `BPrepararRsE_Click`, `BGenerarRnE_Click`, `BGenerarRsE_Click`, `CBEAlcance_SelectedValueChanged`, `CBEEfectuados_SelectedValueChanged`, `CBREfectuados_SelectedValueChanged`, `CBRResultados_SelectedValueChanged`, `CHFonasa_CheckedChanged`, `CHSeccion_CheckedChanged`

**E21** (3)
- Menu42: `BPrepararV_Click`, `BGenerarV_Click`, `BBorrarV_Click`

**E22** (7)
- Menu42: `BPrepararRnE_Click`, `BGenerarRnE_Click`, `BRuta_Click`, `BRuta2_Click`, `CBEElementos_SelectedValueChanged`, `CBVElementos_SelectedValueChanged`, `CBExamen_SelectedValueChanged`

**E27** (5)
- Menu43: `BModificarDPA_Click`, `BAceptarDPA_Click`, `BCancelarDPA_Click`, `CBAlcance_SelectedIndexChanged`, `DGVSeleccionDPA_CellBeginEdit`

**E28** (8)
- Menu43: `BPrepararDPA_Click`, `BGenerarDPA_Click`, `BPrepararEPO_Click`, `BGenerarEPO_Click`, `CBEElemento1_SelectedValueChanged`, `CBAtendidos_SelectedValueChanged`, `CBAlcanceEPO_SelectedValueChanged`, `CBValoriz_SelectedValueChanged`

**Descartado** (6)
- Menu41: `Button1_Click`, `Button2_Click`
- Menu42: `BEjecutar_Click`
- Menu43: `BPrepararD_Click`
- EstadisticaSel: `VentanaEstadisticaSel_Load`, `DGVSeleccion_CellContentClick`

**Total: 212 de 212 manejadores (Menu41 61, Menu42 59, Menu43 60, FormatoEG2 20, RelacionesEst 10, EstadisticaSel 2). Sin asignar: 0.**
