using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace Nobel;

[DesignerGenerated]
public class Menu54_FormatoInformes : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("GBInformes")]
	private GroupBox _GBInformes;

	[AccessedThroughProperty("PanelId")]
	private Panel _PanelId;

	[AccessedThroughProperty("Button05")]
	private Button _Button05;

	[AccessedThroughProperty("Button03")]
	private Button _Button03;

	[AccessedThroughProperty("Button04")]
	private Button _Button04;

	[AccessedThroughProperty("Button02")]
	private Button _Button02;

	[AccessedThroughProperty("Button01")]
	private Button _Button01;

	[AccessedThroughProperty("Button00")]
	private Button _Button00;

	[AccessedThroughProperty("LPropiedadesI")]
	private Label _LPropiedadesI;

	[AccessedThroughProperty("PIdB")]
	private Panel _PIdB;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("CBTamanoBId")]
	private ComboBox _CBTamanoBId;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("CBFuenteBId")]
	private ComboBox _CBFuenteBId;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BModificarI")]
	private Button _BModificarI;

	[AccessedThroughProperty("BCancelarI")]
	private Button _BCancelarI;

	[AccessedThroughProperty("BAceptarI")]
	private Button _BAceptarI;

	[AccessedThroughProperty("TBXBId")]
	private TextBox _TBXBId;

	[AccessedThroughProperty("CBTipoBId")]
	private ComboBox _CBTipoBId;

	[AccessedThroughProperty("GroupBox1")]
	private GroupBox _GroupBox1;

	[AccessedThroughProperty("BCancelarE")]
	private Button _BCancelarE;

	[AccessedThroughProperty("BModificarE")]
	private Button _BModificarE;

	[AccessedThroughProperty("BAceptarE")]
	private Button _BAceptarE;

	[AccessedThroughProperty("LPropiedadesE")]
	private Label _LPropiedadesE;

	[AccessedThroughProperty("PanelEnc")]
	private Panel _PanelEnc;

	[AccessedThroughProperty("Button14")]
	private Button _Button14;

	[AccessedThroughProperty("Button12")]
	private Button _Button12;

	[AccessedThroughProperty("Button13")]
	private Button _Button13;

	[AccessedThroughProperty("Button11")]
	private Button _Button11;

	[AccessedThroughProperty("Button10")]
	private Button _Button10;

	[AccessedThroughProperty("GroupBox2")]
	private GroupBox _GroupBox2;

	[AccessedThroughProperty("BCancelarP")]
	private Button _BCancelarP;

	[AccessedThroughProperty("BModificarP")]
	private Button _BModificarP;

	[AccessedThroughProperty("BAceptarP")]
	private Button _BAceptarP;

	[AccessedThroughProperty("LPropiedadesP")]
	private Label _LPropiedadesP;

	[AccessedThroughProperty("PanelPie")]
	private Panel _PanelPie;

	[AccessedThroughProperty("Button30")]
	private Button _Button30;

	[AccessedThroughProperty("Button35")]
	private Button _Button35;

	[AccessedThroughProperty("Button33")]
	private Button _Button33;

	[AccessedThroughProperty("Button34")]
	private Button _Button34;

	[AccessedThroughProperty("Button32")]
	private Button _Button32;

	[AccessedThroughProperty("Button31")]
	private Button _Button31;

	[AccessedThroughProperty("TBContenidoBId")]
	private TextBox _TBContenidoBId;

	[AccessedThroughProperty("CHVisibleBId")]
	private CheckBox _CHVisibleBId;

	[AccessedThroughProperty("CHCentradoBId")]
	private CheckBox _CHCentradoBId;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("TBYBId")]
	private TextBox _TBYBId;

	[AccessedThroughProperty("CBXBId")]
	private ComboBox _CBXBId;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("CBYBId")]
	private ComboBox _CBYBId;

	[AccessedThroughProperty("chkSin")]
	private CheckBox _chkSin;

	[AccessedThroughProperty("CHSubrayadoBId")]
	private CheckBox _CHSubrayadoBId;

	[AccessedThroughProperty("PIdI")]
	private Panel _PIdI;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("CBYI")]
	private ComboBox _CBYI;

	[AccessedThroughProperty("CBXI")]
	private ComboBox _CBXI;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("TBYI")]
	private TextBox _TBYI;

	[AccessedThroughProperty("CHVisibleI")]
	private CheckBox _CHVisibleI;

	[AccessedThroughProperty("TBNombreI")]
	private TextBox _TBNombreI;

	[AccessedThroughProperty("TBXI")]
	private TextBox _TBXI;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("BRutaI")]
	private Button _BRutaI;

	[AccessedThroughProperty("TBUbicacionI")]
	private TextBox _TBUbicacionI;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("CBTamI")]
	private ComboBox _CBTamI;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Button36")]
	private Button _Button36;

	[AccessedThroughProperty("Button25")]
	private Button _Button25;

	[AccessedThroughProperty("Button24")]
	private Button _Button24;

	[AccessedThroughProperty("Button23")]
	private Button _Button23;

	[AccessedThroughProperty("Button22")]
	private Button _Button22;

	[AccessedThroughProperty("Button21")]
	private Button _Button21;

	[AccessedThroughProperty("Button20")]
	private Button _Button20;

	[AccessedThroughProperty("Button19")]
	private Button _Button19;

	[AccessedThroughProperty("Button18")]
	private Button _Button18;

	[AccessedThroughProperty("Button17")]
	private Button _Button17;

	[AccessedThroughProperty("Button16")]
	private Button _Button16;

	[AccessedThroughProperty("Button15")]
	private Button _Button15;

	[AccessedThroughProperty("PEncB")]
	private Panel _PEncB;

	[AccessedThroughProperty("CHSubrayadoBEnc")]
	private CheckBox _CHSubrayadoBEnc;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("CBYBEnc")]
	private ComboBox _CBYBEnc;

	[AccessedThroughProperty("CBXBEnc")]
	private ComboBox _CBXBEnc;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("TBYBEnc")]
	private TextBox _TBYBEnc;

	[AccessedThroughProperty("CHVisibleBEnc")]
	private CheckBox _CHVisibleBEnc;

	[AccessedThroughProperty("TBContenidoBEnc")]
	private TextBox _TBContenidoBEnc;

	[AccessedThroughProperty("TBXBEnc")]
	private TextBox _TBXBEnc;

	[AccessedThroughProperty("CBTipoBEnc")]
	private ComboBox _CBTipoBEnc;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("CBTamanoBEnc")]
	private ComboBox _CBTamanoBEnc;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("CBFuenteBEnc")]
	private ComboBox _CBFuenteBEnc;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("PEncR")]
	private Panel _PEncR;

	[AccessedThroughProperty("CHSubrayadoREncA")]
	private CheckBox _CHSubrayadoREncA;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("CBYREnc")]
	private ComboBox _CBYREnc;

	[AccessedThroughProperty("CBXREnc")]
	private ComboBox _CBXREnc;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("TBYREnc")]
	private TextBox _TBYREnc;

	[AccessedThroughProperty("CHVisibleREncA")]
	private CheckBox _CHVisibleREncA;

	[AccessedThroughProperty("TBContenidoREnc")]
	private TextBox _TBContenidoREnc;

	[AccessedThroughProperty("TBXREnc")]
	private TextBox _TBXREnc;

	[AccessedThroughProperty("CBTipoREncA")]
	private ComboBox _CBTipoREncA;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("CBTamanoREncA")]
	private ComboBox _CBTamanoREncA;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("CBFuenteREncA")]
	private ComboBox _CBFuenteREncA;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("CHSubrayadoREncB")]
	private CheckBox _CHSubrayadoREncB;

	[AccessedThroughProperty("CHVisibleREncB")]
	private CheckBox _CHVisibleREncB;

	[AccessedThroughProperty("CBTipoREncB")]
	private ComboBox _CBTipoREncB;

	[AccessedThroughProperty("CBTamanoREncB")]
	private ComboBox _CBTamanoREncB;

	[AccessedThroughProperty("Label48")]
	private Label _Label48;

	[AccessedThroughProperty("CBFuenteREncB")]
	private ComboBox _CBFuenteREncB;

	[AccessedThroughProperty("Label49")]
	private Label _Label49;

	[AccessedThroughProperty("CBOrigen")]
	private ComboBox _CBOrigen;

	[AccessedThroughProperty("PPieB")]
	private Panel _PPieB;

	[AccessedThroughProperty("CHSubrayadoBPie")]
	private CheckBox _CHSubrayadoBPie;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("CBYBPie")]
	private ComboBox _CBYBPie;

	[AccessedThroughProperty("CBXBPie")]
	private ComboBox _CBXBPie;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBYBPie")]
	private TextBox _TBYBPie;

	[AccessedThroughProperty("CHVisibleBPie")]
	private CheckBox _CHVisibleBPie;

	[AccessedThroughProperty("CHCentradoBPie")]
	private CheckBox _CHCentradoBPie;

	[AccessedThroughProperty("TBContenidoBPie")]
	private TextBox _TBContenidoBPie;

	[AccessedThroughProperty("TBXBPie")]
	private TextBox _TBXBPie;

	[AccessedThroughProperty("CBTipoBPie")]
	private ComboBox _CBTipoBPie;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("CBTamanoBPie")]
	private ComboBox _CBTamanoBPie;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("CBFuenteBPie")]
	private ComboBox _CBFuenteBPie;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("PPieI")]
	private Panel _PPieI;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("CBTamP")]
	private ComboBox _CBTamP;

	[AccessedThroughProperty("Label54")]
	private Label _Label54;

	[AccessedThroughProperty("TBUbicacionP")]
	private TextBox _TBUbicacionP;

	[AccessedThroughProperty("BRutaP")]
	private Button _BRutaP;

	[AccessedThroughProperty("Label55")]
	private Label _Label55;

	[AccessedThroughProperty("CBYP")]
	private ComboBox _CBYP;

	[AccessedThroughProperty("CBXP")]
	private ComboBox _CBXP;

	[AccessedThroughProperty("Label56")]
	private Label _Label56;

	[AccessedThroughProperty("Label57")]
	private Label _Label57;

	[AccessedThroughProperty("TBYP")]
	private TextBox _TBYP;

	[AccessedThroughProperty("CHVisibleP")]
	private CheckBox _CHVisibleP;

	[AccessedThroughProperty("TBNombreP")]
	private TextBox _TBNombreP;

	[AccessedThroughProperty("TBXP")]
	private TextBox _TBXP;

	[AccessedThroughProperty("Label58")]
	private Label _Label58;

	[AccessedThroughProperty("Label59")]
	private Label _Label59;

	[AccessedThroughProperty("Label60")]
	private Label _Label60;

	[AccessedThroughProperty("Label61")]
	private Label _Label61;

	[AccessedThroughProperty("Label62")]
	private Label _Label62;

	[AccessedThroughProperty("Label77")]
	private Label _Label77;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("GBFormato")]
	private GroupBox _GBFormato;

	[AccessedThroughProperty("CHNoVisiblesI")]
	private CheckBox _CHNoVisiblesI;

	[AccessedThroughProperty("CHNoVisiblesE")]
	private CheckBox _CHNoVisiblesE;

	[AccessedThroughProperty("CHNoVisiblesP")]
	private CheckBox _CHNoVisiblesP;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BSelec")]
	private Button _BSelec;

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

	[AccessedThroughProperty("TSMIIntercambios")]
	private ToolStripMenuItem _TSMIIntercambios;

	[AccessedThroughProperty("CBSepX")]
	private ComboBox _CBSepX;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("FolderBrowserDialog")]
	private FolderBrowserDialog _FolderBrowserDialog;

	[AccessedThroughProperty("Button40")]
	private Button _Button40;

	[AccessedThroughProperty("Button39")]
	private Button _Button39;

	[AccessedThroughProperty("Button38")]
	private Button _Button38;

	[AccessedThroughProperty("Button37")]
	private Button _Button37;

	[AccessedThroughProperty("TSMIEspecifica")]
	private ToolStripMenuItem _TSMIEspecifica;

	[AccessedThroughProperty("TBElementoP")]
	private TextBox _TBElementoP;

	[AccessedThroughProperty("Button09")]
	private Button _Button09;

	[AccessedThroughProperty("Button08")]
	private Button _Button08;

	[AccessedThroughProperty("Button07")]
	private Button _Button07;

	[AccessedThroughProperty("Button06")]
	private Button _Button06;

	[AccessedThroughProperty("GroupBox3")]
	private GroupBox _GroupBox3;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("TSMIConfiguracion")]
	private ToolStripMenuItem _TSMIConfiguracion;

	[AccessedThroughProperty("TSMIRegistro")]
	private ToolStripMenuItem _TSMIRegistro;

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

	[AccessedThroughProperty("BPegar")]
	private Button _BPegar;

	[AccessedThroughProperty("BCopiar")]
	private Button _BCopiar;

	[AccessedThroughProperty("BMenuP")]
	private Button _BMenuP;

	[AccessedThroughProperty("TSMIComplementarios")]
	private ToolStripMenuItem _TSMIComplementarios;

	[AccessedThroughProperty("TSMIListados")]
	private ToolStripMenuItem _TSMIListados;

	[AccessedThroughProperty("BBorrarI")]
	private Button _BBorrarI;

	[AccessedThroughProperty("BBorrarP")]
	private Button _BBorrarP;

	[AccessedThroughProperty("TBElementoI")]
	private TextBox _TBElementoI;

	[AccessedThroughProperty("CHPrefPI")]
	private CheckBox _CHPrefPI;

	[AccessedThroughProperty("CHPrefPD")]
	private CheckBox _CHPrefPD;

	[AccessedThroughProperty("PIdL")]
	private Panel _PIdL;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("CBYLId")]
	private ComboBox _CBYLId;

	[AccessedThroughProperty("CBXLId")]
	private ComboBox _CBXLId;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("TBYLId")]
	private TextBox _TBYLId;

	[AccessedThroughProperty("CHVisibleLId")]
	private CheckBox _CHVisibleLId;

	[AccessedThroughProperty("TBAnchoIdL")]
	private TextBox _TBAnchoIdL;

	[AccessedThroughProperty("TBXLId")]
	private TextBox _TBXLId;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("ComboBox4")]
	private ComboBox _ComboBox4;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label63")]
	private Label _Label63;

	[AccessedThroughProperty("ComboBox5")]
	private ComboBox _ComboBox5;

	[AccessedThroughProperty("Label64")]
	private Label _Label64;

	[AccessedThroughProperty("Label66")]
	private Label _Label66;

	[AccessedThroughProperty("TBAltoIdL")]
	private TextBox _TBAltoIdL;

	[AccessedThroughProperty("Label65")]
	private Label _Label65;

	[AccessedThroughProperty("PEncL")]
	private Panel _PEncL;

	[AccessedThroughProperty("Label67")]
	private Label _Label67;

	[AccessedThroughProperty("TBAltoLEnc")]
	private TextBox _TBAltoLEnc;

	[AccessedThroughProperty("Label68")]
	private Label _Label68;

	[AccessedThroughProperty("Label69")]
	private Label _Label69;

	[AccessedThroughProperty("CBYLEnc")]
	private ComboBox _CBYLEnc;

	[AccessedThroughProperty("CBXLEnc")]
	private ComboBox _CBXLEnc;

	[AccessedThroughProperty("Label70")]
	private Label _Label70;

	[AccessedThroughProperty("Label71")]
	private Label _Label71;

	[AccessedThroughProperty("TBYLEnc")]
	private TextBox _TBYLEnc;

	[AccessedThroughProperty("CHVisibleLEnc")]
	private CheckBox _CHVisibleLEnc;

	[AccessedThroughProperty("TBAnchoLEnc")]
	private TextBox _TBAnchoLEnc;

	[AccessedThroughProperty("TBXLEnc")]
	private TextBox _TBXLEnc;

	[AccessedThroughProperty("Label72")]
	private Label _Label72;

	[AccessedThroughProperty("Label73")]
	private Label _Label73;

	[AccessedThroughProperty("ComboBox3")]
	private ComboBox _ComboBox3;

	[AccessedThroughProperty("Label74")]
	private Label _Label74;

	[AccessedThroughProperty("Label75")]
	private Label _Label75;

	[AccessedThroughProperty("ComboBox6")]
	private ComboBox _ComboBox6;

	[AccessedThroughProperty("Label76")]
	private Label _Label76;

	[AccessedThroughProperty("Button26")]
	private Button _Button26;

	[AccessedThroughProperty("Button29")]
	private Button _Button29;

	[AccessedThroughProperty("Button28")]
	private Button _Button28;

	[AccessedThroughProperty("Button27")]
	private Button _Button27;

	[AccessedThroughProperty("TBMaxREncB")]
	private TextBox _TBMaxREncB;

	[AccessedThroughProperty("BRecopilar")]
	private Button _BRecopilar;

	[AccessedThroughProperty("BMostrarI")]
	private Button _BMostrarI;

	[AccessedThroughProperty("BMostrarE")]
	private Button _BMostrarE;

	[AccessedThroughProperty("BMostrarP")]
	private Button _BMostrarP;

	private const int pasoXB = 110;

	private const int pasoYB = 19;

	private string servidorlab;

	private string perfil;

	private int conjunto;

	private int elemento;

	private int maximo;

	private bool admin;

	private bool soporte;

	private int[] iposicionx;

	private int[] iposiciony;

	private int[] iajustex;

	private int[] iajustey;

	private byte[] isepx;

	private string[] icars;

	private string[] itipoele;

	private string[] inombre;

	private string[] icontenido;

	private string[] ifuente;

	private string[] itipo;

	private int[] itamano;

	private byte[] isubrayado;

	private string[] ifuentec;

	private string[] itipoc;

	private int[] itamanoc;

	private byte[] isubrayadoc;

	private byte[] icentrado;

	private byte[] ivisible;

	private int[] iancho;

	private string[] igrosor;

	private string[] iorien;

	private string[] iubicacion;

	private Color colorelemento;

	internal virtual GroupBox GBInformes
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBInformes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBInformes = value;
		}
	}

	internal virtual Panel PanelId
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PanelId != null)
			{
				_PanelId.DragOver -= PanelId_DragOver;
				_PanelId.DragEnter -= Panel1_DragEnter;
			}
			_PanelId = value;
			if (_PanelId != null)
			{
				_PanelId.DragOver += PanelId_DragOver;
				_PanelId.DragEnter += Panel1_DragEnter;
			}
		}
	}

	internal virtual Button Button05
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button05;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button05 != null)
			{
				_Button05.MouseDown -= Buttons_MouseDown;
			}
			_Button05 = value;
			if (_Button05 != null)
			{
				_Button05.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button03
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button03;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button03 != null)
			{
				_Button03.MouseDown -= Buttons_MouseDown;
			}
			_Button03 = value;
			if (_Button03 != null)
			{
				_Button03.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button04
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button04;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button04 != null)
			{
				_Button04.MouseDown -= Buttons_MouseDown;
			}
			_Button04 = value;
			if (_Button04 != null)
			{
				_Button04.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button02
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button02;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button02 != null)
			{
				_Button02.MouseDown -= Buttons_MouseDown;
			}
			_Button02 = value;
			if (_Button02 != null)
			{
				_Button02.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button01
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button01;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button01 != null)
			{
				_Button01.MouseDown -= Buttons_MouseDown;
			}
			_Button01 = value;
			if (_Button01 != null)
			{
				_Button01.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button00
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button00;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button00 != null)
			{
				_Button00.MouseDown -= Buttons_MouseDown;
			}
			_Button00 = value;
			if (_Button00 != null)
			{
				_Button00.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Label LPropiedadesI
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedadesI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedadesI = value;
		}
	}

	internal virtual Panel PIdB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PIdB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PIdB = value;
		}
	}

	internal virtual Label Label4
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

	internal virtual Label Label1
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

	internal virtual ComboBox CBTamanoBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoBId != null)
			{
				_CBTamanoBId.SelectedIndexChanged -= CBTamanoBId_SelectedIndexChanged;
			}
			_CBTamanoBId = value;
			if (_CBTamanoBId != null)
			{
				_CBTamanoBId.SelectedIndexChanged += CBTamanoBId_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label7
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

	internal virtual Label Label6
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

	internal virtual ComboBox CBFuenteBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteBId != null)
			{
				_CBFuenteBId.SelectedIndexChanged -= CBFuenteBId_SelectedIndexChanged;
			}
			_CBFuenteBId = value;
			if (_CBFuenteBId != null)
			{
				_CBFuenteBId.SelectedIndexChanged += CBFuenteBId_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label3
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

	internal virtual Button BModificarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarI != null)
			{
				_BModificarI.Click -= BModificarI_Click;
			}
			_BModificarI = value;
			if (_BModificarI != null)
			{
				_BModificarI.Click += BModificarI_Click;
			}
		}
	}

	internal virtual Button BCancelarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarI != null)
			{
				_BCancelarI.Click -= BCancelarI_Click;
			}
			_BCancelarI = value;
			if (_BCancelarI != null)
			{
				_BCancelarI.Click += BCancelarI_Click;
			}
		}
	}

	internal virtual Button BAceptarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarI != null)
			{
				_BAceptarI.Click -= BAceptarI_Click;
			}
			_BAceptarI = value;
			if (_BAceptarI != null)
			{
				_BAceptarI.Click += BAceptarI_Click;
			}
		}
	}

	internal virtual TextBox TBXBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXBId = value;
		}
	}

	internal virtual ComboBox CBTipoBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoBId != null)
			{
				_CBTipoBId.SelectedIndexChanged -= CBTipoBId_SelectedIndexChanged;
			}
			_CBTipoBId = value;
			if (_CBTipoBId != null)
			{
				_CBTipoBId.SelectedIndexChanged += CBTipoBId_SelectedIndexChanged;
			}
		}
	}

	internal virtual GroupBox GroupBox1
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

	internal virtual Button BCancelarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarE != null)
			{
				_BCancelarE.Click -= BCancelarE_Click;
			}
			_BCancelarE = value;
			if (_BCancelarE != null)
			{
				_BCancelarE.Click += BCancelarE_Click;
			}
		}
	}

	internal virtual Button BModificarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarE != null)
			{
				_BModificarE.Click -= BModificarE_Click;
			}
			_BModificarE = value;
			if (_BModificarE != null)
			{
				_BModificarE.Click += BModificarE_Click;
			}
		}
	}

	internal virtual Button BAceptarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarE != null)
			{
				_BAceptarE.Click -= BAceptarE_Click;
			}
			_BAceptarE = value;
			if (_BAceptarE != null)
			{
				_BAceptarE.Click += BAceptarE_Click;
			}
		}
	}

	internal virtual Label LPropiedadesE
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedadesE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedadesE = value;
		}
	}

	internal virtual Panel PanelEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PanelEnc != null)
			{
				_PanelEnc.DragOver -= PanelEnc_DragOver;
				_PanelEnc.DragEnter -= Panel1_DragEnter;
			}
			_PanelEnc = value;
			if (_PanelEnc != null)
			{
				_PanelEnc.DragOver += PanelEnc_DragOver;
				_PanelEnc.DragEnter += Panel1_DragEnter;
			}
		}
	}

	internal virtual Button Button14
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button14;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button14 != null)
			{
				_Button14.MouseDown -= Buttons_MouseDown;
			}
			_Button14 = value;
			if (_Button14 != null)
			{
				_Button14.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button12
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button12 != null)
			{
				_Button12.MouseDown -= Buttons_MouseDown;
			}
			_Button12 = value;
			if (_Button12 != null)
			{
				_Button12.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button13
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button13;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button13 != null)
			{
				_Button13.MouseDown -= Buttons_MouseDown;
			}
			_Button13 = value;
			if (_Button13 != null)
			{
				_Button13.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button11
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button11 != null)
			{
				_Button11.MouseDown -= Buttons_MouseDown;
			}
			_Button11 = value;
			if (_Button11 != null)
			{
				_Button11.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button10
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button10 != null)
			{
				_Button10.MouseDown -= Buttons_MouseDown;
			}
			_Button10 = value;
			if (_Button10 != null)
			{
				_Button10.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual GroupBox GroupBox2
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

	internal virtual Button BCancelarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCancelarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCancelarP != null)
			{
				_BCancelarP.Click -= BCancelarP_Click;
			}
			_BCancelarP = value;
			if (_BCancelarP != null)
			{
				_BCancelarP.Click += BCancelarP_Click;
			}
		}
	}

	internal virtual Button BModificarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BModificarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BModificarP != null)
			{
				_BModificarP.Click -= BModificarP_Click;
			}
			_BModificarP = value;
			if (_BModificarP != null)
			{
				_BModificarP.Click += BModificarP_Click;
			}
		}
	}

	internal virtual Button BAceptarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAceptarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAceptarP != null)
			{
				_BAceptarP.Click -= BAceptarP_Click;
			}
			_BAceptarP = value;
			if (_BAceptarP != null)
			{
				_BAceptarP.Click += BAceptarP_Click;
			}
		}
	}

	internal virtual Label LPropiedadesP
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedadesP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedadesP = value;
		}
	}

	internal virtual Panel PanelPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _PanelPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PanelPie != null)
			{
				_PanelPie.DragOver -= PanelPie_DragOver;
				_PanelPie.DragEnter -= Panel1_DragEnter;
			}
			_PanelPie = value;
			if (_PanelPie != null)
			{
				_PanelPie.DragOver += PanelPie_DragOver;
				_PanelPie.DragEnter += Panel1_DragEnter;
			}
		}
	}

	internal virtual Button Button30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button30 != null)
			{
				_Button30.MouseDown -= Buttons_MouseDown;
			}
			_Button30 = value;
			if (_Button30 != null)
			{
				_Button30.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button35 != null)
			{
				_Button35.MouseDown -= Buttons_MouseDown;
			}
			_Button35 = value;
			if (_Button35 != null)
			{
				_Button35.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button33 != null)
			{
				_Button33.MouseDown -= Buttons_MouseDown;
			}
			_Button33 = value;
			if (_Button33 != null)
			{
				_Button33.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button34 != null)
			{
				_Button34.MouseDown -= Buttons_MouseDown;
			}
			_Button34 = value;
			if (_Button34 != null)
			{
				_Button34.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button32 != null)
			{
				_Button32.MouseDown -= Buttons_MouseDown;
			}
			_Button32 = value;
			if (_Button32 != null)
			{
				_Button32.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button31 != null)
			{
				_Button31.MouseDown -= Buttons_MouseDown;
			}
			_Button31 = value;
			if (_Button31 != null)
			{
				_Button31.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual TextBox TBContenidoBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoBId != null)
			{
				_TBContenidoBId.TextChanged -= TBContenidoBId_TextChanged;
			}
			_TBContenidoBId = value;
			if (_TBContenidoBId != null)
			{
				_TBContenidoBId.TextChanged += TBContenidoBId_TextChanged;
			}
		}
	}

	internal virtual CheckBox CHVisibleBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleBId != null)
			{
				_CHVisibleBId.CheckedChanged -= CHVisibleBId_CheckedChanged;
			}
			_CHVisibleBId = value;
			if (_CHVisibleBId != null)
			{
				_CHVisibleBId.CheckedChanged += CHVisibleBId_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHCentradoBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentradoBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCentradoBId != null)
			{
				_CHCentradoBId.CheckedChanged -= CHCentradoBId_CheckedChanged;
			}
			_CHCentradoBId = value;
			if (_CHCentradoBId != null)
			{
				_CHCentradoBId.CheckedChanged += CHCentradoBId_CheckedChanged;
			}
		}
	}

	internal virtual Label Label19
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

	internal virtual Label Label18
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

	internal virtual TextBox TBYBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYBId = value;
		}
	}

	internal virtual ComboBox CBXBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXBId != null)
			{
				_CBXBId.SelectedIndexChanged -= CBXBId_SelectedIndexChanged;
			}
			_CBXBId = value;
			if (_CBXBId != null)
			{
				_CBXBId.SelectedIndexChanged += CBXBId_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label20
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

	internal virtual ComboBox CBYBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYBId != null)
			{
				_CBYBId.SelectedIndexChanged -= CBYBId_SelectedIndexChanged;
			}
			_CBYBId = value;
			if (_CBYBId != null)
			{
				_CBYBId.SelectedIndexChanged += CBYBId_SelectedIndexChanged;
			}
		}
	}

	internal virtual CheckBox chkSin
	{
		[DebuggerNonUserCode]
		get
		{
			return _chkSin;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_chkSin != null)
			{
				_chkSin.CheckedChanged -= chkSin_CheckedChanged;
			}
			_chkSin = value;
			if (_chkSin != null)
			{
				_chkSin.CheckedChanged += chkSin_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHSubrayadoBId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoBId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoBId != null)
			{
				_CHSubrayadoBId.CheckedChanged -= CHSubrayadoBId_CheckedChanged;
			}
			_CHSubrayadoBId = value;
			if (_CHSubrayadoBId != null)
			{
				_CHSubrayadoBId.CheckedChanged += CHSubrayadoBId_CheckedChanged;
			}
		}
	}

	internal virtual Panel PIdI
	{
		[DebuggerNonUserCode]
		get
		{
			return _PIdI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PIdI = value;
		}
	}

	internal virtual Label Label24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label24 = value;
		}
	}

	internal virtual ComboBox CBYI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYI != null)
			{
				_CBYI.SelectedIndexChanged -= CBYI_SelectedIndexChanged;
			}
			_CBYI = value;
			if (_CBYI != null)
			{
				_CBYI.SelectedIndexChanged += CBYI_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXI != null)
			{
				_CBXI.SelectedIndexChanged -= CBXI_SelectedIndexChanged;
			}
			_CBXI = value;
			if (_CBXI != null)
			{
				_CBXI.SelectedIndexChanged += CBXI_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label25 = value;
		}
	}

	internal virtual Label Label29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label29 = value;
		}
	}

	internal virtual TextBox TBYI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYI = value;
		}
	}

	internal virtual CheckBox CHVisibleI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleI != null)
			{
				_CHVisibleI.CheckedChanged -= CHVisibleI_CheckedChanged;
			}
			_CHVisibleI = value;
			if (_CHVisibleI != null)
			{
				_CHVisibleI.CheckedChanged += CHVisibleI_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBNombreI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBNombreI != null)
			{
				_TBNombreI.TextChanged -= TBNombreI_TextChanged;
			}
			_TBNombreI = value;
			if (_TBNombreI != null)
			{
				_TBNombreI.TextChanged += TBNombreI_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXI = value;
		}
	}

	internal virtual Label Label30
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label30;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label30 = value;
		}
	}

	internal virtual Label Label31
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label31;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label31 = value;
		}
	}

	internal virtual Label Label32
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label32;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label32 = value;
		}
	}

	internal virtual Label Label33
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label33;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label33 = value;
		}
	}

	internal virtual Label Label34
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label34;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label34 = value;
		}
	}

	internal virtual Button BRutaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaI != null)
			{
				_BRutaI.Click -= BRutaI_Click;
			}
			_BRutaI = value;
			if (_BRutaI != null)
			{
				_BRutaI.Click += BRutaI_Click;
			}
		}
	}

	internal virtual TextBox TBUbicacionI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBUbicacionI != null)
			{
				_TBUbicacionI.TextChanged -= TBUbicacionI_TextChanged;
			}
			_TBUbicacionI = value;
			if (_TBUbicacionI != null)
			{
				_TBUbicacionI.TextChanged += TBUbicacionI_TextChanged;
			}
		}
	}

	internal virtual Label Label36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label36 = value;
		}
	}

	internal virtual ComboBox CBTamI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamI != null)
			{
				_CBTamI.SelectedIndexChanged -= CBTamI_SelectedIndexChanged;
			}
			_CBTamI = value;
			if (_CBTamI != null)
			{
				_CBTamI.SelectedIndexChanged += CBTamI_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label26 = value;
		}
	}

	internal virtual Button Button36
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button36;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button36 != null)
			{
				_Button36.MouseDown -= Buttons_MouseDown;
			}
			_Button36 = value;
			if (_Button36 != null)
			{
				_Button36.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button25
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button25;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button25 != null)
			{
				_Button25.MouseDown -= Buttons_MouseDown;
			}
			_Button25 = value;
			if (_Button25 != null)
			{
				_Button25.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button24
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button24;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button24 != null)
			{
				_Button24.MouseDown -= Buttons_MouseDown;
			}
			_Button24 = value;
			if (_Button24 != null)
			{
				_Button24.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button23 != null)
			{
				_Button23.MouseDown -= Buttons_MouseDown;
			}
			_Button23 = value;
			if (_Button23 != null)
			{
				_Button23.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button22
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button22;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button22 != null)
			{
				_Button22.MouseDown -= Buttons_MouseDown;
			}
			_Button22 = value;
			if (_Button22 != null)
			{
				_Button22.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button21
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button21;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button21 != null)
			{
				_Button21.MouseDown -= Buttons_MouseDown;
			}
			_Button21 = value;
			if (_Button21 != null)
			{
				_Button21.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button20
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button20;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button20 != null)
			{
				_Button20.MouseDown -= Buttons_MouseDown;
			}
			_Button20 = value;
			if (_Button20 != null)
			{
				_Button20.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button19
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button19;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button19 != null)
			{
				_Button19.MouseDown -= Buttons_MouseDown;
			}
			_Button19 = value;
			if (_Button19 != null)
			{
				_Button19.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button18
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button18;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button18 != null)
			{
				_Button18.MouseDown -= Buttons_MouseDown;
			}
			_Button18 = value;
			if (_Button18 != null)
			{
				_Button18.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button17
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button17;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button17 != null)
			{
				_Button17.MouseDown -= Buttons_MouseDown;
			}
			_Button17 = value;
			if (_Button17 != null)
			{
				_Button17.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button16
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button16;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button16 != null)
			{
				_Button16.MouseDown -= Buttons_MouseDown;
			}
			_Button16 = value;
			if (_Button16 != null)
			{
				_Button16.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button15
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button15;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button15 != null)
			{
				_Button15.MouseDown -= Buttons_MouseDown;
			}
			_Button15 = value;
			if (_Button15 != null)
			{
				_Button15.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Panel PEncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEncB = value;
		}
	}

	internal virtual CheckBox CHSubrayadoBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoBEnc != null)
			{
				_CHSubrayadoBEnc.CheckedChanged -= CHSubrayadoBEnc_CheckedChanged;
			}
			_CHSubrayadoBEnc = value;
			if (_CHSubrayadoBEnc != null)
			{
				_CHSubrayadoBEnc.CheckedChanged += CHSubrayadoBEnc_CheckedChanged;
			}
		}
	}

	internal virtual Label Label5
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

	internal virtual ComboBox CBYBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYBEnc != null)
			{
				_CBYBEnc.SelectedIndexChanged -= CBYBEnc_SelectedIndexChanged;
			}
			_CBYBEnc = value;
			if (_CBYBEnc != null)
			{
				_CBYBEnc.SelectedIndexChanged += CBYBEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXBEnc != null)
			{
				_CBXBEnc.SelectedIndexChanged -= CBXBEnc_SelectedIndexChanged;
			}
			_CBXBEnc = value;
			if (_CBXBEnc != null)
			{
				_CBXBEnc.SelectedIndexChanged += CBXBEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label8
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

	internal virtual Label Label9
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

	internal virtual TextBox TBYBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYBEnc = value;
		}
	}

	internal virtual CheckBox CHVisibleBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleBEnc != null)
			{
				_CHVisibleBEnc.CheckedChanged -= CHVisibleBEnc_CheckedChanged;
			}
			_CHVisibleBEnc = value;
			if (_CHVisibleBEnc != null)
			{
				_CHVisibleBEnc.CheckedChanged += CHVisibleBEnc_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoBEnc != null)
			{
				_TBContenidoBEnc.TextChanged -= TBContenidoBEnc_TextChanged;
			}
			_TBContenidoBEnc = value;
			if (_TBContenidoBEnc != null)
			{
				_TBContenidoBEnc.TextChanged += TBContenidoBEnc_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXBEnc = value;
		}
	}

	internal virtual ComboBox CBTipoBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoBEnc != null)
			{
				_CBTipoBEnc.SelectedIndexChanged -= CBTipoBEnc_SelectedIndexChanged;
			}
			_CBTipoBEnc = value;
			if (_CBTipoBEnc != null)
			{
				_CBTipoBEnc.SelectedIndexChanged += CBTipoBEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label10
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

	internal virtual Label Label11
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

	internal virtual ComboBox CBTamanoBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoBEnc != null)
			{
				_CBTamanoBEnc.SelectedIndexChanged -= CBTamanoBEnc_SelectedIndexChanged;
			}
			_CBTamanoBEnc = value;
			if (_CBTamanoBEnc != null)
			{
				_CBTamanoBEnc.SelectedIndexChanged += CBTamanoBEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label37 = value;
		}
	}

	internal virtual Label Label38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label38 = value;
		}
	}

	internal virtual ComboBox CBFuenteBEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteBEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteBEnc != null)
			{
				_CBFuenteBEnc.SelectedIndexChanged -= CBFuenteBEnc_SelectedIndexChanged;
			}
			_CBFuenteBEnc = value;
			if (_CBFuenteBEnc != null)
			{
				_CBFuenteBEnc.SelectedIndexChanged += CBFuenteBEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label39 = value;
		}
	}

	internal virtual Panel PEncR
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEncR;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEncR = value;
		}
	}

	internal virtual CheckBox CHSubrayadoREncA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoREncA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoREncA != null)
			{
				_CHSubrayadoREncA.CheckedChanged -= CHSubrayadoREncA_CheckedChanged;
			}
			_CHSubrayadoREncA = value;
			if (_CHSubrayadoREncA != null)
			{
				_CHSubrayadoREncA.CheckedChanged += CHSubrayadoREncA_CheckedChanged;
			}
		}
	}

	internal virtual Label Label40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label40 = value;
		}
	}

	internal virtual ComboBox CBYREnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYREnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYREnc != null)
			{
				_CBYREnc.SelectedIndexChanged -= CBYREnc_SelectedIndexChanged;
			}
			_CBYREnc = value;
			if (_CBYREnc != null)
			{
				_CBYREnc.SelectedIndexChanged += CBYREnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXREnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXREnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXREnc != null)
			{
				_CBXREnc.SelectedIndexChanged -= CBXREnc_SelectedIndexChanged;
			}
			_CBXREnc = value;
			if (_CBXREnc != null)
			{
				_CBXREnc.SelectedIndexChanged += CBXREnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label41
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label41;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label41 = value;
		}
	}

	internal virtual Label Label42
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label42;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label42 = value;
		}
	}

	internal virtual TextBox TBYREnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYREnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYREnc = value;
		}
	}

	internal virtual CheckBox CHVisibleREncA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleREncA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleREncA != null)
			{
				_CHVisibleREncA.CheckedChanged -= CHVisibleREncA_CheckedChanged;
			}
			_CHVisibleREncA = value;
			if (_CHVisibleREncA != null)
			{
				_CHVisibleREncA.CheckedChanged += CHVisibleREncA_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoREnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoREnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoREnc != null)
			{
				_TBContenidoREnc.TextChanged -= TBContenidoREnc_TextChanged;
			}
			_TBContenidoREnc = value;
			if (_TBContenidoREnc != null)
			{
				_TBContenidoREnc.TextChanged += TBContenidoREnc_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXREnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXREnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXREnc = value;
		}
	}

	internal virtual ComboBox CBTipoREncA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoREncA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoREncA != null)
			{
				_CBTipoREncA.SelectedIndexChanged -= CBTipoREncA_SelectedIndexChanged;
			}
			_CBTipoREncA = value;
			if (_CBTipoREncA != null)
			{
				_CBTipoREncA.SelectedIndexChanged += CBTipoREncA_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label43
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label43;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label43 = value;
		}
	}

	internal virtual Label Label44
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label44;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label44 = value;
		}
	}

	internal virtual ComboBox CBTamanoREncA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoREncA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoREncA != null)
			{
				_CBTamanoREncA.SelectedIndexChanged -= CBTamanoREncA_SelectedIndexChanged;
			}
			_CBTamanoREncA = value;
			if (_CBTamanoREncA != null)
			{
				_CBTamanoREncA.SelectedIndexChanged += CBTamanoREncA_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label45
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label45;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label45 = value;
		}
	}

	internal virtual Label Label46
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label46;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label46 = value;
		}
	}

	internal virtual ComboBox CBFuenteREncA
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteREncA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteREncA != null)
			{
				_CBFuenteREncA.SelectedIndexChanged -= CBFuenteREncA_SelectedIndexChanged;
			}
			_CBFuenteREncA = value;
			if (_CBFuenteREncA != null)
			{
				_CBFuenteREncA.SelectedIndexChanged += CBFuenteREncA_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label47
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label47;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label47 = value;
		}
	}

	internal virtual CheckBox CHSubrayadoREncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoREncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoREncB != null)
			{
				_CHSubrayadoREncB.CheckedChanged -= CHSubrayadoREncB_CheckedChanged;
			}
			_CHSubrayadoREncB = value;
			if (_CHSubrayadoREncB != null)
			{
				_CHSubrayadoREncB.CheckedChanged += CHSubrayadoREncB_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHVisibleREncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleREncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleREncB != null)
			{
				_CHVisibleREncB.CheckedChanged -= CHVisibleREncB_CheckedChanged;
			}
			_CHVisibleREncB = value;
			if (_CHVisibleREncB != null)
			{
				_CHVisibleREncB.CheckedChanged += CHVisibleREncB_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBTipoREncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoREncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoREncB != null)
			{
				_CBTipoREncB.SelectedIndexChanged -= CBTipoREncB_SelectedIndexChanged;
			}
			_CBTipoREncB = value;
			if (_CBTipoREncB != null)
			{
				_CBTipoREncB.SelectedIndexChanged += CBTipoREncB_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBTamanoREncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoREncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoREncB != null)
			{
				_CBTamanoREncB.SelectedIndexChanged -= CBTamanoREncB_SelectedIndexChanged;
			}
			_CBTamanoREncB = value;
			if (_CBTamanoREncB != null)
			{
				_CBTamanoREncB.SelectedIndexChanged += CBTamanoREncB_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label48
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label48;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label48 = value;
		}
	}

	internal virtual ComboBox CBFuenteREncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteREncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteREncB != null)
			{
				_CBFuenteREncB.SelectedIndexChanged -= CBFuenteREncB_SelectedIndexChanged;
			}
			_CBFuenteREncB = value;
			if (_CBFuenteREncB != null)
			{
				_CBFuenteREncB.SelectedIndexChanged += CBFuenteREncB_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label49
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label49;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label49 = value;
		}
	}

	internal virtual ComboBox CBOrigen
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBOrigen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBOrigen != null)
			{
				_CBOrigen.SelectedIndexChanged -= CBOrigen_SelectedIndexChanged;
			}
			_CBOrigen = value;
			if (_CBOrigen != null)
			{
				_CBOrigen.SelectedIndexChanged += CBOrigen_SelectedIndexChanged;
			}
		}
	}

	internal virtual Panel PPieB
	{
		[DebuggerNonUserCode]
		get
		{
			return _PPieB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PPieB = value;
		}
	}

	internal virtual CheckBox CHSubrayadoBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSubrayadoBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSubrayadoBPie != null)
			{
				_CHSubrayadoBPie.CheckedChanged -= CHSubrayadoBPie_CheckedChanged;
			}
			_CHSubrayadoBPie = value;
			if (_CHSubrayadoBPie != null)
			{
				_CHSubrayadoBPie.CheckedChanged += CHSubrayadoBPie_CheckedChanged;
			}
		}
	}

	internal virtual Label Label13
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

	internal virtual ComboBox CBYBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYBPie != null)
			{
				_CBYBPie.SelectedIndexChanged -= CBYBPie_SelectedIndexChanged;
			}
			_CBYBPie = value;
			if (_CBYBPie != null)
			{
				_CBYBPie.SelectedIndexChanged += CBYBPie_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXBPie != null)
			{
				_CBXBPie.SelectedIndexChanged -= CBXBPie_SelectedIndexChanged;
			}
			_CBXBPie = value;
			if (_CBXBPie != null)
			{
				_CBXBPie.SelectedIndexChanged += CBXBPie_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label14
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

	internal virtual Label Label15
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

	internal virtual TextBox TBYBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYBPie = value;
		}
	}

	internal virtual CheckBox CHVisibleBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleBPie != null)
			{
				_CHVisibleBPie.CheckedChanged -= CHVisibleBPie_CheckedChanged;
			}
			_CHVisibleBPie = value;
			if (_CHVisibleBPie != null)
			{
				_CHVisibleBPie.CheckedChanged += CHVisibleBPie_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHCentradoBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentradoBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCentradoBPie != null)
			{
				_CHCentradoBPie.CheckedChanged -= CHCentradoBPie_CheckedChanged;
			}
			_CHCentradoBPie = value;
			if (_CHCentradoBPie != null)
			{
				_CHCentradoBPie.CheckedChanged += CHCentradoBPie_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBContenidoBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBContenidoBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBContenidoBPie != null)
			{
				_TBContenidoBPie.TextChanged -= TBContenidoBPie_TextChanged;
			}
			_TBContenidoBPie = value;
			if (_TBContenidoBPie != null)
			{
				_TBContenidoBPie.TextChanged += TBContenidoBPie_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXBPie = value;
		}
	}

	internal virtual ComboBox CBTipoBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoBPie != null)
			{
				_CBTipoBPie.SelectedIndexChanged -= CBTipoBPie_SelectedIndexChanged;
			}
			_CBTipoBPie = value;
			if (_CBTipoBPie != null)
			{
				_CBTipoBPie.SelectedIndexChanged += CBTipoBPie_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label16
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

	internal virtual Label Label17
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

	internal virtual ComboBox CBTamanoBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoBPie != null)
			{
				_CBTamanoBPie.SelectedIndexChanged -= CBTamanoBPie_SelectedIndexChanged;
			}
			_CBTamanoBPie = value;
			if (_CBTamanoBPie != null)
			{
				_CBTamanoBPie.SelectedIndexChanged += CBTamanoBPie_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label50
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label50;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label50 = value;
		}
	}

	internal virtual Label Label51
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label51;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label51 = value;
		}
	}

	internal virtual ComboBox CBFuenteBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteBPie != null)
			{
				_CBFuenteBPie.SelectedIndexChanged -= CBFuenteBPie_SelectedIndexChanged;
			}
			_CBFuenteBPie = value;
			if (_CBFuenteBPie != null)
			{
				_CBFuenteBPie.SelectedIndexChanged += CBFuenteBPie_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label52
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label52;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label52 = value;
		}
	}

	internal virtual Panel PPieI
	{
		[DebuggerNonUserCode]
		get
		{
			return _PPieI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PPieI = value;
		}
	}

	internal virtual Label Label53
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label53;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label53 = value;
		}
	}

	internal virtual ComboBox CBTamP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamP != null)
			{
				_CBTamP.SelectedIndexChanged -= CBTamP_SelectedIndexChanged;
			}
			_CBTamP = value;
			if (_CBTamP != null)
			{
				_CBTamP.SelectedIndexChanged += CBTamP_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label54
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label54;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label54 = value;
		}
	}

	internal virtual TextBox TBUbicacionP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUbicacionP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBUbicacionP != null)
			{
				_TBUbicacionP.TextChanged -= TBUbicacionP_TextChanged;
			}
			_TBUbicacionP = value;
			if (_TBUbicacionP != null)
			{
				_TBUbicacionP.TextChanged += TBUbicacionP_TextChanged;
			}
		}
	}

	internal virtual Button BRutaP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRutaP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRutaP != null)
			{
				_BRutaP.Click -= BRutaP_Click;
			}
			_BRutaP = value;
			if (_BRutaP != null)
			{
				_BRutaP.Click += BRutaP_Click;
			}
		}
	}

	internal virtual Label Label55
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label55;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label55 = value;
		}
	}

	internal virtual ComboBox CBYP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYP != null)
			{
				_CBYP.SelectedIndexChanged -= CBYP_SelectedIndexChanged;
			}
			_CBYP = value;
			if (_CBYP != null)
			{
				_CBYP.SelectedIndexChanged += CBYP_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXP != null)
			{
				_CBXP.SelectedIndexChanged -= CBXP_SelectedIndexChanged;
			}
			_CBXP = value;
			if (_CBXP != null)
			{
				_CBXP.SelectedIndexChanged += CBXP_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label56
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label56;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label56 = value;
		}
	}

	internal virtual Label Label57
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label57;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label57 = value;
		}
	}

	internal virtual TextBox TBYP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYP = value;
		}
	}

	internal virtual CheckBox CHVisibleP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleP != null)
			{
				_CHVisibleP.CheckedChanged -= CHVisibleP_CheckedChanged;
			}
			_CHVisibleP = value;
			if (_CHVisibleP != null)
			{
				_CHVisibleP.CheckedChanged += CHVisibleP_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBNombreP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNombreP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBNombreP != null)
			{
				_TBNombreP.TextChanged -= TBNombreP_TextChanged;
			}
			_TBNombreP = value;
			if (_TBNombreP != null)
			{
				_TBNombreP.TextChanged += TBNombreP_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXP = value;
		}
	}

	internal virtual Label Label58
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label58;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label58 = value;
		}
	}

	internal virtual Label Label59
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label59;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label59 = value;
		}
	}

	internal virtual Label Label60
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label60;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label60 = value;
		}
	}

	internal virtual Label Label61
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label61;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label61 = value;
		}
	}

	internal virtual Label Label62
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label62;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label62 = value;
		}
	}

	internal virtual Label Label77
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label77;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label77 = value;
		}
	}

	internal virtual ComboBox CBFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBFormato = value;
		}
	}

	internal virtual GroupBox GBFormato
	{
		[DebuggerNonUserCode]
		get
		{
			return _GBFormato;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GBFormato = value;
		}
	}

	internal virtual CheckBox CHNoVisiblesI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisiblesI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisiblesI != null)
			{
				_CHNoVisiblesI.CheckedChanged -= CHNoVisiblesI_CheckedChanged;
			}
			_CHNoVisiblesI = value;
			if (_CHNoVisiblesI != null)
			{
				_CHNoVisiblesI.CheckedChanged += CHNoVisiblesI_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHNoVisiblesE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisiblesE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisiblesE != null)
			{
				_CHNoVisiblesE.CheckedChanged -= CHNoVisiblesE_CheckedChanged;
			}
			_CHNoVisiblesE = value;
			if (_CHNoVisiblesE != null)
			{
				_CHNoVisiblesE.CheckedChanged += CHNoVisiblesE_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHNoVisiblesP
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisiblesP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisiblesP != null)
			{
				_CHNoVisiblesP.CheckedChanged -= CHNoVisiblesP_CheckedChanged;
			}
			_CHNoVisiblesP = value;
			if (_CHNoVisiblesP != null)
			{
				_CHNoVisiblesP.CheckedChanged += CHNoVisiblesP_CheckedChanged;
			}
		}
	}

	internal virtual Button BEliminar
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
				_BEliminar.Click -= BEliminar_Click;
			}
			_BEliminar = value;
			if (_BEliminar != null)
			{
				_BEliminar.Click += BEliminar_Click;
			}
		}
	}

	internal virtual Button BCrear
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

	internal virtual Button BSelec
	{
		[DebuggerNonUserCode]
		get
		{
			return _BSelec;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BSelec != null)
			{
				_BSelec.Click -= BSelec_Click;
			}
			_BSelec = value;
			if (_BSelec != null)
			{
				_BSelec.Click += BSelec_Click;
			}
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
				_TSMIUsuarios.Click -= TSMIUsuarios_Click;
			}
			_TSMIUsuarios = value;
			if (_TSMIUsuarios != null)
			{
				_TSMIUsuarios.Click += TSMIUsuarios_Click;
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

	internal virtual ComboBox CBSepX
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBSepX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBSepX != null)
			{
				_CBSepX.SelectedIndexChanged -= CBSepX_SelectedIndexChanged;
			}
			_CBSepX = value;
			if (_CBSepX != null)
			{
				_CBSepX.SelectedIndexChanged += CBSepX_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label2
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

	internal virtual FolderBrowserDialog FolderBrowserDialog
	{
		[DebuggerNonUserCode]
		get
		{
			return _FolderBrowserDialog;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_FolderBrowserDialog = value;
		}
	}

	internal virtual Button Button40
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button40;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button40 != null)
			{
				_Button40.MouseDown -= Buttons_MouseDown;
			}
			_Button40 = value;
			if (_Button40 != null)
			{
				_Button40.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button39
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button39;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button39 != null)
			{
				_Button39.MouseDown -= Buttons_MouseDown;
			}
			_Button39 = value;
			if (_Button39 != null)
			{
				_Button39.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button38
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button38;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button38 != null)
			{
				_Button38.MouseDown -= Buttons_MouseDown;
			}
			_Button38 = value;
			if (_Button38 != null)
			{
				_Button38.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button37
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button37;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button37 != null)
			{
				_Button37.MouseDown -= Buttons_MouseDown;
			}
			_Button37 = value;
			if (_Button37 != null)
			{
				_Button37.MouseDown += Buttons_MouseDown;
			}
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

	internal virtual TextBox TBElementoP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElementoP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElementoP = value;
		}
	}

	internal virtual Button Button09
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button09;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button09 != null)
			{
				_Button09.MouseDown -= Buttons_MouseDown;
			}
			_Button09 = value;
			if (_Button09 != null)
			{
				_Button09.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button08
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button08;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button08 != null)
			{
				_Button08.MouseDown -= Buttons_MouseDown;
			}
			_Button08 = value;
			if (_Button08 != null)
			{
				_Button08.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button07
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button07;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button07 != null)
			{
				_Button07.MouseDown -= Buttons_MouseDown;
			}
			_Button07 = value;
			if (_Button07 != null)
			{
				_Button07.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button06
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button06;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button06 != null)
			{
				_Button06.MouseDown -= Buttons_MouseDown;
			}
			_Button06 = value;
			if (_Button06 != null)
			{
				_Button06.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual GroupBox GroupBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _GroupBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_GroupBox3 = value;
		}
	}

	internal virtual Button BModificar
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

	internal virtual Label Label12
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

	internal virtual Button BPegar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BPegar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BPegar != null)
			{
				_BPegar.Click -= BPegar_Click;
			}
			_BPegar = value;
			if (_BPegar != null)
			{
				_BPegar.Click += BPegar_Click;
			}
		}
	}

	internal virtual Button BCopiar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BCopiar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BCopiar != null)
			{
				_BCopiar.Click -= BCopiar_Click;
			}
			_BCopiar = value;
			if (_BCopiar != null)
			{
				_BCopiar.Click += BCopiar_Click;
			}
		}
	}

	internal virtual Button BMenuP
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

	internal virtual Button BBorrarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrarI != null)
			{
				_BBorrarI.Click -= BBorrarI_Click;
			}
			_BBorrarI = value;
			if (_BBorrarI != null)
			{
				_BBorrarI.Click += BBorrarI_Click;
			}
		}
	}

	internal virtual Button BBorrarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBorrarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBorrarP != null)
			{
				_BBorrarP.Click -= BBorrarP_Click;
			}
			_BBorrarP = value;
			if (_BBorrarP != null)
			{
				_BBorrarP.Click += BBorrarP_Click;
			}
		}
	}

	internal virtual TextBox TBElementoI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBElementoI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBElementoI = value;
		}
	}

	internal virtual CheckBox CHPrefPI
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPrefPI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHPrefPI != null)
			{
				_CHPrefPI.CheckedChanged -= CHPrefPI_CheckedChanged;
			}
			_CHPrefPI = value;
			if (_CHPrefPI != null)
			{
				_CHPrefPI.CheckedChanged += CHPrefPI_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHPrefPD
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHPrefPD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHPrefPD != null)
			{
				_CHPrefPD.CheckedChanged -= CHPrefPD_CheckedChanged;
			}
			_CHPrefPD = value;
			if (_CHPrefPD != null)
			{
				_CHPrefPD.CheckedChanged += CHPrefPD_CheckedChanged;
			}
		}
	}

	internal virtual Panel PIdL
	{
		[DebuggerNonUserCode]
		get
		{
			return _PIdL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PIdL = value;
		}
	}

	internal virtual Label Label21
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

	internal virtual ComboBox CBYLId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYLId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBYLId = value;
		}
	}

	internal virtual ComboBox CBXLId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXLId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBXLId = value;
		}
	}

	internal virtual Label Label22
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

	internal virtual Label Label23
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label23;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label23 = value;
		}
	}

	internal virtual TextBox TBYLId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYLId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYLId = value;
		}
	}

	internal virtual CheckBox CHVisibleLId
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleLId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHVisibleLId = value;
		}
	}

	internal virtual TextBox TBAnchoIdL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAnchoIdL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAnchoIdL = value;
		}
	}

	internal virtual TextBox TBXLId
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXLId;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXLId = value;
		}
	}

	internal virtual Label Label27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label27 = value;
		}
	}

	internal virtual Label Label28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label28 = value;
		}
	}

	internal virtual ComboBox ComboBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox4 = value;
		}
	}

	internal virtual Label Label35
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label35;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label35 = value;
		}
	}

	internal virtual Label Label63
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label63;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label63 = value;
		}
	}

	internal virtual ComboBox ComboBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox5 = value;
		}
	}

	internal virtual Label Label64
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label64;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label64 = value;
		}
	}

	internal virtual Label Label66
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label66;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label66 = value;
		}
	}

	internal virtual TextBox TBAltoIdL
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAltoIdL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBAltoIdL = value;
		}
	}

	internal virtual Label Label65
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label65;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label65 = value;
		}
	}

	internal virtual Panel PEncL
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEncL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEncL = value;
		}
	}

	internal virtual Label Label67
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label67;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label67 = value;
		}
	}

	internal virtual TextBox TBAltoLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAltoLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAltoLEnc != null)
			{
				_TBAltoLEnc.TextChanged -= TBAltoLEnc_TextChanged;
			}
			_TBAltoLEnc = value;
			if (_TBAltoLEnc != null)
			{
				_TBAltoLEnc.TextChanged += TBAltoLEnc_TextChanged;
			}
		}
	}

	internal virtual Label Label68
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label68;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label68 = value;
		}
	}

	internal virtual Label Label69
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label69;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label69 = value;
		}
	}

	internal virtual ComboBox CBYLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBYLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBYLEnc != null)
			{
				_CBYLEnc.SelectedIndexChanged -= CBYLEnc_SelectedIndexChanged;
			}
			_CBYLEnc = value;
			if (_CBYLEnc != null)
			{
				_CBYLEnc.SelectedIndexChanged += CBYLEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBXLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBXLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBXLEnc != null)
			{
				_CBXLEnc.SelectedIndexChanged -= CBXLEnc_SelectedIndexChanged;
			}
			_CBXLEnc = value;
			if (_CBXLEnc != null)
			{
				_CBXLEnc.SelectedIndexChanged += CBXLEnc_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label Label70
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label70;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label70 = value;
		}
	}

	internal virtual Label Label71
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label71;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label71 = value;
		}
	}

	internal virtual TextBox TBYLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBYLEnc = value;
		}
	}

	internal virtual CheckBox CHVisibleLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleLEnc != null)
			{
				_CHVisibleLEnc.CheckedChanged -= CHVisibleLEnc_CheckedChanged;
			}
			_CHVisibleLEnc = value;
			if (_CHVisibleLEnc != null)
			{
				_CHVisibleLEnc.CheckedChanged += CHVisibleLEnc_CheckedChanged;
			}
		}
	}

	internal virtual TextBox TBAnchoLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAnchoLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAnchoLEnc != null)
			{
				_TBAnchoLEnc.TextChanged -= TBAnchoLEnc_TextChanged;
			}
			_TBAnchoLEnc = value;
			if (_TBAnchoLEnc != null)
			{
				_TBAnchoLEnc.TextChanged += TBAnchoLEnc_TextChanged;
			}
		}
	}

	internal virtual TextBox TBXLEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBXLEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBXLEnc = value;
		}
	}

	internal virtual Label Label72
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label72;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label72 = value;
		}
	}

	internal virtual Label Label73
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label73;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label73 = value;
		}
	}

	internal virtual ComboBox ComboBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox3 = value;
		}
	}

	internal virtual Label Label74
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label74;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label74 = value;
		}
	}

	internal virtual Label Label75
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label75;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label75 = value;
		}
	}

	internal virtual ComboBox ComboBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _ComboBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_ComboBox6 = value;
		}
	}

	internal virtual Label Label76
	{
		[DebuggerNonUserCode]
		get
		{
			return _Label76;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Label76 = value;
		}
	}

	internal virtual Button Button26
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button26;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button26 = value;
		}
	}

	internal virtual Button Button29
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button29;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button29 != null)
			{
				_Button29.MouseDown -= Buttons_MouseDown;
			}
			_Button29 = value;
			if (_Button29 != null)
			{
				_Button29.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button28
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button28;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button28 != null)
			{
				_Button28.MouseDown -= Buttons_MouseDown;
			}
			_Button28 = value;
			if (_Button28 != null)
			{
				_Button28.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button27
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button27;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button27 = value;
		}
	}

	internal virtual TextBox TBMaxREncB
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMaxREncB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBMaxREncB != null)
			{
				_TBMaxREncB.TextChanged -= TBMaxRencB_TextChanged;
			}
			_TBMaxREncB = value;
			if (_TBMaxREncB != null)
			{
				_TBMaxREncB.TextChanged += TBMaxRencB_TextChanged;
			}
		}
	}

	internal virtual Button BRecopilar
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

	internal virtual Button BMostrarI
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarI != null)
			{
				_BMostrarI.Click -= BMostrarI_Click;
			}
			_BMostrarI = value;
			if (_BMostrarI != null)
			{
				_BMostrarI.Click += BMostrarI_Click;
			}
		}
	}

	internal virtual Button BMostrarE
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarE != null)
			{
				_BMostrarE.Click -= BMostrarE_Click;
			}
			_BMostrarE = value;
			if (_BMostrarE != null)
			{
				_BMostrarE.Click += BMostrarE_Click;
			}
		}
	}

	internal virtual Button BMostrarP
	{
		[DebuggerNonUserCode]
		get
		{
			return _BMostrarP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BMostrarP != null)
			{
				_BMostrarP.Click -= BMostrarP_Click;
			}
			_BMostrarP = value;
			if (_BMostrarP != null)
			{
				_BMostrarP.Click += BMostrarP_Click;
			}
		}
	}

	public Menu54_FormatoInformes()
	{
		Load += ParametrizacionForInf_Load;
		Activated += ParamInf_Activated;
		FormClosing += Me_FormClosing;
		__ENCList.Add(new WeakReference(this));
		iposicionx = new int[41];
		iposiciony = new int[41];
		iajustex = new int[41];
		iajustey = new int[41];
		isepx = new byte[41];
		icars = new string[41];
		itipoele = new string[41];
		inombre = new string[41];
		icontenido = new string[41];
		ifuente = new string[41];
		itipo = new string[41];
		itamano = new int[41];
		isubrayado = new byte[41];
		ifuentec = new string[41];
		itipoc = new string[41];
		itamanoc = new int[41];
		isubrayadoc = new byte[41];
		icentrado = new byte[41];
		ivisible = new byte[41];
		iancho = new int[41];
		igrosor = new string[41];
		iorien = new string[41];
		iubicacion = new string[41];
		colorelemento = Color.MintCream;
		InitializeComponent();
	}

	[DebuggerNonUserCode]
	protected override void Dispose(bool disposing)
	{
		try
		{
			if ((disposing && components != null) ? true : false)
			{
				components.Dispose();
			}
		}
		finally
		{
			base.Dispose(disposing);
		}
	}

	[System.Diagnostics.DebuggerStepThrough]
	private void InitializeComponent()
	{
		this.components = new System.ComponentModel.Container();
		System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Nobel.Menu54_FormatoInformes));
		this.GBInformes = new System.Windows.Forms.GroupBox();
		this._BMostrarI = new System.Windows.Forms.Button();
		this._BMostrarI.Click += new System.EventHandler(this.BMostrarI_Click);
		this.PIdI = new System.Windows.Forms.Panel();
		this.TBElementoI = new System.Windows.Forms.TextBox();
		this._BBorrarI = new System.Windows.Forms.Button();
		this._BBorrarI.Click += new System.EventHandler(this.BBorrarI_Click);
		this.Label36 = new System.Windows.Forms.Label();
		this._CBTamI = new System.Windows.Forms.ComboBox();
		this._CBTamI.SelectedIndexChanged += new System.EventHandler(this.CBTamI_SelectedIndexChanged);
		this.Label26 = new System.Windows.Forms.Label();
		this._TBUbicacionI = new System.Windows.Forms.TextBox();
		this._TBUbicacionI.TextChanged += new System.EventHandler(this.TBUbicacionI_TextChanged);
		this._BRutaI = new System.Windows.Forms.Button();
		this._BRutaI.Click += new System.EventHandler(this.BRutaI_Click);
		this.Label24 = new System.Windows.Forms.Label();
		this._CBYI = new System.Windows.Forms.ComboBox();
		this._CBYI.SelectedIndexChanged += new System.EventHandler(this.CBYI_SelectedIndexChanged);
		this._CBXI = new System.Windows.Forms.ComboBox();
		this._CBXI.SelectedIndexChanged += new System.EventHandler(this.CBXI_SelectedIndexChanged);
		this.Label25 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.TBYI = new System.Windows.Forms.TextBox();
		this._CHVisibleI = new System.Windows.Forms.CheckBox();
		this._CHVisibleI.CheckedChanged += new System.EventHandler(this.CHVisibleI_CheckedChanged);
		this._TBNombreI = new System.Windows.Forms.TextBox();
		this._TBNombreI.TextChanged += new System.EventHandler(this.TBNombreI_TextChanged);
		this.TBXI = new System.Windows.Forms.TextBox();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.PIdL = new System.Windows.Forms.Panel();
		this.Label66 = new System.Windows.Forms.Label();
		this.TBAltoIdL = new System.Windows.Forms.TextBox();
		this.Label65 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.CBYLId = new System.Windows.Forms.ComboBox();
		this.CBXLId = new System.Windows.Forms.ComboBox();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.TBYLId = new System.Windows.Forms.TextBox();
		this.CHVisibleLId = new System.Windows.Forms.CheckBox();
		this.TBAnchoIdL = new System.Windows.Forms.TextBox();
		this.TBXLId = new System.Windows.Forms.TextBox();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.ComboBox4 = new System.Windows.Forms.ComboBox();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label63 = new System.Windows.Forms.Label();
		this.ComboBox5 = new System.Windows.Forms.ComboBox();
		this.Label64 = new System.Windows.Forms.Label();
		this._PanelId = new System.Windows.Forms.Panel();
		this._PanelId.DragOver += new System.Windows.Forms.DragEventHandler(this.PanelId_DragOver);
		this._PanelId.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button09 = new System.Windows.Forms.Button();
		this._Button09.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button08 = new System.Windows.Forms.Button();
		this._Button08.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button07 = new System.Windows.Forms.Button();
		this._Button07.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button06 = new System.Windows.Forms.Button();
		this._Button06.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button00 = new System.Windows.Forms.Button();
		this._Button00.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button05 = new System.Windows.Forms.Button();
		this._Button05.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button03 = new System.Windows.Forms.Button();
		this._Button03.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button04 = new System.Windows.Forms.Button();
		this._Button04.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button02 = new System.Windows.Forms.Button();
		this._Button02.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button01 = new System.Windows.Forms.Button();
		this._Button01.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._CHNoVisiblesI = new System.Windows.Forms.CheckBox();
		this._CHNoVisiblesI.CheckedChanged += new System.EventHandler(this.CHNoVisiblesI_CheckedChanged);
		this._chkSin = new System.Windows.Forms.CheckBox();
		this._chkSin.CheckedChanged += new System.EventHandler(this.chkSin_CheckedChanged);
		this._BCancelarI = new System.Windows.Forms.Button();
		this._BCancelarI.Click += new System.EventHandler(this.BCancelarI_Click);
		this._BModificarI = new System.Windows.Forms.Button();
		this._BModificarI.Click += new System.EventHandler(this.BModificarI_Click);
		this._BAceptarI = new System.Windows.Forms.Button();
		this._BAceptarI.Click += new System.EventHandler(this.BAceptarI_Click);
		this.LPropiedadesI = new System.Windows.Forms.Label();
		this.PIdB = new System.Windows.Forms.Panel();
		this._CHSubrayadoBId = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoBId.CheckedChanged += new System.EventHandler(this.CHSubrayadoBId_CheckedChanged);
		this.Label20 = new System.Windows.Forms.Label();
		this._CBYBId = new System.Windows.Forms.ComboBox();
		this._CBYBId.SelectedIndexChanged += new System.EventHandler(this.CBYBId_SelectedIndexChanged);
		this._CBXBId = new System.Windows.Forms.ComboBox();
		this._CBXBId.SelectedIndexChanged += new System.EventHandler(this.CBXBId_SelectedIndexChanged);
		this.Label19 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.TBYBId = new System.Windows.Forms.TextBox();
		this._CHVisibleBId = new System.Windows.Forms.CheckBox();
		this._CHVisibleBId.CheckedChanged += new System.EventHandler(this.CHVisibleBId_CheckedChanged);
		this._CHCentradoBId = new System.Windows.Forms.CheckBox();
		this._CHCentradoBId.CheckedChanged += new System.EventHandler(this.CHCentradoBId_CheckedChanged);
		this._TBContenidoBId = new System.Windows.Forms.TextBox();
		this._TBContenidoBId.TextChanged += new System.EventHandler(this.TBContenidoBId_TextChanged);
		this.TBXBId = new System.Windows.Forms.TextBox();
		this._CBTipoBId = new System.Windows.Forms.ComboBox();
		this._CBTipoBId.SelectedIndexChanged += new System.EventHandler(this.CBTipoBId_SelectedIndexChanged);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this._CBTamanoBId = new System.Windows.Forms.ComboBox();
		this._CBTamanoBId.SelectedIndexChanged += new System.EventHandler(this.CBTamanoBId_SelectedIndexChanged);
		this.Label7 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this._CBFuenteBId = new System.Windows.Forms.ComboBox();
		this._CBFuenteBId.SelectedIndexChanged += new System.EventHandler(this.CBFuenteBId_SelectedIndexChanged);
		this.Label3 = new System.Windows.Forms.Label();
		this.GroupBox1 = new System.Windows.Forms.GroupBox();
		this._BMostrarE = new System.Windows.Forms.Button();
		this._BMostrarE.Click += new System.EventHandler(this.BMostrarE_Click);
		this.PEncR = new System.Windows.Forms.Panel();
		this._TBMaxREncB = new System.Windows.Forms.TextBox();
		this._TBMaxREncB.TextChanged += new System.EventHandler(this.TBMaxRencB_TextChanged);
		this._CBSepX = new System.Windows.Forms.ComboBox();
		this._CBSepX.SelectedIndexChanged += new System.EventHandler(this.CBSepX_SelectedIndexChanged);
		this.Label2 = new System.Windows.Forms.Label();
		this._CBOrigen = new System.Windows.Forms.ComboBox();
		this._CBOrigen.SelectedIndexChanged += new System.EventHandler(this.CBOrigen_SelectedIndexChanged);
		this._CHSubrayadoREncB = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoREncB.CheckedChanged += new System.EventHandler(this.CHSubrayadoREncB_CheckedChanged);
		this._CHVisibleREncB = new System.Windows.Forms.CheckBox();
		this._CHVisibleREncB.CheckedChanged += new System.EventHandler(this.CHVisibleREncB_CheckedChanged);
		this._CBTipoREncB = new System.Windows.Forms.ComboBox();
		this._CBTipoREncB.SelectedIndexChanged += new System.EventHandler(this.CBTipoREncB_SelectedIndexChanged);
		this._CBTamanoREncB = new System.Windows.Forms.ComboBox();
		this._CBTamanoREncB.SelectedIndexChanged += new System.EventHandler(this.CBTamanoREncB_SelectedIndexChanged);
		this.Label48 = new System.Windows.Forms.Label();
		this._CBFuenteREncB = new System.Windows.Forms.ComboBox();
		this._CBFuenteREncB.SelectedIndexChanged += new System.EventHandler(this.CBFuenteREncB_SelectedIndexChanged);
		this.Label49 = new System.Windows.Forms.Label();
		this._CHSubrayadoREncA = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoREncA.CheckedChanged += new System.EventHandler(this.CHSubrayadoREncA_CheckedChanged);
		this.Label40 = new System.Windows.Forms.Label();
		this._CBYREnc = new System.Windows.Forms.ComboBox();
		this._CBYREnc.SelectedIndexChanged += new System.EventHandler(this.CBYREnc_SelectedIndexChanged);
		this._CBXREnc = new System.Windows.Forms.ComboBox();
		this._CBXREnc.SelectedIndexChanged += new System.EventHandler(this.CBXREnc_SelectedIndexChanged);
		this.Label41 = new System.Windows.Forms.Label();
		this.Label42 = new System.Windows.Forms.Label();
		this.TBYREnc = new System.Windows.Forms.TextBox();
		this._CHVisibleREncA = new System.Windows.Forms.CheckBox();
		this._CHVisibleREncA.CheckedChanged += new System.EventHandler(this.CHVisibleREncA_CheckedChanged);
		this._TBContenidoREnc = new System.Windows.Forms.TextBox();
		this._TBContenidoREnc.TextChanged += new System.EventHandler(this.TBContenidoREnc_TextChanged);
		this.TBXREnc = new System.Windows.Forms.TextBox();
		this._CBTipoREncA = new System.Windows.Forms.ComboBox();
		this._CBTipoREncA.SelectedIndexChanged += new System.EventHandler(this.CBTipoREncA_SelectedIndexChanged);
		this.Label43 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this._CBTamanoREncA = new System.Windows.Forms.ComboBox();
		this._CBTamanoREncA.SelectedIndexChanged += new System.EventHandler(this.CBTamanoREncA_SelectedIndexChanged);
		this.Label45 = new System.Windows.Forms.Label();
		this.Label46 = new System.Windows.Forms.Label();
		this._CBFuenteREncA = new System.Windows.Forms.ComboBox();
		this._CBFuenteREncA.SelectedIndexChanged += new System.EventHandler(this.CBFuenteREncA_SelectedIndexChanged);
		this.Label47 = new System.Windows.Forms.Label();
		this.PEncL = new System.Windows.Forms.Panel();
		this.Label67 = new System.Windows.Forms.Label();
		this._TBAltoLEnc = new System.Windows.Forms.TextBox();
		this._TBAltoLEnc.TextChanged += new System.EventHandler(this.TBAltoLEnc_TextChanged);
		this.Label68 = new System.Windows.Forms.Label();
		this.Label69 = new System.Windows.Forms.Label();
		this._CBYLEnc = new System.Windows.Forms.ComboBox();
		this._CBYLEnc.SelectedIndexChanged += new System.EventHandler(this.CBYLEnc_SelectedIndexChanged);
		this._CBXLEnc = new System.Windows.Forms.ComboBox();
		this._CBXLEnc.SelectedIndexChanged += new System.EventHandler(this.CBXLEnc_SelectedIndexChanged);
		this.Label70 = new System.Windows.Forms.Label();
		this.Label71 = new System.Windows.Forms.Label();
		this.TBYLEnc = new System.Windows.Forms.TextBox();
		this._CHVisibleLEnc = new System.Windows.Forms.CheckBox();
		this._CHVisibleLEnc.CheckedChanged += new System.EventHandler(this.CHVisibleLEnc_CheckedChanged);
		this._TBAnchoLEnc = new System.Windows.Forms.TextBox();
		this._TBAnchoLEnc.TextChanged += new System.EventHandler(this.TBAnchoLEnc_TextChanged);
		this.TBXLEnc = new System.Windows.Forms.TextBox();
		this.Label72 = new System.Windows.Forms.Label();
		this.Label73 = new System.Windows.Forms.Label();
		this.ComboBox3 = new System.Windows.Forms.ComboBox();
		this.Label74 = new System.Windows.Forms.Label();
		this.Label75 = new System.Windows.Forms.Label();
		this.ComboBox6 = new System.Windows.Forms.ComboBox();
		this.Label76 = new System.Windows.Forms.Label();
		this._PanelEnc = new System.Windows.Forms.Panel();
		this._PanelEnc.DragOver += new System.Windows.Forms.DragEventHandler(this.PanelEnc_DragOver);
		this._PanelEnc.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button29 = new System.Windows.Forms.Button();
		this._Button29.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button28 = new System.Windows.Forms.Button();
		this._Button28.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.Button27 = new System.Windows.Forms.Button();
		this.Button26 = new System.Windows.Forms.Button();
		this._Button25 = new System.Windows.Forms.Button();
		this._Button25.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button24 = new System.Windows.Forms.Button();
		this._Button24.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button23 = new System.Windows.Forms.Button();
		this._Button23.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button22 = new System.Windows.Forms.Button();
		this._Button22.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button21 = new System.Windows.Forms.Button();
		this._Button21.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button20 = new System.Windows.Forms.Button();
		this._Button20.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button19 = new System.Windows.Forms.Button();
		this._Button19.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button18 = new System.Windows.Forms.Button();
		this._Button18.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button17 = new System.Windows.Forms.Button();
		this._Button17.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button16 = new System.Windows.Forms.Button();
		this._Button16.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button15 = new System.Windows.Forms.Button();
		this._Button15.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button14 = new System.Windows.Forms.Button();
		this._Button14.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button12 = new System.Windows.Forms.Button();
		this._Button12.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button13 = new System.Windows.Forms.Button();
		this._Button13.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button11 = new System.Windows.Forms.Button();
		this._Button11.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button10 = new System.Windows.Forms.Button();
		this._Button10.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._CHNoVisiblesE = new System.Windows.Forms.CheckBox();
		this._CHNoVisiblesE.CheckedChanged += new System.EventHandler(this.CHNoVisiblesE_CheckedChanged);
		this.LPropiedadesE = new System.Windows.Forms.Label();
		this.PEncB = new System.Windows.Forms.Panel();
		this._CHSubrayadoBEnc = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoBEnc.CheckedChanged += new System.EventHandler(this.CHSubrayadoBEnc_CheckedChanged);
		this.Label5 = new System.Windows.Forms.Label();
		this._CBYBEnc = new System.Windows.Forms.ComboBox();
		this._CBYBEnc.SelectedIndexChanged += new System.EventHandler(this.CBYBEnc_SelectedIndexChanged);
		this._CBXBEnc = new System.Windows.Forms.ComboBox();
		this._CBXBEnc.SelectedIndexChanged += new System.EventHandler(this.CBXBEnc_SelectedIndexChanged);
		this.Label8 = new System.Windows.Forms.Label();
		this.Label9 = new System.Windows.Forms.Label();
		this.TBYBEnc = new System.Windows.Forms.TextBox();
		this._CHVisibleBEnc = new System.Windows.Forms.CheckBox();
		this._CHVisibleBEnc.CheckedChanged += new System.EventHandler(this.CHVisibleBEnc_CheckedChanged);
		this._TBContenidoBEnc = new System.Windows.Forms.TextBox();
		this._TBContenidoBEnc.TextChanged += new System.EventHandler(this.TBContenidoBEnc_TextChanged);
		this.TBXBEnc = new System.Windows.Forms.TextBox();
		this._CBTipoBEnc = new System.Windows.Forms.ComboBox();
		this._CBTipoBEnc.SelectedIndexChanged += new System.EventHandler(this.CBTipoBEnc_SelectedIndexChanged);
		this.Label10 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this._CBTamanoBEnc = new System.Windows.Forms.ComboBox();
		this._CBTamanoBEnc.SelectedIndexChanged += new System.EventHandler(this.CBTamanoBEnc_SelectedIndexChanged);
		this.Label37 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this._CBFuenteBEnc = new System.Windows.Forms.ComboBox();
		this._CBFuenteBEnc.SelectedIndexChanged += new System.EventHandler(this.CBFuenteBEnc_SelectedIndexChanged);
		this.Label39 = new System.Windows.Forms.Label();
		this._BCancelarE = new System.Windows.Forms.Button();
		this._BCancelarE.Click += new System.EventHandler(this.BCancelarE_Click);
		this._BModificarE = new System.Windows.Forms.Button();
		this._BModificarE.Click += new System.EventHandler(this.BModificarE_Click);
		this._BAceptarE = new System.Windows.Forms.Button();
		this._BAceptarE.Click += new System.EventHandler(this.BAceptarE_Click);
		this.GroupBox2 = new System.Windows.Forms.GroupBox();
		this._BMostrarP = new System.Windows.Forms.Button();
		this._BMostrarP.Click += new System.EventHandler(this.BMostrarP_Click);
		this._CHNoVisiblesP = new System.Windows.Forms.CheckBox();
		this._CHNoVisiblesP.CheckedChanged += new System.EventHandler(this.CHNoVisiblesP_CheckedChanged);
		this.PPieI = new System.Windows.Forms.Panel();
		this._CHPrefPI = new System.Windows.Forms.CheckBox();
		this._CHPrefPI.CheckedChanged += new System.EventHandler(this.CHPrefPI_CheckedChanged);
		this._BBorrarP = new System.Windows.Forms.Button();
		this._BBorrarP.Click += new System.EventHandler(this.BBorrarP_Click);
		this.TBElementoP = new System.Windows.Forms.TextBox();
		this.Label53 = new System.Windows.Forms.Label();
		this._CBTamP = new System.Windows.Forms.ComboBox();
		this._CBTamP.SelectedIndexChanged += new System.EventHandler(this.CBTamP_SelectedIndexChanged);
		this.Label54 = new System.Windows.Forms.Label();
		this._TBUbicacionP = new System.Windows.Forms.TextBox();
		this._TBUbicacionP.TextChanged += new System.EventHandler(this.TBUbicacionP_TextChanged);
		this._BRutaP = new System.Windows.Forms.Button();
		this._BRutaP.Click += new System.EventHandler(this.BRutaP_Click);
		this.Label55 = new System.Windows.Forms.Label();
		this._CBYP = new System.Windows.Forms.ComboBox();
		this._CBYP.SelectedIndexChanged += new System.EventHandler(this.CBYP_SelectedIndexChanged);
		this._CBXP = new System.Windows.Forms.ComboBox();
		this._CBXP.SelectedIndexChanged += new System.EventHandler(this.CBXP_SelectedIndexChanged);
		this.Label56 = new System.Windows.Forms.Label();
		this.Label57 = new System.Windows.Forms.Label();
		this.TBYP = new System.Windows.Forms.TextBox();
		this._CHVisibleP = new System.Windows.Forms.CheckBox();
		this._CHVisibleP.CheckedChanged += new System.EventHandler(this.CHVisibleP_CheckedChanged);
		this._TBNombreP = new System.Windows.Forms.TextBox();
		this._TBNombreP.TextChanged += new System.EventHandler(this.TBNombreP_TextChanged);
		this.TBXP = new System.Windows.Forms.TextBox();
		this.Label58 = new System.Windows.Forms.Label();
		this.Label59 = new System.Windows.Forms.Label();
		this.Label60 = new System.Windows.Forms.Label();
		this.Label61 = new System.Windows.Forms.Label();
		this.Label62 = new System.Windows.Forms.Label();
		this.LPropiedadesP = new System.Windows.Forms.Label();
		this.PPieB = new System.Windows.Forms.Panel();
		this._CHPrefPD = new System.Windows.Forms.CheckBox();
		this._CHPrefPD.CheckedChanged += new System.EventHandler(this.CHPrefPD_CheckedChanged);
		this._CHSubrayadoBPie = new System.Windows.Forms.CheckBox();
		this._CHSubrayadoBPie.CheckedChanged += new System.EventHandler(this.CHSubrayadoBPie_CheckedChanged);
		this.Label13 = new System.Windows.Forms.Label();
		this._CBYBPie = new System.Windows.Forms.ComboBox();
		this._CBYBPie.SelectedIndexChanged += new System.EventHandler(this.CBYBPie_SelectedIndexChanged);
		this._CBXBPie = new System.Windows.Forms.ComboBox();
		this._CBXBPie.SelectedIndexChanged += new System.EventHandler(this.CBXBPie_SelectedIndexChanged);
		this.Label14 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.TBYBPie = new System.Windows.Forms.TextBox();
		this._CHVisibleBPie = new System.Windows.Forms.CheckBox();
		this._CHVisibleBPie.CheckedChanged += new System.EventHandler(this.CHVisibleBPie_CheckedChanged);
		this._CHCentradoBPie = new System.Windows.Forms.CheckBox();
		this._CHCentradoBPie.CheckedChanged += new System.EventHandler(this.CHCentradoBPie_CheckedChanged);
		this._TBContenidoBPie = new System.Windows.Forms.TextBox();
		this._TBContenidoBPie.TextChanged += new System.EventHandler(this.TBContenidoBPie_TextChanged);
		this.TBXBPie = new System.Windows.Forms.TextBox();
		this._CBTipoBPie = new System.Windows.Forms.ComboBox();
		this._CBTipoBPie.SelectedIndexChanged += new System.EventHandler(this.CBTipoBPie_SelectedIndexChanged);
		this.Label16 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this._CBTamanoBPie = new System.Windows.Forms.ComboBox();
		this._CBTamanoBPie.SelectedIndexChanged += new System.EventHandler(this.CBTamanoBPie_SelectedIndexChanged);
		this.Label50 = new System.Windows.Forms.Label();
		this.Label51 = new System.Windows.Forms.Label();
		this._CBFuenteBPie = new System.Windows.Forms.ComboBox();
		this._CBFuenteBPie.SelectedIndexChanged += new System.EventHandler(this.CBFuenteBPie_SelectedIndexChanged);
		this.Label52 = new System.Windows.Forms.Label();
		this._BCancelarP = new System.Windows.Forms.Button();
		this._BCancelarP.Click += new System.EventHandler(this.BCancelarP_Click);
		this._BModificarP = new System.Windows.Forms.Button();
		this._BModificarP.Click += new System.EventHandler(this.BModificarP_Click);
		this._BAceptarP = new System.Windows.Forms.Button();
		this._BAceptarP.Click += new System.EventHandler(this.BAceptarP_Click);
		this._PanelPie = new System.Windows.Forms.Panel();
		this._PanelPie.DragOver += new System.Windows.Forms.DragEventHandler(this.PanelPie_DragOver);
		this._PanelPie.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button39 = new System.Windows.Forms.Button();
		this._Button39.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button38 = new System.Windows.Forms.Button();
		this._Button38.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button37 = new System.Windows.Forms.Button();
		this._Button37.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button40 = new System.Windows.Forms.Button();
		this._Button40.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button36 = new System.Windows.Forms.Button();
		this._Button36.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button30 = new System.Windows.Forms.Button();
		this._Button30.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button35 = new System.Windows.Forms.Button();
		this._Button35.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button33 = new System.Windows.Forms.Button();
		this._Button33.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button34 = new System.Windows.Forms.Button();
		this._Button34.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button32 = new System.Windows.Forms.Button();
		this._Button32.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button31 = new System.Windows.Forms.Button();
		this._Button31.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.Label77 = new System.Windows.Forms.Label();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this.GBFormato = new System.Windows.Forms.GroupBox();
		this._BRecopilar = new System.Windows.Forms.Button();
		this._BRecopilar.Click += new System.EventHandler(this.BRecopilar_Click);
		this._BPegar = new System.Windows.Forms.Button();
		this._BPegar.Click += new System.EventHandler(this.BPegar_Click);
		this._BCopiar = new System.Windows.Forms.Button();
		this._BCopiar.Click += new System.EventHandler(this.BCopiar_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BSelec = new System.Windows.Forms.Button();
		this._BSelec.Click += new System.EventHandler(this.BSelec_Click);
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
		this._TSMIUsuarios.Click += new System.EventHandler(this.TSMIUsuarios_Click);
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
		this._Timer = new System.Windows.Forms.Timer(this.components);
		this._Timer.Tick += new System.EventHandler(this.Timer_Tick);
		this.FolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
		this.GroupBox3 = new System.Windows.Forms.GroupBox();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this.Label12 = new System.Windows.Forms.Label();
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
		this._BMenuP = new System.Windows.Forms.Button();
		this._BMenuP.Click += new System.EventHandler(this.BMenuP_Click);
		this.GBInformes.SuspendLayout();
		this.PIdI.SuspendLayout();
		this.PIdL.SuspendLayout();
		this._PanelId.SuspendLayout();
		this.PIdB.SuspendLayout();
		this.GroupBox1.SuspendLayout();
		this.PEncR.SuspendLayout();
		this.PEncL.SuspendLayout();
		this._PanelEnc.SuspendLayout();
		this.PEncB.SuspendLayout();
		this.GroupBox2.SuspendLayout();
		this.PPieI.SuspendLayout();
		this.PPieB.SuspendLayout();
		this._PanelPie.SuspendLayout();
		this.GBFormato.SuspendLayout();
		this.MSPrincipal.SuspendLayout();
		this.GroupBox3.SuspendLayout();
		this.STSPrincipal.SuspendLayout();
		this.SuspendLayout();
		this.GBInformes.BackColor = System.Drawing.Color.Transparent;
		this.GBInformes.Controls.Add(this._BMostrarI);
		this.GBInformes.Controls.Add(this.PIdI);
		this.GBInformes.Controls.Add(this.PIdL);
		this.GBInformes.Controls.Add(this._PanelId);
		this.GBInformes.Controls.Add(this._CHNoVisiblesI);
		this.GBInformes.Controls.Add(this._chkSin);
		this.GBInformes.Controls.Add(this._BCancelarI);
		this.GBInformes.Controls.Add(this._BModificarI);
		this.GBInformes.Controls.Add(this._BAceptarI);
		this.GBInformes.Controls.Add(this.LPropiedadesI);
		this.GBInformes.Controls.Add(this.PIdB);
		System.Windows.Forms.GroupBox gBInformes = this.GBInformes;
		System.Drawing.Point location = new System.Drawing.Point(27, 70);
		gBInformes.Location = location;
		this.GBInformes.Name = "GBInformes";
		System.Windows.Forms.GroupBox gBInformes2 = this.GBInformes;
		System.Drawing.Size size = new System.Drawing.Size(956, 178);
		gBInformes2.Size = size;
		this.GBInformes.TabIndex = 75;
		this.GBInformes.TabStop = false;
		this.GBInformes.Text = "Identificación";
		System.Windows.Forms.Button bMostrarI = this._BMostrarI;
		location = new System.Drawing.Point(857, 151);
		bMostrarI.Location = location;
		this._BMostrarI.Name = "BMostrarI";
		System.Windows.Forms.Button bMostrarI2 = this._BMostrarI;
		size = new System.Drawing.Size(77, 22);
		bMostrarI2.Size = size;
		this._BMostrarI.TabIndex = 123;
		this._BMostrarI.Text = "Mostrar";
		this._BMostrarI.UseVisualStyleBackColor = true;
		this.PIdI.BackColor = System.Drawing.Color.Transparent;
		this.PIdI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PIdI.Controls.Add(this.TBElementoI);
		this.PIdI.Controls.Add(this._BBorrarI);
		this.PIdI.Controls.Add(this.Label36);
		this.PIdI.Controls.Add(this._CBTamI);
		this.PIdI.Controls.Add(this.Label26);
		this.PIdI.Controls.Add(this._TBUbicacionI);
		this.PIdI.Controls.Add(this._BRutaI);
		this.PIdI.Controls.Add(this.Label24);
		this.PIdI.Controls.Add(this._CBYI);
		this.PIdI.Controls.Add(this._CBXI);
		this.PIdI.Controls.Add(this.Label25);
		this.PIdI.Controls.Add(this.Label29);
		this.PIdI.Controls.Add(this.TBYI);
		this.PIdI.Controls.Add(this._CHVisibleI);
		this.PIdI.Controls.Add(this._TBNombreI);
		this.PIdI.Controls.Add(this.TBXI);
		this.PIdI.Controls.Add(this.Label30);
		this.PIdI.Controls.Add(this.Label31);
		this.PIdI.Controls.Add(this.Label32);
		this.PIdI.Controls.Add(this.Label33);
		this.PIdI.Controls.Add(this.Label34);
		this.PIdI.Enabled = false;
		System.Windows.Forms.Panel pIdI = this.PIdI;
		location = new System.Drawing.Point(254, 55);
		pIdI.Location = location;
		this.PIdI.Name = "PIdI";
		System.Windows.Forms.Panel pIdI2 = this.PIdI;
		size = new System.Drawing.Size(343, 112);
		pIdI2.Size = size;
		this.PIdI.TabIndex = 120;
		this.PIdI.Visible = false;
		this.TBElementoI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElementoI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElementoI = this.TBElementoI;
		location = new System.Drawing.Point(303, 32);
		tBElementoI.Location = location;
		this.TBElementoI.MaxLength = 2;
		this.TBElementoI.Name = "TBElementoI";
		this.TBElementoI.ReadOnly = true;
		System.Windows.Forms.TextBox tBElementoI2 = this.TBElementoI;
		size = new System.Drawing.Size(25, 21);
		tBElementoI2.Size = size;
		this.TBElementoI.TabIndex = 159;
		this.TBElementoI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBElementoI.Visible = false;
		this._BBorrarI.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBorrarI = this._BBorrarI;
		location = new System.Drawing.Point(196, 55);
		bBorrarI.Location = location;
		this._BBorrarI.Name = "BBorrarI";
		System.Windows.Forms.Button bBorrarI2 = this._BBorrarI;
		size = new System.Drawing.Size(18, 25);
		bBorrarI2.Size = size;
		this._BBorrarI.TabIndex = 155;
		this._BBorrarI.Text = "x";
		this._BBorrarI.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BBorrarI.UseVisualStyleBackColor = true;
		this.Label36.AutoSize = true;
		System.Windows.Forms.Label label = this.Label36;
		location = new System.Drawing.Point(137, 86);
		label.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label2 = this.Label36;
		size = new System.Drawing.Size(19, 13);
		label2.Size = size;
		this.Label36.TabIndex = 97;
		this.Label36.Text = "%";
		this._CBTamI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamI.FormattingEnabled = true;
		this._CBTamI.Items.AddRange(new object[20]
		{
			"100", "95", "90", "85", "80", "75", "70", "65", "60", "55",
			"50", "45", "40", "35", "30", "25", "20", "15", "10", "5"
		});
		System.Windows.Forms.ComboBox cBTamI = this._CBTamI;
		location = new System.Drawing.Point(79, 82);
		cBTamI.Location = location;
		this._CBTamI.Name = "CBTamI";
		System.Windows.Forms.ComboBox cBTamI2 = this._CBTamI;
		size = new System.Drawing.Size(52, 21);
		cBTamI2.Size = size;
		this._CBTamI.TabIndex = 96;
		this.Label26.AutoSize = true;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label26;
		location = new System.Drawing.Point(8, 85);
		label3.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label4 = this.Label26;
		size = new System.Drawing.Size(52, 13);
		label4.Size = size;
		this.Label26.TabIndex = 95;
		this.Label26.Text = "Tamaño";
		this._TBUbicacionI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBUbicacionI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionI = this._TBUbicacionI;
		location = new System.Drawing.Point(79, 57);
		tBUbicacionI.Location = location;
		this._TBUbicacionI.MaxLength = 50;
		this._TBUbicacionI.Name = "TBUbicacionI";
		this._TBUbicacionI.ReadOnly = true;
		System.Windows.Forms.TextBox tBUbicacionI2 = this._TBUbicacionI;
		size = new System.Drawing.Size(82, 21);
		tBUbicacionI2.Size = size;
		this._TBUbicacionI.TabIndex = 94;
		this._BRutaI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaI = this._BRutaI;
		location = new System.Drawing.Point(164, 55);
		bRutaI.Location = location;
		this._BRutaI.Name = "BRutaI";
		System.Windows.Forms.Button bRutaI2 = this._BRutaI;
		size = new System.Drawing.Size(28, 25);
		bRutaI2.Size = size;
		this._BRutaI.TabIndex = 93;
		this._BRutaI.Text = "...";
		this._BRutaI.UseVisualStyleBackColor = true;
		this.Label24.AutoSize = true;
		this.Label24.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label5 = this.Label24;
		location = new System.Drawing.Point(162, 10);
		label5.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label6 = this.Label24;
		size = new System.Drawing.Size(43, 13);
		label6.Size = size;
		this.Label24.TabIndex = 92;
		this.Label24.Text = "Ajuste";
		this._CBYI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYI.FormattingEnabled = true;
		this._CBYI.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBYI = this._CBYI;
		location = new System.Drawing.Point(284, 7);
		cBYI.Location = location;
		this._CBYI.Name = "CBYI";
		System.Windows.Forms.ComboBox cBYI2 = this._CBYI;
		size = new System.Drawing.Size(44, 21);
		cBYI2.Size = size;
		this._CBYI.TabIndex = 91;
		this._CBXI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXI.FormattingEnabled = true;
		this._CBXI.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXI = this._CBXI;
		location = new System.Drawing.Point(221, 7);
		cBXI.Location = location;
		this._CBXI.Name = "CBXI";
		System.Windows.Forms.ComboBox cBXI2 = this._CBXI;
		size = new System.Drawing.Size(44, 21);
		cBXI2.Size = size;
		this._CBXI.TabIndex = 90;
		this.Label25.AutoSize = true;
		System.Windows.Forms.Label label7 = this.Label25;
		location = new System.Drawing.Point(121, 10);
		label7.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label8 = this.Label25;
		size = new System.Drawing.Size(14, 13);
		label8.Size = size;
		this.Label25.TabIndex = 89;
		this.Label25.Text = "Y";
		this.Label29.AutoSize = true;
		System.Windows.Forms.Label label9 = this.Label29;
		location = new System.Drawing.Point(76, 10);
		label9.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label10 = this.Label29;
		size = new System.Drawing.Size(15, 13);
		label10.Size = size;
		this.Label29.TabIndex = 88;
		this.Label29.Text = "X";
		this.TBYI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYI = this.TBYI;
		location = new System.Drawing.Point(136, 7);
		tBYI.Location = location;
		this.TBYI.MaxLength = 2;
		this.TBYI.Name = "TBYI";
		this.TBYI.ReadOnly = true;
		System.Windows.Forms.TextBox tBYI2 = this.TBYI;
		size = new System.Drawing.Size(25, 21);
		tBYI2.Size = size;
		this.TBYI.TabIndex = 87;
		this.TBYI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleI.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleI = this._CHVisibleI;
		location = new System.Drawing.Point(267, 85);
		cHVisibleI.Location = location;
		this._CHVisibleI.Name = "CHVisibleI";
		System.Windows.Forms.CheckBox cHVisibleI2 = this._CHVisibleI;
		size = new System.Drawing.Size(62, 17);
		cHVisibleI2.Size = size;
		this._CHVisibleI.TabIndex = 86;
		this._CHVisibleI.Text = "visible";
		this._CHVisibleI.UseVisualStyleBackColor = true;
		this._TBNombreI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombreI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreI = this._TBNombreI;
		location = new System.Drawing.Point(79, 32);
		tBNombreI.Location = location;
		this._TBNombreI.MaxLength = 50;
		this._TBNombreI.Name = "TBNombreI";
		System.Windows.Forms.TextBox tBNombreI2 = this._TBNombreI;
		size = new System.Drawing.Size(132, 21);
		tBNombreI2.Size = size;
		this._TBNombreI.TabIndex = 84;
		this.TBXI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXI = this.TBXI;
		location = new System.Drawing.Point(92, 7);
		tBXI.Location = location;
		this.TBXI.MaxLength = 2;
		this.TBXI.Name = "TBXI";
		this.TBXI.ReadOnly = true;
		System.Windows.Forms.TextBox tBXI2 = this.TBXI;
		size = new System.Drawing.Size(25, 21);
		tBXI2.Size = size;
		this.TBXI.TabIndex = 83;
		this.TBXI.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label30.AutoSize = true;
		System.Windows.Forms.Label label11 = this.Label30;
		location = new System.Drawing.Point(268, 10);
		label11.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label12 = this.Label30;
		size = new System.Drawing.Size(14, 13);
		label12.Size = size;
		this.Label30.TabIndex = 77;
		this.Label30.Text = "Y";
		this.Label31.AutoSize = true;
		System.Windows.Forms.Label label13 = this.Label31;
		location = new System.Drawing.Point(204, 10);
		label13.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label14 = this.Label31;
		size = new System.Drawing.Size(15, 13);
		label14.Size = size;
		this.Label31.TabIndex = 76;
		this.Label31.Text = "X";
		this.Label32.AutoSize = true;
		this.Label32.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label32;
		location = new System.Drawing.Point(8, 35);
		label15.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label16 = this.Label32;
		size = new System.Drawing.Size(52, 13);
		label16.Size = size;
		this.Label32.TabIndex = 72;
		this.Label32.Text = "Nombre";
		this.Label33.AutoSize = true;
		this.Label33.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label17 = this.Label33;
		location = new System.Drawing.Point(8, 10);
		label17.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label18 = this.Label33;
		size = new System.Drawing.Size(53, 13);
		label18.Size = size;
		this.Label33.TabIndex = 71;
		this.Label33.Text = "Posición";
		this.Label34.AutoSize = true;
		this.Label34.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label34;
		location = new System.Drawing.Point(8, 60);
		label19.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label20 = this.Label34;
		size = new System.Drawing.Size(61, 13);
		label20.Size = size;
		this.Label34.TabIndex = 4;
		this.Label34.Text = "Ubicación";
		this.PIdL.BackColor = System.Drawing.Color.Transparent;
		this.PIdL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PIdL.Controls.Add(this.Label66);
		this.PIdL.Controls.Add(this.TBAltoIdL);
		this.PIdL.Controls.Add(this.Label65);
		this.PIdL.Controls.Add(this.Label21);
		this.PIdL.Controls.Add(this.CBYLId);
		this.PIdL.Controls.Add(this.CBXLId);
		this.PIdL.Controls.Add(this.Label22);
		this.PIdL.Controls.Add(this.Label23);
		this.PIdL.Controls.Add(this.TBYLId);
		this.PIdL.Controls.Add(this.CHVisibleLId);
		this.PIdL.Controls.Add(this.TBAnchoIdL);
		this.PIdL.Controls.Add(this.TBXLId);
		this.PIdL.Controls.Add(this.Label27);
		this.PIdL.Controls.Add(this.Label28);
		this.PIdL.Controls.Add(this.ComboBox4);
		this.PIdL.Controls.Add(this.Label35);
		this.PIdL.Controls.Add(this.Label63);
		this.PIdL.Controls.Add(this.ComboBox5);
		this.PIdL.Controls.Add(this.Label64);
		this.PIdL.Enabled = false;
		System.Windows.Forms.Panel pIdL = this.PIdL;
		location = new System.Drawing.Point(254, 10);
		pIdL.Location = location;
		this.PIdL.Name = "PIdL";
		System.Windows.Forms.Panel pIdL2 = this.PIdL;
		size = new System.Drawing.Size(343, 105);
		pIdL2.Size = size;
		this.PIdL.TabIndex = 122;
		this.PIdL.Visible = false;
		this.Label66.AutoSize = true;
		this.Label66.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label21 = this.Label66;
		location = new System.Drawing.Point(187, 60);
		label21.Location = location;
		this.Label66.Name = "Label66";
		System.Windows.Forms.Label label22 = this.Label66;
		size = new System.Drawing.Size(46, 13);
		label22.Size = size;
		this.Label66.TabIndex = 96;
		this.Label66.Text = "Grosor";
		this.TBAltoIdL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAltoIdL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAltoIdL = this.TBAltoIdL;
		location = new System.Drawing.Point(184, 32);
		tBAltoIdL.Location = location;
		this.TBAltoIdL.MaxLength = 3;
		this.TBAltoIdL.Name = "TBAltoIdL";
		System.Windows.Forms.TextBox tBAltoIdL2 = this.TBAltoIdL;
		size = new System.Drawing.Size(52, 21);
		tBAltoIdL2.Size = size;
		this.TBAltoIdL.TabIndex = 95;
		this.Label65.AutoSize = true;
		this.Label65.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label65;
		location = new System.Drawing.Point(150, 35);
		label23.Location = location;
		this.Label65.Name = "Label65";
		System.Windows.Forms.Label label24 = this.Label65;
		size = new System.Drawing.Size(29, 13);
		label24.Size = size;
		this.Label65.TabIndex = 94;
		this.Label65.Text = "Alto";
		this.Label21.AutoSize = true;
		this.Label21.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label21;
		location = new System.Drawing.Point(162, 10);
		label25.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label26 = this.Label21;
		size = new System.Drawing.Size(43, 13);
		label26.Size = size;
		this.Label21.TabIndex = 92;
		this.Label21.Text = "Ajuste";
		this.CBYLId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBYLId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBYLId.FormattingEnabled = true;
		this.CBYLId.Items.AddRange(new object[40]
		{
			"", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19"
		});
		System.Windows.Forms.ComboBox cBYLId = this.CBYLId;
		location = new System.Drawing.Point(283, 7);
		cBYLId.Location = location;
		this.CBYLId.Name = "CBYLId";
		System.Windows.Forms.ComboBox cBYLId2 = this.CBYLId;
		size = new System.Drawing.Size(44, 21);
		cBYLId2.Size = size;
		this.CBYLId.TabIndex = 91;
		this.CBXLId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBXLId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBXLId.FormattingEnabled = true;
		this.CBXLId.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXLId = this.CBXLId;
		location = new System.Drawing.Point(221, 7);
		cBXLId.Location = location;
		this.CBXLId.Name = "CBXLId";
		System.Windows.Forms.ComboBox cBXLId2 = this.CBXLId;
		size = new System.Drawing.Size(44, 21);
		cBXLId2.Size = size;
		this.CBXLId.TabIndex = 90;
		this.Label22.AutoSize = true;
		System.Windows.Forms.Label label27 = this.Label22;
		location = new System.Drawing.Point(121, 10);
		label27.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label28 = this.Label22;
		size = new System.Drawing.Size(14, 13);
		label28.Size = size;
		this.Label22.TabIndex = 89;
		this.Label22.Text = "Y";
		this.Label23.AutoSize = true;
		System.Windows.Forms.Label label29 = this.Label23;
		location = new System.Drawing.Point(76, 10);
		label29.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label30 = this.Label23;
		size = new System.Drawing.Size(15, 13);
		label30.Size = size;
		this.Label23.TabIndex = 88;
		this.Label23.Text = "X";
		this.TBYLId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYLId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYLId = this.TBYLId;
		location = new System.Drawing.Point(136, 7);
		tBYLId.Location = location;
		this.TBYLId.MaxLength = 2;
		this.TBYLId.Name = "TBYLId";
		this.TBYLId.ReadOnly = true;
		System.Windows.Forms.TextBox tBYLId2 = this.TBYLId;
		size = new System.Drawing.Size(25, 21);
		tBYLId2.Size = size;
		this.TBYLId.TabIndex = 87;
		this.TBYLId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CHVisibleLId.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleLId = this.CHVisibleLId;
		location = new System.Drawing.Point(267, 83);
		cHVisibleLId.Location = location;
		this.CHVisibleLId.Name = "CHVisibleLId";
		System.Windows.Forms.CheckBox cHVisibleLId2 = this.CHVisibleLId;
		size = new System.Drawing.Size(62, 17);
		cHVisibleLId2.Size = size;
		this.CHVisibleLId.TabIndex = 86;
		this.CHVisibleLId.Text = "visible";
		this.CHVisibleLId.UseVisualStyleBackColor = true;
		this.TBAnchoIdL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAnchoIdL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAnchoIdL = this.TBAnchoIdL;
		location = new System.Drawing.Point(79, 32);
		tBAnchoIdL.Location = location;
		this.TBAnchoIdL.MaxLength = 3;
		this.TBAnchoIdL.Name = "TBAnchoIdL";
		System.Windows.Forms.TextBox tBAnchoIdL2 = this.TBAnchoIdL;
		size = new System.Drawing.Size(52, 21);
		tBAnchoIdL2.Size = size;
		this.TBAnchoIdL.TabIndex = 84;
		this.TBXLId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXLId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXLId = this.TBXLId;
		location = new System.Drawing.Point(92, 7);
		tBXLId.Location = location;
		this.TBXLId.MaxLength = 2;
		this.TBXLId.Name = "TBXLId";
		this.TBXLId.ReadOnly = true;
		System.Windows.Forms.TextBox tBXLId2 = this.TBXLId;
		size = new System.Drawing.Size(25, 21);
		tBXLId2.Size = size;
		this.TBXLId.TabIndex = 83;
		this.TBXLId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label27.AutoSize = true;
		System.Windows.Forms.Label label31 = this.Label27;
		location = new System.Drawing.Point(268, 10);
		label31.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label32 = this.Label27;
		size = new System.Drawing.Size(14, 13);
		label32.Size = size;
		this.Label27.TabIndex = 77;
		this.Label27.Text = "Y";
		this.Label28.AutoSize = true;
		System.Windows.Forms.Label label33 = this.Label28;
		location = new System.Drawing.Point(204, 10);
		label33.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label34 = this.Label28;
		size = new System.Drawing.Size(15, 13);
		label34.Size = size;
		this.Label28.TabIndex = 76;
		this.Label28.Text = "X";
		this.ComboBox4.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox4.Enabled = false;
		this.ComboBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox4.FormattingEnabled = true;
		this.ComboBox4.Items.AddRange(new object[7] { "", "0.5", "0.8", "1.0", "1.5", "1.8", "2.0" });
		System.Windows.Forms.ComboBox comboBox = this.ComboBox4;
		location = new System.Drawing.Point(236, 57);
		comboBox.Location = location;
		this.ComboBox4.Name = "ComboBox4";
		System.Windows.Forms.ComboBox comboBox2 = this.ComboBox4;
		size = new System.Drawing.Size(56, 21);
		comboBox2.Size = size;
		this.ComboBox4.TabIndex = 73;
		this.Label35.AutoSize = true;
		this.Label35.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label35 = this.Label35;
		location = new System.Drawing.Point(8, 35);
		label35.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label36 = this.Label35;
		size = new System.Drawing.Size(42, 13);
		label36.Size = size;
		this.Label35.TabIndex = 72;
		this.Label35.Text = "Ancho";
		this.Label63.AutoSize = true;
		this.Label63.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label37 = this.Label63;
		location = new System.Drawing.Point(8, 10);
		label37.Location = location;
		this.Label63.Name = "Label63";
		System.Windows.Forms.Label label38 = this.Label63;
		size = new System.Drawing.Size(53, 13);
		label38.Size = size;
		this.Label63.TabIndex = 71;
		this.Label63.Text = "Posición";
		this.ComboBox5.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox5.Enabled = false;
		this.ComboBox5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox5.FormattingEnabled = true;
		this.ComboBox5.Items.AddRange(new object[3] { "", "continua", "punteada" });
		System.Windows.Forms.ComboBox comboBox3 = this.ComboBox5;
		location = new System.Drawing.Point(79, 57);
		comboBox3.Location = location;
		this.ComboBox5.Name = "ComboBox5";
		System.Windows.Forms.ComboBox comboBox4 = this.ComboBox5;
		size = new System.Drawing.Size(94, 21);
		comboBox4.Size = size;
		this.ComboBox5.TabIndex = 5;
		this.Label64.AutoSize = true;
		this.Label64.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label39 = this.Label64;
		location = new System.Drawing.Point(8, 60);
		label39.Location = location;
		this.Label64.Name = "Label64";
		System.Windows.Forms.Label label40 = this.Label64;
		size = new System.Drawing.Size(37, 13);
		label40.Size = size;
		this.Label64.TabIndex = 4;
		this.Label64.Text = "Estilo";
		this._PanelId.AllowDrop = true;
		this._PanelId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PanelId.Controls.Add(this._Button09);
		this._PanelId.Controls.Add(this._Button08);
		this._PanelId.Controls.Add(this._Button07);
		this._PanelId.Controls.Add(this._Button06);
		this._PanelId.Controls.Add(this._Button00);
		this._PanelId.Controls.Add(this._Button05);
		this._PanelId.Controls.Add(this._Button03);
		this._PanelId.Controls.Add(this._Button04);
		this._PanelId.Controls.Add(this._Button02);
		this._PanelId.Controls.Add(this._Button01);
		System.Windows.Forms.Panel panelId = this._PanelId;
		location = new System.Drawing.Point(21, 17);
		panelId.Location = location;
		this._PanelId.Name = "PanelId";
		System.Windows.Forms.Panel panelId2 = this._PanelId;
		size = new System.Drawing.Size(551, 116);
		panelId2.Size = size;
		this._PanelId.TabIndex = 24;
		this._Button09.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button09.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button09;
		location = new System.Drawing.Point(439, 1);
		button.Location = location;
		this._Button09.Name = "Button09";
		System.Windows.Forms.Button button2 = this._Button09;
		size = new System.Drawing.Size(110, 75);
		button2.Size = size;
		this._Button09.TabIndex = 13;
		this._Button09.Text = "Direccion";
		this._Button09.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button09.UseVisualStyleBackColor = true;
		this._Button09.Visible = false;
		this._Button08.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button08.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this._Button08;
		location = new System.Drawing.Point(112, 55);
		button3.Location = location;
		this._Button08.Name = "Button08";
		System.Windows.Forms.Button button4 = this._Button08;
		size = new System.Drawing.Size(110, 19);
		button4.Size = size;
		this._Button08.TabIndex = 12;
		this._Button08.Text = "Elemento 8";
		this._Button08.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button08.UseVisualStyleBackColor = true;
		this._Button08.Visible = false;
		this._Button07.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button07.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this._Button07;
		location = new System.Drawing.Point(112, 37);
		button5.Location = location;
		this._Button07.Name = "Button07";
		System.Windows.Forms.Button button6 = this._Button07;
		size = new System.Drawing.Size(110, 19);
		button6.Size = size;
		this._Button07.TabIndex = 11;
		this._Button07.Text = "Elemento 7";
		this._Button07.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button07.UseVisualStyleBackColor = true;
		this._Button07.Visible = false;
		this._Button06.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button06.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this._Button06;
		location = new System.Drawing.Point(112, 19);
		button7.Location = location;
		this._Button06.Name = "Button06";
		System.Windows.Forms.Button button8 = this._Button06;
		size = new System.Drawing.Size(110, 19);
		button8.Size = size;
		this._Button06.TabIndex = 10;
		this._Button06.Text = "Elemento 6";
		this._Button06.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button06.UseVisualStyleBackColor = true;
		this._Button06.Visible = false;
		this._Button00.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._Button00.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button00.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this._Button00;
		location = new System.Drawing.Point(330, 1);
		button9.Location = location;
		this._Button00.Name = "Button00";
		System.Windows.Forms.Button button10 = this._Button00;
		size = new System.Drawing.Size(110, 75);
		button10.Size = size;
		this._Button00.TabIndex = 9;
		this._Button00.Text = "Logo";
		this._Button00.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button00.UseVisualStyleBackColor = true;
		this._Button00.Visible = false;
		this._Button05.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button05.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this._Button05;
		location = new System.Drawing.Point(112, 1);
		button11.Location = location;
		this._Button05.Name = "Button05";
		System.Windows.Forms.Button button12 = this._Button05;
		size = new System.Drawing.Size(110, 19);
		button12.Size = size;
		this._Button05.TabIndex = 8;
		this._Button05.Text = "Elemento 5";
		this._Button05.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button05.UseVisualStyleBackColor = true;
		this._Button05.Visible = false;
		this._Button03.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button03.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this._Button03;
		location = new System.Drawing.Point(3, 37);
		button13.Location = location;
		this._Button03.Name = "Button03";
		System.Windows.Forms.Button button14 = this._Button03;
		size = new System.Drawing.Size(110, 19);
		button14.Size = size;
		this._Button03.TabIndex = 7;
		this._Button03.Text = "Elemento 3";
		this._Button03.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button03.UseVisualStyleBackColor = true;
		this._Button03.Visible = false;
		this._Button04.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button04.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this._Button04;
		location = new System.Drawing.Point(3, 55);
		button15.Location = location;
		this._Button04.Name = "Button04";
		System.Windows.Forms.Button button16 = this._Button04;
		size = new System.Drawing.Size(110, 19);
		button16.Size = size;
		this._Button04.TabIndex = 7;
		this._Button04.Text = "Elemento 4";
		this._Button04.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button04.UseVisualStyleBackColor = true;
		this._Button04.Visible = false;
		this._Button02.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button02.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button02.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this._Button02;
		location = new System.Drawing.Point(3, 19);
		button17.Location = location;
		this._Button02.Name = "Button02";
		System.Windows.Forms.Button button18 = this._Button02;
		size = new System.Drawing.Size(110, 19);
		button18.Size = size;
		this._Button02.TabIndex = 6;
		this._Button02.Text = "Elemento 2";
		this._Button02.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button02.UseVisualStyleBackColor = true;
		this._Button02.Visible = false;
		this._Button01.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button01.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button01.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this._Button01;
		location = new System.Drawing.Point(3, 1);
		button19.Location = location;
		this._Button01.Name = "Button01";
		System.Windows.Forms.Button button20 = this._Button01;
		size = new System.Drawing.Size(110, 19);
		button20.Size = size;
		this._Button01.TabIndex = 5;
		this._Button01.Text = "Elemento 1";
		this._Button01.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button01.UseVisualStyleBackColor = true;
		this._Button01.Visible = false;
		this._CHNoVisiblesI.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoVisiblesI = this._CHNoVisiblesI;
		location = new System.Drawing.Point(608, 154);
		cHNoVisiblesI.Location = location;
		this._CHNoVisiblesI.Name = "CHNoVisiblesI";
		System.Windows.Forms.CheckBox cHNoVisiblesI2 = this._CHNoVisiblesI;
		size = new System.Drawing.Size(86, 17);
		cHNoVisiblesI2.Size = size;
		this._CHNoVisiblesI.TabIndex = 121;
		this._CHNoVisiblesI.Text = "no visibles";
		this._CHNoVisiblesI.UseVisualStyleBackColor = true;
		this._chkSin.AutoSize = true;
		this._chkSin.Enabled = false;
		System.Windows.Forms.CheckBox checkBox = this._chkSin;
		location = new System.Drawing.Point(21, 146);
		checkBox.Location = location;
		this._chkSin.Name = "chkSin";
		System.Windows.Forms.CheckBox checkBox2 = this._chkSin;
		size = new System.Drawing.Size(105, 17);
		checkBox2.Size = size;
		this._chkSin.TabIndex = 118;
		this._chkSin.Text = "sin membrete";
		this._chkSin.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCancelarI = this._BCancelarI;
		location = new System.Drawing.Point(865, 151);
		bCancelarI.Location = location;
		this._BCancelarI.Name = "BCancelarI";
		System.Windows.Forms.Button bCancelarI2 = this._BCancelarI;
		size = new System.Drawing.Size(69, 22);
		bCancelarI2.Size = size;
		this._BCancelarI.TabIndex = 77;
		this._BCancelarI.Text = "Cancelar";
		this._BCancelarI.UseVisualStyleBackColor = true;
		this._BCancelarI.Visible = false;
		System.Windows.Forms.Button bModificarI = this._BModificarI;
		location = new System.Drawing.Point(705, 151);
		bModificarI.Location = location;
		this._BModificarI.Name = "BModificarI";
		System.Windows.Forms.Button bModificarI2 = this._BModificarI;
		size = new System.Drawing.Size(77, 22);
		bModificarI2.Size = size;
		this._BModificarI.TabIndex = 78;
		this._BModificarI.Text = "Modificar";
		this._BModificarI.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarI = this._BAceptarI;
		location = new System.Drawing.Point(788, 151);
		bAceptarI.Location = location;
		this._BAceptarI.Name = "BAceptarI";
		System.Windows.Forms.Button bAceptarI2 = this._BAceptarI;
		size = new System.Drawing.Size(69, 22);
		bAceptarI2.Size = size;
		this._BAceptarI.TabIndex = 76;
		this._BAceptarI.Text = "Aceptar";
		this._BAceptarI.UseVisualStyleBackColor = true;
		this._BAceptarI.Visible = false;
		this.LPropiedadesI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedadesI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedadesI = this.LPropiedadesI;
		location = new System.Drawing.Point(594, 17);
		lPropiedadesI.Location = location;
		this.LPropiedadesI.Name = "LPropiedadesI";
		System.Windows.Forms.Label lPropiedadesI2 = this.LPropiedadesI;
		size = new System.Drawing.Size(343, 18);
		lPropiedadesI2.Size = size;
		this.LPropiedadesI.TabIndex = 114;
		this.LPropiedadesI.Text = "Propiedades";
		this.LPropiedadesI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PIdB.BackColor = System.Drawing.Color.Transparent;
		this.PIdB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PIdB.Controls.Add(this._CHSubrayadoBId);
		this.PIdB.Controls.Add(this.Label20);
		this.PIdB.Controls.Add(this._CBYBId);
		this.PIdB.Controls.Add(this._CBXBId);
		this.PIdB.Controls.Add(this.Label19);
		this.PIdB.Controls.Add(this.Label18);
		this.PIdB.Controls.Add(this.TBYBId);
		this.PIdB.Controls.Add(this._CHVisibleBId);
		this.PIdB.Controls.Add(this._CHCentradoBId);
		this.PIdB.Controls.Add(this._TBContenidoBId);
		this.PIdB.Controls.Add(this.TBXBId);
		this.PIdB.Controls.Add(this._CBTipoBId);
		this.PIdB.Controls.Add(this.Label4);
		this.PIdB.Controls.Add(this.Label1);
		this.PIdB.Controls.Add(this._CBTamanoBId);
		this.PIdB.Controls.Add(this.Label7);
		this.PIdB.Controls.Add(this.Label6);
		this.PIdB.Controls.Add(this._CBFuenteBId);
		this.PIdB.Controls.Add(this.Label3);
		this.PIdB.Enabled = false;
		System.Windows.Forms.Panel pIdB = this.PIdB;
		location = new System.Drawing.Point(594, 34);
		pIdB.Location = location;
		this.PIdB.Name = "PIdB";
		System.Windows.Forms.Panel pIdB2 = this.PIdB;
		size = new System.Drawing.Size(343, 105);
		pIdB2.Size = size;
		this.PIdB.TabIndex = 113;
		this._CHSubrayadoBId.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoBId = this._CHSubrayadoBId;
		location = new System.Drawing.Point(168, 83);
		cHSubrayadoBId.Location = location;
		this._CHSubrayadoBId.Name = "CHSubrayadoBId";
		System.Windows.Forms.CheckBox cHSubrayadoBId2 = this._CHSubrayadoBId;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoBId2.Size = size;
		this._CHSubrayadoBId.TabIndex = 93;
		this._CHSubrayadoBId.Text = "subrayado";
		this._CHSubrayadoBId.UseVisualStyleBackColor = true;
		this.Label20.AutoSize = true;
		this.Label20.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label41 = this.Label20;
		location = new System.Drawing.Point(162, 10);
		label41.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label42 = this.Label20;
		size = new System.Drawing.Size(43, 13);
		label42.Size = size;
		this.Label20.TabIndex = 92;
		this.Label20.Text = "Ajuste";
		this._CBYBId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYBId.FormattingEnabled = true;
		this._CBYBId.Items.AddRange(new object[10] { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9" });
		System.Windows.Forms.ComboBox cBYBId = this._CBYBId;
		location = new System.Drawing.Point(283, 7);
		cBYBId.Location = location;
		this._CBYBId.Name = "CBYBId";
		System.Windows.Forms.ComboBox cBYBId2 = this._CBYBId;
		size = new System.Drawing.Size(44, 21);
		cBYBId2.Size = size;
		this._CBYBId.TabIndex = 91;
		this._CBXBId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXBId.FormattingEnabled = true;
		this._CBXBId.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXBId = this._CBXBId;
		location = new System.Drawing.Point(221, 7);
		cBXBId.Location = location;
		this._CBXBId.Name = "CBXBId";
		System.Windows.Forms.ComboBox cBXBId2 = this._CBXBId;
		size = new System.Drawing.Size(44, 21);
		cBXBId2.Size = size;
		this._CBXBId.TabIndex = 90;
		this.Label19.AutoSize = true;
		System.Windows.Forms.Label label43 = this.Label19;
		location = new System.Drawing.Point(121, 10);
		label43.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label44 = this.Label19;
		size = new System.Drawing.Size(14, 13);
		label44.Size = size;
		this.Label19.TabIndex = 89;
		this.Label19.Text = "Y";
		this.Label18.AutoSize = true;
		System.Windows.Forms.Label label45 = this.Label18;
		location = new System.Drawing.Point(76, 10);
		label45.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label46 = this.Label18;
		size = new System.Drawing.Size(15, 13);
		label46.Size = size;
		this.Label18.TabIndex = 88;
		this.Label18.Text = "X";
		this.TBYBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYBId = this.TBYBId;
		location = new System.Drawing.Point(136, 7);
		tBYBId.Location = location;
		this.TBYBId.MaxLength = 2;
		this.TBYBId.Name = "TBYBId";
		this.TBYBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBYBId2 = this.TBYBId;
		size = new System.Drawing.Size(25, 21);
		tBYBId2.Size = size;
		this.TBYBId.TabIndex = 87;
		this.TBYBId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleBId.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleBId = this._CHVisibleBId;
		location = new System.Drawing.Point(267, 83);
		cHVisibleBId.Location = location;
		this._CHVisibleBId.Name = "CHVisibleBId";
		System.Windows.Forms.CheckBox cHVisibleBId2 = this._CHVisibleBId;
		size = new System.Drawing.Size(62, 17);
		cHVisibleBId2.Size = size;
		this._CHVisibleBId.TabIndex = 86;
		this._CHVisibleBId.Text = "visible";
		this._CHVisibleBId.UseVisualStyleBackColor = true;
		this._CHCentradoBId.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentradoBId = this._CHCentradoBId;
		location = new System.Drawing.Point(80, 83);
		cHCentradoBId.Location = location;
		this._CHCentradoBId.Name = "CHCentradoBId";
		System.Windows.Forms.CheckBox cHCentradoBId2 = this._CHCentradoBId;
		size = new System.Drawing.Size(76, 17);
		cHCentradoBId2.Size = size;
		this._CHCentradoBId.TabIndex = 85;
		this._CHCentradoBId.Text = "centrado";
		this._CHCentradoBId.UseVisualStyleBackColor = true;
		this._TBContenidoBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoBId = this._TBContenidoBId;
		location = new System.Drawing.Point(79, 32);
		tBContenidoBId.Location = location;
		this._TBContenidoBId.MaxLength = 50;
		this._TBContenidoBId.Name = "TBContenidoBId";
		System.Windows.Forms.TextBox tBContenidoBId2 = this._TBContenidoBId;
		size = new System.Drawing.Size(248, 21);
		tBContenidoBId2.Size = size;
		this._TBContenidoBId.TabIndex = 84;
		this.TBXBId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXBId = this.TBXBId;
		location = new System.Drawing.Point(92, 7);
		tBXBId.Location = location;
		this.TBXBId.MaxLength = 2;
		this.TBXBId.Name = "TBXBId";
		this.TBXBId.ReadOnly = true;
		System.Windows.Forms.TextBox tBXBId2 = this.TBXBId;
		size = new System.Drawing.Size(25, 21);
		tBXBId2.Size = size;
		this.TBXBId.TabIndex = 83;
		this.TBXBId.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoBId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoBId.FormattingEnabled = true;
		this._CBTipoBId.Items.AddRange(new object[5] { "", "normal", "negrita", "cursiva", "cursiva+n" });
		System.Windows.Forms.ComboBox cBTipoBId = this._CBTipoBId;
		location = new System.Drawing.Point(179, 57);
		cBTipoBId.Location = location;
		this._CBTipoBId.Name = "CBTipoBId";
		System.Windows.Forms.ComboBox cBTipoBId2 = this._CBTipoBId;
		size = new System.Drawing.Size(85, 21);
		cBTipoBId2.Size = size;
		this._CBTipoBId.TabIndex = 82;
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label47 = this.Label4;
		location = new System.Drawing.Point(268, 10);
		label47.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label48 = this.Label4;
		size = new System.Drawing.Size(14, 13);
		label48.Size = size;
		this.Label4.TabIndex = 77;
		this.Label4.Text = "Y";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label49 = this.Label1;
		location = new System.Drawing.Point(204, 10);
		label49.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label50 = this.Label1;
		size = new System.Drawing.Size(15, 13);
		label50.Size = size;
		this.Label1.TabIndex = 76;
		this.Label1.Text = "X";
		this._CBTamanoBId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoBId.FormattingEnabled = true;
		this._CBTamanoBId.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoBId = this._CBTamanoBId;
		location = new System.Drawing.Point(271, 57);
		cBTamanoBId.Location = location;
		this._CBTamanoBId.Name = "CBTamanoBId";
		System.Windows.Forms.ComboBox cBTamanoBId2 = this._CBTamanoBId;
		size = new System.Drawing.Size(56, 21);
		cBTamanoBId2.Size = size;
		this._CBTamanoBId.TabIndex = 73;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label51 = this.Label7;
		location = new System.Drawing.Point(8, 35);
		label51.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label52 = this.Label7;
		size = new System.Drawing.Size(65, 13);
		label52.Size = size;
		this.Label7.TabIndex = 72;
		this.Label7.Text = "Contenido";
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label53 = this.Label6;
		location = new System.Drawing.Point(8, 10);
		label53.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label54 = this.Label6;
		size = new System.Drawing.Size(53, 13);
		label54.Size = size;
		this.Label6.TabIndex = 71;
		this.Label6.Text = "Posición";
		this._CBFuenteBId.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteBId.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteBId.FormattingEnabled = true;
		this._CBFuenteBId.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteBId = this._CBFuenteBId;
		location = new System.Drawing.Point(79, 57);
		cBFuenteBId.Location = location;
		this._CBFuenteBId.Name = "CBFuenteBId";
		System.Windows.Forms.ComboBox cBFuenteBId2 = this._CBFuenteBId;
		size = new System.Drawing.Size(94, 21);
		cBFuenteBId2.Size = size;
		this._CBFuenteBId.TabIndex = 5;
		this.Label3.AutoSize = true;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label3;
		location = new System.Drawing.Point(8, 60);
		label55.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label56 = this.Label3;
		size = new System.Drawing.Size(45, 13);
		label56.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Fuente";
		this.GroupBox1.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox1.Controls.Add(this.PEncR);
		this.GroupBox1.Controls.Add(this.PEncL);
		this.GroupBox1.Controls.Add(this._BMostrarE);
		this.GroupBox1.Controls.Add(this._PanelEnc);
		this.GroupBox1.Controls.Add(this._CHNoVisiblesE);
		this.GroupBox1.Controls.Add(this.LPropiedadesE);
		this.GroupBox1.Controls.Add(this.PEncB);
		this.GroupBox1.Controls.Add(this._BCancelarE);
		this.GroupBox1.Controls.Add(this._BModificarE);
		this.GroupBox1.Controls.Add(this._BAceptarE);
		System.Windows.Forms.GroupBox groupBox = this.GroupBox1;
		location = new System.Drawing.Point(26, 249);
		groupBox.Location = location;
		this.GroupBox1.Name = "GroupBox1";
		System.Windows.Forms.GroupBox groupBox2 = this.GroupBox1;
		size = new System.Drawing.Size(956, 208);
		groupBox2.Size = size;
		this.GroupBox1.TabIndex = 113;
		this.GroupBox1.TabStop = false;
		this.GroupBox1.Text = "Encabezado";
		System.Windows.Forms.Button bMostrarE = this._BMostrarE;
		location = new System.Drawing.Point(858, 183);
		bMostrarE.Location = location;
		this._BMostrarE.Name = "BMostrarE";
		System.Windows.Forms.Button bMostrarE2 = this._BMostrarE;
		size = new System.Drawing.Size(77, 22);
		bMostrarE2.Size = size;
		this._BMostrarE.TabIndex = 221;
		this._BMostrarE.Text = "Mostrar";
		this._BMostrarE.UseVisualStyleBackColor = true;
		this.PEncR.BackColor = System.Drawing.Color.Transparent;
		this.PEncR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncR.Controls.Add(this._TBMaxREncB);
		this.PEncR.Controls.Add(this._CBSepX);
		this.PEncR.Controls.Add(this.Label2);
		this.PEncR.Controls.Add(this._CBOrigen);
		this.PEncR.Controls.Add(this._CHSubrayadoREncB);
		this.PEncR.Controls.Add(this._CHVisibleREncB);
		this.PEncR.Controls.Add(this._CBTipoREncB);
		this.PEncR.Controls.Add(this._CBTamanoREncB);
		this.PEncR.Controls.Add(this.Label48);
		this.PEncR.Controls.Add(this._CBFuenteREncB);
		this.PEncR.Controls.Add(this.Label49);
		this.PEncR.Controls.Add(this._CHSubrayadoREncA);
		this.PEncR.Controls.Add(this.Label40);
		this.PEncR.Controls.Add(this._CBYREnc);
		this.PEncR.Controls.Add(this._CBXREnc);
		this.PEncR.Controls.Add(this.Label41);
		this.PEncR.Controls.Add(this.Label42);
		this.PEncR.Controls.Add(this.TBYREnc);
		this.PEncR.Controls.Add(this._CHVisibleREncA);
		this.PEncR.Controls.Add(this._TBContenidoREnc);
		this.PEncR.Controls.Add(this.TBXREnc);
		this.PEncR.Controls.Add(this._CBTipoREncA);
		this.PEncR.Controls.Add(this.Label43);
		this.PEncR.Controls.Add(this.Label44);
		this.PEncR.Controls.Add(this._CBTamanoREncA);
		this.PEncR.Controls.Add(this.Label45);
		this.PEncR.Controls.Add(this.Label46);
		this.PEncR.Controls.Add(this._CBFuenteREncA);
		this.PEncR.Controls.Add(this.Label47);
		this.PEncR.Enabled = false;
		System.Windows.Forms.Panel pEncR = this.PEncR;
		location = new System.Drawing.Point(254, 34);
		pEncR.Location = location;
		this.PEncR.Name = "PEncR";
		System.Windows.Forms.Panel pEncR2 = this.PEncR;
		size = new System.Drawing.Size(343, 148);
		pEncR2.Size = size;
		this.PEncR.TabIndex = 116;
		this.PEncR.Visible = false;
		this._TBMaxREncB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBMaxREncB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMaxREncB = this._TBMaxREncB;
		location = new System.Drawing.Point(133, 122);
		tBMaxREncB.Location = location;
		this._TBMaxREncB.MaxLength = 2;
		this._TBMaxREncB.Name = "TBMaxREncB";
		System.Windows.Forms.TextBox tBMaxREncB2 = this._TBMaxREncB;
		size = new System.Drawing.Size(32, 21);
		tBMaxREncB2.Size = size;
		this._TBMaxREncB.TabIndex = 105;
		this._TBMaxREncB.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBSepX.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBSepX.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBSepX.FormattingEnabled = true;
		this._CBSepX.Items.AddRange(new object[12]
		{
			"", "5", "6", "7", "8", "9", "10", "11", "12", "13",
			"14", "15"
		});
		System.Windows.Forms.ComboBox cBSepX = this._CBSepX;
		location = new System.Drawing.Point(113, 76);
		cBSepX.Location = location;
		this._CBSepX.Name = "CBSepX";
		System.Windows.Forms.ComboBox cBSepX2 = this._CBSepX;
		size = new System.Drawing.Size(52, 21);
		cBSepX2.Size = size;
		this._CBSepX.TabIndex = 104;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label57 = this.Label2;
		location = new System.Drawing.Point(9, 79);
		label57.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label58 = this.Label2;
		size = new System.Drawing.Size(83, 13);
		label58.Size = size;
		this.Label2.TabIndex = 103;
		this.Label2.Text = "Separación X";
		this._CBOrigen.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBOrigen.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBOrigen.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBOrigen = this._CBOrigen;
		location = new System.Drawing.Point(79, 30);
		cBOrigen.Location = location;
		this._CBOrigen.Name = "CBOrigen";
		System.Windows.Forms.ComboBox cBOrigen2 = this._CBOrigen;
		size = new System.Drawing.Size(118, 21);
		cBOrigen2.Size = size;
		this._CBOrigen.TabIndex = 102;
		this._CHSubrayadoREncB.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoREncB = this._CHSubrayadoREncB;
		location = new System.Drawing.Point(176, 122);
		cHSubrayadoREncB.Location = location;
		this._CHSubrayadoREncB.Name = "CHSubrayadoREncB";
		System.Windows.Forms.CheckBox cHSubrayadoREncB2 = this._CHSubrayadoREncB;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoREncB2.Size = size;
		this._CHSubrayadoREncB.TabIndex = 101;
		this._CHSubrayadoREncB.Text = "subrayado";
		this._CHSubrayadoREncB.UseVisualStyleBackColor = true;
		this._CHVisibleREncB.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleREncB = this._CHVisibleREncB;
		location = new System.Drawing.Point(269, 122);
		cHVisibleREncB.Location = location;
		this._CHVisibleREncB.Name = "CHVisibleREncB";
		System.Windows.Forms.CheckBox cHVisibleREncB2 = this._CHVisibleREncB;
		size = new System.Drawing.Size(62, 17);
		cHVisibleREncB2.Size = size;
		this._CHVisibleREncB.TabIndex = 100;
		this._CHVisibleREncB.Text = "visible";
		this._CHVisibleREncB.UseVisualStyleBackColor = true;
		this._CBTipoREncB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoREncB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoREncB.FormattingEnabled = true;
		this._CBTipoREncB.Items.AddRange(new object[5] { "", "normal", "negrita", "cursiva", "cursiva+n" });
		System.Windows.Forms.ComboBox cBTipoREncB = this._CBTipoREncB;
		location = new System.Drawing.Point(180, 99);
		cBTipoREncB.Location = location;
		this._CBTipoREncB.Name = "CBTipoREncB";
		System.Windows.Forms.ComboBox cBTipoREncB2 = this._CBTipoREncB;
		size = new System.Drawing.Size(85, 21);
		cBTipoREncB2.Size = size;
		this._CBTipoREncB.TabIndex = 98;
		this._CBTamanoREncB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoREncB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoREncB.FormattingEnabled = true;
		this._CBTamanoREncB.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoREncB = this._CBTamanoREncB;
		location = new System.Drawing.Point(272, 99);
		cBTamanoREncB.Location = location;
		this._CBTamanoREncB.Name = "CBTamanoREncB";
		System.Windows.Forms.ComboBox cBTamanoREncB2 = this._CBTamanoREncB;
		size = new System.Drawing.Size(55, 21);
		cBTamanoREncB2.Size = size;
		this._CBTamanoREncB.TabIndex = 97;
		this.Label48.AutoSize = true;
		this.Label48.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label59 = this.Label48;
		location = new System.Drawing.Point(8, 123);
		label59.Location = location;
		this.Label48.Name = "Label48";
		System.Windows.Forms.Label label60 = this.Label48;
		size = new System.Drawing.Size(122, 13);
		label60.Size = size;
		this.Label48.TabIndex = 96;
		this.Label48.Text = "máx. car. Contenido";
		this._CBFuenteREncB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteREncB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteREncB.FormattingEnabled = true;
		this._CBFuenteREncB.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteREncB = this._CBFuenteREncB;
		location = new System.Drawing.Point(80, 99);
		cBFuenteREncB.Location = location;
		this._CBFuenteREncB.Name = "CBFuenteREncB";
		System.Windows.Forms.ComboBox cBFuenteREncB2 = this._CBFuenteREncB;
		size = new System.Drawing.Size(94, 21);
		cBFuenteREncB2.Size = size;
		this._CBFuenteREncB.TabIndex = 95;
		this.Label49.AutoSize = true;
		this.Label49.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label61 = this.Label49;
		location = new System.Drawing.Point(9, 102);
		label61.Location = location;
		this.Label49.Name = "Label49";
		System.Windows.Forms.Label label62 = this.Label49;
		size = new System.Drawing.Size(45, 13);
		label62.Size = size;
		this.Label49.TabIndex = 94;
		this.Label49.Text = "Fuente";
		this._CHSubrayadoREncA.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoREncA = this._CHSubrayadoREncA;
		location = new System.Drawing.Point(175, 76);
		cHSubrayadoREncA.Location = location;
		this._CHSubrayadoREncA.Name = "CHSubrayadoREncA";
		System.Windows.Forms.CheckBox cHSubrayadoREncA2 = this._CHSubrayadoREncA;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoREncA2.Size = size;
		this._CHSubrayadoREncA.TabIndex = 93;
		this._CHSubrayadoREncA.Text = "subrayado";
		this._CHSubrayadoREncA.UseVisualStyleBackColor = true;
		this.Label40.AutoSize = true;
		this.Label40.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label63 = this.Label40;
		location = new System.Drawing.Point(164, 10);
		label63.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label64 = this.Label40;
		size = new System.Drawing.Size(43, 13);
		label64.Size = size;
		this.Label40.TabIndex = 92;
		this.Label40.Text = "Ajuste";
		this._CBYREnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYREnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYREnc.FormattingEnabled = true;
		this._CBYREnc.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBYREnc = this._CBYREnc;
		location = new System.Drawing.Point(283, 7);
		cBYREnc.Location = location;
		this._CBYREnc.Name = "CBYREnc";
		System.Windows.Forms.ComboBox cBYREnc2 = this._CBYREnc;
		size = new System.Drawing.Size(44, 21);
		cBYREnc2.Size = size;
		this._CBYREnc.TabIndex = 91;
		this._CBXREnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXREnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXREnc.FormattingEnabled = true;
		this._CBXREnc.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXREnc = this._CBXREnc;
		location = new System.Drawing.Point(221, 7);
		cBXREnc.Location = location;
		this._CBXREnc.Name = "CBXREnc";
		System.Windows.Forms.ComboBox cBXREnc2 = this._CBXREnc;
		size = new System.Drawing.Size(44, 21);
		cBXREnc2.Size = size;
		this._CBXREnc.TabIndex = 90;
		this.Label41.AutoSize = true;
		System.Windows.Forms.Label label65 = this.Label41;
		location = new System.Drawing.Point(121, 10);
		label65.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label66 = this.Label41;
		size = new System.Drawing.Size(14, 13);
		label66.Size = size;
		this.Label41.TabIndex = 89;
		this.Label41.Text = "Y";
		this.Label42.AutoSize = true;
		System.Windows.Forms.Label label67 = this.Label42;
		location = new System.Drawing.Point(76, 10);
		label67.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label68 = this.Label42;
		size = new System.Drawing.Size(15, 13);
		label68.Size = size;
		this.Label42.TabIndex = 88;
		this.Label42.Text = "X";
		this.TBYREnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYREnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYREnc = this.TBYREnc;
		location = new System.Drawing.Point(136, 7);
		tBYREnc.Location = location;
		this.TBYREnc.MaxLength = 2;
		this.TBYREnc.Name = "TBYREnc";
		this.TBYREnc.ReadOnly = true;
		System.Windows.Forms.TextBox tBYREnc2 = this.TBYREnc;
		size = new System.Drawing.Size(25, 21);
		tBYREnc2.Size = size;
		this.TBYREnc.TabIndex = 87;
		this.TBYREnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleREncA.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleREncA = this._CHVisibleREncA;
		location = new System.Drawing.Point(268, 76);
		cHVisibleREncA.Location = location;
		this._CHVisibleREncA.Name = "CHVisibleREncA";
		System.Windows.Forms.CheckBox cHVisibleREncA2 = this._CHVisibleREncA;
		size = new System.Drawing.Size(62, 17);
		cHVisibleREncA2.Size = size;
		this._CHVisibleREncA.TabIndex = 86;
		this._CHVisibleREncA.Text = "visible";
		this._CHVisibleREncA.UseVisualStyleBackColor = true;
		this._TBContenidoREnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoREnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoREnc = this._TBContenidoREnc;
		location = new System.Drawing.Point(202, 30);
		tBContenidoREnc.Location = location;
		this._TBContenidoREnc.MaxLength = 50;
		this._TBContenidoREnc.Name = "TBContenidoREnc";
		System.Windows.Forms.TextBox tBContenidoREnc2 = this._TBContenidoREnc;
		size = new System.Drawing.Size(125, 21);
		tBContenidoREnc2.Size = size;
		this._TBContenidoREnc.TabIndex = 84;
		this.TBXREnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXREnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXREnc = this.TBXREnc;
		location = new System.Drawing.Point(92, 7);
		tBXREnc.Location = location;
		this.TBXREnc.MaxLength = 2;
		this.TBXREnc.Name = "TBXREnc";
		this.TBXREnc.ReadOnly = true;
		System.Windows.Forms.TextBox tBXREnc2 = this.TBXREnc;
		size = new System.Drawing.Size(25, 21);
		tBXREnc2.Size = size;
		this.TBXREnc.TabIndex = 83;
		this.TBXREnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoREncA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoREncA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoREncA.FormattingEnabled = true;
		this._CBTipoREncA.Items.AddRange(new object[5] { "", "normal", "negrita", "cursiva", "cursiva+n" });
		System.Windows.Forms.ComboBox cBTipoREncA = this._CBTipoREncA;
		location = new System.Drawing.Point(179, 53);
		cBTipoREncA.Location = location;
		this._CBTipoREncA.Name = "CBTipoREncA";
		System.Windows.Forms.ComboBox cBTipoREncA2 = this._CBTipoREncA;
		size = new System.Drawing.Size(85, 21);
		cBTipoREncA2.Size = size;
		this._CBTipoREncA.TabIndex = 82;
		this.Label43.AutoSize = true;
		System.Windows.Forms.Label label69 = this.Label43;
		location = new System.Drawing.Point(267, 10);
		label69.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label70 = this.Label43;
		size = new System.Drawing.Size(14, 13);
		label70.Size = size;
		this.Label43.TabIndex = 77;
		this.Label43.Text = "Y";
		this.Label44.AutoSize = true;
		System.Windows.Forms.Label label71 = this.Label44;
		location = new System.Drawing.Point(204, 10);
		label71.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label72 = this.Label44;
		size = new System.Drawing.Size(15, 13);
		label72.Size = size;
		this.Label44.TabIndex = 76;
		this.Label44.Text = "X";
		this._CBTamanoREncA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoREncA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoREncA.FormattingEnabled = true;
		this._CBTamanoREncA.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoREncA = this._CBTamanoREncA;
		location = new System.Drawing.Point(271, 53);
		cBTamanoREncA.Location = location;
		this._CBTamanoREncA.Name = "CBTamanoREncA";
		System.Windows.Forms.ComboBox cBTamanoREncA2 = this._CBTamanoREncA;
		size = new System.Drawing.Size(56, 21);
		cBTamanoREncA2.Size = size;
		this._CBTamanoREncA.TabIndex = 73;
		this.Label45.AutoSize = true;
		this.Label45.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label73 = this.Label45;
		location = new System.Drawing.Point(8, 33);
		label73.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label74 = this.Label45;
		size = new System.Drawing.Size(45, 13);
		label74.Size = size;
		this.Label45.TabIndex = 72;
		this.Label45.Text = "Origen";
		this.Label46.AutoSize = true;
		this.Label46.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label75 = this.Label46;
		location = new System.Drawing.Point(8, 10);
		label75.Location = location;
		this.Label46.Name = "Label46";
		System.Windows.Forms.Label label76 = this.Label46;
		size = new System.Drawing.Size(53, 13);
		label76.Size = size;
		this.Label46.TabIndex = 71;
		this.Label46.Text = "Posición";
		this._CBFuenteREncA.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteREncA.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteREncA.FormattingEnabled = true;
		this._CBFuenteREncA.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteREncA = this._CBFuenteREncA;
		location = new System.Drawing.Point(79, 53);
		cBFuenteREncA.Location = location;
		this._CBFuenteREncA.Name = "CBFuenteREncA";
		System.Windows.Forms.ComboBox cBFuenteREncA2 = this._CBFuenteREncA;
		size = new System.Drawing.Size(94, 21);
		cBFuenteREncA2.Size = size;
		this._CBFuenteREncA.TabIndex = 5;
		this.Label47.AutoSize = true;
		this.Label47.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label77 = this.Label47;
		location = new System.Drawing.Point(8, 56);
		label77.Location = location;
		this.Label47.Name = "Label47";
		System.Windows.Forms.Label label78 = this.Label47;
		size = new System.Drawing.Size(45, 13);
		label78.Size = size;
		this.Label47.TabIndex = 4;
		this.Label47.Text = "Fuente";
		this.PEncL.BackColor = System.Drawing.Color.Transparent;
		this.PEncL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncL.Controls.Add(this.Label67);
		this.PEncL.Controls.Add(this._TBAltoLEnc);
		this.PEncL.Controls.Add(this.Label68);
		this.PEncL.Controls.Add(this.Label69);
		this.PEncL.Controls.Add(this._CBYLEnc);
		this.PEncL.Controls.Add(this._CBXLEnc);
		this.PEncL.Controls.Add(this.Label70);
		this.PEncL.Controls.Add(this.Label71);
		this.PEncL.Controls.Add(this.TBYLEnc);
		this.PEncL.Controls.Add(this._CHVisibleLEnc);
		this.PEncL.Controls.Add(this._TBAnchoLEnc);
		this.PEncL.Controls.Add(this.TBXLEnc);
		this.PEncL.Controls.Add(this.Label72);
		this.PEncL.Controls.Add(this.Label73);
		this.PEncL.Controls.Add(this.ComboBox3);
		this.PEncL.Controls.Add(this.Label74);
		this.PEncL.Controls.Add(this.Label75);
		this.PEncL.Controls.Add(this.ComboBox6);
		this.PEncL.Controls.Add(this.Label76);
		this.PEncL.Enabled = false;
		System.Windows.Forms.Panel pEncL = this.PEncL;
		location = new System.Drawing.Point(254, 20);
		pEncL.Location = location;
		this.PEncL.Name = "PEncL";
		System.Windows.Forms.Panel pEncL2 = this.PEncL;
		size = new System.Drawing.Size(343, 105);
		pEncL2.Size = size;
		this.PEncL.TabIndex = 123;
		this.PEncL.Visible = false;
		this.Label67.AutoSize = true;
		this.Label67.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label79 = this.Label67;
		location = new System.Drawing.Point(187, 60);
		label79.Location = location;
		this.Label67.Name = "Label67";
		System.Windows.Forms.Label label80 = this.Label67;
		size = new System.Drawing.Size(46, 13);
		label80.Size = size;
		this.Label67.TabIndex = 96;
		this.Label67.Text = "Grosor";
		this._TBAltoLEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAltoLEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAltoLEnc = this._TBAltoLEnc;
		location = new System.Drawing.Point(184, 32);
		tBAltoLEnc.Location = location;
		this._TBAltoLEnc.MaxLength = 3;
		this._TBAltoLEnc.Name = "TBAltoLEnc";
		System.Windows.Forms.TextBox tBAltoLEnc2 = this._TBAltoLEnc;
		size = new System.Drawing.Size(52, 21);
		tBAltoLEnc2.Size = size;
		this._TBAltoLEnc.TabIndex = 95;
		this.Label68.AutoSize = true;
		this.Label68.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label81 = this.Label68;
		location = new System.Drawing.Point(150, 35);
		label81.Location = location;
		this.Label68.Name = "Label68";
		System.Windows.Forms.Label label82 = this.Label68;
		size = new System.Drawing.Size(29, 13);
		label82.Size = size;
		this.Label68.TabIndex = 94;
		this.Label68.Text = "Alto";
		this.Label69.AutoSize = true;
		this.Label69.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label83 = this.Label69;
		location = new System.Drawing.Point(162, 10);
		label83.Location = location;
		this.Label69.Name = "Label69";
		System.Windows.Forms.Label label84 = this.Label69;
		size = new System.Drawing.Size(43, 13);
		label84.Size = size;
		this.Label69.TabIndex = 92;
		this.Label69.Text = "Ajuste";
		this._CBYLEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYLEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYLEnc.FormattingEnabled = true;
		this._CBYLEnc.Items.AddRange(new object[40]
		{
			"", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19"
		});
		System.Windows.Forms.ComboBox cBYLEnc = this._CBYLEnc;
		location = new System.Drawing.Point(283, 7);
		cBYLEnc.Location = location;
		this._CBYLEnc.Name = "CBYLEnc";
		System.Windows.Forms.ComboBox cBYLEnc2 = this._CBYLEnc;
		size = new System.Drawing.Size(44, 21);
		cBYLEnc2.Size = size;
		this._CBYLEnc.TabIndex = 91;
		this._CBXLEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXLEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXLEnc.FormattingEnabled = true;
		this._CBXLEnc.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXLEnc = this._CBXLEnc;
		location = new System.Drawing.Point(221, 7);
		cBXLEnc.Location = location;
		this._CBXLEnc.Name = "CBXLEnc";
		System.Windows.Forms.ComboBox cBXLEnc2 = this._CBXLEnc;
		size = new System.Drawing.Size(44, 21);
		cBXLEnc2.Size = size;
		this._CBXLEnc.TabIndex = 90;
		this.Label70.AutoSize = true;
		System.Windows.Forms.Label label85 = this.Label70;
		location = new System.Drawing.Point(121, 10);
		label85.Location = location;
		this.Label70.Name = "Label70";
		System.Windows.Forms.Label label86 = this.Label70;
		size = new System.Drawing.Size(14, 13);
		label86.Size = size;
		this.Label70.TabIndex = 89;
		this.Label70.Text = "Y";
		this.Label71.AutoSize = true;
		System.Windows.Forms.Label label87 = this.Label71;
		location = new System.Drawing.Point(76, 10);
		label87.Location = location;
		this.Label71.Name = "Label71";
		System.Windows.Forms.Label label88 = this.Label71;
		size = new System.Drawing.Size(15, 13);
		label88.Size = size;
		this.Label71.TabIndex = 88;
		this.Label71.Text = "X";
		this.TBYLEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYLEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYLEnc = this.TBYLEnc;
		location = new System.Drawing.Point(136, 7);
		tBYLEnc.Location = location;
		this.TBYLEnc.MaxLength = 2;
		this.TBYLEnc.Name = "TBYLEnc";
		this.TBYLEnc.ReadOnly = true;
		System.Windows.Forms.TextBox tBYLEnc2 = this.TBYLEnc;
		size = new System.Drawing.Size(25, 21);
		tBYLEnc2.Size = size;
		this.TBYLEnc.TabIndex = 87;
		this.TBYLEnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleLEnc.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleLEnc = this._CHVisibleLEnc;
		location = new System.Drawing.Point(267, 83);
		cHVisibleLEnc.Location = location;
		this._CHVisibleLEnc.Name = "CHVisibleLEnc";
		System.Windows.Forms.CheckBox cHVisibleLEnc2 = this._CHVisibleLEnc;
		size = new System.Drawing.Size(62, 17);
		cHVisibleLEnc2.Size = size;
		this._CHVisibleLEnc.TabIndex = 86;
		this._CHVisibleLEnc.Text = "visible";
		this._CHVisibleLEnc.UseVisualStyleBackColor = true;
		this._TBAnchoLEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAnchoLEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAnchoLEnc = this._TBAnchoLEnc;
		location = new System.Drawing.Point(79, 32);
		tBAnchoLEnc.Location = location;
		this._TBAnchoLEnc.MaxLength = 3;
		this._TBAnchoLEnc.Name = "TBAnchoLEnc";
		System.Windows.Forms.TextBox tBAnchoLEnc2 = this._TBAnchoLEnc;
		size = new System.Drawing.Size(52, 21);
		tBAnchoLEnc2.Size = size;
		this._TBAnchoLEnc.TabIndex = 84;
		this.TBXLEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXLEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXLEnc = this.TBXLEnc;
		location = new System.Drawing.Point(92, 7);
		tBXLEnc.Location = location;
		this.TBXLEnc.MaxLength = 2;
		this.TBXLEnc.Name = "TBXLEnc";
		this.TBXLEnc.ReadOnly = true;
		System.Windows.Forms.TextBox tBXLEnc2 = this.TBXLEnc;
		size = new System.Drawing.Size(25, 21);
		tBXLEnc2.Size = size;
		this.TBXLEnc.TabIndex = 83;
		this.TBXLEnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label72.AutoSize = true;
		System.Windows.Forms.Label label89 = this.Label72;
		location = new System.Drawing.Point(268, 10);
		label89.Location = location;
		this.Label72.Name = "Label72";
		System.Windows.Forms.Label label90 = this.Label72;
		size = new System.Drawing.Size(14, 13);
		label90.Size = size;
		this.Label72.TabIndex = 77;
		this.Label72.Text = "Y";
		this.Label73.AutoSize = true;
		System.Windows.Forms.Label label91 = this.Label73;
		location = new System.Drawing.Point(204, 10);
		label91.Location = location;
		this.Label73.Name = "Label73";
		System.Windows.Forms.Label label92 = this.Label73;
		size = new System.Drawing.Size(15, 13);
		label92.Size = size;
		this.Label73.TabIndex = 76;
		this.Label73.Text = "X";
		this.ComboBox3.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox3.Enabled = false;
		this.ComboBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox3.FormattingEnabled = true;
		this.ComboBox3.Items.AddRange(new object[7] { "", "0.5", "0.8", "1.0", "1.5", "1.8", "2.0" });
		System.Windows.Forms.ComboBox comboBox5 = this.ComboBox3;
		location = new System.Drawing.Point(236, 57);
		comboBox5.Location = location;
		this.ComboBox3.Name = "ComboBox3";
		System.Windows.Forms.ComboBox comboBox6 = this.ComboBox3;
		size = new System.Drawing.Size(56, 21);
		comboBox6.Size = size;
		this.ComboBox3.TabIndex = 73;
		this.Label74.AutoSize = true;
		this.Label74.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label93 = this.Label74;
		location = new System.Drawing.Point(8, 35);
		label93.Location = location;
		this.Label74.Name = "Label74";
		System.Windows.Forms.Label label94 = this.Label74;
		size = new System.Drawing.Size(42, 13);
		label94.Size = size;
		this.Label74.TabIndex = 72;
		this.Label74.Text = "Ancho";
		this.Label75.AutoSize = true;
		this.Label75.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label95 = this.Label75;
		location = new System.Drawing.Point(8, 10);
		label95.Location = location;
		this.Label75.Name = "Label75";
		System.Windows.Forms.Label label96 = this.Label75;
		size = new System.Drawing.Size(53, 13);
		label96.Size = size;
		this.Label75.TabIndex = 71;
		this.Label75.Text = "Posición";
		this.ComboBox6.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.ComboBox6.Enabled = false;
		this.ComboBox6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.ComboBox6.FormattingEnabled = true;
		this.ComboBox6.Items.AddRange(new object[3] { "", "continua", "punteada" });
		System.Windows.Forms.ComboBox comboBox7 = this.ComboBox6;
		location = new System.Drawing.Point(79, 57);
		comboBox7.Location = location;
		this.ComboBox6.Name = "ComboBox6";
		System.Windows.Forms.ComboBox comboBox8 = this.ComboBox6;
		size = new System.Drawing.Size(94, 21);
		comboBox8.Size = size;
		this.ComboBox6.TabIndex = 5;
		this.Label76.AutoSize = true;
		this.Label76.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label97 = this.Label76;
		location = new System.Drawing.Point(8, 60);
		label97.Location = location;
		this.Label76.Name = "Label76";
		System.Windows.Forms.Label label98 = this.Label76;
		size = new System.Drawing.Size(37, 13);
		label98.Size = size;
		this.Label76.TabIndex = 4;
		this.Label76.Text = "Estilo";
		this._PanelEnc.AllowDrop = true;
		this._PanelEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PanelEnc.Controls.Add(this._Button29);
		this._PanelEnc.Controls.Add(this._Button28);
		this._PanelEnc.Controls.Add(this.Button27);
		this._PanelEnc.Controls.Add(this.Button26);
		this._PanelEnc.Controls.Add(this._Button25);
		this._PanelEnc.Controls.Add(this._Button24);
		this._PanelEnc.Controls.Add(this._Button23);
		this._PanelEnc.Controls.Add(this._Button22);
		this._PanelEnc.Controls.Add(this._Button21);
		this._PanelEnc.Controls.Add(this._Button20);
		this._PanelEnc.Controls.Add(this._Button19);
		this._PanelEnc.Controls.Add(this._Button18);
		this._PanelEnc.Controls.Add(this._Button17);
		this._PanelEnc.Controls.Add(this._Button16);
		this._PanelEnc.Controls.Add(this._Button15);
		this._PanelEnc.Controls.Add(this._Button14);
		this._PanelEnc.Controls.Add(this._Button12);
		this._PanelEnc.Controls.Add(this._Button13);
		this._PanelEnc.Controls.Add(this._Button11);
		this._PanelEnc.Controls.Add(this._Button10);
		System.Windows.Forms.Panel panelEnc = this._PanelEnc;
		location = new System.Drawing.Point(22, 17);
		panelEnc.Location = location;
		this._PanelEnc.Name = "PanelEnc";
		System.Windows.Forms.Panel panelEnc2 = this._PanelEnc;
		size = new System.Drawing.Size(551, 173);
		panelEnc2.Size = size;
		this._PanelEnc.TabIndex = 24;
		this._Button29.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button29.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this._Button29;
		location = new System.Drawing.Point(108, 12);
		button21.Location = location;
		this._Button29.Name = "Button29";
		System.Windows.Forms.Button button22 = this._Button29;
		size = new System.Drawing.Size(110, 19);
		button22.Size = size;
		this._Button29.TabIndex = 23;
		this._Button29.Text = "Elemento 29";
		this._Button29.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button29.UseVisualStyleBackColor = true;
		this._Button29.Visible = false;
		this._Button28.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button28.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this._Button28;
		location = new System.Drawing.Point(-1, 12);
		button23.Location = location;
		this._Button28.Name = "Button28";
		System.Windows.Forms.Button button24 = this._Button28;
		size = new System.Drawing.Size(110, 19);
		button24.Size = size;
		this._Button28.TabIndex = 22;
		this._Button28.Text = "Elemento 28";
		this._Button28.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button28.UseVisualStyleBackColor = true;
		this._Button28.Visible = false;
		this.Button27.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button27.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this.Button27;
		location = new System.Drawing.Point(109, -1);
		button25.Location = location;
		this.Button27.Name = "Button27";
		System.Windows.Forms.Button button26 = this.Button27;
		size = new System.Drawing.Size(110, 19);
		button26.Size = size;
		this.Button27.TabIndex = 21;
		this.Button27.Text = "Elemento 27";
		this.Button27.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button27.UseVisualStyleBackColor = true;
		this.Button27.Visible = false;
		this.Button26.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this.Button26.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this.Button26;
		location = new System.Drawing.Point(0, -1);
		button27.Location = location;
		this.Button26.Name = "Button26";
		System.Windows.Forms.Button button28 = this.Button26;
		size = new System.Drawing.Size(110, 19);
		button28.Size = size;
		this.Button26.TabIndex = 20;
		this.Button26.Text = "Elemento 26";
		this.Button26.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this.Button26.UseVisualStyleBackColor = true;
		this.Button26.Visible = false;
		this._Button25.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button25.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this._Button25;
		location = new System.Drawing.Point(109, 153);
		button29.Location = location;
		this._Button25.Name = "Button25";
		System.Windows.Forms.Button button30 = this._Button25;
		size = new System.Drawing.Size(110, 19);
		button30.Size = size;
		this._Button25.TabIndex = 19;
		this._Button25.Text = "Elemento 25";
		this._Button25.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button25.UseVisualStyleBackColor = true;
		this._Button25.Visible = false;
		this._Button24.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button24.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this._Button24;
		location = new System.Drawing.Point(109, 135);
		button31.Location = location;
		this._Button24.Name = "Button24";
		System.Windows.Forms.Button button32 = this._Button24;
		size = new System.Drawing.Size(110, 19);
		button32.Size = size;
		this._Button24.TabIndex = 18;
		this._Button24.Text = "Elemento 24";
		this._Button24.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button24.UseVisualStyleBackColor = true;
		this._Button24.Visible = false;
		this._Button23.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button23.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this._Button23;
		location = new System.Drawing.Point(109, 117);
		button33.Location = location;
		this._Button23.Name = "Button23";
		System.Windows.Forms.Button button34 = this._Button23;
		size = new System.Drawing.Size(110, 19);
		button34.Size = size;
		this._Button23.TabIndex = 17;
		this._Button23.Text = "Elemento 23";
		this._Button23.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button23.UseVisualStyleBackColor = true;
		this._Button23.Visible = false;
		this._Button22.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button22.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this._Button22;
		location = new System.Drawing.Point(109, 99);
		button35.Location = location;
		this._Button22.Name = "Button22";
		System.Windows.Forms.Button button36 = this._Button22;
		size = new System.Drawing.Size(110, 19);
		button36.Size = size;
		this._Button22.TabIndex = 16;
		this._Button22.Text = "Elemento 22";
		this._Button22.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button22.UseVisualStyleBackColor = true;
		this._Button22.Visible = false;
		this._Button21.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button21.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this._Button21;
		location = new System.Drawing.Point(109, 81);
		button37.Location = location;
		this._Button21.Name = "Button21";
		System.Windows.Forms.Button button38 = this._Button21;
		size = new System.Drawing.Size(110, 19);
		button38.Size = size;
		this._Button21.TabIndex = 15;
		this._Button21.Text = "Elemento 21";
		this._Button21.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button21.UseVisualStyleBackColor = true;
		this._Button21.Visible = false;
		this._Button20.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button20.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this._Button20;
		location = new System.Drawing.Point(109, 63);
		button39.Location = location;
		this._Button20.Name = "Button20";
		System.Windows.Forms.Button button40 = this._Button20;
		size = new System.Drawing.Size(110, 19);
		button40.Size = size;
		this._Button20.TabIndex = 14;
		this._Button20.Text = "Elemento 20";
		this._Button20.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button20.UseVisualStyleBackColor = true;
		this._Button20.Visible = false;
		this._Button19.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button19.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this._Button19;
		location = new System.Drawing.Point(109, 45);
		button41.Location = location;
		this._Button19.Name = "Button19";
		System.Windows.Forms.Button button42 = this._Button19;
		size = new System.Drawing.Size(110, 19);
		button42.Size = size;
		this._Button19.TabIndex = 13;
		this._Button19.Text = "Elemento 19";
		this._Button19.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button19.UseVisualStyleBackColor = true;
		this._Button19.Visible = false;
		this._Button18.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button18.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this._Button18;
		location = new System.Drawing.Point(109, 27);
		button43.Location = location;
		this._Button18.Name = "Button18";
		System.Windows.Forms.Button button44 = this._Button18;
		size = new System.Drawing.Size(110, 19);
		button44.Size = size;
		this._Button18.TabIndex = 12;
		this._Button18.Text = "Elemento 18";
		this._Button18.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button18.UseVisualStyleBackColor = true;
		this._Button18.Visible = false;
		this._Button17.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button17.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button45 = this._Button17;
		location = new System.Drawing.Point(-1, 153);
		button45.Location = location;
		this._Button17.Name = "Button17";
		System.Windows.Forms.Button button46 = this._Button17;
		size = new System.Drawing.Size(110, 19);
		button46.Size = size;
		this._Button17.TabIndex = 11;
		this._Button17.Text = "Elemento 17";
		this._Button17.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button17.UseVisualStyleBackColor = true;
		this._Button17.Visible = false;
		this._Button16.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button16.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this._Button16;
		location = new System.Drawing.Point(-1, 135);
		button47.Location = location;
		this._Button16.Name = "Button16";
		System.Windows.Forms.Button button48 = this._Button16;
		size = new System.Drawing.Size(110, 19);
		button48.Size = size;
		this._Button16.TabIndex = 10;
		this._Button16.Text = "Elemento 16";
		this._Button16.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button16.UseVisualStyleBackColor = true;
		this._Button16.Visible = false;
		this._Button15.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button15.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this._Button15;
		location = new System.Drawing.Point(-1, 117);
		button49.Location = location;
		this._Button15.Name = "Button15";
		System.Windows.Forms.Button button50 = this._Button15;
		size = new System.Drawing.Size(110, 19);
		button50.Size = size;
		this._Button15.TabIndex = 9;
		this._Button15.Text = "Elemento 15";
		this._Button15.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button15.UseVisualStyleBackColor = true;
		this._Button15.Visible = false;
		this._Button14.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button14.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button51 = this._Button14;
		location = new System.Drawing.Point(-1, 99);
		button51.Location = location;
		this._Button14.Name = "Button14";
		System.Windows.Forms.Button button52 = this._Button14;
		size = new System.Drawing.Size(110, 19);
		button52.Size = size;
		this._Button14.TabIndex = 8;
		this._Button14.Text = "Elemento 14";
		this._Button14.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button14.UseVisualStyleBackColor = true;
		this._Button14.Visible = false;
		this._Button12.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button12.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button53 = this._Button12;
		location = new System.Drawing.Point(-1, 81);
		button53.Location = location;
		this._Button12.Name = "Button12";
		System.Windows.Forms.Button button54 = this._Button12;
		size = new System.Drawing.Size(110, 19);
		button54.Size = size;
		this._Button12.TabIndex = 7;
		this._Button12.Text = "Elemento 12";
		this._Button12.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button12.UseVisualStyleBackColor = true;
		this._Button12.Visible = false;
		this._Button13.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button13.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button55 = this._Button13;
		location = new System.Drawing.Point(-1, 63);
		button55.Location = location;
		this._Button13.Name = "Button13";
		System.Windows.Forms.Button button56 = this._Button13;
		size = new System.Drawing.Size(110, 19);
		button56.Size = size;
		this._Button13.TabIndex = 7;
		this._Button13.Text = "Elemento 13";
		this._Button13.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button13.UseVisualStyleBackColor = true;
		this._Button13.Visible = false;
		this._Button11.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button11.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button11.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button57 = this._Button11;
		location = new System.Drawing.Point(-1, 45);
		button57.Location = location;
		this._Button11.Name = "Button11";
		System.Windows.Forms.Button button58 = this._Button11;
		size = new System.Drawing.Size(110, 19);
		button58.Size = size;
		this._Button11.TabIndex = 6;
		this._Button11.Text = "Elemento 11";
		this._Button11.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button11.UseVisualStyleBackColor = true;
		this._Button11.Visible = false;
		this._Button10.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button10.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button10.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button59 = this._Button10;
		location = new System.Drawing.Point(-1, 27);
		button59.Location = location;
		this._Button10.Name = "Button10";
		System.Windows.Forms.Button button60 = this._Button10;
		size = new System.Drawing.Size(110, 19);
		button60.Size = size;
		this._Button10.TabIndex = 5;
		this._Button10.Text = "Elemento 10";
		this._Button10.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button10.UseVisualStyleBackColor = true;
		this._Button10.Visible = false;
		this._CHNoVisiblesE.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoVisiblesE = this._CHNoVisiblesE;
		location = new System.Drawing.Point(608, 186);
		cHNoVisiblesE.Location = location;
		this._CHNoVisiblesE.Name = "CHNoVisiblesE";
		System.Windows.Forms.CheckBox cHNoVisiblesE2 = this._CHNoVisiblesE;
		size = new System.Drawing.Size(86, 17);
		cHNoVisiblesE2.Size = size;
		this._CHNoVisiblesE.TabIndex = 122;
		this._CHNoVisiblesE.Text = "no visibles";
		this._CHNoVisiblesE.UseVisualStyleBackColor = true;
		this.LPropiedadesE.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedadesE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedadesE = this.LPropiedadesE;
		location = new System.Drawing.Point(594, 17);
		lPropiedadesE.Location = location;
		this.LPropiedadesE.Name = "LPropiedadesE";
		System.Windows.Forms.Label lPropiedadesE2 = this.LPropiedadesE;
		size = new System.Drawing.Size(343, 18);
		lPropiedadesE2.Size = size;
		this.LPropiedadesE.TabIndex = 114;
		this.LPropiedadesE.Text = "Propiedades";
		this.LPropiedadesE.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PEncB.BackColor = System.Drawing.Color.Transparent;
		this.PEncB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncB.Controls.Add(this._CHSubrayadoBEnc);
		this.PEncB.Controls.Add(this.Label5);
		this.PEncB.Controls.Add(this._CBYBEnc);
		this.PEncB.Controls.Add(this._CBXBEnc);
		this.PEncB.Controls.Add(this.Label8);
		this.PEncB.Controls.Add(this.Label9);
		this.PEncB.Controls.Add(this.TBYBEnc);
		this.PEncB.Controls.Add(this._CHVisibleBEnc);
		this.PEncB.Controls.Add(this._TBContenidoBEnc);
		this.PEncB.Controls.Add(this.TBXBEnc);
		this.PEncB.Controls.Add(this._CBTipoBEnc);
		this.PEncB.Controls.Add(this.Label10);
		this.PEncB.Controls.Add(this.Label11);
		this.PEncB.Controls.Add(this._CBTamanoBEnc);
		this.PEncB.Controls.Add(this.Label37);
		this.PEncB.Controls.Add(this.Label38);
		this.PEncB.Controls.Add(this._CBFuenteBEnc);
		this.PEncB.Controls.Add(this.Label39);
		this.PEncB.Enabled = false;
		System.Windows.Forms.Panel pEncB = this.PEncB;
		location = new System.Drawing.Point(594, 34);
		pEncB.Location = location;
		this.PEncB.Name = "PEncB";
		System.Windows.Forms.Panel pEncB2 = this.PEncB;
		size = new System.Drawing.Size(343, 112);
		pEncB2.Size = size;
		this.PEncB.TabIndex = 115;
		this._CHSubrayadoBEnc.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoBEnc = this._CHSubrayadoBEnc;
		location = new System.Drawing.Point(168, 85);
		cHSubrayadoBEnc.Location = location;
		this._CHSubrayadoBEnc.Name = "CHSubrayadoBEnc";
		System.Windows.Forms.CheckBox cHSubrayadoBEnc2 = this._CHSubrayadoBEnc;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoBEnc2.Size = size;
		this._CHSubrayadoBEnc.TabIndex = 93;
		this._CHSubrayadoBEnc.Text = "subrayado";
		this._CHSubrayadoBEnc.UseVisualStyleBackColor = true;
		this.Label5.AutoSize = true;
		this.Label5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label99 = this.Label5;
		location = new System.Drawing.Point(168, 10);
		label99.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label100 = this.Label5;
		size = new System.Drawing.Size(43, 13);
		label100.Size = size;
		this.Label5.TabIndex = 92;
		this.Label5.Text = "Ajuste";
		this._CBYBEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYBEnc.FormattingEnabled = true;
		this._CBYBEnc.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBYBEnc = this._CBYBEnc;
		location = new System.Drawing.Point(287, 7);
		cBYBEnc.Location = location;
		this._CBYBEnc.Name = "CBYBEnc";
		System.Windows.Forms.ComboBox cBYBEnc2 = this._CBYBEnc;
		size = new System.Drawing.Size(44, 21);
		cBYBEnc2.Size = size;
		this._CBYBEnc.TabIndex = 91;
		this._CBXBEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXBEnc.FormattingEnabled = true;
		this._CBXBEnc.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXBEnc = this._CBXBEnc;
		location = new System.Drawing.Point(227, 7);
		cBXBEnc.Location = location;
		this._CBXBEnc.Name = "CBXBEnc";
		System.Windows.Forms.ComboBox cBXBEnc2 = this._CBXBEnc;
		size = new System.Drawing.Size(44, 21);
		cBXBEnc2.Size = size;
		this._CBXBEnc.TabIndex = 90;
		this.Label8.AutoSize = true;
		System.Windows.Forms.Label label101 = this.Label8;
		location = new System.Drawing.Point(121, 10);
		label101.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label102 = this.Label8;
		size = new System.Drawing.Size(14, 13);
		label102.Size = size;
		this.Label8.TabIndex = 89;
		this.Label8.Text = "Y";
		this.Label9.AutoSize = true;
		System.Windows.Forms.Label label103 = this.Label9;
		location = new System.Drawing.Point(76, 10);
		label103.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label104 = this.Label9;
		size = new System.Drawing.Size(15, 13);
		label104.Size = size;
		this.Label9.TabIndex = 88;
		this.Label9.Text = "X";
		this.TBYBEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYBEnc = this.TBYBEnc;
		location = new System.Drawing.Point(136, 7);
		tBYBEnc.Location = location;
		this.TBYBEnc.MaxLength = 2;
		this.TBYBEnc.Name = "TBYBEnc";
		this.TBYBEnc.ReadOnly = true;
		System.Windows.Forms.TextBox tBYBEnc2 = this.TBYBEnc;
		size = new System.Drawing.Size(25, 21);
		tBYBEnc2.Size = size;
		this.TBYBEnc.TabIndex = 87;
		this.TBYBEnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleBEnc.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleBEnc = this._CHVisibleBEnc;
		location = new System.Drawing.Point(267, 85);
		cHVisibleBEnc.Location = location;
		this._CHVisibleBEnc.Name = "CHVisibleBEnc";
		System.Windows.Forms.CheckBox cHVisibleBEnc2 = this._CHVisibleBEnc;
		size = new System.Drawing.Size(62, 17);
		cHVisibleBEnc2.Size = size;
		this._CHVisibleBEnc.TabIndex = 86;
		this._CHVisibleBEnc.Text = "visible";
		this._CHVisibleBEnc.UseVisualStyleBackColor = true;
		this._TBContenidoBEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoBEnc = this._TBContenidoBEnc;
		location = new System.Drawing.Point(79, 32);
		tBContenidoBEnc.Location = location;
		this._TBContenidoBEnc.MaxLength = 50;
		this._TBContenidoBEnc.Name = "TBContenidoBEnc";
		System.Windows.Forms.TextBox tBContenidoBEnc2 = this._TBContenidoBEnc;
		size = new System.Drawing.Size(252, 21);
		tBContenidoBEnc2.Size = size;
		this._TBContenidoBEnc.TabIndex = 84;
		this.TBXBEnc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXBEnc = this.TBXBEnc;
		location = new System.Drawing.Point(92, 7);
		tBXBEnc.Location = location;
		this.TBXBEnc.MaxLength = 2;
		this.TBXBEnc.Name = "TBXBEnc";
		this.TBXBEnc.ReadOnly = true;
		System.Windows.Forms.TextBox tBXBEnc2 = this.TBXBEnc;
		size = new System.Drawing.Size(25, 21);
		tBXBEnc2.Size = size;
		this.TBXBEnc.TabIndex = 83;
		this.TBXBEnc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoBEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoBEnc.FormattingEnabled = true;
		this._CBTipoBEnc.Items.AddRange(new object[5] { "", "normal", "negrita", "cursiva", "cursiva+n" });
		System.Windows.Forms.ComboBox cBTipoBEnc = this._CBTipoBEnc;
		location = new System.Drawing.Point(179, 57);
		cBTipoBEnc.Location = location;
		this._CBTipoBEnc.Name = "CBTipoBEnc";
		System.Windows.Forms.ComboBox cBTipoBEnc2 = this._CBTipoBEnc;
		size = new System.Drawing.Size(85, 21);
		cBTipoBEnc2.Size = size;
		this._CBTipoBEnc.TabIndex = 82;
		this.Label10.AutoSize = true;
		System.Windows.Forms.Label label105 = this.Label10;
		location = new System.Drawing.Point(272, 10);
		label105.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label106 = this.Label10;
		size = new System.Drawing.Size(14, 13);
		label106.Size = size;
		this.Label10.TabIndex = 77;
		this.Label10.Text = "Y";
		this.Label11.AutoSize = true;
		System.Windows.Forms.Label label107 = this.Label11;
		location = new System.Drawing.Point(210, 10);
		label107.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label108 = this.Label11;
		size = new System.Drawing.Size(15, 13);
		label108.Size = size;
		this.Label11.TabIndex = 76;
		this.Label11.Text = "X";
		this._CBTamanoBEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoBEnc.FormattingEnabled = true;
		this._CBTamanoBEnc.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoBEnc = this._CBTamanoBEnc;
		location = new System.Drawing.Point(271, 57);
		cBTamanoBEnc.Location = location;
		this._CBTamanoBEnc.Name = "CBTamanoBEnc";
		System.Windows.Forms.ComboBox cBTamanoBEnc2 = this._CBTamanoBEnc;
		size = new System.Drawing.Size(60, 21);
		cBTamanoBEnc2.Size = size;
		this._CBTamanoBEnc.TabIndex = 73;
		this.Label37.AutoSize = true;
		this.Label37.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label109 = this.Label37;
		location = new System.Drawing.Point(8, 35);
		label109.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label110 = this.Label37;
		size = new System.Drawing.Size(65, 13);
		label110.Size = size;
		this.Label37.TabIndex = 72;
		this.Label37.Text = "Contenido";
		this.Label38.AutoSize = true;
		this.Label38.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label111 = this.Label38;
		location = new System.Drawing.Point(8, 10);
		label111.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label112 = this.Label38;
		size = new System.Drawing.Size(53, 13);
		label112.Size = size;
		this.Label38.TabIndex = 71;
		this.Label38.Text = "Posición";
		this._CBFuenteBEnc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteBEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteBEnc.FormattingEnabled = true;
		this._CBFuenteBEnc.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteBEnc = this._CBFuenteBEnc;
		location = new System.Drawing.Point(79, 57);
		cBFuenteBEnc.Location = location;
		this._CBFuenteBEnc.Name = "CBFuenteBEnc";
		System.Windows.Forms.ComboBox cBFuenteBEnc2 = this._CBFuenteBEnc;
		size = new System.Drawing.Size(94, 21);
		cBFuenteBEnc2.Size = size;
		this._CBFuenteBEnc.TabIndex = 5;
		this.Label39.AutoSize = true;
		this.Label39.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label113 = this.Label39;
		location = new System.Drawing.Point(8, 60);
		label113.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label114 = this.Label39;
		size = new System.Drawing.Size(45, 13);
		label114.Size = size;
		this.Label39.TabIndex = 4;
		this.Label39.Text = "Fuente";
		System.Windows.Forms.Button bCancelarE = this._BCancelarE;
		location = new System.Drawing.Point(864, 183);
		bCancelarE.Location = location;
		this._BCancelarE.Name = "BCancelarE";
		System.Windows.Forms.Button bCancelarE2 = this._BCancelarE;
		size = new System.Drawing.Size(69, 22);
		bCancelarE2.Size = size;
		this._BCancelarE.TabIndex = 77;
		this._BCancelarE.Text = "Cancelar";
		this._BCancelarE.UseVisualStyleBackColor = true;
		this._BCancelarE.Visible = false;
		System.Windows.Forms.Button bModificarE = this._BModificarE;
		location = new System.Drawing.Point(705, 183);
		bModificarE.Location = location;
		this._BModificarE.Name = "BModificarE";
		System.Windows.Forms.Button bModificarE2 = this._BModificarE;
		size = new System.Drawing.Size(77, 22);
		bModificarE2.Size = size;
		this._BModificarE.TabIndex = 78;
		this._BModificarE.Text = "Modificar";
		this._BModificarE.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarE = this._BAceptarE;
		location = new System.Drawing.Point(788, 183);
		bAceptarE.Location = location;
		this._BAceptarE.Name = "BAceptarE";
		System.Windows.Forms.Button bAceptarE2 = this._BAceptarE;
		size = new System.Drawing.Size(69, 22);
		bAceptarE2.Size = size;
		this._BAceptarE.TabIndex = 76;
		this._BAceptarE.Text = "Aceptar";
		this._BAceptarE.UseVisualStyleBackColor = true;
		this._BAceptarE.Visible = false;
		this.GroupBox2.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox2.Controls.Add(this._BMostrarP);
		this.GroupBox2.Controls.Add(this._CHNoVisiblesP);
		this.GroupBox2.Controls.Add(this.PPieI);
		this.GroupBox2.Controls.Add(this.LPropiedadesP);
		this.GroupBox2.Controls.Add(this.PPieB);
		this.GroupBox2.Controls.Add(this._BCancelarP);
		this.GroupBox2.Controls.Add(this._BModificarP);
		this.GroupBox2.Controls.Add(this._BAceptarP);
		this.GroupBox2.Controls.Add(this._PanelPie);
		System.Windows.Forms.GroupBox groupBox3 = this.GroupBox2;
		location = new System.Drawing.Point(26, 458);
		groupBox3.Location = location;
		this.GroupBox2.Name = "GroupBox2";
		System.Windows.Forms.GroupBox groupBox4 = this.GroupBox2;
		size = new System.Drawing.Size(956, 216);
		groupBox4.Size = size;
		this.GroupBox2.TabIndex = 114;
		this.GroupBox2.TabStop = false;
		this.GroupBox2.Text = "Pie de Página";
		System.Windows.Forms.Button bMostrarP = this._BMostrarP;
		location = new System.Drawing.Point(856, 180);
		bMostrarP.Location = location;
		this._BMostrarP.Name = "BMostrarP";
		System.Windows.Forms.Button bMostrarP2 = this._BMostrarP;
		size = new System.Drawing.Size(77, 22);
		bMostrarP2.Size = size;
		this._BMostrarP.TabIndex = 124;
		this._BMostrarP.Text = "Mostrar";
		this._BMostrarP.UseVisualStyleBackColor = true;
		this._CHNoVisiblesP.AutoSize = true;
		System.Windows.Forms.CheckBox cHNoVisiblesP = this._CHNoVisiblesP;
		location = new System.Drawing.Point(608, 183);
		cHNoVisiblesP.Location = location;
		this._CHNoVisiblesP.Name = "CHNoVisiblesP";
		System.Windows.Forms.CheckBox cHNoVisiblesP2 = this._CHNoVisiblesP;
		size = new System.Drawing.Size(86, 17);
		cHNoVisiblesP2.Size = size;
		this._CHNoVisiblesP.TabIndex = 123;
		this._CHNoVisiblesP.Text = "no visibles";
		this._CHNoVisiblesP.UseVisualStyleBackColor = true;
		this.PPieI.BackColor = System.Drawing.Color.Transparent;
		this.PPieI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PPieI.Controls.Add(this._CHPrefPI);
		this.PPieI.Controls.Add(this._BBorrarP);
		this.PPieI.Controls.Add(this.TBElementoP);
		this.PPieI.Controls.Add(this.Label53);
		this.PPieI.Controls.Add(this._CBTamP);
		this.PPieI.Controls.Add(this.Label54);
		this.PPieI.Controls.Add(this._TBUbicacionP);
		this.PPieI.Controls.Add(this._BRutaP);
		this.PPieI.Controls.Add(this.Label55);
		this.PPieI.Controls.Add(this._CBYP);
		this.PPieI.Controls.Add(this._CBXP);
		this.PPieI.Controls.Add(this.Label56);
		this.PPieI.Controls.Add(this.Label57);
		this.PPieI.Controls.Add(this.TBYP);
		this.PPieI.Controls.Add(this._CHVisibleP);
		this.PPieI.Controls.Add(this._TBNombreP);
		this.PPieI.Controls.Add(this.TBXP);
		this.PPieI.Controls.Add(this.Label58);
		this.PPieI.Controls.Add(this.Label59);
		this.PPieI.Controls.Add(this.Label60);
		this.PPieI.Controls.Add(this.Label61);
		this.PPieI.Controls.Add(this.Label62);
		this.PPieI.Enabled = false;
		System.Windows.Forms.Panel pPieI = this.PPieI;
		location = new System.Drawing.Point(251, 78);
		pPieI.Location = location;
		this.PPieI.Name = "PPieI";
		System.Windows.Forms.Panel pPieI2 = this.PPieI;
		size = new System.Drawing.Size(343, 122);
		pPieI2.Size = size;
		this.PPieI.TabIndex = 121;
		this.PPieI.Visible = false;
		this._CHPrefPI.AutoSize = true;
		System.Windows.Forms.CheckBox cHPrefPI = this._CHPrefPI;
		location = new System.Drawing.Point(248, 102);
		cHPrefPI.Location = location;
		this._CHPrefPI.Name = "CHPrefPI";
		System.Windows.Forms.CheckBox cHPrefPI2 = this._CHPrefPI;
		size = new System.Drawing.Size(86, 17);
		cHPrefPI2.Size = size;
		this._CHPrefPI.TabIndex = 159;
		this._CHPrefPI.Text = "preferente";
		this._CHPrefPI.UseVisualStyleBackColor = true;
		this._BBorrarP.Font = new System.Drawing.Font("Arial Unicode MS", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBorrarP = this._BBorrarP;
		location = new System.Drawing.Point(199, 55);
		bBorrarP.Location = location;
		this._BBorrarP.Name = "BBorrarP";
		System.Windows.Forms.Button bBorrarP2 = this._BBorrarP;
		size = new System.Drawing.Size(18, 25);
		bBorrarP2.Size = size;
		this._BBorrarP.TabIndex = 156;
		this._BBorrarP.Text = "x";
		this._BBorrarP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BBorrarP.UseVisualStyleBackColor = true;
		this.TBElementoP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBElementoP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBElementoP = this.TBElementoP;
		location = new System.Drawing.Point(298, 33);
		tBElementoP.Location = location;
		this.TBElementoP.MaxLength = 2;
		this.TBElementoP.Name = "TBElementoP";
		this.TBElementoP.ReadOnly = true;
		System.Windows.Forms.TextBox tBElementoP2 = this.TBElementoP;
		size = new System.Drawing.Size(25, 21);
		tBElementoP2.Size = size;
		this.TBElementoP.TabIndex = 98;
		this.TBElementoP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBElementoP.Visible = false;
		this.Label53.AutoSize = true;
		System.Windows.Forms.Label label115 = this.Label53;
		location = new System.Drawing.Point(137, 86);
		label115.Location = location;
		this.Label53.Name = "Label53";
		System.Windows.Forms.Label label116 = this.Label53;
		size = new System.Drawing.Size(19, 13);
		label116.Size = size;
		this.Label53.TabIndex = 97;
		this.Label53.Text = "%";
		this._CBTamP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamP.FormattingEnabled = true;
		this._CBTamP.Items.AddRange(new object[20]
		{
			"100", "95", "90", "85", "80", "75", "70", "65", "60", "55",
			"50", "45", "40", "35", "30", "25", "20", "15", "10", "5"
		});
		System.Windows.Forms.ComboBox cBTamP = this._CBTamP;
		location = new System.Drawing.Point(79, 82);
		cBTamP.Location = location;
		this._CBTamP.Name = "CBTamP";
		System.Windows.Forms.ComboBox cBTamP2 = this._CBTamP;
		size = new System.Drawing.Size(52, 21);
		cBTamP2.Size = size;
		this._CBTamP.TabIndex = 96;
		this.Label54.AutoSize = true;
		this.Label54.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label117 = this.Label54;
		location = new System.Drawing.Point(8, 85);
		label117.Location = location;
		this.Label54.Name = "Label54";
		System.Windows.Forms.Label label118 = this.Label54;
		size = new System.Drawing.Size(52, 13);
		label118.Size = size;
		this.Label54.TabIndex = 95;
		this.Label54.Text = "Tamaño";
		this._TBUbicacionP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBUbicacionP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUbicacionP = this._TBUbicacionP;
		location = new System.Drawing.Point(79, 57);
		tBUbicacionP.Location = location;
		this._TBUbicacionP.MaxLength = 50;
		this._TBUbicacionP.Name = "TBUbicacionP";
		this._TBUbicacionP.ReadOnly = true;
		System.Windows.Forms.TextBox tBUbicacionP2 = this._TBUbicacionP;
		size = new System.Drawing.Size(82, 21);
		tBUbicacionP2.Size = size;
		this._TBUbicacionP.TabIndex = 94;
		this._BRutaP.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaP = this._BRutaP;
		location = new System.Drawing.Point(166, 55);
		bRutaP.Location = location;
		this._BRutaP.Name = "BRutaP";
		System.Windows.Forms.Button bRutaP2 = this._BRutaP;
		size = new System.Drawing.Size(28, 25);
		bRutaP2.Size = size;
		this._BRutaP.TabIndex = 93;
		this._BRutaP.Text = "...";
		this._BRutaP.UseVisualStyleBackColor = true;
		this.Label55.AutoSize = true;
		this.Label55.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label119 = this.Label55;
		location = new System.Drawing.Point(164, 10);
		label119.Location = location;
		this.Label55.Name = "Label55";
		System.Windows.Forms.Label label120 = this.Label55;
		size = new System.Drawing.Size(43, 13);
		label120.Size = size;
		this.Label55.TabIndex = 92;
		this.Label55.Text = "Ajuste";
		this._CBYP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYP.FormattingEnabled = true;
		this._CBYP.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBYP = this._CBYP;
		location = new System.Drawing.Point(288, 7);
		cBYP.Location = location;
		this._CBYP.Name = "CBYP";
		System.Windows.Forms.ComboBox cBYP2 = this._CBYP;
		size = new System.Drawing.Size(44, 21);
		cBYP2.Size = size;
		this._CBYP.TabIndex = 91;
		this._CBXP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXP.FormattingEnabled = true;
		this._CBXP.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXP = this._CBXP;
		location = new System.Drawing.Point(225, 7);
		cBXP.Location = location;
		this._CBXP.Name = "CBXP";
		System.Windows.Forms.ComboBox cBXP2 = this._CBXP;
		size = new System.Drawing.Size(44, 21);
		cBXP2.Size = size;
		this._CBXP.TabIndex = 90;
		this.Label56.AutoSize = true;
		System.Windows.Forms.Label label121 = this.Label56;
		location = new System.Drawing.Point(121, 10);
		label121.Location = location;
		this.Label56.Name = "Label56";
		System.Windows.Forms.Label label122 = this.Label56;
		size = new System.Drawing.Size(14, 13);
		label122.Size = size;
		this.Label56.TabIndex = 89;
		this.Label56.Text = "Y";
		this.Label57.AutoSize = true;
		System.Windows.Forms.Label label123 = this.Label57;
		location = new System.Drawing.Point(76, 10);
		label123.Location = location;
		this.Label57.Name = "Label57";
		System.Windows.Forms.Label label124 = this.Label57;
		size = new System.Drawing.Size(15, 13);
		label124.Size = size;
		this.Label57.TabIndex = 88;
		this.Label57.Text = "X";
		this.TBYP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYP = this.TBYP;
		location = new System.Drawing.Point(136, 7);
		tBYP.Location = location;
		this.TBYP.MaxLength = 2;
		this.TBYP.Name = "TBYP";
		this.TBYP.ReadOnly = true;
		System.Windows.Forms.TextBox tBYP2 = this.TBYP;
		size = new System.Drawing.Size(25, 21);
		tBYP2.Size = size;
		this.TBYP.TabIndex = 87;
		this.TBYP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleP.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleP = this._CHVisibleP;
		location = new System.Drawing.Point(272, 85);
		cHVisibleP.Location = location;
		this._CHVisibleP.Name = "CHVisibleP";
		System.Windows.Forms.CheckBox cHVisibleP2 = this._CHVisibleP;
		size = new System.Drawing.Size(62, 17);
		cHVisibleP2.Size = size;
		this._CHVisibleP.TabIndex = 86;
		this._CHVisibleP.Text = "visible";
		this._CHVisibleP.UseVisualStyleBackColor = true;
		this._TBNombreP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombreP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombreP = this._TBNombreP;
		location = new System.Drawing.Point(79, 32);
		tBNombreP.Location = location;
		this._TBNombreP.MaxLength = 50;
		this._TBNombreP.Name = "TBNombreP";
		System.Windows.Forms.TextBox tBNombreP2 = this._TBNombreP;
		size = new System.Drawing.Size(132, 21);
		tBNombreP2.Size = size;
		this._TBNombreP.TabIndex = 84;
		this.TBXP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXP = this.TBXP;
		location = new System.Drawing.Point(92, 7);
		tBXP.Location = location;
		this.TBXP.MaxLength = 2;
		this.TBXP.Name = "TBXP";
		this.TBXP.ReadOnly = true;
		System.Windows.Forms.TextBox tBXP2 = this.TBXP;
		size = new System.Drawing.Size(25, 21);
		tBXP2.Size = size;
		this.TBXP.TabIndex = 83;
		this.TBXP.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label58.AutoSize = true;
		System.Windows.Forms.Label label125 = this.Label58;
		location = new System.Drawing.Point(272, 10);
		label125.Location = location;
		this.Label58.Name = "Label58";
		System.Windows.Forms.Label label126 = this.Label58;
		size = new System.Drawing.Size(14, 13);
		label126.Size = size;
		this.Label58.TabIndex = 77;
		this.Label58.Text = "Y";
		this.Label59.AutoSize = true;
		System.Windows.Forms.Label label127 = this.Label59;
		location = new System.Drawing.Point(208, 10);
		label127.Location = location;
		this.Label59.Name = "Label59";
		System.Windows.Forms.Label label128 = this.Label59;
		size = new System.Drawing.Size(15, 13);
		label128.Size = size;
		this.Label59.TabIndex = 76;
		this.Label59.Text = "X";
		this.Label60.AutoSize = true;
		this.Label60.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label129 = this.Label60;
		location = new System.Drawing.Point(8, 35);
		label129.Location = location;
		this.Label60.Name = "Label60";
		System.Windows.Forms.Label label130 = this.Label60;
		size = new System.Drawing.Size(52, 13);
		label130.Size = size;
		this.Label60.TabIndex = 72;
		this.Label60.Text = "Nombre";
		this.Label61.AutoSize = true;
		this.Label61.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label131 = this.Label61;
		location = new System.Drawing.Point(8, 10);
		label131.Location = location;
		this.Label61.Name = "Label61";
		System.Windows.Forms.Label label132 = this.Label61;
		size = new System.Drawing.Size(53, 13);
		label132.Size = size;
		this.Label61.TabIndex = 71;
		this.Label61.Text = "Posición";
		this.Label62.AutoSize = true;
		this.Label62.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label133 = this.Label62;
		location = new System.Drawing.Point(8, 60);
		label133.Location = location;
		this.Label62.Name = "Label62";
		System.Windows.Forms.Label label134 = this.Label62;
		size = new System.Drawing.Size(61, 13);
		label134.Size = size;
		this.Label62.TabIndex = 4;
		this.Label62.Text = "Ubicación";
		this.LPropiedadesP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedadesP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedadesP = this.LPropiedadesP;
		location = new System.Drawing.Point(594, 17);
		lPropiedadesP.Location = location;
		this.LPropiedadesP.Name = "LPropiedadesP";
		System.Windows.Forms.Label lPropiedadesP2 = this.LPropiedadesP;
		size = new System.Drawing.Size(343, 18);
		lPropiedadesP2.Size = size;
		this.LPropiedadesP.TabIndex = 114;
		this.LPropiedadesP.Text = "Propiedades";
		this.LPropiedadesP.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PPieB.BackColor = System.Drawing.Color.Transparent;
		this.PPieB.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PPieB.Controls.Add(this._CHPrefPD);
		this.PPieB.Controls.Add(this._CHSubrayadoBPie);
		this.PPieB.Controls.Add(this.Label13);
		this.PPieB.Controls.Add(this._CBYBPie);
		this.PPieB.Controls.Add(this._CBXBPie);
		this.PPieB.Controls.Add(this.Label14);
		this.PPieB.Controls.Add(this.Label15);
		this.PPieB.Controls.Add(this.TBYBPie);
		this.PPieB.Controls.Add(this._CHVisibleBPie);
		this.PPieB.Controls.Add(this._CHCentradoBPie);
		this.PPieB.Controls.Add(this._TBContenidoBPie);
		this.PPieB.Controls.Add(this.TBXBPie);
		this.PPieB.Controls.Add(this._CBTipoBPie);
		this.PPieB.Controls.Add(this.Label16);
		this.PPieB.Controls.Add(this.Label17);
		this.PPieB.Controls.Add(this._CBTamanoBPie);
		this.PPieB.Controls.Add(this.Label50);
		this.PPieB.Controls.Add(this.Label51);
		this.PPieB.Controls.Add(this._CBFuenteBPie);
		this.PPieB.Controls.Add(this.Label52);
		this.PPieB.Enabled = false;
		System.Windows.Forms.Panel pPieB = this.PPieB;
		location = new System.Drawing.Point(594, 34);
		pPieB.Location = location;
		this.PPieB.Name = "PPieB";
		System.Windows.Forms.Panel pPieB2 = this.PPieB;
		size = new System.Drawing.Size(343, 121);
		pPieB2.Size = size;
		this.PPieB.TabIndex = 115;
		this._CHPrefPD.AutoSize = true;
		System.Windows.Forms.CheckBox cHPrefPD = this._CHPrefPD;
		location = new System.Drawing.Point(243, 101);
		cHPrefPD.Location = location;
		this._CHPrefPD.Name = "CHPrefPD";
		System.Windows.Forms.CheckBox cHPrefPD2 = this._CHPrefPD;
		size = new System.Drawing.Size(86, 17);
		cHPrefPD2.Size = size;
		this._CHPrefPD.TabIndex = 160;
		this._CHPrefPD.Text = "preferente";
		this._CHPrefPD.UseVisualStyleBackColor = true;
		this._CHSubrayadoBPie.AutoSize = true;
		System.Windows.Forms.CheckBox cHSubrayadoBPie = this._CHSubrayadoBPie;
		location = new System.Drawing.Point(168, 83);
		cHSubrayadoBPie.Location = location;
		this._CHSubrayadoBPie.Name = "CHSubrayadoBPie";
		System.Windows.Forms.CheckBox cHSubrayadoBPie2 = this._CHSubrayadoBPie;
		size = new System.Drawing.Size(86, 17);
		cHSubrayadoBPie2.Size = size;
		this._CHSubrayadoBPie.TabIndex = 93;
		this._CHSubrayadoBPie.Text = "subrayado";
		this._CHSubrayadoBPie.UseVisualStyleBackColor = true;
		this.Label13.AutoSize = true;
		this.Label13.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label135 = this.Label13;
		location = new System.Drawing.Point(162, 10);
		label135.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label136 = this.Label13;
		size = new System.Drawing.Size(43, 13);
		label136.Size = size;
		this.Label13.TabIndex = 92;
		this.Label13.Text = "Ajuste";
		this._CBYBPie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBYBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBYBPie.FormattingEnabled = true;
		this._CBYBPie.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBYBPie = this._CBYBPie;
		location = new System.Drawing.Point(283, 7);
		cBYBPie.Location = location;
		this._CBYBPie.Name = "CBYBPie";
		System.Windows.Forms.ComboBox cBYBPie2 = this._CBYBPie;
		size = new System.Drawing.Size(44, 21);
		cBYBPie2.Size = size;
		this._CBYBPie.TabIndex = 91;
		this._CBXBPie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBXBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBXBPie.FormattingEnabled = true;
		this._CBXBPie.Items.AddRange(new object[41]
		{
			"-20", "-19", "-18", "-17", "-16", "-15", "-14", "-13", "-12", "-11",
			"-10", "-9", "-8", "-7", "-6", "-5", "-4", "-3", "-2", "-1",
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20"
		});
		System.Windows.Forms.ComboBox cBXBPie = this._CBXBPie;
		location = new System.Drawing.Point(223, 7);
		cBXBPie.Location = location;
		this._CBXBPie.Name = "CBXBPie";
		System.Windows.Forms.ComboBox cBXBPie2 = this._CBXBPie;
		size = new System.Drawing.Size(44, 21);
		cBXBPie2.Size = size;
		this._CBXBPie.TabIndex = 90;
		this.Label14.AutoSize = true;
		System.Windows.Forms.Label label137 = this.Label14;
		location = new System.Drawing.Point(121, 10);
		label137.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label138 = this.Label14;
		size = new System.Drawing.Size(14, 13);
		label138.Size = size;
		this.Label14.TabIndex = 89;
		this.Label14.Text = "Y";
		this.Label15.AutoSize = true;
		System.Windows.Forms.Label label139 = this.Label15;
		location = new System.Drawing.Point(76, 10);
		label139.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label140 = this.Label15;
		size = new System.Drawing.Size(15, 13);
		label140.Size = size;
		this.Label15.TabIndex = 88;
		this.Label15.Text = "X";
		this.TBYBPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBYBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYBPie = this.TBYBPie;
		location = new System.Drawing.Point(136, 7);
		tBYBPie.Location = location;
		this.TBYBPie.MaxLength = 2;
		this.TBYBPie.Name = "TBYBPie";
		this.TBYBPie.ReadOnly = true;
		System.Windows.Forms.TextBox tBYBPie2 = this.TBYBPie;
		size = new System.Drawing.Size(25, 21);
		tBYBPie2.Size = size;
		this.TBYBPie.TabIndex = 87;
		this.TBYBPie.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHVisibleBPie.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleBPie = this._CHVisibleBPie;
		location = new System.Drawing.Point(267, 83);
		cHVisibleBPie.Location = location;
		this._CHVisibleBPie.Name = "CHVisibleBPie";
		System.Windows.Forms.CheckBox cHVisibleBPie2 = this._CHVisibleBPie;
		size = new System.Drawing.Size(62, 17);
		cHVisibleBPie2.Size = size;
		this._CHVisibleBPie.TabIndex = 86;
		this._CHVisibleBPie.Text = "visible";
		this._CHVisibleBPie.UseVisualStyleBackColor = true;
		this._CHCentradoBPie.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentradoBPie = this._CHCentradoBPie;
		location = new System.Drawing.Point(80, 83);
		cHCentradoBPie.Location = location;
		this._CHCentradoBPie.Name = "CHCentradoBPie";
		System.Windows.Forms.CheckBox cHCentradoBPie2 = this._CHCentradoBPie;
		size = new System.Drawing.Size(76, 17);
		cHCentradoBPie2.Size = size;
		this._CHCentradoBPie.TabIndex = 85;
		this._CHCentradoBPie.Text = "centrado";
		this._CHCentradoBPie.UseVisualStyleBackColor = true;
		this._TBContenidoBPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBContenidoBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBContenidoBPie = this._TBContenidoBPie;
		location = new System.Drawing.Point(79, 32);
		tBContenidoBPie.Location = location;
		this._TBContenidoBPie.MaxLength = 250;
		this._TBContenidoBPie.Name = "TBContenidoBPie";
		System.Windows.Forms.TextBox tBContenidoBPie2 = this._TBContenidoBPie;
		size = new System.Drawing.Size(248, 21);
		tBContenidoBPie2.Size = size;
		this._TBContenidoBPie.TabIndex = 84;
		this.TBXBPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBXBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBXBPie = this.TBXBPie;
		location = new System.Drawing.Point(92, 7);
		tBXBPie.Location = location;
		this.TBXBPie.MaxLength = 2;
		this.TBXBPie.Name = "TBXBPie";
		this.TBXBPie.ReadOnly = true;
		System.Windows.Forms.TextBox tBXBPie2 = this.TBXBPie;
		size = new System.Drawing.Size(25, 21);
		tBXBPie2.Size = size;
		this.TBXBPie.TabIndex = 83;
		this.TBXBPie.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTipoBPie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoBPie.FormattingEnabled = true;
		this._CBTipoBPie.Items.AddRange(new object[5] { "", "normal", "negrita", "cursiva", "cursiva+n" });
		System.Windows.Forms.ComboBox cBTipoBPie = this._CBTipoBPie;
		location = new System.Drawing.Point(179, 57);
		cBTipoBPie.Location = location;
		this._CBTipoBPie.Name = "CBTipoBPie";
		System.Windows.Forms.ComboBox cBTipoBPie2 = this._CBTipoBPie;
		size = new System.Drawing.Size(85, 21);
		cBTipoBPie2.Size = size;
		this._CBTipoBPie.TabIndex = 82;
		this.Label16.AutoSize = true;
		System.Windows.Forms.Label label141 = this.Label16;
		location = new System.Drawing.Point(268, 10);
		label141.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label142 = this.Label16;
		size = new System.Drawing.Size(14, 13);
		label142.Size = size;
		this.Label16.TabIndex = 77;
		this.Label16.Text = "Y";
		this.Label17.AutoSize = true;
		System.Windows.Forms.Label label143 = this.Label17;
		location = new System.Drawing.Point(206, 10);
		label143.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label144 = this.Label17;
		size = new System.Drawing.Size(15, 13);
		label144.Size = size;
		this.Label17.TabIndex = 76;
		this.Label17.Text = "X";
		this._CBTamanoBPie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoBPie.FormattingEnabled = true;
		this._CBTamanoBPie.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoBPie = this._CBTamanoBPie;
		location = new System.Drawing.Point(271, 57);
		cBTamanoBPie.Location = location;
		this._CBTamanoBPie.Name = "CBTamanoBPie";
		System.Windows.Forms.ComboBox cBTamanoBPie2 = this._CBTamanoBPie;
		size = new System.Drawing.Size(56, 21);
		cBTamanoBPie2.Size = size;
		this._CBTamanoBPie.TabIndex = 73;
		this.Label50.AutoSize = true;
		this.Label50.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label145 = this.Label50;
		location = new System.Drawing.Point(8, 35);
		label145.Location = location;
		this.Label50.Name = "Label50";
		System.Windows.Forms.Label label146 = this.Label50;
		size = new System.Drawing.Size(65, 13);
		label146.Size = size;
		this.Label50.TabIndex = 72;
		this.Label50.Text = "Contenido";
		this.Label51.AutoSize = true;
		this.Label51.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label147 = this.Label51;
		location = new System.Drawing.Point(8, 10);
		label147.Location = location;
		this.Label51.Name = "Label51";
		System.Windows.Forms.Label label148 = this.Label51;
		size = new System.Drawing.Size(53, 13);
		label148.Size = size;
		this.Label51.TabIndex = 71;
		this.Label51.Text = "Posición";
		this._CBFuenteBPie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteBPie.FormattingEnabled = true;
		this._CBFuenteBPie.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteBPie = this._CBFuenteBPie;
		location = new System.Drawing.Point(79, 57);
		cBFuenteBPie.Location = location;
		this._CBFuenteBPie.Name = "CBFuenteBPie";
		System.Windows.Forms.ComboBox cBFuenteBPie2 = this._CBFuenteBPie;
		size = new System.Drawing.Size(94, 21);
		cBFuenteBPie2.Size = size;
		this._CBFuenteBPie.TabIndex = 5;
		this.Label52.AutoSize = true;
		this.Label52.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label149 = this.Label52;
		location = new System.Drawing.Point(8, 60);
		label149.Location = location;
		this.Label52.Name = "Label52";
		System.Windows.Forms.Label label150 = this.Label52;
		size = new System.Drawing.Size(45, 13);
		label150.Size = size;
		this.Label52.TabIndex = 4;
		this.Label52.Text = "Fuente";
		System.Windows.Forms.Button bCancelarP = this._BCancelarP;
		location = new System.Drawing.Point(864, 180);
		bCancelarP.Location = location;
		this._BCancelarP.Name = "BCancelarP";
		System.Windows.Forms.Button bCancelarP2 = this._BCancelarP;
		size = new System.Drawing.Size(69, 22);
		bCancelarP2.Size = size;
		this._BCancelarP.TabIndex = 77;
		this._BCancelarP.Text = "Cancelar";
		this._BCancelarP.UseVisualStyleBackColor = true;
		this._BCancelarP.Visible = false;
		System.Windows.Forms.Button bModificarP = this._BModificarP;
		location = new System.Drawing.Point(705, 180);
		bModificarP.Location = location;
		this._BModificarP.Name = "BModificarP";
		System.Windows.Forms.Button bModificarP2 = this._BModificarP;
		size = new System.Drawing.Size(77, 22);
		bModificarP2.Size = size;
		this._BModificarP.TabIndex = 78;
		this._BModificarP.Text = "Modificar";
		this._BModificarP.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bAceptarP = this._BAceptarP;
		location = new System.Drawing.Point(788, 180);
		bAceptarP.Location = location;
		this._BAceptarP.Name = "BAceptarP";
		System.Windows.Forms.Button bAceptarP2 = this._BAceptarP;
		size = new System.Drawing.Size(69, 22);
		bAceptarP2.Size = size;
		this._BAceptarP.TabIndex = 76;
		this._BAceptarP.Text = "Aceptar";
		this._BAceptarP.UseVisualStyleBackColor = true;
		this._BAceptarP.Visible = false;
		this._PanelPie.AllowDrop = true;
		this._PanelPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PanelPie.Controls.Add(this._Button39);
		this._PanelPie.Controls.Add(this._Button38);
		this._PanelPie.Controls.Add(this._Button37);
		this._PanelPie.Controls.Add(this._Button40);
		this._PanelPie.Controls.Add(this._Button36);
		this._PanelPie.Controls.Add(this._Button30);
		this._PanelPie.Controls.Add(this._Button35);
		this._PanelPie.Controls.Add(this._Button33);
		this._PanelPie.Controls.Add(this._Button34);
		this._PanelPie.Controls.Add(this._Button32);
		this._PanelPie.Controls.Add(this._Button31);
		System.Windows.Forms.Panel panelPie = this._PanelPie;
		location = new System.Drawing.Point(23, 17);
		panelPie.Location = location;
		this._PanelPie.Name = "PanelPie";
		System.Windows.Forms.Panel panelPie2 = this._PanelPie;
		size = new System.Drawing.Size(551, 192);
		panelPie2.Size = size;
		this._PanelPie.TabIndex = 24;
		this._Button39.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button39.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button61 = this._Button39;
		location = new System.Drawing.Point(-1, 172);
		button61.Location = location;
		this._Button39.Name = "Button39";
		System.Windows.Forms.Button button62 = this._Button39;
		size = new System.Drawing.Size(110, 19);
		button62.Size = size;
		this._Button39.TabIndex = 14;
		this._Button39.Text = "Elemento 39";
		this._Button39.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button39.UseVisualStyleBackColor = true;
		this._Button39.Visible = false;
		this._Button38.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button38.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button63 = this._Button38;
		location = new System.Drawing.Point(-1, 154);
		button63.Location = location;
		this._Button38.Name = "Button38";
		System.Windows.Forms.Button button64 = this._Button38;
		size = new System.Drawing.Size(110, 19);
		button64.Size = size;
		this._Button38.TabIndex = 13;
		this._Button38.Text = "Elemento 38";
		this._Button38.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button38.UseVisualStyleBackColor = true;
		this._Button38.Visible = false;
		this._Button37.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button37.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button65 = this._Button37;
		location = new System.Drawing.Point(-1, 136);
		button65.Location = location;
		this._Button37.Name = "Button37";
		System.Windows.Forms.Button button66 = this._Button37;
		size = new System.Drawing.Size(110, 19);
		button66.Size = size;
		this._Button37.TabIndex = 12;
		this._Button37.Text = "Elemento 37";
		this._Button37.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button37.UseVisualStyleBackColor = true;
		this._Button37.Visible = false;
		this._Button40.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._Button40.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button40.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button67 = this._Button40;
		location = new System.Drawing.Point(109, -1);
		button67.Location = location;
		this._Button40.Name = "Button40";
		System.Windows.Forms.Button button68 = this._Button40;
		size = new System.Drawing.Size(110, 57);
		button68.Size = size;
		this._Button40.TabIndex = 11;
		this._Button40.Text = "Firma";
		this._Button40.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button40.UseVisualStyleBackColor = true;
		this._Button40.Visible = false;
		this._Button36.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button36.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button69 = this._Button36;
		location = new System.Drawing.Point(282, -1);
		button69.Location = location;
		this._Button36.Name = "Button36";
		System.Windows.Forms.Button button70 = this._Button36;
		size = new System.Drawing.Size(110, 57);
		button70.Size = size;
		this._Button36.TabIndex = 10;
		this._Button36.Text = "Direccion";
		this._Button36.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button36.UseVisualStyleBackColor = true;
		this._Button36.Visible = false;
		this._Button30.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
		this._Button30.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button30.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button71 = this._Button30;
		location = new System.Drawing.Point(440, -1);
		button71.Location = location;
		this._Button30.Name = "Button30";
		System.Windows.Forms.Button button72 = this._Button30;
		size = new System.Drawing.Size(110, 57);
		button72.Size = size;
		this._Button30.TabIndex = 9;
		this._Button30.Text = "Firma";
		this._Button30.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button30.UseVisualStyleBackColor = true;
		this._Button30.Visible = false;
		this._Button35.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button35.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button73 = this._Button35;
		location = new System.Drawing.Point(-1, 99);
		button73.Location = location;
		this._Button35.Name = "Button35";
		System.Windows.Forms.Button button74 = this._Button35;
		size = new System.Drawing.Size(110, 19);
		button74.Size = size;
		this._Button35.TabIndex = 8;
		this._Button35.Text = "Elemento 35";
		this._Button35.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button35.UseVisualStyleBackColor = true;
		this._Button35.Visible = false;
		this._Button33.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button33.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button75 = this._Button33;
		location = new System.Drawing.Point(-1, 63);
		button75.Location = location;
		this._Button33.Name = "Button33";
		System.Windows.Forms.Button button76 = this._Button33;
		size = new System.Drawing.Size(110, 19);
		button76.Size = size;
		this._Button33.TabIndex = 7;
		this._Button33.Text = "Elemento 33";
		this._Button33.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button33.UseVisualStyleBackColor = true;
		this._Button33.Visible = false;
		this._Button34.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button34.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button77 = this._Button34;
		location = new System.Drawing.Point(-1, 81);
		button77.Location = location;
		this._Button34.Name = "Button34";
		System.Windows.Forms.Button button78 = this._Button34;
		size = new System.Drawing.Size(110, 19);
		button78.Size = size;
		this._Button34.TabIndex = 7;
		this._Button34.Text = "Elemento 34";
		this._Button34.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button34.UseVisualStyleBackColor = true;
		this._Button34.Visible = false;
		this._Button32.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button32.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button32.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button79 = this._Button32;
		location = new System.Drawing.Point(-1, 45);
		button79.Location = location;
		this._Button32.Name = "Button32";
		System.Windows.Forms.Button button80 = this._Button32;
		size = new System.Drawing.Size(110, 19);
		button80.Size = size;
		this._Button32.TabIndex = 6;
		this._Button32.Text = "Elemento 32";
		this._Button32.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button32.UseVisualStyleBackColor = true;
		this._Button32.Visible = false;
		this._Button31.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button31.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button31.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button81 = this._Button31;
		location = new System.Drawing.Point(-1, 27);
		button81.Location = location;
		this._Button31.Name = "Button31";
		System.Windows.Forms.Button button82 = this._Button31;
		size = new System.Drawing.Size(110, 19);
		button82.Size = size;
		this._Button31.TabIndex = 5;
		this._Button31.Text = "Elemento 31";
		this._Button31.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button31.UseVisualStyleBackColor = true;
		this._Button31.Visible = false;
		this.Label77.AutoSize = true;
		this.Label77.BackColor = System.Drawing.Color.Transparent;
		this.Label77.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label151 = this.Label77;
		location = new System.Drawing.Point(8, 18);
		label151.Location = location;
		this.Label77.Name = "Label77";
		System.Windows.Forms.Label label152 = this.Label77;
		size = new System.Drawing.Size(54, 13);
		label152.Size = size;
		this.Label77.TabIndex = 115;
		this.Label77.Text = "Formato";
		this.CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBFormato.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBFormato.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBFormato = this.CBFormato;
		location = new System.Drawing.Point(67, 15);
		cBFormato.Location = location;
		this.CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this.CBFormato;
		size = new System.Drawing.Size(51, 21);
		cBFormato2.Size = size;
		this.CBFormato.TabIndex = 116;
		this.GBFormato.BackColor = System.Drawing.Color.Transparent;
		this.GBFormato.Controls.Add(this._BRecopilar);
		this.GBFormato.Controls.Add(this._BPegar);
		this.GBFormato.Controls.Add(this._BCopiar);
		this.GBFormato.Controls.Add(this._BEliminar);
		this.GBFormato.Controls.Add(this._BCrear);
		this.GBFormato.Controls.Add(this._BSelec);
		this.GBFormato.Controls.Add(this.Label77);
		this.GBFormato.Controls.Add(this.CBFormato);
		System.Windows.Forms.GroupBox gBFormato = this.GBFormato;
		location = new System.Drawing.Point(314, 24);
		gBFormato.Location = location;
		this.GBFormato.Name = "GBFormato";
		System.Windows.Forms.GroupBox gBFormato2 = this.GBFormato;
		size = new System.Drawing.Size(669, 46);
		gBFormato2.Size = size;
		this.GBFormato.TabIndex = 117;
		this.GBFormato.TabStop = false;
		System.Windows.Forms.Button bRecopilar = this._BRecopilar;
		location = new System.Drawing.Point(215, 15);
		bRecopilar.Location = location;
		this._BRecopilar.Name = "BRecopilar";
		System.Windows.Forms.Button bRecopilar2 = this._BRecopilar;
		size = new System.Drawing.Size(83, 22);
		bRecopilar2.Size = size;
		this._BRecopilar.TabIndex = 122;
		this._BRecopilar.Text = "Recopilar";
		this._BRecopilar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bPegar = this._BPegar;
		location = new System.Drawing.Point(581, 15);
		bPegar.Location = location;
		this._BPegar.Name = "BPegar";
		System.Windows.Forms.Button bPegar2 = this._BPegar;
		size = new System.Drawing.Size(77, 22);
		bPegar2.Size = size;
		this._BPegar.TabIndex = 121;
		this._BPegar.Text = "Pegar";
		this._BPegar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCopiar = this._BCopiar;
		location = new System.Drawing.Point(496, 15);
		bCopiar.Location = location;
		this._BCopiar.Name = "BCopiar";
		System.Windows.Forms.Button bCopiar2 = this._BCopiar;
		size = new System.Drawing.Size(77, 22);
		bCopiar2.Size = size;
		this._BCopiar.TabIndex = 120;
		this._BCopiar.Text = "Copiar";
		this._BCopiar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(399, 15);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(77, 22);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 119;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(315, 15);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(77, 22);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 118;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bSelec = this._BSelec;
		location = new System.Drawing.Point(125, 15);
		bSelec.Location = location;
		this._BSelec.Name = "BSelec";
		System.Windows.Forms.Button bSelec2 = this._BSelec;
		size = new System.Drawing.Size(83, 22);
		bSelec2.Size = size;
		this._BSelec.TabIndex = 117;
		this._BSelec.Text = "Seleccionar";
		this._BSelec.UseVisualStyleBackColor = true;
		this.MSPrincipal.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.MSPrincipal.GripStyle = System.Windows.Forms.ToolStripGripStyle.Visible;
		this.MSPrincipal.Items.AddRange(new System.Windows.Forms.ToolStripItem[10] { this.TSMISesion, this.TSMIPre, this.TSMIRutina, this.TSMIFlujo, this.TSMIEstadistica, this.TSMIParametrizacion, this.TSMIDefiniciones, this.TSMIPrestaciones, this.TSMIConexion, this._TSMIAyuda });
		this.MSPrincipal.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.HorizontalStackWithOverflow;
		System.Windows.Forms.MenuStrip mSPrincipal = this.MSPrincipal;
		location = new System.Drawing.Point(0, 0);
		mSPrincipal.Location = location;
		this.MSPrincipal.Name = "MSPrincipal";
		this.MSPrincipal.ShowItemToolTips = true;
		System.Windows.Forms.MenuStrip mSPrincipal2 = this.MSPrincipal;
		size = new System.Drawing.Size(1008, 24);
		mSPrincipal2.Size = size;
		this.MSPrincipal.TabIndex = 118;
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
		this._TSMIFormatosInf.Enabled = false;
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
		this._Timer.Enabled = true;
		this._Timer.Interval = 60000;
		this.FolderBrowserDialog.RootFolder = System.Environment.SpecialFolder.MyComputer;
		this.FolderBrowserDialog.ShowNewFolderButton = false;
		this.GroupBox3.BackColor = System.Drawing.Color.Transparent;
		this.GroupBox3.Controls.Add(this._BModificar);
		this.GroupBox3.Controls.Add(this.Label12);
		System.Windows.Forms.GroupBox groupBox5 = this.GroupBox3;
		location = new System.Drawing.Point(113, 24);
		groupBox5.Location = location;
		this.GroupBox3.Name = "GroupBox3";
		System.Windows.Forms.GroupBox groupBox6 = this.GroupBox3;
		size = new System.Drawing.Size(187, 46);
		groupBox6.Size = size;
		this.GroupBox3.TabIndex = 120;
		this.GroupBox3.TabStop = false;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(95, 15);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(75, 22);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 117;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		this.Label12.AutoSize = true;
		this.Label12.BackColor = System.Drawing.Color.Transparent;
		this.Label12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label153 = this.Label12;
		location = new System.Drawing.Point(12, 18);
		label153.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label154 = this.Label12;
		size = new System.Drawing.Size(74, 13);
		label154.Size = size;
		this.Label12.TabIndex = 115;
		this.Label12.Text = "Distribución";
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
		this._BMenuP.BackColor = System.Drawing.Color.WhiteSmoke;
		this._BMenuP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bMenuP = this._BMenuP;
		location = new System.Drawing.Point(450, 2);
		bMenuP.Location = location;
		this._BMenuP.Name = "BMenuP";
		System.Windows.Forms.Button bMenuP2 = this._BMenuP;
		size = new System.Drawing.Size(124, 24);
		bMenuP2.Size = size;
		this._BMenuP.TabIndex = 220;
		this._BMenuP.Tag = "";
		this._BMenuP.Text = "Ir a Menú Principal";
		this._BMenuP.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._BMenuP.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 702);
		this.ClientSize = size;
		this.Controls.Add(this._BMenuP);
		this.Controls.Add(this.STSPrincipal);
		this.Controls.Add(this.MSPrincipal);
		this.Controls.Add(this.GBFormato);
		this.Controls.Add(this.GroupBox2);
		this.Controls.Add(this.GroupBox1);
		this.Controls.Add(this.GBInformes);
		this.Controls.Add(this.GroupBox3);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
		this.Name = "Menu54_FormatoInformes";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Definición de Formatos de Impresión]";
		this.GBInformes.ResumeLayout(false);
		this.GBInformes.PerformLayout();
		this.PIdI.ResumeLayout(false);
		this.PIdI.PerformLayout();
		this.PIdL.ResumeLayout(false);
		this.PIdL.PerformLayout();
		this._PanelId.ResumeLayout(false);
		this.PIdB.ResumeLayout(false);
		this.PIdB.PerformLayout();
		this.GroupBox1.ResumeLayout(false);
		this.GroupBox1.PerformLayout();
		this.PEncR.ResumeLayout(false);
		this.PEncR.PerformLayout();
		this.PEncL.ResumeLayout(false);
		this.PEncL.PerformLayout();
		this._PanelEnc.ResumeLayout(false);
		this.PEncB.ResumeLayout(false);
		this.PEncB.PerformLayout();
		this.GroupBox2.ResumeLayout(false);
		this.GroupBox2.PerformLayout();
		this.PPieI.ResumeLayout(false);
		this.PPieI.PerformLayout();
		this.PPieB.ResumeLayout(false);
		this.PPieB.PerformLayout();
		this._PanelPie.ResumeLayout(false);
		this.GBFormato.ResumeLayout(false);
		this.GBFormato.PerformLayout();
		this.MSPrincipal.ResumeLayout(false);
		this.MSPrincipal.PerformLayout();
		this.GroupBox3.ResumeLayout(false);
		this.GroupBox3.PerformLayout();
		this.STSPrincipal.ResumeLayout(false);
		this.STSPrincipal.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void ParametrizacionForInf_Load(object sender, EventArgs e)
	{
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "nobel", TextCompare: false) == 0)
		{
			Text = "A L L S Y S N E T    " + MyProject.Forms.Menu00_Base.LVersion.Text + "    [Definición de Formatos de Informes]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			BMenuP.Visible = false;
		}
		if (Operators.CompareString(MyProject.Forms.Menu00_Base.LSistema.Text, "neolab", TextCompare: false) == 0)
		{
			Text = "N E O L A B   2 . 0    [Definición de Formatos de Informes]    para " + MyProject.Forms.Menu00_Base.LCliente.Text;
			MSPrincipal.Visible = false;
		}
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		TSSLEstacion.Text = MyProject.Forms.Menu00_Base.TSSLEstacion.Text;
		TSSLServidor.Text = MyProject.Forms.Menu00_Base.TSSLServidor.Text;
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		TSSLFecha.Text = MyProject.Forms.Menu00_Base.TSSLFecha.Text;
		TSSLHora.Text = MyProject.Forms.Menu00_Base.TSSLHora.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
		admin = Class4.EsAdmin(TSSLUsuario.Text);
		soporte = Class4.EsSoporte(TSSLUsuario.Text);
		LeerAtributos(perfil);
		LeerFormatos();
		conjunto = 0;
		CBFormato.Text = conjunto.ToString();
		OcultarElementos();
		CHNoVisiblesI.Checked = true;
		CHNoVisiblesE.Checked = true;
		CHNoVisiblesP.Checked = true;
		LeerComponentes(conjunto, "I");
		LeerComponentes(conjunto, "E");
		LeerComponentes(conjunto, "P");
		if (Operators.CompareString(Strings.Mid(perfil, 32, 1), "1", TextCompare: false) == 0)
		{
			BModificarI.Enabled = true;
			BModificarE.Enabled = true;
			BModificarP.Enabled = true;
		}
		else
		{
			BModificarI.Enabled = false;
			BModificarE.Enabled = false;
			BModificarP.Enabled = false;
		}
		TSSLHora.Text = Class4.IngresoDe(TSSLEstacion.Text, TSSLUsuario.Text);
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

	private void ParamInf_Activated(object sender, EventArgs e)
	{
		TSSLUsuario.Text = MyProject.Forms.Menu00_Base.TSSLUsuario.Text;
		perfil = MyProject.Forms.Menu00_Base.LPerfil.Text;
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
				TSMIFormatosInf.Enabled = false;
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
			if (Operators.CompareString(Strings.Mid(atributo, 54, 4), "0000", TextCompare: false) == 0)
			{
				TSMIPrestacionesDef.Enabled = false;
			}
			else
			{
				TSMIPrestacionesDef.Enabled = true;
			}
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

	private void LeerFormatos()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'procedencias' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				CBFormato.Items.Clear();
				while (oleDbDataReader.Read())
				{
					CBFormato.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
		}
	}

	private void LeerComponentes(int conjunto, string seccion)
	{
		if (Operators.CompareString(seccion, "E", TextCompare: false) == 0)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosdefL WHERE informe= 1 ORDER BY nombre", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					CBOrigen.Items.Clear();
					while (oleDbDataReader.Read())
					{
						CBOrigen.Items.Add(oleDbDataReader["nombre"].ToString());
					}
				}
			}
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT * FROM elementosinfL WHERE conjunto= " + Conversions.ToString(conjunto) + " AND seccion= '" + seccion + "' ORDER BY elemento", oleDbConnection2);
		checked
		{
			using (oleDbConnection2)
			{
				oleDbConnection2.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
				if (!oleDbDataReader2.HasRows)
				{
					return;
				}
				bool flag = false;
				while (oleDbDataReader2.Read())
				{
					elemento = Conversions.ToInteger(oleDbDataReader2["elemento"]);
					itipoele[elemento] = oleDbDataReader2["tipo"].ToString();
					iposicionx[elemento] = Conversions.ToInteger(oleDbDataReader2["posicionx"]);
					iposiciony[elemento] = Conversions.ToInteger(oleDbDataReader2["posiciony"]);
					iajustex[elemento] = Conversions.ToInteger(oleDbDataReader2["ajustex"]);
					iajustey[elemento] = Conversions.ToInteger(oleDbDataReader2["ajustey"]);
					ivisible[elemento] = (byte)Conversions.ToInteger(oleDbDataReader2["habilitado"]);
					if ((Operators.CompareString(seccion, "I", TextCompare: false) == 0) & (ivisible[elemento] == 1))
					{
						flag = true;
					}
					string text = oleDbDataReader2["formato"].ToString();
					if ((Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "F", TextCompare: false) == 0))
					{
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						iubicacion[elemento] = oleDbDataReader2["ubicacion"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itamano[elemento] = Conversions.ToInteger(text);
						}
					}
					if ((Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "D", TextCompare: false) == 0))
					{
						inombre[elemento] = oleDbDataReader2["nombre"].ToString();
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itipo[elemento] = Strings.Mid(text, 1, 10).Trim();
							ifuente[elemento] = Strings.Mid(text, 11, 10).Trim();
							itamano[elemento] = Conversions.ToInteger(Strings.Mid(text, 21, 2));
							icentrado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 23, 1));
							isubrayado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 24, 1));
						}
					}
					if (Operators.CompareString(itipoele[elemento], "R", TextCompare: false) == 0)
					{
						iubicacion[elemento] = oleDbDataReader2["numero"].ToString();
						icontenido[elemento] = oleDbDataReader2["contenido"].ToString();
						if (Operators.CompareString(text, "", TextCompare: false) != 0)
						{
							itipo[elemento] = Strings.Mid(text, 1, 10).Trim();
							ifuente[elemento] = Strings.Mid(text, 11, 10).Trim();
							itamano[elemento] = Conversions.ToInteger(Strings.Mid(text, 21, 2));
							isubrayado[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 23, 1));
							itipoc[elemento] = Strings.Mid(text, 25, 10).Trim();
							ifuentec[elemento] = Strings.Mid(text, 35, 10).Trim();
							itamanoc[elemento] = Conversions.ToInteger(Strings.Mid(text, 45, 2));
							isubrayadoc[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 47, 1));
							if ((Operators.CompareString(Strings.Mid(text, 48, 2), "", TextCompare: false) == 0) | !Versioned.IsNumeric(Strings.Mid(text, 48, 2)))
							{
								isepx[elemento] = 10;
							}
							else
							{
								isepx[elemento] = (byte)Conversions.ToInteger(Strings.Mid(text, 48, 2));
							}
							icars[elemento] = Strings.Mid(text, 50, 2);
						}
					}
					if (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0 && Operators.CompareString(text, "", TextCompare: false) != 0)
					{
						if (Versioned.IsNumeric(Strings.Mid(text, 1, 3)))
						{
							itamano[elemento] = Conversions.ToInteger(Strings.Mid(text, 1, 3));
						}
						if (Versioned.IsNumeric(Strings.Mid(text, 4, 3)))
						{
							itamanoc[elemento] = Conversions.ToInteger(Strings.Mid(text, 4, 3));
						}
					}
					bool flag2 = true;
					if ((Operators.CompareString(seccion, "I", TextCompare: false) == 0) & !CHNoVisiblesI.Checked & (ivisible[elemento] == 0))
					{
						flag2 = false;
					}
					if ((Operators.CompareString(seccion, "E", TextCompare: false) == 0) & !CHNoVisiblesE.Checked & (ivisible[elemento] == 0))
					{
						flag2 = false;
					}
					if ((Operators.CompareString(seccion, "P", TextCompare: false) == 0) & !CHNoVisiblesP.Checked & (ivisible[elemento] == 0))
					{
						flag2 = false;
					}
					if (flag2)
					{
						if ((Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "F", TextCompare: false) == 0))
						{
							MostrarElementoI(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "img", iubicacion[elemento]);
						}
						if ((Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "D", TextCompare: false) == 0))
						{
							MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], inombre[elemento]);
						}
						if (Operators.CompareString(itipoele[elemento], "R", TextCompare: false) == 0)
						{
							MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], icontenido[elemento]);
						}
						if (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0)
						{
							MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "marco");
						}
					}
					else
					{
						OcultarElemento(elemento);
					}
				}
				if (Operators.CompareString(seccion, "I", TextCompare: false) == 0)
				{
					if (flag)
					{
						chkSin.Checked = false;
					}
					else
					{
						chkSin.Checked = true;
					}
				}
			}
		}
	}

	public void OcultarElementos()
	{
		Button00.Visible = false;
		Button01.Visible = false;
		Button02.Visible = false;
		Button03.Visible = false;
		Button04.Visible = false;
		Button05.Visible = false;
		Button06.Visible = false;
		Button07.Visible = false;
		Button08.Visible = false;
		Button09.Visible = false;
		Button10.Visible = false;
		Button11.Visible = false;
		Button12.Visible = false;
		Button13.Visible = false;
		Button14.Visible = false;
		Button15.Visible = false;
		Button16.Visible = false;
		Button17.Visible = false;
		Button18.Visible = false;
		Button19.Visible = false;
		Button20.Visible = false;
		Button21.Visible = false;
		Button22.Visible = false;
		Button23.Visible = false;
		Button24.Visible = false;
		Button25.Visible = false;
		Button28.Visible = false;
		Button29.Visible = false;
		Button30.Visible = false;
		Button31.Visible = false;
		Button32.Visible = false;
		Button33.Visible = false;
		Button34.Visible = false;
		Button35.Visible = false;
		Button36.Visible = false;
		Button37.Visible = false;
		Button38.Visible = false;
		Button39.Visible = false;
		Button40.Visible = false;
	}

	private void OcultarElemento(int item)
	{
		switch (item)
		{
		case 0:
			Button00.Visible = false;
			break;
		case 1:
			Button01.Visible = false;
			break;
		case 2:
			Button02.Visible = false;
			break;
		case 3:
			Button03.Visible = false;
			break;
		case 4:
			Button04.Visible = false;
			break;
		case 5:
			Button05.Visible = false;
			break;
		case 6:
			Button06.Visible = false;
			break;
		case 7:
			Button07.Visible = false;
			break;
		case 8:
			Button08.Visible = false;
			break;
		case 9:
			Button09.Visible = false;
			break;
		case 10:
			Button10.Visible = false;
			break;
		case 11:
			Button11.Visible = false;
			break;
		case 12:
			Button12.Visible = false;
			break;
		case 13:
			Button13.Visible = false;
			break;
		case 14:
			Button14.Visible = false;
			break;
		case 15:
			Button15.Visible = false;
			break;
		case 16:
			Button16.Visible = false;
			break;
		case 17:
			Button17.Visible = false;
			break;
		case 18:
			Button18.Visible = false;
			break;
		case 19:
			Button19.Visible = false;
			break;
		case 20:
			Button20.Visible = false;
			break;
		case 21:
			Button21.Visible = false;
			break;
		case 22:
			Button22.Visible = false;
			break;
		case 23:
			Button23.Visible = false;
			break;
		case 24:
			Button24.Visible = false;
			break;
		case 25:
			Button25.Visible = false;
			break;
		case 26:
			break;
		case 27:
			break;
		case 28:
			Button28.Visible = false;
			break;
		case 29:
			Button29.Visible = false;
			break;
		case 30:
			Button30.Visible = false;
			break;
		case 31:
			Button31.Visible = false;
			break;
		case 32:
			Button32.Visible = false;
			break;
		case 33:
			Button33.Visible = false;
			break;
		case 34:
			Button34.Visible = false;
			break;
		case 35:
			Button35.Visible = false;
			break;
		case 36:
			Button36.Visible = false;
			break;
		case 37:
			Button37.Visible = false;
			break;
		case 38:
			Button38.Visible = false;
			break;
		case 39:
			Button39.Visible = false;
			break;
		case 40:
			Button40.Visible = false;
			break;
		}
	}

	private void MostrarElementoB(int item, byte corX, byte corY, string nombre)
	{
		checked
		{
			int num = (corX - 1) * 110;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			switch (item)
			{
			case 1:
			{
				Button01.Visible = true;
				Button button4 = Button01;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button01.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button01.Text = nombre;
				}
				break;
			}
			case 2:
			{
				Button02.Visible = true;
				Button button20 = Button02;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button02.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button02.Text = nombre;
				}
				break;
			}
			case 3:
			{
				Button03.Visible = true;
				Button button28 = Button03;
				Point location = new Point(num, num2);
				button28.Location = location;
				Button03.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button03.Text = nombre;
				}
				break;
			}
			case 4:
			{
				Button04.Visible = true;
				Button button12 = Button04;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button04.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button04.Text = nombre;
				}
				break;
			}
			case 5:
			{
				Button05.Visible = true;
				Button button32 = Button05;
				Point location = new Point(num, num2);
				button32.Location = location;
				Button05.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button05.Text = nombre;
				}
				break;
			}
			case 6:
			{
				Button06.Visible = true;
				Button button24 = Button06;
				Point location = new Point(num, num2);
				button24.Location = location;
				Button06.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button06.Text = nombre;
				}
				break;
			}
			case 7:
			{
				Button07.Visible = true;
				Button button16 = Button07;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button07.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button07.Text = nombre;
				}
				break;
			}
			case 8:
			{
				Button08.Visible = true;
				Button button8 = Button08;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button08.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button08.Text = nombre;
				}
				break;
			}
			case 10:
			{
				Button10.Visible = true;
				Button button34 = Button10;
				Point location = new Point(num, num2);
				button34.Location = location;
				Button10.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button10.Text = nombre;
				}
				break;
			}
			case 11:
			{
				Button11.Visible = true;
				Button button30 = Button11;
				Point location = new Point(num, num2);
				button30.Location = location;
				Button11.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button11.Text = nombre;
				}
				break;
			}
			case 12:
			{
				Button12.Visible = true;
				Button button26 = Button12;
				Point location = new Point(num, num2);
				button26.Location = location;
				Button12.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button12.Text = nombre;
				}
				break;
			}
			case 13:
			{
				Button13.Visible = true;
				Button button22 = Button13;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button13.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button13.Text = nombre;
				}
				break;
			}
			case 14:
			{
				Button14.Visible = true;
				Button button18 = Button14;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button14.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button14.Text = nombre;
				}
				break;
			}
			case 15:
			{
				Button15.Visible = true;
				Button button14 = Button15;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button15.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button15.Text = nombre;
				}
				break;
			}
			case 16:
			{
				Button16.Visible = true;
				Button button10 = Button16;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button16.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button16.Text = nombre;
				}
				break;
			}
			case 17:
			{
				Button17.Visible = true;
				Button button6 = Button17;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button17.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button17.Text = nombre;
				}
				break;
			}
			case 18:
			{
				Button18.Visible = true;
				Button button2 = Button18;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button18.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button18.Text = nombre;
				}
				break;
			}
			case 19:
			{
				Button19.Visible = true;
				Button button33 = Button19;
				Point location = new Point(num, num2);
				button33.Location = location;
				Button19.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button19.Text = nombre;
				}
				break;
			}
			case 20:
			{
				Button20.Visible = true;
				Button button31 = Button20;
				Point location = new Point(num, num2);
				button31.Location = location;
				Button20.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button20.Text = nombre;
				}
				break;
			}
			case 21:
			{
				Button21.Visible = true;
				Button button29 = Button21;
				Point location = new Point(num, num2);
				button29.Location = location;
				Button21.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button21.Text = nombre;
				}
				break;
			}
			case 22:
			{
				Button22.Visible = true;
				Button button27 = Button22;
				Point location = new Point(num, num2);
				button27.Location = location;
				Button22.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button22.Text = nombre;
				}
				break;
			}
			case 23:
			{
				Button23.Visible = true;
				Button button25 = Button23;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button23.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button23.Text = nombre;
				}
				break;
			}
			case 24:
			{
				Button24.Visible = true;
				Button button23 = Button24;
				Point location = new Point(num, num2);
				button23.Location = location;
				Button24.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button24.Text = nombre;
				}
				break;
			}
			case 25:
			{
				Button25.Visible = true;
				Button button21 = Button25;
				Point location = new Point(num, num2);
				button21.Location = location;
				Button25.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button25.Text = nombre;
				}
				break;
			}
			case 26:
				break;
			case 27:
				break;
			case 28:
			{
				Button28.Visible = true;
				Button button19 = Button28;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button28.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button28.Text = nombre;
				}
				break;
			}
			case 29:
			{
				Button29.Visible = true;
				Button button17 = Button29;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button29.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button29.Text = nombre;
				}
				break;
			}
			case 31:
			{
				Button31.Visible = true;
				Button button15 = Button31;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button31.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button31.Text = nombre;
				}
				break;
			}
			case 32:
			{
				Button32.Visible = true;
				Button button13 = Button32;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button32.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button32.Text = nombre;
				}
				break;
			}
			case 33:
			{
				Button33.Visible = true;
				Button button11 = Button33;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button33.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button33.Text = nombre;
				}
				break;
			}
			case 34:
			{
				Button34.Visible = true;
				Button button9 = Button34;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button34.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button34.Text = nombre;
				}
				break;
			}
			case 35:
			{
				Button35.Visible = true;
				Button button7 = Button35;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button35.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button35.Text = nombre;
				}
				break;
			}
			case 37:
			{
				Button37.Visible = true;
				Button button5 = Button37;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button37.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button37.Text = nombre;
				}
				break;
			}
			case 38:
			{
				Button38.Visible = true;
				Button button3 = Button38;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button38.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button38.Text = nombre;
				}
				break;
			}
			case 39:
			{
				Button39.Visible = true;
				Button button = Button39;
				Point location = new Point(num, num2);
				button.Location = location;
				Button39.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button39.Text = nombre;
				}
				break;
			}
			case 9:
			case 30:
			case 36:
				break;
			}
		}
	}

	private void MostrarElementoI(int item, byte corX, byte corY, string nombre, string ub)
	{
		checked
		{
			int num = (corX - 1) * 110;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			switch (item)
			{
			case 0:
			{
				Button00.Visible = true;
				Button button3 = Button00;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button00.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button00.Text = nombre;
				}
				if (servidorlab.Contains("Jet"))
				{
					string filename3 = TBUbicacionI.Text;
					try
					{
						Image backgroundImage3 = Image.FromFile(filename3);
						Button00.BackgroundImage = backgroundImage3;
					}
					catch (Exception ex5)
					{
						ProjectData.SetProjectError(ex5);
						Exception ex6 = ex5;
						ProjectData.ClearProjectError();
					}
				}
				if (servidorlab.Contains("SQL"))
				{
					MostrarImagen(0, ub);
				}
				break;
			}
			case 9:
			{
				Button09.Visible = true;
				Button button5 = Button09;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button09.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button09.Text = nombre;
				}
				if (servidorlab.Contains("Jet"))
				{
					string filename5 = TBUbicacionI.Text;
					try
					{
						Image backgroundImage5 = Image.FromFile(filename5);
						Button09.BackgroundImage = backgroundImage5;
					}
					catch (Exception ex9)
					{
						ProjectData.SetProjectError(ex9);
						Exception ex10 = ex9;
						ProjectData.ClearProjectError();
					}
				}
				if (servidorlab.Contains("SQL"))
				{
					MostrarImagen(9, ub);
				}
				break;
			}
			case 30:
			{
				Button30.Visible = true;
				Button button4 = Button30;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button30.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button30.Text = nombre;
				}
				if (servidorlab.Contains("Jet"))
				{
					string filename4 = TBUbicacionI.Text;
					try
					{
						Image backgroundImage4 = Image.FromFile(filename4);
						Button30.BackgroundImage = backgroundImage4;
					}
					catch (Exception ex7)
					{
						ProjectData.SetProjectError(ex7);
						Exception ex8 = ex7;
						ProjectData.ClearProjectError();
					}
				}
				if (servidorlab.Contains("SQL"))
				{
					MostrarImagen(30, ub);
				}
				break;
			}
			case 36:
			{
				Button36.Visible = true;
				Button button2 = Button36;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button36.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button36.Text = nombre;
				}
				if (servidorlab.Contains("Jet"))
				{
					string filename2 = TBUbicacionI.Text;
					try
					{
						Image backgroundImage2 = Image.FromFile(filename2);
						Button36.BackgroundImage = backgroundImage2;
					}
					catch (Exception ex3)
					{
						ProjectData.SetProjectError(ex3);
						Exception ex4 = ex3;
						ProjectData.ClearProjectError();
					}
				}
				if (servidorlab.Contains("SQL"))
				{
					MostrarImagen(36, ub);
				}
				break;
			}
			case 40:
			{
				Button40.Visible = true;
				Button button = Button40;
				Point location = new Point(num, num2);
				button.Location = location;
				Button40.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button40.Text = nombre;
				}
				if (servidorlab.Contains("Jet"))
				{
					string filename = TBUbicacionI.Text;
					try
					{
						Image backgroundImage = Image.FromFile(filename);
						Button40.BackgroundImage = backgroundImage;
					}
					catch (Exception ex)
					{
						ProjectData.SetProjectError(ex);
						Exception ex2 = ex;
						ProjectData.ClearProjectError();
					}
				}
				if (servidorlab.Contains("SQL"))
				{
					MostrarImagen(40, ub);
				}
				break;
			}
			}
		}
	}

	private void LeerComponenteB(int ele)
	{
		Point location;
		if (ele < 10)
		{
			LPropiedadesI.Text = "Propiedades de Elemento " + ele;
			Panel pIdB = PIdB;
			location = new Point(594, 32);
			pIdB.Location = location;
			PIdB.Visible = true;
			PIdI.Visible = false;
			TBXBId.Text = Strings.Format(iposicionx[ele], "00");
			TBYBId.Text = Strings.Format(iposiciony[ele], "00");
			CBXBId.Text = Conversions.ToString(iajustex[ele]);
			CBYBId.Text = Conversions.ToString(iajustey[ele]);
			TBContenidoBId.Text = icontenido[ele];
			CBFuenteBId.Text = ifuente[ele];
			CBTipoBId.Text = itipo[ele];
			CBTamanoBId.Text = Conversions.ToString(itamano[ele]);
			if (icentrado[ele] == 0)
			{
				CHCentradoBId.Checked = false;
			}
			else
			{
				CHCentradoBId.Checked = true;
			}
			if (isubrayado[ele] == 0)
			{
				CHSubrayadoBId.Checked = false;
			}
			else
			{
				CHSubrayadoBId.Checked = true;
			}
			if (ivisible[ele] == 0)
			{
				CHVisibleBId.Checked = false;
			}
			else
			{
				CHVisibleBId.Checked = true;
			}
			return;
		}
		if (ele < 30)
		{
			LPropiedadesE.Text = "Propiedades de Elemento " + ele;
			Panel pEncB = PEncB;
			location = new Point(594, 32);
			pEncB.Location = location;
			PEncB.Visible = true;
			PEncR.Visible = false;
			PEncL.Visible = false;
			TBXBEnc.Text = Strings.Format(iposicionx[ele], "00");
			TBYBEnc.Text = Strings.Format(iposiciony[ele], "00");
			CBXBEnc.Text = Conversions.ToString(iajustex[ele]);
			CBYBEnc.Text = Conversions.ToString(iajustey[ele]);
			TBContenidoBEnc.Text = icontenido[ele];
			CBFuenteBEnc.Text = ifuente[ele];
			CBTipoBEnc.Text = itipo[ele];
			CBTamanoBEnc.Text = Conversions.ToString(itamano[ele]);
			if (isubrayado[ele] == 0)
			{
				CHSubrayadoBEnc.Checked = false;
			}
			else
			{
				CHSubrayadoBEnc.Checked = true;
			}
			if (ivisible[ele] == 0)
			{
				CHVisibleBEnc.Checked = false;
			}
			else
			{
				CHVisibleBEnc.Checked = true;
			}
			return;
		}
		LPropiedadesP.Text = "Propiedades de Elemento " + ele;
		Panel pPieB = PPieB;
		location = new Point(594, 32);
		pPieB.Location = location;
		PPieB.Visible = true;
		PPieI.Visible = false;
		TBXBPie.Text = Strings.Format(iposicionx[ele], "00");
		TBYBPie.Text = Strings.Format(iposiciony[ele], "00");
		CBXBPie.Text = Conversions.ToString(iajustex[ele]);
		CBYBPie.Text = Conversions.ToString(iajustey[ele]);
		TBContenidoBPie.Text = icontenido[ele];
		CBFuenteBPie.Text = ifuente[ele];
		CBTipoBPie.Text = itipo[ele];
		CBTamanoBPie.Text = Conversions.ToString(itamano[ele]);
		if (icentrado[ele] == 0)
		{
			CHCentradoBPie.Checked = false;
		}
		else
		{
			CHCentradoBPie.Checked = true;
		}
		if (isubrayado[ele] == 0)
		{
			CHSubrayadoBPie.Checked = false;
		}
		else
		{
			CHSubrayadoBPie.Checked = true;
		}
		if (ivisible[ele] == 0)
		{
			CHVisibleBPie.Checked = false;
			CHPrefPD.Checked = false;
		}
		if (ivisible[ele] == 1)
		{
			CHVisibleBPie.Checked = true;
			CHPrefPD.Checked = false;
		}
		if (ivisible[ele] == 2)
		{
			CHVisibleBPie.Checked = false;
			CHPrefPD.Checked = true;
		}
		if (ivisible[ele] == 3)
		{
			CHVisibleBPie.Checked = true;
			CHPrefPD.Checked = true;
		}
	}

	private void LeerComponenteR(int ele)
	{
		LPropiedadesE.Text = "Propiedades de Elemento " + ele;
		Panel pEncR = PEncR;
		Point location = new Point(594, 32);
		pEncR.Location = location;
		PEncB.Visible = false;
		PEncL.Visible = false;
		PEncR.Visible = true;
		TBXREnc.Text = Strings.Format(iposicionx[ele], "00");
		TBYREnc.Text = Strings.Format(iposiciony[ele], "00");
		CBXREnc.Text = Conversions.ToString(iajustex[ele]);
		CBYREnc.Text = Conversions.ToString(iajustey[ele]);
		CBOrigen.Text = NombreDe(iubicacion[ele]);
		TBContenidoREnc.Text = icontenido[ele];
		CBFuenteREncA.Text = ifuente[ele];
		CBTipoREncA.Text = itipo[ele];
		CBTamanoREncA.Text = Conversions.ToString(itamano[ele]);
		CBFuenteREncB.Text = ifuentec[ele];
		CBTipoREncB.Text = itipoc[ele];
		CBTamanoREncB.Text = Conversions.ToString(itamanoc[ele]);
		if (isubrayado[ele] == 0)
		{
			CHSubrayadoREncA.Checked = false;
		}
		else
		{
			CHSubrayadoREncA.Checked = true;
		}
		if (isubrayadoc[ele] == 0)
		{
			CHSubrayadoREncB.Checked = false;
		}
		else
		{
			CHSubrayadoREncB.Checked = true;
		}
		if (ivisible[ele] == 0)
		{
			CHVisibleREncA.Checked = false;
			CHVisibleREncB.Checked = false;
		}
		if (ivisible[ele] == 1)
		{
			CHVisibleREncA.Checked = true;
			CHVisibleREncB.Checked = false;
		}
		if (ivisible[ele] == 2)
		{
			CHVisibleREncA.Checked = false;
			CHVisibleREncB.Checked = true;
		}
		if (ivisible[ele] == 3)
		{
			CHVisibleREncA.Checked = true;
			CHVisibleREncB.Checked = true;
		}
		CBSepX.Text = Conversions.ToString(isepx[ele]);
		TBMaxREncB.Text = icars[ele];
	}

	private void LeerComponenteI(int ele)
	{
		if (ele == -1)
		{
			LPropiedadesI.Text = "Propiedades";
		}
		Point location;
		if ((ele == 0) | (ele == 9))
		{
			LPropiedadesI.Text = "Propiedades de Elemento " + ele;
			TBElementoI.Text = ele.ToString();
			Panel pIdI = PIdI;
			location = new Point(594, 32);
			pIdI.Location = location;
			PIdB.Visible = false;
			PIdI.Visible = true;
			TBXI.Text = Strings.Format(iposicionx[ele], "00");
			TBYI.Text = Strings.Format(iposiciony[ele], "00");
			CBXI.Text = Conversions.ToString(iajustex[ele]);
			CBYI.Text = Conversions.ToString(iajustey[ele]);
			TBNombreI.Text = icontenido[ele];
			TBUbicacionI.Text = iubicacion[ele];
			CBTamI.Text = Conversions.ToString(itamano[ele]);
			if (ivisible[ele] == 0)
			{
				CHVisibleI.Checked = false;
			}
			else
			{
				CHVisibleI.Checked = true;
			}
			return;
		}
		LPropiedadesP.Text = "Propiedades de Elemento " + ele;
		TBElementoP.Text = ele.ToString();
		Panel pPieI = PPieI;
		location = new Point(594, 32);
		pPieI.Location = location;
		PPieB.Visible = false;
		PPieI.Visible = true;
		TBXP.Text = Strings.Format(iposicionx[ele], "00");
		TBYP.Text = Strings.Format(iposiciony[ele], "00");
		CBXP.Text = Conversions.ToString(iajustex[ele]);
		CBYP.Text = Conversions.ToString(iajustey[ele]);
		TBNombreP.Text = icontenido[ele];
		TBUbicacionP.Text = iubicacion[ele];
		CBTamP.Text = Conversions.ToString(itamano[ele]);
		if (ivisible[ele] == 0)
		{
			CHVisibleP.Checked = false;
			CHPrefPI.Checked = false;
		}
		if (ivisible[ele] == 1)
		{
			CHVisibleP.Checked = true;
			CHPrefPI.Checked = false;
		}
		if (ivisible[ele] == 2)
		{
			CHVisibleP.Checked = false;
			CHPrefPI.Checked = true;
		}
		if (ivisible[ele] == 3)
		{
			CHVisibleP.Checked = true;
			CHPrefPI.Checked = true;
		}
	}

	private void LeerComponenteL(int ele)
	{
		LPropiedadesE.Text = "Propiedades de Elemento " + ele;
		Panel pEncL = PEncL;
		Point location = new Point(594, 32);
		pEncL.Location = location;
		PEncB.Visible = false;
		PEncR.Visible = false;
		PEncL.Visible = true;
		TBXLEnc.Text = Strings.Format(iposicionx[ele], "00");
		TBYLEnc.Text = Strings.Format(iposiciony[ele], "00");
		CBXLEnc.Text = Conversions.ToString(iajustex[ele]);
		CBYLEnc.Text = Conversions.ToString(iajustey[ele]);
		TBAnchoLEnc.Text = Conversions.ToString(itamano[ele]);
		TBAltoLEnc.Text = Conversions.ToString(itamanoc[ele]);
		if (ivisible[ele] == 1)
		{
			CHVisibleLEnc.Checked = true;
		}
		else
		{
			CHVisibleLEnc.Checked = false;
		}
	}

	private void Panel1_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void PanelId_DragOver(object sender, DragEventArgs e)
	{
		int num = 40;
		int num2 = 110;
		string str = e.Data.GetData(DataFormats.Text).ToString();
		checked
		{
			if (Operators.CompareString(Strings.Left(str, 6), "Button", TextCompare: false) == 0)
			{
				elemento = Conversions.ToInteger(Strings.Right(str, 2));
				int num3 = (int)Math.Round(Conversion.Int((double)(e.X - num - Location.X) / 110.0));
				int num4 = (int)Math.Round(Conversion.Int((double)(e.Y - num2 - Location.Y) / 19.0));
				if (num3 > 4)
				{
					num3 = 4;
				}
				if (num3 < 0)
				{
					num3 = 0;
				}
				if (num4 > 5)
				{
					num4 = 5;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
				iposicionx[elemento] = num3 + 1;
				iposiciony[elemento] = num4 + 1;
				if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
				{
					MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
					LeerComponenteB(elemento);
				}
				if (Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0)
				{
					MostrarElementoI(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "", iubicacion[elemento]);
					LeerComponenteI(elemento);
				}
			}
		}
	}

	private void PanelEnc_DragOver(object sender, DragEventArgs e)
	{
		int num = 40;
		int num2 = 300;
		string str = e.Data.GetData(DataFormats.Text).ToString();
		checked
		{
			if (Operators.CompareString(Strings.Left(str, 6), "Button", TextCompare: false) == 0)
			{
				elemento = Conversions.ToInteger(Strings.Right(str, 2));
				int num3 = (int)Math.Round(Conversion.Int((double)(e.X - num - Location.X) / 110.0));
				int num4 = (int)Math.Round(Conversion.Int((double)(e.Y - num2 - Location.Y) / 19.0));
				if (num3 > 9)
				{
					num3 = 9;
				}
				if (num3 < 0)
				{
					num3 = 0;
				}
				if (num4 > 8)
				{
					num4 = 8;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
				iposicionx[elemento] = num3 + 1;
				iposiciony[elemento] = num4 + 1;
				if (Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0)
				{
					MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
					LeerComponenteB(elemento);
				}
				if (Operators.CompareString(itipoele[elemento], "R", TextCompare: false) == 0)
				{
					MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
					LeerComponenteR(elemento);
				}
				if (Operators.CompareString(itipoele[elemento], "L", TextCompare: false) == 0)
				{
					MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
					LeerComponenteL(elemento);
				}
			}
		}
	}

	private void PanelPie_DragOver(object sender, DragEventArgs e)
	{
		int num = 40;
		int num2 = 500;
		string str = e.Data.GetData(DataFormats.Text).ToString();
		checked
		{
			if (Operators.CompareString(Strings.Left(str, 6), "Button", TextCompare: false) == 0)
			{
				elemento = Conversions.ToInteger(Strings.Right(str, 2));
				int num3 = (int)Math.Round(Conversion.Int((double)(e.X - num - Location.X) / 110.0));
				int num4 = (int)Math.Round(Conversion.Int((double)(e.Y - num2 - Location.Y) / 19.0));
				if (num3 > 6)
				{
					num3 = 6;
				}
				if (num3 < 0)
				{
					num3 = 0;
				}
				if (num4 > 9)
				{
					num4 = 9;
				}
				if (num4 < 0)
				{
					num4 = 0;
				}
				iposicionx[elemento] = num3 + 1;
				iposiciony[elemento] = num4 + 1;
				if ((Operators.CompareString(itipoele[elemento], "T", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "D", TextCompare: false) == 0))
				{
					MostrarElementoB(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "");
					LeerComponenteB(elemento);
				}
				if ((Operators.CompareString(itipoele[elemento], "I", TextCompare: false) == 0) | (Operators.CompareString(itipoele[elemento], "F", TextCompare: false) == 0))
				{
					MostrarElementoI(elemento, (byte)iposicionx[elemento], (byte)iposiciony[elemento], "", iubicacion[elemento]);
					LeerComponenteI(elemento);
				}
			}
		}
	}

	private void Buttons_MouseDown(object sender, MouseEventArgs e)
	{
		elemento = Conversions.ToInteger(Strings.Right(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString(), 2));
		if (e.Button != MouseButtons.Left)
		{
			return;
		}
		if ((elemento == 0) | (elemento == 9) | (elemento == 30) | (elemento == 36) | (elemento == 40))
		{
			LeerComponenteI(elemento);
		}
		else if ((elemento >= 12) & (elemento <= 27))
		{
			LeerComponenteR(elemento);
		}
		else if ((elemento == 28) | (elemento == 29))
		{
			LeerComponenteL(elemento);
		}
		else
		{
			LeerComponenteB(elemento);
		}
		if ((!BModificarI.Visible & (elemento < 10)) | (!BModificarE.Visible & (elemento >= 10) & (elemento < 30)) | (!BModificarP.Visible & (elemento >= 30)))
		{
			object[] array = new object[2];
			array[0] = RuntimeHelpers.GetObjectValue(NewLateBinding.LateGet(sender, null, "Name", new object[0], null, null, null));
			array[1] = DragDropEffects.Move;
			object[] array2 = array;
			bool[] array3 = new bool[2] { true, false };
			NewLateBinding.LateCall(sender, null, "DoDragDrop", array2, null, null, array3, IgnoreReturn: true);
			if (array3[0])
			{
				NewLateBinding.LateSetComplex(sender, null, "Name", new object[1] { RuntimeHelpers.GetObjectValue(array2[0]) }, null, null, OptimisticSet: true, RValueBase: false);
			}
		}
	}

	private void BSelec_Click(object sender, EventArgs e)
	{
		conjunto = Conversions.ToInteger(CBFormato.Text);
		OcultarElementos();
		CHNoVisiblesI.Checked = true;
		CHNoVisiblesE.Checked = true;
		CHNoVisiblesP.Checked = true;
		LeerComponentes(conjunto, "I");
		LeerComponentes(conjunto, "E");
		LeerComponentes(conjunto, "P");
	}

	private void BRecopilar_Click(object sender, EventArgs e)
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementos1L WHERE formato= " + CBFormato.Text + " OR formatoweb= " + CBFormato.Text + " ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					if (Operators.CompareString(oleDbDataReader["formato"].ToString(), CBFormato.Text, TextCompare: false) == 0)
					{
						text = text + oleDbDataReader["nombre"].ToString() + "; ";
					}
					if (Operators.CompareString(oleDbDataReader["formatoweb"].ToString(), CBFormato.Text, TextCompare: false) == 0)
					{
						text = text + oleDbDataReader["nombre"].ToString() + " (web); ";
					}
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("Formato " + CBFormato.Text + " no es utilizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("Formato " + CBFormato.Text + " es utilizado por: \r\n" + text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BRutaI_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JPG(*.jpg)|*.jpg|PNG(*.png)|*.png|GIF(*… *.Png, *.Gif, *.Tiff, *.Jpeg, *.Bmp)|*.Jpg; *.Png; *.Gif; *.Tiff; *.Jpeg; *.Bmp|Todos|*.*";
			string filter = openFileDialog.Filter;
			openFileDialog.Title = "Archivo de Imagen";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = openFileDialog.FileName;
				FileStream stream = new FileStream(text, FileMode.Open);
				if (Operators.CompareString(TBElementoI.Text, "0", TextCompare: false) == 0)
				{
					Button00.Image = Image.FromStream(stream);
				}
				if (Operators.CompareString(TBElementoI.Text, "9", TextCompare: false) == 0)
				{
					Button09.Image = Image.FromStream(stream);
				}
				if (servidorlab.Contains("SQL"))
				{
					TBUbicacionI.Text = "#";
				}
				if (servidorlab.Contains("Jet"))
				{
					TBUbicacionI.Text = text;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al seleccionar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BRutaP_Click(object sender, EventArgs e)
	{
		try
		{
			string text = "";
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "JPG(*.jpg)|*.jpg|PNG(*.png)|*.png|GIF(*… *.Png, *.Gif, *.Tiff, *.Jpeg, *.Bmp)|*.Jpg; *.Png; *.Gif; *.Tiff; *.Jpeg; *.Bmp|Todos|*.*";
			string filter = openFileDialog.Filter;
			openFileDialog.Title = "Archivo de Imagen";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				text = openFileDialog.FileName;
				FileStream stream = new FileStream(text, FileMode.Open);
				if (Operators.CompareString(TBElementoP.Text, "30", TextCompare: false) == 0)
				{
					Button30.Image = Image.FromStream(stream);
				}
				if (Operators.CompareString(TBElementoP.Text, "36", TextCompare: false) == 0)
				{
					Button36.Image = Image.FromStream(stream);
				}
				if (Operators.CompareString(TBElementoP.Text, "40", TextCompare: false) == 0)
				{
					Button40.Image = Image.FromStream(stream);
				}
				if (servidorlab.Contains("SQL"))
				{
					TBUbicacionI.Text = "#";
				}
				if (servidorlab.Contains("Jet"))
				{
					TBUbicacionI.Text = text;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al seleccionar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void BBorrarI_Click(object sender, EventArgs e)
	{
		TBUbicacionI.Text = "";
		if (Operators.CompareString(TBElementoI.Text, "0", TextCompare: false) == 0)
		{
			Button00.Image = null;
		}
		if (Operators.CompareString(TBElementoI.Text, "9", TextCompare: false) == 0)
		{
			Button09.Image = null;
		}
	}

	private void BBorrarP_Click(object sender, EventArgs e)
	{
		TBUbicacionP.Text = "";
		if (Operators.CompareString(TBElementoP.Text, "30", TextCompare: false) == 0)
		{
			Button30.Image = null;
		}
		if (Operators.CompareString(TBElementoP.Text, "36", TextCompare: false) == 0)
		{
			Button36.Image = null;
		}
		if (Operators.CompareString(TBElementoP.Text, "40", TextCompare: false) == 0)
		{
			Button40.Image = null;
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Crear un nuevo Formato para Informes?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'procedencias' ORDER BY numero DESC", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (oleDbDataReader.HasRows)
				{
					oleDbDataReader.Read();
					conjunto = Conversions.ToInteger(oleDbDataReader["numero"]) + 1;
				}
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand2 = new OleDbCommand("INSERT INTO formatosL (numero, tipo, distribucion) VALUES (" + Conversions.ToString(conjunto) + ", 'procedencias', '" + DistribucionDe(0) + "')", oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			string text = "INSERT INTO elementosinfL (conjunto, elemento, numero, nombre, posicionx, posiciony, seccion, tipo, habilitado, formato, ajustex, ajustey, contenido, ubicacion) VALUES (";
			string[] array = new string[39]
			{
				text + Conversions.ToString(conjunto) + ", 0, 0, 'logo', 1, 1, 'I', 'I', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 1, 0, 'linea1', 3, 1, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 2, 0, 'linea2', 3, 2, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 3, 0, 'linea3', 3, 3, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 4, 0, 'linea4', 3, 4, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 5, 0, 'linea5', 3, 5, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 6, 0, 'linea6', 4, 1, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 7, 0, 'linea7', 4, 2, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 8, 0, 'linea8', 4, 3, 'I', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 9, 0, 'direccion', 5, 1, 'I', 'I', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 10, 0, 'subtitA', 1, 1, 'E', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 11, 0, 'subtitB', 4, 1, 'E', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 12, 1, 'parametro1', 1, 2, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 13, 5, 'parametro2', 1, 3, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 14, 6, 'parametro3', 1, 4, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 15, 7, 'parametro4', 1, 5, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 16, 8, 'parametro5', 1, 6, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 17, 9, 'parametro6', 1, 7, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 18, 10, 'parametro7', 1, 8, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 19, 30, 'parametro8', 4, 2, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 20, 27, 'parametro9', 4, 3, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 21, 28, 'parametro10', 4, 4, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 22, 29, 'parametro11', 4, 5, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 23, 31, 'parametro12', 4, 6, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 24, 32, 'parametro13', 4, 7, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 25, 34, 'parametro14', 4, 8, 'E', 'R', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 28, 0, 'marco1', 5, 1, 'E', 'L', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 29, 0, 'marco2', 5, 1, 'E', 'L', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 30, 0, 'firma', 4, 1, 'P', 'F', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 31, 1, 'literal1firma', 4, 4, 'P', 'D', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 32, 2, 'literal2firma', 4, 5, 'P', 'D', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 33, 3, 'literal3firma', 4, 6, 'P', 'D', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 34, 0, 'literal1pie', 1, 5, 'P', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 35, 0, 'literal2pie', 1, 6, 'P', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 36, 0, 'direccion', 5, 1, 'P', 'I', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 37, 0, 'literal1firma2', 1, 4, 'P', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 38, 0, 'literal2firma2', 1, 5, 'P', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 39, 0, 'literal3firma2', 1, 6, 'P', 'T', 0, '', 0, 0, '', '')",
				text + Conversions.ToString(conjunto) + ", 40, 0, 'firma2', 1, 1, 'P', 'F', 0, '', 0, 0, '', '')"
			};
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			oleDbConnection3.Open();
			OleDbCommand oleDbCommand3 = new OleDbCommand(array[0], oleDbConnection3);
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
			int num = 1;
			int num2;
			int num3;
			do
			{
				oleDbCommand3 = new OleDbCommand(array[num], oleDbConnection3);
				objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
				num++;
				num2 = num;
				num3 = 38;
			}
			while (num2 <= num3);
			oleDbConnection3.Close();
			CBFormato.Items.Add(conjunto.ToString());
			CBFormato.Text = conjunto.ToString();
			OcultarElementos();
			CHNoVisiblesI.Checked = true;
			CHNoVisiblesE.Checked = true;
			CHNoVisiblesP.Checked = true;
			LeerComponentes(conjunto, "I");
			LeerComponentes(conjunto, "E");
			LeerComponentes(conjunto, "P");
		}
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBFormato.Text, "0", TextCompare: false) == 0)
		{
			MessageBox.Show("Este Formato no puede ser eliminado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else if (MessageBox.Show("Eliminar Formato " + CBFormato.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosinfL WHERE conjunto= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM formatosL WHERE numero= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND tipo= 'procedencias'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerFormatos();
			conjunto = 0;
			CBFormato.Text = conjunto.ToString();
			OcultarElementos();
			CHNoVisiblesI.Checked = true;
			CHNoVisiblesE.Checked = true;
			CHNoVisiblesP.Checked = true;
			LeerComponentes(conjunto, "I");
			LeerComponentes(conjunto, "E");
			LeerComponentes(conjunto, "P");
		}
	}

	private void BCopiar_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementostmpL", oleDbConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbCommand = new OleDbCommand("INSERT INTO elementostmpL SELECT * FROM elementosinfL WHERE conjunto= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection);
		objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		MessageBox.Show("formato " + CBFormato.Text + " memorizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BPegar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("copiar formato memorizado como formato " + CBFormato.Text + "?", "Pregunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("UPDATE elementostmpL SET conjunto= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)), oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM elementosinfL WHERE conjunto= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND (seccion= 'I' OR seccion= 'E' OR seccion= 'P')", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("INSERT INTO elementosinfL SELECT * FROM elementostmpL", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			conjunto = Conversions.ToInteger(CBFormato.Text);
			LeerFormatos();
			CBFormato.Text = conjunto.ToString();
			OcultarElementos();
			CHNoVisiblesI.Checked = true;
			CHNoVisiblesE.Checked = true;
			CHNoVisiblesP.Checked = true;
			LeerComponentes(conjunto, "I");
			LeerComponentes(conjunto, "E");
			LeerComponentes(conjunto, "P");
		}
	}

	private void BModificarI_Click(object sender, EventArgs e)
	{
		PIdB.Enabled = true;
		PIdI.Enabled = true;
		chkSin.Enabled = true;
		CHNoVisiblesI.Visible = false;
		BModificarI.Visible = false;
		BMostrarI.Visible = false;
		BAceptarI.Visible = true;
		BCancelarI.Visible = true;
		GBFormato.Enabled = false;
	}

	private void BModificarE_Click(object sender, EventArgs e)
	{
		PEncB.Enabled = true;
		PEncR.Enabled = true;
		PEncL.Enabled = true;
		CHNoVisiblesE.Visible = false;
		BModificarE.Visible = false;
		BMostrarE.Visible = false;
		BAceptarE.Visible = true;
		BCancelarE.Visible = true;
		GBFormato.Enabled = false;
	}

	private void BModificarP_Click(object sender, EventArgs e)
	{
		PPieB.Enabled = true;
		PPieI.Enabled = true;
		CHNoVisiblesP.Visible = false;
		BModificarP.Visible = false;
		BMostrarP.Visible = false;
		BAceptarP.Visible = true;
		BCancelarP.Visible = true;
		GBFormato.Enabled = false;
	}

	private void BMostrarI_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				PdfDocument pdfDocument = new PdfDocument();
				PdfPage page = pdfDocument.AddPage();
				XGraphics xGraphics = XGraphics.FromPdfPage(page);
				bool flag = true;
				int num = 20;
				int num2 = 120;
				int num3 = 20;
				int num4 = 560;
				double num5 = (double)(num4 - num3) / 5.0;
				double num6 = (double)(num2 - num) / 5.0;
				double num7 = 1.5;
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'I' AND conjunto= " + Conversions.ToString(conjunto) + " ORDER BY elemento", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						XImage xImage = default;
						int num19 = default;
						Image image = default;
						XFontStyle style = default;
						while (oleDbDataReader.Read())
						{
							if (Conversions.ToInteger(oleDbDataReader["habilitado"]) != 1)
							{
								continue;
							}
							int num8 = Conversions.ToInteger(oleDbDataReader["posicionx"]) - 1;
							int num9 = Conversions.ToInteger(oleDbDataReader["posiciony"]);
							int num10 = Conversions.ToInteger(oleDbDataReader["ajustex"]);
							int num11 = Conversions.ToInteger(oleDbDataReader["ajustey"]);
							if (Operators.CompareString(oleDbDataReader["tipo"].ToString(), "I", TextCompare: false) == 0)
							{
								int num12 = Conversions.ToInteger(oleDbDataReader["elemento"]);
								int num13 = (int)Math.Round(num5 * (double)num8);
								if (num10 != 0)
								{
									num13 += (int)Math.Round(num5 * (double)num10 / 10.0);
								}
								int num14 = (int)Math.Round(num6 * (double)num9);
								if (num11 != 0)
								{
									num14 += (int)Math.Round(num6 * (double)num11 / 10.0);
								}
								if (servidorlab.Contains("Jet"))
								{
									try
									{
										string path = oleDbDataReader["ubicacion"].ToString();
										if (File.Exists(path))
										{
											xImage = XImage.FromFile(path);
										}
									}
									catch (Exception ex)
									{
										ProjectData.SetProjectError(ex);
										Exception ex2 = ex;
										ProjectData.ClearProjectError();
									}
									int num15 = Conversions.ToInteger(oleDbDataReader["formato"]);
									if (num15 == 0)
									{
										num15 = 100;
									}
									if (flag)
									{
										if (num15 == 100)
										{
											xGraphics.DrawImage(xImage, num13, num14);
										}
										else
										{
											double num16 = xImage.Size.Height;
											double num17 = xImage.Size.Width;
											double num18 = (double)num15 / 100.0;
											xGraphics.DrawImage(xImage, num13, num14, num17 * num18, num16 * num18);
										}
									}
								}
								if (servidorlab.Contains("SQL"))
								{
									try
									{
										if (Versioned.IsNumeric(Strings.Mid(oleDbDataReader["ubicacion"].ToString(), 2)))
										{
											num19 = Conversions.ToInteger(Strings.Mid(oleDbDataReader["ubicacion"].ToString(), 2));
										}
										OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(num19), oleDbConnection2);
										using (oleDbConnection2)
										{
											oleDbConnection2.Open();
											OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
											if (oleDbDataReader2.HasRows)
											{
												oleDbDataReader2.Read();
												if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["imagen"])))
												{
													byte[] buffer = (byte[])oleDbDataReader2["imagen"];
													MemoryStream stream = new MemoryStream(buffer);
													image = Image.FromStream(stream);
													flag = true;
												}
											}
										}
									}
									catch (Exception ex3)
									{
										ProjectData.SetProjectError(ex3);
										Exception ex4 = ex3;
										flag = false;
										ProjectData.ClearProjectError();
									}
									int num20 = Conversions.ToInteger(oleDbDataReader["formato"]);
									if (num20 == 0)
									{
										num20 = 100;
									}
									if (flag)
									{
										if (num20 == 100)
										{
											xGraphics.DrawImage(image, num13, num14);
										}
										else
										{
											double num21 = image.Size.Height;
											double num22 = image.Size.Width;
											double num23 = (double)num20 / 100.0;
											xGraphics.DrawImage(image, num13, num14, num22 * num23, num21 * num23);
										}
									}
								}
							}
							if (Operators.CompareString(oleDbDataReader["tipo"].ToString(), "T", TextCompare: false) == 0)
							{
								int num24 = (int)Math.Round(num5 * (double)num8);
								if (num10 != 0)
								{
									num24 += (int)Math.Round(num5 * (double)num10 / 10.0);
								}
								int num25 = (int)Math.Round(num6 * (double)num9);
								if (num11 != 0)
								{
									num25 += (int)Math.Round(num6 * (double)num11 / 10.0);
								}
								string s = oleDbDataReader["contenido"].ToString();
								string str = oleDbDataReader["formato"].ToString();
								string left = Strings.Mid(str, 1, 10).Trim();
								string text = Strings.Mid(str, 11, 10).Trim();
								int num26 = Conversions.ToInteger(Strings.Mid(str, 21, 2));
								if (Operators.CompareString(left, "", TextCompare: false) == 0)
								{
									left = "normal";
								}
								if (Operators.CompareString(text, "", TextCompare: false) == 0)
								{
									text = "Verdana";
								}
								if (num26 == 0)
								{
									num26 = 10;
								}
								if (Operators.CompareString(left, "normal", TextCompare: false) == 0)
								{
									style = XFontStyle.Regular;
								}
								if (Operators.CompareString(left, "negrita", TextCompare: false) == 0)
								{
									style = XFontStyle.Bold;
								}
								if (Operators.CompareString(left, "cursiva", TextCompare: false) == 0)
								{
									style = XFontStyle.Italic;
								}
								if (Operators.CompareString(left, "cursiva+n", TextCompare: false) == 0)
								{
									style = XFontStyle.BoldItalic;
								}
								XFont font = new XFont(text, num26, style);
								XSolidBrush black = XBrushes.Black;
								XPoint point = new XPoint(num24, num25);
								xGraphics.DrawString(s, font, black, point, XStringFormat.TopLeft);
							}
						}
					}
				}
				string text2 = DistribucionDe(conjunto);
				if (Operators.CompareString(text2, "", TextCompare: false) == 0)
				{
					text2 = DistribucionBaseDe(conjunto);
				}
				bool flag2 = Operators.CompareString(Strings.Mid(text2, 13, 1), "1", TextCompare: false) == 0;
				int num27 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text2, 14, 3)).ToString());
				int x = 18;
				int x2 = 585;
				num7 = 1.5;
				XPen pen = new XPen(XColors.Black, 1.8);
				if (flag2)
				{
					xGraphics.DrawLine(pen, x, num27, x2, num27);
					pen = new XPen(XColors.Black, 1.0);
					xGraphics.DrawLine(pen, x, num27 + 3, x2, num27 + 3);
				}
				if (pdfDocument.Pages.Count > 0)
				{
					string text3 = "previa.pdf";
					pdfDocument.Save(text3);
					Process.Start(text3);
				}
			}
			catch (Exception ex5)
			{
				ProjectData.SetProjectError(ex5);
				Exception ex6 = ex5;
				MessageBox.Show(Information.Err().Description, "Interrupción al Generar Membrete", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BMostrarE_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = DistribucionDe(conjunto);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = DistribucionBaseDe(conjunto);
				}
				int num = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 1, 3)).ToString());
				bool flag = Operators.CompareString(Strings.Mid(text, 13, 1), "1", TextCompare: false) == 0;
				int num2 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 14, 3)).ToString());
				bool flag2 = Operators.CompareString(Strings.Mid(text, 17, 1), "1", TextCompare: false) == 0;
				int num3 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 18, 3)).ToString());
				PdfDocument pdfDocument = new PdfDocument();
				PdfPage page = pdfDocument.AddPage();
				XGraphics xGraphics = XGraphics.FromPdfPage(page);
				int num4 = num;
				int num5 = num + 200;
				int num6 = 20;
				int num7 = 560;
				double num8 = (double)(num7 - num6) / 5.0;
				double num9 = (double)(num5 - num4) / 10.0;
				int x = 18;
				int x2 = 585;
				double num10 = 1.5;
				XPen pen = new XPen(XColors.Black, 1.8);
				if (flag)
				{
					xGraphics.DrawLine(pen, x, num2, x2, num2);
					pen = new XPen(XColors.Black, 1.0);
					xGraphics.DrawLine(pen, x, num2 + 3, x2, num2 + 3);
				}
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'E' AND conjunto= " + Conversions.ToString(conjunto) + " ORDER BY elemento", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						XFontStyle style = default;
						XFontStyle style2 = default;
						while (oleDbDataReader.Read())
						{
							int num11 = Conversions.ToInteger(oleDbDataReader["habilitado"]);
							if (num11 <= 0)
							{
								continue;
							}
							int num12 = Conversions.ToInteger(oleDbDataReader["posicionx"]) - 1;
							int num13 = Conversions.ToInteger(oleDbDataReader["posiciony"]);
							int num14 = Conversions.ToInteger(oleDbDataReader["ajustex"]);
							int num15 = Conversions.ToInteger(oleDbDataReader["ajustey"]);
							if (Operators.CompareString(oleDbDataReader["tipo"].ToString(), "T", TextCompare: false) == 0)
							{
								int num16 = (int)Math.Round(num8 * (double)num12);
								if (num14 != 0)
								{
									num16 += (int)Math.Round(num8 * (double)num14 / 10.0);
								}
								int num17 = (int)Math.Round(num9 * (double)num13 / num10 + (double)num4);
								if (num15 != 0)
								{
									num17 += (int)Math.Round(num9 * (double)num15 / 10.0);
								}
								string s = oleDbDataReader["contenido"].ToString();
								string str = oleDbDataReader["formato"].ToString();
								string left = Strings.Mid(str, 1, 10).Trim();
								string text2 = Strings.Mid(str, 11, 10).Trim();
								int num18 = Conversions.ToInteger(Strings.Mid(str, 21, 2));
								if (Operators.CompareString(left, "", TextCompare: false) == 0)
								{
									left = "normal";
								}
								if (Operators.CompareString(text2, "", TextCompare: false) == 0)
								{
									text2 = "Verdana";
								}
								if (num18 == 0)
								{
									num18 = 10;
								}
								if (Operators.CompareString(left, "normal", TextCompare: false) == 0)
								{
									style = XFontStyle.Regular;
								}
								if (Operators.CompareString(left, "negrita", TextCompare: false) == 0)
								{
									style = XFontStyle.Bold;
								}
								if (Operators.CompareString(left, "cursiva", TextCompare: false) == 0)
								{
									style = XFontStyle.Italic;
								}
								if (Operators.CompareString(left, "cursiva+n", TextCompare: false) == 0)
								{
									style = XFontStyle.BoldItalic;
								}
								XFont font = new XFont(text2, num18, style);
								XSolidBrush black = XBrushes.Black;
								XPoint point = new XPoint(num16, num17);
								xGraphics.DrawString(s, font, black, point, XStringFormat.TopLeft);
							}
							if (Operators.CompareString(oleDbDataReader["tipo"].ToString(), "R", TextCompare: false) == 0)
							{
								int num19 = (int)Math.Round(num8 * (double)num12);
								if (num14 != 0)
								{
									num19 += (int)Math.Round(num8 * (double)num14 / 10.0);
								}
								int num20 = (int)Math.Round(num9 * (double)num13 / num10 + (double)num4);
								if (num15 != 0)
								{
									num20 += (int)Math.Round(num9 * (double)num15 / 10.0);
								}
								int num21 = 100;
								int num22 = 0;
								int num23 = Conversions.ToInteger(oleDbDataReader["numero"]);
								string text3 = oleDbDataReader["contenido"].ToString();
								string text4 = "";
								string str2 = oleDbDataReader["formato"].ToString();
								string left2 = Strings.Mid(str2, 1, 10).Trim();
								string text5 = Strings.Mid(str2, 11, 10).Trim();
								int num24 = Conversions.ToInteger(Strings.Mid(str2, 21, 2));
								if (Operators.CompareString(left2, "", TextCompare: false) == 0)
								{
									left2 = "normal";
								}
								if (Operators.CompareString(text5, "", TextCompare: false) == 0)
								{
									text5 = "Verdana";
								}
								if (num24 == 0)
								{
									num24 = 10;
								}
								if (Operators.CompareString(left2, "normal", TextCompare: false) == 0)
								{
									style2 = XFontStyle.Regular;
								}
								if (Operators.CompareString(left2, "negrita", TextCompare: false) == 0)
								{
									style2 = XFontStyle.Bold;
								}
								if (Operators.CompareString(left2, "cursiva", TextCompare: false) == 0)
								{
									style2 = XFontStyle.Italic;
								}
								if (Operators.CompareString(left2, "cursiva+n", TextCompare: false) == 0)
								{
									style2 = XFontStyle.BoldItalic;
								}
								XFont xFont = new XFont(text5, num24, style2);
								if ((num11 == 1) | (num11 == 3))
								{
									string s2 = text3;
									XFont font2 = xFont;
									XSolidBrush black2 = XBrushes.Black;
									XPoint point = new XPoint(num19, num20);
									xGraphics.DrawString(s2, font2, black2, point, XStringFormat.TopLeft);
								}
								if ((num11 == 2) | (num11 == 3))
								{
									text3 = "???";
									left2 = Strings.Mid(str2, 25, 10).Trim();
									text5 = Strings.Mid(str2, 35, 10).Trim();
									if (Versioned.IsNumeric(Strings.Mid(str2, 45, 2)))
									{
										num24 = Conversions.ToInteger(Strings.Mid(str2, 45, 2));
									}
									if (Versioned.IsNumeric(Strings.Mid(str2, 48, 2)))
									{
										num21 = Conversions.ToInteger(Strings.Mid(str2, 48, 2)) * 10;
									}
									if (Versioned.IsNumeric(Strings.Mid(str2, 50, 2)))
									{
										num22 = Conversions.ToInteger(Strings.Mid(str2, 50, 2));
									}
									if (num22 > 0)
									{
										text3 = Strings.Mid(text3, 1, num22);
									}
									if (Operators.CompareString(left2, "", TextCompare: false) == 0)
									{
										left2 = "normal";
									}
									if (Operators.CompareString(text5, "", TextCompare: false) == 0)
									{
										text5 = "Verdana";
									}
									if (num24 == 0)
									{
										num24 = 10;
									}
									if (Operators.CompareString(left2, "normal", TextCompare: false) == 0)
									{
										style2 = XFontStyle.Regular;
									}
									if (Operators.CompareString(left2, "negrita", TextCompare: false) == 0)
									{
										style2 = XFontStyle.Bold;
									}
									if (Operators.CompareString(left2, "cursiva", TextCompare: false) == 0)
									{
										style2 = XFontStyle.Italic;
									}
									if (Operators.CompareString(left2, "cursiva+n", TextCompare: false) == 0)
									{
										style2 = XFontStyle.BoldItalic;
									}
									xFont = new XFont(text5, num24, style2);
									string s3 = text3;
									XFont font3 = xFont;
									XSolidBrush black3 = XBrushes.Black;
									XPoint point = new XPoint(num19 + num21, num20);
									xGraphics.DrawString(s3, font3, black3, point, XStringFormat.TopLeft);
								}
							}
							if (Operators.CompareString(oleDbDataReader["tipo"].ToString(), "L", TextCompare: false) == 0)
							{
								int num25 = (int)Math.Round(num8 * (double)num12);
								if (num14 != 0)
								{
									num25 += (int)Math.Round(num8 * (double)num14 / 10.0);
								}
								int num26 = (int)Math.Round(num9 * (double)num13 / num10 + (double)num4);
								if (num15 != 0)
								{
									num26 += (int)Math.Round(num9 * (double)num15 / 10.0);
								}
								string str3 = oleDbDataReader["formato"].ToString();
								int num27 = 0;
								int num28 = 0;
								if (Versioned.IsNumeric(Strings.Mid(str3, 1, 3)))
								{
									num27 = Conversions.ToInteger(Strings.Mid(str3, 1, 3));
								}
								if (Versioned.IsNumeric(Strings.Mid(str3, 4, 3)))
								{
									num28 = Conversions.ToInteger(Strings.Mid(str3, 4, 3));
								}
								pen = new XPen(XColors.Black, 0.5);
								xGraphics.DrawLine(pen, num25, num26 + num28, num25 + num27, num26 + num28);
								xGraphics.DrawLine(pen, num25, num26, num25 + num27, num26);
								xGraphics.DrawLine(pen, num25, num26 + num28, num25, num26);
								xGraphics.DrawLine(pen, num25 + num27, num26 + num28, num25 + num27, num26);
							}
						}
					}
				}
				pen = new XPen(XColors.Black, 1.0);
				if (flag2)
				{
					xGraphics.DrawLine(pen, x, num3, x2, num3);
				}
				if (pdfDocument.Pages.Count > 0)
				{
					string text6 = "previa.pdf";
					pdfDocument.Save(text6);
					Process.Start(text6);
				}
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				MessageBox.Show(Information.Err().Description, "Interrupción al Generar Encabezado", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BMostrarP_Click(object sender, EventArgs e)
	{
		checked
		{
			try
			{
				string text = DistribucionDe(conjunto);
				if (Operators.CompareString(text, "", TextCompare: false) == 0)
				{
					text = DistribucionBaseDe(conjunto);
				}
				int num = 0;
				int num2 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 7, 3)).ToString());
				bool flag = Operators.CompareString(Strings.Mid(text, 21, 1), "1", TextCompare: false) == 0;
				int num3 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 22, 3)).ToString());
				bool flag2 = default;
				bool flag3 = default;
				if (Operators.CompareString(Strings.Mid(text, 25, 1), "0", TextCompare: false) == 0)
				{
					flag2 = false;
					flag3 = false;
				}
				if (Operators.CompareString(Strings.Mid(text, 25, 1), "1", TextCompare: false) == 0)
				{
					flag2 = true;
					flag3 = false;
				}
				if (Operators.CompareString(Strings.Mid(text, 25, 1), "2", TextCompare: false) == 0)
				{
					flag2 = false;
					flag3 = true;
				}
				if (Operators.CompareString(Strings.Mid(text, 25, 1), "3", TextCompare: false) == 0)
				{
					flag2 = true;
					flag3 = true;
				}
				int num4 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 26, 3)).ToString());
				int num5 = Conversions.ToInteger(Conversions.ToInteger(Strings.Mid(text, 29, 3)).ToString());
				PdfDocument pdfDocument = new PdfDocument();
				PdfPage page = pdfDocument.AddPage();
				XGraphics xGraphics = XGraphics.FromPdfPage(page);
				bool flag4 = true;
				int num6 = num2;
				int num7 = num2 + 200;
				int num8 = 20;
				int num9 = 560;
				double num10 = (double)(num9 - num8) / 5.0;
				double num11 = (double)(num7 - num6) / 10.0;
				int x = 18;
				int x2 = 585;
				int num12 = 2;
				XPen pen = new XPen(XColors.Black, 0.5);
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'P' AND conjunto= " + Conversions.ToString(conjunto) + " ORDER BY numero", oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						Image image = default;
						int num21 = default;
						Image image2 = default;
						int num29 = default;
						int num31 = default;
						int num32 = default;
						XFontStyle style = default;
						while (oleDbDataReader.Read())
						{
							string left = oleDbDataReader["tipo"].ToString();
							int num13 = Conversions.ToInteger(oleDbDataReader["habilitado"]);
							if (num13 <= 0)
							{
								continue;
							}
							int num14 = Conversions.ToInteger(oleDbDataReader["posicionx"]) - 1;
							int num15 = Conversions.ToInteger(oleDbDataReader["posiciony"]);
							int num16 = Conversions.ToInteger(oleDbDataReader["ajustex"]);
							int num17 = Conversions.ToInteger(oleDbDataReader["ajustey"]);
							if (Operators.CompareString(left, "I", TextCompare: false) == 0)
							{
								int num18 = Conversions.ToInteger(oleDbDataReader["elemento"]);
								int num19 = (int)Math.Round(num10 * (double)num14);
								if (num16 != 0)
								{
									num19 += (int)Math.Round(num10 * (double)num16 / 10.0);
								}
								int num20 = (int)Math.Round(num11 * (double)num15 + (double)num6 - 30.0);
								if (num17 != 0)
								{
									num20 += (int)Math.Round(num11 * (double)num17 / 10.0);
								}
								try
								{
									if (servidorlab.Contains("Jet"))
									{
										string text2 = oleDbDataReader["ubicacion"].ToString();
										if (File.Exists(text2))
										{
											image = Image.FromFile(text2);
										}
									}
									if (servidorlab.Contains("SQL"))
									{
										if (Versioned.IsNumeric(Strings.Mid(oleDbDataReader["ubicacion"].ToString(), 2)))
										{
											num21 = Conversions.ToInteger(Strings.Mid(oleDbDataReader["ubicacion"].ToString(), 2));
										}
										OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand2 = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(num21), oleDbConnection2);
										using (oleDbConnection2)
										{
											oleDbConnection2.Open();
											OleDbDataReader oleDbDataReader2 = oleDbCommand2.ExecuteReader();
											if (oleDbDataReader2.HasRows)
											{
												oleDbDataReader2.Read();
												if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader2["imagen"])))
												{
													byte[] buffer = (byte[])oleDbDataReader2["imagen"];
													MemoryStream stream = new MemoryStream(buffer);
													image = Image.FromStream(stream);
													flag4 = true;
												}
											}
										}
									}
								}
								catch (Exception ex)
								{
									ProjectData.SetProjectError(ex);
									Exception ex2 = ex;
									flag4 = false;
									ProjectData.ClearProjectError();
								}
								int num22 = Conversions.ToInteger(oleDbDataReader["formato"]);
								if (num22 == 0)
								{
									num22 = 100;
								}
								if (flag4)
								{
									if (num22 == 100)
									{
										xGraphics.DrawImage(image, num19, num20);
									}
									else
									{
										double num23 = image.Size.Height;
										double num24 = image.Size.Width;
										double num25 = (double)num22 / 100.0;
										xGraphics.DrawImage(image, num19, num20, num24 * num25, num23 * num25);
									}
								}
							}
							if (Operators.CompareString(left, "F", TextCompare: false) == 0)
							{
								int num26 = Conversions.ToInteger(oleDbDataReader["elemento"]);
								int num27 = (int)Math.Round(num10 * (double)num14);
								if (num16 != 0)
								{
									num27 += (int)Math.Round(num10 * (double)num16 / 10.0);
								}
								int num28 = (int)Math.Round(num11 * (double)num15 + (double)num6 - 30.0);
								if (num17 != 0)
								{
									num28 += (int)Math.Round(num11 * (double)num17 / 10.0);
								}
								try
								{
									if (servidorlab.Contains("Jet"))
									{
										string text3 = oleDbDataReader["ubicacion"].ToString();
										if (File.Exists(text3))
										{
											image2 = Image.FromFile(text3);
										}
									}
									if (servidorlab.Contains("SQL"))
									{
										if (Versioned.IsNumeric(Strings.Mid(oleDbDataReader["ubicacion"].ToString(), 2)))
										{
											num29 = Conversions.ToInteger(Strings.Mid(oleDbDataReader["ubicacion"].ToString(), 2));
										}
										OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(num29), oleDbConnection3);
										using (oleDbConnection3)
										{
											oleDbConnection3.Open();
											OleDbDataReader oleDbDataReader3 = oleDbCommand3.ExecuteReader();
											if (oleDbDataReader3.HasRows)
											{
												oleDbDataReader3.Read();
												if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader3["imagen"])))
												{
													byte[] buffer2 = (byte[])oleDbDataReader3["imagen"];
													MemoryStream stream2 = new MemoryStream(buffer2);
													image2 = Image.FromStream(stream2);
													flag4 = true;
												}
											}
										}
									}
								}
								catch (Exception ex3)
								{
									ProjectData.SetProjectError(ex3);
									Exception ex4 = ex3;
									flag4 = false;
									ProjectData.ClearProjectError();
								}
								int num30 = Conversions.ToInteger(oleDbDataReader["formato"]);
								if (num30 == 0)
								{
									num30 = 100;
								}
								if (num13 == 1)
								{
									if (num == 0)
									{
										if (num26 == 30)
										{
										}
										if (num26 == 40)
										{
											OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand4 = new OleDbCommand("SELECT * FROM usuariosL WHERE funcion= 'DT'", oleDbConnection4);
											using (oleDbConnection4)
											{
												oleDbConnection4.Open();
												OleDbDataReader oleDbDataReader4 = oleDbCommand4.ExecuteReader();
												if (oleDbDataReader4.HasRows)
												{
													oleDbDataReader4.Read();
													try
													{
														if (servidorlab.Contains("Jet"))
														{
															string text4 = oleDbDataReader4["ubicacion"].ToString();
															if (File.Exists(text4))
															{
																image2 = Image.FromFile(text4);
																flag4 = true;
															}
														}
														if (servidorlab.Contains("SQL"))
														{
															if (Versioned.IsNumeric(Strings.Mid(oleDbDataReader4["ubicacion"].ToString(), 2)))
															{
																num31 = Conversions.ToInteger(Strings.Mid(oleDbDataReader4["ubicacion"].ToString(), 2));
															}
															OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
															OleDbCommand oleDbCommand5 = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(num31), oleDbConnection5);
															using (oleDbConnection5)
															{
																oleDbConnection5.Open();
																OleDbDataReader oleDbDataReader5 = oleDbCommand5.ExecuteReader();
																if (oleDbDataReader5.HasRows)
																{
																	oleDbDataReader5.Read();
																	if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader5["imagen"])))
																	{
																		byte[] buffer3 = (byte[])oleDbDataReader5["imagen"];
																		MemoryStream stream3 = new MemoryStream(buffer3);
																		image2 = Image.FromStream(stream3);
																		flag4 = true;
																	}
																}
															}
														}
													}
													catch (Exception ex5)
													{
														ProjectData.SetProjectError(ex5);
														Exception ex6 = ex5;
														ProjectData.ClearProjectError();
													}
													if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader4["formato"])))
													{
														num30 = Conversions.ToInteger(oleDbDataReader4["formato"]);
													}
													if (num30 == 0)
													{
														num30 = 100;
													}
												}
											}
										}
									}
									if (((num == 5) & (num26 == 30)) | ((num == 6) & (num26 == 40)))
									{
									}
									if ((num == 6) & (num26 == 30))
									{
										OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand6 = new OleDbCommand("SELECT * FROM usuariosL WHERE funcion= 'CT'", oleDbConnection6);
										using (oleDbConnection6)
										{
											oleDbConnection6.Open();
											OleDbDataReader oleDbDataReader6 = oleDbCommand6.ExecuteReader();
											if (oleDbDataReader6.HasRows)
											{
												oleDbDataReader6.Read();
												try
												{
													if (servidorlab.Contains("Jet"))
													{
														string text5 = oleDbDataReader6["ubicacion"].ToString();
														if (File.Exists(text5))
														{
															image2 = Image.FromFile(text5);
															flag4 = true;
														}
													}
													if (servidorlab.Contains("SQL"))
													{
														if (Versioned.IsNumeric(Strings.Mid(oleDbDataReader6["ubicacion"].ToString(), 2)))
														{
															num32 = Conversions.ToInteger(Strings.Mid(oleDbDataReader6["ubicacion"].ToString(), 2));
														}
														OleDbConnection oleDbConnection7 = new OleDbConnection(servidorlab);
														OleDbCommand oleDbCommand7 = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(num32), oleDbConnection7);
														using (oleDbConnection7)
														{
															oleDbConnection7.Open();
															OleDbDataReader oleDbDataReader7 = oleDbCommand7.ExecuteReader();
															if (oleDbDataReader7.HasRows)
															{
																oleDbDataReader7.Read();
																if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader7["imagen"])))
																{
																	byte[] buffer4 = (byte[])oleDbDataReader7["imagen"];
																	MemoryStream stream4 = new MemoryStream(buffer4);
																	image2 = Image.FromStream(stream4);
																	flag4 = true;
																}
															}
														}
													}
												}
												catch (Exception ex7)
												{
													ProjectData.SetProjectError(ex7);
													Exception ex8 = ex7;
													flag4 = false;
													ProjectData.ClearProjectError();
												}
												if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader6["formato"])))
												{
													num30 = Conversions.ToInteger(oleDbDataReader6["formato"]);
												}
												if (num30 == 0)
												{
													num30 = 100;
												}
											}
										}
									}
									if ((num == 5) & (num26 == 40))
									{
										flag4 = false;
									}
								}
								if (flag4)
								{
									if (num30 == 100)
									{
										xGraphics.DrawImage(image2, num27, num28);
									}
									else
									{
										double num33 = image2.Size.Height;
										double num34 = image2.Size.Width;
										double num35 = (double)num30 / 100.0;
										xGraphics.DrawImage(image2, num27, num28, num34 * num35, num33 * num35);
									}
								}
								if (((num == 0) & flag2 & (Operators.CompareString(left, "F", TextCompare: false) == 0)) | ((num == 0) & flag3 & (Operators.CompareString(left, "I", TextCompare: false) == 0)) | ((num > 0) & flag2 & (Operators.CompareString(left, "F", TextCompare: false) == 0) & flag4))
								{
									xGraphics.DrawLine(pen, num27, num4, num27 + num5, num4);
								}
							}
							if (!((Operators.CompareString(left, "T", TextCompare: false) == 0) | (Operators.CompareString(left, "D", TextCompare: false) == 0)))
							{
								continue;
							}
							int num36 = (int)Math.Round(num10 * (double)num14);
							if (num16 != 0)
							{
								num36 += (int)Math.Round(num10 * (double)num16 / 10.0);
							}
							int num37 = (int)Math.Round(num11 * (double)(num15 + 3) / (double)num12 + (double)num6);
							if (num17 != 0)
							{
								num37 += (int)Math.Round(num11 * (double)num17 / 10.0);
							}
							string text6 = oleDbDataReader["contenido"].ToString();
							if (Operators.CompareString(left, "T", TextCompare: false) == 0 && Operators.CompareString(Strings.Mid(text6, 1, 1), "[", TextCompare: false) == 0)
							{
								string text7 = "";
								int num38 = text6.Length - 1;
								int num39 = 2;
								while (true)
								{
									int num40 = num39;
									int num41 = num38;
									if (num40 > num41)
									{
										break;
									}
									text7 = ((Operators.CompareString(Strings.Mid(text6, num39, 1), "#", TextCompare: false) != 0) ? (text7 + Strings.Mid(text6, num39, 1)) : (text7 + "1 de 1"));
									num39++;
								}
								text6 = text7;
							}
							if (Operators.CompareString(left, "D", TextCompare: false) == 0)
							{
								int num42 = Conversions.ToInteger(oleDbDataReader["elemento"]);
								if (num13 == 1)
								{
									if (num == 0)
									{
										if ((num42 == 31) | (num42 == 32) | (num42 == 33))
										{
										}
										if ((num42 == 37) | (num42 == 38) | (num42 == 39))
										{
											int num43 = Conversions.ToInteger(oleDbDataReader["numero"]);
											OleDbConnection oleDbConnection8 = new OleDbConnection(servidorlab);
											OleDbCommand oleDbCommand8 = new OleDbCommand("SELECT * FROM usuariosL WHERE funcion= 'DT'", oleDbConnection8);
											using (oleDbConnection8)
											{
												oleDbConnection8.Open();
												OleDbDataReader oleDbDataReader8 = oleDbCommand8.ExecuteReader();
												if (oleDbDataReader8.HasRows)
												{
													oleDbDataReader8.Read();
													if ((num43 == 1) & (Operators.CompareString(oleDbDataReader8["registro1"].ToString(), "", TextCompare: false) != 0))
													{
														text6 = oleDbDataReader8["registro1"].ToString();
													}
													if ((num43 == 2) & (Operators.CompareString(oleDbDataReader8["registro2"].ToString(), "", TextCompare: false) != 0))
													{
														text6 = oleDbDataReader8["registro2"].ToString();
													}
													if ((num43 == 3) & (Operators.CompareString(oleDbDataReader8["registro3"].ToString(), "", TextCompare: false) != 0))
													{
														text6 = oleDbDataReader8["registro3"].ToString();
													}
												}
											}
										}
									}
									if (((num == 5) & ((num42 == 31) | (num42 == 32) | (num42 == 33))) | ((num == 6) & ((num42 == 37) | (num42 == 38) | (num42 == 39))))
									{
									}
									if ((num == 6) & ((num42 == 31) | (num42 == 32) | (num42 == 33)))
									{
										int num44 = Conversions.ToInteger(oleDbDataReader["numero"]);
										OleDbConnection oleDbConnection9 = new OleDbConnection(servidorlab);
										OleDbCommand oleDbCommand9 = new OleDbCommand("SELECT * FROM usuariosL WHERE funcion= 'CT'", oleDbConnection9);
										using (oleDbConnection9)
										{
											oleDbConnection9.Open();
											OleDbDataReader oleDbDataReader9 = oleDbCommand9.ExecuteReader();
											if (oleDbDataReader9.HasRows)
											{
												oleDbDataReader9.Read();
												if ((num44 == 1) & (Operators.CompareString(oleDbDataReader9["registro1"].ToString(), "", TextCompare: false) != 0))
												{
													text6 = oleDbDataReader9["registro1"].ToString();
												}
												if ((num44 == 2) & (Operators.CompareString(oleDbDataReader9["registro2"].ToString(), "", TextCompare: false) != 0))
												{
													text6 = oleDbDataReader9["registro2"].ToString();
												}
												if ((num44 == 3) & (Operators.CompareString(oleDbDataReader9["registro3"].ToString(), "", TextCompare: false) != 0))
												{
													text6 = oleDbDataReader9["registro3"].ToString();
												}
											}
										}
									}
									if ((num == 5) & ((num42 == 37) | (num42 == 38) | (num42 == 39)))
									{
										text6 = "";
									}
								}
							}
							string left2 = "";
							string text8 = "";
							int num45 = 0;
							string text9 = oleDbDataReader["formato"].ToString();
							if (Operators.CompareString(text9, "", TextCompare: false) != 0)
							{
								left2 = Strings.Mid(text9, 1, 10).Trim();
								text8 = Strings.Mid(text9, 11, 10).Trim();
								num45 = Conversions.ToInteger(Strings.Mid(text9, 21, 2));
							}
							if (Operators.CompareString(left2, "", TextCompare: false) == 0)
							{
								left2 = "normal";
							}
							if (Operators.CompareString(text8, "", TextCompare: false) == 0)
							{
								text8 = "Verdana";
							}
							if (num45 == 0)
							{
								num45 = 10;
							}
							if (Operators.CompareString(left2, "normal", TextCompare: false) == 0)
							{
								style = XFontStyle.Regular;
							}
							if (Operators.CompareString(left2, "negrita", TextCompare: false) == 0)
							{
								style = XFontStyle.Bold;
							}
							if (Operators.CompareString(left2, "cursiva", TextCompare: false) == 0)
							{
								style = XFontStyle.Italic;
							}
							if (Operators.CompareString(left2, "cursiva+n", TextCompare: false) == 0)
							{
								style = XFontStyle.BoldItalic;
							}
							XFont font = new XFont(text8, num45, style);
							string s = text6;
							XSolidBrush black = XBrushes.Black;
							XPoint point = new XPoint(num36, num37);
							xGraphics.DrawString(s, font, black, point, XStringFormat.TopLeft);
						}
					}
				}
				if (flag)
				{
					pen = new XPen(XColors.Black, 1.0);
					xGraphics.DrawLine(pen, x, num3, x2, num3);
				}
				if (pdfDocument.Pages.Count > 0)
				{
					string text10 = "previa.pdf";
					pdfDocument.Save(text10);
					Process.Start(text10);
				}
			}
			catch (Exception ex9)
			{
				ProjectData.SetProjectError(ex9);
				Exception ex10 = ex9;
				MessageBox.Show(Information.Err().Description, "Interrupción al Generar Pie de Página", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BAceptarI_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(iubicacion[0], "#", TextCompare: false) == 0)
		{
			int correl = SgteCorrelativo("imagen");
			string descripcion = conjunto + "-0";
			GuardarImagen(0, descripcion, correl);
			iubicacion[0] = "#" + correl;
			TBUbicacionI.Text = "#" + correl;
		}
		if (Operators.CompareString(iubicacion[9], "#", TextCompare: false) == 0)
		{
			int correl2 = SgteCorrelativo("imagen");
			string descripcion2 = conjunto + "-9";
			GuardarImagen(9, descripcion2, correl2);
			iubicacion[9] = "#" + correl2;
			TBUbicacionI.Text = "#" + correl2;
		}
		int num = 0;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text = "UPDATE elementosinfL SET ";
			if (!chkSin.Checked)
			{
				text = text + "posicionx= " + Conversions.ToString(iposicionx[num]) + ", posiciony= " + Conversions.ToString(iposiciony[num]) + ", ajustex= " + Conversions.ToString(iajustex[num]) + ", ajustey= " + Conversions.ToString(iajustey[num]) + ", ";
				if (Operators.CompareString(itipoele[num], "I", TextCompare: false) == 0)
				{
					text = text + "formato= '" + Conversions.ToString(itamano[num]) + "', contenido= '" + icontenido[num] + "', ubicacion= '" + iubicacion[num] + "', ";
				}
				if (Operators.CompareString(itipoele[num], "T", TextCompare: false) == 0)
				{
					string text2 = Strings.Left(itipo[num] + "          ", 10) + Strings.Left(ifuente[num] + "          ", 10) + Strings.Format(itamano[num], "00") + icentrado[num] + isubrayado[num];
					text = text + "contenido= '" + icontenido[num] + "', formato= '" + text2 + "', ";
				}
			}
			text = text + "habilitado= " + Conversions.ToString(ivisible[num]) + " WHERE seccion= 'I' AND elemento= " + Conversions.ToString(num) + " AND conjunto= " + Conversions.ToString(conjunto);
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 9;
		}
		while (num2 <= num3);
		PIdB.Enabled = false;
		PIdI.Enabled = false;
		chkSin.Enabled = false;
		CHNoVisiblesI.Visible = true;
		BModificarI.Visible = true;
		BMostrarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
		LeerComponentes(conjunto, "I");
		GBFormato.Enabled = true;
	}

	private void BAceptarE_Click(object sender, EventArgs e)
	{
		int num = 10;
		int num2;
		int num3;
		do
		{
			if (num == 26)
			{
				num = 28;
			}
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text = "UPDATE elementosinfL SET ";
			text = text + "posicionx= " + Conversions.ToString(iposicionx[num]) + ", posiciony= " + Conversions.ToString(iposiciony[num]) + ", ajustex= " + Conversions.ToString(iajustex[num]) + ", ajustey= " + Conversions.ToString(iajustey[num]) + ", ";
			if (Operators.CompareString(itipoele[num], "T", TextCompare: false) == 0)
			{
				string text2 = Strings.Left(itipo[num] + "          ", 10) + Strings.Left(ifuente[num] + "          ", 10) + Strings.Format(itamano[num], "00") + icentrado[num] + isubrayado[num];
				text = text + "contenido= '" + icontenido[num] + "', formato= '" + text2 + "', ";
			}
			if (Operators.CompareString(itipoele[num], "R", TextCompare: false) == 0)
			{
				string text2 = Strings.Left(itipo[num] + "          ", 10) + Strings.Left(ifuente[num] + "          ", 10) + Strings.Format(itamano[num], "00") + isubrayado[num] + "|" + Strings.Left(itipoc[num] + "          ", 10) + Strings.Left(ifuentec[num] + "          ", 10) + Strings.Format(itamanoc[num], "00") + isubrayadoc[num] + Strings.Format(isepx[num], "00") + icars[num];
				text = text + "contenido= '" + icontenido[num] + "', formato= '" + text2 + "', numero= " + iubicacion[num] + ", ";
			}
			if (Operators.CompareString(itipoele[num], "L", TextCompare: false) == 0)
			{
				string text2 = Strings.Format(itamano[num], "000") + Strings.Format(itamanoc[num], "000");
				text = text + "formato= '" + text2 + "', ";
			}
			text = text + "habilitado= " + Conversions.ToString(ivisible[num]) + " WHERE seccion= 'E' AND elemento= " + Conversions.ToString(num) + " AND conjunto= " + Conversions.ToString(conjunto);
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 29;
		}
		while (num2 <= num3);
		PEncB.Enabled = false;
		PEncR.Enabled = false;
		PEncL.Enabled = false;
		CHNoVisiblesE.Visible = true;
		BModificarE.Visible = true;
		BMostrarE.Visible = true;
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
		LeerComponentes(conjunto, "E");
		GBFormato.Enabled = true;
	}

	private void BAceptarP_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(iubicacion[30], "#", TextCompare: false) == 0)
		{
			int correl = SgteCorrelativo("imagen");
			string descripcion = conjunto + "-30";
			GuardarImagen(30, descripcion, correl);
			iubicacion[30] = "#" + correl;
			TBUbicacionP.Text = "#" + correl;
		}
		if (Operators.CompareString(iubicacion[36], "#", TextCompare: false) == 0)
		{
			int correl2 = SgteCorrelativo("imagen");
			string descripcion2 = conjunto + "-36";
			GuardarImagen(36, descripcion2, correl2);
			iubicacion[36] = "#" + correl2;
			TBUbicacionP.Text = "#" + correl2;
		}
		if (Operators.CompareString(iubicacion[40], "#", TextCompare: false) == 0)
		{
			int correl3 = SgteCorrelativo("imagen");
			string descripcion3 = conjunto + "-40";
			GuardarImagen(40, descripcion3, correl3);
			iubicacion[40] = "#" + correl3;
			TBUbicacionP.Text = "#" + correl3;
		}
		int num = 30;
		int num2;
		int num3;
		do
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			string text = "UPDATE elementosinfL SET ";
			text = text + "posicionx= " + Conversions.ToString(iposicionx[num]) + ", posiciony= " + Conversions.ToString(iposiciony[num]) + ", ajustex= " + Conversions.ToString(iajustex[num]) + ", ajustey= " + Conversions.ToString(iajustey[num]) + ", ";
			if ((Operators.CompareString(itipoele[num], "I", TextCompare: false) == 0) | (Operators.CompareString(itipoele[num], "F", TextCompare: false) == 0))
			{
				text = text + "formato= '" + Conversions.ToString(itamano[num]) + "', contenido= '" + icontenido[num] + "', ubicacion= '" + iubicacion[num] + "', ";
			}
			if ((Operators.CompareString(itipoele[num], "T", TextCompare: false) == 0) | (Operators.CompareString(itipoele[num], "D", TextCompare: false) == 0))
			{
				string text2 = Strings.Left(itipo[num] + "          ", 10) + Strings.Left(ifuente[num] + "          ", 10) + Strings.Format(itamano[num], "00") + icentrado[num] + isubrayado[num];
				text = text + "contenido= '" + icontenido[num] + "', formato= '" + text2 + "', ";
			}
			text = text + "habilitado= " + Conversions.ToString(ivisible[num]) + " WHERE seccion= 'P' AND elemento= " + Conversions.ToString(num) + " AND conjunto= " + Conversions.ToString(conjunto);
			OleDbCommand oleDbCommand = new OleDbCommand(text, oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			num = checked(num + 1);
			num2 = num;
			num3 = 40;
		}
		while (num2 <= num3);
		PPieB.Enabled = false;
		PPieI.Enabled = false;
		CHNoVisiblesP.Visible = true;
		BModificarP.Visible = true;
		BMostrarP.Visible = true;
		BAceptarP.Visible = false;
		BCancelarP.Visible = false;
		LeerComponentes(conjunto, "P");
		GBFormato.Enabled = true;
	}

	private void BCancelarI_Click(object sender, EventArgs e)
	{
		PIdB.Enabled = false;
		PIdI.Enabled = false;
		chkSin.Enabled = false;
		CHNoVisiblesI.Visible = true;
		BModificarI.Visible = true;
		BMostrarI.Visible = true;
		BAceptarI.Visible = false;
		BCancelarI.Visible = false;
		LeerComponentes(conjunto, "I");
		GBFormato.Enabled = true;
	}

	private void BCancelarE_Click(object sender, EventArgs e)
	{
		PEncB.Enabled = false;
		PEncR.Enabled = false;
		PEncL.Enabled = false;
		CHNoVisiblesE.Visible = true;
		BModificarE.Visible = true;
		BMostrarE.Visible = true;
		BAceptarE.Visible = false;
		BCancelarE.Visible = false;
		LeerComponentes(conjunto, "E");
		GBFormato.Enabled = true;
	}

	private void BCancelarP_Click(object sender, EventArgs e)
	{
		PPieB.Enabled = false;
		PPieI.Enabled = false;
		CHNoVisiblesP.Visible = true;
		BModificarP.Visible = true;
		BMostrarP.Visible = true;
		BAceptarP.Visible = false;
		BCancelarP.Visible = false;
		LeerComponentes(conjunto, "P");
		GBFormato.Enabled = true;
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		Ventana_Distribucion ventana_Distribucion = MyProject.Forms.Ventana_Distribucion;
		ventana_Distribucion.TBFormato.Text = CBFormato.Text;
		ventana_Distribucion.ShowDialog();
		ventana_Distribucion = null;
	}

	private void TBContenidoBId_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoBId.Text;
	}

	private void TBContenidoBEnc_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoBEnc.Text;
	}

	private void TBContenidoBPie_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoBPie.Text;
	}

	private void TBContenidoREnc_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBContenidoREnc.Text;
	}

	private void TBNombreI_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBNombreI.Text;
	}

	private void TBNombreP_TextChanged(object sender, EventArgs e)
	{
		icontenido[elemento] = TBNombreP.Text;
	}

	private void TBUbicacionI_TextChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = TBUbicacionI.Text;
	}

	private void CBOrigen_SelectedIndexChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = NumeroDe(CBOrigen.Text);
	}

	private void TBUbicacionP_TextChanged(object sender, EventArgs e)
	{
		iubicacion[elemento] = TBUbicacionP.Text;
	}

	private void CBXBId_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXBId.Text);
	}

	private void CBXBEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXBEnc.Text);
	}

	private void CBXLEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXLEnc.Text);
	}

	private void CBXBPie_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXBPie.Text);
	}

	private void CBXI_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXI.Text);
	}

	private void CBXP_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXP.Text);
	}

	private void CBXREnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustex[elemento] = Conversions.ToInteger(CBXREnc.Text);
	}

	private void CBYBId_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYBId.Text);
	}

	private void CBYBEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYBEnc.Text);
	}

	private void CBYLEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYLEnc.Text);
	}

	private void CBYBPie_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYBPie.Text);
	}

	private void CBYI_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYI.Text);
	}

	private void CBYP_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYP.Text);
	}

	private void CBYREnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		iajustey[elemento] = Conversions.ToInteger(CBYREnc.Text);
	}

	private void CBFuenteBId_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteBId.Text;
	}

	private void CBFuenteBEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteBEnc.Text;
	}

	private void CBFuenteBPie_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteBPie.Text;
	}

	private void CBFuenteREncA_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuente[elemento] = CBFuenteREncA.Text;
	}

	private void CBFuenteREncB_SelectedIndexChanged(object sender, EventArgs e)
	{
		ifuentec[elemento] = CBFuenteREncB.Text;
	}

	private void CBTipoBId_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoBId.Text;
	}

	private void CBTipoBEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoBEnc.Text;
	}

	private void CBTipoBPie_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoBPie.Text;
	}

	private void CBTipoREncA_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipo[elemento] = CBTipoREncA.Text;
	}

	private void CBTipoREncB_SelectedIndexChanged(object sender, EventArgs e)
	{
		itipoc[elemento] = CBTipoREncB.Text;
	}

	private void CBTamanoBId_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToInteger(CBTamanoBId.Text);
	}

	private void CBTamanoBEnc_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToInteger(CBTamanoBEnc.Text);
	}

	private void CBTamanoBPie_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToInteger(CBTamanoBPie.Text);
	}

	private void CBTamanoREncA_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToInteger(CBTamanoREncA.Text);
	}

	private void CBTamanoREncB_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamanoc[elemento] = Conversions.ToInteger(CBTamanoREncB.Text);
	}

	private void CBTamI_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToInteger(CBTamI.Text);
	}

	private void CBTamP_SelectedIndexChanged(object sender, EventArgs e)
	{
		itamano[elemento] = Conversions.ToInteger(CBTamP.Text);
	}

	private void TBAnchoLEnc_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAnchoLEnc.Text))
		{
			itamano[elemento] = Conversions.ToInteger(TBAnchoLEnc.Text);
		}
		else
		{
			itamano[elemento] = 0;
		}
	}

	private void TBAltoLEnc_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAltoLEnc.Text))
		{
			itamanoc[elemento] = Conversions.ToInteger(TBAltoLEnc.Text);
		}
		else
		{
			itamanoc[elemento] = 0;
		}
	}

	private void CHCentradoBId_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCentradoBId.Checked)
		{
			icentrado[elemento] = 1;
		}
		else
		{
			icentrado[elemento] = 0;
		}
	}

	private void CHCentradoBPie_CheckedChanged(object sender, EventArgs e)
	{
		if (CHCentradoBPie.Checked)
		{
			icentrado[elemento] = 1;
		}
		else
		{
			icentrado[elemento] = 0;
		}
	}

	private void CHSubrayadoBId_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoBId.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoBEnc_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoBEnc.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoBPie_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoBPie.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoREncA_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoREncA.Checked)
		{
			isubrayado[elemento] = 1;
		}
		else
		{
			isubrayado[elemento] = 0;
		}
	}

	private void CHSubrayadoREncB_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSubrayadoREncB.Checked)
		{
			isubrayadoc[elemento] = 1;
		}
		else
		{
			isubrayadoc[elemento] = 0;
		}
	}

	private void CBSepX_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (Operators.CompareString(CBSepX.Text, "", TextCompare: false) == 0)
		{
			isepx[elemento] = 0;
		}
		else
		{
			isepx[elemento] = Conversions.ToByte(CBSepX.Text);
		}
	}

	private void TBMaxRencB_TextChanged(object sender, EventArgs e)
	{
		icars[elemento] = TBMaxREncB.Text;
	}

	private void CHVisibleBId_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleBId.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleBId.Checked)
		{
			chkSin.Checked = false;
		}
	}

	private void CHVisibleBEnc_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleBEnc.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHVisibleLEnc_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleLEnc.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
	}

	private void CHVisibleBPie_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleBPie.Checked & !CHPrefPD.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleBPie.Checked & !CHPrefPD.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleBPie.Checked & CHPrefPD.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleBPie.Checked & CHPrefPD.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHPrefPD_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleBPie.Checked & !CHPrefPD.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleBPie.Checked & !CHPrefPD.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleBPie.Checked & CHPrefPD.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleBPie.Checked & CHPrefPD.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleREncA_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleREncA.Checked & !CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleREncA.Checked & !CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleREncA.Checked & CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleREncA.Checked & CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleREncB_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleREncA.Checked & !CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleREncA.Checked & !CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleREncA.Checked & CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleREncA.Checked & CHVisibleREncB.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHVisibleI_CheckedChanged(object sender, EventArgs e)
	{
		if (CHVisibleI.Checked)
		{
			ivisible[elemento] = 1;
		}
		else
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleI.Checked)
		{
			chkSin.Checked = false;
		}
	}

	private void CHVisibleP_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleP.Checked & !CHPrefPI.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleP.Checked & !CHPrefPI.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleP.Checked & CHPrefPI.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleP.Checked & CHPrefPI.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void CHPrefPI_CheckedChanged(object sender, EventArgs e)
	{
		if (!CHVisibleP.Checked & !CHPrefPI.Checked)
		{
			ivisible[elemento] = 0;
		}
		if (CHVisibleP.Checked & !CHPrefPI.Checked)
		{
			ivisible[elemento] = 1;
		}
		if (!CHVisibleP.Checked & CHPrefPI.Checked)
		{
			ivisible[elemento] = 2;
		}
		if (CHVisibleP.Checked & CHPrefPI.Checked)
		{
			ivisible[elemento] = 3;
		}
	}

	private void chkSin_CheckedChanged(object sender, EventArgs e)
	{
		if (chkSin.Checked)
		{
			int num = 0;
			int num2;
			int num3;
			do
			{
				ivisible[num] = 0;
				num = checked(num + 1);
				num2 = num;
				num3 = 9;
			}
			while (num2 <= num3);
		}
		CHVisibleBId.Checked = false;
		CHVisibleI.Checked = false;
	}

	private void CHNoVisiblesI_CheckedChanged(object sender, EventArgs e)
	{
		LeerComponentes(conjunto, "I");
	}

	private void CHNoVisiblesE_CheckedChanged(object sender, EventArgs e)
	{
		LeerComponentes(conjunto, "E");
	}

	private void CHNoVisiblesP_CheckedChanged(object sender, EventArgs e)
	{
		LeerComponentes(conjunto, "P");
	}

	public void GuardarImagen(int ielemento, string descripcion, int correl)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT descripcion FROM imagenesL WHERE tipo= 'formato' AND descripcion= '" + descripcion + "'", oleDbConnection);
			string cmdText;
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				cmdText = (oleDbDataReader.HasRows ? ("UPDATE imagenesL SET id= " + Conversions.ToString(correl) + " WHERE tipo= 'formato' AND descripcion= '" + descripcion + "'") : ("INSERT INTO imagenesL (id, tipo, descripcion) VALUES (" + Conversions.ToString(correl) + ", 'formato', '" + descripcion + "')"));
			}
			OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
			oleDbConnection2.Open();
			OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
			oleDbCommand2.ExecuteNonQuery();
			MemoryStream memoryStream = new MemoryStream();
			if (ielemento == 0)
			{
				Button00.Image.Save(memoryStream, Button00.Image.RawFormat);
			}
			if (ielemento == 9)
			{
				Button09.Image.Save(memoryStream, Button09.Image.RawFormat);
			}
			if (ielemento == 30)
			{
				Button30.Image.Save(memoryStream, Button30.Image.RawFormat);
			}
			if (ielemento == 36)
			{
				Button36.Image.Save(memoryStream, Button36.Image.RawFormat);
			}
			if (ielemento == 40)
			{
				Button40.Image.Save(memoryStream, Button40.Image.RawFormat);
			}
			byte[] buffer = memoryStream.GetBuffer();
			cmdText = "UPDATE imagenesL SET imagen = ? WHERE id= " + Conversions.ToString(correl);
			oleDbCommand2.CommandText = cmdText;
			oleDbCommand2.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, buffer.Length)).Value = buffer;
			oleDbCommand2.ExecuteNonQuery();
			oleDbCommand2.Parameters.Clear();
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Problemas al guardar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	public void GuardarImagen0(int ielemento)
	{
		try
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			MemoryStream memoryStream = new MemoryStream();
			if (ielemento == 0)
			{
				Button00.Image.Save(memoryStream, Button00.Image.RawFormat);
			}
			if (ielemento == 9)
			{
				Button09.Image.Save(memoryStream, Button09.Image.RawFormat);
			}
			if (ielemento == 30)
			{
				Button30.Image.Save(memoryStream, Button30.Image.RawFormat);
			}
			if (ielemento == 36)
			{
				Button36.Image.Save(memoryStream, Button36.Image.RawFormat);
			}
			if (ielemento == 40)
			{
				Button40.Image.Save(memoryStream, Button40.Image.RawFormat);
			}
			byte[] buffer = memoryStream.GetBuffer();
			OleDbCommand oleDbCommand = new OleDbCommand("UPDATE elementosinfL SET imagen = ? WHERE (seccion= 'I' OR seccion= 'P') AND elemento= " + Conversions.ToString(ielemento) + " AND conjunto= " + Conversions.ToString(conjunto), oleDbConnection);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand2 = oleDbCommand;
			oleDbCommand2.Parameters.Add(new OleDbParameter("@img", OleDbType.VarBinary, buffer.Length)).Value = buffer;
			oleDbCommand2.ExecuteNonQuery();
			oleDbCommand2 = null;
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(ex2.Message, "Problemas al guardar imagen", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	public void MostrarImagen(int ielemento, string ubicacion)
	{
		if (servidorlab.Contains("SQL"))
		{
			if (Versioned.IsNumeric(Strings.Mid(ubicacion, 2)))
			{
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM imagenesL WHERE id= " + Conversions.ToString(Conversions.ToInteger(Strings.Mid(ubicacion, 2))), oleDbConnection);
				using (oleDbConnection)
				{
					oleDbConnection.Open();
					OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
					if (oleDbDataReader.HasRows)
					{
						oleDbDataReader.Read();
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["imagen"])))
						{
							byte[] buffer = (byte[])oleDbDataReader["imagen"];
							MemoryStream stream = new MemoryStream(buffer);
							if (ielemento == 0)
							{
								Button00.Image = Image.FromStream(stream);
							}
							if (ielemento == 9)
							{
								Button09.Image = Image.FromStream(stream);
							}
							if (ielemento == 30)
							{
								Button30.Image = Image.FromStream(stream);
							}
							if (ielemento == 36)
							{
								Button36.Image = Image.FromStream(stream);
							}
							if (ielemento == 40)
							{
								Button40.Image = Image.FromStream(stream);
							}
						}
						else
						{
							if (ielemento == 0)
							{
								Button00.Image = null;
							}
							if (ielemento == 9)
							{
								Button09.Image = null;
							}
							if (ielemento == 30)
							{
								Button30.Image = null;
							}
							if (ielemento == 36)
							{
								Button36.Image = null;
							}
							if (ielemento == 40)
							{
								Button40.Image = null;
							}
						}
					}
					else
					{
						if (ielemento == 0)
						{
							Button00.Image = null;
						}
						if (ielemento == 9)
						{
							Button09.Image = null;
						}
						if (ielemento == 30)
						{
							Button30.Image = null;
						}
						if (ielemento == 36)
						{
							Button36.Image = null;
						}
						if (ielemento == 40)
						{
							Button40.Image = null;
						}
					}
				}
			}
			else
			{
				if (ielemento == 0)
				{
					Button00.Image = null;
				}
				if (ielemento == 9)
				{
					Button09.Image = null;
				}
				if (ielemento == 30)
				{
					Button30.Image = null;
				}
				if (ielemento == 36)
				{
					Button36.Image = null;
				}
				if (ielemento == 40)
				{
					Button40.Image = null;
				}
			}
		}
		if (!servidorlab.Contains("Jet"))
		{
			return;
		}
		try
		{
			if (File.Exists(ubicacion))
			{
				Image image = Image.FromFile(ubicacion);
				if (ielemento == 0)
				{
					Button00.Image = image;
				}
				if (ielemento == 9)
				{
					Button09.Image = image;
				}
				if (ielemento == 30)
				{
					Button30.Image = image;
				}
				if (ielemento == 36)
				{
					Button36.Image = image;
				}
				if (ielemento == 40)
				{
					Button40.Image = image;
				}
			}
			else
			{
				if (ielemento == 0)
				{
					Button00.Image = null;
				}
				if (ielemento == 9)
				{
					Button09.Image = null;
				}
				if (ielemento == 30)
				{
					Button30.Image = null;
				}
				if (ielemento == 36)
				{
					Button36.Image = null;
				}
				if (ielemento == 40)
				{
					Button40.Image = null;
				}
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	public void MostrarImagen0(int ielemento)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT imagen FROM elementosinfL WHERE (seccion= 'I' OR seccion= 'P') AND elemento=" + Conversions.ToString(ielemento) + " AND conjunto= " + Conversions.ToString(conjunto), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["imagen"])))
				{
					byte[] buffer = (byte[])oleDbDataReader["imagen"];
					MemoryStream stream = new MemoryStream(buffer);
					if (ielemento == 0)
					{
						Button00.Image = Image.FromStream(stream);
					}
					if (ielemento == 9)
					{
						Button09.Image = Image.FromStream(stream);
					}
					if (ielemento == 30)
					{
						Button30.Image = Image.FromStream(stream);
					}
					if (ielemento == 36)
					{
						Button36.Image = Image.FromStream(stream);
					}
					if (ielemento == 40)
					{
						Button40.Image = Image.FromStream(stream);
					}
				}
				else
				{
					if (ielemento == 0)
					{
						Button00.Image = null;
					}
					if (ielemento == 9)
					{
						Button09.Image = null;
					}
					if (ielemento == 30)
					{
						Button30.Image = null;
					}
					if (ielemento == 36)
					{
						Button36.Image = null;
					}
					if (ielemento == 40)
					{
						Button40.Image = null;
					}
				}
			}
			else
			{
				if (ielemento == 0)
				{
					Button00.Image = null;
				}
				if (ielemento == 9)
				{
					Button09.Image = null;
				}
				if (ielemento == 30)
				{
					Button30.Image = null;
				}
				if (ielemento == 36)
				{
					Button36.Image = null;
				}
				if (ielemento == 40)
				{
					Button40.Image = null;
				}
			}
		}
	}

	public string NombreDe(string numero)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM elementosdefL WHERE numero= " + numero, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["nombre"].ToString();
			}
			return string.Empty;
		}
	}

	public string NumeroDe(string nombre)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT numero FROM elementosdefL WHERE nombre= '" + nombre + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["numero"].ToString();
			}
			return Conversions.ToString(0);
		}
	}

	public int SgteCorrelativo(string tipo)
	{
		int num = 0;
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT correlativo FROM correlativosL WHERE tipo= 'I'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				num = checked(Conversions.ToInteger(oleDbDataReader["correlativo"]) + 1);
			}
		}
		string cmdText;
		if (num == 0)
		{
			num = 1;
			cmdText = "INSERT INTO correlativosL (tipo, correlativo, dd, mm, aa, elemento) VALUES ('I', " + Conversions.ToString(num) + ", 0, 0, 0, '')";
		}
		else
		{
			cmdText = "UPDATE correlativosL SET correlativo= " + Conversions.ToString(num) + " WHERE tipo= 'I'";
		}
		OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
		oleDbConnection2.Open();
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
		oleDbConnection2.Close();
		return num;
	}

	public string DistribucionDe(int conjunto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT distribucion FROM formatosL WHERE tipo= 'procedencias' AND numero= " + Conversions.ToString(conjunto), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return oleDbDataReader["distribucion"].ToString();
			}
			return string.Empty;
		}
	}

	public string DistribucionBaseDe(int conjunto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT distribucion FROM parametrosgloL", oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["distribucion"].ToString();
				return result;
			}
		}
		return result;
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

	private void TSMIUsuarios_Click(object sender, EventArgs e)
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
		MyProject.Forms.Menu71_PrestacionesDefinicion.Show();
		Hide();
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

	private void BMenuP_Click(object sender, EventArgs e)
	{
		Hide();
		MyProject.Forms.Menu00_Base.Show();
	}
}
