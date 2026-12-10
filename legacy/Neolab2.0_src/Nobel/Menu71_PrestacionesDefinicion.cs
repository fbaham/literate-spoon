using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.Office.Interop.Excel;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Microsoft.VisualBasic.Devices;
using Microsoft.VisualBasic.FileIO;
using Nobel.My;
using Nobel.My.Resources;
using Nobel.cl.bioreval.www.il;
using Nobel.cl.examenesbioanalysis.www.il;
using Nobel.cl.examenesbiolab.www.il;
using Nobel.cl.examenesbiomaas.www.il;
using Nobel.cl.exameneshmulchen.www.il;
using Nobel.cl.examenesplaza.www.il;
using Nobel.cl.examenestecmed.www.il;
using Nobel.cl.laboratorioenlinea.www.il;
using Nobel.cl.weblab.biodiagnostico.il;
using Nobel.cl.weblab.www.il;

namespace Nobel;

[DesignerGenerated]
public class Menu71_PrestacionesDefinicion : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBSeleccion")]
	private System.Windows.Forms.GroupBox _GBSeleccion;

	[AccessedThroughProperty("RBSeccion")]
	private RadioButton _RBSeccion;

	[AccessedThroughProperty("RBTodos")]
	private RadioButton _RBTodos;

	[AccessedThroughProperty("CBSeccionS")]
	private ComboBox _CBSeccionS;

	[AccessedThroughProperty("GBDefinicion")]
	private System.Windows.Forms.GroupBox _GBDefinicion;

	[AccessedThroughProperty("Label3")]
	private System.Windows.Forms.Label _Label3;

	[AccessedThroughProperty("Label2")]
	private System.Windows.Forms.Label _Label2;

	[AccessedThroughProperty("Label1")]
	private System.Windows.Forms.Label _Label1;

	[AccessedThroughProperty("CHRestWeb")]
	private System.Windows.Forms.CheckBox _CHRestWeb;

	[AccessedThroughProperty("CHValorizable")]
	private System.Windows.Forms.CheckBox _CHValorizable;

	[AccessedThroughProperty("CHRestSel")]
	private System.Windows.Forms.CheckBox _CHRestSel;

	[AccessedThroughProperty("CHHabilitado")]
	private System.Windows.Forms.CheckBox _CHHabilitado;

	[AccessedThroughProperty("LSec")]
	private System.Windows.Forms.Label _LSec;

	[AccessedThroughProperty("LGener")]
	private System.Windows.Forms.Label _LGener;

	[AccessedThroughProperty("Label7")]
	private System.Windows.Forms.Label _Label7;

	[AccessedThroughProperty("Label6")]
	private System.Windows.Forms.Label _Label6;

	[AccessedThroughProperty("RBRestringidos")]
	private RadioButton _RBRestringidos;

	[AccessedThroughProperty("RBValorizados")]
	private RadioButton _RBValorizados;

	[AccessedThroughProperty("RBDerivados")]
	private RadioButton _RBDerivados;

	[AccessedThroughProperty("RBHabilitados")]
	private RadioButton _RBHabilitados;

	[AccessedThroughProperty("RBCodigo")]
	private RadioButton _RBCodigo;

	[AccessedThroughProperty("CBSeccion")]
	private ComboBox _CBSeccion;

	[AccessedThroughProperty("TBGenerico")]
	private System.Windows.Forms.TextBox _TBGenerico;

	[AccessedThroughProperty("TBSigla")]
	private System.Windows.Forms.TextBox _TBSigla;

	[AccessedThroughProperty("TBNombre")]
	private System.Windows.Forms.TextBox _TBNombre;

	[AccessedThroughProperty("TBCodigo")]
	private System.Windows.Forms.TextBox _TBCodigo;

	[AccessedThroughProperty("CBCategoria")]
	private ComboBox _CBCategoria;

	[AccessedThroughProperty("LCateg")]
	private System.Windows.Forms.Label _LCateg;

	[AccessedThroughProperty("CBSubSeccion")]
	private ComboBox _CBSubSeccion;

	[AccessedThroughProperty("LSubSec")]
	private System.Windows.Forms.Label _LSubSec;

	[AccessedThroughProperty("CHDesglosable")]
	private System.Windows.Forms.CheckBox _CHDesglosable;

	[AccessedThroughProperty("TBAviso")]
	private System.Windows.Forms.TextBox _TBAviso;

	[AccessedThroughProperty("TBEntrega")]
	private System.Windows.Forms.TextBox _TBEntrega;

	[AccessedThroughProperty("CBCategoriaS")]
	private ComboBox _CBCategoriaS;

	[AccessedThroughProperty("RBCategoria")]
	private RadioButton _RBCategoria;

	[AccessedThroughProperty("RBGenerico")]
	private RadioButton _RBGenerico;

	[AccessedThroughProperty("TBCodigoS")]
	private System.Windows.Forms.TextBox _TBCodigoS;

	[AccessedThroughProperty("RBDesglosables")]
	private RadioButton _RBDesglosables;

	[AccessedThroughProperty("BInforme")]
	private System.Windows.Forms.Button _BInforme;

	[AccessedThroughProperty("BAplicar")]
	private System.Windows.Forms.Button _BAplicar;

	[AccessedThroughProperty("BListar")]
	private System.Windows.Forms.Button _BListar;

	[AccessedThroughProperty("BImportar")]
	private System.Windows.Forms.Button _BImportar;

	[AccessedThroughProperty("BCrear")]
	private System.Windows.Forms.Button _BCrear;

	[AccessedThroughProperty("BModificar")]
	private System.Windows.Forms.Button _BModificar;

	[AccessedThroughProperty("BEliminar")]
	private System.Windows.Forms.Button _BEliminar;

	[AccessedThroughProperty("BAceptar")]
	private System.Windows.Forms.Button _BAceptar;

	[AccessedThroughProperty("BCancelar")]
	private System.Windows.Forms.Button _BCancelar;

	[AccessedThroughProperty("BIngreso")]
	private System.Windows.Forms.Button _BIngreso;

	[AccessedThroughProperty("CBAdjunto")]
	private ComboBox _CBAdjunto;

	[AccessedThroughProperty("LAdjunto")]
	private System.Windows.Forms.Label _LAdjunto;

	[AccessedThroughProperty("TBCategoria")]
	private System.Windows.Forms.TextBox _TBCategoria;

	[AccessedThroughProperty("TBSubSeccion")]
	private System.Windows.Forms.TextBox _TBSubSeccion;

	[AccessedThroughProperty("TBSeccion")]
	private System.Windows.Forms.TextBox _TBSeccion;

	[AccessedThroughProperty("TBAdjunto")]
	private System.Windows.Forms.TextBox _TBAdjunto;

	[AccessedThroughProperty("TBNombreS")]
	private System.Windows.Forms.TextBox _TBNombreS;

	[AccessedThroughProperty("RBNombre")]
	private RadioButton _RBNombre;

	[AccessedThroughProperty("BExportar")]
	private System.Windows.Forms.Button _BExportar;

	[AccessedThroughProperty("GBVarios")]
	private System.Windows.Forms.GroupBox _GBVarios;

	[AccessedThroughProperty("RBSeccionA")]
	private RadioButton _RBSeccionA;

	[AccessedThroughProperty("RBUnicoA")]
	private RadioButton _RBUnicoA;

	[AccessedThroughProperty("RBCualquieraA")]
	private RadioButton _RBCualquieraA;

	[AccessedThroughProperty("Label14")]
	private System.Windows.Forms.Label _Label14;

	[AccessedThroughProperty("TBCompacto")]
	private System.Windows.Forms.TextBox _TBCompacto;

	[AccessedThroughProperty("MSPrincipal")]
	private MenuStrip _MSPrincipal;

	[AccessedThroughProperty("TSMISesion")]
	private ToolStripMenuItem _TSMISesion;

	[AccessedThroughProperty("TSMIInicio")]
	private ToolStripMenuItem _TSMIInicio;

	[AccessedThroughProperty("TSMICierre")]
	private ToolStripMenuItem _TSMICierre;

	[AccessedThroughProperty("TSMISalida")]
	private ToolStripMenuItem _TSMISalida;

	[AccessedThroughProperty("TSMIPre")]
	private ToolStripMenuItem _TSMIPre;

	[AccessedThroughProperty("TSMICitaciones")]
	private ToolStripMenuItem _TSMICitaciones;

	[AccessedThroughProperty("TSMICotizaciones")]
	private ToolStripMenuItem _TSMICotizaciones;

	[AccessedThroughProperty("TSMIRutina")]
	private ToolStripMenuItem _TSMIRutina;

	[AccessedThroughProperty("TSMIToma")]
	private ToolStripMenuItem _TSMIToma;

	[AccessedThroughProperty("TSMIRecepcion")]
	private ToolStripMenuItem _TSMIRecepcion;

	[AccessedThroughProperty("TSMIAtencion")]
	private ToolStripMenuItem _TSMIAtencion;

	[AccessedThroughProperty("TSMIFlujo")]
	private ToolStripMenuItem _TSMIFlujo;

	[AccessedThroughProperty("TSMITransferencias")]
	private ToolStripMenuItem _TSMITransferencias;

	[AccessedThroughProperty("TSMIRespaldos")]
	private ToolStripMenuItem _TSMIRespaldos;

	[AccessedThroughProperty("TSMIEstadistica")]
	private ToolStripMenuItem _TSMIEstadistica;

	[AccessedThroughProperty("TSMIGeneral")]
	private ToolStripMenuItem _TSMIGeneral;

	[AccessedThroughProperty("TSMIValorizada")]
	private ToolStripMenuItem _TSMIValorizada;

	[AccessedThroughProperty("TSMICalidad")]
	private ToolStripMenuItem _TSMICalidad;

	[AccessedThroughProperty("TSMIParametrizacion")]
	private ToolStripMenuItem _TSMIParametrizacion;

	[AccessedThroughProperty("TSMISistema")]
	private ToolStripMenuItem _TSMISistema;

	[AccessedThroughProperty("TSMIGlobal")]
	private ToolStripMenuItem _TSMIGlobal;

	[AccessedThroughProperty("TSMILocal")]
	private ToolStripMenuItem _TSMILocal;

	[AccessedThroughProperty("TSMIFormatos")]
	private ToolStripMenuItem _TSMIFormatos;

	[AccessedThroughProperty("TSMIFormatosInf")]
	private ToolStripMenuItem _TSMIFormatosInf;

	[AccessedThroughProperty("TSMIPlanillas")]
	private ToolStripMenuItem _TSMIPlanillas;

	[AccessedThroughProperty("TSMIRecibos")]
	private ToolStripMenuItem _TSMIRecibos;

	[AccessedThroughProperty("TSMIEtiquetas")]
	private ToolStripMenuItem _TSMIEtiquetas;

	[AccessedThroughProperty("TSMIDefiniciones")]
	private ToolStripMenuItem _TSMIDefiniciones;

	[AccessedThroughProperty("TSMIBasicos")]
	private ToolStripMenuItem _TSMIBasicos;

	[AccessedThroughProperty("TSMIAdicionales")]
	private ToolStripMenuItem _TSMIAdicionales;

	[AccessedThroughProperty("TSMIConstituyentes")]
	private ToolStripMenuItem _TSMIConstituyentes;

	[AccessedThroughProperty("TSMICostos")]
	private ToolStripMenuItem _TSMICostos;

	[AccessedThroughProperty("TSMIPredefinidos")]
	private ToolStripMenuItem _TSMIPredefinidos;

	[AccessedThroughProperty("TSMIPrestaciones")]
	private ToolStripMenuItem _TSMIPrestaciones;

	[AccessedThroughProperty("TSMIPrestacionesDef")]
	private ToolStripMenuItem _TSMIPrestacionesDef;

	[AccessedThroughProperty("TSMIPrestacionesVal")]
	private ToolStripMenuItem _TSMIPrestacionesVal;

	[AccessedThroughProperty("TSMIConexion")]
	private ToolStripMenuItem _TSMIConexion;

	[AccessedThroughProperty("TSMIAyuda")]
	private ToolStripMenuItem _TSMIAyuda;

	[AccessedThroughProperty("Timer")]
	private Timer _Timer;

	[AccessedThroughProperty("TSMIUsuarios")]
	private ToolStripMenuItem _TSMIUsuarios;

	[AccessedThroughProperty("TSMIPacientes")]
	private ToolStripMenuItem _TSMIPacientes;

	[AccessedThroughProperty("TBMuestra")]
	private System.Windows.Forms.TextBox _TBMuestra;

	[AccessedThroughProperty("CBMuestra")]
	private ComboBox _CBMuestra;

	[AccessedThroughProperty("LMuestra")]
	private System.Windows.Forms.Label _LMuestra;

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("Label4")]
	private System.Windows.Forms.Label _Label4;

	[AccessedThroughProperty("LRegistros")]
	private System.Windows.Forms.Label _LRegistros;

	[AccessedThroughProperty("TSMIRefresco")]
	private ToolStripMenuItem _TSMIRefresco;

	[AccessedThroughProperty("BPlanilla")]
	private System.Windows.Forms.Button _BPlanilla;

	[AccessedThroughProperty("DGVExamenes")]
	private DataGridView _DGVExamenes;

	[AccessedThroughProperty("CHComunicable")]
	private System.Windows.Forms.CheckBox _CHComunicable;

	[AccessedThroughProperty("CHC")]
	private System.Windows.Forms.CheckBox _CHC;

	[AccessedThroughProperty("BRecopilar")]
	private System.Windows.Forms.Button _BRecopilar;

	[AccessedThroughProperty("CHAfb")]
	private System.Windows.Forms.CheckBox _CHAfb;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("TBPrior")]
	private System.Windows.Forms.TextBox _TBPrior;

	[AccessedThroughProperty("CBGrupo")]
	private ComboBox _CBGrupo;

	[AccessedThroughProperty("TBPlazo")]
	private System.Windows.Forms.TextBox _TBPlazo;

	[AccessedThroughProperty("Label9")]
	private System.Windows.Forms.Label _Label9;

	[AccessedThroughProperty("TBElementos")]
	private System.Windows.Forms.TextBox _TBElementos;

	[AccessedThroughProperty("TBParametros")]
	private System.Windows.Forms.TextBox _TBParametros;

	[AccessedThroughProperty("Label8")]
	private System.Windows.Forms.Label _Label8;

	[AccessedThroughProperty("Label12")]
	private System.Windows.Forms.Label _Label12;

	[AccessedThroughProperty("GBEP")]
	private System.Windows.Forms.GroupBox _GBEP;

	[AccessedThroughProperty("RBSC")]
	private RadioButton _RBSC;

	[AccessedThroughProperty("RBSP")]
	private RadioButton _RBSP;

	[AccessedThroughProperty("RBSI")]
	private RadioButton _RBSI;

	[AccessedThroughProperty("RBComunicables")]
	private RadioButton _RBComunicables;

	[AccessedThroughProperty("TBTipo")]
	private System.Windows.Forms.TextBox _TBTipo;

	[AccessedThroughProperty("CBTipo")]
	private ComboBox _CBTipo;

	[AccessedThroughProperty("RBNoHab")]
	private RadioButton _RBNoHab;

	[AccessedThroughProperty("RBNoCom")]
	private RadioButton _RBNoCom;

	[AccessedThroughProperty("CHRepetible")]
	private System.Windows.Forms.CheckBox _CHRepetible;

	[AccessedThroughProperty("CHDerivable")]
	private System.Windows.Forms.CheckBox _CHDerivable;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

	[AccessedThroughProperty("TBAsociado1")]
	private System.Windows.Forms.TextBox _TBAsociado1;

	[AccessedThroughProperty("Label11")]
	private System.Windows.Forms.Label _Label11;

	[AccessedThroughProperty("STSPrincipal")]
	private StatusStrip _STSPrincipal;

	[AccessedThroughProperty("TSSLEstacionL")]
	private ToolStripStatusLabel _TSSLEstacionL;

	[AccessedThroughProperty("TSSLEstacion")]
	private ToolStripStatusLabel _TSSLEstacion;

	[AccessedThroughProperty("TSSLServidor")]
	private ToolStripStatusLabel _TSSLServidor;

	[AccessedThroughProperty("TSSLUsuarioL")]
	private ToolStripStatusLabel _TSSLUsuarioL;

	[AccessedThroughProperty("TSSLUsuario")]
	private ToolStripStatusLabel _TSSLUsuario;

	[AccessedThroughProperty("TSSLFechaL")]
	private ToolStripStatusLabel _TSSLFechaL;

	[AccessedThroughProperty("TSSLFecha")]
	private ToolStripStatusLabel _TSSLFecha;

	[AccessedThroughProperty("TSSLHoraL")]
	private ToolStripStatusLabel _TSSLHoraL;

	[AccessedThroughProperty("TSSLHora")]
	private ToolStripStatusLabel _TSSLHora;

	[AccessedThroughProperty("TSSLEstadoL")]
	private ToolStripStatusLabel _TSSLEstadoL;

	[AccessedThroughProperty("TSSLEstado")]
	private ToolStripStatusLabel _TSSLEstado;

	[AccessedThroughProperty("TSPB")]
	private ToolStripProgressBar _TSPB;

	[AccessedThroughProperty("RBSA")]
	private RadioButton _RBSA;

	[AccessedThroughProperty("RBSR")]
	private RadioButton _RBSR;

	[AccessedThroughProperty("RBSB")]
	private RadioButton _RBSB;

	[AccessedThroughProperty("CHControlable")]
	private System.Windows.Forms.CheckBox _CHControlable;

	[AccessedThroughProperty("CHRecepcionable")]
	private System.Windows.Forms.CheckBox _CHRecepcionable;

	[AccessedThroughProperty("TBAsociado2")]
	private System.Windows.Forms.TextBox _TBAsociado2;

	[AccessedThroughProperty("Label13")]
	private System.Windows.Forms.Label _Label13;

	[AccessedThroughProperty("TBFactor")]
	private System.Windows.Forms.TextBox _TBFactor;

	[AccessedThroughProperty("CHDesvalidable")]
	private System.Windows.Forms.CheckBox _CHDesvalidable;

	[AccessedThroughProperty("BGrupos")]
	private System.Windows.Forms.Button _BGrupos;

	[AccessedThroughProperty("RBExtendidoA")]
	private RadioButton _RBExtendidoA;

	[AccessedThroughProperty("LReplicas")]
	private System.Windows.Forms.Label _LReplicas;

	[AccessedThroughProperty("TBReplicas")]
	private System.Windows.Forms.TextBox _TBReplicas;

	[AccessedThroughProperty("RBComponentes")]
	private RadioButton _RBComponentes;

	[AccessedThroughProperty("Label15")]
	private System.Windows.Forms.Label _Label15;

	[AccessedThroughProperty("TBIndic")]
	private System.Windows.Forms.TextBox _TBIndic;

	[AccessedThroughProperty("BMenuP")]
	private System.Windows.Forms.Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("BCopiarDef")]
	private System.Windows.Forms.Button _BCopiarDef;

	[AccessedThroughProperty("BPegarDef")]
	private System.Windows.Forms.Button _BPegarDef;

	[AccessedThroughProperty("BRefresco")]
	private System.Windows.Forms.Button _BRefresco;

	[AccessedThroughProperty("TBGenericoS")]
	private System.Windows.Forms.TextBox _TBGenericoS;

	[AccessedThroughProperty("CHRep2")]
	private System.Windows.Forms.CheckBox _CHRep2;

	[AccessedThroughProperty("GBInforme")]
	private System.Windows.Forms.GroupBox _GBInforme;

	[AccessedThroughProperty("GroupBox1")]
	private System.Windows.Forms.GroupBox _GroupBox1;

	[AccessedThroughProperty("DGVInstancias")]
	private DataGridView _DGVInstancias;

	[AccessedThroughProperty("RBPieP")]
	private RadioButton _RBPieP;

	[AccessedThroughProperty("BAZ")]
	private System.Windows.Forms.Button _BAZ;

	[AccessedThroughProperty("BA")]
	private System.Windows.Forms.Button _BA;

	[AccessedThroughProperty("BB")]
	private System.Windows.Forms.Button _BB;

	[AccessedThroughProperty("BC")]
	private System.Windows.Forms.Button _BC;

	[AccessedThroughProperty("BD")]
	private System.Windows.Forms.Button _BD;

	[AccessedThroughProperty("BE")]
	private System.Windows.Forms.Button _BE;

	[AccessedThroughProperty("BF")]
	private System.Windows.Forms.Button _BF;

	[AccessedThroughProperty("BG")]
	private System.Windows.Forms.Button _BG;

	[AccessedThroughProperty("BH")]
	private System.Windows.Forms.Button _BH;

	[AccessedThroughProperty("BI")]
	private System.Windows.Forms.Button _BI;

	[AccessedThroughProperty("BJ")]
	private System.Windows.Forms.Button _BJ;

	[AccessedThroughProperty("BK")]
	private System.Windows.Forms.Button _BK;

	[AccessedThroughProperty("BL")]
	private System.Windows.Forms.Button _BL;

	[AccessedThroughProperty("BM")]
	private System.Windows.Forms.Button _BM;

	[AccessedThroughProperty("BN")]
	private System.Windows.Forms.Button _BN;

	[AccessedThroughProperty("BO")]
	private System.Windows.Forms.Button _BO;

	[AccessedThroughProperty("BP")]
	private System.Windows.Forms.Button _BP;

	[AccessedThroughProperty("BQ")]
	private System.Windows.Forms.Button _BQ;

	[AccessedThroughProperty("BR")]
	private System.Windows.Forms.Button _BR;

	[AccessedThroughProperty("BS")]
	private System.Windows.Forms.Button _BS;

	[AccessedThroughProperty("BT")]
	private System.Windows.Forms.Button _BT;

	[AccessedThroughProperty("BU")]
	private System.Windows.Forms.Button _BU;

	[AccessedThroughProperty("BV")]
	private System.Windows.Forms.Button _BV;

	[AccessedThroughProperty("BW")]
	private System.Windows.Forms.Button _BW;

	[AccessedThroughProperty("BX")]
	private System.Windows.Forms.Button _BX;

	[AccessedThroughProperty("BY")]
	private System.Windows.Forms.Button _BY;

	[AccessedThroughProperty("BZ")]
	private System.Windows.Forms.Button _BZ;

	[AccessedThroughProperty("B9")]
	private System.Windows.Forms.Button _B9;

	[AccessedThroughProperty("TBLetra")]
	private System.Windows.Forms.TextBox _TBLetra;

	[AccessedThroughProperty("CHUrgente")]
	private System.Windows.Forms.CheckBox _CHUrgente;

	[AccessedThroughProperty("CBPieP")]
	private ComboBox _CBPieP;

	[AccessedThroughProperty("CHDesg2")]
	private System.Windows.Forms.CheckBox _CHDesg2;

	[AccessedThroughProperty("CHAbs")]
	private System.Windows.Forms.CheckBox _CHAbs;

	[AccessedThroughProperty("CHRestEst")]
	private System.Windows.Forms.CheckBox _CHRestEst;

	[AccessedThroughProperty("CHRestImp")]
	private System.Windows.Forms.CheckBox _CHRestImp;

	[AccessedThroughProperty("GroupBox2")]
	private System.Windows.Forms.GroupBox _GroupBox2;

	[AccessedThroughProperty("CHRestRes")]
	private System.Windows.Forms.CheckBox _CHRestRes;

	[AccessedThroughProperty("CHL")]
	private System.Windows.Forms.CheckBox _CHL;

	[AccessedThroughProperty("CHEnt")]
	private System.Windows.Forms.CheckBox _CHEnt;

	[AccessedThroughProperty("Label5")]
	private System.Windows.Forms.Label _Label5;

	[AccessedThroughProperty("TBCupos")]
	private System.Windows.Forms.TextBox _TBCupos;

	[AccessedThroughProperty("Label10")]
	private System.Windows.Forms.Label _Label10;

	[AccessedThroughProperty("CBSubGrupo")]
	private ComboBox _CBSubGrupo;

	[AccessedThroughProperty("BSubGrupos")]
	private System.Windows.Forms.Button _BSubGrupos;

	[AccessedThroughProperty("DGVEstadistica")]
	private DataGridView _DGVEstadistica;

	[AccessedThroughProperty("Label16")]
	private System.Windows.Forms.Label _Label16;

	[AccessedThroughProperty("LBPrestaciones")]
	private System.Windows.Forms.ListBox _LBPrestaciones;

	[AccessedThroughProperty("BCero")]
	private System.Windows.Forms.Button _BCero;

	[AccessedThroughProperty("CHRestCor")]
	private System.Windows.Forms.CheckBox _CHRestCor;

	[AccessedThroughProperty("BPreasignar")]
	private System.Windows.Forms.Button _BPreasignar;

	[AccessedThroughProperty("BAsignar")]
	private System.Windows.Forms.Button _BAsignar;

	[AccessedThroughProperty("GBPreAsig")]
	private System.Windows.Forms.GroupBox _GBPreAsig;

	[AccessedThroughProperty("CHPDesvalidable")]
	private System.Windows.Forms.CheckBox _CHPDesvalidable;

	[AccessedThroughProperty("CHPRecepcionable")]
	private System.Windows.Forms.CheckBox _CHPRecepcionable;

	[AccessedThroughProperty("CHPControlable")]
	private System.Windows.Forms.CheckBox _CHPControlable;

	[AccessedThroughProperty("CHPRepetible")]
	private System.Windows.Forms.CheckBox _CHPRepetible;

	[AccessedThroughProperty("CHPDesglosable")]
	private System.Windows.Forms.CheckBox _CHPDesglosable;

	[AccessedThroughProperty("CHPDerivable")]
	private System.Windows.Forms.CheckBox _CHPDerivable;

	[AccessedThroughProperty("CHPValorizable")]
	private System.Windows.Forms.CheckBox _CHPValorizable;

	[AccessedThroughProperty("CHPRestringibleCorreoSN")]
	private System.Windows.Forms.CheckBox _CHPRestringibleCorreoSN;

	[AccessedThroughProperty("CHPRestringibleResultSN")]
	private System.Windows.Forms.CheckBox _CHPRestringibleResultSN;

	[AccessedThroughProperty("CHPRestringibleSelecSN")]
	private System.Windows.Forms.CheckBox _CHPRestringibleSelecSN;

	[AccessedThroughProperty("CHPRestringibleEstadSN")]
	private System.Windows.Forms.CheckBox _CHPRestringibleEstadSN;

	[AccessedThroughProperty("CHPRestringibleImprSN")]
	private System.Windows.Forms.CheckBox _CHPRestringibleImprSN;

	[AccessedThroughProperty("CHPRestringibleWebSN")]
	private System.Windows.Forms.CheckBox _CHPRestringibleWebSN;

	[AccessedThroughProperty("CHPUrgente")]
	private System.Windows.Forms.CheckBox _CHPUrgente;

	[AccessedThroughProperty("TBPInicial")]
	private System.Windows.Forms.TextBox _TBPInicial;

	[AccessedThroughProperty("CBPComunicable")]
	private ComboBox _CBPComunicable;

	[AccessedThroughProperty("CHPComunicable")]
	private System.Windows.Forms.CheckBox _CHPComunicable;

	[AccessedThroughProperty("CHPDiasAvisoSN")]
	private System.Windows.Forms.CheckBox _CHPDiasAvisoSN;

	[AccessedThroughProperty("TBPCupos")]
	private System.Windows.Forms.TextBox _TBPCupos;

	[AccessedThroughProperty("TBPFactor")]
	private System.Windows.Forms.TextBox _TBPFactor;

	[AccessedThroughProperty("TBPDiasAviso")]
	private System.Windows.Forms.TextBox _TBPDiasAviso;

	[AccessedThroughProperty("TBPPlazo")]
	private System.Windows.Forms.TextBox _TBPPlazo;

	[AccessedThroughProperty("TBPDiasEntrega")]
	private System.Windows.Forms.TextBox _TBPDiasEntrega;

	[AccessedThroughProperty("TBPIndicaciones")]
	private System.Windows.Forms.TextBox _TBPIndicaciones;

	[AccessedThroughProperty("CBPSubSeccion")]
	private ComboBox _CBPSubSeccion;

	[AccessedThroughProperty("CHPHabilitado")]
	private System.Windows.Forms.CheckBox _CHPHabilitado;

	[AccessedThroughProperty("CBPTMuestra")]
	private ComboBox _CBPTMuestra;

	[AccessedThroughProperty("CBPSubGrupo")]
	private ComboBox _CBPSubGrupo;

	[AccessedThroughProperty("CBPPiePropio")]
	private ComboBox _CBPPiePropio;

	[AccessedThroughProperty("RBPPiePropio")]
	private RadioButton _RBPPiePropio;

	[AccessedThroughProperty("RBPExtendidoA")]
	private RadioButton _RBPExtendidoA;

	[AccessedThroughProperty("RBPUnicoA")]
	private RadioButton _RBPUnicoA;

	[AccessedThroughProperty("RBPCualquieraA")]
	private RadioButton _RBPCualquieraA;

	[AccessedThroughProperty("RBPSeccionA")]
	private RadioButton _RBPSeccionA;

	[AccessedThroughProperty("CBPSeccion")]
	private ComboBox _CBPSeccion;

	[AccessedThroughProperty("CBPTipo")]
	private ComboBox _CBPTipo;

	[AccessedThroughProperty("CHPUrgenteSN")]
	private System.Windows.Forms.CheckBox _CHPUrgenteSN;

	[AccessedThroughProperty("CHPTipo")]
	private System.Windows.Forms.CheckBox _CHPTipo;

	[AccessedThroughProperty("CHPInicial")]
	private System.Windows.Forms.CheckBox _CHPInicial;

	[AccessedThroughProperty("CHPTMuestra")]
	private System.Windows.Forms.CheckBox _CHPTMuestra;

	[AccessedThroughProperty("CHPTipoTubo")]
	private System.Windows.Forms.CheckBox _CHPTipoTubo;

	[AccessedThroughProperty("CHPSubSeccion")]
	private System.Windows.Forms.CheckBox _CHPSubSeccion;

	[AccessedThroughProperty("CHPSeccion")]
	private System.Windows.Forms.CheckBox _CHPSeccion;

	[AccessedThroughProperty("CHPIndicaciones")]
	private System.Windows.Forms.CheckBox _CHPIndicaciones;

	[AccessedThroughProperty("CHPPlazo")]
	private System.Windows.Forms.CheckBox _CHPPlazo;

	[AccessedThroughProperty("CHPDiasAviso")]
	private System.Windows.Forms.CheckBox _CHPDiasAviso;

	[AccessedThroughProperty("CHPDiasEntregaSN")]
	private System.Windows.Forms.CheckBox _CHPDiasEntregaSN;

	[AccessedThroughProperty("CHPDiasEntrega")]
	private System.Windows.Forms.CheckBox _CHPDiasEntrega;

	[AccessedThroughProperty("CHPInforme")]
	private System.Windows.Forms.CheckBox _CHPInforme;

	[AccessedThroughProperty("CHPSubGrupo")]
	private System.Windows.Forms.CheckBox _CHPSubGrupo;

	[AccessedThroughProperty("CHPCupos")]
	private System.Windows.Forms.CheckBox _CHPCupos;

	[AccessedThroughProperty("CHPFactor")]
	private System.Windows.Forms.CheckBox _CHPFactor;

	[AccessedThroughProperty("CHPRestringible")]
	private System.Windows.Forms.CheckBox _CHPRestringible;

	[AccessedThroughProperty("CHComunicableSN")]
	private System.Windows.Forms.CheckBox _CHComunicableSN;

	[AccessedThroughProperty("CHPDesglosableSN")]
	private System.Windows.Forms.CheckBox _CHPDesglosableSN;

	[AccessedThroughProperty("CHPDesglosableDualSN")]
	private System.Windows.Forms.CheckBox _CHPDesglosableDualSN;

	[AccessedThroughProperty("CHPDerivableSN")]
	private System.Windows.Forms.CheckBox _CHPDerivableSN;

	[AccessedThroughProperty("CHPValorizableSN")]
	private System.Windows.Forms.CheckBox _CHPValorizableSN;

	[AccessedThroughProperty("CHPHabilitadoSN")]
	private System.Windows.Forms.CheckBox _CHPHabilitadoSN;

	[AccessedThroughProperty("CHPDesvalidableSN")]
	private System.Windows.Forms.CheckBox _CHPDesvalidableSN;

	[AccessedThroughProperty("CHPRecepcionableSN")]
	private System.Windows.Forms.CheckBox _CHPRecepcionableSN;

	[AccessedThroughProperty("CHPControlableSN")]
	private System.Windows.Forms.CheckBox _CHPControlableSN;

	[AccessedThroughProperty("CHPRepetibleDualSN")]
	private System.Windows.Forms.CheckBox _CHPRepetibleDualSN;

	[AccessedThroughProperty("CHPRepetibleSN")]
	private System.Windows.Forms.CheckBox _CHPRepetibleSN;

	[AccessedThroughProperty("Label20")]
	private System.Windows.Forms.Label _Label20;

	[AccessedThroughProperty("Label19")]
	private System.Windows.Forms.Label _Label19;

	[AccessedThroughProperty("Label18")]
	private System.Windows.Forms.Label _Label18;

	[AccessedThroughProperty("Label17")]
	private System.Windows.Forms.Label _Label17;

	[AccessedThroughProperty("CBPTipoTubo")]
	private ComboBox _CBPTipoTubo;

	[AccessedThroughProperty("BPrioridades")]
	private System.Windows.Forms.Button _BPrioridades;

	[AccessedThroughProperty("BSimiles")]
	private System.Windows.Forms.Button _BSimiles;

	[AccessedThroughProperty("CHRestWeb2")]
	private System.Windows.Forms.CheckBox _CHRestWeb2;

	[AccessedThroughProperty("CHL2")]
	private System.Windows.Forms.CheckBox _CHL2;

	[AccessedThroughProperty("Label22")]
	private System.Windows.Forms.Label _Label22;

	[AccessedThroughProperty("Label21")]
	private System.Windows.Forms.Label _Label21;

	[AccessedThroughProperty("TBRango")]
	private System.Windows.Forms.TextBox _TBRango;

	[AccessedThroughProperty("CHSoloVal")]
	private System.Windows.Forms.CheckBox _CHSoloVal;

	[AccessedThroughProperty("BEnviar")]
	private System.Windows.Forms.Button _BEnviar;

	[AccessedThroughProperty("RBSw")]
	private RadioButton _RBSw;

	[AccessedThroughProperty("RBFtp")]
	private RadioButton _RBFtp;

	[AccessedThroughProperty("BEstructuras")]
	private System.Windows.Forms.Button _BEstructuras;

	[AccessedThroughProperty("TBSeleccion")]
	private System.Windows.Forms.TextBox _TBSeleccion;

	[AccessedThroughProperty("LSeleccion")]
	private System.Windows.Forms.Label _LSeleccion;

	[AccessedThroughProperty("CBSeleccion")]
	private ComboBox _CBSeleccion;

	[AccessedThroughProperty("CHT")]
	private System.Windows.Forms.CheckBox _CHT;

	[AccessedThroughProperty("RBBd")]
	private RadioButton _RBBd;

	[AccessedThroughProperty("CHCat")]
	private System.Windows.Forms.CheckBox _CHCat;

	[AccessedThroughProperty("CHEst")]
	private System.Windows.Forms.CheckBox _CHEst;

	private string servidorweb;

	private string servidorweb0;

	private string servidorwebD;

	private string servidorlab;

	private string perfil;

	private string sel;

	private string codigo;

	private string ipftp;

	private string subdominioftp;

	private string usuarioftp;

	private string claveftp;

	private string subdominiowl;

	private string idweb;

	private string interaccion;

	public int fila;

	public int red;

	private bool proceso;

	private bool nuevo;

	private bool ventana;

	private bool admin;

	private bool soporte;

	private bool volumen;

	private bool dual;

	private bool pre;

	private DateTime finicio;

	private string[] mem;

	private const int indiceres = 16;

	internal virtual System.Windows.Forms.GroupBox GBSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBSeleccion = value;
		}
	}

	internal virtual RadioButton RBSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSeccion = value;
		}
	}

	internal virtual RadioButton RBTodos
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBTodos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBTodos = value;
		}
	}

	internal virtual ComboBox CBSeccionS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeccionS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBSeccionS != null)
			{
				_CBSeccionS.SelectedValueChanged -= CBElemento2_SelectedValueChanged;
			}
			_CBSeccionS = value;
			if (_CBSeccionS != null)
			{
				_CBSeccionS.SelectedValueChanged += CBElemento2_SelectedValueChanged;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBDefinicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBDefinicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBDefinicion = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label3 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label1 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestWeb
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestWeb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestWeb = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHValorizable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHValorizable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHValorizable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestSel
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestSel;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestSel = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHHabilitado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHabilitado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHHabilitado = value;
		}
	}

	internal virtual System.Windows.Forms.Label LSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSec = value;
		}
	}

	internal virtual System.Windows.Forms.Label LGener
	{
		[DebuggerNonUserCode]
		get
		{
			return _LGener;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LGener = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label7 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label6 = value;
		}
	}

	internal virtual RadioButton RBRestringidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBRestringidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBRestringidos = value;
		}
	}

	internal virtual RadioButton RBValorizados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBValorizados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBValorizados = value;
		}
	}

	internal virtual RadioButton RBDerivados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBDerivados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBDerivados = value;
		}
	}

	internal virtual RadioButton RBHabilitados
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBHabilitados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBHabilitados = value;
		}
	}

	internal virtual RadioButton RBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBCodigo = value;
		}
	}

	internal virtual ComboBox CBSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBGenerico
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBGenerico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBGenerico = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSigla
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSigla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSigla = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNombre = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCodigo = value;
		}
	}

	internal virtual ComboBox CBCategoria
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCategoria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBCategoria = value;
		}
	}

	internal virtual System.Windows.Forms.Label LCateg
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCateg;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCateg = value;
		}
	}

	internal virtual ComboBox CBSubSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSubSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSubSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.Label LSubSec
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSubSec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSubSec = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHDesglosable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDesglosable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDesglosable = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBAviso
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAviso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAviso = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBEntrega
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEntrega;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBEntrega = value;
		}
	}

	internal virtual ComboBox CBCategoriaS
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCategoriaS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBCategoriaS != null)
			{
				_CBCategoriaS.SelectedValueChanged -= CBElemento4_SelectedValueChanged;
			}
			_CBCategoriaS = value;
			if (_CBCategoriaS != null)
			{
				_CBCategoriaS.SelectedValueChanged += CBElemento4_SelectedValueChanged;
			}
		}
	}

	internal virtual RadioButton RBCategoria
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBCategoria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBCategoria = value;
		}
	}

	internal virtual RadioButton RBGenerico
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBGenerico;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBGenerico = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCodigoS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCodigoS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCodigoS != null)
			{
				_TBCodigoS.TextChanged -= TBCodigoS_TextChanged;
			}
			_TBCodigoS = value;
			if (_TBCodigoS != null)
			{
				_TBCodigoS.TextChanged += TBCodigoS_TextChanged;
			}
		}
	}

	internal virtual RadioButton RBDesglosables
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBDesglosables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBDesglosables = value;
		}
	}

	internal virtual System.Windows.Forms.Button BInforme
	{
		[DebuggerNonUserCode]
		get
		{
			return _BInforme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BInforme != null)
			{
				_BInforme.Click -= BInforme_Click;
			}
			_BInforme = value;
			if (_BInforme != null)
			{
				_BInforme.Click += BInforme_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAplicar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAplicar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAplicar != null)
			{
				_BAplicar.Click -= BAplicar_Click;
			}
			_BAplicar = value;
			if (_BAplicar != null)
			{
				_BAplicar.Click += BAplicar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BListar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BListar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BListar != null)
			{
				_BListar.Click -= BListar_Click;
			}
			_BListar = value;
			if (_BListar != null)
			{
				_BListar.Click += BListar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BImportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BImportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BImportar != null)
			{
				_BImportar.Click -= BImportar_Click;
			}
			_BImportar = value;
			if (_BImportar != null)
			{
				_BImportar.Click += BImportar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCrear
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCrear;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCrear != null)
			{
				_BCrear.Click -= BCrear_Click;
			}
			_BCrear = value;
			if (_BCrear != null)
			{
				_BCrear.Click += BCrear_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BModificar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificar != null)
			{
				_BModificar.Click -= BModificar_Click;
			}
			_BModificar = value;
			if (_BModificar != null)
			{
				_BModificar.Click += BModificar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BEliminar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEliminar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEliminar != null)
			{
				_BEliminar.MouseDown -= BEliminar_MouseDown;
				_BEliminar.Click -= BEliminar_Click;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.MouseDown += BEliminar_MouseDown;
				_BEliminar.Click += BEliminar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAceptar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptar != null)
			{
				_BAceptar.Click -= BAceptar_Click;
			}
			_BAceptar = value;
			if (_BAceptar != null)
			{
				_BAceptar.Click += BAceptar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCancelar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelar != null)
			{
				_BCancelar.Click -= BCancelar_Click;
			}
			_BCancelar = value;
			if (_BCancelar != null)
			{
				_BCancelar.Click += BCancelar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BIngreso
	{
		[DebuggerNonUserCode]
		get
		{
			return _BIngreso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BIngreso != null)
			{
				_BIngreso.Click -= BIngreso_Click;
			}
			_BIngreso = value;
			if (_BIngreso != null)
			{
				_BIngreso.Click += BIngreso_Click;
			}
		}
	}

	internal virtual ComboBox CBAdjunto
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBAdjunto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBAdjunto = value;
		}
	}

	internal virtual System.Windows.Forms.Label LAdjunto
	{
		[DebuggerNonUserCode]
		get
		{
			return _LAdjunto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LAdjunto = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCategoria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCategoria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCategoria = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSubSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSubSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBAdjunto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAdjunto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAdjunto = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBNombreS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBNombreS != null)
			{
				_TBNombreS.TextChanged -= TBNombreS_TextChanged;
			}
			_TBNombreS = value;
			if (_TBNombreS != null)
			{
				_TBNombreS.TextChanged += TBNombreS_TextChanged;
			}
		}
	}

	internal virtual RadioButton RBNombre
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNombre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNombre = value;
		}
	}

	internal virtual System.Windows.Forms.Button BExportar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BExportar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BExportar != null)
			{
				_BExportar.Click -= BExportar_Click;
			}
			_BExportar = value;
			if (_BExportar != null)
			{
				_BExportar.Click += BExportar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBVarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBVarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBVarios = value;
		}
	}

	internal virtual RadioButton RBSeccionA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSeccionA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSeccionA = value;
		}
	}

	internal virtual RadioButton RBUnicoA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBUnicoA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBUnicoA = value;
		}
	}

	internal virtual RadioButton RBCualquieraA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBCualquieraA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBCualquieraA = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label14 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCompacto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCompacto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCompacto = value;
		}
	}

	internal virtual MenuStrip MSPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _MSPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_MSPrincipal = value;
		}
	}

	internal virtual ToolStripMenuItem TSMISesion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISesion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMISesion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIInicio
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIInicio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIInicio = value;
		}
	}

	internal virtual ToolStripMenuItem TSMICierre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICierre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICierre != null)
			{
				_TSMICierre.Click -= TSMICierre_Click;
			}
			_TSMICierre = value;
			if (_TSMICierre != null)
			{
				_TSMICierre.Click += TSMICierre_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMISalida
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISalida;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMISalida != null)
			{
				_TSMISalida.Click -= TSMISalida_Click;
			}
			_TSMISalida = value;
			if (_TSMISalida != null)
			{
				_TSMISalida.Click += TSMISalida_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPre
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPre;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPre = value;
		}
	}

	internal virtual ToolStripMenuItem TSMICitaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICitaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICitaciones != null)
			{
				_TSMICitaciones.Click -= TSMICitaciones_Click;
			}
			_TSMICitaciones = value;
			if (_TSMICitaciones != null)
			{
				_TSMICitaciones.Click += TSMICitaciones_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICotizaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICotizaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICotizaciones != null)
			{
				_TSMICotizaciones.Click -= TSMICotizaciones_Click;
			}
			_TSMICotizaciones = value;
			if (_TSMICotizaciones != null)
			{
				_TSMICotizaciones.Click += TSMICotizaciones_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRutina
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRutina;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIRutina = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIToma
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIToma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIToma != null)
			{
				_TSMIToma.Click -= TSMIToma_Click;
			}
			_TSMIToma = value;
			if (_TSMIToma != null)
			{
				_TSMIToma.Click += TSMIToma_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRecepcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRecepcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRecepcion != null)
			{
				_TSMIRecepcion.Click -= TSMIRecepcion_Click;
			}
			_TSMIRecepcion = value;
			if (_TSMIRecepcion != null)
			{
				_TSMIRecepcion.Click += TSMIRecepcion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIAtencion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAtencion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAtencion != null)
			{
				_TSMIAtencion.Click -= TSMIAtencion_Click;
			}
			_TSMIAtencion = value;
			if (_TSMIAtencion != null)
			{
				_TSMIAtencion.Click += TSMIAtencion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIFlujo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFlujo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIFlujo = value;
		}
	}

	internal virtual ToolStripMenuItem TSMITransferencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMITransferencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMITransferencias != null)
			{
				_TSMITransferencias.Click -= TSMITransferencias_Click;
			}
			_TSMITransferencias = value;
			if (_TSMITransferencias != null)
			{
				_TSMITransferencias.Click += TSMITransferencias_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRespaldos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRespaldos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRespaldos != null)
			{
				_TSMIRespaldos.Click -= TSMIRespaldos_Click;
			}
			_TSMIRespaldos = value;
			if (_TSMIRespaldos != null)
			{
				_TSMIRespaldos.Click += TSMIRespaldos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEstadistica
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEstadistica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIEstadistica = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIGeneral
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIGeneral;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIGeneral != null)
			{
				_TSMIGeneral.Click -= TSMIGeneral_Click;
			}
			_TSMIGeneral = value;
			if (_TSMIGeneral != null)
			{
				_TSMIGeneral.Click += TSMIGeneral_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIValorizada
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIValorizada;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIValorizada != null)
			{
				_TSMIValorizada.Click -= TSMIValorizada_Click;
			}
			_TSMIValorizada = value;
			if (_TSMIValorizada != null)
			{
				_TSMIValorizada.Click += TSMIValorizada_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICalidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICalidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICalidad != null)
			{
				_TSMICalidad.Click -= TSMICalidad_Click;
			}
			_TSMICalidad = value;
			if (_TSMICalidad != null)
			{
				_TSMICalidad.Click += TSMICalidad_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIParametrizacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIParametrizacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIParametrizacion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMISistema
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMISistema;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMISistema = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIGlobal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIGlobal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIGlobal != null)
			{
				_TSMIGlobal.Click -= TSMIGlobal_Click;
			}
			_TSMIGlobal = value;
			if (_TSMIGlobal != null)
			{
				_TSMIGlobal.Click += TSMIGlobal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMILocal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMILocal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMILocal != null)
			{
				_TSMILocal.Click -= TSMILocal_Click;
			}
			_TSMILocal = value;
			if (_TSMILocal != null)
			{
				_TSMILocal.Click += TSMILocal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIFormatos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFormatos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIFormatos = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIFormatosInf
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIFormatosInf;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIFormatosInf != null)
			{
				_TSMIFormatosInf.Click -= TSMIFormatosInf_Click;
			}
			_TSMIFormatosInf = value;
			if (_TSMIFormatosInf != null)
			{
				_TSMIFormatosInf.Click += TSMIFormatosInf_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPlanillas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPlanillas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPlanillas != null)
			{
				_TSMIPlanillas.Click -= TSMIPlanillas_Click;
			}
			_TSMIPlanillas = value;
			if (_TSMIPlanillas != null)
			{
				_TSMIPlanillas.Click += TSMIPlanillas_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRecibos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRecibos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRecibos != null)
			{
				_TSMIRecibos.Click -= TSMIRecibos_Click;
			}
			_TSMIRecibos = value;
			if (_TSMIRecibos != null)
			{
				_TSMIRecibos.Click += TSMIRecibos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIEtiquetas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEtiquetas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIEtiquetas != null)
			{
				_TSMIEtiquetas.Click -= TSMIEtiquetas_Click;
			}
			_TSMIEtiquetas = value;
			if (_TSMIEtiquetas != null)
			{
				_TSMIEtiquetas.Click += TSMIEtiquetas_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIDefiniciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIDefiniciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIDefiniciones = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIBasicos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIBasicos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIBasicos != null)
			{
				_TSMIBasicos.Click -= TSMIBasicos_Click;
			}
			_TSMIBasicos = value;
			if (_TSMIBasicos != null)
			{
				_TSMIBasicos.Click += TSMIBasicos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIAdicionales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAdicionales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click -= TSMIAdicionales_Click;
			}
			_TSMIAdicionales = value;
			if (_TSMIAdicionales != null)
			{
				_TSMIAdicionales.Click += TSMIAdicionales_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConstituyentes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConstituyentes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIConstituyentes != null)
			{
				_TSMIConstituyentes.Click -= TSMIConstituyentes_Click;
			}
			_TSMIConstituyentes = value;
			if (_TSMIConstituyentes != null)
			{
				_TSMIConstituyentes.Click += TSMIConstituyentes_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMICostos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMICostos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMICostos != null)
			{
				_TSMICostos.Click -= TSMICostos_Click;
			}
			_TSMICostos = value;
			if (_TSMICostos != null)
			{
				_TSMICostos.Click += TSMICostos_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPredefinidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPredefinidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPredefinidos = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIPrestaciones = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestacionesDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestacionesDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPrestacionesDef != null)
			{
				_TSMIPrestacionesDef.Click -= TSMIPrestacionesDef_Click;
			}
			_TSMIPrestacionesDef = value;
			if (_TSMIPrestacionesDef != null)
			{
				_TSMIPrestacionesDef.Click += TSMIPrestacionesDef_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPrestacionesVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPrestacionesVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPrestacionesVal != null)
			{
				_TSMIPrestacionesVal.Click -= TSMIPrestacionesVal_Click;
			}
			_TSMIPrestacionesVal = value;
			if (_TSMIPrestacionesVal != null)
			{
				_TSMIPrestacionesVal.Click += TSMIPrestacionesVal_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIConexion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConexion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSMIConexion = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIAyuda
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIAyuda;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIAyuda != null)
			{
				_TSMIAyuda.Click -= TSMIAyuda_Click;
			}
			_TSMIAyuda = value;
			if (_TSMIAyuda != null)
			{
				_TSMIAyuda.Click += TSMIAyuda_Click;
			}
		}
	}

	internal virtual Timer Timer
	{
		[DebuggerNonUserCode]
		get
		{
			return _Timer;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Timer != null)
			{
				_Timer.Tick -= Timer_Tick;
			}
			_Timer = value;
			if (_Timer != null)
			{
				_Timer.Tick += Timer_Tick;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIUsuarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIUsuarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click -= TSMIUsuarios_Click_1;
			}
			_TSMIUsuarios = value;
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click += TSMIUsuarios_Click_1;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIPacientes
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIPacientes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIPacientes != null)
			{
				_TSMIPacientes.Click -= TSMIPacientes_Click;
			}
			_TSMIPacientes = value;
			if (_TSMIPacientes != null)
			{
				_TSMIPacientes.Click += TSMIPacientes_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBMuestra = value;
		}
	}

	internal virtual ComboBox CBMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBMuestra = value;
		}
	}

	internal virtual System.Windows.Forms.Label LMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _LMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LMuestra = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIIntercambios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIIntercambios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIIntercambios != null)
			{
				_TSMIIntercambios.Click -= TSMIIntercambios_Click;
			}
			_TSMIIntercambios = value;
			if (_TSMIIntercambios != null)
			{
				_TSMIIntercambios.Click += TSMIIntercambios_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label4 = value;
		}
	}

	internal virtual System.Windows.Forms.Label LRegistros
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRegistros;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRegistros = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIRefresco
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRefresco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRefresco != null)
			{
				_TSMIRefresco.Click -= TSMIRefresco_Click;
			}
			_TSMIRefresco = value;
			if (_TSMIRefresco != null)
			{
				_TSMIRefresco.Click += TSMIRefresco_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BPlanilla
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPlanilla;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPlanilla != null)
			{
				_BPlanilla.Click -= BPlanilla_Click;
			}
			_BPlanilla = value;
			if (_BPlanilla != null)
			{
				_BPlanilla.Click += BPlanilla_Click;
			}
		}
	}

	internal virtual DataGridView DGVExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVExamenes != null)
			{
				_DGVExamenes.KeyPress -= DGVExamenes_KeyPress;
				_DGVExamenes.CurrentCellChanged -= DGVExamenes_CurrentCellChanged;
				_DGVExamenes.ColumnHeaderMouseClick -= DGVExamenes_ColumnHeaderMouseClick;
			}
			_DGVExamenes = value;
			if (_DGVExamenes != null)
			{
				_DGVExamenes.KeyPress += DGVExamenes_KeyPress;
				_DGVExamenes.CurrentCellChanged += DGVExamenes_CurrentCellChanged;
				_DGVExamenes.ColumnHeaderMouseClick += DGVExamenes_ColumnHeaderMouseClick;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHComunicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHComunicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHComunicable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHC
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHC = value;
		}
	}

	internal virtual System.Windows.Forms.Button BRecopilar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecopilar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecopilar != null)
			{
				_BRecopilar.Click -= BRecopilar_Click;
			}
			_BRecopilar = value;
			if (_BRecopilar != null)
			{
				_BRecopilar.Click += BRecopilar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHAfb
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAfb;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAfb = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIEspecifica
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIEspecifica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIEspecifica != null)
			{
				_TSMIEspecifica.Click -= TSMIEspecifica_Click;
			}
			_TSMIEspecifica = value;
			if (_TSMIEspecifica != null)
			{
				_TSMIEspecifica.Click += TSMIEspecifica_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPrior
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPrior;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPrior = value;
		}
	}

	internal virtual ComboBox CBGrupo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBGrupo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBGrupo = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPlazo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPlazo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPlazo = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label9 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBElementos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElementos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElementos = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBParametros
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBParametros;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBParametros = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label8 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label12 = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBEP
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBEP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBEP = value;
		}
	}

	internal virtual RadioButton RBSC
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSC = value;
		}
	}

	internal virtual RadioButton RBSP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSP = value;
		}
	}

	internal virtual RadioButton RBSI
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSI = value;
		}
	}

	internal virtual RadioButton RBComunicables
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBComunicables;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBComunicables = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBTipo = value;
		}
	}

	internal virtual ComboBox CBTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipo != null)
			{
				_CBTipo.SelectedValueChanged -= CBTipo_SelectedValueChanged;
			}
			_CBTipo = value;
			if (_CBTipo != null)
			{
				_CBTipo.SelectedValueChanged += CBTipo_SelectedValueChanged;
			}
		}
	}

	internal virtual RadioButton RBNoHab
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNoHab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNoHab = value;
		}
	}

	internal virtual RadioButton RBNoCom
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBNoCom;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBNoCom = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRepetible
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRepetible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRepetible = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHDerivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDerivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDerivable = value;
		}
	}

	internal virtual ToolStripMenuItem TSMIConfiguracion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIConfiguracion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIConfiguracion != null)
			{
				_TSMIConfiguracion.Click -= TSMIConfiguracion_Click;
			}
			_TSMIConfiguracion = value;
			if (_TSMIConfiguracion != null)
			{
				_TSMIConfiguracion.Click += TSMIConfiguracion_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIRegistro
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIRegistro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIRegistro != null)
			{
				_TSMIRegistro.Click -= TSMIRegistro_Click;
			}
			_TSMIRegistro = value;
			if (_TSMIRegistro != null)
			{
				_TSMIRegistro.Click += TSMIRegistro_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBAsociado1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAsociado1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAsociado1 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label11 = value;
		}
	}

	internal virtual StatusStrip STSPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _STSPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_STSPrincipal = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstacionL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstacionL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstacionL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstacion = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLServidor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLServidor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLServidor = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLUsuarioL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLUsuarioL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLUsuarioL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLUsuario
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLUsuario;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLUsuario = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLFechaL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLFechaL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLFechaL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLFecha
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLFecha;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLFecha = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLHoraL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLHoraL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLHoraL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLHora
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLHora;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLHora = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstadoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstadoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstadoL = value;
		}
	}

	internal virtual ToolStripStatusLabel TSSLEstado
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSSLEstado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSSLEstado = value;
		}
	}

	internal virtual ToolStripProgressBar TSPB
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSPB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TSPB = value;
		}
	}

	internal virtual RadioButton RBSA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSA = value;
		}
	}

	internal virtual RadioButton RBSR
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSR = value;
		}
	}

	internal virtual RadioButton RBSB
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSB = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHControlable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHControlable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHControlable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRecepcionable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRecepcionable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRecepcionable = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBAsociado2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAsociado2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAsociado2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label13 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBFactor = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHDesvalidable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDesvalidable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDesvalidable = value;
		}
	}

	internal virtual System.Windows.Forms.Button BGrupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BGrupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BGrupos != null)
			{
				_BGrupos.Click -= BGrupos_Click;
			}
			_BGrupos = value;
			if (_BGrupos != null)
			{
				_BGrupos.Click += BGrupos_Click;
			}
		}
	}

	internal virtual RadioButton RBExtendidoA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBExtendidoA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBExtendidoA = value;
		}
	}

	internal virtual System.Windows.Forms.Label LReplicas
	{
		[DebuggerNonUserCode]
		get
		{
			return _LReplicas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LReplicas = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBReplicas
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBReplicas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBReplicas = value;
		}
	}

	internal virtual RadioButton RBComponentes
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBComponentes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBComponentes = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label15 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBIndic
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBIndic;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBIndic = value;
		}
	}

	internal virtual System.Windows.Forms.Button BMenuP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMenuP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMenuP != null)
			{
				_BMenuP.Click -= BMenuP_Click;
			}
			_BMenuP = value;
			if (_BMenuP != null)
			{
				_BMenuP.Click += BMenuP_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIComplementarios
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIComplementarios;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click -= TSMIComplementarios_Click;
			}
			_TSMIComplementarios = value;
			if (_TSMIComplementarios != null)
			{
				_TSMIComplementarios.Click += TSMIComplementarios_Click;
			}
		}
	}

	internal virtual ToolStripMenuItem TSMIListados
	{
		[DebuggerNonUserCode]
		get
		{
			return _TSMIListados;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TSMIListados != null)
			{
				_TSMIListados.Click -= TSMIListados_Click;
			}
			_TSMIListados = value;
			if (_TSMIListados != null)
			{
				_TSMIListados.Click += TSMIListados_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCopiarDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCopiarDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCopiarDef != null)
			{
				_BCopiarDef.Click -= BCopiarDef_Click;
			}
			_BCopiarDef = value;
			if (_BCopiarDef != null)
			{
				_BCopiarDef.Click += BCopiarDef_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BPegarDef
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPegarDef;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPegarDef != null)
			{
				_BPegarDef.Click -= BPegarDef_Click;
			}
			_BPegarDef = value;
			if (_BPegarDef != null)
			{
				_BPegarDef.Click += BPegarDef_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BRefresco
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRefresco;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRefresco != null)
			{
				_BRefresco.Click -= BRefresco_Click;
			}
			_BRefresco = value;
			if (_BRefresco != null)
			{
				_BRefresco.Click += BRefresco_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBGenericoS
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBGenericoS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBGenericoS = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRep2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRep2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRep2 = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBInforme
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBInforme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBInforme = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox1 = value;
		}
	}

	internal virtual DataGridView DGVInstancias
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVInstancias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_DGVInstancias = value;
		}
	}

	internal virtual RadioButton RBPieP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPieP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPieP = value;
		}
	}

	internal virtual System.Windows.Forms.Button BAZ
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAZ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAZ != null)
			{
				_BAZ.Click -= BAZ_Click;
			}
			_BAZ = value;
			if (_BAZ != null)
			{
				_BAZ.Click += BAZ_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BA
	{
		[DebuggerNonUserCode]
		get
		{
			return _BA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BA != null)
			{
				_BA.Click -= BA_Click;
			}
			_BA = value;
			if (_BA != null)
			{
				_BA.Click += BA_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BB
	{
		[DebuggerNonUserCode]
		get
		{
			return _BB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BB != null)
			{
				_BB.Click -= BB_Click;
			}
			_BB = value;
			if (_BB != null)
			{
				_BB.Click += BB_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BC
	{
		[DebuggerNonUserCode]
		get
		{
			return _BC;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BC != null)
			{
				_BC.Click -= BC_Click;
			}
			_BC = value;
			if (_BC != null)
			{
				_BC.Click += BC_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BD
	{
		[DebuggerNonUserCode]
		get
		{
			return _BD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BD != null)
			{
				_BD.Click -= BD_Click;
			}
			_BD = value;
			if (_BD != null)
			{
				_BD.Click += BD_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BE != null)
			{
				_BE.Click -= BE_Click;
			}
			_BE = value;
			if (_BE != null)
			{
				_BE.Click += BE_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BF
	{
		[DebuggerNonUserCode]
		get
		{
			return _BF;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BF != null)
			{
				_BF.Click -= BF_Click;
			}
			_BF = value;
			if (_BF != null)
			{
				_BF.Click += BF_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BG
	{
		[DebuggerNonUserCode]
		get
		{
			return _BG;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BG != null)
			{
				_BG.Click -= BG_Click;
			}
			_BG = value;
			if (_BG != null)
			{
				_BG.Click += BG_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BH
	{
		[DebuggerNonUserCode]
		get
		{
			return _BH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BH != null)
			{
				_BH.Click -= BH_Click;
			}
			_BH = value;
			if (_BH != null)
			{
				_BH.Click += BH_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BI != null)
			{
				_BI.Click -= BI_Click;
			}
			_BI = value;
			if (_BI != null)
			{
				_BI.Click += BI_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BJ
	{
		[DebuggerNonUserCode]
		get
		{
			return _BJ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BJ != null)
			{
				_BJ.Click -= BJ_Click;
			}
			_BJ = value;
			if (_BJ != null)
			{
				_BJ.Click += BJ_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BK
	{
		[DebuggerNonUserCode]
		get
		{
			return _BK;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BK != null)
			{
				_BK.Click -= BK_Click;
			}
			_BK = value;
			if (_BK != null)
			{
				_BK.Click += BK_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BL
	{
		[DebuggerNonUserCode]
		get
		{
			return _BL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BL != null)
			{
				_BL.Click -= BL_Click;
			}
			_BL = value;
			if (_BL != null)
			{
				_BL.Click += BL_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BM
	{
		[DebuggerNonUserCode]
		get
		{
			return _BM;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BM != null)
			{
				_BM.Click -= BM_Click;
			}
			_BM = value;
			if (_BM != null)
			{
				_BM.Click += BM_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BN
	{
		[DebuggerNonUserCode]
		get
		{
			return _BN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BN != null)
			{
				_BN.Click -= BN_Click;
			}
			_BN = value;
			if (_BN != null)
			{
				_BN.Click += BN_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BO
	{
		[DebuggerNonUserCode]
		get
		{
			return _BO;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BO != null)
			{
				_BO.Click -= BO_Click;
			}
			_BO = value;
			if (_BO != null)
			{
				_BO.Click += BO_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BP != null)
			{
				_BP.Click -= BP_Click;
			}
			_BP = value;
			if (_BP != null)
			{
				_BP.Click += BP_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BQ
	{
		[DebuggerNonUserCode]
		get
		{
			return _BQ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BQ != null)
			{
				_BQ.Click -= BQ_Click;
			}
			_BQ = value;
			if (_BQ != null)
			{
				_BQ.Click += BQ_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BR
	{
		[DebuggerNonUserCode]
		get
		{
			return _BR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BR != null)
			{
				_BR.Click -= BR_Click;
			}
			_BR = value;
			if (_BR != null)
			{
				_BR.Click += BR_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BS
	{
		[DebuggerNonUserCode]
		get
		{
			return _BS;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BS != null)
			{
				_BS.Click -= BS_Click;
			}
			_BS = value;
			if (_BS != null)
			{
				_BS.Click += BS_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BT
	{
		[DebuggerNonUserCode]
		get
		{
			return _BT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BT != null)
			{
				_BT.Click -= BT_Click;
			}
			_BT = value;
			if (_BT != null)
			{
				_BT.Click += BT_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BU
	{
		[DebuggerNonUserCode]
		get
		{
			return _BU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BU != null)
			{
				_BU.Click -= BU_Click;
			}
			_BU = value;
			if (_BU != null)
			{
				_BU.Click += BU_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BV
	{
		[DebuggerNonUserCode]
		get
		{
			return _BV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BV != null)
			{
				_BV.Click -= BV_Click;
			}
			_BV = value;
			if (_BV != null)
			{
				_BV.Click += BV_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BW
	{
		[DebuggerNonUserCode]
		get
		{
			return _BW;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BW != null)
			{
				_BW.Click -= BW_Click;
			}
			_BW = value;
			if (_BW != null)
			{
				_BW.Click += BW_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BX
	{
		[DebuggerNonUserCode]
		get
		{
			return _BX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BX != null)
			{
				_BX.Click -= BX_Click;
			}
			_BX = value;
			if (_BX != null)
			{
				_BX.Click += BX_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BY
	{
		[DebuggerNonUserCode]
		get
		{
			return _BY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BY != null)
			{
				_BY.Click -= BY_Click;
			}
			_BY = value;
			if (_BY != null)
			{
				_BY.Click += BY_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BZ
	{
		[DebuggerNonUserCode]
		get
		{
			return _BZ;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BZ != null)
			{
				_BZ.Click -= BZ_Click;
			}
			_BZ = value;
			if (_BZ != null)
			{
				_BZ.Click += BZ_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button B9
	{
		[DebuggerNonUserCode]
		get
		{
			return _B9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_B9 != null)
			{
				_B9.Click -= B9_Click;
			}
			_B9 = value;
			if (_B9 != null)
			{
				_B9.Click += B9_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBLetra
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBLetra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBLetra = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHUrgente
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHUrgente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHUrgente = value;
		}
	}

	internal virtual ComboBox CBPieP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPieP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPieP = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHDesg2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDesg2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHDesg2 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHAbs
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHAbs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHAbs = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestEst
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestEst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestEst = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestImp
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestImp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestImp = value;
		}
	}

	internal virtual System.Windows.Forms.GroupBox GroupBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox2 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestRes
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestRes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestRes = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHL = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHEnt
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHEnt;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHEnt = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label5 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBCupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBCupos = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label10 = value;
		}
	}

	internal virtual ComboBox CBSubGrupo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSubGrupo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSubGrupo = value;
		}
	}

	internal virtual System.Windows.Forms.Button BSubGrupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSubGrupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSubGrupos != null)
			{
				_BSubGrupos.Click -= BSubGrupos_Click;
			}
			_BSubGrupos = value;
			if (_BSubGrupos != null)
			{
				_BSubGrupos.Click += BSubGrupos_Click;
			}
		}
	}

	internal virtual DataGridView DGVEstadistica
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEstadistica;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEstadistica != null)
			{
				_DGVEstadistica.RowsAdded -= DGVEstadistica_RowsAdded;
				_DGVEstadistica.CellContentClick -= DGVEstadistica_CellContentClick;
				_DGVEstadistica.CellBeginEdit -= DGVEstadistica_CellBeginEdit;
			}
			_DGVEstadistica = value;
			if (_DGVEstadistica != null)
			{
				_DGVEstadistica.RowsAdded += DGVEstadistica_RowsAdded;
				_DGVEstadistica.CellContentClick += DGVEstadistica_CellContentClick;
				_DGVEstadistica.CellBeginEdit += DGVEstadistica_CellBeginEdit;
			}
		}
	}

	internal virtual System.Windows.Forms.Label Label16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label16 = value;
		}
	}

	internal virtual System.Windows.Forms.ListBox LBPrestaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBPrestaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBPrestaciones != null)
			{
				_LBPrestaciones.LostFocus -= LBPrestaciones_LostFocus;
				_LBPrestaciones.KeyPress -= LBPrestaciones_KeyPress;
				_LBPrestaciones.Click -= LBPrestaciones_Click;
			}
			_LBPrestaciones = value;
			if (_LBPrestaciones != null)
			{
				_LBPrestaciones.LostFocus += LBPrestaciones_LostFocus;
				_LBPrestaciones.KeyPress += LBPrestaciones_KeyPress;
				_LBPrestaciones.Click += LBPrestaciones_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BCero
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCero != null)
			{
				_BCero.Click -= BCero_Click;
			}
			_BCero = value;
			if (_BCero != null)
			{
				_BCero.Click += BCero_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestCor
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestCor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestCor = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPreasignar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPreasignar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPreasignar != null)
			{
				_BPreasignar.Click -= BPreAsignar_Click;
			}
			_BPreasignar = value;
			if (_BPreasignar != null)
			{
				_BPreasignar.Click += BPreAsignar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BAsignar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAsignar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAsignar != null)
			{
				_BAsignar.Click -= BAsignar_Click;
			}
			_BAsignar = value;
			if (_BAsignar != null)
			{
				_BAsignar.Click += BAsignar_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.GroupBox GBPreAsig
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBPreAsig;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBPreAsig = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDesvalidable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDesvalidable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDesvalidable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRecepcionable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRecepcionable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRecepcionable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPControlable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPControlable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPControlable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRepetible
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRepetible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRepetible = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDesglosable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDesglosable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDesglosable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDerivable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDerivable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDerivable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPValorizable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPValorizable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPValorizable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringibleCorreoSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringibleCorreoSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringibleCorreoSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringibleResultSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringibleResultSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringibleResultSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringibleSelecSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringibleSelecSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringibleSelecSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringibleEstadSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringibleEstadSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringibleEstadSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringibleImprSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringibleImprSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringibleImprSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringibleWebSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringibleWebSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringibleWebSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPUrgente
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPUrgente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPUrgente = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPInicial
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPInicial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPInicial = value;
		}
	}

	internal virtual ComboBox CBPComunicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPComunicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPComunicable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPComunicable
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPComunicable;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPComunicable = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDiasAvisoSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDiasAvisoSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDiasAvisoSN = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPCupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPCupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPCupos = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPFactor = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPDiasAviso
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPDiasAviso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPDiasAviso = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPPlazo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPPlazo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPPlazo = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPDiasEntrega
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPDiasEntrega;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPDiasEntrega = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBPIndicaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPIndicaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPIndicaciones = value;
		}
	}

	internal virtual ComboBox CBPSubSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPSubSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPSubSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPHabilitado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPHabilitado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPHabilitado = value;
		}
	}

	internal virtual ComboBox CBPTMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPTMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPTMuestra = value;
		}
	}

	internal virtual ComboBox CBPSubGrupo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPSubGrupo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPSubGrupo = value;
		}
	}

	internal virtual ComboBox CBPPiePropio
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPPiePropio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPPiePropio = value;
		}
	}

	internal virtual RadioButton RBPPiePropio
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPPiePropio;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPPiePropio = value;
		}
	}

	internal virtual RadioButton RBPExtendidoA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPExtendidoA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPExtendidoA = value;
		}
	}

	internal virtual RadioButton RBPUnicoA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPUnicoA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPUnicoA = value;
		}
	}

	internal virtual RadioButton RBPCualquieraA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPCualquieraA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPCualquieraA = value;
		}
	}

	internal virtual RadioButton RBPSeccionA
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBPSeccionA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBPSeccionA = value;
		}
	}

	internal virtual ComboBox CBPSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPSeccion = value;
		}
	}

	internal virtual ComboBox CBPTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPTipo = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPUrgenteSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPUrgenteSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPUrgenteSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPTipo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPTipo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPTipo = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPInicial
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPInicial;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPInicial = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPTMuestra
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPTMuestra;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPTMuestra = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPTipoTubo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPTipoTubo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPTipoTubo = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPSubSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPSubSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPSubSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPSeccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPSeccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPSeccion = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPIndicaciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPIndicaciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPIndicaciones = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPPlazo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPPlazo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPPlazo = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDiasAviso
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDiasAviso;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDiasAviso = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDiasEntregaSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDiasEntregaSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDiasEntregaSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDiasEntrega
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDiasEntrega;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDiasEntrega = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPInforme
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPInforme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPInforme = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPSubGrupo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPSubGrupo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPSubGrupo = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPCupos
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPCupos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPCupos = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPFactor
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPFactor;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPFactor = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRestringible
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRestringible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRestringible = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHComunicableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHComunicableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHComunicableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDesglosableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDesglosableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDesglosableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDesglosableDualSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDesglosableDualSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDesglosableDualSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDerivableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDerivableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDerivableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPValorizableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPValorizableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPValorizableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPHabilitadoSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPHabilitadoSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPHabilitadoSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPDesvalidableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPDesvalidableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPDesvalidableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRecepcionableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRecepcionableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRecepcionableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPControlableSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPControlableSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPControlableSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRepetibleDualSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRepetibleDualSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRepetibleDualSN = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHPRepetibleSN
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPRepetibleSN;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHPRepetibleSN = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label20 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label19 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label18 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label17 = value;
		}
	}

	internal virtual ComboBox CBPTipoTubo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBPTipoTubo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBPTipoTubo = value;
		}
	}

	internal virtual System.Windows.Forms.Button BPrioridades
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPrioridades;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPrioridades != null)
			{
				_BPrioridades.Click -= BPrioridades_Click;
			}
			_BPrioridades = value;
			if (_BPrioridades != null)
			{
				_BPrioridades.Click += BPrioridades_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.Button BSimiles
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSimiles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSimiles != null)
			{
				_BSimiles.Click -= BSimiles_Click;
			}
			_BSimiles = value;
			if (_BSimiles != null)
			{
				_BSimiles.Click += BSimiles_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHRestWeb2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHRestWeb2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHRestWeb2 = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHL2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHL2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHL2 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label22 = value;
		}
	}

	internal virtual System.Windows.Forms.Label Label21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label21 = value;
		}
	}

	internal virtual System.Windows.Forms.TextBox TBRango
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRango;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBRango = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHSoloVal
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSoloVal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHSoloVal = value;
		}
	}

	internal virtual System.Windows.Forms.Button BEnviar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEnviar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEnviar != null)
			{
				_BEnviar.Click -= BEnviar_Click;
			}
			_BEnviar = value;
			if (_BEnviar != null)
			{
				_BEnviar.Click += BEnviar_Click;
			}
		}
	}

	internal virtual RadioButton RBSw
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBSw;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBSw = value;
		}
	}

	internal virtual RadioButton RBFtp
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBFtp;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBFtp = value;
		}
	}

	internal virtual System.Windows.Forms.Button BEstructuras
	{
		[DebuggerNonUserCode]
		get
		{
			return _BEstructuras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BEstructuras != null)
			{
				_BEstructuras.Click -= BEstructuras_Click;
			}
			_BEstructuras = value;
			if (_BEstructuras != null)
			{
				_BEstructuras.Click += BEstructuras_Click;
			}
		}
	}

	internal virtual System.Windows.Forms.TextBox TBSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBSeleccion = value;
		}
	}

	internal virtual System.Windows.Forms.Label LSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _LSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LSeleccion = value;
		}
	}

	internal virtual ComboBox CBSeleccion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSeleccion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBSeleccion = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHT
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHT = value;
		}
	}

	internal virtual RadioButton RBBd
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBBd;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBBd = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHCat
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCat;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHCat = value;
		}
	}

	internal virtual System.Windows.Forms.CheckBox CHEst
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHEst;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHEst = value;
		}
	}

	public Menu71_PrestacionesDefinicion()
	{
		Load += PrestacionesDef_Load;
		Activated += PrestaDef_Activated;
		KeyUp += PrestaDef_KeyUp;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		mem = new string[101];
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		if ((disposing && components != null) ? true : false)
		{
			components.Dispose();
		}
		base.Dispose(disposing);
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu71_PrestacionesDefinicion));
		this.GBSeleccion = new System.Windows.Forms.GroupBox();
		this.TBGenericoS = new System.Windows.Forms.TextBox();
		this.RBComponentes = new System.Windows.Forms.RadioButton();
		this.RBSB = new System.Windows.Forms.RadioButton();
		this.RBSA = new System.Windows.Forms.RadioButton();
		this.RBSR = new System.Windows.Forms.RadioButton();
		this.RBNoCom = new System.Windows.Forms.RadioButton();
		this.RBNoHab = new System.Windows.Forms.RadioButton();
		this.RBComunicables = new System.Windows.Forms.RadioButton();
		this.RBSI = new System.Windows.Forms.RadioButton();
		this.RBSC = new System.Windows.Forms.RadioButton();
		this.RBSP = new System.Windows.Forms.RadioButton();
		this._TBNombreS = new System.Windows.Forms.TextBox();
		this._TBNombreS.TextChanged += new System.EventHandler(this.TBNombreS_TextChanged);
		this.RBNombre = new System.Windows.Forms.RadioButton();
		this.RBDesglosables = new System.Windows.Forms.RadioButton();
		this.Label4 = new System.Windows.Forms.Label();
		this._CBCategoriaS = new System.Windows.Forms.ComboBox();
		this._CBCategoriaS.SelectedValueChanged += new System.EventHandler(this.CBElemento4_SelectedValueChanged);
		this.LRegistros = new System.Windows.Forms.Label();
		this.RBCategoria = new System.Windows.Forms.RadioButton();
		this.RBGenerico = new System.Windows.Forms.RadioButton();
		this._TBCodigoS = new System.Windows.Forms.TextBox();
		this._TBCodigoS.TextChanged += new System.EventHandler(this.TBCodigoS_TextChanged);
		this.RBRestringidos = new System.Windows.Forms.RadioButton();
		this.RBValorizados = new System.Windows.Forms.RadioButton();
		this.RBDerivados = new System.Windows.Forms.RadioButton();
		this.RBHabilitados = new System.Windows.Forms.RadioButton();
		this.RBCodigo = new System.Windows.Forms.RadioButton();
		this._CBSeccionS = new System.Windows.Forms.ComboBox();
		this._CBSeccionS.SelectedValueChanged += new System.EventHandler(this.CBElemento2_SelectedValueChanged);
		this.RBSeccion = new System.Windows.Forms.RadioButton();
		this.RBTodos = new System.Windows.Forms.RadioButton();
		this.GBDefinicion = new System.Windows.Forms.GroupBox();
		this.CHCat = new System.Windows.Forms.CheckBox();
		this.LSeleccion = new System.Windows.Forms.Label();
		this.CHSoloVal = new System.Windows.Forms.CheckBox();
		this.CHDesvalidable = new System.Windows.Forms.CheckBox();
		this.CHRecepcionable = new System.Windows.Forms.CheckBox();
		this.CHControlable = new System.Windows.Forms.CheckBox();
		this.CHRep2 = new System.Windows.Forms.CheckBox();
		this.CHRepetible = new System.Windows.Forms.CheckBox();
		this.CHDesg2 = new System.Windows.Forms.CheckBox();
		this.CHDesglosable = new System.Windows.Forms.CheckBox();
		this.CHDerivable = new System.Windows.Forms.CheckBox();
		this.CHValorizable = new System.Windows.Forms.CheckBox();
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this.CHRestWeb2 = new System.Windows.Forms.CheckBox();
		this.CHRestCor = new System.Windows.Forms.CheckBox();
		this.CHRestRes = new System.Windows.Forms.CheckBox();
		this.CHRestSel = new System.Windows.Forms.CheckBox();
		this.CHRestEst = new System.Windows.Forms.CheckBox();
		this.CHRestImp = new System.Windows.Forms.CheckBox();
		this.CHRestWeb = new System.Windows.Forms.CheckBox();
		this.TBLetra = new System.Windows.Forms.TextBox();
		this.DGVInstancias = new System.Windows.Forms.DataGridView();
		this.LReplicas = new System.Windows.Forms.Label();
		this.TBReplicas = new System.Windows.Forms.TextBox();
		this.TBAsociado2 = new System.Windows.Forms.TextBox();
		this.TBAsociado1 = new System.Windows.Forms.TextBox();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.GBEP = new System.Windows.Forms.GroupBox();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this.TBParametros = new System.Windows.Forms.TextBox();
		this.TBElementos = new System.Windows.Forms.TextBox();
		this.CBGrupo = new System.Windows.Forms.ComboBox();
		this.CHC = new System.Windows.Forms.CheckBox();
		this.CHComunicable = new System.Windows.Forms.CheckBox();
		this.LMuestra = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.TBCompacto = new System.Windows.Forms.TextBox();
		this.GBVarios = new System.Windows.Forms.GroupBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.TBRango = new System.Windows.Forms.TextBox();
		this._BCero = new System.Windows.Forms.Button();
		this._BCero.Click += new System.EventHandler(this.BCero_Click);
		this.Label16 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.CHEnt = new System.Windows.Forms.CheckBox();
		this.CHAbs = new System.Windows.Forms.CheckBox();
		this.TBCupos = new System.Windows.Forms.TextBox();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBFactor = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this.TBAviso = new System.Windows.Forms.TextBox();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this.TBPlazo = new System.Windows.Forms.TextBox();
		this.TBEntrega = new System.Windows.Forms.TextBox();
		this.TBIndic = new System.Windows.Forms.TextBox();
		this._LBPrestaciones = new System.Windows.Forms.ListBox();
		this._LBPrestaciones.LostFocus += new System.EventHandler(this.LBPrestaciones_LostFocus);
		this._LBPrestaciones.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBPrestaciones_KeyPress);
		this._LBPrestaciones.Click += new System.EventHandler(this.LBPrestaciones_Click);
		this._DGVEstadistica = new System.Windows.Forms.DataGridView();
		this._DGVEstadistica.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.DGVEstadistica_RowsAdded);
		this._DGVEstadistica.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVEstadistica_CellContentClick);
		this._DGVEstadistica.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVEstadistica_CellBeginEdit);
		this.TBAdjunto = new System.Windows.Forms.TextBox();
		this.CBAdjunto = new System.Windows.Forms.ComboBox();
		this.LAdjunto = new System.Windows.Forms.Label();
		this.LCateg = new System.Windows.Forms.Label();
		this.LSubSec = new System.Windows.Forms.Label();
		this.TBGenerico = new System.Windows.Forms.TextBox();
		this.TBSigla = new System.Windows.Forms.TextBox();
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.TBCodigo = new System.Windows.Forms.TextBox();
		this.LGener = new System.Windows.Forms.Label();
		this.LSec = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.GBInforme = new System.Windows.Forms.GroupBox();
		this.CBSubGrupo = new System.Windows.Forms.ComboBox();
		this.Label10 = new System.Windows.Forms.Label();
		this.CBPieP = new System.Windows.Forms.ComboBox();
		this.RBPieP = new System.Windows.Forms.RadioButton();
		this.TBPrior = new System.Windows.Forms.TextBox();
		this.Label8 = new System.Windows.Forms.Label();
		this.RBExtendidoA = new System.Windows.Forms.RadioButton();
		this.RBUnicoA = new System.Windows.Forms.RadioButton();
		this.RBCualquieraA = new System.Windows.Forms.RadioButton();
		this.RBSeccionA = new System.Windows.Forms.RadioButton();
		this.TBTipo = new System.Windows.Forms.TextBox();
		this._CBTipo = new System.Windows.Forms.ComboBox();
		this._CBTipo.SelectedValueChanged += new System.EventHandler(this.CBTipo_SelectedValueChanged);
		this.CHHabilitado = new System.Windows.Forms.CheckBox();
		this.TBSeccion = new System.Windows.Forms.TextBox();
		this.TBSubSeccion = new System.Windows.Forms.TextBox();
		this.TBCategoria = new System.Windows.Forms.TextBox();
		this.TBMuestra = new System.Windows.Forms.TextBox();
		this.CBSeccion = new System.Windows.Forms.ComboBox();
		this.CBSubSeccion = new System.Windows.Forms.ComboBox();
		this.CBCategoria = new System.Windows.Forms.ComboBox();
		this.CBMuestra = new System.Windows.Forms.ComboBox();
		this.CHUrgente = new System.Windows.Forms.CheckBox();
		this.TBSeleccion = new System.Windows.Forms.TextBox();
		this.CBSeleccion = new System.Windows.Forms.ComboBox();
		this._BIngreso = new System.Windows.Forms.Button();
		this._BIngreso.Click += new System.EventHandler(this.BIngreso_Click);
		this._BInforme = new System.Windows.Forms.Button();
		this._BInforme.Click += new System.EventHandler(this.BInforme_Click);
		this._BAplicar = new System.Windows.Forms.Button();
		this._BAplicar.Click += new System.EventHandler(this.BAplicar_Click);
		this._BListar = new System.Windows.Forms.Button();
		this._BListar.Click += new System.EventHandler(this.BListar_Click);
		this._BImportar = new System.Windows.Forms.Button();
		this._BImportar.Click += new System.EventHandler(this.BImportar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.BEliminar_MouseDown);
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BExportar = new System.Windows.Forms.Button();
		this._BExportar.Click += new System.EventHandler(this.BExportar_Click);
		this.MSPrincipal = new System.Windows.Forms.MenuStrip();
		this.TSMISesion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMIInicio = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICierre.Click += new System.EventHandler(this.TSMICierre_Click);
		this._TSMISalida = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMISalida.Click += new System.EventHandler(this.TSMISalida_Click);
		this.TSMIPre = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICitaciones.Click += new System.EventHandler(this.TSMICitaciones_Click);
		this._TSMICotizaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICotizaciones.Click += new System.EventHandler(this.TSMICotizaciones_Click);
		this.TSMIRutina = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIToma = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIToma.Click += new System.EventHandler(this.TSMIToma_Click);
		this._TSMIRecepcion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRecepcion.Click += new System.EventHandler(this.TSMIRecepcion_Click);
		this._TSMIAtencion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAtencion.Click += new System.EventHandler(this.TSMIAtencion_Click);
		this.TSMIFlujo = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMITransferencias = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMITransferencias.Click += new System.EventHandler(this.TSMITransferencias_Click);
		this._TSMIRespaldos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRespaldos.Click += new System.EventHandler(this.TSMIRespaldos_Click);
		this._TSMIIntercambios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIIntercambios.Click += new System.EventHandler(this.TSMIIntercambios_Click);
		this.TSMIEstadistica = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGeneral = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGeneral.Click += new System.EventHandler(this.TSMIGeneral_Click);
		this._TSMIEspecifica = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIEspecifica.Click += new System.EventHandler(this.TSMIEspecifica_Click);
		this._TSMIValorizada = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIValorizada.Click += new System.EventHandler(this.TSMIValorizada_Click);
		this._TSMICalidad = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICalidad.Click += new System.EventHandler(this.TSMICalidad_Click);
		this.TSMIParametrizacion = new System.Windows.Forms.ToolStripMenuItem();
		this.TSMISistema = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGlobal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIGlobal.Click += new System.EventHandler(this.TSMIGlobal_Click);
		this._TSMILocal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMILocal.Click += new System.EventHandler(this.TSMILocal_Click);
		this.TSMIFormatos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIFormatosInf = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIFormatosInf.Click += new System.EventHandler(this.TSMIFormatosInf_Click);
		this._TSMIPlanillas = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPlanillas.Click += new System.EventHandler(this.TSMIPlanillas_Click);
		this._TSMIListados = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIListados.Click += new System.EventHandler(this.TSMIListados_Click);
		this._TSMIRecibos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRecibos.Click += new System.EventHandler(this.TSMIRecibos_Click);
		this._TSMIEtiquetas = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIEtiquetas.Click += new System.EventHandler(this.TSMIEtiquetas_Click);
		this.TSMIDefiniciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIBasicos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIBasicos.Click += new System.EventHandler(this.TSMIBasicos_Click);
		this._TSMIConstituyentes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConstituyentes.Click += new System.EventHandler(this.TSMIConstituyentes_Click);
		this._TSMIAdicionales = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAdicionales.Click += new System.EventHandler(this.TSMIAdicionales_Click);
		this._TSMIComplementarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIComplementarios.Click += new System.EventHandler(this.TSMIComplementarios_Click);
		this._TSMICostos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMICostos.Click += new System.EventHandler(this.TSMICostos_Click);
		this.TSMIPredefinidos = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIUsuarios.Click += new System.EventHandler(this.TSMIUsuarios_Click_1);
		this._TSMIPacientes = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPacientes.Click += new System.EventHandler(this.TSMIPacientes_Click);
		this.TSMIPrestaciones = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesDef = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesDef.Click += new System.EventHandler(this.TSMIPrestacionesDef_Click);
		this._TSMIPrestacionesVal = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIPrestacionesVal.Click += new System.EventHandler(this.TSMIPrestacionesVal_Click);
		this.TSMIConexion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIConfiguracion.Click += new System.EventHandler(this.TSMIConfiguracion_Click);
		this._TSMIRegistro = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRegistro.Click += new System.EventHandler(this.TSMIRegistro_Click);
		this._TSMIAyuda = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIAyuda.Click += new System.EventHandler(this.TSMIAyuda_Click);
		this._TSMIRefresco = new System.Windows.Forms.ToolStripMenuItem();
		this._TSMIRefresco.Click += new System.EventHandler(this.TSMIRefresco_Click);
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this._BPlanilla = new System.Windows.Forms.Button();
		this._BPlanilla.Click += new System.EventHandler(this.BPlanilla_Click);
		this._DGVExamenes = new System.Windows.Forms.DataGridView();
		this._DGVExamenes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.DGVExamenes_KeyPress);
		this._DGVExamenes.CurrentCellChanged += new System.EventHandler(this.DGVExamenes_CurrentCellChanged);
		this._DGVExamenes.ColumnHeaderMouseClick += new System.Windows.Forms.DataGridViewCellMouseEventHandler(this.DGVExamenes_ColumnHeaderMouseClick);
		this._BRecopilar = new System.Windows.Forms.Button();
		this._BRecopilar.Click += new System.EventHandler(this.BRecopilar_Click);
		this.CHAfb = new System.Windows.Forms.CheckBox();
		this.STSPrincipal = new System.Windows.Forms.StatusStrip();
		this.TSSLEstacionL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstacion = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLServidor = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLUsuarioL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLUsuario = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLFechaL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLFecha = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLHoraL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLHora = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstadoL = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSSLEstado = new System.Windows.Forms.ToolStripStatusLabel();
		this.TSPB = new System.Windows.Forms.ToolStripProgressBar();
		this._BGrupos = new System.Windows.Forms.Button();
		this._BGrupos.Click += new System.EventHandler(this.BGrupos_Click);
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this._BCopiarDef = new System.Windows.Forms.Button();
		this._BCopiarDef.Click += new System.EventHandler(this.BCopiarDef_Click);
		this._BPegarDef = new System.Windows.Forms.Button();
		this._BPegarDef.Click += new System.EventHandler(this.BPegarDef_Click);
		this._BRefresco = new System.Windows.Forms.Button();
		this._BRefresco.Click += new System.EventHandler(this.BRefresco_Click);
		this._BAZ = new System.Windows.Forms.Button();
		this._BAZ.Click += new System.EventHandler(this.BAZ_Click);
		this._BA = new System.Windows.Forms.Button();
		this._BA.Click += new System.EventHandler(this.BA_Click);
		this._BB = new System.Windows.Forms.Button();
		this._BB.Click += new System.EventHandler(this.BB_Click);
		this._BC = new System.Windows.Forms.Button();
		this._BC.Click += new System.EventHandler(this.BC_Click);
		this._BD = new System.Windows.Forms.Button();
		this._BD.Click += new System.EventHandler(this.BD_Click);
		this._BE = new System.Windows.Forms.Button();
		this._BE.Click += new System.EventHandler(this.BE_Click);
		this._BF = new System.Windows.Forms.Button();
		this._BF.Click += new System.EventHandler(this.BF_Click);
		this._BG = new System.Windows.Forms.Button();
		this._BG.Click += new System.EventHandler(this.BG_Click);
		this._BH = new System.Windows.Forms.Button();
		this._BH.Click += new System.EventHandler(this.BH_Click);
		this._BI = new System.Windows.Forms.Button();
		this._BI.Click += new System.EventHandler(this.BI_Click);
		this._BJ = new System.Windows.Forms.Button();
		this._BJ.Click += new System.EventHandler(this.BJ_Click);
		this._BK = new System.Windows.Forms.Button();
		this._BK.Click += new System.EventHandler(this.BK_Click);
		this._BL = new System.Windows.Forms.Button();
		this._BL.Click += new System.EventHandler(this.BL_Click);
		this._BM = new System.Windows.Forms.Button();
		this._BM.Click += new System.EventHandler(this.BM_Click);
		this._BN = new System.Windows.Forms.Button();
		this._BN.Click += new System.EventHandler(this.BN_Click);
		this._BO = new System.Windows.Forms.Button();
		this._BO.Click += new System.EventHandler(this.BO_Click);
		this._BP = new System.Windows.Forms.Button();
		this._BP.Click += new System.EventHandler(this.BP_Click);
		this._BQ = new System.Windows.Forms.Button();
		this._BQ.Click += new System.EventHandler(this.BQ_Click);
		this._BR = new System.Windows.Forms.Button();
		this._BR.Click += new System.EventHandler(this.BR_Click);
		this._BS = new System.Windows.Forms.Button();
		this._BS.Click += new System.EventHandler(this.BS_Click);
		this._BT = new System.Windows.Forms.Button();
		this._BT.Click += new System.EventHandler(this.BT_Click);
		this._BU = new System.Windows.Forms.Button();
		this._BU.Click += new System.EventHandler(this.BU_Click);
		this._BV = new System.Windows.Forms.Button();
		this._BV.Click += new System.EventHandler(this.BV_Click);
		this._BW = new System.Windows.Forms.Button();
		this._BW.Click += new System.EventHandler(this.BW_Click);
		this._BX = new System.Windows.Forms.Button();
		this._BX.Click += new System.EventHandler(this.BX_Click);
		this._BY = new System.Windows.Forms.Button();
		this._BY.Click += new System.EventHandler(this.BY_Click);
		this._BZ = new System.Windows.Forms.Button();
		this._BZ.Click += new System.EventHandler(this.BZ_Click);
		this._B9 = new System.Windows.Forms.Button();
		this._B9.Click += new System.EventHandler(this.B9_Click);
		this.CHL = new System.Windows.Forms.CheckBox();
		this._BSubGrupos = new System.Windows.Forms.Button();
		this._BSubGrupos.Click += new System.EventHandler(this.BSubGrupos_Click);
		this._BPreasignar = new System.Windows.Forms.Button();
		this._BPreasignar.Click += new System.EventHandler(this.BPreAsignar_Click);
		this._BAsignar = new System.Windows.Forms.Button();
		this._BAsignar.Click += new System.EventHandler(this.BAsignar_Click);
		this.GBPreAsig = new System.Windows.Forms.GroupBox();
		this.CHPDesvalidableSN = new System.Windows.Forms.CheckBox();
		this.CHPRecepcionableSN = new System.Windows.Forms.CheckBox();
		this.CHPControlableSN = new System.Windows.Forms.CheckBox();
		this.CHPRepetibleSN = new System.Windows.Forms.CheckBox();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.CHPDesglosableSN = new System.Windows.Forms.CheckBox();
		this.CHPRepetibleDualSN = new System.Windows.Forms.CheckBox();
		this.CHPDerivableSN = new System.Windows.Forms.CheckBox();
		this.CHPValorizableSN = new System.Windows.Forms.CheckBox();
		this.CHPHabilitadoSN = new System.Windows.Forms.CheckBox();
		this.CHPRestringibleCorreoSN = new System.Windows.Forms.CheckBox();
		this.CHPRestringible = new System.Windows.Forms.CheckBox();
		this.CHPRestringibleWebSN = new System.Windows.Forms.CheckBox();
		this.CHPRestringibleEstadSN = new System.Windows.Forms.CheckBox();
		this.CHPRestringibleResultSN = new System.Windows.Forms.CheckBox();
		this.CHPRestringibleImprSN = new System.Windows.Forms.CheckBox();
		this.CHComunicableSN = new System.Windows.Forms.CheckBox();
		this.CHPRestringibleSelecSN = new System.Windows.Forms.CheckBox();
		this.CBPPiePropio = new System.Windows.Forms.ComboBox();
		this.CHPInforme = new System.Windows.Forms.CheckBox();
		this.RBPPiePropio = new System.Windows.Forms.RadioButton();
		this.CHPSubGrupo = new System.Windows.Forms.CheckBox();
		this.RBPCualquieraA = new System.Windows.Forms.RadioButton();
		this.RBPExtendidoA = new System.Windows.Forms.RadioButton();
		this.RBPSeccionA = new System.Windows.Forms.RadioButton();
		this.CBPSubGrupo = new System.Windows.Forms.ComboBox();
		this.RBPUnicoA = new System.Windows.Forms.RadioButton();
		this.CHPCupos = new System.Windows.Forms.CheckBox();
		this.CHPFactor = new System.Windows.Forms.CheckBox();
		this.CHPIndicaciones = new System.Windows.Forms.CheckBox();
		this.CHPPlazo = new System.Windows.Forms.CheckBox();
		this.CHPDiasAviso = new System.Windows.Forms.CheckBox();
		this.CHPDiasEntregaSN = new System.Windows.Forms.CheckBox();
		this.CHPDiasEntrega = new System.Windows.Forms.CheckBox();
		this.CHPUrgenteSN = new System.Windows.Forms.CheckBox();
		this.CHPTipo = new System.Windows.Forms.CheckBox();
		this.CHPInicial = new System.Windows.Forms.CheckBox();
		this.CHPTMuestra = new System.Windows.Forms.CheckBox();
		this.CHPTipoTubo = new System.Windows.Forms.CheckBox();
		this.CHPSubSeccion = new System.Windows.Forms.CheckBox();
		this.CHPSeccion = new System.Windows.Forms.CheckBox();
		this.CHPDesvalidable = new System.Windows.Forms.CheckBox();
		this.CHPRecepcionable = new System.Windows.Forms.CheckBox();
		this.CHPDiasAvisoSN = new System.Windows.Forms.CheckBox();
		this.CHPControlable = new System.Windows.Forms.CheckBox();
		this.TBPCupos = new System.Windows.Forms.TextBox();
		this.CHPRepetible = new System.Windows.Forms.CheckBox();
		this.TBPFactor = new System.Windows.Forms.TextBox();
		this.CHPDesglosable = new System.Windows.Forms.CheckBox();
		this.CHPDerivable = new System.Windows.Forms.CheckBox();
		this.TBPDiasAviso = new System.Windows.Forms.TextBox();
		this.CHPValorizable = new System.Windows.Forms.CheckBox();
		this.CHPUrgente = new System.Windows.Forms.CheckBox();
		this.TBPPlazo = new System.Windows.Forms.TextBox();
		this.TBPInicial = new System.Windows.Forms.TextBox();
		this.TBPDiasEntrega = new System.Windows.Forms.TextBox();
		this.TBPIndicaciones = new System.Windows.Forms.TextBox();
		this.CBPComunicable = new System.Windows.Forms.ComboBox();
		this.CHPComunicable = new System.Windows.Forms.CheckBox();
		this.CBPSubSeccion = new System.Windows.Forms.ComboBox();
		this.CHPHabilitado = new System.Windows.Forms.CheckBox();
		this.CBPTMuestra = new System.Windows.Forms.ComboBox();
		this.CBPTipoTubo = new System.Windows.Forms.ComboBox();
		this.CBPSeccion = new System.Windows.Forms.ComboBox();
		this.CBPTipo = new System.Windows.Forms.ComboBox();
		this.CHPDesglosableDualSN = new System.Windows.Forms.CheckBox();
		this._BPrioridades = new System.Windows.Forms.Button();
		this._BPrioridades.Click += new System.EventHandler(this.BPrioridades_Click);
		this._BSimiles = new System.Windows.Forms.Button();
		this._BSimiles.Click += new System.EventHandler(this.BSimiles_Click);
		this.CHL2 = new System.Windows.Forms.CheckBox();
		this._BEnviar = new System.Windows.Forms.Button();
		this._BEnviar.Click += new System.EventHandler(this.BEnviar_Click);
		this.RBSw = new System.Windows.Forms.RadioButton();
		this.RBFtp = new System.Windows.Forms.RadioButton();
		this._BEstructuras = new System.Windows.Forms.Button();
		this._BEstructuras.Click += new System.EventHandler(this.BEstructuras_Click);
		this.CHT = new System.Windows.Forms.CheckBox();
		this.RBBd = new System.Windows.Forms.RadioButton();
		this.CHEst = new System.Windows.Forms.CheckBox();
		this.GBSeleccion.SuspendLayout();
		this.GBDefinicion.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVInstancias).BeginInit();
		this.GBEP.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.GBVarios.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEstadistica).BeginInit();
		this.GBInforme.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).BeginInit();
		this.STSPrincipal.SuspendLayout();
		this.GBPreAsig.SuspendLayout();
		this.SuspendLayout();
		this.GBSeleccion.BackColor = System.Drawing.Color.Transparent;
		this.GBSeleccion.Controls.Add(this.TBGenericoS);
		this.GBSeleccion.Controls.Add(this.RBComponentes);
		this.GBSeleccion.Controls.Add(this.RBSB);
		this.GBSeleccion.Controls.Add(this.RBSA);
		this.GBSeleccion.Controls.Add(this.RBSR);
		this.GBSeleccion.Controls.Add(this.RBNoCom);
		this.GBSeleccion.Controls.Add(this.RBNoHab);
		this.GBSeleccion.Controls.Add(this.RBComunicables);
		this.GBSeleccion.Controls.Add(this.RBSI);
		this.GBSeleccion.Controls.Add(this.RBSC);
		this.GBSeleccion.Controls.Add(this.RBSP);
		this.GBSeleccion.Controls.Add(this._TBNombreS);
		this.GBSeleccion.Controls.Add(this.RBNombre);
		this.GBSeleccion.Controls.Add(this.RBDesglosables);
		this.GBSeleccion.Controls.Add(this.Label4);
		this.GBSeleccion.Controls.Add(this._CBCategoriaS);
		this.GBSeleccion.Controls.Add(this.LRegistros);
		this.GBSeleccion.Controls.Add(this.RBCategoria);
		this.GBSeleccion.Controls.Add(this.RBGenerico);
		this.GBSeleccion.Controls.Add(this._TBCodigoS);
		this.GBSeleccion.Controls.Add(this.RBRestringidos);
		this.GBSeleccion.Controls.Add(this.RBValorizados);
		this.GBSeleccion.Controls.Add(this.RBDerivados);
		this.GBSeleccion.Controls.Add(this.RBHabilitados);
		this.GBSeleccion.Controls.Add(this.RBCodigo);
		this.GBSeleccion.Controls.Add(this._CBSeccionS);
		this.GBSeleccion.Controls.Add(this.RBSeccion);
		this.GBSeleccion.Controls.Add(this.RBTodos);
		this.GBSeleccion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBSeleccion = this.GBSeleccion;
		System.Drawing.Point location = new System.Drawing.Point(12, 296);
		gBSeleccion.Location = location;
		this.GBSeleccion.Name = "GBSeleccion";
		System.Windows.Forms.GroupBox gBSeleccion2 = this.GBSeleccion;
		System.Drawing.Size size = new System.Drawing.Size(321, 318);
		gBSeleccion2.Size = size;
		this.GBSeleccion.TabIndex = 0;
		this.GBSeleccion.TabStop = false;
		this.GBSeleccion.Text = "Selección";
		this.TBGenericoS.BackColor = System.Drawing.SystemColors.Control;
		this.TBGenericoS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBGenericoS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBGenericoS = this.TBGenericoS;
		location = new System.Drawing.Point(107, 102);
		tBGenericoS.Location = location;
		this.TBGenericoS.MaxLength = 15;
		this.TBGenericoS.Name = "TBGenericoS";
		System.Windows.Forms.TextBox tBGenericoS2 = this.TBGenericoS;
		size = new System.Drawing.Size(90, 23);
		tBGenericoS2.Size = size;
		this.TBGenericoS.TabIndex = 42;
		this.RBComponentes.AutoSize = true;
		System.Windows.Forms.RadioButton rBComponentes = this.RBComponentes;
		location = new System.Drawing.Point(205, 79);
		rBComponentes.Location = location;
		this.RBComponentes.Name = "RBComponentes";
		System.Windows.Forms.RadioButton rBComponentes2 = this.RBComponentes;
		size = new System.Drawing.Size(114, 17);
		rBComponentes2.Size = size;
		this.RBComponentes.TabIndex = 41;
		this.RBComponentes.Text = "+ componentes";
		this.RBComponentes.UseVisualStyleBackColor = true;
		this.RBSB.AutoSize = true;
		this.RBSB.Enabled = false;
		System.Windows.Forms.RadioButton rBSB = this.RBSB;
		location = new System.Drawing.Point(239, 56);
		rBSB.Location = location;
		this.RBSB.Name = "RBSB";
		System.Windows.Forms.RadioButton rBSB2 = this.RBSB;
		size = new System.Drawing.Size(78, 17);
		rBSB2.Size = size;
		this.RBSB.TabIndex = 40;
		this.RBSB.Text = "Bacterias";
		this.RBSB.UseVisualStyleBackColor = true;
		this.RBSA.AutoSize = true;
		System.Windows.Forms.RadioButton rBSA = this.RBSA;
		location = new System.Drawing.Point(123, 56);
		rBSA.Location = location;
		this.RBSA.Name = "RBSA";
		System.Windows.Forms.RadioButton rBSA2 = this.RBSA;
		size = new System.Drawing.Size(90, 17);
		rBSA2.Size = size;
		this.RBSA.TabIndex = 39;
		this.RBSA.Text = "Antibióticos";
		this.RBSA.UseVisualStyleBackColor = true;
		this.RBSR.AutoSize = true;
		System.Windows.Forms.RadioButton rBSR = this.RBSR;
		location = new System.Drawing.Point(18, 56);
		rBSR.Location = location;
		this.RBSR.Name = "RBSR";
		System.Windows.Forms.RadioButton rBSR2 = this.RBSR;
		size = new System.Drawing.Size(98, 17);
		rBSR2.Size = size;
		this.RBSR.TabIndex = 38;
		this.RBSR.Text = "Comentarios";
		this.RBSR.UseVisualStyleBackColor = true;
		this.RBNoCom.AutoSize = true;
		System.Windows.Forms.RadioButton rBNoCom = this.RBNoCom;
		location = new System.Drawing.Point(125, 292);
		rBNoCom.Location = location;
		this.RBNoCom.Name = "RBNoCom";
		System.Windows.Forms.RadioButton rBNoCom2 = this.RBNoCom;
		size = new System.Drawing.Size(120, 17);
		rBNoCom2.Size = size;
		this.RBNoCom.TabIndex = 37;
		this.RBNoCom.Text = "no comunicables";
		this.RBNoCom.UseVisualStyleBackColor = true;
		this.RBNoHab.AutoSize = true;
		System.Windows.Forms.RadioButton rBNoHab = this.RBNoHab;
		location = new System.Drawing.Point(125, 202);
		rBNoHab.Location = location;
		this.RBNoHab.Name = "RBNoHab";
		System.Windows.Forms.RadioButton rBNoHab2 = this.RBNoHab;
		size = new System.Drawing.Size(104, 17);
		rBNoHab2.Size = size;
		this.RBNoHab.TabIndex = 36;
		this.RBNoHab.Text = "no habilitados";
		this.RBNoHab.UseVisualStyleBackColor = true;
		this.RBComunicables.AutoSize = true;
		System.Windows.Forms.RadioButton rBComunicables = this.RBComunicables;
		location = new System.Drawing.Point(18, 292);
		rBComunicables.Location = location;
		this.RBComunicables.Name = "RBComunicables";
		System.Windows.Forms.RadioButton rBComunicables2 = this.RBComunicables;
		size = new System.Drawing.Size(102, 17);
		rBComunicables2.Size = size;
		this.RBComunicables.TabIndex = 35;
		this.RBComunicables.Text = "comunicables";
		this.RBComunicables.UseVisualStyleBackColor = true;
		this.RBSI.AutoSize = true;
		System.Windows.Forms.RadioButton rBSI = this.RBSI;
		location = new System.Drawing.Point(239, 39);
		rBSI.Location = location;
		this.RBSI.Name = "RBSI";
		System.Windows.Forms.RadioButton rBSI2 = this.RBSI;
		size = new System.Drawing.Size(74, 17);
		rBSI2.Size = size;
		this.RBSI.TabIndex = 34;
		this.RBSI.Text = "Insumos";
		this.RBSI.UseVisualStyleBackColor = true;
		this.RBSC.AutoSize = true;
		System.Windows.Forms.RadioButton rBSC = this.RBSC;
		location = new System.Drawing.Point(123, 39);
		rBSC.Location = location;
		this.RBSC.Name = "RBSC";
		System.Windows.Forms.RadioButton rBSC2 = this.RBSC;
		size = new System.Drawing.Size(110, 17);
		rBSC2.Size = size;
		this.RBSC.TabIndex = 33;
		this.RBSC.Text = "Características";
		this.RBSC.UseVisualStyleBackColor = true;
		this.RBSP.AutoSize = true;
		this.RBSP.Checked = true;
		System.Windows.Forms.RadioButton rBSP = this.RBSP;
		location = new System.Drawing.Point(18, 39);
		rBSP.Location = location;
		this.RBSP.Name = "RBSP";
		System.Windows.Forms.RadioButton rBSP2 = this.RBSP;
		size = new System.Drawing.Size(97, 17);
		rBSP2.Size = size;
		this.RBSP.TabIndex = 32;
		this.RBSP.TabStop = true;
		this.RBSP.Text = "Prestaciones";
		this.RBSP.UseVisualStyleBackColor = true;
		this._TBNombreS.BackColor = System.Drawing.SystemColors.Control;
		this._TBNombreS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombreS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreS = this._TBNombreS;
		location = new System.Drawing.Point(107, 127);
		tBNombreS.Location = location;
		this._TBNombreS.MaxLength = 50;
		this._TBNombreS.Name = "TBNombreS";
		System.Windows.Forms.TextBox tBNombreS2 = this._TBNombreS;
		size = new System.Drawing.Size(186, 23);
		tBNombreS2.Size = size;
		this._TBNombreS.TabIndex = 31;
		this.RBNombre.AutoSize = true;
		System.Windows.Forms.RadioButton rBNombre = this.RBNombre;
		location = new System.Drawing.Point(18, 129);
		rBNombre.Location = location;
		this.RBNombre.Name = "RBNombre";
		System.Windows.Forms.RadioButton rBNombre2 = this.RBNombre;
		size = new System.Drawing.Size(70, 17);
		rBNombre2.Size = size;
		this.RBNombre.TabIndex = 30;
		this.RBNombre.Text = "Nombre";
		this.RBNombre.UseVisualStyleBackColor = true;
		this.RBDesglosables.AutoSize = true;
		System.Windows.Forms.RadioButton rBDesglosables = this.RBDesglosables;
		location = new System.Drawing.Point(18, 274);
		rBDesglosables.Location = location;
		this.RBDesglosables.Name = "RBDesglosables";
		System.Windows.Forms.RadioButton rBDesglosables2 = this.RBDesglosables;
		size = new System.Drawing.Size(98, 17);
		rBDesglosables2.Size = size;
		this.RBDesglosables.TabIndex = 29;
		this.RBDesglosables.Text = "desglosables";
		this.RBDesglosables.UseVisualStyleBackColor = true;
		this.Label4.BackColor = System.Drawing.Color.Transparent;
		this.Label4.Font = new System.Drawing.Font("Arial Narrow", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label4;
		location = new System.Drawing.Point(209, 6);
		label.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label2 = this.Label4;
		size = new System.Drawing.Size(53, 15);
		label2.Size = size;
		this.Label4.TabIndex = 124;
		this.Label4.Text = "Registros";
		this.Label4.TextAlign = System.Drawing.ContentAlignment.TopRight;
		this._CBCategoriaS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBCategoriaS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBCategoriaS = this._CBCategoriaS;
		location = new System.Drawing.Point(107, 177);
		cBCategoriaS.Location = location;
		this._CBCategoriaS.Name = "CBCategoriaS";
		System.Windows.Forms.ComboBox cBCategoriaS2 = this._CBCategoriaS;
		size = new System.Drawing.Size(163, 21);
		cBCategoriaS2.Size = size;
		this._CBCategoriaS.TabIndex = 28;
		this.LRegistros.BackColor = System.Drawing.Color.Transparent;
		this.LRegistros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lRegistros = this.LRegistros;
		location = new System.Drawing.Point(264, 11);
		lRegistros.Location = location;
		this.LRegistros.Name = "LRegistros";
		System.Windows.Forms.Label lRegistros2 = this.LRegistros;
		size = new System.Drawing.Size(52, 23);
		lRegistros2.Size = size;
		this.LRegistros.TabIndex = 123;
		this.LRegistros.Text = "0";
		this.LRegistros.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.RBCategoria.AutoSize = true;
		System.Windows.Forms.RadioButton rBCategoria = this.RBCategoria;
		location = new System.Drawing.Point(18, 178);
		rBCategoria.Location = location;
		this.RBCategoria.Name = "RBCategoria";
		System.Windows.Forms.RadioButton rBCategoria2 = this.RBCategoria;
		size = new System.Drawing.Size(81, 17);
		rBCategoria2.Size = size;
		this.RBCategoria.TabIndex = 27;
		this.RBCategoria.Text = "Categoría";
		this.RBCategoria.UseVisualStyleBackColor = true;
		this.RBGenerico.AutoSize = true;
		System.Windows.Forms.RadioButton rBGenerico = this.RBGenerico;
		location = new System.Drawing.Point(18, 104);
		rBGenerico.Location = location;
		this.RBGenerico.Name = "RBGenerico";
		System.Windows.Forms.RadioButton rBGenerico2 = this.RBGenerico;
		size = new System.Drawing.Size(76, 17);
		rBGenerico2.Size = size;
		this.RBGenerico.TabIndex = 25;
		this.RBGenerico.Text = "Genérico";
		this.RBGenerico.UseVisualStyleBackColor = true;
		this._TBCodigoS.BackColor = System.Drawing.SystemColors.Control;
		this._TBCodigoS.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCodigoS.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigoS = this._TBCodigoS;
		location = new System.Drawing.Point(107, 77);
		tBCodigoS.Location = location;
		this._TBCodigoS.MaxLength = 15;
		this._TBCodigoS.Name = "TBCodigoS";
		System.Windows.Forms.TextBox tBCodigoS2 = this._TBCodigoS;
		size = new System.Drawing.Size(90, 23);
		tBCodigoS2.Size = size;
		this._TBCodigoS.TabIndex = 24;
		this.RBRestringidos.AutoSize = true;
		System.Windows.Forms.RadioButton rBRestringidos = this.RBRestringidos;
		location = new System.Drawing.Point(18, 257);
		rBRestringidos.Location = location;
		this.RBRestringidos.Name = "RBRestringidos";
		System.Windows.Forms.RadioButton rBRestringidos2 = this.RBRestringidos;
		size = new System.Drawing.Size(92, 17);
		rBRestringidos2.Size = size;
		this.RBRestringidos.TabIndex = 8;
		this.RBRestringidos.Text = "restringidos";
		this.RBRestringidos.UseVisualStyleBackColor = true;
		this.RBValorizados.AutoSize = true;
		System.Windows.Forms.RadioButton rBValorizados = this.RBValorizados;
		location = new System.Drawing.Point(18, 238);
		rBValorizados.Location = location;
		this.RBValorizados.Name = "RBValorizados";
		System.Windows.Forms.RadioButton rBValorizados2 = this.RBValorizados;
		size = new System.Drawing.Size(90, 17);
		rBValorizados2.Size = size;
		this.RBValorizados.TabIndex = 7;
		this.RBValorizados.Text = "valorizados";
		this.RBValorizados.UseVisualStyleBackColor = true;
		this.RBDerivados.AutoSize = true;
		System.Windows.Forms.RadioButton rBDerivados = this.RBDerivados;
		location = new System.Drawing.Point(18, 220);
		rBDerivados.Location = location;
		this.RBDerivados.Name = "RBDerivados";
		System.Windows.Forms.RadioButton rBDerivados2 = this.RBDerivados;
		size = new System.Drawing.Size(81, 17);
		rBDerivados2.Size = size;
		this.RBDerivados.TabIndex = 6;
		this.RBDerivados.Text = "derivados";
		this.RBDerivados.UseVisualStyleBackColor = true;
		this.RBHabilitados.AutoSize = true;
		System.Windows.Forms.RadioButton rBHabilitados = this.RBHabilitados;
		location = new System.Drawing.Point(18, 202);
		rBHabilitados.Location = location;
		this.RBHabilitados.Name = "RBHabilitados";
		System.Windows.Forms.RadioButton rBHabilitados2 = this.RBHabilitados;
		size = new System.Drawing.Size(86, 17);
		rBHabilitados2.Size = size;
		this.RBHabilitados.TabIndex = 5;
		this.RBHabilitados.Text = "habilitados";
		this.RBHabilitados.UseVisualStyleBackColor = true;
		this.RBCodigo.AutoSize = true;
		System.Windows.Forms.RadioButton rBCodigo = this.RBCodigo;
		location = new System.Drawing.Point(18, 79);
		rBCodigo.Location = location;
		this.RBCodigo.Name = "RBCodigo";
		System.Windows.Forms.RadioButton rBCodigo2 = this.RBCodigo;
		size = new System.Drawing.Size(65, 17);
		rBCodigo2.Size = size;
		this.RBCodigo.TabIndex = 3;
		this.RBCodigo.Text = "Código";
		this.RBCodigo.UseVisualStyleBackColor = true;
		this._CBSeccionS.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBSeccionS.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccionS = this._CBSeccionS;
		location = new System.Drawing.Point(107, 153);
		cBSeccionS.Location = location;
		this._CBSeccionS.Name = "CBSeccionS";
		System.Windows.Forms.ComboBox cBSeccionS2 = this._CBSeccionS;
		size = new System.Drawing.Size(163, 21);
		cBSeccionS2.Size = size;
		this._CBSeccionS.TabIndex = 2;
		this.RBSeccion.AutoSize = true;
		System.Windows.Forms.RadioButton rBSeccion = this.RBSeccion;
		location = new System.Drawing.Point(18, 154);
		rBSeccion.Location = location;
		this.RBSeccion.Name = "RBSeccion";
		System.Windows.Forms.RadioButton rBSeccion2 = this.RBSeccion;
		size = new System.Drawing.Size(69, 17);
		rBSeccion2.Size = size;
		this.RBSeccion.TabIndex = 1;
		this.RBSeccion.Text = "Sección";
		this.RBSeccion.UseVisualStyleBackColor = true;
		this.RBTodos.AutoSize = true;
		System.Windows.Forms.RadioButton rBTodos = this.RBTodos;
		location = new System.Drawing.Point(18, 21);
		rBTodos.Location = location;
		this.RBTodos.Name = "RBTodos";
		System.Windows.Forms.RadioButton rBTodos2 = this.RBTodos;
		size = new System.Drawing.Size(58, 17);
		rBTodos2.Size = size;
		this.RBTodos.TabIndex = 0;
		this.RBTodos.Text = "Todos";
		this.RBTodos.UseVisualStyleBackColor = true;
		this.GBDefinicion.BackColor = System.Drawing.Color.Transparent;
		this.GBDefinicion.Controls.Add(this.CHCat);
		this.GBDefinicion.Controls.Add(this.LSeleccion);
		this.GBDefinicion.Controls.Add(this.CHSoloVal);
		this.GBDefinicion.Controls.Add(this.CHDesvalidable);
		this.GBDefinicion.Controls.Add(this.CHRecepcionable);
		this.GBDefinicion.Controls.Add(this.CHControlable);
		this.GBDefinicion.Controls.Add(this.CHRep2);
		this.GBDefinicion.Controls.Add(this.CHRepetible);
		this.GBDefinicion.Controls.Add(this.CHDesg2);
		this.GBDefinicion.Controls.Add(this.CHDesglosable);
		this.GBDefinicion.Controls.Add(this.CHDerivable);
		this.GBDefinicion.Controls.Add(this.CHValorizable);
		this.GBDefinicion.Controls.Add(this.GroupBox2);
		this.GBDefinicion.Controls.Add(this.TBLetra);
		this.GBDefinicion.Controls.Add(this.DGVInstancias);
		this.GBDefinicion.Controls.Add(this.LReplicas);
		this.GBDefinicion.Controls.Add(this.TBReplicas);
		this.GBDefinicion.Controls.Add(this.TBAsociado2);
		this.GBDefinicion.Controls.Add(this.TBAsociado1);
		this.GBDefinicion.Controls.Add(this.Label11);
		this.GBDefinicion.Controls.Add(this.Label12);
		this.GBDefinicion.Controls.Add(this.GBEP);
		this.GBDefinicion.Controls.Add(this.CBGrupo);
		this.GBDefinicion.Controls.Add(this.CHC);
		this.GBDefinicion.Controls.Add(this.CHComunicable);
		this.GBDefinicion.Controls.Add(this.LMuestra);
		this.GBDefinicion.Controls.Add(this.Label14);
		this.GBDefinicion.Controls.Add(this.TBCompacto);
		this.GBDefinicion.Controls.Add(this.GBVarios);
		this.GBDefinicion.Controls.Add(this.TBAdjunto);
		this.GBDefinicion.Controls.Add(this.CBAdjunto);
		this.GBDefinicion.Controls.Add(this.LAdjunto);
		this.GBDefinicion.Controls.Add(this.LCateg);
		this.GBDefinicion.Controls.Add(this.LSubSec);
		this.GBDefinicion.Controls.Add(this.TBGenerico);
		this.GBDefinicion.Controls.Add(this.TBSigla);
		this.GBDefinicion.Controls.Add(this.TBNombre);
		this.GBDefinicion.Controls.Add(this.TBCodigo);
		this.GBDefinicion.Controls.Add(this.LGener);
		this.GBDefinicion.Controls.Add(this.LSec);
		this.GBDefinicion.Controls.Add(this.Label3);
		this.GBDefinicion.Controls.Add(this.Label2);
		this.GBDefinicion.Controls.Add(this.Label1);
		this.GBDefinicion.Controls.Add(this.GBInforme);
		this.GBDefinicion.Controls.Add(this.TBTipo);
		this.GBDefinicion.Controls.Add(this._CBTipo);
		this.GBDefinicion.Controls.Add(this.CHHabilitado);
		this.GBDefinicion.Controls.Add(this.TBSeccion);
		this.GBDefinicion.Controls.Add(this.TBSubSeccion);
		this.GBDefinicion.Controls.Add(this.TBCategoria);
		this.GBDefinicion.Controls.Add(this.TBMuestra);
		this.GBDefinicion.Controls.Add(this.CBSeccion);
		this.GBDefinicion.Controls.Add(this.CBSubSeccion);
		this.GBDefinicion.Controls.Add(this.CBCategoria);
		this.GBDefinicion.Controls.Add(this.CBMuestra);
		this.GBDefinicion.Controls.Add(this.CHUrgente);
		this.GBDefinicion.Controls.Add(this.TBSeleccion);
		this.GBDefinicion.Controls.Add(this.CBSeleccion);
		this.GBDefinicion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBDefinicion = this.GBDefinicion;
		location = new System.Drawing.Point(8, 25);
		gBDefinicion.Location = location;
		this.GBDefinicion.Name = "GBDefinicion";
		System.Windows.Forms.GroupBox gBDefinicion2 = this.GBDefinicion;
		size = new System.Drawing.Size(992, 240);
		gBDefinicion2.Size = size;
		this.GBDefinicion.TabIndex = 1;
		this.GBDefinicion.TabStop = false;
		this.GBDefinicion.Text = "Definición";
		this.CHCat.AutoSize = true;
		this.CHCat.Enabled = false;
		System.Windows.Forms.CheckBox cHCat = this.CHCat;
		location = new System.Drawing.Point(424, 64);
		cHCat.Location = location;
		this.CHCat.Name = "CHCat";
		System.Windows.Forms.CheckBox cHCat2 = this.CHCat;
		size = new System.Drawing.Size(15, 14);
		cHCat2.Size = size;
		this.CHCat.TabIndex = 261;
		this.CHCat.UseVisualStyleBackColor = true;
		this.LSeleccion.AutoSize = true;
		System.Windows.Forms.Label lSeleccion = this.LSeleccion;
		location = new System.Drawing.Point(6, 168);
		lSeleccion.Location = location;
		this.LSeleccion.Name = "LSeleccion";
		System.Windows.Forms.Label lSeleccion2 = this.LSeleccion;
		size = new System.Drawing.Size(61, 13);
		lSeleccion2.Size = size;
		this.LSeleccion.TabIndex = 258;
		this.LSeleccion.Text = "Selección";
		this.CHSoloVal.AutoSize = true;
		System.Windows.Forms.CheckBox cHSoloVal = this.CHSoloVal;
		location = new System.Drawing.Point(962, 119);
		cHSoloVal.Location = location;
		this.CHSoloVal.Name = "CHSoloVal";
		System.Windows.Forms.CheckBox cHSoloVal2 = this.CHSoloVal;
		size = new System.Drawing.Size(15, 14);
		cHSoloVal2.Size = size;
		this.CHSoloVal.TabIndex = 257;
		this.CHSoloVal.UseVisualStyleBackColor = true;
		this.CHDesvalidable.AutoSize = true;
		System.Windows.Forms.CheckBox cHDesvalidable = this.CHDesvalidable;
		location = new System.Drawing.Point(868, 118);
		cHDesvalidable.Location = location;
		this.CHDesvalidable.Name = "CHDesvalidable";
		System.Windows.Forms.CheckBox cHDesvalidable2 = this.CHDesvalidable;
		size = new System.Drawing.Size(97, 17);
		cHDesvalidable2.Size = size;
		this.CHDesvalidable.TabIndex = 75;
		this.CHDesvalidable.Text = "desvalidable";
		this.CHDesvalidable.UseVisualStyleBackColor = true;
		this.CHRecepcionable.AutoSize = true;
		System.Windows.Forms.CheckBox cHRecepcionable = this.CHRecepcionable;
		location = new System.Drawing.Point(868, 103);
		cHRecepcionable.Location = location;
		this.CHRecepcionable.Name = "CHRecepcionable";
		System.Windows.Forms.CheckBox cHRecepcionable2 = this.CHRecepcionable;
		size = new System.Drawing.Size(105, 17);
		cHRecepcionable2.Size = size;
		this.CHRecepcionable.TabIndex = 72;
		this.CHRecepcionable.Text = "recepcionable";
		this.CHRecepcionable.UseVisualStyleBackColor = true;
		this.CHControlable.AutoSize = true;
		System.Windows.Forms.CheckBox cHControlable = this.CHControlable;
		location = new System.Drawing.Point(868, 88);
		cHControlable.Location = location;
		this.CHControlable.Name = "CHControlable";
		System.Windows.Forms.CheckBox cHControlable2 = this.CHControlable;
		size = new System.Drawing.Size(89, 17);
		cHControlable2.Size = size;
		this.CHControlable.TabIndex = 71;
		this.CHControlable.Text = "controlable";
		this.CHControlable.UseVisualStyleBackColor = true;
		this.CHRep2.AutoSize = true;
		System.Windows.Forms.CheckBox cHRep = this.CHRep2;
		location = new System.Drawing.Point(962, 74);
		cHRep.Location = location;
		this.CHRep2.Name = "CHRep2";
		System.Windows.Forms.CheckBox cHRep2 = this.CHRep2;
		size = new System.Drawing.Size(15, 14);
		cHRep2.Size = size;
		this.CHRep2.TabIndex = 79;
		this.CHRep2.UseVisualStyleBackColor = true;
		this.CHRepetible.AutoSize = true;
		System.Windows.Forms.CheckBox cHRepetible = this.CHRepetible;
		location = new System.Drawing.Point(868, 73);
		cHRepetible.Location = location;
		this.CHRepetible.Name = "CHRepetible";
		System.Windows.Forms.CheckBox cHRepetible2 = this.CHRepetible;
		size = new System.Drawing.Size(76, 17);
		cHRepetible2.Size = size;
		this.CHRepetible.TabIndex = 67;
		this.CHRepetible.Text = "repetible";
		this.CHRepetible.UseVisualStyleBackColor = true;
		this.CHDesg2.AutoSize = true;
		System.Windows.Forms.CheckBox cHDesg = this.CHDesg2;
		location = new System.Drawing.Point(962, 59);
		cHDesg.Location = location;
		this.CHDesg2.Name = "CHDesg2";
		System.Windows.Forms.CheckBox cHDesg2 = this.CHDesg2;
		size = new System.Drawing.Size(15, 14);
		cHDesg2.Size = size;
		this.CHDesg2.TabIndex = 133;
		this.CHDesg2.UseVisualStyleBackColor = true;
		this.CHDesglosable.AutoSize = true;
		System.Windows.Forms.CheckBox cHDesglosable = this.CHDesglosable;
		location = new System.Drawing.Point(868, 58);
		cHDesglosable.Location = location;
		this.CHDesglosable.Name = "CHDesglosable";
		System.Windows.Forms.CheckBox cHDesglosable2 = this.CHDesglosable;
		size = new System.Drawing.Size(93, 17);
		cHDesglosable2.Size = size;
		this.CHDesglosable.TabIndex = 32;
		this.CHDesglosable.Text = "desglosable";
		this.CHDesglosable.UseVisualStyleBackColor = true;
		this.CHDerivable.AutoSize = true;
		System.Windows.Forms.CheckBox cHDerivable = this.CHDerivable;
		location = new System.Drawing.Point(868, 43);
		cHDerivable.Location = location;
		this.CHDerivable.Name = "CHDerivable";
		System.Windows.Forms.CheckBox cHDerivable2 = this.CHDerivable;
		size = new System.Drawing.Size(79, 17);
		cHDerivable2.Size = size;
		this.CHDerivable.TabIndex = 68;
		this.CHDerivable.Text = "derivable";
		this.CHDerivable.UseVisualStyleBackColor = true;
		this.CHValorizable.AutoSize = true;
		System.Windows.Forms.CheckBox cHValorizable = this.CHValorizable;
		location = new System.Drawing.Point(868, 28);
		cHValorizable.Location = location;
		this.CHValorizable.Name = "CHValorizable";
		System.Windows.Forms.CheckBox cHValorizable2 = this.CHValorizable;
		size = new System.Drawing.Size(88, 17);
		cHValorizable2.Size = size;
		this.CHValorizable.TabIndex = 6;
		this.CHValorizable.Text = "valorizable";
		this.CHValorizable.UseVisualStyleBackColor = true;
		this.GroupBox2.Controls.Add(this.CHRestWeb2);
		this.GroupBox2.Controls.Add(this.CHRestCor);
		this.GroupBox2.Controls.Add(this.CHRestRes);
		this.GroupBox2.Controls.Add(this.CHRestSel);
		this.GroupBox2.Controls.Add(this.CHRestEst);
		this.GroupBox2.Controls.Add(this.CHRestImp);
		this.GroupBox2.Controls.Add(this.CHRestWeb);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox2;
		location = new System.Drawing.Point(861, 133);
		groupBox.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox2;
		size = new System.Drawing.Size(131, 64);
		groupBox2.Size = size;
		this.GroupBox2.TabIndex = 136;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "restringible";
		this.CHRestWeb2.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestWeb = this.CHRestWeb2;
		location = new System.Drawing.Point(115, 31);
		cHRestWeb.Location = location;
		this.CHRestWeb2.Name = "CHRestWeb2";
		System.Windows.Forms.CheckBox cHRestWeb2 = this.CHRestWeb2;
		size = new System.Drawing.Size(15, 14);
		cHRestWeb2.Size = size;
		this.CHRestWeb2.TabIndex = 256;
		this.CHRestWeb2.UseVisualStyleBackColor = true;
		this.CHRestCor.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestCor = this.CHRestCor;
		location = new System.Drawing.Point(67, 46);
		cHRestCor.Location = location;
		this.CHRestCor.Name = "CHRestCor";
		System.Windows.Forms.CheckBox cHRestCor2 = this.CHRestCor;
		size = new System.Drawing.Size(63, 17);
		cHRestCor2.Size = size;
		this.CHRestCor.TabIndex = 137;
		this.CHRestCor.Text = "correo";
		this.CHRestCor.UseVisualStyleBackColor = true;
		this.CHRestRes.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestRes = this.CHRestRes;
		location = new System.Drawing.Point(67, 14);
		cHRestRes.Location = location;
		this.CHRestRes.Name = "CHRestRes";
		System.Windows.Forms.CheckBox cHRestRes2 = this.CHRestRes;
		size = new System.Drawing.Size(62, 17);
		cHRestRes2.Size = size;
		this.CHRestRes.TabIndex = 136;
		this.CHRestRes.Text = "result.";
		this.CHRestRes.UseVisualStyleBackColor = true;
		this.CHRestSel.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestSel = this.CHRestSel;
		location = new System.Drawing.Point(7, 14);
		cHRestSel.Location = location;
		this.CHRestSel.Name = "CHRestSel";
		System.Windows.Forms.CheckBox cHRestSel2 = this.CHRestSel;
		size = new System.Drawing.Size(59, 17);
		cHRestSel2.Size = size;
		this.CHRestSel.TabIndex = 5;
		this.CHRestSel.Text = "selec.";
		this.CHRestSel.UseVisualStyleBackColor = true;
		this.CHRestEst.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestEst = this.CHRestEst;
		location = new System.Drawing.Point(7, 46);
		cHRestEst.Location = location;
		this.CHRestEst.Name = "CHRestEst";
		System.Windows.Forms.CheckBox cHRestEst2 = this.CHRestEst;
		size = new System.Drawing.Size(61, 17);
		cHRestEst2.Size = size;
		this.CHRestEst.TabIndex = 135;
		this.CHRestEst.Text = "estad.";
		this.CHRestEst.UseVisualStyleBackColor = true;
		this.CHRestImp.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestImp = this.CHRestImp;
		location = new System.Drawing.Point(7, 30);
		cHRestImp.Location = location;
		this.CHRestImp.Name = "CHRestImp";
		System.Windows.Forms.CheckBox cHRestImp2 = this.CHRestImp;
		size = new System.Drawing.Size(54, 17);
		cHRestImp2.Size = size;
		this.CHRestImp.TabIndex = 134;
		this.CHRestImp.Text = "impr.";
		this.CHRestImp.UseVisualStyleBackColor = true;
		this.CHRestWeb.AutoSize = true;
		System.Windows.Forms.CheckBox cHRestWeb3 = this.CHRestWeb;
		location = new System.Drawing.Point(67, 30);
		cHRestWeb3.Location = location;
		this.CHRestWeb.Name = "CHRestWeb";
		System.Windows.Forms.CheckBox cHRestWeb4 = this.CHRestWeb;
		size = new System.Drawing.Size(49, 17);
		cHRestWeb4.Size = size;
		this.CHRestWeb.TabIndex = 7;
		this.CHRestWeb.Text = "web";
		this.CHRestWeb.UseVisualStyleBackColor = true;
		this.TBLetra.BackColor = System.Drawing.SystemColors.Control;
		this.TBLetra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBLetra.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBLetra = this.TBLetra;
		location = new System.Drawing.Point(333, 39);
		tBLetra.Location = location;
		this.TBLetra.MaxLength = 1;
		this.TBLetra.Name = "TBLetra";
		this.TBLetra.ReadOnly = true;
		System.Windows.Forms.TextBox tBLetra2 = this.TBLetra;
		size = new System.Drawing.Size(20, 23);
		tBLetra2.Size = size;
		this.TBLetra.TabIndex = 131;
		this.TBLetra.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.DGVInstancias.AllowUserToAddRows = false;
		this.DGVInstancias.AllowUserToDeleteRows = false;
		this.DGVInstancias.AllowUserToOrderColumns = true;
		this.DGVInstancias.BackgroundColor = System.Drawing.Color.Ivory;
		this.DGVInstancias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVInstancias = this.DGVInstancias;
		location = new System.Drawing.Point(391, 121);
		dGVInstancias.Location = location;
		this.DGVInstancias.Name = "DGVInstancias";
		this.DGVInstancias.ReadOnly = true;
		this.DGVInstancias.RowHeadersWidth = 4;
		this.DGVInstancias.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this.DGVInstancias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVInstancias2 = this.DGVInstancias;
		size = new System.Drawing.Size(205, 67);
		dGVInstancias2.Size = size;
		this.DGVInstancias.TabIndex = 130;
		this.LReplicas.AutoSize = true;
		System.Windows.Forms.Label lReplicas = this.LReplicas;
		location = new System.Drawing.Point(71, 3);
		lReplicas.Location = location;
		this.LReplicas.Name = "LReplicas";
		System.Windows.Forms.Label lReplicas2 = this.LReplicas;
		size = new System.Drawing.Size(54, 13);
		lReplicas2.Size = size;
		this.LReplicas.TabIndex = 76;
		this.LReplicas.Text = "Réplicas";
		this.LReplicas.Visible = false;
		this.TBReplicas.BackColor = System.Drawing.SystemColors.Control;
		this.TBReplicas.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBReplicas.Enabled = false;
		this.TBReplicas.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBReplicas = this.TBReplicas;
		location = new System.Drawing.Point(142, -8);
		tBReplicas.Location = location;
		this.TBReplicas.MaxLength = 2;
		this.TBReplicas.Name = "TBReplicas";
		this.TBReplicas.ReadOnly = true;
		System.Windows.Forms.TextBox tBReplicas2 = this.TBReplicas;
		size = new System.Drawing.Size(37, 23);
		tBReplicas2.Size = size;
		this.TBReplicas.TabIndex = 77;
		this.TBReplicas.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBReplicas.Visible = false;
		this.TBAsociado2.BackColor = System.Drawing.SystemColors.Control;
		this.TBAsociado2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAsociado2.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAsociado = this.TBAsociado2;
		location = new System.Drawing.Point(183, 114);
		tBAsociado.Location = location;
		this.TBAsociado2.MaxLength = 50;
		this.TBAsociado2.Name = "TBAsociado2";
		this.TBAsociado2.ReadOnly = true;
		System.Windows.Forms.TextBox tBAsociado2 = this.TBAsociado2;
		size = new System.Drawing.Size(109, 23);
		tBAsociado2.Size = size;
		this.TBAsociado2.TabIndex = 73;
		this.TBAsociado1.BackColor = System.Drawing.SystemColors.Control;
		this.TBAsociado1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAsociado1.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAsociado3 = this.TBAsociado1;
		location = new System.Drawing.Point(74, 114);
		tBAsociado3.Location = location;
		this.TBAsociado1.MaxLength = 50;
		this.TBAsociado1.Name = "TBAsociado1";
		this.TBAsociado1.ReadOnly = true;
		System.Windows.Forms.TextBox tBAsociado4 = this.TBAsociado1;
		size = new System.Drawing.Size(105, 23);
		tBAsociado4.Size = size;
		this.TBAsociado1.TabIndex = 69;
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label11;
		location = new System.Drawing.Point(6, 118);
		label3.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label4 = this.Label11;
		size = new System.Drawing.Size(58, 13);
		label4.Size = size;
		this.Label11.TabIndex = 70;
		this.Label11.Text = "Asociado";
		this.Label12.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label12;
		location = new System.Drawing.Point(200, 18);
		label5.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label6 = this.Label12;
		size = new System.Drawing.Size(31, 13);
		label6.Size = size;
		this.Label12.TabIndex = 64;
		this.Label12.Text = "Tipo";
		this.GBEP.Controls.Add(this.GroupBox1);
		this.GBEP.Controls.Add(this.TBElementos);
		System.Windows.Forms.GroupBox gBEP = this.GBEP;
		location = new System.Drawing.Point(304, 107);
		gBEP.Location = location;
		this.GBEP.Name = "GBEP";
		System.Windows.Forms.GroupBox gBEP2 = this.GBEP;
		size = new System.Drawing.Size(81, 82);
		gBEP2.Size = size;
		this.GBEP.TabIndex = 63;
		this.GBEP.TabStop = false;
		this.GBEP.Text = "Elementos";
		this.GroupBox1.Controls.Add(this.TBParametros);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox1;
		location = new System.Drawing.Point(0, 38);
		groupBox3.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox1;
		size = new System.Drawing.Size(88, 44);
		groupBox4.Size = size;
		this.GroupBox1.TabIndex = 61;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Parámetros";
		this.TBParametros.BackColor = System.Drawing.SystemColors.Control;
		this.TBParametros.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBParametros.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBParametros = this.TBParametros;
		location = new System.Drawing.Point(21, 14);
		tBParametros.Location = location;
		this.TBParametros.MaxLength = 3;
		this.TBParametros.Name = "TBParametros";
		this.TBParametros.ReadOnly = true;
		System.Windows.Forms.TextBox tBParametros2 = this.TBParametros;
		size = new System.Drawing.Size(37, 23);
		tBParametros2.Size = size;
		this.TBParametros.TabIndex = 62;
		this.TBParametros.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBElementos.BackColor = System.Drawing.SystemColors.Control;
		this.TBElementos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElementos.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElementos = this.TBElementos;
		location = new System.Drawing.Point(21, 14);
		tBElementos.Location = location;
		this.TBElementos.MaxLength = 3;
		this.TBElementos.Name = "TBElementos";
		this.TBElementos.ReadOnly = true;
		System.Windows.Forms.TextBox tBElementos2 = this.TBElementos;
		size = new System.Drawing.Size(37, 23);
		tBElementos2.Size = size;
		this.TBElementos.TabIndex = 60;
		this.TBElementos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CBGrupo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBGrupo.FormattingEnabled = true;
		this.CBGrupo.Items.AddRange(new object[5] { "", "Hematología", "Química", "Hormonas", "Orina" });
		System.Windows.Forms.ComboBox cBGrupo = this.CBGrupo;
		location = new System.Drawing.Point(886, 214);
		cBGrupo.Location = location;
		this.CBGrupo.Name = "CBGrupo";
		System.Windows.Forms.ComboBox cBGrupo2 = this.CBGrupo;
		size = new System.Drawing.Size(94, 21);
		cBGrupo2.Size = size;
		this.CBGrupo.TabIndex = 57;
		this.CHC.AutoSize = true;
		System.Windows.Forms.CheckBox cHC = this.CHC;
		location = new System.Drawing.Point(219, 143);
		cHC.Location = location;
		this.CHC.Name = "CHC";
		System.Windows.Forms.CheckBox cHC2 = this.CHC;
		size = new System.Drawing.Size(76, 17);
		cHC2.Size = size;
		this.CHC.TabIndex = 55;
		this.CHC.Text = "sin costo";
		this.CHC.UseVisualStyleBackColor = true;
		this.CHComunicable.AutoSize = true;
		System.Windows.Forms.CheckBox cHComunicable = this.CHComunicable;
		location = new System.Drawing.Point(868, 199);
		cHComunicable.Location = location;
		this.CHComunicable.Name = "CHComunicable";
		System.Windows.Forms.CheckBox cHComunicable2 = this.CHComunicable;
		size = new System.Drawing.Size(97, 17);
		cHComunicable2.Size = size;
		this.CHComunicable.TabIndex = 54;
		this.CHComunicable.Text = "comunicable";
		this.CHComunicable.UseVisualStyleBackColor = true;
		this.LMuestra.AutoSize = true;
		System.Windows.Forms.Label lMuestra = this.LMuestra;
		location = new System.Drawing.Point(360, 94);
		lMuestra.Location = location;
		this.LMuestra.Name = "LMuestra";
		System.Windows.Forms.Label lMuestra2 = this.LMuestra;
		size = new System.Drawing.Size(65, 13);
		lMuestra2.Size = size;
		this.LMuestra.TabIndex = 51;
		this.LMuestra.Text = "T. Muestra";
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label14;
		location = new System.Drawing.Point(6, 93);
		label7.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label8 = this.Label14;
		size = new System.Drawing.Size(65, 13);
		label8.Size = size;
		this.Label14.TabIndex = 44;
		this.Label14.Text = "Compacto";
		this.TBCompacto.BackColor = System.Drawing.SystemColors.Control;
		this.TBCompacto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCompacto.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCompacto = this.TBCompacto;
		location = new System.Drawing.Point(74, 89);
		tBCompacto.Location = location;
		this.TBCompacto.MaxLength = 50;
		this.TBCompacto.Name = "TBCompacto";
		this.TBCompacto.ReadOnly = true;
		System.Windows.Forms.TextBox tBCompacto2 = this.TBCompacto;
		size = new System.Drawing.Size(218, 23);
		tBCompacto2.Size = size;
		this.TBCompacto.TabIndex = 3;
		this.GBVarios.Controls.Add(this.Label22);
		this.GBVarios.Controls.Add(this.Label21);
		this.GBVarios.Controls.Add(this.TBRango);
		this.GBVarios.Controls.Add(this._BCero);
		this.GBVarios.Controls.Add(this.Label16);
		this.GBVarios.Controls.Add(this.Label5);
		this.GBVarios.Controls.Add(this.CHEnt);
		this.GBVarios.Controls.Add(this.CHAbs);
		this.GBVarios.Controls.Add(this.TBCupos);
		this.GBVarios.Controls.Add(this.Label13);
		this.GBVarios.Controls.Add(this.Label9);
		this.GBVarios.Controls.Add(this.TBFactor);
		this.GBVarios.Controls.Add(this.Label6);
		this.GBVarios.Controls.Add(this.TBAviso);
		this.GBVarios.Controls.Add(this.Label15);
		this.GBVarios.Controls.Add(this.Label7);
		this.GBVarios.Controls.Add(this.TBPlazo);
		this.GBVarios.Controls.Add(this.TBEntrega);
		this.GBVarios.Controls.Add(this.TBIndic);
		this.GBVarios.Controls.Add(this._LBPrestaciones);
		this.GBVarios.Controls.Add(this._DGVEstadistica);
		System.Windows.Forms.GroupBox gBVarios = this.GBVarios;
		location = new System.Drawing.Point(604, 0);
		gBVarios.Location = location;
		this.GBVarios.Name = "GBVarios";
		System.Windows.Forms.GroupBox gBVarios2 = this.GBVarios;
		size = new System.Drawing.Size(258, 197);
		gBVarios2.Size = size;
		this.GBVarios.TabIndex = 41;
		this.GBVarios.TabStop = false;
		this.GBVarios.Text = "Varios";
		this.Label22.AutoSize = true;
		this.Label22.Font = new System.Drawing.Font("Centaur", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label22;
		location = new System.Drawing.Point(143, 49);
		label9.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label10 = this.Label22;
		size = new System.Drawing.Size(34, 15);
		label10.Size = size;
		this.Label22.TabIndex = 161;
		this.Label22.Text = "(años)";
		this.Label21.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label21;
		location = new System.Drawing.Point(139, 36);
		label11.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label12 = this.Label21;
		size = new System.Drawing.Size(43, 13);
		label12.Size = size;
		this.Label21.TabIndex = 159;
		this.Label21.Text = "Rango";
		this.TBRango.BackColor = System.Drawing.SystemColors.Control;
		this.TBRango.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBRango.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRango = this.TBRango;
		location = new System.Drawing.Point(182, 39);
		tBRango.Location = location;
		this.TBRango.MaxLength = 25;
		this.TBRango.Name = "TBRango";
		this.TBRango.ReadOnly = true;
		System.Windows.Forms.TextBox tBRango2 = this.TBRango;
		size = new System.Drawing.Size(69, 23);
		tBRango2.Size = size;
		this.TBRango.TabIndex = 160;
		this._BCero.BackColor = System.Drawing.SystemColors.Control;
		this._BCero.Enabled = false;
		this._BCero.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bCero = this._BCero;
		location = new System.Drawing.Point(70, 103);
		bCero.Location = location;
		this._BCero.Name = "BCero";
		System.Windows.Forms.Button bCero2 = this._BCero;
		size = new System.Drawing.Size(18, 16);
		bCero2.Size = size;
		this._BCero.TabIndex = 158;
		this._BCero.Text = "°";
		this._BCero.UseVisualStyleBackColor = false;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label16;
		location = new System.Drawing.Point(5, 107);
		label13.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label14 = this.Label16;
		size = new System.Drawing.Size(67, 13);
		label14.Size = size;
		this.Label16.TabIndex = 132;
		this.Label16.Text = "Estadística";
		this.Label5.AutoSize = true;
		System.Windows.Forms.Label label15 = this.Label5;
		location = new System.Drawing.Point(171, 93);
		label15.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label16 = this.Label5;
		size = new System.Drawing.Size(43, 13);
		label16.Size = size;
		this.Label5.TabIndex = 82;
		this.Label5.Text = "Cupos";
		this.CHEnt.AutoSize = true;
		this.CHEnt.Enabled = false;
		System.Windows.Forms.CheckBox cHEnt = this.CHEnt;
		location = new System.Drawing.Point(124, 14);
		cHEnt.Location = location;
		this.CHEnt.Name = "CHEnt";
		System.Windows.Forms.CheckBox cHEnt2 = this.CHEnt;
		size = new System.Drawing.Size(15, 14);
		cHEnt2.Size = size;
		this.CHEnt.TabIndex = 81;
		this.CHEnt.UseVisualStyleBackColor = true;
		this.CHAbs.AutoSize = true;
		this.CHAbs.Enabled = false;
		System.Windows.Forms.CheckBox cHAbs = this.CHAbs;
		location = new System.Drawing.Point(124, 39);
		cHAbs.Location = location;
		this.CHAbs.Name = "CHAbs";
		System.Windows.Forms.CheckBox cHAbs2 = this.CHAbs;
		size = new System.Drawing.Size(15, 14);
		cHAbs2.Size = size;
		this.CHAbs.TabIndex = 80;
		this.CHAbs.UseVisualStyleBackColor = true;
		this.TBCupos.BackColor = System.Drawing.SystemColors.Control;
		this.TBCupos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCupos.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCupos = this.TBCupos;
		location = new System.Drawing.Point(216, 89);
		tBCupos.Location = location;
		this.TBCupos.MaxLength = 3;
		this.TBCupos.Name = "TBCupos";
		this.TBCupos.ReadOnly = true;
		System.Windows.Forms.TextBox tBCupos2 = this.TBCupos;
		size = new System.Drawing.Size(35, 23);
		tBCupos2.Size = size;
		this.TBCupos.TabIndex = 83;
		this.TBCupos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label13.AutoSize = true;
		System.Windows.Forms.Label label17 = this.Label13;
		location = new System.Drawing.Point(85, 93);
		label17.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label18 = this.Label13;
		size = new System.Drawing.Size(41, 13);
		label18.Size = size;
		this.Label13.TabIndex = 10;
		this.Label13.Text = "Factor";
		System.Windows.Forms.Label label19 = this.Label9;
		location = new System.Drawing.Point(5, 37);
		label19.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label20 = this.Label9;
		size = new System.Drawing.Size(74, 27);
		label20.Size = size;
		this.Label9.TabIndex = 10;
		this.Label9.Text = "Días Aviso Repetición";
		this.TBFactor.BackColor = System.Drawing.SystemColors.Control;
		this.TBFactor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBFactor.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBFactor = this.TBFactor;
		location = new System.Drawing.Point(127, 89);
		tBFactor.Location = location;
		this.TBFactor.MaxLength = 2;
		this.TBFactor.Name = "TBFactor";
		this.TBFactor.ReadOnly = true;
		System.Windows.Forms.TextBox tBFactor2 = this.TBFactor;
		size = new System.Drawing.Size(35, 23);
		tBFactor2.Size = size;
		this.TBFactor.TabIndex = 12;
		this.TBFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label6.AutoSize = true;
		System.Windows.Forms.Label label21 = this.Label6;
		location = new System.Drawing.Point(5, 18);
		label21.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label22 = this.Label6;
		size = new System.Drawing.Size(80, 13);
		label22.Size = size;
		this.Label6.TabIndex = 9;
		this.Label6.Text = "Días Entrega";
		this.TBAviso.BackColor = System.Drawing.SystemColors.Control;
		this.TBAviso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAviso.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAviso = this.TBAviso;
		location = new System.Drawing.Point(85, 39);
		tBAviso.Location = location;
		this.TBAviso.MaxLength = 3;
		this.TBAviso.Name = "TBAviso";
		this.TBAviso.ReadOnly = true;
		System.Windows.Forms.TextBox tBAviso2 = this.TBAviso;
		size = new System.Drawing.Size(37, 23);
		tBAviso2.Size = size;
		this.TBAviso.TabIndex = 12;
		this.TBAviso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label23 = this.Label15;
		location = new System.Drawing.Point(4, 69);
		label23.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label24 = this.Label15;
		size = new System.Drawing.Size(78, 13);
		label24.Size = size;
		this.Label15.TabIndex = 10;
		this.Label15.Text = "Indicaciones";
		this.Label7.AutoSize = true;
		System.Windows.Forms.Label label25 = this.Label7;
		location = new System.Drawing.Point(139, 18);
		label25.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label26 = this.Label7;
		size = new System.Drawing.Size(37, 13);
		label26.Size = size;
		this.Label7.TabIndex = 10;
		this.Label7.Text = "Plazo";
		this.TBPlazo.BackColor = System.Drawing.SystemColors.Control;
		this.TBPlazo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPlazo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPlazo = this.TBPlazo;
		location = new System.Drawing.Point(182, 14);
		tBPlazo.Location = location;
		this.TBPlazo.MaxLength = 25;
		this.TBPlazo.Name = "TBPlazo";
		this.TBPlazo.ReadOnly = true;
		System.Windows.Forms.TextBox tBPlazo2 = this.TBPlazo;
		size = new System.Drawing.Size(69, 23);
		tBPlazo2.Size = size;
		this.TBPlazo.TabIndex = 13;
		this.TBEntrega.BackColor = System.Drawing.SystemColors.Control;
		this.TBEntrega.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBEntrega.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEntrega = this.TBEntrega;
		location = new System.Drawing.Point(85, 14);
		tBEntrega.Location = location;
		this.TBEntrega.MaxLength = 3;
		this.TBEntrega.Name = "TBEntrega";
		this.TBEntrega.ReadOnly = true;
		System.Windows.Forms.TextBox tBEntrega2 = this.TBEntrega;
		size = new System.Drawing.Size(37, 23);
		tBEntrega2.Size = size;
		this.TBEntrega.TabIndex = 11;
		this.TBEntrega.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBIndic.BackColor = System.Drawing.SystemColors.Control;
		this.TBIndic.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBIndic.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBIndic = this.TBIndic;
		location = new System.Drawing.Point(85, 64);
		tBIndic.Location = location;
		this.TBIndic.MaxLength = 100;
		this.TBIndic.Name = "TBIndic";
		this.TBIndic.ReadOnly = true;
		System.Windows.Forms.TextBox tBIndic2 = this.TBIndic;
		size = new System.Drawing.Size(166, 23);
		tBIndic2.Size = size;
		this.TBIndic.TabIndex = 12;
		this._LBPrestaciones.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBPrestaciones.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBPrestaciones = this._LBPrestaciones;
		location = new System.Drawing.Point(72, 120);
		lBPrestaciones.Location = location;
		this._LBPrestaciones.Name = "LBPrestaciones";
		System.Windows.Forms.ListBox lBPrestaciones2 = this._LBPrestaciones;
		size = new System.Drawing.Size(179, 69);
		lBPrestaciones2.Size = size;
		this._LBPrestaciones.TabIndex = 133;
		this._LBPrestaciones.Visible = false;
		this._DGVEstadistica.AllowUserToOrderColumns = true;
		this._DGVEstadistica.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEstadistica.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		this._DGVEstadistica.ColumnHeadersVisible = false;
		System.Windows.Forms.DataGridView dGVEstadistica = this._DGVEstadistica;
		location = new System.Drawing.Point(8, 120);
		dGVEstadistica.Location = location;
		this._DGVEstadistica.Name = "DGVEstadistica";
		this._DGVEstadistica.ReadOnly = true;
		this._DGVEstadistica.RowHeadersVisible = false;
		this._DGVEstadistica.RowHeadersWidth = 4;
		this._DGVEstadistica.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEstadistica.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVEstadistica2 = this._DGVEstadistica;
		size = new System.Drawing.Size(243, 69);
		dGVEstadistica2.Size = size;
		this._DGVEstadistica.TabIndex = 131;
		this.TBAdjunto.BackColor = System.Drawing.SystemColors.Control;
		this.TBAdjunto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAdjunto.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAdjunto = this.TBAdjunto;
		location = new System.Drawing.Point(74, 139);
		tBAdjunto.Location = location;
		this.TBAdjunto.MaxLength = 50;
		this.TBAdjunto.Name = "TBAdjunto";
		this.TBAdjunto.ReadOnly = true;
		System.Windows.Forms.TextBox tBAdjunto2 = this.TBAdjunto;
		size = new System.Drawing.Size(141, 23);
		tBAdjunto2.Size = size;
		this.TBAdjunto.TabIndex = 5;
		this.CBAdjunto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBAdjunto.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBAdjunto = this.CBAdjunto;
		location = new System.Drawing.Point(74, 140);
		cBAdjunto.Location = location;
		this.CBAdjunto.Name = "CBAdjunto";
		System.Windows.Forms.ComboBox cBAdjunto2 = this.CBAdjunto;
		size = new System.Drawing.Size(141, 21);
		cBAdjunto2.Size = size;
		this.CBAdjunto.TabIndex = 36;
		this.CBAdjunto.Visible = false;
		this.LAdjunto.AutoSize = true;
		System.Windows.Forms.Label lAdjunto = this.LAdjunto;
		location = new System.Drawing.Point(6, 144);
		lAdjunto.Location = location;
		this.LAdjunto.Name = "LAdjunto";
		System.Windows.Forms.Label lAdjunto2 = this.LAdjunto;
		size = new System.Drawing.Size(51, 13);
		lAdjunto2.Size = size;
		this.LAdjunto.TabIndex = 34;
		this.LAdjunto.Text = "Adjunto";
		this.LCateg.AutoSize = true;
		System.Windows.Forms.Label lCateg = this.LCateg;
		location = new System.Drawing.Point(360, 69);
		lCateg.Location = location;
		this.LCateg.Name = "LCateg";
		System.Windows.Forms.Label lCateg2 = this.LCateg;
		size = new System.Drawing.Size(63, 13);
		lCateg2.Size = size;
		this.LCateg.TabIndex = 27;
		this.LCateg.Text = "Categoría";
		this.LSubSec.AutoSize = true;
		System.Windows.Forms.Label lSubSec = this.LSubSec;
		location = new System.Drawing.Point(360, 43);
		lSubSec.Location = location;
		this.LSubSec.Name = "LSubSec";
		System.Windows.Forms.Label lSubSec2 = this.LSubSec;
		size = new System.Drawing.Size(73, 13);
		lSubSec2.Size = size;
		this.LSubSec.TabIndex = 25;
		this.LSubSec.Text = "SubSección";
		this.TBGenerico.BackColor = System.Drawing.SystemColors.Control;
		this.TBGenerico.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBGenerico.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBGenerico = this.TBGenerico;
		location = new System.Drawing.Point(237, 64);
		tBGenerico.Location = location;
		this.TBGenerico.MaxLength = 15;
		this.TBGenerico.Name = "TBGenerico";
		this.TBGenerico.ReadOnly = true;
		System.Windows.Forms.TextBox tBGenerico2 = this.TBGenerico;
		size = new System.Drawing.Size(116, 23);
		tBGenerico2.Size = size;
		this.TBGenerico.TabIndex = 4;
		this.TBSigla.BackColor = System.Drawing.SystemColors.Control;
		this.TBSigla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSigla.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSigla = this.TBSigla;
		location = new System.Drawing.Point(74, 64);
		tBSigla.Location = location;
		this.TBSigla.MaxLength = 15;
		this.TBSigla.Name = "TBSigla";
		this.TBSigla.ReadOnly = true;
		System.Windows.Forms.TextBox tBSigla2 = this.TBSigla;
		size = new System.Drawing.Size(84, 23);
		tBSigla2.Size = size;
		this.TBSigla.TabIndex = 2;
		this.TBNombre.BackColor = System.Drawing.SystemColors.Control;
		this.TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBNombre.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(74, 39);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		this.TBNombre.ReadOnly = true;
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(257, 23);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 1;
		this.TBCodigo.BackColor = System.Drawing.SystemColors.Control;
		this.TBCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCodigo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this.TBCodigo;
		location = new System.Drawing.Point(74, 14);
		tBCodigo.Location = location;
		this.TBCodigo.MaxLength = 15;
		this.TBCodigo.Name = "TBCodigo";
		this.TBCodigo.ReadOnly = true;
		System.Windows.Forms.TextBox tBCodigo2 = this.TBCodigo;
		size = new System.Drawing.Size(105, 23);
		tBCodigo2.Size = size;
		this.TBCodigo.TabIndex = 0;
		this.LGener.AutoSize = true;
		System.Windows.Forms.Label lGener = this.LGener;
		location = new System.Drawing.Point(175, 68);
		lGener.Location = location;
		this.LGener.Name = "LGener";
		System.Windows.Forms.Label lGener2 = this.LGener;
		size = new System.Drawing.Size(58, 13);
		lGener2.Size = size;
		this.LGener.TabIndex = 11;
		this.LGener.Text = "Genérico";
		this.LSec.AutoSize = true;
		System.Windows.Forms.Label lSec = this.LSec;
		location = new System.Drawing.Point(360, 18);
		lSec.Location = location;
		this.LSec.Name = "LSec";
		System.Windows.Forms.Label lSec2 = this.LSec;
		size = new System.Drawing.Size(51, 13);
		lSec2.Size = size;
		this.LSec.TabIndex = 3;
		this.LSec.Text = "Sección";
		this.Label3.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label3;
		location = new System.Drawing.Point(6, 43);
		label27.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label28 = this.Label3;
		size = new System.Drawing.Size(52, 13);
		label28.Size = size;
		this.Label3.TabIndex = 2;
		this.Label3.Text = "Nombre";
		this.Label2.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label2;
		location = new System.Drawing.Point(6, 68);
		label29.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label30 = this.Label2;
		size = new System.Drawing.Size(35, 13);
		label30.Size = size;
		this.Label2.TabIndex = 1;
		this.Label2.Text = "Sigla";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label1;
		location = new System.Drawing.Point(6, 18);
		label31.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label32 = this.Label1;
		size = new System.Drawing.Size(47, 13);
		label32.Size = size;
		this.Label1.TabIndex = 0;
		this.Label1.Text = "Código";
		this.GBInforme.Controls.Add(this.CHEst);
		this.GBInforme.Controls.Add(this.CBSubGrupo);
		this.GBInforme.Controls.Add(this.Label10);
		this.GBInforme.Controls.Add(this.CBPieP);
		this.GBInforme.Controls.Add(this.RBPieP);
		this.GBInforme.Controls.Add(this.TBPrior);
		this.GBInforme.Controls.Add(this.Label8);
		this.GBInforme.Controls.Add(this.RBExtendidoA);
		this.GBInforme.Controls.Add(this.RBUnicoA);
		this.GBInforme.Controls.Add(this.RBCualquieraA);
		this.GBInforme.Controls.Add(this.RBSeccionA);
		this.GBInforme.Enabled = false;
		System.Windows.Forms.GroupBox gBInforme = this.GBInforme;
		location = new System.Drawing.Point(6, 188);
		gBInforme.Location = location;
		this.GBInforme.Name = "GBInforme";
		System.Windows.Forms.GroupBox gBInforme2 = this.GBInforme;
		size = new System.Drawing.Size(850, 47);
		gBInforme2.Size = size;
		this.GBInforme.TabIndex = 90;
		this.GBInforme.TabStop = false;
		this.GBInforme.Text = "Informe";
		this.CBSubGrupo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSubGrupo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSubGrupo = this.CBSubGrupo;
		location = new System.Drawing.Point(190, 15);
		cBSubGrupo.Location = location;
		this.CBSubGrupo.Name = "CBSubGrupo";
		System.Windows.Forms.ComboBox cBSubGrupo2 = this.CBSubGrupo;
		size = new System.Drawing.Size(117, 21);
		cBSubGrupo2.Size = size;
		this.CBSubGrupo.TabIndex = 146;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label10;
		location = new System.Drawing.Point(123, 18);
		label33.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label34 = this.Label10;
		size = new System.Drawing.Size(64, 13);
		label34.Size = size;
		this.Label10.TabIndex = 145;
		this.Label10.Text = "SubGrupo";
		this.CBPieP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPieP.FormattingEnabled = true;
		this.CBPieP.Items.AddRange(new object[3] { "", "1F", "2F" });
		System.Windows.Forms.ComboBox cBPieP = this.CBPieP;
		location = new System.Drawing.Point(797, 10);
		cBPieP.Location = location;
		this.CBPieP.Name = "CBPieP";
		System.Windows.Forms.ComboBox cBPieP2 = this.CBPieP;
		size = new System.Drawing.Size(43, 21);
		cBPieP2.Size = size;
		this.CBPieP.TabIndex = 144;
		this.RBPieP.AutoSize = true;
		System.Windows.Forms.RadioButton rBPieP = this.RBPieP;
		location = new System.Drawing.Point(629, 10);
		rBPieP.Location = location;
		this.RBPieP.Name = "RBPieP";
		System.Windows.Forms.RadioButton rBPieP2 = this.RBPieP;
		size = new System.Drawing.Size(166, 17);
		rBPieP2.Size = size;
		this.RBPieP.TabIndex = 143;
		this.RBPieP.Text = "con Pie de página propio";
		this.RBPieP.UseVisualStyleBackColor = true;
		this.TBPrior.BackColor = System.Drawing.SystemColors.Control;
		this.TBPrior.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPrior.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPrior = this.TBPrior;
		location = new System.Drawing.Point(68, 14);
		tBPrior.Location = location;
		this.TBPrior.MaxLength = 3;
		this.TBPrior.Name = "TBPrior";
		this.TBPrior.ReadOnly = true;
		System.Windows.Forms.TextBox tBPrior2 = this.TBPrior;
		size = new System.Drawing.Size(49, 23);
		tBPrior2.Size = size;
		this.TBPrior.TabIndex = 140;
		this.TBPrior.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label35 = this.Label8;
		location = new System.Drawing.Point(7, 18);
		label35.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label36 = this.Label8;
		size = new System.Drawing.Size(58, 13);
		label36.Size = size;
		this.Label8.TabIndex = 141;
		this.Label8.Text = "Prioridad";
		this.RBExtendidoA.AutoSize = true;
		System.Windows.Forms.RadioButton rBExtendidoA = this.RBExtendidoA;
		location = new System.Drawing.Point(474, 10);
		rBExtendidoA.Location = location;
		this.RBExtendidoA.Name = "RBExtendidoA";
		System.Windows.Forms.RadioButton rBExtendidoA2 = this.RBExtendidoA;
		size = new System.Drawing.Size(152, 17);
		rBExtendidoA2.Size = size;
		this.RBExtendidoA.TabIndex = 142;
		this.RBExtendidoA.Text = "en más de una página";
		this.RBExtendidoA.UseVisualStyleBackColor = true;
		this.RBUnicoA.AutoSize = true;
		System.Windows.Forms.RadioButton rBUnicoA = this.RBUnicoA;
		location = new System.Drawing.Point(329, 10);
		rBUnicoA.Location = location;
		this.RBUnicoA.Name = "RBUnicoA";
		System.Windows.Forms.RadioButton rBUnicoA2 = this.RBUnicoA;
		size = new System.Drawing.Size(142, 17);
		rBUnicoA2.Size = size;
		this.RBUnicoA.TabIndex = 0;
		this.RBUnicoA.Text = "solo en página única";
		this.RBUnicoA.UseVisualStyleBackColor = true;
		this.RBCualquieraA.AutoSize = true;
		System.Windows.Forms.RadioButton rBCualquieraA = this.RBCualquieraA;
		location = new System.Drawing.Point(588, 26);
		rBCualquieraA.Location = location;
		this.RBCualquieraA.Name = "RBCualquieraA";
		System.Windows.Forms.RadioButton rBCualquieraA2 = this.RBCualquieraA;
		size = new System.Drawing.Size(207, 17);
		rBCualquieraA2.Size = size;
		this.RBCualquieraA.TabIndex = 2;
		this.RBCualquieraA.Text = "agrupado con cualquier Sección";
		this.RBCualquieraA.UseVisualStyleBackColor = true;
		this.RBSeccionA.AutoSize = true;
		System.Windows.Forms.RadioButton rBSeccionA = this.RBSeccionA;
		location = new System.Drawing.Point(434, 26);
		rBSeccionA.Location = location;
		this.RBSeccionA.Name = "RBSeccionA";
		System.Windows.Forms.RadioButton rBSeccionA2 = this.RBSeccionA;
		size = new System.Drawing.Size(150, 17);
		rBSeccionA2.Size = size;
		this.RBSeccionA.TabIndex = 1;
		this.RBSeccionA.Text = "agrupado por Sección";
		this.RBSeccionA.UseVisualStyleBackColor = true;
		this.TBTipo.BackColor = System.Drawing.SystemColors.Control;
		this.TBTipo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBTipo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTipo = this.TBTipo;
		location = new System.Drawing.Point(237, 14);
		tBTipo.Location = location;
		this.TBTipo.MaxLength = 15;
		this.TBTipo.Name = "TBTipo";
		this.TBTipo.ReadOnly = true;
		System.Windows.Forms.TextBox tBTipo2 = this.TBTipo;
		size = new System.Drawing.Size(116, 23);
		tBTipo2.Size = size;
		this.TBTipo.TabIndex = 65;
		this._CBTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipo.FormattingEnabled = true;
		this._CBTipo.Items.AddRange(new object[6] { "", "Prestación", "Característica", "Comentario", "Antibiótico", "Insumo" });
		System.Windows.Forms.ComboBox cBTipo = this._CBTipo;
		location = new System.Drawing.Point(237, 16);
		cBTipo.Location = location;
		this._CBTipo.Name = "CBTipo";
		System.Windows.Forms.ComboBox cBTipo2 = this._CBTipo;
		size = new System.Drawing.Size(116, 21);
		cBTipo2.Size = size;
		this._CBTipo.TabIndex = 66;
		this._CBTipo.Visible = false;
		this.CHHabilitado.AutoSize = true;
		System.Windows.Forms.CheckBox cHHabilitado = this.CHHabilitado;
		location = new System.Drawing.Point(868, 13);
		cHHabilitado.Location = location;
		this.CHHabilitado.Name = "CHHabilitado";
		System.Windows.Forms.CheckBox cHHabilitado2 = this.CHHabilitado;
		size = new System.Drawing.Size(81, 17);
		cHHabilitado2.Size = size;
		this.CHHabilitado.TabIndex = 4;
		this.CHHabilitado.Text = "habilitado";
		this.CHHabilitado.UseVisualStyleBackColor = true;
		this.TBSeccion.BackColor = System.Drawing.SystemColors.Control;
		this.TBSeccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSeccion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSeccion = this.TBSeccion;
		location = new System.Drawing.Point(439, 14);
		tBSeccion.Location = location;
		this.TBSeccion.MaxLength = 50;
		this.TBSeccion.Name = "TBSeccion";
		this.TBSeccion.ReadOnly = true;
		System.Windows.Forms.TextBox tBSeccion2 = this.TBSeccion;
		size = new System.Drawing.Size(157, 23);
		tBSeccion2.Size = size;
		this.TBSeccion.TabIndex = 37;
		this.TBSubSeccion.BackColor = System.Drawing.SystemColors.Control;
		this.TBSubSeccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSubSeccion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSubSeccion = this.TBSubSeccion;
		location = new System.Drawing.Point(439, 39);
		tBSubSeccion.Location = location;
		this.TBSubSeccion.MaxLength = 50;
		this.TBSubSeccion.Name = "TBSubSeccion";
		this.TBSubSeccion.ReadOnly = true;
		System.Windows.Forms.TextBox tBSubSeccion2 = this.TBSubSeccion;
		size = new System.Drawing.Size(157, 23);
		tBSubSeccion2.Size = size;
		this.TBSubSeccion.TabIndex = 38;
		this.TBCategoria.BackColor = System.Drawing.SystemColors.Control;
		this.TBCategoria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBCategoria.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCategoria = this.TBCategoria;
		location = new System.Drawing.Point(439, 64);
		tBCategoria.Location = location;
		this.TBCategoria.MaxLength = 50;
		this.TBCategoria.Name = "TBCategoria";
		this.TBCategoria.ReadOnly = true;
		System.Windows.Forms.TextBox tBCategoria2 = this.TBCategoria;
		size = new System.Drawing.Size(157, 23);
		tBCategoria2.Size = size;
		this.TBCategoria.TabIndex = 39;
		this.TBMuestra.BackColor = System.Drawing.SystemColors.Control;
		this.TBMuestra.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBMuestra.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMuestra = this.TBMuestra;
		location = new System.Drawing.Point(439, 89);
		tBMuestra.Location = location;
		this.TBMuestra.MaxLength = 50;
		this.TBMuestra.Name = "TBMuestra";
		this.TBMuestra.ReadOnly = true;
		System.Windows.Forms.TextBox tBMuestra2 = this.TBMuestra;
		size = new System.Drawing.Size(157, 23);
		tBMuestra2.Size = size;
		this.TBMuestra.TabIndex = 53;
		this.CBSeccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSeccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeccion = this.CBSeccion;
		location = new System.Drawing.Point(439, 15);
		cBSeccion.Location = location;
		this.CBSeccion.Name = "CBSeccion";
		System.Windows.Forms.ComboBox cBSeccion2 = this.CBSeccion;
		size = new System.Drawing.Size(157, 21);
		cBSeccion2.Size = size;
		this.CBSeccion.TabIndex = 16;
		this.CBSeccion.Visible = false;
		this.CBSubSeccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSubSeccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSubSeccion = this.CBSubSeccion;
		location = new System.Drawing.Point(439, 40);
		cBSubSeccion.Location = location;
		this.CBSubSeccion.Name = "CBSubSeccion";
		System.Windows.Forms.ComboBox cBSubSeccion2 = this.CBSubSeccion;
		size = new System.Drawing.Size(157, 21);
		cBSubSeccion2.Size = size;
		this.CBSubSeccion.TabIndex = 26;
		this.CBSubSeccion.Visible = false;
		this.CBCategoria.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBCategoria.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBCategoria = this.CBCategoria;
		location = new System.Drawing.Point(439, 65);
		cBCategoria.Location = location;
		this.CBCategoria.Name = "CBCategoria";
		System.Windows.Forms.ComboBox cBCategoria2 = this.CBCategoria;
		size = new System.Drawing.Size(157, 21);
		cBCategoria2.Size = size;
		this.CBCategoria.TabIndex = 28;
		this.CBCategoria.Visible = false;
		this.CBMuestra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBMuestra.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBMuestra = this.CBMuestra;
		location = new System.Drawing.Point(439, 90);
		cBMuestra.Location = location;
		this.CBMuestra.Name = "CBMuestra";
		System.Windows.Forms.ComboBox cBMuestra2 = this.CBMuestra;
		size = new System.Drawing.Size(157, 21);
		cBMuestra2.Size = size;
		this.CBMuestra.TabIndex = 52;
		this.CBMuestra.Visible = false;
		this.CHUrgente.AutoSize = true;
		this.CHUrgente.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		System.Windows.Forms.CheckBox cHUrgente = this.CHUrgente;
		location = new System.Drawing.Point(228, 167);
		cHUrgente.Location = location;
		this.CHUrgente.Name = "CHUrgente";
		System.Windows.Forms.CheckBox cHUrgente2 = this.CHUrgente;
		size = new System.Drawing.Size(71, 17);
		cHUrgente2.Size = size;
		this.CHUrgente.TabIndex = 132;
		this.CHUrgente.Text = "Urgente";
		this.CHUrgente.UseVisualStyleBackColor = true;
		this.TBSeleccion.BackColor = System.Drawing.SystemColors.Control;
		this.TBSeleccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBSeleccion.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSeleccion = this.TBSeleccion;
		location = new System.Drawing.Point(74, 164);
		tBSeleccion.Location = location;
		this.TBSeleccion.MaxLength = 50;
		this.TBSeleccion.Name = "TBSeleccion";
		this.TBSeleccion.ReadOnly = true;
		System.Windows.Forms.TextBox tBSeleccion2 = this.TBSeleccion;
		size = new System.Drawing.Size(141, 23);
		tBSeleccion2.Size = size;
		this.TBSeleccion.TabIndex = 260;
		this.CBSeleccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBSeleccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBSeleccion = this.CBSeleccion;
		location = new System.Drawing.Point(74, 165);
		cBSeleccion.Location = location;
		this.CBSeleccion.Name = "CBSeleccion";
		System.Windows.Forms.ComboBox cBSeleccion2 = this.CBSeleccion;
		size = new System.Drawing.Size(141, 21);
		cBSeleccion2.Size = size;
		this.CBSeleccion.TabIndex = 259;
		this.CBSeleccion.Visible = false;
		System.Windows.Forms.Button bIngreso = this._BIngreso;
		location = new System.Drawing.Point(11, 272);
		bIngreso.Location = location;
		this._BIngreso.Name = "BIngreso";
		System.Windows.Forms.Button bIngreso2 = this._BIngreso;
		size = new System.Drawing.Size(75, 24);
		bIngreso2.Size = size;
		this._BIngreso.TabIndex = 41;
		this._BIngreso.Text = "F. Ingreso";
		this._BIngreso.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bInforme = this._BInforme;
		location = new System.Drawing.Point(170, 272);
		bInforme.Location = location;
		this._BInforme.Name = "BInforme";
		System.Windows.Forms.Button bInforme2 = this._BInforme;
		size = new System.Drawing.Size(75, 24);
		bInforme2.Size = size;
		this._BInforme.TabIndex = 40;
		this._BInforme.Text = "F. Informe";
		this._BInforme.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAplicar = this._BAplicar;
		location = new System.Drawing.Point(264, 272);
		bAplicar.Location = location;
		this._BAplicar.Name = "BAplicar";
		System.Windows.Forms.Button bAplicar2 = this._BAplicar;
		size = new System.Drawing.Size(71, 24);
		bAplicar2.Size = size;
		this._BAplicar.TabIndex = 47;
		this._BAplicar.Text = "Aplicar";
		this._BAplicar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bListar = this._BListar;
		location = new System.Drawing.Point(101, 651);
		bListar.Location = location;
		this._BListar.Name = "BListar";
		System.Windows.Forms.Button bListar2 = this._BListar;
		size = new System.Drawing.Size(71, 24);
		bListar2.Size = size;
		this._BListar.TabIndex = 48;
		this._BListar.Text = "Listar";
		this._BListar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bImportar = this._BImportar;
		location = new System.Drawing.Point(11, 651);
		bImportar.Location = location;
		this._BImportar.Name = "BImportar";
		System.Windows.Forms.Button bImportar2 = this._BImportar;
		size = new System.Drawing.Size(71, 24);
		bImportar2.Size = size;
		this._BImportar.TabIndex = 49;
		this._BImportar.Text = "Importar";
		this._BImportar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(350, 651);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(71, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 50;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(427, 651);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(71, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 51;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(504, 651);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(71, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 52;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(841, 651);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(71, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 53;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(918, 651);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(71, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 54;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bExportar = this._BExportar;
		location = new System.Drawing.Point(190, 651);
		bExportar.Location = location;
		this._BExportar.Name = "BExportar";
		System.Windows.Forms.Button bExportar2 = this._BExportar;
		size = new System.Drawing.Size(71, 24);
		bExportar2.Size = size;
		this._BExportar.TabIndex = 57;
		this._BExportar.Text = "Exportar";
		this._BExportar.UseVisualStyleBackColor = true;
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[11]
		{
			this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda,
			this._TSMIRefresco
		});
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 58;
		this.MSPrincipal.Text = "MenuStrip1";
		this.TSMISesion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this.TSMIInicio, this._TSMICierre, this._TSMISalida });
		this.TSMISesion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSMISesion.Name = "TSMISesion";
		this.TSMISesion.ShortcutKeys = System.Windows.Forms.Keys.F10 | System.Windows.Forms.Keys.Alt;
		System.Windows.Forms.ToolStripMenuItem tSMISesion = this.TSMISesion;
		size = new System.Drawing.Size(62, 20);
		tSMISesion.Size = size;
		this.TSMISesion.Text = "Sesión";
		this.TSMIInicio.Enabled = false;
		this.TSMIInicio.Name = "TSMIInicio";
		System.Windows.Forms.ToolStripMenuItem tSMIInicio = this.TSMIInicio;
		size = new System.Drawing.Size(115, 22);
		tSMIInicio.Size = size;
		this.TSMIInicio.Text = "Inicio";
		this._TSMICierre.Name = "TSMICierre";
		System.Windows.Forms.ToolStripMenuItem tSMICierre = this._TSMICierre;
		size = new System.Drawing.Size(115, 22);
		tSMICierre.Size = size;
		this._TSMICierre.Text = "Cierre";
		this._TSMISalida.Name = "TSMISalida";
		System.Windows.Forms.ToolStripMenuItem tSMISalida = this._TSMISalida;
		size = new System.Drawing.Size(115, 22);
		tSMISalida.Size = size;
		this._TSMISalida.Text = "Salida";
		this.TSMIPre.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMICitaciones, this._TSMICotizaciones });
		this.TSMIPre.Name = "TSMIPre";
		System.Windows.Forms.ToolStripMenuItem tSMIPre = this.TSMIPre;
		size = new System.Drawing.Size(104, 20);
		tSMIPre.Size = size;
		this.TSMIPre.Text = "Complemento";
		this._TSMICitaciones.Name = "TSMICitaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICitaciones = this._TSMICitaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICitaciones.Size = size;
		this._TSMICitaciones.Text = "Citaciones";
		this._TSMICotizaciones.Name = "TSMICotizaciones";
		System.Windows.Forms.ToolStripMenuItem tSMICotizaciones = this._TSMICotizaciones;
		size = new System.Drawing.Size(153, 22);
		tSMICotizaciones.Size = size;
		this._TSMICotizaciones.Text = "Cotizaciones";
		this.TSMIRutina.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMIToma, this._TSMIRecepcion, this._TSMIAtencion });
		this.TSMIRutina.Name = "TSMIRutina";
		System.Windows.Forms.ToolStripMenuItem tSMIRutina = this.TSMIRutina;
		size = new System.Drawing.Size(58, 20);
		tSMIRutina.Size = size;
		this.TSMIRutina.Text = "Rutina";
		this._TSMIToma.Name = "TSMIToma";
		System.Windows.Forms.ToolStripMenuItem tSMIToma = this._TSMIToma;
		size = new System.Drawing.Size(219, 22);
		tSMIToma.Size = size;
		this._TSMIToma.Text = "Toma de Muestras";
		this._TSMIRecepcion.Name = "TSMIRecepcion";
		System.Windows.Forms.ToolStripMenuItem tSMIRecepcion = this._TSMIRecepcion;
		size = new System.Drawing.Size(219, 22);
		tSMIRecepcion.Size = size;
		this._TSMIRecepcion.Text = "Recepción de Muestras";
		this._TSMIAtencion.Name = "TSMIAtencion";
		System.Windows.Forms.ToolStripMenuItem tSMIAtencion = this._TSMIAtencion;
		size = new System.Drawing.Size(219, 22);
		tSMIAtencion.Size = size;
		this._TSMIAtencion.Text = "Atención";
		this.TSMIFlujo.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[3] { this._TSMITransferencias, this._TSMIRespaldos, this._TSMIIntercambios });
		this.TSMIFlujo.Name = "TSMIFlujo";
		System.Windows.Forms.ToolStripMenuItem tSMIFlujo = this.TSMIFlujo;
		size = new System.Drawing.Size(89, 20);
		tSMIFlujo.Size = size;
		this.TSMIFlujo.Text = "Movimiento";
		this._TSMITransferencias.Name = "TSMITransferencias";
		System.Windows.Forms.ToolStripMenuItem tSMITransferencias = this._TSMITransferencias;
		size = new System.Drawing.Size(166, 22);
		tSMITransferencias.Size = size;
		this._TSMITransferencias.Text = "Transferencias";
		this._TSMIRespaldos.Name = "TSMIRespaldos";
		System.Windows.Forms.ToolStripMenuItem tSMIRespaldos = this._TSMIRespaldos;
		size = new System.Drawing.Size(166, 22);
		tSMIRespaldos.Size = size;
		this._TSMIRespaldos.Text = "Respaldos";
		this._TSMIIntercambios.Name = "TSMIIntercambios";
		System.Windows.Forms.ToolStripMenuItem tSMIIntercambios = this._TSMIIntercambios;
		size = new System.Drawing.Size(166, 22);
		tSMIIntercambios.Size = size;
		this._TSMIIntercambios.Text = "Intercambios";
		this.TSMIEstadistica.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[4] { this._TSMIGeneral, this._TSMIEspecifica, this._TSMIValorizada, this._TSMICalidad });
		this.TSMIEstadistica.Name = "TSMIEstadistica";
		System.Windows.Forms.ToolStripMenuItem tSMIEstadistica = this.TSMIEstadistica;
		size = new System.Drawing.Size(86, 20);
		tSMIEstadistica.Size = size;
		this.TSMIEstadistica.Text = "Estadística";
		this._TSMIGeneral.Name = "TSMIGeneral";
		System.Windows.Forms.ToolStripMenuItem tSMIGeneral = this._TSMIGeneral;
		size = new System.Drawing.Size(187, 22);
		tSMIGeneral.Size = size;
		this._TSMIGeneral.Text = "General";
		this._TSMIEspecifica.Name = "TSMIEspecifica";
		System.Windows.Forms.ToolStripMenuItem tSMIEspecifica = this._TSMIEspecifica;
		size = new System.Drawing.Size(187, 22);
		tSMIEspecifica.Size = size;
		this._TSMIEspecifica.Text = "Específica";
		this._TSMIValorizada.Name = "TSMIValorizada";
		System.Windows.Forms.ToolStripMenuItem tSMIValorizada = this._TSMIValorizada;
		size = new System.Drawing.Size(187, 22);
		tSMIValorizada.Size = size;
		this._TSMIValorizada.Text = "Valorizada";
		this._TSMICalidad.Name = "TSMICalidad";
		System.Windows.Forms.ToolStripMenuItem tSMICalidad = this._TSMICalidad;
		size = new System.Drawing.Size(187, 22);
		tSMICalidad.Size = size;
		this._TSMICalidad.Text = "Control de Calidad";
		this.TSMIParametrizacion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this.TSMISistema, this.TSMIFormatos });
		this.TSMIParametrizacion.Name = "TSMIParametrizacion";
		System.Windows.Forms.ToolStripMenuItem tSMIParametrizacion = this.TSMIParametrizacion;
		size = new System.Drawing.Size(117, 20);
		tSMIParametrizacion.Size = size;
		this.TSMIParametrizacion.Text = "Parametrización";
		this.TSMISistema.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIGlobal, this._TSMILocal });
		this.TSMISistema.Name = "TSMISistema";
		System.Windows.Forms.ToolStripMenuItem tSMISistema = this.TSMISistema;
		size = new System.Drawing.Size(133, 22);
		tSMISistema.Size = size;
		this.TSMISistema.Text = "Sistema";
		this._TSMIGlobal.Name = "TSMIGlobal";
		System.Windows.Forms.ToolStripMenuItem tSMIGlobal = this._TSMIGlobal;
		size = new System.Drawing.Size(201, 22);
		tSMIGlobal.Size = size;
		this._TSMIGlobal.Text = "Configuración Global";
		this._TSMILocal.Name = "TSMILocal";
		System.Windows.Forms.ToolStripMenuItem tSMILocal = this._TSMILocal;
		size = new System.Drawing.Size(201, 22);
		tSMILocal.Size = size;
		this._TSMILocal.Text = "Configuración Local";
		this.TSMIFormatos.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[5] { this._TSMIFormatosInf, this._TSMIPlanillas, this._TSMIListados, this._TSMIRecibos, this._TSMIEtiquetas });
		this.TSMIFormatos.Name = "TSMIFormatos";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatos = this.TSMIFormatos;
		size = new System.Drawing.Size(133, 22);
		tSMIFormatos.Size = size;
		this.TSMIFormatos.Text = "Formatos";
		this._TSMIFormatosInf.Name = "TSMIFormatosInf";
		System.Windows.Forms.ToolStripMenuItem tSMIFormatosInf = this._TSMIFormatosInf;
		size = new System.Drawing.Size(218, 22);
		tSMIFormatosInf.Size = size;
		this._TSMIFormatosInf.Text = "Informes de Resultados";
		this._TSMIPlanillas.Name = "TSMIPlanillas";
		System.Windows.Forms.ToolStripMenuItem tSMIPlanillas = this._TSMIPlanillas;
		size = new System.Drawing.Size(218, 22);
		tSMIPlanillas.Size = size;
		this._TSMIPlanillas.Text = "Planillas de Trabajo";
		this._TSMIListados.Name = "TSMIListados";
		System.Windows.Forms.ToolStripMenuItem tSMIListados = this._TSMIListados;
		size = new System.Drawing.Size(218, 22);
		tSMIListados.Size = size;
		this._TSMIListados.Text = "Listados Resumen";
		this._TSMIRecibos.Name = "TSMIRecibos";
		System.Windows.Forms.ToolStripMenuItem tSMIRecibos = this._TSMIRecibos;
		size = new System.Drawing.Size(218, 22);
		tSMIRecibos.Size = size;
		this._TSMIRecibos.Text = "Recibos";
		this._TSMIEtiquetas.Name = "TSMIEtiquetas";
		System.Windows.Forms.ToolStripMenuItem tSMIEtiquetas = this._TSMIEtiquetas;
		size = new System.Drawing.Size(218, 22);
		tSMIEtiquetas.Size = size;
		this._TSMIEtiquetas.Text = "Etiquetas";
		this.TSMIDefiniciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[8] { this._TSMIBasicos, this._TSMIConstituyentes, this._TSMIAdicionales, this._TSMIComplementarios, this._TSMICostos, this.TSMIPredefinidos, this._TSMIUsuarios, this._TSMIPacientes });
		this.TSMIDefiniciones.Name = "TSMIDefiniciones";
		System.Windows.Forms.ToolStripMenuItem tSMIDefiniciones = this.TSMIDefiniciones;
		size = new System.Drawing.Size(94, 20);
		tSMIDefiniciones.Size = size;
		this.TSMIDefiniciones.Text = "Definiciones";
		this._TSMIBasicos.Name = "TSMIBasicos";
		System.Windows.Forms.ToolStripMenuItem tSMIBasicos = this._TSMIBasicos;
		size = new System.Drawing.Size(249, 22);
		tSMIBasicos.Size = size;
		this._TSMIBasicos.Text = "Elementos Básicos";
		this._TSMIConstituyentes.Name = "TSMIConstituyentes";
		System.Windows.Forms.ToolStripMenuItem tSMIConstituyentes = this._TSMIConstituyentes;
		size = new System.Drawing.Size(249, 22);
		tSMIConstituyentes.Size = size;
		this._TSMIConstituyentes.Text = "Elementos Constituyentes";
		this._TSMIAdicionales.Name = "TSMIAdicionales";
		System.Windows.Forms.ToolStripMenuItem tSMIAdicionales = this._TSMIAdicionales;
		size = new System.Drawing.Size(249, 22);
		tSMIAdicionales.Size = size;
		this._TSMIAdicionales.Text = "Elementos Adicionales";
		this._TSMIComplementarios.Name = "TSMIComplementarios";
		System.Windows.Forms.ToolStripMenuItem tSMIComplementarios = this._TSMIComplementarios;
		size = new System.Drawing.Size(249, 22);
		tSMIComplementarios.Size = size;
		this._TSMIComplementarios.Text = "Elementos Complementarios";
		this._TSMICostos.Name = "TSMICostos";
		System.Windows.Forms.ToolStripMenuItem tSMICostos = this._TSMICostos;
		size = new System.Drawing.Size(249, 22);
		tSMICostos.Size = size;
		this._TSMICostos.Text = "Elementos de Costos";
		this.TSMIPredefinidos.Name = "TSMIPredefinidos";
		System.Windows.Forms.ToolStripMenuItem tSMIPredefinidos = this.TSMIPredefinidos;
		size = new System.Drawing.Size(249, 22);
		tSMIPredefinidos.Size = size;
		this.TSMIPredefinidos.Text = "Resultados Predefinidos";
		this.TSMIPredefinidos.Visible = false;
		this._TSMIUsuarios.Name = "TSMIUsuarios";
		System.Windows.Forms.ToolStripMenuItem tSMIUsuarios = this._TSMIUsuarios;
		size = new System.Drawing.Size(249, 22);
		tSMIUsuarios.Size = size;
		this._TSMIUsuarios.Text = "Usuarios";
		this._TSMIPacientes.Name = "TSMIPacientes";
		System.Windows.Forms.ToolStripMenuItem tSMIPacientes = this._TSMIPacientes;
		size = new System.Drawing.Size(249, 22);
		tSMIPacientes.Size = size;
		this._TSMIPacientes.Text = "Pacientes";
		this.TSMIPrestaciones.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIPrestacionesDef, this._TSMIPrestacionesVal });
		this.TSMIPrestaciones.Name = "TSMIPrestaciones";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestaciones = this.TSMIPrestaciones;
		size = new System.Drawing.Size(99, 20);
		tSMIPrestaciones.Size = size;
		this.TSMIPrestaciones.Text = "Prestaciones";
		this._TSMIPrestacionesDef.Enabled = false;
		this._TSMIPrestacionesDef.Name = "TSMIPrestacionesDef";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesDef = this._TSMIPrestacionesDef;
		size = new System.Drawing.Size(150, 22);
		tSMIPrestacionesDef.Size = size;
		this._TSMIPrestacionesDef.Text = "Definición";
		this._TSMIPrestacionesVal.Name = "TSMIPrestacionesVal";
		System.Windows.Forms.ToolStripMenuItem tSMIPrestacionesVal = this._TSMIPrestacionesVal;
		size = new System.Drawing.Size(150, 22);
		tSMIPrestacionesVal.Size = size;
		this._TSMIPrestacionesVal.Text = "Valorización";
		this.TSMIConexion.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[2] { this._TSMIConfiguracion, this._TSMIRegistro });
		this.TSMIConexion.Name = "TSMIConexion";
		System.Windows.Forms.ToolStripMenuItem tSMIConexion = this.TSMIConexion;
		size = new System.Drawing.Size(126, 20);
		tSMIConexion.Size = size;
		this.TSMIConexion.Text = "AutoAnalizadores";
		this._TSMIConfiguracion.Name = "TSMIConfiguracion";
		System.Windows.Forms.ToolStripMenuItem tSMIConfiguracion = this._TSMIConfiguracion;
		size = new System.Drawing.Size(234, 22);
		tSMIConfiguracion.Size = size;
		this._TSMIConfiguracion.Text = "Configuración";
		this._TSMIRegistro.Name = "TSMIRegistro";
		System.Windows.Forms.ToolStripMenuItem tSMIRegistro = this._TSMIRegistro;
		size = new System.Drawing.Size(234, 22);
		tSMIRegistro.Size = size;
		this._TSMIRegistro.Text = "Registro de Comunicación";
		this._TSMIAyuda.Name = "TSMIAyuda";
		System.Windows.Forms.ToolStripMenuItem tSMIAyuda = this._TSMIAyuda;
		size = new System.Drawing.Size(59, 20);
		tSMIAyuda.Size = size;
		this._TSMIAyuda.Text = "Ayuda";
		this._TSMIRefresco.Name = "TSMIRefresco";
		System.Windows.Forms.ToolStripMenuItem tSMIRefresco = this._TSMIRefresco;
		size = new System.Drawing.Size(34, 20);
		tSMIRefresco.Size = size;
		this._TSMIRefresco.Text = "@";
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		System.Windows.Forms.Button bPlanilla = this._BPlanilla;
		location = new System.Drawing.Point(91, 272);
		bPlanilla.Location = location;
		this._BPlanilla.Name = "BPlanilla";
		System.Windows.Forms.Button bPlanilla2 = this._BPlanilla;
		size = new System.Drawing.Size(75, 24);
		bPlanilla2.Size = size;
		this._BPlanilla.TabIndex = 125;
		this._BPlanilla.Text = "F. Planilla";
		this._BPlanilla.UseVisualStyleBackColor = true;
		this._DGVExamenes.AllowUserToAddRows = false;
		this._DGVExamenes.AllowUserToDeleteRows = false;
		this._DGVExamenes.BackgroundColor = System.Drawing.Color.Ivory;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DGVExamenes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._DGVExamenes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._DGVExamenes.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dGVExamenes = this._DGVExamenes;
		location = new System.Drawing.Point(345, 295);
		dGVExamenes.Location = location;
		this._DGVExamenes.Name = "DGVExamenes";
		this._DGVExamenes.RowHeadersWidth = 24;
		this._DGVExamenes.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVExamenes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVExamenes2 = this._DGVExamenes;
		size = new System.Drawing.Size(650, 353);
		dGVExamenes2.Size = size;
		this._DGVExamenes.TabIndex = 126;
		System.Windows.Forms.Button bRecopilar = this._BRecopilar;
		location = new System.Drawing.Point(589, 651);
		bRecopilar.Location = location;
		this._BRecopilar.Name = "BRecopilar";
		System.Windows.Forms.Button bRecopilar2 = this._BRecopilar;
		size = new System.Drawing.Size(71, 24);
		bRecopilar2.Size = size;
		this._BRecopilar.TabIndex = 127;
		this._BRecopilar.Text = "Recopilar";
		this._BRecopilar.UseVisualStyleBackColor = true;
		this.CHAfb.AutoSize = true;
		this.CHAfb.BackColor = System.Drawing.Color.Transparent;
		this.CHAfb.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CHAfb.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHAfb = this.CHAfb;
		location = new System.Drawing.Point(159, 656);
		cHAfb.Location = location;
		this.CHAfb.Name = "CHAfb";
		System.Windows.Forms.CheckBox cHAfb2 = this.CHAfb;
		size = new System.Drawing.Size(163, 17);
		cHAfb2.Size = size;
		this.CHAfb.TabIndex = 128;
		this.CHAfb.Text = "Agregar Formato básico";
		this.CHAfb.UseVisualStyleBackColor = false;
		this.CHAfb.Visible = false;
		this.STSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.STSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.STSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[12]
		{
			this.TSSLEstacionL, this.TSSLEstacion, this.TSSLServidor, this.TSSLUsuarioL, this.TSSLUsuario, this.TSSLFechaL, this.TSSLFecha, this.TSSLHoraL, this.TSSLHora, this.TSSLEstadoL,
			this.TSSLEstado, this.TSPB
		});
		System.Windows.Forms.StatusStrip sTSPrincipal = this.STSPrincipal;
		location = new System.Drawing.Point(0, 677);
		sTSPrincipal.Location = location;
		this.STSPrincipal.Name = "STSPrincipal";
		this.STSPrincipal.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
		System.Windows.Forms.StatusStrip sTSPrincipal2 = this.STSPrincipal;
		size = new System.Drawing.Size(1008, 25);
		sTSPrincipal2.Size = size;
		this.STSPrincipal.Stretch = false;
		this.STSPrincipal.TabIndex = 183;
		this.STSPrincipal.Text = "StatusStrip1";
		this.TSSLEstacionL.AutoSize = false;
		this.TSSLEstacionL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacionL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacionL.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacionL.Name = "TSSLEstacionL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacionL = this.TSSLEstacionL;
		size = new System.Drawing.Size(65, 20);
		tSSLEstacionL.Size = size;
		this.TSSLEstacionL.Text = "Estación:";
		this.TSSLEstacionL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstacion.AutoSize = false;
		this.TSSLEstacion.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstacion.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstacion.Name = "TSSLEstacion";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstacion = this.TSSLEstacion;
		size = new System.Drawing.Size(30, 20);
		tSSLEstacion.Size = size;
		this.TSSLEstacion.Text = "nn";
		this.TSSLEstacion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLServidor.AutoSize = false;
		this.TSSLServidor.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLServidor.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLServidor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLServidor.Name = "TSSLServidor";
		System.Windows.Forms.ToolStripStatusLabel tSSLServidor = this.TSSLServidor;
		size = new System.Drawing.Size(35, 20);
		tSSLServidor.Size = size;
		this.TSSLServidor.Text = "?";
		this.TSSLServidor.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLUsuarioL.AutoSize = false;
		this.TSSLUsuarioL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLUsuarioL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLUsuarioL.Name = "TSSLUsuarioL";
		System.Windows.Forms.ToolStripStatusLabel tSSLUsuarioL = this.TSSLUsuarioL;
		size = new System.Drawing.Size(60, 20);
		tSSLUsuarioL.Size = size;
		this.TSSLUsuarioL.Text = "Usuario:";
		this.TSSLUsuarioL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLUsuario.AutoSize = false;
		this.TSSLUsuario.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLUsuario.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLUsuario.Name = "TSSLUsuario";
		System.Windows.Forms.ToolStripStatusLabel tSSLUsuario = this.TSSLUsuario;
		size = new System.Drawing.Size(140, 20);
		tSSLUsuario.Size = size;
		this.TSSLUsuario.Text = "???";
		this.TSSLUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLFechaL.AutoSize = false;
		this.TSSLFechaL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLFechaL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLFechaL.Name = "TSSLFechaL";
		System.Windows.Forms.ToolStripStatusLabel tSSLFechaL = this.TSSLFechaL;
		size = new System.Drawing.Size(50, 20);
		tSSLFechaL.Size = size;
		this.TSSLFechaL.Text = "Fecha:";
		this.TSSLFechaL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLFecha.AutoSize = false;
		this.TSSLFecha.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLFecha.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLFecha.Name = "TSSLFecha";
		System.Windows.Forms.ToolStripStatusLabel tSSLFecha = this.TSSLFecha;
		size = new System.Drawing.Size(80, 20);
		tSSLFecha.Size = size;
		this.TSSLFecha.Text = "10/10/2012";
		this.TSSLFecha.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLHoraL.AutoSize = false;
		this.TSSLHoraL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLHoraL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLHoraL.Name = "TSSLHoraL";
		System.Windows.Forms.ToolStripStatusLabel tSSLHoraL = this.TSSLHoraL;
		size = new System.Drawing.Size(60, 20);
		tSSLHoraL.Size = size;
		this.TSSLHoraL.Text = "Sesión:";
		this.TSSLHoraL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLHora.AutoSize = false;
		this.TSSLHora.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLHora.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLHora.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLHora.Name = "TSSLHora";
		System.Windows.Forms.ToolStripStatusLabel tSSLHora = this.TSSLHora;
		size = new System.Drawing.Size(60, 20);
		tSSLHora.Size = size;
		this.TSSLHora.Text = "0:00:00";
		this.TSSLHora.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstadoL.AutoSize = false;
		this.TSSLEstadoL.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Left | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstadoL.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstadoL.Name = "TSSLEstadoL";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstadoL = this.TSSLEstadoL;
		size = new System.Drawing.Size(60, 20);
		tSSLEstadoL.Size = size;
		this.TSSLEstadoL.Text = "Estado:";
		this.TSSLEstadoL.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSSLEstado.AutoSize = false;
		this.TSSLEstado.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Bottom | System.Windows.Forms.ToolStripStatusLabelBorderSides.Right | System.Windows.Forms.ToolStripStatusLabelBorderSides.Top;
		this.TSSLEstado.BorderStyle = System.Windows.Forms.Border3DStyle.SunkenInner;
		this.TSSLEstado.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		this.TSSLEstado.Name = "TSSLEstado";
		System.Windows.Forms.ToolStripStatusLabel tSSLEstado = this.TSSLEstado;
		size = new System.Drawing.Size(150, 20);
		tSSLEstado.Size = size;
		this.TSSLEstado.Text = "?";
		this.TSSLEstado.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.TSPB.AutoSize = false;
		this.TSPB.MarqueeAnimationSpeed = 1;
		this.TSPB.Name = "TSPB";
		System.Windows.Forms.ToolStripProgressBar tSPB = this.TSPB;
		size = new System.Drawing.Size(200, 19);
		tSPB.Size = size;
		System.Windows.Forms.Button bGrupos = this._BGrupos;
		location = new System.Drawing.Point(11, 620);
		bGrupos.Location = location;
		this._BGrupos.Name = "BGrupos";
		System.Windows.Forms.Button bGrupos2 = this._BGrupos;
		size = new System.Drawing.Size(71, 24);
		bGrupos2.Size = size;
		this._BGrupos.TabIndex = 184;
		this._BGrupos.Text = "Grupos";
		this._BGrupos.UseVisualStyleBackColor = true;
		this._BMenuP.BackColor = System.Drawing.Color.Beige;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 2);
		bMenuP.Location = location;
		this._BMenuP.Name = "BMenuP";
		System.Windows.Forms.Button bMenuP2 = this._BMenuP;
		size = new System.Drawing.Size(124, 24);
		bMenuP2.Size = size;
		this._BMenuP.TabIndex = 219;
		this._BMenuP.Tag = "";
		this._BMenuP.Text = "Ir a Menú Principal";
		this._BMenuP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMenuP.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button bCopiarDef = this._BCopiarDef;
		location = new System.Drawing.Point(751, 651);
		bCopiarDef.Location = location;
		this._BCopiarDef.Name = "BCopiarDef";
		System.Windows.Forms.Button bCopiarDef2 = this._BCopiarDef;
		size = new System.Drawing.Size(71, 24);
		bCopiarDef2.Size = size;
		this._BCopiarDef.TabIndex = 220;
		this._BCopiarDef.Text = "Copiar Def.";
		this._BCopiarDef.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPegarDef = this._BPegarDef;
		location = new System.Drawing.Point(750, 651);
		bPegarDef.Location = location;
		this._BPegarDef.Name = "BPegarDef";
		System.Windows.Forms.Button bPegarDef2 = this._BPegarDef;
		size = new System.Drawing.Size(71, 24);
		bPegarDef2.Size = size;
		this._BPegarDef.TabIndex = 221;
		this._BPegarDef.Text = "Pegar Def.";
		this._BPegarDef.UseVisualStyleBackColor = true;
		this._BPegarDef.Visible = false;
		this._BRefresco.BackColor = System.Drawing.Color.Honeydew;
		this._BRefresco.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRefresco = this._BRefresco;
		location = new System.Drawing.Point(960, 2);
		bRefresco.Location = location;
		this._BRefresco.Name = "BRefresco";
		System.Windows.Forms.Button bRefresco2 = this._BRefresco;
		size = new System.Drawing.Size(37, 24);
		bRefresco2.Size = size;
		this._BRefresco.TabIndex = 222;
		this._BRefresco.Tag = "";
		this._BRefresco.Text = "@";
		this._BRefresco.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BRefresco.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button bAZ = this._BAZ;
		location = new System.Drawing.Point(344, 272);
		bAZ.Location = location;
		this._BAZ.Name = "BAZ";
		System.Windows.Forms.Button bAZ2 = this._BAZ;
		size = new System.Drawing.Size(31, 22);
		bAZ2.Size = size;
		this._BAZ.TabIndex = 223;
		this._BAZ.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bA = this._BA;
		location = new System.Drawing.Point(374, 272);
		bA.Location = location;
		this._BA.Name = "BA";
		System.Windows.Forms.Button bA2 = this._BA;
		size = new System.Drawing.Size(24, 22);
		bA2.Size = size;
		this._BA.TabIndex = 224;
		this._BA.Text = "A";
		this._BA.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bB = this._BB;
		location = new System.Drawing.Point(397, 272);
		bB.Location = location;
		this._BB.Name = "BB";
		System.Windows.Forms.Button bB2 = this._BB;
		size = new System.Drawing.Size(24, 22);
		bB2.Size = size;
		this._BB.TabIndex = 225;
		this._BB.Text = "B";
		this._BB.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bC = this._BC;
		location = new System.Drawing.Point(420, 272);
		bC.Location = location;
		this._BC.Name = "BC";
		System.Windows.Forms.Button bC2 = this._BC;
		size = new System.Drawing.Size(24, 22);
		bC2.Size = size;
		this._BC.TabIndex = 224;
		this._BC.Text = "C";
		this._BC.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bD = this._BD;
		location = new System.Drawing.Point(443, 272);
		bD.Location = location;
		this._BD.Name = "BD";
		System.Windows.Forms.Button bD2 = this._BD;
		size = new System.Drawing.Size(24, 22);
		bD2.Size = size;
		this._BD.TabIndex = 226;
		this._BD.Text = "D";
		this._BD.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bE = this._BE;
		location = new System.Drawing.Point(466, 272);
		bE.Location = location;
		this._BE.Name = "BE";
		System.Windows.Forms.Button bE2 = this._BE;
		size = new System.Drawing.Size(24, 22);
		bE2.Size = size;
		this._BE.TabIndex = 227;
		this._BE.Text = "E";
		this._BE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bF = this._BF;
		location = new System.Drawing.Point(489, 272);
		bF.Location = location;
		this._BF.Name = "BF";
		System.Windows.Forms.Button bF2 = this._BF;
		size = new System.Drawing.Size(24, 22);
		bF2.Size = size;
		this._BF.TabIndex = 228;
		this._BF.Text = "F";
		this._BF.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bG = this._BG;
		location = new System.Drawing.Point(512, 272);
		bG.Location = location;
		this._BG.Name = "BG";
		System.Windows.Forms.Button bG2 = this._BG;
		size = new System.Drawing.Size(24, 22);
		bG2.Size = size;
		this._BG.TabIndex = 229;
		this._BG.Text = "G";
		this._BG.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bH = this._BH;
		location = new System.Drawing.Point(535, 272);
		bH.Location = location;
		this._BH.Name = "BH";
		System.Windows.Forms.Button bH2 = this._BH;
		size = new System.Drawing.Size(24, 22);
		bH2.Size = size;
		this._BH.TabIndex = 230;
		this._BH.Text = "H";
		this._BH.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bI = this._BI;
		location = new System.Drawing.Point(558, 272);
		bI.Location = location;
		this._BI.Name = "BI";
		System.Windows.Forms.Button bI2 = this._BI;
		size = new System.Drawing.Size(24, 22);
		bI2.Size = size;
		this._BI.TabIndex = 231;
		this._BI.Text = "I";
		this._BI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bJ = this._BJ;
		location = new System.Drawing.Point(581, 272);
		bJ.Location = location;
		this._BJ.Name = "BJ";
		System.Windows.Forms.Button bJ2 = this._BJ;
		size = new System.Drawing.Size(24, 22);
		bJ2.Size = size;
		this._BJ.TabIndex = 232;
		this._BJ.Text = "J";
		this._BJ.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bK = this._BK;
		location = new System.Drawing.Point(604, 272);
		bK.Location = location;
		this._BK.Name = "BK";
		System.Windows.Forms.Button bK2 = this._BK;
		size = new System.Drawing.Size(24, 22);
		bK2.Size = size;
		this._BK.TabIndex = 233;
		this._BK.Text = "K";
		this._BK.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bL = this._BL;
		location = new System.Drawing.Point(627, 272);
		bL.Location = location;
		this._BL.Name = "BL";
		System.Windows.Forms.Button bL2 = this._BL;
		size = new System.Drawing.Size(24, 22);
		bL2.Size = size;
		this._BL.TabIndex = 234;
		this._BL.Text = "L";
		this._BL.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bM = this._BM;
		location = new System.Drawing.Point(650, 272);
		bM.Location = location;
		this._BM.Name = "BM";
		System.Windows.Forms.Button bM2 = this._BM;
		size = new System.Drawing.Size(24, 22);
		bM2.Size = size;
		this._BM.TabIndex = 235;
		this._BM.Text = "M";
		this._BM.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bN = this._BN;
		location = new System.Drawing.Point(673, 272);
		bN.Location = location;
		this._BN.Name = "BN";
		System.Windows.Forms.Button bN2 = this._BN;
		size = new System.Drawing.Size(24, 22);
		bN2.Size = size;
		this._BN.TabIndex = 236;
		this._BN.Text = "N";
		this._BN.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bO = this._BO;
		location = new System.Drawing.Point(696, 272);
		bO.Location = location;
		this._BO.Name = "BO";
		System.Windows.Forms.Button bO2 = this._BO;
		size = new System.Drawing.Size(24, 22);
		bO2.Size = size;
		this._BO.TabIndex = 237;
		this._BO.Text = "O";
		this._BO.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bP = this._BP;
		location = new System.Drawing.Point(719, 272);
		bP.Location = location;
		this._BP.Name = "BP";
		System.Windows.Forms.Button bP2 = this._BP;
		size = new System.Drawing.Size(24, 22);
		bP2.Size = size;
		this._BP.TabIndex = 238;
		this._BP.Text = "P";
		this._BP.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bQ = this._BQ;
		location = new System.Drawing.Point(742, 272);
		bQ.Location = location;
		this._BQ.Name = "BQ";
		System.Windows.Forms.Button bQ2 = this._BQ;
		size = new System.Drawing.Size(24, 22);
		bQ2.Size = size;
		this._BQ.TabIndex = 239;
		this._BQ.Text = "Q";
		this._BQ.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bR = this._BR;
		location = new System.Drawing.Point(765, 272);
		bR.Location = location;
		this._BR.Name = "BR";
		System.Windows.Forms.Button bR2 = this._BR;
		size = new System.Drawing.Size(24, 22);
		bR2.Size = size;
		this._BR.TabIndex = 240;
		this._BR.Text = "R";
		this._BR.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bS = this._BS;
		location = new System.Drawing.Point(788, 272);
		bS.Location = location;
		this._BS.Name = "BS";
		System.Windows.Forms.Button bS2 = this._BS;
		size = new System.Drawing.Size(24, 22);
		bS2.Size = size;
		this._BS.TabIndex = 241;
		this._BS.Text = "S";
		this._BS.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bT = this._BT;
		location = new System.Drawing.Point(811, 272);
		bT.Location = location;
		this._BT.Name = "BT";
		System.Windows.Forms.Button bT2 = this._BT;
		size = new System.Drawing.Size(24, 22);
		bT2.Size = size;
		this._BT.TabIndex = 242;
		this._BT.Text = "T";
		this._BT.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bU = this._BU;
		location = new System.Drawing.Point(834, 272);
		bU.Location = location;
		this._BU.Name = "BU";
		System.Windows.Forms.Button bU2 = this._BU;
		size = new System.Drawing.Size(24, 22);
		bU2.Size = size;
		this._BU.TabIndex = 243;
		this._BU.Text = "U";
		this._BU.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bV = this._BV;
		location = new System.Drawing.Point(857, 272);
		bV.Location = location;
		this._BV.Name = "BV";
		System.Windows.Forms.Button bV2 = this._BV;
		size = new System.Drawing.Size(24, 22);
		bV2.Size = size;
		this._BV.TabIndex = 244;
		this._BV.Text = "V";
		this._BV.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bW = this._BW;
		location = new System.Drawing.Point(880, 272);
		bW.Location = location;
		this._BW.Name = "BW";
		System.Windows.Forms.Button bW2 = this._BW;
		size = new System.Drawing.Size(24, 22);
		bW2.Size = size;
		this._BW.TabIndex = 245;
		this._BW.Text = "W";
		this._BW.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bX = this._BX;
		location = new System.Drawing.Point(903, 272);
		bX.Location = location;
		this._BX.Name = "BX";
		System.Windows.Forms.Button bX2 = this._BX;
		size = new System.Drawing.Size(24, 22);
		bX2.Size = size;
		this._BX.TabIndex = 246;
		this._BX.Text = "X";
		this._BX.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bY = this._BY;
		location = new System.Drawing.Point(926, 272);
		bY.Location = location;
		this._BY.Name = "BY";
		System.Windows.Forms.Button bY2 = this._BY;
		size = new System.Drawing.Size(24, 22);
		bY2.Size = size;
		this._BY.TabIndex = 247;
		this._BY.Text = "Y";
		this._BY.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bZ = this._BZ;
		location = new System.Drawing.Point(949, 272);
		bZ.Location = location;
		this._BZ.Name = "BZ";
		System.Windows.Forms.Button bZ2 = this._BZ;
		size = new System.Drawing.Size(24, 22);
		bZ2.Size = size;
		this._BZ.TabIndex = 248;
		this._BZ.Text = "Z";
		this._BZ.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button b = this._B9;
		location = new System.Drawing.Point(972, 272);
		b.Location = location;
		this._B9.Name = "B9";
		System.Windows.Forms.Button b2 = this._B9;
		size = new System.Drawing.Size(24, 22);
		b2.Size = size;
		this._B9.TabIndex = 249;
		this._B9.Text = "#";
		this._B9.UseVisualStyleBackColor = true;
		this.CHL.AutoSize = true;
		this.CHL.Checked = true;
		this.CHL.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHL = this.CHL;
		location = new System.Drawing.Point(86, 652);
		cHL.Location = location;
		this.CHL.Name = "CHL";
		System.Windows.Forms.CheckBox cHL2 = this.CHL;
		size = new System.Drawing.Size(15, 14);
		cHL2.Size = size;
		this.CHL.TabIndex = 125;
		this.CHL.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSubGrupos = this._BSubGrupos;
		location = new System.Drawing.Point(101, 620);
		bSubGrupos.Location = location;
		this._BSubGrupos.Name = "BSubGrupos";
		System.Windows.Forms.Button bSubGrupos2 = this._BSubGrupos;
		size = new System.Drawing.Size(71, 24);
		bSubGrupos2.Size = size;
		this._BSubGrupos.TabIndex = 250;
		this._BSubGrupos.Text = "SubGrupos";
		this._BSubGrupos.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPreasignar = this._BPreasignar;
		location = new System.Drawing.Point(833, 651);
		bPreasignar.Location = location;
		this._BPreasignar.Name = "BPreasignar";
		System.Windows.Forms.Button bPreasignar2 = this._BPreasignar;
		size = new System.Drawing.Size(71, 24);
		bPreasignar2.Size = size;
		this._BPreasignar.TabIndex = 251;
		this._BPreasignar.Text = "PreAsignar";
		this._BPreasignar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAsignar = this._BAsignar;
		location = new System.Drawing.Point(908, 651);
		bAsignar.Location = location;
		this._BAsignar.Name = "BAsignar";
		System.Windows.Forms.Button bAsignar2 = this._BAsignar;
		size = new System.Drawing.Size(71, 24);
		bAsignar2.Size = size;
		this._BAsignar.TabIndex = 252;
		this._BAsignar.Text = "Asignar";
		this._BAsignar.UseVisualStyleBackColor = true;
		this.GBPreAsig.BackColor = System.Drawing.Color.Transparent;
		this.GBPreAsig.Controls.Add(this.CHPDesvalidableSN);
		this.GBPreAsig.Controls.Add(this.CHPRecepcionableSN);
		this.GBPreAsig.Controls.Add(this.CHPControlableSN);
		this.GBPreAsig.Controls.Add(this.CHPRepetibleSN);
		this.GBPreAsig.Controls.Add(this.Label20);
		this.GBPreAsig.Controls.Add(this.Label19);
		this.GBPreAsig.Controls.Add(this.Label18);
		this.GBPreAsig.Controls.Add(this.Label17);
		this.GBPreAsig.Controls.Add(this.CHPDesglosableSN);
		this.GBPreAsig.Controls.Add(this.CHPRepetibleDualSN);
		this.GBPreAsig.Controls.Add(this.CHPDerivableSN);
		this.GBPreAsig.Controls.Add(this.CHPValorizableSN);
		this.GBPreAsig.Controls.Add(this.CHPHabilitadoSN);
		this.GBPreAsig.Controls.Add(this.CHPRestringibleCorreoSN);
		this.GBPreAsig.Controls.Add(this.CHPRestringible);
		this.GBPreAsig.Controls.Add(this.CHPRestringibleWebSN);
		this.GBPreAsig.Controls.Add(this.CHPRestringibleEstadSN);
		this.GBPreAsig.Controls.Add(this.CHPRestringibleResultSN);
		this.GBPreAsig.Controls.Add(this.CHPRestringibleImprSN);
		this.GBPreAsig.Controls.Add(this.CHComunicableSN);
		this.GBPreAsig.Controls.Add(this.CHPRestringibleSelecSN);
		this.GBPreAsig.Controls.Add(this.CBPPiePropio);
		this.GBPreAsig.Controls.Add(this.CHPInforme);
		this.GBPreAsig.Controls.Add(this.RBPPiePropio);
		this.GBPreAsig.Controls.Add(this.CHPSubGrupo);
		this.GBPreAsig.Controls.Add(this.RBPCualquieraA);
		this.GBPreAsig.Controls.Add(this.RBPExtendidoA);
		this.GBPreAsig.Controls.Add(this.RBPSeccionA);
		this.GBPreAsig.Controls.Add(this.CBPSubGrupo);
		this.GBPreAsig.Controls.Add(this.RBPUnicoA);
		this.GBPreAsig.Controls.Add(this.CHPCupos);
		this.GBPreAsig.Controls.Add(this.CHPFactor);
		this.GBPreAsig.Controls.Add(this.CHPIndicaciones);
		this.GBPreAsig.Controls.Add(this.CHPPlazo);
		this.GBPreAsig.Controls.Add(this.CHPDiasAviso);
		this.GBPreAsig.Controls.Add(this.CHPDiasEntregaSN);
		this.GBPreAsig.Controls.Add(this.CHPDiasEntrega);
		this.GBPreAsig.Controls.Add(this.CHPUrgenteSN);
		this.GBPreAsig.Controls.Add(this.CHPTipo);
		this.GBPreAsig.Controls.Add(this.CHPInicial);
		this.GBPreAsig.Controls.Add(this.CHPTMuestra);
		this.GBPreAsig.Controls.Add(this.CHPTipoTubo);
		this.GBPreAsig.Controls.Add(this.CHPSubSeccion);
		this.GBPreAsig.Controls.Add(this.CHPSeccion);
		this.GBPreAsig.Controls.Add(this.CHPDesvalidable);
		this.GBPreAsig.Controls.Add(this.CHPRecepcionable);
		this.GBPreAsig.Controls.Add(this.CHPDiasAvisoSN);
		this.GBPreAsig.Controls.Add(this.CHPControlable);
		this.GBPreAsig.Controls.Add(this.TBPCupos);
		this.GBPreAsig.Controls.Add(this.CHPRepetible);
		this.GBPreAsig.Controls.Add(this.TBPFactor);
		this.GBPreAsig.Controls.Add(this.CHPDesglosable);
		this.GBPreAsig.Controls.Add(this.CHPDerivable);
		this.GBPreAsig.Controls.Add(this.TBPDiasAviso);
		this.GBPreAsig.Controls.Add(this.CHPValorizable);
		this.GBPreAsig.Controls.Add(this.CHPUrgente);
		this.GBPreAsig.Controls.Add(this.TBPPlazo);
		this.GBPreAsig.Controls.Add(this.TBPInicial);
		this.GBPreAsig.Controls.Add(this.TBPDiasEntrega);
		this.GBPreAsig.Controls.Add(this.TBPIndicaciones);
		this.GBPreAsig.Controls.Add(this.CBPComunicable);
		this.GBPreAsig.Controls.Add(this.CHPComunicable);
		this.GBPreAsig.Controls.Add(this.CBPSubSeccion);
		this.GBPreAsig.Controls.Add(this.CHPHabilitado);
		this.GBPreAsig.Controls.Add(this.CBPTMuestra);
		this.GBPreAsig.Controls.Add(this.CBPTipoTubo);
		this.GBPreAsig.Controls.Add(this.CBPSeccion);
		this.GBPreAsig.Controls.Add(this.CBPTipo);
		this.GBPreAsig.Controls.Add(this.CHPDesglosableDualSN);
		this.GBPreAsig.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.GroupBox gBPreAsig = this.GBPreAsig;
		location = new System.Drawing.Point(12, 26);
		gBPreAsig.Location = location;
		this.GBPreAsig.Name = "GBPreAsig";
		System.Windows.Forms.GroupBox gBPreAsig2 = this.GBPreAsig;
		size = new System.Drawing.Size(984, 238);
		gBPreAsig2.Size = size;
		this.GBPreAsig.TabIndex = 253;
		this.GBPreAsig.TabStop = false;
		this.GBPreAsig.Text = "PreAsignación";
		this.GBPreAsig.Visible = false;
		this.CHPDesvalidableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDesvalidableSN = this.CHPDesvalidableSN;
		location = new System.Drawing.Point(877, 138);
		cHPDesvalidableSN.Location = location;
		this.CHPDesvalidableSN.Name = "CHPDesvalidableSN";
		System.Windows.Forms.CheckBox cHPDesvalidableSN2 = this.CHPDesvalidableSN;
		size = new System.Drawing.Size(54, 17);
		cHPDesvalidableSN2.Size = size;
		this.CHPDesvalidableSN.TabIndex = 165;
		this.CHPDesvalidableSN.Text = "sí/no";
		this.CHPDesvalidableSN.UseVisualStyleBackColor = true;
		this.CHPRecepcionableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRecepcionableSN = this.CHPRecepcionableSN;
		location = new System.Drawing.Point(877, 123);
		cHPRecepcionableSN.Location = location;
		this.CHPRecepcionableSN.Name = "CHPRecepcionableSN";
		System.Windows.Forms.CheckBox cHPRecepcionableSN2 = this.CHPRecepcionableSN;
		size = new System.Drawing.Size(54, 17);
		cHPRecepcionableSN2.Size = size;
		this.CHPRecepcionableSN.TabIndex = 164;
		this.CHPRecepcionableSN.Text = "sí/no";
		this.CHPRecepcionableSN.UseVisualStyleBackColor = true;
		this.CHPControlableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPControlableSN = this.CHPControlableSN;
		location = new System.Drawing.Point(877, 108);
		cHPControlableSN.Location = location;
		this.CHPControlableSN.Name = "CHPControlableSN";
		System.Windows.Forms.CheckBox cHPControlableSN2 = this.CHPControlableSN;
		size = new System.Drawing.Size(54, 17);
		cHPControlableSN2.Size = size;
		this.CHPControlableSN.TabIndex = 163;
		this.CHPControlableSN.Text = "sí/no";
		this.CHPControlableSN.UseVisualStyleBackColor = true;
		this.CHPRepetibleSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRepetibleSN = this.CHPRepetibleSN;
		location = new System.Drawing.Point(877, 93);
		cHPRepetibleSN.Location = location;
		this.CHPRepetibleSN.Name = "CHPRepetibleSN";
		System.Windows.Forms.CheckBox cHPRepetibleSN2 = this.CHPRepetibleSN;
		size = new System.Drawing.Size(54, 17);
		cHPRepetibleSN2.Size = size;
		this.CHPRepetibleSN.TabIndex = 161;
		this.CHPRepetibleSN.Text = "sí/no";
		this.CHPRepetibleSN.UseVisualStyleBackColor = true;
		this.Label20.AutoSize = true;
		System.Windows.Forms.Label label37 = this.Label20;
		location = new System.Drawing.Point(762, 17);
		label37.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label38 = this.Label20;
		size = new System.Drawing.Size(65, 13);
		label38.Size = size;
		this.Label20.TabIndex = 169;
		this.Label20.Text = "elemento:";
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label39 = this.Label19;
		location = new System.Drawing.Point(541, 17);
		label39.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label40 = this.Label19;
		size = new System.Drawing.Size(65, 13);
		label40.Size = size;
		this.Label19.TabIndex = 168;
		this.Label19.Text = "elemento:";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label41 = this.Label18;
		location = new System.Drawing.Point(270, 17);
		label41.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label42 = this.Label18;
		size = new System.Drawing.Size(65, 13);
		label42.Size = size;
		this.Label18.TabIndex = 167;
		this.Label18.Text = "elemento:";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label17;
		location = new System.Drawing.Point(6, 17);
		label43.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label44 = this.Label17;
		size = new System.Drawing.Size(65, 13);
		label44.Size = size;
		this.Label17.TabIndex = 166;
		this.Label17.Text = "elemento:";
		this.CHPDesglosableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDesglosableSN = this.CHPDesglosableSN;
		location = new System.Drawing.Point(877, 78);
		cHPDesglosableSN.Location = location;
		this.CHPDesglosableSN.Name = "CHPDesglosableSN";
		System.Windows.Forms.CheckBox cHPDesglosableSN2 = this.CHPDesglosableSN;
		size = new System.Drawing.Size(54, 17);
		cHPDesglosableSN2.Size = size;
		this.CHPDesglosableSN.TabIndex = 160;
		this.CHPDesglosableSN.Text = "sí/no";
		this.CHPDesglosableSN.UseVisualStyleBackColor = true;
		this.CHPRepetibleDualSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRepetibleDualSN = this.CHPRepetibleDualSN;
		location = new System.Drawing.Point(931, 93);
		cHPRepetibleDualSN.Location = location;
		this.CHPRepetibleDualSN.Name = "CHPRepetibleDualSN";
		System.Windows.Forms.CheckBox cHPRepetibleDualSN2 = this.CHPRepetibleDualSN;
		size = new System.Drawing.Size(54, 17);
		cHPRepetibleDualSN2.Size = size;
		this.CHPRepetibleDualSN.TabIndex = 162;
		this.CHPRepetibleDualSN.Text = "sí/no";
		this.CHPRepetibleDualSN.UseVisualStyleBackColor = true;
		this.CHPDerivableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDerivableSN = this.CHPDerivableSN;
		location = new System.Drawing.Point(877, 63);
		cHPDerivableSN.Location = location;
		this.CHPDerivableSN.Name = "CHPDerivableSN";
		System.Windows.Forms.CheckBox cHPDerivableSN2 = this.CHPDerivableSN;
		size = new System.Drawing.Size(54, 17);
		cHPDerivableSN2.Size = size;
		this.CHPDerivableSN.TabIndex = 158;
		this.CHPDerivableSN.Text = "sí/no";
		this.CHPDerivableSN.UseVisualStyleBackColor = true;
		this.CHPValorizableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPValorizableSN = this.CHPValorizableSN;
		location = new System.Drawing.Point(877, 48);
		cHPValorizableSN.Location = location;
		this.CHPValorizableSN.Name = "CHPValorizableSN";
		System.Windows.Forms.CheckBox cHPValorizableSN2 = this.CHPValorizableSN;
		size = new System.Drawing.Size(54, 17);
		cHPValorizableSN2.Size = size;
		this.CHPValorizableSN.TabIndex = 157;
		this.CHPValorizableSN.Text = "sí/no";
		this.CHPValorizableSN.UseVisualStyleBackColor = true;
		this.CHPHabilitadoSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPHabilitadoSN = this.CHPHabilitadoSN;
		location = new System.Drawing.Point(877, 33);
		cHPHabilitadoSN.Location = location;
		this.CHPHabilitadoSN.Name = "CHPHabilitadoSN";
		System.Windows.Forms.CheckBox cHPHabilitadoSN2 = this.CHPHabilitadoSN;
		size = new System.Drawing.Size(54, 17);
		cHPHabilitadoSN2.Size = size;
		this.CHPHabilitadoSN.TabIndex = 156;
		this.CHPHabilitadoSN.Text = "sí/no";
		this.CHPHabilitadoSN.UseVisualStyleBackColor = true;
		this.CHPRestringibleCorreoSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringibleCorreoSN = this.CHPRestringibleCorreoSN;
		location = new System.Drawing.Point(877, 200);
		cHPRestringibleCorreoSN.Location = location;
		this.CHPRestringibleCorreoSN.Name = "CHPRestringibleCorreoSN";
		System.Windows.Forms.CheckBox cHPRestringibleCorreoSN2 = this.CHPRestringibleCorreoSN;
		size = new System.Drawing.Size(95, 17);
		cHPRestringibleCorreoSN2.Size = size;
		this.CHPRestringibleCorreoSN.TabIndex = 137;
		this.CHPRestringibleCorreoSN.Text = "correo sí/no";
		this.CHPRestringibleCorreoSN.UseVisualStyleBackColor = true;
		this.CHPRestringible.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringible = this.CHPRestringible;
		location = new System.Drawing.Point(765, 153);
		cHPRestringible.Location = location;
		this.CHPRestringible.Name = "CHPRestringible";
		System.Windows.Forms.CheckBox cHPRestringible2 = this.CHPRestringible;
		size = new System.Drawing.Size(90, 17);
		cHPRestringible2.Size = size;
		this.CHPRestringible.TabIndex = 155;
		this.CHPRestringible.Text = "restringible";
		this.CHPRestringible.UseVisualStyleBackColor = true;
		this.CHPRestringibleWebSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringibleWebSN = this.CHPRestringibleWebSN;
		location = new System.Drawing.Point(877, 185);
		cHPRestringibleWebSN.Location = location;
		this.CHPRestringibleWebSN.Name = "CHPRestringibleWebSN";
		System.Windows.Forms.CheckBox cHPRestringibleWebSN2 = this.CHPRestringibleWebSN;
		size = new System.Drawing.Size(81, 17);
		cHPRestringibleWebSN2.Size = size;
		this.CHPRestringibleWebSN.TabIndex = 7;
		this.CHPRestringibleWebSN.Text = "web sí/no";
		this.CHPRestringibleWebSN.UseVisualStyleBackColor = true;
		this.CHPRestringibleEstadSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringibleEstadSN = this.CHPRestringibleEstadSN;
		location = new System.Drawing.Point(784, 200);
		cHPRestringibleEstadSN.Location = location;
		this.CHPRestringibleEstadSN.Name = "CHPRestringibleEstadSN";
		System.Windows.Forms.CheckBox cHPRestringibleEstadSN2 = this.CHPRestringibleEstadSN;
		size = new System.Drawing.Size(93, 17);
		cHPRestringibleEstadSN2.Size = size;
		this.CHPRestringibleEstadSN.TabIndex = 135;
		this.CHPRestringibleEstadSN.Text = "estad. sí/no";
		this.CHPRestringibleEstadSN.UseVisualStyleBackColor = true;
		this.CHPRestringibleResultSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringibleResultSN = this.CHPRestringibleResultSN;
		location = new System.Drawing.Point(877, 170);
		cHPRestringibleResultSN.Location = location;
		this.CHPRestringibleResultSN.Name = "CHPRestringibleResultSN";
		System.Windows.Forms.CheckBox cHPRestringibleResultSN2 = this.CHPRestringibleResultSN;
		size = new System.Drawing.Size(94, 17);
		cHPRestringibleResultSN2.Size = size;
		this.CHPRestringibleResultSN.TabIndex = 136;
		this.CHPRestringibleResultSN.Text = "result. sí/no";
		this.CHPRestringibleResultSN.UseVisualStyleBackColor = true;
		this.CHPRestringibleImprSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringibleImprSN = this.CHPRestringibleImprSN;
		location = new System.Drawing.Point(784, 185);
		cHPRestringibleImprSN.Location = location;
		this.CHPRestringibleImprSN.Name = "CHPRestringibleImprSN";
		System.Windows.Forms.CheckBox cHPRestringibleImprSN2 = this.CHPRestringibleImprSN;
		size = new System.Drawing.Size(86, 17);
		cHPRestringibleImprSN2.Size = size;
		this.CHPRestringibleImprSN.TabIndex = 134;
		this.CHPRestringibleImprSN.Text = "impr. sí/no";
		this.CHPRestringibleImprSN.UseVisualStyleBackColor = true;
		this.CHComunicableSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHComunicableSN = this.CHComunicableSN;
		location = new System.Drawing.Point(647, 192);
		cHComunicableSN.Location = location;
		this.CHComunicableSN.Name = "CHComunicableSN";
		System.Windows.Forms.CheckBox cHComunicableSN2 = this.CHComunicableSN;
		size = new System.Drawing.Size(54, 17);
		cHComunicableSN2.Size = size;
		this.CHComunicableSN.TabIndex = 154;
		this.CHComunicableSN.Text = "sí/no";
		this.CHComunicableSN.UseVisualStyleBackColor = true;
		this.CHPRestringibleSelecSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRestringibleSelecSN = this.CHPRestringibleSelecSN;
		location = new System.Drawing.Point(784, 170);
		cHPRestringibleSelecSN.Location = location;
		this.CHPRestringibleSelecSN.Name = "CHPRestringibleSelecSN";
		System.Windows.Forms.CheckBox cHPRestringibleSelecSN2 = this.CHPRestringibleSelecSN;
		size = new System.Drawing.Size(91, 17);
		cHPRestringibleSelecSN2.Size = size;
		this.CHPRestringibleSelecSN.TabIndex = 5;
		this.CHPRestringibleSelecSN.Text = "selec. sí/no";
		this.CHPRestringibleSelecSN.UseVisualStyleBackColor = true;
		this.CBPPiePropio.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPPiePropio.FormattingEnabled = true;
		this.CBPPiePropio.Items.AddRange(new object[3] { "", "1F", "2F" });
		System.Windows.Forms.ComboBox cBPPiePropio = this.CBPPiePropio;
		location = new System.Drawing.Point(584, 165);
		cBPPiePropio.Location = location;
		this.CBPPiePropio.Name = "CBPPiePropio";
		System.Windows.Forms.ComboBox cBPPiePropio2 = this.CBPPiePropio;
		size = new System.Drawing.Size(43, 21);
		cBPPiePropio2.Size = size;
		this.CBPPiePropio.TabIndex = 144;
		this.CHPInforme.AutoSize = true;
		System.Windows.Forms.CheckBox cHPInforme = this.CHPInforme;
		location = new System.Drawing.Point(544, 65);
		cHPInforme.Location = location;
		this.CHPInforme.Name = "CHPInforme";
		System.Windows.Forms.CheckBox cHPInforme2 = this.CHPInforme;
		size = new System.Drawing.Size(72, 17);
		cHPInforme2.Size = size;
		this.CHPInforme.TabIndex = 153;
		this.CHPInforme.Text = "Informe";
		this.CHPInforme.UseVisualStyleBackColor = true;
		this.RBPPiePropio.AutoSize = true;
		System.Windows.Forms.RadioButton rBPPiePropio = this.RBPPiePropio;
		location = new System.Drawing.Point(564, 148);
		rBPPiePropio.Location = location;
		this.RBPPiePropio.Name = "RBPPiePropio";
		System.Windows.Forms.RadioButton rBPPiePropio2 = this.RBPPiePropio;
		size = new System.Drawing.Size(166, 17);
		rBPPiePropio2.Size = size;
		this.RBPPiePropio.TabIndex = 143;
		this.RBPPiePropio.Text = "con Pie de página propio";
		this.RBPPiePropio.UseVisualStyleBackColor = true;
		this.CHPSubGrupo.AutoSize = true;
		System.Windows.Forms.CheckBox cHPSubGrupo = this.CHPSubGrupo;
		location = new System.Drawing.Point(544, 38);
		cHPSubGrupo.Location = location;
		this.CHPSubGrupo.Name = "CHPSubGrupo";
		System.Windows.Forms.CheckBox cHPSubGrupo2 = this.CHPSubGrupo;
		size = new System.Drawing.Size(83, 17);
		cHPSubGrupo2.Size = size;
		this.CHPSubGrupo.TabIndex = 152;
		this.CHPSubGrupo.Text = "SubGrupo";
		this.CHPSubGrupo.UseVisualStyleBackColor = true;
		this.RBPCualquieraA.AutoSize = true;
		System.Windows.Forms.RadioButton rBPCualquieraA = this.RBPCualquieraA;
		location = new System.Drawing.Point(564, 131);
		rBPCualquieraA.Location = location;
		this.RBPCualquieraA.Name = "RBPCualquieraA";
		System.Windows.Forms.RadioButton rBPCualquieraA2 = this.RBPCualquieraA;
		size = new System.Drawing.Size(188, 17);
		rBPCualquieraA2.Size = size;
		this.RBPCualquieraA.TabIndex = 2;
		this.RBPCualquieraA.Text = "agrupado con cualquier Sec.";
		this.RBPCualquieraA.UseVisualStyleBackColor = true;
		this.RBPExtendidoA.AutoSize = true;
		System.Windows.Forms.RadioButton rBPExtendidoA = this.RBPExtendidoA;
		location = new System.Drawing.Point(564, 97);
		rBPExtendidoA.Location = location;
		this.RBPExtendidoA.Name = "RBPExtendidoA";
		System.Windows.Forms.RadioButton rBPExtendidoA2 = this.RBPExtendidoA;
		size = new System.Drawing.Size(152, 17);
		rBPExtendidoA2.Size = size;
		this.RBPExtendidoA.TabIndex = 142;
		this.RBPExtendidoA.Text = "en más de una página";
		this.RBPExtendidoA.UseVisualStyleBackColor = true;
		this.RBPSeccionA.AutoSize = true;
		System.Windows.Forms.RadioButton rBPSeccionA = this.RBPSeccionA;
		location = new System.Drawing.Point(564, 114);
		rBPSeccionA.Location = location;
		this.RBPSeccionA.Name = "RBPSeccionA";
		System.Windows.Forms.RadioButton rBPSeccionA2 = this.RBPSeccionA;
		size = new System.Drawing.Size(150, 17);
		rBPSeccionA2.Size = size;
		this.RBPSeccionA.TabIndex = 1;
		this.RBPSeccionA.Text = "agrupado por Sección";
		this.RBPSeccionA.UseVisualStyleBackColor = true;
		this.CBPSubGrupo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPSubGrupo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPSubGrupo = this.CBPSubGrupo;
		location = new System.Drawing.Point(628, 35);
		cBPSubGrupo.Location = location;
		this.CBPSubGrupo.Name = "CBPSubGrupo";
		System.Windows.Forms.ComboBox cBPSubGrupo2 = this.CBPSubGrupo;
		size = new System.Drawing.Size(117, 21);
		cBPSubGrupo2.Size = size;
		this.CBPSubGrupo.TabIndex = 146;
		this.RBPUnicoA.AutoSize = true;
		System.Windows.Forms.RadioButton rBPUnicoA = this.RBPUnicoA;
		location = new System.Drawing.Point(564, 80);
		rBPUnicoA.Location = location;
		this.RBPUnicoA.Name = "RBPUnicoA";
		System.Windows.Forms.RadioButton rBPUnicoA2 = this.RBPUnicoA;
		size = new System.Drawing.Size(142, 17);
		rBPUnicoA2.Size = size;
		this.RBPUnicoA.TabIndex = 0;
		this.RBPUnicoA.Text = "solo en página única";
		this.RBPUnicoA.UseVisualStyleBackColor = true;
		this.CHPCupos.AutoSize = true;
		System.Windows.Forms.CheckBox cHPCupos = this.CHPCupos;
		location = new System.Drawing.Point(273, 196);
		cHPCupos.Location = location;
		this.CHPCupos.Name = "CHPCupos";
		System.Windows.Forms.CheckBox cHPCupos2 = this.CHPCupos;
		size = new System.Drawing.Size(62, 17);
		cHPCupos2.Size = size;
		this.CHPCupos.TabIndex = 151;
		this.CHPCupos.Text = "Cupos";
		this.CHPCupos.UseVisualStyleBackColor = true;
		this.CHPFactor.AutoSize = true;
		System.Windows.Forms.CheckBox cHPFactor = this.CHPFactor;
		location = new System.Drawing.Point(273, 171);
		cHPFactor.Location = location;
		this.CHPFactor.Name = "CHPFactor";
		System.Windows.Forms.CheckBox cHPFactor2 = this.CHPFactor;
		size = new System.Drawing.Size(60, 17);
		cHPFactor2.Size = size;
		this.CHPFactor.TabIndex = 150;
		this.CHPFactor.Text = "Factor";
		this.CHPFactor.UseVisualStyleBackColor = true;
		this.CHPIndicaciones.AutoSize = true;
		System.Windows.Forms.CheckBox cHPIndicaciones = this.CHPIndicaciones;
		location = new System.Drawing.Point(273, 146);
		cHPIndicaciones.Location = location;
		this.CHPIndicaciones.Name = "CHPIndicaciones";
		System.Windows.Forms.CheckBox cHPIndicaciones2 = this.CHPIndicaciones;
		size = new System.Drawing.Size(97, 17);
		cHPIndicaciones2.Size = size;
		this.CHPIndicaciones.TabIndex = 149;
		this.CHPIndicaciones.Text = "Indicaciones";
		this.CHPIndicaciones.UseVisualStyleBackColor = true;
		this.CHPPlazo.AutoSize = true;
		System.Windows.Forms.CheckBox cHPPlazo = this.CHPPlazo;
		location = new System.Drawing.Point(273, 122);
		cHPPlazo.Location = location;
		this.CHPPlazo.Name = "CHPPlazo";
		System.Windows.Forms.CheckBox cHPPlazo2 = this.CHPPlazo;
		size = new System.Drawing.Size(56, 17);
		cHPPlazo2.Size = size;
		this.CHPPlazo.TabIndex = 148;
		this.CHPPlazo.Text = "Plazo";
		this.CHPPlazo.UseVisualStyleBackColor = true;
		this.CHPDiasAviso.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDiasAviso = this.CHPDiasAviso;
		location = new System.Drawing.Point(273, 79);
		cHPDiasAviso.Location = location;
		this.CHPDiasAviso.Name = "CHPDiasAviso";
		System.Windows.Forms.CheckBox cHPDiasAviso2 = this.CHPDiasAviso;
		size = new System.Drawing.Size(149, 17);
		cHPDiasAviso2.Size = size;
		this.CHPDiasAviso.TabIndex = 146;
		this.CHPDiasAviso.Text = "Días Aviso Repetición";
		this.CHPDiasAviso.UseVisualStyleBackColor = true;
		this.CHPDiasEntregaSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDiasEntregaSN = this.CHPDiasEntregaSN;
		location = new System.Drawing.Point(424, 59);
		cHPDiasEntregaSN.Location = location;
		this.CHPDiasEntregaSN.Name = "CHPDiasEntregaSN";
		System.Windows.Forms.CheckBox cHPDiasEntregaSN2 = this.CHPDiasEntregaSN;
		size = new System.Drawing.Size(78, 17);
		cHPDiasEntregaSN2.Size = size;
		this.CHPDiasEntregaSN.TabIndex = 145;
		this.CHPDiasEntregaSN.Text = "abs sí/no";
		this.CHPDiasEntregaSN.UseVisualStyleBackColor = true;
		this.CHPDiasEntrega.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDiasEntrega = this.CHPDiasEntrega;
		location = new System.Drawing.Point(273, 37);
		cHPDiasEntrega.Location = location;
		this.CHPDiasEntrega.Name = "CHPDiasEntrega";
		System.Windows.Forms.CheckBox cHPDiasEntrega2 = this.CHPDiasEntrega;
		size = new System.Drawing.Size(99, 17);
		cHPDiasEntrega2.Size = size;
		this.CHPDiasEntrega.TabIndex = 144;
		this.CHPDiasEntrega.Text = "Días Entrega";
		this.CHPDiasEntrega.UseVisualStyleBackColor = true;
		this.CHPUrgenteSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPUrgenteSN = this.CHPUrgenteSN;
		location = new System.Drawing.Point(102, 58);
		cHPUrgenteSN.Location = location;
		this.CHPUrgenteSN.Name = "CHPUrgenteSN";
		System.Windows.Forms.CheckBox cHPUrgenteSN2 = this.CHPUrgenteSN;
		size = new System.Drawing.Size(54, 17);
		cHPUrgenteSN2.Size = size;
		this.CHPUrgenteSN.TabIndex = 143;
		this.CHPUrgenteSN.Text = "sí/no";
		this.CHPUrgenteSN.UseVisualStyleBackColor = true;
		this.CHPTipo.AutoSize = true;
		System.Windows.Forms.CheckBox cHPTipo = this.CHPTipo;
		location = new System.Drawing.Point(9, 35);
		cHPTipo.Location = location;
		this.CHPTipo.Name = "CHPTipo";
		System.Windows.Forms.CheckBox cHPTipo2 = this.CHPTipo;
		size = new System.Drawing.Size(50, 17);
		cHPTipo2.Size = size;
		this.CHPTipo.TabIndex = 142;
		this.CHPTipo.Text = "Tipo";
		this.CHPTipo.UseVisualStyleBackColor = true;
		this.CHPInicial.AutoSize = true;
		System.Windows.Forms.CheckBox cHPInicial = this.CHPInicial;
		location = new System.Drawing.Point(9, 81);
		cHPInicial.Location = location;
		this.CHPInicial.Name = "CHPInicial";
		System.Windows.Forms.CheckBox cHPInicial2 = this.CHPInicial;
		size = new System.Drawing.Size(60, 17);
		cHPInicial2.Size = size;
		this.CHPInicial.TabIndex = 141;
		this.CHPInicial.Text = "Inicial";
		this.CHPInicial.UseVisualStyleBackColor = true;
		this.CHPTMuestra.AutoSize = true;
		System.Windows.Forms.CheckBox cHPTMuestra = this.CHPTMuestra;
		location = new System.Drawing.Point(9, 179);
		cHPTMuestra.Location = location;
		this.CHPTMuestra.Name = "CHPTMuestra";
		System.Windows.Forms.CheckBox cHPTMuestra2 = this.CHPTMuestra;
		size = new System.Drawing.Size(84, 17);
		cHPTMuestra2.Size = size;
		this.CHPTMuestra.TabIndex = 140;
		this.CHPTMuestra.Text = "T. Muestra";
		this.CHPTMuestra.UseVisualStyleBackColor = true;
		this.CHPTipoTubo.AutoSize = true;
		System.Windows.Forms.CheckBox cHPTipoTubo = this.CHPTipoTubo;
		location = new System.Drawing.Point(9, 155);
		cHPTipoTubo.Location = location;
		this.CHPTipoTubo.Name = "CHPTipoTubo";
		System.Windows.Forms.CheckBox cHPTipoTubo2 = this.CHPTipoTubo;
		size = new System.Drawing.Size(81, 17);
		cHPTipoTubo2.Size = size;
		this.CHPTipoTubo.TabIndex = 139;
		this.CHPTipoTubo.Text = "Tipo Tubo";
		this.CHPTipoTubo.UseVisualStyleBackColor = true;
		this.CHPSubSeccion.AutoSize = true;
		System.Windows.Forms.CheckBox cHPSubSeccion = this.CHPSubSeccion;
		location = new System.Drawing.Point(9, 131);
		cHPSubSeccion.Location = location;
		this.CHPSubSeccion.Name = "CHPSubSeccion";
		System.Windows.Forms.CheckBox cHPSubSeccion2 = this.CHPSubSeccion;
		size = new System.Drawing.Size(92, 17);
		cHPSubSeccion2.Size = size;
		this.CHPSubSeccion.TabIndex = 138;
		this.CHPSubSeccion.Text = "SubSección";
		this.CHPSubSeccion.UseVisualStyleBackColor = true;
		this.CHPSeccion.AutoSize = true;
		System.Windows.Forms.CheckBox cHPSeccion = this.CHPSeccion;
		location = new System.Drawing.Point(9, 107);
		cHPSeccion.Location = location;
		this.CHPSeccion.Name = "CHPSeccion";
		System.Windows.Forms.CheckBox cHPSeccion2 = this.CHPSeccion;
		size = new System.Drawing.Size(70, 17);
		cHPSeccion2.Size = size;
		this.CHPSeccion.TabIndex = 137;
		this.CHPSeccion.Text = "Sección";
		this.CHPSeccion.UseVisualStyleBackColor = true;
		this.CHPDesvalidable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDesvalidable = this.CHPDesvalidable;
		location = new System.Drawing.Point(765, 138);
		cHPDesvalidable.Location = location;
		this.CHPDesvalidable.Name = "CHPDesvalidable";
		System.Windows.Forms.CheckBox cHPDesvalidable2 = this.CHPDesvalidable;
		size = new System.Drawing.Size(97, 17);
		cHPDesvalidable2.Size = size;
		this.CHPDesvalidable.TabIndex = 75;
		this.CHPDesvalidable.Text = "desvalidable";
		this.CHPDesvalidable.UseVisualStyleBackColor = true;
		this.CHPRecepcionable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRecepcionable = this.CHPRecepcionable;
		location = new System.Drawing.Point(765, 123);
		cHPRecepcionable.Location = location;
		this.CHPRecepcionable.Name = "CHPRecepcionable";
		System.Windows.Forms.CheckBox cHPRecepcionable2 = this.CHPRecepcionable;
		size = new System.Drawing.Size(105, 17);
		cHPRecepcionable2.Size = size;
		this.CHPRecepcionable.TabIndex = 72;
		this.CHPRecepcionable.Text = "recepcionable";
		this.CHPRecepcionable.UseVisualStyleBackColor = true;
		this.CHPDiasAvisoSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDiasAvisoSN = this.CHPDiasAvisoSN;
		location = new System.Drawing.Point(424, 101);
		cHPDiasAvisoSN.Location = location;
		this.CHPDiasAvisoSN.Name = "CHPDiasAvisoSN";
		System.Windows.Forms.CheckBox cHPDiasAvisoSN2 = this.CHPDiasAvisoSN;
		size = new System.Drawing.Size(78, 17);
		cHPDiasAvisoSN2.Size = size;
		this.CHPDiasAvisoSN.TabIndex = 80;
		this.CHPDiasAvisoSN.Text = "abs sí/no";
		this.CHPDiasAvisoSN.UseVisualStyleBackColor = true;
		this.CHPControlable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPControlable = this.CHPControlable;
		location = new System.Drawing.Point(765, 108);
		cHPControlable.Location = location;
		this.CHPControlable.Name = "CHPControlable";
		System.Windows.Forms.CheckBox cHPControlable2 = this.CHPControlable;
		size = new System.Drawing.Size(89, 17);
		cHPControlable2.Size = size;
		this.CHPControlable.TabIndex = 71;
		this.CHPControlable.Text = "controlable";
		this.CHPControlable.UseVisualStyleBackColor = true;
		this.TBPCupos.BackColor = System.Drawing.SystemColors.Control;
		this.TBPCupos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPCupos.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPCupos = this.TBPCupos;
		location = new System.Drawing.Point(424, 193);
		tBPCupos.Location = location;
		this.TBPCupos.MaxLength = 3;
		this.TBPCupos.Name = "TBPCupos";
		System.Windows.Forms.TextBox tBPCupos2 = this.TBPCupos;
		size = new System.Drawing.Size(35, 23);
		tBPCupos2.Size = size;
		this.TBPCupos.TabIndex = 83;
		this.TBPCupos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CHPRepetible.AutoSize = true;
		System.Windows.Forms.CheckBox cHPRepetible = this.CHPRepetible;
		location = new System.Drawing.Point(765, 93);
		cHPRepetible.Location = location;
		this.CHPRepetible.Name = "CHPRepetible";
		System.Windows.Forms.CheckBox cHPRepetible2 = this.CHPRepetible;
		size = new System.Drawing.Size(76, 17);
		cHPRepetible2.Size = size;
		this.CHPRepetible.TabIndex = 67;
		this.CHPRepetible.Text = "repetible";
		this.CHPRepetible.UseVisualStyleBackColor = true;
		this.TBPFactor.BackColor = System.Drawing.SystemColors.Control;
		this.TBPFactor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPFactor.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPFactor = this.TBPFactor;
		location = new System.Drawing.Point(424, 168);
		tBPFactor.Location = location;
		this.TBPFactor.MaxLength = 2;
		this.TBPFactor.Name = "TBPFactor";
		System.Windows.Forms.TextBox tBPFactor2 = this.TBPFactor;
		size = new System.Drawing.Size(35, 23);
		tBPFactor2.Size = size;
		this.TBPFactor.TabIndex = 12;
		this.TBPFactor.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CHPDesglosable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDesglosable = this.CHPDesglosable;
		location = new System.Drawing.Point(765, 78);
		cHPDesglosable.Location = location;
		this.CHPDesglosable.Name = "CHPDesglosable";
		System.Windows.Forms.CheckBox cHPDesglosable2 = this.CHPDesglosable;
		size = new System.Drawing.Size(93, 17);
		cHPDesglosable2.Size = size;
		this.CHPDesglosable.TabIndex = 32;
		this.CHPDesglosable.Text = "desglosable";
		this.CHPDesglosable.UseVisualStyleBackColor = true;
		this.CHPDerivable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDerivable = this.CHPDerivable;
		location = new System.Drawing.Point(765, 63);
		cHPDerivable.Location = location;
		this.CHPDerivable.Name = "CHPDerivable";
		System.Windows.Forms.CheckBox cHPDerivable2 = this.CHPDerivable;
		size = new System.Drawing.Size(79, 17);
		cHPDerivable2.Size = size;
		this.CHPDerivable.TabIndex = 68;
		this.CHPDerivable.Text = "derivable";
		this.CHPDerivable.UseVisualStyleBackColor = true;
		this.TBPDiasAviso.BackColor = System.Drawing.SystemColors.Control;
		this.TBPDiasAviso.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPDiasAviso.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPDiasAviso = this.TBPDiasAviso;
		location = new System.Drawing.Point(424, 76);
		tBPDiasAviso.Location = location;
		this.TBPDiasAviso.MaxLength = 3;
		this.TBPDiasAviso.Name = "TBPDiasAviso";
		System.Windows.Forms.TextBox tBPDiasAviso2 = this.TBPDiasAviso;
		size = new System.Drawing.Size(37, 23);
		tBPDiasAviso2.Size = size;
		this.TBPDiasAviso.TabIndex = 12;
		this.TBPDiasAviso.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.CHPValorizable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPValorizable = this.CHPValorizable;
		location = new System.Drawing.Point(765, 48);
		cHPValorizable.Location = location;
		this.CHPValorizable.Name = "CHPValorizable";
		System.Windows.Forms.CheckBox cHPValorizable2 = this.CHPValorizable;
		size = new System.Drawing.Size(88, 17);
		cHPValorizable2.Size = size;
		this.CHPValorizable.TabIndex = 6;
		this.CHPValorizable.Text = "valorizable";
		this.CHPValorizable.UseVisualStyleBackColor = true;
		this.CHPUrgente.AutoSize = true;
		System.Windows.Forms.CheckBox cHPUrgente = this.CHPUrgente;
		location = new System.Drawing.Point(9, 58);
		cHPUrgente.Location = location;
		this.CHPUrgente.Name = "CHPUrgente";
		System.Windows.Forms.CheckBox cHPUrgente2 = this.CHPUrgente;
		size = new System.Drawing.Size(71, 17);
		cHPUrgente2.Size = size;
		this.CHPUrgente.TabIndex = 132;
		this.CHPUrgente.Text = "Urgente";
		this.CHPUrgente.UseVisualStyleBackColor = true;
		this.TBPPlazo.BackColor = System.Drawing.SystemColors.Control;
		this.TBPPlazo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPPlazo.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPPlazo = this.TBPPlazo;
		location = new System.Drawing.Point(424, 118);
		tBPPlazo.Location = location;
		this.TBPPlazo.MaxLength = 25;
		this.TBPPlazo.Name = "TBPPlazo";
		System.Windows.Forms.TextBox tBPPlazo2 = this.TBPPlazo;
		size = new System.Drawing.Size(111, 23);
		tBPPlazo2.Size = size;
		this.TBPPlazo.TabIndex = 13;
		this.TBPInicial.BackColor = System.Drawing.SystemColors.Control;
		this.TBPInicial.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPInicial.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPInicial = this.TBPInicial;
		location = new System.Drawing.Point(102, 78);
		tBPInicial.Location = location;
		this.TBPInicial.MaxLength = 1;
		this.TBPInicial.Name = "TBPInicial";
		System.Windows.Forms.TextBox tBPInicial2 = this.TBPInicial;
		size = new System.Drawing.Size(20, 23);
		tBPInicial2.Size = size;
		this.TBPInicial.TabIndex = 131;
		this.TBPInicial.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBPDiasEntrega.BackColor = System.Drawing.SystemColors.Control;
		this.TBPDiasEntrega.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPDiasEntrega.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPDiasEntrega = this.TBPDiasEntrega;
		location = new System.Drawing.Point(424, 34);
		tBPDiasEntrega.Location = location;
		this.TBPDiasEntrega.MaxLength = 3;
		this.TBPDiasEntrega.Name = "TBPDiasEntrega";
		System.Windows.Forms.TextBox tBPDiasEntrega2 = this.TBPDiasEntrega;
		size = new System.Drawing.Size(37, 23);
		tBPDiasEntrega2.Size = size;
		this.TBPDiasEntrega.TabIndex = 11;
		this.TBPDiasEntrega.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.TBPIndicaciones.BackColor = System.Drawing.SystemColors.Control;
		this.TBPIndicaciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPIndicaciones.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPIndicaciones = this.TBPIndicaciones;
		location = new System.Drawing.Point(375, 143);
		tBPIndicaciones.Location = location;
		this.TBPIndicaciones.MaxLength = 100;
		this.TBPIndicaciones.Name = "TBPIndicaciones";
		System.Windows.Forms.TextBox tBPIndicaciones2 = this.TBPIndicaciones;
		size = new System.Drawing.Size(160, 23);
		tBPIndicaciones2.Size = size;
		this.TBPIndicaciones.TabIndex = 12;
		this.CBPComunicable.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPComunicable.FormattingEnabled = true;
		this.CBPComunicable.Items.AddRange(new object[5] { "", "Hematología", "Química", "Hormonas", "Orina" });
		System.Windows.Forms.ComboBox cBPComunicable = this.CBPComunicable;
		location = new System.Drawing.Point(647, 209);
		cBPComunicable.Location = location;
		this.CBPComunicable.Name = "CBPComunicable";
		System.Windows.Forms.ComboBox cBPComunicable2 = this.CBPComunicable;
		size = new System.Drawing.Size(94, 21);
		cBPComunicable2.Size = size;
		this.CBPComunicable.TabIndex = 57;
		this.CHPComunicable.AutoSize = true;
		System.Windows.Forms.CheckBox cHPComunicable = this.CHPComunicable;
		location = new System.Drawing.Point(544, 192);
		cHPComunicable.Location = location;
		this.CHPComunicable.Name = "CHPComunicable";
		System.Windows.Forms.CheckBox cHPComunicable2 = this.CHPComunicable;
		size = new System.Drawing.Size(97, 17);
		cHPComunicable2.Size = size;
		this.CHPComunicable.TabIndex = 54;
		this.CHPComunicable.Text = "comunicable";
		this.CHPComunicable.UseVisualStyleBackColor = true;
		this.CBPSubSeccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPSubSeccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPSubSeccion = this.CBPSubSeccion;
		location = new System.Drawing.Point(102, 128);
		cBPSubSeccion.Location = location;
		this.CBPSubSeccion.Name = "CBPSubSeccion";
		System.Windows.Forms.ComboBox cBPSubSeccion2 = this.CBPSubSeccion;
		size = new System.Drawing.Size(157, 21);
		cBPSubSeccion2.Size = size;
		this.CBPSubSeccion.TabIndex = 26;
		this.CHPHabilitado.AutoSize = true;
		System.Windows.Forms.CheckBox cHPHabilitado = this.CHPHabilitado;
		location = new System.Drawing.Point(765, 33);
		cHPHabilitado.Location = location;
		this.CHPHabilitado.Name = "CHPHabilitado";
		System.Windows.Forms.CheckBox cHPHabilitado2 = this.CHPHabilitado;
		size = new System.Drawing.Size(81, 17);
		cHPHabilitado2.Size = size;
		this.CHPHabilitado.TabIndex = 4;
		this.CHPHabilitado.Text = "habilitado";
		this.CHPHabilitado.UseVisualStyleBackColor = true;
		this.CBPTMuestra.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPTMuestra.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPTMuestra = this.CBPTMuestra;
		location = new System.Drawing.Point(102, 176);
		cBPTMuestra.Location = location;
		this.CBPTMuestra.Name = "CBPTMuestra";
		System.Windows.Forms.ComboBox cBPTMuestra2 = this.CBPTMuestra;
		size = new System.Drawing.Size(157, 21);
		cBPTMuestra2.Size = size;
		this.CBPTMuestra.TabIndex = 52;
		this.CBPTipoTubo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPTipoTubo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPTipoTubo = this.CBPTipoTubo;
		location = new System.Drawing.Point(102, 152);
		cBPTipoTubo.Location = location;
		this.CBPTipoTubo.Name = "CBPTipoTubo";
		System.Windows.Forms.ComboBox cBPTipoTubo2 = this.CBPTipoTubo;
		size = new System.Drawing.Size(157, 21);
		cBPTipoTubo2.Size = size;
		this.CBPTipoTubo.TabIndex = 28;
		this.CBPSeccion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPSeccion.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBPSeccion = this.CBPSeccion;
		location = new System.Drawing.Point(102, 104);
		cBPSeccion.Location = location;
		this.CBPSeccion.Name = "CBPSeccion";
		System.Windows.Forms.ComboBox cBPSeccion2 = this.CBPSeccion;
		size = new System.Drawing.Size(157, 21);
		cBPSeccion2.Size = size;
		this.CBPSeccion.TabIndex = 16;
		this.CBPTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBPTipo.FormattingEnabled = true;
		this.CBPTipo.Items.AddRange(new object[6] { "", "Prestación", "Característica", "Comentario", "Antibiótico", "Insumo" });
		System.Windows.Forms.ComboBox cBPTipo = this.CBPTipo;
		location = new System.Drawing.Point(102, 32);
		cBPTipo.Location = location;
		this.CBPTipo.Name = "CBPTipo";
		System.Windows.Forms.ComboBox cBPTipo2 = this.CBPTipo;
		size = new System.Drawing.Size(116, 21);
		cBPTipo2.Size = size;
		this.CBPTipo.TabIndex = 66;
		this.CHPDesglosableDualSN.AutoSize = true;
		System.Windows.Forms.CheckBox cHPDesglosableDualSN = this.CHPDesglosableDualSN;
		location = new System.Drawing.Point(931, 78);
		cHPDesglosableDualSN.Location = location;
		this.CHPDesglosableDualSN.Name = "CHPDesglosableDualSN";
		System.Windows.Forms.CheckBox cHPDesglosableDualSN2 = this.CHPDesglosableDualSN;
		size = new System.Drawing.Size(54, 17);
		cHPDesglosableDualSN2.Size = size;
		this.CHPDesglosableDualSN.TabIndex = 159;
		this.CHPDesglosableDualSN.Text = "sí/no";
		this.CHPDesglosableDualSN.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPrioridades = this._BPrioridades;
		location = new System.Drawing.Point(263, 620);
		bPrioridades.Location = location;
		this._BPrioridades.Name = "BPrioridades";
		System.Windows.Forms.Button bPrioridades2 = this._BPrioridades;
		size = new System.Drawing.Size(71, 24);
		bPrioridades2.Size = size;
		this._BPrioridades.TabIndex = 254;
		this._BPrioridades.Text = "Prioridades";
		this._BPrioridades.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSimiles = this._BSimiles;
		location = new System.Drawing.Point(185, 620);
		bSimiles.Location = location;
		this._BSimiles.Name = "BSimiles";
		System.Windows.Forms.Button bSimiles2 = this._BSimiles;
		size = new System.Drawing.Size(71, 24);
		bSimiles2.Size = size;
		this._BSimiles.TabIndex = 255;
		this._BSimiles.Text = "Símiles";
		this._BSimiles.UseVisualStyleBackColor = true;
		this.CHL2.AutoSize = true;
		this.CHL2.Checked = true;
		this.CHL2.CheckState = System.Windows.Forms.CheckState.Checked;
		System.Windows.Forms.CheckBox cHL3 = this.CHL2;
		location = new System.Drawing.Point(173, 652);
		cHL3.Location = location;
		this.CHL2.Name = "CHL2";
		System.Windows.Forms.CheckBox cHL4 = this.CHL2;
		size = new System.Drawing.Size(15, 14);
		cHL4.Size = size;
		this.CHL2.TabIndex = 256;
		this.CHL2.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEnviar = this._BEnviar;
		location = new System.Drawing.Point(263, 651);
		bEnviar.Location = location;
		this._BEnviar.Name = "BEnviar";
		System.Windows.Forms.Button bEnviar2 = this._BEnviar;
		size = new System.Drawing.Size(71, 24);
		bEnviar2.Size = size;
		this._BEnviar.TabIndex = 257;
		this._BEnviar.Text = "Enviar";
		this._BEnviar.UseVisualStyleBackColor = true;
		this.RBSw.AutoSize = true;
		this.RBSw.BackColor = System.Drawing.Color.Transparent;
		this.RBSw.Checked = true;
		System.Windows.Forms.RadioButton rBSw = this.RBSw;
		location = new System.Drawing.Point(335, 640);
		rBSw.Location = location;
		this.RBSw.Name = "RBSw";
		System.Windows.Forms.RadioButton rBSw2 = this.RBSw;
		size = new System.Drawing.Size(43, 17);
		rBSw2.Size = size;
		this.RBSw.TabIndex = 258;
		this.RBSw.TabStop = true;
		this.RBSw.Text = "SW";
		this.RBSw.UseVisualStyleBackColor = false;
		this.RBSw.Visible = false;
		this.RBFtp.AutoSize = true;
		this.RBFtp.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBFtp = this.RBFtp;
		location = new System.Drawing.Point(335, 651);
		rBFtp.Location = location;
		this.RBFtp.Name = "RBFtp";
		System.Windows.Forms.RadioButton rBFtp2 = this.RBFtp;
		size = new System.Drawing.Size(45, 17);
		rBFtp2.Size = size;
		this.RBFtp.TabIndex = 259;
		this.RBFtp.Text = "FTP";
		this.RBFtp.UseVisualStyleBackColor = false;
		this.RBFtp.Visible = false;
		System.Windows.Forms.Button bEstructuras = this._BEstructuras;
		location = new System.Drawing.Point(183, 620);
		bEstructuras.Location = location;
		this._BEstructuras.Name = "BEstructuras";
		System.Windows.Forms.Button bEstructuras2 = this._BEstructuras;
		size = new System.Drawing.Size(71, 24);
		bEstructuras2.Size = size;
		this._BEstructuras.TabIndex = 260;
		this._BEstructuras.Text = "Estructuras";
		this._BEstructuras.UseVisualStyleBackColor = true;
		this._BEstructuras.Visible = false;
		this.CHT.AutoSize = true;
		System.Windows.Forms.CheckBox cHT = this.CHT;
		location = new System.Drawing.Point(85, 621);
		cHT.Location = location;
		this.CHT.Name = "CHT";
		System.Windows.Forms.CheckBox cHT2 = this.CHT;
		size = new System.Drawing.Size(15, 14);
		cHT2.Size = size;
		this.CHT.TabIndex = 261;
		this.CHT.UseVisualStyleBackColor = true;
		this.RBBd.AutoSize = true;
		this.RBBd.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.RadioButton rBBd = this.RBBd;
		location = new System.Drawing.Point(335, 663);
		rBBd.Location = location;
		this.RBBd.Name = "RBBd";
		System.Windows.Forms.RadioButton rBBd2 = this.RBBd;
		size = new System.Drawing.Size(40, 17);
		rBBd2.Size = size;
		this.RBBd.TabIndex = 262;
		this.RBBd.Text = "BD";
		this.RBBd.UseVisualStyleBackColor = false;
		this.RBBd.Visible = false;
		this.CHEst.AutoSize = true;
		System.Windows.Forms.CheckBox cHEst = this.CHEst;
		location = new System.Drawing.Point(318, 27);
		cHEst.Location = location;
		this.CHEst.Name = "CHEst";
		System.Windows.Forms.CheckBox cHEst2 = this.CHEst;
		size = new System.Drawing.Size(108, 17);
		cHEst2.Size = size;
		this.CHEst.TabIndex = 147;
		this.CHEst.Text = "con Estructura";
		this.CHEst.UseVisualStyleBackColor = true;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this.RBBd);
		this.Controls.Add(this.CHT);
		this.Controls.Add(this._BEstructuras);
		this.Controls.Add(this.RBFtp);
		this.Controls.Add(this.RBSw);
		this.Controls.Add(this._BEnviar);
		this.Controls.Add(this.CHL2);
		this.Controls.Add(this._BSimiles);
		this.Controls.Add(this._BPrioridades);
		this.Controls.Add(this._BAsignar);
		this.Controls.Add(this._BPreasignar);
		this.Controls.Add(this._BSubGrupos);
		this.Controls.Add(this.CHL);
		this.Controls.Add(this._B9);
		this.Controls.Add(this._BZ);
		this.Controls.Add(this._BY);
		this.Controls.Add(this._BX);
		this.Controls.Add(this._BW);
		this.Controls.Add(this._BV);
		this.Controls.Add(this._BU);
		this.Controls.Add(this._BT);
		this.Controls.Add(this._BS);
		this.Controls.Add(this._BR);
		this.Controls.Add(this._BQ);
		this.Controls.Add(this._BP);
		this.Controls.Add(this._BO);
		this.Controls.Add(this._BN);
		this.Controls.Add(this._BM);
		this.Controls.Add(this._BL);
		this.Controls.Add(this._BK);
		this.Controls.Add(this._BJ);
		this.Controls.Add(this._BI);
		this.Controls.Add(this._BH);
		this.Controls.Add(this._BG);
		this.Controls.Add(this._BF);
		this.Controls.Add(this._BE);
		this.Controls.Add(this._BD);
		this.Controls.Add(this._BC);
		this.Controls.Add(this._BB);
		this.Controls.Add(this._BA);
		this.Controls.Add(this._BAZ);
		this.Controls.Add(this._BRefresco);
		this.Controls.Add(this._BCopiarDef);
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this._BGrupos);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this._BRecopilar);
		this.Controls.Add(this._BPlanilla);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this._BExportar);
		this.Controls.Add(this._BIngreso);
		this.Controls.Add(this._BInforme);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BEliminar);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BImportar);
		this.Controls.Add(this._BListar);
		this.Controls.Add(this._BAplicar);
		this.Controls.Add(this.GBSeleccion);
		this.Controls.Add(this.CHAfb);
		this.Controls.Add(this._BPegarDef);
		this.Controls.Add(this.GBDefinicion);
		this.Controls.Add(this.GBPreAsig);
		this.Controls.Add(this._DGVExamenes);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.KeyPreview = true;
		this.Name = "Menu71_PrestacionesDefinicion";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Definición de Prestaciones]";
		this.GBSeleccion.ResumeLayout(false);
		this.GBSeleccion.PerformLayout();
		this.GBDefinicion.ResumeLayout(false);
		this.GBDefinicion.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this.DGVInstancias).EndInit();
		this.GBEP.ResumeLayout(false);
		this.GBEP.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.GBVarios.ResumeLayout(false);
		this.GBVarios.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEstadistica).EndInit();
		this.GBInforme.ResumeLayout(false);
		this.GBInforme.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVExamenes).EndInit();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.GBPreAsig.ResumeLayout(false);
		this.GBPreAsig.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void PrestacionesDef_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Prestaciones]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
			BRefresco.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Prestaciones]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		servidorweb0 = MyProject.Forms.Menu00_Base.LWeb0.Text;
		servidorweb = Strings.Mid(MyProject.Forms.Menu00_Base.LWeb.Text, 19);
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		FijarColumnas();
		proceso = true;
		LeerElementos();
		LeerCombos();
		LeerGrupos();
		LeerSubGrupos();
		LeerPrestaciones();
		LeerExamenes("");
		proceso = false;
		InHabilitarTextos();
		HabilitarBotones();
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BCrear.Enabled = true;
		}
		else
		{
			BCrear.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BModificar.Enabled = true;
		}
		else
		{
			BModificar.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BEliminar.Enabled = true;
		}
		else
		{
			BEliminar.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BCopiarDef.Enabled = true;
		}
		else
		{
			BCopiarDef.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BPreasignar.Enabled = true;
		}
		else
		{
			BPreasignar.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BAsignar.Enabled = true;
		}
		else
		{
			BAsignar.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 54, 1), "1", TextCompare: false) == 0)
		{
			BPegarDef.Enabled = true;
		}
		else
		{
			BPegarDef.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 55, 1), "1", TextCompare: false) == 0)
		{
			BInforme.Enabled = true;
		}
		else
		{
			BInforme.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 56, 1), "1", TextCompare: false) == 0)
		{
			BIngreso.Enabled = true;
		}
		else
		{
			BIngreso.Enabled = false;
		}
		if (Operators.CompareString(Strings.Mid(perfil, 57, 1), "1", TextCompare: false) == 0)
		{
			BPlanilla.Enabled = true;
		}
		else
		{
			BPlanilla.Enabled = false;
		}
		if ((Operators.CompareString(servidorweb0, "?", TextCompare: false) == 0) | soporte)
		{
			BSimiles.Visible = false;
			BEstructuras.Visible = true;
		}
		else
		{
			BSimiles.Visible = true;
			BEstructuras.Visible = false;
		}
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
		DGVExamenes.Focus();
	}

	private void Me_FormClosing(object sender, FormClosingEventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión y Salir del Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			ProjectData.EndApp();
		}
		e.Cancel = true;
	}

	private void PrestaDef_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		DGVExamenes.Focus();
	}

	private void PrestaDef_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 27 && LBPrestaciones.Visible)
		{
			LBPrestaciones.Visible = false;
		}
	}

	public void Refrescar()
	{
		proceso = true;
		LeerElementos();
		LeerCombos();
		LeerGrupos();
		LeerSubGrupos();
		LeerExamenes("");
		proceso = false;
		LimpiarTextos();
		InHabilitarTextos();
		HabilitarBotones();
	}

	public void LeerAtributos(string atributo)
	{
		if (Operators.CompareString(Strings.Mid(atributo, 1, 4), "0000", TextCompare: false) == 0)
		{
			TSMIPre.Enabled = false;
		}
		else
		{
			TSMIPre.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 1, 2), "00", TextCompare: false) == 0)
			{
				TSMICitaciones.Enabled = false;
			}
			else
			{
				TSMICitaciones.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 3, 2), "00", TextCompare: false) == 0)
			{
				TSMICotizaciones.Enabled = false;
			}
			else
			{
				TSMICotizaciones.Enabled = true;
			}
		}
		if ((Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0))
		{
			TSMIRutina.Enabled = false;
		}
		else
		{
			TSMIRutina.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIToma.Enabled = false;
			}
			else
			{
				TSMIToma.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 63, 1), "0", TextCompare: false) == 0)
			{
				TSMIRecepcion.Enabled = false;
			}
			else
			{
				TSMIRecepcion.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 5, 23), "00000000000000000000000", TextCompare: false) == 0)
			{
				TSMIAtencion.Enabled = false;
			}
			else
			{
				TSMIAtencion.Enabled = true;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 28, 3), "000", TextCompare: false) == 0)
		{
			TSMIFlujo.Enabled = false;
		}
		else
		{
			TSMIFlujo.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 28, 1), "1", TextCompare: false) == 0)
			{
				TSMITransferencias.Enabled = true;
			}
			else
			{
				TSMITransferencias.Enabled = false;
			}
			if ((Operators.CompareString(Strings.Mid(atributo, 29, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(atributo, 68, 1), "1", TextCompare: false) == 0))
			{
				TSMIRespaldos.Enabled = true;
			}
			else
			{
				TSMIRespaldos.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 30, 1), "1", TextCompare: false) == 0)
			{
				TSMIIntercambios.Enabled = true;
			}
			else
			{
				TSMIIntercambios.Enabled = false;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 59, 4), "0000", TextCompare: false) == 0)
		{
			TSMIEstadistica.Enabled = false;
		}
		else
		{
			TSMIEstadistica.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 59, 1), "1", TextCompare: false) == 0)
			{
				TSMIGeneral.Enabled = true;
			}
			else
			{
				TSMIGeneral.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 60, 1), "1", TextCompare: false) == 0)
			{
				TSMIEspecifica.Enabled = true;
			}
			else
			{
				TSMIEspecifica.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 61, 1), "1", TextCompare: false) == 0)
			{
				TSMIValorizada.Enabled = true;
			}
			else
			{
				TSMIValorizada.Enabled = false;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 62, 1), "1", TextCompare: false) == 0)
			{
				TSMICalidad.Enabled = true;
			}
			else
			{
				TSMICalidad.Enabled = false;
			}
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIParametrizacion.Enabled = true;
			TSMISistema.Enabled = true;
			TSMIGlobal.Enabled = true;
			TSMILocal.Enabled = true;
		}
		else
		{
			TSMISistema.Enabled = false;
			if ((Operators.CompareString(Strings.Mid(atributo, 32, 4), "0000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 48, 1), "0", TextCompare: false) == 0))
			{
				TSMIParametrizacion.Enabled = false;
				TSMIFormatos.Enabled = false;
			}
			else
			{
				if (Operators.CompareString(Strings.Mid(atributo, 32, 1), "1", TextCompare: false) == 0)
				{
					TSMIFormatosInf.Enabled = true;
				}
				else
				{
					TSMIFormatosInf.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 33, 1), "1", TextCompare: false) == 0)
				{
					TSMIPlanillas.Enabled = true;
				}
				else
				{
					TSMIPlanillas.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 34, 1), "1", TextCompare: false) == 0)
				{
					TSMIListados.Enabled = true;
				}
				else
				{
					TSMIListados.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 48, 1), "1", TextCompare: false) == 0)
				{
					TSMIRecibos.Enabled = true;
				}
				else
				{
					TSMIRecibos.Enabled = false;
				}
				if (Operators.CompareString(Strings.Mid(atributo, 35, 1), "1", TextCompare: false) == 0)
				{
					TSMIEtiquetas.Enabled = true;
				}
				else
				{
					TSMIEtiquetas.Enabled = false;
				}
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 36, 18), "000000000000000000", TextCompare: false) == 0)
		{
			TSMIDefiniciones.Enabled = false;
		}
		else
		{
			TSMIDefiniciones.Enabled = true;
			if (Operators.CompareString(Strings.Mid(atributo, 36, 1), "0", TextCompare: false) == 0)
			{
				TSMIBasicos.Enabled = false;
			}
			else
			{
				TSMIBasicos.Enabled = true;
			}
			if ((Operators.CompareString(Strings.Mid(atributo, 37, 3), "000", TextCompare: false) == 0) & (Operators.CompareString(Strings.Mid(atributo, 47, 1), "0", TextCompare: false) == 0))
			{
				TSMIConstituyentes.Enabled = false;
			}
			else
			{
				TSMIConstituyentes.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 40, 3), "000", TextCompare: false) == 0)
			{
				TSMIAdicionales.Enabled = false;
			}
			else
			{
				TSMIAdicionales.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 43, 4), "0000", TextCompare: false) == 0)
			{
				TSMIComplementarios.Enabled = false;
			}
			else
			{
				TSMIComplementarios.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 51, 1), "0", TextCompare: false) == 0)
			{
				TSMICostos.Enabled = false;
			}
			else
			{
				TSMICostos.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 52, 1), "0", TextCompare: false) == 0)
			{
				TSMIUsuarios.Enabled = false;
			}
			else
			{
				TSMIUsuarios.Enabled = true;
			}
			if (Operators.CompareString(Strings.Mid(atributo, 53, 1), "0", TextCompare: false) == 0)
			{
				TSMIPacientes.Enabled = false;
			}
			else
			{
				TSMIPacientes.Enabled = true;
			}
		}
		if (Operators.CompareString(Strings.Mid(atributo, 54, 5), "00000", TextCompare: false) == 0)
		{
			TSMIPrestaciones.Enabled = false;
		}
		else
		{
			TSMIPrestaciones.Enabled = true;
			TSMIPrestacionesDef.Enabled = false;
			if (Operators.CompareString(Strings.Mid(atributo, 58, 1), "0", TextCompare: false) == 0)
			{
				TSMIPrestacionesVal.Enabled = false;
			}
			else
			{
				TSMIPrestacionesVal.Enabled = true;
			}
		}
		if (admin | (Operators.CompareString(TSSLUsuario.Text, "NOBEL", TextCompare: false) == 0) | (Operators.CompareString(TSSLUsuario.Text, "NEOLAB", TextCompare: false) == 0))
		{
			TSMIConexion.Enabled = true;
			TSMIConfiguracion.Enabled = true;
			TSMIRegistro.Enabled = true;
		}
		else
		{
			TSMIConexion.Enabled = false;
			TSMIConfiguracion.Enabled = false;
			TSMIRegistro.Enabled = false;
		}
		TSMIAyuda.Enabled = true;
	}

	private void BIngreso_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.Ventana_FormatoIngreso.LCodigo.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			MyProject.Forms.Ventana_FormatoIngreso.LExamen.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[1].Value);
			ventana = true;
			MyProject.Forms.Ventana_FormatoIngreso.ShowDialog();
			ventana = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Interrupción al mostrar formato de Ingreso", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BPlanilla_Click(object sender, EventArgs e)
	{
		try
		{
			MyProject.Forms.Ventana_FormatoPlanilla.LCodigo.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			MyProject.Forms.Ventana_FormatoPlanilla.LExamen.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[1].Value);
			ventana = true;
			MyProject.Forms.Ventana_FormatoPlanilla.ShowDialog();
			ventana = false;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show("Interrupción al mostrar formato de Planilla", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BInforme_Click(object sender, EventArgs e)
	{
		if (!CHEst.Checked)
		{
			if (admin)
			{
				MyProject.Forms.Ventana_FormatoInformeSE.BRecodificar.Visible = true;
			}
			else
			{
				MyProject.Forms.Ventana_FormatoInformeSE.BRecodificar.Visible = false;
			}
			MyProject.Forms.Ventana_FormatoInformeSE.LCodigo.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			MyProject.Forms.Ventana_FormatoInformeSE.LExamen.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[1].Value);
			ventana = true;
			MyProject.Forms.Ventana_FormatoInformeSE.ShowDialog();
			ventana = false;
			proceso = true;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT parametros, elementos FROM examenesdefL WHERE codigo= '" + TBCodigo.Text + "'", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[4].Value = oleDbDataReader["parametros"].ToString();
					DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[5].Value = oleDbDataReader["elementos"].ToString();
				}
			}
			proceso = false;
		}
		else
		{
			MyProject.Forms.Ventana_FormatoInformeCE.LCodigo.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			MyProject.Forms.Ventana_FormatoInformeCE.LExamen.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[1].Value);
			ventana = true;
			MyProject.Forms.Ventana_FormatoInformeCE.ShowDialog();
			ventana = false;
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		proceso = true;
		nuevo = true;
		DesHabilitarBotones();
		LimpiarTextos();
		HabilitarTextos();
		CBTipo.Text = "Prestación";
		codigo = "";
		TBCodigo.Focus();
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		if (DGVExamenes.Rows.Count != 0 && DGVExamenes.CurrentRow.Index >= 0)
		{
			proceso = true;
			nuevo = false;
			TBCodigo.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			LeerExamen(TBCodigo.Text, edicion: true);
			DesHabilitarBotones();
			HabilitarTextos();
			codigo = TBCodigo.Text;
			TBCodigo.Focus();
		}
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (DGVExamenes.Rows.Count != 0 && DGVExamenes.CurrentRow.Index >= 0 && MessageBox.Show("esta acción eliminará el registro de este Examen", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.Cancel && MessageBox.Show("está realmente seguro?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.No)
		{
			proceso = true;
			string text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM examenesdefL WHERE codigo= '" + text + "'", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenesdetL WHERE codigo= '" + text + "'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenestmpL WHERE codigo= '" + text + "'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenescosL WHERE codigo= '" + text + "'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LimpiarTextos();
			InHabilitarTextos();
			HabilitarBotones();
			LeerExamenes("");
			if (DGVExamenes.Rows.Count != 0)
			{
				LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
			}
			proceso = false;
		}
	}

	private void BEliminar_MouseDown(object sender, MouseEventArgs e)
	{
		if (admin && e.Button == MouseButtons.Right && MessageBox.Show("borrar todos los registros de Prestaciones?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK && MessageBox.Show("está absolutamente seguro de borrar todos los registros de Prestaciones?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM examenesdefL", oleDbConnection);
			oleDbConnection.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenesdetL", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenescosL", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenesgruL", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM examenestmpL", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			proceso = true;
			LimpiarTextos();
			LeerExamenes("");
			proceso = false;
		}
	}

	private void BRecopilar_Click(object sender, EventArgs e)
	{
		if (DGVExamenes.Rows.Count == 0 || DGVExamenes.CurrentRow.Index < 0)
		{
			return;
		}
		string text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
		string text2 = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT codigo FROM examenesdetL WHERE texto1= '" + text + "' AND (tipo= 'Prestación' OR tipo= 'Característica')";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text2 = text2 + "es parte de " + Class4.NombreDe("P", oleDbDataReader["codigo"].ToString()) + " código: " + oleDbDataReader["codigo"].ToString() + "\r";
				}
			}
		}
		if (Operators.CompareString(text2, "", TextCompare: false) != 0)
		{
			MessageBox.Show("este Código, \r" + text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("este Código no es parte de ningún formato", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BCopiarDef_Click(object sender, EventArgs e)
	{
		mem[0] = TBReplicas.Text;
		mem[1] = TBTipo.Text;
		mem[2] = TBCodigo.Text;
		mem[3] = TBGenerico.Text;
		mem[4] = TBNombre.Text;
		mem[5] = TBSigla.Text;
		mem[6] = TBCompacto.Text;
		mem[7] = TBAsociado1.Text;
		mem[8] = TBAsociado2.Text;
		mem[9] = TBAdjunto.Text;
		if (CHC.Checked)
		{
			mem[10] = "1";
		}
		else
		{
			mem[10] = "0";
		}
		mem[11] = TBSeccion.Text;
		mem[12] = TBSubSeccion.Text;
		mem[13] = TBCategoria.Text;
		mem[14] = TBMuestra.Text;
		mem[15] = TBAviso.Text;
		mem[16] = TBFactor.Text;
		if (RBUnicoA.Checked)
		{
			mem[17] = "1";
		}
		if (RBExtendidoA.Checked)
		{
			mem[17] = "2";
		}
		if (RBSeccionA.Checked)
		{
			mem[17] = "3";
		}
		if (RBCualquieraA.Checked)
		{
			mem[17] = "4";
		}
		if (RBPieP.Checked)
		{
			mem[17] = CBPieP.Text;
		}
		mem[18] = TBEntrega.Text;
		mem[19] = TBPlazo.Text;
		mem[42] = TBRango.Text;
		mem[20] = TBIndic.Text;
		if (CHHabilitado.Checked)
		{
			mem[21] = "1";
		}
		else
		{
			mem[21] = "0";
		}
		if (CHValorizable.Checked)
		{
			mem[23] = "1";
		}
		else
		{
			mem[23] = "0";
		}
		if (CHRestSel.Checked)
		{
			mem[24] = Conversions.ToString(1);
		}
		else
		{
			mem[24] = Conversions.ToString(0);
		}
		if (CHRestRes.Checked)
		{
			mem[25] = Conversions.ToString(1);
		}
		else
		{
			mem[25] = Conversions.ToString(0);
		}
		if (CHRestImp.Checked)
		{
			mem[26] = Conversions.ToString(1);
		}
		else
		{
			mem[26] = Conversions.ToString(0);
		}
		if (CHRestEst.Checked)
		{
			mem[27] = Conversions.ToString(1);
		}
		else
		{
			mem[27] = Conversions.ToString(0);
		}
		if (!CHRestWeb.Checked & !CHRestWeb2.Checked & !CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(0);
		}
		if (CHRestWeb.Checked & !CHRestWeb2.Checked & !CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(1);
		}
		if (!CHRestWeb.Checked & CHRestWeb2.Checked & !CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(2);
		}
		if (CHRestWeb.Checked & CHRestWeb2.Checked & !CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(3);
		}
		if (!CHRestWeb.Checked & !CHRestWeb2.Checked & CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(4);
		}
		if (CHRestWeb.Checked & !CHRestWeb2.Checked & CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(5);
		}
		if (!CHRestWeb.Checked & CHRestWeb2.Checked & CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(6);
		}
		if (CHRestWeb.Checked & CHRestWeb2.Checked & CHRestCor.Checked)
		{
			mem[28] = Conversions.ToString(7);
		}
		if (CHDerivable.Checked)
		{
			mem[29] = "1";
		}
		else
		{
			mem[29] = "0";
		}
		if (CHDesglosable.Checked)
		{
			mem[30] = "1";
		}
		else
		{
			mem[30] = "0";
		}
		if (CHDesg2.Checked)
		{
			mem[30] = "2";
		}
		if (CHRepetible.Checked)
		{
			mem[31] = "1";
		}
		else
		{
			mem[31] = "0";
		}
		if (CHRep2.Checked)
		{
			mem[31] = "2";
		}
		if (CHControlable.Checked)
		{
			mem[32] = "1";
		}
		else
		{
			mem[32] = "0";
		}
		if (CHRecepcionable.Checked)
		{
			mem[33] = "1";
		}
		else
		{
			mem[33] = "0";
		}
		if (CHDesvalidable.Checked)
		{
			mem[34] = "1";
		}
		else
		{
			mem[34] = "0";
		}
		if (CHSoloVal.Checked)
		{
			mem[43] = "1";
		}
		else
		{
			mem[43] = "0";
		}
		if (CHComunicable.Checked)
		{
			mem[35] = "1";
		}
		else
		{
			mem[35] = "0";
		}
		mem[37] = CBGrupo.Text;
		mem[38] = TBLetra.Text;
		if (CHUrgente.Checked)
		{
			mem[39] = "1";
		}
		else
		{
			mem[39] = "0";
		}
		mem[40] = TBCupos.Text;
		mem[41] = CBSubGrupo.Text;
		mem[44] = CBSeleccion.Text;
		if (CHEst.Checked)
		{
			mem[45] = "1";
		}
		else
		{
			mem[45] = "0";
		}
		MessageBox.Show("definición memorizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BPegarDef_Click(object sender, EventArgs e)
	{
		TBReplicas.Text = mem[0];
		CBTipo.Text = mem[1];
		TBCodigo.Text = mem[2];
		TBGenerico.Text = mem[3];
		TBNombre.Text = mem[4];
		TBSigla.Text = mem[5];
		TBCompacto.Text = mem[6];
		TBAsociado1.Text = mem[7];
		TBAsociado2.Text = mem[8];
		TBAdjunto.Text = mem[9];
		if (Operators.CompareString(mem[10], "1", TextCompare: false) == 0)
		{
			CHC.Checked = true;
		}
		else
		{
			CHC.Checked = false;
		}
		CBSeccion.Text = mem[11];
		CBSubSeccion.Text = mem[12];
		CBCategoria.Text = mem[13];
		CBMuestra.Text = mem[14];
		TBAviso.Text = mem[15];
		TBFactor.Text = mem[16];
		if (Operators.CompareString(mem[17], "1", TextCompare: false) == 0)
		{
			RBUnicoA.Checked = true;
		}
		else if (Operators.CompareString(mem[17], "2", TextCompare: false) == 0)
		{
			RBExtendidoA.Checked = true;
		}
		else if (Operators.CompareString(mem[17], "3", TextCompare: false) == 0)
		{
			RBSeccionA.Checked = true;
		}
		else if (Operators.CompareString(mem[17], "4", TextCompare: false) == 0)
		{
			RBCualquieraA.Checked = true;
		}
		else
		{
			RBPieP.Checked = true;
			CBPieP.Text = mem[17];
		}
		TBEntrega.Text = mem[18];
		TBPlazo.Text = mem[19];
		TBRango.Text = mem[42];
		TBIndic.Text = mem[20];
		if (Operators.CompareString(mem[21], "1", TextCompare: false) == 0)
		{
			CHHabilitado.Checked = true;
		}
		else
		{
			CHHabilitado.Checked = false;
		}
		if (Operators.CompareString(mem[23], "1", TextCompare: false) == 0)
		{
			CHValorizable.Checked = true;
		}
		else
		{
			CHValorizable.Checked = false;
		}
		if (Conversions.ToDouble(mem[24]) == 1.0)
		{
			CHRestSel.Checked = true;
		}
		else
		{
			CHRestSel.Checked = false;
		}
		if (Conversions.ToDouble(mem[25]) == 1.0)
		{
			CHRestRes.Checked = true;
		}
		else
		{
			CHRestRes.Checked = false;
		}
		if (Conversions.ToDouble(mem[26]) == 1.0)
		{
			CHRestImp.Checked = true;
		}
		else
		{
			CHRestImp.Checked = false;
		}
		if (Conversions.ToDouble(mem[27]) == 1.0)
		{
			CHRestEst.Checked = true;
		}
		else
		{
			CHRestEst.Checked = false;
		}
		if (Conversions.ToDouble(mem[28]) == 0.0)
		{
			CHRestWeb.Checked = false;
			CHRestWeb2.Checked = false;
			CHRestCor.Checked = false;
		}
		if (Conversions.ToDouble(mem[28]) == 1.0)
		{
			CHRestWeb.Checked = true;
			CHRestWeb2.Checked = false;
			CHRestCor.Checked = false;
		}
		if (Conversions.ToDouble(mem[28]) == 2.0)
		{
			CHRestWeb.Checked = false;
			CHRestWeb2.Checked = true;
			CHRestCor.Checked = false;
		}
		if (Conversions.ToDouble(mem[28]) == 3.0)
		{
			CHRestWeb.Checked = true;
			CHRestWeb2.Checked = true;
			CHRestCor.Checked = false;
		}
		if (Conversions.ToDouble(mem[28]) == 4.0)
		{
			CHRestWeb.Checked = false;
			CHRestWeb2.Checked = false;
			CHRestCor.Checked = true;
		}
		if (Conversions.ToDouble(mem[28]) == 5.0)
		{
			CHRestWeb.Checked = true;
			CHRestWeb2.Checked = false;
			CHRestCor.Checked = true;
		}
		if (Conversions.ToDouble(mem[28]) == 6.0)
		{
			CHRestWeb.Checked = false;
			CHRestWeb2.Checked = true;
			CHRestCor.Checked = true;
		}
		if (Conversions.ToDouble(mem[28]) == 7.0)
		{
			CHRestWeb.Checked = true;
			CHRestWeb2.Checked = true;
			CHRestCor.Checked = true;
		}
		if (Operators.CompareString(mem[29], "1", TextCompare: false) == 0)
		{
			CHDerivable.Checked = true;
		}
		else
		{
			CHDerivable.Checked = false;
		}
		if (Operators.CompareString(mem[30], "1", TextCompare: false) == 0)
		{
			CHDesglosable.Checked = true;
		}
		else
		{
			CHDesglosable.Checked = false;
		}
		if (Operators.CompareString(mem[30], "2", TextCompare: false) == 0)
		{
			CHDesg2.Checked = true;
		}
		if (Operators.CompareString(mem[31], "1", TextCompare: false) == 0)
		{
			CHRepetible.Checked = true;
		}
		else
		{
			CHRepetible.Checked = false;
		}
		if (Operators.CompareString(mem[31], "2", TextCompare: false) == 0)
		{
			CHRep2.Checked = true;
		}
		if (Operators.CompareString(mem[32], "1", TextCompare: false) == 0)
		{
			CHControlable.Checked = true;
		}
		else
		{
			CHControlable.Checked = false;
		}
		if (Operators.CompareString(mem[33], "1", TextCompare: false) == 0)
		{
			CHRecepcionable.Checked = true;
		}
		else
		{
			CHRecepcionable.Checked = false;
		}
		if (Operators.CompareString(mem[34], "1", TextCompare: false) == 0)
		{
			CHDesvalidable.Checked = true;
		}
		else
		{
			CHDesvalidable.Checked = false;
		}
		if (Operators.CompareString(mem[43], "1", TextCompare: false) == 0)
		{
			CHSoloVal.Checked = true;
		}
		else
		{
			CHSoloVal.Checked = false;
		}
		if (Operators.CompareString(mem[35], "1", TextCompare: false) == 0)
		{
			CHComunicable.Checked = true;
		}
		else
		{
			CHComunicable.Checked = false;
		}
		CBGrupo.Text = mem[37];
		TBLetra.Text = mem[38];
		if (Operators.CompareString(mem[39], "1", TextCompare: false) == 0)
		{
			CHUrgente.Checked = true;
		}
		else
		{
			CHUrgente.Checked = false;
		}
		TBCupos.Text = mem[40];
		CBSubGrupo.Text = mem[41];
		CBSeleccion.Text = mem[44];
		if (Operators.CompareString(mem[45], "1", TextCompare: false) == 0)
		{
			CHEst.Checked = true;
		}
		else
		{
			CHEst.Checked = false;
		}
		TBElementos.Text = "";
		TBParametros.Text = "";
		TBPrior.Text = "";
	}

	private void BPreAsignar_Click(object sender, EventArgs e)
	{
		if (pre)
		{
			HabilitarBotonesPre();
			GBPreAsig.Visible = false;
			GBDefinicion.Visible = true;
			DGVExamenes.Enabled = true;
			GBSeleccion.Enabled = true;
			pre = false;
		}
		else
		{
			DesHabilitarBotonesPre();
			GBDefinicion.Visible = false;
			GBPreAsig.Visible = true;
			DGVExamenes.Enabled = false;
			GBSeleccion.Enabled = false;
			pre = true;
		}
	}

	private void BAsignar_Click(object sender, EventArgs e)
	{
		BAsignar.Enabled = false;
		checked
		{
			if (MessageBox.Show("Asignar valores prefijados a exámenes seleccionados?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				string text = "";
				if (CHPTipo.Checked)
				{
					if (Operators.CompareString(CBPTipo.Text, "", TextCompare: false) == 0)
					{
						CBPTipo.Text = "Prestación";
					}
					if (Operators.CompareString(CBPTipo.Text, "Prestación", TextCompare: false) == 0)
					{
						text += "tipo= 'P', ";
					}
					if (Operators.CompareString(CBPTipo.Text, "Característica", TextCompare: false) == 0)
					{
						text += "tipo= 'C', ";
					}
					if (Operators.CompareString(CBPTipo.Text, "Comentario", TextCompare: false) == 0)
					{
						text += "tipo= 'R', ";
					}
					if (Operators.CompareString(CBPTipo.Text, "Antibiótico", TextCompare: false) == 0)
					{
						text += "tipo= 'A', ";
					}
					if (Operators.CompareString(CBPTipo.Text, "Insumo", TextCompare: false) == 0)
					{
						text += "tipo= 'I', ";
					}
				}
				if (CHPUrgente.Checked)
				{
					text = ((!CHPUrgenteSN.Checked) ? (text + "urgente= 0, ") : (text + "urgente= 1, "));
				}
				if (CHPInicial.Checked)
				{
					text = text + "inicial= '" + TBPInicial.Text + "', ";
				}
				if (CHPSeccion.Checked)
				{
					text = text + "seccion= '" + Class4.CodigoDe("E2", CBPSeccion.Text) + "', ";
				}
				if (CHPSubSeccion.Checked)
				{
					text = text + "subseccion= '" + Class4.CodigoDe("E3", CBPSubSeccion.Text) + "', ";
				}
				if (CHPTipoTubo.Checked)
				{
					text = text + "categoria= '" + Class4.CodigoDe("E4", CBPTipoTubo.Text) + "', ";
				}
				if (CHPTMuestra.Checked)
				{
					text = text + "muestra= '" + Class4.CodigoDe("E17", CBPTMuestra.Text) + "', ";
				}
				if (CHPDiasEntrega.Checked)
				{
					if (!Versioned.IsNumeric(TBPDiasEntrega.Text))
					{
						TBPDiasEntrega.Text = "0";
					}
					int num = Conversions.ToInteger(TBPDiasEntrega.Text);
					if (CHPDiasEntregaSN.Checked)
					{
						num = -num;
					}
					text = text + "entrega= " + Conversions.ToString(num) + ", ";
				}
				if (CHPDiasAviso.Checked)
				{
					if (!Versioned.IsNumeric(TBPDiasAviso.Text))
					{
						TBPDiasAviso.Text = "0";
					}
					int num2 = Conversions.ToInteger(TBPDiasAviso.Text);
					if (CHPDiasAvisoSN.Checked)
					{
						num2 = -num2;
					}
					text = text + "aviso= " + Conversions.ToString(num2) + ", ";
				}
				if (CHPPlazo.Checked)
				{
					text = text + "plazo= '" + TBPPlazo.Text + "', ";
				}
				if (CHPIndicaciones.Checked)
				{
					text = text + "indicaciones= '" + TBPIndicaciones.Text + "', ";
				}
				if (CHPFactor.Checked)
				{
					if (!Versioned.IsNumeric(TBPFactor.Text))
					{
						TBPFactor.Text = "1";
					}
					text = text + "factor= " + TBPFactor.Text + ", ";
				}
				if (CHPCupos.Checked)
				{
					if (!Versioned.IsNumeric(TBPCupos.Text))
					{
						TBPCupos.Text = "0";
					}
					text = text + "cupos= " + TBPCupos.Text + ", ";
				}
				if (CHPSubGrupo.Checked)
				{
					text = text + "subgrupo= '" + Class4.CodigoDe("SG", CBPSubGrupo.Text) + "', ";
				}
				if (CHPInforme.Checked)
				{
					if (RBPUnicoA.Checked)
					{
						text += "informe= 1, ";
					}
					if (RBPSeccionA.Checked)
					{
						text += "informe= 2, ";
					}
					if (RBPCualquieraA.Checked)
					{
						text += "informe= 3, ";
					}
					if (RBPExtendidoA.Checked)
					{
						text += "informe= 4, ";
					}
					if (RBPPiePropio.Checked)
					{
						if (Operators.CompareString(CBPPiePropio.Text, "1F", TextCompare: false) == 0)
						{
							text += "informe= 5, ";
						}
						if (Operators.CompareString(CBPPiePropio.Text, "2F", TextCompare: false) == 0)
						{
							text += "informe= 6, ";
						}
					}
				}
				if (CHPComunicable.Checked)
				{
					if (Operators.CompareString(CBPComunicable.Text, "Hematología", TextCompare: false) == 0)
					{
						text += "comunicable= 1, ";
					}
					if (Operators.CompareString(CBPComunicable.Text, "Química", TextCompare: false) == 0)
					{
						text += "comunicable= 2, ";
					}
					if (Operators.CompareString(CBPComunicable.Text, "Hormonas", TextCompare: false) == 0)
					{
						text += "comunicable= 3, ";
					}
					if (Operators.CompareString(CBPComunicable.Text, "Orina", TextCompare: false) == 0)
					{
						text += "comunicable= 9, ";
					}
					if (Operators.CompareString(CBPComunicable.Text, "", TextCompare: false) == 0)
					{
						text += "comunicable= 0, ";
					}
				}
				if (CHPHabilitado.Checked)
				{
					text = ((!CHPHabilitadoSN.Checked) ? (text + "habilitado= 0, ") : (text + "habilitado= 1, "));
				}
				if (CHPDerivable.Checked)
				{
					text = ((!CHPDerivableSN.Checked) ? (text + "externo= 0, ") : (text + "externo= 1, "));
				}
				if (CHPValorizable.Checked)
				{
					text = ((!CHPValorizableSN.Checked) ? (text + "valorizado= 0, ") : (text + "valorizado= 1, "));
				}
				if (CHPDesglosable.Checked)
				{
					if (!CHPDesglosableSN.Checked & !CHPDesglosableDualSN.Checked)
					{
						text += "desglosable= 0, ";
					}
					if (CHPDesglosableSN.Checked & !CHPDesglosableDualSN.Checked)
					{
						text += "desglosable= 1, ";
					}
					if (!CHPDesglosableSN.Checked & CHPDesglosableDualSN.Checked)
					{
						text += "desglosable= 2, ";
					}
					if (CHPDesglosableSN.Checked & CHPDesglosableDualSN.Checked)
					{
						text += "desglosable= 2, ";
					}
				}
				if (CHPRepetible.Checked)
				{
					if (CHPRepetibleDualSN.Checked)
					{
						CHPRepetible.Checked = true;
					}
					if (!CHPRepetibleSN.Checked & !CHPRepetibleDualSN.Checked)
					{
						text += "repetible= 0, ";
					}
					if (CHPRepetibleSN.Checked & !CHPRepetibleDualSN.Checked)
					{
						text += "repetible= 1, ";
					}
					if (!CHPRepetibleSN.Checked & CHPRepetibleDualSN.Checked)
					{
						text += "repetible= 2, ";
					}
					if (CHPRepetibleSN.Checked & CHPRepetibleDualSN.Checked)
					{
						text += "repetible= 2, ";
					}
				}
				if (CHPControlable.Checked)
				{
					text = ((!CHPControlableSN.Checked) ? (text + "controlable= 0, ") : (text + "controlable= 1, "));
				}
				if (CHPRecepcionable.Checked)
				{
					text = ((!CHPRecepcionableSN.Checked) ? (text + "recepcionable= 0, ") : (text + "recepcionable= 1, "));
				}
				if (CHPDesvalidable.Checked)
				{
					text = ((!CHPDesvalidableSN.Checked) ? (text + "desvalidable= 0, ") : (text + "desvalidable= 1, "));
				}
				if (CHPRestringible.Checked)
				{
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 0, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 1, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 2, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 3, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 4, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 5, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 6, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 7, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 8, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 9, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 10, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 11, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 12, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 13, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 14, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 15, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 16, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 17, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 18, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 19, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 20, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 21, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 22, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 23, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 24, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 25, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 26, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 27, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 28, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 29, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 30, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & !CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 31, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 32, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 33, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 34, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 35, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 36, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 37, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 38, ";
					}
					if (!CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 39, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 40, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 41, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 42, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 43, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 44, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 45, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 46, ";
					}
					if (!CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 47, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 48, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 49, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 50, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 51, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 52, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 53, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 54, ";
					}
					if (CHPRestringibleSelecSN.Checked & !CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 55, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 56, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 57, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 58, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & !CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 59, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 60, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & !CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 61, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & !CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 62, ";
					}
					if (CHPRestringibleSelecSN.Checked & CHPRestringibleResultSN.Checked & CHPRestringibleEstadSN.Checked & CHPRestringibleImprSN.Checked & CHPRestringibleWebSN.Checked & CHPRestringibleCorreoSN.Checked)
					{
						text += "excluido= 63, ";
					}
				}
				if (Operators.CompareString(text, "", TextCompare: false) != 0)
				{
					text = Strings.Left(text, text.Length - 2);
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					oleDbConnection.Open();
					int num3 = DGVExamenes.Rows.Count - 1;
					int num4 = 0;
					while (true)
					{
						int num5 = num4;
						int num6 = num3;
						if (num5 > num6)
						{
							break;
						}
						if (Operators.ConditionalCompareObjectEqual(DGVExamenes.Rows[num4].Cells[6].Value, true, TextCompare: false))
						{
							sel = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(string.Concat("UPDATE examenesdefL SET " + text, " WHERE codigo= '"), DGVExamenes.Rows[num4].Cells[0].Value), "'"));
							OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
							object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						}
						num4++;
					}
					oleDbConnection.Close();
					LeerExamenes("");
				}
			}
			BAsignar.Enabled = true;
		}
	}

	private void BPrioridades_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBSeccionS.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("debe seleccionar una sección!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			CBSeccionS.Focus();
		}
		else
		{
			MyProject.Forms.Ventana_OrdenImpresion.LCodigo.Text = Class4.CodigoDe("E2", CBSeccionS.Text);
			MyProject.Forms.Ventana_OrdenImpresion.ShowDialog();
		}
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBTipo.Text, "", TextCompare: false) == 0)
		{
			CBTipo.Text = "Prestación";
		}
		string text = default;
		if (Operators.CompareString(CBTipo.Text, "Prestación", TextCompare: false) == 0)
		{
			text = "P";
		}
		if (Operators.CompareString(CBTipo.Text, "Característica", TextCompare: false) == 0)
		{
			text = "C";
		}
		if (Operators.CompareString(CBTipo.Text, "Comentario", TextCompare: false) == 0)
		{
			text = "R";
		}
		if (Operators.CompareString(CBTipo.Text, "Antibiótico", TextCompare: false) == 0)
		{
			text = "A";
		}
		if (Operators.CompareString(CBTipo.Text, "Insumo", TextCompare: false) == 0)
		{
			text = "I";
		}
		if (!Versioned.IsNumeric(TBReplicas.Text))
		{
			TBReplicas.Text = "1";
		}
		if (Operators.CompareString(TBCodigo.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación de Código", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCodigo.Focus();
			return;
		}
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Falta designación de Nombre", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		if ((nuevo & BuscarCompacto("examenesdefL", TBCodigo.Text, TBCompacto.Text)) | (!nuevo & BuscarCompacto("examenesdefL", codigo, TBCompacto.Text)))
		{
			MessageBox.Show("este Nombre ya está asignado a otro Registro", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBCompacto.Focus();
			return;
		}
		int num = (CHCat.Checked ? 1 : 0);
		if (!Versioned.IsNumeric(TBEntrega.Text))
		{
			TBEntrega.Text = "0";
		}
		if (!Versioned.IsNumeric(TBAviso.Text))
		{
			TBAviso.Text = "0";
		}
		int num2 = Conversions.ToInteger(TBAviso.Text);
		checked
		{
			if (CHAbs.Checked)
			{
				num2 = -num2;
			}
			int num3 = Conversions.ToInteger(TBEntrega.Text);
			if (CHEnt.Checked)
			{
				num3 = -num3;
			}
			if (!Versioned.IsNumeric(TBFactor.Text))
			{
				TBFactor.Text = "1";
			}
			if (!Versioned.IsNumeric(TBCupos.Text))
			{
				TBCupos.Text = "0";
			}
			int num4 = 0;
			int num5 = (CHHabilitado.Checked ? 1 : 0);
			int num6 = (CHDerivable.Checked ? 1 : 0);
			int num7 = (CHValorizable.Checked ? 1 : 0);
			int num8 = (CHRestSel.Checked ? 1 : 0);
			int num9 = (CHRestRes.Checked ? 1 : 0);
			int num10 = (CHRestImp.Checked ? 1 : 0);
			int num11 = (CHRestEst.Checked ? 1 : 0);
			int num12 = default;
			if (!CHRestWeb.Checked & !CHRestWeb2.Checked & !CHRestCor.Checked)
			{
				num12 = 0;
			}
			if (CHRestWeb.Checked & !CHRestWeb2.Checked & !CHRestCor.Checked)
			{
				num12 = 1;
			}
			if (!CHRestWeb.Checked & CHRestWeb2.Checked & !CHRestCor.Checked)
			{
				num12 = 2;
			}
			if (CHRestWeb.Checked & CHRestWeb2.Checked & !CHRestCor.Checked)
			{
				num12 = 3;
			}
			if (!CHRestWeb.Checked & !CHRestWeb2.Checked & CHRestCor.Checked)
			{
				num12 = 4;
			}
			if (CHRestWeb.Checked & !CHRestWeb2.Checked & CHRestCor.Checked)
			{
				num12 = 5;
			}
			if (!CHRestWeb.Checked & CHRestWeb2.Checked & CHRestCor.Checked)
			{
				num12 = 6;
			}
			if (CHRestWeb.Checked & CHRestWeb2.Checked & CHRestCor.Checked)
			{
				num12 = 7;
			}
			int num13 = (CHDesglosable.Checked ? 1 : 0);
			if (CHDesg2.Checked)
			{
				num13 = 2;
			}
			num4 = (CHRepetible.Checked ? 1 : 0);
			if (CHRep2.Checked)
			{
				num4 = 2;
				CHRepetible.Checked = true;
			}
			int num14 = (CHControlable.Checked ? 1 : 0);
			int num15 = (CHRecepcionable.Checked ? 1 : 0);
			int num16 = (CHDesvalidable.Checked ? 1 : 0);
			int num17 = (CHSoloVal.Checked ? 1 : 0);
			int num18 = default;
			if (CHComunicable.Checked)
			{
				if (Operators.CompareString(CBGrupo.Text, "Hematología", TextCompare: false) == 0)
				{
					num18 = 1;
				}
				if (Operators.CompareString(CBGrupo.Text, "Química", TextCompare: false) == 0)
				{
					num18 = 2;
				}
				if (Operators.CompareString(CBGrupo.Text, "Hormonas", TextCompare: false) == 0)
				{
					num18 = 3;
				}
				if (Operators.CompareString(CBGrupo.Text, "Orina", TextCompare: false) == 0)
				{
					num18 = 9;
				}
				if (Operators.CompareString(CBGrupo.Text, "", TextCompare: false) == 0)
				{
					num18 = 0;
				}
			}
			else
			{
				num18 = 0;
			}
			int num19 = ((!CHC.Checked) ? 1 : 0);
			int num20 = (CHUrgente.Checked ? 1 : 0);
			int num21 = 0;
			if (RBUnicoA.Checked)
			{
				num21 = 1;
			}
			if (RBSeccionA.Checked)
			{
				num21 = 2;
			}
			if (RBCualquieraA.Checked)
			{
				num21 = 3;
			}
			if (RBExtendidoA.Checked)
			{
				num21 = 4;
			}
			if (RBPieP.Checked)
			{
				if (Operators.CompareString(CBPieP.Text, "1F", TextCompare: false) == 0)
				{
					num21 = 5;
				}
				if (Operators.CompareString(CBPieP.Text, "2F", TextCompare: false) == 0)
				{
					num21 = 6;
				}
			}
			if (!Versioned.IsNumeric(TBPrior.Text))
			{
				TBPrior.Text = "0";
			}
			int num22 = (CHEst.Checked ? 1 : 0);
			string text2 = "";
			int num23 = DGVEstadistica.Rows.Count - 2;
			int num24 = 0;
			while (true)
			{
				int num25 = num24;
				int num26 = num23;
				if (num25 > num26)
				{
					break;
				}
				if (DGVEstadistica.Rows[num24].Visible)
				{
					int num27 = 1;
					if (Versioned.IsNumeric(RuntimeHelpers.GetObjectValue(DGVEstadistica.Rows[num24].Cells[0].Value)))
					{
						num27 = Conversions.ToInteger(DGVEstadistica.Rows[num24].Cells[0].Value);
					}
					text2 = text2 + num27 + ";" + Class4.CodigoDe("P", Conversions.ToString(DGVEstadistica.Rows[num24].Cells[1].Value), "compacto") + ";";
				}
				num24++;
			}
			if (Operators.CompareString(Strings.Right(text2, 1), ";", TextCompare: false) == 0)
			{
				text2 = Strings.Left(text2, text2.Length - 1);
			}
			text2 = Strings.Mid(text2, 1, 250);
			if ((Operators.CompareString(text, "C", TextCompare: false) == 0) | (Operators.CompareString(text, "A", TextCompare: false) == 0))
			{
				num8 = 0;
				num9 = 0;
				num10 = 0;
				num11 = 0;
				num12 = 0;
				num13 = 0;
				num7 = 0;
				num21 = 0;
				num19 = 1;
				num5 = 0;
			}
			if (Operators.CompareString(text, "I", TextCompare: false) == 0)
			{
				num8 = 0;
				num9 = 0;
				num10 = 0;
				num11 = 0;
				num12 = 0;
				num13 = 0;
				num21 = 0;
				num19 = 1;
				num18 = 0;
			}
			if ((Operators.CompareString(text, "C", TextCompare: false) == 0) | (Operators.CompareString(text, "I", TextCompare: false) == 0))
			{
				CHAfb.Checked = false;
			}
			if (Operators.CompareString(text, "P", TextCompare: false) != 0)
			{
				num15 = 0;
			}
			if ((Operators.CompareString(text, "P", TextCompare: false) != 0) & (Operators.CompareString(text, "C", TextCompare: false) != 0))
			{
				num14 = 0;
			}
			int num28 = 0;
			if (nuevo)
			{
				if (BuscarCodigo("examenesdefL", TBCodigo.Text))
				{
					MessageBox.Show("este Código ya está asignado a otro Registro", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBCodigo.Focus();
					return;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string text3 = "INSERT INTO examenesdefL (codigo, nombre, letra, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, muestra, habilitado, valorizado, excluido, restringidosel, restringidores, restringidoimp, restringidoest, restringidoweb, desglosable, comunicable, informe, subgrupo, entrega, plazo, rango, aviso, factor, costoadj, parametros, elementos, tipo, prioridad, repetible, externalizable, asociado1, asociado2, controlable, recepcionable, planilla, desvalidable, integral, columnas, replicas, indicaciones, urgente, cupos, estadistica, seleccion, estructura) ";
				text3 = text3 + "VALUES ('" + TBCodigo.Text + "', '" + TBNombre.Text + "', '" + TBLetra.Text + "', '" + TBSigla.Text + "', '" + TBCompacto.Text + "', '" + TBGenerico.Text + "', '" + Class4.CodigoDe("seccion", CBSeccion.Text) + "', '" + Class4.CodigoDe("subseccion", CBSubSeccion.Text) + "', '" + CodigoDe(CBCategoria.Text) + "', '" + CodigoPoIDe(CBAdjunto.Text) + "', '" + Class4.CodigoDe("muestra", CBMuestra.Text) + "', ";
				text3 = text3 + Conversions.ToString(num5) + ", " + Conversions.ToString(num7) + ", " + Conversions.ToString(num28) + ", " + Conversions.ToString(num8) + ", " + Conversions.ToString(num9) + ", " + Conversions.ToString(num10) + ", " + Conversions.ToString(num11) + ", " + Conversions.ToString(num12) + ", " + Conversions.ToString(num13) + ", " + Conversions.ToString(num18) + ", " + Conversions.ToString(num21) + ", '" + Class4.CodigoDe("SG", CBSubGrupo.Text) + "', ";
				text3 = text3 + Conversions.ToString(num3) + ", '" + TBPlazo.Text + "', '" + TBRango.Text + "', " + Conversions.ToString(num2) + ", " + TBFactor.Text + ", " + Conversions.ToString(num19) + ", 0, 0, '" + text + "', " + Conversions.ToString(SgtePrioridad()) + ", " + Conversions.ToString(num4) + ", " + Conversions.ToString(num6) + ", '" + TBAsociado1.Text + "', '" + TBAsociado2.Text + "', " + Conversions.ToString(num14) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(num) + ", " + Conversions.ToString(num16) + ", " + Conversions.ToString(num17) + ", 1, " + Conversions.ToString(Conversions.ToInteger(TBReplicas.Text)) + ", '" + TBIndic.Text + "', " + Conversions.ToString(num20) + ", " + Conversions.ToString(Conversions.ToInteger(TBCupos.Text)) + ", '" + text2 + "', '" + Class4.CodigoDe("G", CBSeleccion.Text) + "', " + Conversions.ToString(num22) + ")";
				OleDbCommand oleDbCommand = new OleDbCommand(text3, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			else
			{
				if (Operators.CompareString(TBCodigo.Text, codigo, TextCompare: false) != 0)
				{
					if (MessageBox.Show("cambiar código " + codigo + " por nuevo código " + TBCodigo.Text + " permanentemente?", "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						if (BuscarCodigo("examenesdefL", TBCodigo.Text))
						{
							MessageBox.Show("este Código ya está asignado a otro Registro", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							TBCodigo.Focus();
							return;
						}
						string text4 = "";
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						string cmdText = "SELECT codigo FROM examenesdetL WHERE texto1= '" + codigo + "' AND (tipo= 'Prestación' OR tipo= 'Característica')";
						OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								while (oleDbDataReader.Read())
								{
									text4 = text4 + "examen= '" + oleDbDataReader["codigo"].ToString() + "' OR ";
								}
								if (Operators.CompareString(text4, "", TextCompare: false) != 0)
								{
									text4 = Strings.Left(text4, text4.Length - 4);
								}
							}
						}
						OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
						string cmdText2 = "UPDATE examenesdefL SET codigo= '" + TBCodigo.Text + "' WHERE codigo= '" + codigo + "'";
						OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
						oleDbConnection3.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						cmdText2 = "UPDATE examenesdetL SET codigo= '" + TBCodigo.Text + "' WHERE codigo= '" + codigo + "'";
						oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
						objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						cmdText2 = "UPDATE examenesdetL SET texto1= '" + TBCodigo.Text + "' WHERE texto1= '" + codigo + "' AND tipo= 'Prestación'";
						oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
						objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						cmdText2 = "UPDATE examenescosL SET codigo= '" + TBCodigo.Text + "' WHERE codigo= '" + codigo + "'";
						oleDbCommand3 = new OleDbCommand(cmdText2, oleDbConnection3);
						objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
						oleDbConnection3.Close();
						if (!volumen)
						{
							OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT tabla FROM ordenesL GROUP BY tabla", oleDbConnection4);
							using (oleDbConnection4)
							{
								oleDbConnection4.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand4.ExecuteReader();
								if (oleDbDataReader2.HasRows)
								{
									string[] array = default;
									while (oleDbDataReader2.Read())
									{
										int num29 = 0;
										string text5 = oleDbDataReader2["tabla"].ToString();
										if (Operators.CompareString(text4, "", TextCompare: false) != 0)
										{
											OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
											string cmdText3 = "SELECT * FROM peticionesL" + text5 + " WHERE (" + text4 + ")";
											OleDbCommand oleDbCommand5 = new OleDbCommand(cmdText3, oleDbConnection5);
											using (oleDbConnection5)
											{
												oleDbConnection5.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand5.ExecuteReader();
												if (oleDbDataReader3.HasRows)
												{
													while (oleDbDataReader3.Read())
													{
														string text6 = "";
														int num30 = Conversions.ToInteger(oleDbDataReader3["lineas"]);
														int num31 = 1;
														while (true)
														{
															int num32 = num31;
															int num26 = num30;
															if (num32 > num26)
															{
																break;
															}
															string str = oleDbDataReader3[16 + num31].ToString();
															string right = Strings.Mid(str, 5, 15).Trim();
															if (Operators.CompareString(codigo, right, TextCompare: false) == 0)
															{
																str = Strings.Mid(str, 1, 4) + Strings.Left(TBCodigo.Text + "               ", 15) + Strings.Mid(str, 20);
																text6 = text6 + "resultado" + num31 + "= '" + str + "', ";
															}
															num31++;
														}
														if (text6.Length > 2)
														{
															text6 = Strings.Left(text6, text6.Length - 2);
															array = (string[])Utils.CopyArray(array, new string[num29 + 1]);
															array[num29] = "UPDATE peticionesL" + text5 + " SET " + text6 + " WHERE unico= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["unico"])) + " AND linea= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader3["linea"]));
															num29++;
														}
													}
												}
											}
										}
										if (num29 > 0)
										{
											OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
											oleDbConnection6.Open();
											int num33 = num29 - 1;
											int num34 = 0;
											while (true)
											{
												int num35 = num34;
												int num26 = num33;
												if (num35 > num26)
												{
													break;
												}
												OleDbCommand oleDbCommand6 = new OleDbCommand(array[num34], oleDbConnection6);
												object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
												num34++;
											}
											oleDbConnection6.Close();
										}
										OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
										string cmdText4 = "UPDATE peticionesL" + text5 + " SET examen= '" + TBCodigo.Text + "' WHERE examen= '" + codigo + "'";
										OleDbCommand oleDbCommand7 = new OleDbCommand(cmdText4, oleDbConnection7);
										oleDbConnection7.Open();
										object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand7.ExecuteScalar());
										oleDbConnection7.Close();
									}
								}
							}
						}
						else
						{
							int year = finicio.Year;
							int year2 = DateTime.Now.Year;
							for (int i = year; i <= year2; i++)
							{
								string text7 = i.ToString();
								if (dual & (Operators.CompareString(text7, DateAndTime.Now.Year.ToString(), TextCompare: false) == 0))
								{
									text7 = "";
								}
								OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT tabla FROM ordenesL" + text7 + " GROUP BY tabla", oleDbConnection8);
								using (oleDbConnection8)
								{
									oleDbConnection8.Open();
									OleDbDataReader oleDbDataReader4 = oleDbCommand8.ExecuteReader();
									if (oleDbDataReader4.HasRows)
									{
										while (oleDbDataReader4.Read())
										{
											string text8 = oleDbDataReader4["tabla"].ToString();
											OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
											string cmdText5 = "UPDATE peticionesL" + text8 + " SET examen= '" + TBCodigo.Text + "' WHERE examen= '" + codigo + "'";
											OleDbCommand oleDbCommand9 = new OleDbCommand(cmdText5, oleDbConnection9);
											oleDbConnection9.Open();
											object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand9.ExecuteScalar());
											oleDbConnection9.Close();
										}
									}
								}
							}
						}
					}
					else
					{
						TBCodigo.Text = codigo;
					}
				}
				OleDbConnection oleDbConnection10 = new OleDbConnection(servidorlab);
				string text9 = "UPDATE examenesdefL SET nombre= '" + TBNombre.Text + "', letra= '" + TBLetra.Text + "', sigla= '" + TBSigla.Text + "', generico= '" + TBGenerico.Text + "', compacto= '" + TBCompacto.Text + "', ";
				text9 = text9 + "seccion= '" + Class4.CodigoDe("seccion", CBSeccion.Text) + "', subseccion= '" + Class4.CodigoDe("subseccion", CBSubSeccion.Text) + "', ";
				text9 = text9 + "categoria= '" + CodigoDe(CBCategoria.Text) + "', adjunto= '" + CodigoPoIDe(CBAdjunto.Text) + "', muestra= '" + Class4.CodigoDe("muestra", CBMuestra.Text) + "', ";
				text9 = text9 + "habilitado= " + Conversions.ToString(num5) + ", valorizado= " + Conversions.ToString(num7) + ", restringidosel= " + Conversions.ToString(num8) + ", restringidores= " + Conversions.ToString(num9) + ", restringidoimp= " + Conversions.ToString(num10) + ", restringidoest= " + Conversions.ToString(num11) + ", restringidoweb= " + Conversions.ToString(num12) + ", desglosable= " + Conversions.ToString(num13) + ", repetible= " + Conversions.ToString(num4) + ", comunicable= " + Conversions.ToString(num18) + ", informe= " + Conversions.ToString(num21) + ", subgrupo= '" + Class4.CodigoDe("SG", CBSubGrupo.Text) + "', ";
				text9 = text9 + "entrega= " + Conversions.ToString(num3) + ", plazo= '" + TBPlazo.Text + "', rango= '" + TBRango.Text + "', aviso= " + Conversions.ToString(num2) + ", factor= " + TBFactor.Text + ", costoadj= " + Conversions.ToString(num19) + ", tipo= '" + text + "', externalizable= " + Conversions.ToString(num6) + ", asociado1= '" + TBAsociado1.Text + "', asociado2= '" + TBAsociado2.Text + "', planilla= " + Conversions.ToString(num) + ", ";
				text9 = text9 + "controlable= " + Conversions.ToString(num14) + ", recepcionable= " + Conversions.ToString(num15) + ", desvalidable= " + Conversions.ToString(num16) + ", integral= " + Conversions.ToString(num17) + ", replicas= " + Conversions.ToString(Conversions.ToInteger(TBReplicas.Text)) + ", indicaciones= '" + TBIndic.Text + "', urgente= " + Conversions.ToString(num20) + ", cupos= " + Conversions.ToString(Conversions.ToInteger(TBCupos.Text)) + ", estadistica= '" + text2 + "', seleccion= '" + Class4.CodigoDe("G", CBSeleccion.Text) + "', estructura= " + Conversions.ToString(num22) + " ";
				text9 = text9 + "WHERE codigo= '" + TBCodigo.Text + "'";
				OleDbCommand oleDbCommand10 = new OleDbCommand(text9, oleDbConnection10);
				oleDbConnection10.Open();
				object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand10.ExecuteScalar());
				oleDbConnection10.Close();
			}
			if (CHAfb.Visible & CHAfb.Checked)
			{
				OleDbConnection oleDbConnection11 = new OleDbConnection(servidorlab);
				string text10 = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, col, ajustex, ajustey, numero4) ";
				string text11 = "VALUES ('" + TBCodigo.Text + "', 1, 'Prestación', 1, 3, 101, 2, 1, '" + TBCodigo.Text + "', '" + TBCompacto.Text + "', '" + TBNombre.Text + "', 1, 3, 0, 1, '', '', '', '', '1', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
				OleDbCommand oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				oleDbConnection11.Open();
				object objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 2, 'Resultado', 4, 3, 1, 2, 1, 'Texto', '', '', 1, 1, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 3, 'Unidad', 6, 3, 1, 0, 1, '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 4, 'Valor de Referencia', 7, 3, 1, 0, 1, '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 5, 'Método', 9, 3, 1, 4, 1, '', '', '', 0, 0, 0, 1, '', '', '', '', '', '', 'normal    Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 6, 'Literal', 1, 1, 1, 1, 1, 'Encabezado', 'Parámetro', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 7, 'Literal', 4, 1, 1, 1, 1, 'Encabezado', 'Resultado', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 8, 'Literal', 6, 1, 1, 1, 1, 'Encabezado', 'Unidad', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 9, 'Literal', 7, 1, 1, 1, 1, 'Encabezado', 'Valor de Referencia', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "VALUES ('" + TBCodigo.Text + "', 10, 'Literal', 9, 1, 1, 1, 1, 'Encabezado', 'Método', '', 0, 0, 0, 1, '', '', '', '', '', '', 'cursiva   Verdana   1000', '', 1, 0, 0, 0)";
				oleDbCommand11 = new OleDbCommand(text10 + text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				text11 = "UPDATE examenesdefL SET parametros= 1, elementos= 10 WHERE codigo= '" + TBCodigo.Text + "'";
				oleDbCommand11 = new OleDbCommand(text11, oleDbConnection11);
				objectValue7 = RuntimeHelpers.GetObjectValue(oleDbCommand11.ExecuteScalar());
				oleDbConnection11.Close();
			}
			string text12 = Strings.Left(CBCategoria.Text, 2);
			OleDbConnection oleDbConnection12 = new OleDbConnection(servidorlab);
			string cmdText6 = "UPDATE instanciasdetL SET categoria= '" + text12 + "' WHERE examen= '" + TBCodigo.Text + "'";
			OleDbCommand oleDbCommand12 = new OleDbCommand(cmdText6, oleDbConnection12);
			oleDbConnection12.Open();
			object objectValue8 = RuntimeHelpers.GetObjectValue(oleDbCommand12.ExecuteScalar());
			oleDbConnection12.Close();
			TBSeleccion.Text = CBSeleccion.Text;
			TBSeccion.Text = CBSeccion.Text;
			TBSubSeccion.Text = CBSubSeccion.Text;
			TBCategoria.Text = CBCategoria.Text;
			TBAdjunto.Text = CBAdjunto.Text;
			TBMuestra.Text = CBMuestra.Text;
			InHabilitarTextos();
			HabilitarBotones();
			if (nuevo)
			{
				LeerExamenes("");
				if (DGVExamenes.Rows.Count != 0)
				{
					LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
				}
			}
			else
			{
				DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value = TBCodigo.Text;
				DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[1].Value = TBNombre.Text;
				DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[2].Value = TBTipo.Text;
				DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[3].Value = TBGenerico.Text;
				MostrarExamen(TBTipo.Text, edicion: false);
			}
			proceso = false;
			Class4.ActivarCambio();
			DGVExamenes.Focus();
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		if (pre)
		{
			DGVExamenes.Enabled = true;
			GBSeleccion.Enabled = true;
			GBPreAsig.Visible = false;
			GBDefinicion.Visible = true;
			HabilitarBotones();
			pre = false;
			return;
		}
		LimpiarTextos();
		InHabilitarTextos();
		HabilitarBotones();
		if (!nuevo)
		{
			TBCodigo.Text = Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value);
			LeerExamen(TBCodigo.Text, edicion: false);
		}
		proceso = false;
		DGVExamenes.Focus();
	}

	private void BGrupos_Click(object sender, EventArgs e)
	{
		if (CHT.Checked)
		{
			MyProject.Forms.Ventana_Grupos.TBAlc.Text = "T";
		}
		else
		{
			MyProject.Forms.Ventana_Grupos.TBAlc.Text = "H";
		}
		MyProject.Forms.Ventana_Grupos.ShowDialog();
	}

	private void BSubGrupos_Click(object sender, EventArgs e)
	{
		if (CHT.Checked)
		{
			MyProject.Forms.Ventana_SubGrupos.TBAlc.Text = "T";
		}
		else
		{
			MyProject.Forms.Ventana_SubGrupos.TBAlc.Text = "H";
		}
		MyProject.Forms.Ventana_SubGrupos.ShowDialog();
	}

	private void BSimiles_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(servidorweb0, "?", TextCompare: false) != 0)
		{
			MyProject.Forms.Ventana_Similes.ShowDialog();
		}
	}

	private void BEstructuras_Click(object sender, EventArgs e)
	{
		if (admin | soporte)
		{
			if (!CHEst.Checked)
			{
				MyProject.Forms.Ventana_EstructurasPre.ShowDialog();
			}
			else
			{
				MyProject.Forms.Ventana_Estructuras.ShowDialog();
			}
		}
	}

	private void BImportar_Click(object sender, EventArgs e)
	{
		BImportar.Enabled = false;
		try
		{
			string text = "examenes.txt";
			string text2 = default;
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				text2 = "c:\\nobel1.0\\data";
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				text2 = "c:\\neolab2.0\\data";
			}
			if (MessageBox.Show("traer definiciones de Exámenes desde archivo " + text + " en carpeta " + text2 + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				StreamReader streamReader = new StreamReader(text2 + "\\" + text);
				string text3 = streamReader.ReadToEnd();
				streamReader.Close();
				streamReader.Dispose();
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				oleDbConnection.Open();
				string[] array = text3.Split('\\');
				int num = Information.UBound(array);
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					string[] array2 = array[num2].Split('|');
					if (Operators.CompareString(array2[0], "def", TextCompare: false) == 0)
					{
						sel = "INSERT INTO examenesdefL (codigo, nombre, sigla, compacto, generico, seccion, subseccion, categoria, adjunto, informe, asociado1, asociado2, muestra, habilitado, derivado, valorizado, restringido, desglosable, comunicable, entrega, plazo, aviso, costoadj, parametros, elementos, tipo, prioridad, repetible, columnas, externalizable, controlable, recepcionable, desvalidable, factor, replicas, indicaciones, letra, urgente, excluido, cupos, subgrupo, estadistica) ";
						sel = sel + "VALUES ('" + array2[1] + "', '" + array2[2] + "', '" + array2[3] + "', '" + array2[4] + "', '" + array2[5] + "', '" + array2[6] + "', '" + array2[7] + "', ";
						sel = sel + "'" + array2[8] + "', '" + array2[9] + "', " + array2[10] + ", '" + array2[11] + "', '" + array2[12] + "', '" + array2[13] + "', " + array2[14] + ", " + array2[15] + ", ";
						sel = sel + array2[16] + ", " + array2[17] + ", " + array2[18] + ", " + array2[19] + ", " + array2[20] + ", '" + array2[21] + "', " + array2[22] + ", " + array2[23] + ", " + array2[24] + ", " + array2[25] + ", '" + array2[26] + "', " + array2[27] + ", " + array2[28] + ", ";
						sel = sel + array2[29] + ", " + array2[30] + ", " + array2[31] + ", " + array2[32] + ", " + array2[33] + ", " + array2[34] + ", " + array2[35] + ", '" + array2[36] + "', '" + array2[37] + "', " + array2[38] + ", " + array2[39] + ", " + array2[40] + ", '" + array2[41] + "', '" + array2[42] + "')";
						OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
					}
					if (Operators.CompareString(array2[0], "det", TextCompare: false) == 0)
					{
						if (!Versioned.IsNumeric(array2[81]))
						{
							array2[81] = "0";
						}
						sel = "INSERT INTO examenesdetL (codigo, elemento, tipo, posicionx, posiciony, ingresox, ingresoy, pertenencia, texto1, texto2, texto3, numero1, numero2, numero3, linea, txt1, txt2, txt3, txt4, num1, num2, texto4, texto5, ";
						sel += "predef1, predef2, predef3, predef4, predef5, predef6, predef7, predef8, predef9, predef10, ";
						sel += "predef11, predef12, predef13, predef14, predef15, predef16, predef17, predef18, predef19, predef20, ";
						sel += "predef21, predef22, predef23, predef24, predef25, predef26, predef27, predef28, predef29, predef30, ";
						sel += "predef31, predef32, predef33, predef34, predef35, predef36, predef37, predef38, predef39, predef40, ";
						sel += "predef41, predef42, predef43, predef44, predef45, predef46, predef47, predef48, predef49, predef50, ";
						sel += "num3, num4, col, ajustex, ajustey, texto6, texto7, numero4, num5, num6)";
						sel = sel + "VALUES ('" + array2[1] + "', " + array2[2] + ", '" + array2[3] + "', " + array2[4] + ", " + array2[5] + ", " + array2[6] + ", " + array2[7] + ", ";
						sel = sel + array2[8] + ", '" + array2[9] + "', '" + array2[10] + "', '" + array2[11] + "', " + array2[12] + ", " + array2[13] + ", " + array2[14] + ", " + array2[15] + ", ";
						sel = sel + "'" + array2[16] + "', '" + array2[17] + "', '" + array2[18] + "', '" + array2[19] + "', '" + array2[20] + "', '" + array2[21] + "', '" + array2[22] + "', '" + array2[23] + "', '";
						sel = sel + array2[24] + "', '" + array2[25] + "', '" + array2[26] + "', '" + array2[27] + "', '" + array2[28] + "', '" + array2[29] + "', '" + array2[30] + "', '" + array2[31] + "', '" + array2[32] + "', '" + array2[33] + "', '";
						sel = sel + array2[34] + "', '" + array2[35] + "', '" + array2[36] + "', '" + array2[37] + "', '" + array2[38] + "', '" + array2[39] + "', '" + array2[40] + "', '" + array2[41] + "', '" + array2[42] + "', '" + array2[43] + "', '";
						sel = sel + array2[44] + "', '" + array2[45] + "', '" + array2[46] + "', '" + array2[47] + "', '" + array2[48] + "', '" + array2[49] + "', '" + array2[50] + "', '" + array2[51] + "', '" + array2[52] + "', '" + array2[53] + "', '";
						sel = sel + array2[54] + "', '" + array2[55] + "', '" + array2[56] + "', '" + array2[57] + "', '" + array2[58] + "', '" + array2[59] + "', '" + array2[60] + "', '" + array2[61] + "', '" + array2[62] + "', '" + array2[63] + "', '";
						sel = sel + array2[64] + "', '" + array2[65] + "', '" + array2[66] + "', '" + array2[67] + "', '" + array2[68] + "', '" + array2[69] + "', '" + array2[70] + "', '" + array2[71] + "', '" + array2[72] + "', '" + array2[73] + "', '";
						sel = sel + array2[74] + "', '" + array2[75] + "', " + array2[76] + ", " + array2[77] + ", " + array2[78] + ", '" + array2[79] + "', '" + array2[80] + "', " + array2[81] + ", '" + array2[82] + "', '" + array2[83] + "')";
						OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection);
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
					}
					num2 = checked(num2 + 1);
				}
				oleDbConnection.Close();
				proceso = true;
				LeerExamenes("");
				if (DGVExamenes.Rows.Count > 0)
				{
					LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
				}
				proceso = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al Importar Definiciones", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			ProjectData.ClearProjectError();
		}
		BImportar.Enabled = true;
	}

	private void BExportar_Click(object sender, EventArgs e)
	{
		BExportar.Enabled = false;
		checked
		{
			try
			{
				if (MessageBox.Show("exportar definiciones de Exámenes seleccionados?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
				{
					sel = "";
					int num = DGVExamenes.Rows.Count - 1;
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM examenesdefL WHERE codigo= '", DGVExamenes.Rows[num2].Cells[0].Value), "'")), oleDbConnection);
						using (oleDbConnection)
						{
							oleDbConnection.Open();
							OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
							if (oleDbDataReader.HasRows)
							{
								oleDbDataReader.Read();
								sel = sel + "def|" + oleDbDataReader["codigo"].ToString() + "|" + oleDbDataReader["nombre"].ToString() + "|" + oleDbDataReader["sigla"].ToString() + "|" + oleDbDataReader["compacto"].ToString() + "|" + oleDbDataReader["generico"].ToString() + "|" + oleDbDataReader["seccion"].ToString() + "|" + oleDbDataReader["subseccion"].ToString() + "|";
								sel = sel + oleDbDataReader["categoria"].ToString() + "|" + oleDbDataReader["adjunto"].ToString() + "|" + oleDbDataReader["informe"].ToString() + "|" + oleDbDataReader["asociado1"].ToString() + "|" + oleDbDataReader["asociado2"].ToString() + "|" + oleDbDataReader["muestra"].ToString() + "|" + oleDbDataReader["habilitado"].ToString() + "|" + oleDbDataReader["derivado"].ToString() + "|";
								sel = sel + oleDbDataReader["valorizado"].ToString() + "|" + oleDbDataReader["restringido"].ToString() + "|" + oleDbDataReader["desglosable"].ToString() + "|" + oleDbDataReader["comunicable"].ToString() + "|" + oleDbDataReader["entrega"].ToString() + "|" + oleDbDataReader["plazo"].ToString() + "|" + oleDbDataReader["aviso"].ToString() + "|" + oleDbDataReader["costoadj"].ToString() + "|" + oleDbDataReader["parametros"].ToString() + "|" + oleDbDataReader["elementos"].ToString() + "|" + oleDbDataReader["tipo"].ToString() + "|" + oleDbDataReader["prioridad"].ToString() + "|" + oleDbDataReader["repetible"].ToString() + "|";
								sel = sel + oleDbDataReader["columnas"].ToString() + "|" + oleDbDataReader["externalizable"].ToString() + "|" + oleDbDataReader["controlable"].ToString() + "|" + oleDbDataReader["recepcionable"].ToString() + "|" + oleDbDataReader["desvalidable"].ToString() + "|" + oleDbDataReader["factor"].ToString() + "|" + oleDbDataReader["replicas"].ToString() + "|" + oleDbDataReader["indicaciones"].ToString() + "|";
								sel = sel + oleDbDataReader["letra"].ToString() + "|" + oleDbDataReader["urgente"].ToString() + "|" + oleDbDataReader["excluido"].ToString() + "|" + oleDbDataReader["cupos"].ToString() + "|" + oleDbDataReader["subgrupo"].ToString() + "|" + oleDbDataReader["estadistica"].ToString();
								sel += "\\";
							}
						}
						OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
						OleDbCommand oleDbCommand2 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM examenesdetL WHERE codigo= '", DGVExamenes.Rows[num2].Cells[0].Value), "' ORDER BY elemento, linea")), oleDbConnection2);
						using (oleDbConnection2)
						{
							oleDbConnection2.Open();
							OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
							if (oleDbDataReader2.HasRows)
							{
								while (oleDbDataReader2.Read())
								{
									sel = sel + "det|" + oleDbDataReader2["codigo"].ToString() + "|" + oleDbDataReader2["elemento"].ToString() + "|" + oleDbDataReader2["tipo"].ToString() + "|" + oleDbDataReader2["posicionx"].ToString() + "|" + oleDbDataReader2["posiciony"].ToString() + "|" + oleDbDataReader2["ingresox"].ToString() + "|" + oleDbDataReader2["ingresoy"].ToString() + "|";
									sel = sel + oleDbDataReader2["pertenencia"].ToString() + "|" + oleDbDataReader2["texto1"].ToString() + "|" + oleDbDataReader2["texto2"].ToString() + "|" + oleDbDataReader2["texto3"].ToString() + "|" + oleDbDataReader2["numero1"].ToString() + "|" + oleDbDataReader2["numero2"].ToString() + "|" + oleDbDataReader2["numero3"].ToString() + "|" + oleDbDataReader2["linea"].ToString() + "|";
									sel = sel + oleDbDataReader2["txt1"].ToString() + "|" + oleDbDataReader2["txt2"].ToString() + "|" + oleDbDataReader2["txt3"].ToString() + "|" + oleDbDataReader2["txt4"].ToString() + "|" + oleDbDataReader2["num1"].ToString() + "|" + oleDbDataReader2["num2"].ToString() + "|" + oleDbDataReader2["texto4"].ToString() + "|" + oleDbDataReader2["texto5"].ToString() + "|";
									sel = sel + oleDbDataReader2["predef1"].ToString() + "|" + oleDbDataReader2["predef2"].ToString() + "|" + oleDbDataReader2["predef3"].ToString() + "|" + oleDbDataReader2["predef4"].ToString() + "|" + oleDbDataReader2["predef5"].ToString() + "|" + oleDbDataReader2["predef6"].ToString() + "|" + oleDbDataReader2["predef7"].ToString() + "|" + oleDbDataReader2["predef8"].ToString() + "|" + oleDbDataReader2["predef9"].ToString() + "|" + oleDbDataReader2["predef10"].ToString() + "|";
									sel = sel + oleDbDataReader2["predef11"].ToString() + "|" + oleDbDataReader2["predef12"].ToString() + "|" + oleDbDataReader2["predef13"].ToString() + "|" + oleDbDataReader2["predef14"].ToString() + "|" + oleDbDataReader2["predef15"].ToString() + "|" + oleDbDataReader2["predef16"].ToString() + "|" + oleDbDataReader2["predef17"].ToString() + "|" + oleDbDataReader2["predef18"].ToString() + "|" + oleDbDataReader2["predef19"].ToString() + "|" + oleDbDataReader2["predef20"].ToString() + "|";
									sel = sel + oleDbDataReader2["predef21"].ToString() + "|" + oleDbDataReader2["predef22"].ToString() + "|" + oleDbDataReader2["predef23"].ToString() + "|" + oleDbDataReader2["predef24"].ToString() + "|" + oleDbDataReader2["predef25"].ToString() + "|" + oleDbDataReader2["predef26"].ToString() + "|" + oleDbDataReader2["predef27"].ToString() + "|" + oleDbDataReader2["predef28"].ToString() + "|" + oleDbDataReader2["predef29"].ToString() + "|" + oleDbDataReader2["predef30"].ToString() + "|";
									sel = sel + oleDbDataReader2["predef31"].ToString() + "|" + oleDbDataReader2["predef32"].ToString() + "|" + oleDbDataReader2["predef33"].ToString() + "|" + oleDbDataReader2["predef34"].ToString() + "|" + oleDbDataReader2["predef35"].ToString() + "|" + oleDbDataReader2["predef36"].ToString() + "|" + oleDbDataReader2["predef37"].ToString() + "|" + oleDbDataReader2["predef38"].ToString() + "|" + oleDbDataReader2["predef39"].ToString() + "|" + oleDbDataReader2["predef40"].ToString() + "|";
									sel = sel + oleDbDataReader2["predef41"].ToString() + "|" + oleDbDataReader2["predef42"].ToString() + "|" + oleDbDataReader2["predef43"].ToString() + "|" + oleDbDataReader2["predef44"].ToString() + "|" + oleDbDataReader2["predef45"].ToString() + "|" + oleDbDataReader2["predef46"].ToString() + "|" + oleDbDataReader2["predef47"].ToString() + "|" + oleDbDataReader2["predef48"].ToString() + "|" + oleDbDataReader2["predef49"].ToString() + "|" + oleDbDataReader2["predef50"].ToString() + "|";
									sel = sel + oleDbDataReader2["num3"].ToString() + "|" + oleDbDataReader2["num4"].ToString() + "|" + oleDbDataReader2["col"].ToString() + "|" + oleDbDataReader2["ajustex"].ToString() + "|" + oleDbDataReader2["ajustey"].ToString() + "|" + oleDbDataReader2["texto6"].ToString() + "|" + oleDbDataReader2["texto7"].ToString() + "|" + oleDbDataReader2["numero4"].ToString() + "|" + oleDbDataReader2["num5"].ToString() + "|" + oleDbDataReader2["num6"].ToString();
									sel += "\\";
								}
							}
						}
						num2++;
					}
					string text = "examenes.txt";
					string text2 = default;
					if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
					{
						text2 = "c:\\nobel1.0\\data";
					}
					if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
					{
						text2 = "c:\\neolab2.0\\data";
					}
					StreamWriter streamWriter = new StreamWriter(text2 + "\\" + text);
					streamWriter.WriteLine(sel);
					streamWriter.Flush();
					streamWriter.Close();
					streamWriter.Dispose();
					MessageBox.Show("archivo " + text + " generado en " + text2, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Exportar Definiciones", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
			BExportar.Enabled = true;
		}
	}

	private void BEnviar_Click(object sender, EventArgs e)
	{
		BEnviar.Enabled = false;
		checked
		{
			if (RBSw.Checked)
			{
				try
				{
					if (MessageBox.Show("enviar hacia medio externo definiciones de Exámenes seleccionados?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						sel = "";
						string text = ";";
						int num = DGVExamenes.Rows.Count - 1;
						int num2 = 0;
						while (true)
						{
							int num3 = num2;
							int num4 = num;
							if (num3 > num4)
							{
								break;
							}
							OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM examenesdefL WHERE codigo= '", DGVExamenes.Rows[num2].Cells[0].Value), "'")), oleDbConnection);
							using (oleDbConnection)
							{
								oleDbConnection.Open();
								OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
								if (oleDbDataReader.HasRows)
								{
									oleDbDataReader.Read();
									sel = sel + "EXADEF" + text + oleDbDataReader["codigo"].ToString() + text + oleDbDataReader["nombre"].ToString() + text + oleDbDataReader["letra"].ToString() + text + oleDbDataReader["sigla"].ToString() + text + oleDbDataReader["compacto"].ToString() + text + oleDbDataReader["generico"].ToString() + text + oleDbDataReader["seccion"].ToString() + text + oleDbDataReader["subseccion"].ToString() + text + oleDbDataReader["categoria"].ToString() + text + oleDbDataReader["adjunto"].ToString() + text;
									sel = sel + oleDbDataReader["informe"].ToString() + text + oleDbDataReader["asociado1"].ToString() + text + oleDbDataReader["asociado2"].ToString() + text + oleDbDataReader["muestra"].ToString() + text + oleDbDataReader["habilitado"].ToString() + text + oleDbDataReader["derivado"].ToString() + text + oleDbDataReader["valorizado"].ToString() + text + oleDbDataReader["restringidosel"].ToString() + text + oleDbDataReader["restringidores"].ToString() + text + oleDbDataReader["restringidoimp"].ToString() + text + oleDbDataReader["restringidoest"].ToString() + text + oleDbDataReader["restringidoweb"].ToString() + text + oleDbDataReader["desglosable"].ToString() + text + oleDbDataReader["comunicable"].ToString() + text;
									sel = sel + oleDbDataReader["entrega"].ToString() + text + oleDbDataReader["plazo"].ToString() + text + oleDbDataReader["aviso"].ToString() + text + oleDbDataReader["costoadj"].ToString() + text + oleDbDataReader["parametros"].ToString() + text + oleDbDataReader["elementos"].ToString() + text + oleDbDataReader["tipo"].ToString() + text + oleDbDataReader["prioridad"].ToString() + text + oleDbDataReader["repetible"].ToString() + text;
									sel = Conversions.ToString(Operators.AddObject(sel, Operators.ConcatenateObject(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(string.Concat(oleDbDataReader["columnas"].ToString() + text, oleDbDataReader["externalizable"].ToString()), text), oleDbDataReader["controlable"].ToString()), text), oleDbDataReader["recepcionable"].ToString()), text), oleDbDataReader["desvalidable"].ToString()), text), oleDbDataReader["factor"].ToString()), text), oleDbDataReader["replicas"].ToString()), text), oleDbDataReader["indicaciones"].ToString()), text), oleDbDataReader["urgente"].ToString()), text), oleDbDataReader["excluido"].ToString()), text), oleDbDataReader["cupos"].ToString()), text), oleDbDataReader["subgrupo"].ToString()), text), oleDbDataReader["estadistica"].ToString()), text), oleDbDataReader["seleccion"].ToString()), text), oleDbDataReader["rango"].ToString()), text), oleDbDataReader["integral"])));
									sel += "\\";
								}
							}
							OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
							OleDbCommand oleDbCommand2 = new OleDbCommand(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM examenesdetL WHERE codigo= '", DGVExamenes.Rows[num2].Cells[0].Value), "' ORDER BY elemento, linea")), oleDbConnection2);
							using (oleDbConnection2)
							{
								oleDbConnection2.Open();
								OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
								if (oleDbDataReader2.HasRows)
								{
									while (oleDbDataReader2.Read())
									{
										sel = sel + "EXADET|" + oleDbDataReader2["codigo"].ToString() + text + oleDbDataReader2["elemento"].ToString() + text + oleDbDataReader2["tipo"].ToString() + text + oleDbDataReader2["posicionx"].ToString() + text + oleDbDataReader2["posiciony"].ToString() + text + oleDbDataReader2["ingresox"].ToString() + text + oleDbDataReader2["ingresoy"].ToString() + text;
										sel = sel + oleDbDataReader2["pertenencia"].ToString() + text + oleDbDataReader2["texto1"].ToString() + text + oleDbDataReader2["texto2"].ToString() + text + oleDbDataReader2["texto3"].ToString() + text + oleDbDataReader2["numero1"].ToString() + text + oleDbDataReader2["numero2"].ToString() + text + oleDbDataReader2["numero3"].ToString() + text + oleDbDataReader2["linea"].ToString() + text;
										sel = sel + oleDbDataReader2["txt1"].ToString() + text + oleDbDataReader2["txt2"].ToString() + text + oleDbDataReader2["txt3"].ToString() + text + oleDbDataReader2["txt4"].ToString() + text + oleDbDataReader2["num1"].ToString() + text + oleDbDataReader2["num2"].ToString() + text + oleDbDataReader2["texto4"].ToString() + text + oleDbDataReader2["texto5"].ToString() + text;
										sel = sel + oleDbDataReader2["predef1"].ToString() + text + oleDbDataReader2["predef2"].ToString() + text + oleDbDataReader2["predef3"].ToString() + text + oleDbDataReader2["predef4"].ToString() + text + oleDbDataReader2["predef5"].ToString() + text + oleDbDataReader2["predef6"].ToString() + text + oleDbDataReader2["predef7"].ToString() + text + oleDbDataReader2["predef8"].ToString() + text + oleDbDataReader2["predef9"].ToString() + text + oleDbDataReader2["predef10"].ToString() + text;
										sel = sel + oleDbDataReader2["predef11"].ToString() + text + oleDbDataReader2["predef12"].ToString() + text + oleDbDataReader2["predef13"].ToString() + text + oleDbDataReader2["predef14"].ToString() + text + oleDbDataReader2["predef15"].ToString() + text + oleDbDataReader2["predef16"].ToString() + text + oleDbDataReader2["predef17"].ToString() + text + oleDbDataReader2["predef18"].ToString() + text + oleDbDataReader2["predef19"].ToString() + text + oleDbDataReader2["predef20"].ToString() + text;
										sel = sel + oleDbDataReader2["predef21"].ToString() + text + oleDbDataReader2["predef22"].ToString() + text + oleDbDataReader2["predef23"].ToString() + text + oleDbDataReader2["predef24"].ToString() + text + oleDbDataReader2["predef25"].ToString() + text + oleDbDataReader2["predef26"].ToString() + text + oleDbDataReader2["predef27"].ToString() + text + oleDbDataReader2["predef28"].ToString() + text + oleDbDataReader2["predef29"].ToString() + text + oleDbDataReader2["predef30"].ToString() + text;
										sel = sel + oleDbDataReader2["predef31"].ToString() + text + oleDbDataReader2["predef32"].ToString() + text + oleDbDataReader2["predef33"].ToString() + text + oleDbDataReader2["predef34"].ToString() + text + oleDbDataReader2["predef35"].ToString() + text + oleDbDataReader2["predef36"].ToString() + text + oleDbDataReader2["predef37"].ToString() + text + oleDbDataReader2["predef38"].ToString() + text + oleDbDataReader2["predef39"].ToString() + text + oleDbDataReader2["predef40"].ToString() + text;
										sel = sel + oleDbDataReader2["predef41"].ToString() + text + oleDbDataReader2["predef42"].ToString() + text + oleDbDataReader2["predef43"].ToString() + text + oleDbDataReader2["predef44"].ToString() + text + oleDbDataReader2["predef45"].ToString() + text + oleDbDataReader2["predef46"].ToString() + text + oleDbDataReader2["predef47"].ToString() + text + oleDbDataReader2["predef48"].ToString() + text + oleDbDataReader2["predef49"].ToString() + text + oleDbDataReader2["predef50"].ToString() + text;
										sel = sel + oleDbDataReader2["num3"].ToString() + text + oleDbDataReader2["num4"].ToString() + text + oleDbDataReader2["col"].ToString() + text + oleDbDataReader2["ajustex"].ToString() + text + oleDbDataReader2["ajustey"].ToString() + text + oleDbDataReader2["texto6"].ToString() + text + oleDbDataReader2["texto7"].ToString() + text + oleDbDataReader2["numero4"].ToString() + text + oleDbDataReader2["num5"].ToString() + text + oleDbDataReader2["num6"].ToString();
										sel += "\\";
									}
								}
							}
							num2++;
						}
						int num5 = 2;
						if (RBSw.Checked)
						{
							string text2 = "0";
							int num6 = num5;
							int num7 = 2;
							while (true)
							{
								int num8 = num7;
								int num4 = num6;
								if (num8 > num4)
								{
									break;
								}
								text2 += "1";
								num7++;
							}
							Nobel.cl.bioreval.www.il.IntercambiosLocales intercambiosLocales = new Nobel.cl.bioreval.www.il.IntercambiosLocales();
							Nobel.cl.examenesbiolab.www.il.IntercambiosLocales intercambiosLocales2 = new Nobel.cl.examenesbiolab.www.il.IntercambiosLocales();
							Nobel.cl.examenestecmed.www.il.IntercambiosLocales intercambiosLocales3 = new Nobel.cl.examenestecmed.www.il.IntercambiosLocales();
							Nobel.cl.examenesbiomaas.www.il.IntercambiosLocales intercambiosLocales4 = new Nobel.cl.examenesbiomaas.www.il.IntercambiosLocales();
							Nobel.cl.weblab.www.il.IntercambiosLocales intercambiosLocales5 = new Nobel.cl.weblab.www.il.IntercambiosLocales();
							Nobel.cl.examenesplaza.www.il.IntercambiosLocales intercambiosLocales6 = new Nobel.cl.examenesplaza.www.il.IntercambiosLocales();
							Nobel.cl.laboratorioenlinea.www.il.IntercambiosLocales intercambiosLocales7 = new Nobel.cl.laboratorioenlinea.www.il.IntercambiosLocales();
							Nobel.cl.exameneshmulchen.www.il.IntercambiosLocales intercambiosLocales8 = new Nobel.cl.exameneshmulchen.www.il.IntercambiosLocales();
							Nobel.cl.examenesbioanalysis.www.il.IntercambiosLocales intercambiosLocales9 = new Nobel.cl.examenesbioanalysis.www.il.IntercambiosLocales();
							Nobel.cl.weblab.biodiagnostico.il.IntercambiosLocales intercambiosLocales10 = new Nobel.cl.weblab.biodiagnostico.il.IntercambiosLocales();
							int num9 = default;
							switch (idweb)
							{
							case "04":
								num9 = intercambiosLocales.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "63":
								num9 = intercambiosLocales2.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "64":
								num9 = intercambiosLocales3.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "66":
								num9 = intercambiosLocales4.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "07":
								num9 = intercambiosLocales5.EnviarDatosLab(subdominiowl + "_" + text2 + "_" + sel);
								break;
							case "18":
								num9 = intercambiosLocales6.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "67":
								num9 = intercambiosLocales7.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "53":
								num9 = intercambiosLocales8.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "68":
								num9 = intercambiosLocales9.EnviarDatosLab(text2 + "_" + sel);
								break;
							case "60":
								num9 = intercambiosLocales10.EnviarDatosLab(text2 + "_" + sel);
								break;
							}
							if (num9 == 0)
							{
								MessageBox.Show("archivo no enviado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							}
							else
							{
								MessageBox.Show("archivo enviado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
							}
						}
						if (RBFtp.Checked)
						{
							string text3 = default;
							if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
							{
								text3 = "c:\\nobel1.0\\data\\";
							}
							if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
							{
								text3 = "c:\\neolab2.0\\data\\";
							}
							string text4 = DateAndTime.Now.Year + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00") + DateAndTime.Now.Second.ToString("00");
							string text5 = "traspaso(" + red + ")" + text4 + ".lab";
							File.WriteAllText(text3 + text5, sel);
							try
							{
								int num10 = num5;
								int num11 = 2;
								while (true)
								{
									int num12 = num11;
									int num4 = num10;
									if (num12 <= num4)
									{
										((ServerComputer)MyProject.Computer).Network.UploadFile(text3 + text5, "ftp://" + ipftp + "/" + subdominioftp + "/data" + num11 + "/" + text5, usuarioftp, claveftp, false, 5000, UICancelOption.DoNothing);
										num11++;
										continue;
									}
									break;
								}
							}
							catch (Exception ex)
							{
								ProjectData.SetProjectError(ex);
								Exception ex2 = ex;
								MessageBox.Show(ex2.Message, "Interrupción al enviar archivo", MessageBoxButtons.OK, MessageBoxIcon.Hand);
								ProjectData.ClearProjectError();
							}
							File.Delete(text3 + text5);
							MessageBox.Show("archivo enviado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
						}
					}
				}
				catch (Exception ex3)
				{
					ProjectData.SetProjectError(ex3);
					Exception ex4 = ex3;
					MessageBox.Show(Information.Err().Description, "Interrupción al Enviar archivo", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.ClearProjectError();
				}
			}
			if (RBBd.Checked)
			{
				try
				{
					if (MessageBox.Show("enviar hacia web definiciones de Exámenes seleccionados?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						SqlConnection sqlConnection = new SqlConnection(servidorweb);
						sqlConnection.Open();
						int num13 = DGVExamenes.Rows.Count - 1;
						int num14 = 0;
						while (true)
						{
							int num15 = num14;
							int num4 = num13;
							if (num15 > num4)
							{
								break;
							}
							if (Operators.ConditionalCompareObjectEqual(DGVExamenes.Rows[num14].Cells[6].Value, true, TextCompare: false))
							{
								string text6 = Conversions.ToString(DGVExamenes.Rows[num14].Cells[0].Value);
								string text7 = Conversions.ToString(DGVExamenes.Rows[num14].Cells[1].Value);
								string text8 = CategoriaDe(text6);
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorweb);
								OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenes WHERE codigo= '" + text6 + "'", oleDbConnection3);
								using (oleDbConnection3)
								{
									oleDbConnection3.Open();
									OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
									if (!oleDbDataReader3.HasRows)
									{
										sel = "INSERT INTO examenes (codigo, nombre, etiqueta1, etiqueta2, etiqueta3, etiqueta4, etiqueta5) VALUES ('" + text6 + "', '" + text7 + "', '" + text8 + ";;', ';;', ';;', ';;', ';;')";
										SqlCommand sqlCommand = new SqlCommand(sel, sqlConnection);
										object objectValue = RuntimeHelpers.GetObjectValue(sqlCommand.ExecuteScalar());
									}
								}
							}
							num14++;
						}
						sqlConnection.Close();
					}
				}
				catch (Exception ex5)
				{
					ProjectData.SetProjectError(ex5);
					Exception ex6 = ex5;
					MessageBox.Show(Information.Err().Description, "Interrupción al Enviar Selección", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					ProjectData.ClearProjectError();
				}
			}
			BEnviar.Enabled = true;
		}
	}

	private void BListar_Click(object sender, EventArgs e)
	{
		Microsoft.Office.Interop.Excel.Application application = (Microsoft.Office.Interop.Excel.Application)Interaction.CreateObject("Excel.Application");
		Workbook workbook = application.Workbooks.Add(Missing.Value);
		Worksheet worksheet = (Worksheet)workbook.Worksheets[1];
		worksheet.Cells[1, 1] = "Listado de Prestaciones efectuadas";
		worksheet.Cells[3, 1] = "#";
		if (CHL2.Checked)
		{
			worksheet.Cells[3, 2] = "Código";
			((_Worksheet)worksheet).get_Range((object)"b3", (object)Missing.Value).Font.Italic = true;
		}
		if (CHL2.Checked)
		{
			worksheet.Cells[3, 3] = "Nombre completo";
			((_Worksheet)worksheet).get_Range((object)"c3", (object)Missing.Value).Font.Italic = true;
		}
		worksheet.Cells[3, 4] = "Nombre corto";
		((_Worksheet)worksheet).get_Range((object)"d3", (object)Missing.Value).Font.Italic = true;
		if (CHL2.Checked)
		{
			worksheet.Cells[3, 5] = "Fonasa";
			((_Worksheet)worksheet).get_Range((object)"e3", (object)Missing.Value).Font.Italic = true;
		}
		if (CHL2.Checked)
		{
			worksheet.Cells[3, 6] = "Sección";
			((_Worksheet)worksheet).get_Range((object)"f3", (object)Missing.Value).Font.Italic = true;
		}
		if (CHL2.Checked)
		{
			worksheet.Cells[3, 7] = "Id de Tubo";
			((_Worksheet)worksheet).get_Range((object)"g3", (object)Missing.Value).Font.Italic = true;
		}
		if (CHL2.Checked)
		{
			worksheet.Cells[3, 8] = "Homologación";
			((_Worksheet)worksheet).get_Range((object)"h3", (object)Missing.Value).Font.Italic = true;
		}
		int num = 5;
		int num2 = 1;
		checked
		{
			int num3 = DGVExamenes.Rows.Count - 1;
			int num4 = 0;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				string cmdText = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("SELECT * FROM examenesdefL WHERE codigo= '", DGVExamenes.Rows[num4].Cells[0].Value), "'"));
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						while (oleDbDataReader.Read())
						{
							string text = oleDbDataReader["codigo"].ToString();
							worksheet.Cells[num, 1] = num2.ToString();
							if (CHL2.Checked)
							{
								worksheet.Cells[num, 2] = "'" + text;
							}
							if (CHL2.Checked)
							{
								worksheet.Cells[num, 3] = oleDbDataReader["nombre"].ToString();
							}
							worksheet.Cells[num, 4] = oleDbDataReader["compacto"].ToString();
							if (CHL2.Checked)
							{
								worksheet.Cells[num, 5] = "'" + oleDbDataReader["generico"].ToString();
							}
							if (CHL2.Checked)
							{
								worksheet.Cells[num, 6] = oleDbDataReader["seccion"].ToString();
							}
							if (CHL2.Checked)
							{
								worksheet.Cells[num, 7] = oleDbDataReader["categoria"].ToString();
							}
							if (CHL2.Checked)
							{
								worksheet.Cells[num, 8] = oleDbDataReader["asociado1"].ToString();
							}
							num++;
							if (CHL.Checked)
							{
								OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND num1= '1' ORDER BY posiciony, posicionx", oleDbConnection2);
								using (oleDbConnection2)
								{
									oleDbConnection2.Open();
									OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
									if (oleDbDataReader2.HasRows)
									{
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 5] = "Código";
											((_Worksheet)worksheet).get_Range((object)("e" + num), (object)Missing.Value).Font.Italic = true;
										}
										worksheet.Cells[num, 6] = "Nombre";
										((_Worksheet)worksheet).get_Range((object)("f" + num), (object)Missing.Value).Font.Italic = true;
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 7] = "Tipo";
											((_Worksheet)worksheet).get_Range((object)("g" + num), (object)Missing.Value).Font.Italic = true;
										}
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 8] = "Homologación";
											((_Worksheet)worksheet).get_Range((object)("h" + num), (object)Missing.Value).Font.Italic = true;
										}
										worksheet.Cells[num, 9] = "Unidad";
										((_Worksheet)worksheet).get_Range((object)("i" + num), (object)Missing.Value).Font.Italic = true;
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 10] = "Método";
											((_Worksheet)worksheet).get_Range((object)("j" + num), (object)Missing.Value).Font.Italic = true;
										}
										worksheet.Cells[num, 11] = "Rango";
										((_Worksheet)worksheet).get_Range((object)("k" + num), (object)Missing.Value).Font.Italic = true;
										worksheet.Cells[num, 12] = "Periodo";
										((_Worksheet)worksheet).get_Range((object)("l" + num), (object)Missing.Value).Font.Italic = true;
										worksheet.Cells[num, 13] = "Sexo";
										((_Worksheet)worksheet).get_Range((object)("m" + num), (object)Missing.Value).Font.Italic = true;
										worksheet.Cells[num, 14] = "Valor Ref.";
										((_Worksheet)worksheet).get_Range((object)("n" + num), (object)Missing.Value).Font.Italic = true;
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 15] = "Al. mín.";
											((_Worksheet)worksheet).get_Range((object)("o" + num), (object)Missing.Value).Font.Italic = true;
										}
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 16] = "Al. máx.";
											((_Worksheet)worksheet).get_Range((object)("p" + num), (object)Missing.Value).Font.Italic = true;
										}
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 17] = "Cr. mín.";
											((_Worksheet)worksheet).get_Range((object)("q" + num), (object)Missing.Value).Font.Italic = true;
										}
										if (CHL2.Checked)
										{
											worksheet.Cells[num, 18] = "Cr. máx.";
											((_Worksheet)worksheet).get_Range((object)("r" + num), (object)Missing.Value).Font.Italic = true;
										}
										num++;
										while (oleDbDataReader2.Read())
										{
											string text2 = oleDbDataReader2["texto1"].ToString();
											if (CHL2.Checked)
											{
												worksheet.Cells[num, 5] = "'" + text2;
											}
											worksheet.Cells[num, 6] = NombrePoIDe(text2);
											if (CHL2.Checked)
											{
												worksheet.Cells[num, 7] = Strings.Left(oleDbDataReader2["tipo"].ToString(), 1);
											}
											if (CHL2.Checked)
											{
												worksheet.Cells[num, 8] = AsociadoDe(text2);
											}
											int num7 = Conversions.ToInteger(oleDbDataReader2["elemento"]);
											OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND pertenencia= " + Conversions.ToString(num7) + " AND tipo= 'Unidad'", oleDbConnection3);
											using (oleDbConnection3)
											{
												oleDbConnection3.Open();
												OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
												if (oleDbDataReader3.HasRows)
												{
													oleDbDataReader3.Read();
													worksheet.Cells[num, 9] = oleDbDataReader3["texto1"].ToString();
												}
											}
											OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND pertenencia= " + Conversions.ToString(num7) + " AND tipo= 'Método'", oleDbConnection4);
											using (oleDbConnection4)
											{
												oleDbConnection4.Open();
												OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
												if (oleDbDataReader4.HasRows)
												{
													oleDbDataReader4.Read();
													if (CHL2.Checked)
													{
														worksheet.Cells[num, 10] = oleDbDataReader4["texto1"].ToString();
													}
												}
											}
											OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT * FROM examenesdetL WHERE codigo= '" + text + "' AND pertenencia= " + Conversions.ToString(num7) + " AND tipo= 'Valor de Referencia' ORDER BY linea", oleDbConnection5);
											using (oleDbConnection5)
											{
												oleDbConnection5.Open();
												OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
												if (oleDbDataReader5.HasRows)
												{
													while (oleDbDataReader5.Read())
													{
														worksheet.Cells[num, 11] = "'" + oleDbDataReader5["txt1"].ToString();
														worksheet.Cells[num, 12] = oleDbDataReader5["txt2"].ToString();
														worksheet.Cells[num, 13] = oleDbDataReader5["txt3"].ToString();
														worksheet.Cells[num, 14] = "'" + oleDbDataReader5["txt4"].ToString();
														if (CHL2.Checked)
														{
															worksheet.Cells[num, 15] = oleDbDataReader5["num1"].ToString();
														}
														if (CHL2.Checked)
														{
															worksheet.Cells[num, 16] = oleDbDataReader5["num2"].ToString();
														}
														if (CHL2.Checked)
														{
															worksheet.Cells[num, 17] = oleDbDataReader5["num3"].ToString();
														}
														if (CHL2.Checked)
														{
															worksheet.Cells[num, 18] = oleDbDataReader5["num4"].ToString();
														}
														if (CHL2.Checked & (Operators.CompareString(oleDbDataReader5["texto2"].ToString(), "?", TextCompare: false) != 0))
														{
															worksheet.Cells[num, 17] = oleDbDataReader5["texto2"].ToString();
														}
														if (CHL2.Checked & (Operators.CompareString(oleDbDataReader5["texto3"].ToString(), "?", TextCompare: false) != 0))
														{
															worksheet.Cells[num, 18] = oleDbDataReader5["texto3"].ToString();
														}
														num++;
													}
												}
											}
											num++;
										}
									}
								}
							}
							num2++;
						}
					}
				}
				num4++;
			}
			worksheet.Application.Visible = true;
			string text3 = "(" + DateAndTime.Now.Day.ToString("00") + DateAndTime.Now.Month.ToString("00") + DateAndTime.Now.Year + DateAndTime.Now.Hour.ToString("00") + DateAndTime.Now.Minute.ToString("00") + DateAndTime.Now.Second.ToString("00") + ")";
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\nobel1.0\\informes\\listado" + text3 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
			if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
			{
				worksheet.SaveAs("c:\\neolab2.0\\informes\\listado" + text3 + ".xls", Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value, Missing.Value);
			}
		}
	}

	private void BAplicar_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BAZ_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BA_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("A");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BB_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("B");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BC_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("C");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BD_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("D");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BE_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("E");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BF_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("F");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BG_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("G");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BH_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("H");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BI_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("I");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BJ_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("J");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BK_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("K");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BL_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("L");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BM_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("M");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BN_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("N");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BO_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("O");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BP_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("P");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BQ_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("Q");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BR_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("R");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BS_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("S");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BT_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("T");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BU_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("U");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BV_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("V");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BW_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("W");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BX_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("X");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BY_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("Y");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BZ_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("Z");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void B9_Click(object sender, EventArgs e)
	{
		proceso = true;
		LeerExamenes("#");
		if (DGVExamenes.Rows.Count > 0)
		{
			LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
		}
		proceso = false;
	}

	private void BCero_Click(object sender, EventArgs e)
	{
		DGVEstadistica.Rows.Clear();
	}

	private void DGVExamenes_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
	{
		if (e.ColumnIndex != 6)
		{
			return;
		}
		checked
		{
			if (Operators.CompareString(DGVExamenes.Columns[6].Name, "+", TextCompare: false) == 0)
			{
				int num = DGVExamenes.Rows.Count - 1;
				int num2 = 0;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 > num4)
					{
						break;
					}
					DGVExamenes.Rows[num2].Cells[6].Value = true;
					num2++;
				}
				DGVExamenes.Columns[6].Name = "-";
				return;
			}
			int num5 = DGVExamenes.Rows.Count - 1;
			int num6 = 0;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 > num4)
				{
					break;
				}
				DGVExamenes.Rows[num6].Cells[6].Value = false;
				num6++;
			}
			DGVExamenes.Columns[6].Name = "+";
		}
	}

	private void DGVExamenes_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			if (!proceso)
			{
				LeerExamen(Conversions.ToString(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[0].Value), edicion: false);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DGVExamenes_KeyPress(object sender, KeyPressEventArgs e)
	{
		string right = Conversions.ToString(e.KeyChar);
		int i = DGVExamenes.CurrentRow.Index;
		checked
		{
			if (Operators.CompareString(Strings.Mid(Conversions.ToString(DGVExamenes.Rows[i].Cells[1].Value), 1, 1).ToLower(), right, TextCompare: false) == 0)
			{
				for (; i + 1 < DGVExamenes.RowCount && Operators.CompareString(Strings.Mid(Conversions.ToString(DGVExamenes.Rows[i + 1].Cells[1].Value), 1, 1).ToLower(), right, TextCompare: false) != 0; i++)
				{
					if (1 == 0)
					{
						break;
					}
				}
				if (i + 1 < DGVExamenes.RowCount)
				{
					DGVExamenes.CurrentCell = DGVExamenes.Rows[i + 1].Cells[0];
					return;
				}
				int num = DGVExamenes.RowCount - 1;
				int num2 = 1;
				while (true)
				{
					int num3 = num2;
					int num4 = num;
					if (num3 <= num4)
					{
						if (Operators.CompareString(Strings.Mid(Conversions.ToString(DGVExamenes.Rows[num2].Cells[1].Value), 1, 1).ToLower(), right, TextCompare: false) == 0)
						{
							DGVExamenes.CurrentCell = DGVExamenes.Rows[num2].Cells[0];
							break;
						}
						num2++;
						continue;
					}
					break;
				}
				return;
			}
			int num5 = DGVExamenes.RowCount - 1;
			int num6 = 1;
			while (true)
			{
				int num7 = num6;
				int num4 = num5;
				if (num7 <= num4)
				{
					if (Operators.CompareString(Strings.Mid(Conversions.ToString(DGVExamenes.Rows[num6].Cells[1].Value), 1, 1).ToLower(), right, TextCompare: false) == 0)
					{
						DGVExamenes.CurrentCell = DGVExamenes.Rows[num6].Cells[0];
						break;
					}
					num6++;
					continue;
				}
				break;
			}
		}
	}

	private void DGVEstadistica_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 1)
		{
			e.Cancel = true;
		}
	}

	private void DGVEstadistica_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (DGVEstadistica.ReadOnly)
		{
			return;
		}
		try
		{
			if (e.ColumnIndex == 2)
			{
				fila = e.RowIndex;
				LBPrestaciones.Visible = true;
				LBPrestaciones.Focus();
			}
			if (e.ColumnIndex == 3)
			{
				DGVEstadistica.Rows[e.RowIndex].Visible = false;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void DGVEstadistica_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
	{
		try
		{
			DGVEstadistica.Rows[e.RowIndex].Cells[2].Value = "+";
			DGVEstadistica.Rows[e.RowIndex].Cells[3].Value = "-";
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void LBPrestaciones_Click(object sender, EventArgs e)
	{
		if (LBPrestaciones.SelectedIndex != -1)
		{
			DGVEstadistica.Rows[fila].Cells[1].Value = LBPrestaciones.Text;
			LBPrestaciones.Visible = false;
			DGVEstadistica.Focus();
		}
	}

	private void LBPrestaciones_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBPrestaciones.SelectedIndex != -1)
		{
			DGVEstadistica.Rows[fila].Cells[1].Value = LBPrestaciones.Text;
			LBPrestaciones.Visible = false;
			DGVEstadistica.Focus();
		}
	}

	private void LBPrestaciones_LostFocus(object sender, EventArgs e)
	{
		LBPrestaciones.Visible = false;
	}

	private void CBTipo_SelectedValueChanged(object sender, EventArgs e)
	{
		if (proceso)
		{
			MostrarExamen(CBTipo.Text, edicion: true);
		}
	}

	private void CBElemento2_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			RBSeccion.Checked = true;
		}
	}

	private void CBElemento3_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			RBGenerico.Checked = true;
		}
	}

	private void CBElemento4_SelectedValueChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			RBCategoria.Checked = true;
		}
	}

	private void TBCodigoS_TextChanged(object sender, EventArgs e)
	{
		RBCodigo.Checked = true;
	}

	private void TBNombreS_TextChanged(object sender, EventArgs e)
	{
		RBNombre.Checked = true;
	}

	public void LeerElementos()
	{
		int num = 2;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE numero= " + Conversions.ToString(num), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					if (Conversions.ToInteger(oleDbDataReader["numero"]) == 2)
					{
						RBSeccion.Text = oleDbDataReader["nombre"].ToString();
						LSec.Text = RBSeccion.Text;
					}
					if (Conversions.ToInteger(oleDbDataReader["numero"]) == 3)
					{
						LSubSec.Text = oleDbDataReader["nombre"].ToString();
					}
					if (Conversions.ToInteger(oleDbDataReader["numero"]) == 4)
					{
						RBCategoria.Text = oleDbDataReader["nombre"].ToString();
						LCateg.Text = RBCategoria.Text;
					}
				}
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 4;
		}
		while (num2 <= num3);
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				LGener.Text = oleDbDataReader2["generico"].ToString();
				RBGenerico.Text = LGener.Text;
				if (Conversions.ToInteger(oleDbDataReader2["volumen"]) == 0)
				{
					volumen = false;
				}
				else
				{
					volumen = true;
				}
				if (Conversions.ToInteger(oleDbDataReader2["volumen"]) == 2)
				{
					dual = true;
				}
				else
				{
					dual = false;
				}
				finicio = Conversions.ToDate(Class4.FechaInicio());
			}
		}
	}

	public void LeerCombos()
	{
		CBSeccionS.Items.Clear();
		CBCategoriaS.Items.Clear();
		CBAdjunto.Items.Clear();
		CBMuestra.Items.Clear();
		CBPTMuestra.Items.Clear();
		CBSeccion.Items.Clear();
		CBPSeccion.Items.Clear();
		CBSubSeccion.Items.Clear();
		CBPSubSeccion.Items.Clear();
		CBCategoria.Items.Clear();
		CBPTipoTubo.Items.Clear();
		CBSeccion.Items.Add("");
		CBPSeccion.Items.Add("");
		CBSubSeccion.Items.Add("");
		CBPSubSeccion.Items.Add("");
		CBCategoria.Items.Add("");
		CBPTipoTubo.Items.Add("");
		CBAdjunto.Items.Add("");
		CBMuestra.Items.Add("");
		CBPTMuestra.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL ORDER BY compacto", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBAdjunto.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
		int num = 2;
		int num2;
		int num3;
		do
		{
			if (num == 5)
			{
				num = 17;
			}
			string text = ((num != 4) ? "nombre" : "codigo");
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosdetL WHERE numero= " + Conversions.ToString(num) + " ORDER BY " + text, oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						if (num == 2)
						{
							CBSeccion.Items.Add(oleDbDataReader2["nombre"].ToString());
							CBSeccionS.Items.Add(oleDbDataReader2["nombre"].ToString());
							CBPSeccion.Items.Add(oleDbDataReader2["nombre"].ToString());
						}
						if (num == 3)
						{
							CBSubSeccion.Items.Add(oleDbDataReader2["nombre"].ToString());
							CBPSubSeccion.Items.Add(oleDbDataReader2["nombre"].ToString());
						}
						if (num == 4)
						{
							CBCategoria.Items.Add(oleDbDataReader2["codigo"].ToString() + ": " + oleDbDataReader2["nombre"].ToString() + "/" + oleDbDataReader2["compacto"].ToString());
							CBCategoriaS.Items.Add(oleDbDataReader2["codigo"].ToString() + ": " + oleDbDataReader2["nombre"].ToString() + "/" + oleDbDataReader2["compacto"].ToString());
							CBPTipoTubo.Items.Add(oleDbDataReader2["codigo"].ToString() + ": " + oleDbDataReader2["nombre"].ToString() + "/" + oleDbDataReader2["compacto"].ToString());
						}
						if (num == 17)
						{
							CBMuestra.Items.Add(oleDbDataReader2["nombre"].ToString());
							CBPTMuestra.Items.Add(oleDbDataReader2["nombre"].ToString());
						}
						if (num == 18)
						{
							CBAdjunto.Items.Add(oleDbDataReader2["nombre"].ToString());
						}
					}
				}
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 18;
		}
		while (num2 <= num3);
	}

	public void LeerGrupos()
	{
		CBSeleccion.Items.Clear();
		CBSeleccion.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE (habilitado= 0 OR habilitado= 1) AND tipo= 'G' ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBSeleccion.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void LeerSubGrupos()
	{
		CBSubGrupo.Items.Clear();
		CBPSubGrupo.Items.Clear();
		CBSubGrupo.Items.Add("");
		CBPSubGrupo.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesgruL WHERE (habilitado= 0 OR habilitado= 1) AND tipo= 'SG' ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBSubGrupo.Items.Add(oleDbDataReader["nombre"].ToString());
					CBPSubGrupo.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	private void FijarColumnas()
	{
		DataGridView dGVExamenes = DGVExamenes;
		dGVExamenes.Columns.Clear();
		dGVExamenes.Columns.Add("Codigo", "Codigo");
		dGVExamenes.Columns.Add("Nombre", "Nombre");
		dGVExamenes.Columns.Add("Tipo", "Tipo");
		dGVExamenes.Columns.Add("Generico", "Generico");
		dGVExamenes.Columns.Add("Param.", "Param.");
		dGVExamenes.Columns.Add("Elem.", "Elem.");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn.Name = "+";
		dataGridViewCheckBoxColumn.HeaderText = "+";
		dGVExamenes.Columns.Add(dataGridViewCheckBoxColumn);
		dGVExamenes.Columns.Add(" ", " ");
		dGVExamenes.RowsDefaultCellStyle.BackColor = Color.White;
		dGVExamenes.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVExamenes.Columns[0].Width = 90;
		dGVExamenes.Columns[0].ReadOnly = true;
		dGVExamenes.Columns[1].Width = 200;
		dGVExamenes.Columns[1].ReadOnly = true;
		dGVExamenes.Columns[2].Width = 95;
		dGVExamenes.Columns[2].ReadOnly = true;
		dGVExamenes.Columns[3].Width = 75;
		dGVExamenes.Columns[3].ReadOnly = true;
		dGVExamenes.Columns[4].Width = 62;
		dGVExamenes.Columns[4].ReadOnly = true;
		dGVExamenes.Columns[5].Width = 56;
		dGVExamenes.Columns[5].ReadOnly = true;
		dGVExamenes.Columns[6].Width = 25;
		dGVExamenes.Columns[7].Width = 20;
		dGVExamenes.Columns[7].ReadOnly = true;
		dGVExamenes = null;
		DataGridView dGVInstancias = DGVInstancias;
		dGVInstancias.Columns.Clear();
		dGVInstancias.Columns.Add("Analizador", "Analizador");
		dGVInstancias.Columns.Add("Tecnica", "Tecnica");
		dGVInstancias.Columns.Add("Salida", "Salida");
		dGVInstancias.Columns.Add("Llegada", "Llegada");
		dGVInstancias.Columns.Add("Pos.", "Pos.");
		dGVInstancias.Columns.Add("Dig.", "Dig.");
		dGVInstancias.Columns.Add("Formato", "Formato");
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn2 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn2.Name = "V-N";
		dataGridViewCheckBoxColumn2.HeaderText = "v-n";
		dGVInstancias.Columns.Add(dataGridViewCheckBoxColumn2);
		dGVInstancias.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		DataGridViewCheckBoxColumn dataGridViewCheckBoxColumn3 = new DataGridViewCheckBoxColumn();
		dataGridViewCheckBoxColumn3.Name = "S/N";
		dataGridViewCheckBoxColumn3.HeaderText = "s/n";
		dGVInstancias.Columns.Add(dataGridViewCheckBoxColumn3);
		dGVInstancias.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
		dGVInstancias.Columns.Add("", "");
		dGVInstancias.RowsDefaultCellStyle.BackColor = Color.White;
		dGVInstancias.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVInstancias.Columns[0].Width = 92;
		dGVInstancias.Columns[1].Width = 60;
		dGVInstancias.Columns[2].Visible = false;
		dGVInstancias.Columns[3].Visible = false;
		dGVInstancias.Columns[4].Visible = false;
		dGVInstancias.Columns[5].Visible = false;
		dGVInstancias.Columns[6].Visible = false;
		dGVInstancias.Columns[7].Visible = false;
		dGVInstancias.Columns[8].Width = 27;
		dGVInstancias.Columns[9].Width = 18;
		dGVInstancias = null;
		DataGridView dGVEstadistica = DGVEstadistica;
		dGVEstadistica.Columns.Clear();
		dGVEstadistica.Columns.Add("n", "n");
		dGVEstadistica.Columns.Add("Examen", "Examen");
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "+";
		dataGridViewButtonColumn.HeaderText = "+";
		dGVEstadistica.Columns.Add(dataGridViewButtonColumn);
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "-";
		dataGridViewButtonColumn2.HeaderText = "-";
		dGVEstadistica.Columns.Add(dataGridViewButtonColumn2);
		dGVEstadistica.Columns[0].Width = 25;
		dGVEstadistica.Columns[1].Width = 153;
		dGVEstadistica.Columns[2].Width = 20;
		dGVEstadistica.Columns[3].Width = 20;
		dGVEstadistica.Columns.Add("", "");
		dGVEstadistica.Columns[4].Width = 15;
		dGVEstadistica.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEstadistica = null;
	}

	public void LeerParametrizacion()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM parametrosgloL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				string[] array = oleDbDataReader["ftpweb"].ToString().Split(';');
				ipftp = array[0];
				subdominioftp = array[1];
				usuarioftp = array[2];
				claveftp = array[3];
				string[] array2 = oleDbDataReader["ftpweb2"].ToString().Split(';');
				subdominiowl = array2[1];
				idweb = oleDbDataReader["idweb"].ToString();
				red = Conversions.ToInteger(oleDbDataReader["instancia2"]);
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM parametroslocL WHERE estacion= '" + TSSLEstacion.Text + "' AND red= 1", oleDbConnection2);
		using (oleDbConnection2)
		{
			oleDbConnection2.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				oleDbDataReader2.Read();
				interaccion = oleDbDataReader2["interaccion"].ToString();
				if ((Operators.CompareString(Strings.Mid(interaccion, 22, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(interaccion, 24, 1), "1", TextCompare: false) == 0))
				{
					RBFtp.Checked = true;
				}
				if ((Operators.CompareString(Strings.Mid(interaccion, 23, 1), "1", TextCompare: false) == 0) | (Operators.CompareString(Strings.Mid(interaccion, 25, 1), "1", TextCompare: false) == 0))
				{
					RBSw.Checked = true;
				}
				if (Operators.CompareString(Strings.Mid(interaccion, 12, 1), "1", TextCompare: false) == 0)
				{
					RBBd.Checked = true;
				}
			}
		}
	}

	public void LeerPrestaciones()
	{
		LBPrestaciones.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT compacto FROM examenesdefL WHERE habilitado= 1 ORDER BY compacto", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					LBPrestaciones.Items.Add(oleDbDataReader["compacto"].ToString());
				}
			}
		}
	}

	private void LeerExamenes(string filtro)
	{
		if (Operators.CompareString(filtro, "", TextCompare: false) != 0)
		{
			filtro = (RBTodos.Checked ? ("WHERE letra= '" + filtro + "' ") : ("AND letra= '" + filtro + "' "));
		}
		DGVExamenes.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		if (RBSP.Checked)
		{
			string text = "P";
		}
		if (RBSC.Checked)
		{
			string text = "C";
		}
		if (RBSI.Checked)
		{
			string text = "I";
		}
		if (RBSA.Checked)
		{
			string text = "A";
		}
		string cmdText = default;
		if (RBTodos.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL " + filtro + "ORDER BY nombre";
		}
		if (RBSP.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE tipo= 'P' " + filtro + "ORDER BY nombre";
		}
		if (RBSC.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE tipo= 'C' " + filtro + "ORDER BY nombre";
		}
		if (RBSI.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE tipo= 'I' " + filtro + "ORDER BY nombre";
		}
		if (RBSR.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE tipo= 'R' " + filtro + "ORDER BY nombre";
		}
		if (RBSA.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE tipo= 'A' " + filtro + "ORDER BY nombre";
		}
		if (RBSB.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE tipo= 'B' " + filtro + "ORDER BY nombre";
		}
		if (RBCodigo.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE codigo LIKE '%" + TBCodigoS.Text + "%' " + filtro;
		}
		if (RBNombre.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE nombre LIKE '%" + TBNombreS.Text + "%' " + filtro;
		}
		if (RBGenerico.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE generico= '" + TBGenericoS.Text + "' " + filtro + "ORDER BY nombre";
		}
		if (RBSeccion.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE seccion= '" + Class4.CodigoDe("seccion", CBSeccionS.Text) + "' " + filtro + "ORDER BY nombre";
		}
		if (RBCategoria.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE categoria= '" + CodigoDe(CBCategoriaS.Text) + "' " + filtro + "ORDER BY nombre";
		}
		if (RBHabilitados.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE habilitado= 1 " + filtro + "ORDER BY nombre";
		}
		if (RBNoHab.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE habilitado= 0 " + filtro + "ORDER BY nombre";
		}
		if (RBDerivados.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE derivado= 1 " + filtro + "ORDER BY nombre";
		}
		if (RBValorizados.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE valorizado= 1 " + filtro + "ORDER BY nombre";
		}
		if (RBRestringidos.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE excluido> 0 " + filtro + "ORDER BY nombre";
		}
		if (RBDesglosables.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE desglosable= 1 " + filtro + "ORDER BY nombre";
		}
		if (RBComunicables.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE comunicable> 0 " + filtro + "ORDER BY nombre";
		}
		if (RBNoCom.Checked)
		{
			cmdText = "SELECT * FROM examenesdefL WHERE comunicable= 0 " + filtro + "ORDER BY nombre";
		}
		if (RBComponentes.Checked)
		{
			string text2 = "(codigo= '" + TBCodigoS.Text + "'";
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT texto1 FROM examenesdetL WHERE codigo= '" + TBCodigoS.Text + "' AND (tipo= 'Prestación' OR tipo= 'Característica' OR tipo= 'Antibiótico' OR tipo= 'Bacteria') AND num1= '1'", oleDbConnection2);
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						text2 = text2 + " OR codigo= '" + oleDbDataReader["texto1"].ToString() + "'";
					}
				}
			}
			text2 += ") ";
			cmdText = "SELECT * FROM examenesdefL WHERE " + text2 + filtro + "ORDER BY nombre";
		}
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
			if (oleDbDataReader2.HasRows)
			{
				while (oleDbDataReader2.Read())
				{
					switch (oleDbDataReader2["tipo"].ToString())
					{
					case "P":
						DGVExamenes.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), "Prestación", oleDbDataReader2["generico"].ToString(), oleDbDataReader2["parametros"].ToString(), oleDbDataReader2["elementos"].ToString());
						break;
					case "C":
						DGVExamenes.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), "Característica", oleDbDataReader2["generico"].ToString(), oleDbDataReader2["parametros"].ToString(), oleDbDataReader2["elementos"].ToString());
						break;
					case "I":
						DGVExamenes.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), "Insumo", oleDbDataReader2["generico"].ToString(), oleDbDataReader2["parametros"].ToString(), oleDbDataReader2["elementos"].ToString());
						break;
					case "A":
						DGVExamenes.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), "Antibiótico", oleDbDataReader2["generico"].ToString(), oleDbDataReader2["parametros"].ToString(), oleDbDataReader2["elementos"].ToString());
						break;
					case "R":
						DGVExamenes.Rows.Add(oleDbDataReader2["codigo"].ToString(), oleDbDataReader2["nombre"].ToString(), "Comentario", oleDbDataReader2["generico"].ToString(), oleDbDataReader2["parametros"].ToString(), oleDbDataReader2["elementos"].ToString());
						break;
					}
				}
				DGVExamenes.CurrentCell = DGVExamenes.Rows[0].Cells[0];
				if (RBCodigo.Checked)
				{
					LeerExamen(Conversions.ToString(DGVExamenes.Rows[0].Cells[0].Value), edicion: false);
				}
			}
		}
		LRegistros.Text = DGVExamenes.Rows.Count.ToString();
	}

	private void LeerExamen(string codigo, bool edicion)
	{
		checked
		{
			try
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (!oleDbDataReader.HasRows)
					{
						return;
					}
					oleDbDataReader.Read();
					string text = oleDbDataReader["tipo"].ToString();
					if (Operators.CompareString(text, "P", TextCompare: false) == 0)
					{
						TBTipo.Text = "Prestación";
						CBTipo.Text = TBTipo.Text;
					}
					if (Operators.CompareString(text, "C", TextCompare: false) == 0)
					{
						TBTipo.Text = "Característica";
						CBTipo.Text = TBTipo.Text;
					}
					if (Operators.CompareString(text, "I", TextCompare: false) == 0)
					{
						TBTipo.Text = "Insumo";
						CBTipo.Text = TBTipo.Text;
					}
					if (Operators.CompareString(text, "A", TextCompare: false) == 0)
					{
						TBTipo.Text = "Antibiótico";
						CBTipo.Text = TBTipo.Text;
					}
					if (Operators.CompareString(text, "R", TextCompare: false) == 0)
					{
						TBTipo.Text = "Comentario";
						CBTipo.Text = TBTipo.Text;
					}
					MostrarExamen(text, edicion);
					TBReplicas.Text = oleDbDataReader["replicas"].ToString();
					TBCodigo.Text = oleDbDataReader["codigo"].ToString();
					TBNombre.Text = oleDbDataReader["nombre"].ToString();
					TBLetra.Text = oleDbDataReader["letra"].ToString();
					TBSigla.Text = oleDbDataReader["sigla"].ToString();
					if (Conversions.ToInteger(oleDbDataReader["urgente"]) == 1)
					{
						CHUrgente.Checked = true;
					}
					else
					{
						CHUrgente.Checked = false;
					}
					TBCompacto.Text = oleDbDataReader["compacto"].ToString();
					TBGenerico.Text = oleDbDataReader["generico"].ToString();
					TBSeccion.Text = Class4.NombreDe("seccion", oleDbDataReader["seccion"].ToString());
					CBSeccion.Text = TBSeccion.Text;
					TBSubSeccion.Text = Class4.NombreDe("subseccion", oleDbDataReader["subseccion"].ToString());
					CBSubSeccion.Text = TBSubSeccion.Text;
					TBSeleccion.Text = Class4.NombreDe("G", oleDbDataReader["seleccion"].ToString());
					CBSeleccion.Text = TBSeleccion.Text;
					TBCategoria.Text = NombreDe(oleDbDataReader["categoria"].ToString());
					CBCategoria.Text = TBCategoria.Text;
					TBAdjunto.Text = NombrePoIDe(oleDbDataReader["adjunto"].ToString());
					CBAdjunto.Text = TBAdjunto.Text;
					if (Conversions.ToInteger(oleDbDataReader["costoadj"]) == 0)
					{
						CHC.Checked = true;
					}
					else
					{
						CHC.Checked = false;
					}
					TBElementos.Text = oleDbDataReader["elementos"].ToString();
					TBParametros.Text = oleDbDataReader["parametros"].ToString();
					TBMuestra.Text = Class4.NombreDe("muestra", oleDbDataReader["muestra"].ToString());
					CBMuestra.Text = TBMuestra.Text;
					CBPieP.Text = "";
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 1)
					{
						RBUnicoA.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 2)
					{
						RBSeccionA.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 3)
					{
						RBCualquieraA.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 4)
					{
						RBExtendidoA.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 5)
					{
						RBPieP.Checked = true;
						CBPieP.Text = "1F";
					}
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 6)
					{
						RBPieP.Checked = true;
						CBPieP.Text = "2F";
					}
					if (Conversions.ToInteger(oleDbDataReader["informe"]) == 0)
					{
						RBUnicoA.Checked = false;
						RBSeccionA.Checked = false;
						RBCualquieraA.Checked = false;
						RBExtendidoA.Checked = false;
						RBPieP.Checked = false;
					}
					CBSubGrupo.Text = Class4.NombreDe("SG", oleDbDataReader["subgrupo"].ToString());
					if (Conversions.ToInteger(oleDbDataReader["estructura"]) == 1)
					{
						CHEst.Checked = true;
					}
					else
					{
						CHEst.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["planilla"]) == 0)
					{
						CHCat.Checked = false;
					}
					else
					{
						CHCat.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["entrega"]) < 0)
					{
						TBEntrega.Text = Conversions.ToString(-Conversions.ToInteger(oleDbDataReader["entrega"]));
						CHEnt.Checked = true;
					}
					else
					{
						TBEntrega.Text = Conversions.ToString(Conversions.ToInteger(oleDbDataReader["entrega"]));
						CHEnt.Checked = false;
					}
					TBPlazo.Text = oleDbDataReader["plazo"].ToString();
					TBRango.Text = oleDbDataReader["rango"].ToString();
					if (Conversions.ToInteger(oleDbDataReader["aviso"]) < 0)
					{
						TBAviso.Text = Conversions.ToString(-Conversions.ToInteger(oleDbDataReader["aviso"]));
						CHAbs.Checked = true;
					}
					else
					{
						TBAviso.Text = Conversions.ToString(Conversions.ToInteger(oleDbDataReader["aviso"]));
						CHAbs.Checked = false;
					}
					TBFactor.Text = oleDbDataReader["factor"].ToString();
					TBCupos.Text = oleDbDataReader["cupos"].ToString();
					TBIndic.Text = oleDbDataReader["indicaciones"].ToString();
					if (Conversions.ToInteger(oleDbDataReader["prioridad"]) == 0)
					{
						TBPrior.Text = "";
					}
					else
					{
						TBPrior.Text = oleDbDataReader["prioridad"].ToString();
					}
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 1)
					{
						CHHabilitado.Checked = true;
					}
					else
					{
						CHHabilitado.Checked = false;
					}
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["externalizable"])))
					{
						if (Conversions.ToInteger(oleDbDataReader["externalizable"]) == 1)
						{
							CHDerivable.Checked = true;
						}
						else
						{
							CHDerivable.Checked = false;
						}
					}
					else
					{
						CHDerivable.Checked = false;
					}
					TBAsociado1.Text = oleDbDataReader["asociado1"].ToString();
					TBAsociado2.Text = oleDbDataReader["asociado2"].ToString();
					if (Conversions.ToInteger(oleDbDataReader["valorizado"]) == 1)
					{
						CHValorizable.Checked = true;
					}
					else
					{
						CHValorizable.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidosel"]) == 1)
					{
						CHRestSel.Checked = true;
					}
					else
					{
						CHRestSel.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidores"]) == 1)
					{
						CHRestRes.Checked = true;
					}
					else
					{
						CHRestRes.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoimp"]) == 1)
					{
						CHRestImp.Checked = true;
					}
					else
					{
						CHRestImp.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoest"]) == 1)
					{
						CHRestEst.Checked = true;
					}
					else
					{
						CHRestEst.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 0)
					{
						CHRestWeb.Checked = false;
						CHRestWeb2.Checked = false;
						CHRestCor.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 1)
					{
						CHRestWeb.Checked = true;
						CHRestWeb2.Checked = false;
						CHRestCor.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 2)
					{
						CHRestWeb.Checked = false;
						CHRestWeb2.Checked = true;
						CHRestCor.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 3)
					{
						CHRestWeb.Checked = true;
						CHRestWeb2.Checked = true;
						CHRestCor.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 4)
					{
						CHRestWeb.Checked = false;
						CHRestWeb2.Checked = false;
						CHRestCor.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 5)
					{
						CHRestWeb.Checked = true;
						CHRestWeb2.Checked = false;
						CHRestCor.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 6)
					{
						CHRestWeb.Checked = false;
						CHRestWeb2.Checked = true;
						CHRestCor.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["restringidoweb"]) == 7)
					{
						CHRestWeb.Checked = true;
						CHRestWeb2.Checked = true;
						CHRestCor.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["desglosable"]) == 1)
					{
						CHDesglosable.Checked = true;
					}
					else
					{
						CHDesglosable.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["desglosable"]) == 2)
					{
						CHDesg2.Checked = true;
					}
					else
					{
						CHDesg2.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["repetible"]) == 1)
					{
						CHRepetible.Checked = true;
					}
					else
					{
						CHRepetible.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["repetible"]) == 2)
					{
						CHRep2.Checked = true;
					}
					else
					{
						CHRep2.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["repetible"]) == 2)
					{
						CHRepetible.Checked = true;
					}
					if (Conversions.ToInteger(oleDbDataReader["controlable"]) == 1)
					{
						CHControlable.Checked = true;
					}
					else
					{
						CHControlable.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["recepcionable"]) == 1)
					{
						CHRecepcionable.Checked = true;
					}
					else
					{
						CHRecepcionable.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["desvalidable"]) == 1)
					{
						CHDesvalidable.Checked = true;
					}
					else
					{
						CHDesvalidable.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["integral"]) == 1)
					{
						CHSoloVal.Checked = true;
					}
					else
					{
						CHSoloVal.Checked = false;
					}
					if (Conversions.ToInteger(oleDbDataReader["comunicable"]) == 0)
					{
						CHComunicable.Checked = false;
						CBGrupo.Text = "";
					}
					else
					{
						CHComunicable.Checked = true;
						if (Operators.CompareString(oleDbDataReader["comunicable"].ToString(), "1", TextCompare: false) == 0)
						{
							CBGrupo.Text = "Hematología";
						}
						if (Operators.CompareString(oleDbDataReader["comunicable"].ToString(), "2", TextCompare: false) == 0)
						{
							CBGrupo.Text = "Química";
						}
						if (Operators.CompareString(oleDbDataReader["comunicable"].ToString(), "3", TextCompare: false) == 0)
						{
							CBGrupo.Text = "Hormonas";
						}
						if (Operators.CompareString(oleDbDataReader["comunicable"].ToString(), "9", TextCompare: false) == 0)
						{
							CBGrupo.Text = "Orina";
						}
					}
					CHAfb.Checked = false;
					DGVInstancias.Rows.Clear();
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM instanciasdetL WHERE examen= '" + TBCodigo.Text + "' ORDER BY instancia", oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
						if (oleDbDataReader2.HasRows)
						{
							while (oleDbDataReader2.Read())
							{
								string text2 = "";
								OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
								OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM instanciasdefL WHERE instancia= " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["instancia"])), oleDbConnection3);
								using (oleDbConnection3)
								{
									oleDbConnection3.Open();
									OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
									if (oleDbDataReader3.HasRows)
									{
										oleDbDataReader3.Read();
										text2 = oleDbDataReader3["analizador"].ToString();
										if (Conversions.ToInteger(oleDbDataReader3["numero"]) > 1)
										{
											text2 = text2 + "[" + oleDbDataReader3["numero"].ToString() + "]";
										}
									}
								}
								string[] array = oleDbDataReader2["posicion"].ToString().Split(';');
								string text3 = array[0];
								string text4 = "";
								if (Information.UBound(array) > 1)
								{
									text4 = array[1];
								}
								bool flag = Conversions.ToInteger(oleDbDataReader2["habilitado"]) == 1;
								bool flag2 = Conversions.ToInteger(oleDbDataReader2["validable"]) == 1;
								DGVInstancias.Rows.Add(text2, oleDbDataReader2["idtec"].ToString(), oleDbDataReader2["carga"].ToString(), oleDbDataReader2["resultado"].ToString(), text3, text4, oleDbDataReader2["formato"].ToString(), flag2, flag);
							}
						}
					}
					DGVEstadistica.Rows.Clear();
					if (Operators.CompareString(oleDbDataReader["estadistica"].ToString(), "", TextCompare: false) == 0)
					{
						return;
					}
					string[] array2 = oleDbDataReader["estadistica"].ToString().Split(';');
					int num = Information.UBound(array2);
					int num2 = 0;
					while (true)
					{
						int num3 = num2;
						int num4 = num;
						if (num3 > num4)
						{
							break;
						}
						int num5 = ((!Versioned.IsNumeric(array2[num2])) ? 1 : Conversions.ToInteger(array2[num2]));
						DGVEstadistica.Rows.Add(num5, Class4.NombreDe("P", array2[num2 + 1], "compacto"), "+", "-");
						num2 += 2;
					}
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al leer Examen!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void MostrarExamen(string tipo, bool edicion)
	{
		if (Operators.CompareString(tipo, "Prestación", TextCompare: false) == 0)
		{
			tipo = "P";
		}
		if (Operators.CompareString(tipo, "Característica", TextCompare: false) == 0)
		{
			tipo = "C";
		}
		if (Operators.CompareString(tipo, "Insumo", TextCompare: false) == 0)
		{
			tipo = "I";
		}
		if (Operators.CompareString(tipo, "Antibiótico", TextCompare: false) == 0)
		{
			tipo = "A";
		}
		if (Operators.CompareString(tipo, "Comentario", TextCompare: false) == 0)
		{
			tipo = "R";
		}
		TBCodigo.Visible = true;
		TBNombre.Visible = true;
		TBLetra.Visible = true;
		TBSigla.Visible = true;
		CHUrgente.Visible = true;
		TBCompacto.Visible = true;
		TBAsociado1.Visible = true;
		TBAsociado2.Visible = true;
		switch (tipo)
		{
		case "P":
			LGener.Visible = true;
			LSec.Visible = true;
			LSubSec.Visible = true;
			LCateg.Visible = true;
			LAdjunto.Visible = true;
			LMuestra.Visible = true;
			TBGenerico.Visible = true;
			if (edicion)
			{
				TBSeccion.Visible = false;
			}
			else
			{
				TBSeccion.Visible = true;
			}
			if (edicion)
			{
				CBSeccion.Visible = true;
			}
			else
			{
				CBSeccion.Visible = false;
			}
			if (edicion)
			{
				TBSubSeccion.Visible = false;
			}
			else
			{
				TBSubSeccion.Visible = true;
			}
			if (edicion)
			{
				CBSubSeccion.Visible = true;
			}
			else
			{
				CBSubSeccion.Visible = false;
			}
			if (edicion)
			{
				TBCategoria.Visible = false;
			}
			else
			{
				TBCategoria.Visible = true;
			}
			if (edicion)
			{
				CBCategoria.Visible = true;
			}
			else
			{
				CBCategoria.Visible = false;
			}
			if (edicion)
			{
				TBAdjunto.Visible = false;
			}
			else
			{
				TBAdjunto.Visible = true;
			}
			if (edicion)
			{
				CBAdjunto.Visible = true;
			}
			else
			{
				CBAdjunto.Visible = false;
			}
			if (edicion)
			{
				CBSeleccion.Visible = true;
			}
			else
			{
				CBSeleccion.Visible = false;
			}
			CHC.Visible = true;
			if (edicion)
			{
				TBMuestra.Visible = false;
			}
			else
			{
				TBMuestra.Visible = true;
			}
			if (edicion)
			{
				CBMuestra.Visible = true;
			}
			else
			{
				CBMuestra.Visible = false;
			}
			GBEP.Visible = true;
			GBInforme.Visible = true;
			GBVarios.Visible = true;
			BInforme.Visible = true;
			BPlanilla.Visible = true;
			BIngreso.Visible = true;
			CHHabilitado.Visible = true;
			CHDerivable.Visible = true;
			CHValorizable.Visible = true;
			CHRestSel.Visible = true;
			CHRestRes.Visible = true;
			CHRestWeb.Visible = true;
			CHRestWeb2.Visible = true;
			CHRestCor.Visible = true;
			CHRestImp.Visible = true;
			CHRestEst.Visible = true;
			CHDesglosable.Visible = true;
			CHDesg2.Visible = true;
			CHComunicable.Visible = true;
			CBGrupo.Visible = true;
			CHRepetible.Visible = true;
			CHRep2.Visible = true;
			CHControlable.Visible = true;
			CHRecepcionable.Visible = true;
			CHDesvalidable.Visible = true;
			CHSoloVal.Visible = true;
			DGVInstancias.Visible = true;
			break;
		case "C":
			LReplicas.Visible = false;
			TBReplicas.Visible = false;
			LGener.Visible = false;
			TBGenerico.Visible = false;
			LSec.Visible = true;
			if (edicion)
			{
				TBSeccion.Visible = false;
			}
			else
			{
				TBSeccion.Visible = true;
			}
			if (edicion)
			{
				CBSeccion.Visible = true;
			}
			else
			{
				CBSeccion.Visible = false;
			}
			if (edicion)
			{
				TBCategoria.Visible = false;
			}
			else
			{
				TBCategoria.Visible = true;
			}
			if (edicion)
			{
				CBCategoria.Visible = true;
			}
			else
			{
				CBCategoria.Visible = false;
			}
			if (edicion)
			{
				CBSeleccion.Visible = true;
			}
			else
			{
				CBSeleccion.Visible = false;
			}
			LSubSec.Visible = false;
			TBSubSeccion.Visible = false;
			CBSubSeccion.Visible = false;
			LAdjunto.Visible = false;
			TBAdjunto.Visible = false;
			CBAdjunto.Visible = false;
			CHC.Visible = false;
			LMuestra.Visible = false;
			TBMuestra.Visible = false;
			CBMuestra.Visible = false;
			GBEP.Visible = false;
			GBInforme.Visible = false;
			GBVarios.Visible = false;
			BInforme.Visible = false;
			BPlanilla.Visible = false;
			BIngreso.Visible = false;
			CHHabilitado.Visible = false;
			CHRestSel.Visible = false;
			CHRestRes.Visible = false;
			CHDerivable.Visible = false;
			CHValorizable.Visible = false;
			CHRestWeb.Visible = false;
			CHRestWeb2.Visible = false;
			CHRestCor.Visible = false;
			CHRestImp.Visible = false;
			CHRestEst.Visible = false;
			CHDesglosable.Visible = false;
			CHDesg2.Visible = false;
			CHComunicable.Visible = true;
			CBGrupo.Visible = true;
			CHRepetible.Visible = false;
			CHRep2.Visible = false;
			CHControlable.Visible = true;
			CHRecepcionable.Visible = false;
			CHDesvalidable.Visible = false;
			CHSoloVal.Visible = false;
			DGVInstancias.Visible = true;
			break;
		case "I":
			LGener.Visible = false;
			TBGenerico.Visible = false;
			LSec.Visible = false;
			TBSeccion.Visible = false;
			CBSeccion.Visible = false;
			LSubSec.Visible = false;
			TBSubSeccion.Visible = false;
			CBSubSeccion.Visible = false;
			LSeleccion.Visible = false;
			TBSeleccion.Visible = false;
			CBSeleccion.Visible = false;
			LAdjunto.Visible = false;
			TBAdjunto.Visible = false;
			CBAdjunto.Visible = false;
			CHC.Visible = false;
			LMuestra.Visible = false;
			TBMuestra.Visible = false;
			CBMuestra.Visible = false;
			GBEP.Visible = false;
			GBInforme.Visible = false;
			GBVarios.Visible = false;
			BInforme.Visible = false;
			BPlanilla.Visible = false;
			BIngreso.Visible = false;
			CHHabilitado.Visible = true;
			CHDerivable.Visible = false;
			CHValorizable.Visible = true;
			CHRestSel.Visible = false;
			CHRestRes.Visible = false;
			CHRestWeb.Visible = false;
			CHRestWeb2.Visible = false;
			CHRestCor.Visible = false;
			CHRestImp.Visible = false;
			CHRestEst.Visible = false;
			CHDesglosable.Visible = false;
			CHDesg2.Visible = true;
			CHComunicable.Visible = false;
			CBGrupo.Visible = false;
			CHRepetible.Visible = true;
			CHRep2.Visible = true;
			CHControlable.Visible = false;
			CHRecepcionable.Visible = false;
			CHDesvalidable.Visible = false;
			CHSoloVal.Visible = false;
			DGVInstancias.Visible = false;
			break;
		case "A":
			LReplicas.Visible = false;
			TBReplicas.Visible = false;
			LGener.Visible = true;
			LSec.Visible = true;
			LCateg.Visible = false;
			TBGenerico.Visible = true;
			if (edicion)
			{
				TBSeccion.Visible = false;
			}
			else
			{
				TBSeccion.Visible = true;
			}
			if (edicion)
			{
				CBSeccion.Visible = true;
			}
			else
			{
				CBSeccion.Visible = false;
			}
			if (edicion)
			{
				CBSeleccion.Visible = true;
			}
			else
			{
				CBSeleccion.Visible = false;
			}
			LSubSec.Visible = false;
			TBSubSeccion.Visible = false;
			CBSubSeccion.Visible = false;
			LCateg.Visible = false;
			TBCategoria.Visible = false;
			CBCategoria.Visible = false;
			LAdjunto.Visible = false;
			TBAdjunto.Visible = false;
			CBAdjunto.Visible = false;
			CHC.Visible = false;
			LMuestra.Visible = false;
			TBMuestra.Visible = false;
			CBMuestra.Visible = false;
			GBEP.Visible = false;
			GBInforme.Visible = false;
			GBVarios.Visible = false;
			BInforme.Visible = true;
			BPlanilla.Visible = false;
			BIngreso.Visible = false;
			CHHabilitado.Visible = false;
			CHDerivable.Visible = false;
			CHValorizable.Visible = false;
			CHRestSel.Visible = false;
			CHRestRes.Visible = false;
			CHRestWeb.Visible = false;
			CHRestWeb2.Visible = false;
			CHRestCor.Visible = false;
			CHRestImp.Visible = false;
			CHRestEst.Visible = false;
			CHDesglosable.Visible = false;
			CHDesg2.Visible = false;
			CHComunicable.Visible = false;
			CBGrupo.Visible = false;
			CHRepetible.Visible = false;
			CHRep2.Visible = false;
			CHControlable.Visible = false;
			CHRecepcionable.Visible = false;
			CHDesvalidable.Visible = false;
			CHSoloVal.Visible = false;
			DGVInstancias.Visible = false;
			break;
		case "R":
			LReplicas.Visible = false;
			TBReplicas.Visible = false;
			LGener.Visible = false;
			LSec.Visible = true;
			LCateg.Visible = false;
			TBGenerico.Visible = false;
			if (edicion)
			{
				TBSeccion.Visible = false;
			}
			else
			{
				TBSeccion.Visible = true;
			}
			if (edicion)
			{
				CBSeccion.Visible = true;
			}
			else
			{
				CBSeccion.Visible = false;
			}
			LSubSec.Visible = false;
			TBSubSeccion.Visible = false;
			CBSubSeccion.Visible = false;
			LSeleccion.Visible = false;
			TBSeleccion.Visible = false;
			CBSeleccion.Visible = false;
			LCateg.Visible = false;
			TBCategoria.Visible = false;
			CBCategoria.Visible = false;
			LAdjunto.Visible = false;
			TBAdjunto.Visible = false;
			CBAdjunto.Visible = false;
			CHC.Visible = false;
			LMuestra.Visible = false;
			TBMuestra.Visible = false;
			CBMuestra.Visible = false;
			GBEP.Visible = true;
			GBInforme.Visible = true;
			GBVarios.Visible = false;
			BInforme.Visible = true;
			BPlanilla.Visible = false;
			BIngreso.Visible = false;
			CHHabilitado.Visible = true;
			CHRestRes.Visible = false;
			CHDerivable.Visible = false;
			CHValorizable.Visible = false;
			CHRestWeb.Visible = false;
			CHRestCor.Visible = false;
			CHRestImp.Visible = false;
			CHRestEst.Visible = false;
			CHDesglosable.Visible = false;
			CHDesg2.Visible = true;
			CHComunicable.Visible = false;
			CBGrupo.Visible = false;
			CHRepetible.Visible = true;
			CHRep2.Visible = true;
			CHControlable.Visible = false;
			CHRecepcionable.Visible = false;
			CHDesvalidable.Visible = false;
			CHSoloVal.Visible = false;
			DGVInstancias.Visible = false;
			break;
		}
	}

	private void InHabilitarTextos()
	{
		TBTipo.Visible = true;
		CBTipo.Visible = false;
		TBReplicas.ReadOnly = true;
		TBCodigo.ReadOnly = true;
		TBNombre.ReadOnly = true;
		TBLetra.ReadOnly = true;
		TBSigla.ReadOnly = true;
		TBCompacto.ReadOnly = true;
		TBGenerico.ReadOnly = true;
		TBAsociado1.ReadOnly = true;
		TBAsociado2.ReadOnly = true;
		TBSeleccion.Visible = true;
		CBSeleccion.Visible = false;
		TBSeccion.Visible = true;
		CBSeccion.Visible = false;
		TBSubSeccion.Visible = true;
		CBSubSeccion.Visible = false;
		TBCategoria.Visible = true;
		CBCategoria.Visible = false;
		TBAdjunto.Visible = true;
		CBAdjunto.Visible = false;
		TBMuestra.Visible = true;
		CBMuestra.Visible = false;
		CHHabilitado.Enabled = false;
		CHDerivable.Enabled = false;
		CHValorizable.Enabled = false;
		CHRestSel.Enabled = false;
		CHRestRes.Enabled = false;
		CHRestWeb.Enabled = false;
		CHRestWeb2.Enabled = false;
		CHRestCor.Enabled = false;
		CHRestImp.Enabled = false;
		CHRestEst.Enabled = false;
		CHDesglosable.Enabled = false;
		CHDesg2.Enabled = false;
		CHRepetible.Enabled = false;
		CHRep2.Enabled = false;
		CHControlable.Enabled = false;
		CHRecepcionable.Enabled = false;
		CHDesvalidable.Enabled = false;
		CHSoloVal.Enabled = false;
		CHComunicable.Enabled = false;
		CHC.Enabled = false;
		CHUrgente.Enabled = false;
		CBGrupo.Enabled = false;
		TBEntrega.ReadOnly = true;
		TBPlazo.ReadOnly = true;
		TBRango.ReadOnly = true;
		TBAviso.ReadOnly = true;
		CHAbs.Enabled = false;
		CHEnt.Enabled = false;
		CHCat.Enabled = false;
		TBFactor.ReadOnly = true;
		TBCupos.ReadOnly = true;
		TBIndic.ReadOnly = true;
		TBPrior.ReadOnly = true;
		GBInforme.Enabled = false;
		DGVEstadistica.ReadOnly = true;
		BCero.Enabled = false;
		DGVExamenes.Enabled = true;
		GBSeleccion.Enabled = true;
	}

	private void HabilitarTextos()
	{
		TBTipo.Visible = false;
		CBTipo.Visible = true;
		TBReplicas.ReadOnly = false;
		TBCodigo.ReadOnly = false;
		TBNombre.ReadOnly = false;
		TBLetra.ReadOnly = false;
		TBSigla.ReadOnly = false;
		TBCompacto.ReadOnly = false;
		TBGenerico.ReadOnly = false;
		TBAsociado1.ReadOnly = false;
		TBAsociado2.ReadOnly = false;
		if (TBSeleccion.Visible)
		{
			TBSeleccion.Visible = false;
			if (LSeleccion.Visible)
			{
				CBSeleccion.Visible = true;
			}
		}
		if (TBSeccion.Visible)
		{
			TBSeccion.Visible = false;
			if (LSec.Visible)
			{
				CBSeccion.Visible = true;
			}
		}
		if (TBSubSeccion.Visible)
		{
			TBSubSeccion.Visible = false;
			if (LSubSec.Visible)
			{
				CBSubSeccion.Visible = true;
			}
		}
		if (TBCategoria.Visible)
		{
			TBCategoria.Visible = false;
			if (LCateg.Visible)
			{
				CBCategoria.Visible = true;
			}
		}
		if (TBMuestra.Visible)
		{
			TBMuestra.Visible = false;
			if (LMuestra.Visible)
			{
				CBMuestra.Visible = true;
			}
		}
		if (TBAdjunto.Visible)
		{
			TBAdjunto.Visible = false;
			CBAdjunto.Visible = true;
		}
		CHHabilitado.Enabled = true;
		CHDerivable.Enabled = true;
		CHValorizable.Enabled = true;
		CHRestSel.Enabled = true;
		CHRestRes.Enabled = true;
		CHRestWeb.Enabled = true;
		CHRestWeb2.Enabled = true;
		CHRestCor.Enabled = true;
		CHRestImp.Enabled = true;
		CHRestEst.Enabled = true;
		CHDesglosable.Enabled = true;
		CHDesg2.Enabled = true;
		CHRepetible.Enabled = true;
		CHRep2.Enabled = true;
		CHControlable.Enabled = true;
		CHRecepcionable.Enabled = true;
		CHDesvalidable.Enabled = true;
		CHSoloVal.Enabled = true;
		CHComunicable.Enabled = true;
		CHC.Enabled = true;
		CHUrgente.Enabled = true;
		CBGrupo.Enabled = true;
		TBEntrega.ReadOnly = false;
		TBPlazo.ReadOnly = false;
		TBRango.ReadOnly = false;
		TBAviso.ReadOnly = false;
		CHAbs.Enabled = true;
		CHEnt.Enabled = true;
		CHCat.Enabled = true;
		TBFactor.ReadOnly = false;
		TBCupos.ReadOnly = false;
		TBIndic.ReadOnly = false;
		TBPrior.ReadOnly = false;
		GBInforme.Enabled = true;
		DGVEstadistica.ReadOnly = false;
		BCero.Enabled = true;
		DGVExamenes.Enabled = false;
		GBSeleccion.Enabled = false;
	}

	private void LimpiarTextos()
	{
		TBTipo.Text = "";
		CBTipo.Text = "";
		TBReplicas.Text = "";
		TBCodigo.Text = "";
		TBNombre.Text = "";
		TBLetra.Text = "";
		TBSigla.Text = "";
		CHUrgente.Checked = false;
		TBCompacto.Text = "";
		TBGenerico.Text = "";
		TBAsociado1.Text = "";
		TBAsociado2.Text = "";
		TBSeleccion.Text = "";
		CBSeleccion.Text = "";
		TBSeccion.Text = "";
		CBSeccion.Text = "";
		TBSubSeccion.Text = "";
		CBSubSeccion.Text = "";
		TBCategoria.Text = "";
		CBCategoria.Text = "";
		TBAdjunto.Text = "";
		CBAdjunto.Text = "";
		CHC.Checked = false;
		TBElementos.Text = "";
		TBParametros.Text = "";
		TBMuestra.Text = "";
		CBMuestra.Text = "";
		CHHabilitado.Checked = false;
		CHDerivable.Checked = false;
		CHValorizable.Checked = false;
		CHRestSel.Checked = false;
		CHRestRes.Checked = false;
		CHRestWeb.Checked = false;
		CHRestWeb2.Checked = false;
		CHRestCor.Checked = false;
		CHRestImp.Checked = false;
		CHRestEst.Checked = false;
		CHDesglosable.Checked = false;
		CHDesg2.Checked = false;
		CHRepetible.Checked = false;
		CHRep2.Checked = false;
		CHControlable.Checked = false;
		CHRecepcionable.Checked = false;
		CHDesvalidable.Checked = false;
		CHSoloVal.Checked = false;
		CHComunicable.Checked = false;
		RBUnicoA.Checked = false;
		RBExtendidoA.Checked = false;
		RBSeccionA.Checked = false;
		RBCualquieraA.Checked = false;
		RBPieP.Checked = false;
		CBPieP.Text = "";
		CBSubGrupo.Text = "";
		CBGrupo.Text = "";
		TBEntrega.Text = "";
		TBPlazo.Text = "";
		TBRango.Text = "";
		TBAviso.Text = "";
		CHAbs.Checked = false;
		CHEnt.Checked = false;
		CHCat.Checked = false;
		TBFactor.Text = "";
		TBCupos.Text = "";
		TBIndic.Text = "";
		TBPrior.Text = "";
		CBPieP.Text = "";
		CHAfb.Checked = false;
		CHEst.Checked = false;
	}

	private void DesHabilitarBotones()
	{
		BCrear.Visible = false;
		BModificar.Visible = false;
		BEliminar.Visible = false;
		BListar.Visible = false;
		CHT.Visible = false;
		CHL.Visible = false;
		CHL2.Visible = false;
		BImportar.Visible = false;
		BExportar.Visible = false;
		BEnviar.Visible = false;
		BRecopilar.Visible = false;
		BCopiarDef.Visible = false;
		if (nuevo)
		{
			BPegarDef.Visible = true;
		}
		BPrioridades.Visible = false;
		BPreasignar.Visible = false;
		BAsignar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
		BAplicar.Enabled = false;
		BIngreso.Enabled = false;
		BPlanilla.Enabled = false;
		BInforme.Enabled = false;
		if (nuevo)
		{
			CHAfb.Visible = true;
		}
		else if (DGVExamenes.Rows.Count > 0 && Operators.ConditionalCompareObjectEqual(DGVExamenes.Rows[DGVExamenes.CurrentRow.Index].Cells[4].Value, 0, TextCompare: false))
		{
			CHAfb.Visible = true;
		}
	}

	private void DesHabilitarBotonesPre()
	{
		BCrear.Visible = false;
		BModificar.Visible = false;
		BEliminar.Visible = false;
		BListar.Visible = false;
		BImportar.Visible = false;
		BExportar.Visible = false;
		BEnviar.Visible = false;
		BRecopilar.Visible = false;
		BCopiarDef.Visible = false;
		BPrioridades.Visible = false;
		BPreasignar.Text = "Volver";
		BAsignar.Visible = false;
		BAplicar.Enabled = false;
		BIngreso.Enabled = false;
		BPlanilla.Enabled = false;
		BInforme.Enabled = false;
	}

	private void HabilitarBotones()
	{
		BCrear.Visible = true;
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BListar.Visible = true;
		CHT.Visible = true;
		CHL.Visible = true;
		CHL2.Visible = true;
		BImportar.Visible = true;
		BExportar.Visible = true;
		BEnviar.Visible = true;
		BRecopilar.Visible = true;
		BCopiarDef.Visible = true;
		BPegarDef.Visible = false;
		BPrioridades.Visible = true;
		BPreasignar.Visible = true;
		BAsignar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		BAplicar.Enabled = true;
		BIngreso.Enabled = true;
		BPlanilla.Enabled = true;
		BInforme.Enabled = true;
		CHAfb.Visible = false;
	}

	private void HabilitarBotonesPre()
	{
		BCrear.Visible = true;
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BListar.Visible = true;
		BImportar.Visible = true;
		BExportar.Visible = true;
		BEnviar.Visible = true;
		BRecopilar.Visible = true;
		BCopiarDef.Visible = true;
		BPegarDef.Visible = false;
		BPrioridades.Visible = true;
		BPreasignar.Text = "PreAsignar";
		BAsignar.Visible = true;
		BAplicar.Enabled = true;
		BIngreso.Enabled = true;
		BPlanilla.Enabled = true;
		BInforme.Enabled = true;
	}

	public bool BuscarCodigo(string tabla, string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT codigo FROM " + tabla + " WHERE codigo= '" + codigo + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool BuscarNombre(string tabla, string codigo, string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT nombre FROM " + tabla + " WHERE nombre= '" + nombre + "' AND codigo<> '" + codigo + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public bool BuscarCompacto(string tabla, string codigo, string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT compacto FROM " + tabla + " WHERE compacto= '" + nombre + "' AND codigo<> '" + codigo + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public string CodigoDe(string texto)
	{
		//Discarded unreachable code: IL_00d3
		return Strings.Mid(texto, 1, 2);
	}

	public string NombreDe(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT * FROM elementosdetL WHERE numero= 4 AND codigo= '" + codigo + "'";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["codigo"].ToString() + ": " + oleDbDataReader["nombre"].ToString() + "/" + oleDbDataReader["compacto"].ToString();
				return result;
			}
		}
		return result;
	}

	public string CodigoPoIDe(string nombre)
	{
		if (Operators.CompareString(nombre, "", TextCompare: false) == 0)
		{
			return string.Empty;
		}
		string cmdText = "SELECT codigo FROM examenesdefL WHERE compacto= '" + nombre + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["codigo"].ToString();
			}
			return string.Empty;
		}
	}

	public string NombrePoIDe(string codigo)
	{
		string cmdText = "SELECT compacto FROM examenesdefL WHERE codigo= '" + codigo + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["compacto"].ToString();
			}
			return string.Empty;
		}
	}

	public string AsociadoDe(string codigo)
	{
		string cmdText = "SELECT asociado1 FROM examenesdefL WHERE codigo= '" + codigo + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["asociado1"].ToString();
			}
			return string.Empty;
		}
	}

	public int SgtePrioridad()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = "SELECT prioridad FROM examenesdefL ORDER BY prioridad DESC";
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = checked(Conversions.ToInteger(oleDbDataReader["prioridad"]) + 1);
				return result;
			}
		}
		return result;
	}

	public string CategoriaDe(string codigo)
	{
		string cmdText = "SELECT categoria FROM examenesdefL WHERE codigo= '" + codigo + "'";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["categoria"].ToString();
			}
			return string.Empty;
		}
	}

	public string BuscarCodigo(string texto)
	{
		string text = "";
		bool flag = false;
		int length = texto.Length;
		int num = 1;
		while (true)
		{
			int num2 = num;
			int num3 = length;
			if (num2 > num3)
			{
				break;
			}
			if (Operators.CompareString(Strings.Mid(texto, num, 1), "}", TextCompare: false) == 0)
			{
				flag = false;
				break;
			}
			if (flag)
			{
				text += Strings.Mid(texto, num, 1);
			}
			if (Operators.CompareString(Strings.Mid(texto, num, 1), "{", TextCompare: false) == 0)
			{
				flag = true;
			}
			num = checked(num + 1);
		}
		return text;
	}

	private void Timer_Tick(object sender, EventArgs e)
	{
		string right = TSSLFecha.Text;
		TSSLFecha.Text = Strings.Format(DateAndTime.Now.Day, "00") + "." + Strings.Format(DateAndTime.Now.Month, "00") + "." + Strings.Format(DateAndTime.Now.Year, "0000");
		string text = TSSLHora.Text;
		checked
		{
			int num = Conversions.ToInteger(Strings.Mid(text, text.Length - 1, 2));
			int num2 = Conversions.ToInteger(Strings.Mid(text, text.Length - 4, 2));
			int num3 = Conversions.ToInteger(Strings.Mid(text, 1, text.Length - 6));
			num++;
			if (num == 60)
			{
				num = 0;
				num2++;
			}
			if (num2 == 24)
			{
				num2 = 0;
				num3++;
			}
			TSSLHora.Text = num3 + ":" + num2.ToString("00") + ":" + num.ToString("00");
			if (Visible && ((Operators.CompareString(TSSLFecha.Text, right, TextCompare: false) != 0) | Class4.CierrePara(TSSLEstacion.Text, Conversions.ToInteger(MyProject.Forms.Menu00_Base.LSesion.Text))))
			{
				Class4.CerrarSesion();
				Hide();
				MyProject.Forms.Menu00_Base.LEstado.Text = "N";
				MyProject.Forms.Menu00_Base.Show();
			}
		}
	}

	private void TSMICierre_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión Usuario " + TSSLUsuario.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			Class4.CerrarSesion();
			Hide();
			MyProject.Forms.Menu00_Base.LEstado.Text = "N";
			MyProject.Forms.Menu00_Base.Show();
		}
	}

	private void TSMISalida_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Cerrar Sesión y Salir del Sistema?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			ProjectData.EndApp();
		}
	}

	private void TSMICitaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu11_Citaciones.Show();
		Hide();
	}

	private void TSMICotizaciones_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu12_Cotizaciones.Show();
		Hide();
	}

	private void TSMIToma_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu21_TomadeMuestras.Show();
		Hide();
	}

	private void TSMIRecepcion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu22_Recepcion.Show();
		Hide();
	}

	private void TSMIAtencion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu23_Atencion.Show();
		Hide();
	}

	private void TSMITransferencias_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu31_Transferencias.Show();
		Hide();
	}

	private void TSMIRespaldos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu32_Respaldos.Show();
		Hide();
	}

	private void TSMIIntercambios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu33_Intercambios.Show();
		Hide();
	}

	private void TSMIGeneral_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu41_EstadisticaGeneral.Show();
		Hide();
	}

	private void TSMIEspecifica_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu42_EstadisticaEspecifica.Show();
		Hide();
	}

	private void TSMIValorizada_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu43_EstadisticaValorizada.Show();
		Hide();
	}

	private void TSMICalidad_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu44_ControldeCalidad.Show();
		Hide();
	}

	private void TSMIGlobal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu51_ParametrizacionSistema.Show();
		Hide();
	}

	private void TSMILocal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu52_ParametrizacionLocal.Show();
		Hide();
	}

	private void TSMIFormatosInf_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu54_FormatoInformes.Show();
		Hide();
	}

	private void TSMIPlanillas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu55_FormatoPlanillas.Show();
		Hide();
	}

	private void TSMIListados_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu56_FormatoListados.Show();
		Hide();
	}

	private void TSMIRecibos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu58_FormatoComprobantes.Show();
		Hide();
	}

	private void TSMIEtiquetas_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu57_FormatoEtiquetas.Show();
		Hide();
	}

	private void TSMIBasicos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu61_DefinicionesBasicas.Show();
		Hide();
	}

	private void TSMIAdicionales_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu62_DefinicionesAdicionales.Show();
		Hide();
	}

	private void TSMIComplementarios_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu65_DefinicionesComplementarias.Show();
		Hide();
	}

	private void TSMIConstituyentes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu63_DefinicionesConstituyentes.Show();
		Hide();
	}

	private void TSMICostos_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu64_DefinicionesdeCostos.Show();
		Hide();
	}

	private void TSMIUsuarios_Click_1(object sender, EventArgs e)
	{
		MyProject.Forms.Menu66_Usuarios.Show();
		Hide();
	}

	private void TSMIPacientes_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu67_Pacientes.Show();
		Hide();
	}

	private void TSMIPrestacionesDef_Click(object sender, EventArgs e)
	{
	}

	private void TSMIPrestacionesVal_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu72_PrestacionesValorizacion.Show();
		Hide();
	}

	private void TSMIConfiguracion_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu81_ConexionEquipos.Show();
		Hide();
	}

	private void TSMIRegistro_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu82_ComunicacionEquipos.Show();
		Hide();
	}

	private void TSMIAyuda_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Menu91_Ayuda.Show();
		Hide();
	}

	private void TSMIRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}

	private void BMenuP_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.Menu00_Base.Show();
	}

	private void BRefresco_Click(object sender, EventArgs e)
	{
		Refrescar();
	}
}
