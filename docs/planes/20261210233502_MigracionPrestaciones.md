# Plan: Migración de Prestaciones (Menu71 y sus ventanas) a AliquaLab

- **Plan padre:** `docs/planes/20261210154406_MigracionNeolabAliquaLab.md` (subtarea 27).
- **Origen:** `legacy/Neolab2.0_src/Nobel/Menu71_PrestacionesDefinicion.cs` y las ventanas Estructuras, EstructurasPre,
  FormatoInformeCE, FormatoInformeSE, FormatoIngreso, FormatoPlanilla, Grupos, SubGrupos, Similes y OrdenImpresion
  (más `Ventana_Rutas`, que abren las dos de formato de informe).
- **Estado:** propuesta. Nada implementado.

## Objetivo

Completar la definición de prestaciones y de sus formatos (ingreso, planilla, informe) sobre el esquema actual de
`labocenter`, sin cambiarlo.

## Alcance

**Incluye:** escritura de la definición de examen, mantenciones asociadas (grupos, símiles, prioridades), componentes
y formatos.

**No incluye:** entidad `Examen`, puertos `IPrestacionService` / `IPrestacionData` y **lectura** de la definición: son
de la **subtarea 28 del plan padre**, requisito de todas las subtareas de este plan (aquí solo se amplían). Tampoco la
valorización (`Menu72`, subtarea 29; `examenescosL` solo se toca al eliminar o cambiar un código) ni los formatos
globales `Menu54`/`Menu55` (subtareas 34 y 35).

## Hallazgos

- 431 manejadores de eventos en los 12 archivos. En el código descompilado son todos `private`, así que la cobertura
  del anexo considera **todos** los manejadores `(object sender, ...EventArgs e)`, no solo los públicos.
- Tablas: `examenesdefL` (87 columnas, ficha), `examenesdetL` (177, componentes y formatos "sin estructura"),
  `examenestmpL` (177, portapapeles de bloque y residuo de grabación), `examenesestL` y `examenesdupL` (172, formato
  "con estructura" y su portapapeles), `elementosinfL` (estructuras, `seccion = 'X'`), `examenesgruL` (107 columnas,
  grupos y subgrupos), `examenescosL`, `parametrosgloL` (`colinf`, `encabezados`).
- Filas en la base de desarrollo (solo metadatos `sys.partitions`): `examenesdefL` 1.625, `examenesdetL` 19.442,
  `examenesgruL` 4, **`examenesestL` 0**, `examenesdupL` 0. El modo "con Estructura" no se usa en esta instalación.
- `Ventana_FormatoInformeCE.BCopiar_Click` borra la tabla `examenestmpC`, que no existe: copiar bloque falla en el
  legacy. Su `BRecodificar_Click` está vacío.
- `tuboslab` y `exameneslab` (Símiles) no están en `labocenter`: viven en la base web externa (`servidorweb0`). El
  botón solo aparece si esa conexión está configurada, y en ese caso reemplaza al de Estructuras.
- Cambiar el código de un examen (`BAceptar`) o de un parámetro (`BRecodificar`) **reescribe `peticionesL*` de todos
  los períodos históricos**, sin transacción.
- Los formatos se graban moviendo las filas a `codigo = '0000000'`, insertando y borrando, sin transacción: dos
  usuarios grabando a la vez se mezclan y una falla deja el examen sin formato.
- El portapapeles de bloque es una tabla compartida (`examenestmpL`) entre todas las estaciones.
- Clic derecho en "Eliminar" borra **todas** las prestaciones, formatos, costos y grupos.
- Todo el SQL es concatenado. Import/export usa `examenes.txt` en carpeta fija, registros separados por `\` y campos
  por `|`; el envío externo repite proxies SOAP por cliente, FTP e inserción directa en la base web.
- Las pantallas de formato son lienzos con cientos de botones fijos y arrastrar y soltar (`FormatoInformeSE`: 36.208
  líneas). Se reemplazan por un control de lienzo único alimentado por una colección de componentes.

## Decisiones pendientes (requieren al usuario)

| Id | Decisión | Recomendación | Bloquea |
|---|---|---|---|
| DP1 | ¿Se migra el modo "con Estructura" (`Ventana_Estructuras`, `FormatoInformeCE`)? Sin datos en desarrollo. | No migrar, salvo que otra instalación lo use; confirmar revisando `examenesestL` en producción. | P22, P23, P24 |
| DP2 | Cambio de código con reescritura del histórico: ¿se mantiene? | Mantener solo para administradores, en transacción y con recuento previo de filas afectadas. | P5 |
| DP3 | Borrado masivo de prestaciones (clic derecho). | Descartar, igual que en las definiciones ya migradas. | P1 |
| DP4 | Envío externo de definiciones (SOAP, FTP, base web): ¿qué canales siguen vigentes? | Confirmar; portar solo los usados, reutilizando los clientes de las subtareas 16 y 18. | P7 |
| DP5 | Símiles (base web externa): ¿sigue en uso? | Descartar si ningún cliente usa el sistema externo; si no, pedir el esquema de `tuboslab`/`exameneslab`. | P8 |
| DP6 | ¿Importar/exportar debe ser compatible con `examenes.txt` del legacy? | Sí, eligiendo el archivo con diálogo, sin carpeta fija. | P6 |
| DP7 | Portapapeles de bloque: ¿tabla compartida o en memoria? | En memoria de la sesión; no escribir `examenestmpL`. | P21 |

## Diseño

Sigue "Diseño" y "Patrones" del plan padre: `Application/Features/Prestaciones/{Services,Dtos,Validation,Models}`,
datos en `Infrastructure/Data/Features/Prestaciones/PrestacionData*.cs` (clases parciales), UI en
`Presentation/Features/Prestaciones`. SQL parametrizado, escrituras compuestas en transacción con bloqueo por código
de examen, tablas mensuales solo vía `MonthlyTableResolver`. Las posiciones y columnas numeradas (`predef1..`,
`codigo1..`, `referencia1..`) se mapean a colecciones.

Rutas abreviadas en las subtareas: `App/` = `src/Frontend/AliquaLab/Application/Features/Prestaciones/`, `Data/` =
`src/Frontend/AliquaLab/Infrastructure/Data/Features/Prestaciones/`, `UI/` =
`src/Frontend/AliquaLab/Presentation/Features/Prestaciones/`, `Tests/` =
`tests/Frontend/AliquaLab.Tests/Features/Prestaciones/`. Cada subtarea registra sus servicios y formularios en DI,
actualiza la matriz y deja bitácora. `T(x)` = `dotnet test tests/Frontend/AliquaLab.Tests --filter "FullyQualifiedName~x"`.

## Fase A — Definición de examen

### - [ ] P1: Alta, modificación y eliminación de examen (datos y servicio)
- **Objetivo:** grabar las 87 columnas de `examenesdefL` con sus validaciones (código y nombre obligatorios y únicos),
  componentes iniciales en `examenesdetL`, actualización de `instanciasdetL.categoria`, y eliminación en
  `examenesdefL`, `examenesdetL`, `examenestmpL` y `examenescosL`.
- **Archivos:** `App/Services/PrestacionService.Write.cs`, `App/Validation/ExamenValidator.cs`,
  `Data/PrestacionData.Write.cs`, `Tests/PrestacionWriteTests.cs`.
- **Restricciones:** transacción única; solo administradores; sin borrado masivo (DP3); invalidar `ILookupService`.
  El cambio de código es de P5.
- **Verificación:** `T(PrestacionWrite)`: alta, duplicado, modificación, eliminación completa.

### - [ ] P2: Lista y búsqueda de prestaciones (UI)
- **Objetivo:** grilla con filtros por tipo, sección, categoría, código, nombre y letra inicial; ficha en solo lectura;
  "Recopilar" (formatos que incluyen el código).
- **Archivos:** `UI/PrestacionesForm.cs` (+ diseñador), `App/Services/PrestacionService.Search.cs`,
  `Data/PrestacionData.Search.cs`, `Tests/PrestacionSearchTests.cs`, registro en el Shell.
- **Restricciones:** los 28 botones de letra son un solo control; los menús `TSMI*`, reloj y "Menú principal" ya los
  cubre el Shell (se descartan).
- **Verificación:** `T(PrestacionSearch)` + prueba manual.

### - [ ] P3: Ficha de edición de examen (UI)
- **Objetivo:** crear, modificar, aceptar, cancelar, copiar y pegar definición, y la lista de prestaciones asociadas a
  estadística.
- **Archivos:** `UI/ExamenEditControl.cs` (+ diseñador), `UI/PrestacionesForm.cs`, `App/Dtos/ExamenEditDto.cs`.
- **Restricciones:** campos y habilitación según tipo y perfil como en el legacy; copiar/pegar en memoria.
- **Verificación:** prueba manual: crear, copiar a un examen nuevo, grabar y releer.

### - [ ] P4: Asignación masiva de atributos
- **Objetivo:** "PreAsignar" / "Asignar": aplicar solo los atributos marcados a los exámenes filtrados.
- **Archivos:** `App/Services/PrestacionService.BulkAssign.cs`, `App/Dtos/AsignacionMasivaDto.cs`,
  `Data/PrestacionData.BulkAssign.cs`, `UI/AsignacionMasivaDialog.cs`, `Tests/AsignacionMasivaTests.cs`.
- **Restricciones:** una transacción; confirmar mostrando cuántos exámenes cambian; lista blanca de columnas.
- **Verificación:** `T(AsignacionMasiva)`: no cambia atributos sin marcar ni exámenes fuera del filtro.

### - [ ] P5: Cambio de código de examen y de parámetro (depende de DP2)
- **Objetivo:** renombrar un examen (`examenesdefL`, `examenesdetL.codigo`/`texto1`, `examenescosL`, `peticionesL*`) y
  recodificar un parámetro dentro de un formato (`BRecodificar`).
- **Archivos:** `App/Services/RecodificacionService.cs`, `Data/PrestacionData.Recodificar.cs`,
  `UI/CambiarCodigoExamenDialog.cs`, `Tests/RecodificacionTests.cs`.
- **Restricciones:** todos los períodos vía `MonthlyTableResolver`; tolerar columnas distintas por período;
  transacción única con `CommandTimeout` amplio; solo administradores.
- **Verificación:** `T(Recodificacion)` con dos períodos de esquema distinto y fallo intermedio que revierte todo.

### - [ ] P6: Listado Excel, exportación e importación de definiciones (depende de DP6)
- **Objetivo:** `BListar` (planilla con parámetros), `BExportar` y `BImportar`.
- **Archivos:** `App/Services/PrestacionTransferService.cs`, `App/Models/ExamenesFileFormat.cs`,
  `UI/PrestacionesForm.cs`, `Tests/PrestacionTransferTests.cs`.
- **Restricciones:** `ISpreadsheetService`, sin Interop; la importación valida todo el archivo antes de escribir y usa
  una transacción.
- **Verificación:** `T(PrestacionTransfer)`: ida y vuelta de un examen sintético; archivo mal formado no escribe.

### - [ ] P7: Envío externo de definiciones (depende de DP4)
- **Objetivo:** `BEnviar` por los canales que sigan vigentes.
- **Archivos:** `App/Services/PrestacionPublishService.cs`, `UI/PrestacionesForm.cs`, `Tests/PrestacionPublishTests.cs`.
- **Restricciones:** reutilizar `IntercambiosLocales` y FTP existentes; credenciales del almacén protegido.
- **Verificación:** `T(PrestacionPublish)` con clientes falsos.

### - [ ] P8: Símiles para sistema externo (depende de DP5)
- **Objetivo:** mantención de códigos de tubo y de examen del sistema externo (cargar, editar, borrar).
- **Archivos:** `App/Services/SimilesService.cs`, `Data/SimilesData.cs`, `UI/SimilesDialog.cs`, `Tests/SimilesTests.cs`.
- **Restricciones:** conexión externa configurada y protegida; el botón solo aparece si existe.
- **Verificación:** `T(Similes)` contra tablas sintéticas.

### - [ ] P9: Grupos y subgrupos de exámenes
- **Objetivo:** mantención de `examenesgruL` (grupos; subgrupos por sección), con código y nombre únicos.
- **Archivos:** `App/Services/GrupoExamenService.cs`, `Data/GrupoExamenData.cs`, `UI/GruposExamenDialog.cs`
  (un diálogo para ambos), `Tests/GrupoExamenTests.cs`.
- **Restricciones:** distinguir grupo y subgrupo por `tipo`; respetar el máximo de columnas `codigoN`.
- **Verificación:** `T(GrupoExamen)` + prueba manual.

### - [ ] P10: Orden de impresión (prioridades)
- **Objetivo:** reordenar exámenes y grabar `examenesdefL.prioridad`, con opción "solo habilitados".
- **Archivos:** `App/Services/OrdenImpresionService.cs`, `Data/PrestacionData.Prioridad.cs`,
  `UI/OrdenImpresionDialog.cs`, `Tests/OrdenImpresionTests.cs`.
- **Restricciones:** lista reordenable en vez de botones fijos; una transacción.
- **Verificación:** `T(OrdenImpresion)` + prueba manual.

## Fase B — Componentes y formatos

### - [ ] P11: Modelo de componentes de examen (`examenesdetL`)
- **Objetivo:** dominio de componente (parámetro, característica, antibiótico, título, subtítulo, encabezado, texto,
  memo, pie) con sus datos de ingreso, planilla e informe; lectura y reemplazo atómico del formato de un examen.
- **Archivos:** `src/Frontend/AliquaLab/Domain/Entities/ComponenteExamen.cs`, `App/Services/ComponenteExamenService.cs`,
  `Data/ComponenteExamenData.cs`, `Tests/ComponenteExamenTests.cs`.
- **Restricciones:** documentar en el código el significado por tipo de `textoN`, `numeroN`, `txtN`, `numN`; no usar el
  código temporal `0000000`; lo que no se edite se conserva byte a byte.
- **Verificación:** `T(ComponenteExamen)`: leer y grabar sin cambios deja las filas idénticas.

### - [ ] P12: Lienzo de diseño reutilizable
- **Objetivo:** control WinForms con elementos arrastrables, selección simple y de bloque, rejilla y desplazamiento.
  Base de P13, P14, P17 y P23.
- **Archivos:** `UI/Design/DesignCanvas.cs`, `UI/Design/CanvasItem.cs`, `Tests/DesignCanvasTests.cs`.
- **Restricciones:** sin reglas de negocio; conversión de coordenadas idéntica a la del legacy.
- **Verificación:** `T(DesignCanvas)` (ajuste a rejilla y mover bloque).

### - [ ] P13: Formato de ingreso de resultados
- **Objetivo:** posición y visibilidad de cada componente en la pantalla de ingreso (`ingresoy`, `numero1`).
- **Archivos:** `App/Services/FormatoIngresoService.cs`, `UI/FormatoIngresoDialog.cs`, `Tests/FormatoIngresoTests.cs`.
- **Restricciones:** actualizar solo las columnas del formato de ingreso.
- **Verificación:** `T(FormatoIngreso)` + prueba manual comparando con el legacy.

### - [ ] P14: Formato de planilla de trabajo
- **Objetivo:** posición, fuente, tipo, tamaño, efecto, ancho, alto y visibilidad por componente; "Igualar y Aceptar" y
  "ReUbicar".
- **Archivos:** `App/Services/FormatoPlanillaExamenService.cs`, `App/Models/FormatoPlanillaLayout.cs` (codificación de
  `ingresox` y `numeroN`), `UI/FormatoPlanillaExamenDialog.cs`, `Tests/FormatoPlanillaExamenTests.cs`.
- **Restricciones:** nombre distinto de `FormatoPlanillaService` (subtarea 35 del padre).
- **Verificación:** `T(FormatoPlanillaExamen)`: codificar/decodificar e igualar.

### - [ ] P15: Columnas y encabezados del informe
- **Objetivo:** `Ventana_EstructurasPre`: `parametrosgloL.colinf` y `encabezados`, propagando el texto nuevo a
  `examenesdetL.texto2`.
- **Archivos:** `App/Services/EncabezadosInformeService.cs`, `Data/EncabezadosData.cs`, `UI/EncabezadosDialog.cs`,
  `Tests/EncabezadosInformeTests.cs`.
- **Restricciones:** ningún encabezado en blanco; una transacción; administrador o soporte.
- **Verificación:** `T(EncabezadosInforme)`.

### - [ ] P16: Formato de informe (sin estructura): reglas y grabación
- **Objetivo:** `BAceptar` de `FormatoInformeSE`: sin elementos repetidos, advertencia de parámetros deshabilitados,
  replicación en equivalentes, contadores `parametros`/`elementos`.
- **Archivos:** `App/Services/FormatoInformeExamenService.cs`, `App/Validation/FormatoInformeValidator.cs`,
  `Data/ComponenteExamenData.cs`, `Tests/FormatoInformeExamenTests.cs`.
- **Restricciones:** transacción con bloqueo por examen; depende de P11.
- **Verificación:** `T(FormatoInformeExamen)`: duplicado rechazado, réplica y contadores correctos.

### - [ ] P17: Editor de informe: lienzo y composición
- **Objetivo:** abrir el editor, agregar, quitar y mover parámetros, características, antibióticos, elementos y
  estructuras.
- **Archivos:** `UI/FormatoInformeDialog.cs` (+ diseñador), `UI/ComponentePickerDialog.cs`.
- **Restricciones:** usa P12; sin límite artificial de botones, pero respetando el máximo de elementos del legacy.
- **Verificación:** prueba manual: componer, grabar y reabrir; comparar en el legacy.

### - [ ] P18: Editor de informe: propiedades del resultado
- **Objetivo:** formato (numérico, texto, predefinido, fórmula, imagen, gráfico), decimales, validaciones, rangos y
  valores críticos, referencias por período y sexo, predefinidos, imagen.
- **Archivos:** `UI/Design/ResultadoPropertiesControl.cs`, `UI/Design/ReferenciasControl.cs`,
  `App/Validation/ComponenteResultadoValidator.cs`, `Tests/ComponenteResultadoTests.cs`.
- **Restricciones:** `Ventana_Rutas` se reemplaza por `OpenFileDialog`.
- **Verificación:** `T(ComponenteResultado)` + prueba manual.

### - [ ] P19: Editor de informe: fórmulas, condición y equivalencias
- **Objetivo:** pestañas Principal, Secundaria, Condición y Equivalencias (operandos y operadores).
- **Archivos:** `App/Models/FormulaExamen.cs`, `UI/Design/FormulaControl.cs`, `Tests/FormulaExamenTests.cs`.
- **Restricciones:** el texto grabado debe ser idéntico al legacy (lo interpreta Atención); documentar la sintaxis para
  el plan hijo de Atención.
- **Verificación:** `T(FormulaExamen)`: ida y vuelta de cada tipo de fórmula con casos sintéticos.

### - [ ] P20: Editor de informe: textos y apariencia
- **Objetivo:** propiedades de título, subtítulo, encabezado, texto, memo y pie; fuente, tamaño, efecto, centrado,
  líneas, saltos, unidad, antibiograma y pertenencias.
- **Archivos:** `UI/Design/TextoPropertiesControl.cs`, `UI/Design/EstiloControl.cs`, `UI/FormatoInformeDialog.cs`.
- **Restricciones:** el control de estilo se reutiliza en P22.
- **Verificación:** prueba manual y comparación de filas grabadas con las del legacy.

### - [ ] P21: Editor de informe: copiar y pegar bloques (depende de DP7)
- **Objetivo:** marcar, desmarcar, copiar y pegar bloques entre exámenes.
- **Archivos:** `App/Services/BloqueClipboard.cs`, `UI/FormatoInformeDialog.cs`, `Tests/BloqueClipboardTests.cs`.
- **Restricciones:** posiciones relativas al origen del bloque.
- **Verificación:** `T(BloqueClipboard)`.

## Fase C — Modo "con Estructura" (solo si DP1 = migrar)

Si DP1 = no migrar, P22 a P24 se marcan `descartado` en la matriz con ese motivo.

### - [ ] P22: Catálogo de estructuras
- **Objetivo:** `Ventana_Estructuras`: crear, modificar, eliminar, copiar, pegar y "Recopilar" estructuras de
  `elementosinfL` (`seccion = 'X'`).
- **Archivos:** `App/Services/EstructuraService.cs`, `Data/EstructuraData.cs`, `UI/EstructurasDialog.cs`,
  `Tests/EstructuraTests.cs`.
- **Restricciones:** no eliminar estructuras usadas en `examenesestL`.
- **Verificación:** `T(Estructura)`.

### - [ ] P23: Formato de informe con estructura: grabación y lienzo
- **Objetivo:** composición sobre `examenesestL` (agregar, quitar, arrastrar, copiar, pegar, grabar).
- **Archivos:** `App/Services/FormatoEstructuraService.cs`, `Data/FormatoEstructuraData.cs`,
  `UI/FormatoEstructuraDialog.cs`, `Tests/FormatoEstructuraTests.cs`.
- **Restricciones:** no replicar el fallo de `examenestmpC`; transacción; usa P12.
- **Verificación:** `T(FormatoEstructura)`.

### - [ ] P24: Formato de informe con estructura: propiedades
- **Objetivo:** propiedades de elemento (resultado, referencias, predefinidos, fórmulas, textos, apariencia).
- **Archivos:** `UI/FormatoEstructuraDialog.cs`, reutiliza los controles de P18 a P20.
- **Restricciones:** `BRecodificar` está vacío en el legacy: se descarta.
- **Verificación:** prueba manual.

## Cierre

### - [ ] P25: Paridad y cierre
- **Objetivo:** matriz sin filas `pendiente` de estos 12 archivos, permisos revisados y plan movido a
  `docs/planes/historico/`.
- **Archivos:** `docs/aliqualab/MatrizParidad.md`, este plan, bitácora.
- **Restricciones:** cada función descartada lleva su motivo.
- **Verificación:** `dotnet build zentri-rad.slnx` y `T(Prestaciones)` en verde.

## Orden sugerido

Subtarea 28 del padre, luego P1, P2, P3, P9, P10, P4, P11, P15, P12, P13, P14, P16 a P21, P5, P6; P7, P8 y P22 a P24
según decisiones; P25.

## Riesgos y limitaciones

- La semántica de las columnas genéricas de `examenesdetL` no está documentada: se deduce en P11 y un error rompe
  informes que Neolab y Atención leen.
- El inventario es estático (nombres de manejadores, cableado de eventos y SQL); no se ejecutó el legacy.
- Atención, Citaciones y otros módulos leen `examenesdetL`: coordinar el modelo de P11 con sus planes hijos.

## Anexo: manejador → subtarea

P11, P12 y P25 no tienen manejadores propios. Los manejadores `TSMI*`, `Timer_Tick`, `BMenuP_Click` y `*Refresco*`
(en P2) se descartan porque los cubre el Shell. Si DP1 = no migrar, los de P22 a P24 quedan descartados.

**P1** (3)
- Menu71: `BEliminar_Click`, `BEliminar_MouseDown`, `BAceptar_Click`

**P2** (80)
- Menu71: `PrestacionesDef_Load`, `Me_FormClosing`, `PrestaDef_Activated`, `PrestaDef_KeyUp`, `BRecopilar_Click`, `BAplicar_Click`, `BAZ_Click`, `BA_Click`, `BB_Click`, `BC_Click`, `BD_Click`, `BE_Click`, `BF_Click`, `BG_Click`, `BH_Click`, `BI_Click`, `BJ_Click`, `BK_Click`, `BL_Click`, `BM_Click`, `BN_Click`, `BO_Click`, `BP_Click`, `BQ_Click`, `BR_Click`, `BS_Click`, `BT_Click`, `BU_Click`, `BV_Click`, `BW_Click`, `BX_Click`, `BY_Click`, `BZ_Click`, `B9_Click`, `BCero_Click`, `DGVExamenes_ColumnHeaderMouseClick`, `DGVExamenes_CurrentCellChanged`, `DGVExamenes_KeyPress`, `CBElemento2_SelectedValueChanged`, `CBElemento3_SelectedValueChanged`, `CBElemento4_SelectedValueChanged`, `TBCodigoS_TextChanged`, `TBNombreS_TextChanged`, `Timer_Tick`, `TSMICierre_Click`, `TSMISalida_Click`, `TSMICitaciones_Click`, `TSMICotizaciones_Click`, `TSMIToma_Click`, `TSMIRecepcion_Click`, `TSMIAtencion_Click`, `TSMITransferencias_Click`, `TSMIRespaldos_Click`, `TSMIIntercambios_Click`, `TSMIGeneral_Click`, `TSMIEspecifica_Click`, `TSMIValorizada_Click`, `TSMICalidad_Click`, `TSMIGlobal_Click`, `TSMILocal_Click`, `TSMIFormatosInf_Click`, `TSMIPlanillas_Click`, `TSMIListados_Click`, `TSMIRecibos_Click`, `TSMIEtiquetas_Click`, `TSMIBasicos_Click`, `TSMIAdicionales_Click`, `TSMIComplementarios_Click`, `TSMIConstituyentes_Click`, `TSMICostos_Click`, `TSMIUsuarios_Click_1`, `TSMIPacientes_Click`, `TSMIPrestacionesDef_Click`, `TSMIPrestacionesVal_Click`, `TSMIConfiguracion_Click`, `TSMIRegistro_Click`, `TSMIAyuda_Click`, `TSMIRefresco_Click`, `BMenuP_Click`, `BRefresco_Click`

**P3** (12)
- Menu71: `BCrear_Click`, `BModificar_Click`, `BCopiarDef_Click`, `BPegarDef_Click`, `BCancelar_Click`, `DGVEstadistica_CellBeginEdit`, `DGVEstadistica_CellContentClick`, `DGVEstadistica_RowsAdded`, `LBPrestaciones_Click`, `LBPrestaciones_KeyPress`, `LBPrestaciones_LostFocus`, `CBTipo_SelectedValueChanged`

**P4** (2)
- Menu71: `BPreAsignar_Click`, `BAsignar_Click`

**P5** (1)
- FormatoInformeSE: `BRecodificar_Click`

**P6** (3)
- Menu71: `BImportar_Click`, `BExportar_Click`, `BListar_Click`

**P7** (1)
- Menu71: `BEnviar_Click`

**P8** (12)
- Menu71: `BSimiles_Click`
- Similes: `Similes_Load`, `BModificar_Click`, `BModificar2_Click`, `BBorrar_Click`, `BBorrar2_Click`, `BCargar_Click`, `BCargar2_Click`, `BAceptar_Click`, `BAceptar2_Click`, `BCancelar_Click`, `BCancelar2_Click`

**P9** (18)
- Menu71: `BGrupos_Click`, `BSubGrupos_Click`
- Grupos: `Grupos_Load`, `BCrear_Click`, `BModificar_Click`, `BAceptar_Click`, `BCancelar_Click`, `BEliminar_Click`, `DGVAgrupacion_CellBeginEdit`, `DGVElemento_CurrentCellChanged`
- SubGrupos: `Grupos_Load`, `BCrear_Click`, `BModificar_Click`, `BAceptar_Click`, `BCancelar_Click`, `BEliminar_Click`, `DGVAgrupacion_CellBeginEdit`, `DGVElemento_CurrentCellChanged`

**P10** (10)
- Menu71: `BPrioridades_Click`
- OrdenImpresion: `OrdenImpresion_Load`, `FormatoPantalla_FormClosed`, `FormatoPantalla_KeyUp`, `Panel1_DragEnter`, `Panel1_DragOver`, `Buttons_MouseDown`, `BCancelar_Click`, `BAceptar_Click`, `CHHab_CheckedChanged`

**P13** (12)
- Menu71: `BIngreso_Click`
- FormatoIngreso: `FormatoPantalla_Load`, `Ventana_FormatoPantalla_Activated`, `FormatoPantalla_FormClosed`, `FormatoPantalla_KeyUp`, `Panel1_DragEnter`, `Panel1_DragOver`, `Buttons_MouseDown`, `BCancelar_Click`, `BAceptar_Click`, `CHVisible_CheckedChanged`, `CHNoVisibles_CheckedChanged`

**P14** (35)
- Menu71: `BPlanilla_Click`
- FormatoPlanilla: `FormatoPantalla_Load`, `Ventana_FormatoPantalla_Activated`, `FormatoPantalla_FormClosed`, `FormatoPantalla_KeyUp`, `Panel1_DragEnter`, `Panel1_DragOver`, `Buttons_MouseDown`, `BCancelar_Click`, `BAceptar_Click`, `BIgualar_Click`, `BReubicar_Click`, `BFuente_Click`, `BEfecto_Click`, `CBTipoL_SelectedIndexChanged`, `CBTipoR_SelectedIndexChanged`, `CBFuenteL_SelectedIndexChanged`, `CBFuenteR_SelectedIndexChanged`, `CBTamanoL_SelectedIndexChanged`, `CBTamanoR_SelectedIndexChanged`, `CBEfectoC_SelectedIndexChanged`, `CBEfectoD_SelectedIndexChanged`, `CBubicacionC_SelectedIndexChanged`, `CBAnchoCV_SelectedIndexChanged`, `CBAnchoCH_SelectedIndexChanged`, `CBAnchoD_SelectedIndexChanged`, `CBAltoCV_SelectedIndexChanged`, `CBAltoCH_SelectedIndexChanged`, `CBAltoL_SelectedIndexChanged`, `CHResC_CheckedChanged`, `CHIniR_CheckedChanged`, `CHIniL_CheckedChanged`, `CHVisibleL_CheckedChanged`, `CHVisibleR_CheckedChanged`, `CHNoVisibles_CheckedChanged`

**P15** (4)
- Menu71: `BEstructuras_Click`
- EstructurasPre: `EstructurasPre_Load`, `BAceptar_Click`, `BCancelar_Click`

**P16** (1)
- FormatoInformeSE: `BAceptar_Click`

**P17** (36)
- Menu71: `BInforme_Click`
- FormatoInformeSE: `Formatos_Load`, `Formatos_FormClosed`, `Formatos_KeyUp`, `Panel1_DragEnter`, `Panel1_DragOver`, `Panel1_DragDrop`, `Button1_MouseUp`, `Buttons_MouseDown`, `CBDescripcion_SelectedIndexChanged`, `LBElementos_Click`, `LBElementos_KeyPress`, `LBElementos_LostFocus`, `HSX_Scroll`, `VSY_Scroll`, `VSC_Scroll`, `CBX_SelectedIndexChanged`, `CBY_SelectedIndexChanged`, `LBExamenes_Click`, `LBExamenes_KeyPress`, `LBExamenes_LostFocus`, `LBCaracteristicas_Click`, `LBCaracteristicas_KeyPress`, `LBCaracteristicas_LostFocus`, `LBAntibioticos_Click`, `LBAntibioticos_KeyPress`, `LBAntibioticos_LostFocus`, `TBCodigo_KeyPress`, `TBCodigo_TextChanged`, `CBTipo_SelectedIndexChanged`, `BCancelar_Click`, `BAgregarEle_Click`, `BQuitar_Click`, `BAgregarEst_Click`, `BBuscar_Click`, `BMostrar_Click`

**P18** (38)
- FormatoInformeSE: `TBInforme_TextChanged`, `CHInforme_CheckedChanged`, `CHHab_CheckedChanged`, `CHReplicarR_CheckedChanged`, `CHReplicarS_CheckedChanged`, `CHIngreso_CheckedChanged`, `CBPertenenciaR_SelectedIndexChanged`, `CBFormato_SelectedIndexChanged`, `TBPredeterminado_TextChanged`, `TBRutaI_TextChanged`, `CBEscala_SelectedIndexChanged`, `CBMensajes_SelectedIndexChanged`, `CHValidableB_CheckedChanged`, `CHValidable0_CheckedChanged`, `CHOcupadoB_CheckedChanged`, `CHImprimibleB_CheckedChanged`, `CBTamI_SelectedIndexChanged`, `CBCars_SelectedIndexChanged`, `CBDecimales_SelectedIndexChanged`, `TBMin_TextChanged`, `TBMax_TextChanged`, `TBRefMin_TextChanged`, `TBRefMax_TextChanged`, `LBPeriodos_Click`, `LBPeriodos_KeyPress`, `LBPeriodos_LostFocus`, `LBSexos_Click`, `LBSexos_KeyPress`, `LBSexos_LostFocus`, `DGVReferencias_CellBeginEdit`, `DGVReferrencias_CellEndEdit`, `DGVReferencias_CellContentClick`, `DGVPRedefinidos_CellBeginEdit`, `DGVPredefinidos_CellEndEdit`, `BRutaI_Click`
- Rutas: `VentanaRutas_Load`, `TreeView1_NodeMouseClick`, `BAceptar_Click`

**P19** (24)
- FormatoInformeSE: `BFP_MouseDown`, `LBFPS_Click`, `LBFPS_LostFocus`, `LBFPE_Click`, `LBFPE_LostFocus`, `BFS_MouseDown`, `LBFSS_Click`, `LBFSS_LostFocus`, `LBFSE_Click`, `LBFSE_LostFocus`, `BCS_MouseDown`, `BEQ_MouseDown`, `LBCSS_Click`, `LBCSS_LostFocus`, `LBCSE_Click`, `LBCSE_LostFocus`, `LBEQ_Click`, `LBEQ_LostFocus`, `TBFA_TextChanged`, `TBVnEn_TextChanged`, `CBDestino_SelectedIndexChanged`, `CBLinea_SelectedIndexChanged`, `Button00_Click`, `Button0_Click`

**P20** (25)
- FormatoInformeSE: `HSA_Scroll`, `VSA_Scroll`, `HSL_Scroll`, `CBTamanoI_SelectedIndexChanged`, `TBUbicacionI_TextChanged`, `CBFuente_SelectedIndexChanged`, `CBTipoL_SelectedIndexChanged`, `CBTamano_SelectedIndexChanged`, `CBEfecto_SelectedIndexChanged`, `CHCentrado_CheckedChanged`, `CHInformeL_CheckedChanged`, `CHReplicarU_CheckedChanged`, `CBYSalto_SelectedIndexChanged`, `CBLineas_SelectedIndexChanged`, `CBCarsL_SelectedIndexChanged`, `CBPertenenciaA_SelectedIndexChanged`, `CBContenido_SelectedIndexChanged`, `CBPresentacion_SelectedIndexChanged`, `CBPertenenciaU_SelectedIndexChanged`, `TBUnidad_TextChanged`, `TBContenido_TextChanged`, `CBPertenenciaB_SelectedIndexChanged`, `TBBacteria_TextChanged`, `CBPertenenciaV_SelectedIndexChanged`, `BFuente_Click`

**P21** (5)
- FormatoInformeSE: `Button000_Click`, `LElementoBloqueEstructura_MouseDown`, `BCopiar_Click`, `BPegar_Click`, `BDesmarcar_Click`

**P22** (36)
- Estructuras: `Estructuras_Load`, `Estructuras_FormClosed`, `Panel1_DragEnter`, `Panel1_DragOver`, `Buttons_MouseDown`, `CBDescripcion_SelectedIndexChanged`, `HSX_Scroll`, `VSY_Scroll`, `TBYAbs_TextChanged`, `CBFuente_SelectedIndexChanged`, `CBFuenteE_SelectedIndexChanged`, `CBTipoL_SelectedIndexChanged`, `CBTipoE_SelectedIndexChanged`, `CBTamano_SelectedIndexChanged`, `CBTamanoE_SelectedIndexChanged`, `CBEfecto_SelectedIndexChanged`, `CBEfectoE_SelectedIndexChanged`, `CHCentrado_CheckedChanged`, `CHCentradoE_CheckedChanged`, `TBEncX_TextChanged`, `TBEncY_TextChanged`, `TBDescEP_TextChanged`, `CHVisible_CheckedChanged`, `CHVisibleE_CheckedChanged`, `CHVisibleB_CheckedChanged`, `BCrear_Click`, `BModificar_Click`, `BAceptar_Click`, `BCancelar_Click`, `BEliminar_Click`, `BCopiar_Click`, `BPegar_Click`, `BRecopilar_Click`, `BFuente_Click`, `DGVEstructuras_CurrentCellChanged`, `CHNoVisibles_CheckedChanged`

**P23** (24)
- FormatoInformeCE: `Formatos_Load`, `Formatos_FormClosed`, `Formatos_KeyUp`, `Panel1_DragEnter`, `Panel1_DragOver`, `Panel1_DragDrop`, `Button1_MouseUp`, `Buttons_MouseDown`, `Button000_Click`, `LElementoBloqueEstructura_MouseDown`, `BAceptar_Click`, `BCancelar_Click`, `BAgregarEle_Click`, `BQuitar_Click`, `BCopiar_Click`, `BPegar_Click`, `BDesmarcar_Click`, `BBuscar_Click`, `LBExamenes_Click`, `LBExamenes_KeyPress`, `LBExamenes_LostFocus`, `TBCodigo_KeyPress`, `CBEstructura_SelectedIndexChanged`, `TBCodigo_TextChanged`

**P24** (49)
- FormatoInformeCE: `BRutaI_Click`, `LBPeriodosD_Click`, `LBPeriodosD_KeyPress`, `LBPeriodosD_LostFocus`, `LBPeriodosH_Click`, `LBPeriodosH_KeyPress`, `LBPeriodosH_LostFocus`, `LBSexos_Click`, `LBSexos_KeyPress`, `LBSexos_LostFocus`, `DGVReferencias_CellBeginEdit`, `DGVReferrencias_CellEndEdit`, `DGVReferencias_CellContentClick`, `DGVPRedefinidos_CellBeginEdit`, `DGVPredefinidos_CellEndEdit`, `TBSigla_TextChanged`, `TBNombre_TextChanged`, `TBInforme_TextChanged`, `CHInforme_CheckedChanged`, `CHAbs_CheckedChanged`, `CHValidable0_CheckedChanged`, `CHValidableB_CheckedChanged`, `CHImprimibleB_CheckedChanged`, `CHEnc_CheckedChanged`, `CHHab_CheckedChanged`, `CBFormato_SelectedIndexChanged`, `CBDecimales_SelectedIndexChanged`, `CBCars_SelectedIndexChanged`, `TBPredeterminado_TextChanged`, `TBRutaI_TextChanged`, `CBTamI_SelectedIndexChanged`, `TBPrincipal_TextChanged`, `TBSecundaria_TextChanged`, `TBCondicion_TextChanged`, `TBAlternativa_TextChanged`, `TBEquivalencias_TextChanged`, `CBDestino_SelectedIndexChanged`, `TBUnidad_TextChanged`, `TBMetodo_TextChanged`, `TBTexto_TextChanged`, `TBTitulo_TextChanged`, `TBSubTitulo_TextChanged`, `TBPie_TextChanged`, `CBEstilo_SelectedIndexChanged`, `TBAlto_KeyPress`, `TBAlto_TextChanged`, `TBAncho_KeyPress`, `TBAncho_TextChanged`, `BRecodificar_Click`

**Total: 431 manejadores (428 de los 11 archivos pedidos y 3 de `Rutas`).**
