using System;
using System.Collections;
using System.ComponentModel;
using System.Data.OleDb;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using Nobel.My;
using Nobel.My.Resources;

namespace Nobel;

[DesignerGenerated]
public class Ventana_FormatoInformeCE : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Button001")]
	private Button _Button001;

	[AccessedThroughProperty("Button005")]
	private Button _Button005;

	[AccessedThroughProperty("Button003")]
	private Button _Button003;

	[AccessedThroughProperty("Button004")]
	private Button _Button004;

	[AccessedThroughProperty("Button002")]
	private Button _Button002;

	[AccessedThroughProperty("BAgElemento")]
	private Button _BAgElemento;

	[AccessedThroughProperty("PDefinicion")]
	private Panel _PDefinicion;

	[AccessedThroughProperty("LPropiedades")]
	private Label _LPropiedades;

	[AccessedThroughProperty("Panel3")]
	private Panel _Panel3;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("LBForma")]
	private Label _LBForma;

	[AccessedThroughProperty("DGVReferencias")]
	private DataGridView _DGVReferencias;

	[AccessedThroughProperty("Button010")]
	private Button _Button010;

	[AccessedThroughProperty("Button009")]
	private Button _Button009;

	[AccessedThroughProperty("Button008")]
	private Button _Button008;

	[AccessedThroughProperty("Button007")]
	private Button _Button007;

	[AccessedThroughProperty("Button006")]
	private Button _Button006;

	[AccessedThroughProperty("Button016")]
	private Button _Button016;

	[AccessedThroughProperty("Button015")]
	private Button _Button015;

	[AccessedThroughProperty("Button014")]
	private Button _Button014;

	[AccessedThroughProperty("Button013")]
	private Button _Button013;

	[AccessedThroughProperty("Button012")]
	private Button _Button012;

	[AccessedThroughProperty("Button011")]
	private Button _Button011;

	[AccessedThroughProperty("Button035")]
	private Button _Button035;

	[AccessedThroughProperty("Button034")]
	private Button _Button034;

	[AccessedThroughProperty("Button033")]
	private Button _Button033;

	[AccessedThroughProperty("Button032")]
	private Button _Button032;

	[AccessedThroughProperty("Button031")]
	private Button _Button031;

	[AccessedThroughProperty("Button030")]
	private Button _Button030;

	[AccessedThroughProperty("Button029")]
	private Button _Button029;

	[AccessedThroughProperty("Button028")]
	private Button _Button028;

	[AccessedThroughProperty("Button027")]
	private Button _Button027;

	[AccessedThroughProperty("Button026")]
	private Button _Button026;

	[AccessedThroughProperty("Button025")]
	private Button _Button025;

	[AccessedThroughProperty("Button024")]
	private Button _Button024;

	[AccessedThroughProperty("Button023")]
	private Button _Button023;

	[AccessedThroughProperty("Button022")]
	private Button _Button022;

	[AccessedThroughProperty("Button021")]
	private Button _Button021;

	[AccessedThroughProperty("Button020")]
	private Button _Button020;

	[AccessedThroughProperty("Button019")]
	private Button _Button019;

	[AccessedThroughProperty("Button018")]
	private Button _Button018;

	[AccessedThroughProperty("Button017")]
	private Button _Button017;

	[AccessedThroughProperty("Button050")]
	private Button _Button050;

	[AccessedThroughProperty("Button049")]
	private Button _Button049;

	[AccessedThroughProperty("Button048")]
	private Button _Button048;

	[AccessedThroughProperty("Button047")]
	private Button _Button047;

	[AccessedThroughProperty("Button046")]
	private Button _Button046;

	[AccessedThroughProperty("Button045")]
	private Button _Button045;

	[AccessedThroughProperty("Button044")]
	private Button _Button044;

	[AccessedThroughProperty("Button043")]
	private Button _Button043;

	[AccessedThroughProperty("Button042")]
	private Button _Button042;

	[AccessedThroughProperty("Button041")]
	private Button _Button041;

	[AccessedThroughProperty("Button040")]
	private Button _Button040;

	[AccessedThroughProperty("Button039")]
	private Button _Button039;

	[AccessedThroughProperty("Button038")]
	private Button _Button038;

	[AccessedThroughProperty("Button037")]
	private Button _Button037;

	[AccessedThroughProperty("Button036")]
	private Button _Button036;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("Label41")]
	private Label _Label41;

	[AccessedThroughProperty("Label40")]
	private Label _Label40;

	[AccessedThroughProperty("Label39")]
	private Label _Label39;

	[AccessedThroughProperty("Label38")]
	private Label _Label38;

	[AccessedThroughProperty("Label37")]
	private Label _Label37;

	[AccessedThroughProperty("Label36")]
	private Label _Label36;

	[AccessedThroughProperty("Label35")]
	private Label _Label35;

	[AccessedThroughProperty("Label34")]
	private Label _Label34;

	[AccessedThroughProperty("Label33")]
	private Label _Label33;

	[AccessedThroughProperty("Label32")]
	private Label _Label32;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Panel4")]
	private Panel _Panel4;

	[AccessedThroughProperty("Label51")]
	private Label _Label51;

	[AccessedThroughProperty("Label50")]
	private Label _Label50;

	[AccessedThroughProperty("Label49")]
	private Label _Label49;

	[AccessedThroughProperty("Label48")]
	private Label _Label48;

	[AccessedThroughProperty("Label47")]
	private Label _Label47;

	[AccessedThroughProperty("Label46")]
	private Label _Label46;

	[AccessedThroughProperty("Label45")]
	private Label _Label45;

	[AccessedThroughProperty("Label44")]
	private Label _Label44;

	[AccessedThroughProperty("Label43")]
	private Label _Label43;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("LElemento")]
	private Label _LElemento;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("TBCodigo")]
	private TextBox _TBCodigo;

	[AccessedThroughProperty("LBCodPerTip")]
	private Label _LBCodPerTip;

	[AccessedThroughProperty("CHInforme")]
	private CheckBox _CHInforme;

	[AccessedThroughProperty("PResultado")]
	private Panel _PResultado;

	[AccessedThroughProperty("PPrestacion")]
	private Panel _PPrestacion;

	[AccessedThroughProperty("CBLineas")]
	private ComboBox _CBLineas;

	[AccessedThroughProperty("LLineas")]
	private Label _LLineas;

	[AccessedThroughProperty("TBPredeterminado")]
	private TextBox _TBPredeterminado;

	[AccessedThroughProperty("lPredet")]
	private Label _lPredet;

	[AccessedThroughProperty("LPredefForm")]
	private Label _LPredefForm;

	[AccessedThroughProperty("BBuscar")]
	private Button _BBuscar;

	[AccessedThroughProperty("TBInforme")]
	private TextBox _TBInforme;

	[AccessedThroughProperty("LInforme")]
	private Label _LInforme;

	[AccessedThroughProperty("CBDecimales")]
	private ComboBox _CBDecimales;

	[AccessedThroughProperty("LDecimales")]
	private Label _LDecimales;

	[AccessedThroughProperty("BCopiar")]
	private Button _BCopiar;

	[AccessedThroughProperty("BQuitar")]
	private Button _BQuitar;

	[AccessedThroughProperty("LExamen")]
	private Label _LExamen;

	[AccessedThroughProperty("TBPosX")]
	private TextBox _TBPosX;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("CBCodigo")]
	private ComboBox _CBCodigo;

	[AccessedThroughProperty("PUnidad")]
	private Panel _PUnidad;

	[AccessedThroughProperty("CheckBox1")]
	private CheckBox _CheckBox1;

	[AccessedThroughProperty("TBUnidad")]
	private TextBox _TBUnidad;

	[AccessedThroughProperty("Label60")]
	private Label _Label60;

	[AccessedThroughProperty("PReferencia")]
	private Panel _PReferencia;

	[AccessedThroughProperty("LCodigo")]
	private Label _LCodigo;

	[AccessedThroughProperty("BPegar")]
	private Button _BPegar;

	[AccessedThroughProperty("LBloque")]
	private Label _LBloque;

	[AccessedThroughProperty("LBExamenes")]
	private ListBox _LBExamenes;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBPosY")]
	private TextBox _TBPosY;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Button000")]
	private Button _Button000;

	[AccessedThroughProperty("CHHab")]
	private CheckBox _CHHab;

	[AccessedThroughProperty("DGVPRedefinidos")]
	private DataGridView _DGVPRedefinidos;

	[AccessedThroughProperty("TBSigla")]
	private TextBox _TBSigla;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("CHReplicarU")]
	private CheckBox _CHReplicarU;

	[AccessedThroughProperty("CBCars")]
	private ComboBox _CBCars;

	[AccessedThroughProperty("LCars")]
	private Label _LCars;

	[AccessedThroughProperty("CBTamI")]
	private ComboBox _CBTamI;

	[AccessedThroughProperty("LPorc")]
	private Label _LPorc;

	[AccessedThroughProperty("LTamI")]
	private Label _LTamI;

	[AccessedThroughProperty("BRutaI")]
	private Button _BRutaI;

	[AccessedThroughProperty("TBRutaI")]
	private TextBox _TBRutaI;

	[AccessedThroughProperty("LRutaI")]
	private Label _LRutaI;

	[AccessedThroughProperty("PMetodo")]
	private Panel _PMetodo;

	[AccessedThroughProperty("CheckBox2")]
	private CheckBox _CheckBox2;

	[AccessedThroughProperty("CheckBox3")]
	private CheckBox _CheckBox3;

	[AccessedThroughProperty("TBMetodo")]
	private TextBox _TBMetodo;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("CBEstructura")]
	private ComboBox _CBEstructura;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("TBDecimales")]
	private TextBox _TBDecimales;

	[AccessedThroughProperty("PTexto")]
	private Panel _PTexto;

	[AccessedThroughProperty("TBTexto")]
	private TextBox _TBTexto;

	[AccessedThroughProperty("PBorde")]
	private Panel _PBorde;

	[AccessedThroughProperty("CheckBox6")]
	private CheckBox _CheckBox6;

	[AccessedThroughProperty("CheckBox7")]
	private CheckBox _CheckBox7;

	[AccessedThroughProperty("TBAncho")]
	private TextBox _TBAncho;

	[AccessedThroughProperty("Label53")]
	private Label _Label53;

	[AccessedThroughProperty("BRecodificar")]
	private Button _BRecodificar;

	[AccessedThroughProperty("BDesmarcar")]
	private Button _BDesmarcar;

	[AccessedThroughProperty("TBPie")]
	private TextBox _TBPie;

	[AccessedThroughProperty("TBTitulo")]
	private TextBox _TBTitulo;

	[AccessedThroughProperty("CBEstilo")]
	private ComboBox _CBEstilo;

	[AccessedThroughProperty("Label56")]
	private Label _Label56;

	[AccessedThroughProperty("Label55")]
	private Label _Label55;

	[AccessedThroughProperty("TBAlto")]
	private TextBox _TBAlto;

	[AccessedThroughProperty("PPagina")]
	private Panel _PPagina;

	[AccessedThroughProperty("TBSubTitulo")]
	private TextBox _TBSubTitulo;

	[AccessedThroughProperty("CHEnc")]
	private CheckBox _CHEnc;

	[AccessedThroughProperty("CHAbs")]
	private CheckBox _CHAbs;

	[AccessedThroughProperty("POpciones")]
	private Panel _POpciones;

	[AccessedThroughProperty("Button057")]
	private Button _Button057;

	[AccessedThroughProperty("Button056")]
	private Button _Button056;

	[AccessedThroughProperty("Button055")]
	private Button _Button055;

	[AccessedThroughProperty("Button054")]
	private Button _Button054;

	[AccessedThroughProperty("Button053")]
	private Button _Button053;

	[AccessedThroughProperty("Button052")]
	private Button _Button052;

	[AccessedThroughProperty("Button051")]
	private Button _Button051;

	[AccessedThroughProperty("Button060")]
	private Button _Button060;

	[AccessedThroughProperty("Button059")]
	private Button _Button059;

	[AccessedThroughProperty("Button058")]
	private Button _Button058;

	[AccessedThroughProperty("TabControl1")]
	private TabControl _TabControl1;

	[AccessedThroughProperty("TabPage1")]
	private TabPage _TabPage1;

	[AccessedThroughProperty("TabPage2")]
	private TabPage _TabPage2;

	[AccessedThroughProperty("TabPage3")]
	private TabPage _TabPage3;

	[AccessedThroughProperty("TabPage4")]
	private TabPage _TabPage4;

	[AccessedThroughProperty("CHValidable0")]
	private CheckBox _CHValidable0;

	[AccessedThroughProperty("CHValidableB")]
	private CheckBox _CHValidableB;

	[AccessedThroughProperty("CHImprimibleB")]
	private CheckBox _CHImprimibleB;

	[AccessedThroughProperty("LBSexos")]
	private ListBox _LBSexos;

	[AccessedThroughProperty("LBPeriodosH")]
	private ListBox _LBPeriodosH;

	[AccessedThroughProperty("LBPeriodosD")]
	private ListBox _LBPeriodosD;

	[AccessedThroughProperty("Button2")]
	private Button _Button2;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("Button9")]
	private Button _Button9;

	[AccessedThroughProperty("Button8")]
	private Button _Button8;

	[AccessedThroughProperty("Button7")]
	private Button _Button7;

	[AccessedThroughProperty("Button5")]
	private Button _Button5;

	[AccessedThroughProperty("Button6")]
	private Button _Button6;

	[AccessedThroughProperty("Button4")]
	private Button _Button4;

	[AccessedThroughProperty("Button3")]
	private Button _Button3;

	[AccessedThroughProperty("TCFormula")]
	private TabControl _TCFormula;

	[AccessedThroughProperty("TabPage5")]
	private TabPage _TabPage5;

	[AccessedThroughProperty("TabPage6")]
	private TabPage _TabPage6;

	[AccessedThroughProperty("TabPage7")]
	private TabPage _TabPage7;

	[AccessedThroughProperty("TabPage8")]
	private TabPage _TabPage8;

	[AccessedThroughProperty("TBPrincipal")]
	private TextBox _TBPrincipal;

	[AccessedThroughProperty("TBSecundaria")]
	private TextBox _TBSecundaria;

	[AccessedThroughProperty("TBCondicion")]
	private TextBox _TBCondicion;

	[AccessedThroughProperty("TabPage9")]
	private TabPage _TabPage9;

	[AccessedThroughProperty("TBEquivalencias")]
	private TextBox _TBEquivalencias;

	[AccessedThroughProperty("CBDestino")]
	private ComboBox _CBDestino;

	[AccessedThroughProperty("Label57")]
	private Label _Label57;

	[AccessedThroughProperty("TBAlternativa")]
	private TextBox _TBAlternativa;

	private const int max = 60;

	private const int ajusteXB = 40;

	private const int ajusteYB = 43;

	private const int preref = 21;

	private const int predef = 71;

	private const int indiceres = 16;

	private int elemento;

	private int boton;

	private int numero;

	private Color colorseleccion;

	private Color coloractivo;

	private byte[] colorelemento;

	private Color[] ecolor;

	private int[] posicionx;

	private int[] posiciony;

	private int[] posicioni;

	private int[] posicionp;

	private string[] estructura;

	private string[] ecodigo;

	private string[] enombre;

	private string[] esigla;

	private string[] einforme;

	private byte[] hab;

	private byte[] inf;

	private byte[] abs;

	private byte[] va0;

	private byte[] vab;

	private byte[] imb;

	private byte[] enc;

	private string[] etipores;

	private byte[] edecimales;

	private byte[] ecarlinea;

	private string[] epredet;

	private string[] erutaimg;

	private byte[] etamimg;

	private string[] eprincipal;

	private string[] esecundaria;

	private string[] econdicion;

	private string[] ealternativa;

	private string[] eequivalencias;

	private string[] edestino;

	private string[] eunidad;

	private string[] emetodo;

	private string[] etexto;

	private string[] etitulo;

	private string[] esubtitulo;

	private string[] epie;

	private string[] eborde;

	private string[,] ereferencia;

	private byte[,] predefpos;

	private string[,] predefres;

	private string[] vtipo;

	private string[] vcodigo;

	private string servidorlab;

	private bool proceso;

	internal virtual Panel Panel1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Panel1 != null)
			{
				_Panel1.DragDrop -= Panel1_DragDrop;
				_Panel1.DragOver -= Panel1_DragOver;
				_Panel1.DragEnter -= Panel1_DragEnter;
			}
			_Panel1 = value;
			if (_Panel1 != null)
			{
				_Panel1.DragDrop += Panel1_DragDrop;
				_Panel1.DragOver += Panel1_DragOver;
				_Panel1.DragEnter += Panel1_DragEnter;
			}
		}
	}

	internal virtual Button Button001
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button001;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button001 != null)
			{
				_Button001.MouseUp -= Button1_MouseUp;
				_Button001.MouseDown -= Buttons_MouseDown;
			}
			_Button001 = value;
			if (_Button001 != null)
			{
				_Button001.MouseUp += Button1_MouseUp;
				_Button001.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button005
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button005;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button005 != null)
			{
				_Button005.MouseDown -= Buttons_MouseDown;
			}
			_Button005 = value;
			if (_Button005 != null)
			{
				_Button005.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button003
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button003;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button003 != null)
			{
				_Button003.MouseUp -= Button1_MouseUp;
				_Button003.MouseDown -= Buttons_MouseDown;
			}
			_Button003 = value;
			if (_Button003 != null)
			{
				_Button003.MouseUp += Button1_MouseUp;
				_Button003.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button004
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button004;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button004 != null)
			{
				_Button004.MouseDown -= Buttons_MouseDown;
			}
			_Button004 = value;
			if (_Button004 != null)
			{
				_Button004.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button002
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button002;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button002 != null)
			{
				_Button002.MouseUp -= Button1_MouseUp;
				_Button002.MouseDown -= Buttons_MouseDown;
			}
			_Button002 = value;
			if (_Button002 != null)
			{
				_Button002.MouseUp += Button1_MouseUp;
				_Button002.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button BAgElemento
	{
		[DebuggerNonUserCode]
		get
		{
			return _BAgElemento;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BAgElemento != null)
			{
				_BAgElemento.Click -= BAgregarEle_Click;
			}
			_BAgElemento = value;
			if (_BAgElemento != null)
			{
				_BAgElemento.Click += BAgregarEle_Click;
			}
		}
	}

	internal virtual Panel PDefinicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _PDefinicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PDefinicion = value;
		}
	}

	internal virtual Label LPropiedades
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPropiedades;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPropiedades = value;
		}
	}

	internal virtual Panel Panel3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel3 = value;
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
			if (_CBFormato != null)
			{
				_CBFormato.SelectedIndexChanged -= CBFormato_SelectedIndexChanged;
			}
			_CBFormato = value;
			if (_CBFormato != null)
			{
				_CBFormato.SelectedIndexChanged += CBFormato_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label LBForma
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBForma;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBForma = value;
		}
	}

	internal virtual DataGridView DGVReferencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVReferencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVReferencias != null)
			{
				_DGVReferencias.CellContentClick -= DGVReferencias_CellContentClick;
				_DGVReferencias.CellEndEdit -= DGVReferrencias_CellEndEdit;
				_DGVReferencias.CellBeginEdit -= DGVReferencias_CellBeginEdit;
			}
			_DGVReferencias = value;
			if (_DGVReferencias != null)
			{
				_DGVReferencias.CellContentClick += DGVReferencias_CellContentClick;
				_DGVReferencias.CellEndEdit += DGVReferrencias_CellEndEdit;
				_DGVReferencias.CellBeginEdit += DGVReferencias_CellBeginEdit;
			}
		}
	}

	internal virtual Button Button010
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button010;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button010 != null)
			{
				_Button010.MouseDown -= Buttons_MouseDown;
			}
			_Button010 = value;
			if (_Button010 != null)
			{
				_Button010.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button009
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button009;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button009 != null)
			{
				_Button009.MouseDown -= Buttons_MouseDown;
			}
			_Button009 = value;
			if (_Button009 != null)
			{
				_Button009.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button008
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button008;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button008 != null)
			{
				_Button008.MouseDown -= Buttons_MouseDown;
			}
			_Button008 = value;
			if (_Button008 != null)
			{
				_Button008.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button007
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button007;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button007 != null)
			{
				_Button007.MouseDown -= Buttons_MouseDown;
			}
			_Button007 = value;
			if (_Button007 != null)
			{
				_Button007.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button006
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button006;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button006 != null)
			{
				_Button006.MouseDown -= Buttons_MouseDown;
			}
			_Button006 = value;
			if (_Button006 != null)
			{
				_Button006.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button016
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button016;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button016 != null)
			{
				_Button016.MouseDown -= Buttons_MouseDown;
			}
			_Button016 = value;
			if (_Button016 != null)
			{
				_Button016.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button015
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button015;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button015 != null)
			{
				_Button015.MouseDown -= Buttons_MouseDown;
			}
			_Button015 = value;
			if (_Button015 != null)
			{
				_Button015.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button014
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button014;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button014 != null)
			{
				_Button014.MouseDown -= Buttons_MouseDown;
			}
			_Button014 = value;
			if (_Button014 != null)
			{
				_Button014.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button013
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button013;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button013 != null)
			{
				_Button013.MouseDown -= Buttons_MouseDown;
			}
			_Button013 = value;
			if (_Button013 != null)
			{
				_Button013.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button012
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button012;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button012 != null)
			{
				_Button012.MouseDown -= Buttons_MouseDown;
			}
			_Button012 = value;
			if (_Button012 != null)
			{
				_Button012.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button011
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button011;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button011 != null)
			{
				_Button011.MouseDown -= Buttons_MouseDown;
			}
			_Button011 = value;
			if (_Button011 != null)
			{
				_Button011.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button035
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button035;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button035 != null)
			{
				_Button035.MouseDown -= Buttons_MouseDown;
			}
			_Button035 = value;
			if (_Button035 != null)
			{
				_Button035.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button034
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button034;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button034 != null)
			{
				_Button034.MouseDown -= Buttons_MouseDown;
			}
			_Button034 = value;
			if (_Button034 != null)
			{
				_Button034.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button033
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button033;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button033 != null)
			{
				_Button033.MouseDown -= Buttons_MouseDown;
			}
			_Button033 = value;
			if (_Button033 != null)
			{
				_Button033.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button032
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button032;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button032 != null)
			{
				_Button032.MouseDown -= Buttons_MouseDown;
			}
			_Button032 = value;
			if (_Button032 != null)
			{
				_Button032.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button031
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button031;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button031 != null)
			{
				_Button031.MouseDown -= Buttons_MouseDown;
			}
			_Button031 = value;
			if (_Button031 != null)
			{
				_Button031.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button030
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button030;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button030 != null)
			{
				_Button030.MouseDown -= Buttons_MouseDown;
			}
			_Button030 = value;
			if (_Button030 != null)
			{
				_Button030.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button029
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button029;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button029 != null)
			{
				_Button029.MouseDown -= Buttons_MouseDown;
			}
			_Button029 = value;
			if (_Button029 != null)
			{
				_Button029.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button028
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button028;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button028 != null)
			{
				_Button028.MouseDown -= Buttons_MouseDown;
			}
			_Button028 = value;
			if (_Button028 != null)
			{
				_Button028.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button027
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button027;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button027 != null)
			{
				_Button027.MouseDown -= Buttons_MouseDown;
			}
			_Button027 = value;
			if (_Button027 != null)
			{
				_Button027.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button026
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button026;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button026 != null)
			{
				_Button026.MouseDown -= Buttons_MouseDown;
			}
			_Button026 = value;
			if (_Button026 != null)
			{
				_Button026.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button025
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button025;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button025 != null)
			{
				_Button025.MouseDown -= Buttons_MouseDown;
			}
			_Button025 = value;
			if (_Button025 != null)
			{
				_Button025.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button024
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button024;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button024 != null)
			{
				_Button024.MouseDown -= Buttons_MouseDown;
			}
			_Button024 = value;
			if (_Button024 != null)
			{
				_Button024.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button023
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button023;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button023 != null)
			{
				_Button023.MouseDown -= Buttons_MouseDown;
			}
			_Button023 = value;
			if (_Button023 != null)
			{
				_Button023.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button022
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button022;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button022 != null)
			{
				_Button022.MouseDown -= Buttons_MouseDown;
			}
			_Button022 = value;
			if (_Button022 != null)
			{
				_Button022.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button021
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button021;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button021 != null)
			{
				_Button021.MouseDown -= Buttons_MouseDown;
			}
			_Button021 = value;
			if (_Button021 != null)
			{
				_Button021.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button020
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button020;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button020 != null)
			{
				_Button020.MouseDown -= Buttons_MouseDown;
			}
			_Button020 = value;
			if (_Button020 != null)
			{
				_Button020.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button019
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button019;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button019 != null)
			{
				_Button019.MouseDown -= Buttons_MouseDown;
			}
			_Button019 = value;
			if (_Button019 != null)
			{
				_Button019.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button018
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button018;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button018 != null)
			{
				_Button018.MouseDown -= Buttons_MouseDown;
			}
			_Button018 = value;
			if (_Button018 != null)
			{
				_Button018.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button017
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button017;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button017 != null)
			{
				_Button017.MouseDown -= Buttons_MouseDown;
			}
			_Button017 = value;
			if (_Button017 != null)
			{
				_Button017.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button050
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button050;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button050 != null)
			{
				_Button050.MouseDown -= Buttons_MouseDown;
			}
			_Button050 = value;
			if (_Button050 != null)
			{
				_Button050.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button049
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button049;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button049 != null)
			{
				_Button049.MouseDown -= Buttons_MouseDown;
			}
			_Button049 = value;
			if (_Button049 != null)
			{
				_Button049.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button048
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button048;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button048 != null)
			{
				_Button048.MouseDown -= Buttons_MouseDown;
			}
			_Button048 = value;
			if (_Button048 != null)
			{
				_Button048.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button047
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button047;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button047 != null)
			{
				_Button047.MouseDown -= Buttons_MouseDown;
			}
			_Button047 = value;
			if (_Button047 != null)
			{
				_Button047.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button046
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button046;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button046 != null)
			{
				_Button046.MouseDown -= Buttons_MouseDown;
			}
			_Button046 = value;
			if (_Button046 != null)
			{
				_Button046.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button045
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button045;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button045 != null)
			{
				_Button045.MouseDown -= Buttons_MouseDown;
			}
			_Button045 = value;
			if (_Button045 != null)
			{
				_Button045.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button044
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button044;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button044 != null)
			{
				_Button044.MouseDown -= Buttons_MouseDown;
			}
			_Button044 = value;
			if (_Button044 != null)
			{
				_Button044.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button043
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button043;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button043 != null)
			{
				_Button043.MouseDown -= Buttons_MouseDown;
			}
			_Button043 = value;
			if (_Button043 != null)
			{
				_Button043.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button042
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button042;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button042 != null)
			{
				_Button042.MouseDown -= Buttons_MouseDown;
			}
			_Button042 = value;
			if (_Button042 != null)
			{
				_Button042.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button041
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button041;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button041 != null)
			{
				_Button041.MouseDown -= Buttons_MouseDown;
			}
			_Button041 = value;
			if (_Button041 != null)
			{
				_Button041.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button040
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button040;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button040 != null)
			{
				_Button040.MouseDown -= Buttons_MouseDown;
			}
			_Button040 = value;
			if (_Button040 != null)
			{
				_Button040.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button039
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button039;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button039 != null)
			{
				_Button039.MouseDown -= Buttons_MouseDown;
			}
			_Button039 = value;
			if (_Button039 != null)
			{
				_Button039.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button038
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button038;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button038 != null)
			{
				_Button038.MouseDown -= Buttons_MouseDown;
			}
			_Button038 = value;
			if (_Button038 != null)
			{
				_Button038.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button037
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button037;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button037 != null)
			{
				_Button037.MouseDown -= Buttons_MouseDown;
			}
			_Button037 = value;
			if (_Button037 != null)
			{
				_Button037.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button036
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button036;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button036 != null)
			{
				_Button036.MouseDown -= Buttons_MouseDown;
			}
			_Button036 = value;
			if (_Button036 != null)
			{
				_Button036.MouseDown += Buttons_MouseDown;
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

	internal virtual Panel Panel4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Panel4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Panel4 = value;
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

	internal virtual Button BAceptar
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

	internal virtual Button BCancelar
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

	internal virtual Label LElemento
	{
		[DebuggerNonUserCode]
		get
		{
			return _LElemento;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LElemento != null)
			{
				_LElemento.MouseDown -= LElementoBloqueEstructura_MouseDown;
			}
			_LElemento = value;
			if (_LElemento != null)
			{
				_LElemento.MouseDown += LElementoBloqueEstructura_MouseDown;
			}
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

	internal virtual TextBox TBCodigo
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
			if (_TBCodigo != null)
			{
				_TBCodigo.TextChanged -= TBCodigo_TextChanged;
				_TBCodigo.KeyPress -= TBCodigo_KeyPress;
			}
			_TBCodigo = value;
			if (_TBCodigo != null)
			{
				_TBCodigo.TextChanged += TBCodigo_TextChanged;
				_TBCodigo.KeyPress += TBCodigo_KeyPress;
			}
		}
	}

	internal virtual Label LBCodPerTip
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBCodPerTip;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LBCodPerTip = value;
		}
	}

	internal virtual CheckBox CHInforme
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHInforme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHInforme != null)
			{
				_CHInforme.CheckedChanged -= CHInforme_CheckedChanged;
			}
			_CHInforme = value;
			if (_CHInforme != null)
			{
				_CHInforme.CheckedChanged += CHInforme_CheckedChanged;
			}
		}
	}

	internal virtual Panel PResultado
	{
		[DebuggerNonUserCode]
		get
		{
			return _PResultado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PResultado = value;
		}
	}

	internal virtual Panel PPrestacion
	{
		[DebuggerNonUserCode]
		get
		{
			return _PPrestacion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PPrestacion = value;
		}
	}

	internal virtual ComboBox CBLineas
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBLineas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBLineas = value;
		}
	}

	internal virtual Label LLineas
	{
		[DebuggerNonUserCode]
		get
		{
			return _LLineas;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LLineas = value;
		}
	}

	internal virtual TextBox TBPredeterminado
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPredeterminado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBPredeterminado != null)
			{
				_TBPredeterminado.TextChanged -= TBPredeterminado_TextChanged;
			}
			_TBPredeterminado = value;
			if (_TBPredeterminado != null)
			{
				_TBPredeterminado.TextChanged += TBPredeterminado_TextChanged;
			}
		}
	}

	internal virtual Label lPredet
	{
		[DebuggerNonUserCode]
		get
		{
			return _lPredet;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_lPredet = value;
		}
	}

	internal virtual Label LPredefForm
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPredefForm;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPredefForm = value;
		}
	}

	internal virtual Button BBuscar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BBuscar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BBuscar != null)
			{
				_BBuscar.Click -= BBuscar_Click;
			}
			_BBuscar = value;
			if (_BBuscar != null)
			{
				_BBuscar.Click += BBuscar_Click;
			}
		}
	}

	internal virtual TextBox TBInforme
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBInforme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBInforme != null)
			{
				_TBInforme.TextChanged -= TBInforme_TextChanged;
			}
			_TBInforme = value;
			if (_TBInforme != null)
			{
				_TBInforme.TextChanged += TBInforme_TextChanged;
			}
		}
	}

	internal virtual Label LInforme
	{
		[DebuggerNonUserCode]
		get
		{
			return _LInforme;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LInforme = value;
		}
	}

	internal virtual ComboBox CBDecimales
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDecimales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBDecimales != null)
			{
				_CBDecimales.SelectedIndexChanged -= CBDecimales_SelectedIndexChanged;
			}
			_CBDecimales = value;
			if (_CBDecimales != null)
			{
				_CBDecimales.SelectedIndexChanged += CBDecimales_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label LDecimales
	{
		[DebuggerNonUserCode]
		get
		{
			return _LDecimales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LDecimales = value;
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

	internal virtual Button BQuitar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BQuitar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BQuitar != null)
			{
				_BQuitar.Click -= BQuitar_Click;
			}
			_BQuitar = value;
			if (_BQuitar != null)
			{
				_BQuitar.Click += BQuitar_Click;
			}
		}
	}

	internal virtual Label LExamen
	{
		[DebuggerNonUserCode]
		get
		{
			return _LExamen;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LExamen = value;
		}
	}

	internal virtual TextBox TBPosX
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosX = value;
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

	internal virtual ComboBox CBCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBCodigo = value;
		}
	}

	internal virtual Panel PUnidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _PUnidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PUnidad = value;
		}
	}

	internal virtual CheckBox CheckBox1
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox1 = value;
		}
	}

	internal virtual TextBox TBUnidad
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBUnidad;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBUnidad != null)
			{
				_TBUnidad.TextChanged -= TBUnidad_TextChanged;
			}
			_TBUnidad = value;
			if (_TBUnidad != null)
			{
				_TBUnidad.TextChanged += TBUnidad_TextChanged;
			}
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

	internal virtual Panel PReferencia
	{
		[DebuggerNonUserCode]
		get
		{
			return _PReferencia;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PReferencia = value;
		}
	}

	internal virtual Label LCodigo
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCodigo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCodigo = value;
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

	internal virtual Label LBloque
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBloque;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBloque != null)
			{
				_LBloque.MouseDown -= LElementoBloqueEstructura_MouseDown;
			}
			_LBloque = value;
			if (_LBloque != null)
			{
				_LBloque.MouseDown += LElementoBloqueEstructura_MouseDown;
			}
		}
	}

	internal virtual ListBox LBExamenes
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBExamenes;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBExamenes != null)
			{
				_LBExamenes.LostFocus -= LBExamenes_LostFocus;
				_LBExamenes.KeyPress -= LBExamenes_KeyPress;
				_LBExamenes.Click -= LBExamenes_Click;
			}
			_LBExamenes = value;
			if (_LBExamenes != null)
			{
				_LBExamenes.LostFocus += LBExamenes_LostFocus;
				_LBExamenes.KeyPress += LBExamenes_KeyPress;
				_LBExamenes.Click += LBExamenes_Click;
			}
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

	internal virtual TextBox TBPosY
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPosY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBPosY = value;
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

	internal virtual Button Button000
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button000;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button000 != null)
			{
				_Button000.Click -= Button000_Click;
			}
			_Button000 = value;
			if (_Button000 != null)
			{
				_Button000.Click += Button000_Click;
			}
		}
	}

	internal virtual CheckBox CHHab
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHab;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHHab != null)
			{
				_CHHab.CheckedChanged -= CHHab_CheckedChanged;
			}
			_CHHab = value;
			if (_CHHab != null)
			{
				_CHHab.CheckedChanged += CHHab_CheckedChanged;
			}
		}
	}

	internal virtual DataGridView DGVPRedefinidos
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVPRedefinidos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVPRedefinidos != null)
			{
				_DGVPRedefinidos.CellEndEdit -= DGVPredefinidos_CellEndEdit;
				_DGVPRedefinidos.CellBeginEdit -= DGVPRedefinidos_CellBeginEdit;
			}
			_DGVPRedefinidos = value;
			if (_DGVPRedefinidos != null)
			{
				_DGVPRedefinidos.CellEndEdit += DGVPredefinidos_CellEndEdit;
				_DGVPRedefinidos.CellBeginEdit += DGVPRedefinidos_CellBeginEdit;
			}
		}
	}

	internal virtual TextBox TBSigla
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
			if (_TBSigla != null)
			{
				_TBSigla.TextChanged -= TBSigla_TextChanged;
			}
			_TBSigla = value;
			if (_TBSigla != null)
			{
				_TBSigla.TextChanged += TBSigla_TextChanged;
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

	internal virtual TextBox TBNombre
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
			if (_TBNombre != null)
			{
				_TBNombre.TextChanged -= TBNombre_TextChanged;
			}
			_TBNombre = value;
			if (_TBNombre != null)
			{
				_TBNombre.TextChanged += TBNombre_TextChanged;
			}
		}
	}

	internal virtual CheckBox CHReplicarU
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHReplicarU;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CHReplicarU = value;
		}
	}

	internal virtual ComboBox CBCars
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBCars;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBCars != null)
			{
				_CBCars.SelectedIndexChanged -= CBCars_SelectedIndexChanged;
			}
			_CBCars = value;
			if (_CBCars != null)
			{
				_CBCars.SelectedIndexChanged += CBCars_SelectedIndexChanged;
			}
		}
	}

	internal virtual Label LCars
	{
		[DebuggerNonUserCode]
		get
		{
			return _LCars;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LCars = value;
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

	internal virtual Label LPorc
	{
		[DebuggerNonUserCode]
		get
		{
			return _LPorc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LPorc = value;
		}
	}

	internal virtual Label LTamI
	{
		[DebuggerNonUserCode]
		get
		{
			return _LTamI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LTamI = value;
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

	internal virtual TextBox TBRutaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBRutaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBRutaI != null)
			{
				_TBRutaI.TextChanged -= TBRutaI_TextChanged;
			}
			_TBRutaI = value;
			if (_TBRutaI != null)
			{
				_TBRutaI.TextChanged += TBRutaI_TextChanged;
			}
		}
	}

	internal virtual Label LRutaI
	{
		[DebuggerNonUserCode]
		get
		{
			return _LRutaI;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LRutaI = value;
		}
	}

	internal virtual Panel PMetodo
	{
		[DebuggerNonUserCode]
		get
		{
			return _PMetodo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PMetodo = value;
		}
	}

	internal virtual CheckBox CheckBox2
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox2 = value;
		}
	}

	internal virtual CheckBox CheckBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox3 = value;
		}
	}

	internal virtual TextBox TBMetodo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBMetodo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBMetodo != null)
			{
				_TBMetodo.TextChanged -= TBMetodo_TextChanged;
			}
			_TBMetodo = value;
			if (_TBMetodo != null)
			{
				_TBMetodo.TextChanged += TBMetodo_TextChanged;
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

	internal virtual ComboBox CBEstructura
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstructura;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEstructura != null)
			{
				_CBEstructura.SelectedIndexChanged -= CBEstructura_SelectedIndexChanged;
			}
			_CBEstructura = value;
			if (_CBEstructura != null)
			{
				_CBEstructura.SelectedIndexChanged += CBEstructura_SelectedIndexChanged;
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

	internal virtual TextBox TextBox3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox3 = value;
		}
	}

	internal virtual TextBox TextBox4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox4 = value;
		}
	}

	internal virtual TextBox TBDecimales
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDecimales;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDecimales = value;
		}
	}

	internal virtual Panel PTexto
	{
		[DebuggerNonUserCode]
		get
		{
			return _PTexto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PTexto = value;
		}
	}

	internal virtual TextBox TBTexto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTexto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBTexto != null)
			{
				_TBTexto.TextChanged -= TBTexto_TextChanged;
			}
			_TBTexto = value;
			if (_TBTexto != null)
			{
				_TBTexto.TextChanged += TBTexto_TextChanged;
			}
		}
	}

	internal virtual Panel PBorde
	{
		[DebuggerNonUserCode]
		get
		{
			return _PBorde;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PBorde = value;
		}
	}

	internal virtual CheckBox CheckBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox6 = value;
		}
	}

	internal virtual CheckBox CheckBox7
	{
		[DebuggerNonUserCode]
		get
		{
			return _CheckBox7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CheckBox7 = value;
		}
	}

	internal virtual TextBox TBAncho
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAncho;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAncho != null)
			{
				_TBAncho.TextChanged -= TBAncho_TextChanged;
				_TBAncho.KeyPress -= TBAncho_KeyPress;
			}
			_TBAncho = value;
			if (_TBAncho != null)
			{
				_TBAncho.TextChanged += TBAncho_TextChanged;
				_TBAncho.KeyPress += TBAncho_KeyPress;
			}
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

	internal virtual Button BRecodificar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BRecodificar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BRecodificar != null)
			{
				_BRecodificar.Click -= BRecodificar_Click;
			}
			_BRecodificar = value;
			if (_BRecodificar != null)
			{
				_BRecodificar.Click += BRecodificar_Click;
			}
		}
	}

	internal virtual Button BDesmarcar
	{
		[DebuggerNonUserCode]
		get
		{
			return _BDesmarcar;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BDesmarcar != null)
			{
				_BDesmarcar.Click -= BDesmarcar_Click;
			}
			_BDesmarcar = value;
			if (_BDesmarcar != null)
			{
				_BDesmarcar.Click += BDesmarcar_Click;
			}
		}
	}

	internal virtual TextBox TBPie
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPie;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBPie != null)
			{
				_TBPie.TextChanged -= TBPie_TextChanged;
			}
			_TBPie = value;
			if (_TBPie != null)
			{
				_TBPie.TextChanged += TBPie_TextChanged;
			}
		}
	}

	internal virtual TextBox TBTitulo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBTitulo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBTitulo != null)
			{
				_TBTitulo.TextChanged -= TBTitulo_TextChanged;
			}
			_TBTitulo = value;
			if (_TBTitulo != null)
			{
				_TBTitulo.TextChanged += TBTitulo_TextChanged;
			}
		}
	}

	internal virtual ComboBox CBEstilo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEstilo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEstilo != null)
			{
				_CBEstilo.SelectedIndexChanged -= CBEstilo_SelectedIndexChanged;
			}
			_CBEstilo = value;
			if (_CBEstilo != null)
			{
				_CBEstilo.SelectedIndexChanged += CBEstilo_SelectedIndexChanged;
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

	internal virtual TextBox TBAlto
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAlto != null)
			{
				_TBAlto.TextChanged -= TBAlto_TextChanged;
				_TBAlto.KeyPress -= TBAlto_KeyPress;
			}
			_TBAlto = value;
			if (_TBAlto != null)
			{
				_TBAlto.TextChanged += TBAlto_TextChanged;
				_TBAlto.KeyPress += TBAlto_KeyPress;
			}
		}
	}

	internal virtual Panel PPagina
	{
		[DebuggerNonUserCode]
		get
		{
			return _PPagina;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PPagina = value;
		}
	}

	internal virtual TextBox TBSubTitulo
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSubTitulo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBSubTitulo != null)
			{
				_TBSubTitulo.TextChanged -= TBSubTitulo_TextChanged;
			}
			_TBSubTitulo = value;
			if (_TBSubTitulo != null)
			{
				_TBSubTitulo.TextChanged += TBSubTitulo_TextChanged;
			}
		}
	}

	internal virtual CheckBox CHEnc
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHEnc;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHEnc != null)
			{
				_CHEnc.CheckedChanged -= CHEnc_CheckedChanged;
			}
			_CHEnc = value;
			if (_CHEnc != null)
			{
				_CHEnc.CheckedChanged += CHEnc_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHAbs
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
			if (_CHAbs != null)
			{
				_CHAbs.CheckedChanged -= CHAbs_CheckedChanged;
			}
			_CHAbs = value;
			if (_CHAbs != null)
			{
				_CHAbs.CheckedChanged += CHAbs_CheckedChanged;
			}
		}
	}

	internal virtual Panel POpciones
	{
		[DebuggerNonUserCode]
		get
		{
			return _POpciones;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_POpciones = value;
		}
	}

	internal virtual Button Button057
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button057;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button057 != null)
			{
				_Button057.MouseDown -= Buttons_MouseDown;
			}
			_Button057 = value;
			if (_Button057 != null)
			{
				_Button057.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button056
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button056;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button056 != null)
			{
				_Button056.MouseDown -= Buttons_MouseDown;
			}
			_Button056 = value;
			if (_Button056 != null)
			{
				_Button056.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button055
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button055;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button055 != null)
			{
				_Button055.MouseDown -= Buttons_MouseDown;
			}
			_Button055 = value;
			if (_Button055 != null)
			{
				_Button055.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button054
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button054;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button054 != null)
			{
				_Button054.MouseDown -= Buttons_MouseDown;
			}
			_Button054 = value;
			if (_Button054 != null)
			{
				_Button054.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button053
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button053;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button053 != null)
			{
				_Button053.MouseDown -= Buttons_MouseDown;
			}
			_Button053 = value;
			if (_Button053 != null)
			{
				_Button053.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button052
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button052;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button052 != null)
			{
				_Button052.MouseDown -= Buttons_MouseDown;
			}
			_Button052 = value;
			if (_Button052 != null)
			{
				_Button052.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button051
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button051;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button051 != null)
			{
				_Button051.MouseDown -= Buttons_MouseDown;
			}
			_Button051 = value;
			if (_Button051 != null)
			{
				_Button051.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button060
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button060;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button060 != null)
			{
				_Button060.MouseDown -= Buttons_MouseDown;
			}
			_Button060 = value;
			if (_Button060 != null)
			{
				_Button060.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button059
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button059;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button059 != null)
			{
				_Button059.MouseDown -= Buttons_MouseDown;
			}
			_Button059 = value;
			if (_Button059 != null)
			{
				_Button059.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Button Button058
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button058;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_Button058 != null)
			{
				_Button058.MouseDown -= Buttons_MouseDown;
			}
			_Button058 = value;
			if (_Button058 != null)
			{
				_Button058.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual TabControl TabControl1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabControl1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabControl1 = value;
		}
	}

	internal virtual TabPage TabPage1
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage1 = value;
		}
	}

	internal virtual TabPage TabPage2
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage2 = value;
		}
	}

	internal virtual TabPage TabPage3
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage3 = value;
		}
	}

	internal virtual TabPage TabPage4
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage4 = value;
		}
	}

	internal virtual CheckBox CHValidable0
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHValidable0;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHValidable0 != null)
			{
				_CHValidable0.CheckedChanged -= CHValidable0_CheckedChanged;
			}
			_CHValidable0 = value;
			if (_CHValidable0 != null)
			{
				_CHValidable0.CheckedChanged += CHValidable0_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHValidableB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHValidableB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHValidableB != null)
			{
				_CHValidableB.CheckedChanged -= CHValidableB_CheckedChanged;
			}
			_CHValidableB = value;
			if (_CHValidableB != null)
			{
				_CHValidableB.CheckedChanged += CHValidableB_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHImprimibleB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHImprimibleB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHImprimibleB != null)
			{
				_CHImprimibleB.CheckedChanged -= CHImprimibleB_CheckedChanged;
			}
			_CHImprimibleB = value;
			if (_CHImprimibleB != null)
			{
				_CHImprimibleB.CheckedChanged += CHImprimibleB_CheckedChanged;
			}
		}
	}

	internal virtual ListBox LBSexos
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBSexos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBSexos != null)
			{
				_LBSexos.LostFocus -= LBSexos_LostFocus;
				_LBSexos.KeyPress -= LBSexos_KeyPress;
				_LBSexos.Click -= LBSexos_Click;
			}
			_LBSexos = value;
			if (_LBSexos != null)
			{
				_LBSexos.LostFocus += LBSexos_LostFocus;
				_LBSexos.KeyPress += LBSexos_KeyPress;
				_LBSexos.Click += LBSexos_Click;
			}
		}
	}

	internal virtual ListBox LBPeriodosH
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBPeriodosH;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBPeriodosH != null)
			{
				_LBPeriodosH.LostFocus -= LBPeriodosH_LostFocus;
				_LBPeriodosH.KeyPress -= LBPeriodosH_KeyPress;
				_LBPeriodosH.Click -= LBPeriodosH_Click;
			}
			_LBPeriodosH = value;
			if (_LBPeriodosH != null)
			{
				_LBPeriodosH.LostFocus += LBPeriodosH_LostFocus;
				_LBPeriodosH.KeyPress += LBPeriodosH_KeyPress;
				_LBPeriodosH.Click += LBPeriodosH_Click;
			}
		}
	}

	internal virtual ListBox LBPeriodosD
	{
		[DebuggerNonUserCode]
		get
		{
			return _LBPeriodosD;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_LBPeriodosD != null)
			{
				_LBPeriodosD.LostFocus -= LBPeriodosD_LostFocus;
				_LBPeriodosD.KeyPress -= LBPeriodosD_KeyPress;
				_LBPeriodosD.Click -= LBPeriodosD_Click;
			}
			_LBPeriodosD = value;
			if (_LBPeriodosD != null)
			{
				_LBPeriodosD.LostFocus += LBPeriodosD_LostFocus;
				_LBPeriodosD.KeyPress += LBPeriodosD_KeyPress;
				_LBPeriodosD.Click += LBPeriodosD_Click;
			}
		}
	}

	internal virtual Button Button2
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button2;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button2 = value;
		}
	}

	internal virtual Button Button1
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button1;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button1 = value;
		}
	}

	internal virtual Button Button9
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button9 = value;
		}
	}

	internal virtual Button Button8
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button8 = value;
		}
	}

	internal virtual Button Button7
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button7 = value;
		}
	}

	internal virtual Button Button5
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button5 = value;
		}
	}

	internal virtual Button Button6
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button6 = value;
		}
	}

	internal virtual Button Button4
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button4;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button4 = value;
		}
	}

	internal virtual Button Button3
	{
		[DebuggerNonUserCode]
		get
		{
			return _Button3;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_Button3 = value;
		}
	}

	internal virtual TabControl TCFormula
	{
		[DebuggerNonUserCode]
		get
		{
			return _TCFormula;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TCFormula = value;
		}
	}

	internal virtual TabPage TabPage5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage5 = value;
		}
	}

	internal virtual TabPage TabPage6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage6 = value;
		}
	}

	internal virtual TabPage TabPage7
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage7;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage7 = value;
		}
	}

	internal virtual TabPage TabPage8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage8 = value;
		}
	}

	internal virtual TextBox TBPrincipal
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBPrincipal;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBPrincipal != null)
			{
				_TBPrincipal.TextChanged -= TBPrincipal_TextChanged;
			}
			_TBPrincipal = value;
			if (_TBPrincipal != null)
			{
				_TBPrincipal.TextChanged += TBPrincipal_TextChanged;
			}
		}
	}

	internal virtual TextBox TBSecundaria
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBSecundaria;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBSecundaria != null)
			{
				_TBSecundaria.TextChanged -= TBSecundaria_TextChanged;
			}
			_TBSecundaria = value;
			if (_TBSecundaria != null)
			{
				_TBSecundaria.TextChanged += TBSecundaria_TextChanged;
			}
		}
	}

	internal virtual TextBox TBCondicion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBCondicion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBCondicion != null)
			{
				_TBCondicion.TextChanged -= TBCondicion_TextChanged;
			}
			_TBCondicion = value;
			if (_TBCondicion != null)
			{
				_TBCondicion.TextChanged += TBCondicion_TextChanged;
			}
		}
	}

	internal virtual TabPage TabPage9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TabPage9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TabPage9 = value;
		}
	}

	internal virtual TextBox TBEquivalencias
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEquivalencias;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBEquivalencias != null)
			{
				_TBEquivalencias.TextChanged -= TBEquivalencias_TextChanged;
			}
			_TBEquivalencias = value;
			if (_TBEquivalencias != null)
			{
				_TBEquivalencias.TextChanged += TBEquivalencias_TextChanged;
			}
		}
	}

	internal virtual ComboBox CBDestino
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDestino;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBDestino != null)
			{
				_CBDestino.SelectedIndexChanged -= CBDestino_SelectedIndexChanged;
			}
			_CBDestino = value;
			if (_CBDestino != null)
			{
				_CBDestino.SelectedIndexChanged += CBDestino_SelectedIndexChanged;
			}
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

	internal virtual TextBox TBAlternativa
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBAlternativa;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBAlternativa != null)
			{
				_TBAlternativa.TextChanged -= TBAlternativa_TextChanged;
			}
			_TBAlternativa = value;
			if (_TBAlternativa != null)
			{
				_TBAlternativa.TextChanged += TBAlternativa_TextChanged;
			}
		}
	}

	public Ventana_FormatoInformeCE()
	{
		Load += Formatos_Load;
		FormClosed += Formatos_FormClosed;
		KeyUp += Formatos_KeyUp;
		__ENCList.Add(new WeakReference(this));
		numero = 0;
		colorseleccion = Color.LightSteelBlue;
		coloractivo = Color.Gold;
		colorelemento = new byte[61];
		ecolor = new Color[61];
		posicionx = new int[61];
		posiciony = new int[61];
		posicioni = new int[61];
		posicionp = new int[61];
		estructura = new string[61];
		ecodigo = new string[61];
		enombre = new string[61];
		esigla = new string[61];
		einforme = new string[61];
		hab = new byte[61];
		inf = new byte[61];
		abs = new byte[61];
		va0 = new byte[61];
		vab = new byte[61];
		imb = new byte[61];
		enc = new byte[61];
		etipores = new string[61];
		edecimales = new byte[61];
		ecarlinea = new byte[61];
		epredet = new string[61];
		erutaimg = new string[61];
		etamimg = new byte[61];
		eprincipal = new string[61];
		esecundaria = new string[61];
		econdicion = new string[61];
		ealternativa = new string[61];
		eequivalencias = new string[61];
		edestino = new string[61];
		eunidad = new string[61];
		emetodo = new string[61];
		etexto = new string[61];
		etitulo = new string[61];
		esubtitulo = new string[61];
		epie = new string[61];
		eborde = new string[61];
		ereferencia = new string[61, 50];
		predefpos = new byte[61, 100];
		predefres = new string[61, 100];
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
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
		System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
		this._Panel1 = new System.Windows.Forms.Panel();
		this._Panel1.DragDrop += new System.Windows.Forms.DragEventHandler(this.Panel1_DragDrop);
		this._Panel1.DragOver += new System.Windows.Forms.DragEventHandler(this.Panel1_DragOver);
		this._Panel1.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button060 = new System.Windows.Forms.Button();
		this._Button060.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button059 = new System.Windows.Forms.Button();
		this._Button059.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button058 = new System.Windows.Forms.Button();
		this._Button058.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button057 = new System.Windows.Forms.Button();
		this._Button057.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button056 = new System.Windows.Forms.Button();
		this._Button056.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button055 = new System.Windows.Forms.Button();
		this._Button055.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button054 = new System.Windows.Forms.Button();
		this._Button054.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button053 = new System.Windows.Forms.Button();
		this._Button053.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button052 = new System.Windows.Forms.Button();
		this._Button052.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button051 = new System.Windows.Forms.Button();
		this._Button051.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.PPagina = new System.Windows.Forms.Panel();
		this._Button000 = new System.Windows.Forms.Button();
		this._Button000.Click += new System.EventHandler(this.Button000_Click);
		this._Button050 = new System.Windows.Forms.Button();
		this._Button050.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button049 = new System.Windows.Forms.Button();
		this._Button049.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button048 = new System.Windows.Forms.Button();
		this._Button048.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button047 = new System.Windows.Forms.Button();
		this._Button047.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button046 = new System.Windows.Forms.Button();
		this._Button046.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button045 = new System.Windows.Forms.Button();
		this._Button045.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button044 = new System.Windows.Forms.Button();
		this._Button044.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button043 = new System.Windows.Forms.Button();
		this._Button043.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button042 = new System.Windows.Forms.Button();
		this._Button042.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button041 = new System.Windows.Forms.Button();
		this._Button041.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button040 = new System.Windows.Forms.Button();
		this._Button040.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button039 = new System.Windows.Forms.Button();
		this._Button039.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button038 = new System.Windows.Forms.Button();
		this._Button038.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button037 = new System.Windows.Forms.Button();
		this._Button037.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button036 = new System.Windows.Forms.Button();
		this._Button036.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button035 = new System.Windows.Forms.Button();
		this._Button035.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button034 = new System.Windows.Forms.Button();
		this._Button034.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button033 = new System.Windows.Forms.Button();
		this._Button033.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button032 = new System.Windows.Forms.Button();
		this._Button032.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button031 = new System.Windows.Forms.Button();
		this._Button031.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button030 = new System.Windows.Forms.Button();
		this._Button030.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button029 = new System.Windows.Forms.Button();
		this._Button029.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button028 = new System.Windows.Forms.Button();
		this._Button028.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button027 = new System.Windows.Forms.Button();
		this._Button027.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button026 = new System.Windows.Forms.Button();
		this._Button026.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button025 = new System.Windows.Forms.Button();
		this._Button025.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button024 = new System.Windows.Forms.Button();
		this._Button024.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button023 = new System.Windows.Forms.Button();
		this._Button023.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button022 = new System.Windows.Forms.Button();
		this._Button022.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button021 = new System.Windows.Forms.Button();
		this._Button021.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button020 = new System.Windows.Forms.Button();
		this._Button020.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button019 = new System.Windows.Forms.Button();
		this._Button019.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button018 = new System.Windows.Forms.Button();
		this._Button018.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button017 = new System.Windows.Forms.Button();
		this._Button017.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button016 = new System.Windows.Forms.Button();
		this._Button016.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button015 = new System.Windows.Forms.Button();
		this._Button015.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button014 = new System.Windows.Forms.Button();
		this._Button014.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button013 = new System.Windows.Forms.Button();
		this._Button013.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button012 = new System.Windows.Forms.Button();
		this._Button012.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button011 = new System.Windows.Forms.Button();
		this._Button011.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button010 = new System.Windows.Forms.Button();
		this._Button010.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button009 = new System.Windows.Forms.Button();
		this._Button009.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button008 = new System.Windows.Forms.Button();
		this._Button008.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button007 = new System.Windows.Forms.Button();
		this._Button007.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button006 = new System.Windows.Forms.Button();
		this._Button006.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button005 = new System.Windows.Forms.Button();
		this._Button005.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button003 = new System.Windows.Forms.Button();
		this._Button003.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Button1_MouseUp);
		this._Button003.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button004 = new System.Windows.Forms.Button();
		this._Button004.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button002 = new System.Windows.Forms.Button();
		this._Button002.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Button1_MouseUp);
		this._Button002.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button001 = new System.Windows.Forms.Button();
		this._Button001.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Button1_MouseUp);
		this._Button001.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._BAgElemento = new System.Windows.Forms.Button();
		this._BAgElemento.Click += new System.EventHandler(this.BAgregarEle_Click);
		this.PDefinicion = new System.Windows.Forms.Panel();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBPosY = new System.Windows.Forms.TextBox();
		this.TBPosX = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this._CBEstructura = new System.Windows.Forms.ComboBox();
		this._CBEstructura.SelectedIndexChanged += new System.EventHandler(this.CBEstructura_SelectedIndexChanged);
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.PPrestacion = new System.Windows.Forms.Panel();
		this.Label7 = new System.Windows.Forms.Label();
		this._CHEnc = new System.Windows.Forms.CheckBox();
		this._CHEnc.CheckedChanged += new System.EventHandler(this.CHEnc_CheckedChanged);
		this.Label2 = new System.Windows.Forms.Label();
		this._TBNombre = new System.Windows.Forms.TextBox();
		this._TBNombre.TextChanged += new System.EventHandler(this.TBNombre_TextChanged);
		this._TBSigla = new System.Windows.Forms.TextBox();
		this._TBSigla.TextChanged += new System.EventHandler(this.TBSigla_TextChanged);
		this._CHHab = new System.Windows.Forms.CheckBox();
		this._CHHab.CheckedChanged += new System.EventHandler(this.CHHab_CheckedChanged);
		this._BBuscar = new System.Windows.Forms.Button();
		this._BBuscar.Click += new System.EventHandler(this.BBuscar_Click);
		this._CHInforme = new System.Windows.Forms.CheckBox();
		this._CHInforme.CheckedChanged += new System.EventHandler(this.CHInforme_CheckedChanged);
		this._TBInforme = new System.Windows.Forms.TextBox();
		this._TBInforme.TextChanged += new System.EventHandler(this.TBInforme_TextChanged);
		this.LInforme = new System.Windows.Forms.Label();
		this.LBCodPerTip = new System.Windows.Forms.Label();
		this._TBCodigo = new System.Windows.Forms.TextBox();
		this._TBCodigo.TextChanged += new System.EventHandler(this.TBCodigo_TextChanged);
		this._TBCodigo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBCodigo_KeyPress);
		this.CBCodigo = new System.Windows.Forms.ComboBox();
		this._LBExamenes = new System.Windows.Forms.ListBox();
		this._LBExamenes.LostFocus += new System.EventHandler(this.LBExamenes_LostFocus);
		this._LBExamenes.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBExamenes_KeyPress);
		this._LBExamenes.Click += new System.EventHandler(this.LBExamenes_Click);
		this._CHAbs = new System.Windows.Forms.CheckBox();
		this._CHAbs.CheckedChanged += new System.EventHandler(this.CHAbs_CheckedChanged);
		this._BRecodificar = new System.Windows.Forms.Button();
		this._BRecodificar.Click += new System.EventHandler(this.BRecodificar_Click);
		this._DGVReferencias = new System.Windows.Forms.DataGridView();
		this._DGVReferencias.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVReferencias_CellContentClick);
		this._DGVReferencias.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVReferrencias_CellEndEdit);
		this._DGVReferencias.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVReferencias_CellBeginEdit);
		this.PResultado = new System.Windows.Forms.Panel();
		this._BRutaI = new System.Windows.Forms.Button();
		this._BRutaI.Click += new System.EventHandler(this.BRutaI_Click);
		this.LPorc = new System.Windows.Forms.Label();
		this._CBDecimales = new System.Windows.Forms.ComboBox();
		this._CBDecimales.SelectedIndexChanged += new System.EventHandler(this.CBDecimales_SelectedIndexChanged);
		this.LDecimales = new System.Windows.Forms.Label();
		this.LPredefForm = new System.Windows.Forms.Label();
		this.LBForma = new System.Windows.Forms.Label();
		this._CBCars = new System.Windows.Forms.ComboBox();
		this._CBCars.SelectedIndexChanged += new System.EventHandler(this.CBCars_SelectedIndexChanged);
		this.LTamI = new System.Windows.Forms.Label();
		this.TBDecimales = new System.Windows.Forms.TextBox();
		this.CBLineas = new System.Windows.Forms.ComboBox();
		this._CBTamI = new System.Windows.Forms.ComboBox();
		this._CBTamI.SelectedIndexChanged += new System.EventHandler(this.CBTamI_SelectedIndexChanged);
		this.lPredet = new System.Windows.Forms.Label();
		this.LRutaI = new System.Windows.Forms.Label();
		this._CBFormato = new System.Windows.Forms.ComboBox();
		this._CBFormato.SelectedIndexChanged += new System.EventHandler(this.CBFormato_SelectedIndexChanged);
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this._TBRutaI = new System.Windows.Forms.TextBox();
		this._TBRutaI.TextChanged += new System.EventHandler(this.TBRutaI_TextChanged);
		this.LCars = new System.Windows.Forms.Label();
		this.LLineas = new System.Windows.Forms.Label();
		this._TBPredeterminado = new System.Windows.Forms.TextBox();
		this._TBPredeterminado.TextChanged += new System.EventHandler(this.TBPredeterminado_TextChanged);
		this._DGVPRedefinidos = new System.Windows.Forms.DataGridView();
		this._DGVPRedefinidos.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.DGVPredefinidos_CellEndEdit);
		this._DGVPRedefinidos.CellBeginEdit += new System.Windows.Forms.DataGridViewCellCancelEventHandler(this.DGVPRedefinidos_CellBeginEdit);
		this.LPropiedades = new System.Windows.Forms.Label();
		this.Panel3 = new System.Windows.Forms.Panel();
		this.Label51 = new System.Windows.Forms.Label();
		this.Label50 = new System.Windows.Forms.Label();
		this.Label49 = new System.Windows.Forms.Label();
		this.Label48 = new System.Windows.Forms.Label();
		this.Label47 = new System.Windows.Forms.Label();
		this.Label46 = new System.Windows.Forms.Label();
		this.Label45 = new System.Windows.Forms.Label();
		this.Label44 = new System.Windows.Forms.Label();
		this.Label43 = new System.Windows.Forms.Label();
		this.Label41 = new System.Windows.Forms.Label();
		this.Label40 = new System.Windows.Forms.Label();
		this.Label39 = new System.Windows.Forms.Label();
		this.Label38 = new System.Windows.Forms.Label();
		this.Label37 = new System.Windows.Forms.Label();
		this.Label36 = new System.Windows.Forms.Label();
		this.Label35 = new System.Windows.Forms.Label();
		this.Label34 = new System.Windows.Forms.Label();
		this.Label33 = new System.Windows.Forms.Label();
		this.Label32 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.Label30 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.Panel4 = new System.Windows.Forms.Panel();
		this._LBloque = new System.Windows.Forms.Label();
		this._LBloque.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LElementoBloqueEstructura_MouseDown);
		this._LElemento = new System.Windows.Forms.Label();
		this._LElemento.MouseDown += new System.Windows.Forms.MouseEventHandler(this.LElementoBloqueEstructura_MouseDown);
		this.Button9 = new System.Windows.Forms.Button();
		this.Button8 = new System.Windows.Forms.Button();
		this.Button7 = new System.Windows.Forms.Button();
		this.Button5 = new System.Windows.Forms.Button();
		this.Button6 = new System.Windows.Forms.Button();
		this.Button4 = new System.Windows.Forms.Button();
		this.Button3 = new System.Windows.Forms.Button();
		this.Button2 = new System.Windows.Forms.Button();
		this.Button1 = new System.Windows.Forms.Button();
		this.Label15 = new System.Windows.Forms.Label();
		this._BPegar = new System.Windows.Forms.Button();
		this._BPegar.Click += new System.EventHandler(this.BPegar_Click);
		this._BCopiar = new System.Windows.Forms.Button();
		this._BCopiar.Click += new System.EventHandler(this.BCopiar_Click);
		this._BQuitar = new System.Windows.Forms.Button();
		this._BQuitar.Click += new System.EventHandler(this.BQuitar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this.LExamen = new System.Windows.Forms.Label();
		this.PUnidad = new System.Windows.Forms.Panel();
		this.CHReplicarU = new System.Windows.Forms.CheckBox();
		this.CheckBox1 = new System.Windows.Forms.CheckBox();
		this._TBUnidad = new System.Windows.Forms.TextBox();
		this._TBUnidad.TextChanged += new System.EventHandler(this.TBUnidad_TextChanged);
		this.Label60 = new System.Windows.Forms.Label();
		this.PReferencia = new System.Windows.Forms.Panel();
		this._LBPeriodosD = new System.Windows.Forms.ListBox();
		this._LBPeriodosD.LostFocus += new System.EventHandler(this.LBPeriodosD_LostFocus);
		this._LBPeriodosD.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBPeriodosD_KeyPress);
		this._LBPeriodosD.Click += new System.EventHandler(this.LBPeriodosD_Click);
		this._LBSexos = new System.Windows.Forms.ListBox();
		this._LBSexos.LostFocus += new System.EventHandler(this.LBSexos_LostFocus);
		this._LBSexos.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBSexos_KeyPress);
		this._LBSexos.Click += new System.EventHandler(this.LBSexos_Click);
		this._LBPeriodosH = new System.Windows.Forms.ListBox();
		this._LBPeriodosH.LostFocus += new System.EventHandler(this.LBPeriodosH_LostFocus);
		this._LBPeriodosH.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LBPeriodosH_KeyPress);
		this._LBPeriodosH.Click += new System.EventHandler(this.LBPeriodosH_Click);
		this.Label42 = new System.Windows.Forms.Label();
		this.LCodigo = new System.Windows.Forms.Label();
		this.PMetodo = new System.Windows.Forms.Panel();
		this.CheckBox2 = new System.Windows.Forms.CheckBox();
		this.CheckBox3 = new System.Windows.Forms.CheckBox();
		this._TBMetodo = new System.Windows.Forms.TextBox();
		this._TBMetodo.TextChanged += new System.EventHandler(this.TBMetodo_TextChanged);
		this.Label8 = new System.Windows.Forms.Label();
		this.PTexto = new System.Windows.Forms.Panel();
		this.TabControl1 = new System.Windows.Forms.TabControl();
		this.TabPage1 = new System.Windows.Forms.TabPage();
		this._TBTitulo = new System.Windows.Forms.TextBox();
		this._TBTitulo.TextChanged += new System.EventHandler(this.TBTitulo_TextChanged);
		this.TabPage2 = new System.Windows.Forms.TabPage();
		this._TBSubTitulo = new System.Windows.Forms.TextBox();
		this._TBSubTitulo.TextChanged += new System.EventHandler(this.TBSubTitulo_TextChanged);
		this.TabPage3 = new System.Windows.Forms.TabPage();
		this._TBTexto = new System.Windows.Forms.TextBox();
		this._TBTexto.TextChanged += new System.EventHandler(this.TBTexto_TextChanged);
		this.TabPage4 = new System.Windows.Forms.TabPage();
		this._TBPie = new System.Windows.Forms.TextBox();
		this._TBPie.TextChanged += new System.EventHandler(this.TBPie_TextChanged);
		this.PBorde = new System.Windows.Forms.Panel();
		this._CBEstilo = new System.Windows.Forms.ComboBox();
		this._CBEstilo.SelectedIndexChanged += new System.EventHandler(this.CBEstilo_SelectedIndexChanged);
		this.Label56 = new System.Windows.Forms.Label();
		this.Label55 = new System.Windows.Forms.Label();
		this._TBAlto = new System.Windows.Forms.TextBox();
		this._TBAlto.TextChanged += new System.EventHandler(this.TBAlto_TextChanged);
		this._TBAlto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAlto_KeyPress);
		this.CheckBox6 = new System.Windows.Forms.CheckBox();
		this.CheckBox7 = new System.Windows.Forms.CheckBox();
		this._TBAncho = new System.Windows.Forms.TextBox();
		this._TBAncho.TextChanged += new System.EventHandler(this.TBAncho_TextChanged);
		this._TBAncho.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TBAncho_KeyPress);
		this.Label53 = new System.Windows.Forms.Label();
		this._BDesmarcar = new System.Windows.Forms.Button();
		this._BDesmarcar.Click += new System.EventHandler(this.BDesmarcar_Click);
		this.POpciones = new System.Windows.Forms.Panel();
		this._CHImprimibleB = new System.Windows.Forms.CheckBox();
		this._CHImprimibleB.CheckedChanged += new System.EventHandler(this.CHImprimibleB_CheckedChanged);
		this._CHValidableB = new System.Windows.Forms.CheckBox();
		this._CHValidableB.CheckedChanged += new System.EventHandler(this.CHValidableB_CheckedChanged);
		this._CHValidable0 = new System.Windows.Forms.CheckBox();
		this._CHValidable0.CheckedChanged += new System.EventHandler(this.CHValidable0_CheckedChanged);
		this.TCFormula = new System.Windows.Forms.TabControl();
		this.TabPage5 = new System.Windows.Forms.TabPage();
		this.TabPage6 = new System.Windows.Forms.TabPage();
		this.TabPage7 = new System.Windows.Forms.TabPage();
		this.TabPage8 = new System.Windows.Forms.TabPage();
		this._TBPrincipal = new System.Windows.Forms.TextBox();
		this._TBPrincipal.TextChanged += new System.EventHandler(this.TBPrincipal_TextChanged);
		this._TBSecundaria = new System.Windows.Forms.TextBox();
		this._TBSecundaria.TextChanged += new System.EventHandler(this.TBSecundaria_TextChanged);
		this._TBCondicion = new System.Windows.Forms.TextBox();
		this._TBCondicion.TextChanged += new System.EventHandler(this.TBCondicion_TextChanged);
		this.TabPage9 = new System.Windows.Forms.TabPage();
		this._TBEquivalencias = new System.Windows.Forms.TextBox();
		this._TBEquivalencias.TextChanged += new System.EventHandler(this.TBEquivalencias_TextChanged);
		this._CBDestino = new System.Windows.Forms.ComboBox();
		this._CBDestino.SelectedIndexChanged += new System.EventHandler(this.CBDestino_SelectedIndexChanged);
		this.Label57 = new System.Windows.Forms.Label();
		this._TBAlternativa = new System.Windows.Forms.TextBox();
		this._TBAlternativa.TextChanged += new System.EventHandler(this.TBAlternativa_TextChanged);
		this._Panel1.SuspendLayout();
		this.PDefinicion.SuspendLayout();
		this.PPrestacion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVReferencias).BeginInit();
		this.PResultado.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPRedefinidos).BeginInit();
		this.Panel3.SuspendLayout();
		this.Panel4.SuspendLayout();
		this.PUnidad.SuspendLayout();
		this.PReferencia.SuspendLayout();
		this.PMetodo.SuspendLayout();
		this.PTexto.SuspendLayout();
		this.TabControl1.SuspendLayout();
		this.TabPage1.SuspendLayout();
		this.TabPage2.SuspendLayout();
		this.TabPage3.SuspendLayout();
		this.TabPage4.SuspendLayout();
		this.PBorde.SuspendLayout();
		this.POpciones.SuspendLayout();
		this.TCFormula.SuspendLayout();
		this.TabPage5.SuspendLayout();
		this.TabPage6.SuspendLayout();
		this.TabPage7.SuspendLayout();
		this.TabPage8.SuspendLayout();
		this.TabPage9.SuspendLayout();
		this.SuspendLayout();
		this._Panel1.AllowDrop = true;
		this._Panel1.BackColor = System.Drawing.Color.Lavender;
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._Button060);
		this._Panel1.Controls.Add(this._Button059);
		this._Panel1.Controls.Add(this._Button058);
		this._Panel1.Controls.Add(this._Button057);
		this._Panel1.Controls.Add(this._Button056);
		this._Panel1.Controls.Add(this._Button055);
		this._Panel1.Controls.Add(this._Button054);
		this._Panel1.Controls.Add(this._Button053);
		this._Panel1.Controls.Add(this._Button052);
		this._Panel1.Controls.Add(this._Button051);
		this._Panel1.Controls.Add(this.PPagina);
		this._Panel1.Controls.Add(this._Button000);
		this._Panel1.Controls.Add(this._Button050);
		this._Panel1.Controls.Add(this._Button049);
		this._Panel1.Controls.Add(this._Button048);
		this._Panel1.Controls.Add(this._Button047);
		this._Panel1.Controls.Add(this._Button046);
		this._Panel1.Controls.Add(this._Button045);
		this._Panel1.Controls.Add(this._Button044);
		this._Panel1.Controls.Add(this._Button043);
		this._Panel1.Controls.Add(this._Button042);
		this._Panel1.Controls.Add(this._Button041);
		this._Panel1.Controls.Add(this._Button040);
		this._Panel1.Controls.Add(this._Button039);
		this._Panel1.Controls.Add(this._Button038);
		this._Panel1.Controls.Add(this._Button037);
		this._Panel1.Controls.Add(this._Button036);
		this._Panel1.Controls.Add(this._Button035);
		this._Panel1.Controls.Add(this._Button034);
		this._Panel1.Controls.Add(this._Button033);
		this._Panel1.Controls.Add(this._Button032);
		this._Panel1.Controls.Add(this._Button031);
		this._Panel1.Controls.Add(this._Button030);
		this._Panel1.Controls.Add(this._Button029);
		this._Panel1.Controls.Add(this._Button028);
		this._Panel1.Controls.Add(this._Button027);
		this._Panel1.Controls.Add(this._Button026);
		this._Panel1.Controls.Add(this._Button025);
		this._Panel1.Controls.Add(this._Button024);
		this._Panel1.Controls.Add(this._Button023);
		this._Panel1.Controls.Add(this._Button022);
		this._Panel1.Controls.Add(this._Button021);
		this._Panel1.Controls.Add(this._Button020);
		this._Panel1.Controls.Add(this._Button019);
		this._Panel1.Controls.Add(this._Button018);
		this._Panel1.Controls.Add(this._Button017);
		this._Panel1.Controls.Add(this._Button016);
		this._Panel1.Controls.Add(this._Button015);
		this._Panel1.Controls.Add(this._Button014);
		this._Panel1.Controls.Add(this._Button013);
		this._Panel1.Controls.Add(this._Button012);
		this._Panel1.Controls.Add(this._Button011);
		this._Panel1.Controls.Add(this._Button010);
		this._Panel1.Controls.Add(this._Button009);
		this._Panel1.Controls.Add(this._Button008);
		this._Panel1.Controls.Add(this._Button007);
		this._Panel1.Controls.Add(this._Button006);
		this._Panel1.Controls.Add(this._Button005);
		this._Panel1.Controls.Add(this._Button003);
		this._Panel1.Controls.Add(this._Button004);
		this._Panel1.Controls.Add(this._Button002);
		this._Panel1.Controls.Add(this._Button001);
		System.Windows.Forms.Panel panel = this._Panel1;
		System.Drawing.Point location = new System.Drawing.Point(25, 30);
		panel.Location = location;
		this._Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this._Panel1;
		System.Drawing.Size size = new System.Drawing.Size(621, 666);
		panel2.Size = size;
		this._Panel1.TabIndex = 5;
		this._Button060.BackColor = System.Drawing.SystemColors.Control;
		this._Button060.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button060.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button = this._Button060;
		location = new System.Drawing.Point(470, 180);
		button.Location = location;
		this._Button060.Name = "Button060";
		System.Windows.Forms.Button button2 = this._Button060;
		size = new System.Drawing.Size(62, 19);
		button2.Size = size;
		this._Button060.TabIndex = 65;
		this._Button060.Text = "Elemento 50";
		this._Button060.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button060.UseVisualStyleBackColor = false;
		this._Button060.Visible = false;
		this._Button059.BackColor = System.Drawing.SystemColors.Control;
		this._Button059.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button059.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button3 = this._Button059;
		location = new System.Drawing.Point(470, 162);
		button3.Location = location;
		this._Button059.Name = "Button059";
		System.Windows.Forms.Button button4 = this._Button059;
		size = new System.Drawing.Size(62, 19);
		button4.Size = size;
		this._Button059.TabIndex = 64;
		this._Button059.Text = "Elemento 50";
		this._Button059.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button059.UseVisualStyleBackColor = false;
		this._Button059.Visible = false;
		this._Button058.BackColor = System.Drawing.SystemColors.Control;
		this._Button058.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button058.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button5 = this._Button058;
		location = new System.Drawing.Point(470, 144);
		button5.Location = location;
		this._Button058.Name = "Button058";
		System.Windows.Forms.Button button6 = this._Button058;
		size = new System.Drawing.Size(62, 19);
		button6.Size = size;
		this._Button058.TabIndex = 63;
		this._Button058.Text = "Elemento 50";
		this._Button058.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button058.UseVisualStyleBackColor = false;
		this._Button058.Visible = false;
		this._Button057.BackColor = System.Drawing.SystemColors.Control;
		this._Button057.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button057.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button7 = this._Button057;
		location = new System.Drawing.Point(470, 126);
		button7.Location = location;
		this._Button057.Name = "Button057";
		System.Windows.Forms.Button button8 = this._Button057;
		size = new System.Drawing.Size(62, 19);
		button8.Size = size;
		this._Button057.TabIndex = 62;
		this._Button057.Text = "Elemento 50";
		this._Button057.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button057.UseVisualStyleBackColor = false;
		this._Button057.Visible = false;
		this._Button056.BackColor = System.Drawing.SystemColors.Control;
		this._Button056.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button056.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button9 = this._Button056;
		location = new System.Drawing.Point(470, 108);
		button9.Location = location;
		this._Button056.Name = "Button056";
		System.Windows.Forms.Button button10 = this._Button056;
		size = new System.Drawing.Size(62, 19);
		button10.Size = size;
		this._Button056.TabIndex = 61;
		this._Button056.Text = "Elemento 50";
		this._Button056.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button056.UseVisualStyleBackColor = false;
		this._Button056.Visible = false;
		this._Button055.BackColor = System.Drawing.SystemColors.Control;
		this._Button055.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button055.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button11 = this._Button055;
		location = new System.Drawing.Point(470, 90);
		button11.Location = location;
		this._Button055.Name = "Button055";
		System.Windows.Forms.Button button12 = this._Button055;
		size = new System.Drawing.Size(62, 19);
		button12.Size = size;
		this._Button055.TabIndex = 60;
		this._Button055.Text = "Elemento 50";
		this._Button055.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button055.UseVisualStyleBackColor = false;
		this._Button055.Visible = false;
		this._Button054.BackColor = System.Drawing.SystemColors.Control;
		this._Button054.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button054.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button13 = this._Button054;
		location = new System.Drawing.Point(470, 72);
		button13.Location = location;
		this._Button054.Name = "Button054";
		System.Windows.Forms.Button button14 = this._Button054;
		size = new System.Drawing.Size(62, 19);
		button14.Size = size;
		this._Button054.TabIndex = 59;
		this._Button054.Text = "Elemento 50";
		this._Button054.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button054.UseVisualStyleBackColor = false;
		this._Button054.Visible = false;
		this._Button053.BackColor = System.Drawing.SystemColors.Control;
		this._Button053.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button053.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button15 = this._Button053;
		location = new System.Drawing.Point(470, 54);
		button15.Location = location;
		this._Button053.Name = "Button053";
		System.Windows.Forms.Button button16 = this._Button053;
		size = new System.Drawing.Size(62, 19);
		button16.Size = size;
		this._Button053.TabIndex = 58;
		this._Button053.Text = "Elemento 50";
		this._Button053.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button053.UseVisualStyleBackColor = false;
		this._Button053.Visible = false;
		this._Button052.BackColor = System.Drawing.SystemColors.Control;
		this._Button052.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button052.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button17 = this._Button052;
		location = new System.Drawing.Point(470, 36);
		button17.Location = location;
		this._Button052.Name = "Button052";
		System.Windows.Forms.Button button18 = this._Button052;
		size = new System.Drawing.Size(62, 19);
		button18.Size = size;
		this._Button052.TabIndex = 57;
		this._Button052.Text = "Elemento 50";
		this._Button052.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button052.UseVisualStyleBackColor = false;
		this._Button052.Visible = false;
		this._Button051.BackColor = System.Drawing.SystemColors.Control;
		this._Button051.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button051.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button19 = this._Button051;
		location = new System.Drawing.Point(470, 18);
		button19.Location = location;
		this._Button051.Name = "Button051";
		System.Windows.Forms.Button button20 = this._Button051;
		size = new System.Drawing.Size(62, 19);
		button20.Size = size;
		this._Button051.TabIndex = 56;
		this._Button051.Text = "Elemento 50";
		this._Button051.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button051.UseVisualStyleBackColor = false;
		this._Button051.Visible = false;
		this.PPagina.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Panel pPagina = this.PPagina;
		location = new System.Drawing.Point(309, -1);
		pPagina.Location = location;
		this.PPagina.Name = "PPagina";
		System.Windows.Forms.Panel pPagina2 = this.PPagina;
		size = new System.Drawing.Size(1, 666);
		pPagina2.Size = size;
		this.PPagina.TabIndex = 55;
		this.PPagina.Visible = false;
		this._Button000.BackColor = System.Drawing.SystemColors.Control;
		this._Button000.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button000.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button21 = this._Button000;
		location = new System.Drawing.Point(-1, 0);
		button21.Location = location;
		this._Button000.Name = "Button000";
		System.Windows.Forms.Button button22 = this._Button000;
		size = new System.Drawing.Size(67, 19);
		button22.Size = size;
		this._Button000.TabIndex = 54;
		this._Button000.Text = "Bloque";
		this._Button000.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._Button000.UseVisualStyleBackColor = false;
		this._Button000.Visible = false;
		this._Button050.BackColor = System.Drawing.SystemColors.Control;
		this._Button050.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button050.ForeColor = System.Drawing.SystemColors.ControlText;
		System.Windows.Forms.Button button23 = this._Button050;
		location = new System.Drawing.Point(468, 0);
		button23.Location = location;
		this._Button050.Name = "Button050";
		System.Windows.Forms.Button button24 = this._Button050;
		size = new System.Drawing.Size(62, 19);
		button24.Size = size;
		this._Button050.TabIndex = 53;
		this._Button050.Text = "Elemento 50";
		this._Button050.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button050.UseVisualStyleBackColor = false;
		this._Button050.Visible = false;
		this._Button049.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button25 = this._Button049;
		location = new System.Drawing.Point(467, 0);
		button25.Location = location;
		this._Button049.Name = "Button049";
		System.Windows.Forms.Button button26 = this._Button049;
		size = new System.Drawing.Size(62, 19);
		button26.Size = size;
		this._Button049.TabIndex = 52;
		this._Button049.Text = "Elemento 49";
		this._Button049.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button049.UseVisualStyleBackColor = true;
		this._Button049.Visible = false;
		this._Button048.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button27 = this._Button048;
		location = new System.Drawing.Point(469, 0);
		button27.Location = location;
		this._Button048.Name = "Button048";
		System.Windows.Forms.Button button28 = this._Button048;
		size = new System.Drawing.Size(62, 19);
		button28.Size = size;
		this._Button048.TabIndex = 51;
		this._Button048.Text = "Elemento 48";
		this._Button048.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button048.UseVisualStyleBackColor = true;
		this._Button048.Visible = false;
		this._Button047.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button29 = this._Button047;
		location = new System.Drawing.Point(469, 0);
		button29.Location = location;
		this._Button047.Name = "Button047";
		System.Windows.Forms.Button button30 = this._Button047;
		size = new System.Drawing.Size(62, 19);
		button30.Size = size;
		this._Button047.TabIndex = 50;
		this._Button047.Text = "Elemento 47";
		this._Button047.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button047.UseVisualStyleBackColor = true;
		this._Button047.Visible = false;
		this._Button046.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button31 = this._Button046;
		location = new System.Drawing.Point(468, -1);
		button31.Location = location;
		this._Button046.Name = "Button046";
		System.Windows.Forms.Button button32 = this._Button046;
		size = new System.Drawing.Size(62, 19);
		button32.Size = size;
		this._Button046.TabIndex = 49;
		this._Button046.Text = "Elemento 46";
		this._Button046.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button046.UseVisualStyleBackColor = true;
		this._Button046.Visible = false;
		this._Button045.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button33 = this._Button045;
		location = new System.Drawing.Point(468, -1);
		button33.Location = location;
		this._Button045.Name = "Button045";
		System.Windows.Forms.Button button34 = this._Button045;
		size = new System.Drawing.Size(62, 19);
		button34.Size = size;
		this._Button045.TabIndex = 48;
		this._Button045.Text = "Elemento 45";
		this._Button045.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button045.UseVisualStyleBackColor = true;
		this._Button045.Visible = false;
		this._Button044.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button35 = this._Button044;
		location = new System.Drawing.Point(469, 0);
		button35.Location = location;
		this._Button044.Name = "Button044";
		System.Windows.Forms.Button button36 = this._Button044;
		size = new System.Drawing.Size(62, 19);
		button36.Size = size;
		this._Button044.TabIndex = 47;
		this._Button044.Text = "Elemento 44";
		this._Button044.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button044.UseVisualStyleBackColor = true;
		this._Button044.Visible = false;
		this._Button043.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button37 = this._Button043;
		location = new System.Drawing.Point(469, -1);
		button37.Location = location;
		this._Button043.Name = "Button043";
		System.Windows.Forms.Button button38 = this._Button043;
		size = new System.Drawing.Size(62, 19);
		button38.Size = size;
		this._Button043.TabIndex = 46;
		this._Button043.Text = "Elemento 43";
		this._Button043.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button043.UseVisualStyleBackColor = true;
		this._Button043.Visible = false;
		this._Button042.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button39 = this._Button042;
		location = new System.Drawing.Point(469, 0);
		button39.Location = location;
		this._Button042.Name = "Button042";
		System.Windows.Forms.Button button40 = this._Button042;
		size = new System.Drawing.Size(62, 19);
		button40.Size = size;
		this._Button042.TabIndex = 45;
		this._Button042.Text = "Elemento 42";
		this._Button042.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button042.UseVisualStyleBackColor = true;
		this._Button042.Visible = false;
		this._Button041.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button41 = this._Button041;
		location = new System.Drawing.Point(468, 0);
		button41.Location = location;
		this._Button041.Name = "Button041";
		System.Windows.Forms.Button button42 = this._Button041;
		size = new System.Drawing.Size(62, 19);
		button42.Size = size;
		this._Button041.TabIndex = 44;
		this._Button041.Text = "Elemento 41";
		this._Button041.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button041.UseVisualStyleBackColor = true;
		this._Button041.Visible = false;
		this._Button040.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button43 = this._Button040;
		location = new System.Drawing.Point(469, 0);
		button43.Location = location;
		this._Button040.Name = "Button040";
		System.Windows.Forms.Button button44 = this._Button040;
		size = new System.Drawing.Size(62, 19);
		button44.Size = size;
		this._Button040.TabIndex = 43;
		this._Button040.Text = "Elemento 40";
		this._Button040.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button040.UseVisualStyleBackColor = true;
		this._Button040.Visible = false;
		this._Button039.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button45 = this._Button039;
		location = new System.Drawing.Point(469, -1);
		button45.Location = location;
		this._Button039.Name = "Button039";
		System.Windows.Forms.Button button46 = this._Button039;
		size = new System.Drawing.Size(62, 19);
		button46.Size = size;
		this._Button039.TabIndex = 42;
		this._Button039.Text = "Elemento 39";
		this._Button039.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button039.UseVisualStyleBackColor = true;
		this._Button039.Visible = false;
		this._Button038.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button47 = this._Button038;
		location = new System.Drawing.Point(469, 0);
		button47.Location = location;
		this._Button038.Name = "Button038";
		System.Windows.Forms.Button button48 = this._Button038;
		size = new System.Drawing.Size(62, 19);
		button48.Size = size;
		this._Button038.TabIndex = 41;
		this._Button038.Text = "Elemento 38";
		this._Button038.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button038.UseVisualStyleBackColor = true;
		this._Button038.Visible = false;
		this._Button037.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button49 = this._Button037;
		location = new System.Drawing.Point(469, -1);
		button49.Location = location;
		this._Button037.Name = "Button037";
		System.Windows.Forms.Button button50 = this._Button037;
		size = new System.Drawing.Size(62, 19);
		button50.Size = size;
		this._Button037.TabIndex = 40;
		this._Button037.Text = "Elemento 37";
		this._Button037.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button037.UseVisualStyleBackColor = true;
		this._Button037.Visible = false;
		this._Button036.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button51 = this._Button036;
		location = new System.Drawing.Point(469, -1);
		button51.Location = location;
		this._Button036.Name = "Button036";
		System.Windows.Forms.Button button52 = this._Button036;
		size = new System.Drawing.Size(62, 19);
		button52.Size = size;
		this._Button036.TabIndex = 39;
		this._Button036.Text = "Elemento 36";
		this._Button036.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button036.UseVisualStyleBackColor = true;
		this._Button036.Visible = false;
		this._Button035.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button53 = this._Button035;
		location = new System.Drawing.Point(469, 0);
		button53.Location = location;
		this._Button035.Name = "Button035";
		System.Windows.Forms.Button button54 = this._Button035;
		size = new System.Drawing.Size(62, 19);
		button54.Size = size;
		this._Button035.TabIndex = 38;
		this._Button035.Text = "Elemento 35";
		this._Button035.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button035.UseVisualStyleBackColor = true;
		this._Button035.Visible = false;
		this._Button034.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button55 = this._Button034;
		location = new System.Drawing.Point(469, 0);
		button55.Location = location;
		this._Button034.Name = "Button034";
		System.Windows.Forms.Button button56 = this._Button034;
		size = new System.Drawing.Size(62, 19);
		button56.Size = size;
		this._Button034.TabIndex = 37;
		this._Button034.Text = "Elemento 34";
		this._Button034.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button034.UseVisualStyleBackColor = true;
		this._Button034.Visible = false;
		this._Button033.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button57 = this._Button033;
		location = new System.Drawing.Point(469, 0);
		button57.Location = location;
		this._Button033.Name = "Button033";
		System.Windows.Forms.Button button58 = this._Button033;
		size = new System.Drawing.Size(62, 19);
		button58.Size = size;
		this._Button033.TabIndex = 36;
		this._Button033.Text = "Elemento 33";
		this._Button033.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button033.UseVisualStyleBackColor = true;
		this._Button033.Visible = false;
		this._Button032.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button59 = this._Button032;
		location = new System.Drawing.Point(469, 0);
		button59.Location = location;
		this._Button032.Name = "Button032";
		System.Windows.Forms.Button button60 = this._Button032;
		size = new System.Drawing.Size(62, 19);
		button60.Size = size;
		this._Button032.TabIndex = 35;
		this._Button032.Text = "Elemento 32";
		this._Button032.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button032.UseVisualStyleBackColor = true;
		this._Button032.Visible = false;
		this._Button031.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button61 = this._Button031;
		location = new System.Drawing.Point(470, -1);
		button61.Location = location;
		this._Button031.Name = "Button031";
		System.Windows.Forms.Button button62 = this._Button031;
		size = new System.Drawing.Size(62, 19);
		button62.Size = size;
		this._Button031.TabIndex = 34;
		this._Button031.Text = "Elemento 31";
		this._Button031.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button031.UseVisualStyleBackColor = true;
		this._Button031.Visible = false;
		this._Button030.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button63 = this._Button030;
		location = new System.Drawing.Point(469, 0);
		button63.Location = location;
		this._Button030.Name = "Button030";
		System.Windows.Forms.Button button64 = this._Button030;
		size = new System.Drawing.Size(62, 19);
		button64.Size = size;
		this._Button030.TabIndex = 33;
		this._Button030.Text = "Elemento 30";
		this._Button030.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button030.UseVisualStyleBackColor = true;
		this._Button030.Visible = false;
		this._Button029.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button65 = this._Button029;
		location = new System.Drawing.Point(469, 0);
		button65.Location = location;
		this._Button029.Name = "Button029";
		System.Windows.Forms.Button button66 = this._Button029;
		size = new System.Drawing.Size(62, 19);
		button66.Size = size;
		this._Button029.TabIndex = 32;
		this._Button029.Text = "Elemento 29";
		this._Button029.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button029.UseVisualStyleBackColor = true;
		this._Button029.Visible = false;
		this._Button028.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button67 = this._Button028;
		location = new System.Drawing.Point(470, 0);
		button67.Location = location;
		this._Button028.Name = "Button028";
		System.Windows.Forms.Button button68 = this._Button028;
		size = new System.Drawing.Size(62, 19);
		button68.Size = size;
		this._Button028.TabIndex = 31;
		this._Button028.Text = "Elemento 28";
		this._Button028.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button028.UseVisualStyleBackColor = true;
		this._Button028.Visible = false;
		this._Button027.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button69 = this._Button027;
		location = new System.Drawing.Point(470, 0);
		button69.Location = location;
		this._Button027.Name = "Button027";
		System.Windows.Forms.Button button70 = this._Button027;
		size = new System.Drawing.Size(62, 19);
		button70.Size = size;
		this._Button027.TabIndex = 30;
		this._Button027.Text = "Elemento 27";
		this._Button027.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button027.UseVisualStyleBackColor = true;
		this._Button027.Visible = false;
		this._Button026.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button71 = this._Button026;
		location = new System.Drawing.Point(469, -1);
		button71.Location = location;
		this._Button026.Name = "Button026";
		System.Windows.Forms.Button button72 = this._Button026;
		size = new System.Drawing.Size(62, 19);
		button72.Size = size;
		this._Button026.TabIndex = 29;
		this._Button026.Text = "Elemento 26";
		this._Button026.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button026.UseVisualStyleBackColor = true;
		this._Button026.Visible = false;
		this._Button025.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button73 = this._Button025;
		location = new System.Drawing.Point(470, -1);
		button73.Location = location;
		this._Button025.Name = "Button025";
		System.Windows.Forms.Button button74 = this._Button025;
		size = new System.Drawing.Size(62, 19);
		button74.Size = size;
		this._Button025.TabIndex = 28;
		this._Button025.Text = "Elemento 25";
		this._Button025.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button025.UseVisualStyleBackColor = true;
		this._Button025.Visible = false;
		this._Button024.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button75 = this._Button024;
		location = new System.Drawing.Point(470, 0);
		button75.Location = location;
		this._Button024.Name = "Button024";
		System.Windows.Forms.Button button76 = this._Button024;
		size = new System.Drawing.Size(62, 19);
		button76.Size = size;
		this._Button024.TabIndex = 27;
		this._Button024.Text = "Elemento 24";
		this._Button024.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button024.UseVisualStyleBackColor = true;
		this._Button024.Visible = false;
		this._Button023.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button77 = this._Button023;
		location = new System.Drawing.Point(470, 0);
		button77.Location = location;
		this._Button023.Name = "Button023";
		System.Windows.Forms.Button button78 = this._Button023;
		size = new System.Drawing.Size(62, 19);
		button78.Size = size;
		this._Button023.TabIndex = 26;
		this._Button023.Text = "Elemento 23";
		this._Button023.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button023.UseVisualStyleBackColor = true;
		this._Button023.Visible = false;
		this._Button022.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button79 = this._Button022;
		location = new System.Drawing.Point(470, 0);
		button79.Location = location;
		this._Button022.Name = "Button022";
		System.Windows.Forms.Button button80 = this._Button022;
		size = new System.Drawing.Size(62, 19);
		button80.Size = size;
		this._Button022.TabIndex = 25;
		this._Button022.Text = "Elemento 22";
		this._Button022.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button022.UseVisualStyleBackColor = true;
		this._Button022.Visible = false;
		this._Button021.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button81 = this._Button021;
		location = new System.Drawing.Point(470, 0);
		button81.Location = location;
		this._Button021.Name = "Button021";
		System.Windows.Forms.Button button82 = this._Button021;
		size = new System.Drawing.Size(62, 19);
		button82.Size = size;
		this._Button021.TabIndex = 24;
		this._Button021.Text = "Elemento 21";
		this._Button021.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button021.UseVisualStyleBackColor = true;
		this._Button021.Visible = false;
		this._Button020.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button83 = this._Button020;
		location = new System.Drawing.Point(469, -1);
		button83.Location = location;
		this._Button020.Name = "Button020";
		System.Windows.Forms.Button button84 = this._Button020;
		size = new System.Drawing.Size(62, 19);
		button84.Size = size;
		this._Button020.TabIndex = 23;
		this._Button020.Text = "Elemento 20";
		this._Button020.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button020.UseVisualStyleBackColor = true;
		this._Button020.Visible = false;
		this._Button019.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button85 = this._Button019;
		location = new System.Drawing.Point(470, -1);
		button85.Location = location;
		this._Button019.Name = "Button019";
		System.Windows.Forms.Button button86 = this._Button019;
		size = new System.Drawing.Size(62, 19);
		button86.Size = size;
		this._Button019.TabIndex = 22;
		this._Button019.Text = "Elemento 19";
		this._Button019.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button019.UseVisualStyleBackColor = true;
		this._Button019.Visible = false;
		this._Button018.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button87 = this._Button018;
		location = new System.Drawing.Point(470, -1);
		button87.Location = location;
		this._Button018.Name = "Button018";
		System.Windows.Forms.Button button88 = this._Button018;
		size = new System.Drawing.Size(62, 19);
		button88.Size = size;
		this._Button018.TabIndex = 21;
		this._Button018.Text = "Elemento 18";
		this._Button018.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button018.UseVisualStyleBackColor = true;
		this._Button018.Visible = false;
		this._Button017.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button89 = this._Button017;
		location = new System.Drawing.Point(469, -1);
		button89.Location = location;
		this._Button017.Name = "Button017";
		System.Windows.Forms.Button button90 = this._Button017;
		size = new System.Drawing.Size(62, 19);
		button90.Size = size;
		this._Button017.TabIndex = 20;
		this._Button017.Text = "Elemento 17";
		this._Button017.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button017.UseVisualStyleBackColor = true;
		this._Button017.Visible = false;
		this._Button016.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button91 = this._Button016;
		location = new System.Drawing.Point(469, 0);
		button91.Location = location;
		this._Button016.Name = "Button016";
		System.Windows.Forms.Button button92 = this._Button016;
		size = new System.Drawing.Size(62, 19);
		button92.Size = size;
		this._Button016.TabIndex = 19;
		this._Button016.Text = "Elemento 16";
		this._Button016.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button016.UseVisualStyleBackColor = true;
		this._Button016.Visible = false;
		this._Button015.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button93 = this._Button015;
		location = new System.Drawing.Point(469, -1);
		button93.Location = location;
		this._Button015.Name = "Button015";
		System.Windows.Forms.Button button94 = this._Button015;
		size = new System.Drawing.Size(62, 19);
		button94.Size = size;
		this._Button015.TabIndex = 18;
		this._Button015.Text = "Elemento 15";
		this._Button015.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button015.UseVisualStyleBackColor = true;
		this._Button015.Visible = false;
		this._Button014.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button95 = this._Button014;
		location = new System.Drawing.Point(470, -1);
		button95.Location = location;
		this._Button014.Name = "Button014";
		System.Windows.Forms.Button button96 = this._Button014;
		size = new System.Drawing.Size(62, 19);
		button96.Size = size;
		this._Button014.TabIndex = 17;
		this._Button014.Text = "Elemento 14";
		this._Button014.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button014.UseVisualStyleBackColor = true;
		this._Button014.Visible = false;
		this._Button013.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button97 = this._Button013;
		location = new System.Drawing.Point(469, -1);
		button97.Location = location;
		this._Button013.Name = "Button013";
		System.Windows.Forms.Button button98 = this._Button013;
		size = new System.Drawing.Size(62, 19);
		button98.Size = size;
		this._Button013.TabIndex = 16;
		this._Button013.Text = "Elemento 13";
		this._Button013.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button013.UseVisualStyleBackColor = true;
		this._Button013.Visible = false;
		this._Button012.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button99 = this._Button012;
		location = new System.Drawing.Point(470, -1);
		button99.Location = location;
		this._Button012.Name = "Button012";
		System.Windows.Forms.Button button100 = this._Button012;
		size = new System.Drawing.Size(62, 19);
		button100.Size = size;
		this._Button012.TabIndex = 15;
		this._Button012.Text = "Elemento 12";
		this._Button012.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button012.UseVisualStyleBackColor = true;
		this._Button012.Visible = false;
		this._Button011.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button101 = this._Button011;
		location = new System.Drawing.Point(469, 0);
		button101.Location = location;
		this._Button011.Name = "Button011";
		System.Windows.Forms.Button button102 = this._Button011;
		size = new System.Drawing.Size(62, 19);
		button102.Size = size;
		this._Button011.TabIndex = 14;
		this._Button011.Text = "Elemento 11";
		this._Button011.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button011.UseVisualStyleBackColor = true;
		this._Button011.Visible = false;
		this._Button010.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button103 = this._Button010;
		location = new System.Drawing.Point(470, 0);
		button103.Location = location;
		this._Button010.Name = "Button010";
		System.Windows.Forms.Button button104 = this._Button010;
		size = new System.Drawing.Size(62, 19);
		button104.Size = size;
		this._Button010.TabIndex = 13;
		this._Button010.Text = "Elemento 10";
		this._Button010.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button010.UseVisualStyleBackColor = true;
		this._Button010.Visible = false;
		this._Button009.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button105 = this._Button009;
		location = new System.Drawing.Point(469, -1);
		button105.Location = location;
		this._Button009.Name = "Button009";
		System.Windows.Forms.Button button106 = this._Button009;
		size = new System.Drawing.Size(62, 19);
		button106.Size = size;
		this._Button009.TabIndex = 12;
		this._Button009.Text = "Elemento 9";
		this._Button009.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button009.UseVisualStyleBackColor = true;
		this._Button009.Visible = false;
		this._Button008.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button107 = this._Button008;
		location = new System.Drawing.Point(470, 0);
		button107.Location = location;
		this._Button008.Name = "Button008";
		System.Windows.Forms.Button button108 = this._Button008;
		size = new System.Drawing.Size(62, 19);
		button108.Size = size;
		this._Button008.TabIndex = 11;
		this._Button008.Text = "Elemento 8";
		this._Button008.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button008.UseVisualStyleBackColor = true;
		this._Button008.Visible = false;
		this._Button007.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button109 = this._Button007;
		location = new System.Drawing.Point(469, -1);
		button109.Location = location;
		this._Button007.Name = "Button007";
		System.Windows.Forms.Button button110 = this._Button007;
		size = new System.Drawing.Size(62, 19);
		button110.Size = size;
		this._Button007.TabIndex = 10;
		this._Button007.Text = "Elemento 7";
		this._Button007.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button007.UseVisualStyleBackColor = true;
		this._Button007.Visible = false;
		this._Button006.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button111 = this._Button006;
		location = new System.Drawing.Point(470, -1);
		button111.Location = location;
		this._Button006.Name = "Button006";
		System.Windows.Forms.Button button112 = this._Button006;
		size = new System.Drawing.Size(62, 19);
		button112.Size = size;
		this._Button006.TabIndex = 9;
		this._Button006.Text = "Elemento 6";
		this._Button006.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button006.UseVisualStyleBackColor = true;
		this._Button006.Visible = false;
		this._Button005.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button113 = this._Button005;
		location = new System.Drawing.Point(470, -1);
		button113.Location = location;
		this._Button005.Name = "Button005";
		System.Windows.Forms.Button button114 = this._Button005;
		size = new System.Drawing.Size(62, 19);
		button114.Size = size;
		this._Button005.TabIndex = 8;
		this._Button005.Text = "Elemento 5";
		this._Button005.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button005.UseVisualStyleBackColor = true;
		this._Button005.Visible = false;
		this._Button003.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button115 = this._Button003;
		location = new System.Drawing.Point(470, 0);
		button115.Location = location;
		this._Button003.Name = "Button003";
		System.Windows.Forms.Button button116 = this._Button003;
		size = new System.Drawing.Size(62, 19);
		button116.Size = size;
		this._Button003.TabIndex = 7;
		this._Button003.Text = "Elemento 3";
		this._Button003.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button003.UseVisualStyleBackColor = true;
		this._Button003.Visible = false;
		this._Button004.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button117 = this._Button004;
		location = new System.Drawing.Point(470, 0);
		button117.Location = location;
		this._Button004.Name = "Button004";
		System.Windows.Forms.Button button118 = this._Button004;
		size = new System.Drawing.Size(62, 19);
		button118.Size = size;
		this._Button004.TabIndex = 7;
		this._Button004.Text = "Elemento 4";
		this._Button004.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button004.UseVisualStyleBackColor = true;
		this._Button004.Visible = false;
		this._Button002.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button002.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button119 = this._Button002;
		location = new System.Drawing.Point(477, 0);
		button119.Location = location;
		this._Button002.Name = "Button002";
		System.Windows.Forms.Button button120 = this._Button002;
		size = new System.Drawing.Size(62, 19);
		button120.Size = size;
		this._Button002.TabIndex = 6;
		this._Button002.Text = "Elemento 2";
		this._Button002.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button002.UseVisualStyleBackColor = true;
		this._Button002.Visible = false;
		this._Button001.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button001.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button121 = this._Button001;
		location = new System.Drawing.Point(476, 0);
		button121.Location = location;
		this._Button001.Name = "Button001";
		System.Windows.Forms.Button button122 = this._Button001;
		size = new System.Drawing.Size(62, 19);
		button122.Size = size;
		this._Button001.TabIndex = 5;
		this._Button001.Text = "Elemento 1";
		this._Button001.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button001.UseVisualStyleBackColor = true;
		this._Button001.Visible = false;
		this._BAgElemento.BackColor = System.Drawing.Color.GhostWhite;
		this._BAgElemento.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bAgElemento = this._BAgElemento;
		location = new System.Drawing.Point(653, 674);
		bAgElemento.Location = location;
		this._BAgElemento.Name = "BAgElemento";
		System.Windows.Forms.Button bAgElemento2 = this._BAgElemento;
		size = new System.Drawing.Size(68, 22);
		bAgElemento2.Size = size;
		this._BAgElemento.TabIndex = 6;
		this._BAgElemento.Text = "Agregar";
		this._BAgElemento.UseVisualStyleBackColor = false;
		this.PDefinicion.BackColor = System.Drawing.Color.Transparent;
		this.PDefinicion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PDefinicion.Controls.Add(this.Label25);
		this.PDefinicion.Controls.Add(this.Label4);
		this.PDefinicion.Controls.Add(this.Label1);
		this.PDefinicion.Controls.Add(this.TBPosY);
		this.PDefinicion.Controls.Add(this.TBPosX);
		this.PDefinicion.Controls.Add(this.Label6);
		this.PDefinicion.Controls.Add(this._CBEstructura);
		this.PDefinicion.Controls.Add(this.TextBox3);
		System.Windows.Forms.Panel pDefinicion = this.PDefinicion;
		location = new System.Drawing.Point(653, 30);
		pDefinicion.Location = location;
		this.PDefinicion.Name = "PDefinicion";
		System.Windows.Forms.Panel pDefinicion2 = this.PDefinicion;
		size = new System.Drawing.Size(350, 53);
		pDefinicion2.Size = size;
		this.PDefinicion.TabIndex = 7;
		this.PDefinicion.Visible = false;
		this.Label25.AutoSize = true;
		this.Label25.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label25;
		location = new System.Drawing.Point(12, 4);
		label.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label2 = this.Label25;
		size = new System.Drawing.Size(65, 13);
		label2.Size = size;
		this.Label25.TabIndex = 89;
		this.Label25.Text = "Estructura";
		this.Label4.AutoSize = true;
		System.Windows.Forms.Label label3 = this.Label4;
		location = new System.Drawing.Point(144, 27);
		label3.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label4 = this.Label4;
		size = new System.Drawing.Size(14, 13);
		label4.Size = size;
		this.Label4.TabIndex = 77;
		this.Label4.Text = "Y";
		this.Label1.AutoSize = true;
		System.Windows.Forms.Label label5 = this.Label1;
		location = new System.Drawing.Point(77, 27);
		label5.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label6 = this.Label1;
		size = new System.Drawing.Size(14, 13);
		label6.Size = size;
		this.Label1.TabIndex = 76;
		this.Label1.Text = "X";
		this.TBPosY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosY.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosY = this.TBPosY;
		location = new System.Drawing.Point(159, 27);
		tBPosY.Location = location;
		this.TBPosY.MaxLength = 2;
		this.TBPosY.Name = "TBPosY";
		this.TBPosY.ReadOnly = true;
		System.Windows.Forms.TextBox tBPosY2 = this.TBPosY;
		size = new System.Drawing.Size(42, 21);
		tBPosY2.Size = size;
		this.TBPosY.TabIndex = 75;
		this.TBPosY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBPosX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosX.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosX = this.TBPosX;
		location = new System.Drawing.Point(93, 27);
		tBPosX.Location = location;
		this.TBPosX.MaxLength = 2;
		this.TBPosX.Name = "TBPosX";
		this.TBPosX.ReadOnly = true;
		System.Windows.Forms.TextBox tBPosX2 = this.TBPosX;
		size = new System.Drawing.Size(42, 21);
		tBPosX2.Size = size;
		this.TBPosX.TabIndex = 74;
		this.TBPosX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label6.AutoSize = true;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label7 = this.Label6;
		location = new System.Drawing.Point(12, 27);
		label7.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label8 = this.Label6;
		size = new System.Drawing.Size(53, 13);
		label8.Size = size;
		this.Label6.TabIndex = 71;
		this.Label6.Text = "Posición";
		this._CBEstructura.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEstructura.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEstructura.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBEstructura = this._CBEstructura;
		location = new System.Drawing.Point(94, 4);
		cBEstructura.Location = location;
		this._CBEstructura.Name = "CBEstructura";
		System.Windows.Forms.ComboBox cBEstructura2 = this._CBEstructura;
		size = new System.Drawing.Size(242, 21);
		cBEstructura2.Size = size;
		this._CBEstructura.TabIndex = 90;
		this.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.TextBox3;
		location = new System.Drawing.Point(93, 4);
		textBox.Location = location;
		this.TextBox3.MaxLength = 2;
		this.TextBox3.Name = "TextBox3";
		this.TextBox3.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.TextBox3;
		size = new System.Drawing.Size(244, 21);
		textBox2.Size = size;
		this.TextBox3.TabIndex = 91;
		this.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.PPrestacion.BackColor = System.Drawing.Color.Transparent;
		this.PPrestacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PPrestacion.Controls.Add(this.Label7);
		this.PPrestacion.Controls.Add(this._CHEnc);
		this.PPrestacion.Controls.Add(this.Label2);
		this.PPrestacion.Controls.Add(this._TBNombre);
		this.PPrestacion.Controls.Add(this._TBSigla);
		this.PPrestacion.Controls.Add(this._CHHab);
		this.PPrestacion.Controls.Add(this._BBuscar);
		this.PPrestacion.Controls.Add(this._CHInforme);
		this.PPrestacion.Controls.Add(this._TBInforme);
		this.PPrestacion.Controls.Add(this.LInforme);
		this.PPrestacion.Controls.Add(this.LBCodPerTip);
		this.PPrestacion.Controls.Add(this._TBCodigo);
		this.PPrestacion.Controls.Add(this.CBCodigo);
		this.PPrestacion.Controls.Add(this._LBExamenes);
		System.Windows.Forms.Panel pPrestacion = this.PPrestacion;
		location = new System.Drawing.Point(653, 82);
		pPrestacion.Location = location;
		this.PPrestacion.Name = "PPrestacion";
		System.Windows.Forms.Panel pPrestacion2 = this.PPrestacion;
		size = new System.Drawing.Size(350, 100);
		pPrestacion2.Size = size;
		this.PPrestacion.TabIndex = 69;
		this.PPrestacion.Visible = false;
		this.Label7.AutoSize = true;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label7;
		location = new System.Drawing.Point(231, 4);
		label9.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label10 = this.Label7;
		size = new System.Drawing.Size(35, 13);
		label10.Size = size;
		this.Label7.TabIndex = 86;
		this.Label7.Text = "Sigla";
		this._CHEnc.AutoSize = true;
		this._CHEnc.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHEnc.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHEnc = this._CHEnc;
		location = new System.Drawing.Point(239, 76);
		cHEnc.Location = location;
		this._CHEnc.Name = "CHEnc";
		System.Windows.Forms.CheckBox cHEnc2 = this._CHEnc;
		size = new System.Drawing.Size(100, 17);
		cHEnc2.Size = size;
		this._CHEnc.TabIndex = 93;
		this._CHEnc.Text = "Encabezados";
		this._CHEnc.UseVisualStyleBackColor = true;
		this.Label2.AutoSize = true;
		this.Label2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label2;
		location = new System.Drawing.Point(12, 27);
		label11.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label12 = this.Label2;
		size = new System.Drawing.Size(52, 13);
		label12.Size = size;
		this.Label2.TabIndex = 85;
		this.Label2.Text = "Nombre";
		this._TBNombre.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBNombre.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBNombre = this._TBNombre;
		location = new System.Drawing.Point(93, 27);
		tBNombre.Location = location;
		this._TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this._TBNombre;
		size = new System.Drawing.Size(245, 21);
		tBNombre2.Size = size;
		this._TBNombre.TabIndex = 84;
		this._TBSigla.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBSigla.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSigla = this._TBSigla;
		location = new System.Drawing.Point(279, 4);
		tBSigla.Location = location;
		this._TBSigla.MaxLength = 10;
		this._TBSigla.Name = "TBSigla";
		System.Windows.Forms.TextBox tBSigla2 = this._TBSigla;
		size = new System.Drawing.Size(59, 21);
		tBSigla2.Size = size;
		this._TBSigla.TabIndex = 83;
		this._TBSigla.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CHHab.AutoSize = true;
		this._CHHab.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHHab.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHHab = this._CHHab;
		location = new System.Drawing.Point(26, 76);
		cHHab.Location = location;
		this._CHHab.Name = "CHHab";
		System.Windows.Forms.CheckBox cHHab2 = this._CHHab;
		size = new System.Drawing.Size(81, 17);
		cHHab2.Size = size;
		this._CHHab.TabIndex = 82;
		this._CHHab.Text = "habilitado";
		this._CHHab.UseVisualStyleBackColor = true;
		this._BBuscar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bBuscar = this._BBuscar;
		location = new System.Drawing.Point(203, 3);
		bBuscar.Location = location;
		this._BBuscar.Name = "BBuscar";
		System.Windows.Forms.Button bBuscar2 = this._BBuscar;
		size = new System.Drawing.Size(25, 23);
		bBuscar2.Size = size;
		this._BBuscar.TabIndex = 74;
		this._BBuscar.Text = "...";
		this._BBuscar.UseVisualStyleBackColor = true;
		this._CHInforme.AutoSize = true;
		this._CHInforme.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHInforme.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHInforme = this._CHInforme;
		location = new System.Drawing.Point(109, 76);
		cHInforme.Location = location;
		this._CHInforme.Name = "CHInforme";
		System.Windows.Forms.CheckBox cHInforme2 = this._CHInforme;
		size = new System.Drawing.Size(126, 17);
		cHInforme2.Size = size;
		this._CHInforme.TabIndex = 20;
		this._CHInforme.Text = "incluir en informe";
		this._CHInforme.UseVisualStyleBackColor = true;
		this._TBInforme.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBInforme.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBInforme = this._TBInforme;
		location = new System.Drawing.Point(93, 50);
		tBInforme.Location = location;
		this._TBInforme.Name = "TBInforme";
		System.Windows.Forms.TextBox tBInforme2 = this._TBInforme;
		size = new System.Drawing.Size(245, 21);
		tBInforme2.Size = size;
		this._TBInforme.TabIndex = 69;
		this.LInforme.AutoSize = true;
		this.LInforme.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lInforme = this.LInforme;
		location = new System.Drawing.Point(12, 50);
		lInforme.Location = location;
		this.LInforme.Name = "LInforme";
		System.Windows.Forms.Label lInforme2 = this.LInforme;
		size = new System.Drawing.Size(53, 13);
		lInforme2.Size = size;
		this.LInforme.TabIndex = 68;
		this.LInforme.Text = "Informe";
		this.LBCodPerTip.AutoSize = true;
		this.LBCodPerTip.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lBCodPerTip = this.LBCodPerTip;
		location = new System.Drawing.Point(12, 4);
		lBCodPerTip.Location = location;
		this.LBCodPerTip.Name = "LBCodPerTip";
		System.Windows.Forms.Label lBCodPerTip2 = this.LBCodPerTip;
		size = new System.Drawing.Size(47, 13);
		lBCodPerTip2.Size = size;
		this.LBCodPerTip.TabIndex = 18;
		this.LBCodPerTip.Text = "Código";
		this._TBCodigo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCodigo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCodigo = this._TBCodigo;
		location = new System.Drawing.Point(93, 4);
		tBCodigo.Location = location;
		this._TBCodigo.Name = "TBCodigo";
		System.Windows.Forms.TextBox tBCodigo2 = this._TBCodigo;
		size = new System.Drawing.Size(107, 21);
		tBCodigo2.Size = size;
		this._TBCodigo.TabIndex = 19;
		this.CBCodigo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBCodigo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBCodigo.FormattingEnabled = true;
		System.Windows.Forms.ComboBox cBCodigo = this.CBCodigo;
		location = new System.Drawing.Point(94, 4);
		cBCodigo.Location = location;
		this.CBCodigo.Name = "CBCodigo";
		System.Windows.Forms.ComboBox cBCodigo2 = this.CBCodigo;
		size = new System.Drawing.Size(107, 21);
		cBCodigo2.Size = size;
		this.CBCodigo.TabIndex = 75;
		this._LBExamenes.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBExamenes.FormattingEnabled = true;
		System.Windows.Forms.ListBox lBExamenes = this._LBExamenes;
		location = new System.Drawing.Point(93, 4);
		lBExamenes.Location = location;
		this._LBExamenes.Name = "LBExamenes";
		System.Windows.Forms.ListBox lBExamenes2 = this._LBExamenes;
		size = new System.Drawing.Size(245, 95);
		lBExamenes2.Size = size;
		this._LBExamenes.TabIndex = 76;
		this._LBExamenes.Visible = false;
		this._CHAbs.AutoSize = true;
		this._CHAbs.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHAbs.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHAbs = this._CHAbs;
		location = new System.Drawing.Point(1, 1);
		cHAbs.Location = location;
		this._CHAbs.Name = "CHAbs";
		System.Windows.Forms.CheckBox cHAbs2 = this._CHAbs;
		size = new System.Drawing.Size(74, 17);
		cHAbs2.Size = size;
		this._CHAbs.TabIndex = 87;
		this._CHAbs.Text = "pos.abs.";
		this._CHAbs.UseVisualStyleBackColor = true;
		this._BRecodificar.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRecodificar = this._BRecodificar;
		location = new System.Drawing.Point(933, 701);
		bRecodificar.Location = location;
		this._BRecodificar.Name = "BRecodificar";
		System.Windows.Forms.Button bRecodificar2 = this._BRecodificar;
		size = new System.Drawing.Size(79, 23);
		bRecodificar2.Size = size;
		this._BRecodificar.TabIndex = 93;
		this._BRecodificar.Text = "Recodificar";
		this._BRecodificar.UseVisualStyleBackColor = true;
		this._BRecodificar.Visible = false;
		this._DGVReferencias.BackgroundColor = System.Drawing.Color.Lavender;
		dataGridViewCellStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DGVReferencias.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle;
		this._DGVReferencias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._DGVReferencias.DefaultCellStyle = dataGridViewCellStyle2;
		System.Windows.Forms.DataGridView dGVReferencias = this._DGVReferencias;
		location = new System.Drawing.Point(-1, 13);
		dGVReferencias.Location = location;
		this._DGVReferencias.Name = "DGVReferencias";
		dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DGVReferencias.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
		this._DGVReferencias.RowHeadersVisible = false;
		this._DGVReferencias.RowHeadersWidth = 24;
		this._DGVReferencias.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVReferencias2 = this._DGVReferencias;
		size = new System.Drawing.Size(350, 125);
		dGVReferencias2.Size = size;
		this._DGVReferencias.TabIndex = 10;
		this.PResultado.BackColor = System.Drawing.Color.Transparent;
		this.PResultado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PResultado.Controls.Add(this._BRutaI);
		this.PResultado.Controls.Add(this.LPorc);
		this.PResultado.Controls.Add(this._CBDecimales);
		this.PResultado.Controls.Add(this.LDecimales);
		this.PResultado.Controls.Add(this.LPredefForm);
		this.PResultado.Controls.Add(this.LBForma);
		this.PResultado.Controls.Add(this._CBCars);
		this.PResultado.Controls.Add(this.LTamI);
		this.PResultado.Controls.Add(this.TBDecimales);
		this.PResultado.Controls.Add(this.CBLineas);
		this.PResultado.Controls.Add(this._CBTamI);
		this.PResultado.Controls.Add(this.lPredet);
		this.PResultado.Controls.Add(this.LRutaI);
		this.PResultado.Controls.Add(this._CBFormato);
		this.PResultado.Controls.Add(this.TextBox4);
		this.PResultado.Controls.Add(this._TBRutaI);
		this.PResultado.Controls.Add(this.LCars);
		this.PResultado.Controls.Add(this.LLineas);
		this.PResultado.Controls.Add(this._TBPredeterminado);
		this.PResultado.Controls.Add(this.TCFormula);
		this.PResultado.Controls.Add(this._DGVPRedefinidos);
		System.Windows.Forms.Panel pResultado = this.PResultado;
		location = new System.Drawing.Point(653, 200);
		pResultado.Location = location;
		this.PResultado.Name = "PResultado";
		System.Windows.Forms.Panel pResultado2 = this.PResultado;
		size = new System.Drawing.Size(350, 186);
		pResultado2.Size = size;
		this.PResultado.TabIndex = 68;
		this.PResultado.Visible = false;
		this._BRutaI.Font = new System.Drawing.Font("Tahoma", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bRutaI = this._BRutaI;
		location = new System.Drawing.Point(311, 49);
		bRutaI.Location = location;
		this._BRutaI.Name = "BRutaI";
		System.Windows.Forms.Button bRutaI2 = this._BRutaI;
		size = new System.Drawing.Size(28, 23);
		bRutaI2.Size = size;
		this._BRutaI.TabIndex = 104;
		this._BRutaI.Text = "...";
		this._BRutaI.UseVisualStyleBackColor = true;
		this._BRutaI.Visible = false;
		this.LPorc.AutoSize = true;
		System.Windows.Forms.Label lPorc = this.LPorc;
		location = new System.Drawing.Point(149, 27);
		lPorc.Location = location;
		this.LPorc.Name = "LPorc";
		System.Windows.Forms.Label lPorc2 = this.LPorc;
		size = new System.Drawing.Size(15, 13);
		lPorc2.Size = size;
		this.LPorc.TabIndex = 103;
		this.LPorc.Text = "%";
		this.LPorc.Visible = false;
		this._CBDecimales.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBDecimales.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBDecimales.FormattingEnabled = true;
		this._CBDecimales.Items.AddRange(new object[4] { "0", "1", "2", "3" });
		System.Windows.Forms.ComboBox cBDecimales = this._CBDecimales;
		location = new System.Drawing.Point(287, 4);
		cBDecimales.Location = location;
		this._CBDecimales.Name = "CBDecimales";
		System.Windows.Forms.ComboBox cBDecimales2 = this._CBDecimales;
		size = new System.Drawing.Size(50, 21);
		cBDecimales2.Size = size;
		this._CBDecimales.TabIndex = 71;
		this._CBDecimales.Visible = false;
		this.LDecimales.AutoSize = true;
		this.LDecimales.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lDecimales = this.LDecimales;
		location = new System.Drawing.Point(213, 4);
		lDecimales.Location = location;
		this.LDecimales.Name = "LDecimales";
		System.Windows.Forms.Label lDecimales2 = this.LDecimales;
		size = new System.Drawing.Size(66, 13);
		lDecimales2.Size = size;
		this.LDecimales.TabIndex = 70;
		this.LDecimales.Text = "Decimales";
		this.LDecimales.Visible = false;
		this.LPredefForm.AutoSize = true;
		this.LPredefForm.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPredefForm = this.LPredefForm;
		location = new System.Drawing.Point(11, 71);
		lPredefForm.Location = location;
		this.LPredefForm.Name = "LPredefForm";
		System.Windows.Forms.Label lPredefForm2 = this.LPredefForm;
		size = new System.Drawing.Size(77, 13);
		lPredefForm2.Size = size;
		this.LPredefForm.TabIndex = 26;
		this.LPredefForm.Text = "Predefinidos";
		this.LBForma.AutoSize = true;
		this.LBForma.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lBForma = this.LBForma;
		location = new System.Drawing.Point(11, 4);
		lBForma.Location = location;
		this.LBForma.Name = "LBForma";
		System.Windows.Forms.Label lBForma2 = this.LBForma;
		size = new System.Drawing.Size(54, 13);
		lBForma2.Size = size;
		this.LBForma.TabIndex = 6;
		this.LBForma.Text = "Formato";
		this._CBCars.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBCars.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBCars.FormattingEnabled = true;
		this._CBCars.Items.AddRange(new object[20]
		{
			"", "10", "15", "20", "25", "30", "35", "40", "45", "50",
			"55", "60", "65", "70", "75", "80", "85", "90", "95", "100"
		});
		System.Windows.Forms.ComboBox cBCars = this._CBCars;
		location = new System.Drawing.Point(286, 27);
		cBCars.Location = location;
		this._CBCars.Name = "CBCars";
		System.Windows.Forms.ComboBox cBCars2 = this._CBCars;
		size = new System.Drawing.Size(52, 21);
		cBCars2.Size = size;
		this._CBCars.TabIndex = 88;
		this.LTamI.AutoSize = true;
		this.LTamI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lTamI = this.LTamI;
		location = new System.Drawing.Point(11, 27);
		lTamI.Location = location;
		this.LTamI.Name = "LTamI";
		System.Windows.Forms.Label lTamI2 = this.LTamI;
		size = new System.Drawing.Size(52, 13);
		lTamI2.Size = size;
		this.LTamI.TabIndex = 101;
		this.LTamI.Text = "Tamaño";
		this.LTamI.Visible = false;
		this.TBDecimales.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDecimales.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDecimales = this.TBDecimales;
		location = new System.Drawing.Point(286, 4);
		tBDecimales.Location = location;
		this.TBDecimales.MaxLength = 2;
		this.TBDecimales.Name = "TBDecimales";
		this.TBDecimales.ReadOnly = true;
		System.Windows.Forms.TextBox tBDecimales2 = this.TBDecimales;
		size = new System.Drawing.Size(52, 21);
		tBDecimales2.Size = size;
		this.TBDecimales.TabIndex = 109;
		this.TBDecimales.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CBLineas.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBLineas.FormattingEnabled = true;
		this.CBLineas.Items.AddRange(new object[13]
		{
			"", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "20", "30"
		});
		System.Windows.Forms.ComboBox cBLineas = this.CBLineas;
		location = new System.Drawing.Point(94, 27);
		cBLineas.Location = location;
		this.CBLineas.Name = "CBLineas";
		System.Windows.Forms.ComboBox cBLineas2 = this.CBLineas;
		size = new System.Drawing.Size(52, 21);
		cBLineas2.Size = size;
		this.CBLineas.TabIndex = 16;
		this._CBTamI.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamI.FormattingEnabled = true;
		this._CBTamI.Items.AddRange(new object[20]
		{
			"100", "95", "90", "85", "80", "75", "70", "65", "60", "55",
			"50", "45", "40", "35", "30", "25", "20", "15", "10", "5"
		});
		System.Windows.Forms.ComboBox cBTamI = this._CBTamI;
		location = new System.Drawing.Point(93, 27);
		cBTamI.Location = location;
		this._CBTamI.Name = "CBTamI";
		System.Windows.Forms.ComboBox cBTamI2 = this._CBTamI;
		size = new System.Drawing.Size(54, 21);
		cBTamI2.Size = size;
		this._CBTamI.TabIndex = 102;
		this._CBTamI.Visible = false;
		this.lPredet.AutoSize = true;
		this.lPredet.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label13 = this.lPredet;
		location = new System.Drawing.Point(11, 50);
		label13.Location = location;
		this.lPredet.Name = "lPredet";
		System.Windows.Forms.Label label14 = this.lPredet;
		size = new System.Drawing.Size(71, 13);
		label14.Size = size;
		this.lPredet.TabIndex = 17;
		this.lPredet.Text = "Predeterm.";
		this.LRutaI.AutoSize = true;
		this.LRutaI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lRutaI = this.LRutaI;
		location = new System.Drawing.Point(11, 50);
		lRutaI.Location = location;
		this.LRutaI.Name = "LRutaI";
		System.Windows.Forms.Label lRutaI2 = this.LRutaI;
		size = new System.Drawing.Size(33, 13);
		lRutaI2.Size = size;
		this.LRutaI.TabIndex = 105;
		this.LRutaI.Text = "Ruta";
		this.LRutaI.Visible = false;
		this._CBFormato.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFormato.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFormato.FormattingEnabled = true;
		this._CBFormato.Items.AddRange(new object[6] { "", "Numérico", "Texto", "Predefinido", "Fórmula", "Imagen" });
		System.Windows.Forms.ComboBox cBFormato = this._CBFormato;
		location = new System.Drawing.Point(94, 4);
		cBFormato.Location = location;
		this._CBFormato.Name = "CBFormato";
		System.Windows.Forms.ComboBox cBFormato2 = this._CBFormato;
		size = new System.Drawing.Size(115, 21);
		cBFormato2.Size = size;
		this._CBFormato.TabIndex = 8;
		this.TextBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.TextBox4;
		location = new System.Drawing.Point(93, 4);
		textBox3.Location = location;
		this.TextBox4.MaxLength = 2;
		this.TextBox4.Name = "TextBox4";
		this.TextBox4.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.TextBox4;
		size = new System.Drawing.Size(117, 21);
		textBox4.Size = size;
		this.TextBox4.TabIndex = 108;
		this.TextBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._TBRutaI.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBRutaI.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBRutaI = this._TBRutaI;
		location = new System.Drawing.Point(93, 50);
		tBRutaI.Location = location;
		this._TBRutaI.Name = "TBRutaI";
		System.Windows.Forms.TextBox tBRutaI2 = this._TBRutaI;
		size = new System.Drawing.Size(211, 21);
		tBRutaI2.Size = size;
		this._TBRutaI.TabIndex = 106;
		this._TBRutaI.Visible = false;
		this.LCars.AutoSize = true;
		this.LCars.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lCars = this.LCars;
		location = new System.Drawing.Point(153, 27);
		lCars.Location = location;
		this.LCars.Name = "LCars";
		System.Windows.Forms.Label lCars2 = this.LCars;
		size = new System.Drawing.Size(124, 13);
		lCars2.Size = size;
		this.LCars.TabIndex = 87;
		this.LCars.Text = "Caracteres por línea";
		this.LLineas.AutoSize = true;
		this.LLineas.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lLineas = this.LLineas;
		location = new System.Drawing.Point(11, 27);
		lLineas.Location = location;
		this.LLineas.Name = "LLineas";
		System.Windows.Forms.Label lLineas2 = this.LLineas;
		size = new System.Drawing.Size(43, 13);
		lLineas2.Size = size;
		this.LLineas.TabIndex = 15;
		this.LLineas.Text = "Líneas";
		this._TBPredeterminado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBPredeterminado.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPredeterminado = this._TBPredeterminado;
		location = new System.Drawing.Point(93, 50);
		tBPredeterminado.Location = location;
		this._TBPredeterminado.MaxLength = 250;
		this._TBPredeterminado.Multiline = true;
		this._TBPredeterminado.Name = "TBPredeterminado";
		System.Windows.Forms.TextBox tBPredeterminado2 = this._TBPredeterminado;
		size = new System.Drawing.Size(246, 31);
		tBPredeterminado2.Size = size;
		this._TBPredeterminado.TabIndex = 18;
		this._DGVPRedefinidos.AllowUserToAddRows = false;
		this._DGVPRedefinidos.AllowUserToDeleteRows = false;
		this._DGVPRedefinidos.BackgroundColor = System.Drawing.Color.Lavender;
		dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DGVPRedefinidos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
		this._DGVPRedefinidos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle5.BackColor = System.Drawing.SystemColors.Window;
		dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle5.ForeColor = System.Drawing.SystemColors.ControlText;
		dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
		this._DGVPRedefinidos.DefaultCellStyle = dataGridViewCellStyle5;
		System.Windows.Forms.DataGridView dGVPRedefinidos = this._DGVPRedefinidos;
		location = new System.Drawing.Point(-1, 84);
		dGVPRedefinidos.Location = location;
		this._DGVPRedefinidos.Name = "DGVPRedefinidos";
		dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
		dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
		dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
		dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
		dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
		dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
		this._DGVPRedefinidos.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
		this._DGVPRedefinidos.RowHeadersVisible = false;
		this._DGVPRedefinidos.RowHeadersWidth = 24;
		this._DGVPRedefinidos.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVPRedefinidos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
		System.Windows.Forms.DataGridView dGVPRedefinidos2 = this._DGVPRedefinidos;
		size = new System.Drawing.Size(350, 99);
		dGVPRedefinidos2.Size = size;
		this._DGVPRedefinidos.TabIndex = 73;
		this._DGVPRedefinidos.Visible = false;
		this.LPropiedades.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedades.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedades = this.LPropiedades;
		location = new System.Drawing.Point(653, 11);
		lPropiedades.Location = location;
		this.LPropiedades.Name = "LPropiedades";
		System.Windows.Forms.Label lPropiedades2 = this.LPropiedades;
		size = new System.Drawing.Size(350, 20);
		lPropiedades2.Size = size;
		this.LPropiedades.TabIndex = 9;
		this.LPropiedades.Text = "Propiedades";
		this.LPropiedades.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel3.Controls.Add(this.Label51);
		this.Panel3.Controls.Add(this.Label50);
		this.Panel3.Controls.Add(this.Label49);
		this.Panel3.Controls.Add(this.Label48);
		this.Panel3.Controls.Add(this.Label47);
		this.Panel3.Controls.Add(this.Label46);
		this.Panel3.Controls.Add(this.Label45);
		this.Panel3.Controls.Add(this.Label44);
		this.Panel3.Controls.Add(this.Label43);
		this.Panel3.Controls.Add(this.Label41);
		this.Panel3.Controls.Add(this.Label40);
		this.Panel3.Controls.Add(this.Label39);
		this.Panel3.Controls.Add(this.Label38);
		this.Panel3.Controls.Add(this.Label37);
		this.Panel3.Controls.Add(this.Label36);
		this.Panel3.Controls.Add(this.Label35);
		this.Panel3.Controls.Add(this.Label34);
		this.Panel3.Controls.Add(this.Label33);
		this.Panel3.Controls.Add(this.Label32);
		this.Panel3.Controls.Add(this.Label31);
		this.Panel3.Controls.Add(this.Label30);
		this.Panel3.Controls.Add(this.Label29);
		this.Panel3.Controls.Add(this.Label28);
		this.Panel3.Controls.Add(this.Label27);
		this.Panel3.Controls.Add(this.Label26);
		this.Panel3.Controls.Add(this.Label24);
		this.Panel3.Controls.Add(this.Label23);
		this.Panel3.Controls.Add(this.Label22);
		this.Panel3.Controls.Add(this.Label21);
		this.Panel3.Controls.Add(this.Label20);
		this.Panel3.Controls.Add(this.Label19);
		this.Panel3.Controls.Add(this.Label18);
		this.Panel3.Controls.Add(this.Label17);
		this.Panel3.Controls.Add(this.Label16);
		System.Windows.Forms.Panel panel3 = this.Panel3;
		location = new System.Drawing.Point(7, 30);
		panel3.Location = location;
		this.Panel3.Name = "Panel3";
		System.Windows.Forms.Panel panel4 = this.Panel3;
		size = new System.Drawing.Size(19, 666);
		panel4.Size = size;
		this.Panel3.TabIndex = 10;
		this.Label51.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label15 = this.Label51;
		location = new System.Drawing.Point(-1, 626);
		label15.Location = location;
		this.Label51.Name = "Label51";
		System.Windows.Forms.Label label16 = this.Label51;
		size = new System.Drawing.Size(19, 20);
		label16.Size = size;
		this.Label51.TabIndex = 95;
		this.Label50.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label17 = this.Label50;
		location = new System.Drawing.Point(-1, 607);
		label17.Location = location;
		this.Label50.Name = "Label50";
		System.Windows.Forms.Label label18 = this.Label50;
		size = new System.Drawing.Size(19, 20);
		label18.Size = size;
		this.Label50.TabIndex = 94;
		this.Label49.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label19 = this.Label49;
		location = new System.Drawing.Point(-1, 588);
		label19.Location = location;
		this.Label49.Name = "Label49";
		System.Windows.Forms.Label label20 = this.Label49;
		size = new System.Drawing.Size(19, 20);
		label20.Size = size;
		this.Label49.TabIndex = 93;
		this.Label48.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label21 = this.Label48;
		location = new System.Drawing.Point(-1, 569);
		label21.Location = location;
		this.Label48.Name = "Label48";
		System.Windows.Forms.Label label22 = this.Label48;
		size = new System.Drawing.Size(19, 20);
		label22.Size = size;
		this.Label48.TabIndex = 92;
		this.Label47.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label23 = this.Label47;
		location = new System.Drawing.Point(-1, 550);
		label23.Location = location;
		this.Label47.Name = "Label47";
		System.Windows.Forms.Label label24 = this.Label47;
		size = new System.Drawing.Size(19, 20);
		label24.Size = size;
		this.Label47.TabIndex = 91;
		this.Label46.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label25 = this.Label46;
		location = new System.Drawing.Point(-1, 531);
		label25.Location = location;
		this.Label46.Name = "Label46";
		System.Windows.Forms.Label label26 = this.Label46;
		size = new System.Drawing.Size(19, 20);
		label26.Size = size;
		this.Label46.TabIndex = 90;
		this.Label45.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label27 = this.Label45;
		location = new System.Drawing.Point(-1, 512);
		label27.Location = location;
		this.Label45.Name = "Label45";
		System.Windows.Forms.Label label28 = this.Label45;
		size = new System.Drawing.Size(19, 20);
		label28.Size = size;
		this.Label45.TabIndex = 89;
		this.Label44.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label29 = this.Label44;
		location = new System.Drawing.Point(-1, 493);
		label29.Location = location;
		this.Label44.Name = "Label44";
		System.Windows.Forms.Label label30 = this.Label44;
		size = new System.Drawing.Size(19, 20);
		label30.Size = size;
		this.Label44.TabIndex = 88;
		this.Label43.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label31 = this.Label43;
		location = new System.Drawing.Point(-1, 474);
		label31.Location = location;
		this.Label43.Name = "Label43";
		System.Windows.Forms.Label label32 = this.Label43;
		size = new System.Drawing.Size(19, 20);
		label32.Size = size;
		this.Label43.TabIndex = 87;
		this.Label41.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label33 = this.Label41;
		location = new System.Drawing.Point(-1, 455);
		label33.Location = location;
		this.Label41.Name = "Label41";
		System.Windows.Forms.Label label34 = this.Label41;
		size = new System.Drawing.Size(19, 20);
		label34.Size = size;
		this.Label41.TabIndex = 85;
		this.Label40.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label35 = this.Label40;
		location = new System.Drawing.Point(-1, 436);
		label35.Location = location;
		this.Label40.Name = "Label40";
		System.Windows.Forms.Label label36 = this.Label40;
		size = new System.Drawing.Size(19, 20);
		label36.Size = size;
		this.Label40.TabIndex = 84;
		this.Label39.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label37 = this.Label39;
		location = new System.Drawing.Point(-1, 417);
		label37.Location = location;
		this.Label39.Name = "Label39";
		System.Windows.Forms.Label label38 = this.Label39;
		size = new System.Drawing.Size(19, 20);
		label38.Size = size;
		this.Label39.TabIndex = 83;
		this.Label38.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label39 = this.Label38;
		location = new System.Drawing.Point(-1, 398);
		label39.Location = location;
		this.Label38.Name = "Label38";
		System.Windows.Forms.Label label40 = this.Label38;
		size = new System.Drawing.Size(19, 20);
		label40.Size = size;
		this.Label38.TabIndex = 82;
		this.Label37.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label41 = this.Label37;
		location = new System.Drawing.Point(-1, 379);
		label41.Location = location;
		this.Label37.Name = "Label37";
		System.Windows.Forms.Label label42 = this.Label37;
		size = new System.Drawing.Size(19, 20);
		label42.Size = size;
		this.Label37.TabIndex = 81;
		this.Label36.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label43 = this.Label36;
		location = new System.Drawing.Point(-1, 360);
		label43.Location = location;
		this.Label36.Name = "Label36";
		System.Windows.Forms.Label label44 = this.Label36;
		size = new System.Drawing.Size(19, 20);
		label44.Size = size;
		this.Label36.TabIndex = 80;
		this.Label35.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label45 = this.Label35;
		location = new System.Drawing.Point(-1, 341);
		label45.Location = location;
		this.Label35.Name = "Label35";
		System.Windows.Forms.Label label46 = this.Label35;
		size = new System.Drawing.Size(19, 20);
		label46.Size = size;
		this.Label35.TabIndex = 79;
		this.Label34.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label47 = this.Label34;
		location = new System.Drawing.Point(-1, 322);
		label47.Location = location;
		this.Label34.Name = "Label34";
		System.Windows.Forms.Label label48 = this.Label34;
		size = new System.Drawing.Size(19, 20);
		label48.Size = size;
		this.Label34.TabIndex = 78;
		this.Label33.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label49 = this.Label33;
		location = new System.Drawing.Point(-1, 303);
		label49.Location = location;
		this.Label33.Name = "Label33";
		System.Windows.Forms.Label label50 = this.Label33;
		size = new System.Drawing.Size(19, 20);
		label50.Size = size;
		this.Label33.TabIndex = 77;
		this.Label32.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label51 = this.Label32;
		location = new System.Drawing.Point(-1, 284);
		label51.Location = location;
		this.Label32.Name = "Label32";
		System.Windows.Forms.Label label52 = this.Label32;
		size = new System.Drawing.Size(19, 20);
		label52.Size = size;
		this.Label32.TabIndex = 76;
		this.Label31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label53 = this.Label31;
		location = new System.Drawing.Point(-1, 265);
		label53.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label54 = this.Label31;
		size = new System.Drawing.Size(19, 20);
		label54.Size = size;
		this.Label31.TabIndex = 75;
		this.Label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label55 = this.Label30;
		location = new System.Drawing.Point(-1, 246);
		label55.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label56 = this.Label30;
		size = new System.Drawing.Size(19, 20);
		label56.Size = size;
		this.Label30.TabIndex = 74;
		this.Label29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label57 = this.Label29;
		location = new System.Drawing.Point(-1, 227);
		label57.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label58 = this.Label29;
		size = new System.Drawing.Size(19, 20);
		label58.Size = size;
		this.Label29.TabIndex = 73;
		this.Label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label59 = this.Label28;
		location = new System.Drawing.Point(-1, 208);
		label59.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label60 = this.Label28;
		size = new System.Drawing.Size(19, 20);
		label60.Size = size;
		this.Label28.TabIndex = 72;
		this.Label27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label61 = this.Label27;
		location = new System.Drawing.Point(-1, 189);
		label61.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label62 = this.Label27;
		size = new System.Drawing.Size(19, 20);
		label62.Size = size;
		this.Label27.TabIndex = 71;
		this.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label63 = this.Label26;
		location = new System.Drawing.Point(-1, 170);
		label63.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label64 = this.Label26;
		size = new System.Drawing.Size(19, 20);
		label64.Size = size;
		this.Label26.TabIndex = 70;
		this.Label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label65 = this.Label24;
		location = new System.Drawing.Point(-1, 151);
		label65.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label66 = this.Label24;
		size = new System.Drawing.Size(19, 20);
		label66.Size = size;
		this.Label24.TabIndex = 68;
		this.Label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label67 = this.Label23;
		location = new System.Drawing.Point(-1, 132);
		label67.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label68 = this.Label23;
		size = new System.Drawing.Size(19, 20);
		label68.Size = size;
		this.Label23.TabIndex = 67;
		this.Label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label69 = this.Label22;
		location = new System.Drawing.Point(-1, 113);
		label69.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label70 = this.Label22;
		size = new System.Drawing.Size(19, 20);
		label70.Size = size;
		this.Label22.TabIndex = 66;
		this.Label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label71 = this.Label21;
		location = new System.Drawing.Point(-1, 94);
		label71.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label72 = this.Label21;
		size = new System.Drawing.Size(19, 20);
		label72.Size = size;
		this.Label21.TabIndex = 65;
		this.Label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label73 = this.Label20;
		location = new System.Drawing.Point(-1, 75);
		label73.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label74 = this.Label20;
		size = new System.Drawing.Size(19, 20);
		label74.Size = size;
		this.Label20.TabIndex = 64;
		this.Label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label75 = this.Label19;
		location = new System.Drawing.Point(-1, 56);
		label75.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label76 = this.Label19;
		size = new System.Drawing.Size(19, 20);
		label76.Size = size;
		this.Label19.TabIndex = 63;
		this.Label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label77 = this.Label18;
		location = new System.Drawing.Point(-1, 37);
		label77.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label78 = this.Label18;
		size = new System.Drawing.Size(19, 20);
		label78.Size = size;
		this.Label18.TabIndex = 62;
		this.Label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label79 = this.Label17;
		location = new System.Drawing.Point(-1, 18);
		label79.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label80 = this.Label17;
		size = new System.Drawing.Size(19, 20);
		label80.Size = size;
		this.Label17.TabIndex = 61;
		this.Label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label81 = this.Label16;
		location = new System.Drawing.Point(-1, -1);
		label81.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label82 = this.Label16;
		size = new System.Drawing.Size(19, 20);
		label82.Size = size;
		this.Label16.TabIndex = 60;
		this.Panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Panel4.Controls.Add(this._LBloque);
		this.Panel4.Controls.Add(this._LElemento);
		this.Panel4.Controls.Add(this.Button9);
		this.Panel4.Controls.Add(this.Button8);
		this.Panel4.Controls.Add(this.Button7);
		this.Panel4.Controls.Add(this.Button5);
		this.Panel4.Controls.Add(this.Button6);
		this.Panel4.Controls.Add(this.Button4);
		this.Panel4.Controls.Add(this.Button3);
		this.Panel4.Controls.Add(this.Button2);
		this.Panel4.Controls.Add(this.Button1);
		this.Panel4.Controls.Add(this.Label15);
		System.Windows.Forms.Panel panel5 = this.Panel4;
		location = new System.Drawing.Point(7, 11);
		panel5.Location = location;
		this.Panel4.Name = "Panel4";
		System.Windows.Forms.Panel panel6 = this.Panel4;
		size = new System.Drawing.Size(639, 20);
		panel6.Size = size;
		this.Panel4.TabIndex = 60;
		this._LBloque.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._LBloque.BackColor = System.Drawing.Color.DarkGray;
		this._LBloque.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._LBloque.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBloque.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label lBloque = this._LBloque;
		location = new System.Drawing.Point(79, 0);
		lBloque.Location = location;
		this._LBloque.Name = "LBloque";
		System.Windows.Forms.Label lBloque2 = this._LBloque;
		size = new System.Drawing.Size(67, 19);
		lBloque2.Size = size;
		this._LBloque.TabIndex = 77;
		this._LBloque.Text = "Bloque";
		this._LBloque.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._LBloque.Visible = false;
		this._LElemento.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._LElemento.BackColor = System.Drawing.Color.DarkGray;
		this._LElemento.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._LElemento.Font = new System.Drawing.Font("Arial", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LElemento.ForeColor = System.Drawing.Color.Black;
		System.Windows.Forms.Label lElemento = this._LElemento;
		location = new System.Drawing.Point(17, 0);
		lElemento.Location = location;
		this._LElemento.Name = "LElemento";
		System.Windows.Forms.Label lElemento2 = this._LElemento;
		size = new System.Drawing.Size(67, 19);
		lElemento2.Size = size;
		this._LElemento.TabIndex = 65;
		this._LElemento.Text = "Elemento";
		this._LElemento.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this._LElemento.Visible = false;
		this.Button9.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button123 = this.Button9;
		location = new System.Drawing.Point(513, -1);
		button123.Location = location;
		this.Button9.Name = "Button9";
		System.Windows.Forms.Button button124 = this.Button9;
		size = new System.Drawing.Size(63, 20);
		button124.Size = size;
		this.Button9.TabIndex = 335;
		this.Button9.Text = "+";
		this.Button9.UseVisualStyleBackColor = true;
		this.Button8.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button125 = this.Button8;
		location = new System.Drawing.Point(451, -1);
		button125.Location = location;
		this.Button8.Name = "Button8";
		System.Windows.Forms.Button button126 = this.Button8;
		size = new System.Drawing.Size(63, 20);
		button126.Size = size;
		this.Button8.TabIndex = 334;
		this.Button8.Text = "+";
		this.Button8.UseVisualStyleBackColor = true;
		this.Button7.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button127 = this.Button7;
		location = new System.Drawing.Point(389, -1);
		button127.Location = location;
		this.Button7.Name = "Button7";
		System.Windows.Forms.Button button128 = this.Button7;
		size = new System.Drawing.Size(63, 20);
		button128.Size = size;
		this.Button7.TabIndex = 333;
		this.Button7.Text = "+";
		this.Button7.UseVisualStyleBackColor = true;
		this.Button5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button129 = this.Button5;
		location = new System.Drawing.Point(265, -1);
		button129.Location = location;
		this.Button5.Name = "Button5";
		System.Windows.Forms.Button button130 = this.Button5;
		size = new System.Drawing.Size(63, 20);
		button130.Size = size;
		this.Button5.TabIndex = 332;
		this.Button5.Text = "+";
		this.Button5.UseVisualStyleBackColor = true;
		this.Button6.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button131 = this.Button6;
		location = new System.Drawing.Point(327, -1);
		button131.Location = location;
		this.Button6.Name = "Button6";
		System.Windows.Forms.Button button132 = this.Button6;
		size = new System.Drawing.Size(63, 20);
		button132.Size = size;
		this.Button6.TabIndex = 331;
		this.Button6.Text = "+";
		this.Button6.UseVisualStyleBackColor = true;
		this.Button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button133 = this.Button4;
		location = new System.Drawing.Point(203, -1);
		button133.Location = location;
		this.Button4.Name = "Button4";
		System.Windows.Forms.Button button134 = this.Button4;
		size = new System.Drawing.Size(63, 20);
		button134.Size = size;
		this.Button4.TabIndex = 330;
		this.Button4.Text = "+";
		this.Button4.UseVisualStyleBackColor = true;
		this.Button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button135 = this.Button3;
		location = new System.Drawing.Point(141, -1);
		button135.Location = location;
		this.Button3.Name = "Button3";
		System.Windows.Forms.Button button136 = this.Button3;
		size = new System.Drawing.Size(63, 20);
		button136.Size = size;
		this.Button3.TabIndex = 330;
		this.Button3.Text = "+";
		this.Button3.UseVisualStyleBackColor = true;
		this.Button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button137 = this.Button2;
		location = new System.Drawing.Point(79, -1);
		button137.Location = location;
		this.Button2.Name = "Button2";
		System.Windows.Forms.Button button138 = this.Button2;
		size = new System.Drawing.Size(63, 20);
		button138.Size = size;
		this.Button2.TabIndex = 330;
		this.Button2.Text = "+";
		this.Button2.UseVisualStyleBackColor = true;
		this.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button button139 = this.Button1;
		location = new System.Drawing.Point(17, -1);
		button139.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button140 = this.Button1;
		size = new System.Drawing.Size(63, 20);
		button140.Size = size;
		this.Button1.TabIndex = 330;
		this.Button1.Text = "+";
		this.Button1.UseVisualStyleBackColor = true;
		this.Label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label83 = this.Label15;
		location = new System.Drawing.Point(-1, -1);
		label83.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label84 = this.Label15;
		size = new System.Drawing.Size(19, 20);
		label84.Size = size;
		this.Label15.TabIndex = 61;
		this._BPegar.BackColor = System.Drawing.Color.GhostWhite;
		this._BPegar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bPegar = this._BPegar;
		location = new System.Drawing.Point(865, 674);
		bPegar.Location = location;
		this._BPegar.Name = "BPegar";
		System.Windows.Forms.Button bPegar2 = this._BPegar;
		size = new System.Drawing.Size(68, 22);
		bPegar2.Size = size;
		this._BPegar.TabIndex = 14;
		this._BPegar.Text = "Pegar";
		this._BPegar.UseVisualStyleBackColor = false;
		this._BCopiar.BackColor = System.Drawing.Color.GhostWhite;
		this._BCopiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bCopiar = this._BCopiar;
		location = new System.Drawing.Point(795, 674);
		bCopiar.Location = location;
		this._BCopiar.Name = "BCopiar";
		System.Windows.Forms.Button bCopiar2 = this._BCopiar;
		size = new System.Drawing.Size(68, 22);
		bCopiar2.Size = size;
		this._BCopiar.TabIndex = 13;
		this._BCopiar.Text = "Copiar";
		this._BCopiar.UseVisualStyleBackColor = false;
		this._BQuitar.BackColor = System.Drawing.Color.GhostWhite;
		this._BQuitar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bQuitar = this._BQuitar;
		location = new System.Drawing.Point(723, 674);
		bQuitar.Location = location;
		this._BQuitar.Name = "BQuitar";
		System.Windows.Forms.Button bQuitar2 = this._BQuitar;
		size = new System.Drawing.Size(68, 22);
		bQuitar2.Size = size;
		this._BQuitar.TabIndex = 12;
		this._BQuitar.Text = "Quitar";
		this._BQuitar.UseVisualStyleBackColor = false;
		this._BAceptar.BackColor = System.Drawing.Color.GhostWhite;
		this._BAceptar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(761, 699);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(70, 22);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 62;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = false;
		this._BCancelar.BackColor = System.Drawing.Color.GhostWhite;
		this._BCancelar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(835, 699);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(70, 22);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 63;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = false;
		this.LExamen.AutoSize = true;
		this.LExamen.BackColor = System.Drawing.Color.Transparent;
		this.LExamen.Font = new System.Drawing.Font("Verdana", 9.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lExamen = this.LExamen;
		location = new System.Drawing.Point(649, -4);
		lExamen.Location = location;
		this.LExamen.Name = "LExamen";
		System.Windows.Forms.Label lExamen2 = this.LExamen;
		size = new System.Drawing.Size(67, 16);
		lExamen2.Size = size;
		this.LExamen.TabIndex = 69;
		this.LExamen.Text = "Examen";
		this.PUnidad.BackColor = System.Drawing.Color.Transparent;
		this.PUnidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PUnidad.Controls.Add(this.CHReplicarU);
		this.PUnidad.Controls.Add(this.CheckBox1);
		this.PUnidad.Controls.Add(this._TBUnidad);
		this.PUnidad.Controls.Add(this.Label60);
		System.Windows.Forms.Panel pUnidad = this.PUnidad;
		location = new System.Drawing.Point(653, 385);
		pUnidad.Location = location;
		this.PUnidad.Name = "PUnidad";
		System.Windows.Forms.Panel pUnidad2 = this.PUnidad;
		size = new System.Drawing.Size(350, 25);
		pUnidad2.Size = size;
		this.PUnidad.TabIndex = 70;
		this.PUnidad.Visible = false;
		this.CHReplicarU.AutoSize = true;
		this.CHReplicarU.Enabled = false;
		this.CHReplicarU.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHReplicarU = this.CHReplicarU;
		location = new System.Drawing.Point(17, 71);
		cHReplicarU.Location = location;
		this.CHReplicarU.Name = "CHReplicarU";
		System.Windows.Forms.CheckBox cHReplicarU2 = this.CHReplicarU;
		size = new System.Drawing.Size(224, 17);
		cHReplicarU2.Size = size;
		this.CHReplicarU.TabIndex = 85;
		this.CHReplicarU.Text = "Replicar en equivalentes al Grabar";
		this.CHReplicarU.UseVisualStyleBackColor = true;
		this.CheckBox1.AutoSize = true;
		this.CheckBox1.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CheckBox1.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox = this.CheckBox1;
		location = new System.Drawing.Point(144, 64);
		checkBox.Location = location;
		this.CheckBox1.Name = "CheckBox1";
		System.Windows.Forms.CheckBox checkBox2 = this.CheckBox1;
		size = new System.Drawing.Size(181, 17);
		checkBox2.Size = size;
		this.CheckBox1.TabIndex = 74;
		this.CheckBox1.Text = "mostrar nombre en edición";
		this.CheckBox1.UseVisualStyleBackColor = true;
		this.CheckBox1.Visible = false;
		this._TBUnidad.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBUnidad.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBUnidad = this._TBUnidad;
		location = new System.Drawing.Point(93, 1);
		tBUnidad.Location = location;
		this._TBUnidad.Name = "TBUnidad";
		System.Windows.Forms.TextBox tBUnidad2 = this._TBUnidad;
		size = new System.Drawing.Size(147, 21);
		tBUnidad2.Size = size;
		this._TBUnidad.TabIndex = 21;
		this.Label60.AutoSize = true;
		this.Label60.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label85 = this.Label60;
		location = new System.Drawing.Point(11, 4);
		label85.Location = location;
		this.Label60.Name = "Label60";
		System.Windows.Forms.Label label86 = this.Label60;
		size = new System.Drawing.Size(46, 13);
		label86.Size = size;
		this.Label60.TabIndex = 20;
		this.Label60.Text = "Unidad";
		this.PReferencia.BackColor = System.Drawing.Color.Transparent;
		this.PReferencia.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PReferencia.Controls.Add(this._LBPeriodosD);
		this.PReferencia.Controls.Add(this._LBSexos);
		this.PReferencia.Controls.Add(this._LBPeriodosH);
		this.PReferencia.Controls.Add(this.Label42);
		this.PReferencia.Controls.Add(this._DGVReferencias);
		System.Windows.Forms.Panel pReferencia = this.PReferencia;
		location = new System.Drawing.Point(653, 433);
		pReferencia.Location = location;
		this.PReferencia.Name = "PReferencia";
		System.Windows.Forms.Panel pReferencia2 = this.PReferencia;
		size = new System.Drawing.Size(350, 139);
		pReferencia2.Size = size;
		this.PReferencia.TabIndex = 71;
		this.PReferencia.Visible = false;
		this._LBPeriodosD.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBPeriodosD.FormattingEnabled = true;
		this._LBPeriodosD.Items.AddRange(new object[9] { "", "Días", "Día", "Semanas", "Semana", "Meses", "Mes", "Años", "Año" });
		System.Windows.Forms.ListBox lBPeriodosD = this._LBPeriodosD;
		location = new System.Drawing.Point(26, 13);
		lBPeriodosD.Location = location;
		this._LBPeriodosD.Name = "LBPeriodosD";
		System.Windows.Forms.ListBox lBPeriodosD2 = this._LBPeriodosD;
		size = new System.Drawing.Size(56, 121);
		lBPeriodosD2.Size = size;
		this._LBPeriodosD.TabIndex = 146;
		this._LBPeriodosD.Visible = false;
		this._LBSexos.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBSexos.FormattingEnabled = true;
		this._LBSexos.Items.AddRange(new object[3] { "", "Masculino", "Femenino" });
		System.Windows.Forms.ListBox lBSexos = this._LBSexos;
		location = new System.Drawing.Point(202, 13);
		lBSexos.Location = location;
		this._LBSexos.Name = "LBSexos";
		System.Windows.Forms.ListBox lBSexos2 = this._LBSexos;
		size = new System.Drawing.Size(57, 121);
		lBSexos2.Size = size;
		this._LBSexos.TabIndex = 145;
		this._LBSexos.Visible = false;
		this._LBPeriodosH.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._LBPeriodosH.FormattingEnabled = true;
		this._LBPeriodosH.Items.AddRange(new object[9] { "", "Días", "Día", "Semanas", "Semana", "Meses", "Mes", "Años", "Año" });
		System.Windows.Forms.ListBox lBPeriodosH = this._LBPeriodosH;
		location = new System.Drawing.Point(101, 13);
		lBPeriodosH.Location = location;
		this._LBPeriodosH.Name = "LBPeriodosH";
		System.Windows.Forms.ListBox lBPeriodosH2 = this._LBPeriodosH;
		size = new System.Drawing.Size(57, 121);
		lBPeriodosH2.Size = size;
		this._LBPeriodosH.TabIndex = 144;
		this._LBPeriodosH.Visible = false;
		this.Label42.AutoSize = true;
		this.Label42.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label87 = this.Label42;
		location = new System.Drawing.Point(11, 0);
		label87.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label88 = this.Label42;
		size = new System.Drawing.Size(132, 13);
		label88.Size = size;
		this.Label42.TabIndex = 143;
		this.Label42.Text = "Valores de Referencia";
		this.LCodigo.AutoSize = true;
		System.Windows.Forms.Label lCodigo = this.LCodigo;
		location = new System.Drawing.Point(642, 701);
		lCodigo.Location = location;
		this.LCodigo.Name = "LCodigo";
		System.Windows.Forms.Label lCodigo2 = this.LCodigo;
		size = new System.Drawing.Size(13, 13);
		lCodigo2.Size = size;
		this.LCodigo.TabIndex = 74;
		this.LCodigo.Text = "?";
		this.LCodigo.Visible = false;
		this.PMetodo.BackColor = System.Drawing.Color.Transparent;
		this.PMetodo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PMetodo.Controls.Add(this.CheckBox2);
		this.PMetodo.Controls.Add(this.CheckBox3);
		this.PMetodo.Controls.Add(this._TBMetodo);
		this.PMetodo.Controls.Add(this.Label8);
		System.Windows.Forms.Panel pMetodo = this.PMetodo;
		location = new System.Drawing.Point(653, 409);
		pMetodo.Location = location;
		this.PMetodo.Name = "PMetodo";
		System.Windows.Forms.Panel pMetodo2 = this.PMetodo;
		size = new System.Drawing.Size(350, 25);
		pMetodo2.Size = size;
		this.PMetodo.TabIndex = 81;
		this.PMetodo.Visible = false;
		this.CheckBox2.AutoSize = true;
		this.CheckBox2.Enabled = false;
		this.CheckBox2.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox3 = this.CheckBox2;
		location = new System.Drawing.Point(17, 71);
		checkBox3.Location = location;
		this.CheckBox2.Name = "CheckBox2";
		System.Windows.Forms.CheckBox checkBox4 = this.CheckBox2;
		size = new System.Drawing.Size(224, 17);
		checkBox4.Size = size;
		this.CheckBox2.TabIndex = 85;
		this.CheckBox2.Text = "Replicar en equivalentes al Grabar";
		this.CheckBox2.UseVisualStyleBackColor = true;
		this.CheckBox3.AutoSize = true;
		this.CheckBox3.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CheckBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox5 = this.CheckBox3;
		location = new System.Drawing.Point(144, 64);
		checkBox5.Location = location;
		this.CheckBox3.Name = "CheckBox3";
		System.Windows.Forms.CheckBox checkBox6 = this.CheckBox3;
		size = new System.Drawing.Size(181, 17);
		checkBox6.Size = size;
		this.CheckBox3.TabIndex = 74;
		this.CheckBox3.Text = "mostrar nombre en edición";
		this.CheckBox3.UseVisualStyleBackColor = true;
		this.CheckBox3.Visible = false;
		this._TBMetodo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBMetodo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBMetodo = this._TBMetodo;
		location = new System.Drawing.Point(93, 1);
		tBMetodo.Location = location;
		this._TBMetodo.Name = "TBMetodo";
		System.Windows.Forms.TextBox tBMetodo2 = this._TBMetodo;
		size = new System.Drawing.Size(246, 21);
		tBMetodo2.Size = size;
		this._TBMetodo.TabIndex = 21;
		this.Label8.AutoSize = true;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label89 = this.Label8;
		location = new System.Drawing.Point(11, 4);
		label89.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label90 = this.Label8;
		size = new System.Drawing.Size(48, 13);
		label90.Size = size;
		this.Label8.TabIndex = 20;
		this.Label8.Text = "Método";
		this.PTexto.BackColor = System.Drawing.Color.Transparent;
		this.PTexto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PTexto.Controls.Add(this.TabControl1);
		System.Windows.Forms.Panel pTexto = this.PTexto;
		location = new System.Drawing.Point(653, 571);
		pTexto.Location = location;
		this.PTexto.Name = "PTexto";
		System.Windows.Forms.Panel pTexto2 = this.PTexto;
		size = new System.Drawing.Size(350, 68);
		pTexto2.Size = size;
		this.PTexto.TabIndex = 82;
		this.PTexto.Visible = false;
		this.TabControl1.Controls.Add(this.TabPage1);
		this.TabControl1.Controls.Add(this.TabPage2);
		this.TabControl1.Controls.Add(this.TabPage3);
		this.TabControl1.Controls.Add(this.TabPage4);
		System.Windows.Forms.TabControl tabControl = this.TabControl1;
		location = new System.Drawing.Point(0, 0);
		tabControl.Location = location;
		this.TabControl1.Name = "TabControl1";
		this.TabControl1.SelectedIndex = 0;
		System.Windows.Forms.TabControl tabControl2 = this.TabControl1;
		size = new System.Drawing.Size(346, 68);
		tabControl2.Size = size;
		this.TabControl1.TabIndex = 144;
		this.TabPage1.Controls.Add(this._TBTitulo);
		System.Windows.Forms.TabPage tabPage = this.TabPage1;
		location = new System.Drawing.Point(4, 22);
		tabPage.Location = location;
		this.TabPage1.Name = "TabPage1";
		System.Windows.Forms.TabPage tabPage2 = this.TabPage1;
		System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding(3);
		tabPage2.Padding = padding;
		System.Windows.Forms.TabPage tabPage3 = this.TabPage1;
		size = new System.Drawing.Size(338, 42);
		tabPage3.Size = size;
		this.TabPage1.TabIndex = 0;
		this.TabPage1.Text = "Título";
		this.TabPage1.UseVisualStyleBackColor = true;
		this._TBTitulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBTitulo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTitulo = this._TBTitulo;
		location = new System.Drawing.Point(4, 4);
		tBTitulo.Location = location;
		this._TBTitulo.MaxLength = 50;
		this._TBTitulo.Name = "TBTitulo";
		System.Windows.Forms.TextBox tBTitulo2 = this._TBTitulo;
		size = new System.Drawing.Size(246, 21);
		tBTitulo2.Size = size;
		this._TBTitulo.TabIndex = 86;
		this.TabPage2.Controls.Add(this._TBSubTitulo);
		System.Windows.Forms.TabPage tabPage4 = this.TabPage2;
		location = new System.Drawing.Point(4, 22);
		tabPage4.Location = location;
		this.TabPage2.Name = "TabPage2";
		System.Windows.Forms.TabPage tabPage5 = this.TabPage2;
		padding = new System.Windows.Forms.Padding(3);
		tabPage5.Padding = padding;
		System.Windows.Forms.TabPage tabPage6 = this.TabPage2;
		size = new System.Drawing.Size(338, 42);
		tabPage6.Size = size;
		this.TabPage2.TabIndex = 1;
		this.TabPage2.Text = "SubTítulo";
		this.TabPage2.UseVisualStyleBackColor = true;
		this._TBSubTitulo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBSubTitulo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSubTitulo = this._TBSubTitulo;
		location = new System.Drawing.Point(4, 4);
		tBSubTitulo.Location = location;
		this._TBSubTitulo.MaxLength = 50;
		this._TBSubTitulo.Name = "TBSubTitulo";
		System.Windows.Forms.TextBox tBSubTitulo2 = this._TBSubTitulo;
		size = new System.Drawing.Size(246, 21);
		tBSubTitulo2.Size = size;
		this._TBSubTitulo.TabIndex = 91;
		this.TabPage3.Controls.Add(this._TBTexto);
		System.Windows.Forms.TabPage tabPage7 = this.TabPage3;
		location = new System.Drawing.Point(4, 22);
		tabPage7.Location = location;
		this.TabPage3.Name = "TabPage3";
		System.Windows.Forms.TabPage tabPage8 = this.TabPage3;
		size = new System.Drawing.Size(338, 42);
		tabPage8.Size = size;
		this.TabPage3.TabIndex = 2;
		this.TabPage3.Text = "Texto";
		this.TabPage3.UseVisualStyleBackColor = true;
		this._TBTexto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBTexto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTexto = this._TBTexto;
		location = new System.Drawing.Point(4, 4);
		tBTexto.Location = location;
		this._TBTexto.MaxLength = 200;
		this._TBTexto.Multiline = true;
		this._TBTexto.Name = "TBTexto";
		System.Windows.Forms.TextBox tBTexto2 = this._TBTexto;
		size = new System.Drawing.Size(328, 32);
		tBTexto2.Size = size;
		this._TBTexto.TabIndex = 21;
		this.TabPage4.Controls.Add(this._TBPie);
		System.Windows.Forms.TabPage tabPage9 = this.TabPage4;
		location = new System.Drawing.Point(4, 22);
		tabPage9.Location = location;
		this.TabPage4.Name = "TabPage4";
		System.Windows.Forms.TabPage tabPage10 = this.TabPage4;
		size = new System.Drawing.Size(338, 42);
		tabPage10.Size = size;
		this.TabPage4.TabIndex = 3;
		this.TabPage4.Text = "Pie";
		this.TabPage4.UseVisualStyleBackColor = true;
		this._TBPie.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBPie.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPie = this._TBPie;
		location = new System.Drawing.Point(4, 4);
		tBPie.Location = location;
		this._TBPie.MaxLength = 100;
		this._TBPie.Multiline = true;
		this._TBPie.Name = "TBPie";
		System.Windows.Forms.TextBox tBPie2 = this._TBPie;
		size = new System.Drawing.Size(328, 32);
		tBPie2.Size = size;
		this._TBPie.TabIndex = 87;
		this.PBorde.BackColor = System.Drawing.Color.Transparent;
		this.PBorde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PBorde.Controls.Add(this._CBEstilo);
		this.PBorde.Controls.Add(this.Label56);
		this.PBorde.Controls.Add(this.Label55);
		this.PBorde.Controls.Add(this._TBAlto);
		this.PBorde.Controls.Add(this.CheckBox6);
		this.PBorde.Controls.Add(this.CheckBox7);
		this.PBorde.Controls.Add(this._TBAncho);
		this.PBorde.Controls.Add(this.Label53);
		System.Windows.Forms.Panel pBorde = this.PBorde;
		location = new System.Drawing.Point(653, 638);
		pBorde.Location = location;
		this.PBorde.Name = "PBorde";
		System.Windows.Forms.Panel pBorde2 = this.PBorde;
		size = new System.Drawing.Size(350, 31);
		pBorde2.Size = size;
		this.PBorde.TabIndex = 83;
		this.PBorde.Visible = false;
		this._CBEstilo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEstilo.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEstilo.FormattingEnabled = true;
		this._CBEstilo.Items.AddRange(new object[3] { "", "continuo", "punteado" });
		System.Windows.Forms.ComboBox cBEstilo = this._CBEstilo;
		location = new System.Drawing.Point(93, 4);
		cBEstilo.Location = location;
		this._CBEstilo.Name = "CBEstilo";
		System.Windows.Forms.ComboBox cBEstilo2 = this._CBEstilo;
		size = new System.Drawing.Size(78, 21);
		cBEstilo2.Size = size;
		this._CBEstilo.TabIndex = 90;
		this.Label56.AutoSize = true;
		this.Label56.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label91 = this.Label56;
		location = new System.Drawing.Point(259, 4);
		label91.Location = location;
		this.Label56.Name = "Label56";
		System.Windows.Forms.Label label92 = this.Label56;
		size = new System.Drawing.Size(42, 13);
		label92.Size = size;
		this.Label56.TabIndex = 89;
		this.Label56.Text = "Ancho";
		this.Label55.AutoSize = true;
		this.Label55.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label93 = this.Label55;
		location = new System.Drawing.Point(188, 4);
		label93.Location = location;
		this.Label55.Name = "Label55";
		System.Windows.Forms.Label label94 = this.Label55;
		size = new System.Drawing.Size(29, 13);
		label94.Size = size;
		this.Label55.TabIndex = 88;
		this.Label55.Text = "Alto";
		this._TBAlto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAlto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAlto = this._TBAlto;
		location = new System.Drawing.Point(219, 4);
		tBAlto.Location = location;
		this._TBAlto.MaxLength = 3;
		this._TBAlto.Name = "TBAlto";
		System.Windows.Forms.TextBox tBAlto2 = this._TBAlto;
		size = new System.Drawing.Size(36, 21);
		tBAlto2.Size = size;
		this._TBAlto.TabIndex = 86;
		this._TBAlto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CheckBox6.AutoSize = true;
		this.CheckBox6.Enabled = false;
		this.CheckBox6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox7 = this.CheckBox6;
		location = new System.Drawing.Point(17, 71);
		checkBox7.Location = location;
		this.CheckBox6.Name = "CheckBox6";
		System.Windows.Forms.CheckBox checkBox8 = this.CheckBox6;
		size = new System.Drawing.Size(224, 17);
		checkBox8.Size = size;
		this.CheckBox6.TabIndex = 85;
		this.CheckBox6.Text = "Replicar en equivalentes al Grabar";
		this.CheckBox6.UseVisualStyleBackColor = true;
		this.CheckBox7.AutoSize = true;
		this.CheckBox7.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this.CheckBox7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox checkBox9 = this.CheckBox7;
		location = new System.Drawing.Point(144, 64);
		checkBox9.Location = location;
		this.CheckBox7.Name = "CheckBox7";
		System.Windows.Forms.CheckBox checkBox10 = this.CheckBox7;
		size = new System.Drawing.Size(181, 17);
		checkBox10.Size = size;
		this.CheckBox7.TabIndex = 74;
		this.CheckBox7.Text = "mostrar nombre en edición";
		this.CheckBox7.UseVisualStyleBackColor = true;
		this.CheckBox7.Visible = false;
		this._TBAncho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAncho.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAncho = this._TBAncho;
		location = new System.Drawing.Point(303, 4);
		tBAncho.Location = location;
		this._TBAncho.MaxLength = 3;
		this._TBAncho.Name = "TBAncho";
		System.Windows.Forms.TextBox tBAncho2 = this._TBAncho;
		size = new System.Drawing.Size(36, 21);
		tBAncho2.Size = size;
		this._TBAncho.TabIndex = 21;
		this._TBAncho.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label53.AutoSize = true;
		this.Label53.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label95 = this.Label53;
		location = new System.Drawing.Point(11, 4);
		label95.Location = location;
		this.Label53.Name = "Label53";
		System.Windows.Forms.Label label96 = this.Label53;
		size = new System.Drawing.Size(41, 13);
		label96.Size = size;
		this.Label53.TabIndex = 20;
		this.Label53.Text = "Borde";
		this._BDesmarcar.BackColor = System.Drawing.Color.GhostWhite;
		this._BDesmarcar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
		System.Windows.Forms.Button bDesmarcar = this._BDesmarcar;
		location = new System.Drawing.Point(935, 674);
		bDesmarcar.Location = location;
		this._BDesmarcar.Name = "BDesmarcar";
		System.Windows.Forms.Button bDesmarcar2 = this._BDesmarcar;
		size = new System.Drawing.Size(68, 22);
		bDesmarcar2.Size = size;
		this._BDesmarcar.TabIndex = 84;
		this._BDesmarcar.Text = "Desmarcar";
		this._BDesmarcar.UseVisualStyleBackColor = false;
		this.POpciones.BackColor = System.Drawing.Color.Transparent;
		this.POpciones.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.POpciones.Controls.Add(this._CHImprimibleB);
		this.POpciones.Controls.Add(this._CHAbs);
		this.POpciones.Controls.Add(this._CHValidableB);
		this.POpciones.Controls.Add(this._CHValidable0);
		System.Windows.Forms.Panel pOpciones = this.POpciones;
		location = new System.Drawing.Point(653, 181);
		pOpciones.Location = location;
		this.POpciones.Name = "POpciones";
		System.Windows.Forms.Panel pOpciones2 = this.POpciones;
		size = new System.Drawing.Size(350, 20);
		pOpciones2.Size = size;
		this.POpciones.TabIndex = 94;
		this.POpciones.Visible = false;
		this._CHImprimibleB.AutoSize = true;
		this._CHImprimibleB.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHImprimibleB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHImprimibleB = this._CHImprimibleB;
		location = new System.Drawing.Point(77, 1);
		cHImprimibleB.Location = location;
		this._CHImprimibleB.Name = "CHImprimibleB";
		System.Windows.Forms.CheckBox cHImprimibleB2 = this._CHImprimibleB;
		size = new System.Drawing.Size(102, 17);
		cHImprimibleB2.Size = size;
		this._CHImprimibleB.TabIndex = 110;
		this._CHImprimibleB.Text = "imprim. si=\"\"";
		this._CHImprimibleB.UseVisualStyleBackColor = true;
		this._CHValidableB.AutoSize = true;
		this._CHValidableB.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHValidableB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHValidableB = this._CHValidableB;
		location = new System.Drawing.Point(182, 1);
		cHValidableB.Location = location;
		this._CHValidableB.Name = "CHValidableB";
		System.Windows.Forms.CheckBox cHValidableB2 = this._CHValidableB;
		size = new System.Drawing.Size(79, 17);
		cHValidableB2.Size = size;
		this._CHValidableB.TabIndex = 95;
		this._CHValidableB.Text = "val. si=\"\"";
		this._CHValidableB.UseVisualStyleBackColor = true;
		this._CHValidable0.AutoSize = true;
		this._CHValidable0.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
		this._CHValidable0.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.CheckBox cHValidable = this._CHValidable0;
		location = new System.Drawing.Point(263, 1);
		cHValidable.Location = location;
		this._CHValidable0.Name = "CHValidable0";
		System.Windows.Forms.CheckBox cHValidable2 = this._CHValidable0;
		size = new System.Drawing.Size(76, 17);
		cHValidable2.Size = size;
		this._CHValidable0.TabIndex = 94;
		this._CHValidable0.Text = "val. si=0";
		this._CHValidable0.UseVisualStyleBackColor = true;
		this.TCFormula.Controls.Add(this.TabPage5);
		this.TCFormula.Controls.Add(this.TabPage6);
		this.TCFormula.Controls.Add(this.TabPage7);
		this.TCFormula.Controls.Add(this.TabPage8);
		this.TCFormula.Controls.Add(this.TabPage9);
		this.TCFormula.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TabControl tCFormula = this.TCFormula;
		location = new System.Drawing.Point(-1, 83);
		tCFormula.Location = location;
		this.TCFormula.Name = "TCFormula";
		this.TCFormula.SelectedIndex = 0;
		System.Windows.Forms.TabControl tCFormula2 = this.TCFormula;
		size = new System.Drawing.Size(350, 98);
		tCFormula2.Size = size;
		this.TCFormula.SizeMode = System.Windows.Forms.TabSizeMode.FillToRight;
		this.TCFormula.TabIndex = 110;
		this.TCFormula.Visible = false;
		this.TabPage5.Controls.Add(this._TBPrincipal);
		System.Windows.Forms.TabPage tabPage11 = this.TabPage5;
		location = new System.Drawing.Point(4, 22);
		tabPage11.Location = location;
		this.TabPage5.Name = "TabPage5";
		System.Windows.Forms.TabPage tabPage12 = this.TabPage5;
		padding = new System.Windows.Forms.Padding(3);
		tabPage12.Padding = padding;
		System.Windows.Forms.TabPage tabPage13 = this.TabPage5;
		size = new System.Drawing.Size(342, 72);
		tabPage13.Size = size;
		this.TabPage5.TabIndex = 0;
		this.TabPage5.Text = "Principal";
		this.TabPage5.UseVisualStyleBackColor = true;
		this.TabPage6.Controls.Add(this._TBSecundaria);
		System.Windows.Forms.TabPage tabPage14 = this.TabPage6;
		location = new System.Drawing.Point(4, 22);
		tabPage14.Location = location;
		this.TabPage6.Name = "TabPage6";
		System.Windows.Forms.TabPage tabPage15 = this.TabPage6;
		padding = new System.Windows.Forms.Padding(3);
		tabPage15.Padding = padding;
		System.Windows.Forms.TabPage tabPage16 = this.TabPage6;
		size = new System.Drawing.Size(342, 72);
		tabPage16.Size = size;
		this.TabPage6.TabIndex = 1;
		this.TabPage6.Text = "Secundaria";
		this.TabPage6.UseVisualStyleBackColor = true;
		this.TabPage7.Controls.Add(this._TBCondicion);
		System.Windows.Forms.TabPage tabPage17 = this.TabPage7;
		location = new System.Drawing.Point(4, 22);
		tabPage17.Location = location;
		this.TabPage7.Name = "TabPage7";
		System.Windows.Forms.TabPage tabPage18 = this.TabPage7;
		size = new System.Drawing.Size(342, 72);
		tabPage18.Size = size;
		this.TabPage7.TabIndex = 2;
		this.TabPage7.Text = "Condición";
		this.TabPage7.UseVisualStyleBackColor = true;
		this.TabPage8.Controls.Add(this._CBDestino);
		this.TabPage8.Controls.Add(this.Label57);
		this.TabPage8.Controls.Add(this._TBAlternativa);
		System.Windows.Forms.TabPage tabPage19 = this.TabPage8;
		location = new System.Drawing.Point(4, 22);
		tabPage19.Location = location;
		this.TabPage8.Name = "TabPage8";
		System.Windows.Forms.TabPage tabPage20 = this.TabPage8;
		size = new System.Drawing.Size(342, 72);
		tabPage20.Size = size;
		this.TabPage8.TabIndex = 3;
		this.TabPage8.Text = "Alternativa";
		this.TabPage8.UseVisualStyleBackColor = true;
		this._TBPrincipal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBPrincipal.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPrincipal = this._TBPrincipal;
		location = new System.Drawing.Point(0, 0);
		tBPrincipal.Location = location;
		this._TBPrincipal.MaxLength = 200;
		this._TBPrincipal.Multiline = true;
		this._TBPrincipal.Name = "TBPrincipal";
		System.Windows.Forms.TextBox tBPrincipal2 = this._TBPrincipal;
		size = new System.Drawing.Size(342, 72);
		tBPrincipal2.Size = size;
		this._TBPrincipal.TabIndex = 22;
		this._TBSecundaria.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBSecundaria.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBSecundaria = this._TBSecundaria;
		location = new System.Drawing.Point(0, 0);
		tBSecundaria.Location = location;
		this._TBSecundaria.MaxLength = 200;
		this._TBSecundaria.Multiline = true;
		this._TBSecundaria.Name = "TBSecundaria";
		System.Windows.Forms.TextBox tBSecundaria2 = this._TBSecundaria;
		size = new System.Drawing.Size(342, 72);
		tBSecundaria2.Size = size;
		this._TBSecundaria.TabIndex = 23;
		this._TBCondicion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBCondicion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBCondicion = this._TBCondicion;
		location = new System.Drawing.Point(0, 0);
		tBCondicion.Location = location;
		this._TBCondicion.MaxLength = 200;
		this._TBCondicion.Multiline = true;
		this._TBCondicion.Name = "TBCondicion";
		System.Windows.Forms.TextBox tBCondicion2 = this._TBCondicion;
		size = new System.Drawing.Size(342, 72);
		tBCondicion2.Size = size;
		this._TBCondicion.TabIndex = 105;
		this.TabPage9.Controls.Add(this._TBEquivalencias);
		System.Windows.Forms.TabPage tabPage21 = this.TabPage9;
		location = new System.Drawing.Point(4, 22);
		tabPage21.Location = location;
		this.TabPage9.Name = "TabPage9";
		System.Windows.Forms.TabPage tabPage22 = this.TabPage9;
		size = new System.Drawing.Size(342, 72);
		tabPage22.Size = size;
		this.TabPage9.TabIndex = 4;
		this.TabPage9.Text = "Equivalencias";
		this.TabPage9.UseVisualStyleBackColor = true;
		this._TBEquivalencias.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBEquivalencias.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEquivalencias = this._TBEquivalencias;
		location = new System.Drawing.Point(0, 0);
		tBEquivalencias.Location = location;
		this._TBEquivalencias.MaxLength = 200;
		this._TBEquivalencias.Multiline = true;
		this._TBEquivalencias.Name = "TBEquivalencias";
		System.Windows.Forms.TextBox tBEquivalencias2 = this._TBEquivalencias;
		size = new System.Drawing.Size(342, 72);
		tBEquivalencias2.Size = size;
		this._TBEquivalencias.TabIndex = 24;
		this._CBDestino.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBDestino.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBDestino.FormattingEnabled = true;
		this._CBDestino.Items.AddRange(new object[3] { "", "resultado", "Nota" });
		System.Windows.Forms.ComboBox cBDestino = this._CBDestino;
		location = new System.Drawing.Point(90, 46);
		cBDestino.Location = location;
		this._CBDestino.Name = "CBDestino";
		System.Windows.Forms.ComboBox cBDestino2 = this._CBDestino;
		size = new System.Drawing.Size(163, 21);
		cBDestino2.Size = size;
		this._CBDestino.TabIndex = 107;
		this.Label57.AutoSize = true;
		System.Windows.Forms.Label label97 = this.Label57;
		location = new System.Drawing.Point(66, 50);
		label97.Location = location;
		this.Label57.Name = "Label57";
		System.Windows.Forms.Label label98 = this.Label57;
		size = new System.Drawing.Size(21, 13);
		label98.Size = size;
		this.Label57.TabIndex = 106;
		this.Label57.Text = "en";
		this._TBAlternativa.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAlternativa.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAlternativa = this._TBAlternativa;
		location = new System.Drawing.Point(0, 0);
		tBAlternativa.Location = location;
		this._TBAlternativa.MaxLength = 100;
		this._TBAlternativa.Multiline = true;
		this._TBAlternativa.Name = "TBAlternativa";
		System.Windows.Forms.TextBox tBAlternativa2 = this._TBAlternativa;
		size = new System.Drawing.Size(342, 40);
		tBAlternativa2.Size = size;
		this._TBAlternativa.TabIndex = 105;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(6f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 723);
		this.ClientSize = size;
		this.ControlBox = false;
		this.Controls.Add(this.POpciones);
		this.Controls.Add(this._BDesmarcar);
		this.Controls.Add(this._BRecodificar);
		this.Controls.Add(this.PBorde);
		this.Controls.Add(this.PTexto);
		this.Controls.Add(this._BQuitar);
		this.Controls.Add(this._BPegar);
		this.Controls.Add(this._BAgElemento);
		this.Controls.Add(this.PMetodo);
		this.Controls.Add(this._BCopiar);
		this.Controls.Add(this.PResultado);
		this.Controls.Add(this.LCodigo);
		this.Controls.Add(this.PUnidad);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.Panel3);
		this.Controls.Add(this.LPropiedades);
		this.Controls.Add(this.PDefinicion);
		this.Controls.Add(this._Panel1);
		this.Controls.Add(this.Panel4);
		this.Controls.Add(this.PReferencia);
		this.Controls.Add(this.PPrestacion);
		this.Controls.Add(this.LExamen);
		this.KeyPreview = true;
		this.Name = "Ventana_FormatoInformeCE";
		this.Opacity = 0.95;
		this.ShowInTaskbar = false;
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this._Panel1.ResumeLayout(false);
		this.PDefinicion.ResumeLayout(false);
		this.PDefinicion.PerformLayout();
		this.PPrestacion.ResumeLayout(false);
		this.PPrestacion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVReferencias).EndInit();
		this.PResultado.ResumeLayout(false);
		this.PResultado.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVPRedefinidos).EndInit();
		this.Panel3.ResumeLayout(false);
		this.Panel4.ResumeLayout(false);
		this.PUnidad.ResumeLayout(false);
		this.PUnidad.PerformLayout();
		this.PReferencia.ResumeLayout(false);
		this.PReferencia.PerformLayout();
		this.PMetodo.ResumeLayout(false);
		this.PMetodo.PerformLayout();
		this.PTexto.ResumeLayout(false);
		this.TabControl1.ResumeLayout(false);
		this.TabPage1.ResumeLayout(false);
		this.TabPage1.PerformLayout();
		this.TabPage2.ResumeLayout(false);
		this.TabPage2.PerformLayout();
		this.TabPage3.ResumeLayout(false);
		this.TabPage3.PerformLayout();
		this.TabPage4.ResumeLayout(false);
		this.TabPage4.PerformLayout();
		this.PBorde.ResumeLayout(false);
		this.PBorde.PerformLayout();
		this.POpciones.ResumeLayout(false);
		this.POpciones.PerformLayout();
		this.TCFormula.ResumeLayout(false);
		this.TabPage5.ResumeLayout(false);
		this.TabPage5.PerformLayout();
		this.TabPage6.ResumeLayout(false);
		this.TabPage6.PerformLayout();
		this.TabPage7.ResumeLayout(false);
		this.TabPage7.PerformLayout();
		this.TabPage8.ResumeLayout(false);
		this.TabPage8.PerformLayout();
		this.TabPage9.ResumeLayout(false);
		this.TabPage9.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Formatos_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		posicionx = new int[61];
		posiciony = new int[61];
		posicioni = new int[61];
		posicionp = new int[61];
		estructura = new string[61];
		ecolor = new Color[61];
		ecodigo = new string[61];
		enombre = new string[61];
		esigla = new string[61];
		einforme = new string[61];
		hab = new byte[61];
		inf = new byte[61];
		abs = new byte[61];
		va0 = new byte[61];
		vab = new byte[61];
		imb = new byte[61];
		enc = new byte[61];
		etipores = new string[61];
		edecimales = new byte[61];
		ecarlinea = new byte[61];
		epredet = new string[61];
		erutaimg = new string[61];
		etamimg = new byte[61];
		eprincipal = new string[61];
		esecundaria = new string[61];
		econdicion = new string[61];
		ealternativa = new string[61];
		eequivalencias = new string[61];
		edestino = new string[61];
		eunidad = new string[61];
		emetodo = new string[61];
		etexto = new string[61];
		etitulo = new string[61];
		esubtitulo = new string[61];
		epie = new string[61];
		eborde = new string[61];
		ereferencia = new string[61, 51];
		predefpos = new byte[61, 101];
		predefres = new string[61, 101];
		LeerColumnas();
		LeerEstructuras();
		LeerElementos(LCodigo.Text);
		LeerDefiniciones();
		LPropiedades.Text = "Propiedades";
		PDefinicion.Visible = false;
		PPrestacion.Visible = false;
		POpciones.Visible = false;
		PResultado.Visible = false;
		PUnidad.Visible = false;
		PMetodo.Visible = false;
		PReferencia.Visible = false;
		PTexto.Visible = false;
		PBorde.Visible = false;
	}

	private void Formatos_FormClosed(object sender, FormClosedEventArgs e)
	{
		Dispose();
	}

	private void Formatos_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 27)
		{
			if (LBExamenes.Visible)
			{
				LBExamenes.Visible = false;
			}
			if (LBPeriodosD.Visible)
			{
				LBPeriodosD.Visible = false;
			}
			if (LBPeriodosH.Visible)
			{
				LBPeriodosH.Visible = false;
			}
			if (LBSexos.Visible)
			{
				LBSexos.Visible = false;
			}
		}
	}

	private void LeerColumnas()
	{
		DataGridView dGVReferencias = DGVReferencias;
		dGVReferencias.Columns.Clear();
		dGVReferencias.Columns.Add("desde", "n");
		dGVReferencias.Columns[0].Width = 30;
		dGVReferencias.Columns.Add("periodod", "desde");
		dGVReferencias.Columns[1].Width = 40;
		DataGridViewButtonColumn dataGridViewButtonColumn = new DataGridViewButtonColumn();
		dataGridViewButtonColumn.Name = "AgregarD";
		dataGridViewButtonColumn.HeaderText = "+";
		dGVReferencias.Columns.Add(dataGridViewButtonColumn);
		dGVReferencias.Columns[2].Width = 20;
		dGVReferencias.Columns.Add("hasta", "n");
		dGVReferencias.Columns[3].Width = 30;
		dGVReferencias.Columns.Add("periodoh", "hasta");
		dGVReferencias.Columns[4].Width = 40;
		DataGridViewButtonColumn dataGridViewButtonColumn2 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn2.Name = "AgregarH";
		dataGridViewButtonColumn2.HeaderText = "+";
		dGVReferencias.Columns.Add(dataGridViewButtonColumn2);
		dGVReferencias.Columns[5].Width = 20;
		dGVReferencias.Columns.Add("Sexo", "Sexo");
		dGVReferencias.Columns[6].Width = 60;
		DataGridViewButtonColumn dataGridViewButtonColumn3 = new DataGridViewButtonColumn();
		dataGridViewButtonColumn3.Name = "Sexo";
		dataGridViewButtonColumn3.HeaderText = "+";
		dGVReferencias.Columns.Add(dataGridViewButtonColumn3);
		dGVReferencias.Columns[7].Width = 20;
		dGVReferencias.Columns.Add("Valor", "Valor");
		dGVReferencias.Columns[8].Width = 110;
		dGVReferencias.Columns.Add("R.Min", "R.Min");
		dGVReferencias.Columns[9].Width = 50;
		dGVReferencias.Columns.Add("R.Max", "R.Max");
		dGVReferencias.Columns[10].Width = 50;
		dGVReferencias.Columns.Add("A.Min", "A.Min");
		dGVReferencias.Columns[11].Width = 50;
		dGVReferencias.Columns.Add("A.Max", "A.Max");
		dGVReferencias.Columns[12].Width = 50;
		dGVReferencias.Columns.Add("C.Min", "C.Min");
		dGVReferencias.Columns[13].Width = 50;
		dGVReferencias.Columns.Add("C.Max", "C.Max");
		dGVReferencias.Columns[14].Width = 50;
		dGVReferencias.Columns.Add("linea", "#");
		dGVReferencias.Columns[15].Width = 25;
		dGVReferencias.Columns.Add("", "");
		dGVReferencias.Columns[16].Width = 20;
		dGVReferencias.Columns[16].ReadOnly = true;
		dGVReferencias.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVReferencias = null;
		DataGridView dGVPRedefinidos = DGVPRedefinidos;
		dGVPRedefinidos.Columns.Clear();
		dGVPRedefinidos.Columns.Add("Pos.", "Pos.");
		dGVPRedefinidos.Columns.Add("Resultado", "Resultado");
		dGVPRedefinidos.Columns[0].Width = 30;
		dGVPRedefinidos.Columns[1].Width = 272;
		dGVPRedefinidos.Columns.Add("", "");
		dGVPRedefinidos.Columns[2].Width = 20;
		dGVPRedefinidos.Columns[2].ReadOnly = true;
		dGVPRedefinidos.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVPRedefinidos = null;
	}

	private void LeerEstructuras()
	{
		CBEstructura.Items.Clear();
		CBEstructura.Items.Add("");
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT conjunto, contenido FROM elementosinfL WHERE seccion= 'X' GROUP BY conjunto, contenido ORDER BY contenido", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBEstructura.Items.Add(oleDbDataReader["contenido"].ToString());
				}
			}
		}
	}

	private void LeerComponente(int ele, bool parcial)
	{
		proceso = true;
		LPropiedades.Text = "Propiedades de Elemento  " + ele;
		if (ele == 0)
		{
			LPropiedades.Text = "Propiedades";
		}
		TBPosX.Text = Strings.Format(posicionx[ele], "000");
		TBPosY.Text = Strings.Format(posiciony[ele], "000");
		PDefinicion.Visible = true;
		if (Operators.CompareString(estructura[ele], "", TextCompare: false) == 0)
		{
			PPrestacion.Visible = true;
			POpciones.Visible = true;
			PResultado.Visible = true;
			PUnidad.Visible = true;
			PMetodo.Visible = true;
			PReferencia.Visible = true;
			PTexto.Visible = true;
			PBorde.Visible = true;
		}
		else
		{
			PPrestacion.Visible = true;
			POpciones.Visible = true;
			PResultado.Visible = true;
			PUnidad.Visible = true;
			PMetodo.Visible = true;
			PReferencia.Visible = true;
			PTexto.Visible = true;
			PBorde.Visible = true;
		}
		CBEstructura.Text = estructura[ele];
		TBCodigo.Text = ecodigo[ele];
		TBNombre.Text = enombre[ele];
		TBInforme.Text = einforme[ele];
		TBSigla.Text = esigla[ele];
		if (hab[ele] == 1)
		{
			CHHab.Checked = true;
		}
		else
		{
			CHHab.Checked = false;
		}
		if (inf[ele] == 1)
		{
			CHInforme.Checked = true;
		}
		else
		{
			CHInforme.Checked = false;
		}
		if (abs[ele] == 1)
		{
			CHAbs.Checked = true;
		}
		else
		{
			CHAbs.Checked = false;
		}
		if (va0[ele] == 1)
		{
			CHValidable0.Checked = true;
		}
		else
		{
			CHValidable0.Checked = false;
		}
		if (vab[ele] == 1)
		{
			CHValidableB.Checked = true;
		}
		else
		{
			CHValidableB.Checked = false;
		}
		if (imb[ele] == 1)
		{
			CHImprimibleB.Checked = true;
		}
		else
		{
			CHImprimibleB.Checked = false;
		}
		if (enc[ele] == 1)
		{
			CHEnc.Checked = true;
		}
		else
		{
			CHEnc.Checked = false;
		}
		CBFormato.Text = etipores[ele];
		CBDecimales.Text = Conversions.ToString(edecimales[ele]);
		TBPredeterminado.Text = epredet[ele];
		if (ecarlinea[ele] != 0)
		{
			CBCars.Text = Conversions.ToString(ecarlinea[ele]);
		}
		else
		{
			CBCars.Text = "";
		}
		if (etamimg[ele] != 0)
		{
			CBTamI.Text = Conversions.ToString(etamimg[ele]);
		}
		else
		{
			CBTamI.Text = "";
		}
		TBRutaI.Text = erutaimg[ele];
		TBPrincipal.Text = eprincipal[ele];
		TBSecundaria.Text = esecundaria[ele];
		TBCondicion.Text = econdicion[ele];
		TBAlternativa.Text = ealternativa[ele];
		CBDestino.Text = edestino[ele];
		TBEquivalencias.Text = eequivalencias[ele];
		checked
		{
			int num3;
			if (Operators.CompareString(CBFormato.Text, "", TextCompare: false) == 0)
			{
				LDecimales.Visible = false;
				CBDecimales.Visible = false;
				TBDecimales.Visible = false;
				LLineas.Visible = false;
				CBLineas.Visible = false;
				LCars.Visible = false;
				CBCars.Visible = false;
				lPredet.Visible = false;
				TBPredeterminado.Visible = false;
				LRutaI.Visible = false;
				TBRutaI.Visible = false;
				BRutaI.Visible = false;
				LTamI.Visible = false;
				CBTamI.Visible = false;
				LPorc.Visible = false;
				TCFormula.Visible = false;
				LPredefForm.Visible = false;
				DGVPRedefinidos.Visible = false;
				DGVPRedefinidos.Rows.Clear();
				int num = 0;
				int num2;
				do
				{
					predefpos[ele, num] = (byte)(num + 1);
					DGVPRedefinidos.Rows.Add(predefpos[ele, num], predefres[ele, num]);
					num++;
					num2 = num;
					num3 = 99;
				}
				while (num2 <= num3);
			}
			if (Operators.CompareString(CBFormato.Text, "Numérico", TextCompare: false) == 0)
			{
				LDecimales.Visible = true;
				CBDecimales.Visible = true;
				TBDecimales.Visible = true;
				LLineas.Visible = false;
				CBLineas.Visible = false;
				LCars.Visible = false;
				CBCars.Visible = false;
				lPredet.Visible = true;
				TBPredeterminado.Visible = true;
				LRutaI.Visible = false;
				TBRutaI.Visible = false;
				BRutaI.Visible = false;
				LTamI.Visible = false;
				CBTamI.Visible = false;
				LPorc.Visible = false;
				TCFormula.Visible = false;
				LPredefForm.Visible = false;
				DGVPRedefinidos.Visible = false;
			}
			if (Operators.CompareString(CBFormato.Text, "Texto", TextCompare: false) == 0)
			{
				LDecimales.Visible = false;
				CBDecimales.Visible = false;
				TBDecimales.Visible = false;
				LLineas.Visible = true;
				CBLineas.Visible = true;
				LCars.Visible = true;
				CBCars.Visible = true;
				lPredet.Visible = true;
				TBPredeterminado.Visible = true;
				LRutaI.Visible = false;
				TBRutaI.Visible = false;
				BRutaI.Visible = false;
				LTamI.Visible = false;
				CBTamI.Visible = false;
				LPorc.Visible = false;
				TCFormula.Visible = false;
				LPredefForm.Text = "Predefinidos";
				LPredefForm.Visible = true;
				DGVPRedefinidos.Visible = true;
				DGVPRedefinidos.Rows.Clear();
				int num4 = 0;
				int num5;
				do
				{
					if (predefpos[ele, num4] != 0)
					{
						DGVPRedefinidos.Rows.Add(predefpos[ele, num4], predefres[ele, num4]);
					}
					num4++;
					num5 = num4;
					num3 = 99;
				}
				while (num5 <= num3);
			}
			if (Operators.CompareString(CBFormato.Text, "Predefinido", TextCompare: false) == 0)
			{
				LDecimales.Visible = false;
				CBDecimales.Visible = false;
				TBDecimales.Visible = false;
				LLineas.Visible = true;
				CBLineas.Visible = true;
				LCars.Visible = true;
				CBCars.Visible = true;
				lPredet.Visible = true;
				TBPredeterminado.Visible = true;
				LRutaI.Visible = false;
				TBRutaI.Visible = false;
				BRutaI.Visible = false;
				LTamI.Visible = false;
				CBTamI.Visible = false;
				LPorc.Visible = false;
				TCFormula.Visible = false;
				DGVPRedefinidos.Visible = true;
				DGVPRedefinidos.Rows.Clear();
				int num6 = 0;
				int num7;
				do
				{
					if (predefpos[ele, num6] != 0)
					{
						DGVPRedefinidos.Rows.Add(predefpos[ele, num6], predefres[ele, num6]);
					}
					num6++;
					num7 = num6;
					num3 = 99;
				}
				while (num7 <= num3);
			}
			if (Operators.CompareString(CBFormato.Text, "Fórmula", TextCompare: false) == 0)
			{
				LDecimales.Visible = true;
				CBDecimales.Visible = true;
				TBDecimales.Visible = true;
				LLineas.Visible = false;
				CBLineas.Visible = false;
				LCars.Visible = false;
				CBCars.Visible = false;
				lPredet.Visible = true;
				TBPredeterminado.Visible = true;
				LRutaI.Visible = false;
				TBRutaI.Visible = false;
				BRutaI.Visible = false;
				LTamI.Visible = false;
				CBTamI.Visible = false;
				LPorc.Visible = false;
				TCFormula.Visible = true;
				LPredefForm.Text = "Fórmula";
				LPredefForm.Visible = true;
				DGVPRedefinidos.Visible = false;
			}
			if (Operators.CompareString(CBFormato.Text, "Imagen", TextCompare: false) == 0)
			{
				LDecimales.Visible = false;
				CBDecimales.Visible = false;
				TBDecimales.Visible = false;
				LLineas.Visible = false;
				CBLineas.Visible = false;
				LCars.Visible = false;
				CBCars.Visible = false;
				lPredet.Visible = false;
				TBPredeterminado.Visible = false;
				LRutaI.Visible = true;
				TBRutaI.Visible = true;
				BRutaI.Visible = true;
				LTamI.Visible = true;
				CBTamI.Visible = true;
				LPorc.Visible = true;
				TCFormula.Visible = false;
				LPredefForm.Visible = false;
				DGVPRedefinidos.Visible = false;
			}
			TBUnidad.Text = eunidad[ele];
			TBMetodo.Text = emetodo[ele];
			DGVReferencias.Rows.Clear();
			int num8 = 0;
			int num9;
			do
			{
				if (ereferencia[ele, num8] != null)
				{
					string[] array = ereferencia[ele, num8].Split(';');
					if (Information.UBound(array) == 11)
					{
						DGVReferencias.Rows.Add(array[0], array[1], "+", array[2], array[3], "+", array[4], "+", array[5], array[6], array[7], array[8], array[9], array[10], array[11], num8 + 1);
					}
					else
					{
						DGVReferencias.Rows.Add("", "", "+", "", "", "+", "", "+", "", "", "", "", "", "", "", num8 + 1);
					}
				}
				else
				{
					DGVReferencias.Rows.Add("", "", "+", "", "", "+", "", "+", "", "", "", "", "", "", "", num8 + 1);
				}
				num8++;
				num9 = num8;
				num3 = 49;
			}
			while (num9 <= num3);
			TBTexto.Text = etexto[ele];
			TBTitulo.Text = etitulo[ele];
			TBSubTitulo.Text = esubtitulo[ele];
			TBPie.Text = epie[ele];
			CBEstilo.Text = "";
			TBAlto.Text = "";
			TBAncho.Text = "";
			if (eborde[ele] != null)
			{
				string[] array2 = eborde[ele].Split(';');
				CBEstilo.Text = array2[0];
				if (Information.UBound(array2) >= 1)
				{
					TBAlto.Text = array2[1];
				}
				if (Information.UBound(array2) == 2)
				{
					TBAncho.Text = array2[2];
				}
			}
			proceso = false;
		}
	}

	private void LeerElementos(string codigo)
	{
		OcultarElementos();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesestL WHERE codigo= '" + codigo + "' ORDER BY elemento", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				int num = 0;
				if (oleDbDataReader.HasRows)
				{
					while (oleDbDataReader.Read())
					{
						elemento = Conversions.ToInteger(oleDbDataReader["elemento"]);
						posicionx[elemento] = Conversions.ToInteger(oleDbDataReader["posicionx"]);
						posiciony[elemento] = Conversions.ToInteger(oleDbDataReader["posiciony"]);
						posicioni[elemento] = Conversions.ToInteger(oleDbDataReader["posicioni"]);
						posicionp[elemento] = Conversions.ToInteger(oleDbDataReader["posicionp"]);
						MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
						colorelemento[elemento] = 1;
						int num2 = Conversions.ToInteger(oleDbDataReader["estructura"]);
						estructura[elemento] = NombreDe(num2);
						switch (num2)
						{
						case 0:
						case 10:
						{
							ref Color reference11 = ref ecolor[elemento];
							reference11 = Color.Aqua;
							break;
						}
						case 1:
						case 11:
						{
							ref Color reference10 = ref ecolor[elemento];
							reference10 = Color.Aquamarine;
							break;
						}
						case 2:
						case 12:
						{
							ref Color reference9 = ref ecolor[elemento];
							reference9 = Color.AntiqueWhite;
							break;
						}
						case 3:
						case 13:
						{
							ref Color reference8 = ref ecolor[elemento];
							reference8 = Color.Azure;
							break;
						}
						case 4:
						case 14:
						{
							ref Color reference7 = ref ecolor[elemento];
							reference7 = Color.AliceBlue;
							break;
						}
						case 5:
						case 15:
						{
							ref Color reference6 = ref ecolor[elemento];
							reference6 = Color.Bisque;
							break;
						}
						case 6:
						case 16:
						{
							ref Color reference5 = ref ecolor[elemento];
							reference5 = Color.LightCoral;
							break;
						}
						case 7:
						case 17:
						{
							ref Color reference4 = ref ecolor[elemento];
							reference4 = Color.CornflowerBlue;
							break;
						}
						case 8:
						case 18:
						{
							ref Color reference3 = ref ecolor[elemento];
							reference3 = Color.Cornsilk;
							break;
						}
						case 9:
						case 19:
						{
							ref Color reference2 = ref ecolor[elemento];
							reference2 = Color.LightYellow;
							break;
						}
						default:
						{
							ref Color reference = ref ecolor[elemento];
							reference = Color.Crimson;
							break;
						}
						}
						ecodigo[elemento] = oleDbDataReader["interno"].ToString();
						enombre[elemento] = Class4.NombreDe("examenesdefL", ecodigo[elemento]);
						einforme[elemento] = oleDbDataReader["informe"].ToString();
						esigla[elemento] = Class4.NombreDe("examenesdefL", ecodigo[elemento], "sigla");
						hab[elemento] = (byte)Conversions.ToInteger(oleDbDataReader["habilitado"]);
						string str = oleDbDataReader["comportamiento"].ToString();
						if (Operators.CompareString(Strings.Mid(str, 1, 1), "1", TextCompare: false) == 0)
						{
							inf[elemento] = 1;
						}
						else
						{
							inf[elemento] = 0;
						}
						if (Operators.CompareString(Strings.Mid(str, 2, 1), "1", TextCompare: false) == 0)
						{
							abs[elemento] = 1;
						}
						else
						{
							abs[elemento] = 0;
						}
						if (Operators.CompareString(Strings.Mid(str, 3, 1), "1", TextCompare: false) == 0)
						{
							va0[elemento] = 1;
						}
						else
						{
							va0[elemento] = 0;
						}
						if (Operators.CompareString(Strings.Mid(str, 4, 1), "1", TextCompare: false) == 0)
						{
							vab[elemento] = 1;
						}
						else
						{
							vab[elemento] = 0;
						}
						if (Operators.CompareString(Strings.Mid(str, 5, 1), "1", TextCompare: false) == 0)
						{
							imb[elemento] = 1;
						}
						else
						{
							imb[elemento] = 0;
						}
						if (Operators.CompareString(Strings.Mid(str, 6, 1), "1", TextCompare: false) == 0)
						{
							enc[elemento] = 1;
						}
						else
						{
							enc[elemento] = 0;
						}
						etipores[elemento] = oleDbDataReader["tipores"].ToString();
						edecimales[elemento] = Conversions.ToByte(oleDbDataReader["decimales"].ToString());
						ecarlinea[elemento] = Conversions.ToByte(oleDbDataReader["caracteres"].ToString());
						epredet[elemento] = oleDbDataReader["predeterminado"].ToString();
						string[] array = oleDbDataReader["imagen"].ToString().Split(';');
						erutaimg[elemento] = array[0];
						if (Information.UBound(array) == 1)
						{
							etamimg[elemento] = Conversions.ToByte(array[1]);
						}
						else
						{
							etamimg[elemento] = 0;
						}
						string[] array2 = oleDbDataReader["formula"].ToString().Split(';');
						eprincipal[elemento] = array2[0];
						if (Information.UBound(array2) >= 1)
						{
							esecundaria[elemento] = array2[1];
						}
						if (Information.UBound(array2) >= 2)
						{
							econdicion[elemento] = array2[2];
						}
						if (Information.UBound(array2) >= 3)
						{
							ealternativa[elemento] = array2[3];
						}
						if (Information.UBound(array2) >= 4)
						{
							eequivalencias[elemento] = array2[4];
						}
						if (Information.UBound(array2) >= 5)
						{
							edestino[elemento] = array2[5];
						}
						eunidad[elemento] = oleDbDataReader["unidad"].ToString();
						emetodo[elemento] = oleDbDataReader["metodo"].ToString();
						string[] array3 = oleDbDataReader["texto"].ToString().Split(';');
						etexto[elemento] = array3[0];
						if (Information.UBound(array3) >= 1)
						{
							etitulo[elemento] = array3[1];
						}
						if (Information.UBound(array3) >= 2)
						{
							esubtitulo[elemento] = array3[2];
						}
						if (Information.UBound(array3) >= 3)
						{
							epie[elemento] = array3[3];
						}
						eborde[elemento] = oleDbDataReader["borde"].ToString();
						int num3 = 0;
						int num4;
						int num5;
						do
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[num3 + 21])))
							{
								ereferencia[elemento, num3] = oleDbDataReader[num3 + 21].ToString();
							}
							num3++;
							num4 = num3;
							num5 = 49;
						}
						while (num4 <= num5);
						int num6 = 0;
						int num7;
						do
						{
							if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[num6 + 71])))
							{
								predefpos[elemento, num6] = (byte)(num6 + 1);
								predefres[elemento, num6] = oleDbDataReader[num6 + 71].ToString();
							}
							else
							{
								predefpos[elemento, num6] = (byte)(num6 + 1);
							}
							num6++;
							num7 = num6;
							num5 = 99;
						}
						while (num7 <= num5);
						MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
						num++;
					}
				}
				numero = num;
			}
		}
	}

	private void LeerDefiniciones()
	{
		LBExamenes.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT nombre FROM examenesdefL WHERE elementos<= 1 ORDER BY nombre", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					LBExamenes.Items.Add(oleDbDataReader["nombre"].ToString());
				}
			}
		}
	}

	public void OcultarElementos()
	{
		Button001.Visible = false;
		Button002.Visible = false;
		Button003.Visible = false;
		Button004.Visible = false;
		Button005.Visible = false;
		Button006.Visible = false;
		Button007.Visible = false;
		Button008.Visible = false;
		Button009.Visible = false;
		Button010.Visible = false;
		Button011.Visible = false;
		Button012.Visible = false;
		Button013.Visible = false;
		Button014.Visible = false;
		Button015.Visible = false;
		Button016.Visible = false;
		Button017.Visible = false;
		Button018.Visible = false;
		Button019.Visible = false;
		Button020.Visible = false;
		Button021.Visible = false;
		Button022.Visible = false;
		Button023.Visible = false;
		Button024.Visible = false;
		Button025.Visible = false;
		Button026.Visible = false;
		Button027.Visible = false;
		Button028.Visible = false;
		Button029.Visible = false;
		Button030.Visible = false;
		Button031.Visible = false;
		Button032.Visible = false;
		Button033.Visible = false;
		Button034.Visible = false;
		Button035.Visible = false;
		Button036.Visible = false;
		Button037.Visible = false;
		Button038.Visible = false;
		Button039.Visible = false;
		Button040.Visible = false;
		Button041.Visible = false;
		Button042.Visible = false;
		Button043.Visible = false;
		Button044.Visible = false;
		Button045.Visible = false;
		Button046.Visible = false;
		Button047.Visible = false;
		Button048.Visible = false;
		Button049.Visible = false;
		Button050.Visible = false;
		Button051.Visible = false;
		Button052.Visible = false;
		Button053.Visible = false;
		Button054.Visible = false;
		Button055.Visible = false;
		Button056.Visible = false;
		Button057.Visible = false;
		Button058.Visible = false;
		Button059.Visible = false;
		Button060.Visible = false;
	}

	private void MostrarElemento(int item, int corX, int corY)
	{
		checked
		{
			int num = corX - 1;
			int num2 = corY - 1;
			switch (item)
			{
			case 0:
			{
				Button000.Visible = true;
				Button button61 = Button000;
				Point location = new Point(num, num2);
				button61.Location = location;
				break;
			}
			case 1:
			{
				Button001.Visible = true;
				Button button60 = Button001;
				Point location = new Point(num, num2);
				button60.Location = location;
				Button001.BackColor = ecolor[item];
				Button001.Text = enombre[item];
				Button001.Focus();
				break;
			}
			case 2:
			{
				Button002.Visible = true;
				Button button59 = Button002;
				Point location = new Point(num, num2);
				button59.Location = location;
				Button002.BackColor = ecolor[item];
				Button002.Text = enombre[item];
				Button002.Focus();
				break;
			}
			case 3:
			{
				Button003.Visible = true;
				Button button58 = Button003;
				Point location = new Point(num, num2);
				button58.Location = location;
				Button003.BackColor = ecolor[item];
				Button003.Text = enombre[item];
				Button003.Focus();
				break;
			}
			case 4:
			{
				Button004.Visible = true;
				Button button57 = Button004;
				Point location = new Point(num, num2);
				button57.Location = location;
				Button004.BackColor = ecolor[item];
				Button004.Text = enombre[item];
				Button004.Focus();
				break;
			}
			case 5:
			{
				Button005.Visible = true;
				Button button56 = Button005;
				Point location = new Point(num, num2);
				button56.Location = location;
				Button005.BackColor = ecolor[item];
				Button005.Text = enombre[item];
				Button005.Focus();
				break;
			}
			case 6:
			{
				Button006.Visible = true;
				Button button55 = Button006;
				Point location = new Point(num, num2);
				button55.Location = location;
				Button006.BackColor = ecolor[item];
				Button006.Text = enombre[item];
				Button006.Focus();
				break;
			}
			case 7:
			{
				Button007.Visible = true;
				Button button54 = Button007;
				Point location = new Point(num, num2);
				button54.Location = location;
				Button007.BackColor = ecolor[item];
				Button007.Text = enombre[item];
				Button007.Focus();
				break;
			}
			case 8:
			{
				Button008.Visible = true;
				Button button53 = Button008;
				Point location = new Point(num, num2);
				button53.Location = location;
				Button008.BackColor = ecolor[item];
				Button008.Text = enombre[item];
				Button008.Focus();
				break;
			}
			case 9:
			{
				Button009.Visible = true;
				Button button52 = Button009;
				Point location = new Point(num, num2);
				button52.Location = location;
				Button009.BackColor = ecolor[item];
				Button009.Text = enombre[item];
				Button009.Focus();
				break;
			}
			case 10:
			{
				Button010.Visible = true;
				Button button51 = Button010;
				Point location = new Point(num, num2);
				button51.Location = location;
				Button010.BackColor = ecolor[item];
				Button010.Text = enombre[item];
				Button010.Focus();
				break;
			}
			case 11:
			{
				Button011.Visible = true;
				Button button50 = Button011;
				Point location = new Point(num, num2);
				button50.Location = location;
				Button011.BackColor = ecolor[item];
				Button011.Text = enombre[item];
				Button011.Focus();
				break;
			}
			case 12:
			{
				Button012.Visible = true;
				Button button49 = Button012;
				Point location = new Point(num, num2);
				button49.Location = location;
				Button012.BackColor = ecolor[item];
				Button012.Text = enombre[item];
				Button012.Focus();
				break;
			}
			case 13:
			{
				Button013.Visible = true;
				Button button48 = Button013;
				Point location = new Point(num, num2);
				button48.Location = location;
				Button013.BackColor = ecolor[item];
				Button013.Text = enombre[item];
				Button013.Focus();
				break;
			}
			case 14:
			{
				Button014.Visible = true;
				Button button47 = Button014;
				Point location = new Point(num, num2);
				button47.Location = location;
				Button014.BackColor = ecolor[item];
				Button014.Text = enombre[item];
				Button014.Focus();
				break;
			}
			case 15:
			{
				Button015.Visible = true;
				Button button46 = Button015;
				Point location = new Point(num, num2);
				button46.Location = location;
				Button015.BackColor = ecolor[item];
				Button015.Text = enombre[item];
				Button015.Focus();
				break;
			}
			case 16:
			{
				Button016.Visible = true;
				Button button45 = Button016;
				Point location = new Point(num, num2);
				button45.Location = location;
				Button016.BackColor = ecolor[item];
				Button016.Text = enombre[item];
				Button016.Focus();
				break;
			}
			case 17:
			{
				Button017.Visible = true;
				Button button44 = Button017;
				Point location = new Point(num, num2);
				button44.Location = location;
				Button017.BackColor = ecolor[item];
				Button017.Text = enombre[item];
				Button017.Focus();
				break;
			}
			case 18:
			{
				Button018.Visible = true;
				Button button43 = Button018;
				Point location = new Point(num, num2);
				button43.Location = location;
				Button018.BackColor = ecolor[item];
				Button018.Text = enombre[item];
				Button018.Focus();
				break;
			}
			case 19:
			{
				Button019.Visible = true;
				Button button42 = Button019;
				Point location = new Point(num, num2);
				button42.Location = location;
				Button019.BackColor = ecolor[item];
				Button019.Text = enombre[item];
				Button019.Focus();
				break;
			}
			case 20:
			{
				Button020.Visible = true;
				Button button41 = Button020;
				Point location = new Point(num, num2);
				button41.Location = location;
				Button020.BackColor = ecolor[item];
				Button020.Text = enombre[item];
				Button020.Focus();
				break;
			}
			case 21:
			{
				Button021.Visible = true;
				Button button40 = Button021;
				Point location = new Point(num, num2);
				button40.Location = location;
				Button021.BackColor = ecolor[item];
				Button021.Text = enombre[item];
				Button021.Focus();
				break;
			}
			case 22:
			{
				Button022.Visible = true;
				Button button39 = Button022;
				Point location = new Point(num, num2);
				button39.Location = location;
				Button022.BackColor = ecolor[item];
				Button022.Text = enombre[item];
				Button022.Focus();
				break;
			}
			case 23:
			{
				Button023.Visible = true;
				Button button38 = Button023;
				Point location = new Point(num, num2);
				button38.Location = location;
				Button023.BackColor = ecolor[item];
				Button023.Text = enombre[item];
				Button023.Focus();
				break;
			}
			case 24:
			{
				Button024.Visible = true;
				Button button37 = Button024;
				Point location = new Point(num, num2);
				button37.Location = location;
				Button024.BackColor = ecolor[item];
				Button024.Text = enombre[item];
				Button024.Focus();
				break;
			}
			case 25:
			{
				Button025.Visible = true;
				Button button36 = Button025;
				Point location = new Point(num, num2);
				button36.Location = location;
				Button025.BackColor = ecolor[item];
				Button025.Text = enombre[item];
				Button025.Focus();
				break;
			}
			case 26:
			{
				Button026.Visible = true;
				Button button35 = Button026;
				Point location = new Point(num, num2);
				button35.Location = location;
				Button026.BackColor = ecolor[item];
				Button026.Text = enombre[item];
				Button026.Focus();
				break;
			}
			case 27:
			{
				Button027.Visible = true;
				Button button34 = Button027;
				Point location = new Point(num, num2);
				button34.Location = location;
				Button027.BackColor = ecolor[item];
				Button027.Text = enombre[item];
				Button027.Focus();
				break;
			}
			case 28:
			{
				Button028.Visible = true;
				Button button33 = Button028;
				Point location = new Point(num, num2);
				button33.Location = location;
				Button028.BackColor = ecolor[item];
				Button028.Text = enombre[item];
				Button028.Focus();
				break;
			}
			case 29:
			{
				Button029.Visible = true;
				Button button32 = Button029;
				Point location = new Point(num, num2);
				button32.Location = location;
				Button029.BackColor = ecolor[item];
				Button029.Text = enombre[item];
				Button029.Focus();
				break;
			}
			case 30:
			{
				Button030.Visible = true;
				Button button31 = Button030;
				Point location = new Point(num, num2);
				button31.Location = location;
				Button030.BackColor = ecolor[item];
				Button030.Text = enombre[item];
				Button030.Focus();
				break;
			}
			case 31:
			{
				Button031.Visible = true;
				Button button30 = Button031;
				Point location = new Point(num, num2);
				button30.Location = location;
				Button031.BackColor = ecolor[item];
				Button031.Text = enombre[item];
				Button031.Focus();
				break;
			}
			case 32:
			{
				Button032.Visible = true;
				Button button29 = Button032;
				Point location = new Point(num, num2);
				button29.Location = location;
				Button032.BackColor = ecolor[item];
				Button032.Text = enombre[item];
				Button032.Focus();
				break;
			}
			case 33:
			{
				Button033.Visible = true;
				Button button28 = Button033;
				Point location = new Point(num, num2);
				button28.Location = location;
				Button033.BackColor = ecolor[item];
				Button033.Text = enombre[item];
				Button033.Focus();
				break;
			}
			case 34:
			{
				Button034.Visible = true;
				Button button27 = Button034;
				Point location = new Point(num, num2);
				button27.Location = location;
				Button034.BackColor = ecolor[item];
				Button034.Text = enombre[item];
				Button034.Focus();
				break;
			}
			case 35:
			{
				Button035.Visible = true;
				Button button26 = Button035;
				Point location = new Point(num, num2);
				button26.Location = location;
				Button035.BackColor = ecolor[item];
				Button035.Text = enombre[item];
				Button035.Focus();
				break;
			}
			case 36:
			{
				Button036.Visible = true;
				Button button25 = Button036;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button036.BackColor = ecolor[item];
				Button036.Text = enombre[item];
				Button036.Focus();
				break;
			}
			case 37:
			{
				Button037.Visible = true;
				Button button24 = Button037;
				Point location = new Point(num, num2);
				button24.Location = location;
				Button037.BackColor = ecolor[item];
				Button037.Text = enombre[item];
				Button037.Focus();
				break;
			}
			case 38:
			{
				Button038.Visible = true;
				Button button23 = Button038;
				Point location = new Point(num, num2);
				button23.Location = location;
				Button038.BackColor = ecolor[item];
				Button038.Text = enombre[item];
				Button038.Focus();
				break;
			}
			case 39:
			{
				Button039.Visible = true;
				Button button22 = Button039;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button039.BackColor = ecolor[item];
				Button039.Text = enombre[item];
				Button039.Focus();
				break;
			}
			case 40:
			{
				Button040.Visible = true;
				Button button21 = Button040;
				Point location = new Point(num, num2);
				button21.Location = location;
				Button040.BackColor = ecolor[item];
				Button040.Text = enombre[item];
				Button040.Focus();
				break;
			}
			case 41:
			{
				Button041.Visible = true;
				Button button20 = Button041;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button041.BackColor = ecolor[item];
				Button041.Text = enombre[item];
				Button041.Focus();
				break;
			}
			case 42:
			{
				Button042.Visible = true;
				Button button19 = Button042;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button042.BackColor = ecolor[item];
				Button042.Text = enombre[item];
				Button042.Focus();
				break;
			}
			case 43:
			{
				Button043.Visible = true;
				Button button18 = Button043;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button043.BackColor = ecolor[item];
				Button043.Text = enombre[item];
				Button043.Focus();
				break;
			}
			case 44:
			{
				Button044.Visible = true;
				Button button17 = Button044;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button044.BackColor = ecolor[item];
				Button044.Text = enombre[item];
				Button044.Focus();
				break;
			}
			case 45:
			{
				Button045.Visible = true;
				Button button16 = Button045;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button045.BackColor = ecolor[item];
				Button045.Text = enombre[item];
				Button045.Focus();
				break;
			}
			case 46:
			{
				Button046.Visible = true;
				Button button15 = Button046;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button046.BackColor = ecolor[item];
				Button046.Text = enombre[item];
				Button046.Focus();
				break;
			}
			case 47:
			{
				Button047.Visible = true;
				Button button14 = Button047;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button047.BackColor = ecolor[item];
				Button047.Text = enombre[item];
				Button047.Focus();
				break;
			}
			case 48:
			{
				Button048.Visible = true;
				Button button13 = Button048;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button048.BackColor = ecolor[item];
				Button048.Text = enombre[item];
				Button048.Focus();
				break;
			}
			case 49:
			{
				Button049.Visible = true;
				Button button12 = Button049;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button049.BackColor = ecolor[item];
				Button049.Text = enombre[item];
				Button049.Focus();
				break;
			}
			case 50:
			{
				Button050.Visible = true;
				Button button11 = Button050;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button050.BackColor = ecolor[item];
				Button050.Text = enombre[item];
				Button050.Focus();
				break;
			}
			case 51:
			{
				Button051.Visible = true;
				Button button10 = Button051;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button051.BackColor = ecolor[item];
				Button051.Text = enombre[item];
				Button051.Focus();
				break;
			}
			case 52:
			{
				Button052.Visible = true;
				Button button9 = Button052;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button052.BackColor = ecolor[item];
				Button052.Text = enombre[item];
				Button052.Focus();
				break;
			}
			case 53:
			{
				Button053.Visible = true;
				Button button8 = Button053;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button053.BackColor = ecolor[item];
				Button053.Text = enombre[item];
				Button053.Focus();
				break;
			}
			case 54:
			{
				Button054.Visible = true;
				Button button7 = Button054;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button054.BackColor = ecolor[item];
				Button054.Text = enombre[item];
				Button054.Focus();
				break;
			}
			case 55:
			{
				Button055.Visible = true;
				Button button6 = Button055;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button055.BackColor = ecolor[item];
				Button055.Text = enombre[item];
				Button055.Focus();
				break;
			}
			case 56:
			{
				Button056.Visible = true;
				Button button5 = Button056;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button056.BackColor = ecolor[item];
				Button056.Text = enombre[item];
				Button056.Focus();
				break;
			}
			case 57:
			{
				Button057.Visible = true;
				Button button4 = Button057;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button057.BackColor = ecolor[item];
				Button057.Text = enombre[item];
				Button057.Focus();
				break;
			}
			case 58:
			{
				Button058.Visible = true;
				Button button3 = Button058;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button058.BackColor = ecolor[item];
				Button058.Text = enombre[item];
				Button058.Focus();
				break;
			}
			case 59:
			{
				Button059.Visible = true;
				Button button2 = Button059;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button059.BackColor = ecolor[item];
				Button059.Text = enombre[item];
				Button059.Focus();
				break;
			}
			case 60:
			{
				Button060.Visible = true;
				Button button = Button060;
				Point location = new Point(num, num2);
				button.Location = location;
				Button060.BackColor = ecolor[item];
				Button060.Text = enombre[item];
				Button060.Focus();
				break;
			}
			}
		}
	}

	private void MostrarNombre(int item, string txt)
	{
		switch (item)
		{
		case 1:
			Button001.Text = txt;
			break;
		case 2:
			Button002.Text = txt;
			break;
		case 3:
			Button003.Text = txt;
			break;
		case 4:
			Button004.Text = txt;
			break;
		case 5:
			Button005.Text = txt;
			break;
		case 6:
			Button006.Text = txt;
			break;
		case 7:
			Button007.Text = txt;
			break;
		case 8:
			Button008.Text = txt;
			break;
		case 9:
			Button009.Text = txt;
			break;
		case 10:
			Button010.Text = txt;
			break;
		case 11:
			Button011.Text = txt;
			break;
		case 12:
			Button012.Text = txt;
			break;
		case 13:
			Button013.Text = txt;
			break;
		case 14:
			Button014.Text = txt;
			break;
		case 15:
			Button015.Text = txt;
			break;
		case 16:
			Button016.Text = txt;
			break;
		case 17:
			Button017.Text = txt;
			break;
		case 18:
			Button018.Text = txt;
			break;
		case 19:
			Button019.Text = txt;
			break;
		case 20:
			Button020.Text = txt;
			break;
		case 21:
			Button021.Text = txt;
			break;
		case 22:
			Button022.Text = txt;
			break;
		case 23:
			Button023.Text = txt;
			break;
		case 24:
			Button024.Text = txt;
			break;
		case 25:
			Button025.Text = txt;
			break;
		case 26:
			Button026.Text = txt;
			break;
		case 27:
			Button027.Text = txt;
			break;
		case 28:
			Button028.Text = txt;
			break;
		case 29:
			Button029.Text = txt;
			break;
		case 30:
			Button030.Text = txt;
			break;
		case 31:
			Button031.Text = txt;
			break;
		case 32:
			Button032.Text = txt;
			break;
		case 33:
			Button033.Text = txt;
			break;
		case 34:
			Button034.Text = txt;
			break;
		case 35:
			Button035.Text = txt;
			break;
		case 36:
			Button036.Text = txt;
			break;
		case 37:
			Button037.Text = txt;
			break;
		case 38:
			Button038.Text = txt;
			break;
		case 39:
			Button039.Text = txt;
			break;
		case 40:
			Button040.Text = txt;
			break;
		case 41:
			Button041.Text = txt;
			break;
		case 42:
			Button042.Text = txt;
			break;
		case 43:
			Button043.Text = txt;
			break;
		case 44:
			Button044.Text = txt;
			break;
		case 45:
			Button045.Text = txt;
			break;
		case 46:
			Button046.Text = txt;
			break;
		case 47:
			Button047.Text = txt;
			break;
		case 48:
			Button048.Text = txt;
			break;
		case 49:
			Button049.Text = txt;
			break;
		case 50:
			Button050.Text = txt;
			break;
		case 51:
			Button051.Text = txt;
			break;
		case 52:
			Button052.Text = txt;
			break;
		case 53:
			Button053.Text = txt;
			break;
		case 54:
			Button054.Text = txt;
			break;
		case 55:
			Button055.Text = txt;
			break;
		case 56:
			Button056.Text = txt;
			break;
		case 57:
			Button057.Text = txt;
			break;
		case 58:
			Button058.Text = txt;
			break;
		case 59:
			Button059.Text = txt;
			break;
		case 60:
			Button060.Text = txt;
			break;
		}
	}

	private void MarcarActivo(int item)
	{
		Button001.BackColor = ecolor[1];
		Button002.BackColor = ecolor[2];
		Button003.BackColor = ecolor[3];
		Button004.BackColor = ecolor[4];
		Button005.BackColor = ecolor[5];
		Button006.BackColor = ecolor[6];
		Button007.BackColor = ecolor[7];
		Button008.BackColor = ecolor[8];
		Button009.BackColor = ecolor[9];
		Button010.BackColor = ecolor[10];
		Button011.BackColor = ecolor[11];
		Button012.BackColor = ecolor[12];
		Button013.BackColor = ecolor[13];
		Button014.BackColor = ecolor[14];
		Button015.BackColor = ecolor[15];
		Button016.BackColor = ecolor[16];
		Button017.BackColor = ecolor[17];
		Button018.BackColor = ecolor[18];
		Button019.BackColor = ecolor[19];
		Button020.BackColor = ecolor[20];
		Button021.BackColor = ecolor[21];
		Button022.BackColor = ecolor[22];
		Button023.BackColor = ecolor[23];
		Button024.BackColor = ecolor[24];
		Button025.BackColor = ecolor[25];
		Button026.BackColor = ecolor[26];
		Button027.BackColor = ecolor[27];
		Button028.BackColor = ecolor[28];
		Button029.BackColor = ecolor[29];
		Button030.BackColor = ecolor[30];
		Button031.BackColor = ecolor[31];
		Button032.BackColor = ecolor[32];
		Button033.BackColor = ecolor[33];
		Button034.BackColor = ecolor[34];
		Button035.BackColor = ecolor[35];
		Button036.BackColor = ecolor[36];
		Button037.BackColor = ecolor[37];
		Button038.BackColor = ecolor[38];
		Button039.BackColor = ecolor[39];
		Button040.BackColor = ecolor[40];
		Button041.BackColor = ecolor[41];
		Button042.BackColor = ecolor[42];
		Button043.BackColor = ecolor[43];
		Button044.BackColor = ecolor[44];
		Button045.BackColor = ecolor[45];
		Button046.BackColor = ecolor[46];
		Button047.BackColor = ecolor[47];
		Button048.BackColor = ecolor[48];
		Button049.BackColor = ecolor[49];
		Button050.BackColor = ecolor[50];
		Button051.BackColor = ecolor[51];
		Button052.BackColor = ecolor[52];
		Button053.BackColor = ecolor[53];
		Button054.BackColor = ecolor[54];
		Button055.BackColor = ecolor[55];
		Button056.BackColor = ecolor[56];
		Button057.BackColor = ecolor[57];
		Button058.BackColor = ecolor[58];
		Button059.BackColor = ecolor[59];
		Button060.BackColor = ecolor[60];
		switch (item)
		{
		case 1:
			Button001.BackColor = coloractivo;
			break;
		case 2:
			Button002.BackColor = coloractivo;
			break;
		case 3:
			Button003.BackColor = coloractivo;
			break;
		case 4:
			Button004.BackColor = coloractivo;
			break;
		case 5:
			Button005.BackColor = coloractivo;
			break;
		case 6:
			Button006.BackColor = coloractivo;
			break;
		case 7:
			Button007.BackColor = coloractivo;
			break;
		case 8:
			Button008.BackColor = coloractivo;
			break;
		case 9:
			Button009.BackColor = coloractivo;
			break;
		case 10:
			Button010.BackColor = coloractivo;
			break;
		case 11:
			Button011.BackColor = coloractivo;
			break;
		case 12:
			Button012.BackColor = coloractivo;
			break;
		case 13:
			Button013.BackColor = coloractivo;
			break;
		case 14:
			Button014.BackColor = coloractivo;
			break;
		case 15:
			Button015.BackColor = coloractivo;
			break;
		case 16:
			Button016.BackColor = coloractivo;
			break;
		case 17:
			Button017.BackColor = coloractivo;
			break;
		case 18:
			Button018.BackColor = coloractivo;
			break;
		case 19:
			Button019.BackColor = coloractivo;
			break;
		case 20:
			Button020.BackColor = coloractivo;
			break;
		case 21:
			Button021.BackColor = coloractivo;
			break;
		case 22:
			Button022.BackColor = coloractivo;
			break;
		case 23:
			Button023.BackColor = coloractivo;
			break;
		case 24:
			Button024.BackColor = coloractivo;
			break;
		case 25:
			Button025.BackColor = coloractivo;
			break;
		case 26:
			Button026.BackColor = coloractivo;
			break;
		case 27:
			Button027.BackColor = coloractivo;
			break;
		case 28:
			Button028.BackColor = coloractivo;
			break;
		case 29:
			Button029.BackColor = coloractivo;
			break;
		case 30:
			Button030.BackColor = coloractivo;
			break;
		case 31:
			Button031.BackColor = coloractivo;
			break;
		case 32:
			Button032.BackColor = coloractivo;
			break;
		case 33:
			Button033.BackColor = coloractivo;
			break;
		case 34:
			Button034.BackColor = coloractivo;
			break;
		case 35:
			Button035.BackColor = coloractivo;
			break;
		case 36:
			Button036.BackColor = coloractivo;
			break;
		case 37:
			Button037.BackColor = coloractivo;
			break;
		case 38:
			Button038.BackColor = coloractivo;
			break;
		case 39:
			Button039.BackColor = coloractivo;
			break;
		case 40:
			Button040.BackColor = coloractivo;
			break;
		case 41:
			Button041.BackColor = coloractivo;
			break;
		case 42:
			Button042.BackColor = coloractivo;
			break;
		case 43:
			Button043.BackColor = coloractivo;
			break;
		case 44:
			Button044.BackColor = coloractivo;
			break;
		case 45:
			Button045.BackColor = coloractivo;
			break;
		case 46:
			Button046.BackColor = coloractivo;
			break;
		case 47:
			Button047.BackColor = coloractivo;
			break;
		case 48:
			Button048.BackColor = coloractivo;
			break;
		case 49:
			Button049.BackColor = coloractivo;
			break;
		case 50:
			Button050.BackColor = coloractivo;
			break;
		case 51:
			Button051.BackColor = coloractivo;
			break;
		case 52:
			Button052.BackColor = coloractivo;
			break;
		case 53:
			Button053.BackColor = coloractivo;
			break;
		case 54:
			Button054.BackColor = coloractivo;
			break;
		case 55:
			Button055.BackColor = coloractivo;
			break;
		case 56:
			Button056.BackColor = coloractivo;
			break;
		case 57:
			Button057.BackColor = coloractivo;
			break;
		case 58:
			Button058.BackColor = coloractivo;
			break;
		case 59:
			Button059.BackColor = coloractivo;
			break;
		case 60:
			Button060.BackColor = coloractivo;
			break;
		}
	}

	private void Panel1_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void Panel1_DragOver(object sender, DragEventArgs e)
	{
		checked
		{
			int num = e.X - 40 - Location.X;
			int num2 = e.Y - 43 - Location.Y;
			if (num > 600)
			{
				num = 600;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 > 660)
			{
				num2 = 660;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			string str = e.Data.GetData(DataFormats.Text).ToString();
			if (Operators.CompareString(Strings.Left(str, 9), "LElemento", TextCompare: false) == 0)
			{
				LElemento.Visible = false;
				elemento = numero;
				posicionx[elemento] = num + 1;
				posiciony[elemento] = num2 + 1;
				LeerComponente(elemento, parcial: false);
				MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
				MarcarActivo(elemento);
			}
			if (Operators.CompareString(Strings.Left(str, 7), "LBloque", TextCompare: false) == 0)
			{
				LBloque.Visible = false;
				elemento = 0;
				posicionx[elemento] = num + 1;
				posiciony[elemento] = num2 + 1;
				Button000.Text = "Bloque";
				LeerComponente(elemento, parcial: true);
				MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
			}
			if (Operators.CompareString(Strings.Left(str, 6), "Button", TextCompare: false) == 0)
			{
				elemento = Conversions.ToInteger(Strings.Right(str, 3));
				posicionx[elemento] = num + 1;
				posiciony[elemento] = num2 + 1;
				LeerComponente(elemento, parcial: true);
				MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
			}
		}
	}

	private void Panel1_DragDrop(object sender, DragEventArgs e)
	{
		checked
		{
			int num = e.X - 40 - Location.X;
			int num2 = e.Y - 43 - Location.Y;
			if (num > 600)
			{
				num = 600;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 > 660)
			{
				num2 = 660;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			string str = e.Data.GetData(DataFormats.Text).ToString();
			if (Operators.CompareString(Strings.Left(str, 7), "LBloque", TextCompare: false) != 0)
			{
				return;
			}
			Button000.Visible = false;
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdupL ORDER BY elemento", oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				int num3 = 0;
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				while (oleDbDataReader.Read())
				{
					numero++;
					elemento = numero;
					int num4 = Conversions.ToInteger(oleDbDataReader["elemento"]);
					int num5 = Conversions.ToInteger(oleDbDataReader["posicionx"]) + num;
					int num6 = Conversions.ToInteger(oleDbDataReader["posiciony"]) + num2;
					if (num5 < 1)
					{
						num5 = 1;
					}
					if (num5 > 600)
					{
						num5 = 600;
					}
					if (num6 < 1)
					{
						num6 = 1;
					}
					if (num6 > 650)
					{
						num6 = 650;
					}
					posicionx[elemento] = num5;
					posiciony[elemento] = num6;
					estructura[elemento] = NombreDe(Conversions.ToInteger(oleDbDataReader["estructura"].ToString()));
					ecodigo[elemento] = oleDbDataReader["interno"].ToString();
					enombre[elemento] = Class4.NombreDe("examenesdefL", ecodigo[elemento]);
					einforme[elemento] = oleDbDataReader["informe"].ToString();
					esigla[elemento] = Class4.NombreDe("examenesdefL", ecodigo[elemento], "sigla");
					hab[elemento] = (byte)Conversions.ToInteger(oleDbDataReader["habilitado"]);
					string str2 = oleDbDataReader["comportamiento"].ToString();
					if (Operators.CompareString(Strings.Mid(str2, 1, 1), "1", TextCompare: false) == 0)
					{
						inf[elemento] = 1;
					}
					else
					{
						inf[elemento] = 0;
					}
					if (Operators.CompareString(Strings.Mid(str2, 2, 1), "1", TextCompare: false) == 0)
					{
						abs[elemento] = 1;
					}
					else
					{
						abs[elemento] = 0;
					}
					if (Operators.CompareString(Strings.Mid(str2, 3, 1), "1", TextCompare: false) == 0)
					{
						va0[elemento] = 1;
					}
					else
					{
						va0[elemento] = 0;
					}
					if (Operators.CompareString(Strings.Mid(str2, 4, 1), "1", TextCompare: false) == 0)
					{
						vab[elemento] = 1;
					}
					else
					{
						vab[elemento] = 0;
					}
					if (Operators.CompareString(Strings.Mid(str2, 5, 1), "1", TextCompare: false) == 0)
					{
						imb[elemento] = 1;
					}
					else
					{
						imb[elemento] = 0;
					}
					if (Operators.CompareString(Strings.Mid(str2, 6, 1), "1", TextCompare: false) == 0)
					{
						enc[elemento] = 1;
					}
					else
					{
						enc[elemento] = 0;
					}
					etipores[elemento] = oleDbDataReader["tipores"].ToString();
					edecimales[elemento] = Conversions.ToByte(oleDbDataReader["decimales"].ToString());
					ecarlinea[elemento] = Conversions.ToByte(oleDbDataReader["caracteres"].ToString());
					epredet[elemento] = oleDbDataReader["predeterminado"].ToString();
					string[] array = oleDbDataReader["imagen"].ToString().Split(';');
					erutaimg[elemento] = array[0];
					if (Information.UBound(array) == 1)
					{
						etamimg[elemento] = Conversions.ToByte(array[1]);
					}
					else
					{
						etamimg[elemento] = 0;
					}
					string[] array2 = oleDbDataReader["formula"].ToString().Split(';');
					eprincipal[elemento] = array2[0];
					if (Information.UBound(array2) >= 1)
					{
						esecundaria[elemento] = array2[1];
					}
					if (Information.UBound(array2) >= 2)
					{
						econdicion[elemento] = array2[2];
					}
					if (Information.UBound(array2) >= 3)
					{
						ealternativa[elemento] = array2[3];
					}
					if (Information.UBound(array2) >= 4)
					{
						eequivalencias[elemento] = array2[4];
					}
					if (Information.UBound(array2) >= 5)
					{
						edestino[elemento] = array2[5];
					}
					eunidad[elemento] = oleDbDataReader["unidad"].ToString();
					emetodo[elemento] = oleDbDataReader["metodo"].ToString();
					string[] array3 = oleDbDataReader["texto"].ToString().Split(';');
					etexto[elemento] = array3[0];
					if (Information.UBound(array3) >= 1)
					{
						etitulo[elemento] = array3[1];
					}
					if (Information.UBound(array3) >= 2)
					{
						esubtitulo[elemento] = array3[2];
					}
					if (Information.UBound(array3) >= 3)
					{
						epie[elemento] = array3[3];
					}
					eborde[elemento] = oleDbDataReader["borde"].ToString();
					int num7 = 0;
					int num8;
					int num9;
					do
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[num7 + 21])))
						{
							ereferencia[elemento, num7] = oleDbDataReader[num7 + 21].ToString();
						}
						num7++;
						num8 = num7;
						num9 = 49;
					}
					while (num8 <= num9);
					int num10 = 0;
					int num11;
					do
					{
						if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader[num10 + 71])))
						{
							predefpos[elemento, num10] = (byte)(num10 + 1);
							predefres[elemento, num10] = oleDbDataReader[num10 + 71].ToString();
						}
						else
						{
							predefpos[elemento, num10] = (byte)(num10 + 1);
						}
						num10++;
						num11 = num10;
						num9 = 99;
					}
					while (num11 <= num9);
					MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
				}
			}
		}
	}

	private void Button1_MouseUp(object sender, MouseEventArgs e)
	{
	}

	private void Buttons_MouseDown(object sender, MouseEventArgs e)
	{
		elemento = Conversions.ToInteger(Strings.Right(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString(), 3));
		if (e.Button == MouseButtons.Left)
		{
			LeerComponente(elemento, parcial: false);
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
			MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
			MarcarActivo(elemento);
		}
		if (e.Button == MouseButtons.Right)
		{
			object obj = NewLateBinding.LateGet(sender, null, "backcolor", new object[0], null, null, null);
			Color color = default;
			if (((obj != null) ? ((Color)obj) : color) == colorseleccion)
			{
				MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
				colorelemento[elemento] = 1;
			}
			else
			{
				NewLateBinding.LateSet(sender, null, "backcolor", new object[1] { colorseleccion }, null, null);
				colorelemento[elemento] = 2;
			}
		}
	}

	private void Button000_Click(object sender, EventArgs e)
	{
		Button000.Visible = false;
	}

	private void LElementoBloqueEstructura_MouseDown(object sender, MouseEventArgs e)
	{
		if (numero <= 60 && e.Button == MouseButtons.Left)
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

	private void BAceptar_Click(object sender, EventArgs e)
	{
		string text = VerificarUnico();
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			MessageBox.Show("el elemento " + text + " está incluído más de una vez!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			return;
		}
		checked
		{
			try
			{
				string cmdText = "UPDATE examenesestL SET codigo= '0000000' WHERE codigo= '" + LCodigo.Text + "'";
				OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
				int num = 0;
				int num2 = 0;
				bool flag = false;
				string text2 = "";
				string text3 = "";
				int num3 = numero;
				int num4 = 1;
				while (true)
				{
					int num5 = num4;
					int num6 = num3;
					if (num5 > num6)
					{
						break;
					}
					text2 = "";
					text3 = "";
					if (hab[num4] == 0)
					{
						flag = true;
					}
					if ((Operators.CompareString(etipores[num4], "Texto", TextCompare: false) == 0) | (Operators.CompareString(etipores[num4], "Predefinido", TextCompare: false) == 0))
					{
						int num7 = 0;
						int num8;
						do
						{
							if ((predefpos[num4, num7] > 0) & (predefpos[num4, num7] < 26))
							{
								text2 = text2 + ", predef" + predefpos[num4, num7];
								text3 = text3 + ", '" + predefres[num4, num7] + "'";
							}
							num7++;
							num8 = num7;
							num6 = 49;
						}
						while (num8 <= num6);
					}
					int num9 = 0;
					int num10;
					do
					{
						text2 = text2 + ", referencia" + (num9 + 1);
						text3 = text3 + ", '" + ereferencia[num4, num9] + "'";
						num9++;
						num10 = num9;
						num6 = 49;
					}
					while (num10 <= num6);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					cmdText = "INSERT INTO examenesestL (codigo, elemento, posicionx, posiciony, posicioni, posicionp, interno, estructura, informe, habilitado, comportamiento, tipores, decimales, caracteres, predeterminado, imagen, formula, unidad, metodo, texto, borde" + text2 + ") ";
					cmdText = cmdText + "VALUES ('" + LCodigo.Text + "', " + Conversions.ToString(num4) + ", " + Conversions.ToString(posicionx[num4]) + ", " + Conversions.ToString(posiciony[num4]) + ", " + Conversions.ToString(posicioni[num4]) + ", " + Conversions.ToString(posicionp[num4]) + ", '";
					cmdText = cmdText + ecodigo[num4] + "', " + Conversions.ToString(NumeroDe(estructura[num4])) + ", '" + einforme[num4] + "', " + Conversions.ToString(hab[num4]) + ", " + inf[num4] + abs[num4] + va0[num4] + vab[num4] + imb[num4] + enc[num4] + ", '" + etipores[num4] + "', " + Conversions.ToString(edecimales[num4]) + ", " + Conversions.ToString(ecarlinea[num4]) + ", '";
					cmdText = cmdText + epredet[num4] + "', '" + erutaimg[num4] + ";" + Conversions.ToString(etamimg[num4]) + "', '" + eprincipal[num4] + ";" + esecundaria[num4] + ";" + econdicion[num4] + ";" + ealternativa[num4] + ";" + eequivalencias[num4] + ";" + edestino[num4] + "', '" + eunidad[num4] + "', '" + emetodo[num4] + "', '" + etexto[num4] + ";" + etitulo[num4] + ";" + esubtitulo[num4] + ";" + epie[num4] + "', '" + eborde[num4] + "'" + text3 + ")";
					OleDbCommand oleDbCommand2 = new OleDbCommand(cmdText, oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						oleDbConnection2.Close();
					}
					num++;
					if (!ExisteExamen(ecodigo[num4]))
					{
						cmdText = "INSERT INTO examenesdefL (tipo, codigo, nombre, sigla, seccion, insumos, muestra, plazo, analizador, entrada, salida, formato, habilitado, agrupado, prioridad, elementos, activo) ";
						cmdText = cmdText + "VALUES (0, '" + ecodigo[num4] + "', '" + enombre[num4] + "', '" + esigla[num4] + "', '', '', '', '', '', '', '', '', 0, 1, " + Conversions.ToString(UltimaPrioridad() + 1) + ", 0, 0)";
					}
					else
					{
						cmdText = "UPDATE examenesdefL SET sigla= '" + esigla[num4] + "' WHERE codigo= '" + ecodigo[num4] + "'";
					}
					OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand3 = new OleDbCommand(cmdText, oleDbConnection3);
					oleDbConnection3.Open();
					object objectValue3 = RuntimeHelpers.GetObjectValue(oleDbCommand3.ExecuteScalar());
					oleDbConnection3.Close();
					num4++;
				}
				cmdText = "DELETE FROM examenesestL WHERE codigo= '0000000'";
				OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand4 = new OleDbCommand(cmdText, oleDbConnection4);
				oleDbConnection4.Open();
				object objectValue4 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				oleDbConnection4.Close();
				OleDbConnection oleDbConnection5 = new OleDbConnection(servidorlab);
				OleDbCommand oleDbCommand5 = new OleDbCommand("UPDATE examenesdefL SET elementos= " + Conversions.ToString(num) + " WHERE codigo= '" + LCodigo.Text + "'", oleDbConnection5);
				using (oleDbConnection5)
				{
					oleDbConnection5.Open();
					object objectValue5 = RuntimeHelpers.GetObjectValue(oleDbCommand5.ExecuteScalar());
					oleDbConnection5.Close();
				}
				Hide();
			}
			catch (Exception ex)
			{
				ProjectData.SetProjectError(ex);
				Exception ex2 = ex;
				string cmdText2 = "DELETE FROM examenesestL WHERE codigo= '" + LCodigo.Text + "'";
				OleDbConnection oleDbConnection6 = new OleDbConnection(servidorlab);
				oleDbConnection6.Open();
				OleDbCommand oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection6);
				object objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
				cmdText2 = "UPDATE examenesestL SET codigo= '" + LCodigo.Text + "' WHERE codigo= '0000000'";
				oleDbCommand6 = new OleDbCommand(cmdText2, oleDbConnection6);
				objectValue6 = RuntimeHelpers.GetObjectValue(oleDbCommand6.ExecuteScalar());
				oleDbConnection6.Close();
				MessageBox.Show(ex2.Message, "Interrupción al grabar formato", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				ProjectData.ClearProjectError();
			}
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Hide();
	}

	private void BAgregarEle_Click(object sender, EventArgs e)
	{
		if (LElemento.Visible)
		{
			MessageBox.Show("primero debe identificar y posicionar el Elemento recién agregado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			return;
		}
		checked
		{
			numero++;
			LElemento.Text = "Elemento";
			LElemento.Visible = true;
		}
	}

	private void BQuitar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Quitar Elemento " + elemento, "Confirmación", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		int num = elemento;
		checked
		{
			int num2 = numero - 1;
			int num3 = num;
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				posicionx[num3] = posicionx[num3 + 1];
				posiciony[num3] = posiciony[num3 + 1];
				posicioni[num3] = posicioni[num3 + 1];
				posicionp[num3] = posicionp[num3 + 1];
				estructura[num3] = estructura[num3 + 1];
				ref Color reference = ref ecolor[num3];
				reference = ecolor[num3 + 1];
				ecodigo[num3] = ecodigo[num3 + 1];
				enombre[num3] = enombre[num3 + 1];
				esigla[num3] = esigla[num3 + 1];
				einforme[num3] = einforme[num3 + 1];
				hab[num3] = hab[num3 + 1];
				inf[num3] = inf[num3 + 1];
				abs[num3] = abs[num3 + 1];
				va0[num3] = va0[num3 + 1];
				vab[num3] = vab[num3 + 1];
				imb[num3] = imb[num3 + 1];
				enc[num3] = enc[num3 + 1];
				etipores[num3] = etipores[num3 + 1];
				edecimales[num3] = edecimales[num3 + 1];
				ecarlinea[num3] = ecarlinea[num3 + 1];
				epredet[num3] = epredet[num3 + 1];
				erutaimg[num3] = erutaimg[num3 + 1];
				etamimg[num3] = etamimg[num3 + 1];
				eprincipal[num3] = eprincipal[num3 + 1];
				esecundaria[num3] = esecundaria[num3 + 1];
				econdicion[num3] = econdicion[num3 + 1];
				ealternativa[num3] = ealternativa[num3 + 1];
				eequivalencias[num3] = eequivalencias[num3 + 1];
				edestino[num3] = edestino[num3 + 1];
				eunidad[num3] = eunidad[num3 + 1];
				emetodo[num3] = emetodo[num3 + 1];
				etexto[num3] = etexto[num3 + 1];
				eborde[num3] = eborde[num3 + 1];
				int num6 = 0;
				int num7;
				do
				{
					ereferencia[num3, num6] = ereferencia[num3 + 1, num6];
					num6++;
					num7 = num6;
					num5 = 49;
				}
				while (num7 <= num5);
				int num8 = 0;
				int num9;
				do
				{
					predefpos[num3, num8] = predefpos[num3 + 1, num8];
					predefres[num3, num8] = predefres[num3 + 1, num8];
					num8++;
					num9 = num8;
					num5 = 99;
				}
				while (num9 <= num5);
				num3++;
			}
			numero--;
			OcultarElementos();
			int num10 = numero;
			int num11 = 1;
			while (true)
			{
				int num12 = num11;
				int num5 = num10;
				if (num12 <= num5)
				{
					MostrarElemento(num11, posicionx[num11], posiciony[num11]);
					num11++;
					continue;
				}
				break;
			}
		}
	}

	private void BCopiar_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM examenestmpC", oleDbConnection);
		object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
		oleDbConnection.Close();
		bool flag = false;
		int num = 10;
		int num2 = 40;
		int num3 = numero;
		int num4 = 1;
		checked
		{
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				if (colorelemento[num4] == 2)
				{
					if (posicionx[num4] < num)
					{
						num = posicionx[num4];
					}
					if (posiciony[num4] < num2)
					{
						num2 = posiciony[num4];
					}
					flag = true;
				}
				num4++;
			}
			if (!flag)
			{
				MessageBox.Show("no hay elementos marcados para copiar", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			int num7 = numero;
			int num8 = 1;
			while (true)
			{
				int num9 = num8;
				int num6 = num7;
				if (num9 > num6)
				{
					break;
				}
				if (colorelemento[num8] == 2)
				{
					string text = "";
					string text2 = "";
					if ((Operators.CompareString(etipores[num8], "Texto", TextCompare: false) == 0) | (Operators.CompareString(etipores[num8], "Predefinido", TextCompare: false) == 0))
					{
						int num10 = 0;
						int num11;
						do
						{
							if ((predefpos[num8, num10] > 0) & (predefpos[num8, num10] < 26))
							{
								text = text + ", predef" + predefpos[num8, num10];
								text2 = text2 + ", '" + predefres[num8, num10] + "'";
							}
							num10++;
							num11 = num10;
							num6 = 24;
						}
						while (num11 <= num6);
					}
					int num12 = 0;
					int num13;
					do
					{
						if (Operators.CompareString(ereferencia[num8, num12], "", TextCompare: false) != 0)
						{
							text = text + ", referencia" + (num12 + 1);
							text2 = text2 + ", '" + ereferencia[num8, num12] + "'";
						}
						num12++;
						num13 = num12;
						num6 = 49;
					}
					while (num13 <= num6);
					int num14 = posicionx[num8] - num + 1;
					int num15 = posiciony[num8] - num2 + 1;
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					string text3 = "INSERT INTO examenesdupL (codigo, elemento, posicionx, posiciony, posicioni, posicionp, interno, estructura, informe, habilitado, comportamiento, tipores, decimales, caracteres, predeterminado, imagen, formula, unidad, metodo, texto, borde" + text + ") ";
					text3 = text3 + "VALUES ('" + LCodigo.Text + "', " + Conversions.ToString(num8) + ", " + Conversions.ToString(num14) + ", " + Conversions.ToString(num15) + ", " + Conversions.ToString(posicioni[num8]) + ", " + Conversions.ToString(posicionp[num8]) + ", '";
					text3 = text3 + ecodigo[num8] + "', " + Conversions.ToString(NumeroDe(estructura[num8])) + ", '" + einforme[num8] + "', " + Conversions.ToString(hab[num8]) + ", " + inf[num8] + abs[num8] + va0[num8] + vab[num8] + imb[num8] + enc[num8] + ", '" + etipores[num8] + "', " + Conversions.ToString(edecimales[num8]) + ", " + Conversions.ToString(ecarlinea[num8]) + ", '";
					text3 = text3 + epredet[num8] + "', '" + erutaimg[num8] + ";" + Conversions.ToString(etamimg[num8]) + "', '" + eprincipal[num8] + ";" + esecundaria[num8] + ";" + econdicion[num8] + ";" + ealternativa[num8] + ";" + eequivalencias[num8] + ";" + edestino[num8] + "', '" + eunidad[num8] + "', '" + emetodo[num8] + "', '" + etexto[num8] + ";" + etitulo[num8] + ";" + esubtitulo[num8] + ";" + epie[num8] + "', '" + eborde[num8] + "'" + text2 + ")";
					OleDbCommand oleDbCommand2 = new OleDbCommand(text3, oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						oleDbConnection2.Close();
					}
					flag = true;
					MostrarElemento(num8, posicionx[num8], posiciony[num8]);
					colorelemento[num8] = 1;
				}
				num8++;
			}
			if (BufferVacio())
			{
				BPegar.Visible = false;
			}
			else
			{
				BPegar.Visible = true;
			}
		}
	}

	private void BPegar_Click(object sender, EventArgs e)
	{
		if (LBloque.Visible)
		{
			MessageBox.Show("primero debe identificar y posicionar el Bloque recién agregado", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
		else
		{
			LBloque.Visible = true;
		}
	}

	private void BDesmarcar_Click(object sender, EventArgs e)
	{
		int num = numero;
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 <= num4)
			{
				if (colorelemento[num2] == 2)
				{
					colorelemento[num2] = 1;
					MostrarElemento(num2, posicionx[num2], posiciony[num2]);
				}
				num2 = checked(num2 + 1);
				continue;
			}
			break;
		}
	}

	private void BBuscar_Click(object sender, EventArgs e)
	{
		LBExamenes.Visible = true;
		LBExamenes.Focus();
	}

	private void BRutaI_Click(object sender, EventArgs e)
	{
		MyProject.Forms.Ventana_Rutas.TBOk.Text = "";
		MyProject.Forms.Ventana_Rutas.TBRuta.Text = "";
		MyProject.Forms.Ventana_Rutas.ShowDialog();
		if (Operators.CompareString(MyProject.Forms.Ventana_Rutas.TBOk.Text, "ok", TextCompare: false) == 0)
		{
			TBRutaI.Text = MyProject.Forms.Ventana_Rutas.TBRuta.Text;
			MyProject.Forms.Ventana_Rutas.Dispose();
		}
	}

	private void LBExamenes_Click(object sender, EventArgs e)
	{
		if (LBExamenes.SelectedIndex != -1)
		{
			TBCodigo.Text = Class4.CodigoDe("examenesdefL", LBExamenes.Text);
			TBSigla.Text = Class4.NombreDe("examenesdefL", TBCodigo.Text, "sigla");
			TBNombre.Text = LBExamenes.Text;
			TBInforme.Text = TBNombre.Text;
			ecodigo[elemento] = TBCodigo.Text;
			esigla[elemento] = TBSigla.Text;
			enombre[elemento] = TBNombre.Text;
			einforme[elemento] = TBInforme.Text;
			MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
			LBExamenes.Visible = false;
			TBNombre.Visible = true;
			TBInforme.Visible = true;
			CHInforme.Visible = true;
			CHHab.Visible = true;
			LInforme.Visible = true;
		}
	}

	private void LBExamenes_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBExamenes.SelectedIndex != -1)
		{
			TBCodigo.Text = Class4.CodigoDe("examenesdefL", LBExamenes.Text);
			TBSigla.Text = Class4.NombreDe("examenesdefL", TBCodigo.Text, "sigla");
			TBNombre.Text = LBExamenes.Text;
			TBInforme.Text = TBNombre.Text;
			ecodigo[elemento] = TBCodigo.Text;
			esigla[elemento] = TBSigla.Text;
			enombre[elemento] = TBNombre.Text;
			einforme[elemento] = TBInforme.Text;
			MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
			LBExamenes.Visible = false;
			TBNombre.Visible = true;
			TBInforme.Visible = true;
			CHInforme.Visible = true;
			CHHab.Visible = true;
			LInforme.Visible = true;
		}
	}

	private void LBExamenes_LostFocus(object sender, EventArgs e)
	{
		LBExamenes.Visible = false;
		TBNombre.Visible = true;
		TBInforme.Visible = true;
		CHInforme.Visible = true;
		CHHab.Visible = true;
		LInforme.Visible = true;
	}

	private void TBCodigo_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0)
		{
			TBNombre.Text = Class4.NombreDe("examenesdefL", TBCodigo.Text);
			TBSigla.Text = Class4.NombreDe("examenesdefL", TBCodigo.Text, "sigla");
			TBInforme.Text = TBNombre.Text;
			ecodigo[elemento] = TBCodigo.Text;
			esigla[elemento] = TBSigla.Text;
			enombre[elemento] = TBNombre.Text;
			einforme[elemento] = TBInforme.Text;
			MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
		}
	}

	private void LBPeriodosD_Click(object sender, EventArgs e)
	{
		if (LBPeriodosD.SelectedIndex != -1)
		{
			DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value = LBPeriodosD.Text;
			int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
			ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
			LBPeriodosD.Visible = false;
		}
	}

	private void LBPeriodosD_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBPeriodosD.SelectedIndex != -1)
		{
			DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value = LBPeriodosD.Text;
			int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
			ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
			LBPeriodosD.Visible = false;
		}
	}

	private void LBPeriodosD_LostFocus(object sender, EventArgs e)
	{
		LBPeriodosD.Visible = false;
	}

	private void LBPeriodosH_Click(object sender, EventArgs e)
	{
		if (LBPeriodosD.SelectedIndex != -1)
		{
			DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value = LBPeriodosH.Text;
			int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
			ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
			LBPeriodosH.Visible = false;
		}
	}

	private void LBPeriodosH_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBPeriodosH.SelectedIndex != -1)
		{
			DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value = LBPeriodosH.Text;
			int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
			ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
			LBPeriodosH.Visible = false;
		}
	}

	private void LBPeriodosH_LostFocus(object sender, EventArgs e)
	{
		LBPeriodosH.Visible = false;
	}

	private void LBSexos_Click(object sender, EventArgs e)
	{
		if (LBSexos.SelectedIndex != -1)
		{
			DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value = LBSexos.Text;
			int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
			ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
			LBSexos.Visible = false;
		}
	}

	private void LBSexos_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Operators.CompareString(Conversions.ToString(e.KeyChar), "\r", TextCompare: false) == 0 && LBSexos.SelectedIndex != -1)
		{
			DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value = LBSexos.Text;
			int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
			ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
			LBSexos.Visible = false;
		}
	}

	private void LBSexos_LostFocus(object sender, EventArgs e)
	{
		LBSexos.Visible = false;
	}

	private void DGVReferencias_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
	}

	private void DGVReferrencias_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		int num = Conversions.ToInteger(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[15].Value);
		ereferencia[elemento, num] = Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[0].Value, ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[1].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[3].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[4].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[6].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[8].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[9].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[10].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[11].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[12].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[13].Value), ";"), DGVReferencias.Rows[DGVReferencias.CurrentRow.Index].Cells[14].Value));
	}

	private void DGVReferencias_CellContentClick(object sender, DataGridViewCellEventArgs e)
	{
		if (e.ColumnIndex == 2)
		{
			LBPeriodosD.Visible = true;
			LBPeriodosD.Focus();
		}
		if (e.ColumnIndex == 5)
		{
			LBPeriodosH.Visible = true;
			LBPeriodosH.Focus();
		}
		if (e.ColumnIndex == 7)
		{
			LBSexos.Visible = true;
			LBSexos.Focus();
		}
	}

	private void DGVPRedefinidos_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
	{
		if (e.ColumnIndex == 2)
		{
			e.Cancel = true;
		}
	}

	private void DGVPredefinidos_CellEndEdit(object sender, DataGridViewCellEventArgs e)
	{
		try
		{
			int index = DGVPRedefinidos.CurrentRow.Index;
			if (e.ColumnIndex == 1)
			{
				predefres[elemento, index] = Conversions.ToString(DGVPRedefinidos.Rows[index].Cells[1].Value);
			}
			if (e.ColumnIndex == 0)
			{
				predefpos[elemento, index] = Conversions.ToByte(DGVPRedefinidos.Rows[index].Cells[0].Value);
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción al actualizar valor", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void CBEstructura_SelectedIndexChanged(object sender, EventArgs e)
	{
		PDefinicion.Visible = true;
		PPrestacion.Visible = true;
		POpciones.Visible = true;
		PResultado.Visible = false;
		PUnidad.Visible = false;
		PMetodo.Visible = false;
		PReferencia.Visible = false;
		PTexto.Visible = false;
		PBorde.Visible = false;
		estructura[elemento] = CBEstructura.Text;
		int num = NumeroDe(CBEstructura.Text);
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'X' AND conjunto= " + Conversions.ToString(num), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			while (oleDbDataReader.Read())
			{
				string text = oleDbDataReader["tipo"].ToString();
				switch (text)
				{
				case "Resultado":
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) >= 1)
					{
						PResultado.Visible = true;
					}
					continue;
				case "Unidad":
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) >= 1)
					{
						PUnidad.Visible = true;
					}
					continue;
				case "Valor de Referencia":
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) >= 1)
					{
						PReferencia.Visible = true;
					}
					continue;
				case "Método":
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) >= 1)
					{
						PMetodo.Visible = true;
					}
					continue;
				case "Texto":
				case "Título":
				case "Pie Página":
					if (true)
					{
						if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 1)
						{
							PTexto.Visible = true;
						}
						continue;
					}
					break;
				case "Examen":
					continue;
				}
				switch (text)
				{
				case "Borde":
					if (Conversions.ToInteger(oleDbDataReader["habilitado"]) == 1)
					{
						PBorde.Visible = true;
					}
					break;
				}
			}
		}
	}

	private void TBCodigo_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			TBNombre.Text = "";
			TBSigla.Text = "";
			ecodigo[elemento] = TBCodigo.Text;
		}
	}

	private void TBSigla_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			esigla[elemento] = TBSigla.Text;
		}
	}

	private void TBNombre_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			enombre[elemento] = TBNombre.Text;
			MostrarNombre(elemento, enombre[elemento]);
		}
	}

	private void TBInforme_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			einforme[elemento] = TBInforme.Text;
		}
	}

	private void CHInforme_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHInforme.Checked)
			{
				inf[elemento] = 1;
			}
			else
			{
				inf[elemento] = 0;
			}
		}
	}

	private void CHAbs_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHAbs.Checked)
			{
				abs[elemento] = 1;
			}
			else
			{
				abs[elemento] = 0;
			}
		}
	}

	private void CHValidable0_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHValidable0.Checked)
			{
				va0[elemento] = 1;
			}
			else
			{
				va0[elemento] = 0;
			}
		}
	}

	private void CHValidableB_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHValidableB.Checked)
			{
				vab[elemento] = 1;
			}
			else
			{
				vab[elemento] = 0;
			}
		}
	}

	private void CHImprimibleB_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHImprimibleB.Checked)
			{
				imb[elemento] = 1;
			}
			else
			{
				imb[elemento] = 0;
			}
		}
	}

	private void CHEnc_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHEnc.Checked)
			{
				enc[elemento] = 1;
			}
			else
			{
				enc[elemento] = 0;
			}
		}
	}

	private void CHHab_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHHab.Checked)
			{
				hab[elemento] = 1;
			}
			else
			{
				hab[elemento] = 0;
			}
		}
	}

	private void CBFormato_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			etipores[elemento] = CBFormato.Text;
			LeerComponente(elemento, parcial: false);
		}
	}

	private void CBDecimales_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			edecimales[elemento] = checked((byte)Conversions.ToInteger(CBDecimales.Text));
		}
	}

	private void CBCars_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (Versioned.IsNumeric(CBCars.Text))
			{
				ecarlinea[elemento] = checked((byte)Conversions.ToInteger(CBCars.Text));
			}
			else
			{
				ecarlinea[elemento] = 0;
			}
		}
	}

	private void TBPredeterminado_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			epredet[elemento] = TBPredeterminado.Text;
		}
	}

	private void TBRutaI_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			erutaimg[elemento] = TBRutaI.Text;
		}
	}

	private void CBTamI_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (Versioned.IsNumeric(CBTamI.Text))
			{
				etamimg[elemento] = checked((byte)Conversions.ToInteger(CBTamI.Text));
			}
			else
			{
				etamimg[elemento] = 100;
			}
		}
	}

	private void TBPrincipal_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			eprincipal[elemento] = TBPrincipal.Text;
		}
	}

	private void TBSecundaria_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			esecundaria[elemento] = TBSecundaria.Text;
		}
	}

	private void TBCondicion_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			econdicion[elemento] = TBCondicion.Text;
		}
	}

	private void TBAlternativa_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			ealternativa[elemento] = TBAlternativa.Text;
		}
	}

	private void TBEquivalencias_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			eequivalencias[elemento] = TBEquivalencias.Text;
		}
	}

	private void CBDestino_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			edestino[elemento] = CBDestino.Text;
		}
	}

	private void TBUnidad_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			eunidad[elemento] = TBUnidad.Text;
		}
	}

	private void TBMetodo_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			emetodo[elemento] = TBMetodo.Text;
		}
	}

	private void TBTexto_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			etexto[elemento] = TBTexto.Text;
		}
	}

	private void TBTitulo_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			etitulo[elemento] = TBTitulo.Text;
		}
	}

	private void TBSubTitulo_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			esubtitulo[elemento] = TBSubTitulo.Text;
		}
	}

	private void TBPie_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			epie[elemento] = TBPie.Text;
		}
	}

	private void CBEstilo_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			eborde[elemento] = CBEstilo.Text + ";" + TBAlto.Text + ";" + TBAncho.Text;
		}
	}

	private void TBAlto_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBAlto_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			eborde[elemento] = CBEstilo.Text + ";" + TBAlto.Text + ";" + TBAncho.Text;
		}
	}

	private void TBAncho_KeyPress(object sender, KeyPressEventArgs e)
	{
		if (Strings.InStr(1, "0123456789\b", Conversions.ToString(e.KeyChar)) == 0)
		{
			e.KeyChar = '\0';
		}
	}

	private void TBAncho_TextChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			eborde[elemento] = CBEstilo.Text + ";" + TBAlto.Text + ";" + TBAncho.Text;
		}
	}

	private void BRecodificar_Click(object sender, EventArgs e)
	{
	}

	public string VerificarUnico()
	{
		int num = 0;
		int num2 = numero;
		int num3 = 1;
		checked
		{
			while (true)
			{
				int num4 = num3;
				int num5 = num2;
				if (num4 > num5)
				{
					break;
				}
				if (num == 0)
				{
					vtipo = (string[])Utils.CopyArray(vtipo, new string[num + 1]);
					vcodigo = (string[])Utils.CopyArray(vcodigo, new string[num + 1]);
					vcodigo[num] = ecodigo[num3];
					num++;
				}
				else
				{
					int num6 = num - 1;
					int num7 = 0;
					while (true)
					{
						int num8 = num7;
						num5 = num6;
						if (num8 > num5)
						{
							break;
						}
						if (Operators.CompareString(ecodigo[num3], vcodigo[num7], TextCompare: false) == 0)
						{
							return enombre[num3];
						}
						num7++;
					}
					vtipo = (string[])Utils.CopyArray(vtipo, new string[num + 1]);
					vcodigo = (string[])Utils.CopyArray(vcodigo, new string[num + 1]);
					vcodigo[num] = ecodigo[num3];
					num++;
				}
				num3++;
			}
			return string.Empty;
		}
	}

	private bool BufferVacio()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdupL", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return !oleDbDataReader.HasRows;
		}
	}

	private bool ExisteExamen(string codigo)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM examenesdefL WHERE codigo= '" + codigo + "'", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}

	public int NumeroDe(string estructura)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT conjunto FROM elementosinfL WHERE seccion= 'X' AND contenido= '" + estructura + "'", oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["conjunto"]);
				return result;
			}
		}
		return result;
	}

	public string NombreDe(int conjunto)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT contenido FROM elementosinfL WHERE seccion= 'X' AND conjunto= " + Conversions.ToString(conjunto), oleDbConnection);
		string result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = oleDbDataReader["contenido"].ToString();
				return result;
			}
		}
		return result;
	}

	public int UltimaPrioridad()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT prioridad FROM examenesdefL ORDER BY prioridad DESC", oleDbConnection);
		int result = default;
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				result = Conversions.ToInteger(oleDbDataReader["prioridad"]);
				return result;
			}
		}
		return result;
	}
}
