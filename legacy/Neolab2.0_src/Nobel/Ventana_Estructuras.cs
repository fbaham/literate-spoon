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
public class Ventana_Estructuras : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("PElementos")]
	private Panel _PElementos;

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

	[AccessedThroughProperty("Button005")]
	private Button _Button005;

	[AccessedThroughProperty("Button003")]
	private Button _Button003;

	[AccessedThroughProperty("Button004")]
	private Button _Button004;

	[AccessedThroughProperty("Button002")]
	private Button _Button002;

	[AccessedThroughProperty("Button001")]
	private Button _Button001;

	[AccessedThroughProperty("PEfectos")]
	private Panel _PEfectos;

	[AccessedThroughProperty("BFuente")]
	private Button _BFuente;

	[AccessedThroughProperty("CBEfecto")]
	private ComboBox _CBEfecto;

	[AccessedThroughProperty("Label52")]
	private Label _Label52;

	[AccessedThroughProperty("CHCentrado")]
	private CheckBox _CHCentrado;

	[AccessedThroughProperty("CBTipoL")]
	private ComboBox _CBTipoL;

	[AccessedThroughProperty("CBTamano")]
	private ComboBox _CBTamano;

	[AccessedThroughProperty("CBFuente")]
	private ComboBox _CBFuente;

	[AccessedThroughProperty("Label42")]
	private Label _Label42;

	[AccessedThroughProperty("LPropiedades")]
	private Label _LPropiedades;

	[AccessedThroughProperty("PDefinicion")]
	private Panel _PDefinicion;

	[AccessedThroughProperty("HSX")]
	private HScrollBar _HSX;

	[AccessedThroughProperty("VSY")]
	private VScrollBar _VSY;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("TBPosY")]
	private TextBox _TBPosY;

	[AccessedThroughProperty("TBPosX")]
	private TextBox _TBPosX;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("CBDescripcion")]
	private ComboBox _CBDescripcion;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("BPegar")]
	private Button _BPegar;

	[AccessedThroughProperty("BCopiar")]
	private Button _BCopiar;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("DGVEstructuras")]
	private DataGridView _DGVEstructuras;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("TBNombre")]
	private TextBox _TBNombre;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("TBNumero")]
	private TextBox _TBNumero;

	[AccessedThroughProperty("CHVisible")]
	private CheckBox _CHVisible;

	[AccessedThroughProperty("CHNoVisibles")]
	private CheckBox _CHNoVisibles;

	[AccessedThroughProperty("Button011")]
	private Button _Button011;

	[AccessedThroughProperty("TextBox3")]
	private TextBox _TextBox3;

	[AccessedThroughProperty("TextBox4")]
	private TextBox _TextBox4;

	[AccessedThroughProperty("TextBox5")]
	private TextBox _TextBox5;

	[AccessedThroughProperty("TextBox6")]
	private TextBox _TextBox6;

	[AccessedThroughProperty("TBDescripcion")]
	private TextBox _TBDescripcion;

	[AccessedThroughProperty("PEncabezado")]
	private Panel _PEncabezado;

	[AccessedThroughProperty("CHVisibleE")]
	private CheckBox _CHVisibleE;

	[AccessedThroughProperty("Button1")]
	private Button _Button1;

	[AccessedThroughProperty("CBEfectoE")]
	private ComboBox _CBEfectoE;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("CBTipoE")]
	private ComboBox _CBTipoE;

	[AccessedThroughProperty("CBFuenteE")]
	private ComboBox _CBFuenteE;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TextBox8")]
	private TextBox _TextBox8;

	[AccessedThroughProperty("TextBox9")]
	private TextBox _TextBox9;

	[AccessedThroughProperty("TextBox10")]
	private TextBox _TextBox10;

	[AccessedThroughProperty("CBTamanoE")]
	private ComboBox _CBTamanoE;

	[AccessedThroughProperty("TextBox11")]
	private TextBox _TextBox11;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Button012")]
	private Button _Button012;

	[AccessedThroughProperty("CHCentradoE")]
	private CheckBox _CHCentradoE;

	[AccessedThroughProperty("CBEfectoB")]
	private ComboBox _CBEfectoB;

	[AccessedThroughProperty("PBorde")]
	private Panel _PBorde;

	[AccessedThroughProperty("HSA")]
	private HScrollBar _HSA;

	[AccessedThroughProperty("VSA")]
	private VScrollBar _VSA;

	[AccessedThroughProperty("TBAlto")]
	private TextBox _TBAlto;

	[AccessedThroughProperty("TBAncho")]
	private TextBox _TBAncho;

	[AccessedThroughProperty("CHVisibleB")]
	private CheckBox _CHVisibleB;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("TextBox12")]
	private TextBox _TextBox12;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("TBEncY")]
	private TextBox _TBEncY;

	[AccessedThroughProperty("TBEncX")]
	private TextBox _TBEncX;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("LYAbs")]
	private Label _LYAbs;

	[AccessedThroughProperty("TBDescEP")]
	private TextBox _TBDescEP;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Button013")]
	private Button _Button013;

	[AccessedThroughProperty("TBYAbs")]
	private TextBox _TBYAbs;

	[AccessedThroughProperty("BRecopilar")]
	private Button _BRecopilar;

	[AccessedThroughProperty("Button014")]
	private Button _Button014;

	private const int max = 14;

	private const int ajusteXB = 30;

	private const int ajusteYB = 55;

	private const int pre = 23;

	private Color colorbase;

	private Color colornegro;

	private Color colorgris;

	private Color colorprestacion;

	private Color colorresultado;

	private Color colorresultadoa;

	private Color colorunidad;

	private Color colormetodo;

	private Color colorreferencia;

	private Color colortmuestra;

	private Color colortexto;

	private Color colorliteral;

	private Color colorseleccion;

	private int elemento;

	private int conjunto;

	private int boton;

	private int numero;

	private Color[] colores;

	private string[] tipo;

	private int[] posicionx;

	private int[] posiciony;

	private int[] ingresox;

	private byte[] ingresoy;

	private byte[] visible;

	private string[] efecto1;

	private string[] efecto2;

	private byte[] efecto3;

	private byte[] efecto4;

	private byte[] efecto5;

	private string[] efecto1e;

	private string[] efecto2e;

	private byte[] efecto3e;

	private byte[] efecto4e;

	private byte[] efecto5e;

	private string[] absy;

	private string[] encx;

	private string[] ency;

	private string[] descripcion;

	private string[] mtipo;

	private int[] mposicionx;

	private int[] mposiciony;

	private int[] mingresox;

	private byte[] mingresoy;

	private byte[] mvisible;

	private string[] mefecto1;

	private string[] mefecto2;

	private byte[] mefecto3;

	private byte[] mefecto4;

	private byte[] mefecto5;

	private string[] mefecto1e;

	private string[] mefecto2e;

	private byte[] mefecto3e;

	private byte[] mefecto4e;

	private byte[] mefecto5e;

	private string[] mabsy;

	private string[] mencx;

	private string[] mency;

	private string[] mdescripcion;

	private string servidorlab;

	private string sel;

	private bool proceso;

	private bool nuevo;

	internal virtual Panel PElementos
	{
		[DebuggerNonUserCode]
		get
		{
			return _PElementos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_PElementos != null)
			{
				_PElementos.DragOver -= Panel1_DragOver;
				_PElementos.DragEnter -= Panel1_DragEnter;
			}
			_PElementos = value;
			if (_PElementos != null)
			{
				_PElementos.DragOver += Panel1_DragOver;
				_PElementos.DragEnter += Panel1_DragEnter;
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
				_Button003.MouseDown -= Buttons_MouseDown;
			}
			_Button003 = value;
			if (_Button003 != null)
			{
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
				_Button002.MouseDown -= Buttons_MouseDown;
			}
			_Button002 = value;
			if (_Button002 != null)
			{
				_Button002.MouseDown += Buttons_MouseDown;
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
				_Button001.MouseDown -= Buttons_MouseDown;
			}
			_Button001 = value;
			if (_Button001 != null)
			{
				_Button001.MouseDown += Buttons_MouseDown;
			}
		}
	}

	internal virtual Panel PEfectos
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEfectos;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEfectos = value;
		}
	}

	internal virtual Button BFuente
	{
		[DebuggerNonUserCode]
		get
		{
			return _BFuente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_BFuente != null)
			{
				_BFuente.Click -= BFuente_Click;
			}
			_BFuente = value;
			if (_BFuente != null)
			{
				_BFuente.Click += BFuente_Click;
			}
		}
	}

	internal virtual ComboBox CBEfecto
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEfecto;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEfecto != null)
			{
				_CBEfecto.SelectedIndexChanged -= CBEfecto_SelectedIndexChanged;
			}
			_CBEfecto = value;
			if (_CBEfecto != null)
			{
				_CBEfecto.SelectedIndexChanged += CBEfecto_SelectedIndexChanged;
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

	internal virtual CheckBox CHCentrado
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentrado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCentrado != null)
			{
				_CHCentrado.CheckedChanged -= CHCentrado_CheckedChanged;
			}
			_CHCentrado = value;
			if (_CHCentrado != null)
			{
				_CHCentrado.CheckedChanged += CHCentrado_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBTipoL
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoL;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoL != null)
			{
				_CBTipoL.SelectedIndexChanged -= CBTipoL_SelectedIndexChanged;
			}
			_CBTipoL = value;
			if (_CBTipoL != null)
			{
				_CBTipoL.SelectedIndexChanged += CBTipoL_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBTamano
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamano;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamano != null)
			{
				_CBTamano.SelectedIndexChanged -= CBTamano_SelectedIndexChanged;
			}
			_CBTamano = value;
			if (_CBTamano != null)
			{
				_CBTamano.SelectedIndexChanged += CBTamano_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBFuente
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuente;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuente != null)
			{
				_CBFuente.SelectedIndexChanged -= CBFuente_SelectedIndexChanged;
			}
			_CBFuente = value;
			if (_CBFuente != null)
			{
				_CBFuente.SelectedIndexChanged += CBFuente_SelectedIndexChanged;
			}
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

	internal virtual HScrollBar HSX
	{
		[DebuggerNonUserCode]
		get
		{
			return _HSX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_HSX != null)
			{
				_HSX.Scroll -= HSX_Scroll;
			}
			_HSX = value;
			if (_HSX != null)
			{
				_HSX.Scroll += HSX_Scroll;
			}
		}
	}

	internal virtual VScrollBar VSY
	{
		[DebuggerNonUserCode]
		get
		{
			return _VSY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_VSY != null)
			{
				_VSY.Scroll -= VSY_Scroll;
			}
			_VSY = value;
			if (_VSY != null)
			{
				_VSY.Scroll += VSY_Scroll;
			}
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

	internal virtual ComboBox CBDescripcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBDescripcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBDescripcion != null)
			{
				_CBDescripcion.SelectedIndexChanged -= CBDescripcion_SelectedIndexChanged;
			}
			_CBDescripcion = value;
			if (_CBDescripcion != null)
			{
				_CBDescripcion.SelectedIndexChanged += CBDescripcion_SelectedIndexChanged;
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

	internal virtual DataGridView DGVEstructuras
	{
		[DebuggerNonUserCode]
		get
		{
			return _DGVEstructuras;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_DGVEstructuras != null)
			{
				_DGVEstructuras.CurrentCellChanged -= DGVEstructuras_CurrentCellChanged;
			}
			_DGVEstructuras = value;
			if (_DGVEstructuras != null)
			{
				_DGVEstructuras.CurrentCellChanged += DGVEstructuras_CurrentCellChanged;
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
			_TBNombre = value;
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

	internal virtual TextBox TBNumero
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBNumero;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBNumero = value;
		}
	}

	internal virtual CheckBox CHVisible
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisible;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisible != null)
			{
				_CHVisible.CheckedChanged -= CHVisible_CheckedChanged;
			}
			_CHVisible = value;
			if (_CHVisible != null)
			{
				_CHVisible.CheckedChanged += CHVisible_CheckedChanged;
			}
		}
	}

	internal virtual CheckBox CHNoVisibles
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHNoVisibles;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHNoVisibles != null)
			{
				_CHNoVisibles.CheckedChanged -= CHNoVisibles_CheckedChanged;
			}
			_CHNoVisibles = value;
			if (_CHNoVisibles != null)
			{
				_CHNoVisibles.CheckedChanged += CHNoVisibles_CheckedChanged;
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

	internal virtual TextBox TextBox5
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox5;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox5 = value;
		}
	}

	internal virtual TextBox TextBox6
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox6;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox6 = value;
		}
	}

	internal virtual TextBox TBDescripcion
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDescripcion;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBDescripcion = value;
		}
	}

	internal virtual Panel PEncabezado
	{
		[DebuggerNonUserCode]
		get
		{
			return _PEncabezado;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_PEncabezado = value;
		}
	}

	internal virtual CheckBox CHVisibleE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleE != null)
			{
				_CHVisibleE.CheckedChanged -= CHVisibleE_CheckedChanged;
			}
			_CHVisibleE = value;
			if (_CHVisibleE != null)
			{
				_CHVisibleE.CheckedChanged += CHVisibleE_CheckedChanged;
			}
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

	internal virtual ComboBox CBEfectoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEfectoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBEfectoE != null)
			{
				_CBEfectoE.SelectedIndexChanged -= CBEfectoE_SelectedIndexChanged;
			}
			_CBEfectoE = value;
			if (_CBEfectoE != null)
			{
				_CBEfectoE.SelectedIndexChanged += CBEfectoE_SelectedIndexChanged;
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

	internal virtual ComboBox CBTipoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTipoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTipoE != null)
			{
				_CBTipoE.SelectedIndexChanged -= CBTipoE_SelectedIndexChanged;
			}
			_CBTipoE = value;
			if (_CBTipoE != null)
			{
				_CBTipoE.SelectedIndexChanged += CBTipoE_SelectedIndexChanged;
			}
		}
	}

	internal virtual ComboBox CBFuenteE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBFuenteE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBFuenteE != null)
			{
				_CBFuenteE.SelectedIndexChanged -= CBFuenteE_SelectedIndexChanged;
			}
			_CBFuenteE = value;
			if (_CBFuenteE != null)
			{
				_CBFuenteE.SelectedIndexChanged += CBFuenteE_SelectedIndexChanged;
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

	internal virtual TextBox TextBox8
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox8;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox8 = value;
		}
	}

	internal virtual TextBox TextBox9
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox9;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox9 = value;
		}
	}

	internal virtual TextBox TextBox10
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox10;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox10 = value;
		}
	}

	internal virtual ComboBox CBTamanoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBTamanoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CBTamanoE != null)
			{
				_CBTamanoE.SelectedIndexChanged -= CBTamanoE_SelectedIndexChanged;
			}
			_CBTamanoE = value;
			if (_CBTamanoE != null)
			{
				_CBTamanoE.SelectedIndexChanged += CBTamanoE_SelectedIndexChanged;
			}
		}
	}

	internal virtual TextBox TextBox11
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox11;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox11 = value;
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

	internal virtual CheckBox CHCentradoE
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHCentradoE;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHCentradoE != null)
			{
				_CHCentradoE.CheckedChanged -= CHCentradoE_CheckedChanged;
			}
			_CHCentradoE = value;
			if (_CHCentradoE != null)
			{
				_CHCentradoE.CheckedChanged += CHCentradoE_CheckedChanged;
			}
		}
	}

	internal virtual ComboBox CBEfectoB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CBEfectoB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_CBEfectoB = value;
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

	internal virtual HScrollBar HSA
	{
		[DebuggerNonUserCode]
		get
		{
			return _HSA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_HSA = value;
		}
	}

	internal virtual VScrollBar VSA
	{
		[DebuggerNonUserCode]
		get
		{
			return _VSA;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_VSA = value;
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
			_TBAlto = value;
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
			_TBAncho = value;
		}
	}

	internal virtual CheckBox CHVisibleB
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHVisibleB;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHVisibleB != null)
			{
				_CHVisibleB.CheckedChanged -= CHVisibleB_CheckedChanged;
			}
			_CHVisibleB = value;
			if (_CHVisibleB != null)
			{
				_CHVisibleB.CheckedChanged += CHVisibleB_CheckedChanged;
			}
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

	internal virtual TextBox TextBox12
	{
		[DebuggerNonUserCode]
		get
		{
			return _TextBox12;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TextBox12 = value;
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

	internal virtual TextBox TBEncY
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEncY;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBEncY != null)
			{
				_TBEncY.TextChanged -= TBEncY_TextChanged;
			}
			_TBEncY = value;
			if (_TBEncY != null)
			{
				_TBEncY.TextChanged += TBEncY_TextChanged;
			}
		}
	}

	internal virtual TextBox TBEncX
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBEncX;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBEncX != null)
			{
				_TBEncX.TextChanged -= TBEncX_TextChanged;
			}
			_TBEncX = value;
			if (_TBEncX != null)
			{
				_TBEncX.TextChanged += TBEncX_TextChanged;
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

	internal virtual Label LYAbs
	{
		[DebuggerNonUserCode]
		get
		{
			return _LYAbs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_LYAbs = value;
		}
	}

	internal virtual TextBox TBDescEP
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBDescEP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBDescEP != null)
			{
				_TBDescEP.TextChanged -= TBDescEP_TextChanged;
			}
			_TBDescEP = value;
			if (_TBDescEP != null)
			{
				_TBDescEP.TextChanged += TBDescEP_TextChanged;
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

	internal virtual TextBox TBYAbs
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBYAbs;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_TBYAbs != null)
			{
				_TBYAbs.TextChanged -= TBYAbs_TextChanged;
			}
			_TBYAbs = value;
			if (_TBYAbs != null)
			{
				_TBYAbs.TextChanged += TBYAbs_TextChanged;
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

	public Ventana_Estructuras()
	{
		Load += Estructuras_Load;
		FormClosed += Estructuras_FormClosed;
		__ENCList.Add(new WeakReference(this));
		colorbase = Color.Transparent;
		colornegro = Color.Black;
		colorgris = Color.Gainsboro;
		colorprestacion = Color.Beige;
		colorresultado = Color.AliceBlue;
		colorresultadoa = Color.Cornsilk;
		colorunidad = Color.PaleTurquoise;
		colormetodo = Color.FloralWhite;
		colorreferencia = Color.MintCream;
		colortmuestra = Color.Honeydew;
		colortexto = Color.Crimson;
		colorliteral = Color.GhostWhite;
		colorseleccion = Color.LightSteelBlue;
		numero = 0;
		colores = new Color[22];
		tipo = new string[15];
		posicionx = new int[15];
		posiciony = new int[15];
		ingresox = new int[15];
		ingresoy = new byte[15];
		visible = new byte[15];
		efecto1 = new string[15];
		efecto2 = new string[15];
		efecto3 = new byte[15];
		efecto4 = new byte[15];
		efecto5 = new byte[15];
		efecto1e = new string[15];
		efecto2e = new string[15];
		efecto3e = new byte[15];
		efecto4e = new byte[15];
		efecto5e = new byte[15];
		absy = new string[15];
		encx = new string[15];
		ency = new string[15];
		descripcion = new string[15];
		mtipo = new string[15];
		mposicionx = new int[15];
		mposiciony = new int[15];
		mingresox = new int[15];
		mingresoy = new byte[15];
		mvisible = new byte[15];
		mefecto1 = new string[15];
		mefecto2 = new string[15];
		mefecto3 = new byte[15];
		mefecto4 = new byte[15];
		mefecto5 = new byte[15];
		mefecto1e = new string[15];
		mefecto2e = new string[15];
		mefecto3e = new byte[15];
		mefecto4e = new byte[15];
		mefecto5e = new byte[15];
		mabsy = new string[15];
		mencx = new string[15];
		mency = new string[15];
		mdescripcion = new string[15];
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
		this._PElementos = new System.Windows.Forms.Panel();
		this._PElementos.DragOver += new System.Windows.Forms.DragEventHandler(this.Panel1_DragOver);
		this._PElementos.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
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
		this._Button003.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button004 = new System.Windows.Forms.Button();
		this._Button004.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button002 = new System.Windows.Forms.Button();
		this._Button002.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button001 = new System.Windows.Forms.Button();
		this._Button001.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.PEfectos = new System.Windows.Forms.Panel();
		this._CHVisible = new System.Windows.Forms.CheckBox();
		this._CHVisible.CheckedChanged += new System.EventHandler(this.CHVisible_CheckedChanged);
		this._BFuente = new System.Windows.Forms.Button();
		this._BFuente.Click += new System.EventHandler(this.BFuente_Click);
		this._CBEfecto = new System.Windows.Forms.ComboBox();
		this._CBEfecto.SelectedIndexChanged += new System.EventHandler(this.CBEfecto_SelectedIndexChanged);
		this.Label52 = new System.Windows.Forms.Label();
		this._CHCentrado = new System.Windows.Forms.CheckBox();
		this._CHCentrado.CheckedChanged += new System.EventHandler(this.CHCentrado_CheckedChanged);
		this._CBTipoL = new System.Windows.Forms.ComboBox();
		this._CBTipoL.SelectedIndexChanged += new System.EventHandler(this.CBTipoL_SelectedIndexChanged);
		this._CBFuente = new System.Windows.Forms.ComboBox();
		this._CBFuente.SelectedIndexChanged += new System.EventHandler(this.CBFuente_SelectedIndexChanged);
		this.Label42 = new System.Windows.Forms.Label();
		this.TextBox3 = new System.Windows.Forms.TextBox();
		this.TextBox4 = new System.Windows.Forms.TextBox();
		this.TextBox5 = new System.Windows.Forms.TextBox();
		this._CBTamano = new System.Windows.Forms.ComboBox();
		this._CBTamano.SelectedIndexChanged += new System.EventHandler(this.CBTamano_SelectedIndexChanged);
		this.TextBox6 = new System.Windows.Forms.TextBox();
		this.LPropiedades = new System.Windows.Forms.Label();
		this.PDefinicion = new System.Windows.Forms.Panel();
		this._TBYAbs = new System.Windows.Forms.TextBox();
		this._TBYAbs.TextChanged += new System.EventHandler(this.TBYAbs_TextChanged);
		this.LYAbs = new System.Windows.Forms.Label();
		this._HSX = new System.Windows.Forms.HScrollBar();
		this._HSX.Scroll += new System.Windows.Forms.ScrollEventHandler(this.HSX_Scroll);
		this._VSY = new System.Windows.Forms.VScrollBar();
		this._VSY.Scroll += new System.Windows.Forms.ScrollEventHandler(this.VSY_Scroll);
		this.Label4 = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.TBPosY = new System.Windows.Forms.TextBox();
		this.TBPosX = new System.Windows.Forms.TextBox();
		this.Label6 = new System.Windows.Forms.Label();
		this._CBDescripcion = new System.Windows.Forms.ComboBox();
		this._CBDescripcion.SelectedIndexChanged += new System.EventHandler(this.CBDescripcion_SelectedIndexChanged);
		this.Label3 = new System.Windows.Forms.Label();
		this.TBDescripcion = new System.Windows.Forms.TextBox();
		this._BPegar = new System.Windows.Forms.Button();
		this._BPegar.Click += new System.EventHandler(this.BPegar_Click);
		this._BCopiar = new System.Windows.Forms.Button();
		this._BCopiar.Click += new System.EventHandler(this.BCopiar_Click);
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this._DGVEstructuras = new System.Windows.Forms.DataGridView();
		this._DGVEstructuras.CurrentCellChanged += new System.EventHandler(this.DGVEstructuras_CurrentCellChanged);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.TBNombre = new System.Windows.Forms.TextBox();
		this.Label2 = new System.Windows.Forms.Label();
		this.TBNumero = new System.Windows.Forms.TextBox();
		this._CHNoVisibles = new System.Windows.Forms.CheckBox();
		this._CHNoVisibles.CheckedChanged += new System.EventHandler(this.CHNoVisibles_CheckedChanged);
		this.PEncabezado = new System.Windows.Forms.Panel();
		this._TBDescEP = new System.Windows.Forms.TextBox();
		this._TBDescEP.TextChanged += new System.EventHandler(this.TBDescEP_TextChanged);
		this.Label25 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this._TBEncY = new System.Windows.Forms.TextBox();
		this._TBEncY.TextChanged += new System.EventHandler(this.TBEncY_TextChanged);
		this._TBEncX = new System.Windows.Forms.TextBox();
		this._TBEncX.TextChanged += new System.EventHandler(this.TBEncX_TextChanged);
		this.Label26 = new System.Windows.Forms.Label();
		this._CHCentradoE = new System.Windows.Forms.CheckBox();
		this._CHCentradoE.CheckedChanged += new System.EventHandler(this.CHCentradoE_CheckedChanged);
		this.Label20 = new System.Windows.Forms.Label();
		this._CHVisibleE = new System.Windows.Forms.CheckBox();
		this._CHVisibleE.CheckedChanged += new System.EventHandler(this.CHVisibleE_CheckedChanged);
		this.Button1 = new System.Windows.Forms.Button();
		this._CBEfectoE = new System.Windows.Forms.ComboBox();
		this._CBEfectoE.SelectedIndexChanged += new System.EventHandler(this.CBEfectoE_SelectedIndexChanged);
		this.Label7 = new System.Windows.Forms.Label();
		this._CBTipoE = new System.Windows.Forms.ComboBox();
		this._CBTipoE.SelectedIndexChanged += new System.EventHandler(this.CBTipoE_SelectedIndexChanged);
		this._CBFuenteE = new System.Windows.Forms.ComboBox();
		this._CBFuenteE.SelectedIndexChanged += new System.EventHandler(this.CBFuenteE_SelectedIndexChanged);
		this.Label8 = new System.Windows.Forms.Label();
		this.TextBox8 = new System.Windows.Forms.TextBox();
		this.TextBox9 = new System.Windows.Forms.TextBox();
		this.TextBox10 = new System.Windows.Forms.TextBox();
		this._CBTamanoE = new System.Windows.Forms.ComboBox();
		this._CBTamanoE.SelectedIndexChanged += new System.EventHandler(this.CBTamanoE_SelectedIndexChanged);
		this.TextBox11 = new System.Windows.Forms.TextBox();
		this.CBEfectoB = new System.Windows.Forms.ComboBox();
		this.PBorde = new System.Windows.Forms.Panel();
		this.Label23 = new System.Windows.Forms.Label();
		this.HSA = new System.Windows.Forms.HScrollBar();
		this.VSA = new System.Windows.Forms.VScrollBar();
		this.TBAlto = new System.Windows.Forms.TextBox();
		this.TBAncho = new System.Windows.Forms.TextBox();
		this._CHVisibleB = new System.Windows.Forms.CheckBox();
		this._CHVisibleB.CheckedChanged += new System.EventHandler(this.CHVisibleB_CheckedChanged);
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.TextBox12 = new System.Windows.Forms.TextBox();
		this._BRecopilar = new System.Windows.Forms.Button();
		this._BRecopilar.Click += new System.EventHandler(this.BRecopilar_Click);
		this._PElementos.SuspendLayout();
		this.PEfectos.SuspendLayout();
		this.PDefinicion.SuspendLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEstructuras).BeginInit();
		this.PEncabezado.SuspendLayout();
		this.PBorde.SuspendLayout();
		this.SuspendLayout();
		this._PElementos.AllowDrop = true;
		this._PElementos.BackColor = System.Drawing.Color.Lavender;
		this._PElementos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._PElementos.Controls.Add(this._Button014);
		this._PElementos.Controls.Add(this._Button013);
		this._PElementos.Controls.Add(this._Button012);
		this._PElementos.Controls.Add(this._Button011);
		this._PElementos.Controls.Add(this._Button010);
		this._PElementos.Controls.Add(this._Button009);
		this._PElementos.Controls.Add(this._Button008);
		this._PElementos.Controls.Add(this._Button007);
		this._PElementos.Controls.Add(this._Button006);
		this._PElementos.Controls.Add(this._Button005);
		this._PElementos.Controls.Add(this._Button003);
		this._PElementos.Controls.Add(this._Button004);
		this._PElementos.Controls.Add(this._Button002);
		this._PElementos.Controls.Add(this._Button001);
		this._PElementos.Enabled = false;
		System.Windows.Forms.Panel pElementos = this._PElementos;
		System.Drawing.Point location = new System.Drawing.Point(18, 18);
		pElementos.Location = location;
		this._PElementos.Name = "PElementos";
		System.Windows.Forms.Panel pElementos2 = this._PElementos;
		System.Drawing.Size size = new System.Drawing.Size(621, 96);
		pElementos2.Size = size;
		this._PElementos.TabIndex = 64;
		this._Button014.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button = this._Button014;
		location = new System.Drawing.Point(265, 58);
		button.Location = location;
		this._Button014.Name = "Button014";
		System.Windows.Forms.Button button2 = this._Button014;
		size = new System.Drawing.Size(67, 19);
		button2.Size = size;
		this._Button014.TabIndex = 17;
		this._Button014.Text = "Elemento 14";
		this._Button014.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button014.UseVisualStyleBackColor = true;
		this._Button014.Visible = false;
		this._Button013.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button3 = this._Button013;
		location = new System.Drawing.Point(331, 58);
		button3.Location = location;
		this._Button013.Name = "Button013";
		System.Windows.Forms.Button button4 = this._Button013;
		size = new System.Drawing.Size(67, 19);
		button4.Size = size;
		this._Button013.TabIndex = 16;
		this._Button013.Text = "Elemento 10";
		this._Button013.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button013.UseVisualStyleBackColor = true;
		this._Button013.Visible = false;
		this._Button012.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button5 = this._Button012;
		location = new System.Drawing.Point(397, 58);
		button5.Location = location;
		this._Button012.Name = "Button012";
		System.Windows.Forms.Button button6 = this._Button012;
		size = new System.Drawing.Size(67, 19);
		button6.Size = size;
		this._Button012.TabIndex = 15;
		this._Button012.Text = "Elemento 10";
		this._Button012.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button012.UseVisualStyleBackColor = true;
		this._Button012.Visible = false;
		this._Button011.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button7 = this._Button011;
		location = new System.Drawing.Point(463, 58);
		button7.Location = location;
		this._Button011.Name = "Button011";
		System.Windows.Forms.Button button8 = this._Button011;
		size = new System.Drawing.Size(67, 19);
		button8.Size = size;
		this._Button011.TabIndex = 14;
		this._Button011.Text = "Elemento 10";
		this._Button011.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button011.UseVisualStyleBackColor = true;
		this._Button011.Visible = false;
		this._Button010.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button9 = this._Button010;
		location = new System.Drawing.Point(529, 58);
		button9.Location = location;
		this._Button010.Name = "Button010";
		System.Windows.Forms.Button button10 = this._Button010;
		size = new System.Drawing.Size(67, 19);
		button10.Size = size;
		this._Button010.TabIndex = 13;
		this._Button010.Text = "Elemento 10";
		this._Button010.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button010.UseVisualStyleBackColor = true;
		this._Button010.Visible = false;
		this._Button009.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button11 = this._Button009;
		location = new System.Drawing.Point(529, 76);
		button11.Location = location;
		this._Button009.Name = "Button009";
		System.Windows.Forms.Button button12 = this._Button009;
		size = new System.Drawing.Size(67, 19);
		button12.Size = size;
		this._Button009.TabIndex = 12;
		this._Button009.Text = "Elemento 9";
		this._Button009.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button009.UseVisualStyleBackColor = true;
		this._Button009.Visible = false;
		this._Button008.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button13 = this._Button008;
		location = new System.Drawing.Point(463, 76);
		button13.Location = location;
		this._Button008.Name = "Button008";
		System.Windows.Forms.Button button14 = this._Button008;
		size = new System.Drawing.Size(67, 19);
		button14.Size = size;
		this._Button008.TabIndex = 11;
		this._Button008.Text = "Elemento 8";
		this._Button008.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button008.UseVisualStyleBackColor = true;
		this._Button008.Visible = false;
		this._Button007.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button15 = this._Button007;
		location = new System.Drawing.Point(397, 76);
		button15.Location = location;
		this._Button007.Name = "Button007";
		System.Windows.Forms.Button button16 = this._Button007;
		size = new System.Drawing.Size(67, 19);
		button16.Size = size;
		this._Button007.TabIndex = 10;
		this._Button007.Text = "Elemento 7";
		this._Button007.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button007.UseVisualStyleBackColor = true;
		this._Button007.Visible = false;
		this._Button006.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button17 = this._Button006;
		location = new System.Drawing.Point(331, 76);
		button17.Location = location;
		this._Button006.Name = "Button006";
		System.Windows.Forms.Button button18 = this._Button006;
		size = new System.Drawing.Size(67, 19);
		button18.Size = size;
		this._Button006.TabIndex = 9;
		this._Button006.Text = "Elemento 6";
		this._Button006.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button006.UseVisualStyleBackColor = true;
		this._Button006.Visible = false;
		this._Button005.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button19 = this._Button005;
		location = new System.Drawing.Point(265, 76);
		button19.Location = location;
		this._Button005.Name = "Button005";
		System.Windows.Forms.Button button20 = this._Button005;
		size = new System.Drawing.Size(67, 19);
		button20.Size = size;
		this._Button005.TabIndex = 8;
		this._Button005.Text = "Elemento 5";
		this._Button005.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button005.UseVisualStyleBackColor = true;
		this._Button005.Visible = false;
		this._Button003.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button21 = this._Button003;
		location = new System.Drawing.Point(133, 76);
		button21.Location = location;
		this._Button003.Name = "Button003";
		System.Windows.Forms.Button button22 = this._Button003;
		size = new System.Drawing.Size(67, 19);
		button22.Size = size;
		this._Button003.TabIndex = 7;
		this._Button003.Text = "Elemento 3";
		this._Button003.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button003.UseVisualStyleBackColor = true;
		this._Button003.Visible = false;
		this._Button004.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button23 = this._Button004;
		location = new System.Drawing.Point(199, 76);
		button23.Location = location;
		this._Button004.Name = "Button004";
		System.Windows.Forms.Button button24 = this._Button004;
		size = new System.Drawing.Size(67, 19);
		button24.Size = size;
		this._Button004.TabIndex = 7;
		this._Button004.Text = "Elemento 4";
		this._Button004.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button004.UseVisualStyleBackColor = true;
		this._Button004.Visible = false;
		this._Button002.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button002.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button25 = this._Button002;
		location = new System.Drawing.Point(75, 76);
		button25.Location = location;
		this._Button002.Name = "Button002";
		System.Windows.Forms.Button button26 = this._Button002;
		size = new System.Drawing.Size(67, 19);
		button26.Size = size;
		this._Button002.TabIndex = 6;
		this._Button002.Text = "Elemento 2";
		this._Button002.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button002.UseVisualStyleBackColor = true;
		this._Button002.Visible = false;
		this._Button001.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button001.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		System.Windows.Forms.Button button27 = this._Button001;
		location = new System.Drawing.Point(9, 76);
		button27.Location = location;
		this._Button001.Name = "Button001";
		System.Windows.Forms.Button button28 = this._Button001;
		size = new System.Drawing.Size(67, 19);
		button28.Size = size;
		this._Button001.TabIndex = 5;
		this._Button001.Text = "Elemento 1";
		this._Button001.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button001.UseVisualStyleBackColor = true;
		this._Button001.Visible = false;
		this.PEfectos.BackColor = System.Drawing.Color.Transparent;
		this.PEfectos.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEfectos.Controls.Add(this._CHVisible);
		this.PEfectos.Controls.Add(this._BFuente);
		this.PEfectos.Controls.Add(this._CBEfecto);
		this.PEfectos.Controls.Add(this.Label52);
		this.PEfectos.Controls.Add(this._CHCentrado);
		this.PEfectos.Controls.Add(this._CBTipoL);
		this.PEfectos.Controls.Add(this._CBFuente);
		this.PEfectos.Controls.Add(this.Label42);
		this.PEfectos.Controls.Add(this.TextBox3);
		this.PEfectos.Controls.Add(this.TextBox4);
		this.PEfectos.Controls.Add(this.TextBox5);
		this.PEfectos.Controls.Add(this._CBTamano);
		this.PEfectos.Controls.Add(this.TextBox6);
		System.Windows.Forms.Panel pEfectos = this.PEfectos;
		location = new System.Drawing.Point(652, 123);
		pEfectos.Location = location;
		this.PEfectos.Name = "PEfectos";
		System.Windows.Forms.Panel pEfectos2 = this.PEfectos;
		size = new System.Drawing.Size(346, 65);
		pEfectos2.Size = size;
		this.PEfectos.TabIndex = 79;
		this._CHVisible.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisible = this._CHVisible;
		location = new System.Drawing.Point(274, 35);
		cHVisible.Location = location;
		this._CHVisible.Name = "CHVisible";
		System.Windows.Forms.CheckBox cHVisible2 = this._CHVisible;
		size = new System.Drawing.Size(62, 17);
		cHVisible2.Size = size;
		this._CHVisible.TabIndex = 131;
		this._CHVisible.Text = "visible";
		this._CHVisible.UseVisualStyleBackColor = true;
		this._BFuente.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button bFuente = this._BFuente;
		location = new System.Drawing.Point(72, 8);
		bFuente.Location = location;
		this._BFuente.Name = "BFuente";
		System.Windows.Forms.Button bFuente2 = this._BFuente;
		size = new System.Drawing.Size(17, 23);
		bFuente2.Size = size;
		this._BFuente.TabIndex = 130;
		this._BFuente.Text = "!";
		this._BFuente.UseVisualStyleBackColor = true;
		this._CBEfecto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEfecto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEfecto.FormattingEnabled = true;
		this._CBEfecto.Items.AddRange(new object[3] { "", "subrayado", "enmarcado" });
		System.Windows.Forms.ComboBox cBEfecto = this._CBEfecto;
		location = new System.Drawing.Point(92, 32);
		cBEfecto.Location = location;
		this._CBEfecto.Name = "CBEfecto";
		System.Windows.Forms.ComboBox cBEfecto2 = this._CBEfecto;
		size = new System.Drawing.Size(92, 21);
		cBEfecto2.Size = size;
		this._CBEfecto.TabIndex = 109;
		this.Label52.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label52.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label = this.Label52;
		location = new System.Drawing.Point(14, 32);
		label.Location = location;
		this.Label52.Name = "Label52";
		System.Windows.Forms.Label label2 = this.Label52;
		size = new System.Drawing.Size(74, 21);
		label2.Size = size;
		this.Label52.TabIndex = 108;
		this.Label52.Text = "Efecto";
		this._CHCentrado.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentrado = this._CHCentrado;
		location = new System.Drawing.Point(193, 35);
		cHCentrado.Location = location;
		this._CHCentrado.Name = "CHCentrado";
		System.Windows.Forms.CheckBox cHCentrado2 = this._CHCentrado;
		size = new System.Drawing.Size(76, 17);
		cHCentrado2.Size = size;
		this._CHCentrado.TabIndex = 107;
		this._CHCentrado.Text = "centrado";
		this._CHCentrado.UseVisualStyleBackColor = true;
		this._CBTipoL.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoL.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoL.FormattingEnabled = true;
		this._CBTipoL.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoL = this._CBTipoL;
		location = new System.Drawing.Point(189, 9);
		cBTipoL.Location = location;
		this._CBTipoL.Name = "CBTipoL";
		System.Windows.Forms.ComboBox cBTipoL2 = this._CBTipoL;
		size = new System.Drawing.Size(84, 21);
		cBTipoL2.Size = size;
		this._CBTipoL.TabIndex = 106;
		this._CBFuente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuente.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuente.FormattingEnabled = true;
		this._CBFuente.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuente = this._CBFuente;
		location = new System.Drawing.Point(92, 9);
		cBFuente.Location = location;
		this._CBFuente.Name = "CBFuente";
		System.Windows.Forms.ComboBox cBFuente2 = this._CBFuente;
		size = new System.Drawing.Size(92, 21);
		cBFuente2.Size = size;
		this._CBFuente.TabIndex = 104;
		this.Label42.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label42.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label3 = this.Label42;
		location = new System.Drawing.Point(14, 9);
		label3.Location = location;
		this.Label42.Name = "Label42";
		System.Windows.Forms.Label label4 = this.Label42;
		size = new System.Drawing.Size(56, 21);
		label4.Size = size;
		this.Label42.TabIndex = 103;
		this.Label42.Text = "Fuente";
		this.TextBox3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox = this.TextBox3;
		location = new System.Drawing.Point(91, 9);
		textBox.Location = location;
		this.TextBox3.MaxLength = 2;
		this.TextBox3.Name = "TextBox3";
		this.TextBox3.ReadOnly = true;
		System.Windows.Forms.TextBox textBox2 = this.TextBox3;
		size = new System.Drawing.Size(94, 21);
		textBox2.Size = size;
		this.TextBox3.TabIndex = 132;
		this.TextBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TextBox4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox4.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox3 = this.TextBox4;
		location = new System.Drawing.Point(91, 32);
		textBox3.Location = location;
		this.TextBox4.MaxLength = 2;
		this.TextBox4.Name = "TextBox4";
		this.TextBox4.ReadOnly = true;
		System.Windows.Forms.TextBox textBox4 = this.TextBox4;
		size = new System.Drawing.Size(94, 21);
		textBox4.Size = size;
		this.TextBox4.TabIndex = 133;
		this.TextBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TextBox5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox5.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox5 = this.TextBox5;
		location = new System.Drawing.Point(188, 9);
		textBox5.Location = location;
		this.TextBox5.MaxLength = 2;
		this.TextBox5.Name = "TextBox5";
		this.TextBox5.ReadOnly = true;
		System.Windows.Forms.TextBox textBox6 = this.TextBox5;
		size = new System.Drawing.Size(86, 21);
		textBox6.Size = size;
		this.TextBox5.TabIndex = 134;
		this.TextBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTamano.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamano.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamano.FormattingEnabled = true;
		this._CBTamano.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamano = this._CBTamano;
		location = new System.Drawing.Point(278, 9);
		cBTamano.Location = location;
		this._CBTamano.Name = "CBTamano";
		System.Windows.Forms.ComboBox cBTamano2 = this._CBTamano;
		size = new System.Drawing.Size(52, 21);
		cBTamano2.Size = size;
		this._CBTamano.TabIndex = 105;
		this.TextBox6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox7 = this.TextBox6;
		location = new System.Drawing.Point(277, 9);
		textBox7.Location = location;
		this.TextBox6.MaxLength = 2;
		this.TextBox6.Name = "TextBox6";
		this.TextBox6.ReadOnly = true;
		System.Windows.Forms.TextBox textBox8 = this.TextBox6;
		size = new System.Drawing.Size(54, 21);
		textBox8.Size = size;
		this.TextBox6.TabIndex = 135;
		this.TextBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LPropiedades.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedades.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedades = this.LPropiedades;
		location = new System.Drawing.Point(652, 18);
		lPropiedades.Location = location;
		this.LPropiedades.Name = "LPropiedades";
		System.Windows.Forms.Label lPropiedades2 = this.LPropiedades;
		size = new System.Drawing.Size(346, 22);
		lPropiedades2.Size = size;
		this.LPropiedades.TabIndex = 81;
		this.LPropiedades.Text = "Propiedades";
		this.LPropiedades.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.PDefinicion.BackColor = System.Drawing.Color.Transparent;
		this.PDefinicion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PDefinicion.Controls.Add(this._TBYAbs);
		this.PDefinicion.Controls.Add(this.LYAbs);
		this.PDefinicion.Controls.Add(this._HSX);
		this.PDefinicion.Controls.Add(this._VSY);
		this.PDefinicion.Controls.Add(this.Label4);
		this.PDefinicion.Controls.Add(this.Label1);
		this.PDefinicion.Controls.Add(this.TBPosY);
		this.PDefinicion.Controls.Add(this.TBPosX);
		this.PDefinicion.Controls.Add(this.Label6);
		this.PDefinicion.Controls.Add(this._CBDescripcion);
		this.PDefinicion.Controls.Add(this.Label3);
		this.PDefinicion.Controls.Add(this.TBDescripcion);
		System.Windows.Forms.Panel pDefinicion = this.PDefinicion;
		location = new System.Drawing.Point(652, 39);
		pDefinicion.Location = location;
		this.PDefinicion.Name = "PDefinicion";
		System.Windows.Forms.Panel pDefinicion2 = this.PDefinicion;
		size = new System.Drawing.Size(346, 85);
		pDefinicion2.Size = size;
		this.PDefinicion.TabIndex = 80;
		this._TBYAbs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBYAbs.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBYAbs = this._TBYAbs;
		location = new System.Drawing.Point(296, 31);
		tBYAbs.Location = location;
		this._TBYAbs.MaxLength = 3;
		this._TBYAbs.Name = "TBYAbs";
		System.Windows.Forms.TextBox tBYAbs2 = this._TBYAbs;
		size = new System.Drawing.Size(38, 21);
		tBYAbs2.Size = size;
		this._TBYAbs.TabIndex = 141;
		this._TBYAbs.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.LYAbs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label lYAbs = this.LYAbs;
		location = new System.Drawing.Point(249, 31);
		lYAbs.Location = location;
		this.LYAbs.Name = "LYAbs";
		System.Windows.Forms.Label lYAbs2 = this.LYAbs;
		size = new System.Drawing.Size(45, 21);
		lYAbs2.Size = size;
		this.LYAbs.TabIndex = 102;
		this.LYAbs.Text = "Y Abs.";
		this._HSX.LargeChange = 1;
		System.Windows.Forms.HScrollBar hSX = this._HSX;
		location = new System.Drawing.Point(133, 34);
		hSX.Location = location;
		this._HSX.Maximum = 999;
		this._HSX.Minimum = 1;
		this._HSX.Name = "HSX";
		System.Windows.Forms.HScrollBar hSX2 = this._HSX;
		size = new System.Drawing.Size(28, 16);
		hSX2.Size = size;
		this._HSX.TabIndex = 81;
		this._HSX.Value = 1;
		this._VSY.LargeChange = 1;
		System.Windows.Forms.VScrollBar vSY = this._VSY;
		location = new System.Drawing.Point(222, 30);
		vSY.Location = location;
		this._VSY.Maximum = 999;
		this._VSY.Minimum = 1;
		this._VSY.Name = "VSY";
		System.Windows.Forms.VScrollBar vSY2 = this._VSY;
		size = new System.Drawing.Size(16, 22);
		vSY2.Size = size;
		this._VSY.TabIndex = 80;
		this._VSY.Value = 1;
		this.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label5 = this.Label4;
		location = new System.Drawing.Point(162, 31);
		label5.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label6 = this.Label4;
		size = new System.Drawing.Size(16, 21);
		label6.Size = size;
		this.Label4.TabIndex = 77;
		this.Label4.Text = "Y";
		this.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label7 = this.Label1;
		location = new System.Drawing.Point(74, 31);
		label7.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label8 = this.Label1;
		size = new System.Drawing.Size(15, 21);
		label8.Size = size;
		this.Label1.TabIndex = 76;
		this.Label1.Text = "X";
		this.TBPosY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosY.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosY = this.TBPosY;
		location = new System.Drawing.Point(181, 31);
		tBPosY.Location = location;
		this.TBPosY.MaxLength = 2;
		this.TBPosY.Name = "TBPosY";
		this.TBPosY.ReadOnly = true;
		System.Windows.Forms.TextBox tBPosY2 = this.TBPosY;
		size = new System.Drawing.Size(38, 21);
		tBPosY2.Size = size;
		this.TBPosY.TabIndex = 75;
		this.TBPosY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBPosX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBPosX.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBPosX = this.TBPosX;
		location = new System.Drawing.Point(91, 31);
		tBPosX.Location = location;
		this.TBPosX.MaxLength = 2;
		this.TBPosX.Name = "TBPosX";
		this.TBPosX.ReadOnly = true;
		System.Windows.Forms.TextBox tBPosX2 = this.TBPosX;
		size = new System.Drawing.Size(38, 21);
		tBPosX2.Size = size;
		this.TBPosX.TabIndex = 74;
		this.TBPosX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label6.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label9 = this.Label6;
		location = new System.Drawing.Point(14, 31);
		label9.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label10 = this.Label6;
		size = new System.Drawing.Size(58, 21);
		label10.Size = size;
		this.Label6.TabIndex = 71;
		this.Label6.Text = "Posición";
		this._CBDescripcion.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBDescripcion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBDescripcion.FormattingEnabled = true;
		this._CBDescripcion.Items.AddRange(new object[13]
		{
			"(Indefinido)", "Examen", "Resultado", "Unidad", "Valor de Referencia", "Método", "Res. Anterior", "Tipo de Muestra", "Imagen", "Texto",
			"Título", "Pie Página", "Borde"
		});
		System.Windows.Forms.ComboBox cBDescripcion = this._CBDescripcion;
		location = new System.Drawing.Point(189, 8);
		cBDescripcion.Location = location;
		this._CBDescripcion.Name = "CBDescripcion";
		System.Windows.Forms.ComboBox cBDescripcion2 = this._CBDescripcion;
		size = new System.Drawing.Size(145, 21);
		cBDescripcion2.Size = size;
		this._CBDescripcion.TabIndex = 5;
		this._CBDescripcion.Visible = false;
		this.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label3.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label11 = this.Label3;
		location = new System.Drawing.Point(14, 8);
		label11.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label12 = this.Label3;
		size = new System.Drawing.Size(75, 21);
		label12.Size = size;
		this.Label3.TabIndex = 4;
		this.Label3.Text = "Clase";
		this.TBDescripcion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBDescripcion.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDescripcion = this.TBDescripcion;
		location = new System.Drawing.Point(91, 8);
		tBDescripcion.Location = location;
		this.TBDescripcion.MaxLength = 2;
		this.TBDescripcion.Name = "TBDescripcion";
		this.TBDescripcion.ReadOnly = true;
		System.Windows.Forms.TextBox tBDescripcion2 = this.TBDescripcion;
		size = new System.Drawing.Size(128, 21);
		tBDescripcion2.Size = size;
		this.TBDescripcion.TabIndex = 100;
		this._BPegar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bPegar = this._BPegar;
		location = new System.Drawing.Point(576, 329);
		bPegar.Location = location;
		this._BPegar.Name = "BPegar";
		System.Windows.Forms.Button bPegar2 = this._BPegar;
		size = new System.Drawing.Size(68, 23);
		bPegar2.Size = size;
		this._BPegar.TabIndex = 88;
		this._BPegar.Text = "Pegar";
		this._BPegar.UseVisualStyleBackColor = false;
		this._BPegar.Visible = false;
		this._BCopiar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bCopiar = this._BCopiar;
		location = new System.Drawing.Point(503, 329);
		bCopiar.Location = location;
		this._BCopiar.Name = "BCopiar";
		System.Windows.Forms.Button bCopiar2 = this._BCopiar;
		size = new System.Drawing.Size(68, 23);
		bCopiar2.Size = size;
		this._BCopiar.TabIndex = 87;
		this._BCopiar.Text = "Copiar";
		this._BCopiar.UseVisualStyleBackColor = false;
		this._BModificar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(111, 329);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(68, 24);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 93;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = false;
		this._DGVEstructuras.AllowUserToAddRows = false;
		this._DGVEstructuras.AllowUserToDeleteRows = false;
		this._DGVEstructuras.BackgroundColor = System.Drawing.Color.Ivory;
		this._DGVEstructuras.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
		System.Windows.Forms.DataGridView dGVEstructuras = this._DGVEstructuras;
		location = new System.Drawing.Point(38, 172);
		dGVEstructuras.Location = location;
		this._DGVEstructuras.Name = "DGVEstructuras";
		this._DGVEstructuras.ReadOnly = true;
		this._DGVEstructuras.RowHeadersWidth = 24;
		this._DGVEstructuras.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
		this._DGVEstructuras.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
		System.Windows.Forms.DataGridView dGVEstructuras2 = this._DGVEstructuras;
		size = new System.Drawing.Size(285, 153);
		dGVEstructuras2.Size = size;
		this._DGVEstructuras.TabIndex = 92;
		this._BCrear.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(38, 329);
		bCrear.Location = location;
		this._BCrear.Name = "BCrear";
		System.Windows.Forms.Button bCrear2 = this._BCrear;
		size = new System.Drawing.Size(68, 24);
		bCrear2.Size = size;
		this._BCrear.TabIndex = 91;
		this._BCrear.Text = "Crear";
		this._BCrear.UseVisualStyleBackColor = false;
		this._BEliminar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(182, 329);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(67, 24);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 94;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = false;
		this._BCancelar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(255, 329);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(68, 24);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 90;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = false;
		this._BCancelar.Visible = false;
		this._BAceptar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(182, 329);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(68, 24);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 89;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = false;
		this._BAceptar.Visible = false;
		System.Windows.Forms.TextBox tBNombre = this.TBNombre;
		location = new System.Drawing.Point(99, 145);
		tBNombre.Location = location;
		this.TBNombre.MaxLength = 50;
		this.TBNombre.Name = "TBNombre";
		System.Windows.Forms.TextBox tBNombre2 = this.TBNombre;
		size = new System.Drawing.Size(224, 21);
		tBNombre2.Size = size;
		this.TBNombre.TabIndex = 95;
		this.Label2.BackColor = System.Drawing.Color.Transparent;
		this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label13 = this.Label2;
		location = new System.Drawing.Point(39, 145);
		label13.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label14 = this.Label2;
		size = new System.Drawing.Size(58, 21);
		label14.Size = size;
		this.Label2.TabIndex = 96;
		this.Label2.Text = "Nombre";
		System.Windows.Forms.TextBox tBNumero = this.TBNumero;
		location = new System.Drawing.Point(328, 145);
		tBNumero.Location = location;
		this.TBNumero.Name = "TBNumero";
		System.Windows.Forms.TextBox tBNumero2 = this.TBNumero;
		size = new System.Drawing.Size(40, 21);
		tBNumero2.Size = size;
		this.TBNumero.TabIndex = 97;
		this.TBNumero.Visible = false;
		this._CHNoVisibles.AutoSize = true;
		this._CHNoVisibles.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHNoVisibles = this._CHNoVisibles;
		location = new System.Drawing.Point(515, 143);
		cHNoVisibles.Location = location;
		this._CHNoVisibles.Name = "CHNoVisibles";
		System.Windows.Forms.CheckBox cHNoVisibles2 = this._CHNoVisibles;
		size = new System.Drawing.Size(135, 17);
		cHNoVisibles2.Size = size;
		this._CHNoVisibles.TabIndex = 124;
		this._CHNoVisibles.Text = "mostrar no visibles";
		this._CHNoVisibles.UseVisualStyleBackColor = false;
		this.PEncabezado.BackColor = System.Drawing.Color.Transparent;
		this.PEncabezado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncabezado.Controls.Add(this._TBDescEP);
		this.PEncabezado.Controls.Add(this.Label25);
		this.PEncabezado.Controls.Add(this.Label24);
		this.PEncabezado.Controls.Add(this._TBEncY);
		this.PEncabezado.Controls.Add(this._TBEncX);
		this.PEncabezado.Controls.Add(this.Label26);
		this.PEncabezado.Controls.Add(this._CHCentradoE);
		this.PEncabezado.Controls.Add(this.Label20);
		this.PEncabezado.Controls.Add(this._CHVisibleE);
		this.PEncabezado.Controls.Add(this.Button1);
		this.PEncabezado.Controls.Add(this._CBEfectoE);
		this.PEncabezado.Controls.Add(this.Label7);
		this.PEncabezado.Controls.Add(this._CBTipoE);
		this.PEncabezado.Controls.Add(this._CBFuenteE);
		this.PEncabezado.Controls.Add(this.Label8);
		this.PEncabezado.Controls.Add(this.TextBox8);
		this.PEncabezado.Controls.Add(this.TextBox9);
		this.PEncabezado.Controls.Add(this.TextBox10);
		this.PEncabezado.Controls.Add(this._CBTamanoE);
		this.PEncabezado.Controls.Add(this.TextBox11);
		System.Windows.Forms.Panel pEncabezado = this.PEncabezado;
		location = new System.Drawing.Point(652, 194);
		pEncabezado.Location = location;
		this.PEncabezado.Name = "PEncabezado";
		System.Windows.Forms.Panel pEncabezado2 = this.PEncabezado;
		size = new System.Drawing.Size(346, 130);
		pEncabezado2.Size = size;
		this.PEncabezado.TabIndex = 125;
		this._TBDescEP.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBDescEP.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBDescEP = this._TBDescEP;
		location = new System.Drawing.Point(91, 55);
		tBDescEP.Location = location;
		this._TBDescEP.MaxLength = 50;
		this._TBDescEP.Name = "TBDescEP";
		System.Windows.Forms.TextBox tBDescEP2 = this._TBDescEP;
		size = new System.Drawing.Size(183, 21);
		tBDescEP2.Size = size;
		this._TBDescEP.TabIndex = 144;
		this.Label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label25.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label15 = this.Label25;
		location = new System.Drawing.Point(14, 55);
		label15.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label16 = this.Label25;
		size = new System.Drawing.Size(74, 21);
		label16.Size = size;
		this.Label25.TabIndex = 143;
		this.Label25.Text = "Texto";
		this.Label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label17 = this.Label24;
		location = new System.Drawing.Point(107, 25);
		label17.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label18 = this.Label24;
		size = new System.Drawing.Size(49, 21);
		label18.Size = size;
		this.Label24.TabIndex = 142;
		this.Label24.Text = "Y Rel.";
		this._TBEncY.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBEncY.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEncY = this._TBEncY;
		location = new System.Drawing.Point(158, 25);
		tBEncY.Location = location;
		this._TBEncY.MaxLength = 3;
		this._TBEncY.Name = "TBEncY";
		System.Windows.Forms.TextBox tBEncY2 = this._TBEncY;
		size = new System.Drawing.Size(38, 21);
		tBEncY2.Size = size;
		this._TBEncY.TabIndex = 140;
		this._TBEncY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._TBEncX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBEncX.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBEncX = this._TBEncX;
		location = new System.Drawing.Point(65, 25);
		tBEncX.Location = location;
		this._TBEncX.MaxLength = 2;
		this._TBEncX.Name = "TBEncX";
		System.Windows.Forms.TextBox tBEncX2 = this._TBEncX;
		size = new System.Drawing.Size(38, 21);
		tBEncX2.Size = size;
		this._TBEncX.TabIndex = 139;
		this._TBEncX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label26.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label19 = this.Label26;
		location = new System.Drawing.Point(14, 25);
		label19.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label20 = this.Label26;
		size = new System.Drawing.Size(49, 21);
		label20.Size = size;
		this.Label26.TabIndex = 138;
		this.Label26.Text = "X Rel.";
		this._CHCentradoE.AutoSize = true;
		System.Windows.Forms.CheckBox cHCentradoE = this._CHCentradoE;
		location = new System.Drawing.Point(193, 104);
		cHCentradoE.Location = location;
		this._CHCentradoE.Name = "CHCentradoE";
		System.Windows.Forms.CheckBox cHCentradoE2 = this._CHCentradoE;
		size = new System.Drawing.Size(76, 17);
		cHCentradoE2.Size = size;
		this._CHCentradoE.TabIndex = 137;
		this._CHCentradoE.Text = "centrado";
		this._CHCentradoE.UseVisualStyleBackColor = true;
		this.Label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label21 = this.Label20;
		location = new System.Drawing.Point(-1, -1);
		label21.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label22 = this.Label20;
		size = new System.Drawing.Size(346, 20);
		label22.Size = size;
		this.Label20.TabIndex = 136;
		this.Label20.Text = "Encabezado/Pie de Página";
		this._CHVisibleE.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleE = this._CHVisibleE;
		location = new System.Drawing.Point(274, 104);
		cHVisibleE.Location = location;
		this._CHVisibleE.Name = "CHVisibleE";
		System.Windows.Forms.CheckBox cHVisibleE2 = this._CHVisibleE;
		size = new System.Drawing.Size(62, 17);
		cHVisibleE2.Size = size;
		this._CHVisibleE.TabIndex = 131;
		this._CHVisibleE.Text = "visible";
		this._CHVisibleE.UseVisualStyleBackColor = true;
		this.Button1.Font = new System.Drawing.Font("Tahoma", 9f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this.Button1;
		location = new System.Drawing.Point(72, 77);
		button29.Location = location;
		this.Button1.Name = "Button1";
		System.Windows.Forms.Button button30 = this.Button1;
		size = new System.Drawing.Size(17, 23);
		button30.Size = size;
		this.Button1.TabIndex = 130;
		this.Button1.Text = "!";
		this.Button1.UseVisualStyleBackColor = true;
		this._CBEfectoE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBEfectoE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBEfectoE.FormattingEnabled = true;
		this._CBEfectoE.Items.AddRange(new object[3] { "", "subrayado", "enmarcado" });
		System.Windows.Forms.ComboBox cBEfectoE = this._CBEfectoE;
		location = new System.Drawing.Point(92, 101);
		cBEfectoE.Location = location;
		this._CBEfectoE.Name = "CBEfectoE";
		System.Windows.Forms.ComboBox cBEfectoE2 = this._CBEfectoE;
		size = new System.Drawing.Size(92, 21);
		cBEfectoE2.Size = size;
		this._CBEfectoE.TabIndex = 109;
		this.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label7.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label23 = this.Label7;
		location = new System.Drawing.Point(14, 101);
		label23.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label24 = this.Label7;
		size = new System.Drawing.Size(74, 21);
		label24.Size = size;
		this.Label7.TabIndex = 108;
		this.Label7.Text = "Efecto";
		this._CBTipoE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTipoE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTipoE.FormattingEnabled = true;
		this._CBTipoE.Items.AddRange(new object[4] { "", "normal", "negrita", "cursiva" });
		System.Windows.Forms.ComboBox cBTipoE = this._CBTipoE;
		location = new System.Drawing.Point(189, 78);
		cBTipoE.Location = location;
		this._CBTipoE.Name = "CBTipoE";
		System.Windows.Forms.ComboBox cBTipoE2 = this._CBTipoE;
		size = new System.Drawing.Size(84, 21);
		cBTipoE2.Size = size;
		this._CBTipoE.TabIndex = 106;
		this._CBFuenteE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBFuenteE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBFuenteE.FormattingEnabled = true;
		this._CBFuenteE.Items.AddRange(new object[5] { "", "Verdana", "New Roman", "Arial", "Sans Serif" });
		System.Windows.Forms.ComboBox cBFuenteE = this._CBFuenteE;
		location = new System.Drawing.Point(92, 78);
		cBFuenteE.Location = location;
		this._CBFuenteE.Name = "CBFuenteE";
		System.Windows.Forms.ComboBox cBFuenteE2 = this._CBFuenteE;
		size = new System.Drawing.Size(92, 21);
		cBFuenteE2.Size = size;
		this._CBFuenteE.TabIndex = 104;
		this.Label8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label25 = this.Label8;
		location = new System.Drawing.Point(14, 78);
		label25.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label26 = this.Label8;
		size = new System.Drawing.Size(56, 21);
		label26.Size = size;
		this.Label8.TabIndex = 103;
		this.Label8.Text = "Fuente";
		this.TextBox8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox8.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox9 = this.TextBox8;
		location = new System.Drawing.Point(91, 78);
		textBox9.Location = location;
		this.TextBox8.MaxLength = 2;
		this.TextBox8.Name = "TextBox8";
		this.TextBox8.ReadOnly = true;
		System.Windows.Forms.TextBox textBox10 = this.TextBox8;
		size = new System.Drawing.Size(94, 21);
		textBox10.Size = size;
		this.TextBox8.TabIndex = 132;
		this.TextBox8.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TextBox9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox9.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox11 = this.TextBox9;
		location = new System.Drawing.Point(91, 101);
		textBox11.Location = location;
		this.TextBox9.MaxLength = 2;
		this.TextBox9.Name = "TextBox9";
		this.TextBox9.ReadOnly = true;
		System.Windows.Forms.TextBox textBox12 = this.TextBox9;
		size = new System.Drawing.Size(94, 21);
		textBox12.Size = size;
		this.TextBox9.TabIndex = 133;
		this.TextBox9.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TextBox10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox10.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox13 = this.TextBox10;
		location = new System.Drawing.Point(188, 78);
		textBox13.Location = location;
		this.TextBox10.MaxLength = 2;
		this.TextBox10.Name = "TextBox10";
		this.TextBox10.ReadOnly = true;
		System.Windows.Forms.TextBox textBox14 = this.TextBox10;
		size = new System.Drawing.Size(86, 21);
		textBox14.Size = size;
		this.TextBox10.TabIndex = 134;
		this.TextBox10.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this._CBTamanoE.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this._CBTamanoE.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this._CBTamanoE.FormattingEnabled = true;
		this._CBTamanoE.Items.AddRange(new object[9] { "", "8", "9", "10", "11", "12", "14", "18", "24" });
		System.Windows.Forms.ComboBox cBTamanoE = this._CBTamanoE;
		location = new System.Drawing.Point(278, 78);
		cBTamanoE.Location = location;
		this._CBTamanoE.Name = "CBTamanoE";
		System.Windows.Forms.ComboBox cBTamanoE2 = this._CBTamanoE;
		size = new System.Drawing.Size(52, 21);
		cBTamanoE2.Size = size;
		this._CBTamanoE.TabIndex = 105;
		this.TextBox11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox11.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox15 = this.TextBox11;
		location = new System.Drawing.Point(277, 78);
		textBox15.Location = location;
		this.TextBox11.MaxLength = 2;
		this.TextBox11.Name = "TextBox11";
		this.TextBox11.ReadOnly = true;
		System.Windows.Forms.TextBox textBox16 = this.TextBox11;
		size = new System.Drawing.Size(54, 21);
		textBox16.Size = size;
		this.TextBox11.TabIndex = 135;
		this.TextBox11.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.CBEfectoB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.CBEfectoB.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.CBEfectoB.FormattingEnabled = true;
		this.CBEfectoB.Items.AddRange(new object[3] { "", "Continua", "Punteada" });
		System.Windows.Forms.ComboBox cBEfectoB = this.CBEfectoB;
		location = new System.Drawing.Point(92, 32);
		cBEfectoB.Location = location;
		this.CBEfectoB.Name = "CBEfectoB";
		System.Windows.Forms.ComboBox cBEfectoB2 = this.CBEfectoB;
		size = new System.Drawing.Size(97, 21);
		cBEfectoB2.Size = size;
		this.CBEfectoB.TabIndex = 126;
		this.CBEfectoB.Visible = false;
		this.PBorde.BackColor = System.Drawing.Color.Transparent;
		this.PBorde.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PBorde.Controls.Add(this.Label23);
		this.PBorde.Controls.Add(this.HSA);
		this.PBorde.Controls.Add(this.VSA);
		this.PBorde.Controls.Add(this.TBAlto);
		this.PBorde.Controls.Add(this.TBAncho);
		this.PBorde.Controls.Add(this._CHVisibleB);
		this.PBorde.Controls.Add(this.Label21);
		this.PBorde.Controls.Add(this.Label22);
		this.PBorde.Controls.Add(this.CBEfectoB);
		this.PBorde.Controls.Add(this.TextBox12);
		System.Windows.Forms.Panel pBorde = this.PBorde;
		location = new System.Drawing.Point(652, 123);
		pBorde.Location = location;
		this.PBorde.Name = "PBorde";
		System.Windows.Forms.Panel pBorde2 = this.PBorde;
		size = new System.Drawing.Size(346, 65);
		pBorde2.Size = size;
		this.PBorde.TabIndex = 127;
		this.PBorde.Visible = false;
		this.Label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label23.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label27 = this.Label23;
		location = new System.Drawing.Point(166, 9);
		label27.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label28 = this.Label23;
		size = new System.Drawing.Size(74, 21);
		label28.Size = size;
		this.Label23.TabIndex = 137;
		this.Label23.Text = "Ancho";
		this.Label23.Visible = false;
		this.HSA.LargeChange = 5;
		System.Windows.Forms.HScrollBar hSA = this.HSA;
		location = new System.Drawing.Point(290, 13);
		hSA.Location = location;
		this.HSA.Maximum = 605;
		this.HSA.Minimum = 50;
		this.HSA.Name = "HSA";
		System.Windows.Forms.HScrollBar hSA2 = this.HSA;
		size = new System.Drawing.Size(28, 16);
		hSA2.Size = size;
		this.HSA.SmallChange = 5;
		this.HSA.TabIndex = 136;
		this.HSA.Value = 50;
		this.HSA.Visible = false;
		this.VSA.LargeChange = 5;
		System.Windows.Forms.VScrollBar vSA = this.VSA;
		location = new System.Drawing.Point(140, 8);
		vSA.Location = location;
		this.VSA.Maximum = 500;
		this.VSA.Minimum = 1;
		this.VSA.Name = "VSA";
		System.Windows.Forms.VScrollBar vSA2 = this.VSA;
		size = new System.Drawing.Size(16, 22);
		vSA2.Size = size;
		this.VSA.TabIndex = 135;
		this.VSA.Value = 1;
		this.VSA.Visible = false;
		this.TBAlto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAlto.Enabled = false;
		this.TBAlto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAlto = this.TBAlto;
		location = new System.Drawing.Point(91, 9);
		tBAlto.Location = location;
		this.TBAlto.MaxLength = 2;
		this.TBAlto.Name = "TBAlto";
		this.TBAlto.ReadOnly = true;
		System.Windows.Forms.TextBox tBAlto2 = this.TBAlto;
		size = new System.Drawing.Size(46, 21);
		tBAlto2.Size = size;
		this.TBAlto.TabIndex = 134;
		this.TBAlto.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBAlto.Visible = false;
		this.TBAncho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBAncho.Enabled = false;
		this.TBAncho.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAncho = this.TBAncho;
		location = new System.Drawing.Point(241, 9);
		tBAncho.Location = location;
		this.TBAncho.MaxLength = 2;
		this.TBAncho.Name = "TBAncho";
		this.TBAncho.ReadOnly = true;
		System.Windows.Forms.TextBox tBAncho2 = this.TBAncho;
		size = new System.Drawing.Size(46, 21);
		tBAncho2.Size = size;
		this.TBAncho.TabIndex = 133;
		this.TBAncho.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TBAncho.Visible = false;
		this._CHVisibleB.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisibleB = this._CHVisibleB;
		location = new System.Drawing.Point(274, 35);
		cHVisibleB.Location = location;
		this._CHVisibleB.Name = "CHVisibleB";
		System.Windows.Forms.CheckBox cHVisibleB2 = this._CHVisibleB;
		size = new System.Drawing.Size(62, 17);
		cHVisibleB2.Size = size;
		this._CHVisibleB.TabIndex = 131;
		this._CHVisibleB.Text = "visible";
		this._CHVisibleB.UseVisualStyleBackColor = true;
		this.Label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label21.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label29 = this.Label21;
		location = new System.Drawing.Point(14, 9);
		label29.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label30 = this.Label21;
		size = new System.Drawing.Size(74, 21);
		label30.Size = size;
		this.Label21.TabIndex = 108;
		this.Label21.Text = "Alto";
		this.Label21.Visible = false;
		this.Label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.Label22.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label31 = this.Label22;
		location = new System.Drawing.Point(14, 32);
		label31.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label32 = this.Label22;
		size = new System.Drawing.Size(74, 21);
		label32.Size = size;
		this.Label22.TabIndex = 103;
		this.Label22.Text = "Efecto";
		this.Label22.Visible = false;
		this.TextBox12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TextBox12.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox textBox17 = this.TextBox12;
		location = new System.Drawing.Point(91, 32);
		textBox17.Location = location;
		this.TextBox12.MaxLength = 2;
		this.TextBox12.Name = "TextBox12";
		this.TextBox12.ReadOnly = true;
		System.Windows.Forms.TextBox textBox18 = this.TextBox12;
		size = new System.Drawing.Size(99, 21);
		textBox18.Size = size;
		this.TextBox12.TabIndex = 132;
		this.TextBox12.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
		this.TextBox12.Visible = false;
		this._BRecopilar.BackColor = System.Drawing.SystemColors.Control;
		System.Windows.Forms.Button bRecopilar = this._BRecopilar;
		location = new System.Drawing.Point(380, 329);
		bRecopilar.Location = location;
		this._BRecopilar.Name = "BRecopilar";
		System.Windows.Forms.Button bRecopilar2 = this._BRecopilar;
		size = new System.Drawing.Size(71, 24);
		bRecopilar2.Size = size;
		this._BRecopilar.TabIndex = 128;
		this._BRecopilar.Text = "Recopilar";
		this._BRecopilar.UseVisualStyleBackColor = false;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1008, 364);
		this.ClientSize = size;
		this.Controls.Add(this._BRecopilar);
		this.Controls.Add(this.PEncabezado);
		this.Controls.Add(this._CHNoVisibles);
		this.Controls.Add(this.TBNumero);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.TBNombre);
		this.Controls.Add(this.LPropiedades);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this._DGVEstructuras);
		this.Controls.Add(this._BCrear);
		this.Controls.Add(this._BPegar);
		this.Controls.Add(this._BCopiar);
		this.Controls.Add(this._PElementos);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this._BEliminar);
		this.Controls.Add(this.PBorde);
		this.Controls.Add(this.PEfectos);
		this.Controls.Add(this.PDefinicion);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_Estructuras";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "Estructuras";
		this._PElementos.ResumeLayout(false);
		this.PEfectos.ResumeLayout(false);
		this.PEfectos.PerformLayout();
		this.PDefinicion.ResumeLayout(false);
		this.PDefinicion.PerformLayout();
		((System.ComponentModel.ISupportInitialize)this._DGVEstructuras).EndInit();
		this.PEncabezado.ResumeLayout(false);
		this.PEncabezado.PerformLayout();
		this.PBorde.ResumeLayout(false);
		this.PBorde.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void Estructuras_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		LeerColores();
		OcultarElementos();
		FijarColumnas();
		LeerEstructuras();
		CHNoVisibles.Checked = true;
	}

	private void Estructuras_FormClosed(object sender, FormClosedEventArgs e)
	{
		Dispose();
	}

	private void LeerColores()
	{
		ref Color reference = ref colores[0];
		reference = colorbase;
		ref Color reference2 = ref colores[1];
		reference2 = Color.Beige;
		ref Color reference3 = ref colores[2];
		reference3 = Color.AntiqueWhite;
		ref Color reference4 = ref colores[3];
		reference4 = Color.Aqua;
		ref Color reference5 = ref colores[4];
		reference5 = Color.Aquamarine;
		ref Color reference6 = ref colores[5];
		reference6 = Color.Azure;
		ref Color reference7 = ref colores[6];
		reference7 = Color.AliceBlue;
		ref Color reference8 = ref colores[7];
		reference8 = Color.Bisque;
		ref Color reference9 = ref colores[8];
		reference9 = Color.LightCoral;
		ref Color reference10 = ref colores[9];
		reference10 = Color.CornflowerBlue;
		ref Color reference11 = ref colores[10];
		reference11 = Color.Cornsilk;
		ref Color reference12 = ref colores[11];
		reference12 = Color.LightYellow;
		ref Color reference13 = ref colores[12];
		reference13 = Color.LightCyan;
		ref Color reference14 = ref colores[13];
		reference14 = Color.FloralWhite;
		ref Color reference15 = ref colores[14];
		reference15 = Color.GhostWhite;
		ref Color reference16 = ref colores[15];
		reference16 = Color.LightGoldenrodYellow;
		ref Color reference17 = ref colores[16];
		reference17 = Color.Honeydew;
		ref Color reference18 = ref colores[17];
		reference18 = Color.LightSeaGreen;
		ref Color reference19 = ref colores[18];
		reference19 = Color.LightCoral;
		ref Color reference20 = ref colores[19];
		reference20 = Color.LightGreen;
		ref Color reference21 = ref colores[20];
		reference21 = Color.LightSalmon;
		ref Color reference22 = ref colores[21];
		reference22 = Color.Crimson;
	}

	private void FijarColumnas()
	{
		DataGridView dGVEstructuras = DGVEstructuras;
		dGVEstructuras.Columns.Clear();
		dGVEstructuras.Columns.Add("Numero", "Numero");
		dGVEstructuras.Columns.Add("Nombre", "Nombre");
		dGVEstructuras.Columns.Add("", "");
		dGVEstructuras.RowsDefaultCellStyle.BackColor = Color.White;
		dGVEstructuras.AlternatingRowsDefaultCellStyle.BackColor = Color.OldLace;
		dGVEstructuras.Columns[0].Width = 55;
		dGVEstructuras.Columns[1].Width = 190;
		dGVEstructuras.Columns[2].Width = 15;
		dGVEstructuras = null;
	}

	private void LeerEstructuras()
	{
		DGVEstructuras.Rows.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT conjunto, contenido FROM elementosinfL WHERE seccion= 'X' GROUP BY conjunto, contenido ORDER BY conjunto", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					DGVEstructuras.Rows.Add(oleDbDataReader["conjunto"].ToString(), oleDbDataReader["contenido"].ToString());
				}
			}
		}
	}

	private void LeerComponente(int ele)
	{
		proceso = true;
		LPropiedades.Text = "Propiedades de Elemento  " + ele;
		if (ele == 0)
		{
			LPropiedades.Text = "Propiedades";
		}
		TBDescripcion.Text = tipo[ele];
		CBFuente.Text = efecto2[ele];
		CBTipoL.Text = efecto1[ele];
		CBTamano.Text = efecto3[ele].ToString();
		if (efecto4[ele] == 0)
		{
			CBEfecto.Text = "";
		}
		if (efecto4[ele] == 1)
		{
			CBEfecto.Text = "subrayado";
		}
		if (efecto4[ele] == 2)
		{
			CBEfecto.Text = "enmarcado";
		}
		if (efecto5[ele] == 0)
		{
			CHCentrado.Checked = false;
		}
		else
		{
			CHCentrado.Checked = true;
		}
		CBFuenteE.Text = efecto2e[ele];
		CBTipoE.Text = efecto1e[ele];
		CBTamanoE.Text = efecto3e[ele].ToString();
		if (efecto4e[ele] == 0)
		{
			CBEfectoE.Text = "";
		}
		if (efecto4e[ele] == 1)
		{
			CBEfectoE.Text = "subrayado";
		}
		if (efecto4e[ele] == 2)
		{
			CBEfectoE.Text = "enmarcado";
		}
		if (efecto5e[ele] == 0)
		{
			CHCentradoE.Checked = false;
		}
		else
		{
			CHCentradoE.Checked = true;
		}
		TBPosX.Text = Strings.Format(posicionx[ele], "00");
		TBPosY.Text = Strings.Format(posiciony[ele], "00");
		HSX.Value = posicionx[ele];
		VSY.Value = posiciony[ele];
		TBYAbs.Text = absy[ele];
		TBEncX.Text = encx[ele];
		TBEncY.Text = ency[ele];
		TBDescEP.Text = descripcion[ele];
		if (visible[ele] == 0)
		{
			CHVisible.Checked = false;
			CHVisibleE.Checked = false;
		}
		if (visible[ele] == 1)
		{
			CHVisible.Checked = true;
			CHVisibleE.Checked = false;
		}
		if (visible[ele] == 2)
		{
			CHVisible.Checked = false;
			CHVisibleE.Checked = true;
		}
		if (visible[ele] == 3)
		{
			CHVisible.Checked = true;
			CHVisibleE.Checked = true;
		}
		if (visible[ele] == 1)
		{
			CHVisibleB.Checked = true;
		}
		else
		{
			CHVisibleB.Checked = false;
		}
		if (ele > 3)
		{
			TBYAbs.Visible = true;
		}
		else
		{
			TBYAbs.Visible = false;
		}
		if (ele > 3)
		{
			LYAbs.Visible = true;
		}
		else
		{
			LYAbs.Visible = false;
		}
		if ((ele <= 7) | (ele == 14))
		{
			PEncabezado.Visible = true;
		}
		else
		{
			PEncabezado.Visible = false;
		}
		if (ele == 13)
		{
			PBorde.Visible = true;
		}
		else
		{
			PBorde.Visible = false;
		}
		if (ele == 13)
		{
			PEfectos.Visible = false;
		}
		else
		{
			PEfectos.Visible = true;
		}
		proceso = false;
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
	}

	private void MostrarElemento(int item, int corX, int corY)
	{
		checked
		{
			int num = corX - 1;
			int num2 = corY - 1;
			string text = "";
			Color backColor = default;
			if (item > 0)
			{
				if (Operators.CompareString(tipo[item], "Examen", TextCompare: false) == 0)
				{
					backColor = colorprestacion;
					text = "Examen";
				}
				if (Operators.CompareString(tipo[item], "Resultado", TextCompare: false) == 0)
				{
					backColor = colorresultado;
					text = "Resultado";
				}
				if (Operators.CompareString(tipo[item], "Unidad", TextCompare: false) == 0)
				{
					backColor = colorunidad;
					text = "Unidad";
				}
				if (Operators.CompareString(tipo[item], "Método", TextCompare: false) == 0)
				{
					backColor = colormetodo;
					text = "Método";
				}
				if (Operators.CompareString(tipo[item], "Texto", TextCompare: false) == 0)
				{
					backColor = colortexto;
					text = "Texto";
				}
				if (Operators.CompareString(tipo[item], "Título", TextCompare: false) == 0)
				{
					backColor = colortexto;
					text = "Título";
				}
				if (Operators.CompareString(tipo[item], "SubTítulo", TextCompare: false) == 0)
				{
					backColor = colortexto;
					text = "SubTítulo";
				}
				if (Operators.CompareString(tipo[item], "Pie Página", TextCompare: false) == 0)
				{
					backColor = colortexto;
					text = "Pie.Pág.";
				}
				if (Operators.CompareString(tipo[item], "Tipo de Muestra", TextCompare: false) == 0)
				{
					backColor = colortmuestra;
					text = "T.Muestra";
				}
				if (Operators.CompareString(tipo[item], "Valor de Referencia", TextCompare: false) == 0)
				{
					backColor = colorreferencia;
					text = "Valor Ref";
				}
				if (Operators.CompareString(tipo[item], "Línea", TextCompare: false) == 0)
				{
					backColor = colorliteral;
					text = "Línea";
				}
				if (Operators.CompareString(tipo[item], "Borde", TextCompare: false) == 0)
				{
					backColor = colorliteral;
					text = "Borde";
				}
				if (Operators.CompareString(tipo[item], "Imagen", TextCompare: false) == 0)
				{
					backColor = colorliteral;
					text = "Imagen";
				}
				if (Operators.CompareString(tipo[item], "Res. Anterior", TextCompare: false) == 0)
				{
					backColor = colorresultadoa;
					text = "Res.Anterior";
				}
				if (Operators.CompareString(tipo[item], "Adicional", TextCompare: false) == 0)
				{
					backColor = colortmuestra;
					text = "Adicional";
				}
			}
			switch (item)
			{
			case 1:
			{
				Button001.Visible = true;
				Button button14 = Button001;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button001.BackColor = backColor;
				Button001.Text = text;
				Button001.Focus();
				break;
			}
			case 2:
			{
				Button002.Visible = true;
				Button button13 = Button002;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button002.BackColor = backColor;
				Button002.Text = text;
				Button002.Focus();
				break;
			}
			case 3:
			{
				Button003.Visible = true;
				Button button12 = Button003;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button003.BackColor = backColor;
				Button003.Text = text;
				Button003.Focus();
				break;
			}
			case 4:
			{
				Button004.Visible = true;
				Button button11 = Button004;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button004.BackColor = backColor;
				Button004.Text = text;
				Button004.Focus();
				break;
			}
			case 5:
			{
				Button005.Visible = true;
				Button button10 = Button005;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button005.BackColor = backColor;
				Button005.Text = text;
				Button005.Focus();
				break;
			}
			case 6:
			{
				Button006.Visible = true;
				Button button9 = Button006;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button006.BackColor = backColor;
				Button006.Text = text;
				Button006.Focus();
				break;
			}
			case 7:
			{
				Button007.Visible = true;
				Button button8 = Button007;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button007.BackColor = backColor;
				Button007.Text = text;
				Button007.Focus();
				break;
			}
			case 8:
			{
				Button008.Visible = true;
				Button button7 = Button008;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button008.BackColor = backColor;
				Button008.Text = text;
				Button008.Focus();
				break;
			}
			case 9:
			{
				Button009.Visible = true;
				Button button6 = Button009;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button009.BackColor = backColor;
				Button009.Text = text;
				Button009.Focus();
				break;
			}
			case 10:
			{
				Button010.Visible = true;
				Button button5 = Button010;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button010.BackColor = backColor;
				Button010.Text = text;
				Button010.Focus();
				break;
			}
			case 11:
			{
				Button011.Visible = true;
				Button button4 = Button011;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button011.BackColor = backColor;
				Button011.Text = text;
				Button011.Focus();
				break;
			}
			case 12:
			{
				Button012.Visible = true;
				Button button3 = Button012;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button012.BackColor = backColor;
				Button012.Text = text;
				Button012.Focus();
				break;
			}
			case 13:
			{
				Button013.Visible = true;
				Button button2 = Button013;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button013.BackColor = backColor;
				Button013.Text = text;
				Button013.Focus();
				break;
			}
			case 14:
			{
				Button014.Visible = true;
				Button button = Button014;
				Point location = new Point(num, num2);
				button.Location = location;
				Button014.BackColor = backColor;
				Button014.Text = text;
				Button014.Focus();
				break;
			}
			}
		}
	}

	private void LeerEstructura()
	{
		OcultarElementos();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'X' AND conjunto= " + Conversions.ToString(conjunto), oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			int num = 0;
			if (!oleDbDataReader.HasRows)
			{
				return;
			}
			while (oleDbDataReader.Read())
			{
				elemento = Conversions.ToInteger(oleDbDataReader["elemento"]);
				tipo[elemento] = oleDbDataReader["tipo"].ToString();
				posicionx[elemento] = Conversions.ToInteger(oleDbDataReader["posicionx"]);
				posiciony[elemento] = Conversions.ToInteger(oleDbDataReader["posiciony"]);
				string[] array = oleDbDataReader["formato"].ToString().Split(';');
				efecto1[elemento] = array[0];
				efecto2[elemento] = array[1];
				efecto3[elemento] = Conversions.ToByte(array[2]);
				efecto4[elemento] = Conversions.ToByte(array[3]);
				efecto5[elemento] = Conversions.ToByte(array[4]);
				efecto1e[elemento] = array[5];
				efecto2e[elemento] = array[6];
				efecto3e[elemento] = Conversions.ToByte(array[7]);
				efecto4e[elemento] = Conversions.ToByte(array[8]);
				if (Information.UBound(array) >= 9)
				{
					efecto5e[elemento] = Conversions.ToByte(array[9]);
				}
				if (Information.UBound(array) >= 10)
				{
					absy[elemento] = array[10];
				}
				if (Information.UBound(array) >= 11)
				{
					encx[elemento] = array[11];
				}
				if (Information.UBound(array) >= 12)
				{
					ency[elemento] = array[12];
				}
				if (Information.UBound(array) >= 13)
				{
					descripcion[elemento] = array[13];
				}
				visible[elemento] = checked((byte)Conversions.ToInteger(oleDbDataReader["habilitado"]));
				if ((visible[elemento] >= 1) | CHNoVisibles.Checked)
				{
					MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
				}
			}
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
			int num = e.X - 30 - Location.X;
			int num2 = e.Y - 55 - Location.Y;
			if (num > 600)
			{
				num = 600;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 > 90)
			{
				num2 = 90;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			string str = e.Data.GetData(DataFormats.Text).ToString();
			elemento = Conversions.ToInteger(Strings.Right(str, 3));
			LeerComponente(elemento);
			posicionx[elemento] = num + 1;
			posiciony[elemento] = num2 + 1;
			MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
		}
	}

	private void Buttons_MouseDown(object sender, MouseEventArgs e)
	{
		elemento = Conversions.ToInteger(Strings.Right(NewLateBinding.LateGet(sender, null, "name", new object[0], null, null, null).ToString(), 3));
		if (e.Button == MouseButtons.Left)
		{
			LeerComponente(elemento);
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

	private void CBDescripcion_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			tipo[elemento] = CBDescripcion.Text;
			LeerComponente(elemento);
			MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
		}
	}

	private void HSX_Scroll(object sender, ScrollEventArgs e)
	{
		TBPosX.Text = Strings.Format(e.NewValue, "000");
		posicionx[elemento] = Conversions.ToInteger(TBPosX.Text);
		MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
	}

	private void VSY_Scroll(object sender, ScrollEventArgs e)
	{
		TBPosY.Text = Strings.Format(e.NewValue, "000");
		posiciony[elemento] = Conversions.ToInteger(TBPosY.Text);
		MostrarElemento(elemento, posicionx[elemento], posiciony[elemento]);
	}

	private void TBYAbs_TextChanged(object sender, EventArgs e)
	{
		absy[elemento] = TBYAbs.Text;
	}

	private void CBFuente_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			efecto2[elemento] = CBFuente.Text;
		}
	}

	private void CBFuenteE_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			efecto2e[elemento] = CBFuenteE.Text;
		}
	}

	private void CBTipoL_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			efecto1[elemento] = CBTipoL.Text;
		}
	}

	private void CBTipoE_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			efecto1e[elemento] = CBTipoE.Text;
		}
	}

	private void CBTamano_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (Operators.CompareString(CBTamano.Text, "", TextCompare: false) == 0)
			{
				efecto3[elemento] = 10;
			}
			else
			{
				efecto3[elemento] = Conversions.ToByte(CBTamano.Text);
			}
		}
	}

	private void CBTamanoE_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (Operators.CompareString(CBTamanoE.Text, "", TextCompare: false) == 0)
			{
				efecto3e[elemento] = 10;
			}
			else
			{
				efecto3e[elemento] = Conversions.ToByte(CBTamanoE.Text);
			}
		}
	}

	private void CBEfecto_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (Operators.CompareString(CBEfecto.Text, "", TextCompare: false) == 0)
			{
				efecto4[elemento] = 0;
			}
			if (Operators.CompareString(CBEfecto.Text, "subrayado", TextCompare: false) == 0)
			{
				efecto4[elemento] = 1;
			}
			if (Operators.CompareString(CBEfecto.Text, "enmarcado", TextCompare: false) == 0)
			{
				efecto4[elemento] = 2;
			}
		}
	}

	private void CBEfectoE_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (Operators.CompareString(CBEfectoE.Text, "", TextCompare: false) == 0)
			{
				efecto4e[elemento] = 0;
			}
			if (Operators.CompareString(CBEfectoE.Text, "subrayado", TextCompare: false) == 0)
			{
				efecto4e[elemento] = 1;
			}
			if (Operators.CompareString(CBEfectoE.Text, "enmarcado", TextCompare: false) == 0)
			{
				efecto4e[elemento] = 2;
			}
		}
	}

	private void CHCentrado_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHCentrado.Checked)
			{
				efecto5[elemento] = 1;
			}
			else
			{
				efecto5[elemento] = 0;
			}
		}
	}

	private void CHCentradoE_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHCentradoE.Checked)
			{
				efecto5e[elemento] = 1;
			}
			else
			{
				efecto5e[elemento] = 0;
			}
		}
	}

	private void TBEncX_TextChanged(object sender, EventArgs e)
	{
		encx[elemento] = TBEncX.Text;
	}

	private void TBEncY_TextChanged(object sender, EventArgs e)
	{
		ency[elemento] = TBEncY.Text;
	}

	private void TBDescEP_TextChanged(object sender, EventArgs e)
	{
		descripcion[elemento] = TBDescEP.Text;
	}

	private void CHVisible_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (!CHVisible.Checked & !CHVisibleE.Checked)
			{
				visible[elemento] = 0;
			}
			if (CHVisible.Checked & !CHVisibleE.Checked)
			{
				visible[elemento] = 1;
			}
			if (!CHVisible.Checked & CHVisibleE.Checked)
			{
				visible[elemento] = 2;
			}
			if (CHVisible.Checked & CHVisibleE.Checked)
			{
				visible[elemento] = 3;
			}
		}
	}

	private void CHVisibleE_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (!CHVisible.Checked & !CHVisibleE.Checked)
			{
				visible[elemento] = 0;
			}
			if (CHVisible.Checked & !CHVisibleE.Checked)
			{
				visible[elemento] = 1;
			}
			if (!CHVisible.Checked & CHVisibleE.Checked)
			{
				visible[elemento] = 2;
			}
			if (CHVisible.Checked & CHVisibleE.Checked)
			{
				visible[elemento] = 3;
			}
		}
	}

	private void CHVisibleB_CheckedChanged(object sender, EventArgs e)
	{
		if (!proceso)
		{
			if (CHVisibleB.Checked)
			{
				visible[elemento] = 1;
			}
			else
			{
				visible[elemento] = 0;
			}
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		nuevo = true;
		TBNumero.Text = "0";
		conjunto = 0;
		int num = 1;
		checked
		{
			int num2;
			int num3;
			do
			{
				switch (num)
				{
				case 1:
					tipo[num] = "Examen";
					break;
				case 2:
					tipo[num] = "Resultado";
					break;
				case 3:
					tipo[num] = "Unidad";
					break;
				case 4:
					tipo[num] = "Valor de Referencia";
					break;
				case 5:
					tipo[num] = "Método";
					break;
				case 6:
					tipo[num] = "Res. Anterior";
					break;
				case 7:
					tipo[num] = "Tipo de Muestra";
					break;
				case 8:
					tipo[num] = "Imagen";
					break;
				case 9:
					tipo[num] = "Texto";
					break;
				case 10:
					tipo[num] = "Título";
					break;
				case 11:
					tipo[num] = "SubTítulo";
					break;
				case 12:
					tipo[num] = "Pie Página";
					break;
				case 13:
					tipo[num] = "Borde";
					break;
				case 14:
					tipo[num] = "Adicional";
					break;
				}
				posicionx[num] = num * 25;
				posiciony[num] = 50;
				visible[num] = 0;
				efecto1[num] = "normal";
				efecto2[num] = "verdana";
				efecto3[num] = 8;
				efecto4[num] = 0;
				efecto5[num] = 0;
				efecto1e[num] = "cursiva";
				efecto2e[num] = "verdana";
				efecto3e[num] = 8;
				efecto4e[num] = 0;
				efecto5e[num] = 0;
				absy[num] = "";
				encx[num] = "0";
				ency[num] = "-15";
				descripcion[num] = "";
				MostrarElemento(num, posicionx[num], posiciony[num]);
				num++;
				num2 = num;
				num3 = 14;
			}
			while (num2 <= num3);
			DGVEstructuras.Enabled = false;
			PElementos.Enabled = true;
			PDefinicion.Enabled = true;
			PEfectos.Enabled = true;
			BCrear.Visible = false;
			BModificar.Visible = false;
			BEliminar.Visible = false;
			BAceptar.Visible = true;
			BCancelar.Visible = true;
			BCopiar.Visible = false;
			BPegar.Visible = true;
			TBNombre.ReadOnly = false;
			TBNombre.Focus();
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		nuevo = false;
		conjunto = Conversions.ToInteger(TBNumero.Text);
		DGVEstructuras.Enabled = false;
		PElementos.Enabled = true;
		PDefinicion.Enabled = true;
		PEfectos.Enabled = true;
		BCrear.Visible = false;
		BModificar.Visible = false;
		BEliminar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
		BCopiar.Visible = false;
		BPegar.Visible = true;
		TBNombre.ReadOnly = false;
		LeerEstructura();
		TBNombre.Focus();
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		if (Operators.CompareString(TBNombre.Text, "", TextCompare: false) == 0)
		{
			MessageBox.Show("el nombre no puede quedar en blanco!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			TBNombre.Focus();
			return;
		}
		checked
		{
			if (nuevo)
			{
				if (ExisteNombre(TBNombre.Text, 0))
				{
					MessageBox.Show("este nombre ya está registrado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombre.Focus();
					return;
				}
				TBNumero.Text = Conversions.ToString(SgteNumero());
				int num = 1;
				int num2;
				int num3;
				do
				{
					string text = efecto1[num] + ";" + efecto2[num] + ";" + efecto3[num].ToString("00") + ";" + efecto4[num] + ";" + efecto5[num] + ";" + efecto1e[num] + ";" + efecto2e[num] + ";" + efecto3e[num].ToString("00") + ";" + efecto4e[num] + ";" + Conversions.ToString(efecto5e[num]) + ";" + absy[num] + ";" + encx[num] + ";" + ency[num] + ";" + descripcion[num];
					sel = "INSERT INTO elementosinfL (conjunto, elemento, tipo, seccion, posicionx, posiciony, formato, contenido, habilitado) ";
					sel = sel + "VALUES ('" + TBNumero.Text + "', " + Conversions.ToString(num) + ", '" + tipo[num] + "', 'X', " + Conversions.ToString(posicionx[num]) + ", " + Conversions.ToString(posiciony[num]) + ", '";
					sel = sel + text + "', '" + TBNombre.Text + "', " + Conversions.ToString(visible[num]) + ")";
					OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand = new OleDbCommand(sel, oleDbConnection);
					using (oleDbConnection)
					{
						oleDbConnection.Open();
						object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
						oleDbConnection.Close();
					}
					num++;
					num2 = num;
					num3 = 14;
				}
				while (num2 <= num3);
			}
			else
			{
				if (ExisteNombre(TBNombre.Text, Conversions.ToInteger(TBNumero.Text)))
				{
					MessageBox.Show("este nombre ya está registrado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					TBNombre.Focus();
					return;
				}
				int num4 = 1;
				int num5;
				int num3;
				do
				{
					string text2 = efecto1[num4] + ";" + efecto2[num4] + ";" + efecto3[num4].ToString("00") + ";" + efecto4[num4] + ";" + efecto5[num4] + ";" + efecto1e[num4] + ";" + efecto2e[num4] + ";" + efecto3e[num4].ToString("00") + ";" + efecto4e[num4] + ";" + Conversions.ToString(efecto5e[num4]) + ";" + absy[num4] + ";" + encx[num4] + ";" + ency[num4] + ";" + descripcion[num4];
					sel = "UPDATE elementosinfL SET tipo= '" + tipo[num4] + "', posicionx= " + Conversions.ToString(posicionx[num4]) + ", posiciony= " + Conversions.ToString(posiciony[num4]) + ", formato= '";
					sel = sel + text2 + "', contenido= '" + TBNombre.Text + "', habilitado= " + Conversions.ToString(visible[num4]) + " WHERE seccion= 'X' AND conjunto= " + Conversions.ToString(Conversions.ToInteger(TBNumero.Text)) + " AND elemento= " + Conversions.ToString(num4);
					OleDbConnection oleDbConnection2 = new OleDbConnection(servidorlab);
					OleDbCommand oleDbCommand2 = new OleDbCommand(sel, oleDbConnection2);
					using (oleDbConnection2)
					{
						oleDbConnection2.Open();
						object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
						oleDbConnection2.Close();
					}
					num4++;
					num5 = num4;
					num3 = 14;
				}
				while (num5 <= num3);
			}
			if (!nuevo)
			{
				DGVEstructuras.Rows[DGVEstructuras.CurrentRow.Index].Cells[1].Value = TBNombre.Text;
			}
			DGVEstructuras.Enabled = true;
			PElementos.Enabled = false;
			PDefinicion.Enabled = false;
			PEfectos.Enabled = false;
			BCrear.Visible = true;
			BModificar.Visible = true;
			BEliminar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
			BCopiar.Visible = true;
			BPegar.Visible = false;
			TBNombre.ReadOnly = true;
			if (nuevo)
			{
				LeerEstructuras();
			}
		}
	}

	private void BCancelar_Click(object sender, EventArgs e)
	{
		LeerEstructura();
		DGVEstructuras.Enabled = true;
		PElementos.Enabled = false;
		PDefinicion.Enabled = false;
		PEfectos.Enabled = false;
		BCrear.Visible = true;
		BModificar.Visible = true;
		BEliminar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		BCopiar.Visible = true;
		BPegar.Visible = false;
		TBNombre.ReadOnly = true;
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show(Conversions.ToString(Operators.ConcatenateObject(Operators.ConcatenateObject("eliminar estructura ", DGVEstructuras.Rows[DGVEstructuras.CurrentRow.Index].Cells[1].Value), "?")), "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosinfL WHERE seccion= 'X' AND conjunto= " + Conversions.ToString(conjunto), oleDbConnection);
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				oleDbConnection.Close();
			}
			LeerEstructuras();
		}
	}

	private void BCopiar_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'X' AND conjunto= " + Conversions.ToString(conjunto) + " ORDER BY elemento", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					elemento = Conversions.ToInteger(oleDbDataReader["elemento"]);
					mtipo[elemento] = oleDbDataReader["tipo"].ToString();
					mposicionx[elemento] = Conversions.ToInteger(oleDbDataReader["posicionx"]);
					mposiciony[elemento] = Conversions.ToInteger(oleDbDataReader["posiciony"]);
					mvisible[elemento] = checked((byte)Conversions.ToInteger(oleDbDataReader["habilitado"]));
					string[] array = oleDbDataReader["formato"].ToString().Split(';');
					mefecto1[elemento] = array[0];
					mefecto2[elemento] = array[1];
					mefecto3[elemento] = Conversions.ToByte(array[2]);
					mefecto4[elemento] = Conversions.ToByte(array[3]);
					mefecto5[elemento] = Conversions.ToByte(array[4]);
					mefecto1e[elemento] = array[5];
					mefecto2e[elemento] = array[6];
					mefecto3e[elemento] = Conversions.ToByte(array[7]);
					mefecto4e[elemento] = Conversions.ToByte(array[8]);
					if (Information.UBound(array) >= 9)
					{
						mefecto5e[elemento] = Conversions.ToByte(array[9]);
					}
					if (Information.UBound(array) >= 10)
					{
						mabsy[elemento] = array[10];
					}
					if (Information.UBound(array) >= 11)
					{
						mencx[elemento] = array[11];
					}
					if (Information.UBound(array) >= 12)
					{
						mency[elemento] = array[12];
					}
					if (Information.UBound(array) >= 13)
					{
						mdescripcion[elemento] = array[13];
					}
				}
			}
		}
		MessageBox.Show("Definición de estructura memorizada!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void BPegar_Click(object sender, EventArgs e)
	{
		int num = 1;
		int num2;
		int num3;
		do
		{
			tipo[num] = mtipo[num];
			posicionx[num] = mposicionx[num];
			posiciony[num] = mposiciony[num];
			visible[num] = mvisible[num];
			efecto1[num] = mefecto1[num];
			efecto2[num] = mefecto2[num];
			efecto3[num] = mefecto3[num];
			efecto4[num] = mefecto4[num];
			efecto5[num] = mefecto5[num];
			efecto1e[num] = mefecto1e[num];
			efecto2e[num] = mefecto2e[num];
			efecto3e[num] = mefecto3e[num];
			efecto4e[num] = mefecto4e[num];
			efecto5e[num] = mefecto5e[num];
			absy[num] = mabsy[num];
			encx[num] = mencx[num];
			ency[num] = mency[num];
			descripcion[num] = mdescripcion[num];
			MostrarElemento(num, posicionx[num], posiciony[num]);
			num = checked(num + 1);
			num2 = num;
			num3 = 14;
		}
		while (num2 <= num3);
	}

	private void BRecopilar_Click(object sender, EventArgs e)
	{
		string text = "";
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		string cmdText = Conversions.ToString(Operators.ConcatenateObject("SELECT codigo, interno FROM examenesestL WHERE estructura= ", DGVEstructuras.Rows[DGVEstructuras.CurrentRow.Index].Cells[0].Value));
		OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					text = text + "es parte de " + Class4.NombreDe("examenesdefL", oleDbDataReader["interno"].ToString()) + " en : " + Class4.NombreDe("examenesdefC", oleDbDataReader["codigo"].ToString()) + "\r";
				}
			}
		}
		if (Operators.CompareString(text, "", TextCompare: false) != 0)
		{
			MessageBox.Show("esta Estructura, \r" + text, "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("esta Estructura no es parte de ningún examen", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	private void BFuente_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Fijar fuente " + CBFuente.Text + " para todos los elementos?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			int num = numero;
			int num2 = 0;
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				efecto2[num2] = CBFuente.Text;
				num2 = checked(num2 + 1);
			}
		}
		MessageBox.Show("proceso finalizado!", "Nota", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	private void DGVEstructuras_CurrentCellChanged(object sender, EventArgs e)
	{
		try
		{
			TBNumero.Text = Conversions.ToString(DGVEstructuras.Rows[DGVEstructuras.CurrentRow.Index].Cells[0].Value);
			TBNombre.Text = Conversions.ToString(DGVEstructuras.Rows[DGVEstructuras.CurrentRow.Index].Cells[1].Value);
			conjunto = Conversions.ToInteger(TBNumero.Text);
			if (!proceso)
			{
				LeerEstructura();
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			ProjectData.ClearProjectError();
		}
	}

	private void CHNoVisibles_CheckedChanged(object sender, EventArgs e)
	{
		LeerEstructura();
	}

	private int SgteNumero()
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT conjunto FROM elementosinfL WHERE seccion= 'X' ORDER BY conjunto DESC", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				oleDbDataReader.Read();
				return checked(Conversions.ToInteger(oleDbDataReader["conjunto"]) + 1);
			}
			return 1;
		}
	}

	private bool ExisteNombre(string nombre, int numero)
	{
		if (numero > 0)
		{
			sel = " AND conjunto<> " + Conversions.ToString(numero);
		}
		else
		{
			sel = "";
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosinfL WHERE seccion= 'X' AND contenido= '" + nombre + "'" + sel, oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			return oleDbDataReader.HasRows;
		}
	}
}
