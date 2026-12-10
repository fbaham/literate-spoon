# Matriz de paridad: Neolab 2.0 (legacy) -> AliquaLab

Fuente: `docs/planes/20261210154406_MigracionNeolabAliquaLab.md` (subtarea 2). Esta matriz es la base para afirmar que se migró la totalidad del legacy; cada subtarea funcional actualiza el estado de sus filas.

- **Estados:** `pendiente`, `migrado`, `descartado (motivo)` y `por confirmar` (la ventana no tiene referencia directa; ver sección de hallazgos). Todo parte en `pendiente`, salvo lo descartado o por confirmar.
- **Líneas:** conteo real de líneas del archivo (`[IO.File]::ReadAllLines(...).Count`), incluidas las vacías y el código de diseñador. El conteo con `Measure-Object -Line` omite líneas vacías y da valores menores.
- **Módulo destino:** carpeta `Features/<Feature>` (Application, Infrastructure/Data/Features y Presentation/Features) según el diseño del plan, o la ruta de infraestructura/presentación común.
- **Subtarea:** número de subtarea del plan que migra el archivo. Para los módulos grandes (11, 23, 41/42, 71) la subtarea es el inventario y los planes hijos definen el detalle.
- Ruta de origen: `legacy/Neolab2.0_src/Nobel/` (filas de la sección 1) y carpetas hermanas `legacy/Neolab2.0_src/Nobel.*` (sección 2).

## Resumen

- Archivos .cs de Nobel/: **103** filas (descartado: 1; pendiente: 95; por confirmar: 7).
- Grupos de proxies y soporte: **8** filas.
- Líneas totales en Nobel/: 744.090; en grupos: 26.362.

## 1. Archivos de `Nobel/`

| # | Archivo | Líneas | Módulo destino | Subtarea | Estado | Notas |
|---|---|---:|---|---|---|---|
| 1 | `Class1.cs` | 145 | Shell | - | descartado (cosmético) | Efecto fade de la ventana principal; solo lo usa Menu00_Base |
| 2 | `Class4.cs` | 1892 | Domain/ValueObjects + Lookups + Authentication + Workstation (`Common`) | 4, 8, 9, 10 | pendiente | Utilidades: RUT/fechas/edad/nombres (4), NombreDe/CodigoDe (8), Codif/IngresoDe/EsAdmin (9), estación/licencia (10; licencia sujeta a D5) |
| 3 | `Cliente.cs` | 100 | Infrastructure/Integrations/Devices | 19 | pendiente | Cliente/servidor TCP propio |
| 4 | `Form1C.cs` | 341 | Infrastructure/Integrations/Devices | 19 | por confirmar | Sin referencia directa: solo el campo `m_Form1C` en Nobel.My/MyProject.cs; no hay `new Form1C` ni `Forms.Form1C` fuera de su archivo. Probable formulario de prueba de `Cliente`. Revisar protocolo en 19 |
| 5 | `Form1S.cs` | 179 | Infrastructure/Integrations/Devices | 19 | por confirmar | Sin referencia directa: solo `m_Form1S` en MyProject.cs; contiene `new Servidor()`. Probable formulario de prueba de `Servidor`. Revisar protocolo en 19 |
| 6 | `impresion.cs` | 400 | Infrastructure/Documents/Printing | 14 | pendiente | Formulario de impresión (`PrintDocument`). Sin referencias por nombre `impresion` en otros archivos del legacy (revisar si está en uso antes de portar); `PrintDocument` también aparece en Menu23 y Menu52 |
| 7 | `Menu00_Base.cs` | 22679 | Shell + Authentication + Workstation + Lookups | 8, 9, 10, 11 | pendiente | Ventana principal, arranque, login, estación, licencia (D5), 10 tipos de elemento; abre Estaciones, Rayen, Servidor, Soporte. `ActualizarP1..P3` no se porta |
| 8 | `Menu11_Citaciones.cs` | 90733 | Citaciones | 40 | pendiente | Inventario y plan hijo; la implementación sigue el plan hijo |
| 9 | `Menu12_Cotizaciones.cs` | 2259 | Cotizaciones | 41 | pendiente |  |
| 10 | `Menu21_TomadeMuestras.cs` | 7456 | TomaMuestras | 42 | pendiente |  |
| 11 | `Menu22_Recepcion.cs` | 6647 | Recepcion | 43 | pendiente |  |
| 12 | `Menu23_Atencion.cs` | 183853 | Atencion (Ordenes) | 38, 39 | pendiente | Inventario y plan hijo (38); modelo de orden/peticiones (39) |
| 13 | `Menu31_Transferencias.cs` | 6446 | Intercambios | 44 | pendiente |  |
| 14 | `Menu32_Respaldos.cs` | 6297 | Respaldos | 45 | pendiente | Alcance sujeto a D9 (respaldos de BD los hace el DBA) |
| 15 | `Menu33_Intercambios.cs` | 6181 | Intercambios | 44 | pendiente |  |
| 16 | `Menu35_AuditoriaSesiones.cs` | 3976 | Auditoria | 45 | pendiente |  |
| 17 | `Menu41_EstadisticaGeneral.cs` | 27908 | Estadisticas | 46 | pendiente | Inventario y plan hijo; uso de `labcliente` sujeto a D7 |
| 18 | `Menu42_EstadisticaEspecifica.cs` | 17149 | Estadisticas | 46 | pendiente | Inventario y plan hijo; uso de `labcliente` sujeto a D7 |
| 19 | `Menu43_EstadisticaValorizada.cs` | 10990 | Estadisticas | 46 | pendiente | Inventario y plan hijo; uso de `labcliente` sujeto a D7 |
| 20 | `Menu44_ControldeCalidad.cs` | 10484 | ControlCalidad | 47, 48 | pendiente |  |
| 21 | `Menu51_ParametrizacionSistema.cs` | 12119 | Parametrizacion (sistema) | 30, 31 | pendiente |  |
| 22 | `Menu52_ParametrizacionLocal.cs` | 12165 | Parametrizacion (local/estación) | 32 | pendiente |  |
| 23 | `Menu54_FormatoInformes.cs` | 16141 | Formatos | 34 | pendiente |  |
| 24 | `Menu55_FormatoPlanillas.cs` | 12311 | Formatos | 35 | pendiente |  |
| 25 | `Menu56_FormatoListados.cs` | 10275 | Formatos | 35 | pendiente |  |
| 26 | `Menu57_FormatoEtiquetas.cs` | 8965 | Formatos | 35 | pendiente |  |
| 27 | `Menu58_FormatoComprobantes.cs` | 9945 | Formatos | 35 | pendiente |  |
| 28 | `Menu61_DefinicionesBasicas.cs` | 7644 | Definiciones | 23, 24 | pendiente | Cadenas de conexión fijas (`servidorl`/`servidorh`) no se copian |
| 29 | `Menu62_DefinicionesAdicionales.cs` | 8292 | Definiciones | 25 | pendiente |  |
| 30 | `Menu63_DefinicionesConstituyentes.cs` | 8093 | Definiciones | 25 | pendiente |  |
| 31 | `Menu64_DefinicionesdeCostos.cs` | 5369 | Definiciones | 26 | pendiente |  |
| 32 | `Menu65_DefinicionesComplementarias.cs` | 8561 | Definiciones | 26 | pendiente |  |
| 33 | `Menu66_Usuarios.cs` | 8764 | Usuarios | 22 | pendiente |  |
| 34 | `Menu67_Pacientes.cs` | 7015 | Pacientes | 20, 21 | pendiente |  |
| 35 | `Menu71_PrestacionesDefinicion.cs` | 16512 | Prestaciones | 27, 28 | pendiente | Inventario y plan hijo (27); núcleo de examen (28) |
| 36 | `Menu72_PrestacionesValorizacion.cs` | 7093 | Prestaciones (Valorización) | 29 | pendiente |  |
| 37 | `Menu81_ConexionEquipos.cs` | 7123 | Equipos | 36 | pendiente |  |
| 38 | `Menu82_ComunicacionEquipos.cs` | 6201 | Equipos | 37 | pendiente |  |
| 39 | `Menu91_Ayuda.cs` | 2601 | Ayuda | 49 | pendiente |  |
| 40 | `Servidor.cs` | 196 | Infrastructure/Integrations/Devices | 19 | pendiente | Cliente/servidor TCP propio |
| 41 | `Ventana_ActualizarPaciente.cs` | 1668 | Pacientes | 20 | pendiente | Abierta por Menu23_Atencion; el plan la asigna a Pacientes (20) |
| 42 | `Ventana_Archivos.cs` | 526 | Common/Dialogs (IFileDialogService) | 12 | pendiente | Abierta por Menu32, Menu33, Menu42, Menu52, Menu67, Menu72 |
| 43 | `Ventana_ArchivosWeb.cs` | 1093 | Infrastructure/Integrations/Ftp (+ Atencion/envío web) | 18 | por confirmar | Solo aparece su campo en Nobel.My/MyProject.cs; ningún `new`/`Forms.` en otro archivo. Formulario de selección (fecha/cédula/nombre/N° de orden, eliminar) de archivos web/FTP; el plan la ubica en FTP (18) |
| 44 | `Ventana_BK.cs` | 975 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 45 | `Ventana_BusquedaC.cs` | 1056 | Pacientes (diálogo de búsqueda compartido) | 21 | pendiente | Abiertas por Menu11_Citaciones y Menu23_Atencion; compartidas, se ubican en el diálogo reutilizable de pacientes (21) |
| 46 | `Ventana_BusquedaCit.cs` | 408 | Citaciones | 40 | pendiente | Abierta por Menu11_Citaciones |
| 47 | `Ventana_BusquedaS.cs` | 578 | Pacientes (diálogo de búsqueda compartido) | 21 | pendiente | Abiertas por Menu11_Citaciones y Menu23_Atencion; compartidas, se ubican en el diálogo reutilizable de pacientes (21) |
| 48 | `Ventana_Calendario.cs` | 122 | Common/Dialogs (CalendarDialog) | 12 | pendiente | Abierta por Menu11_Citaciones |
| 49 | `Ventana_Colores.cs` | 359 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 50 | `Ventana_Configuracion.cs` | 400 | Parametrizacion (sistema) | 30, 31 | pendiente | Abierta por Menu51_ParametrizacionSistema |
| 51 | `Ventana_ConfiguracionWebFtp.cs` | 2787 | Parametrizacion (sistema) | 30, 31 | pendiente | Abierta por Menu51_ParametrizacionSistema |
| 52 | `Ventana_Controles.cs` | 3682 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 53 | `Ventana_CorreoE.cs` | 665 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 54 | `Ventana_Creacion.cs` | 679 | Definiciones | 23 | por confirmar | Solo MyProject.cs; sin `new`/`Forms.`. Diálogo de alta de elemento (Código, Nombre, Habilitado, Id/Desc.); se asume Menu61 (23) por semejanza |
| 55 | `Ventana_Distribucion.cs` | 1216 | Formatos | 34 | pendiente | Abierta por Menu54_FormatoInformes |
| 56 | `Ventana_Eliminados.cs` | 887 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 57 | `Ventana_Equipos.cs` | 655 | Equipos | 36 | pendiente | Abierta por Menu81_ConexionEquipos |
| 58 | `Ventana_EquiposWeb.cs` | 217 | Equipos | 36 | pendiente | Abierta por Menu81_ConexionEquipos |
| 59 | `Ventana_Estaciones.cs` | 154 | Workstation | 10 | pendiente | Abierta por Menu00_Base |
| 60 | `Ventana_EstadisticaSel.cs` | 239 | Estadisticas | 46 | por confirmar | Solo MyProject.cs; sin `new`/`Forms.`. "Selecciones prefijadas" sobre `programacionesL`; se asume Estadísticas (46) |
| 61 | `Ventana_Estructuras.cs` | 4781 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 62 | `Ventana_EstructurasPre.cs` | 1068 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 63 | `Ventana_Etiquetas.cs` | 734 | Atencion + Infrastructure/Documents/Labels | 15 | pendiente | Abierta por Menu23_Atencion; el plan la asigna a etiquetas/puerto serie (15) |
| 64 | `Ventana_Exclusiones.cs` | 690 | Citaciones | 40 | pendiente | Abierta por Menu11_Citaciones |
| 65 | `Ventana_Fechas.cs` | 717 | Common/Dialogs (DateRangeDialog) | 12 | pendiente | Abierta por Menu11_Citaciones |
| 66 | `Ventana_FechasconDetalle.cs` | 917 | Common/Dialogs (DateRangeDialog) | 12 | pendiente | Abierta por Menu11_Citaciones |
| 67 | `Ventana_FormatoEG2.cs` | 4066 | Estadisticas | 46 | pendiente | Abierta por Menu41 y Menu42 (FormatoEG2 también por Menu43) |
| 68 | `Ventana_FormatoInformeCE.cs` | 11872 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 69 | `Ventana_FormatoInformeSE.cs` | 36208 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 70 | `Ventana_FormatoIngreso.cs` | 14556 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 71 | `Ventana_FormatoPlanilla.cs` | 7657 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 72 | `Ventana_Grupos.cs` | 1158 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 73 | `Ventana_Historico.cs` | 842 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 74 | `Ventana_HistoricoP.cs` | 658 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 75 | `Ventana_HistoricoPaciente.cs` | 1516 | Pacientes (PacienteHistoryDialog) | 21 | pendiente | Abierta por Menu11_Citaciones y Menu23_Atencion |
| 76 | `Ventana_Imagenes.cs` | 703 | Parametrizacion (sistema) | 30, 31 | por confirmar | DESVÍO: el plan la lista como abierta por Menu51, pero solo aparece en MyProject.cs; sin `new`/`Forms.`. Selector de imágenes ("Imágenes"); Menu51 sí abre Ventana_ImagenesPropias |
| 77 | `Ventana_ImagenesPropias.cs` | 625 | Parametrizacion (sistema) | 30, 31 | pendiente | Abierta por Menu51_ParametrizacionSistema |
| 78 | `Ventana_ImagenesRes.cs` | 521 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 79 | `Ventana_Limites.cs` | 2879 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 80 | `Ventana_Lotes.cs` | 3535 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 81 | `Ventana_MantencionCitaciones.cs` | 1557 | Citaciones | 40 | pendiente | Abierta por Menu11_Citaciones |
| 82 | `Ventana_MantencionWeb.cs` | 1783 | Parametrizacion (sistema) | 30, 31 | pendiente | Abierta por Menu51_ParametrizacionSistema |
| 83 | `Ventana_MedicosWeb.cs` | 584 | Definiciones | 25 | pendiente | Abierta por Menu62_DefinicionesAdicionales |
| 84 | `Ventana_NumerosdeControles.cs` | 1318 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 85 | `Ventana_NumerosdeOrden.cs` | 408 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 86 | `Ventana_Ordenes.cs` | 1318 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 87 | `Ventana_OrdenImpresion.cs` | 9137 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 88 | `Ventana_PdfsBK.cs` | 1022 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |
| 89 | `Ventana_Perfiles.cs` | 3177 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 90 | `Ventana_Periodos.cs` | 547 | Common/Dialogs (PeriodDialog) | 12 | pendiente | Abierta por Menu51_ParametrizacionSistema |
| 91 | `Ventana_PlanillaLocal.cs` | 593 | Citaciones | 40 | pendiente | Abierta por Menu11_Citaciones |
| 92 | `Ventana_ProcedenciasWeb.cs` | 584 | Usuarios | 22 | pendiente | Abierta por Menu61 y Menu66; el plan la asigna a Usuarios (22) |
| 93 | `Ventana_Rayen.cs` | 696 | Integrations/Soap/Rayen (configuración) | 17 | pendiente | Abierta por Menu00_Base; no encaja en un módulo de menú, se ubica en la integración Rayen |
| 94 | `Ventana_Reglas.cs` | 241 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 95 | `Ventana_RelacionesEst.cs` | 1056 | Estadisticas | 46 | pendiente | Abierta por Menu41 y Menu42 (FormatoEG2 también por Menu43) |
| 96 | `Ventana_Rutas.cs` | 310 | Prestaciones | 27 | pendiente | Referenciada por Ventana_FormatoInformeCE (l. 11098-11104) y Ventana_FormatoInformeSE (l. 35884+) vía `MyProject.Forms.Ventana_Rutas`: está en uso (selector de ruta). Se ubica con quien la abre. NO es código muerto |
| 97 | `Ventana_Servidor.cs` | 380 | Soporte | 33 | pendiente | Abierta por Menu00_Base (Soporte también por Menu51) |
| 98 | `Ventana_Sesgos.cs` | 2138 | ControlCalidad | 47, 48 | pendiente | Abierta por Menu44_ControldeCalidad |
| 99 | `Ventana_Similes.cs` | 984 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 100 | `Ventana_Soporte.cs` | 15048 | Soporte | 33 | pendiente | Abierta por Menu00_Base (Soporte también por Menu51) |
| 101 | `Ventana_SubGrupos.cs` | 1255 | Prestaciones | 27 | pendiente | Abierta por Menu71; se inventaría en 27 y se implementa según el plan hijo |
| 102 | `Ventana_TomadeMuestras.cs` | 1828 | TomaMuestras | 42 | por confirmar | Solo MyProject.cs; sin `new`/`Forms.` (Menu21 no la abre). Contiene `new Cliente()` (TCP) y cadena fija a `labocenter2`; ver 42 y 19 |
| 103 | `Ventana_TrazasHistorico.cs` | 2557 | Atencion (Ordenes) | 38 | pendiente | Abierta por Menu23_Atencion |

## 2. Proxies SOAP generados y soporte (carpetas `Nobel.*`, `Properties`)

| Grupo | Líneas | Módulo destino | Subtarea | Estado | Notas |
|---|---:|---|---|---|---|
| Proxies IntercambiosLocales `Nobel.cl.*.il` (12 carpetas, 108 archivos .cs) | 4500 | Infrastructure/Integrations/Soap/IntercambiosLocales | 16 | pendiente | Mismo contrato (`EnviarDatosLab`, `TraerDatosLab`, `EnviarDesdeLab`, `TraerDesdeLab`); un cliente configurable por destino |
| Proxies EnvioInformes `Nobel.cl.*.ei` (10 carpetas, 30 archivos .cs) | 1610 | Infrastructure/Integrations/Soap/EnvioInformes | 16 | pendiente | Mismo contrato (`InformeDesdeLab`) |
| Proxies Rayen `Nobel.RayenWebReference*` (2 carpetas, 84 archivos .cs) | 5334 | Infrastructure/Integrations/Soap/Rayen | 17 | pendiente | Producción y pruebas; ambiente por configuración |
| Proxies Salud en Red `Nobel.cl.saludenred.*` (4 carpetas, 156 archivos .cs) | 10212 | Infrastructure/Integrations/Soap/Rayen | 17 | pendiente | Variantes prep/prod de `wsintegraciones` y plataforma de integraciones; comparar antes de unificar |
| Proxies Hospital de Castro `Nobel.cl.gov.hospitalcastro.*` (3 carpetas, 19 archivos .cs) | 851 | Infrastructure/Integrations/Soap/HospitalCastro | 17 | pendiente | Admisión (swconsultaadmision), BK (procesosbklab) y certificado FONASA |
| Nobel.My (MyApplication, MyComputer, MyProject, MySettings, MySettingsProperty; 5 archivos) | 3745 | Shell / Infrastructure.Configuration | 5, 11 | descartado (infraestructura VB `My`: instancias globales `MyProject.Forms` reemplazadas por DI e `IFormFactory`; `MySettings` trae credenciales embebidas que no se copian) | Ver D3 y subtarea 5 (configuración nueva) |
| Nobel.My.Resources (Resources.cs; 1 archivo) | 95 | Presentation/Common (recursos) | 12 | pendiente | Accesor de recursos gráficos; portar solo los recursos realmente usados |
| Properties (AssemblyInfo.cs; 1 archivo) | 15 | AliquaLab.csproj | 1 | descartado (metadatos de ensamblado; el SDK moderno los genera) |  |

Carpetas por grupo:

- **Proxies IntercambiosLocales `Nobel.cl.*.il`**: Nobel.cl.bioreval.www.il, Nobel.cl.examenesbioanalysis.www.il, Nobel.cl.examenesbiolab.www.il, Nobel.cl.examenesbiomaas.www.il, Nobel.cl.exameneshmulchen.www.il, Nobel.cl.exameneslabplaza.www.il, Nobel.cl.examenesplaza.www.il, Nobel.cl.examenestecmed.www.il, Nobel.cl.laboratorioenlinea.www.il, Nobel.cl.torrejonlab.www.il, Nobel.cl.weblab.biodiagnostico.il, Nobel.cl.weblab.www.il
- **Proxies EnvioInformes `Nobel.cl.*.ei`**: Nobel.cl.examenesaltobiobio.www.ei, Nobel.cl.examenescopiapo.www.ei, Nobel.cl.exameneshchanco.www.ei, Nobel.cl.exameneshmulchen.www.ei, Nobel.cl.exameneshsantabarbara.www.ei, Nobel.cl.exameneshualpen.www.ei, Nobel.cl.exameneshyumbel.www.ei, Nobel.cl.examenessanignacio.www.ei, Nobel.cl.examenessanvicente.www.ei, Nobel.cl.examenes_laboratorio.www.ei
- **Proxies Rayen `Nobel.RayenWebReference*`**: Nobel.RayenWebReference, Nobel.RayenWebReferencePruebas
- **Proxies Salud en Red `Nobel.cl.saludenred.*`**: Nobel.cl.saludenred.prepplataformadeintegraciones, Nobel.cl.saludenred.prepwsintegraciones, Nobel.cl.saludenred.prepwsintegraciones2, Nobel.cl.saludenred.wsintegraciones
- **Proxies Hospital de Castro `Nobel.cl.gov.hospitalcastro.*`**: Nobel.cl.gov.hospitalcastro.serviciowebadmision, Nobel.cl.gov.hospitalcastro.serviciowebbklab, Nobel.cl.gov.hospitalcastro.serviciowf
- **Nobel.My**: Nobel.My
- **Nobel.My.Resources**: Nobel.My.Resources
- **Properties**: Properties

## 3. Hallazgos de la búsqueda de referencias (ventanas sin referencia directa)

Búsqueda con `rg` en todo `legacy/Neolab2.0_src` (`new Ventana_X`, `Forms.Ventana_X`, nombre de tipo). Toda ventana tiene un campo y una propiedad en `Nobel.My/MyProject.cs` (código generado), que no cuenta como uso.

| Archivo | Resultado de la búsqueda | Conclusión |
|---|---|---|
| `Ventana_ArchivosWeb` | Solo su definición y `MyProject.cs` | por confirmar (sin uso aparente) |
| `Ventana_Creacion` | Solo su definición y `MyProject.cs` | por confirmar (sin uso aparente) |
| `Ventana_EstadisticaSel` | Solo su definición y `MyProject.cs` | por confirmar (sin uso aparente) |
| `Ventana_Rutas` | **Sí se usa**: `MyProject.Forms.Ventana_Rutas.ShowDialog()` en `Ventana_FormatoInformeCE` y `Ventana_FormatoInformeSE` | confirmada en uso; se asigna a 27 (la abren ventanas de Menu71). El plan la listaba como sin referencia: la referencia existe pero es desde otras ventanas, no desde un `Menu` |
| `Ventana_TomadeMuestras` | Solo su definición y `MyProject.cs`; Menu21 no la abre. Usa `new Cliente()` | por confirmar (sin uso aparente) |
| `Form1C` | Solo su definición y `MyProject.cs`; contiene `new Cliente()` | por confirmar (probable formulario de prueba TCP) |
| `Form1S` | Solo su definición y `MyProject.cs`; contiene `new Servidor()` | por confirmar (probable formulario de prueba TCP) |
| `Ventana_Imagenes` | Solo su definición y `MyProject.cs` (no está en la lista del plan) | por confirmar. Desvío: el plan la lista como abierta por Menu51, pero el único que abre imágenes es `Ventana_ImagenesPropias` |
| `impresion` | Ninguna referencia al tipo fuera de su archivo (ni en `MyProject.cs`) | se mantiene `pendiente` en 14 por instrucción; verificar si está en uso antes de portar |

`Servidor` y `Cliente` sí tienen uso: `Form1S` y `Form1C` los instancian y `Ventana_TomadeMuestras` crea un `Cliente`. `Class1` solo lo instancia `Menu00_Base`.

## 4. Verificación del conteo

- Conteo de (Get-ChildItem legacy/Neolab2.0_src/Nobel -Filter *.cs).Count = **103**
- Filas de archivos en la sección 1 = **103**
