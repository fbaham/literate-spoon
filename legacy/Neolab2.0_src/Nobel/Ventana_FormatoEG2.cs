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
public class Ventana_FormatoEG2 : Form
{
	private static ArrayList __ENCList = new ArrayList();

	private IContainer components;

	[AccessedThroughProperty("Panel1")]
	private Panel _Panel1;

	[AccessedThroughProperty("Button002")]
	private Button _Button002;

	[AccessedThroughProperty("Button001")]
	private Button _Button001;

	[AccessedThroughProperty("Button008")]
	private Button _Button008;

	[AccessedThroughProperty("Button007")]
	private Button _Button007;

	[AccessedThroughProperty("Button009")]
	private Button _Button009;

	[AccessedThroughProperty("Button006")]
	private Button _Button006;

	[AccessedThroughProperty("Button010")]
	private Button _Button010;

	[AccessedThroughProperty("Button005")]
	private Button _Button005;

	[AccessedThroughProperty("Button011")]
	private Button _Button011;

	[AccessedThroughProperty("Button003")]
	private Button _Button003;

	[AccessedThroughProperty("Button012")]
	private Button _Button012;

	[AccessedThroughProperty("Button004")]
	private Button _Button004;

	[AccessedThroughProperty("Button013")]
	private Button _Button013;

	[AccessedThroughProperty("Button021")]
	private Button _Button021;

	[AccessedThroughProperty("Button020")]
	private Button _Button020;

	[AccessedThroughProperty("Button019")]
	private Button _Button019;

	[AccessedThroughProperty("Button014")]
	private Button _Button014;

	[AccessedThroughProperty("Button018")]
	private Button _Button018;

	[AccessedThroughProperty("Button015")]
	private Button _Button015;

	[AccessedThroughProperty("Button016")]
	private Button _Button016;

	[AccessedThroughProperty("Button017")]
	private Button _Button017;

	[AccessedThroughProperty("Label30")]
	private Label _Label30;

	[AccessedThroughProperty("Label26")]
	private Label _Label26;

	[AccessedThroughProperty("Label27")]
	private Label _Label27;

	[AccessedThroughProperty("Label28")]
	private Label _Label28;

	[AccessedThroughProperty("Label29")]
	private Label _Label29;

	[AccessedThroughProperty("Label20")]
	private Label _Label20;

	[AccessedThroughProperty("Label21")]
	private Label _Label21;

	[AccessedThroughProperty("Label22")]
	private Label _Label22;

	[AccessedThroughProperty("Label23")]
	private Label _Label23;

	[AccessedThroughProperty("Label24")]
	private Label _Label24;

	[AccessedThroughProperty("Label25")]
	private Label _Label25;

	[AccessedThroughProperty("Label14")]
	private Label _Label14;

	[AccessedThroughProperty("Label13")]
	private Label _Label13;

	[AccessedThroughProperty("Label12")]
	private Label _Label12;

	[AccessedThroughProperty("Label11")]
	private Label _Label11;

	[AccessedThroughProperty("Label10")]
	private Label _Label10;

	[AccessedThroughProperty("Label6")]
	private Label _Label6;

	[AccessedThroughProperty("Label2")]
	private Label _Label2;

	[AccessedThroughProperty("Label15")]
	private Label _Label15;

	[AccessedThroughProperty("Label17")]
	private Label _Label17;

	[AccessedThroughProperty("Label16")]
	private Label _Label16;

	[AccessedThroughProperty("PEncR")]
	private Panel _PEncR;

	[AccessedThroughProperty("CHDV")]
	private CheckBox _CHDV;

	[AccessedThroughProperty("CHVisible")]
	private CheckBox _CHVisible;

	[AccessedThroughProperty("TBParametro")]
	private TextBox _TBParametro;

	[AccessedThroughProperty("LPropiedades")]
	private Label _LPropiedades;

	[AccessedThroughProperty("Label1")]
	private Label _Label1;

	[AccessedThroughProperty("Label3")]
	private Label _Label3;

	[AccessedThroughProperty("Label4")]
	private Label _Label4;

	[AccessedThroughProperty("Label5")]
	private Label _Label5;

	[AccessedThroughProperty("Label7")]
	private Label _Label7;

	[AccessedThroughProperty("CHNoVisibles")]
	private CheckBox _CHNoVisibles;

	[AccessedThroughProperty("BCancelar")]
	private Button _BCancelar;

	[AccessedThroughProperty("BAceptar")]
	private Button _BAceptar;

	[AccessedThroughProperty("GBFormato")]
	private GroupBox _GBFormato;

	[AccessedThroughProperty("BEliminar")]
	private Button _BEliminar;

	[AccessedThroughProperty("BCrear")]
	private Button _BCrear;

	[AccessedThroughProperty("BSelec")]
	private Button _BSelec;

	[AccessedThroughProperty("Label77")]
	private Label _Label77;

	[AccessedThroughProperty("CBFormato")]
	private ComboBox _CBFormato;

	[AccessedThroughProperty("BModificar")]
	private Button _BModificar;

	[AccessedThroughProperty("Label8")]
	private Label _Label8;

	[AccessedThroughProperty("TBAncho")]
	private TextBox _TBAncho;

	[AccessedThroughProperty("CHHora")]
	private CheckBox _CHHora;

	[AccessedThroughProperty("Label9")]
	private Label _Label9;

	[AccessedThroughProperty("Label18")]
	private Label _Label18;

	[AccessedThroughProperty("Label19")]
	private Label _Label19;

	[AccessedThroughProperty("Label31")]
	private Label _Label31;

	[AccessedThroughProperty("Button025")]
	private Button _Button025;

	[AccessedThroughProperty("Button024")]
	private Button _Button024;

	[AccessedThroughProperty("Button023")]
	private Button _Button023;

	[AccessedThroughProperty("Button022")]
	private Button _Button022;

	[AccessedThroughProperty("CHSolo")]
	private CheckBox _CHSolo;

	[AccessedThroughProperty("RBT")]
	private RadioButton _RBT;

	[AccessedThroughProperty("RBP")]
	private RadioButton _RBP;

	[AccessedThroughProperty("TBTexto")]
	private TextBox _TBTexto;

	private const int pasoXB = 39;

	private const int pasoYB = 19;

	private const int ajusteXB = 25;

	private const int ajusteYB = 125;

	private string servidorlab;

	private int elemento;

	private int numero;

	private int conjunto;

	private bool proceso;

	private byte[] ingresox;

	private byte[] ingresoy;

	private byte[] adicional;

	private byte[] zvisible;

	private string[] zparam;

	private int[] ancho;

	private string[] texto;

	private int[] elementos;

	private Color colorelemento;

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
				_Panel1.DragOver -= Panel1_DragOver;
				_Panel1.DragEnter -= Panel1_DragEnter;
			}
			_Panel1 = value;
			if (_Panel1 != null)
			{
				_Panel1.DragOver += Panel1_DragOver;
				_Panel1.DragEnter += Panel1_DragEnter;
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

	internal virtual CheckBox CHDV
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHDV;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHDV != null)
			{
				_CHDV.CheckedChanged -= CHDV_CheckedChanged;
			}
			_CHDV = value;
			if (_CHDV != null)
			{
				_CHDV.CheckedChanged += CHDV_CheckedChanged;
			}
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

	internal virtual TextBox TBParametro
	{
		[DebuggerNonUserCode]
		get
		{
			return _TBParametro;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_TBParametro = value;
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
			}
			_TBAncho = value;
			if (_TBAncho != null)
			{
				_TBAncho.TextChanged += TBAncho_TextChanged;
			}
		}
	}

	internal virtual CheckBox CHHora
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHHora;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHHora != null)
			{
				_CHHora.CheckedChanged -= CHHora_CheckedChanged;
			}
			_CHHora = value;
			if (_CHHora != null)
			{
				_CHHora.CheckedChanged += CHHora_CheckedChanged;
			}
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

	internal virtual CheckBox CHSolo
	{
		[DebuggerNonUserCode]
		get
		{
			return _CHSolo;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			if (_CHSolo != null)
			{
				_CHSolo.CheckedChanged -= CHSolo_CheckedChanged;
			}
			_CHSolo = value;
			if (_CHSolo != null)
			{
				_CHSolo.CheckedChanged += CHSolo_CheckedChanged;
			}
		}
	}

	internal virtual RadioButton RBT
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBT;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBT = value;
		}
	}

	internal virtual RadioButton RBP
	{
		[DebuggerNonUserCode]
		get
		{
			return _RBP;
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		[DebuggerNonUserCode]
		set
		{
			_RBP = value;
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

	public Ventana_FormatoEG2()
	{
		Load += FormatoEG2_Load;
		Activated += Ventana_FormatoEG2_Activated;
		FormClosed += FormatoEG2_FormClosed;
		KeyUp += FormatoEG2_KeyUp;
		__ENCList.Add(new WeakReference(this));
		colorelemento = Color.MintCream;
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
		this._Panel1 = new System.Windows.Forms.Panel();
		this._Panel1.DragOver += new System.Windows.Forms.DragEventHandler(this.Panel1_DragOver);
		this._Panel1.DragEnter += new System.Windows.Forms.DragEventHandler(this.Panel1_DragEnter);
		this._Button025 = new System.Windows.Forms.Button();
		this._Button025.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button024 = new System.Windows.Forms.Button();
		this._Button024.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button023 = new System.Windows.Forms.Button();
		this._Button023.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button022 = new System.Windows.Forms.Button();
		this._Button022.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button002 = new System.Windows.Forms.Button();
		this._Button002.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button001 = new System.Windows.Forms.Button();
		this._Button001.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button020 = new System.Windows.Forms.Button();
		this._Button020.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button014 = new System.Windows.Forms.Button();
		this._Button014.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button021 = new System.Windows.Forms.Button();
		this._Button021.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button017 = new System.Windows.Forms.Button();
		this._Button017.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button012 = new System.Windows.Forms.Button();
		this._Button012.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button019 = new System.Windows.Forms.Button();
		this._Button019.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button018 = new System.Windows.Forms.Button();
		this._Button018.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button016 = new System.Windows.Forms.Button();
		this._Button016.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button003 = new System.Windows.Forms.Button();
		this._Button003.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button015 = new System.Windows.Forms.Button();
		this._Button015.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button013 = new System.Windows.Forms.Button();
		this._Button013.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button007 = new System.Windows.Forms.Button();
		this._Button007.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button011 = new System.Windows.Forms.Button();
		this._Button011.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button004 = new System.Windows.Forms.Button();
		this._Button004.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button008 = new System.Windows.Forms.Button();
		this._Button008.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button005 = new System.Windows.Forms.Button();
		this._Button005.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button009 = new System.Windows.Forms.Button();
		this._Button009.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button010 = new System.Windows.Forms.Button();
		this._Button010.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this._Button006 = new System.Windows.Forms.Button();
		this._Button006.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Buttons_MouseDown);
		this.Label30 = new System.Windows.Forms.Label();
		this.Label26 = new System.Windows.Forms.Label();
		this.Label27 = new System.Windows.Forms.Label();
		this.Label28 = new System.Windows.Forms.Label();
		this.Label29 = new System.Windows.Forms.Label();
		this.Label20 = new System.Windows.Forms.Label();
		this.Label21 = new System.Windows.Forms.Label();
		this.Label22 = new System.Windows.Forms.Label();
		this.Label23 = new System.Windows.Forms.Label();
		this.Label24 = new System.Windows.Forms.Label();
		this.Label25 = new System.Windows.Forms.Label();
		this.Label14 = new System.Windows.Forms.Label();
		this.Label13 = new System.Windows.Forms.Label();
		this.Label12 = new System.Windows.Forms.Label();
		this.Label11 = new System.Windows.Forms.Label();
		this.Label10 = new System.Windows.Forms.Label();
		this.Label6 = new System.Windows.Forms.Label();
		this.Label2 = new System.Windows.Forms.Label();
		this.Label15 = new System.Windows.Forms.Label();
		this.Label17 = new System.Windows.Forms.Label();
		this.Label16 = new System.Windows.Forms.Label();
		this.PEncR = new System.Windows.Forms.Panel();
		this._CHSolo = new System.Windows.Forms.CheckBox();
		this._CHSolo.CheckedChanged += new System.EventHandler(this.CHSolo_CheckedChanged);
		this._CHHora = new System.Windows.Forms.CheckBox();
		this._CHHora.CheckedChanged += new System.EventHandler(this.CHHora_CheckedChanged);
		this._CHDV = new System.Windows.Forms.CheckBox();
		this._CHDV.CheckedChanged += new System.EventHandler(this.CHDV_CheckedChanged);
		this._CHVisible = new System.Windows.Forms.CheckBox();
		this._CHVisible.CheckedChanged += new System.EventHandler(this.CHVisible_CheckedChanged);
		this.TBParametro = new System.Windows.Forms.TextBox();
		this._TBAncho = new System.Windows.Forms.TextBox();
		this._TBAncho.TextChanged += new System.EventHandler(this.TBAncho_TextChanged);
		this.Label8 = new System.Windows.Forms.Label();
		this.LPropiedades = new System.Windows.Forms.Label();
		this.Label1 = new System.Windows.Forms.Label();
		this.Label3 = new System.Windows.Forms.Label();
		this.Label4 = new System.Windows.Forms.Label();
		this.Label5 = new System.Windows.Forms.Label();
		this.Label7 = new System.Windows.Forms.Label();
		this._CHNoVisibles = new System.Windows.Forms.CheckBox();
		this._CHNoVisibles.CheckedChanged += new System.EventHandler(this.CHNoVisibles_CheckedChanged);
		this._BCancelar = new System.Windows.Forms.Button();
		this._BCancelar.Click += new System.EventHandler(this.BCancelar_Click);
		this._BAceptar = new System.Windows.Forms.Button();
		this._BAceptar.Click += new System.EventHandler(this.BAceptar_Click);
		this.GBFormato = new System.Windows.Forms.GroupBox();
		this._BEliminar = new System.Windows.Forms.Button();
		this._BEliminar.Click += new System.EventHandler(this.BEliminar_Click);
		this._BCrear = new System.Windows.Forms.Button();
		this._BCrear.Click += new System.EventHandler(this.BCrear_Click);
		this._BSelec = new System.Windows.Forms.Button();
		this._BSelec.Click += new System.EventHandler(this.BSelec_Click);
		this.Label77 = new System.Windows.Forms.Label();
		this.CBFormato = new System.Windows.Forms.ComboBox();
		this._BModificar = new System.Windows.Forms.Button();
		this._BModificar.Click += new System.EventHandler(this.BModificar_Click);
		this.Label9 = new System.Windows.Forms.Label();
		this.Label18 = new System.Windows.Forms.Label();
		this.Label19 = new System.Windows.Forms.Label();
		this.Label31 = new System.Windows.Forms.Label();
		this.RBP = new System.Windows.Forms.RadioButton();
		this.RBT = new System.Windows.Forms.RadioButton();
		this._TBTexto = new System.Windows.Forms.TextBox();
		this._TBTexto.TextChanged += new System.EventHandler(this.TBTexto_TextChanged);
		this._Panel1.SuspendLayout();
		this.PEncR.SuspendLayout();
		this.GBFormato.SuspendLayout();
		this.SuspendLayout();
		this._Panel1.AllowDrop = true;
		this._Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._Panel1.Controls.Add(this._Button025);
		this._Panel1.Controls.Add(this._Button024);
		this._Panel1.Controls.Add(this._Button023);
		this._Panel1.Controls.Add(this._Button022);
		this._Panel1.Controls.Add(this._Button002);
		this._Panel1.Controls.Add(this._Button001);
		this._Panel1.Controls.Add(this._Button020);
		this._Panel1.Controls.Add(this._Button014);
		this._Panel1.Controls.Add(this._Button021);
		this._Panel1.Controls.Add(this._Button017);
		this._Panel1.Controls.Add(this._Button012);
		this._Panel1.Controls.Add(this._Button019);
		this._Panel1.Controls.Add(this._Button018);
		this._Panel1.Controls.Add(this._Button016);
		this._Panel1.Controls.Add(this._Button003);
		this._Panel1.Controls.Add(this._Button015);
		this._Panel1.Controls.Add(this._Button013);
		this._Panel1.Controls.Add(this._Button007);
		this._Panel1.Controls.Add(this._Button011);
		this._Panel1.Controls.Add(this._Button004);
		this._Panel1.Controls.Add(this._Button008);
		this._Panel1.Controls.Add(this._Button005);
		this._Panel1.Controls.Add(this._Button009);
		this._Panel1.Controls.Add(this._Button010);
		this._Panel1.Controls.Add(this._Button006);
		this._Panel1.Enabled = false;
		System.Windows.Forms.Panel panel = this._Panel1;
		System.Drawing.Point location = new System.Drawing.Point(22, 100);
		panel.Location = location;
		this._Panel1.Name = "Panel1";
		System.Windows.Forms.Panel panel2 = this._Panel1;
		System.Drawing.Size size = new System.Drawing.Size(976, 40);
		panel2.Size = size;
		this._Panel1.TabIndex = 276;
		this._Button025.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button025.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button = this._Button025;
		location = new System.Drawing.Point(935, 0);
		button.Location = location;
		this._Button025.Name = "Button025";
		System.Windows.Forms.Button button2 = this._Button025;
		size = new System.Drawing.Size(39, 19);
		button2.Size = size;
		this._Button025.TabIndex = 318;
		this._Button025.Text = "Elemento 25";
		this._Button025.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button025.UseVisualStyleBackColor = true;
		this._Button025.Visible = false;
		this._Button024.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button024.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button3 = this._Button024;
		location = new System.Drawing.Point(896, 0);
		button3.Location = location;
		this._Button024.Name = "Button024";
		System.Windows.Forms.Button button4 = this._Button024;
		size = new System.Drawing.Size(39, 19);
		button4.Size = size;
		this._Button024.TabIndex = 318;
		this._Button024.Text = "Elemento 24";
		this._Button024.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button024.UseVisualStyleBackColor = true;
		this._Button024.Visible = false;
		this._Button023.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button023.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button5 = this._Button023;
		location = new System.Drawing.Point(857, 0);
		button5.Location = location;
		this._Button023.Name = "Button023";
		System.Windows.Forms.Button button6 = this._Button023;
		size = new System.Drawing.Size(39, 19);
		button6.Size = size;
		this._Button023.TabIndex = 39;
		this._Button023.Text = "Elemento 23";
		this._Button023.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button023.UseVisualStyleBackColor = true;
		this._Button023.Visible = false;
		this._Button022.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button022.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button7 = this._Button022;
		location = new System.Drawing.Point(818, 0);
		button7.Location = location;
		this._Button022.Name = "Button022";
		System.Windows.Forms.Button button8 = this._Button022;
		size = new System.Drawing.Size(39, 19);
		button8.Size = size;
		this._Button022.TabIndex = 38;
		this._Button022.Text = "Elemento 22";
		this._Button022.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button022.UseVisualStyleBackColor = true;
		this._Button022.Visible = false;
		this._Button002.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button002.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button002.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button9 = this._Button002;
		location = new System.Drawing.Point(39, 0);
		button9.Location = location;
		this._Button002.Name = "Button002";
		System.Windows.Forms.Button button10 = this._Button002;
		size = new System.Drawing.Size(39, 19);
		button10.Size = size;
		this._Button002.TabIndex = 6;
		this._Button002.Text = "Elemento 2";
		this._Button002.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button002.UseVisualStyleBackColor = true;
		this._Button002.Visible = false;
		this._Button001.Anchor = System.Windows.Forms.AnchorStyles.None;
		this._Button001.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button001.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button11 = this._Button001;
		location = new System.Drawing.Point(0, 0);
		button11.Location = location;
		this._Button001.Name = "Button001";
		System.Windows.Forms.Button button12 = this._Button001;
		size = new System.Drawing.Size(39, 19);
		button12.Size = size;
		this._Button001.TabIndex = 5;
		this._Button001.Text = "Elemento 1";
		this._Button001.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button001.UseVisualStyleBackColor = true;
		this._Button001.Visible = false;
		this._Button020.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button020.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button13 = this._Button020;
		location = new System.Drawing.Point(740, 0);
		button13.Location = location;
		this._Button020.Name = "Button020";
		System.Windows.Forms.Button button14 = this._Button020;
		size = new System.Drawing.Size(39, 19);
		button14.Size = size;
		this._Button020.TabIndex = 36;
		this._Button020.Text = "Elemento 20";
		this._Button020.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button020.UseVisualStyleBackColor = true;
		this._Button020.Visible = false;
		this._Button014.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button014.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button15 = this._Button014;
		location = new System.Drawing.Point(507, 0);
		button15.Location = location;
		this._Button014.Name = "Button014";
		System.Windows.Forms.Button button16 = this._Button014;
		size = new System.Drawing.Size(39, 19);
		button16.Size = size;
		this._Button014.TabIndex = 30;
		this._Button014.Text = "Elemento 14";
		this._Button014.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button014.UseVisualStyleBackColor = true;
		this._Button014.Visible = false;
		this._Button021.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button021.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button17 = this._Button021;
		location = new System.Drawing.Point(779, 0);
		button17.Location = location;
		this._Button021.Name = "Button021";
		System.Windows.Forms.Button button18 = this._Button021;
		size = new System.Drawing.Size(39, 19);
		button18.Size = size;
		this._Button021.TabIndex = 37;
		this._Button021.Text = "Elemento 21";
		this._Button021.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button021.UseVisualStyleBackColor = true;
		this._Button021.Visible = false;
		this._Button017.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button017.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button19 = this._Button017;
		location = new System.Drawing.Point(624, 0);
		button19.Location = location;
		this._Button017.Name = "Button017";
		System.Windows.Forms.Button button20 = this._Button017;
		size = new System.Drawing.Size(39, 19);
		button20.Size = size;
		this._Button017.TabIndex = 33;
		this._Button017.Text = "Elemento 17";
		this._Button017.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button017.UseVisualStyleBackColor = true;
		this._Button017.Visible = false;
		this._Button012.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button012.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button21 = this._Button012;
		location = new System.Drawing.Point(428, 0);
		button21.Location = location;
		this._Button012.Name = "Button012";
		System.Windows.Forms.Button button22 = this._Button012;
		size = new System.Drawing.Size(39, 19);
		button22.Size = size;
		this._Button012.TabIndex = 15;
		this._Button012.Text = "Elemento 12";
		this._Button012.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button012.UseVisualStyleBackColor = true;
		this._Button012.Visible = false;
		this._Button019.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button019.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button23 = this._Button019;
		location = new System.Drawing.Point(700, 0);
		button23.Location = location;
		this._Button019.Name = "Button019";
		System.Windows.Forms.Button button24 = this._Button019;
		size = new System.Drawing.Size(39, 19);
		button24.Size = size;
		this._Button019.TabIndex = 35;
		this._Button019.Text = "Elemento 19";
		this._Button019.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button019.UseVisualStyleBackColor = true;
		this._Button019.Visible = false;
		this._Button018.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button018.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button25 = this._Button018;
		location = new System.Drawing.Point(662, 0);
		button25.Location = location;
		this._Button018.Name = "Button018";
		System.Windows.Forms.Button button26 = this._Button018;
		size = new System.Drawing.Size(39, 19);
		button26.Size = size;
		this._Button018.TabIndex = 34;
		this._Button018.Text = "Elemento 18";
		this._Button018.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button018.UseVisualStyleBackColor = true;
		this._Button018.Visible = false;
		this._Button016.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button016.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button27 = this._Button016;
		location = new System.Drawing.Point(585, 0);
		button27.Location = location;
		this._Button016.Name = "Button016";
		System.Windows.Forms.Button button28 = this._Button016;
		size = new System.Drawing.Size(39, 19);
		button28.Size = size;
		this._Button016.TabIndex = 32;
		this._Button016.Text = "Elemento 16";
		this._Button016.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button016.UseVisualStyleBackColor = true;
		this._Button016.Visible = false;
		this._Button003.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button003.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button29 = this._Button003;
		location = new System.Drawing.Point(77, 0);
		button29.Location = location;
		this._Button003.Name = "Button003";
		System.Windows.Forms.Button button30 = this._Button003;
		size = new System.Drawing.Size(39, 19);
		button30.Size = size;
		this._Button003.TabIndex = 7;
		this._Button003.Text = "Elemento 3";
		this._Button003.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button003.UseVisualStyleBackColor = true;
		this._Button003.Visible = false;
		this._Button015.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button015.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button31 = this._Button015;
		location = new System.Drawing.Point(546, 0);
		button31.Location = location;
		this._Button015.Name = "Button015";
		System.Windows.Forms.Button button32 = this._Button015;
		size = new System.Drawing.Size(39, 19);
		button32.Size = size;
		this._Button015.TabIndex = 31;
		this._Button015.Text = "Elemento 15";
		this._Button015.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button015.UseVisualStyleBackColor = true;
		this._Button015.Visible = false;
		this._Button013.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button013.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button33 = this._Button013;
		location = new System.Drawing.Point(468, 0);
		button33.Location = location;
		this._Button013.Name = "Button013";
		System.Windows.Forms.Button button34 = this._Button013;
		size = new System.Drawing.Size(39, 19);
		button34.Size = size;
		this._Button013.TabIndex = 16;
		this._Button013.Text = "Elemento 13";
		this._Button013.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button013.UseVisualStyleBackColor = true;
		this._Button013.Visible = false;
		this._Button007.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button007.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button35 = this._Button007;
		location = new System.Drawing.Point(234, 0);
		button35.Location = location;
		this._Button007.Name = "Button007";
		System.Windows.Forms.Button button36 = this._Button007;
		size = new System.Drawing.Size(39, 19);
		button36.Size = size;
		this._Button007.TabIndex = 10;
		this._Button007.Text = "Elemento 7";
		this._Button007.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button007.UseVisualStyleBackColor = true;
		this._Button007.Visible = false;
		this._Button011.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button011.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button37 = this._Button011;
		location = new System.Drawing.Point(390, 0);
		button37.Location = location;
		this._Button011.Name = "Button011";
		System.Windows.Forms.Button button38 = this._Button011;
		size = new System.Drawing.Size(39, 19);
		button38.Size = size;
		this._Button011.TabIndex = 14;
		this._Button011.Text = "Elemento 11";
		this._Button011.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button011.UseVisualStyleBackColor = true;
		this._Button011.Visible = false;
		this._Button004.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button004.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button39 = this._Button004;
		location = new System.Drawing.Point(115, 0);
		button39.Location = location;
		this._Button004.Name = "Button004";
		System.Windows.Forms.Button button40 = this._Button004;
		size = new System.Drawing.Size(39, 19);
		button40.Size = size;
		this._Button004.TabIndex = 7;
		this._Button004.Text = "Elemento 4";
		this._Button004.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button004.UseVisualStyleBackColor = true;
		this._Button004.Visible = false;
		this._Button008.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button008.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button41 = this._Button008;
		location = new System.Drawing.Point(271, 0);
		button41.Location = location;
		this._Button008.Name = "Button008";
		System.Windows.Forms.Button button42 = this._Button008;
		size = new System.Drawing.Size(39, 19);
		button42.Size = size;
		this._Button008.TabIndex = 11;
		this._Button008.Text = "Elemento 8";
		this._Button008.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button008.UseVisualStyleBackColor = true;
		this._Button008.Visible = false;
		this._Button005.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button005.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button43 = this._Button005;
		location = new System.Drawing.Point(155, 0);
		button43.Location = location;
		this._Button005.Name = "Button005";
		System.Windows.Forms.Button button44 = this._Button005;
		size = new System.Drawing.Size(39, 19);
		button44.Size = size;
		this._Button005.TabIndex = 8;
		this._Button005.Text = "Elemento 5";
		this._Button005.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button005.UseVisualStyleBackColor = true;
		this._Button005.Visible = false;
		this._Button009.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button009.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button45 = this._Button009;
		location = new System.Drawing.Point(311, 0);
		button45.Location = location;
		this._Button009.Name = "Button009";
		System.Windows.Forms.Button button46 = this._Button009;
		size = new System.Drawing.Size(39, 19);
		button46.Size = size;
		this._Button009.TabIndex = 12;
		this._Button009.Text = "Elemento 9";
		this._Button009.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button009.UseVisualStyleBackColor = true;
		this._Button009.Visible = false;
		this._Button010.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button010.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button47 = this._Button010;
		location = new System.Drawing.Point(350, 0);
		button47.Location = location;
		this._Button010.Name = "Button010";
		System.Windows.Forms.Button button48 = this._Button010;
		size = new System.Drawing.Size(39, 19);
		button48.Size = size;
		this._Button010.TabIndex = 13;
		this._Button010.Text = "Elemento 10";
		this._Button010.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button010.UseVisualStyleBackColor = true;
		this._Button010.Visible = false;
		this._Button006.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
		this._Button006.Font = new System.Drawing.Font("Tahoma", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Button button49 = this._Button006;
		location = new System.Drawing.Point(195, 0);
		button49.Location = location;
		this._Button006.Name = "Button006";
		System.Windows.Forms.Button button50 = this._Button006;
		size = new System.Drawing.Size(39, 19);
		button50.Size = size;
		this._Button006.TabIndex = 9;
		this._Button006.Text = "Elemento 6";
		this._Button006.TextAlign = System.Drawing.ContentAlignment.TopLeft;
		this._Button006.UseVisualStyleBackColor = true;
		this._Button006.Visible = false;
		this.Label30.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label = this.Label30;
		location = new System.Drawing.Point(646, 81);
		label.Location = location;
		this.Label30.Name = "Label30";
		System.Windows.Forms.Label label2 = this.Label30;
		size = new System.Drawing.Size(40, 20);
		label2.Size = size;
		this.Label30.TabIndex = 299;
		this.Label30.Text = "17";
		this.Label30.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label26.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label3 = this.Label26;
		location = new System.Drawing.Point(607, 81);
		label3.Location = location;
		this.Label26.Name = "Label26";
		System.Windows.Forms.Label label4 = this.Label26;
		size = new System.Drawing.Size(40, 20);
		label4.Size = size;
		this.Label26.TabIndex = 298;
		this.Label26.Text = "16";
		this.Label26.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label27.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label5 = this.Label27;
		location = new System.Drawing.Point(568, 81);
		label5.Location = location;
		this.Label27.Name = "Label27";
		System.Windows.Forms.Label label6 = this.Label27;
		size = new System.Drawing.Size(40, 20);
		label6.Size = size;
		this.Label27.TabIndex = 297;
		this.Label27.Text = "15";
		this.Label27.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label28.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label7 = this.Label28;
		location = new System.Drawing.Point(529, 81);
		label7.Location = location;
		this.Label28.Name = "Label28";
		System.Windows.Forms.Label label8 = this.Label28;
		size = new System.Drawing.Size(40, 20);
		label8.Size = size;
		this.Label28.TabIndex = 296;
		this.Label28.Text = "14";
		this.Label28.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label29.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label9 = this.Label29;
		location = new System.Drawing.Point(490, 81);
		label9.Location = location;
		this.Label29.Name = "Label29";
		System.Windows.Forms.Label label10 = this.Label29;
		size = new System.Drawing.Size(40, 20);
		label10.Size = size;
		this.Label29.TabIndex = 295;
		this.Label29.Text = "13";
		this.Label29.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label11 = this.Label20;
		location = new System.Drawing.Point(451, 81);
		label11.Location = location;
		this.Label20.Name = "Label20";
		System.Windows.Forms.Label label12 = this.Label20;
		size = new System.Drawing.Size(40, 20);
		label12.Size = size;
		this.Label20.TabIndex = 294;
		this.Label20.Text = "12";
		this.Label20.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label13 = this.Label21;
		location = new System.Drawing.Point(412, 81);
		label13.Location = location;
		this.Label21.Name = "Label21";
		System.Windows.Forms.Label label14 = this.Label21;
		size = new System.Drawing.Size(40, 20);
		label14.Size = size;
		this.Label21.TabIndex = 293;
		this.Label21.Text = "11";
		this.Label21.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label22.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label15 = this.Label22;
		location = new System.Drawing.Point(373, 81);
		label15.Location = location;
		this.Label22.Name = "Label22";
		System.Windows.Forms.Label label16 = this.Label22;
		size = new System.Drawing.Size(40, 20);
		label16.Size = size;
		this.Label22.TabIndex = 292;
		this.Label22.Text = "10";
		this.Label22.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label23.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label17 = this.Label23;
		location = new System.Drawing.Point(334, 81);
		label17.Location = location;
		this.Label23.Name = "Label23";
		System.Windows.Forms.Label label18 = this.Label23;
		size = new System.Drawing.Size(40, 20);
		label18.Size = size;
		this.Label23.TabIndex = 291;
		this.Label23.Text = "9";
		this.Label23.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label24.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label19 = this.Label24;
		location = new System.Drawing.Point(295, 81);
		label19.Location = location;
		this.Label24.Name = "Label24";
		System.Windows.Forms.Label label20 = this.Label24;
		size = new System.Drawing.Size(40, 20);
		label20.Size = size;
		this.Label24.TabIndex = 290;
		this.Label24.Text = "8";
		this.Label24.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label25.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label21 = this.Label25;
		location = new System.Drawing.Point(256, 81);
		label21.Location = location;
		this.Label25.Name = "Label25";
		System.Windows.Forms.Label label22 = this.Label25;
		size = new System.Drawing.Size(40, 20);
		label22.Size = size;
		this.Label25.TabIndex = 289;
		this.Label25.Text = "7";
		this.Label25.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label23 = this.Label14;
		location = new System.Drawing.Point(217, 81);
		label23.Location = location;
		this.Label14.Name = "Label14";
		System.Windows.Forms.Label label24 = this.Label14;
		size = new System.Drawing.Size(40, 20);
		label24.Size = size;
		this.Label14.TabIndex = 288;
		this.Label14.Text = "6";
		this.Label14.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label25 = this.Label13;
		location = new System.Drawing.Point(178, 81);
		label25.Location = location;
		this.Label13.Name = "Label13";
		System.Windows.Forms.Label label26 = this.Label13;
		size = new System.Drawing.Size(40, 20);
		label26.Size = size;
		this.Label13.TabIndex = 287;
		this.Label13.Text = "5";
		this.Label13.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label27 = this.Label12;
		location = new System.Drawing.Point(139, 81);
		label27.Location = location;
		this.Label12.Name = "Label12";
		System.Windows.Forms.Label label28 = this.Label12;
		size = new System.Drawing.Size(40, 20);
		label28.Size = size;
		this.Label12.TabIndex = 286;
		this.Label12.Text = "4";
		this.Label12.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label29 = this.Label11;
		location = new System.Drawing.Point(100, 81);
		label29.Location = location;
		this.Label11.Name = "Label11";
		System.Windows.Forms.Label label30 = this.Label11;
		size = new System.Drawing.Size(40, 20);
		label30.Size = size;
		this.Label11.TabIndex = 285;
		this.Label11.Text = "3";
		this.Label11.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label10.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label31 = this.Label10;
		location = new System.Drawing.Point(61, 81);
		label31.Location = location;
		this.Label10.Name = "Label10";
		System.Windows.Forms.Label label32 = this.Label10;
		size = new System.Drawing.Size(40, 20);
		label32.Size = size;
		this.Label10.TabIndex = 284;
		this.Label10.Text = "2";
		this.Label10.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label33 = this.Label6;
		location = new System.Drawing.Point(22, 81);
		label33.Location = location;
		this.Label6.Name = "Label6";
		System.Windows.Forms.Label label34 = this.Label6;
		size = new System.Drawing.Size(40, 20);
		label34.Size = size;
		this.Label6.TabIndex = 283;
		this.Label6.Text = "1";
		this.Label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label35 = this.Label2;
		location = new System.Drawing.Point(22, 81);
		label35.Location = location;
		this.Label2.Name = "Label2";
		System.Windows.Forms.Label label36 = this.Label2;
		size = new System.Drawing.Size(976, 20);
		label36.Size = size;
		this.Label2.TabIndex = 282;
		this.Label15.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label37 = this.Label15;
		location = new System.Drawing.Point(4, 81);
		label37.Location = location;
		this.Label15.Name = "Label15";
		System.Windows.Forms.Label label38 = this.Label15;
		size = new System.Drawing.Size(19, 20);
		label38.Size = size;
		this.Label15.TabIndex = 279;
		this.Label17.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label39 = this.Label17;
		location = new System.Drawing.Point(4, 100);
		label39.Location = location;
		this.Label17.Name = "Label17";
		System.Windows.Forms.Label label40 = this.Label17;
		size = new System.Drawing.Size(19, 20);
		label40.Size = size;
		this.Label17.TabIndex = 278;
		this.Label16.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label41 = this.Label16;
		location = new System.Drawing.Point(4, 81);
		label41.Location = location;
		this.Label16.Name = "Label16";
		System.Windows.Forms.Label label42 = this.Label16;
		size = new System.Drawing.Size(19, 20);
		label42.Size = size;
		this.Label16.TabIndex = 277;
		this.Label16.Visible = false;
		this.PEncR.BackColor = System.Drawing.Color.Transparent;
		this.PEncR.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.PEncR.Controls.Add(this._TBTexto);
		this.PEncR.Controls.Add(this.RBT);
		this.PEncR.Controls.Add(this.RBP);
		this.PEncR.Controls.Add(this._CHSolo);
		this.PEncR.Controls.Add(this._CHHora);
		this.PEncR.Controls.Add(this._CHDV);
		this.PEncR.Controls.Add(this._CHVisible);
		this.PEncR.Controls.Add(this.TBParametro);
		this.PEncR.Controls.Add(this._TBAncho);
		this.PEncR.Controls.Add(this.Label8);
		System.Windows.Forms.Panel pEncR = this.PEncR;
		location = new System.Drawing.Point(319, 178);
		pEncR.Location = location;
		this.PEncR.Name = "PEncR";
		System.Windows.Forms.Panel pEncR2 = this.PEncR;
		size = new System.Drawing.Size(349, 123);
		pEncR2.Size = size;
		this.PEncR.TabIndex = 301;
		this._CHSolo.AutoSize = true;
		this._CHSolo.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHSolo = this._CHSolo;
		location = new System.Drawing.Point(174, 65);
		cHSolo.Location = location;
		this._CHSolo.Name = "CHSolo";
		System.Windows.Forms.CheckBox cHSolo2 = this._CHSolo;
		size = new System.Drawing.Size(80, 17);
		cHSolo2.Size = size;
		this._CHSolo.TabIndex = 315;
		this._CHSolo.Text = "solo Hora";
		this._CHSolo.UseVisualStyleBackColor = false;
		this._CHSolo.Visible = false;
		this._CHHora.AutoSize = true;
		this._CHHora.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHHora = this._CHHora;
		location = new System.Drawing.Point(254, 65);
		cHHora.Location = location;
		this._CHHora.Name = "CHHora";
		System.Windows.Forms.CheckBox cHHora2 = this._CHHora;
		size = new System.Drawing.Size(91, 17);
		cHHora2.Size = size;
		this._CHHora.TabIndex = 314;
		this._CHHora.Text = "incluir Hora";
		this._CHHora.UseVisualStyleBackColor = false;
		this._CHHora.Visible = false;
		this._CHDV.AutoSize = true;
		System.Windows.Forms.CheckBox cHDV = this._CHDV;
		location = new System.Drawing.Point(11, 65);
		cHDV.Location = location;
		this._CHDV.Name = "CHDV";
		System.Windows.Forms.CheckBox cHDV2 = this._CHDV;
		size = new System.Drawing.Size(163, 17);
		cHDV2.Size = size;
		this._CHDV.TabIndex = 107;
		this._CHDV.Text = "dígito verificador aparte";
		this._CHDV.UseVisualStyleBackColor = true;
		this._CHVisible.AutoSize = true;
		System.Windows.Forms.CheckBox cHVisible = this._CHVisible;
		location = new System.Drawing.Point(254, 25);
		cHVisible.Location = location;
		this._CHVisible.Name = "CHVisible";
		System.Windows.Forms.CheckBox cHVisible2 = this._CHVisible;
		size = new System.Drawing.Size(62, 17);
		cHVisible2.Size = size;
		this._CHVisible.TabIndex = 100;
		this._CHVisible.Text = "visible";
		this._CHVisible.UseVisualStyleBackColor = true;
		this.TBParametro.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.TBParametro.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBParametro = this.TBParametro;
		location = new System.Drawing.Point(97, 9);
		tBParametro.Location = location;
		this.TBParametro.MaxLength = 50;
		this.TBParametro.Name = "TBParametro";
		this.TBParametro.ReadOnly = true;
		System.Windows.Forms.TextBox tBParametro2 = this.TBParametro;
		size = new System.Drawing.Size(142, 21);
		tBParametro2.Size = size;
		this.TBParametro.TabIndex = 84;
		this._TBAncho.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBAncho.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBAncho = this._TBAncho;
		location = new System.Drawing.Point(174, 88);
		tBAncho.Location = location;
		this._TBAncho.MaxLength = 5;
		this._TBAncho.Name = "TBAncho";
		System.Windows.Forms.TextBox tBAncho2 = this._TBAncho;
		size = new System.Drawing.Size(47, 21);
		tBAncho2.Size = size;
		this._TBAncho.TabIndex = 313;
		this._TBAncho.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
		this.Label8.AutoSize = true;
		this.Label8.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.Label label43 = this.Label8;
		location = new System.Drawing.Point(76, 91);
		label43.Location = location;
		this.Label8.Name = "Label8";
		System.Windows.Forms.Label label44 = this.Label8;
		size = new System.Drawing.Size(97, 13);
		label44.Size = size;
		this.Label8.TabIndex = 312;
		this.Label8.Text = "Ancho Columna";
		this.LPropiedades.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this.LPropiedades.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label lPropiedades = this.LPropiedades;
		location = new System.Drawing.Point(319, 157);
		lPropiedades.Location = location;
		this.LPropiedades.Name = "LPropiedades";
		System.Windows.Forms.Label lPropiedades2 = this.LPropiedades;
		size = new System.Drawing.Size(349, 22);
		lPropiedades2.Size = size;
		this.LPropiedades.TabIndex = 300;
		this.LPropiedades.Text = "Propiedades";
		this.LPropiedades.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
		this.Label1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label45 = this.Label1;
		location = new System.Drawing.Point(685, 81);
		label45.Location = location;
		this.Label1.Name = "Label1";
		System.Windows.Forms.Label label46 = this.Label1;
		size = new System.Drawing.Size(40, 20);
		label46.Size = size;
		this.Label1.TabIndex = 302;
		this.Label1.Text = "18";
		this.Label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label47 = this.Label3;
		location = new System.Drawing.Point(724, 81);
		label47.Location = location;
		this.Label3.Name = "Label3";
		System.Windows.Forms.Label label48 = this.Label3;
		size = new System.Drawing.Size(40, 20);
		label48.Size = size;
		this.Label3.TabIndex = 303;
		this.Label3.Text = "19";
		this.Label3.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label49 = this.Label4;
		location = new System.Drawing.Point(763, 81);
		label49.Location = location;
		this.Label4.Name = "Label4";
		System.Windows.Forms.Label label50 = this.Label4;
		size = new System.Drawing.Size(40, 20);
		label50.Size = size;
		this.Label4.TabIndex = 304;
		this.Label4.Text = "20";
		this.Label4.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label51 = this.Label5;
		location = new System.Drawing.Point(802, 81);
		label51.Location = location;
		this.Label5.Name = "Label5";
		System.Windows.Forms.Label label52 = this.Label5;
		size = new System.Drawing.Size(40, 20);
		label52.Size = size;
		this.Label5.TabIndex = 305;
		this.Label5.Text = "21";
		this.Label5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label7.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label53 = this.Label7;
		location = new System.Drawing.Point(4, 119);
		label53.Location = location;
		this.Label7.Name = "Label7";
		System.Windows.Forms.Label label54 = this.Label7;
		size = new System.Drawing.Size(19, 21);
		label54.Size = size;
		this.Label7.TabIndex = 306;
		this._CHNoVisibles.AutoSize = true;
		this._CHNoVisibles.BackColor = System.Drawing.Color.Transparent;
		System.Windows.Forms.CheckBox cHNoVisibles = this._CHNoVisibles;
		location = new System.Drawing.Point(21, 317);
		cHNoVisibles.Location = location;
		this._CHNoVisibles.Name = "CHNoVisibles";
		System.Windows.Forms.CheckBox cHNoVisibles2 = this._CHNoVisibles;
		size = new System.Drawing.Size(86, 17);
		cHNoVisibles2.Size = size;
		this._CHNoVisibles.TabIndex = 309;
		this._CHNoVisibles.Text = "no visibles";
		this._CHNoVisibles.UseVisualStyleBackColor = false;
		System.Windows.Forms.Button bCancelar = this._BCancelar;
		location = new System.Drawing.Point(853, 312);
		bCancelar.Location = location;
		this._BCancelar.Name = "BCancelar";
		System.Windows.Forms.Button bCancelar2 = this._BCancelar;
		size = new System.Drawing.Size(69, 22);
		bCancelar2.Size = size;
		this._BCancelar.TabIndex = 308;
		this._BCancelar.Text = "Cancelar";
		this._BCancelar.UseVisualStyleBackColor = true;
		this._BCancelar.Visible = false;
		System.Windows.Forms.Button bAceptar = this._BAceptar;
		location = new System.Drawing.Point(778, 312);
		bAceptar.Location = location;
		this._BAceptar.Name = "BAceptar";
		System.Windows.Forms.Button bAceptar2 = this._BAceptar;
		size = new System.Drawing.Size(69, 22);
		bAceptar2.Size = size;
		this._BAceptar.TabIndex = 307;
		this._BAceptar.Text = "Aceptar";
		this._BAceptar.UseVisualStyleBackColor = true;
		this._BAceptar.Visible = false;
		this.GBFormato.BackColor = System.Drawing.Color.Transparent;
		this.GBFormato.Controls.Add(this._BEliminar);
		this.GBFormato.Controls.Add(this._BCrear);
		this.GBFormato.Controls.Add(this._BSelec);
		this.GBFormato.Controls.Add(this.Label77);
		this.GBFormato.Controls.Add(this.CBFormato);
		System.Windows.Forms.GroupBox gBFormato = this.GBFormato;
		location = new System.Drawing.Point(281, 12);
		gBFormato.Location = location;
		this.GBFormato.Name = "GBFormato";
		System.Windows.Forms.GroupBox gBFormato2 = this.GBFormato;
		size = new System.Drawing.Size(405, 46);
		gBFormato2.Size = size;
		this.GBFormato.TabIndex = 310;
		this.GBFormato.TabStop = false;
		System.Windows.Forms.Button bEliminar = this._BEliminar;
		location = new System.Drawing.Point(312, 15);
		bEliminar.Location = location;
		this._BEliminar.Name = "BEliminar";
		System.Windows.Forms.Button bEliminar2 = this._BEliminar;
		size = new System.Drawing.Size(77, 22);
		bEliminar2.Size = size;
		this._BEliminar.TabIndex = 119;
		this._BEliminar.Text = "Eliminar";
		this._BEliminar.UseVisualStyleBackColor = true;
		System.Windows.Forms.Button bCrear = this._BCrear;
		location = new System.Drawing.Point(228, 15);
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
		this.Label77.AutoSize = true;
		this.Label77.BackColor = System.Drawing.Color.Transparent;
		this.Label77.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.Label label55 = this.Label77;
		location = new System.Drawing.Point(8, 18);
		label55.Location = location;
		this.Label77.Name = "Label77";
		System.Windows.Forms.Label label56 = this.Label77;
		size = new System.Drawing.Size(54, 13);
		label56.Size = size;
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
		System.Windows.Forms.Button bModificar = this._BModificar;
		location = new System.Drawing.Point(687, 312);
		bModificar.Location = location;
		this._BModificar.Name = "BModificar";
		System.Windows.Forms.Button bModificar2 = this._BModificar;
		size = new System.Drawing.Size(77, 22);
		bModificar2.Size = size;
		this._BModificar.TabIndex = 311;
		this._BModificar.Text = "Modificar";
		this._BModificar.UseVisualStyleBackColor = true;
		this.Label9.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label57 = this.Label9;
		location = new System.Drawing.Point(841, 81);
		label57.Location = location;
		this.Label9.Name = "Label9";
		System.Windows.Forms.Label label58 = this.Label9;
		size = new System.Drawing.Size(40, 20);
		label58.Size = size;
		this.Label9.TabIndex = 314;
		this.Label9.Text = "22";
		this.Label9.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label18.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label59 = this.Label18;
		location = new System.Drawing.Point(880, 81);
		label59.Location = location;
		this.Label18.Name = "Label18";
		System.Windows.Forms.Label label60 = this.Label18;
		size = new System.Drawing.Size(40, 20);
		label60.Size = size;
		this.Label18.TabIndex = 315;
		this.Label18.Text = "23";
		this.Label18.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label61 = this.Label19;
		location = new System.Drawing.Point(919, 81);
		label61.Location = location;
		this.Label19.Name = "Label19";
		System.Windows.Forms.Label label62 = this.Label19;
		size = new System.Drawing.Size(40, 20);
		label62.Size = size;
		this.Label19.TabIndex = 316;
		this.Label19.Text = "24";
		this.Label19.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.Label31.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		System.Windows.Forms.Label label63 = this.Label31;
		location = new System.Drawing.Point(958, 81);
		label63.Location = location;
		this.Label31.Name = "Label31";
		System.Windows.Forms.Label label64 = this.Label31;
		size = new System.Drawing.Size(40, 20);
		label64.Size = size;
		this.Label31.TabIndex = 317;
		this.Label31.Text = "25";
		this.Label31.TextAlign = System.Drawing.ContentAlignment.TopCenter;
		this.RBP.AutoSize = true;
		this.RBP.Checked = true;
		System.Windows.Forms.RadioButton rBP = this.RBP;
		location = new System.Drawing.Point(11, 11);
		rBP.Location = location;
		this.RBP.Name = "RBP";
		System.Windows.Forms.RadioButton rBP2 = this.RBP;
		size = new System.Drawing.Size(85, 17);
		rBP2.Size = size;
		this.RBP.TabIndex = 316;
		this.RBP.TabStop = true;
		this.RBP.Text = "Parámetro";
		this.RBP.UseVisualStyleBackColor = true;
		this.RBT.AutoSize = true;
		System.Windows.Forms.RadioButton rBT = this.RBT;
		location = new System.Drawing.Point(11, 34);
		rBT.Location = location;
		this.RBT.Name = "RBT";
		System.Windows.Forms.RadioButton rBT2 = this.RBT;
		size = new System.Drawing.Size(56, 17);
		rBT2.Size = size;
		this.RBT.TabIndex = 317;
		this.RBT.Text = "Texto";
		this.RBT.UseVisualStyleBackColor = true;
		this._TBTexto.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
		this._TBTexto.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		System.Windows.Forms.TextBox tBTexto = this._TBTexto;
		location = new System.Drawing.Point(97, 34);
		tBTexto.Location = location;
		this._TBTexto.MaxLength = 50;
		this._TBTexto.Name = "TBTexto";
		System.Windows.Forms.TextBox tBTexto2 = this._TBTexto;
		size = new System.Drawing.Size(142, 21);
		tBTexto2.Size = size;
		this._TBTexto.TabIndex = 318;
		System.Drawing.SizeF sizeF = new System.Drawing.SizeF(7f, 13f);
		this.AutoScaleDimensions = sizeF;
		this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
		this.BackgroundImage = Nobel.My.Resources.Resources.lab;
		size = new System.Drawing.Size(1002, 346);
		this.ClientSize = size;
		this.Controls.Add(this.Label31);
		this.Controls.Add(this.Label19);
		this.Controls.Add(this.Label18);
		this.Controls.Add(this.Label9);
		this.Controls.Add(this._BModificar);
		this.Controls.Add(this.GBFormato);
		this.Controls.Add(this._CHNoVisibles);
		this.Controls.Add(this._BCancelar);
		this.Controls.Add(this._BAceptar);
		this.Controls.Add(this.Label7);
		this.Controls.Add(this.Label5);
		this.Controls.Add(this.Label4);
		this.Controls.Add(this.Label3);
		this.Controls.Add(this.Label1);
		this.Controls.Add(this.PEncR);
		this.Controls.Add(this.LPropiedades);
		this.Controls.Add(this._Panel1);
		this.Controls.Add(this.Label30);
		this.Controls.Add(this.Label26);
		this.Controls.Add(this.Label27);
		this.Controls.Add(this.Label28);
		this.Controls.Add(this.Label29);
		this.Controls.Add(this.Label20);
		this.Controls.Add(this.Label21);
		this.Controls.Add(this.Label22);
		this.Controls.Add(this.Label23);
		this.Controls.Add(this.Label24);
		this.Controls.Add(this.Label25);
		this.Controls.Add(this.Label14);
		this.Controls.Add(this.Label13);
		this.Controls.Add(this.Label12);
		this.Controls.Add(this.Label11);
		this.Controls.Add(this.Label10);
		this.Controls.Add(this.Label6);
		this.Controls.Add(this.Label2);
		this.Controls.Add(this.Label15);
		this.Controls.Add(this.Label17);
		this.Controls.Add(this.Label16);
		this.Font = new System.Drawing.Font("Verdana", 8.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
		this.Name = "Ventana_FormatoEG2";
		this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
		this.Text = "A L L S Y S N E T   1 . 0    [Formato para Estadística]";
		this._Panel1.ResumeLayout(false);
		this.PEncR.ResumeLayout(false);
		this.PEncR.PerformLayout();
		this.GBFormato.ResumeLayout(false);
		this.GBFormato.PerformLayout();
		this.ResumeLayout(false);
		this.PerformLayout();
	}

	private void FormatoEG2_Load(object sender, EventArgs e)
	{
		servidorlab = MyProject.Forms.Menu00_Base.LServidor.Text;
		LeerFormatos();
		conjunto = 1;
		CBFormato.Text = conjunto.ToString();
		OcultarElementos();
		CHNoVisibles.Checked = false;
		LeerComponentes(conjunto);
	}

	private void Ventana_FormatoEG2_Activated(object sender, EventArgs e)
	{
	}

	private void FormatoEG2_FormClosed(object sender, FormClosedEventArgs e)
	{
		Hide();
	}

	private void FormatoEG2_KeyUp(object sender, KeyEventArgs e)
	{
		if (e.KeyValue == 27)
		{
			Hide();
		}
	}

	private void LeerFormatos()
	{
		CBFormato.Items.Clear();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'estadisticas' ORDER BY numero", oleDbConnection);
		using (oleDbConnection)
		{
			oleDbConnection.Open();
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			if (oleDbDataReader.HasRows)
			{
				while (oleDbDataReader.Read())
				{
					CBFormato.Items.Add(oleDbDataReader["numero"].ToString());
				}
			}
		}
	}

	public void LeerComponentes(int c)
	{
		OcultarElementos();
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM elementosestL WHERE conjunto= " + Conversions.ToString(c) + " ORDER BY columna", oleDbConnection);
		checked
		{
			using (oleDbConnection)
			{
				oleDbConnection.Open();
				OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
				if (!oleDbDataReader.HasRows)
				{
					return;
				}
				int num = 1;
				while (oleDbDataReader.Read())
				{
					elemento = Conversions.ToInteger(oleDbDataReader["numero"]);
					elementos = (int[])Utils.CopyArray(elementos, new int[num + 1]);
					ingresox = (byte[])Utils.CopyArray(ingresox, new byte[num + 1]);
					ingresoy = (byte[])Utils.CopyArray(ingresoy, new byte[num + 1]);
					zvisible = (byte[])Utils.CopyArray(zvisible, new byte[num + 1]);
					zparam = (string[])Utils.CopyArray(zparam, new string[num + 1]);
					adicional = (byte[])Utils.CopyArray(adicional, new byte[num + 1]);
					ancho = (int[])Utils.CopyArray(ancho, new int[num + 1]);
					texto = (string[])Utils.CopyArray(texto, new string[num + 1]);
					elementos[num] = elemento;
					zparam[num] = NombreDe(Conversions.ToString(elemento));
					ingresox[num] = (byte)Conversions.ToInteger(oleDbDataReader["columna"]);
					ingresoy[num] = 1;
					if (Conversions.ToInteger(oleDbDataReader["estadistica"]) > 0)
					{
						zvisible[num] = 1;
						adicional[num] = (byte)(Conversions.ToInteger(oleDbDataReader["estadistica"]) - 1);
					}
					else
					{
						zvisible[num] = 0;
						adicional[num] = 0;
					}
					ancho[num] = Conversions.ToInteger(oleDbDataReader["ancho"]);
					if (!Information.IsDBNull(RuntimeHelpers.GetObjectValue(oleDbDataReader["contenido"])))
					{
						texto[num] = oleDbDataReader["contenido"].ToString();
					}
					if (zvisible[num] > 0)
					{
						MostrarElemento(num, ingresox[num], ingresoy[num], zparam[num]);
					}
					num++;
				}
				numero = num - 1;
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
	}

	public void OcultarElemento(int item)
	{
		switch (item)
		{
		case 1:
			Button001.Visible = false;
			break;
		case 2:
			Button002.Visible = false;
			break;
		case 3:
			Button003.Visible = false;
			break;
		case 4:
			Button004.Visible = false;
			break;
		case 5:
			Button005.Visible = false;
			break;
		case 6:
			Button006.Visible = false;
			break;
		case 7:
			Button007.Visible = false;
			break;
		case 8:
			Button008.Visible = false;
			break;
		case 9:
			Button009.Visible = false;
			break;
		case 10:
			Button010.Visible = false;
			break;
		case 11:
			Button011.Visible = false;
			break;
		case 12:
			Button012.Visible = false;
			break;
		case 13:
			Button013.Visible = false;
			break;
		case 14:
			Button014.Visible = false;
			break;
		case 15:
			Button015.Visible = false;
			break;
		case 16:
			Button016.Visible = false;
			break;
		case 17:
			Button017.Visible = false;
			break;
		case 18:
			Button018.Visible = false;
			break;
		case 19:
			Button019.Visible = false;
			break;
		case 20:
			Button020.Visible = false;
			break;
		case 21:
			Button021.Visible = false;
			break;
		case 22:
			Button022.Visible = false;
			break;
		case 23:
			Button023.Visible = false;
			break;
		case 24:
			Button024.Visible = false;
			break;
		case 25:
			Button025.Visible = false;
			break;
		}
	}

	private void MostrarElemento(int item, byte corX, byte corY, string nombre)
	{
		checked
		{
			int num = (corX - 1) * 39;
			int num2 = (corY - 1) * 19;
			Color backColor = colorelemento;
			switch (item)
			{
			case 1:
			{
				Button001.Visible = true;
				Button button18 = Button001;
				Point location = new Point(num, num2);
				button18.Location = location;
				Button001.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button001.Text = nombre;
				}
				break;
			}
			case 2:
			{
				Button002.Visible = true;
				Button button2 = Button002;
				Point location = new Point(num, num2);
				button2.Location = location;
				Button002.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button002.Text = nombre;
				}
				break;
			}
			case 3:
			{
				Button003.Visible = true;
				Button button10 = Button003;
				Point location = new Point(num, num2);
				button10.Location = location;
				Button003.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button003.Text = nombre;
				}
				break;
			}
			case 4:
			{
				Button004.Visible = true;
				Button button22 = Button004;
				Point location = new Point(num, num2);
				button22.Location = location;
				Button004.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button004.Text = nombre;
				}
				break;
			}
			case 5:
			{
				Button005.Visible = true;
				Button button14 = Button005;
				Point location = new Point(num, num2);
				button14.Location = location;
				Button005.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button005.Text = nombre;
				}
				break;
			}
			case 6:
			{
				Button006.Visible = true;
				Button button6 = Button006;
				Point location = new Point(num, num2);
				button6.Location = location;
				Button006.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button006.Text = nombre;
				}
				break;
			}
			case 7:
			{
				Button007.Visible = true;
				Button button24 = Button007;
				Point location = new Point(num, num2);
				button24.Location = location;
				Button007.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button007.Text = nombre;
				}
				break;
			}
			case 8:
			{
				Button008.Visible = true;
				Button button20 = Button008;
				Point location = new Point(num, num2);
				button20.Location = location;
				Button008.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button008.Text = nombre;
				}
				break;
			}
			case 9:
			{
				Button009.Visible = true;
				Button button16 = Button009;
				Point location = new Point(num, num2);
				button16.Location = location;
				Button009.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button009.Text = nombre;
				}
				break;
			}
			case 10:
			{
				Button010.Visible = true;
				Button button12 = Button010;
				Point location = new Point(num, num2);
				button12.Location = location;
				Button010.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button010.Text = nombre;
				}
				break;
			}
			case 11:
			{
				Button011.Visible = true;
				Button button8 = Button011;
				Point location = new Point(num, num2);
				button8.Location = location;
				Button011.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button011.Text = nombre;
				}
				break;
			}
			case 12:
			{
				Button012.Visible = true;
				Button button4 = Button012;
				Point location = new Point(num, num2);
				button4.Location = location;
				Button012.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button012.Text = nombre;
				}
				break;
			}
			case 13:
			{
				Button013.Visible = true;
				Button button25 = Button013;
				Point location = new Point(num, num2);
				button25.Location = location;
				Button013.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button013.Text = nombre;
				}
				break;
			}
			case 14:
			{
				Button014.Visible = true;
				Button button23 = Button014;
				Point location = new Point(num, num2);
				button23.Location = location;
				Button014.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button014.Text = nombre;
				}
				break;
			}
			case 15:
			{
				Button015.Visible = true;
				Button button21 = Button015;
				Point location = new Point(num, num2);
				button21.Location = location;
				Button015.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button015.Text = nombre;
				}
				break;
			}
			case 16:
			{
				Button016.Visible = true;
				Button button19 = Button016;
				Point location = new Point(num, num2);
				button19.Location = location;
				Button016.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button016.Text = nombre;
				}
				break;
			}
			case 17:
			{
				Button017.Visible = true;
				Button button17 = Button017;
				Point location = new Point(num, num2);
				button17.Location = location;
				Button017.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button017.Text = nombre;
				}
				break;
			}
			case 18:
			{
				Button018.Visible = true;
				Button button15 = Button018;
				Point location = new Point(num, num2);
				button15.Location = location;
				Button018.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button018.Text = nombre;
				}
				break;
			}
			case 19:
			{
				Button019.Visible = true;
				Button button13 = Button019;
				Point location = new Point(num, num2);
				button13.Location = location;
				Button019.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button019.Text = nombre;
				}
				break;
			}
			case 20:
			{
				Button020.Visible = true;
				Button button11 = Button020;
				Point location = new Point(num, num2);
				button11.Location = location;
				Button020.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button020.Text = nombre;
				}
				break;
			}
			case 21:
			{
				Button021.Visible = true;
				Button button9 = Button021;
				Point location = new Point(num, num2);
				button9.Location = location;
				Button021.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button021.Text = nombre;
				}
				break;
			}
			case 22:
			{
				Button022.Visible = true;
				Button button7 = Button022;
				Point location = new Point(num, num2);
				button7.Location = location;
				Button022.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button022.Text = nombre;
				}
				break;
			}
			case 23:
			{
				Button023.Visible = true;
				Button button5 = Button023;
				Point location = new Point(num, num2);
				button5.Location = location;
				Button023.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button023.Text = nombre;
				}
				break;
			}
			case 24:
			{
				Button024.Visible = true;
				Button button3 = Button024;
				Point location = new Point(num, num2);
				button3.Location = location;
				Button024.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button024.Text = nombre;
				}
				break;
			}
			case 25:
			{
				Button025.Visible = true;
				Button button = Button025;
				Point location = new Point(num, num2);
				button.Location = location;
				Button025.BackColor = backColor;
				if (Operators.CompareString(nombre, "", TextCompare: false) != 0)
				{
					Button025.Text = nombre;
				}
				break;
			}
			}
		}
	}

	private void LeerComponente(int ele)
	{
		proceso = true;
		LPropiedades.Text = "Propiedades de Elemento " + ele;
		TBParametro.Text = zparam[ele];
		if (zvisible[ele] == 1)
		{
			CHVisible.Checked = true;
		}
		else
		{
			CHVisible.Checked = false;
		}
		CHDV.Visible = false;
		CHHora.Visible = false;
		CHSolo.Visible = false;
		CHDV.Checked = false;
		CHHora.Checked = false;
		CHHora.Checked = false;
		if ((elementos[ele] == 27) | (elementos[ele] == 28) | (elementos[ele] == 29) | (elementos[ele] == 34) | (elementos[ele] == 35))
		{
			CHDV.Text = "Fecha con guion";
			CHDV.Visible = true;
			CHHora.Visible = true;
			CHSolo.Visible = true;
			if ((adicional[ele] == 1) | (adicional[ele] == 3) | (adicional[ele] == 5) | (adicional[ele] == 7))
			{
				CHDV.Checked = true;
			}
			if ((adicional[ele] == 2) | (adicional[ele] == 3) | (adicional[ele] == 6) | (adicional[ele] == 7))
			{
				CHHora.Checked = true;
			}
			if ((adicional[ele] == 4) | (adicional[ele] == 5) | (adicional[ele] == 6) | (adicional[ele] == 7))
			{
				CHSolo.Checked = true;
			}
		}
		if (elementos[ele] == 26)
		{
			CHDV.Text = "Fecha con guion";
			CHDV.Visible = true;
			if (adicional[ele] == 1)
			{
				CHDV.Checked = true;
			}
		}
		if (elementos[ele] == 25)
		{
			CHDV.Text = "Sólo años";
			CHDV.Visible = true;
			if (adicional[ele] == 1)
			{
				CHDV.Checked = true;
			}
		}
		if (elementos[ele] == 32)
		{
			CHDV.Text = "Dígito verificador aparte";
			CHDV.Visible = true;
			if (adicional[ele] == 1)
			{
				CHDV.Checked = true;
			}
		}
		TBAncho.Text = Conversions.ToString(ancho[ele]);
		TBTexto.Text = texto[ele];
		if (Operators.CompareString(TBTexto.Text, "", TextCompare: false) == 0)
		{
			RBP.Checked = true;
		}
		else
		{
			RBT.Checked = true;
		}
		proceso = false;
	}

	private void Panel1_DragEnter(object sender, DragEventArgs e)
	{
		e.Effect = DragDropEffects.Move;
	}

	private void Panel1_DragOver(object sender, DragEventArgs e)
	{
		checked
		{
			int num = (int)Math.Round(Conversion.Int((double)(e.X - 25 - Location.X) / 39.0));
			int num2 = (int)Math.Round(Conversion.Int((double)(e.Y - 125 - Location.Y) / 19.0));
			if (num > 24)
			{
				num = 24;
			}
			if (num < 0)
			{
				num = 0;
			}
			if (num2 > 1)
			{
				num2 = 1;
			}
			if (num2 < 0)
			{
				num2 = 0;
			}
			string str = e.Data.GetData(DataFormats.Text).ToString();
			elemento = Conversions.ToInteger(Strings.Right(str, 3));
			ingresox[elemento] = (byte)(num + 1);
			ingresoy[elemento] = (byte)(num2 + 1);
			MostrarElemento(elemento, ingresox[elemento], ingresoy[elemento], "");
			LeerComponente(elemento);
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

	private void BCancelar_Click(object sender, EventArgs e)
	{
		Panel1.Enabled = false;
		PEncR.Enabled = false;
		CHNoVisibles.Visible = true;
		BModificar.Visible = true;
		BAceptar.Visible = false;
		BCancelar.Visible = false;
		GBFormato.Enabled = true;
	}

	private void BAceptar_Click(object sender, EventArgs e)
	{
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		oleDbConnection.Open();
		int num = numero;
		int num2 = 1;
		checked
		{
			while (true)
			{
				int num3 = num2;
				int num4 = num;
				if (num3 > num4)
				{
					break;
				}
				if ((zvisible[num2] == 1) & (adicional[num2] > 0))
				{
					byte[] array = zvisible;
					int num5 = num2;
					array[num5] = (byte)unchecked((uint)(zvisible[num5] + adicional[num2]));
				}
				string cmdText = "UPDATE elementosestL SET columna= " + Conversions.ToString(ingresox[num2]) + ", ancho= " + Conversions.ToString(ancho[num2]) + ", contenido= '" + texto[num2] + "', estadistica= " + Conversions.ToString(zvisible[num2]) + " WHERE numero= " + Conversions.ToString(elementos[num2]) + " AND conjunto= " + Conversions.ToString(conjunto);
				OleDbCommand oleDbCommand = new OleDbCommand(cmdText, oleDbConnection);
				object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
				num2++;
			}
			oleDbConnection.Close();
			Panel1.Enabled = false;
			PEncR.Enabled = false;
			CHNoVisibles.Visible = true;
			BModificar.Visible = true;
			BAceptar.Visible = false;
			BCancelar.Visible = false;
			GBFormato.Enabled = true;
		}
	}

	private void CHVisible_CheckedChanged(object sender, EventArgs e)
	{
		if (proceso)
		{
			return;
		}
		try
		{
			if (CHVisible.Checked)
			{
				zvisible[elemento] = 1;
			}
			else
			{
				zvisible[elemento] = 0;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void CHDV_CheckedChanged(object sender, EventArgs e)
	{
		if (proceso)
		{
			return;
		}
		try
		{
			if ((elemento == 25) | (elemento == 26) | (elemento == 32))
			{
				if (CHDV.Checked)
				{
					adicional[elemento] = 1;
				}
				else
				{
					adicional[elemento] = 0;
				}
				return;
			}
			if (!CHDV.Checked & !CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 0;
			}
			if (CHDV.Checked & !CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 1;
			}
			if (!CHDV.Checked & CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 2;
			}
			if (CHDV.Checked & CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 3;
			}
			if (!CHDV.Checked & !CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 4;
			}
			if (CHDV.Checked & !CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 5;
			}
			if (!CHDV.Checked & CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 6;
			}
			if (CHDV.Checked & CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 7;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void CHHora_CheckedChanged(object sender, EventArgs e)
	{
		if (CHHora.Checked)
		{
			CHSolo.Checked = false;
		}
		if (proceso)
		{
			return;
		}
		try
		{
			if (!CHDV.Checked & !CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 0;
			}
			if (CHDV.Checked & !CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 1;
			}
			if (!CHDV.Checked & CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 2;
			}
			if (CHDV.Checked & CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 3;
			}
			if (!CHDV.Checked & !CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 4;
			}
			if (CHDV.Checked & !CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 5;
			}
			if (!CHDV.Checked & CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 6;
			}
			if (CHDV.Checked & CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 7;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void CHSolo_CheckedChanged(object sender, EventArgs e)
	{
		if (CHSolo.Checked)
		{
			CHHora.Checked = false;
		}
		if (proceso)
		{
			return;
		}
		try
		{
			if (!CHDV.Checked & !CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 0;
			}
			if (CHDV.Checked & !CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 1;
			}
			if (!CHDV.Checked & CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 2;
			}
			if (CHDV.Checked & CHHora.Checked & !CHSolo.Checked)
			{
				adicional[elemento] = 3;
			}
			if (!CHDV.Checked & !CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 4;
			}
			if (CHDV.Checked & !CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 5;
			}
			if (!CHDV.Checked & CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 6;
			}
			if (CHDV.Checked & CHHora.Checked & CHSolo.Checked)
			{
				adicional[elemento] = 7;
			}
		}
		catch (Exception ex)
		{
			ProjectData.SetProjectError(ex);
			Exception ex2 = ex;
			MessageBox.Show(Information.Err().Description, "Interrupción", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			ProjectData.ClearProjectError();
		}
	}

	private void TBAncho_TextChanged(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(TBAncho.Text))
		{
			ancho[elemento] = Conversions.ToInteger(TBAncho.Text);
		}
	}

	private void TBTexto_TextChanged(object sender, EventArgs e)
	{
		texto[elemento] = TBTexto.Text;
		if (Operators.CompareString(TBTexto.Text, "", TextCompare: false) == 0)
		{
			RBP.Checked = true;
		}
		else
		{
			RBT.Checked = true;
		}
	}

	private void CHNoVisibles_CheckedChanged(object sender, EventArgs e)
	{
		int num = numero;
		int num2 = 1;
		while (true)
		{
			int num3 = num2;
			int num4 = num;
			if (num3 <= num4)
			{
				if (CHNoVisibles.Checked)
				{
					MostrarElemento(num2, ingresox[num2], ingresoy[num2], zparam[num2]);
				}
				else if (zvisible[num2] > 0)
				{
					MostrarElemento(num2, ingresox[num2], ingresoy[num2], zparam[num2]);
				}
				else
				{
					OcultarElemento(num2);
				}
				num2 = checked(num2 + 1);
				continue;
			}
			break;
		}
	}

	private void BCrear_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Crear un nuevo Formato para Estadística?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
		{
			return;
		}
		OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
		OleDbCommand oleDbCommand = new OleDbCommand("SELECT * FROM formatosL WHERE tipo= 'estadisticas' ORDER BY numero DESC", oleDbConnection);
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
			OleDbCommand oleDbCommand2 = new OleDbCommand("INSERT INTO formatosL (numero, tipo) VALUES (" + Conversions.ToString(conjunto) + ", 'estadisticas')", oleDbConnection2);
			oleDbConnection2.Open();
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand2.ExecuteScalar());
			oleDbConnection2.Close();
			int num = 0;
			string text = "INSERT INTO elementosestL (conjunto, numero, columna, estadistica, ancho, contenido) VALUES (";
			OleDbConnection oleDbConnection3 = new OleDbConnection(servidorlab);
			OleDbCommand oleDbCommand3 = new OleDbCommand("SELECT * FROM elementosdefL WHERE columna> 0 ORDER BY numero", oleDbConnection3);
			string[] array = default;
			using (oleDbConnection3)
			{
				oleDbConnection3.Open();
				OleDbDataReader oleDbDataReader2 = oleDbCommand3.ExecuteReader();
				if (oleDbDataReader2.HasRows)
				{
					while (oleDbDataReader2.Read())
					{
						int num2 = num + 1;
						if (num2 > 25)
						{
							num2 = 25;
						}
						array = (string[])Utils.CopyArray(array, new string[num + 1]);
						array[num] = text + Conversions.ToString(conjunto) + ", " + Conversions.ToString(Conversions.ToInteger(oleDbDataReader2["numero"])) + ", " + Conversions.ToString(num2) + ", 0, 10, '')";
						num++;
					}
				}
			}
			OleDbConnection oleDbConnection4 = new OleDbConnection(servidorlab);
			oleDbConnection4.Open();
			OleDbCommand oleDbCommand4 = new OleDbCommand(array[0], oleDbConnection4);
			object objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
			int num3 = num - 1;
			int num4 = 1;
			while (true)
			{
				int num5 = num4;
				int num6 = num3;
				if (num5 > num6)
				{
					break;
				}
				oleDbCommand4 = new OleDbCommand(array[num4], oleDbConnection4);
				objectValue2 = RuntimeHelpers.GetObjectValue(oleDbCommand4.ExecuteScalar());
				num4++;
			}
			oleDbConnection4.Close();
			CBFormato.Items.Add(conjunto.ToString());
			CBFormato.Text = conjunto.ToString();
			OcultarElementos();
			CHNoVisibles.Checked = false;
			LeerComponentes(conjunto);
		}
	}

	private void BSelec_Click(object sender, EventArgs e)
	{
		if (Versioned.IsNumeric(CBFormato.Text))
		{
			conjunto = Conversions.ToInteger(CBFormato.Text);
			OcultarElementos();
			CHNoVisibles.Checked = false;
			LeerComponentes(conjunto);
		}
	}

	private void BEliminar_Click(object sender, EventArgs e)
	{
		if (MessageBox.Show("Eliminar Formato " + CBFormato.Text + "?", "Pregunta", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
		{
			OleDbConnection oleDbConnection = new OleDbConnection(servidorlab);
			oleDbConnection.Open();
			OleDbCommand oleDbCommand = new OleDbCommand("DELETE FROM elementosestL WHERE conjunto= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)), oleDbConnection);
			object objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbCommand = new OleDbCommand("DELETE FROM formatosL WHERE numero= " + Conversions.ToString(Conversions.ToInteger(CBFormato.Text)) + " AND tipo= 'estadisticas'", oleDbConnection);
			objectValue = RuntimeHelpers.GetObjectValue(oleDbCommand.ExecuteScalar());
			oleDbConnection.Close();
			LeerFormatos();
			conjunto = 1;
			CBFormato.Text = conjunto.ToString();
			OcultarElementos();
			CHNoVisibles.Checked = false;
			LeerComponentes(conjunto);
		}
	}

	private void BModificar_Click(object sender, EventArgs e)
	{
		Panel1.Enabled = true;
		PEncR.Enabled = true;
		CHNoVisibles.Visible = false;
		BModificar.Visible = false;
		BAceptar.Visible = true;
		BCancelar.Visible = true;
		GBFormato.Enabled = false;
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
}
